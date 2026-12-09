# BÖLÜM: Cinemachine

---
## Kamerayı kodla değil, kurallarla yönet
tür: bölüm
süre: 2

- Sahneye istediğin kadar **Cinemachine Camera** koyarsın; ekranda en yüksek **Priority**'li olan görünür.
- Ana kameradaki **Cinemachine Brain** kameralar arası geçişi yumuşatır (blend).
- Takip, bakış, titreme ve sarsıntı bileşen olarak eklenir; kamera scripti yazmak gerekmez.

**Demo:** 02_KameraEfektleri: 1-5 tuşlarıyla kameraları değiştir, Space ile sarsıntı gönder.

**Konuşmacı notu:**
Tek karakter, beş kamera. Geçişte Brain'in 1.2 saniyelik EaseInOut blend'ine dikkat çek.

---
## Beş kamera, tek karakter
tür: karşılaştırma
süre: 4

| Tuş | Kamera | Nasıl yapıldı |
|---|---|---|
| 1 | Sabit | Yerinde durur, Rotation Composer ile karaktere döner |
| 2 | Takip | Follow + Rotation Composer + Basic Multi Channel Perlin (el titremesi) |
| 3 | Orbit | OrbitAround scripti açıyı artırır |
| 4 | Dolly Zoom | Kamera yaklaşırken FOV açılır, karakter aynı boyda kalır |
| 5 | Dutch | Lens > Dutch açısı ile yatık kadraj |

**Terimler**
- **Priority** — hangi Cinemachine kamerasının ekranda olacağını belirleyen sayı.
- **Blend** — iki kamera arasındaki yumuşak geçiş.
- **Impulse** — Impulse Source'un gönderip kameralardaki Impulse Listener'ın aldığı sarsıntı.
- **Dolly Zoom** — kamerayı yaklaştırırken görüş açısını genişletme efekti.

**Konuşmacı notu:**
Dolly Zoom ana menüde oturan karakterde de kullanılıyor; Timeline o efekti progress değeriyle sürüyor.

---
## Vaka: Kamera geçişleri kesik ve sert
tür: vaka
süre: 2

**Vaka:** Oyun içi kamera scriptleri çoğaldı, kameralar birbirine atlayınca görüntü sertçe kesiliyor. → **Çözüm:** Her kamera durumunu ayrı bir Cinemachine Camera yap, kodda sadece Priority değiştir; geçişi Brain'in Default Blend ayarı yapsın.

- Belirli iki kamera arası farklı geçiş için **Custom Blends** asset'i kullanılır.

**Konuşmacı notu:**
Oyun sahnesinde FPS/TPS geçişi de bu yolla yapıldı: V tuşu sadece Priority değiştiriyor.
