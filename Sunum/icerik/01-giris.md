# BÖLÜM: Giriş

---
## Unity paketleriyle oyunu toparlamak
tür: bölüm
süre: 2

- Bu oturumda Unity'nin hazır paketlerini tek tek açıyoruz.
- Her paket için önce "hangi sorunu çözer?", sonra "Unity'de nerede?" sorusunu cevaplıyoruz.
- Her konunun projede tek başına çalışan küçük bir örnek sahnesi var.

**Konuşmacı notu:**
Bir önceki derste oyun üretiminin dili ve süreci konuşuldu. Bu derste o oyunu toparlarken en çok işe yarayan paketleri göstereceğiz. Kod yazmaktan çok "doğru aracı seçmek" üzerinde dur.

---
## Bugünün haritası
tür: anlatım
süre: 1

- 1. Giriş
- 2. 3D Raycaster, uGUI ve UnityEvent
- 3. DOTween
- 4. Cinemachine
- 5. Timeline
- 6. Localization
- 7. URP çizim sırası
- 8. NavMesh
- 9. Splines
- 10. Terrain
- 11. Skybox ve post process
- 12. Rig: Humanoid, Generic, Mixamo
- 13. Animation Rigging
- 14. Kapanış

**Konuşmacı notu:**
Haritadaki her durak bir paket. Sıra önemli değil; sınıfın ilgisine göre atlanabilir. Her bölümün sonunda Unity'ye geçip örnek sahneyi açacağız.

---
## Örnek proje nasıl kullanılır?
tür: anlatım
süre: 3

- `Assets/Scenes/Ornekler/00_OrnekMenu` sahnesini aç ve Play'e bas.
- Her buton tek bir konunun sahnesini açar; ESC menüye geri döner.
- Sol üstteki kutu sahnenin tuşlarını ve o anki durumu yazar.
- Objelerin üstündeki sarı yazılar **Note** bileşeninden gelir; N ile açılıp kapanır.
- Aynı notlar Inspector'da sarı bir kutu olarak da okunur.

**Terimler**
- **Note** — objeye yapıştırılan açıklama bileşeni; Inspector'da ve oyunda okunur.
- **SceneInfo** — sol üstteki başlık, tuş ve durum kutusu.

**Demo:** 00_OrnekMenu sahnesini aç, bir örneğe gir, N ve ESC tuşlarını göster.

**Konuşmacı notu:**
Büyük sahneler (Menu, Oyun, Terrain, AnimationRigging) birçok paketi bir arada kullanıyor. Küçük örnekler ise tek paketi yalın hâliyle gösteriyor. Öğrenciler önce küçük örneği, sonra büyük sahnedeki kullanımı görsün.
