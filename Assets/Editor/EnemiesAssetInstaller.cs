using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;

namespace LethalFactory.EditorTools
{
    /// <summary>
    /// Configures PolyHaven PBR materials, AnimatorControllers, standalone Prefabs,
    /// and installs the 4 rigged horror enemies (Coil-Head, Eyeless-Dog, Nutcracker, Thumper)
    /// cleanly onto Enemigo2..Enemigo5 in Assets/Scenes/SceneEnemies.unity.
    /// Auto-runs once on first domain reload when the new prefabs do not exist yet,
    /// and can be re-run anytime via Tools > LethalFactory > Install Enemies 2-5 into SceneEnemies.
    /// </summary>
    [InitializeOnLoad]
    public static class EnemiesAssetInstaller
    {
        private const string SceneEnemiesPath = "Assets/Scenes/SceneEnemies.unity";
        private const string MaterialsDir = "Assets/Art/Materials";
        private const string TexturesDir = "Assets/Art/Textures";
        private const string PolyHavenTexDir = "Assets/Art/Textures/PolyHaven";
        private const string AnimDir = "Assets/Art/Animations";
        private const string CharModelDir = "Assets/Art/Models/Characters";
        private const string PrefabsCharDir = "Assets/Prefabs/Characters";

        private struct EnemySpec
        {
            public string SceneObjectName;
            public string RigChildName;
            public string ModelBaseName;
            public string ControllerName;
            public string SpecialClipKeyword;
            public float ColliderHeight;
            public float ColliderRadius;
        }

        private static readonly EnemySpec[] Specs =
        {
            new EnemySpec
            {
                SceneObjectName = "Enemigo2",
                RigChildName = "CoilHeadRig",
                ModelBaseName = "Monster_CoilHead",
                ControllerName = "CoilHead_AnimatorController",
                SpecialClipKeyword = "Scare",
                ColliderHeight = 2.05f,
                ColliderRadius = 0.42f
            },
            new EnemySpec
            {
                SceneObjectName = "Enemigo3",
                RigChildName = "EyelessDogRig",
                ModelBaseName = "Monster_EyelessDog",
                ControllerName = "EyelessDog_AnimatorController",
                SpecialClipKeyword = "Roar",
                ColliderHeight = 1.50f,
                ColliderRadius = 0.65f
            },
            new EnemySpec
            {
                SceneObjectName = "Enemigo4",
                RigChildName = "NutcrackerRig",
                ModelBaseName = "Monster_Nutcracker",
                ControllerName = "Nutcracker_AnimatorController",
                SpecialClipKeyword = "ScanScare",
                ColliderHeight = 2.15f,
                ColliderRadius = 0.42f
            },
            new EnemySpec
            {
                SceneObjectName = "Enemigo5",
                RigChildName = "ThumperRig",
                ModelBaseName = "Monster_Thumper",
                ControllerName = "Thumper_AnimatorController",
                SpecialClipKeyword = "Roar",
                ColliderHeight = 1.30f,
                ColliderRadius = 0.68f
            }
        };

        private static bool _autoRunAttempted;

        static EnemiesAssetInstaller()
        {
            EditorApplication.delayCall += TryAutoInstallOnce;
        }

        private static void TryAutoInstallOnce()
        {
            if (_autoRunAttempted || EditorApplication.isPlayingOrWillChangePlaymode)
                return;
            _autoRunAttempted = true;

            // Already installed? Skip auto-run (user can still trigger manually from Tools menu).
            bool allPrefabsExist = Specs.All(s => File.Exists($"{PrefabsCharDir}/{s.ModelBaseName}.prefab"));
            if (allPrefabsExist)
                return;

            // Ensure all 4 new Blender FBXs have been imported by Unity first
            foreach (var s in Specs)
            {
                if (AssetDatabase.LoadAssetAtPath<GameObject>($"{CharModelDir}/{s.ModelBaseName}.fbx") == null)
                    return;
            }

            InstallAllEnemies();
        }

