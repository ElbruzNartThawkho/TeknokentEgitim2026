# BÖLÜM: Animation Rigging

---
## Animation Rigging
tür: bölüm
süre: 2

- Animation Rigging, oynayan animasyonun üzerine kemikleri oyun sırasında düzeltir.
- Hazır animasyonu değiştirmeden ayağı zemine, eli silaha, kafayı hedefe yönlendirir.
- **Kullanım alanları:** merdivende ve rampada ayakların zemine basması, nişan alma, bir objeye bakma, kapı koluna uzanma.

**Konuşmacı notu:**
Rig Builder Animator'ün olduğu objeye eklenir ve o objenin kökünü her kare yazar. Bu yüzden hareket scripti bir üst objede, model alt objede duruyor.

---
## Hangi constraint ne iş yapar?
tür: karşılaştırma
süre: 3

| Constraint | İş | Örnekte |
|---|---|---|
| Multi-Aim | Kemiği bir hedefe çevirir | Omurga, boyun, kafa nişan noktasına bakar |
| Two Bone IK | Üç kemikli zinciri hedefe uzatır | Bacak ayağı zemine, kol eli silaha götürür |
| Multi-Parent | Objeyi kemiğe ya da hedefe bağlar | Ayak hedefleri kemiği takip eder |

**Terimler**
- **IK** — ucun konumundan geriye doğru eklem açılarını hesaplama.
- **Rig** — constraint'lerin toplandığı ve ağırlığı ayarlanan katman.
- **Weight** — constraint'in animasyonu ne kadar ezdiği (0–1).

**Konuşmacı notu:**
PSX karakterlerinde kemik eksenleri farklı yönlere bakıyor; Multi-Aim'in Aim Axis değerini her kemik için ayrı hesaplamak gerekti. Eller yamuksa Target Rotation Weight ve Align Rotation adımlarını göster.

---
## Uygulama: AnimationRigging sahnesi
tür: anlatım
süre: 3

- 1: yürüyen karakter merdiven, rampa ve kayadan geçer; ayaklar zemine oturur (Two Bone IK).
- 2: nişancı; sağ tıkla nişan al, gövde ve kafa hedefe döner, eller silahta kalır (Multi-Aim + Two Bone IK).
- Rig objesinin Weight değerini 0 yapıp farkı göster.

**Konuşmacı notu:**
Hierarchy'de Rig Builder ve altındaki Rig objelerini aç; her constraint'in kaynak ve hedefini tek tek göster.
