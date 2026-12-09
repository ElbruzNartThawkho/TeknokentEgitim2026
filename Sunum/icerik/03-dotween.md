# BÖLÜM: DOTween

---
## DOTween
tür: bölüm
süre: 2

- DOTween, bir değeri belirli sürede başka bir değere götüren bir kütüphanedir: konum, dönüş, ölçek, renk, sayı.
- Animasyon dosyası açmadan tek satır kodla yazılır.
- **Kullanım alanları:** butona basınca büyüyüp küçülme, kapı açılması, yazının kayarak gelmesi, puanın sayarak artması, menü geçişleri.

**Konuşmacı notu:**
Animator büyük karakter animasyonları için; DOTween küçük arayüz ve obje hareketleri için. İkisini karıştırma.

---
## En çok kullanılanlar
tür: kod
süre: 3

```csharp
transform.DOScale(1.1f, 0.15f);                       // büyü
transform.DOLocalRotate(new Vector3(0, 100, 0), 0.6f)
         .SetEase(Ease.OutBack);                       // kapıyı aç
renderer.material.DOColor(Color.red, "_BaseColor", 0.3f);
transform.DOKill();                                    // yarım kalanı durdur

DOTween.Sequence()
    .Append(cassette.DOMove(slot.position, 0.4f))
    .Append(cassette.DOMove(inside.position, 0.3f).SetEase(Ease.InOutSine));
```

**Terimler**
- **Tween** — bir değerin belirli sürede başlangıçtan hedefe geçişi.
- **Ease** — geçişin hız eğrisi; OutBack hedefi biraz aşıp geri gelir.
- **Sequence** — tween'leri sıraya dizen zincir.

**Referans:** https://easings.net — Ease eğrilerinin hepsini canlı gösterir.

**Konuşmacı notu:**
DOKill çağrılmazsa üst üste binen tween'ler titremeye yol açar. easings.net'te OutBack ve OutBounce'u açıp farkı göster.

---
## Uygulama: 01_Raycaster3D ve ana menü
tür: anlatım
süre: 2

- 01_Raycaster3D: objenin üzerine gelince büyür (DOScale), tıklayınca zıplar (DOPunchScale).
- Kapı OutBack ile açılır, küp DOColor ile renk değiştirir.
- Ana menü (Menu sahnesi): seçilen kaset öne çıkar, Sequence ile teybe girer.

**Konuşmacı notu:**
Ease'i Linear yapıp aynı kapıyı tekrar aç: farkı herkes hemen görür.
