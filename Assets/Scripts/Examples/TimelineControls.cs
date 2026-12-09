using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

namespace Teknokent.Examples
{
    /// <summary>Space ile Timeline'ı oynatır / duraklatır, R ile baştan başlatır.</summary>
    public class TimelineControls : MonoBehaviour
    {
        /// <summary>Kontrol edilen Timeline.</summary>
        public PlayableDirector director;
        /// <summary>Zamanın ve oynatma durumunun yazılacağı yazı.</summary>
        public TMP_Text timeLabel;

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;
            if (keyboard.spaceKey.wasPressedThisFrame)
            {
                if (director.state == PlayState.Playing) director.Pause();
                else director.Play();
            }
            if (keyboard.rKey.wasPressedThisFrame)
            {
                director.time = 0;
                director.Play();
            }
            if (timeLabel) timeLabel.text = ($"Zaman: {director.time:0.0} / {director.duration:0.0} sn  ({(director.state == PlayState.Playing ? "oynuyor" : "duraklatıldı")})");
        }
    }
}
