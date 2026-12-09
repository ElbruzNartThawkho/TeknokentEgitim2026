# BÖLÜM: Terrain

---
## Haritadan araziye
tür: bölüm
süre: 2

- Terrain, yükseklik haritasından (heightmap) arazi oluşturur.
- Gerçek bir haritadan alınan gri tonlu görüntü dağları ve kıyıları verir.
- Katmanlar (Terrain Layer) yüksekliğe ve eğime göre boyanır: kum, çimen, kaya, kar.
- Ağaçlar ve çimenler Terrain'in kendi sistemleriyle çok sayıda ve ucuz çizilir.

**Demo:** Terrain sahnesini aç: Terrain bileşeninin sekmelerini (yükseklik, boya, ağaç, detay) tek tek göster.

**Video:** Heightmap ile gerçek araziyi oyuna aktarma: https://youtu.be/3PmRpb-Ts4g

**Konuşmacı notu:**
Örnekteki ada İzlanda'nın yükseklik verisinden üretildi. Terrain yüksekliği 32 metreye indirildi, yoksa dağlar fazla sivri duruyordu.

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

**Konuşmacı notu:**
Çimen ilk denemede görünmedi; detay prototipinin Density değeri 1 yapılınca göründü. Bu tür "görünmüyor" sorunlarında önce yoğunluk ve mesafe ayarına bak.
