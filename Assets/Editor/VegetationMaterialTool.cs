using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace Teknokent.EditorTools
{
    /// <summary>
    /// PSX Vegetation.fbx içindeki materyalleri Materials klasörüne çıkarır ve ağaç / çimlerde kullanılanların
    /// Alpha Clipping'ini açar; yaprak dokularının boş (siyah) kısımları kesilir.
    /// </summary>
    public static class VegetationMaterialTool
    {
        /// <summary>Vegetation FBX'inin yolu.</summary>
        const string FbxPath = "Assets/Models/PSX_Models/Vegetation/Models/Vegetation.fbx";
        /// <summary>Çıkarılan materyallerin klasörü.</summary>
        const string MaterialFolder = "Assets/Models/PSX_Models/Vegetation/Materials";
        /// <summary>Dokuların klasörü.</summary>
        const string TextureFolder = "Assets/Models/PSX_Models/Vegetation/Textures";

        /// <summary>Materyalleri çıkarır, ağaç ve çim materyallerinde alpha clip açar.</summary>
        [MenuItem("Teknokent/Vegetation Materyallerini Çıkar + Alpha Clip", priority = 50)]
        public static void Run()
        {
            if (!AssetDatabase.IsValidFolder(MaterialFolder))
                AssetDatabase.CreateFolder(Path.GetDirectoryName(MaterialFolder).Replace('\\', '/'), "Materials");

            var embeddedMaterials = AssetDatabase.LoadAllAssetsAtPath(FbxPath).OfType<Material>().ToList();
            foreach (var material in embeddedMaterials)
            {
                string path = $"{MaterialFolder}/{material.name}.mat";
                if (File.Exists(path)) continue;
                string error = AssetDatabase.ExtractAsset(material, path);
                if (!string.IsNullOrEmpty(error)) Debug.LogWarning($"[Vegetation] {material.name}: {error}");
            }
            AssetDatabase.WriteImportSettingsIfDirty(FbxPath);
            AssetDatabase.ImportAsset(FbxPath, ImportAssetOptions.ForceUpdate);

            var fbxRoot = AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
            var vegetationMaterials = new HashSet<Material>();
            foreach (var renderer in fbxRoot.GetComponentsInChildren<Renderer>(true))
            {
                string objectName = renderer.gameObject.name;
                if (!(objectName.StartsWith("Tree") || objectName.StartsWith("Branch") || objectName.StartsWith("Grass"))) continue;
                foreach (var material in renderer.sharedMaterials) if (material) vegetationMaterials.Add(material);
            }

            foreach (var material in vegetationMaterials) EnableAlphaClip(material);
            AssetDatabase.SaveAssets();
            Debug.Log($"[Vegetation] {embeddedMaterials.Count} materyal çıkarıldı, {vegetationMaterials.Count} ağaç/çim materyali işlendi.");
        }

        /// <summary>Dokusu alfa kanalı içeren materyalde alpha clip'i açar, yaprakları iki yüzlü yapar.</summary>
        static void EnableAlphaClip(Material material)
        {
            var texture = material.HasProperty("_BaseMap") ? material.GetTexture("_BaseMap") as Texture2D : null;
            if (!texture) texture = AssetDatabase.LoadAssetAtPath<Texture2D>($"{TextureFolder}/{material.name}.png");
            if (texture && material.HasProperty("_BaseMap") && !material.GetTexture("_BaseMap")) material.SetTexture("_BaseMap", texture);

            string texturePath = texture ? AssetDatabase.GetAssetPath(texture) : "";
            var importer = AssetImporter.GetAtPath(texturePath) as TextureImporter;
            if (!importer || !importer.DoesSourceTextureHaveAlpha())
            {
                Debug.Log($"[Vegetation] {material.name}: dokuda alfa yok, alpha clip açılmadı (gövde / kabuk).");
                return;
            }
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();

            material.SetFloat("_AlphaClip", 1f);
            material.SetFloat("_Cutoff", 0.5f);
            material.EnableKeyword("_ALPHATEST_ON");
            material.SetFloat("_Cull", 0f);
            material.SetOverrideTag("RenderType", "TransparentCutout");
            material.renderQueue = (int)UnityEngine.Rendering.RenderQueue.AlphaTest;
            EditorUtility.SetDirty(material);
        }
    }
}
