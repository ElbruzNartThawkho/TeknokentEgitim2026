using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Teknokent
{
    /// <summary>
    /// 1-9 tuşları (veya Tab) ile sahnedeki örnek bölgelerin Cinemachine kameraları arasında geçiş yapar.
    /// </summary>
    public class CameraSwitcher : MonoBehaviour
    {
        /// <summary>Sırayla geçilecek kameralar.</summary>
        public CinemachineCamera[] cameras;
        /// <summary>Her kameranın ekranda yazacak adı.</summary>
        public string[] titles;
        /// <summary>Kamera listesinin yazıldığı ekran yazısı.</summary>
        public TMP_Text listLabel;

        /// <summary>Etkin kameranın sırası.</summary>
        int currentIndex;

        void Start() => Show(0);

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;
            for (int i = 0; i < cameras.Length && i < 9; i++)
                if (keyboard[(Key)((int)Key.Digit1 + i)].wasPressedThisFrame) Show(i);
            if (keyboard.tabKey.wasPressedThisFrame) Show((currentIndex + 1) % cameras.Length);
        }

        /// <summary>Verilen kamerayı etkin yapar ve listeyi günceller.</summary>
        public void Show(int index)
        {
            currentIndex = index;
            for (int i = 0; i < cameras.Length; i++) cameras[i].Priority = i == index ? 10 : 0;
            if (!listLabel) return;
            string text = "";
            for (int i = 0; i < cameras.Length; i++)
            {
                string title = i < titles.Length ? titles[i] : cameras[i].name;
                text += i == index ? $"<color=#FFD54A><b>[{i + 1}] {title}</b></color>\n" : $"<alpha=#99>[{i + 1}] {title}\n";
            }
            listLabel.text = text + "<alpha=#77><size=80%>Tab: sonraki</size>";
        }
    }
}
