using UnityEngine;

namespace Teknokent.Rigging
{
    /// <summary>
    /// Karakteri yol noktaları arasında döngüyle yürütür. Yükseklik FootIKGrounder tarafından ayarlanır.
    /// </summary>
    public class PathWalker : MonoBehaviour
    {
        /// <summary>Sırayla gidilecek yol noktaları.</summary>
        public Transform[] waypoints;
        /// <summary>Yürüme hızı (animasyonun adım hızıyla uyumlu olmalı).</summary>
        public float speed = 1.1f;
        /// <summary>Dönüş hızı.</summary>
        public float turnSpeed = 4f;
        /// <summary>Bir noktaya bu kadar yaklaşınca sıradakine geçilir.</summary>
        public float reachDistance = 0.3f;

        /// <summary>Gidilen yol noktasının sırası.</summary>
        int waypointIndex;

        void Update()
        {
            if (waypoints == null || waypoints.Length == 0) return;
            Vector3 toTarget = waypoints[waypointIndex].position - transform.position;
            toTarget.y = 0;
            if (toTarget.magnitude < reachDistance)
            {
                waypointIndex = (waypointIndex + 1) % waypoints.Length;
                return;
            }
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(toTarget), turnSpeed * Time.deltaTime);
            // Hedef çok yandaysa önce dön, sonra yürü (noktanın etrafında dönüp durmasın)
            if (Vector3.Angle(transform.forward, toTarget) < 60f)
                transform.position += transform.forward * (speed * Time.deltaTime);
        }
    }
}
