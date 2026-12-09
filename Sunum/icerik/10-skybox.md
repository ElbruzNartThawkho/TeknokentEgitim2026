# BÖLÜM: Skybox

---
## Skybox
tür: bölüm
süre: 2

- **Skybox**, sahnede kameranın arkasında obje olmayan her yeri dolduran gökyüzü materyalidir.
- Ortam ışığı da gökyüzünden alınabilir; sahnenin rengi gökyüzüne uyar.
- **Kullanım alanları:** gündüz, gün batımı, gece, sisli hava gibi atmosferler; aynı sahneyi farklı saatlerde göstermek.

**Konuşmacı notu:**
Asset Store'daki gökyüzlerinin çoğu gerçekçi; PSX görünümlü modellerin yanında uyumsuz duruyor. Bu yüzden düşük çözünürlüklü, piksel piksel görünen bir paket seçtik.

---
## Skybox çeşitleri
tür: karşılaştırma
süre: 3

| Tür | Dosya | Unity'de |
|---|---|---|
| 6 Sided | 6 ayrı görsel: front, back, left, right, up, down | Skybox/6 Sided shader'ı, her yüze bir doku |
| Cubemap | Tek dosyada 6 yüz (şerit ya da artı şekli) | Doku tipi Cube, Skybox/Cubemap shader'ı |
| Panoramic | 2:1 tek görsel (equirectangular) | Skybox/Panoramic shader'ı |
| Procedural | Görsel yok, güneş ve renkler ayarla | Skybox/Procedural shader'ı |

- PSX gökyüzlerimiz 6 Sided: yüz başına 256×256, **Filter Mode: Point**, **Wrap: Clamp**, mipmap kapalı.
- Clamp olmazsa yüzlerin birleştiği yerde ince çizgi (dikiş) görünür.

**Terimler**
- **Skybox** — sahnenin arkasını kaplayan gökyüzü materyali.
- **Equirectangular** — küreyi 2:1 dikdörtgene açan görüntü biçimi.
- **Point filter** — pikselleri yumuşatmadan, keskin gösteren doku süzgeci.

**Konuşmacı notu:**
Paket 6 yüz, şerit ve panoramik sürümlerle geldi; Unity'ye en sorunsuz oturan 6 ayrı yüz olduğu için onu aldık.

---
## Uygulama: gökyüzünü değiştir
tür: anlatım
süre: 2

- Window > Rendering > Lighting > Environment > **Skybox Material** alanına materyali sürükle.
- Kamerada **Background Type: Skybox** olmalı; Solid Color ise gökyüzü görünmez.
- Environment Lighting kaynağı Skybox ise ortam ışığı da gökyüzünün rengini alır.
- Projede 5 PSX gökyüzü var: `Assets/Skybox/PSX Skybox/Materials` (Summer_Cumulus, Sunset_Orange, Silent_Fog, Full_Moon_Night, Blood_Moon).

**Konuşmacı notu:**
Terrain sahnesini aç, Skybox Material'i Sunset_Orange ve Blood_Moon ile değiştir. Aynı ada üç farklı oyun gibi görünür.
