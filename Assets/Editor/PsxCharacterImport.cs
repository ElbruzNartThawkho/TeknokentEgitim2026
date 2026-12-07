using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Teknokent.EditorTools
{
    /// <summary>
    /// PSX karakter FBX'lerini Humanoid rig olarak içe aktarır (animasyonların karakterler arası paylaşılması,
    /// ragdoll ve Animation Rigging için gerekli).
    /// </summary>
    public static class PsxCharacterImport
    {
        /// <summary>PSX karakter FBX'lerinin bulunduğu klasör.</summary>
        const string CharacterFolder = "Assets/Models/PSX_Models/Characters_psx_1.2/Characters_psx_02/Models/Rig";

        /// <summary>Klasördeki tüm karakterleri Humanoid yapar ve avatar'ı geçersiz olanları listeler.</summary>
        [MenuItem("Teknokent/PSX Karakterleri Humanoid Yap", priority = 51)]
        public static void Run()
        {
            var invalidList = new StringBuilder();
            var guids = AssetDatabase.FindAssets("t:Model", new[] { CharacterFolder });
            AssetDatabase.StartAssetEditing();
            try
            {
                foreach (var guid in guids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    var importer = AssetImporter.GetAtPath(path) as ModelImporter;
                    if (!importer || importer.animationType == ModelImporterAnimationType.Human) continue;
                    importer.animationType = ModelImporterAnimationType.Human;
                    importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                    importer.SaveAndReimport();
                }
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
            }

            int validCount = 0, invalidCount = 0;
            foreach (var guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                var avatar = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().FirstOrDefault();
                if (avatar && avatar.isValid && avatar.isHuman) validCount++;
                else
                {
                    invalidCount++;
                    invalidList.AppendLine("GEÇERSİZ: " + path);
                }
            }
            Debug.Log($"[PSX] Humanoid: {validCount} geçerli, {invalidCount} geçersiz\n{invalidList}");
        }
    }
}
