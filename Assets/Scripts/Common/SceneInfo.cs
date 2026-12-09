using TMPro;
using UnityEngine;

namespace Teknokent
{
    /// <summary>
    /// Örnek sahnelerde sol üstte sahne adını, tuşları ve değişen bir durum satırını gösterir.
    /// ESC ile örnek menüsüne dönmeyi EscapeToExamples yapar.
    /// </summary>
    public class SceneInfo : MonoBehaviour
    {
        /// <summary>Sahnenin başlığı.</summary>
        public string title = "Örnek";
        /// <summary>Kısa açıklama ve tuşlar.</summary>
        [TextArea(2, 10)] public string hints = "ESC: menü   N: notlar";
        /// <summary>Başlık, ipucu ve durum yazılarının çizildiği ekran yazısı.</summary>
        public TMP_Text infoLabel;

        /// <summary>Durum satırı (örneğin "Kapı açık").</summary>
        string status = "";

        void Start() => Refresh();

        /// <summary>Durum satırını değiştirir. UnityEvent'lerden de çağrılabilir.</summary>
        public void SetStatus(string text)
        {
            status = text;
            Refresh();
        }

        /// <summary>Ekran yazısını günceller.</summary>
        void Refresh()
        {
            if (!infoLabel) return;
            infoLabel.text = $"<b><size=120%>{title}</size></b>\n<size=85%>{hints}</size>" +
                             (string.IsNullOrEmpty(status) ? "" : $"\n<color=#FFD54A>{status}</color>");
        }
    }
}
