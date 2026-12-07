using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace Teknokent.Menu
{
    /// <summary>Dropdown seçeneklerini Localization tablosundan alır, dil değişince yeniler.</summary>
    [RequireComponent(typeof(TMP_Dropdown))]
    public class LocalizedDropdownOptions : MonoBehaviour
    {
        /// <summary>Seçeneklerin tablodaki karşılıkları (sırayla).</summary>
        public List<LocalizedString> options = new List<LocalizedString>();

        void OnEnable()
        {
            LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
            Refresh();
        }

        void OnDisable() => LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;

        /// <summary>Dil değişince seçenekleri yeniler.</summary>
        void OnLocaleChanged(Locale locale) => Refresh();

        /// <summary>Seçenek yazılarını etkin dile göre doldurur, seçili değeri korur.</summary>
        void Refresh()
        {
            var dropdown = GetComponent<TMP_Dropdown>();
            int value = dropdown.value;
            var list = new List<TMP_Dropdown.OptionData>();
            foreach (var option in options) list.Add(new TMP_Dropdown.OptionData(option.GetLocalizedString()));
            dropdown.ClearOptions();
            dropdown.AddOptions(list);
            dropdown.SetValueWithoutNotify(Mathf.Clamp(value, 0, list.Count - 1));
        }
    }
}