        [MenuItem("Tools/LethalFactory/Install Enemies 2-5 into SceneEnemies")]
        public static void InstallAllEnemies()
        {
            Debug.Log("[LethalFactory] Installing Enemies 2-5 (Coil-Head, Eyeless-Dog, Nutcracker, Thumper) with PolyHaven URP materials...");

            EnsureDir(MaterialsDir);
            EnsureDir(AnimDir);
            EnsureDir(PrefabsCharDir);

            // 1. Ensure PolyHaven Normal/MaskMaps & Character FBXs have postprocessor import settings applied
            EnsureImportSettings();

            // 2. Build all URP PBR Materials backed by PolyHaven textures
            var matMap = BuildEnemyMaterials();

            // 3. Build AnimatorControllers & standalone Prefabs for all 4 enemies
            var controllers = new Dictionary<string, AnimatorController>(StringComparer.OrdinalIgnoreCase);
            foreach (var spec in Specs)
            {
                var ctrl = BuildEnemyAnimatorController(spec);
                controllers[spec.ModelBaseName] = ctrl;
                BuildEnemyPrefab(spec, matMap, ctrl);
            }

            // 4. Attach rigged models cleanly onto Enemigo2..Enemigo5 in SceneEnemies.unity
            InstallModelsIntoSceneEnemies(matMap, controllers);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[LethalFactory] All 4 new enemy models, rigs, animations, URP materials, prefabs, and SceneEnemies bindings are ready!");
        }

        private static void EnsureDir(string dir)
        {
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
        }

        private static void EnsureImportSettings()
        {
            var toReimport = new List<string>();

            if (Directory.Exists(PolyHavenTexDir))
            {
                foreach (string file in Directory.GetFiles(PolyHavenTexDir, "*.png"))
                {
                    string p = file.Replace('\\', '/');
                    var ti = AssetImporter.GetAtPath(p) as TextureImporter;
                    if (ti == null) continue;
                    if (p.EndsWith("_Normal.png") && ti.textureType != TextureImporterType.NormalMap)
                        toReimport.Add(p);
                    else if (p.EndsWith("_MaskMap.png") && ti.sRGBTexture)
                        toReimport.Add(p);
                }
            }

            foreach (var spec in Specs)
            {
                string fbxPath = $"{CharModelDir}/{spec.ModelBaseName}.fbx";
                var mi = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
                if (mi == null) continue;
                if (mi.clipAnimations == null || mi.clipAnimations.Length == 0 ||
                    mi.clipAnimations.Any(c => c.name.Contains("|")))
                {
                    toReimport.Add(fbxPath);
                }
            }

            if (toReimport.Count > 0)
            {
                AssetDatabase.StartAssetEditing();
                try
                {
                    foreach (string p in toReimport)
                        AssetDatabase.ImportAsset(p, ImportAssetOptions.ForceUpdate);
                }
                finally
                {
                    AssetDatabase.StopAssetEditing();
                }
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            }
        }

