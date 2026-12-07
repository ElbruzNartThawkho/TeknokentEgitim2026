using System.Collections;
using UnityEngine;
using UnityEngine.AI;

namespace Teknokent.Game
{
    /// <summary>
    /// NavMeshAgent ile devriye gezen düşman. Paintball topları üzerinde boya bırakır.
    /// Birkaç isabetten sonra tepki animasyonu yerine gerçek ragdoll açılır, karakter yere düşer,
    /// yerde durunca sırt üstü / yüz üstü durumuna uygun animasyonla kalkar ve devriyeye devam eder.
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class EnemyController : MonoBehaviour
    {
        /// <summary>Karakterin Animator'ü.</summary>
        public Animator animator;
        /// <summary>Kalça kemiği (ragdoll'un kökü).</summary>
        public Transform hips;
        /// <summary>Kafa kemiği (yere düşünce yatış yönünü bulmak için).</summary>
        public Transform head;

        /// <summary>Devriye noktaları. Agent bu noktalar arasında sırayla dolaşır.</summary>
        public Vector3[] patrolPoints;
        /// <summary>Yürüme hızı (NavMeshAgent'ın speed değerine yazılır).</summary>
        public float walkSpeed = 1.1f;

        /// <summary>Kaç isabette ragdoll olup düşeceği.</summary>
        public int hitsToFall = 3;
        /// <summary>Ragdoll en az bu kadar süre açık kalır.</summary>
        public float minRagdollTime = 1.5f;
        /// <summary>Ragdoll en fazla bu kadar süre açık kalır (karakter hâlâ kayıyor olsa bile).</summary>
        public float maxRagdollTime = 4f;
        /// <summary>Ragdoll pozundan kalkma animasyonuna geçiş süresi.</summary>
        public float blendToAnimTime = 0.5f;

        /// <summary>Animator'deki yürüme state'inin adı.</summary>
        public string walkState = "Walk";
        /// <summary>Sırt üstü yatarken kalkma state'inin adı.</summary>
        public string getUpFromBackState = "GetUpBack";
        /// <summary>Yüz üstü yatarken kalkma state'inin adı.</summary>
        public string getUpFromFrontState = "GetUpFront";
        /// <summary>Sırt üstü kalkma klibinin süresi.</summary>
        public float getUpFromBackLength = 2f;
        /// <summary>Yüz üstü kalkma klibinin süresi.</summary>
        public float getUpFromFrontLength = 2f;
        /// <summary>Sırt üstü kalkma klibinin ilk karesinde kalçadan kafaya yön (karakterin yerel uzayında).</summary>
        public Vector3 backClipHeadDir = Vector3.back;
        /// <summary>Yüz üstü kalkma klibinin ilk karesinde kalçadan kafaya yön (karakterin yerel uzayında).</summary>
        public Vector3 frontClipHeadDir = Vector3.forward;
        /// <summary>Sırt üstü kalkma klibinin ilk karesinde kalçanın köke göre yatay konumu.</summary>
        public Vector3 backClipHipsOffset;
        /// <summary>Yüz üstü kalkma klibinin ilk karesinde kalçanın köke göre yatay konumu.</summary>
        public Vector3 frontClipHipsOffset;

        /// <summary>Düşmanın o anki durumu.</summary>
        enum State { Patrol, Ragdoll, GettingUp }
        /// <summary>Şu anki durum.</summary>
        State state = State.Patrol;
        /// <summary>Alınan isabet sayısı / gidilen devriye noktası.</summary>
        int hits, targetIndex;
        /// <summary>Yolu bulan ve engellerin etrafından dolaştıran NavMesh ajanı.</summary>
        NavMeshAgent agent;
        /// <summary>Ragdoll'un rigidbody'leri.</summary>
        Rigidbody[] bodies;
        /// <summary>Kalçanın altındaki tüm kemikler.</summary>
        Transform[] bones;
        /// <summary>Ragdoll bittiği andaki kemik dönüşleri (animasyona yumuşak geçiş için).</summary>
        Quaternion[] blendFromRotations;
        /// <summary>Ragdoll bittiği andaki kalça konumu.</summary>
        Vector3 blendFromHipsPosition;
        /// <summary>Ragdoll → animasyon geçiş sayacı (negatifse geçiş yok).</summary>
        float blendTimer = -1f;
        /// <summary>Ayakta dururken gövdenin önünün kalça kemiğindeki yerel karşılığı.</summary>
        Vector3 hipsForwardLocal;

        void Awake()
        {
            agent = GetComponent<NavMeshAgent>();
            bodies = GetComponentsInChildren<Rigidbody>();
            bones = hips.GetComponentsInChildren<Transform>();
            blendFromRotations = new Quaternion[bones.Length];
            SetRagdoll(false);
        }

        void Start()
        {
            hipsForwardLocal = Quaternion.Inverse(hips.rotation) * transform.forward;
            agent.speed = walkSpeed;
            if (animator) animator.Play(walkState, 0, Random.value);
            GoToNextPoint();
        }

        /// <summary>Ragdoll'u açar / kapatır. Açıkken Animator ve NavMeshAgent kapanır.</summary>
        void SetRagdoll(bool on)
        {
            foreach (var body in bodies)
            {
                body.isKinematic = !on;
                body.interpolation = on ? RigidbodyInterpolation.Interpolate : RigidbodyInterpolation.None;
            }
            if (animator) animator.enabled = !on;
            if (agent) agent.enabled = !on;
        }

        void Update()
        {
            if (state != State.Patrol || !agent.enabled || !agent.isOnNavMesh) return;
            if (!agent.pathPending && agent.remainingDistance < 0.4f) GoToNextPoint();
        }

        /// <summary>Agent'ı bir sonraki devriye noktasına gönderir.</summary>
        void GoToNextPoint()
        {
            if (patrolPoints == null || patrolPoints.Length == 0 || !agent.isOnNavMesh) return;
            agent.SetDestination(patrolPoints[targetIndex]);
            targetIndex = (targetIndex + 1) % patrolPoints.Length;
        }

        /// <summary>Bir paintball isabet ettiğinde çağrılır. Yeterli isabette ragdoll açılır.</summary>
        public void Hit(Vector3 point, Vector3 force, Rigidbody body)
        {
            if (state == State.Ragdoll)
            {
                if (body) body.AddForceAtPosition(force, point, ForceMode.Impulse);
                return;
            }
            if (state == State.GettingUp) return;
            hits++;
            if (hits < hitsToFall) return;
            hits = 0;
            StartCoroutine(RagdollRoutine(point, force, body));
        }

        /// <summary>Ragdoll'u açar, karakter yerde durulunca kalkmayı başlatır.</summary>
        IEnumerator RagdollRoutine(Vector3 point, Vector3 force, Rigidbody body)
        {
            state = State.Ragdoll;
            SetRagdoll(true);
            if (!body) body = hips.GetComponent<Rigidbody>();
            body.AddForceAtPosition(force, point, ForceMode.Impulse);

            float time = 0;
            var hipsBody = hips.GetComponent<Rigidbody>();
            while (time < maxRagdollTime && (time < minRagdollTime || hipsBody.linearVelocity.magnitude > 0.15f))
            {
                time += Time.deltaTime;
                yield return null;
            }
            BeginGetUp();
        }

        /// <summary>Kökü kalçanın altına taşır, yatış yönüne uygun kalkma animasyonunu başlatır.</summary>
        void BeginGetUp()
        {
            Vector3 bodyForward = hips.rotation * hipsForwardLocal;
            bool onBack = bodyForward.y > 0f;
            Vector3 clipHeadDir = onBack ? backClipHeadDir : frontClipHeadDir;
            Vector3 clipHipsOffset = onBack ? backClipHipsOffset : frontClipHipsOffset;

            var worldPositions = new Vector3[bones.Length];
            var worldRotations = new Quaternion[bones.Length];
            for (int i = 0; i < bones.Length; i++)
            {
                worldPositions[i] = bones[i].position;
                worldRotations[i] = bones[i].rotation;
            }

            Vector3 headDir = head.position - hips.position;
            headDir.y = 0;
            clipHeadDir.y = 0;
            float yaw = Vector3.SignedAngle(Vector3.forward, headDir, Vector3.up) - Vector3.SignedAngle(Vector3.forward, clipHeadDir, Vector3.up);
            transform.rotation = Quaternion.Euler(0, yaw, 0);
            Vector3 ground = hips.position;
            if (NavMesh.SamplePosition(hips.position, out NavMeshHit navHit, 2f, NavMesh.AllAreas)) ground = navHit.position;
            transform.position = ground - transform.rotation * new Vector3(clipHipsOffset.x, 0, clipHipsOffset.z);

            for (int i = 0; i < bones.Length; i++)
            {
                bones[i].SetPositionAndRotation(worldPositions[i], worldRotations[i]);
                blendFromRotations[i] = bones[i].localRotation;
            }
            blendFromHipsPosition = hips.localPosition;

            SetRagdoll(false);
            agent.isStopped = true;
            agent.Warp(transform.position);
            state = State.GettingUp;
            animator.Play(onBack ? getUpFromBackState : getUpFromFrontState, 0, 0f);
            animator.Update(0f);
            blendTimer = 0f;
            StartCoroutine(FinishGetUp(onBack ? getUpFromBackLength : getUpFromFrontLength));
        }

        /// <summary>Kalkma animasyonu bitince devriyeye döner.</summary>
        IEnumerator FinishGetUp(float length)
        {
            yield return new WaitForSeconds(length);
            animator.CrossFadeInFixedTime(walkState, 0.3f);
            agent.Warp(transform.position);
            agent.isStopped = false;
            state = State.Patrol;
            GoToNextPoint();
        }

        void LateUpdate()
        {
            if (blendTimer < 0f) return;
            blendTimer += Time.deltaTime;
            float t = Mathf.Clamp01(blendTimer / blendToAnimTime);
            for (int i = 0; i < bones.Length; i++)
                bones[i].localRotation = Quaternion.Slerp(blendFromRotations[i], bones[i].localRotation, t);
            hips.localPosition = Vector3.Lerp(blendFromHipsPosition, hips.localPosition, t);
            if (t >= 1f) blendTimer = -1f;
        }
    }
}
