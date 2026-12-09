using DG.Tweening;
using UnityEngine;

namespace Teknokent.Examples
{
    /// <summary>Objenin rengini değiştirir. UnityEvent'lerden çağrılmak için yazıldı.</summary>
    public class ColorChanger : MonoBehaviour
    {
        /// <summary>Rengi değişecek renderer (boşsa bu objedeki).</summary>
        public Renderer targetRenderer;
        /// <summary>Sırayla geçilecek renkler.</summary>
        public Color[] colors = { Color.white, new Color(1f, 0.4f, 0.3f), new Color(0.3f, 0.8f, 1f), new Color(0.5f, 1f, 0.4f) };

        /// <summary>Şu anki rengin sırası.</summary>
        int colorIndex;

        void Awake()
        {
            if (!targetRenderer) targetRenderer = GetComponent<Renderer>();
        }

        /// <summary>Listedeki bir sonraki renge yumuşakça geçer.</summary>
        public void NextColor()
        {
            colorIndex = (colorIndex + 1) % colors.Length;
            targetRenderer.material.DOColor(colors[colorIndex], "_BaseColor", 0.3f);
        }

        /// <summary>Rastgele bir renge geçer.</summary>
        public void RandomColor()
        {
            targetRenderer.material.DOColor(Random.ColorHSV(0f, 1f, 0.5f, 1f, 0.8f, 1f), "_BaseColor", 0.3f);
        }
    }
}
