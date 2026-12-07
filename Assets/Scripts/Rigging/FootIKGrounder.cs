using UnityEngine;
using UnityEngine.Animations.Rigging;

namespace Teknokent.Rigging
{
    /// <summary>
    /// Yürürken ayağı yere basan karakter (Animation Rigging ile Foot IK).
    /// Rig 1 (Multi-Parent): Takipçi objeler animasyondaki ayak kemiğini kopyalar; IK'dan önce çalıştığı için
    /// animasyonun orijinal ayak konumunu verir.
    /// Rig 2 (Two Bone IK): Bacak, hedef objeye uzanır.
    /// Bu script her karede takipçinin altına raycast atar; hedefi zeminin üstüne, yüzey normali yönünde ayak
    /// bileği yüksekliğinde koyar, animasyondaki adım yüksekliğini ekler ve ayağı eğime yaslar.
    /// Karakterin tabanı (pelvis) alçakta kalan ayağa göre indirilir, böylece öteki bacak bükülerek basamağa basar.
    /// </summary>
    [DefaultExecutionOrder(100)]
    public class FootIKGrounder : MonoBehaviour
    {
        /// <summary>Animasyondaki sol ayağı kopyalayan takipçi.</summary>
        public Transform leftTracker;
        /// <summary>Animasyondaki sağ ayağı kopyalayan takipçi.</summary>
        public Transform rightTracker;
        /// <summary>Sol bacağın Two Bone IK hedefi.</summary>
        public Transform leftTarget;
        /// <summary>Sağ bacağın Two Bone IK hedefi.</summary>
        public Transform rightTarget;
        /// <summary>Sol bacağın Two Bone IK constraint'i.</summary>
        public TwoBoneIKConstraint leftIK;
        /// <summary>Sağ bacağın Two Bone IK constraint'i.</summary>
        public TwoBoneIKConstraint rightIK;
        /// <summary>Zemin olarak kabul edilen layer'lar.</summary>
        public LayerMask groundMask = 1;
        /// <summary>Raycast'in karakterin tabanından ne kadar yukarıdan başlayacağı (basamak yüksekliğinden büyük olmalı).</summary>
        public float rayHeight = 0.8f;
        /// <summary>Raycast uzunluğu.</summary>
        public float rayLength = 1.6f;
        /// <summary>Karakterin tabanının (pelvis) yeni yüksekliğe ne kadar hızlı ineceği / çıkacağı.</summary>
        public float bodySmooth = 10f;
        /// <summary>Ayak bileğinin yerden yüksekliği. 0 ise başlangıçta animasyondan ölçülür.</summary>
        public float ankleHeight;
        /// <summary>IK'nın etkisi (0 = sadece animasyon, 1 = tam IK).</summary>
        [Range(0f, 1f)] public float ikWeight = 1f;

        /// <summary>Karakterin tabanının yumuşatılmış yüksekliği.</summary>
        float groundY;
        /// <summary>Ayak bileği yüksekliği ölçüldü mü.</summary>
        bool calibrated;

        void Start()
        {
            groundY = transform.position.y;
        }

        void LateUpdate()
        {
            float baseY = transform.position.y;
            if (!calibrated && Time.frameCount > 2)
            {
                if (ankleHeight <= 0f) ankleHeight = Mathf.Max(0.02f, Mathf.Min(leftTracker.position.y, rightTracker.position.y) - baseY);
                calibrated = true;
            }

            bool leftHit = Probe(leftTracker, out RaycastHit leftGround);
            bool rightHit = Probe(rightTracker, out RaycastHit rightGround);

            float desiredBase = baseY;
            if (leftHit && rightHit) desiredBase = Mathf.Min(leftGround.point.y, rightGround.point.y);
            else if (leftHit) desiredBase = leftGround.point.y;
            else if (rightHit) desiredBase = rightGround.point.y;
            groundY = Mathf.Lerp(groundY, desiredBase, bodySmooth * Time.deltaTime);
            Vector3 position = transform.position;
            position.y = groundY;
            transform.position = position;

            PlaceFoot(leftTracker, leftTarget, leftHit, leftGround, baseY);
            PlaceFoot(rightTracker, rightTarget, rightHit, rightGround, baseY);

            if (leftIK) leftIK.weight = ikWeight;
            if (rightIK) rightIK.weight = ikWeight;
        }

        /// <summary>Takipçinin hizasında, yukarıdan aşağı zemine raycast atar.</summary>
        bool Probe(Transform tracker, out RaycastHit hit)
        {
            Vector3 origin = tracker.position;
            origin.y = transform.position.y + rayHeight;
            return Physics.Raycast(origin, Vector3.down, out hit, rayLength, groundMask, QueryTriggerInteraction.Ignore);
        }

        /// <summary>Hedefi zeminin üstüne koyar, animasyondaki adım yüksekliğini ekler ve ayağı yüzeye yaslar.</summary>
        void PlaceFoot(Transform tracker, Transform target, bool grounded, RaycastHit ground, float baseY)
        {
            if (!grounded)
            {
                target.SetPositionAndRotation(tracker.position, tracker.rotation);
                return;
            }
            float stepLift = Mathf.Max(0f, tracker.position.y - baseY - ankleHeight);
            target.position = ground.point + ground.normal * ankleHeight + Vector3.up * stepLift;
            target.rotation = Quaternion.FromToRotation(Vector3.up, ground.normal) * tracker.rotation;
        }
    }
}
