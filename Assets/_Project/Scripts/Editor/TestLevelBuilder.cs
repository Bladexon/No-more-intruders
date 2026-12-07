using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

// Herramienta del editor: menú "No More Intruders > Crear nivel de prueba".
// Arma en un clic un nivel jugable con cuadros de colores (placeholders):
// sprites, tiles, prefabs, datos (ScriptableObjects), la escena y la interfaz.
// Sirve para probar los sistemas sin esperar el arte, y como ejemplo de cómo se conecta todo.
// Los datos que ya existan NO se sobrescriben, así que se puede volver a ejecutar sin perder cambios.
public static class TestLevelBuilder
{
    private const string Root = "Assets/_Project";
    private const string ArtDir = Root + "/Art/Placeholders";
    private const string TileDir = Root + "/Art/Placeholders/Tiles";
    private const string PrefabDir = Root + "/Prefabs/Placeholders";
    private const string DataDir = Root + "/Data/Prueba";
    private const string ScenePath = Root + "/Scenes/Prueba_Generada.unity";

    private const int Px = PixelArtImportSettings.PixelsPerUnit; // 32 px por casilla

    // Mapa de 20 × 11 casillas: con 32 px por casilla cabe en 640 × 360 (resolución de referencia).
    private const int MapWidth = 20;
    private const int MapHeight = 11;

    // Esquinas del camino en coordenadas de casilla. El camino va en línea recta entre ellas.
    private static readonly Vector2Int[] PathCorners =
    {
        new Vector2Int(0, 8), new Vector2Int(5, 8), new Vector2Int(5, 2), new Vector2Int(10, 2),
        new Vector2Int(10, 8), new Vector2Int(15, 8), new Vector2Int(15, 4), new Vector2Int(19, 4),
    };

    private enum Shape { Square, Circle, Tile }

