using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.Serialization;

namespace Teknokent.Game
{
    /// <summary>
    /// Derste "önce / sonra" göstermek için URP Renderer Feature'larını oyun sırasında açıp kapatır.
    /// F: Silah duvarın içine girmesin. G: Düşmanları duvar arkasından gör.
    /// </summary>
    public class RenderFeatureToggle : MonoBehaviour
    {
        /// <summary>Feature'ların bulunduğu renderer asset'leri (PC ve Mobile).</summary>
        [FormerlySerializedAs("renderers")]
        public UniversalRendererData[] rendererAssets;
        /// <summary>Silah feature'larının adları.</summary>
        public string[] weaponFeatureNames = { "Silah_OndeCiz" };
        /// <summary>Bu ön ekle başlayan feature'lar da silah feature'ı sayılır (Silah_OndeCiz, Silah_Duzelt).</summary>
        public string weaponFeaturePrefix = "Silah_";
        /// <summary>Bu ön ekle başlayan feature'lar X-Ray olarak açılıp kapatılır.</summary>
        public string xrayFeaturePrefix = "Dusman_";
        /// <summary>Durumun yazılacağı ekran yazısı.</summary>
        [FormerlySerializedAs("label")]
        public TMP_Text statusLabel;

        /// <summary>Feature'ların açık olup olmadığı.</summary>
        bool weaponOn = true, xrayOn = true;

        void Start() => Apply();

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;
            if (keyboard.fKey.wasPressedThisFrame) { weaponOn = !weaponOn; Apply(); }
            if (keyboard.gKey.wasPressedThisFrame) { xrayOn = !xrayOn; Apply(); }
        }

        /// <summary>Feature'ları ve Weapon layer'ının opak geçişteki durumunu günceller.</summary>
        void Apply()
        {
            foreach (var data in rendererAssets)
            {
                if (!data) continue;
                foreach (var feature in data.rendererFeatures)
                {
                    if (!feature) continue;
                    if (System.Array.IndexOf(weaponFeatureNames, feature.name) >= 0 || feature.name.StartsWith(weaponFeaturePrefix)) feature.SetActive(weaponOn);
                    if (feature.name.StartsWith(xrayFeaturePrefix)) feature.SetActive(xrayOn);
                }
            }

            // Silah özelliği kapalıyken silah normal opak geçişte çizilsin ki duvarın içine girdiği görülsün
            int weaponLayer = LayerMask.NameToLayer("Weapon");
            foreach (var data in rendererAssets)
            {
                if (!data || weaponLayer < 0) continue;
                int mask = data.opaqueLayerMask;
                data.opaqueLayerMask = weaponOn ? mask & ~(1 << weaponLayer) : mask | (1 << weaponLayer);
                data.SetDirty();
            }

            if (statusLabel)
            {
                statusLabel.text =
                    $"<b>[F]</b> Silah duvar içine girmesin: {(weaponOn ? "<color=#7CFC7C>AÇIK</color>" : "<color=#FF6B6B>KAPALI</color>")}\n" +
                    $"<b>[G]</b> Düşmanı duvar arkasından gör: {(xrayOn ? "<color=#7CFC7C>AÇIK</color>" : "<color=#FF6B6B>KAPALI</color>")}\n" +
                    "<size=80%><b>[V]</b> TPS / FPS    <b>WASD</b> Yürü  <b>Shift</b> Koş  <b>Space</b> Zıpla  <b>Sol Tık</b> Ateş</size>";
            }
        }

        void OnDestroy()
        {
            // Editörde asset'ler kalıcı değiştiği için çıkışta varsayılana döndür
            weaponOn = true;
            xrayOn = true;
            statusLabel = null;
            Apply();
        }
    }
}
