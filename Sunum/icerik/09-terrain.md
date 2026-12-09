# BÖLÜM: Terrain

---
## Terrain
tür: bölüm
süre: 2

- Terrain, fırçayla ya da yükseklik haritasından (heightmap) şekillenen büyük bir arazidir.
- Katmanlar (Terrain Layer) yüksekliğe ve eğime göre boyanır: kum, çimen, kaya, kar.
- Ağaçlar ve çimenler Terrain'in kendi sistemleriyle çok sayıda ve az maliyetle çizilir.
- **Kullanım alanları:** açık dünya, dağ ve vadi, ada, gerçek bir bölgenin haritasını oyuna aktarmak.

**Konuşmacı notu:**
Gerçek bir haritadan alınan gri tonlu görüntü, gerçek dağları ve kıyıları verir.

---
## Terrain ile çalışırken
tür: kontrol-listesi
süre: 3

- Heightmap doku ayarı: Read/Write açık, sıkıştırma kapalı.
- **Terrain Height** dağların ölçeğini belirler; önce küçük tut.
- Boyama için Procedural Terrain Painter gibi araçlar kuralları (yükseklik, eğim) uygular.
- Ağaç prefablarında LOD ya da basit mesh, çimen için **Density** ayarı.
- Detay mesafesi ve ağaç mesafesi performansı en çok etkileyen iki ayar.

**Terimler**
- **Heightmap** — her pikselin parlaklığının yüksekliği gösterdiği gri tonlu görüntü.
- **Terrain Layer** — araziye boyanan doku ve ayarları.
- **Detail** — Terrain'in çimen ve küçük bitki sistemi.

**Video:** Heightmap ile gerçek araziyi oyuna aktarma: https://youtu.be/3PmRpb-Ts4g

**Konuşmacı notu:**
Çimen ilk denemede görünmedi; detay prototipinin Density değeri 1 yapılınca göründü. Bu tür "görünmüyor" sorunlarında önce yoğunluk ve mesafe ayarına bak.

---
## Uygulama: Terrain sahnesi
tür: anlatım
süre: 3

- Terrain sahnesini aç, Terrain objesini seç.
- Sekmeleri tek tek göster: yükseklik fırçaları, boya (Terrain Layer), ağaç, detay (çimen).
- Ada İzlanda'nın yükseklik verisinden üretildi; Terrain Height 32 metre.

**Konuşmacı notu:**
Terrain Height ilk hâlinde fazla büyüktü, dağlar sivri duruyordu; 32 metreye indirilince ada doğal göründü.
