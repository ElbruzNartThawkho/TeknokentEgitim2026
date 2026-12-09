using UnityEngine;
using UnityEngine.InputSystem;

namespace Teknokent.Examples
{
    /// <summary>
    /// Hazır Particle System efektleri arasında geçiş yapar: 1-5 tuşları bir hava efektini açar (diğerleri kapanır),
    /// 0 hepsini kapatır, Space patlama efektini oluşturur, J jel efektini baştan oynatır.
    /// </summary>
    public class WeatherSwitcher : MonoBehaviour
    {
        /// <summary>Hava efektleri (yağmur, kar, yaprak...). Aynı anda biri açık olur.</summary>
        public GameObject[] effects;
        /// <summary>Efektlerin ekranda yazan adları (effects ile aynı sırada).</summary>
        public string[] effectNames;
        /// <summary>Space ile oluşturulan patlama prefab'ı.</summary>
        public GameObject explosionPrefab;
        /// <summary>Patlamanın çıkacağı nokta.</summary>
        public Transform explosionPoint;
        /// <summary>Patlamanın kaç saniye sonra silineceği.</summary>
        public float explosionLifetime = 6f;
        /// <summary>J tuşuyla baştan oynatılan tek seferlik efekt (jel).</summary>
        public ParticleSystem gelEffect;
        /// <summary>Durumun yazılacağı sahne bilgisi kutusu.</summary>
        public SceneInfo sceneInfo;

        void Start() => Show(0);

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;
            if (keyboard.digit0Key.wasPressedThisFrame) Show(-1);
            for (int i = 0; i < effects.Length && i < 9; i++)
                if (keyboard[Key.Digit1 + i].wasPressedThisFrame) Show(i);
            if (keyboard.spaceKey.wasPressedThisFrame) Explode();
            if (keyboard.jKey.wasPressedThisFrame && gelEffect) gelEffect.Play(true);
        }

        /// <summary>Sıradaki efekti açar, diğerlerini kapatır. -1 hepsini kapatır.</summary>
        public void Show(int index)
        {
            for (int i = 0; i < effects.Length; i++)
                if (effects[i]) effects[i].SetActive(i == index);
            if (sceneInfo) sceneInfo.SetStatus(index >= 0 && index < effectNames.Length ? $"Hava: {effectNames[index]}" : "Hava: açık");
        }

        /// <summary>Patlama prefab'ını oluşturur ve bir süre sonra siler.</summary>
        public void Explode()
        {
            if (!explosionPrefab) return;
            var point = explosionPoint ? explosionPoint : transform;
            Destroy(Instantiate(explosionPrefab, point.position, point.rotation), explosionLifetime);
        }
    }
}
