using DG.Tweening;
using UnityEngine;

namespace Teknokent.Examples
{
    /// <summary>Kapıyı menteşesi etrafında açar / kapatır. UnityEvent'lerden çağrılmak için yazıldı.</summary>
    public class DoorToggle : MonoBehaviour
    {
        /// <summary>Kapı açıkken menteşenin yerel dönüşü.</summary>
        public Vector3 openEuler = new Vector3(0, 100, 0);
        /// <summary>Açılma / kapanma süresi.</summary>
        public float duration = 0.6f;
        /// <summary>Durumun yazılacağı sahne bilgi kutusu (isteğe bağlı).</summary>
        public SceneInfo sceneInfo;

        /// <summary>Kapı şu an açık mı.</summary>
        bool open;
        /// <summary>Kapalıyken yerel dönüş.</summary>
        Vector3 closedEuler;

        void Awake() => closedEuler = transform.localEulerAngles;

        /// <summary>Açıksa kapatır, kapalıysa açar.</summary>
        public void Toggle()
        {
            open = !open;
            transform.DOKill();
            transform.DOLocalRotate(open ? openEuler : closedEuler, duration).SetEase(open ? Ease.OutBack : Ease.InOutSine);
            if (sceneInfo) sceneInfo.SetStatus(open ? "Kapı açık" : "Kapı kapalı");
        }
    }
}
