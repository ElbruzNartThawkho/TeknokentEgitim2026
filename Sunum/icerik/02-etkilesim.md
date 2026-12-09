# BÖLÜM: 3D Raycaster, uGUI ve UnityEvent

---
## 3D objeler de buton olabilir
tür: bölüm
süre: 2

- Kameraya **Physics Raycaster** eklenince Collider'ı olan her obje fare olaylarını alır.
- Obje, UI butonu gibi `IPointerClickHandler` ve `IPointerEnterHandler` kullanır.
- Tıklanınca ne olacağını kod değil, Inspector'daki **UnityEvent** listesi söyler.

**Demo:** 01_Raycaster3D: küpe tıkla (renk), kapıya tıkla (açılır), karaktere tıkla (sayaç), World Space butonla sıfırla.

**Konuşmacı notu:**
Aynı ClickableObject scripti üç farklı işi yapıyor; farkı Inspector'daki On Click listesi. Ana menüdeki kasetler de aynı yöntemle çalışıyor.

---
## Bir tıklamanın yolu
tür: anlatım
süre: 3

1. Fare hareket eder, **EventSystem** her kare ışın attırır.
2. UI için **Graphic Raycaster**, 3D için **Physics Raycaster** çarpılan objeyi bulur.
3. Obje `IPointerClickHandler` taşıyorsa `OnPointerClick` çağrılır.
4. Script, Inspector'da bağlanmış **UnityEvent**'i çalıştırır.
5. Bağlı metotlar sırayla çalışır: renk değiştir, kapıyı aç, sayacı artır.

**Terimler**
- **EventSystem** — fare, dokunma ve klavye olaylarını UI ve objelere dağıtan yönetici.
- **Physics Raycaster** — kameradan ışın atıp Collider'a çarpan 3D objeyi bulan bileşen.
- **Graphic Raycaster** — Canvas üstündeki UI öğelerini bulan bileşen.
- **UnityEvent** — Inspector'dan metot bağlanabilen olay listesi.

**Konuşmacı notu:**
Sahnede EventSystem yoksa hiçbir şey tıklanmaz; ilk kontrol edilecek yer orası. Collider yoksa Physics Raycaster objeyi göremez.

---
## Kodu kısa, bağlantısı Inspector'da
tür: kod
süre: 3

```csharp
public class ClickableObject : MonoBehaviour, IPointerClickHandler
{
    public UnityEvent onClick = new UnityEvent();

    public void OnPointerClick(PointerEventData eventData)
    {
        transform.DOPunchScale(Vector3.one * 0.15f, 0.25f);
        onClick.Invoke();
    }
}
```

- Script "renk değiştir" ya da "kapı aç" demiyor; sadece olayı duyuruyor.
- Tasarımcı aynı scripti yeni bir işe Inspector'dan bağlayabilir.

**Konuşmacı notu:**
Bu ayrım ekip çalışmasında önemli: programcı olayı yazar, tasarımcı bağlar. Inspector'da + ile birden çok metot eklenebildiğini göster.

---
## Vaka: Butona basılıyor ama hiçbir şey olmuyor
tür: vaka
süre: 2

**Vaka:** 3D kaset ya da UI butonu tıklanıyor gibi görünüyor ama olay çalışmıyor. → **Çözüm:** Sırayla kontrol et: sahnede EventSystem var mı, kamerada Physics Raycaster var mı, objede Collider var mı, önünde tıklamayı yutan bir UI paneli (Raycast Target açık) var mı?

- Input System kullanılıyorsa EventSystem'de **Input System UI Input Module** olmalı.
- Görünmez paneller de tıklamayı engeller; Raycast Target'ı kapat.

**Konuşmacı notu:**
Jam'lerde en sık görülen "çalışmıyor" sorusu bu. Listeyi tahtaya yazdırabilirsin.
