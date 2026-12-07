using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Teknokent.Game
{
    /// <summary>
    /// İsabet efektleri. Duvara / objeye çarpan topta delik decal'ı, insana çarpan topta
    /// boya lekesi decal'ı ve paintball patlaması oluşturur. Decal'lar vurulan objenin alt objesi olur,
    /// yüzeye göre döner ve bir süre sonra solarak kaybolur.
    /// </summary>
    public class ImpactEffects : MonoBehaviour
    {
        /// <summary>Sahnedeki tek ImpactEffects (toplar buna haber verir).</summary>
        public static ImpactEffects Instance { get; private set; }

        /// <summary>Duvar / obje isabetinde çıkan mermi deliği decal prefab'ı.</summary>
        public DecalProjector bulletHolePrefab;
        /// <summary>İnsan isabetinde çıkan beyaz boya lekesi decal prefab'ı.</summary>
        public DecalProjector paintSplatPrefab;
        /// <summary>İnsan isabetinde oynayan paintball patlaması parçacığı.</summary>
        public ParticleSystem paintBurstPrefab;

        /// <summary>Mermi deliğinin rastgele boyut aralığı (metre).</summary>
        public Vector2 holeSize = new Vector2(0.1f, 0.14f);
        /// <summary>Boya lekesinin rastgele boyut aralığı (metre).</summary>
        public Vector2 splatSize = new Vector2(0.25f, 0.4f);
        /// <summary>Decal'ın solmaya başlamadan önce kalacağı süre (saniye).</summary>
        public float decalLifetime = 10f;
        /// <summary>Decal'ın solma süresi (saniye).</summary>
        public float fadeDuration = 2f;
        /// <summary>Ragdoll'a uygulanacak darbe kuvveti.</summary>
        public float hitForce = 25f;

        void Awake() => Instance = this;

        /// <summary>Bir top bir şeye çarptığında çağrılır.</summary>
        public void OnHit(RaycastHit hit, Vector3 velocity)
        {
            var enemy = hit.collider.GetComponentInParent<EnemyController>();
            if (enemy)
            {
                SpawnDecal(paintSplatPrefab, hit, Random.Range(splatSize.x, splatSize.y));
                if (paintBurstPrefab)
                {
                    var burst = Instantiate(paintBurstPrefab, hit.point, Quaternion.LookRotation(hit.normal));
                    Destroy(burst.gameObject, 2f);
                }
                enemy.Hit(hit.point, velocity.normalized * hitForce, hit.rigidbody);
            }
            else
            {
                SpawnDecal(bulletHolePrefab, hit, Random.Range(holeSize.x, holeSize.y));
            }
        }

        /// <summary>Yüzeye bakan bir decal oluşturur, vurulan objeye bağlar ve süresi dolunca soldurur.</summary>
        void SpawnDecal(DecalProjector prefab, RaycastHit hit, float size)
        {
            if (!prefab) return;
            Quaternion rotation = Quaternion.LookRotation(-hit.normal) * Quaternion.Euler(0, 0, Random.Range(0f, 360f));
            var decal = Instantiate(prefab, hit.point + hit.normal * 0.02f, rotation);
            decal.size = new Vector3(size, size, 0.12f);
            decal.pivot = Vector3.zero;
            decal.transform.SetParent(hit.collider.transform, true);
            decal.fadeFactor = 1f;
            DOTween.To(() => decal.fadeFactor, value => decal.fadeFactor = value, 0f, fadeDuration)
                .SetDelay(decalLifetime)
                .SetTarget(decal)
                .OnComplete(() => { if (decal) Destroy(decal.gameObject); });
        }
    }
}
