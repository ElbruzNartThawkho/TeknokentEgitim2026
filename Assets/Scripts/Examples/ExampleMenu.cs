using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Teknokent.Examples
{
    /// <summary>
    /// Örnek sahnelerin listesi. Her sahne için bir buton oluşturur, butona basınca o sahneyi açar.
    /// </summary>
    public class ExampleMenu : MonoBehaviour
    {
        /// <summary>Listedeki bir sahne.</summary>
        [Serializable]
        public struct Entry
        {
            /// <summary>Build Settings'teki sahne adı.</summary>
            public string sceneName;
            /// <summary>Butonda yazacak ad.</summary>
            public string label;
            /// <summary>Butonun altındaki kısa açıklama.</summary>
            public string description;
        }

        /// <summary>Menüde gösterilecek sahneler.</summary>
        public Entry[] entries = Array.Empty<Entry>();
        /// <summary>Butonların ekleneceği liste (Vertical Layout Group).</summary>
        public RectTransform listRoot;
        /// <summary>Kopyalanacak örnek buton.</summary>
        public Button buttonTemplate;

        void Start()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            buttonTemplate.gameObject.SetActive(false);
            foreach (var entry in entries)
            {
                var button = Instantiate(buttonTemplate, listRoot);
                button.gameObject.SetActive(true);
                button.GetComponentInChildren<TMP_Text>().text = $"<b>{entry.label}</b>\n<size=70%>{entry.description}</size>";
                string sceneName = entry.sceneName;
                button.onClick.AddListener(() => SceneManager.LoadScene(sceneName));
            }
        }
    }
}
