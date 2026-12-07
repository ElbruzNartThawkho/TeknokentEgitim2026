using DG.Tweening;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

namespace Teknokent.Game
{
    /// <summary>
    /// TPS + FPS karakter kontrolü. WASD hareket, Shift koşma, Space zıplama (çift zıplama),
    /// fare ile bakış, sol tık ile paintball atışı. V tuşu TPS ve FPS kameraları arasında geçiş yapar.
    /// Girdiler Input System'deki InputSystem_Actions asset'inden okunur.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        /// <summary>Input System action asset'i (Player haritası: Move, Look, Jump, Sprint, Attack).</summary>
        [FormerlySerializedAs("actions")]
        public InputActionAsset inputActions;

        /// <summary>Yürüme hızı (metre/saniye).</summary>
        public float walkSpeed = 2.2f;
        /// <summary>Koşma hızı (metre/saniye).</summary>
        public float runSpeed = 5f;
        /// <summary>Zıplama anındaki dikey hız.</summary>
        public float jumpPower = 5.5f;
        /// <summary>Yerçekimi ivmesi.</summary>
        public float gravity = 15f;
        /// <summary>Hız ve dönüş yumuşatma katsayısı. Büyüdükçe karakter daha keskin tepki verir.</summary>
        public float smoothFactor = 10f;
        /// <summary>Yerde olup olmadığımızı kontrol ederken dikkate alınan layer'lar.</summary>
        public LayerMask groundMask = ~0;

        /// <summary>Kameraların takip ettiği nokta. Fare ile yatay ve dikey döndürülür.</summary>
        public Transform cameraTarget;
        /// <summary>Fare hassasiyeti.</summary>
        public float lookSensitivity = 0.12f;
        /// <summary>Yukarı / aşağı bakma sınırı (derece).</summary>
        public Vector2 pitchLimits = new Vector2(-70f, 75f);

        /// <summary>Üçüncü şahıs (omuz arkası) Cinemachine kamerası.</summary>
        public CinemachineCamera tpsCamera;
        /// <summary>Birinci şahıs Cinemachine kamerası.</summary>
        public CinemachineCamera fpsCamera;
        /// <summary>Oyun FPS görünümüyle mi başlasın.</summary>
        public bool startInFps;

        /// <summary>Karakterin Animator'ü (Horizontal, Vertical, Grounded parametreleri).</summary>
        public Animator animator;
        /// <summary>FPS'te sadece gölge verecek gövde renderer'ları (kafanın içini görmemek için).</summary>
        public Renderer[] bodyRenderers;
        /// <summary>Kameraya bağlı FPS silahı. "Weapon" layer'ındadır, URP Render Objects ile duvarın önünde çizilir.</summary>
        public GameObject fpsWeapon;
        /// <summary>TPS'te gösterilecek silah (varsa).</summary>
        public GameObject tpsWeapon;
        /// <summary>FPS silahının namlu ucu. Toplar buradan çıkar.</summary>
        public Transform muzzle;
        /// <summary>Atılan beyaz paintball topu prefab'ı.</summary>
        public PaintballProjectile projectilePrefab;
        /// <summary>Topların çarpabileceği layer'lar (Player ve Weapon hariç tutulmalı).</summary>
        public LayerMask shootMask = ~0;

        /// <summary>Oyuncu kontrol edebiliyor mu (ara sahne sırasında kapalıdır).</summary>
        public bool ControlsEnabled { get; private set; }
        /// <summary>Şu an FPS görünümünde miyiz.</summary>
        public bool IsFps { get; private set; }

        /// <summary>Karakteri hareket ettiren CharacterController.</summary>
        CharacterController characterController;
        /// <summary>Input action'ları.</summary>
        InputAction moveAction, lookAction, jumpAction, sprintAction, attackAction;
        /// <summary>Yatay düzlemdeki yumuşatılmış hız.</summary>
        Vector3 planarVelocity;
        /// <summary>Dikey hız (zıplama / düşme).</summary>
        float verticalVelocity;
        /// <summary>Kameranın yatay ve dikey açısı.</summary>
        float yaw, pitch;
        /// <summary>Koşuyor muyuz / havada ikinci zıplama hakkı var mı.</summary>
        bool running, canDoubleJump;

        static readonly int HorizontalID = Animator.StringToHash("Horizontal");
        static readonly int VerticalID = Animator.StringToHash("Vertical");
        static readonly int GroundedID = Animator.StringToHash("Grounded");

        void Awake()
        {
            characterController = GetComponent<CharacterController>();
            moveAction = inputActions.FindAction("Player/Move", true);
            lookAction = inputActions.FindAction("Player/Look", true);
            jumpAction = inputActions.FindAction("Player/Jump", true);
            sprintAction = inputActions.FindAction("Player/Sprint", true);
            attackAction = inputActions.FindAction("Player/Attack", true);
            yaw = transform.eulerAngles.y;
        }

        void OnEnable() => inputActions.FindActionMap("Player").Enable();
        void OnDisable() => inputActions.FindActionMap("Player").Disable();

        void Start()
        {
            SetView(startInFps);
            SetControlsEnabled(ControlsEnabled);
        }