    [MenuItem("No More Intruders/Crear nivel de prueba")]
    public static void Build()
    {
        // Si hay una escena con cambios sin guardar, preguntamos antes de cerrarla.
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        foreach (string dir in new[] { ArtDir, TileDir, PrefabDir, DataDir, Root + "/Scenes" })
            EnsureFolder(dir);

        // 1. Sprites de colores
        Sprite groundSprite = CreateSprite("Suelo", Shape.Tile, new Color32(214, 120, 130, 255), new Color32(190, 95, 108, 255));
        Sprite pathSprite = CreateSprite("Camino", Shape.Tile, new Color32(110, 20, 30, 255), new Color32(95, 15, 25, 255));
        Sprite enemyFastSprite = CreateSprite("InvasorRapido", Shape.Circle, new Color32(120, 220, 90, 255), default, 9);
        Sprite enemyTankSprite = CreateSprite("InvasorResistente", Shape.Circle, new Color32(170, 90, 220, 255), default, 13);
        Sprite towerASprite = CreateSprite("DefensaA", Shape.Square, new Color32(80, 140, 255, 255), default, 12);
        Sprite towerBSprite = CreateSprite("DefensaB", Shape.Square, new Color32(255, 210, 70, 255), default, 12);
        Sprite projectileSprite = CreateSprite("Proyectil", Shape.Circle, Color.white, default, 3);

        // 2. Tiles para el Tilemap
        Tile groundTile = LoadOrCreate(TileDir + "/Suelo.asset", () => ScriptableObject.CreateInstance<Tile>());
        groundTile.sprite = groundSprite;
        Tile pathTile = LoadOrCreate(TileDir + "/Camino.asset", () => ScriptableObject.CreateInstance<Tile>());
        pathTile.sprite = pathSprite;
        EditorUtility.SetDirty(groundTile);
        EditorUtility.SetDirty(pathTile);

        // 3. Prefabs
        GameObject projectilePrefab = CreatePrefab("Proyectil", projectileSprite, 20, go => go.AddComponent<Projectile>());
        GameObject enemyFastPrefab = CreatePrefab("InvasorRapido", enemyFastSprite, 10, go => go.AddComponent<Enemy>());
        GameObject enemyTankPrefab = CreatePrefab("InvasorResistente", enemyTankSprite, 10, go => go.AddComponent<Enemy>());
        GameObject towerAPrefab = CreatePrefab("DefensaA", towerASprite, 5, go => go.AddComponent<Tower>());
        GameObject towerBPrefab = CreatePrefab("DefensaB", towerBSprite, 5, go => go.AddComponent<Tower>());

        // 4. Datos (valores provisionales; el equipo los ajusta en el Inspector)
        EnemyData fast = LoadOrCreate(DataDir + "/Invasor_Rapido.asset", () =>
        {
            var d = ScriptableObject.CreateInstance<EnemyData>();
            d.displayName = "Invasor rápido (prueba)";
            d.maxHealth = 10; d.speed = 1.6f; d.damageToBody = 1; d.energyReward = 5;
            return d;
        });
        fast.prefab = enemyFastPrefab;

        EnemyData tank = LoadOrCreate(DataDir + "/Invasor_Resistente.asset", () =>
        {
            var d = ScriptableObject.CreateInstance<EnemyData>();
            d.displayName = "Invasor resistente (prueba)";
            d.maxHealth = 35; d.speed = 0.8f; d.damageToBody = 3; d.energyReward = 12;
            return d;
        });
        tank.prefab = enemyTankPrefab;

        TowerData towerA = LoadOrCreate(DataDir + "/Defensa_A.asset", () =>
        {
            var d = ScriptableObject.CreateInstance<TowerData>();
            d.displayName = "Defensa A";
            d.cost = 20; d.range = 2.5f; d.fireRate = 1.5f; d.damage = 3; d.projectileSpeed = 8;
            d.cardTitle = "Defensa A (texto provisional)";
            d.cardText = "Aquí va una explicación breve y correcta de qué hace esta célula o mecanismo en el cuerpo humano.";
            return d;
        });
        towerA.prefab = towerAPrefab;
        towerA.icon = towerASprite;
        towerA.projectilePrefab = projectilePrefab;

        TowerData towerB = LoadOrCreate(DataDir + "/Defensa_B.asset", () =>
        {
            var d = ScriptableObject.CreateInstance<TowerData>();
            d.displayName = "Defensa B";
            d.cost = 45; d.range = 3.5f; d.fireRate = 0.5f; d.damage = 14; d.projectileSpeed = 6;
            d.cardTitle = "Defensa B (texto provisional)";
            d.cardText = "Aquí va una explicación breve y correcta de qué hace esta célula o mecanismo en el cuerpo humano.";
            return d;
        });
        towerB.prefab = towerBPrefab;
        towerB.icon = towerBSprite;
        towerB.projectilePrefab = projectilePrefab;

        WaveData wave1 = LoadOrCreate(DataDir + "/Oleada_1.asset", () =>
            MakeWave(new WaveData.EnemyGroup { enemy = fast, count = 6, spawnInterval = 1f }));
        WaveData wave2 = LoadOrCreate(DataDir + "/Oleada_2.asset", () =>
            MakeWave(new WaveData.EnemyGroup { enemy = fast, count = 8, spawnInterval = 0.7f },
                     new WaveData.EnemyGroup { enemy = tank, count = 2, spawnInterval = 2f, delayBefore = 2f }));
        WaveData wave3 = LoadOrCreate(DataDir + "/Oleada_3.asset", () =>
            MakeWave(new WaveData.EnemyGroup { enemy = fast, count = 12, spawnInterval = 0.5f },
                     new WaveData.EnemyGroup { enemy = tank, count = 5, spawnInterval = 1.2f, delayBefore = 1f }));

        LevelData level = LoadOrCreate(DataDir + "/Nivel_Prueba.asset", () =>
        {
            var d = ScriptableObject.CreateInstance<LevelData>();
            d.displayName = "Nivel de prueba";
            d.startingEnergy = 100; d.bodyHealth = 20;
            d.waves = new List<WaveData> { wave1, wave2, wave3 };
            return d;
        });

        foreach (Object o in new Object[] { fast, tank, towerA, towerB, level }) EditorUtility.SetDirty(o);
        AssetDatabase.SaveAssets();

        // 5. Escena
        BuildScene(new SceneSpec
        {
            scenePath = ScenePath,
            levelPath = DataDir + "/Nivel_Prueba.asset",
            towerPaths = new[] { DataDir + "/Defensa_A.asset", DataDir + "/Defensa_B.asset" },
            groundTilePaths = new[] { TileDir + "/Suelo.asset" },
            pathTilePath = TileDir + "/Camino.asset",
        });
        AskToAddSceneToBuild(ScenePath);
    }

