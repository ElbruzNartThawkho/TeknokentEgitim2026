using DG.Tweening;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.Serialization;

namespace Teknokent.Menu
{
    /// <summary>
    /// Kaset menüsünün yöneticisi.
    /// 3D Raycaster ile kasetler fareyle, ↑/↓ (W/S) ve Enter ile klavyeyle seçilir. Esc geri döner.
    /// DOTween ile seçilen kaset videoya (VCR) takılır, Cinemachine ile kamera kaseti takip edip TV'ye / deftere geçer.
    /// Başla kasetinde Timeline ile oturan karaktere Dolly Zoom yapılır ve oyun sahnesi yüklenir.
    /// </summary>
    public class CassetteMenuController : MonoBehaviour
    {
        /// <summary>Menünün o anki durumu.</summary>
        enum State { Idle, Busy, TVSettings, Notebook }

        /// <summary>Klavyeyle dolaşırken kasetlerin sırası (yukarıdan aşağıya).</summary>
        [FormerlySerializedAs("items")]
        public Interactable3D[] cassettes;
        /// <summary>Oyunu başlatan kaset.</summary>
        public Interactable3D startCassette;
        /// <summary>Videoya takılınca TV'de ayarları açan kaset.</summary>
        public Interactable3D tvSettingsCassette;
        /// <summary>Kamerayı deftere götürüp defterdeki ayarları açan kaset.</summary>
        public Interactable3D notebookCassette;

        /// <summary>Video yuvasının tam önündeki nokta. Mavi ok (forward) videonun içine bakar.</summary>
        public Transform slotEntry;
        /// <summary>Kasetin videonun içinde duracağı nokta.</summary>
        public Transform slotInside;

        /// <summary>Menünün genel görünüm kamerası.</summary>
        [FormerlySerializedAs("camMain")]
        public CinemachineCamera mainCamera;
        /// <summary>Kaset videoya giderken onu takip eden kamera.</summary>
        [FormerlySerializedAs("camFollowCassette")]
        public CinemachineCamera cassetteFollowCamera;
        /// <summary>TV ekranına yakından bakan kamera.</summary>
        [FormerlySerializedAs("camTV")]
        public CinemachineCamera tvCamera;
        /// <summary>Deftere tepeden bakan kamera.</summary>
        [FormerlySerializedAs("camNotebook")]
        public CinemachineCamera notebookCamera;

        /// <summary>TV ekranındaki paneller.</summary>
        [FormerlySerializedAs("tv")]
        public TVScreen tvScreen;
        /// <summary>Açılıp kapanan defter.</summary>
        public NotebookSettings notebook;
        /// <summary>Başla seçilince oynayan Dolly Zoom Timeline'ı.</summary>
        public PlayableDirector startTimeline;
        /// <summary>Başla'dan sonra yüklenecek sahnenin adı.</summary>
        public string gameSceneName = "Oyun";
        /// <summary>Alttaki "kaset seç" ipucu yazısı. Menü meşgulken gizlenir.</summary>
        public TMP_Text hintLabel;

        /// <summary>Şu anki durum.</summary>
        State state = State.Idle;
        /// <summary>Seçili kasetin sırası.</summary>
        int selectedIndex;
        /// <summary>Şu an videoda takılı olan kaset.</summary>
        Interactable3D insertedCassette;
        /// <summary>Öncelik değiştirirken dolaşılan tüm kameralar.</summary>
        CinemachineCamera[] allCameras;

        void Start()
        {
            allCameras = new[] { mainCamera, cassetteFollowCamera, tvCamera, notebookCamera };
            foreach (var cassette in cassettes) cassette.controller = this;
            Activate(mainCamera);
            Select(0);
        }

        /// <summary>Verilen kamerayı en yüksek önceliğe alır. Geçişi Cinemachine Brain yumuşatır.</summary>
        void Activate(CinemachineCamera targetCamera)
        {
            foreach (var cinemachineCamera in allCameras)
                if (cinemachineCamera) cinemachineCamera.Priority = cinemachineCamera == targetCamera ? 20 : 0;
        }

