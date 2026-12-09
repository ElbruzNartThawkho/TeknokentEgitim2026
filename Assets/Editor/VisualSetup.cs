using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Teknokent.EditorTools
{
    /// <summary>
    /// PSX skybox materyalleri ve retro post process profili. Hepsi Unity'nin hazır bileşenleri:
    /// Skybox/6 Sided shader'ı ve URP Volume override'ları (shader yazılmadı).
    /// </summary>
    public static class VisualSetup
    {
        /// <summary>Skybox klasörü (Textures altında her gökyüzü için 6 yüz: front, back, left, right, up, down).</summary>
        public const string SkyboxFolder = "Assets/Skybox/PSX Skybox";
        /// <summary>Sahnelerde varsayılan kullanılan gökyüzü.</summary>
        public const string DefaultSkybox = "Summer_Cumulus";
        /// <summary>Retro post process profilinin yolu.</summary>
        public const string ProfilePath = "Assets/Settings/Retro_PostProcess.asset";
        /// <summary>Gökyüzü olan (dış mekân) büyük sahneler.</summary>
        static readonly string[] OutdoorScenes = { "Oyun", "Terrain", "AnimationRigging" };
        /// <summary>Post process eklenen büyük sahneler.</summary>
        static readonly string[] BigScenes = { "Menu", "Oyun", "Terrain", "AnimationRigging" };

        [MenuItem("Teknokent/Görsel Kurulum (PSX Skybox + Retro Post Process)", priority = 10)]
        public static void SetupAll()
        {
            CreateSkyboxMaterials();
            CreateProfile();
            foreach (string scene in BigScenes)
            {
                var opened = EditorSceneManager.OpenScene($"Assets/Scenes/{scene}.unity");
                ApplyToOpenScene(System.Array.IndexOf(OutdoorScenes, scene) >= 0);
                EditorSceneManager.SaveScene(opened);
            }
            AssetDatabase.SaveAssets();
            Debug.Log("[VisualSetup] Skybox ve post process kuruldu.");
        }

        /// <summary>Her gökyüzü klasörü için doku ayarlarını yapar ve 6 Sided skybox materyali oluşturur.</summary>
        public static void CreateSkyboxMaterials()
        {
            string textureRoot = SkyboxFolder + "/Textures";
            string materialRoot = SkyboxFolder + "/Materials";
            if (!AssetDatabase.IsValidFolder(materialRoot)) AssetDatabase.CreateFolder(SkyboxFolder, "Materials");
            foreach (string dir in Directory.GetDirectories(textureRoot))
            {
                string name = Path.GetFileName(dir);
                var material = AssetDatabase.LoadAssetAtPath<Material>($"{materialRoot}/Sky_{name}.mat");
                if (!material)
                {
                    material = new Material(Shader.Find("Skybox/6 Sided"));
                    AssetDatabase.CreateAsset(material, $"{materialRoot}/Sky_{name}.mat");
                }
                (string property, string file)[] faces =
                {
                    ("_FrontTex", "front"), ("_BackTex", "back"), ("_LeftTex", "left"),
                    ("_RightTex", "right"), ("_UpTex", "up"), ("_DownTex", "down"),
                };
                foreach (var face in faces)
                {
                    string texturePath = $"{textureRoot}/{name}/{face.file}.png";
                    var importer = AssetImporter.GetAtPath(texturePath) as TextureImporter;
                    if (!importer) continue;
                    // PSX görünümü: piksel piksel (Point), kenarlarda dikiş olmasın diye Clamp, mipmap yok
                    importer.filterMode = FilterMode.Point;
                    importer.wrapMode = TextureWrapMode.Clamp;
                    importer.mipmapEnabled = false;
                    importer.textureCompression = TextureImporterCompression.Uncompressed;
                    importer.SaveAndReimport();
                    material.SetTexture(face.property, AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath));
                }
                EditorUtility.SetDirty(material);
            }
        }

        /// <summary>Varsayılan gökyüzü materyali.</summary>
        public static Material DefaultSkyboxMaterial()
            => AssetDatabase.LoadAssetAtPath<Material>($"{SkyboxFolder}/Materials/Sky_{DefaultSkybox}.mat");

        /// <summary>Retro (PS1 dönemi) görünüm için post process profilini oluşturur ya da günceller.</summary>
        public static VolumeProfile CreateProfile()
        {
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);
            if (!profile)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, ProfilePath);
            }

            var tonemapping = Get<Tonemapping>(profile);
            tonemapping.mode.Override(TonemappingMode.Neutral);

            var color = Get<ColorAdjustments>(profile);
            color.postExposure.Override(0.15f);
            color.contrast.Override(14f);
            color.saturation.Override(-15f);
            color.colorFilter.Override(new Color(1f, 0.96f, 0.9f));

            var bloom = Get<Bloom>(profile);
            bloom.threshold.Override(1f);
            bloom.intensity.Override(0.35f);
            bloom.scatter.Override(0.6f);

            var vignette = Get<Vignette>(profile);
            vignette.intensity.Override(0.32f);
            vignette.smoothness.Override(0.45f);

            var grain = Get<FilmGrain>(profile);
            grain.type.Override(FilmGrainLookup.Medium3);
            grain.intensity.Override(0.3f);
            grain.response.Override(0.8f);

            var aberration = Get<ChromaticAberration>(profile);
            aberration.intensity.Override(0.12f);

            EditorUtility.SetDirty(profile);
            return profile;
        }

        /// <summary>Profilde bileşen yoksa ekler.</summary>
        static T Get<T>(VolumeProfile profile) where T : VolumeComponent
        {
            if (profile.TryGet(out T component)) return component;
            component = profile.Add<T>(true);
            component.name = typeof(T).Name;
            AssetDatabase.AddObjectToAsset(component, profile);
            return component;
        }

        /// <summary>
        /// Açık sahneye retro post process Volume'u ekler, kameralarda post process ve dithering'i açar,
        /// istenirse gökyüzünü PSX skybox yapar.
        /// </summary>
        public static void ApplyToOpenScene(bool setSkybox)
        {
            var existing = GameObject.Find("RetroPostProcess");
            var volumeObject = existing ? existing : new GameObject("RetroPostProcess");
            var volume = volumeObject.GetComponent<Volume>() ?? volumeObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = -1; // sahnenin kendi Volume'ları (varsa) bunun önüne geçer
            volume.sharedProfile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(ProfilePath);

            foreach (var camera in Object.FindObjectsByType<Camera>(FindObjectsInactive.Include))
            {
                var data = camera.GetComponent<UniversalAdditionalCameraData>() ?? camera.gameObject.AddComponent<UniversalAdditionalCameraData>();
                data.renderPostProcessing = true;
                data.dithering = true;
                if (setSkybox) camera.clearFlags = CameraClearFlags.Skybox;
                EditorUtility.SetDirty(data);
            }

            if (setSkybox)
            {
                RenderSettings.skybox = DefaultSkyboxMaterial();
                DynamicGI.UpdateEnvironment();
            }
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        }
    }
}
