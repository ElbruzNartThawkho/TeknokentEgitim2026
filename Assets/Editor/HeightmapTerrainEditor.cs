using sc.terrain.proceduralpainter;
using sc.terrain.vegetationspawner;
using UnityEditor;
using UnityEngine;
using Teknokent.TerrainTools;

namespace Teknokent.EditorTools
{
    /// <summary>
    /// HeightmapTerrain bileşenine inspector butonları ekler: yükseklik üret, dokuları boya, bitkileri yerleştir.
    /// </summary>
    [CustomEditor(typeof(HeightmapTerrain))]
    public class HeightmapTerrainEditor : Editor
    {
        /// <summary>Varsayılan inspector'ın altına butonları çizer.</summary>
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var heightmapTerrain = (HeightmapTerrain)target;
            EditorGUILayout.Space();
            EditorGUILayout.HelpBox("Sıra: 1) Yükseklik  2) Dokular (Procedural Terrain Painter)  3) Bitkiler (Vegetation Spawner)", MessageType.Info);

            if (GUILayout.Button("1) Yüksekliği Üret", GUILayout.Height(28))) GenerateHeights(heightmapTerrain);
            if (GUILayout.Button("2) Dokuları Boya", GUILayout.Height(28))) PaintTextures();
            if (GUILayout.Button("3) Bitkileri Yerleştir", GUILayout.Height(28))) SpawnVegetation();
            GUI.backgroundColor = new Color(0.6f, 1f, 0.6f);
            if (GUILayout.Button("Hepsini Yap (1 + 2 + 3)", GUILayout.Height(34)))
            {
                GenerateHeights(heightmapTerrain);
                PaintTextures();
                SpawnVegetation();
            }
            GUI.backgroundColor = Color.white;
        }

        /// <summary>Yükseklikleri üretir (Undo ile geri alınabilir).</summary>
        static void GenerateHeights(HeightmapTerrain heightmapTerrain)
        {
            Undo.RegisterCompleteObjectUndo(heightmapTerrain.GetComponent<Terrain>().terrainData, "Terrain yükseklik");
            heightmapTerrain.Generate();
        }

        /// <summary>Sahnedeki Procedural Terrain Painter'ı yeniden çalıştırır.</summary>
        static void PaintTextures()
        {
            var painter = Object.FindAnyObjectByType<TerrainPainter>();
            if (painter) painter.RepaintAll(true);
        }

        /// <summary>Sahnedeki Vegetation Spawner'ı yeniden çalıştırır.</summary>
        static void SpawnVegetation()
        {
            var spawner = Object.FindAnyObjectByType<VegetationSpawner>();
            if (spawner) spawner.Respawn();
        }
    }
}
