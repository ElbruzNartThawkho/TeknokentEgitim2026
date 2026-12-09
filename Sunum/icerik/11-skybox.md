# BÖLÜM: Skybox ve post process

---
## Gökyüzü sahnenin yarısıdır
tür: bölüm
süre: 2

- **Skybox**, kameranın arkasında hiçbir şey olmayan yerleri dolduran gökyüzü materyalidir.
- Lighting > Environment > **Skybox Material** alanına atanır; kamera Background Type: Skybox olmalı.
- Ortam ışığı (Environment Lighting) da gökyüzünden alınabilir: sahnenin rengi gökyüzüne uyar.
- Projede 5 PSX gökyüzü var: Summer_Cumulus, Sunset_Orange, Silent_Fog, Full_Moon_Night, Blood_Moon.

**Demo:** Oyun ya da Terrain sahnesinde Lighting penceresini aç; Skybox Material'i Sunset_Orange ile değiştir, ışığın ve havanın nasıl değiştiğini göster.

**Konuşmacı notu:**
Gökyüzü değiştirmek, bir sahnenin saatini ve duygusunu en ucuz yoldan değiştirmenin yolu. Aynı Terrain'i gündüz, gün batımı ve sis ile göster.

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
## Retro görünüm: post process
tür: anlatım
süre: 3

- Post process, kamera görüntüsünü ekrana gitmeden önce bir kez daha işler.
- Sahneye **Global Volume** eklenir, ona bir **Volume Profile** bağlanır; kamerada **Post Processing** açık olmalı.
- Retro_PostProcess profili: Neutral tonemapping, biraz kontrast ve düşük doygunluk, hafif sıcak renk filtresi.
- Üstüne: az bloom, vinyet, film grain ve hafif kromatik sapma; kamerada **Dithering** açık.
- Volume önceliği -1: sahnenin kendi Volume'u varsa onun ayarları öne geçer.

**Terimler**
- **Volume** — post process ayarlarını sahneye uygulayan bileşen; Global ya da alana bağlı olur.
- **Volume Profile** — efektlerin (override) listesi.
- **Film Grain** — görüntüye film greni ekleyen efekt.
- **Vignette** — ekranın kenarlarını karartan efekt.

**Konuşmacı notu:**
Hepsi URP'nin hazır efektleri; shader yazılmadı. Volume'u kapatıp açarak farkı göster. Fazlası göz yorar; grain ve aberration'ı düşük tut.
