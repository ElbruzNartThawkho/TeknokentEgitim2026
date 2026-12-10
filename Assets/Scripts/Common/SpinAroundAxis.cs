using DG.Tweening;
using UnityEngine;

namespace Teknokent.Common
{
    /// <summary>
    /// Objeyi DOTween ile seçilen eksen etrafında sürekli döndürür.
    /// Eksen ve hız Inspector'dan ayarlanır; oyun çalışırken değiştirilirse hemen uygulanır.
    /// </summary>
    public class SpinAroundAxis : MonoBehaviour
    {
        /// <summary>Dönüş ekseni. (0,1,0) = Y ekseni.</summary>
        public Vector3 axis = Vector3.up;
        /// <summary>Dönüş hızı (derece/saniye). Eksi değer ters yöne döndürür.</summary>
        public float degreesPerSecond = 5f;
        /// <summary>
        /// World: dünya ekseni (eğik bir kamera yere paralel döner).
        /// Self: objenin kendi ekseni (eğikse eğik eksen etrafında döner).
        /// </summary>
        public Space space = Space.World;
        /// <summary>Time.timeScale'den etkilenmesin mi (oyun duraklatılınca da dönsün).</summary>
        public bool ignoreTimeScale = true;

        /// <summary>Çalışan dönüş tween'i.</summary>
        Tween spin;

        void OnEnable() => StartSpin();

        void OnDisable() => spin?.Kill();

        void OnValidate()
        {
            if (Application.isPlaying && isActiveAndEnabled) StartSpin();
        }

        /// <summary>Mevcut tween'i durdurup ayarlara göre yeniden başlatır.</summary>
        void StartSpin()
        {
            spin?.Kill();
            if (Mathf.Approximately(degreesPerSecond, 0f) || axis == Vector3.zero) return;

            // Bir tam tur (360°) ne kadar sürüyorsa o sürede döndür, sonsuz tekrarla.
            float duration = 360f / Mathf.Abs(degreesPerSecond);
            Vector3 fullTurn = axis.normalized * (360f * Mathf.Sign(degreesPerSecond));
            RotateMode mode = space == Space.World ? RotateMode.WorldAxisAdd : RotateMode.LocalAxisAdd;

            spin = transform.DORotate(fullTurn, duration, mode)
                .SetEase(Ease.Linear)
                .SetLoops(-1, LoopType.Restart)
                .SetUpdate(ignoreTimeScale)
                .SetLink(gameObject);
        }
    }
}
