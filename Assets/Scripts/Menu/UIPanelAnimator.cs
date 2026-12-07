using DG.Tweening;
using UnityEngine;

namespace Teknokent.Menu
{
    /// <summary>
    /// DOTween ile UI paneli açma / kapama. Panel belirir, elemanları sırayla kayarak gelir.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class UIPanelAnimator : MonoBehaviour
    {
        /// <summary>Sırayla kayarak gelecek elemanlar.</summary>
        public RectTransform[] items;
        /// <summary>Panelin belirme / kaybolma süresi.</summary>
        public float fadeDuration = 0.3f;
        /// <summary>Elemanlar arasındaki gecikme.</summary>
        public float itemDelay = 0.07f;
        /// <summary>Elemanların ne kadar uzaktan kayarak geleceği.</summary>
        public Vector2 itemSlideFrom = new Vector2(-60f, 0f);
        /// <summary>Oyun başlarken panel gizli mi olsun.</summary>
        public bool hiddenOnAwake = true;

        /// <summary>Panelin görünürlüğünü yöneten CanvasGroup.</summary>
        CanvasGroup group;
        /// <summary>Elemanların asıl konumları.</summary>
        Vector2[] itemRestPositions;

        void Awake()
        {
            group = GetComponent<CanvasGroup>();
            itemRestPositions = new Vector2[items.Length];
            for (int i = 0; i < items.Length; i++) itemRestPositions[i] = items[i].anchoredPosition;
            if (hiddenOnAwake) SetVisibleInstant(false);
        }

        /// <summary>Paneli animasyonsuz gösterir / gizler.</summary>
        public void SetVisibleInstant(bool visible)
        {
            if (!group) group = GetComponent<CanvasGroup>();
            group.alpha = visible ? 1 : 0;
            group.interactable = visible;
            group.blocksRaycasts = visible;
        }

        /// <summary>Paneli açar, elemanları sırayla kaydırır.</summary>
        public Sequence Show()
        {
            gameObject.SetActive(true);
            group.DOKill();
            group.interactable = true;
            group.blocksRaycasts = true;
            Sequence sequence = DOTween.Sequence();
            sequence.Append(group.DOFade(1f, fadeDuration));
            for (int i = 0; i < items.Length; i++)
            {
                RectTransform item = items[i];
                item.DOKill();
                item.anchoredPosition = itemRestPositions[i] + itemSlideFrom;
                sequence.Insert(fadeDuration * 0.5f + i * itemDelay, item.DOAnchorPos(itemRestPositions[i], 0.35f).SetEase(Ease.OutBack));
            }
            return sequence;
        }

        /// <summary>Paneli soldurarak kapatır.</summary>
        public Tween Hide()
        {
            group.DOKill();
            group.interactable = false;
            group.blocksRaycasts = false;
            return group.DOFade(0f, fadeDuration);
        }
    }
}