        /// <summary>Kontrolleri açar / kapatır. Ara sahne bitince IntroCutscene tarafından çağrılır.</summary>
        public void SetControlsEnabled(bool value)
        {
            ControlsEnabled = value;
            Cursor.lockState = value ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !value;
        }

        /// <summary>FPS / TPS görünümüne geçer. Cinemachine önceliğini değiştirir, geçişi Brain yumuşatır.</summary>
        public void SetView(bool fps)
        {
            IsFps = fps;
            tpsCamera.Priority = fps ? 0 : 10;
            fpsCamera.Priority = fps ? 10 : 0;
            foreach (var bodyRenderer in bodyRenderers)
                bodyRenderer.shadowCastingMode = fps ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
            if (fpsWeapon) fpsWeapon.SetActive(fps);
            if (tpsWeapon) tpsWeapon.SetActive(!fps);
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (ControlsEnabled && keyboard != null)
            {
                if (keyboard.vKey.wasPressedThisFrame) SetView(!IsFps);
                if (keyboard.escapeKey.wasPressedThisFrame) { Cursor.lockState = CursorLockMode.None; Cursor.visible = true; }
                if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
                {
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                }
            }

            Vector2 input = ControlsEnabled ? moveAction.ReadValue<Vector2>() : Vector2.zero;
            running = ControlsEnabled && sprintAction.IsPressed();

            Look();
            Move(input);
            if (ControlsEnabled && jumpAction.WasPressedThisFrame()) Jump();
            if (ControlsEnabled && attackAction.WasPressedThisFrame() && Cursor.lockState == CursorLockMode.Locked) Shoot();
        }

        /// <summary>Fare ile kamera hedefini döndürür, gövdeyi yatayda kameraya çevirir.</summary>
        void Look()
        {
            if (ControlsEnabled && Cursor.lockState == CursorLockMode.Locked)
            {
                Vector2 delta = lookAction.ReadValue<Vector2>() * lookSensitivity;
                yaw += delta.x;
                pitch = Mathf.Clamp(pitch - delta.y, pitchLimits.x, pitchLimits.y);
            }
            cameraTarget.rotation = Quaternion.Euler(pitch, yaw, 0f);
            Quaternion bodyRotation = Quaternion.Euler(0f, yaw, 0f);
            transform.rotation = IsFps ? bodyRotation : Quaternion.Slerp(transform.rotation, bodyRotation, smoothFactor * Time.deltaTime);
        }

        /// <summary>Karakter yerde mi.</summary>
        bool Grounded => characterController.isGrounded ||
                         Physics.CheckSphere(transform.position + Vector3.up * 0.25f, 0.3f, groundMask, QueryTriggerInteraction.Ignore) && verticalVelocity <= 0.1f;

        /// <summary>Girdiye göre karakteri hareket ettirir ve animasyon parametrelerini günceller.</summary>
        void Move(Vector2 input)
        {
            float speed = running ? runSpeed : walkSpeed;
            Vector3 forward = Quaternion.Euler(0, yaw, 0) * Vector3.forward;
            Vector3 right = Quaternion.Euler(0, yaw, 0) * Vector3.right;
            Vector3 targetVelocity = (right * input.x + forward * input.y) * speed;
            planarVelocity = Vector3.Lerp(planarVelocity, targetVelocity, smoothFactor * Time.deltaTime);

            bool grounded = Grounded;
            if (grounded && verticalVelocity < 0) verticalVelocity = -2f;
            verticalVelocity -= gravity * Time.deltaTime;

            characterController.Move((planarVelocity + Vector3.up * verticalVelocity) * Time.deltaTime);

            if (animator)
            {
                float multiplier = running ? 2f : 1f;
                animator.SetFloat(HorizontalID, input.x * multiplier, 0.1f, Time.deltaTime);
                animator.SetFloat(VerticalID, input.y * multiplier, 0.1f, Time.deltaTime);
                animator.SetBool(GroundedID, grounded);
            }
        }

        /// <summary>Zıplar. Havadayken bir kez daha zıplanabilir.</summary>
        void Jump()
        {
            if (Grounded)
            {
                verticalVelocity = jumpPower;
                canDoubleJump = true;
            }
            else if (canDoubleJump)
            {
                verticalVelocity = jumpPower;
                canDoubleJump = false;
            }
        }

        /// <summary>Ekranın ortasının gösterdiği noktaya bir paintball topu atar.</summary>
        void Shoot()
        {
            Camera mainCamera = Camera.main;
            if (!mainCamera) return;
            if (IsFps && fpsWeapon)
            {
                fpsWeapon.transform.DOKill(true);
                fpsWeapon.transform.DOPunchPosition(new Vector3(0, 0.01f, -0.05f), 0.12f, 6);
            }
            if (!projectilePrefab) return;

            Ray ray = new Ray(mainCamera.transform.position, mainCamera.transform.forward);
            Vector3 aimPoint = Physics.Raycast(ray, out RaycastHit hit, 300f, shootMask, QueryTriggerInteraction.Ignore)
                ? hit.point
                : ray.GetPoint(300f);
            Vector3 origin = IsFps && muzzle ? muzzle.position : mainCamera.transform.position + mainCamera.transform.forward * 1.2f;
            var ball = Instantiate(projectilePrefab, origin, Quaternion.identity);
            ball.Launch(aimPoint - origin, shootMask);
        }
    }
}
