# BÖLÜM: NavMesh

---
## NavMesh
tür: bölüm
süre: 2

- NavMesh, sahnede yürünebilir alanı önceden hesaplar; karakter hedefe giden yolu engellerin etrafından kendisi bulur.
- Yol bulma algoritması yazmak gerekmez; hedef vermek yeter.
- **Kullanım alanları:** oyuncuyu kovalayan düşman, tıkla-git kontrolü, devriye gezen bekçi, kalabalık NPC'ler, oyuncuyu takip eden yardımcı karakter.

**Konuşmacı notu:**
Oyun sahnesindeki düşmanlar da NavMesh Agent ile oyuncuyu kovalıyor; ragdoll'dan kalkınca agent'a Warp ile geri dönüyorlar.

---
## NavMesh bileşenleri
tür: anlatım
süre: 3

- **NavMesh Surface** yürünebilir alanı hesaplar (Bake).
- **NavMesh Agent** hedef verilince engellerin etrafından yolunu kendisi bulur.
- **NavMesh Obstacle** oyun sırasında NavMesh'te delik açar (Carve).

**Terimler**
- **NavMesh** — yürünebilir alanın üçgenlerden oluşan haritası.
- **Bake** — NavMesh'i sahne geometrisinden önceden hesaplama.
- **Carve** — Obstacle'ın NavMesh'i oyun sırasında oyması.

**Video:** NavMesh ile tıkla ve git: https://youtu.be/WT9hGWJAIy0

**Konuşmacı notu:**
Duvar ekleyip taşıyınca Bake tekrar alınmalı; hareketli engel için Obstacle kullanılır.

---
## Uygulama: 06_NavMesh
tür: kod
süre: 3

```csharp
Ray ray = Camera.main.ScreenPointToRay(mouse.position.ReadValue());
if (Physics.Raycast(ray, out RaycastHit hit, 200f, groundMask))
    agent.SetDestination(hit.point);

animator.SetFloat("Speed", agent.velocity.magnitude);
```

- Zemine tıkla: karakter duvarların etrafından yürür.
- Sarı küp (Obstacle, Carve açık) yolu kapatınca başka yoldan gider.
- Animator'deki Speed parametresi Idle ile Walk arasında geçişi yapar.

**Konuşmacı notu:**
Agent hızı yürüme animasyonunun hızına yakın olmalı, yoksa ayaklar kayar.
