using System.Collections.Generic;
using UnityEngine;

// くらやみ迷路3D ホラー版: Assets に入れて Play するだけ（Built-in か URP の3Dプロジェクト）
public class DarkMaze3D : MonoBehaviour
{
    const float Cell = 2f;
    const float Eye = 1.3f;
    static readonly Vector2Int[] Dirs = { Vector2Int.up, Vector2Int.right, Vector2Int.down, Vector2Int.left };

    class Enemy
    {
        public Transform body;
        public Vector2Int cell, prev;
        public float wait, tilt, twitch, groanWait;
        public Transform head, armL, armR;
    }

    readonly List<Enemy> enemies = new List<Enemy>();
    readonly List<GameObject> spawned = new List<GameObject>();
    Camera cam;
    Light lamp;
    Texture2D grime, circle;
    AudioSource drone, sfx;
    AudioClip beat, scream;
    bool[,] open;
    int level, size, facing, turnQueued, stepQueued;
    Vector2Int player, goal;
    bool caught, forwardHeld, backHeld, leftHeld, rightHeld;
    float beatTimer, caughtTime, nearest;

    // 恐怖演出
    class Charm { public Vector2Int cell; public GameObject body; }
    readonly List<Charm> charms = new List<Charm>();
    AudioClip footstep, whisper, sting, croak;
    GameObject ghost;
    Texture2D vignette;
    float blackoutTimer, blackout, ghostTimer, ghostLife, messageTime;
    string message = "";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        new GameObject("DarkMaze3D").AddComponent<DarkMaze3D>();
    }

    void Start()
    {
        foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None)) l.enabled = false;
        RenderSettings.skybox = null;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = Color.black;
        RenderSettings.reflectionIntensity = 0f;
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Exponential;
        RenderSettings.fogColor = Color.black;
        RenderSettings.fogDensity = 0.13f;

        cam = Camera.main;
        if (cam == null) cam = new GameObject("Camera").AddComponent<Camera>();
        cam.orthographic = false;
        cam.fieldOfView = 70f;
        cam.nearClipPlane = 0.05f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = Color.black;
        if (FindAnyObjectByType<AudioListener>() == null) cam.gameObject.AddComponent<AudioListener>();

        // 頼りない懐中電灯
        lamp = new GameObject("Lamp").AddComponent<Light>();
        lamp.type = LightType.Point;
        lamp.range = 8f;
        lamp.color = new Color(0.85f, 0.8f, 0.65f);
        lamp.transform.SetParent(cam.transform, false);

        grime = MakeGrime();
        circle = MakeCircle();
        vignette = MakeVignette();
        MakeSounds();
        Restart();
    }

    // 汚れた壁の模様
    Texture2D MakeGrime()
    {
        var t = new Texture2D(128, 128);
        for (int x = 0; x < 128; x++)
            for (int y = 0; y < 128; y++)
            {
                float v = 0.35f + Mathf.PerlinNoise(x * 0.06f, y * 0.02f) * 0.6f
                    + (Mathf.PerlinNoise(x * 0.3f, y * 0.3f) - 0.5f) * 0.35f;
                t.SetPixel(x, y, new Color(v, v, v));
            }
        t.Apply();
        return t;
    }

    Texture2D MakeCircle()
    {
        var t = new Texture2D(64, 64);
        for (int x = 0; x < 64; x++)
            for (int y = 0; y < 64; y++)
                t.SetPixel(x, y, new Color(1f, 1f, 1f, Vector2.Distance(new Vector2(x, y), new Vector2(31.5f, 31.5f)) < 31f ? 1f : 0f));
        t.Apply();
        return t;
    }

    // 音もすべてコードで作る（低いうなり、心音、叫び声）
    void MakeSounds()
    {
        const int rate = 44100;
        drone = gameObject.AddComponent<AudioSource>();
        sfx = gameObject.AddComponent<AudioSource>();
        drone.clip = Tone("drone", 4f, t => (Mathf.Sin(t * 2f * Mathf.PI * 55f) + Mathf.Sin(t * 2f * Mathf.PI * 58.25f)) * 0.12f, rate);
        drone.loop = true;
        drone.Play();
        beat = Tone("beat", 0.4f, t => Mathf.Sin(t * 2f * Mathf.PI * 50f)
            * (Mathf.Exp(-t * 25f) + (t > 0.18f ? 0.7f * Mathf.Exp(-(t - 0.18f) * 25f) : 0f)), rate);
        scream = Tone("scream", 1.2f, t => (Mathf.Sin(t * 2f * Mathf.PI * (700f + 250f * Mathf.Sin(t * 40f)))
            + Random.Range(-1f, 1f)) * 0.3f * (1f - t / 1.2f), rate);
        footstep = Tone("footstep", 0.25f, t => (Mathf.Sin(t * 2f * Mathf.PI * 70f) + Random.Range(-0.5f, 0.5f))
            * Mathf.Exp(-t * 30f), rate);
        whisper = Tone("whisper", 2f, t => Random.Range(-1f, 1f) * 0.18f
            * Mathf.Max(0f, Mathf.Sin(t * 14f)) * Mathf.Sin(t * Mathf.PI / 2f), rate);
        // 喉を鳴らすような「ア゛ア゛ア゛」
        croak = Tone("croak", 1.6f, t => Mathf.Exp(-Mathf.Repeat(t * (22f + 8f * Mathf.Sin(t * 3f)), 1f) * 7f)
            * (Mathf.Sin(t * 2f * Mathf.PI * 180f) + Random.Range(-0.4f, 0.4f)) * 0.5f * Mathf.Sin(t * Mathf.PI / 1.6f), rate);
        sting = Tone("sting", 0.7f, t => (Mathf.Sin(t * 2f * Mathf.PI * 311f) + Mathf.Sin(t * 2f * Mathf.PI * 330f)
            + Mathf.Sin(t * 2f * Mathf.PI * 466f)) * 0.2f * Mathf.Exp(-t * 4f), rate);
    }

    // 画面の端を暗くする
    Texture2D MakeVignette()
    {
        var t = new Texture2D(128, 128);
        t.wrapMode = TextureWrapMode.Clamp;
        for (int x = 0; x < 128; x++)
            for (int y = 0; y < 128; y++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(63.5f, 63.5f)) / 90f;
                t.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01((d - 0.3f) * 1.7f)));
            }
        t.Apply();
        return t;
    }

    AudioClip Tone(string clipName, float seconds, System.Func<float, float> wave, int rate)
    {
        var data = new float[(int)(seconds * rate)];
        for (int i = 0; i < data.Length; i++) data[i] = wave((float)i / rate);
        var clip = AudioClip.Create(clipName, data.Length, 1, rate, false);
        clip.SetData(data, 0);
        return clip;
    }

    void Restart()
    {
        level = 1;
        caught = false;
        Build();
    }

    void Build()
    {
        foreach (var o in spawned) if (o != null) Destroy(o);
        spawned.Clear();
        enemies.Clear();
        charms.Clear();
        ghost = null;
        blackout = 0f;
        blackoutTimer = Random.Range(15f, 25f);
        ghostTimer = Random.Range(8f, 14f);
        Say("お札を３枚集めろ");
        turnQueued = stepQueued = 0;

        size = 9 + Mathf.Min(level, 5) * 2;
        open = new bool[size, size];
        player = new Vector2Int(1, 1);
        goal = new Vector2Int(size - 2, size - 2);
        open[1, 1] = true;
        var stack = new Stack<Vector2Int>();
        stack.Push(player);

        while (stack.Count > 0)
        {
            var cur = stack.Peek();
            var next = new List<Vector2Int>();
            foreach (var d in Dirs)
            {
                var n = cur + d * 2;
                if (Inside(n) && !open[n.x, n.y]) next.Add(n);
            }
            if (next.Count == 0) { stack.Pop(); continue; }

            var to = next[Random.Range(0, next.Count)];
            open[(cur.x + to.x) / 2, (cur.y + to.y) / 2] = true;
            open[to.x, to.y] = true;
            stack.Push(to);
        }
        RemoveDeadEnds();

        float mid = (size - 1) * Cell / 2f;
        float width = size * Cell;
        Block(new Vector3(mid, -0.5f, mid), new Vector3(width, 1f, width), new Color(0.22f, 0.17f, 0.14f), size);
        Block(new Vector3(mid, 2.75f, mid), new Vector3(width, 0.5f, width), new Color(0.12f, 0.11f, 0.11f), size);

        for (int x = 0; x < size; x++)
            for (int y = 0; y < size; y++)
                if (!open[x, y])
                {
                    // ところどころ血のような赤い壁
                    Color c = Random.value < 0.07f ? new Color(0.4f, 0.04f, 0.03f) : new Color(0.42f, 0.4f, 0.34f);
                    Block(new Vector3(x * Cell, 1.25f, y * Cell), new Vector3(Cell, 2.5f, Cell), c, 1f);
                }

        // 出口: 青白い扉の光
        var exit = Block(World(goal, 1f), new Vector3(0.7f, 2f, 0.7f), new Color(0.6f, 0.9f, 1f), 1f);
        var glow = exit.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = new Color(0.5f, 0.8f, 1f);
        glow.range = 5f;
        glow.intensity = 3f;

        foreach (int steps in new[] { 5, 9, 13 }) SpawnCharm(CellAtDistance(steps));
        SpawnEnemy(CellAtDistance(12));
        if (level >= 3) SpawnEnemy(new Vector2Int(1, size - 2));

        facing = open[1, 2] ? 0 : 1;
        cam.transform.position = World(player, Eye);
        cam.transform.rotation = Quaternion.Euler(0f, facing * 90f, 0f);
    }

    bool Inside(Vector2Int p)
    {
        return p.x > 0 && p.y > 0 && p.x < size - 1 && p.y < size - 1;
    }

    // 行き止まりの壁を抜いて、必ず回り込めるようにする
    void RemoveDeadEnds()
    {
        for (int x = 1; x < size - 1; x += 2)
            for (int y = 1; y < size - 1; y += 2)
            {
                var p = new Vector2Int(x, y);
                int exits = 0;
                var walls = new List<Vector2Int>();
                foreach (var d in Dirs)
                {
                    var n = p + d;
                    if (open[n.x, n.y]) exits++;
                    else if (Inside(p + d * 2)) walls.Add(n);
                }
                if (exits >= 2 || walls.Count == 0) continue;
                var w = walls[Random.Range(0, walls.Count)];
                open[w.x, w.y] = true;
            }
    }

    GameObject Block(Vector3 position, Vector3 scale, Color color, float tiling)
    {
        var o = GameObject.CreatePrimitive(PrimitiveType.Cube);
        o.transform.position = position;
        o.transform.localScale = scale;
        var m = o.GetComponent<Renderer>().material;
        m.color = color;
        m.mainTexture = grime;
        m.mainTextureScale = Vector2.one * tiling;
        spawned.Add(o);
        return o;
    }

    Vector3 World(Vector2Int p, float height)
    {
        return new Vector3(p.x * Cell, height, p.y * Cell);
    }

    Vector2Int CellAtDistance(int steps)
    {
        var dist = new Dictionary<Vector2Int, int> { { player, 0 } };
        var queue = new Queue<Vector2Int>();
        queue.Enqueue(player);
        var last = player;
        var found = new List<Vector2Int>();
        while (queue.Count > 0)
        {
            last = queue.Dequeue();
            if (dist[last] == steps) found.Add(last);
            foreach (var d in Dirs)
            {
                var n = last + d;
                if (open[n.x, n.y] && !dist.ContainsKey(n))
                {
                    dist[n] = dist[last] + 1;
                    queue.Enqueue(n);
                }
            }
        }
        return found.Count > 0 ? found[Random.Range(0, found.Count)] : last;
    }

    GameObject Part(PrimitiveType type, Transform parent, Vector3 position, Vector3 scale, Color color)
    {
        var o = GameObject.CreatePrimitive(type);
        o.transform.SetParent(parent, false);
        o.transform.localPosition = position;
        o.transform.localScale = scale;
        o.GetComponent<Renderer>().material.color = color;
        return o;
    }

    // 見えない関節（首や肩）
    Transform Joint(string jointName, Transform parent, Vector3 position)
    {
        var joint = new GameObject(jointName).transform;
        joint.SetParent(parent, false);
        joint.localPosition = position;
        return joint;
    }

    // 長い腕と青白い顔の、髪の長い何か
    GameObject MakeFigure(Vector2Int cell)
    {
        var root = new GameObject("Shadow");
        root.transform.position = World(cell, 0f);
        spawned.Add(root);
        var t = root.transform;

        var black = new Color(0.02f, 0.02f, 0.02f);
        var cloth = new Color(0.12f, 0.11f, 0.1f);
        var skin = new Color(0.75f, 0.76f, 0.7f);
        var unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");

        Part(PrimitiveType.Capsule, t, new Vector3(0f, 1.35f, 0f), new Vector3(0.38f, 0.6f, 0.24f), cloth);
        for (int side = -1; side <= 1; side += 2)
        {
            Part(PrimitiveType.Capsule, t, new Vector3(side * 0.11f, 0.45f, 0f), new Vector3(0.12f, 0.45f, 0.12f), cloth);

            var arm = Joint(side < 0 ? "ArmL" : "ArmR", t, new Vector3(side * 0.25f, 1.75f, 0f));
            Part(PrimitiveType.Capsule, arm, new Vector3(0f, -0.62f, 0f), new Vector3(0.09f, 0.65f, 0.09f), skin);
            for (int f = -1; f <= 1; f++)
                Part(PrimitiveType.Cube, arm, new Vector3(f * 0.045f, -1.4f, 0f), new Vector3(0.018f, 0.3f, 0.018f), skin)
                    .transform.localRotation = Quaternion.Euler(0f, 0f, f * 14f);
        }

        var head = Joint("Head", t, new Vector3(0f, 2.05f, 0.08f));
        Part(PrimitiveType.Sphere, head, Vector3.zero, new Vector3(0.42f, 0.6f, 0.42f), skin);
        Part(PrimitiveType.Sphere, head, new Vector3(0f, -0.15f, 0.17f), new Vector3(0.13f, 0.25f, 0.1f), black);
        for (int side = -1; side <= 1; side += 2)
        {
            Part(PrimitiveType.Sphere, head, new Vector3(side * 0.09f, 0.06f, 0.18f), new Vector3(0.12f, 0.15f, 0.08f), black);
            var eye = Part(PrimitiveType.Sphere, head, new Vector3(side * 0.09f, 0.05f, 0.225f), Vector3.one * 0.035f, Color.red);
            if (unlit != null) eye.GetComponent<Renderer>().material = new Material(unlit) { color = Color.red };
        }

        // 顔にかかる黒髪
        Part(PrimitiveType.Sphere, head, new Vector3(0f, 0.12f, -0.08f), new Vector3(0.5f, 0.5f, 0.4f), black);
        for (int i = 0; i < 14; i++)
        {
            float angle = Mathf.Lerp(35f, 325f, i / 13f) * Mathf.Deg2Rad;
            float length = Random.Range(0.6f, 1.2f);
            Part(PrimitiveType.Cube, head,
                new Vector3(Mathf.Sin(angle) * 0.22f, 0.15f - length / 2f, Mathf.Cos(angle) * 0.22f),
                new Vector3(0.05f, length, 0.03f), black);
        }
        Part(PrimitiveType.Cube, head, new Vector3(0.03f, -0.08f, 0.235f), new Vector3(0.015f, 0.6f, 0.01f), black);
        return root;
    }

    void SpawnEnemy(Vector2Int cell)
    {
        var root = MakeFigure(cell);

        var glow = new GameObject("Glow").AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = new Color(0.9f, 0.3f, 0.25f);
        glow.range = 4f;
        glow.intensity = 2f;
        glow.transform.SetParent(root.transform, false);
        glow.transform.localPosition = new Vector3(0f, 1.2f, 0.6f);

        enemies.Add(new Enemy
        {
            body = root.transform,
            cell = cell,
            prev = cell,
            wait = 5f,
            head = root.transform.Find("Head"),
            armL = root.transform.Find("ArmL"),
            armR = root.transform.Find("ArmR")
        });
    }

    // 暗闇でもぼんやり見えるお札
    void SpawnCharm(Vector2Int cell)
    {
        if (charms.Exists(c => c.cell == cell)) return;
        var body = Block(World(cell, 1f), new Vector3(0.22f, 0.5f, 0.03f), new Color(0.9f, 0.85f, 0.6f), 1f);
        var unlit = Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color");
        if (unlit != null) body.GetComponent<Renderer>().material = new Material(unlit) { color = new Color(0.9f, 0.8f, 0.5f) };
        charms.Add(new Charm { cell = cell, body = body });
    }

    void Say(string text)
    {
        message = text;
        messageTime = 3f;
    }

    void Horror()
    {
        messageTime -= Time.deltaTime;

        for (int i = charms.Count - 1; i >= 0; i--)
        {
            charms[i].body.transform.Rotate(0f, 60f * Time.deltaTime, 0f);
            if (charms[i].cell != player || !Idle()) continue;
            Destroy(charms[i].body);
            charms.RemoveAt(i);
            sfx.PlayOneShot(sting, 0.6f);
            sfx.PlayOneShot(whisper, 1f);
            Say(charms.Count == 0 ? "出口が開いた　逃げろ" : charms.Count == 2 ? "見られている" : "うしろ");
        }

        // 停電。その間に影が近づく
        blackoutTimer -= Time.deltaTime;
        blackout -= Time.deltaTime;
        if (blackoutTimer <= 0f)
        {
            blackoutTimer = Random.Range(18f, 30f);
            blackout = 1.6f;
            sfx.PlayOneShot(whisper, 1f);
            var enemy = enemies[0];
            if (Vector2Int.Distance(enemy.cell, player) > 4f)
            {
                enemy.cell = enemy.prev = CellAtDistance(6);
                enemy.body.position = World(enemy.cell, 0f);
                enemy.wait = 2.5f;
            }
        }

        // 一瞬だけ目の前に現れる幻（当たり判定なし）
        ghostTimer -= Time.deltaTime;
        if (ghost != null)
        {
            ghostLife -= Time.deltaTime;
            if (ghostLife <= 0f) { Destroy(ghost); ghost = null; }
        }
        else if (ghostTimer <= 0f && Idle())
        {
            var a = player + Dirs[facing];
            var b = a + Dirs[facing];
            if (open[a.x, a.y] && open[b.x, b.y])
            {
                ghost = MakeFigure(b);
                ghost.transform.rotation = Quaternion.Euler(0f, facing * 90f + 180f, 0f);
                ghostLife = 0.4f;
                ghostTimer = Random.Range(12f, 22f);
                sfx.PlayOneShot(sting, 1f);
            }
        }
    }

    Vector2Int NextStep(Vector2Int from)
    {
        var came = new Dictionary<Vector2Int, Vector2Int> { { player, player } };
        var queue = new Queue<Vector2Int>();
        queue.Enqueue(player);
        while (queue.Count > 0)
        {
            var cur = queue.Dequeue();
            if (cur == from) return came[cur];
            foreach (var d in Dirs)
            {
                var n = cur + d;
                if (open[n.x, n.y] && !came.ContainsKey(n))
                {
                    came[n] = cur;
                    queue.Enqueue(n);
                }
            }
        }
        return from;
    }

    // 近いと追ってくる。遠いとうろつく
    Vector2Int Choose(Enemy enemy)
    {
        float far = Vector2Int.Distance(enemy.cell, player);
        if (Random.value < (far < 5f ? 0.85f : 0.45f)) return NextStep(enemy.cell);

        var options = new List<Vector2Int>();
        foreach (var d in Dirs)
        {
            var n = enemy.cell + d;
            if (open[n.x, n.y] && n != enemy.prev) options.Add(n);
        }
        return options.Count > 0 ? options[Random.Range(0, options.Count)] : enemy.prev;
    }

    void MoveEnemies()
    {
        // プレイヤー（1マス約0.35秒）より必ず遅い
        // お札を取るほど速くなる
        float interval = Mathf.Max(0.5f, 0.85f - level * 0.05f - (3 - charms.Count) * 0.06f);
        nearest = float.MaxValue;
        foreach (var enemy in enemies)
        {
            enemy.wait -= Time.deltaTime;
            if (enemy.wait <= 0f)
            {
                var next = Choose(enemy);
                enemy.prev = enemy.cell;
                enemy.cell = next;
                enemy.wait = interval;
                float volume = Mathf.InverseLerp(14f, 2f, Vector3.Distance(cam.transform.position, enemy.body.position));
                if (volume > 0f) sfx.PlayOneShot(footstep, volume);
            }
            enemy.body.position = Vector3.MoveTowards(
                enemy.body.position, World(enemy.cell, 0f), Cell / interval * Time.deltaTime);

            Animate(enemy);

            var toPlayer = cam.transform.position - enemy.body.position;
            toPlayer.y = 0f;
            nearest = Mathf.Min(nearest, toPlayer.magnitude);
            if (toPlayer.sqrMagnitude > 0.01f) enemy.body.rotation = Quaternion.LookRotation(toPlayer);

            if (toPlayer.magnitude < 1.1f && !caught)
            {
                caught = true;
                caughtTime = Time.time;
                sfx.PlayOneShot(scream, 0.7f);
            }
        }
    }

    // 首をガクッと曲げ、近づくと腕を伸ばしてくる
    void Animate(Enemy enemy)
    {
        float distance = Vector3.Distance(cam.transform.position, enemy.body.position);
        float reach = Mathf.InverseLerp(7f, 2f, distance);

        enemy.twitch -= Time.deltaTime;
        if (enemy.twitch <= 0f)
        {
            enemy.twitch = Random.Range(0.1f, 1.2f);
            enemy.tilt = Random.Range(-50f, 50f);
        }
        enemy.head.localRotation = Quaternion.RotateTowards(
            enemy.head.localRotation, Quaternion.Euler(10f, 0f, enemy.tilt), 600f * Time.deltaTime);

        float sway = Mathf.Sin(Time.time * 7f) * 10f;
        float shake = Random.Range(-6f, 6f) * reach;
        enemy.armL.localRotation = Quaternion.Euler(-85f * reach + sway + shake, 0f, -8f);
        enemy.armR.localRotation = Quaternion.Euler(-85f * reach - sway - shake, 0f, 8f);

        enemy.groanWait -= Time.deltaTime;
        if (enemy.groanWait <= 0f && distance < 10f)
        {
            enemy.groanWait = Random.Range(2.5f, 4.5f);
            sfx.PlayOneShot(croak, Mathf.InverseLerp(11f, 2f, distance));
        }
    }

    bool Idle()
    {
        return Vector3.Distance(cam.transform.position, World(player, Eye)) < 0.05f
            && Quaternion.Angle(cam.transform.rotation, Quaternion.Euler(0f, facing * 90f, 0f)) < 1f;
    }

    void Update()
    {
        cam.transform.position = Vector3.MoveTowards(cam.transform.position, World(player, Eye), 6f * Time.deltaTime);
        cam.transform.rotation = Quaternion.RotateTowards(
            cam.transform.rotation, Quaternion.Euler(0f, facing * 90f, 0f), 450f * Time.deltaTime);

        // 明かりのちらつき（敵が近いほど激しい）
        float danger = Mathf.InverseLerp(10f, 2f, nearest);
        float noise = Mathf.PerlinNoise(Time.time * (3f + danger * 20f), 0f);
        lamp.intensity = blackout > 0f ? 0f : 2.2f - noise * (0.5f + danger * 1.6f);

        if (caught) return;
        MoveEnemies();
        Horror();

        beatTimer -= Time.deltaTime;
        if (beatTimer <= 0f && nearest < 12f)
        {
            beatTimer = Mathf.Lerp(1.2f, 0.4f, danger);
            sfx.PlayOneShot(beat, 0.3f + danger * 0.7f);
        }

        if (!Idle()) return;
        if (player == goal && charms.Count == 0)
        {
            level++;
            Build();
            return;
        }

        if (turnQueued != 0)
        {
            facing = (facing + turnQueued + 4) % 4;
            turnQueued = 0;
            return;
        }

        int step = stepQueued != 0 ? stepQueued : forwardHeld ? 1 : backHeld ? -1 : 0;
        stepQueued = 0;
        var n = player + Dirs[facing] * step;
        if (open[n.x, n.y]) player = n;
    }

    void ReadKeys(Event e)
    {
        if (e.type != EventType.KeyDown && e.type != EventType.KeyUp) return;
        bool down = e.type == EventType.KeyDown;

        if (e.keyCode == KeyCode.UpArrow || e.keyCode == KeyCode.W)
        {
            if (down && !forwardHeld) stepQueued = 1;
            forwardHeld = down;
        }
        else if (e.keyCode == KeyCode.DownArrow || e.keyCode == KeyCode.S)
        {
            if (down && !backHeld) stepQueued = -1;
            backHeld = down;
        }
        else if (e.keyCode == KeyCode.LeftArrow || e.keyCode == KeyCode.A)
        {
            if (down && !leftHeld) turnQueued = -1;
            leftHeld = down;
        }
        else if (e.keyCode == KeyCode.RightArrow || e.keyCode == KeyCode.D)
        {
            if (down && !rightHeld) turnQueued = 1;
            rightHeld = down;
        }
        else if (down && caught && e.keyCode == KeyCode.Space && Time.time - caughtTime > 1.2f)
        {
            Restart();
        }
    }

    void Draw(Rect r, Color color, Texture texture)
    {
        GUI.color = color;
        GUI.DrawTexture(r, texture);
        GUI.color = Color.white;
    }

    void OnGUI()
    {
        ReadKeys(Event.current);

        float w = Screen.width, h = Screen.height;
        var style = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Screen.height / 24 };
        style.normal.textColor = new Color(0.7f, 0.65f, 0.6f);

        if (!caught)
        {
            Draw(new Rect(0, 0, w, h), Color.black, vignette);
            GUI.Label(new Rect(0, 0, w, h / 10f), "B" + level + "F　　お札 " + (3 - charms.Count) + " / 3", style);
            if (messageTime > 0f)
            {
                style.normal.textColor = new Color(0.8f, 0.1f, 0.08f, Mathf.Clamp01(messageTime));
                style.fontSize = Screen.height / 14;
                GUI.Label(new Rect(Random.Range(-3f, 3f), h * 0.65f, w, h / 8f), message, style);
            }
            return;
        }

        Draw(new Rect(0, 0, w, h), Color.black, Texture2D.whiteTexture);
        if (Time.time - caughtTime < 1.2f)
        {
            // 髪を垂らした顔が一気に迫る
            float time = Time.time - caughtTime;
            float s = h * (0.6f + Mathf.Pow(time, 0.4f) * 0.9f);
            float x = w / 2f + Random.Range(-25f, 25f), y = h / 2f + Random.Range(-25f, 25f);
            Color face = Random.value < 0.12f ? new Color(0.8f, 0.1f, 0.1f) : new Color(0.74f, 0.75f, 0.68f);

            Draw(new Rect(x - s * 0.32f, y - s * 0.55f, s * 0.64f, s * 1.15f), face, circle);
            for (int side = -1; side <= 1; side += 2)
            {
                float ex = x + side * s * 0.14f;
                Draw(new Rect(ex - s * 0.11f, y - s * 0.27f, s * 0.22f, s * 0.26f), Color.black, circle);
                Draw(new Rect(ex - s * 0.018f, y - s * 0.16f, s * 0.036f, s * 0.036f), Color.red, circle);
                Draw(new Rect(ex - s * 0.006f, y - s * 0.03f, s * 0.012f, s * 0.3f), new Color(0.3f, 0f, 0f), Texture2D.whiteTexture);
            }
            float mouth = s * Mathf.Lerp(0.2f, 0.55f, time / 0.8f);
            Draw(new Rect(x - s * 0.13f, y + s * 0.08f, s * 0.26f, mouth), Color.black, circle);
            for (int i = 0; i < 16; i++)
            {
                float hx = x + (i - 7.5f) * s * 0.047f;
                float length = s * (Mathf.Abs(i - 7.5f) > 4f ? 1.2f : 0.18f + (i % 3) * 0.07f);
                Draw(new Rect(hx, y - s * 0.58f, s * 0.016f, length), Color.black, Texture2D.whiteTexture);
            }
        }
        else
        {
            style.normal.textColor = new Color(0.7f, 0.05f, 0.05f);
            style.fontSize = Screen.height / 14;
            GUI.Label(new Rect(0, 0, w, h), "YOU DIED\n\nB" + level + "F  -  press SPACE", style);
        }
    }
}
