using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Teknokent
{
    /// <summary>
    /// Objeye yapıştırılan açıklama notu. Inspector'da sarı bir not kutusu olarak görünür (NoteEditor),
    /// oyun sırasında N tuşuna basınca objenin üstünde, kameraya dönük bir yazı olarak açılır.
    /// </summary>
    public class Note : MonoBehaviour
    {
        /// <summary>Notun başlığı (oyunda kalın yazılır).</summary>
        public string title = "Not";
        /// <summary>Notun metni. Bu objenin ne yaptığını ve hangi paketi gösterdiğini anlatır.</summary>
        [TextArea(3, 12)] public string text = "";
        /// <summary>Oyunda yazının objeye göre konumu.</summary>
        public Vector3 labelOffset = new Vector3(0, 2f, 0);
        /// <summary>Oyunda yazının boyutu.</summary>
        public float labelSize = 1f;
        /// <summary>Not oyunda da objenin üstünde yazı olarak görünsün mü (kapalıysa sadece Inspector'da okunur).</summary>
        public bool showInGame = true;
        /// <summary>Oyun başlarken yazılar açık mı olsun (N tuşu ile hepsi birlikte açılıp kapanır).</summary>
        public bool visibleOnStart = true;

        /// <summary>Tüm notların oyundaki görünürlüğü.</summary>
        static bool labelsVisible;
        /// <summary>N tuşunun en son işlendiği kare (aynı karede birden çok not tuşu işlemesin diye).</summary>
        static int lastToggleFrame = -1;
        /// <summary>Notun oyundaki yazısı.</summary>
        TextMeshPro label;

        void Start()
        {
            if (!showInGame) return;
            if (visibleOnStart) labelsVisible = true;
            var labelObject = new GameObject($"Not: {title}"); // Objenin ölçeğinden etkilenmesin diye ayrı obje
            labelObject.transform.position = transform.position + labelOffset;
            label = labelObject.AddComponent<TextMeshPro>();
            label.text = $"<b>{title}</b>\n<size=70%>{text}</size>";
            label.fontSize = 2.2f * labelSize;
            label.alignment = TextAlignmentOptions.Center;
            label.rectTransform.sizeDelta = new Vector2(4f * labelSize, 2f * labelSize);
            label.textWrappingMode = TextWrappingModes.Normal;
            label.color = new Color(1f, 0.93f, 0.6f);
            label.outlineWidth = 0.2f;
            label.outlineColor = new Color32(0, 0, 0, 200);
        }

        void OnDestroy()
        {
            if (label) Destroy(label.gameObject);
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.nKey.wasPressedThisFrame && lastToggleFrame != Time.frameCount)
            {
                lastToggleFrame = Time.frameCount;
                labelsVisible = !labelsVisible;
            }
            if (!label) return;
            label.gameObject.SetActive(labelsVisible);
            if (labelsVisible && Camera.main)
            {
                label.transform.position = transform.position + labelOffset;
                label.transform.rotation = Camera.main.transform.rotation;
            }
        }
    }
}
