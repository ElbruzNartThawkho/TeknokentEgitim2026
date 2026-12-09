# BÖLÜM: URP çizim sırası

---
## Shader yazmadan çizim sırasını değiştir
tür: bölüm
süre: 2

- URP Renderer'a eklenen **Render Objects** feature'ları belirli layer'ları farklı kurallarla çizer.
- FPS silahı duvara girmez, düşman duvar arkasından düz renkli siluet olarak görünür.
- Hepsi Renderer asset'inde ayar; tek satır shader yazılmadı.

**Demo:** 05_RenderSirasi: W ile duvara yaklaş, F ile silah kuralını, G ile X-Ray'i aç/kapat.

**Video:** Silahın duvarın içine girmesini önlemek: https://www.youtube.com/shorts/p7_G8vGmhqI

**Konuşmacı notu:**
Ayarlar Assets/Settings/PC_Renderer > Renderer Features altında. Oyun sahnesi de aynı feature'ları kullanıyor.

---
## Dört feature, iki iş
tür: karşılaştırma
süre: 4

| Feature | Layer | Kural | Sonuç |
|---|---|---|---|
| Silah_OndeCiz | Weapon | Depth Test: Always, derinlik yaz | Silah duvarın önüne geçer |
| Silah_Duzelt | Weapon | Depth Test: Less Equal, derinlik yaz | Silahın kendi parçaları doğru sıralanır |
| Dusman_1_Isaretle | Enemy | Depth Test: Equal, Stencil'e 1 yaz | Görünen kısım işaretlenir |
| Dusman_2_XRay | Enemy | Depth Test: Greater, Stencil ≠ 1 | Duvarın arkası düz renkle çizilir |

- Weapon layer'ı Opaque Layer Mask'tan çıkarıldı; silahı sadece bu iki feature çizer.
- Sadece Always kullanılırsa silahın arka parçaları öne taşar (namlu, kundak üst üste biner); ikinci geçiş bunu düzeltir.

**Terimler**
- **Render Objects** — seçilen layer'ı istenen sırada ve derinlik kuralıyla çizen URP feature'ı.
- **Depth Test** — pikselin önündeki bir şeyin arkasında kalıp kalmadığı kontrolü.
- **Stencil** — piksellere işaret koyup sonraki çizimlerde o işarete bakma tamponu.
- **Layer** — objeleri gruplayıp kameraya ve fiziğe ayrı ayrı tanıtan etiket.

**Konuşmacı notu:**
Stencil adımı olmasa karakterin kendi kolu gövdesinin önündeyken de siluet çiziliyordu. Bu vakayı anlatarak neden iki adım olduğunu göster.
