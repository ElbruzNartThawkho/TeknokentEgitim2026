# BÖLÜM: Timeline

---
## Sahneyi zaman çizelgesinde kur
tür: bölüm
süre: 2

- Timeline; animasyonu, obje açıp kapamayı, kamera çekimlerini ve olayları tek çizelgede toplar.
- **Playable Director** bileşeni Timeline asset'ini oynatır.
- Ara sahneler, oyun girişi ve öğretici anlatımlar için idealdir.

**Demo:** 03_Timeline: Window > Sequencing > Timeline penceresini aç, Timeline objesini seç, Space ile oynat/duraklat.

**Konuşmacı notu:**
Oyun sahnesinin girişindeki vinç çekimi ve yazılar da bir Timeline. Önce küçük örnekte dört track'i göster.

---
## Dört track, dört iş
tür: anlatım
süre: 4

- **Animation Track:** "Yuruyen" objesini sağa yürütür, döndürür, geri getirir.
- **Activation Track:** tabelayı 2–4.5. saniyeler arasında açık tutar.
- **Cinemachine Track:** geniş açı → yakın plan → geniş açı; üst üste binen yerde blend olur.
- **Signal Track:** 5. saniyede sinyal gönderir; **Signal Receiver** bunu UnityEvent'e çevirir.

**Terimler**
- **Playable Director** — Timeline asset'ini sahnedeki objelere bağlayıp oynatan bileşen.
- **Track** — Timeline'da tek bir işi yapan satır.
- **Binding** — track'in sahnedeki hangi objeyi etkilediği.
- **Signal** — Timeline'ın belirli anda koda haber vermesi.

**Konuşmacı notu:**
Animation track'te yürüme döngüsü modelin kendi Animator'ünden geliyor; Timeline sadece üst objeyi taşıyor. Bu ayrım karakterin kaymasını önler.

---
## Vaka: Karakter Timeline başlayınca yerin altına ışınlanıyor
tür: vaka
süre: 2

**Vaka:** Kaydedilen animasyon klibi oynayınca obje sahnedeki yerinden kopup başka bir noktaya gidiyor. → **Çözüm:** Track'in **Track Offsets** ayarını ve klibin **Remove Start Offset** seçeneğini kontrol et; dünya konumlarıyla kaydedildiyse Remove Start Offset kapalı olmalı.

**Konuşmacı notu:**
Oyun sahnesinin giriş kamerası tam bu yüzden yerin altına giriyordu; Remove Start Offset kapatılınca düzeldi.