    // Lo que necesita BuildScene. Son rutas (no referencias) porque al crear la escena nueva
    // Unity descarga de memoria los assets que nadie usa y las referencias quedarían vacías.
    public class SceneSpec
    {
        public string scenePath;
        public string levelPath;
        public string[] towerPaths;
        public string[] groundTilePaths;   // si hay varios, se alternan para dar variedad
        public string pathTilePath;        // puede ser un Tile normal o un Rule Tile
        public string uiSheetPath;         // opcional: hoja con los sprites de botones (Otros.png)
        public Color backgroundColor = new Color32(40, 10, 15, 255);
    }

    public static void AskToAddSceneToBuild(string scenePath)
    {
        if (EditorUtility.DisplayDialog("Escena creada",
                "Escena guardada en " + scenePath + ".\n\n¿Agregarla a la lista de escenas del Build Profile? " +
                "Hace falta para que funcione el botón Reintentar.", "Sí, agregar", "No"))
        {
            AddSceneToBuild(scenePath);
        }
    }

    // ---------- Escena ----------

    public static void BuildScene(SceneSpec spec)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        // Al crear una escena nueva, Unity descarga de memoria los assets que nadie usa,
        // y las referencias que teníamos quedan vacías. Por eso los cargamos desde disco aquí.
        LevelData level = AssetDatabase.LoadAssetAtPath<LevelData>(spec.levelPath);
        var towers = new List<TowerData>();
        foreach (string t in spec.towerPaths) towers.Add(AssetDatabase.LoadAssetAtPath<TowerData>(t));
        var groundTiles = new List<TileBase>();
        foreach (string g in spec.groundTilePaths) groundTiles.Add(AssetDatabase.LoadAssetAtPath<TileBase>(g));
        TileBase pathTile = AssetDatabase.LoadAssetAtPath<TileBase>(spec.pathTilePath);
        Dictionary<string, Sprite> ui = spec.uiSheetPath != null ? LoadSprites(spec.uiSheetPath) : null;
        if (level == null || towers.Contains(null) || groundTiles.Contains(null) || pathTile == null)
            Debug.LogError("BuildScene: no se encontró algún asset (nivel, defensas o tiles). Revisa las rutas.");

        // Cámara ortográfica centrada en el mapa, con Pixel Perfect Camera.
        var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
        camGo.transform.position = new Vector3(MapWidth / 2f, MapHeight / 2f, -10f);
        var cam = camGo.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = MapHeight / 2f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = spec.backgroundColor;
        var ppc = camGo.AddComponent<PixelPerfectCamera>();
        ppc.assetsPPU = Px;
        ppc.refResolutionX = 640;
        ppc.refResolutionY = 360;

        // Luz global 2D: con el Renderer 2D de URP los sprites "Lit" necesitan luz para verse.
        var lightGo = new GameObject("Global Light 2D");
        var light = lightGo.AddComponent<Light2D>();
        var lightSo = new SerializedObject(light);
        SerializedProperty lightType = lightSo.FindProperty("m_LightType");
        if (lightType != null)
        {
            lightType.intValue = (int)Light2D.LightType.Global;
            lightSo.ApplyModifiedPropertiesWithoutUndo();
        }

