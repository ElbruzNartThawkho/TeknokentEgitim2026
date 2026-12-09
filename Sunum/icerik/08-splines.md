# BÖLÜM: Splines

---
## Splines
tür: bölüm
süre: 2

- Splines paketi sahnede düzenlenebilen bir eğri verir; birçok bileşen bu eğriyi kullanır.
- Eğrinin noktası taşınınca ona bağlı her şey kendiliğinden güncellenir.
- **Kullanım alanları:** objeyi bir yol boyunca hareket ettirmek, ray ve kablo yapmak, yol kenarına ağaç ya da çit dizmek, kamerayı bir ray üzerinde kaydırmak.

**Konuşmacı notu:**
Cinemachine'in Spline Dolly'si bir spline'ı kamera rayı olarak kullanır; Oyun sahnesinde bir kamera bu şekilde ray üzerinde gidiyor.

---
## Spline bileşenleri
tür: kontrol-listesi
süre: 3

- **Spline Container** eğriyi tutar; noktalar **Auto Smooth** ise aradaki eğriyi Unity yumuşatır.
- **Spline Animate** objeyi eğri üzerinde taşır: **Method = Speed** ile sabit hız, **Loop** ile tekrar.
- **Spline Extrude** eğri boyunca boru şeklinde mesh üretir: ray, kablo, yol.
- **Spline Instantiate** eğri boyunca prefab dizer: **Spacing** aralığı ve prefab olasılıkları.
- **Alignment = Spline Element** objeyi yolun yönüne çevirir.

**Terimler**
- **Knot** — spline'ın üzerinden geçtiği kontrol noktası.
- **Tangent** — noktadaki eğrinin yönünü belirleyen kol.

**Konuşmacı notu:**
Splines paketi kendi örnekleriyle gelir (Package Manager > Samples); yol ve tren örneklerini evde inceleyebilirler.

---
## Uygulama: 07_Splines
tür: anlatım
süre: 2

- Karakter spline üzerinde yürüyor; ray (Extrude) ve ağaçlar (Instantiate) aynı spline'ı kullanıyor.
- "Yol" objesini seç, Scene görünümünde bir noktayı taşı: ray, ağaçlar ve yürüyüş yolu anında güncellenir.
- Yürüyen karakterde spline hızı, yürüme animasyonunun hızıyla aynı olmalı.

**Konuşmacı notu:**
Bir knot ekleyip yolu uzat; ağaç sayısının kendiliğinden arttığını göster.
