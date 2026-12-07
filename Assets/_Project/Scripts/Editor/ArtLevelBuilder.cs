using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

// Menú "No More Intruders > Crear Nivel 01 con arte".
// Usa el arte del equipo (ya cortado en Assets/_Project/Art) para crear:
// prefabs de invasores (con animación) y defensas, datos provisionales, oleadas y la escena Nivel01.
// Se puede volver a ejecutar: los prefabs se regeneran con el arte actual,
// pero los datos que ya existan (vida, costo, textos...) NO se sobrescriben.
public static class ArtLevelBuilder
{
    private const string Root = "Assets/_Project";
    private const string Art = Root + "/Art";
    private const string EnemyPrefabDir = Root + "/Prefabs/Invasores";
    private const string TowerPrefabDir = Root + "/Prefabs/Defensas";
    private const string OtherPrefabDir = Root + "/Prefabs/Otros";
    private const string DataDir = Root + "/Data/Nivel01";
    private const string TileDir = Art + "/Tiles";
    private const string ScenePath = Root + "/Scenes/Nivel01.unity";

    private const string TowerSheet = Art + "/Defensas/Defensas.png";
    private const string UiSheet = Art + "/UI/Otros.png";
    private const string GroundSheet = Art + "/Fondos/Tile fondo.png";
    private const string PathRuleTile = TileDir + "/Tilesetter/Sets/Tilemap1/Tilemap1_rules_0.asset";
    private const string PathFallbackSprite = Art + "/Fondos/Base tilemap.png";

    // Datos provisionales de cada invasor. Los nombres son los patógenos reales;
    // las estadísticas las debe definir el equipo (se editan en Data/Nivel01).
    private struct EnemyDef
    {
        public string file, sheet, prefix, displayName;
        public float health, speed;
        public int damage, reward;
    }

    private static readonly EnemyDef[] Enemies =
    {
        new EnemyDef { file = "Estreptococo", sheet = "Segmentos estreptococo.png", prefix = "Estreptococo_0_", displayName = "Streptococcus", health = 6, speed = 1.8f, damage = 1, reward = 4 },
        new EnemyDef { file = "Aeruginosa", sheet = "Areuginosa.png", prefix = "Aeruginosa_0_", displayName = "Pseudomonas aeruginosa", health = 12, speed = 1.4f, damage = 1, reward = 6 },
        new EnemyDef { file = "Ebola", sheet = "Ebola.png", prefix = "Ebola_0_", displayName = "Virus del ébola", health = 9, speed = 2.1f, damage = 2, reward = 6 },
        new EnemyDef { file = "Neumococo", sheet = "Neumonia.png", prefix = "Neumococo_0_", displayName = "Streptococcus pneumoniae (neumococo)", health = 30, speed = 0.9f, damage = 2, reward = 10 },
        new EnemyDef { file = "Prion", sheet = "Prion.png", prefix = "Prion_0_", displayName = "Prión", health = 60, speed = 0.6f, damage = 3, reward = 15 },
    };

    // Datos provisionales de las 5 defensas (sin nombres reales todavía).
    private static readonly int[] TowerCost = { 20, 30, 40, 55, 70 };
    private static readonly float[] TowerRange = { 2.5f, 3f, 2f, 3.5f, 4.5f };
    private static readonly float[] TowerRate = { 1.5f, 1f, 3f, 0.7f, 0.4f };
    private static readonly float[] TowerDamage = { 3f, 5f, 2f, 9f, 20f };

