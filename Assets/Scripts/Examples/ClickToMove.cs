using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

namespace Teknokent.Examples
{
    /// <summary>
    /// NavMesh örneği. Zemine tıklanan noktaya NavMeshAgent'ı gönderir; agent engellerin etrafından yolu kendisi bulur.
    /// Animator'deki "Speed" parametresine agent'ın hızını yazar (dur / yürü geçişi için).
    /// </summary>
    [RequireComponent(typeof(NavMeshAgent))]
    public class ClickToMove : MonoBehaviour
    {
        /// <summary>Karakterin Animator'ü (Speed parametresi olmalı).</summary>
        public Animator animator;
        /// <summary>Tıklanabilir zemin layer'ları.</summary>
        public LayerMask groundMask = 1;
        /// <summary>Tıklanan noktayı gösteren işaret (isteğe bağlı).</summary>
        public Transform clickMarker;

        /// <summary>Yolu bulan ve takip eden NavMesh ajanı.</summary>
        NavMeshAgent agent;
        static readonly int SpeedID = Animator.StringToHash("Speed");

        void Awake() => agent = GetComponent<NavMeshAgent>();

        void Update()
        {
            var mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame && Camera.main)
            {
                Ray ray = Camera.main.ScreenPointToRay(mouse.position.ReadValue());
                if (Physics.Raycast(ray, out RaycastHit hit, 200f, groundMask)) MoveTo(hit.point);
            }
            if (animator) animator.SetFloat(SpeedID, agent.velocity.magnitude);
        }

        /// <summary>Agent'ı verilen noktaya gönderir.</summary>
        public void MoveTo(Vector3 point)
        {
            agent.SetDestination(point);
            if (clickMarker) clickMarker.position = point + Vector3.up * 0.02f;
        }
    }
}
