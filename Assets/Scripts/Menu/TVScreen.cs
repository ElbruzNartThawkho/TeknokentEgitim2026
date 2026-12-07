using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Teknokent.Menu
{
    /// <summary>
    /// TV ekranının önündeki World Space Canvas. Bekleme, oynatma ve ayarlar panelleri arasında geçiş yapar.
    /// </summary>
    public class TVScreen : MonoBehaviour
    {
        /// <summary>"Kaset takın" yazan bekleme paneli.</summary>
        public CanvasGroup idlePanel;
        /// <summary>"Oynat" yazan panel (Başla kaseti takılınca).</summary>
        public CanvasGroup playingPanel;
        /// <summary>Ayarlar paneli.</summary>
        public UIPanelAnimator settingsPanel;
        /// <summary>Yanıp sönen "Kaset takın" yazısı.</summary>
        public TMP_Text blinkingText;

        void Awake()
        {
            Show(idlePanel);
            settingsPanel.SetVisibleInstant(false);
            if (blinkingText) blinkingText.DOFade(0.15f, 0.6f).SetLoops(-1, LoopType.Yoyo);
        }

        /// <summary>Verilen paneli gösterir, diğerini gizler (null verilirse ikisi de gizlenir).</summary>
        void Show(CanvasGroup panel)
        {
            idlePanel.DOKill();
            playingPanel.DOKill();
            idlePanel.DOFade(panel == idlePanel ? 1 : 0, 0.2f);
            playingPanel.DOFade(panel == playingPanel ? 1 : 0, 0.2f);
        }

        /// <summary>Bekleme ekranına döner.</summary>
        public void ShowIdle()
        {
            settingsPanel.Hide();
            Show(idlePanel);
        }

        /// <summary>"Oynat" ekranını gösterir.</summary>
        public void ShowPlaying()
        {
            Show(playingPanel);
            playingPanel.transform.localScale = Vector3.one * 1.1f;
            playingPanel.transform.DOScale(1f, 0.4f).SetEase(Ease.OutBack);
        }

        /// <summary>Ayarlar panelini açar.</summary>
        public void ShowSettings()
        {
            Show(null);
            settingsPanel.Show();
        }
    }
}
