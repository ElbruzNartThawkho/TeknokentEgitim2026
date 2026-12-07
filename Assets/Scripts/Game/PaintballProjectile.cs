using UnityEngine;

namespace Teknokent.Game
{
    /// <summary>
    /// Küçük beyaz paintball topu. Her karede gideceği yola raycast atar (hızlı objeler duvarı delip geçmesin diye),
    /// bir şeye çarpınca ImpactEffects'e haber verir ve yok olur.
    /// </summary>
    public class PaintballProjectile : MonoBehaviour
    {
        /// <summary>Topun çıkış hızı (metre/saniye).</summary>
        public float speed = 55f;
        /// <summary>Topa uygulanan yerçekimi.</summary>
        public float gravity = 3f;
        /// <summary>Hiçbir şeye çarpmazsa bu süre sonunda yok olur (saniye).</summary>
        public float lifetime = 3f;
        /// <summary>Topun çarpabileceği layer'lar.</summary>
        public LayerMask hitMask = ~0;

        /// <summary>Topun anlık hızı.</summary>
        Vector3 velocity;
        /// <summary>Topun ömrü.</summary>
        float age;

        /// <summary>Topu verilen yöne fırlatır.</summary>
        public void Launch(Vector3 direction, LayerMask mask)
        {
            hitMask = mask;
            velocity = direction.normalized * speed;
        }

        void Update()
        {
            float deltaTime = Time.deltaTime;
            Vector3 step = velocity * deltaTime;
            velocity += Vector3.down * (gravity * deltaTime);

            if (Physics.Raycast(transform.position, step, out RaycastHit hit, step.magnitude, hitMask, QueryTriggerInteraction.Ignore))
            {
                if (ImpactEffects.Instance) ImpactEffects.Instance.OnHit(hit, velocity);
                Destroy(gameObject);
                return;
            }
            transform.position += step;
            age += deltaTime;
            if (age > lifetime) Destroy(gameObject);
        }
    }
}