        // Grid con dos Tilemaps: "Construible" (todo el tejido) y "Camino" encima.
        var gridGo = new GameObject("Grid");
        gridGo.AddComponent<Grid>(); // casillas de 1 × 1 unidad = 32 × 32 px
        Tilemap ground = CreateTilemap(gridGo.transform, "Construible", 0);
        Tilemap path = CreateTilemap(gridGo.transform, "Camino", 1);
        for (int x = 0; x < MapWidth; x++)
            for (int y = 0; y < MapHeight; y++)
                ground.SetTile(new Vector3Int(x, y, 0), groundTiles[(x * 7 + y * 13) % groundTiles.Count]);
        for (int i = 1; i < PathCorners.Length; i++)
            PaintLine(path, pathTile, PathCorners[i - 1], PathCorners[i]);
        Debug.Log($"Escena: {ground.GetUsedTilesCount()} tipo(s) de tile en Construible, {path.GetUsedTilesCount()} en Camino.");

        var grid = gridGo.AddComponent<GridPlacement>();
        Set(grid, "buildableTilemap", ground);
        Set(grid, "pathTilemap", path);

        // Waypoints: entran por fuera de la pantalla a la izquierda y salen por la derecha.
        var pathGo = new GameObject("CaminoInvasores");
        var enemyPath = pathGo.AddComponent<EnemyPath>();
        var points = new List<Vector2> { new Vector2(PathCorners[0].x - 1, PathCorners[0].y) };
        foreach (Vector2Int c in PathCorners) points.Add(c);
        Vector2Int last = PathCorners[PathCorners.Length - 1];
        points.Add(new Vector2(last.x + 2, last.y));
        for (int i = 0; i < points.Count; i++)
        {
            var wp = new GameObject("Waypoint_" + i);
            wp.transform.SetParent(pathGo.transform);
            wp.transform.position = new Vector3(points[i].x + 0.5f, points[i].y + 0.5f, 0f); // centro de la casilla
        }

        // Sistemas
        var spawnerGo = new GameObject("WaveSpawner");
        var spawner = spawnerGo.AddComponent<WaveSpawner>();
        Set(spawner, "path", enemyPath);

        var gmGo = new GameObject("GameManager");
        var gm = gmGo.AddComponent<GameManager>(); // agrega solo EnergyBank y BodyHealth (RequireComponent)
        Set(gm, "level", level);
        Set(gm, "spawner", spawner);

        var towersParent = new GameObject("Defensas").transform;

        var placementGo = new GameObject("Colocacion");
        var placer = placementGo.AddComponent<TowerPlacer>();
        Set(placer, "grid", grid);
        Set(placer, "towersParent", towersParent);
        var input = placementGo.AddComponent<PointerInput>();
        Set(input, "worldCamera", cam);
        Set(input, "placer", placer);

        // Interfaz
        BuildUI(placer, towers, ui);

