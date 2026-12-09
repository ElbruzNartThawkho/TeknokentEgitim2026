using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace Teknokent
{
    /// <summary>
    /// Bütün sahnelerde ESC'ye basınca örnek menüsüne (00_OrnekMenu) döner. Sahneye eklemek gerekmez:
    /// oyun başlarken kendini oluşturur ve sahneler arasında yaşar.
    /// Ana menü (Menu) hariç: orada ESC'yi kaset menüsü yönetir (alt ekrandaysa geri gelir, değilse örneklere döner).
    /// </summary>
    public class EscapeToExamples : MonoBehaviour
    {
        /// <summary>Dönülecek örnek menüsü sahnesi.</summary>
        public const string ExamplesScene = "00_OrnekMenu";
        /// <summary>ESC'yi kendisi yöneten sahneler.</summary>
        static readonly string[] SkipScenes = { ExamplesScene, "Menu" };

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Create()
        {
            if (!Application.CanStreamedLevelBeLoaded(ExamplesScene)) return;
            var go = new GameObject("ESC → Örnek Menüsü");
            go.AddComponent<EscapeToExamples>();
            DontDestroyOnLoad(go);
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame) return;
            if (System.Array.IndexOf(SkipScenes, SceneManager.GetActiveScene().name) >= 0) return;
            Load();
        }

        /// <summary>Zamanı ve fareyi normale döndürüp örnek menüsünü açar.</summary>
        public static void Load()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            SceneManager.LoadScene(ExamplesScene);
        }
    }
}
