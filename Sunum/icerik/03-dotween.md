# BÖLÜM: DOTween

---
## Hareketi tek satırda tarif et
tür: bölüm
süre: 2

- DOTween, bir değeri zamanla başka bir değere götürür: konum, dönüş, ölçek, renk.
- Animasyon dosyası açmadan, koddan tek satırla yazılır.
- Örneklerdeki büyüme, zıplama, kapı açılması ve renk geçişi DOTween ile yapıldı.

**Demo:** 01_Raycaster3D'de objelerin üzerine gelince büyümesini, kapının OutBack ile açılmasını göster. Ana menüde kasetin teybe girişini göster.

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

**Konuşmacı notu:**
DOKill çağrılmazsa üst üste binen tween'ler titremeye yol açar. Kaset menüsündeki Sequence'i gösterebilirsin.
