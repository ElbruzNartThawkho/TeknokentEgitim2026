using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization.Settings;

namespace Teknokent.Examples
{
    /// <summary>
    /// Etkin dili değiştirir. Butonlardan (UnityEvent) "tr" veya "en" koduyla çağrılır, 1 ve 2 tuşları da çalışır.
    /// Dil değişince sahnedeki tüm LocalizeStringEvent'ler kendi yazısını tablodan yeniden alır.
    /// </summary>
    public class LocaleSwitcher : MonoBehaviour
    {
        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;
            if (keyboard.digit1Key.wasPressedThisFrame) SetLocale("tr");
            if (keyboard.digit2Key.wasPressedThisFrame) SetLocale("en");
        }

        /// <summary>Verilen dil kodunu (tr, en) etkin dil yapar.</summary>
        public void SetLocale(string code)
        {
            var locale = LocalizationSettings.AvailableLocales.GetLocale(code);
            if (locale) LocalizationSettings.SelectedLocale = locale;
        }
    }
}
