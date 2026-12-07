using UnityEngine;
using UnityEngine.InputSystem;

namespace Teknokent.Rigging
{
    /// <summary>
    /// Nişan hedefini farenin (ya da ekran ortasının) gösterdiği noktaya taşır.
    /// Karakterin Multi-Aim (bel, göğüs, kafa, silah) constraint'leri bu objeye bakar.
    /// </summary>
    public class AimTarget : MonoBehaviour
    {
        /// <summary>Raycast'in atıldığı kamera (boşsa ana kamera).</summary>
        public Camera aimCamera;
        /// <summary>Açıksa ekranın ortasına, kapalıysa farenin olduğu yere nişan alınır.</summary>
        public bool useScreenCenter;
        /// <summary>Raycast'in çarpabileceği layer'lar (karakterin kendisi hariç tutulmalı).</summary>
        public LayerMask aimMask = ~0;
        /// <summary>Hiçbir şeye çarpmazsa hedefin kameradan uzaklığı.</summary>
        public float fallbackDistance = 20f;
        /// <summary>Hedefin yeni noktaya ne kadar hızlı kayacağı.</summary>
        public float followSpeed = 20f;

        void Update()
        {
            if (!aimCamera) aimCamera = Camera.main;
            if (!aimCamera) return;

            Vector2 screenPoint = useScreenCenter || Mouse.current == null
                ? new Vector2(Screen.width * 0.5f, Screen.height * 0.5f)
                : Mouse.current.position.ReadValue();
            Ray ray = aimCamera.ScreenPointToRay(screenPoint);
            Vector3 point = Physics.Raycast(ray, out RaycastHit hit, 200f, aimMask, QueryTriggerInteraction.Ignore)
                ? hit.point
                : ray.GetPoint(fallbackDistance);
            transform.position = Vector3.Lerp(transform.position, point, followSpeed * Time.deltaTime);
        }
    }
}
