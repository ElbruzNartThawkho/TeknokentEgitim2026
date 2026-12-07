using UnityEngine;

namespace Teknokent.Cinematics
{
    /// <summary>
    /// Orbit / Arc çekimi. Kamera hedefin etrafında yay çizer. "angle" Timeline Animation Track ile anime edilir.
    /// </summary>
    [ExecuteAlways]
    [DefaultExecutionOrder(-200)]
    public class OrbitAround : MonoBehaviour
    {
        /// <summary>Etrafında dönülecek obje.</summary>
        public Transform target;
        /// <summary>Hedefe yatay uzaklık.</summary>
        public float radius = 5f;
        /// <summary>Hedefin üstündeki yükseklik.</summary>
        public float height = 2f;
        /// <summary>Hedefin etrafındaki açı (derece). 0 = hedefin arkası.</summary>
        public float angle;
        /// <summary>Bakılan noktanın hedefe göre kaydırması.</summary>
        public Vector3 lookOffset = new Vector3(0, 1.2f, 0);

        void LateUpdate()
        {
            if (!target) return;
            Quaternion rotation = Quaternion.Euler(0, angle, 0);
            transform.position = target.position + rotation * (Vector3.back * radius) + Vector3.up * height;
            transform.rotation = Quaternion.LookRotation(target.position + lookOffset - transform.position);
        }
    }
}
