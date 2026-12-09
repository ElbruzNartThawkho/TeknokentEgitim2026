# BÖLÜM: Animation Rigging

---
## Animasyonun üstüne çalışma anında düzeltme
tür: bölüm
süre: 2

- Animation Rigging, oynayan animasyonun üzerine kemikleri gerçek zamanlı düzeltir.
- **Foot IK:** ayaklar merdivene, rampaya ve kayaya oturur.
- **Aim:** gövde, kafa ve silah nişan noktasına döner; eller silahta kalır.

**Demo:** AnimationRigging sahnesi: 1 ile yürüyen karakterin ayaklarını, 2 ile nişancıyı göster; sağ tıkla nişan al.

**Video:** Animation Rigging: https://youtu.be/1Msre3deYuE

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
