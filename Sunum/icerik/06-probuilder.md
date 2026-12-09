# BÖLÜM: ProBuilder

---
## ProBuilder
tür: bölüm
süre: 2

- ProBuilder, Unity'nin içinde mesh oluşturup düzenlemeye yarar: kutu, merdiven, kapı, kemer, serbest biçimli zemin.
- Çizilen her şekil Collider ile gelir; hemen üzerinde yürünebilir.
- **Kullanım alanları:** bölümü basit şekillerle kabaca kurmak (blockout), platform ve rampa yerleştirmek, oynanışı model gelmeden denemek, basit binalar yapmak.

**Konuşmacı notu:**
Blockout ile bölüm ilk gün oynanabilir olur; sanatçı da hangi ölçüde model yapacağını görür.

---
## ProBuilder ile neler yapılır?
tür: kontrol-listesi
süre: 3

- **Tools > ProBuilder > ProBuilder Window** araç penceresini açar.
- **New Shape:** kutu, merdiven, kapı, kemer gibi hazır şekilleri ölçüsüyle çizer.
- **Poly Shape:** zemine nokta koyarak serbest biçimli alan çizer, sonra yükseklik verir.
- Yüz, kenar, nokta seçip **Extrude**, **Bevel**, **Subdivide** ile şekli büyütür.
- Her yüze ayrı materyal atanır; **UV Editor** ile doku yerleşimi düzeltilir.
- Biten mesh **Export** ile FBX ya da OBJ olarak dışarı alınabilir.

**Terimler**
- **Blockout** — bölümü basit şekillerle kabaca kurma; greybox da denir.
- **Extrude** — seçilen yüzü dışarı çekip yeni geometri üretme.
- **Probuilderize** — sahnedeki normal bir mesh'i ProBuilder ile düzenlenebilir yapma.

**Konuşmacı notu:**
ProBuilder mesh'leri Collider ile gelir; NavMesh bake'i de bunlar üzerinde çalışır. Bir sonraki konu tam olarak bu.

---
## Uygulama: ProBuilder ile oda kurmak
tür: anlatım
süre: 4

1. Boş sahnede New Shape ile 10×0.2×10 bir zemin, sonra dört duvar çiz.
2. Bir duvarın yüzünü seç, Subdivide ile böl, ortadaki yüzü silerek kapı aç.
3. Stair şekliyle merdiven ekle, üstüne Extrude ile bir platform çek.
4. Zemine ve duvarlara farklı materyal ata.
5. Karakteri koyup Play'e bas: oda oynanabilir.

**Konuşmacı notu:**
Bunu canlı yap; hazır sahne yok. Merdiven basamak sayısını Inspector'dan değiştirip anında güncellendiğini göster.
