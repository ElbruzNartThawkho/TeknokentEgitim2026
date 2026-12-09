using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Teknokent.EditorTools
{
    /// <summary>
    /// Proje kurulumu: TextMeshPro kaynakları, layer'lar, URP renderer feature'ları ve heightmap doku ayarları.
    /// Menü: Teknokent > Proje Kurulumu. Tekrar çalıştırılabilir.
    /// </summary>
    public static class ProjectSetup
    {
        /// <summary>3D Raycaster ile tıklanan objelerin layer'ı.</summary>
        public const int LayerInteractable = 6;
        /// <summary>Oyuncunun layer'ı.</summary>
        public const int LayerPlayer = 7;
        /// <summary>FPS silahının layer'ı (opak geçişte çizilmez, Render Objects ile çizilir).</summary>
        public const int LayerWeapon = 8;
        /// <summary>Düşmanların layer'ı (X-Ray için).</summary>
        public const int LayerEnemy = 9;

        /// <summary>Feature'ların ekleneceği renderer asset'leri.</summary>
        static readonly string[] RendererPaths = { "Assets/Settings/PC_Renderer.asset", "Assets/Settings/Mobile_Renderer.asset" };
        /// <summary>X-Ray'de kullanılan düz materyal.</summary>
        const string XRayMaterialPath = "Assets/Materials/M_DusmanSiluet.mat";
        /// <summary>Terrain'de kullanılan yükseklik haritası.</summary>
        const string HeightmapPath = "Assets/Terrain/IcelandHeightmap.png";

        /// <summary>Tüm kurulum adımlarını çalıştırır.</summary>
        [MenuItem("Teknokent/Proje Kurulumu (Layer, URP Feature, TMP)", priority = 0)]
        public static void SetupProject()
        {
            ImportTMPEssentials();
            SetupLayers();
            SetupRendererFeatures();
            SetupHeightmapTexture();
            AssetDatabase.SaveAssets();
            Debug.Log("[Teknokent] Proje kurulumu tamam.");
        }

        /// <summary>TextMeshPro'nun temel kaynakları (font, ayarlar) yoksa içe aktarır.</summary>
        static void ImportTMPEssentials()
        {
            if (File.Exists("Assets/TextMesh Pro/Resources/TMP Settings.asset")) return;
            string package = Directory.GetFiles("Library/PackageCache", "TMP Essential Resources.unitypackage", SearchOption.AllDirectories).FirstOrDefault();
            if (package == null)
            {
                Debug.LogWarning("TMP Essential Resources bulunamadı");
                return;
            }
            UnityEditor.AssetPackage.Package.Import(package, false);
            AssetDatabase.Refresh();
        }

        /// <summary>Projede kullanılan layer'ları adlandırır.</summary>
        static void SetupLayers()
        {
            var tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var layers = tagManager.FindProperty("layers");
            layers.GetArrayElementAtIndex(LayerInteractable).stringValue = "Interactable";
            layers.GetArrayElementAtIndex(LayerPlayer).stringValue = "Player";
            layers.GetArrayElementAtIndex(LayerWeapon).stringValue = "Weapon";
            layers.GetArrayElementAtIndex(LayerEnemy).stringValue = "Enemy";
            tagManager.ApplyModifiedProperties();
        }

        /// <summary>
        /// Render sırası örneği (shader yazmadan, sadece Render Objects ile):
        /// 1) Opak geçişten "Weapon" layer'ı çıkarılır.
        /// 2) Silah_OndeCiz: Weapon layer'ını Depth Test = Always ile çizer, silah duvarın önünde kalır.
        ///    Always tek başına silahın kendi parçalarını da sırasız çizer (arka parça öne çıkar). Bu yüzden:
        /// 2b) Silah_Duzelt: silahı Depth Test = Less Equal ile bir kez daha çizer. İlk geçiş duvarın derinliğini
        ///    silahınkiyle değiştirdiği için duvar artık engel olmaz, silah da kendi içinde doğru sıralanır.
        /// 3) Dusman_1_Isaretle: Düşmanı Depth Test = Equal ile aynen tekrar çizer ve görünen piksellerine Stencil = 1 yazar.
        /// 4) Dusman_2_XRay: Düşmanı düz materyalle Depth Test = Greater ve Stencil != 1 ile çizer;
        ///    sadece duvarın arkasında kalan kısımlar boyanır, kendi kolunun arkası boyanmaz.
        /// </summary>
        public static void SetupRendererFeatures()
        {
            var xrayMaterial = AssetDatabase.LoadAssetAtPath<Material>(XRayMaterialPath);

            foreach (string path in RendererPaths)
            {
                var rendererData = AssetDatabase.LoadAssetAtPath<UniversalRendererData>(path);
                if (!rendererData) continue;

                RemoveOldFeatures(rendererData);

                rendererData.opaqueLayerMask &= ~(1 << LayerWeapon);
                rendererData.transparentLayerMask &= ~(1 << LayerWeapon);

                var weaponFeature = CreateFeature("Silah_OndeCiz", 1 << LayerWeapon);
                weaponFeature.settings.overrideDepthState = true;
                weaponFeature.settings.depthCompareFunction = CompareFunction.Always;
                weaponFeature.settings.enableWrite = true;

                var weaponFixFeature = CreateFeature("Silah_Duzelt", 1 << LayerWeapon);
                weaponFixFeature.settings.overrideDepthState = true;
                weaponFixFeature.settings.depthCompareFunction = CompareFunction.LessEqual;
                weaponFixFeature.settings.enableWrite = true;

                var markFeature = CreateFeature("Dusman_1_Isaretle", 1 << LayerEnemy);
                markFeature.settings.overrideDepthState = true;
                markFeature.settings.depthCompareFunction = CompareFunction.Equal;
                markFeature.settings.enableWrite = false;
                markFeature.settings.stencilSettings.overrideStencilState = true;
                markFeature.settings.stencilSettings.stencilReference = 1;
                markFeature.settings.stencilSettings.stencilCompareFunction = CompareFunction.Always;
                markFeature.settings.stencilSettings.passOperation = StencilOp.Replace;

                var xrayFeature = CreateFeature("Dusman_2_XRay", 1 << LayerEnemy);
                xrayFeature.settings.overrideMaterial = xrayMaterial;
                xrayFeature.settings.overrideMode = RenderObjects.RenderObjectsSettings.OverrideMaterialMode.Material;
                xrayFeature.settings.overrideDepthState = true;
                xrayFeature.settings.depthCompareFunction = CompareFunction.Greater;
                xrayFeature.settings.enableWrite = false;
                xrayFeature.settings.stencilSettings.overrideStencilState = true;
                xrayFeature.settings.stencilSettings.stencilReference = 1;
                xrayFeature.settings.stencilSettings.stencilCompareFunction = CompareFunction.NotEqual;
                xrayFeature.settings.stencilSettings.passOperation = StencilOp.Keep;

                foreach (var feature in new ScriptableRendererFeature[] { weaponFeature, weaponFixFeature, markFeature, xrayFeature })
                    AddFeature(rendererData, feature);

                rendererData.SetDirty();
                EditorUtility.SetDirty(rendererData);
            }
            AssetDatabase.SaveAssets();
        }

        /// <summary>Bu kurulumun daha önce eklediği feature'ları renderer'dan siler.</summary>
        static void RemoveOldFeatures(UniversalRendererData rendererData)
        {
            var serialized = new SerializedObject(rendererData);
            var featureList = serialized.FindProperty("m_RendererFeatures");
            var featureMap = serialized.FindProperty("m_RendererFeatureMap");
            var keep = new List<(Object feature, long id)>();
            var remove = new List<Object>();
            for (int i = 0; i < featureList.arraySize; i++)
            {
                var feature = featureList.GetArrayElementAtIndex(i).objectReferenceValue;
                long id = i < featureMap.arraySize ? featureMap.GetArrayElementAtIndex(i).longValue : 0;
                if (feature == null) continue;
                if (feature.name.StartsWith("Silah_") || feature.name.StartsWith("Dusman_")) remove.Add(feature);
                else keep.Add((feature, id));
            }
            featureList.arraySize = keep.Count;
            featureMap.arraySize = keep.Count;
            for (int i = 0; i < keep.Count; i++)
            {
                featureList.GetArrayElementAtIndex(i).objectReferenceValue = keep[i].feature;
                featureMap.GetArrayElementAtIndex(i).longValue = keep[i].id;
            }
            serialized.ApplyModifiedPropertiesWithoutUndo();
            foreach (var feature in remove)
            {
                AssetDatabase.RemoveObjectFromAsset(feature);
                Object.DestroyImmediate(feature, true);
            }
        }

        /// <summary>Feature'ı renderer asset'inin içine kaydeder ve listeye ekler.</summary>
        static void AddFeature(UniversalRendererData rendererData, ScriptableRendererFeature feature)
        {
            AssetDatabase.AddObjectToAsset(feature, rendererData);
            AssetDatabase.TryGetGUIDAndLocalFileIdentifier(feature, out _, out long localId);
            var serialized = new SerializedObject(rendererData);
            var featureList = serialized.FindProperty("m_RendererFeatures");
            var featureMap = serialized.FindProperty("m_RendererFeatureMap");
            featureList.arraySize++;
            featureList.GetArrayElementAtIndex(featureList.arraySize - 1).objectReferenceValue = feature;
            featureMap.arraySize++;
            featureMap.GetArrayElementAtIndex(featureMap.arraySize - 1).longValue = localId;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        /// <summary>Opaklardan sonra çalışan, verilen layer'ı çizen bir Render Objects feature'ı oluşturur.</summary>
        static RenderObjects CreateFeature(string featureName, int layerMask)
        {
            var feature = ScriptableObject.CreateInstance<RenderObjects>();
            feature.name = featureName;
            feature.settings.passTag = featureName;
            feature.settings.Event = RenderPassEvent.AfterRenderingOpaques;
            feature.settings.filterSettings.RenderQueueType = RenderQueueType.Opaque;
            feature.settings.filterSettings.LayerMask = layerMask;
            feature.settings.filterSettings.PassNames = new string[0];
            return feature;
        }

        /// <summary>Yükseklik haritasını okunabilir ve sıkıştırmasız yapar (HeightmapTerrain piksellerini okuyabilsin).</summary>
        static void SetupHeightmapTexture()
        {
            var importer = AssetImporter.GetAtPath(HeightmapPath) as TextureImporter;
            if (!importer) return;
            importer.isReadable = true;
            importer.sRGBTexture = false;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.wrapMode = TextureWrapMode.Clamp;
            importer.maxTextureSize = 2048;
            importer.SaveAndReimport();
        }
    }
}
