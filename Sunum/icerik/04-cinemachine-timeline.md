# BÖLÜM: Cinemachine & Timeline

---
## Cinemachine & Timeline
tür: bölüm
süre: 2

- **Cinemachine** kamerayı kod yazmadan, bileşenlerle yönetir: takip, bakış, kameralar arası geçiş, titreme, sarsıntı.
- **Timeline** animasyonu, kamerayı, objeleri açıp kapamayı ve olayları tek bir zaman çizelgesinde toplar.
- **Kullanım alanları:** karakter takip kamerası, kamera efektleri (dolly zoom, dutch açı), vuruşta sarsıntı, oyun girişi ve ara sahne hazırlama.

**Konuşmacı notu:**
İkisi birlikte kullanılır: Timeline'daki Cinemachine Track hangi saniyede hangi kameranın görüneceğini belirler.

---
## Sinemadaki kamera teknikleri
tür: anlatım
süre: 3

- Dolly zoom, whip pan, dutch açı, takip çekimi: hepsi filmlerden gelen, adı olan teknikler.
- Cinemachine bu tekniklerin çoğunu hazır bileşen ya da tek ayar olarak verir.
- Önce tekniği tanı, sonra oyunda hangi duyguyu vereceğine karar ver.

**Referans:** https://eyecannndy.com — film tekniklerini kısa döngülü kliplerle gösteren site.

**Konuşmacı notu:**
Siteyi aç: Dolly Zoom, Dutch Angle ve Handheld tekniklerini göster. Sonra "bunların hepsini birazdan örnek sahnede tuşla değiştireceğiz" de.

---
## Cinemachine'in temel parçaları
tür: anlatım
süre: 3

- Sahneye istediğin kadar **Cinemachine Camera** koyarsın; ekranda en yüksek **Priority**'li olan görünür.
- Ana kameradaki **Cinemachine Brain** kameralar arası geçişi yumuşatır (blend).
- Takip, bakış, titreme ve sarsıntı bileşen olarak eklenir; kamera scripti yazmak gerekmez.

**Terimler**
- **Priority** — hangi Cinemachine kamerasının ekranda olacağını belirleyen sayı.
- **Blend** — iki kamera arasındaki yumuşak geçiş.
- **Impulse** — Impulse Source'un gönderip kameralardaki Impulse Listener'ın aldığı sarsıntı.
- **Dolly Zoom** — kamerayı yaklaştırırken görüş açısını genişletme efekti.

**Konuşmacı notu:**
Oyun sahnesinde FPS/TPS geçişi de böyle yapıldı: V tuşu sadece Priority değiştiriyor, geçişi Brain yapıyor.

---
## Uygulama: 02_KameraEfektleri
tür: karşılaştırma
süre: 4

| Tuş | Kamera | Nasıl yapıldı |
|---|---|---|
| 1 | Sabit | Yerinde durur, Rotation Composer ile karaktere döner |
| 2 | Takip | Follow + Rotation Composer + Basic Multi Channel Perlin (el titremesi) |
| 3 | Orbit | OrbitAround scripti açıyı artırır |
| 4 | Dolly Zoom | Kamera yaklaşırken FOV açılır, karakter aynı boyda kalır |
| 5 | Dutch | Lens > Dutch açısı ile yatık kadraj |

- Space: Impulse ile sarsıntı. Kameralar arası geçişte Brain'in 1.2 saniyelik EaseInOut blend'i çalışır.

**Konuşmacı notu:**
Dolly Zoom ana menüde oturan karakterde de kullanılıyor; Timeline o efekti progress değeriyle sürüyor.

---
## Timeline track türleri
tür: anlatım
süre: 3

- **Playable Director** bileşeni Timeline asset'ini oynatır; Window > Sequencing > Timeline ile açılır.
- **Animation Track:** objeyi yürütür, döndürür, geri getirir.
- **Activation Track:** objeyi belirli saniyeler arasında açık tutar.
- **Cinemachine Track:** hangi kameranın görüneceğini söyler; üst üste binen yerde blend olur.
- **Signal Track:** belirli anda sinyal gönderir; **Signal Receiver** bunu UnityEvent'e çevirir.

**Terimler**
- **Track** — Timeline'da tek bir işi yapan satır.
- **Binding** — track'in sahnedeki hangi objeyi etkilediği.
- **Signal** — Timeline'ın belirli anda koda haber vermesi.

**Konuşmacı notu:**
Oyun sahnesinin girişindeki vinç çekimi ve yazılar da bir Timeline.

---
## Uygulama: 03_Timeline
tür: anlatım
süre: 3

- Timeline objesini seç, Timeline penceresinde dört track'i göster; Space ile oynat/duraklat, R ile baştan.
- Karakter sağa yürüyüp geri döner (Animation), tabela 2–4.5. saniyeler arasında görünür (Activation).
- Geniş açı → yakın plan → geniş açı (Cinemachine); 5. saniyede sol üstteki yazı değişir (Signal).

**Konuşmacı notu:**
Yürüme döngüsü modelin kendi Animator'ünden geliyor; Timeline sadece üst objeyi taşıyor. Bu ayrım karakterin kaymasını önler.

---
## Vaka: Karakter Timeline başlayınca yerin altına ışınlanıyor
tür: vaka
süre: 2

**Vaka:** Kaydedilen animasyon klibi oynayınca obje sahnedeki yerinden kopup başka bir noktaya gidiyor. → **Çözüm:** Track'in **Track Offsets** ayarını ve klibin **Remove Start Offset** seçeneğini kontrol et; dünya konumlarıyla kaydedildiyse Remove Start Offset kapalı olmalı.

**Konuşmacı notu:**
Oyun sahnesinin giriş kamerası tam bu yüzden yerin altına giriyordu; Remove Start Offset kapatılınca düzeldi.
