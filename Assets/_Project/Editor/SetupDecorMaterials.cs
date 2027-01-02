using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace ShadowsOfRiralds.Editor
{
    public static class SetupDecorMaterials
    {
        private const string DecorModelsRoot = "Assets/_Project/Art/Environment/Models/Decor";
        private const string DecorTexturesRoot = "Assets/_Project/Art/Environment/Textures/Decor";
        private const string DecorMaterialsRoot = "Assets/_Project/Art/Environment/Materials/Decor";

        private const string RoomsModelsRoot = "Assets/_Project/Art/Environment/Models/Rooms";
        private const string RoomsTexturesRoot = "Assets/_Project/Art/Environment/Textures/Rooms";
        private const string RoomsMaterialsRoot = "Assets/_Project/Art/Environment/Materials/Rooms";

        private const string DoorsModelsRoot = "Assets/_Project/Art/Environment/Models/Doors";
        private const string DoorsTexturesRoot = "Assets/_Project/Art/Environment/Textures/Doors";
        private const string DoorsMaterialsRoot = "Assets/_Project/Art/Environment/Materials/Doors";

        private const string ShopModelsRoot = "Assets/_Project/Art/Environment/Models/Shop";
        private const string ShopTexturesRoot = "Assets/_Project/Art/Environment/Textures/Shop";
        private const string ShopMaterialsRoot = "Assets/_Project/Art/Environment/Materials/Shop";

        private const string WeaponsRoot = "Assets/_Project/Art/Weapons";

        [MenuItem("Tools/Environment/Setup All Environment Materials (URP)")]
        public static void SetupAllEnvironment()
        {
            SetupFolder(DecorModelsRoot, DecorTexturesRoot, DecorMaterialsRoot, "Decor");
            SetupRooms();
            SetupFolder(DoorsModelsRoot, DoorsTexturesRoot, DoorsMaterialsRoot, "Doors");
            SetupShop();
        }

        [MenuItem("Tools/Weapons/Setup Weapon Materials (URP)")]
        public static void SetupWeapons()
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit == null)
            {
                Debug.LogError("[SetupDecorMaterials] Could not find 'Universal Render Pipeline/Lit' shader.");
                return;
            }

            string[] fbxGuids = AssetDatabase.FindAssets("t:Model", new[] { WeaponsRoot });
            int processed = 0;

            try
            {
                for (int i = 0; i < fbxGuids.Length; i++)
                {
                    string fbxPath = AssetDatabase.GUIDToAssetPath(fbxGuids[i]);
                    string weaponName = Path.GetFileNameWithoutExtension(fbxPath);
                    string weaponDir = Path.GetDirectoryName(fbxPath).Replace("\\", "/");
                    EditorUtility.DisplayProgressBar("Setup Weapon Materials", $"Processing {weaponName}...", (float)i / fbxGuids.Length);

                    Texture2D baseColor = LoadTexture(weaponDir, $"{weaponName}_BaseColor.png", isNormal: false, isSRGB: true);
                    if (baseColor == null)
                        continue; // Skip legacy models without baked *_BaseColor.png (e.g. Gun_M41D)

                    Texture2D normalMap = LoadTexture(weaponDir, $"{weaponName}_Normal.png", isNormal: true, isSRGB: false);
                    Texture2D metallicSmoothness = LoadTexture(weaponDir, $"{weaponName}_MetallicSmoothness.png", isNormal: false, isSRGB: false);
                    Texture2D aoMap = LoadTexture(weaponDir, $"{weaponName}_AO.png", isNormal: false, isSRGB: false);
                    Texture2D emissionMap = LoadTexture(weaponDir, $"{weaponName}_Emission.png", isNormal: false, isSRGB: true);

                    string matPath = $"{weaponDir}/{weaponName}.mat";
                    Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                    if (mat == null)
                    {
                        mat = new Material(urpLit);
                        AssetDatabase.CreateAsset(mat, matPath);
                    }
                    else
                    {
                        mat.shader = urpLit;
                    }

                    mat.SetTexture("_BaseMap", baseColor);

                    if (normalMap != null)
                    {
                        mat.SetTexture("_BumpMap", normalMap);
                        mat.SetFloat("_BumpScale", 1f);
                        mat.EnableKeyword("_NORMALMAP");
                    }

                    if (metallicSmoothness != null)
                    {
                        mat.SetTexture("_MetallicGlossMap", metallicSmoothness);
                        mat.SetFloat("_Metallic", 1f);
                        mat.SetFloat("_Smoothness", 1f);
                        mat.EnableKeyword("_METALLICSPECGLOSSMAP");
                    }

                    if (aoMap != null)
                    {
                        mat.SetTexture("_OcclusionMap", aoMap);
                        mat.SetFloat("_OcclusionStrength", 1f);
                    }

                    if (emissionMap != null)
                    {
                        mat.SetTexture("_EmissionMap", emissionMap);
                        mat.SetColor("_EmissionColor", Color.white);
                        mat.EnableKeyword("_EMISSION");
                        mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                    }

                    EditorUtility.SetDirty(mat);

                    ModelImporter importer = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
                    if (importer != null)
                    {
                        var slotNames = new System.Collections.Generic.HashSet<string>();
                        foreach (var kvp in importer.GetExternalObjectMap())
                        {
                            if (kvp.Key.type == typeof(Material) && !string.IsNullOrEmpty(kvp.Key.name))
                                slotNames.Add(kvp.Key.name);
                        }
                        foreach (Object obj in AssetDatabase.LoadAllAssetsAtPath(fbxPath))
                        {
                            if (obj is Material embeddedMat && !string.IsNullOrEmpty(embeddedMat.name))
                                slotNames.Add(embeddedMat.name);
                        }

                        bool remapped = false;
                        foreach (string slotName in slotNames)
                        {
                            importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), slotName), mat);
                            remapped = true;
                        }

                        if (remapped)
                            importer.SaveAndReimport();
                    }

                    processed++;
                }

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                Debug.Log($"[SetupDecorMaterials] Successfully configured URP Lit materials for {processed} weapons.");
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        [MenuItem("Tools/Environment/Setup Decor Materials (URP)")]
        public static void SetupDecor()
        {
            SetupFolder(DecorModelsRoot, DecorTexturesRoot, DecorMaterialsRoot, "Decor");
        }

        [MenuItem("Tools/Environment/Setup Room Materials (URP)")]
        public static void SetupRooms()
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit == null)
            {
                Debug.LogError("[SetupDecorMaterials] Could not find 'Universal Render Pipeline/Lit' shader.");
                return;
            }

            if (!AssetDatabase.IsValidFolder(RoomsMaterialsRoot))
            {
                Directory.CreateDirectory(RoomsMaterialsRoot);
                AssetDatabase.Refresh();
            }

            string sharedTexRoot = $"{RoomsTexturesRoot}/Shared";
            Material wallMat = CreateOrUpdateSharedRoomMaterial(urpLit, sharedTexRoot, "Dungeon_Wall", $"{RoomsMaterialsRoot}/Mat_Dungeon_Wall.mat");
            Material floorMat = CreateOrUpdateSharedRoomMaterial(urpLit, sharedTexRoot, "Dungeon_Floor", $"{RoomsMaterialsRoot}/Mat_Dungeon_Floor.mat");

            string[] fbxGuids = AssetDatabase.FindAssets("t:Model", new[] { RoomsModelsRoot });
            int processed = 0;

            foreach (string guid in fbxGuids)
            {
                string fbxPath = AssetDatabase.GUIDToAssetPath(guid);
                ModelImporter importer = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
                if (importer == null) continue;

                // Clear stale remaps from old single-material rooms
                foreach (var kvp in importer.GetExternalObjectMap())
                {
                    if (kvp.Key.type == typeof(Material))
                        importer.RemoveRemap(kvp.Key);
                }

                if (wallMat != null)
                    importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), "Mat_Dungeon_Wall"), wallMat);
                if (floorMat != null)
                    importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), "Mat_Dungeon_Floor"), floorMat);

                importer.SaveAndReimport();
                processed++;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[SetupDecorMaterials] Assigned crisp tileable Wall & Floor URP materials (Aniso=8) to {processed} rooms.");
        }

        private static Material CreateOrUpdateSharedRoomMaterial(Shader urpLit, string texFolder, string prefix, string matPath)
        {
            Texture2D baseColor = LoadTexture(texFolder, $"{prefix}_BaseColor.png", isNormal: false, isSRGB: true, aniso: 8);
            Texture2D normalMap = LoadTexture(texFolder, $"{prefix}_Normal.png", isNormal: true, isSRGB: false, aniso: 8);
            Texture2D metallicSmoothness = LoadTexture(texFolder, $"{prefix}_MetallicSmoothness.png", isNormal: false, isSRGB: false, aniso: 8);

            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(urpLit);
                AssetDatabase.CreateAsset(mat, matPath);
            }
            else
            {
                mat.shader = urpLit;
            }

            if (baseColor != null) mat.SetTexture("_BaseMap", baseColor);
            if (normalMap != null)
            {
                mat.SetTexture("_BumpMap", normalMap);
                mat.SetFloat("_BumpScale", 1f);
                mat.EnableKeyword("_NORMALMAP");
            }
            if (metallicSmoothness != null)
            {
                mat.SetTexture("_MetallicGlossMap", metallicSmoothness);
                mat.SetFloat("_Metallic", 1f);
                mat.SetFloat("_Smoothness", 1f);
                mat.EnableKeyword("_METALLICSPECGLOSSMAP");
            }

            EditorUtility.SetDirty(mat);
            return mat;
        }

        [MenuItem("Tools/Environment/Setup Door Materials (URP)")]
        public static void SetupDoors()
        {
            SetupFolder(DoorsModelsRoot, DoorsTexturesRoot, DoorsMaterialsRoot, "Doors");
        }

        [MenuItem("Tools/Environment/Setup Shop Materials (URP)")]
        public static void SetupShop()
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit == null)
            {
                Debug.LogError("[SetupDecorMaterials] Could not find 'Universal Render Pipeline/Lit' shader.");
                return;
            }

            if (!AssetDatabase.IsValidFolder(ShopMaterialsRoot))
            {
                Directory.CreateDirectory(ShopMaterialsRoot);
                AssetDatabase.Refresh();
            }

            string fbxPath = $"{ShopModelsRoot}/Shop.fbx";
            ModelImporter importer = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
            if (importer == null)
            {
                Debug.LogError($"[SetupDecorMaterials] Could not find Shop model at {fbxPath}");
                return;
            }

            var slotNames = new System.Collections.Generic.HashSet<string>();
            foreach (var kvp in importer.GetExternalObjectMap())
            {
                if (kvp.Key.type == typeof(Material) && !string.IsNullOrEmpty(kvp.Key.name))
                    slotNames.Add(kvp.Key.name);
            }
            foreach (Object obj in AssetDatabase.LoadAllAssetsAtPath(fbxPath))
            {
                if (obj is Material embeddedMat && !string.IsNullOrEmpty(embeddedMat.name))
                    slotNames.Add(embeddedMat.name);
            }

            int configured = 0;
            bool remapped = false;

            foreach (string slotName in slotNames)
            {
                string texPrefix = slotName.StartsWith("Mat_") ? slotName.Substring(4) : slotName;
                Texture2D baseColor = LoadTexture(ShopTexturesRoot, $"{texPrefix}_BaseColor.png", isNormal: false, isSRGB: true, aniso: 4);
                if (baseColor == null)
                {
                    Debug.LogWarning($"[SetupDecorMaterials] No BaseColor texture found for Shop slot '{slotName}' (tried {texPrefix}_BaseColor.png)");
                    continue;
                }

                Texture2D normalMap = LoadTexture(ShopTexturesRoot, $"{texPrefix}_Normal.png", isNormal: true, isSRGB: false, aniso: 4);
                Texture2D metallicSmoothness = LoadTexture(ShopTexturesRoot, $"{texPrefix}_MetallicSmoothness.png", isNormal: false, isSRGB: false, aniso: 4);
                Texture2D aoMap = LoadTexture(ShopTexturesRoot, $"{texPrefix}_AO.png", isNormal: false, isSRGB: false, aniso: 4);
                Texture2D emissionMap = LoadTexture(ShopTexturesRoot, $"{texPrefix}_Emission.png", isNormal: false, isSRGB: true, aniso: 4);

                string matPath = $"{ShopMaterialsRoot}/{texPrefix}.mat";
                Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                if (mat == null)
                {
                    mat = new Material(urpLit);
                    AssetDatabase.CreateAsset(mat, matPath);
                }
                else
                {
                    mat.shader = urpLit;
                }

                mat.SetTexture("_BaseMap", baseColor);
                if (normalMap != null)
                {
                    mat.SetTexture("_BumpMap", normalMap);
                    mat.SetFloat("_BumpScale", 1f);
                    mat.EnableKeyword("_NORMALMAP");
                }
                if (metallicSmoothness != null)
                {
                    mat.SetTexture("_MetallicGlossMap", metallicSmoothness);
                    mat.SetFloat("_Metallic", 1f);
                    mat.SetFloat("_Smoothness", 1f);
                    mat.EnableKeyword("_METALLICSPECGLOSSMAP");
                }
                if (aoMap != null)
                {
                    mat.SetTexture("_OcclusionMap", aoMap);
                    mat.SetFloat("_OcclusionStrength", 1f);
                }
                if (emissionMap != null)
                {
                    mat.SetTexture("_EmissionMap", emissionMap);
                    mat.SetColor("_EmissionColor", Color.white);
                    mat.EnableKeyword("_EMISSION");
                    mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                }

                EditorUtility.SetDirty(mat);
                importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), slotName), mat);
                remapped = true;
                configured++;
            }

            if (remapped)
                importer.SaveAndReimport();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[SetupDecorMaterials] Successfully configured {configured} URP Lit materials for Shop.fbx.");
        }

        [MenuItem("Tools/Environment/Fix Room Shadows (Two Sided)")]
        public static void FixRoomShadowsTwoSided()
        {
            string[] prefabGuids = AssetDatabase.FindAssets("Room t:Prefab", new[] { "Assets/Resources/Prefabs" });
            int updated = 0;

            foreach (string guid in prefabGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                using (var scope = new PrefabUtility.EditPrefabContentsScope(path))
                {
                    bool changed = false;
                    foreach (MeshRenderer mr in scope.prefabContentsRoot.GetComponentsInChildren<MeshRenderer>(true))
                    {
                        if (mr.shadowCastingMode != ShadowCastingMode.TwoSided)
                        {
                            mr.shadowCastingMode = ShadowCastingMode.TwoSided;
                            changed = true;
                        }
                    }

                    if (changed)
                        updated++;
                }
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"[SetupDecorMaterials] Set Cast Shadows = Two Sided on {updated} room prefabs.");
        }

        private static void SetupFolder(string modelsRoot, string texturesRoot, string materialsRoot, string label)
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit == null)
            {
                Debug.LogError("[SetupDecorMaterials] Could not find 'Universal Render Pipeline/Lit' shader.");
                return;
            }

            if (!AssetDatabase.IsValidFolder(materialsRoot))
            {
                Directory.CreateDirectory(materialsRoot);
                AssetDatabase.Refresh();
            }

            string[] fbxGuids = AssetDatabase.FindAssets("t:Model", new[] { modelsRoot });
            int processed = 0;

            try
            {
                for (int i = 0; i < fbxGuids.Length; i++)
                {
                    string fbxPath = AssetDatabase.GUIDToAssetPath(fbxGuids[i]);
                    string propName = Path.GetFileNameWithoutExtension(fbxPath);
                    EditorUtility.DisplayProgressBar($"Setup {label} Materials", $"Processing {propName}...", (float)i / fbxGuids.Length);

                    string propTexFolder = $"{texturesRoot}/{propName}";
                    if (!AssetDatabase.IsValidFolder(propTexFolder))
                    {
                        Debug.LogWarning($"[SetupDecorMaterials] Texture folder not found for {propName}: {propTexFolder}");
                        continue;
                    }

                    // 1. Configure texture import settings
                    Texture2D baseColor = LoadTexture(propTexFolder, $"{propName}_BaseColor.png", isNormal: false, isSRGB: true);
                    Texture2D normalMap = LoadTexture(propTexFolder, $"{propName}_Normal.png", isNormal: true, isSRGB: false);
                    Texture2D metallicSmoothness = LoadTexture(propTexFolder, $"{propName}_MetallicSmoothness.png", isNormal: false, isSRGB: false);
                    Texture2D aoMap = LoadTexture(propTexFolder, $"{propName}_AO.png", isNormal: false, isSRGB: false);
                    Texture2D emissionMap = LoadTexture(propTexFolder, $"{propName}_Emission.png", isNormal: false, isSRGB: true);

                    // 2. Create or update URP Lit material
                    string matPath = $"{materialsRoot}/{propName}.mat";
                    Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                    if (mat == null)
                    {
                        mat = new Material(urpLit);
                        AssetDatabase.CreateAsset(mat, matPath);
                    }
                    else
                    {
                        mat.shader = urpLit;
                    }

                    if (baseColor != null)
                        mat.SetTexture("_BaseMap", baseColor);

                    if (normalMap != null)
                    {
                        mat.SetTexture("_BumpMap", normalMap);
                        mat.SetFloat("_BumpScale", 1f);
                        mat.EnableKeyword("_NORMALMAP");
                    }

                    if (metallicSmoothness != null)
                    {
                        mat.SetTexture("_MetallicGlossMap", metallicSmoothness);
                        mat.SetFloat("_Metallic", 1f);
                        mat.SetFloat("_Smoothness", 1f);
                        mat.EnableKeyword("_METALLICSPECGLOSSMAP");
                    }

                    if (aoMap != null)
                    {
                        mat.SetTexture("_OcclusionMap", aoMap);
                        mat.SetFloat("_OcclusionStrength", 1f);
                    }

                    if (emissionMap != null)
                    {
                        mat.SetTexture("_EmissionMap", emissionMap);
                        mat.SetColor("_EmissionColor", Color.white);
                        mat.EnableKeyword("_EMISSION");
                        mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
                    }

                    EditorUtility.SetDirty(mat);

                    // 3. Remap embedded material(s) on the FBX to this URP Lit material (or PortalVFX for *VFX slots)
                    ModelImporter importer = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
                    if (importer != null)
                    {
                        var slotNames = new System.Collections.Generic.HashSet<string>();

                        foreach (var kvp in importer.GetExternalObjectMap())
                        {
                            if (kvp.Key.type == typeof(Material) && !string.IsNullOrEmpty(kvp.Key.name))
                                slotNames.Add(kvp.Key.name);
                        }

                        Object[] subAssets = AssetDatabase.LoadAllAssetsAtPath(fbxPath);
                        foreach (Object obj in subAssets)
                        {
                            if (obj is Material embeddedMat && !string.IsNullOrEmpty(embeddedMat.name))
                                slotNames.Add(embeddedMat.name);
                        }

                        bool remapped = false;
                        foreach (string slotName in slotNames)
                        {
                            var id = new AssetImporter.SourceAssetIdentifier(typeof(Material), slotName);
                            if (slotName.IndexOf("VFX", System.StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                Material vfxMat = GetOrCreatePortalVfxMaterial(materialsRoot, slotName);
                                if (vfxMat != null)
                                {
                                    importer.AddRemap(id, vfxMat);
                                    remapped = true;
                                }
                            }
                            else
                            {
                                importer.AddRemap(id, mat);
                                remapped = true;
                            }
                        }

                        if (remapped)
                            importer.SaveAndReimport();
                    }

                    processed++;
                }

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                Debug.Log($"[SetupDecorMaterials] Successfully configured URP Lit materials for {processed} decor props.");
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }
        }

        private static Material GetOrCreatePortalVfxMaterial(string materialsRoot, string matName)
        {
            Shader portalShader = Shader.Find("ShadowsOfRiralds/PortalVFX");
            if (portalShader == null)
            {
                Debug.LogWarning("[SetupDecorMaterials] Could not find 'ShadowsOfRiralds/PortalVFX' shader.");
                return null;
            }

            string matPath = $"{materialsRoot}/{matName}.mat";
            Material vfxMat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (vfxMat == null)
            {
                vfxMat = new Material(portalShader);
                AssetDatabase.CreateAsset(vfxMat, matPath);
            }
            else
            {
                vfxMat.shader = portalShader;
            }

            Texture2D flipbook = AssetDatabase.LoadAssetAtPath<Texture2D>($"{DoorsTexturesRoot}/Door_04_Magic_Barrier/Portal_Flipbook.png");
            if (flipbook != null)
            {
                vfxMat.SetTexture("_MainTex", flipbook);
            }

            EditorUtility.SetDirty(vfxMat);
            return vfxMat;
        }

        private static Texture2D LoadTexture(string folder, string fileName, bool isNormal, bool isSRGB, int aniso = 4)
        {
            string path = $"{folder}/{fileName}";
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
                return null;

            bool dirty = false;
            TextureImporterType targetType = isNormal ? TextureImporterType.NormalMap : TextureImporterType.Default;
            if (importer.textureType != targetType)
            {
                importer.textureType = targetType;
                dirty = true;
            }

            if (!isNormal && importer.sRGBTexture != isSRGB)
            {
                importer.sRGBTexture = isSRGB;
                dirty = true;
            }

            if (importer.anisoLevel != aniso)
            {
                importer.anisoLevel = aniso;
                dirty = true;
            }

            if (dirty)
                importer.SaveAndReimport();

            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }
    }
}
