using UnityEngine;

namespace Teknokent.TerrainTools
{
    /// <summary>
    /// Terrain yüksekliğini iki yolla üretir: yükseklik haritası (beyaz = yüksek, siyah = alçak)
    /// ya da prosedürel Perlin gürültüsü (fBm, üst üste katmanlı gürültü).
    /// Ardından Procedural Terrain Painter dokuları, Vegetation Spawner ağaç ve çimleri bu yüksekliğe göre yerleştirir.
    /// </summary>
    [RequireComponent(typeof(Terrain))]
    public class HeightmapTerrain : MonoBehaviour
    {
        /// <summary>Yüksekliğin nereden üretileceği.</summary>
        public enum Source { Heightmap, PerlinNoise }

        /// <summary>Yükseklik kaynağı: yükseklik haritası ya da Perlin gürültüsü.</summary>
        public Source source = Source.Heightmap;

        /// <summary>Yükseklik haritası. Read/Write açık, sıkıştırmasız gri tonlamalı bir görsel olmalı.</summary>
        public Texture2D heightmap;
        /// <summary>8 bit görsellerdeki basamaklanmayı yumuşatmak için bulanıklaştırma adımı sayısı.</summary>
        [Range(0, 6)] public int smoothPasses = 2;
        /// <summary>Yükseklik eğrisi. 1'den büyükse dağlar sivrilir, küçükse yayvanlaşır.</summary>
        [Range(0.2f, 3f)] public float contrast = 1f;

        /// <summary>Perlin gürültüsünün tohumu. Değiştirince farklı bir ada çıkar.</summary>
        public int seed = 1234;
        /// <summary>Gürültü ölçeği. Küçüldükçe dağlar genişler.</summary>
        public float noiseScale = 0.004f;
        /// <summary>Üst üste eklenen gürültü katmanı sayısı (detay).</summary>
        [Range(1, 8)] public int octaves = 5;
        /// <summary>Her katmanın bir öncekine göre etkisi.</summary>
        [Range(0.1f, 0.9f)] public float persistence = 0.48f;
        /// <summary>Her katmanın bir öncekine göre sıklığı.</summary>
        [Range(1.5f, 3f)] public float lacunarity = 2f;
        /// <summary>Kenarları denize indirerek ada şekli verir.</summary>
        public bool islandFalloff = true;

        /// <summary>Tüm yüksekliklere eklenen taban değeri (deniz tabanı).</summary>
        [Range(0f, 0.2f)] public float baseHeight = 0.0f;

        /// <summary>Seçili kaynağa göre yükseklikleri üretip terrain'e yazar.</summary>
        public void Generate()
        {
            Terrain terrain = GetComponent<Terrain>();
            TerrainData terrainData = terrain.terrainData;
            int resolution = terrainData.heightmapResolution;
            float[,] heights = source == Source.Heightmap && heightmap ? FromHeightmap(resolution) : FromNoise(resolution);
            terrainData.SetHeights(0, 0, heights);
            terrain.Flush();
        }

        /// <summary>Yükseklik haritasındaki gri tonları yüksekliğe çevirir.</summary>
        float[,] FromHeightmap(int resolution)
        {
            float[,] heights = new float[resolution, resolution];
            for (int y = 0; y < resolution; y++)
            for (int x = 0; x < resolution; x++)
            {
                float u = x / (float)(resolution - 1);
                float v = y / (float)(resolution - 1);
                float gray = heightmap.GetPixelBilinear(u, v).grayscale;
                heights[y, x] = baseHeight + Mathf.Pow(gray, contrast) * (1f - baseHeight);
            }
            for (int i = 0; i < smoothPasses; i++) heights = Blur(heights, resolution);
            return heights;
        }

        /// <summary>Katmanlı Perlin gürültüsünden ada şeklinde yükseklik üretir.</summary>
        float[,] FromNoise(int resolution)
        {
            float[,] heights = new float[resolution, resolution];
            var random = new System.Random(seed);
            Vector2 offset = new Vector2(random.Next(-10000, 10000), random.Next(-10000, 10000));
            float size = GetComponent<Terrain>().terrainData.size.x;
            for (int y = 0; y < resolution; y++)
            for (int x = 0; x < resolution; x++)
            {
                float worldX = x / (float)(resolution - 1) * size;
                float worldY = y / (float)(resolution - 1) * size;
                float amplitude = 1f, frequency = noiseScale, sum = 0f, total = 0f;
                for (int octave = 0; octave < octaves; octave++)
                {
                    sum += Mathf.PerlinNoise(worldX * frequency + offset.x, worldY * frequency + offset.y) * amplitude;
                    total += amplitude;
                    amplitude *= persistence;
                    frequency *= lacunarity;
                }
                float noise = sum / total;
                if (islandFalloff)
                {
                    float dx = x / (float)(resolution - 1) * 2f - 1f;
                    float dy = y / (float)(resolution - 1) * 2f - 1f;
                    float distance = Mathf.Clamp01(Mathf.Sqrt(dx * dx + dy * dy));
                    noise *= 1f - Mathf.SmoothStep(0.55f, 1f, distance);
                }
                noise = Mathf.Pow(Mathf.Clamp01((noise - 0.25f) / 0.6f), 1.6f);
                heights[y, x] = baseHeight + noise * (1f - baseHeight);
            }
            return heights;
        }

        /// <summary>Her noktayı komşularının ortalamasıyla yumuşatır.</summary>
        static float[,] Blur(float[,] source, int resolution)
        {
            float[,] result = new float[resolution, resolution];
            for (int y = 0; y < resolution; y++)
            for (int x = 0; x < resolution; x++)
            {
                float sum = 0;
                int count = 0;
                for (int offsetY = -1; offsetY <= 1; offsetY++)
                for (int offsetX = -1; offsetX <= 1; offsetX++)
                {
                    int sampleX = x + offsetX, sampleY = y + offsetY;
                    if (sampleX < 0 || sampleY < 0 || sampleX >= resolution || sampleY >= resolution) continue;
                    sum += source[sampleY, sampleX];
                    count++;
                }
                result[y, x] = sum / count;
            }
            return result;
        }
    }
}
