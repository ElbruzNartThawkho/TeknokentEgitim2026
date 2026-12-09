using System;
using System.Collections.Generic;
using System.Linq;
using Teknokent.Cinematics;
using Teknokent.Examples;
using Teknokent.Game;
using TMPro;
using Unity.AI.Navigation;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Events;
using UnityEditor.Localization;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Tables;
using UnityEngine.Playables;
using UnityEngine.Rendering.Universal;
using UnityEngine.Splines;
using UnityEngine.Timeline;
using UnityEngine.UI;
using Unity.Mathematics;

namespace Teknokent.EditorTools
{
    /// <summary>
    /// Basit örnek sahneleri (Assets/Scenes/Ornekler) sıfırdan oluşturur. Her sahne tek bir konuyu gösterir;
    /// objelerdeki Note bileşenleri ne olduğunu anlatır, sol üstteki kutu tuşları gösterir, ESC örnek menüsüne döner.
    /// Dikkat: tekrar çalıştırınca sahneler baştan yazılır, sahnelerde elle yapılan değişiklikler gider.
    /// </summary>
    public static class ExampleSceneBuilder
    {
        /// <summary>Örnek sahnelerin klasörü.</summary>
        const string SceneFolder = "Assets/Scenes/Ornekler";
        /// <summary>Örnek sahneler için oluşturulan düz materyallerin klasörü.</summary>
        const string MaterialFolder = "Assets/Materials/Ornekler";
        /// <summary>PSX karakter modellerinin klasörü.</summary>
        const string CharacterFolder = "Assets/Models/PSX_Models/Characters_psx_1.2/Characters_psx_02/Models/Rig/";
        /// <summary>Yürüme animasyonu.</summary>
        const string WalkClipPath = "Assets/Kevin Iglesias/Human Animations/Animations/Male/Movement/Walk/HumanM@Walk01_Forward.fbx";
        /// <summary>Bekleme animasyonu.</summary>
        const string IdleClipPath = "Assets/Kevin Iglesias/Human Animations/Animations/Male/Idles/HumanM@Idle01.fbx";

        /// <summary>Sahne adı, menüde görünen ad ve kısa açıklama.</summary>
        static readonly (string scene, string label, string description)[] Scenes =
        {
            ("01_Raycaster3D", "3D Raycaster + UnityEvent", "3D objelere tıklayınca Inspector'dan bağlanan olaylar çalışır"),
            ("02_KameraEfektleri", "Cinemachine Kamera Efektleri", "Tek karakter üzerinde takip, orbit, dolly zoom, dutch, sarsıntı"),
            ("03_Timeline", "Timeline", "Animation, Activation, Cinemachine ve Signal track'leri"),
            ("04_Localization", "Localization", "Butonla dil değişir, yazılar tablodan gelir"),
            ("05_RenderSirasi", "URP Render Objects", "Silah duvarın önünde, düşman duvarın arkasından görünür"),
            ("06_NavMesh", "NavMesh", "Zemine tıkla, karakter engellerin etrafından yolunu bulsun"),
            ("07_Splines", "Splines", "Spline üzerinde yürüyen karakter, ray ve dizilen ağaçlar"),
            ("08_Particles", "Particle System", "Yağmur, kar, yaprak, sis, toz fırtınası ve patlama"),
        };

        /// <summary>Örnek menüsünde örneklerden sonra listelenen büyük sahneler.</summary>
        static readonly (string scene, string label, string description)[] BigScenes =
        {
            ("Menu", "Ana Menü (büyük örnek)", "Kaset menüsü, Localization, Dolly Zoom, 3D Raycaster bir arada"),
            ("Oyun", "Oyun (büyük örnek)", "FPS, NavMesh düşmanlar, ragdoll, decal, Render Objects, Timeline giriş"),
            ("Terrain", "Terrain (büyük örnek)", "Heightmap, katman boyama, ağaç ve çimen"),
            ("AnimationRigging", "Animation Rigging (büyük örnek)", "Ayak IK ve silahla nişan alma"),
        };

        [MenuItem("Teknokent/Örnek Sahneleri Oluştur", priority = 20)]
        public static void BuildAll()
        {
            if (!Application.isBatchMode && !EditorUtility.DisplayDialog("Örnek sahneler",
                    "Assets/Scenes/Ornekler içindeki örnek sahneler baştan oluşturulacak. Elle yaptığın değişiklikler gider. Devam?", "Oluştur", "Vazgeç"))
                return;

            EnsureFolder(SceneFolder);
            EnsureFolder(MaterialFolder);
            VisualSetup.CreateSkyboxMaterials();
            VisualSetup.CreateProfile();
            BuildMenu();
            BuildRaycaster();
            BuildCameraEffects();
            BuildTimeline();
            BuildLocalization();
            BuildRenderOrder();
            BuildNavMesh();
            BuildSplines();
            BuildParticles();
            AddScenesToBuildSettings();
            AssetDatabase.SaveAssets();
            Debug.Log("[ExampleSceneBuilder] Örnek sahneler oluşturuldu.");
        }

        /// <summary>Sadece Particle sahnesini ve örnek menüsünü oluşturur (diğer sahnelere dokunmaz).</summary>
        [MenuItem("Teknokent/Örnek Sahne: Particle System", priority = 21)]
        public static void BuildParticlesOnly()
        {
            EnsureFolder(SceneFolder);
            BuildMenu();
            BuildParticles();
            AddScenesToBuildSettings();
            AssetDatabase.SaveAssets();
        }

        // ------------------------------------------------------------------ Sahneler

        /// <summary>00: Örnek sahnelerin listesi.</summary>
        static void BuildMenu()
        {
            NewScene();
            var camera = AddCamera(new Vector3(0, 1, -10), Vector3.zero, false);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.06f, 0.09f, 0.22f);
            AddEventSystem();

            var canvas = AddCanvas("Canvas");
            var title = AddText(canvas.transform, "Baslik", "<b>Teknokent Eğitim 2026 — Örnek Sahneler</b>\n<size=60%>Her sahne tek bir paketi gösterir. Sahnede ESC: bu menüye dön, N: objelerin notlarını aç/kapat.</size>", 46);
            var titleRect = title.rectTransform;
            titleRect.anchorMin = new Vector2(0, 1); titleRect.anchorMax = new Vector2(1, 1); titleRect.pivot = new Vector2(0.5f, 1);
            titleRect.anchoredPosition = new Vector2(0, -30); titleRect.sizeDelta = new Vector2(-80, 140);
            title.alignment = TextAlignmentOptions.Center;

            var list = new GameObject("Liste", typeof(RectTransform), typeof(VerticalLayoutGroup)).GetComponent<RectTransform>();
            list.SetParent(canvas.transform, false);
            list.anchorMin = new Vector2(0.5f, 0); list.anchorMax = new Vector2(0.5f, 1); list.pivot = new Vector2(0.5f, 1);
            list.sizeDelta = new Vector2(900, -200); list.anchoredPosition = new Vector2(0, -190);
            var layout = list.GetComponent<VerticalLayoutGroup>();
            layout.spacing = 8; layout.childControlHeight = true; layout.childControlWidth = true; layout.childForceExpandHeight = false;

            var template = AddButton(list, "OrnekButon", "Sahne", new Color(0.12f, 0.2f, 0.45f));
            template.gameObject.AddComponent<LayoutElement>().preferredHeight = 64;

            var menu = canvas.gameObject.AddComponent<ExampleMenu>();
            menu.listRoot = list;
            menu.buttonTemplate = template;
            menu.entries = Scenes.Concat(BigScenes).Select(s => new ExampleMenu.Entry { sceneName = s.scene, label = s.label, description = s.description }).ToArray();
            AddNote(canvas.gameObject, "Örnek menüsü",
                "ExampleMenu, 'entries' listesindeki her sahne için Buton şablonunu kopyalar ve tıklanınca o sahneyi açar.\n" +
                "Sahnelerin Build Settings'te olması gerekir (Teknokent > Örnek Sahneleri Oluştur bunu yapar).", false);
            SaveScene("00_OrnekMenu");
        }