        var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, spec.scenePath);
    }

    private static void BuildUI(TowerPlacer placer, List<TowerData> towers, Dictionary<string, Sprite> ui)
    {
        var esGo = new GameObject("EventSystem");
        esGo.AddComponent<EventSystem>();
        esGo.AddComponent<InputSystemUIInputModule>(); // módulo de UI del Input System nuevo

        var canvasGo = new GameObject("Canvas");
        var canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; // se adapta a cualquier pantalla
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        canvasGo.AddComponent<GraphicRaycaster>();
        Transform root = canvasGo.transform;

        // HUD (arriba a la izquierda)
        var hudGo = NewUI("HUD", root, new Vector2(0, 1), new Vector2(0, 1), new Vector2(30, -20), new Vector2(500, 170), new Vector2(0, 1));
        var hud = hudGo.AddComponent<HUD>();
        Set(hud, "energyText", NewText("Energia", hudGo.transform, "Energía: 0", 44, new Vector2(0, 0), TextAnchor.UpperLeft, new Vector2(500, 55)));
        Set(hud, "healthText", NewText("Salud", hudGo.transform, "Salud: 0", 44, new Vector2(0, -55), TextAnchor.UpperLeft, new Vector2(500, 55)));
        Set(hud, "waveText", NewText("Oleada", hudGo.transform, "Oleada: 0", 44, new Vector2(0, -110), TextAnchor.UpperLeft, new Vector2(500, 55)));

        // Menú de defensas (abajo a la izquierda) y botón de oleada (abajo a la derecha)
        var menuGo = NewUI("MenuDefensas", root, new Vector2(0, 0), new Vector2(0, 0), new Vector2(30, 30), new Vector2(1200, 160), new Vector2(0, 0));
        var layout = menuGo.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 20;
        layout.childControlWidth = false; layout.childControlHeight = false;
        layout.childForceExpandWidth = false; layout.childForceExpandHeight = false;
        Button template;
        Button startWave;
        if (ui == null)
        {
            template = NewButton("BotonDefensa_Plantilla", menuGo.transform, "Defensa\n0", new Vector2(240, 160), 34);
            startWave = NewButton("BotonIniciarOleada", root, "Iniciar oleada", new Vector2(360, 140), 40);
        }
        else
        {
            // Con arte: fondo de botón del equipo, un hijo "Icono" con el dibujo de la defensa y el costo abajo.
            template = NewButton("BotonDefensa_Plantilla", menuGo.transform, "0", new Vector2(170, 170), 34);
            template.image.sprite = Get(ui, "Boton_Grande");
            var icon = NewUI("Icono", template.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 10), new Vector2(150, 150), new Vector2(0.5f, 0.5f));
            var iconImage = icon.AddComponent<Image>();
            iconImage.preserveAspect = true;
            iconImage.raycastTarget = false;
            Text cost = template.GetComponentInChildren<Text>();
            cost.alignment = TextAnchor.LowerCenter;
            cost.color = Color.white;
            cost.transform.SetAsLastSibling(); // el texto encima del icono

            startWave = NewButton("BotonIniciarOleada", root, "", new Vector2(170, 170), 34);
            startWave.image.sprite = Get(ui, "Boton_Play");
        }
        SetAnchors(startWave.GetComponent<RectTransform>(), new Vector2(1, 0), new Vector2(-30, 30), new Vector2(1, 0));

        var menu = menuGo.AddComponent<TowerMenu>();
        Set(menu, "placer", placer);
        Set(menu, "buttonTemplate", template);
        Set(menu, "startWaveButton", startWave);
        var menuSo = new SerializedObject(menu);
        SerializedProperty list = menuSo.FindProperty("towers");
        list.arraySize = towers.Count;
        for (int i = 0; i < towers.Count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = towers[i];
        menuSo.ApplyModifiedPropertiesWithoutUndo();

        // Tarjeta educativa (centrada, encima de todo lo demás)
        var cardRoot = NewUI("TarjetaEducativa", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Vector2(0.5f, 0.5f));
        GameObject cardPanel = NewFullscreenPanel("Panel", cardRoot.transform, new Color(0, 0, 0, 0.6f));
        var box = NewUI("Caja", cardPanel.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1000, 640), new Vector2(0.5f, 0.5f));
        box.AddComponent<Image>().color = new Color32(245, 235, 225, 255);
        Text cardTitle = NewText("Titulo", box.transform, "Título", 56, new Vector2(0, -40), TextAnchor.UpperCenter, new Vector2(900, 80), Color.black, new Vector2(0.5f, 1));
        var cardImageGo = NewUI("Imagen", box.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -130), new Vector2(128, 128), new Vector2(0.5f, 1));
        Image cardImage = cardImageGo.AddComponent<Image>();
        cardImage.preserveAspect = true;
        Text cardBody = NewText("Texto", box.transform, "Texto", 38, new Vector2(0, -270), TextAnchor.UpperCenter, new Vector2(900, 220), Color.black, new Vector2(0.5f, 1));
        Button close = NewButton("BotonEntendido", box.transform, "Entendido", new Vector2(320, 110), 40);
        SetAnchors(close.GetComponent<RectTransform>(), new Vector2(0.5f, 0), new Vector2(0, 40), new Vector2(0.5f, 0));
        var card = cardRoot.AddComponent<EducationCard>();
        Set(card, "panel", cardPanel);
        Set(card, "titleText", cardTitle);
        Set(card, "bodyText", cardBody);
        Set(card, "image", cardImage);
        Set(card, "closeButton", close);
        Set(placer, "educationCard", card);

        // Pantalla de fin
        var endRoot = NewUI("PantallaFin", root, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Vector2(0.5f, 0.5f));
        GameObject endPanel = NewFullscreenPanel("Panel", endRoot.transform, new Color(0, 0, 0, 0.8f));
        Text endTitle = NewText("Titulo", endPanel.transform, "Fin", 110, new Vector2(0, 150), TextAnchor.MiddleCenter, new Vector2(1400, 150), Color.white, new Vector2(0.5f, 0.5f), true);
        Text endMsg = NewText("Mensaje", endPanel.transform, "Mensaje", 44, new Vector2(0, 20), TextAnchor.MiddleCenter, new Vector2(1400, 120), Color.white, new Vector2(0.5f, 0.5f), true);
        Button retry = NewButton("BotonReintentar", endPanel.transform, "Reintentar", new Vector2(360, 120), 44);
        SetAnchors(retry.GetComponent<RectTransform>(), new Vector2(0.5f, 0.5f), new Vector2(0, -150), new Vector2(0.5f, 0.5f));
        var end = endRoot.AddComponent<EndScreen>();
        Set(end, "panel", endPanel);
        Set(end, "titleText", endTitle);
        Set(end, "messageText", endMsg);
        Set(end, "retryButton", retry);
    }

    // ---------- Ayudantes de UI ----------

    // Todos los sprites de una hoja cortada, por nombre.
    public static Dictionary<string, Sprite> LoadSprites(string sheetPath)
    {
        var dict = new Dictionary<string, Sprite>();
        foreach (Object o in AssetDatabase.LoadAllAssetsAtPath(sheetPath))
            if (o is Sprite sp) dict[sp.name] = sp;
        if (dict.Count == 0) Debug.LogError("No hay sprites en " + sheetPath + " (¿está cortada en Sprite Mode = Multiple?)");
        return dict;
    }

    public static Sprite Get(Dictionary<string, Sprite> sprites, string name)
    {
        if (sprites.TryGetValue(name, out Sprite sp)) return sp;
        Debug.LogError("No se encontró el sprite '" + name + "'");
        return null;
    }

    private static Font DefaultFont => Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

    private static GameObject NewUI(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 anchoredPos, Vector2 size, Vector2 pivot)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = (RectTransform)go.transform;
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = pivot;
        rt.sizeDelta = size;
        rt.anchoredPosition = anchoredPos;
        return go;
    }

    private static void SetAnchors(RectTransform rt, Vector2 anchor, Vector2 anchoredPos, Vector2 pivot)
    {
        rt.anchorMin = rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.anchoredPosition = anchoredPos;
    }

    private static GameObject NewFullscreenPanel(string name, Transform parent, Color color)
    {
        GameObject go = NewUI(name, parent, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Vector2(0.5f, 0.5f));
        go.AddComponent<Image>().color = color; // la imagen bloquea los toques al mapa mientras está abierto
        return go;
    }

    private static Text NewText(string name, Transform parent, string content, int size, Vector2 pos,
        TextAnchor align, Vector2 box, Color? color = null, Vector2? anchor = null, bool center = false)
    {
        Vector2 a = anchor ?? new Vector2(0, 1);
        GameObject go = NewUI(name, parent, a, a, pos, box, center ? new Vector2(0.5f, 0.5f) : a);
        var t = go.AddComponent<Text>();
        t.font = DefaultFont;
        t.text = content;
        t.fontSize = size;
        t.alignment = align;
        t.color = color ?? Color.white;
        t.raycastTarget = false; // los textos no deben bloquear toques
        return t;
    }

    private static Button NewButton(string name, Transform parent, string label, Vector2 size, int fontSize)
    {
        GameObject go = NewUI(name, parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size, new Vector2(0.5f, 0.5f));
        go.AddComponent<Image>().color = Color.white;
        var b = go.AddComponent<Button>();
        Text t = NewText("Texto", go.transform, label, fontSize, Vector2.zero, TextAnchor.MiddleCenter, Vector2.zero, Color.black, Vector2.zero);
        var rt = t.rectTransform; // el texto ocupa todo el botón
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return b;
    }

    // ---------- Ayudantes de assets ----------

    private static Tilemap CreateTilemap(Transform grid, string name, int sortingOrder)
    {
        var go = new GameObject(name);
        go.transform.SetParent(grid, false);
        var tm = go.AddComponent<Tilemap>();
        go.AddComponent<TilemapRenderer>().sortingOrder = sortingOrder;
        return tm;
    }

    private static void PaintLine(Tilemap tm, TileBase tile, Vector2Int from, Vector2Int to)
    {
        Vector2Int step = new Vector2Int(System.Math.Sign(to.x - from.x), System.Math.Sign(to.y - from.y));
        Vector2Int c = from;
        tm.SetTile((Vector3Int)c, tile);
        while (c != to)
        {
            c += step;
            tm.SetTile((Vector3Int)c, tile);
        }
    }

    private static WaveData MakeWave(params WaveData.EnemyGroup[] groups)
    {
        var w = ScriptableObject.CreateInstance<WaveData>();
        w.groups = new List<WaveData.EnemyGroup>(groups);
        return w;
    }

    // Carga el asset si ya existe (para no borrar cambios del equipo) o lo crea.
    public static T LoadOrCreate<T>(string path, System.Func<T> create) where T : Object
    {
        T existing = AssetDatabase.LoadAssetAtPath<T>(path);
        if (existing != null) return existing;
        T created = create();
        AssetDatabase.CreateAsset(created, path);
        return created;
    }

    private static GameObject CreatePrefab(string name, Sprite sprite, int sortingOrder, System.Action<GameObject> addComponents)
    {
        string path = PrefabDir + "/" + name + ".prefab";
        GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (existing != null) return existing;

        var go = new GameObject(name);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = sortingOrder;
        addComponents(go);
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }

    // Dibuja un sprite de 32 × 32 px por código y lo guarda como PNG.
    // PixelArtImportSettings le aplica Point, sin compresión y PPU 32 al importarlo.
    private static Sprite CreateSprite(string name, Shape shape, Color32 main, Color32 border = default, int radius = 15)
    {
        string path = ArtDir + "/" + name + ".png";
        if (AssetDatabase.LoadAssetAtPath<Sprite>(path) == null)
        {
            var tex = new Texture2D(Px, Px, TextureFormat.RGBA32, false);
            var clear = new Color32(0, 0, 0, 0);
            var outline = new Color32((byte)(main.r / 2), (byte)(main.g / 2), (byte)(main.b / 2), 255);
            float center = (Px - 1) / 2f;
            for (int x = 0; x < Px; x++)
            for (int y = 0; y < Px; y++)
            {
                Color32 c = clear;
                switch (shape)
                {
                    case Shape.Tile:
                        bool edge = x == 0 || y == 0 || x == Px - 1 || y == Px - 1;
                        c = edge ? border : main;
                        break;
                    case Shape.Square:
                        float m = Mathf.Max(Mathf.Abs(x - center), Mathf.Abs(y - center));
                        if (m <= radius) c = m > radius - 2 ? outline : main;
                        break;
                    case Shape.Circle:
                        float d = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                        if (d <= radius) c = d > radius - 1.5f ? outline : main;
                        break;
                }
                tex.SetPixel(x, y, c);
            }
            System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        }
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    public static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, System.IO.Path.GetFileName(path));
    }

    // Asigna un campo [SerializeField] privado, como si lo arrastráramos en el Inspector.
    public static void Set(Object target, string field, Object value)
    {
        var so = new SerializedObject(target);
        SerializedProperty p = so.FindProperty(field);
        if (p == null)
        {
            Debug.LogError($"No existe el campo '{field}' en {target.GetType().Name}");
            return;
        }
        p.objectReferenceValue = value;
        so.ApplyModifiedPropertiesWithoutUndo();
    }

    public static void AddSceneToBuild(string path)
    {
        var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (scenes.Exists(s => s.path == path)) return;
        scenes.Add(new EditorBuildSettingsScene(path, true));
        EditorBuildSettings.scenes = scenes.ToArray();
    }
}