        // =====================================================================
        // POLYHAVEN-BACKED URP PBR MATERIALS
        // =====================================================================
        private static Dictionary<string, Material> BuildEnemyMaterials()
        {
            var d = new Dictionary<string, Material>(StringComparer.OrdinalIgnoreCase);

            // Enemy 2: Coil-Head
            d["Mat_CoilPlaster"] = CreatePhLit("Mat_CoilPlaster", new Color(0.84f, 0.78f, 0.70f), "cracked_concrete_wall", 0.02f, 0.36f, 1.25f);
            d["Mat_CoilRust"]    = CreatePhLit("Mat_CoilRust",    new Color(0.75f, 0.45f, 0.28f), "rust_coarse_01",        0.78f, 0.55f, 1.30f);
            d["Mat_CoilDamage"]  = CreatePhLit("Mat_CoilDamage",  new Color(0.32f, 0.06f, 0.05f), "leather_red_02",        0.08f, 0.30f, 1.20f);
            d["Mat_CoilVoid"]    = CreatePhLit("Mat_CoilVoid",    new Color(0.01f, 0.01f, 0.012f), null,                   0.00f, 0.05f, 1.00f);
            d["Mat_CoilJoint"]   = CreatePhLit("Mat_CoilJoint",   new Color(0.38f, 0.32f, 0.26f), "metal_plate",           0.42f, 0.48f, 1.00f);

            // Enemy 3: Eyeless-Dog
            d["Mat_DogHide"]     = CreatePhLit("Mat_DogHide",     new Color(0.46f, 0.34f, 0.28f), "brown_leather",         0.04f, 0.34f, 1.25f);
            d["Mat_DogRidge"]    = CreatePhLit("Mat_DogRidge",    new Color(0.14f, 0.12f, 0.13f), "bark_brown_01",         0.05f, 0.20f, 1.45f);
            d["Mat_DogGums"]     = CreatePhLit("Mat_DogGums",     new Color(0.62f, 0.09f, 0.08f), "leather_red_02",        0.02f, 0.68f, 1.00f);
            d["Mat_DogFang"]     = CreateCustomLit("Mat_DogFang", new Color(0.95f, 0.90f, 0.78f), "RamBone",               0.04f, 0.62f, 0.90f);
            d["Mat_DogClaw"]     = CreatePhLit("Mat_DogClaw",     new Color(0.14f, 0.12f, 0.10f), "bark_brown_01",         0.08f, 0.55f, 0.85f);

            // Enemy 4: Nutcracker
            d["Mat_NutWood"]     = CreatePhLit("Mat_NutWood",     new Color(0.90f, 0.74f, 0.56f), "american_walnut_veneer",0.02f, 0.52f, 1.05f);
            d["Mat_NutCoatRed"]  = CreatePhLit("Mat_NutCoatRed",  new Color(0.75f, 0.10f, 0.10f), "leather_red_02",        0.05f, 0.42f, 1.15f);
            d["Mat_NutBlack"]    = CreatePhLit("Mat_NutBlack",    new Color(0.12f, 0.12f, 0.14f), "brown_leather",         0.16f, 0.64f, 0.90f);
            d["Mat_NutBrass"]    = CreatePhLit("Mat_NutBrass",    new Color(0.88f, 0.68f, 0.22f), "metal_plate",           0.88f, 0.72f, 0.85f);
            d["Mat_NutCream"]    = CreatePhLit("Mat_NutCream",    new Color(0.88f, 0.84f, 0.76f), "cracked_concrete_wall", 0.02f, 0.35f, 0.75f);
            d["Mat_ShotgunMetal"]= CreatePhLit("Mat_ShotgunMetal",new Color(0.32f, 0.34f, 0.38f), "metal_plate",           0.90f, 0.68f, 1.05f);
            d["Mat_ShotgunWood"] = CreatePhLit("Mat_ShotgunWood", new Color(0.55f, 0.34f, 0.20f), "american_walnut_veneer",0.02f, 0.56f, 1.00f);
            d["Mat_NutEyeGlow"]  = CreateEmissive("Mat_NutEyeGlow", new Color(1.0f, 0.14f, 0.06f), new Color(1.0f, 0.16f, 0.05f) * 5.2f, 0.88f);

            // Enemy 5: Thumper
            d["Mat_ThumperSkin"]  = CreatePhLit("Mat_ThumperSkin",  new Color(0.68f, 0.62f, 0.60f), "brown_leather",         0.04f, 0.44f, 1.15f);
            d["Mat_ThumperBelly"] = CreatePhLit("Mat_ThumperBelly", new Color(0.84f, 0.76f, 0.72f), "cracked_concrete_wall", 0.02f, 0.48f, 0.85f);
            d["Mat_ThumperFlesh"] = CreatePhLit("Mat_ThumperFlesh", new Color(0.64f, 0.09f, 0.09f), "leather_red_02",        0.04f, 0.72f, 1.10f);
            d["Mat_ThumperTooth"] = CreateCustomLit("Mat_ThumperTooth", new Color(0.96f, 0.92f, 0.84f), "RamBone",           0.04f, 0.70f, 0.80f);
            d["Mat_ThumperEye"]   = CreatePhLit("Mat_ThumperEye",   new Color(0.012f, 0.012f, 0.016f), null,                 0.12f, 0.94f, 1.00f);
            d["Mat_ThumperClaw"]  = CreatePhLit("Mat_ThumperClaw",  new Color(0.24f, 0.18f, 0.15f), "bark_brown_01",         0.08f, 0.58f, 0.90f);

            return d;
        }

        private static Material LoadOrCreateMat(string name)
        {
            string path = $"{MaterialsDir}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            Shader s = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            if (mat == null)
            {
                mat = new Material(s);
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                mat.shader = s;
            }
            return mat;
        }

