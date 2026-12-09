# BÖLÜM: URP Render Feature

---
## URP Render Feature
tür: bölüm
süre: 2

- **Renderer Feature**, URP'nin çizim akışına araya giren ek bir adımdır; Renderer asset'ine eklenir.
- Shader yazmadan bazı objelerin ne zaman ve hangi kuralla çizileceği değiştirilebilir.
- **Kullanım alanları:** FPS silahının duvara girmemesi, duvar arkasındaki düşmanı siluet olarak göstermek, yüzeylere iz (decal) yapıştırmak, ekran efektleri.

**Konuşmacı notu:**
Ayarlar Assets/Settings/PC_Renderer > Renderer Features altında. Oyun sahnesi de aynı feature'ları kullanıyor.

---
## URP'nin hazır feature'ları
tür: karşılaştırma
süre: 3

| Feature | Ne yapar |
|---|---|
| Render Objects | Seçilen layer'ı istenen anda, istenen derinlik ve stencil kuralıyla çizer |
| Decal | Yüzeylere yapıştırılan iz, kan, kurşun deliği |
| Screen Space Ambient Occlusion | Köşelere ve temas noktalarına yumuşak gölge |
| Full Screen Pass | Bütün ekrana bir materyal uygular (ekran efekti) |

- Bugünkü örneğimiz **Render Objects**: çizim sırasını ve derinlik kuralını değiştirmek.

**Terimler**
- **Renderer Feature** — URP'nin çizim akışına eklenen ek adım.
- **Depth Test** — pikselin önündeki bir şeyin arkasında kalıp kalmadığı kontrolü.
- **Stencil** — piksellere işaret koyup sonraki çizimlerde o işarete bakma tamponu.
- **Layer** — objeleri gruplayıp kameraya ve fiziğe ayrı ayrı tanıtan etiket.

**Video:** Silahın duvarın içine girmesini önlemek: https://www.youtube.com/shorts/p7_G8vGmhqI

**Konuşmacı notu:**
Oyun sahnesindeki kurşun izleri Decal. Bugün sadece Render Objects'in ayrıntısına giriyoruz.

---
## Render Objects ile çizim sırası
tür: karşılaştırma
süre: 4

| Feature | Layer | Kural | Sonuç |
|---|---|---|---|
| Silah_OndeCiz | Weapon | Depth Test: Always, derinlik yaz | Silah duvarın önüne geçer |
| Silah_Duzelt | Weapon | Depth Test: Less Equal, derinlik yaz | Silahın kendi parçaları doğru sıralanır |
| Dusman_1_Isaretle | Enemy | Depth Test: Equal, Stencil'e 1 yaz | Görünen kısım işaretlenir |
| Dusman_2_XRay | Enemy | Depth Test: Greater, Stencil ≠ 1 | Duvarın arkası düz renkle çizilir |

- Weapon layer'ı Opaque Layer Mask'tan çıkarıldı; silahı sadece bu iki feature çizer.
- Sadece Always kullanılırsa silahın arka parçaları öne taşar; ikinci geçiş bunu düzeltir.

**Konuşmacı notu:**
Stencil adımı olmasa karakterin kendi kolu gövdesinin önündeyken de siluet çiziliyordu. Bu vakayı anlatarak neden iki adım olduğunu göster.

---
## Uygulama: 05_RenderSirasi
tür: anlatım
süre: 2

- W ile duvara yaklaş: silah duvarın içine girmez.
- F ile silah feature'larını kapat: silah duvara girer. Tekrar aç.
- G ile X-Ray'i aç/kapat: duvarın arkasındaki düşman düz renkli siluet olur.

**Konuşmacı notu:**
F'yi kapatıp açarak farkı göster; sonra Renderer asset'ini açıp feature'ların sırasını göster.
