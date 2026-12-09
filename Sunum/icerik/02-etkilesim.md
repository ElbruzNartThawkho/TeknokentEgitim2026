# BÖLÜM: 3D Raycaster ve UnityEvent

---
## 3D Raycaster ve UnityEvent
tür: bölüm
süre: 2

- **Physics Raycaster** kameraya eklenir; Collider'ı olan her 3D obje tıklamayı ve fareyle üzerine gelmeyi algılar.
- **UnityEvent** sayesinde tıklanınca ne olacağı kodda değil, Inspector'da seçilir.
- Aynı sistem Canvas üzerindeki butonlarda da çalışır.
- **Kullanım alanları:** kapıya, sandığa ya da eşyaya tıklamak; 3D objelerden menü kurmak; karakter ya da birim seçmek.

**Konuşmacı notu:**
Ana menüdeki kasetler, point-and-click oyunlardaki eşyalar, strateji oyunlarında birim seçmek: hepsi aynı yöntemle yapılır.

---
## Canvas UI: buton, yazı, panel
tür: anlatım
süre: 3

- **Canvas** ekrandaki bütün UI öğelerinin kökü.
- **Screen Space – Overlay:** her şeyin üstünde, ekrana yapışık (menü, can barı).
- **World Space:** sahnede bir obje gibi durur (tabela, karakterin üstündeki yazı).
- **Canvas Scaler → Scale With Screen Size:** UI farklı çözünürlüklerde aynı oranda kalır.
- **Button** bileşeninin **On Click** listesi de bir UnityEvent: metodu Inspector'dan bağlarsın.
- Yazılar için **TextMeshPro** kullanılır; Türkçe karakter için font asset'inde karakterlerin olması gerekir.

**Terimler**
- **Canvas** — UI öğelerini çizen kök obje.
- **Graphic Raycaster** — Canvas üstündeki UI öğelerini bulan bileşen.
- **Anchor** — UI öğesinin ekranın hangi köşesine göre yerleştiği.

**Konuşmacı notu:**
Örnek menü (00_OrnekMenu) Overlay Canvas, 01'deki sıfırlama butonu World Space Canvas. İkisi de aynı Button bileşeni.

---
## Tıklama nasıl algılanır?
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
- **UnityEvent** — Inspector'dan metot bağlanabilen olay listesi.

**Konuşmacı notu:**
Sahnede EventSystem yoksa hiçbir şey tıklanmaz; ilk kontrol edilecek yer orası. Collider yoksa Physics Raycaster objeyi göremez.

---
## Yeni Input System ve avantajları
tür: karşılaştırma
süre: 3

| | Eski Input Manager | Yeni Input System |
|---|---|---|
| Okuma şekli | Kodda tuş adı: `Input.GetKeyDown(KeyCode.Space)` | Kodda eylem adı: "Jump"; tuşu asset belirler |
| Platformlar arası | Klavye, gamepad ve dokunma için ayrı kod | Aynı eyleme klavye, gamepad ve dokunma bağlanır |
| Tuş değiştirme | Hazır destek yok, elle yazılır | Rebinding hazır gelir; oyuncu tuşları kendi atar |
| Cihaz değişimi | Gamepad takılınca ayrıca kontrol gerekir | Takılan cihazı algılar, kontrol şemasını değiştirir |
| Çok oyunculu | Oyuncuları ayırmak zor | Player Input Manager her oyuncuya ayrı cihaz verir |

- Ayar: Project Settings > Player > **Active Input Handling: Input System Package (New)**.
- Yeni projelerde hazır bir **InputSystem_Actions** asset'i gelir: Move, Look, Jump, Attack gibi eylemler tanımlı.

**Terimler**
- **Input Action** — "Zıpla", "Ateş et" gibi oyundaki bir eylem.
- **Binding** — eylemi tetikleyen tuş ya da düğme.
- **Control Scheme** — klavye-fare, gamepad gibi kontrol takımı.

**Konuşmacı notu:**
Jam oyunu hem klavye hem gamepad ile oynanacaksa yeni sistem ciddi zaman kazandırır: kod bir kez yazılır, cihazlar asset'ten eklenir.

---
## Input Actions ile eylem okumak
tür: kod
süre: 2

```csharp
public InputActionReference jump; // Inspector'dan "Player/Jump" seçilir

void OnEnable()  => jump.action.performed += OnJump;
void OnDisable() => jump.action.performed -= OnJump;

void OnJump(InputAction.CallbackContext context) => Jump();

// Hızlı deneme için doğrudan cihaz da okunabilir:
if (Keyboard.current.spaceKey.wasPressedThisFrame) Jump();
```

- Kod "Space" bilmiyor, "Jump" biliyor; gamepad'in A tuşu da aynı metodu çağırır.
- EventSystem'de **Input System UI Input Module** olmalı; eski modül kalırsa UI tıklanmaz.

**Konuşmacı notu:**
InputSystem_Actions asset'ini açıp Jump eylemine bağlı klavye ve gamepad tuşlarını göster. Örnek projedeki küçük sahneler hızlı olsun diye doğrudan Keyboard.current kullanıyor.

---
## Örnek proje nasıl kullanılır?
tür: anlatım
süre: 2

- `Assets/Scenes/Ornekler/00_OrnekMenu` sahnesini aç ve Play'e bas.
- Her buton tek bir konunun sahnesini açar; her sahnede ESC örnek menüsüne döner.
- Sol üstteki kutu sahnenin tuşlarını ve o anki durumu yazar.
- Objelerin üstündeki sarı yazılar **Note** bileşeninden gelir; N ile açılıp kapanır.
- Aynı notlar Inspector'da sarı bir kutu olarak da okunur.

**Terimler**
- **Note** — objeye yapıştırılan açıklama bileşeni; Inspector'da ve oyunda okunur.
- **SceneInfo** — sol üstteki başlık, tuş ve durum kutusu.

**Konuşmacı notu:**
Büyük sahneler (Menu, Oyun, Terrain, AnimationRigging) birçok paketi bir arada kullanıyor. Küçük örnekler ise tek paketi yalın hâliyle gösteriyor.

---
## Uygulama: 01_Raycaster3D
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

- Küpe tıkla (renk), kapıya tıkla (açılır), karaktere tıkla (sayaç), World Space butonla sıfırla.
- Aynı script üç farklı işi yapıyor; farkı Inspector'daki On Click listesi.

**Konuşmacı notu:**
Programcı olayı yazar, tasarımcı bağlar. Inspector'da + ile birden çok metot eklenebildiğini göster. Ana menüdeki kasetler de aynı yöntemle çalışıyor.

---
## Vaka: Butona basılıyor ama hiçbir şey olmuyor
tür: vaka
süre: 2

**Vaka:** 3D kaset ya da UI butonu tıklanıyor gibi görünüyor ama olay çalışmıyor. → **Çözüm:** Sırayla kontrol et: sahnede EventSystem var mı, kamerada Physics Raycaster var mı, objede Collider var mı, önünde tıklamayı yutan bir UI paneli (Raycast Target açık) var mı?

- Input System kullanılıyorsa EventSystem'de **Input System UI Input Module** olmalı.
- Görünmez paneller de tıklamayı engeller; Raycast Target'ı kapat.

**Konuşmacı notu:**
Jam'lerde en sık görülen "çalışmıyor" sorusu bu. Listeyi tahtaya yazdırabilirsin.