    [MenuItem("No More Intruders/Crear Nivel 01 con arte")]
    public static void Build()
    {
        if (!UnityEditor.SceneManagement.EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        foreach (string dir in new[] { EnemyPrefabDir, TowerPrefabDir, OtherPrefabDir, DataDir, TileDir, Root + "/Scenes" })
            TestLevelBuilder.EnsureFolder(dir);

        // 1. Tiles: fondo rosa (2 variantes) para construir, Rule Tile del equipo para el camino.
        Dictionary<string, Sprite> groundSprites = TestLevelBuilder.LoadSprites(GroundSheet);
        var groundTilePaths = new List<string>();
        foreach (string name in new[] { "Fondo_0", "Fondo_1" })
        {
            string path = TileDir + "/" + name + ".asset";
            Tile t = TestLevelBuilder.LoadOrCreate(path, () => ScriptableObject.CreateInstance<Tile>());
            t.sprite = TestLevelBuilder.Get(groundSprites, name);
            EditorUtility.SetDirty(t);
            groundTilePaths.Add(path);
        }

        string pathTilePath = PathRuleTile;
        if (AssetDatabase.LoadAssetAtPath<TileBase>(PathRuleTile) == null)
        {
            // Si no está el Rule Tile, usamos el tile rojo liso como respaldo.
            Debug.LogWarning("No se encontró el Rule Tile en " + PathRuleTile + ". Se usa el tile liso.");
            pathTilePath = TileDir + "/Camino_Liso.asset";
            Tile t = TestLevelBuilder.LoadOrCreate(pathTilePath, () => ScriptableObject.CreateInstance<Tile>());
            t.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(PathFallbackSprite);
            EditorUtility.SetDirty(t);
        }

        // 2. Proyectil
        Dictionary<string, Sprite> ui = TestLevelBuilder.LoadSprites(UiSheet);
        GameObject projectile = SavePrefab(OtherPrefabDir + "/Proyectil.prefab", "Proyectil",
            TestLevelBuilder.Get(ui, "Proyectil_1"), 20, go => go.AddComponent<Projectile>());

        // 3. Invasores
        var enemyData = new List<EnemyData>();
        foreach (EnemyDef def in Enemies)
        {
            Sprite[] frames = FramesWithPrefix(Art + "/Enemigos/" + def.sheet, def.prefix);
            GameObject prefab = SavePrefab(EnemyPrefabDir + "/" + def.file + ".prefab", def.file, frames.Length > 0 ? frames[0] : null, 10, go =>
            {
                go.AddComponent<Enemy>(); // agrega EnemyMovement solo (RequireComponent)
                var anim = go.AddComponent<SpriteAnimator>();
                anim.frames = frames;
                anim.fps = 6f;
            });

            EnemyDef d = def; // copia para usarla dentro de la función de abajo
            EnemyData data = TestLevelBuilder.LoadOrCreate(DataDir + "/Invasor_" + def.file + ".asset", () =>
            {
                var e = ScriptableObject.CreateInstance<EnemyData>();
                e.displayName = d.displayName;
                e.maxHealth = d.health; e.speed = d.speed; e.damageToBody = d.damage; e.energyReward = d.reward;
                return e;
            });
            data.prefab = prefab;
            EditorUtility.SetDirty(data);
            enemyData.Add(data);
        }

        // 4. Defensas
        Dictionary<string, Sprite> towerSprites = TestLevelBuilder.LoadSprites(TowerSheet);
        var towerPaths = new List<string>();
        for (int i = 0; i < 5; i++)
        {
            Sprite sprite = TestLevelBuilder.Get(towerSprites, "Defensas_" + i);
            GameObject prefab = SavePrefab(TowerPrefabDir + "/Defensa_" + (i + 1) + ".prefab", "Defensa_" + (i + 1), sprite, 5,
                go => go.AddComponent<Tower>());

            int n = i; // copia para la función de abajo
            string path = DataDir + "/Defensa_" + (i + 1) + ".asset";
            TowerData data = TestLevelBuilder.LoadOrCreate(path, () =>
            {
                var t = ScriptableObject.CreateInstance<TowerData>();
                t.displayName = "Defensa " + (n + 1);
                t.cost = TowerCost[n]; t.range = TowerRange[n]; t.fireRate = TowerRate[n]; t.damage = TowerDamage[n];
                t.projectileSpeed = 8f;
                t.cardTitle = "Defensa " + (n + 1) + " (texto provisional)";
                t.cardText = "Aquí va una explicación breve y correcta de qué hace esta célula o mecanismo en el cuerpo humano.";
                return t;
            });
            data.prefab = prefab;
            data.icon = sprite;
            data.projectilePrefab = projectile;
            EditorUtility.SetDirty(data);
            towerPaths.Add(path);
        }

        // 5. Oleadas (cada una más difícil) y el nivel
        EnemyData strep = enemyData[0], aer = enemyData[1], ebola = enemyData[2], neumo = enemyData[3], prion = enemyData[4];
        var waves = new List<WaveData>
        {
            Wave(1, G(strep, 8, 0.9f)),
            Wave(2, G(strep, 6, 0.7f), G(aer, 5, 1f, 1.5f)),
            Wave(3, G(aer, 8, 0.8f), G(ebola, 6, 0.6f, 1f)),
            Wave(4, G(ebola, 8, 0.5f), G(neumo, 4, 1.5f, 1.5f), G(strep, 10, 0.3f, 1f)),
            Wave(5, G(neumo, 6, 1.2f), G(ebola, 10, 0.4f, 1f), G(prion, 3, 3f, 2f)),
        };
        LevelData level = TestLevelBuilder.LoadOrCreate(DataDir + "/Nivel01.asset", () =>
        {
            var l = ScriptableObject.CreateInstance<LevelData>();
            l.displayName = "Nivel 1: vaso sanguíneo";
            l.startingEnergy = 120; l.bodyHealth = 20;
            l.waves = waves;
            return l;
        });
        EditorUtility.SetDirty(level);
        AssetDatabase.SaveAssets();

        // 6. Escena
        TestLevelBuilder.BuildScene(new TestLevelBuilder.SceneSpec
        {
            scenePath = ScenePath,
            levelPath = DataDir + "/Nivel01.asset",
            towerPaths = towerPaths.ToArray(),
            groundTilePaths = groundTilePaths.ToArray(),
            pathTilePath = pathTilePath,
            uiSheetPath = UiSheet,
        });
        TestLevelBuilder.AskToAddSceneToBuild(ScenePath);
    }

    // ---------- Ayudantes ----------

    // Sprites de una hoja cuyo nombre empieza con el prefijo, ordenados por nombre (cuadro 0, 1, 2...).
    private static Sprite[] FramesWithPrefix(string sheetPath, string prefix)
    {
        var list = new List<Sprite>();
        foreach (var pair in TestLevelBuilder.LoadSprites(sheetPath))
            if (pair.Key.StartsWith(prefix)) list.Add(pair.Value);
        list.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
        if (list.Count == 0) Debug.LogError("No hay cuadros '" + prefix + "*' en " + sheetPath);
        return list.ToArray();
    }

    // Crea (o reemplaza) un prefab con un SpriteRenderer y los componentes indicados.
    // Al reemplazarlo se conserva su GUID, así que las referencias desde los datos no se rompen.
    private static GameObject SavePrefab(string path, string name, Sprite sprite, int sortingOrder, System.Action<GameObject> setup)
    {
        var go = new GameObject(name);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = sortingOrder;
        setup(go);
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, path);
        Object.DestroyImmediate(go);
        return prefab;
    }

    private static WaveData.EnemyGroup G(EnemyData enemy, int count, float interval, float delayBefore = 0f)
        => new WaveData.EnemyGroup { enemy = enemy, count = count, spawnInterval = interval, delayBefore = delayBefore };

    private static WaveData Wave(int number, params WaveData.EnemyGroup[] groups)
        => TestLevelBuilder.LoadOrCreate(DataDir + "/Oleada_" + number + ".asset", () =>
        {
            var w = ScriptableObject.CreateInstance<WaveData>();
            w.groups = new List<WaveData.EnemyGroup>(groups);
            return w;
        });
}
