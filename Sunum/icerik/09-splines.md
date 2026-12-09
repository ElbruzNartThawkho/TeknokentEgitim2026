# BÖLÜM: Splines

---
## Bir eğri, üç kullanım
tür: bölüm
süre: 2

- **Spline Container** sahnede düzenlenebilen bir eğri tutar.
- **Spline Animate** objeyi eğri üzerinde taşır: devriye, tren, kamera yolu.
- **Spline Extrude** eğri boyunca boru şeklinde mesh üretir: ray, kablo, yol.
- **Spline Instantiate** eğri boyunca prefab dizer: ağaç, çit, direk.

**Demo:** 07_Splines: "Yol" objesini seç, Scene görünümünde bir noktayı taşı; ray ve yürüyüş yolu anında güncellensin.

**Konuşmacı notu:**
Cinemachine'in Spline Dolly'si bir spline'ı kamera rayı olarak kullanır; Oyun sahnesinde bir kamera bu şekilde ray üzerinde gidiyor.

---
## Spline ayarlarında nelere bakılır?
tür: kontrol-listesi
süre: 2

- Noktalar **Auto Smooth** ise aradaki eğriyi Unity yumuşatır.
- Spline Animate: **Method = Speed** ile sabit hız (m/sn), **Loop** ile tekrar.
- **Alignment = Spline Element** objeyi yolun yönüne çevirir.
- Spline Instantiate: **Spacing** aralığı ve prefab olasılıkları.
- Yürüyen karakterde hız, yürüme animasyonunun hızıyla aynı olmalı.

**Terimler**
- **Knot** — spline'ın üzerinden geçtiği kontrol noktası.
- **Tangent** — noktadaki eğrinin yönünü belirleyen kol.

**Konuşmacı notu:**
Splines paketi kendi örnekleriyle gelir (Package Manager > Samples); yol ve tren örneklerini evde inceleyebilirler.