        /// <summary>01: Physics Raycaster ile 3D objelere tıklama, işi UnityEvent'ler yapar.</summary>
        static void BuildRaycaster()
        {
            NewScene();
            AddLight();
            AddFloor(14, Mat("Zemin_Gri", new Color(0.35f, 0.37f, 0.4f)));
            var camera = AddCamera(new Vector3(0, 3.2f, -7.5f), new Vector3(0, 1, 0), false);
            camera.gameObject.AddComponent<PhysicsRaycaster>();
            AddNote(camera.gameObject, "Physics Raycaster",
                "Kameradaki Physics Raycaster, farenin altındaki Collider'ı bulur ve EventSystem'e verir.\n" +
                "Böylece 3D objeler de UI butonları gibi IPointerClickHandler / IPointerEnterHandler olaylarını alır.\n" +
                "Olmazsa hiçbir 3D obje tıklanmaz. Sahnede EventSystem de olmalı.", false);
            AddEventSystem();
            var info = AddSceneInfo("3D Raycaster + UnityEvent",
                "Objelerin üzerine gel ve tıkla.   N: notlar   ESC: menü\nHer objede ClickableObject var; tıklanınca ne olacağı Inspector'daki On Click listesinde seçili.");

            // Renk değiştiren küp
            var cube = Primitive(PrimitiveType.Cube, "RenkKupu", new Vector3(-3, 0.6f, 0), Vector3.one * 1.2f, Mat("Ornek_Beyaz", Color.white));
            var colorChanger = cube.AddComponent<ColorChanger>();
            var cubeClick = cube.AddComponent<ClickableObject>();
            UnityEventTools.AddPersistentListener(cubeClick.onClick, colorChanger.NextColor);
            UnityEventTools.AddStringPersistentListener(cubeClick.onHoverEnter, info.SetStatus, "Fare: renk küpünün üstünde");
            UnityEventTools.AddStringPersistentListener(cubeClick.onHoverExit, info.SetStatus, "");
            AddNote(cube, "Tıkla → renk değişir",
                "ClickableObject.onClick → ColorChanger.NextColor\nKod 'renk değiştir' demiyor; bağlantı Inspector'da yapıldı. Başka bir metot seçersen başka şey olur.", true);

            // Kapı
            var doorRoot = new GameObject("Kapi");
            doorRoot.transform.position = new Vector3(0.2f, 0, 0.5f);
            var frameMat = Mat("Ornek_Kahve", new Color(0.36f, 0.24f, 0.15f));
            Primitive(PrimitiveType.Cube, "Kasa_Sol", new Vector3(-0.65f, 1.1f, 0), new Vector3(0.15f, 2.2f, 0.2f), frameMat, doorRoot.transform);
            Primitive(PrimitiveType.Cube, "Kasa_Sag", new Vector3(0.65f, 1.1f, 0), new Vector3(0.15f, 2.2f, 0.2f), frameMat, doorRoot.transform);
            Primitive(PrimitiveType.Cube, "Kasa_Ust", new Vector3(0, 2.25f, 0), new Vector3(1.45f, 0.15f, 0.2f), frameMat, doorRoot.transform);
            var hinge = new GameObject("Mentese");
            hinge.transform.SetParent(doorRoot.transform, false);
            hinge.transform.localPosition = new Vector3(-0.57f, 0, 0);
            var door = Primitive(PrimitiveType.Cube, "KapiKanadi", new Vector3(0.57f, 1.08f, 0), new Vector3(1.12f, 2.1f, 0.08f), Mat("Ornek_KapiYesil", new Color(0.25f, 0.5f, 0.35f)), hinge.transform);
            var doorToggle = hinge.AddComponent<DoorToggle>();
            doorToggle.sceneInfo = info;
            var doorClick = door.AddComponent<ClickableObject>();
            doorClick.hoverScale = 1.03f;
            UnityEventTools.AddPersistentListener(doorClick.onClick, doorToggle.Toggle);
            AddNote(door, "Tıkla → kapı açılır",
                "ClickableObject.onClick → DoorToggle.Toggle (Menteşe objesinde)\nKapı kendi ortasından değil menteşeden döner: dönme noktası için boş bir üst obje kullanıldı.", true, new Vector3(0, 1.5f, 0));

            // Karakter ve sayaç
            var character = Character("Male/Character_05", "Karakter", new Vector3(3, 0, 0), 200, IdleController());
            var capsule = character.AddComponent<CapsuleCollider>();
            capsule.center = new Vector3(0, 0.9f, 0); capsule.height = 1.8f; capsule.radius = 0.35f;
            var counter = character.AddComponent<ClickCounter>();
            var counterLabel = WorldText("SayacYazisi", new Vector3(3, 2.3f, 0), "Tıklama: 0", 3);
            counter.counterLabel = counterLabel;
            var charClick = character.AddComponent<ClickableObject>();
            charClick.hoverScale = 1.05f;
            UnityEventTools.AddPersistentListener(charClick.onClick, counter.Increment);
            AddNote(character, "Tıkla → sayaç artar",
                "Collider: Capsule Collider (raycast için şart).\nClickableObject.onClick → ClickCounter.Increment\nAynı olaya birden çok metot bağlanabilir (+ ile).", true, new Vector3(0, 2.9f, 0));

            // World Space UI butonu
            var worldCanvas = AddCanvas("DunyaCanvas", RenderMode.WorldSpace);
            var worldRect = worldCanvas.GetComponent<RectTransform>();
            worldRect.sizeDelta = new Vector2(320, 110);
            worldRect.position = new Vector3(4.6f, 0.5f, -0.4f);
            worldRect.localScale = Vector3.one * 0.005f;
            worldRect.rotation = Quaternion.Euler(20, 0, 0);
            var resetButton = AddButton(worldRect, "SifirlaButonu", "Sayacı sıfırla", new Color(0.6f, 0.2f, 0.2f));
            Stretch(resetButton.GetComponent<RectTransform>());
            UnityEventTools.AddPersistentListener(resetButton.onClick, counter.ResetCount);
            AddNote(worldCanvas.gameObject, "World Space buton",
                "Bu normal bir uGUI Button; Canvas'ı World Space. Onu Physics Raycaster değil, Canvas'taki Graphic Raycaster yakalar.\nButton.onClick → ClickCounter.ResetCount", false);

            SaveScene("01_Raycaster3D");
        }

        /// <summary>02: Tek karakter üzerinde Cinemachine kameraları ve efektleri.</summary>
        static void BuildCameraEffects()
        {
            NewScene();
            AddLight();
            AddFloor(30, Mat("Zemin_Gri", new Color(0.35f, 0.37f, 0.4f)));
            AddGridMarkers();
            var camera = AddCamera(new Vector3(0, 2, -8), new Vector3(0, 1, 0), true);
            var brain = camera.GetComponent<CinemachineBrain>();
            brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, 1.2f);
            AddEventSystem();
            var info = AddSceneInfo("Cinemachine Kamera Efektleri",
                "1: Sabit kamera (LookAt)   2: Takip + el titremesi   3: Orbit   4: Dolly Zoom   5: Dutch açı\nSpace: Impulse (sarsıntı)   N: notlar   ESC: menü");

            var walker = new GameObject("Yuruyen");
            walker.transform.position = new Vector3(-3, 0, 0);
            var mover = walker.AddComponent<PingPongMover>();
            mover.offset = new Vector3(6, 0, 0);
            mover.speed = 1.2f;
            var model = Character("Male/Character_Sheriff_N", "Model", Vector3.zero, 0, WalkController(), walker.transform);
            var impulse = walker.AddComponent<CinemachineImpulseSource>();
            impulse.DefaultVelocity = new Vector3(0.4f, -0.8f, 0);
            AddNote(walker, "Kameraların hedefi",
                "Bütün kameralar bu objeyi izler (Tracking Target). PingPongMover ile iki nokta arasında yürür.\n" +
                "Impulse Source: Space'e basınca sarsıntı gönderir; kameralardaki Impulse Listener bu sarsıntıyı alır.", false, new Vector3(0, 2.4f, 0));

            var cameraRoot = new GameObject("Kameralar");
            var cams = new List<CinemachineCamera>();

            var fixedCam = VirtualCamera("1_Sabit", new Vector3(0, 3, -9), cameraRoot.transform, walker.transform);
            fixedCam.gameObject.AddComponent<CinemachineRotationComposer>().TargetOffset = new Vector3(0, 1.1f, 0);
            cams.Add(fixedCam);

            var followCam = VirtualCamera("2_Takip", new Vector3(0, 2, -5), cameraRoot.transform, walker.transform);
            var follow = followCam.gameObject.AddComponent<CinemachineFollow>();
            follow.FollowOffset = new Vector3(0, 1.8f, -3.5f);
            follow.TrackerSettings.BindingMode = Unity.Cinemachine.TargetTracking.BindingMode.WorldSpace;
            followCam.gameObject.AddComponent<CinemachineRotationComposer>().TargetOffset = new Vector3(0, 1.3f, 0);
            var noise = followCam.gameObject.AddComponent<CinemachineBasicMultiChannelPerlin>();
            noise.NoiseProfile = AssetDatabase.LoadAssetAtPath<NoiseSettings>("Packages/com.unity.cinemachine/Presets/Noise/Handheld_normal_mild.asset");
            cams.Add(followCam);

            var orbitCam = VirtualCamera("3_Orbit", new Vector3(0, 2, -5), cameraRoot.transform, walker.transform);
            var orbit = orbitCam.gameObject.AddComponent<OrbitAround>();
            orbit.target = walker.transform; orbit.radius = 4.5f; orbit.height = 1.8f; orbit.lookOffset = new Vector3(0, 1.1f, 0);
            cams.Add(orbitCam);

            var dollyDirection = new GameObject("DollyYonu").transform;
            dollyDirection.SetParent(cameraRoot.transform, false);
            dollyDirection.rotation = Quaternion.Euler(0, 180, 0);
            var dollyCam = VirtualCamera("4_DollyZoom", new Vector3(0, 1.5f, -6), cameraRoot.transform, null);
            var dolly = dollyCam.gameObject.AddComponent<DollyZoom>();
            dolly.target = walker.transform; dolly.orientation = dollyDirection; dolly.frameWidth = 4f;
            dolly.startDistance = 14f; dolly.endDistance = 3.5f; dolly.targetOffset = new Vector3(0, 1.2f, 0);
            cams.Add(dollyCam);

            var dutchCam = VirtualCamera("5_Dutch", new Vector3(2.5f, 0.6f, -4.5f), cameraRoot.transform, walker.transform);
            dutchCam.gameObject.AddComponent<CinemachineRotationComposer>().TargetOffset = new Vector3(0, 1.2f, 0);
            cams.Add(dutchCam);

            foreach (var cam in cams) cam.gameObject.AddComponent<CinemachineImpulseListener>();