        private static Material CreatePhLit(string name, Color tint, string phId, float metallic, float smoothness, float normalScale)
        {
            return ApplyTexLit(LoadOrCreateMat(name), tint, string.IsNullOrEmpty(phId) ? null : $"{PolyHavenTexDir}/{phId}", metallic, smoothness, normalScale);
        }

        private static Material CreateCustomLit(string name, Color tint, string prefix, float metallic, float smoothness, float normalScale)
        {
            return ApplyTexLit(LoadOrCreateMat(name), tint, string.IsNullOrEmpty(prefix) ? null : $"{TexturesDir}/{prefix}", metallic, smoothness, normalScale);
        }

        private static Material ApplyTexLit(Material mat, Color tint, string pathPrefix, float metallic, float smoothness, float normalScale)
        {
            mat.SetColor("_BaseColor", tint);
            mat.SetFloat("_Metallic", metallic);
            mat.SetFloat("_Smoothness", smoothness);
            mat.SetFloat("_Surface", 0f);
            mat.DisableKeyword("_EMISSION");

            if (!string.IsNullOrEmpty(pathPrefix))
            {
                var alb = AssetDatabase.LoadAssetAtPath<Texture2D>($"{pathPrefix}_Albedo.png");
                var nrm = AssetDatabase.LoadAssetAtPath<Texture2D>($"{pathPrefix}_Normal.png");
                var msk = AssetDatabase.LoadAssetAtPath<Texture2D>($"{pathPrefix}_MaskMap.png");

                if (alb != null) mat.SetTexture("_BaseMap", alb);
                if (nrm != null)
                {
                    mat.SetTexture("_BumpMap", nrm);
                    mat.SetFloat("_BumpScale", normalScale);
                    mat.EnableKeyword("_NORMALMAP");
                }
                if (msk != null)
                {
                    mat.SetTexture("_MetallicGlossMap", msk);
                    mat.EnableKeyword("_METALLICSPECGLOSSMAP");
                }
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static Material CreateEmissive(string name, Color baseColor, Color emissionHdr, float smoothness)
        {
            var mat = LoadOrCreateMat(name);
            mat.SetColor("_BaseColor", baseColor);
            mat.SetFloat("_Metallic", 0f);
            mat.SetFloat("_Smoothness", smoothness);
            mat.EnableKeyword("_EMISSION");
            mat.SetColor("_EmissionColor", emissionHdr);
            mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        private static void RemapMaterials(GameObject root, Dictionary<string, Material> matMap)
        {
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                var shared = r.sharedMaterials;
                bool changed = false;
                for (int i = 0; i < shared.Length; i++)
                {
                    if (shared[i] == null) continue;
                    string raw = shared[i].name;
                    int dot = raw.IndexOf('.');
                    string clean = (dot > 0 ? raw.Substring(0, dot) : raw).Replace(" (Instance)", "").Trim();
                    if (matMap.TryGetValue(clean, out var replacement))
                    {
                        shared[i] = replacement;
                        changed = true;
                    }
                }
                if (changed) r.sharedMaterials = shared;
            }
        }

        // =====================================================================
        // ANIMATOR CONTROLLERS (Idle / Patrol / Chase / Special Scare + AI Aliases!)
        // =====================================================================
        private static Dictionary<string, AnimationClip> LoadClips(string fbxPath)
        {
            var clips = new Dictionary<string, AnimationClip>(StringComparer.OrdinalIgnoreCase);
            foreach (var obj in AssetDatabase.LoadAllAssetsAtPath(fbxPath))
            {
                if (obj is AnimationClip clip && !clip.name.StartsWith("__preview__"))
                    clips[clip.name] = clip;
            }
            return clips;
        }

        private static AnimationClip FindClip(Dictionary<string, AnimationClip> clips, string keyword)
        {
            foreach (var kv in clips)
            {
                if (kv.Key.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                    return kv.Value;
            }
            return clips.Values.FirstOrDefault();
        }

        private static AnimatorController BuildEnemyAnimatorController(EnemySpec spec)
        {
            string ctrlPath = $"{AnimDir}/{spec.ControllerName}.controller";
            if (File.Exists(ctrlPath)) AssetDatabase.DeleteAsset(ctrlPath);

            var ctrl = AnimatorController.CreateAnimatorControllerAtPath(ctrlPath);
            // Primary standardized parameters (same pattern as Enemigo1 / Monster_RamStalker!)
            ctrl.AddParameter("Speed", AnimatorControllerParameterType.Float);
            ctrl.AddParameter("IsChasing", AnimatorControllerParameterType.Bool);
            ctrl.AddParameter("Special", AnimatorControllerParameterType.Trigger);
            // Optional compatibility triggers matching commented AI state hooks
            ctrl.AddParameter("isRoaring", AnimatorControllerParameterType.Trigger);
            ctrl.AddParameter("isScanning", AnimatorControllerParameterType.Trigger);
            ctrl.AddParameter("isAttacking", AnimatorControllerParameterType.Trigger);

            var clips = LoadClips($"{CharModelDir}/{spec.ModelBaseName}.fbx");
            var sm = ctrl.layers[0].stateMachine;

            var sIdle    = sm.AddState("Idle",    new Vector3(240, 80, 0));
            var sPatrol  = sm.AddState("Patrol",  new Vector3(520, 0, 0));
            var sChase   = sm.AddState("Chase",   new Vector3(520, 160, 0));
            var sSpecial = sm.AddState(spec.SpecialClipKeyword, new Vector3(240, 240, 0));

            sIdle.motion    = FindClip(clips, "Idle");
            sPatrol.motion  = FindClip(clips, "Patrol");
            sChase.motion   = FindClip(clips, "Chase");
            sSpecial.motion = FindClip(clips, spec.SpecialClipKeyword);
            sm.defaultState = sIdle;

            // Idle <-> Patrol <-> Chase
            var tIP = sIdle.AddTransition(sPatrol);
            tIP.hasExitTime = false; tIP.duration = 0.16f;
            tIP.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
            tIP.AddCondition(AnimatorConditionMode.IfNot, 0, "IsChasing");

            var tIC = sIdle.AddTransition(sChase);
            tIC.hasExitTime = false; tIC.duration = 0.12f;
            tIC.AddCondition(AnimatorConditionMode.If, 0, "IsChasing");

            var tPI = sPatrol.AddTransition(sIdle);
            tPI.hasExitTime = false; tPI.duration = 0.18f;
            tPI.AddCondition(AnimatorConditionMode.Less, 0.08f, "Speed");

            var tPC = sPatrol.AddTransition(sChase);
            tPC.hasExitTime = false; tPC.duration = 0.12f;
            tPC.AddCondition(AnimatorConditionMode.If, 0, "IsChasing");

            var tCP = sChase.AddTransition(sPatrol);
            tCP.hasExitTime = false; tCP.duration = 0.16f;
            tCP.AddCondition(AnimatorConditionMode.IfNot, 0, "IsChasing");
            tCP.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");

            var tCI = sChase.AddTransition(sIdle);
            tCI.hasExitTime = false; tCI.duration = 0.20f;
            tCI.AddCondition(AnimatorConditionMode.IfNot, 0, "IsChasing");
            tCI.AddCondition(AnimatorConditionMode.Less, 0.08f, "Speed");

            // Special / Spotted Scare transitions (AnyState -> Special -> Idle)
            foreach (string trig in new[] { "Special", "isRoaring", "isScanning", "isAttacking" })
            {
                var tAny = sm.AddAnyStateTransition(sSpecial);
                tAny.hasExitTime = false;
                tAny.duration = 0.14f;
                tAny.AddCondition(AnimatorConditionMode.If, 0, trig);
            }

            var tBack = sSpecial.AddTransition(sIdle);
            tBack.hasExitTime = true;
            tBack.exitTime = 0.94f;
            tBack.duration = 0.18f;

            EditorUtility.SetDirty(ctrl);
            return ctrl;
        }

        // =====================================================================
        // STANDALONE PREFABS
        // =====================================================================
        private static GameObject BuildEnemyPrefab(EnemySpec spec, Dictionary<string, Material> matMap, AnimatorController ctrl)
        {
            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>($"{CharModelDir}/{spec.ModelBaseName}.fbx");
            if (fbx == null) return null;

            var root = new GameObject(spec.ModelBaseName);
            var cap = root.AddComponent<CapsuleCollider>();
            cap.height = spec.ColliderHeight;
            cap.radius = spec.ColliderRadius;
            cap.center = new Vector3(0f, spec.ColliderHeight * 0.5f, 0f);

            var visual = (GameObject)PrefabUtility.InstantiatePrefab(fbx);
            visual.name = spec.RigChildName;
            visual.transform.SetParent(root.transform, false);
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.identity;
            RemapMaterials(visual, matMap);

            var anim = visual.GetComponent<Animator>() ?? visual.AddComponent<Animator>();
            anim.runtimeAnimatorController = ctrl;
            anim.applyRootMotion = false;

            string prefabPath = $"{PrefabsCharDir}/{spec.ModelBaseName}.prefab";
            var prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        // =====================================================================
        // NON-DESTRUCTIVE INSTALLATION INTO SceneEnemies.unity (Enemigo2..Enemigo5)
        // =====================================================================
        private static void InstallModelsIntoSceneEnemies(
            Dictionary<string, Material> matMap,
            Dictionary<string, AnimatorController> controllers)
        {
            if (!File.Exists(SceneEnemiesPath))
            {
                Debug.LogWarning($"[LethalFactory] Scene not found: {SceneEnemiesPath}");
                return;
            }

            var scene = EditorSceneManager.OpenScene(SceneEnemiesPath, OpenSceneMode.Single);
            var allObjects = Resources.FindObjectsOfTypeAll<GameObject>()
                .Where(g => g.scene == scene)
                .ToList();

            int installedCount = 0;
            foreach (var spec in Specs)
            {
                var enemyGo = allObjects.FirstOrDefault(g => g.name == spec.SceneObjectName);
                if (enemyGo == null)
                {
                    Debug.LogWarning($"[LethalFactory] Could not find '{spec.SceneObjectName}' in {SceneEnemiesPath}");
                    continue;
                }

                // Hide placeholder capsule MeshRenderer & any primitive debug placeholder child (e.g., Cube/Cylinder)
                var rootMr = enemyGo.GetComponent<MeshRenderer>();
                if (rootMr != null) rootMr.enabled = false;

                var toDestroy = new List<GameObject>();
                foreach (Transform child in enemyGo.transform)
                {
                    if (child.name == spec.RigChildName)
                    {
                        toDestroy.Add(child.gameObject);
                    }
                    else if (child.GetComponent<Animator>() == null && child.GetComponent<MeshRenderer>() != null)
                    {
                        // Hide placeholder debug cube/nose mesh while leaving object structure non-destructive
                        child.GetComponent<MeshRenderer>().enabled = false;
                        var col = child.GetComponent<Collider>();
                        if (col != null) col.enabled = false;
                    }
                }
                foreach (var old in toDestroy)
                    UnityEngine.Object.DestroyImmediate(old);

                // Instantiate the rigged FBX cleanly as child with feet aligned to NavMesh floor!
                var fbx = AssetDatabase.LoadAssetAtPath<GameObject>($"{CharModelDir}/{spec.ModelBaseName}.fbx");
                if (fbx == null) continue;

                var rigInst = (GameObject)PrefabUtility.InstantiatePrefab(fbx);
                rigInst.name = spec.RigChildName;
                rigInst.transform.SetParent(enemyGo.transform, false);

                float floorOffsetY = 0f;
                var nav = enemyGo.GetComponent<NavMeshAgent>();
                if (nav != null)
                {
                    floorOffsetY = -nav.baseOffset;
                }
                rigInst.transform.localPosition = new Vector3(0f, floorOffsetY, 0f);
                rigInst.transform.localRotation = Quaternion.identity;
                rigInst.transform.localScale = Vector3.one;

                RemapMaterials(rigInst, matMap);

                var anim = rigInst.GetComponent<Animator>() ?? rigInst.AddComponent<Animator>();
                if (controllers.TryGetValue(spec.ModelBaseName, out var ctrl))
                {
                    anim.runtimeAnimatorController = ctrl;
                }
                anim.applyRootMotion = false;

                EditorUtility.SetDirty(enemyGo);
                installedCount++;
            }

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log($"[LethalFactory] Installed {installedCount}/4 rigged horror enemy models into {SceneEnemiesPath}!");
        }
    }
}
