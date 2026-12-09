using UnityEngine;
using UnityEngine.InputSystem;

namespace Teknokent.Examples
{
    /// <summary>W/S ile objeyi ileri geri, A/D ile sağa sola kaydırır. Render sırası sahnesinde kamerayı duvara yaklaştırmak için.</summary>
    public class KeyboardMover : MonoBehaviour
    {
        /// <summary>Hareket hızı (metre/saniye).</summary>
        public float speed = 2f;

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;
            Vector3 move = Vector3.zero;
            if (keyboard.wKey.isPressed) move += transform.forward;
            if (keyboard.sKey.isPressed) move -= transform.forward;
            if (keyboard.dKey.isPressed) move += transform.right;
            if (keyboard.aKey.isPressed) move -= transform.right;
            move.y = 0;
            transform.position += move * (speed * Time.deltaTime);
        }
    }
}
