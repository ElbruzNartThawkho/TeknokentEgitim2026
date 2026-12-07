using DG.Tweening;
using UnityEngine;

namespace Teknokent.Menu
{
    /// <summary>
    /// Ayarlar menüsünün ikinci yaklaşımı. Defterin üst kapağı spiral etrafında DOTween ile açılır,
    /// içindeki World Space Canvas'ta ayarlar görünür.
    /// </summary>
    public class NotebookSettings : MonoBehaviour
    {
        /// <summary>Dönen üst kapak.</summary>
        public Transform cover;
        /// <summary>Kapak kapalıyken yerel dönüşü.</summary>
        public Vector3 closedEuler = Vector3.zero;
        /// <summary>Kapak açıkken yerel dönüşü.</summary>
        public Vector3 openEuler = new Vector3(0, 0, 178.6f);
        /// <summary>Kapağın hangi yöne döneceği. Ters açılıyorsa bu kutuyu değiştirin.</summary>
        public bool reverseDirection = true;
        /// <summary>Sayfadaki ayarların CanvasGroup'u (açılınca görünür olur).</summary>
        public CanvasGroup pageGroup;
        /// <summary>Kapağın açılma / kapanma süresi.</summary>
        public float duration = 0.8f;

        void Awake()
        {
            cover.localEulerAngles = closedEuler;
            SetPage(false);
        }

        /// <summary>Sayfayı görünür ve tıklanabilir yapar / gizler.</summary>
        void SetPage(bool visible)
        {
            pageGroup.alpha = visible ? 1 : 0;
            pageGroup.interactable = visible;
            pageGroup.blocksRaycasts = visible;
        }

        /// <summary>Kapağı açar, sonra sayfayı gösterir.</summary>
        public Sequence Open()
        {
            Sequence sequence = DOTween.Sequence();
            sequence.Append(cover.DOLocalRotate(OpenDelta(), duration, RotateMode.LocalAxisAdd).SetEase(Ease.InOutCubic));
            sequence.AppendCallback(() => SetPage(true));
            sequence.Join(pageGroup.DOFade(1, 0.3f).From(0));
            return sequence;
        }

        /// <summary>Sayfayı gizler, sonra kapağı kapatır.</summary>
        public Sequence Close()
        {
            Sequence sequence = DOTween.Sequence();
            sequence.Append(pageGroup.DOFade(0, 0.2f));
            sequence.AppendCallback(() => SetPage(false));
            sequence.Append(cover.DOLocalRotate(-OpenDelta(), duration, RotateMode.LocalAxisAdd).SetEase(Ease.InOutCubic));
            sequence.AppendCallback(() => cover.localEulerAngles = closedEuler);
            return sequence;
        }

        /// <summary>Kapalıdan açığa dönüş miktarı. Ters yönde 360 dereceden tamamlanır.</summary>
        Vector3 OpenDelta()
        {
            Vector3 delta = openEuler - closedEuler;
            if (reverseDirection) delta.z = delta.z > 0 ? delta.z - 360f : delta.z + 360f;
            return delta;
        }
    }
}
