# BÖLÜM: Rig: Humanoid, Generic, Mixamo

---
## Rig nedir, neden yapılır?
tür: bölüm
süre: 2

- **Rig**, modelin içine yerleştirilen kemik iskeletidir; mesh kemiklere bağlanır (skinning).
- Kemik dönünce ona bağlı mesh parçası da döner: animasyon, kemiklerin zamanla dönmesidir.
- Rig'i olmayan bir modele animasyon uygulanamaz; ancak bütün olarak taşınıp döndürülebilir.
- Rig bir kez doğru kurulursa yüzlerce hazır animasyon aynı modele takılabilir.

**Demo:** Bir PSX karakter FBX'ini seç; Inspector'da Rig sekmesini aç, Hierarchy'de kemikleri (Hips, Spine, Head…) göster.

**Konuşmacı notu:**
Örneklerdeki bütün yürüme ve bekleme animasyonları başka bir paketten (Kevin Iglesias) geliyor; PSX karakterlerde çalışmasının sebebi ikisinin de Humanoid olması.

---
## Humanoid mi, Generic mi?
tür: karşılaştırma
süre: 4

| | Humanoid | Generic |
|---|---|---|
| Ne için | İnsan gibi iki ayaklı karakterler | Hayvan, yılan, araç, kapı, her şey |
| Avatar | Kemikler Unity'nin insan şablonuna eşlenir | Kemikler olduğu gibi kullanılır |
| Animasyon paylaşımı | Başka humanoid karakterin animasyonu takılır (retarget) | Animasyon sadece o iskelette çalışır |
| Ek özellik | Foot IK, el ve bakış IK'sı, Animation Rigging ile uyum | Daha hafif, iskelet serbest |

- Ayar: model dosyası > **Rig** sekmesi > **Animation Type**; Humanoid'de **Configure** ile kemik eşlemesi kontrol edilir.
- **Legacy** tipi eski Animation bileşeni içindir; yeni işlerde kullanılmaz.

**Video:** Yılan riglemek (Generic rig örneği): https://youtu.be/P-53J9i4oxE

**Terimler**
- **Rig** — modelin kemik iskeleti.
- **Skinning** — mesh noktalarının hangi kemiğe ne kadar bağlı olduğunun ayarı.
- **Avatar** — Unity'nin humanoid kemik eşlemesi.
- **Retarget** — bir iskelet için yapılmış animasyonu başka bir iskelete aktarma.

**Konuşmacı notu:**
Yılanın kolu bacağı yok, insan şablonuna uymaz; bu yüzden Generic. Videodaki zincir kemik mantığını Animation Rigging bölümüyle bağla.

---
## Mixamo ile otomatik rig
tür: kontrol-listesi
süre: 3

- mixamo.com'a gir, modeli FBX ya da OBJ olarak yükle (T-pose ya da A-pose olmalı).
- Çene, bilekler, dirsekler, dizler ve kasık işaretlerini yerleştir; Mixamo iskeleti ve skinning'i kendisi yapar.
- İstersen aynı ekrandan animasyon seç; **FBX for Unity** olarak indir.
- Unity'de modeli seç: Rig > Animation Type: **Humanoid**, Avatar Definition: Create From This Model.
- Animasyon dosyalarında Avatar olarak karakterin avatarını seç ya da kendi avatarlarını oluştur; Loop Time'ı aç.

**Terimler**
- **T-pose** — kollar yana açık duruş; otomatik rig için en güvenli poz.
- **Root Motion** — karakterin konumunun animasyonun kendisinden gelmesi.

**Konuşmacı notu:**
Mixamo'nun kemik adları "mixamorig:" ile başlar; Humanoid avatar bunu sorunsuz eşler. Elleri ve parmakları kontrol et; yüz ve parmak rig'i sınırlı.