        /// <summary>Verilen sıradaki kaseti seçili yapar, diğerlerini rafa geri iter.</summary>
        void Select(int index)
        {
            selectedIndex = (index + cassettes.Length) % cassettes.Length;
            for (int i = 0; i < cassettes.Length; i++) cassettes[i].SetSelected(i == selectedIndex);
            SetState(state);
        }

        /// <summary>Fare bir kasetin üzerine gelince çağrılır.</summary>
        public void OnHover(Interactable3D item)
        {
            if (state != State.Idle) return;
            int index = System.Array.IndexOf(cassettes, item);
            if (index >= 0 && index != selectedIndex) Select(index);
        }

        /// <summary>Bir kasete tıklanınca çağrılır.</summary>
        public void OnItemClicked(Interactable3D item)
        {
            if (state != State.Idle) return;
            OnHover(item);
            Use(item);
        }

        void Update()
        {
            var keyboard = Keyboard.current;
            if (keyboard == null) return;
            if (state == State.Idle)
            {
                if (keyboard.downArrowKey.wasPressedThisFrame || keyboard.sKey.wasPressedThisFrame) Select(selectedIndex + 1);
                if (keyboard.upArrowKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame) Select(selectedIndex - 1);
                if (keyboard.enterKey.wasPressedThisFrame || keyboard.spaceKey.wasPressedThisFrame) Use(cassettes[selectedIndex]);
            }
            if (keyboard.escapeKey.wasPressedThisFrame)
            {
                if (state == State.Idle) EscapeToExamples.Load(); // ana ekrandaysa örnek menüsüne dön
                else if (state == State.TVSettings) BackFromTV();
                else if (state == State.Notebook) BackFromNotebook();
            }
        }

        /// <summary>Seçilen kasetin işini yapar.</summary>
        void Use(Interactable3D item)
        {
            if (item == startCassette) StartGame();
            else if (item == tvSettingsCassette) OpenTVSettings();
            else if (item == notebookCassette) OpenNotebook();
            item.onClick?.Invoke();
        }

        /// <summary>Durumu değiştirir, ipucu yazısını gösterir / gizler.</summary>
        void SetState(State newState)
        {
            state = newState;
            if (hintLabel) hintLabel.gameObject.SetActive(newState == State.Idle);
        }

        /// <summary>
        /// Kaseti raftan çeker, yuvanın tam karşısına getirip etiketi dışarıda kalacak şekilde çevirir,
        /// sonra aynı eksende dümdüz içeri kaydırır.
        /// </summary>
        Sequence InsertCassette(Interactable3D cassette)
        {
            insertedCassette = cassette;
            Transform cassetteTransform = cassette.transform;
            cassetteTransform.DOKill();

            cassetteFollowCamera.Follow = cassetteTransform;
            cassetteFollowCamera.LookAt = cassetteTransform;
            Activate(cassetteFollowCamera);

            Vector3 labelDirection = Vector3.ProjectOnPlane(cassette.LabelDirection, Vector3.up).normalized;
            Vector3 outward = -slotEntry.forward;
            Quaternion targetRotation = Quaternion.FromToRotation(labelDirection, Vector3.ProjectOnPlane(outward, Vector3.up).normalized) * cassetteTransform.rotation;

            Vector3 pulled = cassetteTransform.parent.TransformPoint(cassette.RestLocalPosition + cassette.hoverLocalOffset * 4f);
            Vector3 front = slotEntry.position + outward * 0.3f;

            Sequence sequence = DOTween.Sequence();
            sequence.Append(cassetteTransform.DOMove(pulled, 0.3f).SetEase(Ease.OutCubic));
            sequence.Append(cassetteTransform.DOMove(front, 0.8f).SetEase(Ease.InOutSine));
            sequence.Join(cassetteTransform.DORotateQuaternion(targetRotation, 0.7f).SetEase(Ease.InOutSine));
            sequence.Append(cassetteTransform.DOMove(slotEntry.position, 0.4f).SetEase(Ease.OutSine));
            sequence.Append(cassetteTransform.DOMove(slotInside.position, 0.6f).SetEase(Ease.InOutSine));
            return sequence;
        }

