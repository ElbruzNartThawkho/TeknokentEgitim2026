using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using Teknokent.Cinematics;

namespace Teknokent.Examples
{
    /// <summary>
    /// Tek bir obje üzerinde Cinemachine kamera efektleri. 1-5 tuşları kameralar arasında geçer
    /// (geçişi Cinemachine Brain yumuşatır), Space sarsıntı (Impulse) gönderir.
    /// Dolly Zoom ve Dutch açısı bu script ile sürekli ileri geri oynatılır.
    /// </summary>
    public class CameraEffectsDemo : MonoBehaviour
    {
        /// <summary>Sırayla geçilecek kameralar.</summary>
        public CinemachineCamera[] cameras;
        /// <summary>Her kameranın adı ve ne gösterdiği.</summary>
        public string[] cameraNames;
        /// <summary>Dolly Zoom yapan kamera.</summary>
        public DollyZoom dollyZoom;
        /// <summary>Objenin etrafında dönen kamera.</summary>
        public OrbitAround orbit;
        /// <summary>Orbit kamerasının dönüş hızı (derece/saniye).</summary>
        public float orbitSpeed = 30f;
        /// <summary>Dutch (yatık) açıyla çeken kamera.</summary>
        public CinemachineCamera dutchCamera;
        /// <summary>En fazla yatma açısı.</summary>
        public float maxDutch = 25f;
        /// <summary>Space'e basınca sarsıntı gönderen kaynak.</summary>
        public CinemachineImpulseSource impulseSource;
        /// <summary>Durumun yazılacağı sahne bilgi kutusu.</summary>
        public SceneInfo sceneInfo;

        void Start() => Show(0);

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard != null)
            {
                for (int i = 0; i < cameras.Length && i < 9; i++)
                    if (keyboard[(Key)((int)Key.Digit1 + i)].wasPressedThisFrame) Show(i);
                if (keyboard.spaceKey.wasPressedThisFrame && impulseSource) impulseSource.GenerateImpulse();
            }

            float wave = Mathf.PingPong(Time.time * 0.25f, 1f);
            if (dollyZoom) dollyZoom.progress = Mathf.SmoothStep(0f, 1f, wave);
            if (orbit) orbit.angle += orbitSpeed * Time.deltaTime;
            if (dutchCamera)
            {
                var lens = dutchCamera.Lens;
                lens.Dutch = Mathf.Sin(Time.time) * maxDutch;
                dutchCamera.Lens = lens;
            }
        }

        /// <summary>Verilen kamerayı en yüksek önceliğe alır.</summary>
        void Show(int index)
        {
            for (int i = 0; i < cameras.Length; i++) cameras[i].Priority = i == index ? 10 : 0;
            if (sceneInfo && index < cameraNames.Length) sceneInfo.SetStatus("Kamera: " + cameraNames[index]);
        }
    }
}