            var demo = cameraRoot.AddComponent<CameraEffectsDemo>();
            demo.cameras = cams.ToArray();
            demo.cameraNames = new[] { "Sabit (yerinden oynamaz, sadece döner)", "Takip + el titremesi (Noise)", "Orbit (etrafında döner)", "Dolly Zoom (yaklaşırken FOV açılır)", "Dutch (yatık açı)" };
            demo.dollyZoom = dolly; demo.orbit = orbit; demo.dutchCamera = dutchCam; demo.impulseSource = impulse; demo.sceneInfo = info;
            AddNote(cameraRoot, "Cinemachine kameraları",
                "Her çocuk bir Cinemachine Camera. Ekranda hangisinin görüneceğine Priority karar verir; CameraEffectsDemo tuşa basınca seçilenin Priority'sini 10 yapar.\n" +
                "Ana kameradaki Cinemachine Brain geçişi 1.2 sn EaseInOut blend ile yumuşatır.\n" +
                "1 Sabit: Rotation Composer (sadece bakar)\n2 Takip: Follow + Rotation Composer + Basic Multi Channel Perlin (Handheld)\n" +
                "3 Orbit: OrbitAround scripti\n4 Dolly Zoom: mesafe azalırken FOV büyür, karakter aynı boyda kalır, arka plan uzar\n5 Dutch: Lens > Dutch açısı", false);

