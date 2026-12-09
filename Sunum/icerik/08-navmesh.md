# BÖLÜM: NavMesh

---
## Yol bulmayı Unity'ye bırak
tür: bölüm
süre: 2

- **NavMesh Surface** yürünebilir alanı hesaplar (Bake).
- **NavMesh Agent** hedef verilince engellerin etrafından yolunu kendisi bulur.
- **NavMesh Obstacle** oyun sırasında NavMesh'te delik açar (Carve).

**Demo:** 06_NavMesh: zemine tıkla, karakter duvarların etrafından yürüsün; sarı küp yolu kapatınca başka yoldan gitsin.

**Video:** NavMesh ile tıkla ve git: https://youtu.be/WT9hGWJAIy0

**Konuşmacı notu:**
Oyun sahnesindeki düşmanlar da NavMesh Agent ile oyuncuyu kovalıyor; ragdoll'dan kalkınca agent'a Warp ile geri dönüyorlar.

---
## Tıkla, git: hepsi bu kadar
tür: kod
süre: 2

```csharp
Ray ray = Camera.main.ScreenPointToRay(mouse.position.ReadValue());
if (Physics.Raycast(ray, out RaycastHit hit, 200f, groundMask))
    agent.SetDestination(hit.point);

animator.SetFloat("Speed", agent.velocity.magnitude);
```

- Animator'deki Speed parametresi Idle ile Walk arasında geçişi yapar.
- Duvar ekleyip taşıyınca **Bake** tekrar alınmalı; hareketli engel için Obstacle kullanılır.

**Terimler**
- **NavMesh** — yürünebilir alanın üçgenlerden oluşan haritası.
- **Bake** — NavMesh'i sahne geometrisinden önceden hesaplama.
- **Carve** — Obstacle'ın NavMesh'i oyun sırasında oyması.

**Konuşmacı notu:**
Agent hızı yürüme animasyonunun hızına yakın olmalı, yoksa ayaklar kayar.
