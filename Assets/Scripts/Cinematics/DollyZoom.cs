using Unity.Cinemachine;
using UnityEngine;

namespace Teknokent.Cinematics
{
    /// <summary>
    /// Dolly Zoom (Vertigo / Hitchcock efekti). Kamera hedefe yaklaşırken görüş açısı (FOV) genişler.
    /// Hedefin ekrandaki boyutu sabit kalır ama arka plan esner.
    /// Formül: genişlik = 2 * mesafe * tan(FOV / 2) sabit tutulur → FOV = 2 * atan(genişlik / (2 * mesafe)).
    /// "progress" alanı Timeline'daki Animation Track ile 0'dan 1'e anime edilir.
    /// </summary>
    [ExecuteAlways]
    [DefaultExecutionOrder(-200)]
    [RequireComponent(typeof(CinemachineCamera))]
    public class DollyZoom : MonoBehaviour
    {
        /// <summary>Kameranın baktığı nokta (genellikle kafa kemiği).</summary>
        public Transform target;
        /// <summary>Hedefin etrafında ekranda sabit kalacak alanın genişliği (metre).</summary>
        public float frameWidth = 1.2f;
        /// <summary>Efektin başındaki kamera mesafesi.</summary>
        public float startDistance = 6f;
        /// <summary>Efektin sonundaki kamera mesafesi.</summary>
        public float endDistance = 1.2f;
        /// <summary>Efektin ilerlemesi (0 = başlangıç, 1 = son). Timeline ile anime edilir.</summary>
        [Range(0f, 1f)] public float progress;
        /// <summary>Yön hesabında kullanılacak obje (boşsa hedef). Kemik yerine karakterin kökünü verin.</summary>
        public Transform orientation;
        /// <summary>Kameranın hedefe hangi yönden bakacağı (orientation objesinin yerel uzayında).</summary>
        public Vector3 localDirection = new Vector3(0, 0.1f, 1f);
        /// <summary>Bakılan noktaya eklenecek kaydırma.</summary>
        public Vector3 targetOffset = Vector3.zero;

        /// <summary>Lens'i değiştirilen Cinemachine kamerası.</summary>
        CinemachineCamera cinemachineCamera;

        void LateUpdate() => Apply();
        void OnValidate() => Apply();

        /// <summary>İlerlemeye göre kamera konumunu ve FOV'u hesaplar.</summary>
        public void Apply()
        {
            if (!target) return;
            if (!cinemachineCamera) cinemachineCamera = GetComponent<CinemachineCamera>();

            float t = Mathf.SmoothStep(0f, 1f, progress);
            float distance = Mathf.Lerp(startDistance, endDistance, t);

            Transform space = orientation ? orientation : target;
            Vector3 focus = target.position + space.TransformDirection(targetOffset);
            Vector3 direction = space.TransformDirection(localDirection.normalized);
            transform.position = focus + direction * distance;
            transform.rotation = Quaternion.LookRotation(focus - transform.position, Vector3.up);

            float fov = 2f * Mathf.Atan(frameWidth / (2f * distance)) * Mathf.Rad2Deg;
            var lens = cinemachineCamera.Lens;
            lens.FieldOfView = Mathf.Clamp(fov, 1f, 170f);
            cinemachineCamera.Lens = lens;
        }
    }
}
