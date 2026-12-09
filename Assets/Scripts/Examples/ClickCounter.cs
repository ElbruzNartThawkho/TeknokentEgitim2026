using TMPro;
using UnityEngine;

namespace Teknokent.Examples
{
    /// <summary>Kaç kez çağrıldığını sayıp bir yazıya basar. UnityEvent'lerden çağrılmak için yazıldı.</summary>
    public class ClickCounter : MonoBehaviour
    {
        /// <summary>Sayının yazılacağı yazı.</summary>
        public TMP_Text counterLabel;
        /// <summary>Sayının önüne yazılacak metin.</summary>
        public string prefix = "Tıklama: ";

        /// <summary>Şu ana kadarki sayı.</summary>
        int count;

        void Start() => Refresh();

        /// <summary>Sayıyı bir artırır.</summary>
        public void Increment()
        {
            count++;
            Refresh();
        }

        /// <summary>Sayıyı sıfırlar.</summary>
        public void ResetCount()
        {
            count = 0;
            Refresh();
        }

        /// <summary>Yazıyı günceller.</summary>
        void Refresh()
        {
            if (counterLabel) counterLabel.text = prefix + count;
        }
    }
}