            SaveScene("02_KameraEfektleri");
        }

        /// <summary>03: Timeline ile animasyon, obje açma, kamera geçişi ve sinyal.</summary>
        static void BuildTimeline()
        {
            NewScene();
            AddLight();
            AddFloor(20, Mat("Zemin_Gri", new Color(0.35f, 0.37f, 0.4f)));
            var camera = AddCamera(new Vector3(0, 3, -9), new Vector3(0, 1, 0), true);
            var brain = camera.GetComponent<CinemachineBrain>();
            AddEventSystem();
            var info = AddSceneInfo("Timeline",
                "Space: oynat / duraklat   R: baştan   N: notlar   ESC: menü\nTimeline penceresini açıp (Window > Sequencing > Timeline) 'Timeline' objesini seç, track'leri izle.");
            var timeLabel = AddText(info.infoLabel.canvas.transform, "ZamanYazisi", "", 30);
            timeLabel.rectTransform.anchorMin = timeLabel.rectTransform.anchorMax = new Vector2(0.5f, 0);
            timeLabel.rectTransform.pivot = new Vector2(0.5f, 0);
            timeLabel.rectTransform.anchoredPosition = new Vector2(0, 30);
            timeLabel.rectTransform.sizeDelta = new Vector2(900, 60);
            timeLabel.alignment = TextAlignmentOptions.Center;

            // Yürüyen karakter: üst obje Timeline ile hareket eder, alttaki model yürüme animasyonunu oynar
            var walker = new GameObject("Yuruyen");
            var walkerAnimator = walker.AddComponent<Animator>();
            Character("Female/Character_Female_03", "Model", Vector3.zero, 0, WalkController(), walker.transform);

            var sign = WorldText("Tabela", new Vector3(-4.5f, 1.6f, 3), "Activation Track:\nşu an açığım", 4);
            sign.color = new Color(1f, 0.85f, 0.3f);

            var cameraRoot = new GameObject("Kameralar");
            var wideCam = VirtualCamera("GenisAci", new Vector3(0, 3, -9), cameraRoot.transform, walker.transform);
            wideCam.gameObject.AddComponent<CinemachineRotationComposer>().TargetOffset = new Vector3(0, 1, 0);
            var closeCam = VirtualCamera("YakinPlan", new Vector3(0, 1.6f, -3), cameraRoot.transform, walker.transform);
            var follow = closeCam.gameObject.AddComponent<CinemachineFollow>();
            follow.FollowOffset = new Vector3(1.5f, 1.6f, -2.5f);
            follow.TrackerSettings.BindingMode = Unity.Cinemachine.TargetTracking.BindingMode.WorldSpace;
            closeCam.gameObject.AddComponent<CinemachineRotationComposer>().TargetOffset = new Vector3(0, 1.4f, 0);
            closeCam.Priority = -1;

            // Timeline asset
            EnsureFolder("Assets/Timelines");
            const string timelinePath = "Assets/Timelines/Ornek_Timeline.playable";
            AssetDatabase.DeleteAsset(timelinePath);
            var timeline = ScriptableObject.CreateInstance<TimelineAsset>();
            AssetDatabase.CreateAsset(timeline, timelinePath);

            const string signalPath = "Assets/Timelines/Ornek_Sinyal.signal";
            var signal = AssetDatabase.LoadAssetAtPath<SignalAsset>(signalPath);
            if (!signal)
            {
                signal = ScriptableObject.CreateInstance<SignalAsset>();
                AssetDatabase.CreateAsset(signal, signalPath);
            }

            var director = new GameObject("Timeline").AddComponent<PlayableDirector>();
            director.playableAsset = timeline;
            director.extrapolationMode = DirectorWrapMode.Loop;
            director.playOnAwake = true;

            // 1) Animation track: karakteri sağa yürüt, dön, geri yürüt
            var animationTrack = timeline.CreateTrack<AnimationTrack>(null, "Yuruyen (Animation)");
            animationTrack.trackOffset = TrackOffset.ApplyTransformOffsets;
            var moveClip = new AnimationClip { name = "Yuruyus_Yolu" };
            SetCurve(moveClip, "m_LocalPosition.x", (0, -3), (3, 3), (3.4f, 3), (6.4f, -3), (6.8f, -3));
            SetCurve(moveClip, "m_LocalPosition.y", (0, 0), (6.8f, 0));
            SetCurve(moveClip, "m_LocalPosition.z", (0, 0), (6.8f, 0));
            SetCurve(moveClip, "localEulerAnglesRaw.x", (0, 0), (6.8f, 0));
            SetCurve(moveClip, "localEulerAnglesRaw.y", (0, 90), (3, 90), (3.4f, 270), (6.4f, 270), (6.8f, 450));
            SetCurve(moveClip, "localEulerAnglesRaw.z", (0, 0), (6.8f, 0));
            AssetDatabase.AddObjectToAsset(moveClip, timeline);
            var moveTimelineClip = animationTrack.CreateClip(moveClip);
            moveTimelineClip.displayName = "Yürüyüş yolu";
            ((AnimationPlayableAsset)moveTimelineClip.asset).removeStartOffset = false;
            director.SetGenericBinding(animationTrack, walkerAnimator);

            // 2) Activation track: tabelayı 2-4.5 sn arası aç
            var activationTrack = timeline.CreateTrack<ActivationTrack>(null, "Tabela (Activation)");
            var activeClip = activationTrack.CreateDefaultClip();
            activeClip.start = 2; activeClip.duration = 2.5; activeClip.displayName = "Açık";
            director.SetGenericBinding(activationTrack, sign.gameObject);

            // 3) Cinemachine track: geniş açı → yakın plan → geniş açı
            var cinemachineTrack = timeline.CreateTrack<CinemachineTrack>(null, "Kamera (Cinemachine)");
            AddShot(cinemachineTrack, director, wideCam, 0, 3.3, "Geniş açı");
            AddShot(cinemachineTrack, director, closeCam, 2.8, 3, "Yakın plan");
            AddShot(cinemachineTrack, director, wideCam, 5.3, 1.5, "Geniş açı");
            director.SetGenericBinding(cinemachineTrack, brain);

            // 4) Signal track: 5. saniyede sinyal gönder
            var signalTrack = timeline.CreateTrack<SignalTrack>(null, "Sinyal (Signal)");
            var emitter = signalTrack.CreateMarker<SignalEmitter>(5.0);
            emitter.asset = signal;
            emitter.retroactive = false;
            var receiver = director.gameObject.AddComponent<SignalReceiver>();
            var reaction = new UnityEvent();
            UnityEventTools.AddStringPersistentListener(reaction, info.SetStatus, "Signal geldi (5. saniye) → SceneInfo.SetStatus çağrıldı");
            receiver.AddReaction(signal, reaction);
            director.SetGenericBinding(signalTrack, receiver);

            var colorChanger = sign.gameObject.AddComponent<ColorChanger>();
            colorChanger.targetRenderer = sign.GetComponent<Renderer>();

            var controls = director.gameObject.AddComponent<TimelineControls>();
            controls.director = director;
            controls.timeLabel = timeLabel;
            EditorUtility.SetDirty(timeline);
            AddNote(director.gameObject, "Timeline (Playable Director)",
                "Playable Director, Ornek_Timeline asset'ini oynatır (Wrap Mode: Loop).\n" +
                "Animation Track: 'Yuruyen' objesini taşır (pozisyon/dönüş eğrileri). Modelin yürüme animasyonu kendi Animator'ünden gelir.\n" +
                "Activation Track: Tabela'yı 2–4.5 sn arası açar.\nCinemachine Track: kamera çekimlerini sıralar; üst üste binen yerde blend olur.\n" +
                "Signal Track: 5. sn'de Ornek_Sinyal'i gönderir; Signal Receiver bunu UnityEvent'e çevirir.", false);
            AddNote(walker, "Timeline ile yürüyen karakter",
                "Üst objenin (Yuruyen) Animator'ü boş; Timeline ona bağlı (binding). Track Offset: Apply Transform Offsets.\nAlttaki Model ayrı bir Animator ile yürüme döngüsünü oynatır.", true, new Vector3(0, 2.3f, 0));

            SaveScene("03_Timeline");
        }

        /// <summary>04: Localization: buton ile dil değiştirme, yazılar String Table'dan gelir.</summary>
        static void BuildLocalization()
        {
            var table = EnsureExampleStringTable();

            NewScene();
            AddLight();
            AddFloor(14, Mat("Zemin_Gri", new Color(0.35f, 0.37f, 0.4f)));
            AddCamera(new Vector3(0, 2.2f, -5), new Vector3(0, 1.4f, 0), false);
            AddEventSystem();
            var info = AddSceneInfo("Localization",
                "Butonlarla veya 1 / 2 tuşlarıyla dili değiştir.   N: notlar   ESC: menü\nYazılar 'Ornekler' String Table'ından gelir (Window > Asset Management > Localization Tables).");

            var switcher = new GameObject("DilDegistirici").AddComponent<LocaleSwitcher>();
            AddNote(switcher.gameObject, "Locale Switcher",
                "SetLocale(\"tr\") / SetLocale(\"en\") → LocalizationSettings.SelectedLocale değişir.\nDil değişince sahnedeki bütün Localize String Event'ler yazısını tablodan yeniden alır.", false);

            var canvas = AddCanvas("Canvas");
            var title = AddText(canvas.transform, "Baslik", "", 52);
            title.rectTransform.anchorMin = title.rectTransform.anchorMax = new Vector2(0.5f, 1);
            title.rectTransform.pivot = new Vector2(0.5f, 1);
            title.rectTransform.anchoredPosition = new Vector2(0, -150);
            title.rectTransform.sizeDelta = new Vector2(1200, 80);
            title.alignment = TextAlignmentOptions.Center;
            Localize(title, table, "baslik");
            AddNote(title.gameObject, "Localize String Event",
                "String Reference: Ornekler / baslik.\nUpdate String olayı → TextMeshProUGUI.text. Yazı tabloya göre değişir, kodda metin yok.", false);

            var body = AddText(canvas.transform, "Aciklama", "", 30);
            body.rectTransform.anchorMin = body.rectTransform.anchorMax = new Vector2(0.5f, 1);
            body.rectTransform.pivot = new Vector2(0.5f, 1);
            body.rectTransform.anchoredPosition = new Vector2(0, -230);
            body.rectTransform.sizeDelta = new Vector2(1100, 120);
            body.alignment = TextAlignmentOptions.Center;
            Localize(body, table, "aciklama");

            var buttons = new GameObject("Butonlar", typeof(RectTransform), typeof(HorizontalLayoutGroup)).GetComponent<RectTransform>();
            buttons.SetParent(canvas.transform, false);
            buttons.anchorMin = buttons.anchorMax = new Vector2(0.5f, 0);
            buttons.pivot = new Vector2(0.5f, 0);
            buttons.anchoredPosition = new Vector2(0, 40);
            buttons.sizeDelta = new Vector2(560, 80);
            var row = buttons.GetComponent<HorizontalLayoutGroup>();
            row.spacing = 20; row.childControlWidth = true; row.childControlHeight = true;
            var trButton = AddButton(buttons, "Turkce", "Türkçe", new Color(0.65f, 0.15f, 0.15f));
            var enButton = AddButton(buttons, "English", "English", new Color(0.15f, 0.25f, 0.6f));
            UnityEventTools.AddStringPersistentListener(trButton.onClick, switcher.SetLocale, "tr");
            UnityEventTools.AddStringPersistentListener(enButton.onClick, switcher.SetLocale, "en");
            AddNote(buttons.gameObject, "Dil butonları",
                "Button.onClick → LocaleSwitcher.SetLocale, parametre olarak \"tr\" veya \"en\" yazılı.\nAynı script'i iki buton farklı parametreyle kullanıyor.", false);

            var character = Character("Male/Character_25_Doctor", "Karakter", new Vector3(-1.3f, 0, 0.5f), 160, IdleController());
            var speech = WorldText("KonusmaBalonu", new Vector3(-1.3f, 2.25f, 0.5f), "", 2.4f);
            speech.rectTransform.sizeDelta = new Vector2(3.2f, 1.2f);
            Localize(speech, table, "konusma");
            AddNote(character, "3D yazı da çevrilir",
                "Konuşma balonu World Space bir TextMeshPro. Ona da Localize String Event eklendi (Ornekler / konusma).", false, new Vector3(0, 2.9f, 0));

            var exitSign = WorldText("CikisTabelasi", new Vector3(1.8f, 1.6f, 1.2f), "", 5);
            exitSign.color = new Color(0.4f, 1f, 0.45f);
            Localize(exitSign, table, "cikis");
            var signBoard = Primitive(PrimitiveType.Cube, "TabelaZemini", new Vector3(1.8f, 1.6f, 1.26f), new Vector3(1.7f, 0.55f, 0.05f), Mat("Ornek_Koyu", new Color(0.08f, 0.1f, 0.12f)));
            UnityEngine.Object.DestroyImmediate(signBoard.GetComponent<Collider>());
            signBoard.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

            SaveScene("04_Localization");
        }

        /// <summary>05: URP Render Objects: silah her zaman önde, düşman duvar arkasından görünür.</summary>
        static void BuildRenderOrder()
        {
            NewScene();
            AddLight();
            AddFloor(20, Mat("Zemin_Gri", new Color(0.35f, 0.37f, 0.4f)));
            AddEventSystem();
            var info = AddSceneInfo("URP Render Objects (çizim sırası)",
                "W / S: duvara yaklaş / uzaklaş   A / D: yana kay\nF: silah feature'ları aç/kapa   G: X-Ray aç/kapa   N: notlar   ESC: menü");

            var player = new GameObject("Oyuncu");
            player.transform.position = new Vector3(0, 0, -3.5f);
            player.AddComponent<KeyboardMover>().speed = 2f;
            var camera = AddCamera(Vector3.zero, Vector3.zero, false);
            camera.transform.SetParent(player.transform, false);
            camera.transform.localPosition = new Vector3(0, 1.6f, 0);
            camera.transform.localRotation = Quaternion.identity;
            camera.nearClipPlane = 0.03f;

            var gunPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Models/PSX_Models/PSX firearms basic kit/PSX firearms basic kit/AK.fbx");
            var gun = (GameObject)PrefabUtility.InstantiatePrefab(gunPrefab);
            gun.name = "Silah_AK";
            gun.transform.SetParent(camera.transform, false);
            gun.transform.localPosition = new Vector3(0.16f, -0.17f, 0.36f);
            gun.transform.localRotation = new Quaternion(0, -0.7071068f, -0.7071068f, 0); // Oyun sahnesindeki silah yönü
            SetLayerRecursive(gun, ProjectSetup.LayerWeapon);
            AddNote(player, "Silah: Weapon layer'ı",
                "Silah 'Weapon' layer'ında. Renderer'da Opaque Layer Mask'tan Weapon çıkarıldı; silahı iki Render Objects feature'ı çizer:\n" +
                "Silah_OndeCiz: Depth Test = Always, silah duvarın önüne geçer. Silah_Duzelt: Depth Test = Less Equal, silahın kendi parçaları doğru sıralanır.\n" +
                "Duvara yaklaş (W): silah duvarın içine girmez. F ile kapatınca girdiğini görürsün.", false);

            var wall = Primitive(PrimitiveType.Cube, "Duvar", new Vector3(0, 1.5f, 0), new Vector3(8, 3, 0.4f), Mat("Ornek_Tugla", new Color(0.55f, 0.32f, 0.25f)));
            AddNote(wall, "Normal duvar", "Default layer, normal opak geçişte çizilir.", true, new Vector3(0, 1.9f, 0));

            var enemyRoot = new GameObject("Dusman");
            enemyRoot.transform.position = new Vector3(-2.5f, 0, 2.5f);
            var mover = enemyRoot.AddComponent<PingPongMover>();
            mover.offset = new Vector3(5, 0, 0);
            mover.speed = 1.2f;
            var enemyModel = Character("Killer_M/Character_Killer", "Model", Vector3.zero, 0, WalkController(), enemyRoot.transform);
            SetLayerRecursive(enemyModel, ProjectSetup.LayerEnemy);
            AddNote(enemyRoot, "Düşman: Enemy layer'ı",
                "Dusman_1_Isaretle: görünen kısımlarını stencil'e 1 yazar (Depth Test Equal).\n" +
                "Dusman_2_XRay: duvarın arkasında kalan kısmı (Depth Test Greater) düz renkli M_DusmanSiluet materyaliyle çizer; stencil 1 olan yerlere çizmez.\nShader yazılmadı, hepsi URP Renderer ayarı.", true, new Vector3(0, 2.4f, 0));

            var toggle = new GameObject("RenderFeatureToggle").AddComponent<RenderFeatureToggle>();
            toggle.rendererAssets = new[]
            {
                AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/Settings/PC_Renderer.asset"),
                AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/Settings/Mobile_Renderer.asset"),
            };
            AddNote(toggle.gameObject, "Feature'ları aç / kapa",
                "F ve G tuşları Renderer asset'indeki feature'ları SetActive ile açıp kapatır. Ayarlar: Assets/Settings/PC_Renderer > Renderer Features.", false);

            SaveScene("05_RenderSirasi");
        }

        /// <summary>06: NavMesh: tıklanan yere giden karakter, sabit ve hareketli engeller.</summary>
        static void BuildNavMesh()
        {
            NewScene();
            AddLight();
            var ground = new GameObject("Zemin");
            var floor = AddFloor(20, Mat("Zemin_Gri", new Color(0.35f, 0.37f, 0.4f)));
            floor.transform.SetParent(ground.transform, true);
            var wallMat = Mat("Ornek_Tugla", new Color(0.55f, 0.32f, 0.25f));
            Primitive(PrimitiveType.Cube, "Engel_1", new Vector3(-2, 0.75f, 1), new Vector3(6, 1.5f, 0.4f), wallMat, ground.transform);
            Primitive(PrimitiveType.Cube, "Engel_2", new Vector3(3, 0.75f, -2), new Vector3(0.4f, 1.5f, 5), wallMat, ground.transform);
            Primitive(PrimitiveType.Cube, "Engel_3", new Vector3(-4, 0.75f, -3), new Vector3(3, 1.5f, 0.4f), wallMat, ground.transform);

            var surface = ground.AddComponent<NavMeshSurface>();
            surface.collectObjects = CollectObjects.Children;
            surface.useGeometry = NavMeshCollectGeometry.PhysicsColliders;
            surface.BuildNavMesh();
            string navPath = SceneFolder + "/06_NavMesh_NavMeshData.asset";
            AssetDatabase.DeleteAsset(navPath);
            AssetDatabase.CreateAsset(surface.navMeshData, navPath);
            AddNote(ground, "NavMesh Surface",
                "Zemin ve çocuklarından (duvarlar) yürünebilir alanı hesaplar. Bake düğmesi bu objede.\n" +
                "Duvar eklersen / taşırsan tekrar Bake etmen gerekir. Mavi alan = yürünebilir (Gizmos açıkken).", false);

            var movingObstacle = Primitive(PrimitiveType.Cube, "HareketliEngel", new Vector3(1, 0.5f, 3.5f), new Vector3(1.2f, 1f, 1.2f), Mat("Ornek_Sari", new Color(0.95f, 0.75f, 0.2f)));
            var obstacle = movingObstacle.AddComponent<NavMeshObstacle>();
            obstacle.carving = true;
            var obstacleMover = movingObstacle.AddComponent<PingPongMover>();
            obstacleMover.offset = new Vector3(0, 0, 3.5f); obstacleMover.speed = 0.8f; obstacleMover.faceDirection = false;
            AddNote(movingObstacle, "NavMesh Obstacle (Carve)",
                "Bake'e girmez; oyun sırasında NavMesh'te delik açar. Karakter onun etrafından dolaşır.", true, new Vector3(0, 1.6f, 0), 2.2f);

            var camera = AddCamera(new Vector3(0, 13, -10), new Vector3(0, 0, 0.5f), false);
            AddEventSystem();
            AddSceneInfo("NavMesh", "Zemine sol tıkla: karakter oraya yürür.   N: notlar   ESC: menü\nSarı küp NavMesh Obstacle: yolu kapatırsa karakter başka yoldan gider.");

            var marker = Primitive(PrimitiveType.Cylinder, "TiklamaIsareti", new Vector3(0, 0.02f, 0), new Vector3(0.5f, 0.01f, 0.5f), Mat("Ornek_Yesil", new Color(0.3f, 1f, 0.4f)));
            UnityEngine.Object.DestroyImmediate(marker.GetComponent<Collider>());

            var agentObject = Character("Male/Character_17_Police", "Karakter", new Vector3(-6, 0, -6), 0, LocomotionController());
            var agent = agentObject.AddComponent<NavMeshAgent>();
            agent.speed = 1.6f; agent.angularSpeed = 360; agent.acceleration = 12; agent.radius = 0.3f; agent.height = 1.8f; agent.stoppingDistance = 0.1f;
            var clickToMove = agentObject.AddComponent<ClickToMove>();
            clickToMove.animator = agentObject.GetComponent<Animator>();
            clickToMove.clickMarker = marker.transform;
            clickToMove.groundMask = 1;
            AddNote(agentObject, "NavMesh Agent",
                "ClickToMove: fareden ışın atar, çarptığı noktayı agent.SetDestination ile hedef yapar. Yolu agent kendisi bulur.\n" +
                "Animator'deki Speed parametresine agent.velocity yazılır: dururken Idle, yürürken Walk.", true, new Vector3(0, 2.3f, 0), 2.2f);

            SaveScene("06_NavMesh");
        }

        /// <summary>07: Splines: spline üstünde yürüyen karakter, extrude ile ray, instantiate ile ağaç dizisi.</summary>
        static void BuildSplines()
        {
            NewScene();
            AddLight();
            AddFloor(40, Mat("Zemin_Cimen", new Color(0.3f, 0.42f, 0.25f)));
            AddCamera(new Vector3(0, 8, -12), new Vector3(0, 0, 1.5f), false);
            AddEventSystem();
            AddSceneInfo("Splines", "Karakter spline üzerinde yürüyor.   N: notlar   ESC: menü\nSahnede 'Yol' objesini seç: Scene görünümünde noktaları (knot) taşıyabilirsin; ray ve ağaçlar kendini günceller.");

            var path = new GameObject("Yol");
            var container = path.AddComponent<SplineContainer>();
            var spline = container.Spline;
            spline.Clear();
            var points = new[] { new Vector3(-6, 0, -3), new Vector3(-2, 0, -5), new Vector3(4, 0, -4), new Vector3(7, 0, 0), new Vector3(4, 0, 4), new Vector3(-1, 0, 2.5f), new Vector3(-6, 0, 4) };
            foreach (var point in points) spline.Add(new BezierKnot((float3)point), TangentMode.AutoSmooth);
            spline.Closed = true;
            AddNote(path, "Spline Container",
                "Yolu tanımlayan eğri. Noktalar (knot) Auto Smooth: aradaki eğriyi Unity kendisi yumuşatır.\n" +
                "Aynı spline'ı üç bileşen kullanıyor: Spline Extrude (ray), Spline Animate (karakter), Spline Instantiate (ağaçlar).", false);

            var rail = new GameObject("Ray (SplineExtrude)");
            rail.transform.SetParent(path.transform, false);
            rail.transform.localPosition = new Vector3(0, 0.03f, 0);
            rail.AddComponent<MeshFilter>();
            rail.AddComponent<MeshRenderer>().sharedMaterial = Mat("Ornek_Sari", new Color(0.95f, 0.75f, 0.2f));
            var extrude = rail.AddComponent<SplineExtrude>();
            extrude.Container = container;
            extrude.Radius = 0.06f; extrude.Sides = 8; extrude.SegmentsPerUnit = 4; extrude.Capped = false;
            extrude.Rebuild();
            AddNote(rail, "Spline Extrude", "Spline boyunca boru şeklinde mesh üretir (Radius, Sides, Segments Per Unit). Yol, kablo, ray için kullanılır.", false);

            var walker = new GameObject("Yuruyen (SplineAnimate)");
            var animate = walker.AddComponent<SplineAnimate>();
            animate.Container = container;
            animate.AnimationMethod = SplineAnimate.Method.Speed;
            animate.MaxSpeed = 1.3f;
            animate.Loop = SplineAnimate.LoopMode.Loop;
            animate.Alignment = SplineAnimate.AlignmentMode.SplineElement;
            animate.PlayOnAwake = true;
            Character("Female/Character_Female_10", "Model", Vector3.zero, 0, WalkController(), walker.transform);
            AddNote(walker, "Spline Animate",
                "Objeyi spline üzerinde taşır. Method: Speed (1.3 m/sn, yürüme animasyonuyla uyumlu), Loop: Loop, Alignment: Spline Element (yola göre döner).", true, new Vector3(0, 2.3f, 0), 1.4f);

            var treeLine = new GameObject("AgacDizisi");
            var outerContainer = treeLine.AddComponent<SplineContainer>();
            var outer = outerContainer.Spline;
            outer.Clear();
            foreach (var point in new[] { new Vector3(-12, 0, 8), new Vector3(-4, 0, 9.5f), new Vector3(4, 0, 8.5f), new Vector3(12, 0, 9.5f) })
                outer.Add(new BezierKnot((float3)point), TangentMode.AutoSmooth);
            var instantiate = treeLine.AddComponent<SplineInstantiate>();
            instantiate.Container = outerContainer;
            instantiate.itemsToInstantiate = Enumerable.Range(1, 3)
                .Select(i => AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Terrain/VegetationPrefabs/Tree_0{i}.prefab"))
                .Where(prefab => prefab)
                .Select(prefab => new SplineInstantiate.InstantiableItem { Prefab = prefab, Probability = 33f })
                .ToArray();
            instantiate.InstantiateMethod = SplineInstantiate.Method.SpacingDistance;
            instantiate.MinSpacing = 2.5f;
            instantiate.MaxSpacing = 3.5f;
            instantiate.UpdateInstances();
            AddNote(treeLine, "Spline Instantiate",
                "Spline boyunca prefab dizer (Tree_01..03, rastgele seçim). Spacing: 2.5–3.5 m. Çit, ağaç, direk, sokak lambası dizmek için.", true, new Vector3(0, 4f, 9), 2.5f);

            SaveScene("07_Splines");
        }

        /// <summary>08: Hazır Particle System efektleri: hava durumu ve patlama.</summary>
        static void BuildParticles()
        {
            NewScene();
            AddLight();
            AddFloor(40, Mat("Zemin_Cimen", new Color(0.3f, 0.42f, 0.25f)));
            var camera = AddCamera(new Vector3(0, 2.2f, -8), new Vector3(0, 1.2f, 0), false);
            AddEventSystem();
            var info = AddSceneInfo("Particle System",
                "1: Yağmur   2: Kar   3: Yaprak   4: Sis   5: Toz fırtınası   0: kapat\nSpace: patlama   J: jel   N: notlar   ESC: menü\nAteş elle kuruldu (Alev, Duman, Kıvılcım). Kan ve su damlası Unity Particle Pack'ten. Yerdeki leke Decal.");

            Character("Male/Character_05", "Karakter", new Vector3(-1.5f, 0, 0), 160, IdleController());
            var walker = new GameObject("Yuruyen");
            walker.transform.position = new Vector3(-3, 0, 2.5f);
            walker.AddComponent<PingPongMover>().offset = new Vector3(6, 0, 0);
            Character("Female/Character_Female_03", "Model", Vector3.zero, 0, WalkController(), walker.transform);

            // Hava efektleri kameraya bağlı: kamera nereye giderse yağmur da onunla gelir, bütün haritaya yağdırmak gerekmez.
            var weatherRoot = new GameObject("Hava (kameraya bağlı)");
            weatherRoot.transform.SetParent(camera.transform, false);
            (string prefab, string label)[] weather =
            {
                ("Raining/Raining_Heavy", "Yağmur"), ("Snowing/Snowing_Heavy", "Kar"), ("Autumn/Autumn_Medium", "Yaprak"),
                ("Mist/Mist_Heavy", "Sis"), ("StormDust/StormDust_Medium", "Toz fırtınası"),
            };
            var effects = new List<GameObject>();
            foreach (var item in weather)
            {
                var asset = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Particles/Weather/Prefabs/{item.prefab}.prefab");
                if (!asset) { Debug.LogWarning($"[ExampleSceneBuilder] Bulunamadı: {item.prefab}"); continue; }
                var effect = (GameObject)PrefabUtility.InstantiatePrefab(asset, weatherRoot.transform);
                effect.name = item.label;
                effect.SetActive(false);
                effects.Add(effect);
            }
            AddNote(weatherRoot, "Hava efektleri (Particle System)",
                "Her efekt hazır bir prefab: içinde bir ya da birkaç Particle System var.\n" +
                "Kameranın çocuğu oldukları için kamerayla birlikte gelirler. Simulation Space = World olduğundan düşen tanecikler kamerayla kaymaz.", false);

            var explosionPoint = new GameObject("PatlamaNoktasi");
            explosionPoint.transform.position = new Vector3(3, 0, 3);
            var switcher = new GameObject("HavaKontrol").AddComponent<WeatherSwitcher>();
            switcher.effects = effects.ToArray();
            switcher.effectNames = weather.Select(w => w.label).ToArray();
            switcher.explosionPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Particles/Explosion/Prefabs/Explosion.prefab");
            switcher.explosionPoint = explosionPoint.transform;
            switcher.sceneInfo = info;
            AddNote(explosionPoint, "Patlama",
                "Space: WeatherSwitcher patlama prefab'ını Instantiate eder, birkaç saniye sonra Destroy eder.\n" +
                "Patlama sprite sheet (Texture Sheet Animation) kullanan birkaç Particle System'den oluşur.", true, new Vector3(0, 2.5f, 0));

            // Elle kurulan ateş: üç Particle System (alev, duman, kıvılcım) + ışık. Prefab olarak kaydedilir, iki kopya konur.
            var firePrefab = CreateFirePrefab();
            foreach (var position in new[] { new Vector3(1.8f, 0, -1.5f), new Vector3(-4.5f, 0, 4.5f) })
            {
                var fire = (GameObject)PrefabUtility.InstantiatePrefab(firePrefab);
                fire.transform.position = position;
            }

            // Unity'nin Particle Pack'inden kan ve su damlası (döngülü), jel (tek seferlik, J ile tekrar).
            var blood = PlacePrefab("Assets/Particles/Water/Prefabs/BloodParticle.prefab", "Kan Damlasi", new Vector3(-3.4f, 2.2f, -2.2f));
            blood.transform.rotation = Quaternion.Euler(90, 0, 0); // yayıcı aşağı baksın, damlalar yere düşsün
            var bloodEmission = blood.GetComponent<ParticleSystem>().emission;
            bloodEmission.rateOverTime = 1; // pakette 5 saniyede bir damla; örnekte daha sık görünsün
            var bloodCollision = blood.GetComponent<ParticleSystem>().collision;
            bloodCollision.enabled = true;
            bloodCollision.type = ParticleSystemCollisionType.World; // damla zemine çarpınca sıçrama (Sub Emitter) çıkar
            AddNote(blood, "Kan damlası (Unity Particle Pack)",
                "Damla yukarıdan düşer; yere değdiği yerde küçük sıçrama (SmallSplash) ve halka (Ripple) çıkar.\n" +
                "Sıçrama ve halka ayrı Particle System'ler; Sub Emitter ile damla ölünce doğarlar.", false);
            var water = PlacePrefab("Assets/Particles/Water/Prefabs/WaterLeak.prefab", "Su Damlasi", new Vector3(-1.6f, 2.2f, -3.4f));
            AddNote(water, "Su damlası (Unity Particle Pack)",
                "Kanla aynı yapı, farklı materyal ve renk. Aynı efekt materyali değiştirilerek başka bir sıvıya dönüşür.", false);
            var gel = PlacePrefab("Assets/Particles/Jel/JelParticle.prefab", "Jel", new Vector3(4.2f, 1.6f, -2.2f), keepRotation: true);
            switcher.gelEffect = gel.GetComponent<ParticleSystem>();
            AddNote(gel, "Jel (tek seferlik efekt)",
                "Looping kapalı: bir kez oynar ve durur. J tuşu Play() ile baştan oynatır.\n" +
                "Yere değen damlalar JelSplash efektini (Sub Emitter) doğurur.", true, new Vector3(0, 0.8f, 0), 0.6f);

            // Decal: kan damlasının altına kan lekesi. URP Decal Projector, Renderer'daki Decal feature'ı ile çizilir.
            var decalMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Particles/Decal/Decal_KanLekesi.mat");
            if (!decalMaterial)
            {
                decalMaterial = new Material(AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/Decal_BoyaLekesi.mat"));
                AssetDatabase.CreateAsset(decalMaterial, "Assets/Particles/Decal/Decal_KanLekesi.mat");
            }
            decalMaterial.SetTexture("Base_Map", AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Particles/Decal/KanLekesi.png"));
            EditorUtility.SetDirty(decalMaterial);
            var decalObject = new GameObject("Kan Lekesi (Decal)");
            decalObject.transform.position = new Vector3(-3.4f, 0.1f, -2.2f);
            decalObject.transform.rotation = Quaternion.Euler(90, 0, 0); // projektör aşağı, zemine baksın
            var decal = decalObject.AddComponent<DecalProjector>();
            decal.material = decalMaterial;
            decal.size = new Vector3(1.6f, 1.6f, 0.5f);
            decal.pivot = Vector3.zero;
            AddNote(decalObject, "Decal Projector",
                "Bir dokuyu kutunun içindeki yüzeylere yapıştırır: zemine kan lekesi, duvara kurşun deliği, boya izi.\n" +
                "Yeni mesh ya da UV gerekmez. Çalışması için URP Renderer'da Decal feature'ı olmalı.\n" +
                "Size: lekenin genişliği ve projeksiyon derinliği. Kutuyu döndürerek lekeyi çevirebilirsin.", true, new Vector3(0, 0.5f, 0), 0.45f);
            SaveScene("08_Particles");
        }

        /// <summary>Prefab'ı sahneye koyar; keepRotation açıksa prefab'ın kendi dönüşü korunur (efektin yönü bozulmasın).</summary>
        static GameObject PlacePrefab(string path, string name, Vector3 position, bool keepRotation = false)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (!asset) { Debug.LogWarning($"[ExampleSceneBuilder] Bulunamadı: {path}"); return new GameObject(name); }
            var instance = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            instance.name = name;
            instance.transform.position = position;
            if (!keepRotation) instance.transform.rotation = Quaternion.identity;
            return instance;
        }

        /// <summary>Ateş prefab'ının yolu.</summary>
        const string FirePrefabPath = "Assets/Particles/Fire/Ates.prefab";

        /// <summary>
        /// Patlama paketindeki dokularla elle bir ateş kurar ve prefab yapar. Hazır prefab değil; her modül koddan ayarlanır,
        /// böylece öğrenciler Inspector'da hangi ayarın ne yaptığını tek tek görebilir.
        /// </summary>
        static GameObject CreateFirePrefab()
        {
            EnsureFolder("Assets/Particles/Fire");
            const string texturePath = "Assets/Particles/Explosion/Textures/";
            var baseMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Particles/Explosion/Materials/sprite_realExplosion_a.mat");
            var flameMaterial = AdditiveParticleMaterial("Assets/Particles/Fire/Ates_Alev.mat", baseMaterial, texturePath + "sprite_realFire_a.png");
            var sparkMaterial = AdditiveParticleMaterial("Assets/Particles/Fire/Ates_Kivilcim.mat", baseMaterial, texturePath + "sprite_realGlow_a.png");
            var smokeMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Particles/Explosion/Materials/sprite_realSmoke_a.mat");

            var root = new GameObject("Ates");

            // Alev: 4x4 kareli dokuyu ömrü boyunca oynatır, yukarı çıkarken küçülür ve söner.
            var flame = NewParticleSystem("Alev", root.transform, flameMaterial);
            flame.transform.localPosition = new Vector3(0, 0.25f, 0); // zeminin içine girip düz kesilmesin
            var main = flame.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.5f, 0.8f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1f, 1.6f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.35f, 0.6f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0, Mathf.PI * 2);
            main.maxParticles = 60;
            var emission = flame.emission;
            emission.rateOverTime = 35;
            var shape = flame.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 10;
            shape.radius = 0.25f;
            SetSizeOverLifetime(flame, 1f, 0.2f);
            SetColorOverLifetime(flame, new Color(1f, 0.9f, 0.6f), new Color(1f, 0.35f, 0.1f), 1f);
            SetSheet(flame, 4, 4);
            AddNote(flame.gameObject, "Alev (Particle System)",
                "Emission: saniyede 35 parça. Shape: dar koni, yukarı bakar.\n" +
                "Texture Sheet Animation: 4x4 kareli doku parçanın ömrü boyunca oynar.\n" +
                "Size over Lifetime: yukarı çıktıkça küçülür. Color over Lifetime: sarıdan kırmızıya döner, sonunda saydamlaşır.\n" +
                "Materyal Additive: renkler üst üste toplanır, alev parlak görünür.", false);

            // Duman: alevin üstünden yavaşça çıkar, büyür ve kaybolur.
            var smoke = NewParticleSystem("Duman", root.transform, smokeMaterial);
            main = smoke.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(2.5f, 3.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.5f, 0.8f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.6f, 1f);
            main.startRotation = new ParticleSystem.MinMaxCurve(0, Mathf.PI * 2);
            main.maxParticles = 40;
            emission = smoke.emission;
            emission.rateOverTime = 6;
            shape = smoke.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 8;
            shape.radius = 0.2f;
            shape.position = new Vector3(0, 0, 0.7f); // koninin ekseni yukarı döndürüldüğü için z = yukarı
            SetSizeOverLifetime(smoke, 0.6f, 2f);
            SetColorOverLifetime(smoke, new Color(0.35f, 0.35f, 0.35f), new Color(0.2f, 0.2f, 0.2f), 0.5f);
            SetSheet(smoke, 5, 5);
            AddNote(smoke.gameObject, "Duman (Particle System)",
                "Alevden uzun yaşar (2.5–3.5 sn), yavaş yükselir.\n" +
                "Shape'in konumu yukarı kaydırıldı: duman alevin üstünden başlar.\n" +
                "Size over Lifetime: yükseldikçe büyür. Materyal saydam (Alpha), toplanmaz.", false);

            // Kıvılcım: küçük parlak noktalar, Noise ile titreyerek yükselir.
            var sparks = NewParticleSystem("Kivilcim", root.transform, sparkMaterial);
            main = sparks.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(1f, 2f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1f, 2.5f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.07f, 0.13f);
            main.startColor = new Color(1f, 0.6f, 0.2f);
            main.maxParticles = 50;
            emission = sparks.emission;
            emission.rateOverTime = 20;
            shape = sparks.shape;
            shape.shapeType = ParticleSystemShapeType.Cone;
            shape.angle = 20;
            shape.radius = 0.2f;
            var noise = sparks.noise;
            noise.enabled = true;
            noise.strength = 0.6f;
            noise.frequency = 1.5f;
            SetColorOverLifetime(sparks, Color.white, Color.white, 1f);
            AddNote(sparks.gameObject, "Kıvılcım (Particle System)",
                "Çok küçük (Start Size 0.07–0.13) ve hızlı parçalar.\n" +
                "Noise modülü yolunu rastgele büker: kıvılcımlar titreyerek yükselir.", false);

            var lightObject = new GameObject("Isik");
            lightObject.transform.SetParent(root.transform, false);
            lightObject.transform.localPosition = new Vector3(0, 0.6f, 0);
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.55f, 0.2f);
            light.range = 6;
            light.intensity = 2;

            AddNote(root, "Ateş: üç Particle System",
                "Alev + Duman + Kıvılcım + turuncu Point Light.\nHer biri ayrı bir Particle System; birlikte tek efekt gibi görünür.\nPrefab: Assets/Particles/Fire/Ates.prefab", true, new Vector3(0, 2.6f, 0));

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, FirePrefabPath);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        /// <summary>Yukarı bakan, verilen materyalle çizilen boş bir Particle System oluşturur.</summary>
        static ParticleSystem NewParticleSystem(string name, Transform parent, Material material)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var system = go.AddComponent<ParticleSystem>();
            var main = system.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            var shape = system.shape;
            shape.rotation = new Vector3(-90, 0, 0); // koni varsayılan olarak +Z'ye bakar, yukarı çevrilir
            var renderer = go.GetComponent<ParticleSystemRenderer>();
            renderer.sharedMaterial = material;
            return system;
        }

        /// <summary>Boyutu ömrü boyunca start'tan end'e götürür.</summary>
        static void SetSizeOverLifetime(ParticleSystem system, float start, float end)
        {
            var size = system.sizeOverLifetime;
            size.enabled = true;
            size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, start, 1, end));
        }

        /// <summary>Rengi ömrü boyunca değiştirir; başta ve sonda saydam, ortada maxAlpha.</summary>
        static void SetColorOverLifetime(ParticleSystem system, Color from, Color to, float maxAlpha)
        {
            var colorModule = system.colorOverLifetime;
            colorModule.enabled = true;
            var gradient = new Gradient();
            gradient.SetKeys(
                new[] { new GradientColorKey(from, 0), new GradientColorKey(to, 1) },
                new[] { new GradientAlphaKey(0, 0), new GradientAlphaKey(maxAlpha, 0.15f), new GradientAlphaKey(maxAlpha * 0.6f, 0.6f), new GradientAlphaKey(0, 1) });
            colorModule.color = gradient;
        }

        /// <summary>Kareli dokuyu parçanın ömrü boyunca oynatır.</summary>
        static void SetSheet(ParticleSystem system, int tilesX, int tilesY)
        {
            var sheet = system.textureSheetAnimation;
            sheet.enabled = true;
            sheet.numTilesX = tilesX;
            sheet.numTilesY = tilesY;
        }

        /// <summary>URP Particles/Unlit materyalini kopyalayıp toplamalı (Additive) yapar ve dokusunu değiştirir.</summary>
        static Material AdditiveParticleMaterial(string path, Material source, string texture)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!material)
            {
                material = new Material(source);
                AssetDatabase.CreateAsset(material, path);
            }
            material.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(texture));
            material.SetFloat("_Blend", 2); // URP: 0 Alpha, 1 Premultiply, 2 Additive, 3 Multiply
            material.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.One);
            material.SetFloat("_ZWrite", 0);
            EditorUtility.SetDirty(material);
            return material;
        }

        // ------------------------------------------------------------------ Yardımcılar

        /// <summary>Boş yeni sahne açar.</summary>
        static void NewScene() => EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        /// <summary>Sahneyi örnek klasörüne kaydeder.</summary>
        static void SaveScene(string name)
        {
            VisualSetup.ApplyToOpenScene(name != "00_OrnekMenu"); // PSX gökyüzü + retro post process
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), $"{SceneFolder}/{name}.unity");
        }

        /// <summary>Klasör yoksa oluşturur.</summary>
        static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            int slash = path.LastIndexOf('/');
            EnsureFolder(path.Substring(0, slash));
            AssetDatabase.CreateFolder(path.Substring(0, slash), path.Substring(slash + 1));
        }

        /// <summary>Yönlü ışık ve biraz ortam ışığı ekler.</summary>
        static void AddLight()
        {
            var light = new GameObject("Directional Light").AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.6f;
            light.shadows = LightShadows.Soft;
            light.transform.rotation = Quaternion.Euler(50, -30, 0);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.45f, 0.47f, 0.52f);
        }

        /// <summary>Ana kamerayı ekler; istenirse Cinemachine Brain da ekler.</summary>
        static Camera AddCamera(Vector3 position, Vector3 lookAt, bool cinemachineBrain)
        {
            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            var camera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
            cameraObject.AddComponent<UniversalAdditionalCameraData>();
            camera.transform.position = position;
            if (lookAt != position) camera.transform.LookAt(lookAt);
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.55f, 0.65f, 0.78f);
            if (cinemachineBrain) cameraObject.AddComponent<CinemachineBrain>();
            return camera;
        }

        /// <summary>Plane zemin ekler.</summary>
        static GameObject AddFloor(float size, Material material)
            => Primitive(PrimitiveType.Plane, "Zemin", Vector3.zero, new Vector3(size / 10f, 1, size / 10f), material);

        /// <summary>Hareketin ve kameranın fark edilmesi için zemine birkaç küçük işaret koyar.</summary>
        static void AddGridMarkers()
        {
            var root = new GameObject("ZeminIsaretleri");
            var material = Mat("Ornek_Koyu", new Color(0.08f, 0.1f, 0.12f));
            for (int x = -12; x <= 12; x += 4)
            for (int z = -8; z <= 12; z += 4)
            {
                var marker = Primitive(PrimitiveType.Cube, "Isaret", new Vector3(x, 0.01f, z), new Vector3(0.3f, 0.02f, 0.3f), material, root.transform);
                UnityEngine.Object.DestroyImmediate(marker.GetComponent<Collider>());
            }
        }

        /// <summary>Basit şekil oluşturur.</summary>
        static GameObject Primitive(PrimitiveType type, string name, Vector3 position, Vector3 scale, Material material, Transform parent = null)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            if (parent) go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = material;
            return go;
        }

        /// <summary>Düz renkli URP Lit materyalini bulur ya da oluşturur.</summary>
        static Material Mat(string name, Color color)
        {
            string path = $"{MaterialFolder}/{name}.mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!material)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                AssetDatabase.CreateAsset(material, path);
            }
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Smoothness", 0.2f);
            EditorUtility.SetDirty(material);
            return material;
        }

        /// <summary>PSX karakter modelini sahneye koyar ve Animator Controller'ını atar.</summary>
        static GameObject Character(string model, string name, Vector3 position, float yaw, RuntimeAnimatorController controller, Transform parent = null)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CharacterFolder + model + ".fbx");
            var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            go.name = name;
            if (parent) go.transform.SetParent(parent, false);
            go.transform.localPosition = position;
            go.transform.localRotation = Quaternion.Euler(0, yaw, 0);
            var animator = go.GetComponent<Animator>() ?? go.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            animator.applyRootMotion = false;
            return go;
        }

        /// <summary>Animasyon dosyasındaki asıl klibi bulur.</summary>
        static AnimationClip Clip(string path)
            => AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().First(c => !c.name.StartsWith("__preview"));

        /// <summary>Sadece yürüme döngüsü oynatan controller (Rig_Yurume).</summary>
        static RuntimeAnimatorController WalkController() => AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animator/Rig_Yurume.controller");

        /// <summary>Sadece bekleme animasyonu oynatan controller (Rig_Bekleme).</summary>
        static RuntimeAnimatorController IdleController() => AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animator/Rig_Bekleme.controller");

        /// <summary>Speed parametresiyle Idle / Walk arasında geçen controller'ı bulur ya da oluşturur.</summary>
        static RuntimeAnimatorController LocomotionController()
        {
            const string path = "Assets/Animator/Ornek_Yuruyus.controller";
            var existing = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
            if (existing) return existing;
            var controller = AnimatorController.CreateAnimatorControllerAtPath(path);
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            var machine = controller.layers[0].stateMachine;
            var idle = machine.AddState("Idle");
            idle.motion = Clip(IdleClipPath);
            var walk = machine.AddState("Walk");
            walk.motion = Clip(WalkClipPath);
            machine.defaultState = idle;
            var toWalk = idle.AddTransition(walk);
            toWalk.hasExitTime = false; toWalk.duration = 0.15f;
            toWalk.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
            var toIdle = walk.AddTransition(idle);
            toIdle.hasExitTime = false; toIdle.duration = 0.15f;
            toIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
            return controller;
        }

        /// <summary>Hedefi izleyen bir Cinemachine kamerası ekler.</summary>
        static CinemachineCamera VirtualCamera(string name, Vector3 position, Transform parent, Transform target)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            if (target) go.transform.LookAt(target.position + Vector3.up);
            var cam = go.AddComponent<CinemachineCamera>();
            cam.Lens = LensSettings.Default;
            if (target) cam.Target.TrackingTarget = target;
            return cam;
        }

        /// <summary>Cinemachine track'ine kamera çekimi ekler.</summary>
        static void AddShot(CinemachineTrack track, PlayableDirector director, CinemachineCamera camera, double start, double duration, string label)
        {
            var clip = track.CreateDefaultClip();
            clip.start = start; clip.duration = duration; clip.displayName = label;
            var shot = (CinemachineShot)clip.asset;
            shot.VirtualCamera.exposedName = GUID.Generate().ToString();
            director.SetReferenceValue(shot.VirtualCamera.exposedName, camera);
        }

        /// <summary>Animasyon klibine Transform eğrisi yazar (doğrusal).</summary>
        static void SetCurve(AnimationClip clip, string property, params (float time, float value)[] keys)
        {
            var curve = new AnimationCurve(keys.Select(k => new Keyframe(k.time, k.value)).ToArray());
            for (int i = 0; i < curve.length; i++)
            {
                AnimationUtility.SetKeyLeftTangentMode(curve, i, AnimationUtility.TangentMode.Linear);
                AnimationUtility.SetKeyRightTangentMode(curve, i, AnimationUtility.TangentMode.Linear);
            }
            AnimationUtility.SetEditorCurve(clip, EditorCurveBinding.FloatCurve("", typeof(Transform), property), curve);
        }

        /// <summary>Input System ile çalışan EventSystem ekler.</summary>
        static void AddEventSystem()
        {
            var go = new GameObject("EventSystem");
            go.AddComponent<EventSystem>();
            go.AddComponent<InputSystemUIInputModule>();
        }

        /// <summary>Ekran (ya da dünya) uzayında Canvas ekler.</summary>
        static Canvas AddCanvas(string name, RenderMode mode = RenderMode.ScreenSpaceOverlay)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = mode;
            if (mode == RenderMode.WorldSpace) canvas.worldCamera = Camera.main;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;
            return canvas;
        }

        /// <summary>UI yazısı ekler.</summary>
        static TextMeshProUGUI AddText(Transform parent, string name, string text, float size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var label = go.AddComponent<TextMeshProUGUI>();
            label.text = text;
            label.fontSize = size;
            label.color = Color.white;
            label.raycastTarget = false;
            return label;
        }

        /// <summary>Düz renkli uGUI butonu ekler.</summary>
        static Button AddButton(Transform parent, string name, string text, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = color;
            var label = AddText(go.transform, "Yazi", text, 30);
            label.alignment = TextAlignmentOptions.Center;
            Stretch(label.rectTransform);
            return go.GetComponent<Button>();
        }

        /// <summary>RectTransform'u üst objeyi kaplayacak şekilde ayarlar.</summary>
        static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero; rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero; rect.offsetMax = Vector2.zero;
        }

        /// <summary>Sol üst bilgi kutusunu (SceneInfo) ekler.</summary>
        static SceneInfo AddSceneInfo(string title, string hints)
        {
            var canvas = AddCanvas("BilgiCanvas");
            var panel = new GameObject("BilgiKutusu", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(canvas.transform, false);
            panel.GetComponent<Image>().color = new Color(0.04f, 0.07f, 0.18f, 0.8f);
            panel.GetComponent<Image>().raycastTarget = false;
            var rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
            rect.anchoredPosition = new Vector2(20, -20);
            var fitter = panel.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var padding = panel.AddComponent<VerticalLayoutGroup>();
            padding.padding = new RectOffset(18, 18, 12, 12);
            padding.childControlHeight = true; padding.childControlWidth = true;
            rect.sizeDelta = new Vector2(1000, 0);

            var label = AddText(panel.transform, "Yazi", title, 26);
            label.textWrappingMode = TextWrappingModes.Normal;
            var info = canvas.gameObject.AddComponent<SceneInfo>();
            info.title = title; info.hints = hints; info.infoLabel = label;
            AddNote(canvas.gameObject, "Sahne bilgisi",
                "SceneInfo: sol üstte başlığı, tuşları ve durum satırını yazar. ESC ile 00_OrnekMenu sahnesine dönmeyi EscapeToExamples yapar (her sahnede kendiliğinden çalışır).\nSetStatus(string) metodu UnityEvent'lerden çağrılabilir.", false);
            return info;
        }

        /// <summary>Dünyada duran 3D yazı (TextMeshPro) ekler.</summary>
        static TextMeshPro WorldText(string name, Vector3 position, string text, float size)
        {
            var go = new GameObject(name);
            go.transform.position = position;
            var label = go.AddComponent<TextMeshPro>();
            label.text = text;
            label.fontSize = size;
            label.alignment = TextAlignmentOptions.Center;
            label.rectTransform.sizeDelta = new Vector2(4, 1.5f);
            label.textWrappingMode = TextWrappingModes.Normal;
            return label;
        }

        /// <summary>Objeye açıklama notu ekler.</summary>
        static Note AddNote(GameObject target, string title, string text, bool showInGame, Vector3? offset = null, float size = 0.8f)
        {
            var note = target.AddComponent<Note>();
            note.title = title;
            note.text = text;
            note.labelOffset = offset ?? new Vector3(0, 1.3f, 0);
            note.showInGame = showInGame;
            note.labelSize = size;
            return note;
        }

        /// <summary>Objeyi ve bütün çocuklarını bir layer'a alır.</summary>
        static void SetLayerRecursive(GameObject go, int layer)
        {
            foreach (var child in go.GetComponentsInChildren<Transform>(true)) child.gameObject.layer = layer;
        }

        /// <summary>Örnekler için String Table'ı (tr / en) bulur ya da oluşturur ve yazıları doldurur.</summary>
        static StringTableCollection EnsureExampleStringTable()
        {
            var collection = LocalizationEditorSettings.GetStringTableCollection("Ornekler")
                             ?? LocalizationEditorSettings.CreateStringTableCollection("Ornekler", "Assets/Localization");
            var entries = new Dictionary<string, (string tr, string en)>
            {
                ["baslik"] = ("Dil Örneği", "Language Example"),
                ["aciklama"] = ("Bu yazılar kodda değil, 'Ornekler' tablosunda duruyor. Dil değişince Unity doğru satırı getirir.",
                    "These texts are not in code, they live in the 'Ornekler' table. When the language changes Unity loads the right row."),
                ["konusma"] = ("Merhaba! Dil değişince ben de değişirim.", "Hello! When the language changes, so do I."),
                ["cikis"] = ("ÇIKIŞ", "EXIT"),
            };
            foreach (var pair in entries)
            {
                if (collection.SharedData.GetEntry(pair.Key) == null) collection.SharedData.AddKey(pair.Key);
                foreach (var code in new[] { "tr", "en" })
                {
                    var table = collection.GetTable(code) as StringTable;
                    if (!table) continue;
                    table.AddEntry(pair.Key, code == "tr" ? pair.Value.tr : pair.Value.en);
                    EditorUtility.SetDirty(table);
                }
            }
            EditorUtility.SetDirty(collection.SharedData);
            EditorUtility.SetDirty(collection);
            AssetDatabase.SaveAssets();
            return collection;
        }

        /// <summary>Yazıya Localize String Event ekler ve tablodaki anahtara bağlar.</summary>
        static void Localize(TMP_Text text, StringTableCollection table, string key)
        {
            var localize = text.gameObject.AddComponent<LocalizeStringEvent>();
            localize.StringReference.SetReference(table.TableCollectionNameReference, key);
            var setter = (UnityAction<string>)Delegate.CreateDelegate(typeof(UnityAction<string>), text, "set_text");
            UnityEventTools.AddPersistentListener(localize.OnUpdateString, setter);
            var tr = table.GetTable("tr") as StringTable;
            text.text = tr ? tr.GetEntry(key)?.Value : key;
        }

        /// <summary>Örnek sahneleri Build Settings'e ekler (var olanlara dokunmadan).</summary>
        static void AddScenesToBuildSettings()
        {
            var list = EditorBuildSettings.scenes.ToList();
            foreach (var name in new[] { "00_OrnekMenu" }.Concat(Scenes.Select(s => s.scene)))
            {
                string path = $"{SceneFolder}/{name}.unity";
                if (list.All(s => s.path != path)) list.Add(new EditorBuildSettingsScene(path, true));
            }
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
