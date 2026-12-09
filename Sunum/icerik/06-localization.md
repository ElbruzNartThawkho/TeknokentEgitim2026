# BÖLÜM: Localization

---
## Metinleri koddan çıkar, tabloya koy
tür: bölüm
süre: 2

- Yazılar **String Table**'da anahtar–değer olarak durur: `baslik` → "Dil Örneği" / "Language Example".
- Yazıya eklenen **Localize String Event**, etkin dile göre doğru değeri getirir.
- Dil değişince sahnedeki bütün yazılar kendiliğinden güncellenir.

**Demo:** 04_Localization: Türkçe / English butonlarına bas; ekran yazısı, 3D konuşma balonu ve tabela birlikte değişsin.

**Video:** Unity Localization: https://youtu.be/p9w9oDHmaJg

**Konuşmacı notu:**
Tablolar Window > Asset Management > Localization Tables penceresinden düzenlenir. Örnek sahnenin tablosu "Ornekler", ana menününki "Menu".

---
## Dil değiştirmek tek satır
tür: kod
süre: 2

```csharp
public void SetLocale(string code) // "tr", "en"
{
    var locales = LocalizationSettings.AvailableLocales;
    var locale = locales.GetLocale(code);
    if (locale) LocalizationSettings.SelectedLocale = locale;
}
```

- Butonun On Click listesinde `SetLocale` seçilir ve parametre olarak "tr" yazılır.
- Yazının kendisi kodda geçmez; çeviriyi kod bilmeyen biri de ekleyebilir.

**Terimler**
- **Locale** — dil ve bölge (tr, en).
- **String Table** — bir dildeki tüm metinlerin anahtar–değer listesi.
- **Localize String Event** — yazıyı tablodaki anahtara bağlayan bileşen.

**Konuşmacı notu:**
Ana menüdeki defterin dil seçeneği de aynı işi yapıyor: seçilen locale LocalizationSettings.SelectedLocale olur.
