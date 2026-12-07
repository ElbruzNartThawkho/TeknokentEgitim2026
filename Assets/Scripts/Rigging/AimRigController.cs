using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.InputSystem;

namespace Teknokent.Rigging
{
    /// <summary>
    /// Sağ tık basılıyken nişan rig'inin ağırlığını yumuşakça 1'e çıkarır, bırakınca 0'a indirir.
    /// Böylece karakter normalde animasyonu oynar, nişan alırken gövdesi, kafası ve silahı hedefe döner.
    /// </summary>
    public class AimRigController : MonoBehaviour
    {
        /// <summary>Bel, göğüs, kafa ve silahı hedefe çeviren Multi-Aim constraint'lerinin bulunduğu Rig.</summary>
        public Rig aimRig;
        /// <summary>Açıksa nişan her zaman aktif kalır (sağ tık beklenmez).</summary>
        public bool alwaysAim;
        /// <summary>Rig ağırlığının değişim hızı.</summary>
        public float blendSpeed = 8f;

        void Update()
        {
            bool aiming = alwaysAim || (Mouse.current != null && Mouse.current.rightButton.isPressed);
            aimRig.weight = Mathf.MoveTowards(aimRig.weight, aiming ? 1f : 0f, blendSpeed * Time.deltaTime);
        }
    }
}
