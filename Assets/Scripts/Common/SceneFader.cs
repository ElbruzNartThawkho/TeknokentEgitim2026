using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Teknokent
{
    /// <summary>
    /// Ekranı siyaha karartıp sahne yükler. Sahne açılırken siyahtan açılır.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class SceneFader : MonoBehaviour
    {
        /// <summary>Sahnedeki tek SceneFader.</summary>
        public static SceneFader Instance { get; private set; }

        /// <summary>Kararma / açılma süresi.</summary>
        public float fadeDuration = 0.8f;
        /// <summary>Sahne açılırken siyahtan açılsın mı.</summary>
        public bool fadeInOnStart = true;

        /// <summary>Siyah ekranın görünürlüğü.</summary>
        CanvasGroup group;

        void Awake()
        {
            Instance = this;
            group = GetComponent<CanvasGroup>();
            group.alpha = fadeInOnStart ? 1f : 0f;
            group.blocksRaycasts = false;
        }

        void Start()
        {
            if (fadeInOnStart) group.DOFade(0f, fadeDuration).SetEase(Ease.InOutSine);
        }

        /// <summary>Ekranı karartır.</summary>
        public Tween FadeOut(float duration = -1f)
        {
            group.blocksRaycasts = true;
            return group.DOFade(1f, duration < 0 ? fadeDuration : duration).SetEase(Ease.InOutSine);
        }

        /// <summary>Ekranı açar.</summary>
        public Tween FadeIn(float duration = -1f)
        {
            group.blocksRaycasts = false;
            return group.DOFade(0f, duration < 0 ? fadeDuration : duration).SetEase(Ease.InOutSine);
        }

        /// <summary>Kararır, sonra sahneyi arka planda yükler.</summary>
        public void FadeAndLoad(string sceneName)
        {
            FadeOut().OnComplete(() => StartCoroutine(LoadAsync(sceneName)));
        }

        /// <summary>Sahneyi asenkron yükler.</summary>
        IEnumerator LoadAsync(string sceneName)
        {
            DOTween.KillAll();
            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
            while (!operation.isDone) yield return null;
        }

        /// <summary>Oyundan çıkar (editörde Play modunu kapatır).</summary>
        public static void Quit()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
