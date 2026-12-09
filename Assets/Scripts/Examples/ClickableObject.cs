using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Teknokent.Examples
{
    /// <summary>
    /// 3D Raycaster örneği. Kameradaki Physics Raycaster sayesinde Collider'ı olan bu obje,
    /// UI butonları gibi fare olaylarını alır. Ne olacağı kodda değil, Inspector'daki UnityEvent'lerde seçilir.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class ClickableObject : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        /// <summary>Tıklanınca çalışacak olaylar (Inspector'dan bağlanır).</summary>
        public UnityEvent onClick = new UnityEvent();
        /// <summary>Fare üzerine gelince çalışacak olaylar.</summary>
        public UnityEvent onHoverEnter = new UnityEvent();
        /// <summary>Fare üzerinden çıkınca çalışacak olaylar.</summary>
        public UnityEvent onHoverExit = new UnityEvent();
        /// <summary>Fare üzerindeyken obje ne kadar büyüsün.</summary>
        public float hoverScale = 1.1f;

        /// <summary>Objenin ilk boyutu.</summary>
        Vector3 baseScale;

        void Awake() => baseScale = transform.localScale;

        /// <summary>Fare üzerine geldi: biraz büyü ve olayı çağır.</summary>
        public void OnPointerEnter(PointerEventData eventData)
        {
            transform.DOKill();
            transform.DOScale(baseScale * hoverScale, 0.15f);
            onHoverEnter.Invoke();
        }

        /// <summary>Fare üzerinden çıktı: eski boyuta dön ve olayı çağır.</summary>
        public void OnPointerExit(PointerEventData eventData)
        {
            transform.DOKill();
            transform.DOScale(baseScale, 0.15f);
            onHoverExit.Invoke();
        }

        /// <summary>Tıklandı: küçük bir zıplama yap ve olayı çağır.</summary>
        public void OnPointerClick(PointerEventData eventData)
        {
            transform.DOKill(true);
            transform.DOPunchScale(baseScale * 0.15f, 0.25f, 6);
            onClick.Invoke();
        }
    }
}
