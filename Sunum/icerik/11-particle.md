# BÖLÜM: Particle System

---
## Particle System
tür: bölüm
süre: 2

- Particle System, binlerce küçük parçayı (particle) tek bileşenle üretir, hareket ettirir ve siler.
- Hazır efekt paketleri prefab olarak gelir: sahneye sürükle, ayarla, kullan.
- **Kullanım alanları:** yağmur ve kar yağdırmak, sis, toz, duman, kıvılcım, ateş, patlama, büyü efekti.

**Konuşmacı notu:**
Oyunun "his"ini en çok artıran iki şey kamera sarsıntısı ve partikül. İkisini birlikte kullan.

---
## Particle System modülleri
tür: kontrol-listesi
süre: 3

- **Main:** ömür (Start Lifetime), hız, boyut, renk, en fazla kaç parça (Max Particles).
- **Emission:** saniyede kaç parça çıkacağı ya da bir anda çıkan patlama (Burst).
- **Shape:** parçaların çıktığı şekil: koni, küre, kutu.
- **Velocity / Size / Color over Lifetime:** parça yaşlandıkça nasıl değişeceği.
- **Texture Sheet Animation:** tek dokudaki kareleri sırayla oynatır (patlama, ateş).
- **Simulation Space = World:** çıkan parçalar objeyi takip etmez, dünyada kalır.

**Terimler**
- **Particle** — efektin tek bir küçük parçası (genellikle kameraya dönük bir kare).
- **Burst** — belirli anda bir kerede çıkan parça grubu.
- **Sprite Sheet** — animasyon karelerini tek görselde toplayan doku.

**Konuşmacı notu:**
Hava efektlerinde Max Particles ve Emission performansı belirler; mobilde düşük tut.

---
## Elle kurulan ateş: üç Particle System
tür: anlatım
süre: 3

- **Alev:** saniyede 35 parça, dar koni; 4x4 kareli doku ömrü boyunca oynar (Texture Sheet Animation), yükseldikçe küçülür, sarıdan kırmızıya döner. Materyal Additive.
- **Duman:** alevden uzun yaşar, üstünden çıkar, yükseldikçe büyür. Materyal saydam (Alpha).
- **Kıvılcım:** çok küçük ve hızlı parçalar; **Noise** modülü yollarını büker.
- Turuncu bir **Point Light** ile birlikte tek efekt gibi görünür; hepsi `Assets/Particles/Fire/Ates.prefab`.

**Konuşmacı notu:**
Hazır prefab değil; her ayar elle yapıldı. Alev objesini seçip modülleri tek tek kapat-aç: Texture Sheet kapanınca kare, Color over Lifetime kapanınca sönmeyen alev görürler.

---
## Uygulama: 08_Particles
tür: anlatım
süre: 3

- 1–5: yağmur, kar, yaprak, sis, toz fırtınası; 0 hepsini kapatır. Hava efektleri kameranın çocuğu: kamera nereye giderse yağmur da oraya gelir.
- Space: patlama prefab'ı Instantiate edilir, birkaç saniye sonra Destroy edilir.
- J: jel efekti baştan oynar (Looping kapalı, tek seferlik). Yere değen damlalar ikinci bir efekti (Sub Emitter) doğurur.
- Kan damlası ve su sızıntısı Unity'nin ücretsiz Particle Pack'inden; aynı yapı, farklı materyal.

**Konuşmacı notu:**
Yağmur prefab'ını açıp Emission Rate'i değiştir: hafif yağmurdan sağanağa. Paket her efektin Light, Medium, Heavy ve VeryHeavy sürümleriyle geliyor.

---
## Decal: yüzeye leke yapıştırmak
tür: anlatım
süre: 3

- **Decal Projector** bir dokuyu kutusunun içindeki yüzeylere yapıştırır: zemine kan lekesi, duvara kurşun deliği, boya izi.
- Yeni mesh ya da UV gerekmez; zemin olduğu gibi kalır, leke üstüne çizilir.
- Çalışması için URP Renderer'da **Decal** feature'ı olmalı (URP Render Feature bölümünü hatırla).
- **Size** lekenin genişliği ve projeksiyon derinliği; kutuyu döndürerek lekeyi çevirebilirsin.
- Örnekte kan damlasının altında bir kan lekesi var; Oyun sahnesinde mermi delikleri ve boya izleri de decal.

**Terimler**
- **Decal** — bir yüzeye sonradan yapıştırılan doku (çıkartma).
- **Sub Emitter** — bir parça doğunca, çarpınca ya da ölünce başka bir Particle System'i başlatan ayar.

**Konuşmacı notu:**
Decal objesini seçip zemin üzerinde gezdir; leke zeminin şekline uyar. Kurşun izi gibi anlık lekeler için ImpactEffects scripti decal prefab'ını vurulan noktaya Instantiate ediyor.
