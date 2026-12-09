# Sunum

Jam dersi sunumunun aracıyla aynı görünümde, bizim paket konularımızı anlatan sunum.

- Açmak için: `teknokent-sunum.html` dosyasını tarayıcıda aç (tek dosya, internet gerekmez). `?` tuşu kısayolları gösterir.
- Slayt metinleri: `icerik/*.md` (dosya adı sırasıyla okunur). Biçim: `# BÖLÜM: Ad`, `---`, `## Slayt başlığı`, `tür:` / `süre:` satırları, maddeler, `**Terimler**`, `**Demo:**`, `**Vaka:** … → **Çözüm:** …`, `**Konuşmacı notu:**`.
- Görseller: `img/ornekler/*.jpg`, hangi slayta gideceği `img/manifest-ornekler.json` içinde (`mdFile` + `slideTitle`).
- Yeniden üretmek için Node.js gerekir:

```powershell
node Sunum/build.mjs
```
