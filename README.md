# Teknokent Eğitim 2026 · Gamejam için Unity Paketleri

İki günlük Unity eğitiminin sunumu ve örnek projesi. Eğitimin sonunda bir gamejam var; burada anlatılan her paket, jam'de sıfırdan yazması günler sürecek bir işi birkaç bileşenle çözmek için.

## Slaytlar

<a href="Sunum/slayt/02.md"><img src="Sunum/img/slaytlar/01.jpg" width="100%" alt="Sunumun ilk slaytı"></a>

**Slayta tıkla, sunum başlasın.** Sayfalarda sarı ok butonlarıyla ileri geri gidebilir ya da slayta tıklayıp sonrakine geçebilirsin.

Bölüme atla: [Giriş](Sunum/slayt/01.md) · [3D Raycaster, UnityEvent ve Input System](Sunum/slayt/04.md) · [DOTween](Sunum/slayt/12.md) · [Cinemachine & Timeline](Sunum/slayt/15.md) · [URP Render Feature](Sunum/slayt/22.md) · [ProBuilder](Sunum/slayt/26.md) · [NavMesh](Sunum/slayt/29.md) · [Splines](Sunum/slayt/32.md) · [Terrain](Sunum/slayt/35.md) · [Skybox](Sunum/slayt/38.md) · [Particle System ve Decal](Sunum/slayt/41.md) · [Rig: Humanoid, Generic, Mixamo](Sunum/slayt/46.md) · [Animation Rigging](Sunum/slayt/49.md) · [Localization](Sunum/slayt/52.md) · [Kapanış ve Sözlük](Sunum/slayt/55.md)

## Konular

| # | Paket | Ne işe yarar |
|---|---|---|
| 1 | 3D Raycaster, UnityEvent, Canvas UI | 3D objelere tıklamak, Inspector'dan olay bağlamak, menü ve butonlar |
| 2 | Input System | Klavye, gamepad, dokunmatik için tek eylem; tuş atamasını oyunda değiştirmek |
| 3 | DOTween | Kodla kısa animasyon: zıplayan buton, kayan panel, sallanan kamera |
| 4 | Cinemachine & Timeline | Takip eden, sarsılan kameralar; ara sahneler |
| 5 | URP Render Feature | Çizim sırası: silah duvarın içine girmesin, düşman duvarın arkasından görünsün |
| 6 | ProBuilder | Editörden çıkmadan oda, koridor, rampa kurmak |
| 7 | AI Navigation (NavMesh) | Karakterin engellerin etrafından yol bulması |
| 8 | Splines | Yol, ray, devriye rotası; bir çizgi boyunca obje dizmek |
| 9 | Terrain | Dağ, tepe, çimen ve ağaçlarla açık alan |
| 10 | Skybox | Gökyüzü ve ortam ışığı |
| 11 | Particle System, Decal | Yağmur, kar, ateş, patlama; zemine leke, duvara kurşun izi |
| 12 | Rig: Humanoid, Generic, Mixamo | Hazır animasyonları kendi karakterine takmak |
| 13 | Animation Rigging | Başın hedefe dönmesi, elin bir objeye uzanması |
| 14 | Localization | Oyunu birden fazla dile çevirmek |

## Örnek projeyi açmak

1. Projeyi Unity Hub'dan **Unity 6000.6.7f1** sürümüyle aç.
2. `Assets/Scenes/Ornekler/00_OrnekMenu` sahnesini açıp Play'e bas. Menüden istediğin örneğe gir.
3. Her sahnenin sol üstünde tuşlar yazar. `N` sahnedeki açıklama notlarını açar/kapatır, `ESC` menüye döner.

| Sahne | Ne gösterir |
|---|---|
| `01_Raycaster3D` | 3D objelere tıklayınca Inspector'dan bağlanan olaylar çalışır |
| `02_KameraEfektleri` | Takip, orbit, dolly zoom, dutch açı ve sarsıntı (Cinemachine) |
| `03_Timeline` | Animation, Activation, Cinemachine ve Signal track'leri |
| `04_Localization` | Butonla dil değişir, yazılar tablodan gelir |
| `05_RenderSirasi` | URP Render Objects ile çizim sırası |
| `06_NavMesh` | Zemine tıkla, karakter yolunu bulsun |
| `07_Splines` | Spline üzerinde yürüyen karakter, ray ve dizilen ağaçlar |
| `08_Particles` | Hava efektleri, ateş, patlama, kan ve su damlası, decal |
| `Terrain`, `AnimationRigging` | Arazi ve rigging örnekleri (`Assets/Scenes`) |

Sahnelerdeki her şeyin üstünde ne olduğunu anlatan bir not var. Hierarchy'den objeyi seçip Inspector'da bileşenlerine bakmak, bir değeri değiştirip Play'de sonucu görmek en hızlı öğrenme yolu.

## Jam için ipuçları

- Önce oynanabilir en küçük sürümü bitir, süslemeyi sona bırak.
- Paketler Package Manager'dan gelir (`Window → Package Manager → Unity Registry`). Bu projede hepsi kurulu; yeni projede aynı yerden eklenir.
- Takıldığında sahnedeki notlara ve sunumdaki **Referans** slaytlarına bak.

## Sunumu düzenlemek

Slayt metinleri `Sunum/icerik/*.md` dosyalarında. Ayrıntı: [`Sunum/README.md`](Sunum/README.md).
