using UnityEngine;
using UnityEngine.InputSystem;

namespace Teknokent
{
    /// <summary>
    /// Sahneyi gezmek için serbest kamera. Sağ tık basılıyken fare ile bakılır,
    /// WASD + Q/E ile hareket edilir, Shift ile hızlanılır.
    /// </summary>
    public class FlyCamera : MonoBehaviour
    {
        /// <summary>Uçuş hızı (metre/saniye).</summary>
        public float speed = 25f;
        /// <summary>Shift basılıyken hız çarpanı.</summary>
        public float fastMultiplier = 4f;
        /// <summary>Fare hassasiyeti.</summary>
        public float lookSensitivity = 0.15f;

        /// <summary>Kameranın yatay ve dikey açısı.</summary>
        float yaw, pitch;

        void Start()
        {
            Vector3 euler = transform.eulerAngles;
            yaw = euler.y;
            pitch = euler.x > 180 ? euler.x - 360 : euler.x;
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            var mouse = Mouse.current;
            if (keyboard == null || mouse == null) return;

            if (mouse.rightButton.isPressed)
            {
                Vector2 delta = mouse.delta.ReadValue() * lookSensitivity;
                yaw += delta.x;
                pitch = Mathf.Clamp(pitch - delta.y, -89f, 89f);
                transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
            }

            Vector3 move = Vector3.zero;
            if (keyboard.wKey.isPressed) move += transform.forward;
            if (keyboard.sKey.isPressed) move -= transform.forward;
            if (keyboard.dKey.isPressed) move += transform.right;
            if (keyboard.aKey.isPressed) move -= transform.right;
            if (keyboard.eKey.isPressed) move += Vector3.up;
            if (keyboard.qKey.isPressed) move -= Vector3.up;

            float currentSpeed = speed * (keyboard.leftShiftKey.isPressed ? fastMultiplier : 1f);
            transform.position += move * (currentSpeed * Time.deltaTime);
        }
    }
}
