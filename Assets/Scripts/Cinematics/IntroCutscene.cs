using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

namespace Teknokent.Cinematics
{
    /// <summary>
    /// Oyun sahnesi açılınca Timeline ara sahnesini oynatır. Bitince (veya Space / Esc ile atlanınca)
    /// onFinished olayını çağırır; oyuncu kontrolü buradan açılır.
    /// </summary>
    public class IntroCutscene : MonoBehaviour
    {
        /// <summary>Ara sahneyi oynatan PlayableDirector.</summary>
        public PlayableDirector director;
        /// <summary>Sahne açılınca otomatik oynasın mı.</summary>
        public bool playOnStart = true;
        /// <summary>"Atla" ipucu yazısı.</summary>
        public GameObject skipHint;
        /// <summary>Ara sahne bitince çağrılır.</summary>
        public UnityEvent onFinished = new UnityEvent();

        /// <summary>Ara sahne bitti mi.</summary>
        bool finished;

        void Start()
        {
            if (playOnStart && director)
            {
                director.stopped += OnDirectorStopped;
                director.Play();
                if (skipHint) skipHint.SetActive(true);
            }
            else Finish();
        }

        void Update()
        {
            if (finished) return;
            var keyboard = Keyboard.current;
            if (keyboard != null && (keyboard.spaceKey.wasPressedThisFrame || keyboard.escapeKey.wasPressedThisFrame))
            {
                director.time = director.duration;
                director.Evaluate();
                director.Stop();
            }
        }

        /// <summary>Timeline durduğunda çağrılır.</summary>
        void OnDirectorStopped(PlayableDirector playableDirector) => Finish();

        /// <summary>Ara sahneyi bitirir ve olayı tetikler.</summary>
        void Finish()
        {
            if (finished) return;
            finished = true;
            if (skipHint) skipHint.SetActive(false);
            onFinished?.Invoke();
        }
    }
}