        /// <summary>Takılı kaseti aynı yoldan çıkarıp rafa geri koyar.</summary>
        Sequence EjectCassette()
        {
            Interactable3D cassette = insertedCassette;
            insertedCassette = null;
            Transform cassetteTransform = cassette.transform;
            Vector3 outward = -slotEntry.forward;
            Vector3 restWorld = cassetteTransform.parent.TransformPoint(cassette.RestLocalPosition);
            Quaternion restRotation = cassetteTransform.parent.rotation * cassette.RestLocalRotation;

            Sequence sequence = DOTween.Sequence();
            sequence.Append(cassetteTransform.DOMove(slotEntry.position, 0.5f).SetEase(Ease.InOutSine));
            sequence.Append(cassetteTransform.DOMove(slotEntry.position + outward * 0.3f, 0.35f).SetEase(Ease.OutSine));
            sequence.Append(cassetteTransform.DOMove(restWorld, 0.7f).SetEase(Ease.InOutSine));
            sequence.Join(cassetteTransform.DORotateQuaternion(restRotation, 0.7f));
            sequence.OnComplete(cassette.ResetToRest);
            return sequence;
        }

        /// <summary>Başla: kaseti tak, TV'de "Oynat" göster, sonra Dolly Zoom Timeline'ını oynat.</summary>
        void StartGame()
        {
            SetState(State.Busy);
            Sequence sequence = InsertCassette(startCassette);
            sequence.AppendCallback(() => { Activate(tvCamera); tvScreen.ShowPlaying(); });
            sequence.AppendInterval(1.8f);
            sequence.AppendCallback(PlayStartTimeline);
        }

        /// <summary>Timeline'ı oynatır, bitmeden hemen önce ekranı karartıp oyun sahnesini yükler.</summary>
        void PlayStartTimeline()
        {
            if (!startTimeline)
            {
                SceneFader.Instance.FadeAndLoad(gameSceneName);
                return;
            }
            startTimeline.Play();
            float wait = Mathf.Max(0f, (float)startTimeline.duration - SceneFader.Instance.fadeDuration * 0.5f);
            DOVirtual.DelayedCall(wait, () => SceneFader.Instance.FadeAndLoad(gameSceneName));
        }

        /// <summary>Ayarlar kasetini takar ve TV'de ayarlar panelini açar.</summary>
        void OpenTVSettings()
        {
            SetState(State.Busy);
            Sequence sequence = InsertCassette(tvSettingsCassette);
            sequence.AppendCallback(() => Activate(tvCamera));
            sequence.AppendInterval(0.9f);
            sequence.AppendCallback(() => { tvScreen.ShowSettings(); SetState(State.TVSettings); });
        }

        /// <summary>TV ayarlarından çıkar, kaseti rafa geri koyar. Geri butonu ve Esc çağırır.</summary>
        public void BackFromTV()
        {
            if (state != State.TVSettings) return;
            SetState(State.Busy);
            tvScreen.ShowIdle();
            Activate(cassetteFollowCamera);
            Sequence sequence = EjectCassette();
            sequence.AppendCallback(() => { Activate(mainCamera); SetState(State.Idle); Select(selectedIndex); });
        }

        /// <summary>Kamerayı deftere götürür ve kapağı açar.</summary>
        void OpenNotebook()
        {
            SetState(State.Busy);
            Activate(notebookCamera);
            Sequence sequence = DOTween.Sequence();
            sequence.AppendInterval(1.0f);
            sequence.Append(notebook.Open());
            sequence.AppendCallback(() => SetState(State.Notebook));
        }

        /// <summary>Defteri kapatıp ana görünüme döner. Kapat butonu ve Esc çağırır.</summary>
        public void BackFromNotebook()
        {
            if (state != State.Notebook) return;
            SetState(State.Busy);
            Sequence sequence = notebook.Close();
            sequence.AppendCallback(() => Activate(mainCamera));
            sequence.AppendInterval(0.8f);
            sequence.AppendCallback(() => { SetState(State.Idle); Select(selectedIndex); });
        }
    }
}
