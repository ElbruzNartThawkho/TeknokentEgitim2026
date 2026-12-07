using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace Teknokent.Menu
{
    /// <summary>
    /// 3D Raycaster örneği. Kameradaki PhysicsRaycaster sayesinde Collider'ı olan 3D objeler de
    /// UI butonları gibi IPointerEnter / IPointerClick olaylarını alır. Menüdeki kasetler bunu kullanır.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class Interactable3D : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
    {
        /// <summary>Seçilince objenin parent uzayında kayacağı miktar (raftan dışarı çıkma).</summary>
        public Vector3 hoverLocalOffset = new Vector3(0.032f, 0, 0);
        /// <summary>Seçilme / bırakılma animasyonunun süresi.</summary>
        public float hoverDuration = 0.25f;
        /// <summary>Kasetin etiketi. Videoya takarken etiketli yüz dışarıda kalır.</summary>
        public Transform label;
        /// <summary>Tıklanınca ek olarak çalışacak olaylar.</summary>
        public UnityEvent onClick = new UnityEvent();

        /// <summary>Bu objeyi yöneten menü (Start'ta atanır).</summary>
        [HideInInspector] public CassetteMenuController controller;

        /// <summary>Raftaki yerel konum ve dönüş.</summary>
        Vector3 restLocalPosition;
        Quaternion restLocalRotation;
        /// <summary>Şu an seçili mi.</summary>
        bool selected;

        /// <summary>Raftaki yerel konum.</summary>
        public Vector3 RestLocalPosition => restLocalPosition;
        /// <summary>Raftaki yerel dönüş.</summary>
        public Quaternion RestLocalRotation => restLocalRotation;

        /// <summary>Etiketin baktığı yön. Kasetin kendi eksenlerinden en yakın olanına oturtulur, böylece kaset çapraz durmaz.</summary>
        public Vector3 LabelDirection
        {
            get
            {
                if (!label) return -transform.parent.forward;
                Vector3 local = transform.InverseTransformDirection(label.position - transform.position);
                Vector3 absolute = new Vector3(Mathf.Abs(local.x), Mathf.Abs(local.y), Mathf.Abs(local.z));
                Vector3 axis = absolute.x >= absolute.y && absolute.x >= absolute.z ? new Vector3(Mathf.Sign(local.x), 0, 0)
                             : absolute.y >= absolute.z ? new Vector3(0, Mathf.Sign(local.y), 0)
                             : new Vector3(0, 0, Mathf.Sign(local.z));
                return transform.TransformDirection(axis);
            }
        }

        void Awake()
        {
            restLocalPosition = transform.localPosition;
            restLocalRotation = transform.localRotation;
        }

        /// <summary>Seçiliyse raftan dışarı kayar, değilse rafa geri döner.</summary>
        public void SetSelected(bool value)
        {
            if (selected == value) return;
            selected = value;
            transform.DOKill();
            transform.DOLocalMove(value ? restLocalPosition + hoverLocalOffset : restLocalPosition, hoverDuration).SetEase(Ease.OutCubic);
        }

        /// <summary>Animasyonları durdurup objeyi raftaki yerine koyar.</summary>
        public void ResetToRest()
        {
            selected = false;
            transform.DOKill();
            transform.localPosition = restLocalPosition;
            transform.localRotation = restLocalRotation;
        }

        /// <summary>Fare üzerine gelince menüye haber verir.</summary>
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (controller) controller.OnHover(this);
        }

        /// <summary>Tıklanınca menüye haber verir.</summary>
        public void OnPointerClick(PointerEventData eventData)
        {
            if (controller) controller.OnItemClicked(this);
        }
    }
}
