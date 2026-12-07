using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;

namespace Teknokent.Menu
{
    /// <summary>
    /// Localization paketi örneği. Dropdown'u projedeki dillerle doldurur; seçim değişince
    /// LocalizationSettings.SelectedLocale değişir ve sahnedeki tüm LocalizeStringEvent'ler kendini günceller.
    /// </summary>
    [RequireComponent(typeof(TMP_Dropdown))]
    public class LanguageDropdown : MonoBehaviour
    {
        /// <summary>Dilleri listeleyen dropdown.</summary>
        TMP_Dropdown dropdown;

        IEnumerator Start()
        {
            dropdown = GetComponent<TMP_Dropdown>();
            yield return LocalizationSettings.InitializationOperation;

            var locales = LocalizationSettings.AvailableLocales.Locales;
            var options = new List<TMP_Dropdown.OptionData>();
            int selected = 0;
            for (int i = 0; i < locales.Count; i++)
            {
                var identifier = locales[i].Identifier;
                string localeName = identifier.CultureInfo != null ? identifier.CultureInfo.NativeName : locales[i].LocaleName;
                options.Add(new TMP_Dropdown.OptionData(char.ToUpper(localeName[0]) + localeName.Substring(1)));
                if (locales[i] == LocalizationSettings.SelectedLocale) selected = i;
            }
            dropdown.ClearOptions();
            dropdown.AddOptions(options);
            dropdown.SetValueWithoutNotify(selected);
            dropdown.onValueChanged.AddListener(OnLanguageSelected);
        }

        /// <summary>Seçilen dili etkin dil yapar.</summary>
        void OnLanguageSelected(int index)
        {
            LocalizationSettings.SelectedLocale = LocalizationSettings.AvailableLocales.Locales[index];
        }
    }
}
