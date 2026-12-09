# BÖLÜM: Localization

---
## Localization
tür: bölüm
süre: 2

- Localization paketi oyundaki yazıları koddan çıkarıp dil tablolarına koyar.
- Dil değişince sahnedeki bütün yazılar kendiliğinden güncellenir.
- **Kullanım alanları:** oyunu birden çok dilde yayınlamak, menü ve ipucu yazıları, diyaloglar; yazıların yanında görsel ve ses de dile göre değişebilir.

**Konuşmacı notu:**
Dil desteğini işin başında kurmak kolay, sonda eklemek zor. Jam'de en azından menü ve ipucu yazılarını tabloya koymalarını öner.

---
## String Table ve Localize String Event
tür: anlatım
süre: 3

- Yazılar **String Table**'da anahtar–değer olarak durur: `baslik` → "Dil Örneği" / "Language Example".
- Yazıya eklenen **Localize String Event**, etkin dile göre doğru değeri getirir.
- Tablolar Window > Asset Management > Localization Tables penceresinden düzenlenir.

**Terimler**
- **Locale** — dil ve bölge (tr, en).
- **String Table** — bir dildeki tüm metinlerin anahtar–değer listesi.
- **Localize String Event** — yazıyı tablodaki anahtara bağlayan bileşen.

**Video:** Unity Localization: https://youtu.be/p9w9oDHmaJg

**Konuşmacı notu:**
Örnek sahnenin tablosu "Ornekler", ana menününki "Menu".

---
## Uygulama: 04_Localization
tür: kod
süre: 3

```csharp
public void SetLocale(string code) // "tr", "en"
{
    var locales = LocalizationSettings.AvailableLocales;
    var locale = locales.GetLocale(code);
    if (locale) LocalizationSettings.SelectedLocale = locale;
}
```

- Türkçe / English butonlarına bas: ekran yazısı, 3D konuşma balonu ve tabela birlikte değişir.
- Butonun On Click listesinde `SetLocale` seçilir ve parametre olarak "tr" yazılır.

**Konuşmacı notu:**
Ana menüdeki defterin dil seçeneği de aynı işi yapıyor: seçilen locale LocalizationSettings.SelectedLocale olur.
