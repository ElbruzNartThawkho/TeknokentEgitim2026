using UnityEngine;

namespace Teknokent.Examples
{
    /// <summary>Objeyi iki nokta arasında gidip getirir ve gittiği yöne çevirir.</summary>
    public class PingPongMover : MonoBehaviour
    {
        /// <summary>Başlangıç noktasından ne kadar uzağa gideceği (dünya uzayında).</summary>
        public Vector3 offset = new Vector3(4, 0, 0);
        /// <summary>Hareket hızı (metre/saniye).</summary>
        public float speed = 1.2f;
        /// <summary>Gittiği yöne dönsün mü.</summary>
        public bool faceDirection = true;

        /// <summary>İlk konum.</summary>
        Vector3 startPosition;

        void Start() => startPosition = transform.position;

        void Update()
        {
            float length = offset.magnitude;
            if (length < 0.001f) return;
            float t = Mathf.PingPong(Time.time * speed / length, 1f);
            Vector3 previous = transform.position;
            transform.position = startPosition + offset * t;
            Vector3 direction = transform.position - previous;
            direction.y = 0;
            if (faceDirection && direction.sqrMagnitude > 0.000001f) transform.rotation = Quaternion.LookRotation(direction);
        }
    }
}
