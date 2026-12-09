// Etkileşimli parçalar. Kütüphanesiz DOM/canvas. app.js her .widget[data-w] için WIDGETS[ad](kök) çağırır.
(function () {
  'use strict';
  var W = (window.WIDGETS = {});

  function el(tag, cls, html) {
    var e = document.createElement(tag);
    if (cls) e.className = cls;
    if (html != null) e.innerHTML = html;
    return e;
  }
  function btn(label, fn, cls) {
    var b = el('button', 'btn' + (cls ? ' ' + cls : ''));
    b.type = 'button';
    b.textContent = label;
    b.addEventListener('mousedown', function (e) { e.preventDefault(); });
    b.addEventListener('click', fn);
    return b;
  }
  function group(label, names, onPick, initial) {
    var row = el('div', 'wrow');
    row.appendChild(el('span', 'wlab', label));
    var bs = names.map(function (n, i) {
      var b = btn(n[0], function () {
        bs.forEach(function (x) { x.classList.remove('on'); });
        b.classList.add('on');
        onPick(n[1], i);
      });
      row.appendChild(b);
      return b;
    });
    if (initial != null) bs[initial].classList.add('on');
    return { row: row, buttons: bs };
  }
  function range(min, max, val, onInput) {
    var r = el('input');
    r.type = 'range';
    r.min = min;
    r.max = max;
    r.value = val;
    r.addEventListener('input', function () { onInput(+r.value); });
    r.addEventListener('change', function () { r.blur(); });
    return r;
  }
  function rng(seed) {
    var s = seed >>> 0;
    return function () {
      s = (s * 1664525 + 1013904223) >>> 0;
      return s / 4294967296;
    };
  }

  // ------------------------------------------------------------------ Yaşam döngüsü
  W.lifecycle = function (root) {
    var steps = [
      ['Awake', 'Bir kez'], ['OnEnable', 'Tekrarlanır'], ['Start', 'Bir kez'], ['FixedUpdate', 'Tekrarlanır'],
      ['Update', 'Tekrarlanır'], ['LateUpdate', 'Tekrarlanır'], ['OnDisable', 'Tekrarlanır']
    ];
    var acts = [
      ['Nesneyi yükle', [0]], ['Etkinleştir', [1]], ['İlk kare', [2]],
      ['Fizik adımı', [3]], ['Yeni kare', [4, 5]], ['Kapat', [6]]
    ];
    root.innerHTML = '<div class="lc-top"><div class="lc-pl"></div><div class="lc-seq">Awake → OnEnable → Start → FixedUpdate → Update → LateUpdate → OnDisable</div></div>' +
      '<div class="lc"><div class="lc-btns"></div><ol class="lc-steps"></ol></div>';
    var bt = root.querySelector('.lc-btns');
    var ol = root.querySelector('.lc-steps');
    var rows = steps.map(function (s) {
      var li = el('li', 'step', '<code>' + s[0] + '</code><span class="tag">' + s[1] + '</span><i class="cnt"></i>');
      ol.appendChild(li);
      return li;
    });
    var counts = steps.map(function () { return 0; });
    var timers = [];
    var loop = null;
    var playing = false;
    var actBtns = [];
    function hit(idx) {
      rows.forEach(function (r) { if (r.classList.contains('act')) r.classList.add('done'); r.classList.remove('act'); });
      rows[idx].classList.remove('done');
      rows[idx].classList.add('act');
      counts[idx]++;
      rows[idx].querySelector('.cnt').textContent = counts[idx] > 1 ? '×' + counts[idx] : '';
      actBtns.forEach(function (b, k) { b.classList.toggle('on', acts[k][1].indexOf(idx) >= 0); });
    }
    function clearView() {
      rows.forEach(function (r) { r.classList.remove('act', 'done'); });
      actBtns.forEach(function (b) { b.classList.remove('on'); });
    }
    function halt() {
      clearTimeout(loop);
      loop = null;
      timers.forEach(clearTimeout);
      timers = [];
      playing = false;
      pl.classList.remove('on');
    }
    // oynatma: Awake → OnEnable → Start, sonra FixedUpdate → Update → LateUpdate döngüsü Stop'a kadar
    function play() {
      halt();
      clearView();
      counts = steps.map(function () { return 0; });
      rows.forEach(function (r) { r.querySelector('.cnt').textContent = ''; });
      playing = true;
      pl.classList.add('on');
      var k = 0;
      (function tick() {
        var sl = root.closest ? root.closest('.slide') : null;
        if (!playing || (sl && !sl.classList.contains('cur'))) { halt(); return; }
        var idx = 3 > k ? k : 3 + ((k - 3) % 3);
        k++;
        hit(idx);
        loop = setTimeout(tick, 3 >= k ? 600 : 450);
      })();
    }
    function stop() {
      if (!playing) return;
      halt();
      hit(6);
    }
    var pl = el('button', 'btn lcp', '▶');
    var st = el('button', 'btn lcp', '■');
    [[pl, 'Play', play], [st, 'Stop', stop]].forEach(function (p) {
      p[0].type = 'button';
      p[0].setAttribute('data-tip', p[1]);
      p[0].setAttribute('aria-label', p[1]);
      p[0].addEventListener('mousedown', function (e) { e.preventDefault(); });
      p[0].addEventListener('click', p[2]);
      root.querySelector('.lc-pl').appendChild(p[0]);
    });
    acts.forEach(function (a) {
      var b = btn(a[0], function () {
        halt();
        clearView();
        a[1].forEach(function (idx, k) {
          timers.push(setTimeout(function () {
            hit(idx);
            rows.forEach(function (r) { r.classList.remove('done'); });
          }, k * 600));
        });
        timers.push(setTimeout(function () { clearView(); }, a[1].length * 600 + 500));
      });
      actBtns.push(b);
      bt.appendChild(b);
    });
    root._dispose = halt;
  };

  // ------------------------------------------------------------------ Prompt iyileştirme
  W.prompt = function (root) {
    var bad = 'Bana oyuncu hareketi yap.';
    var good = 'Unity 6000.3 ve Input System ile, Player için tek bir hareket component\'i yaz. <code>Rigidbody.linearVelocity</code> kullan. Inspector\'dan hız al. Değişen dosyaları ve kodun ne yaptığını açıkla.';
    var tags = [
      ['Sürüm', 'Unity 6000.3, eski API\'lere kayma riskini azaltır.'],
      ['Teknoloji', 'Input System ve Rigidbody.linearVelocity, izlenecek yolu netleştirir.'],
      ['Kapsam', 'Tek hareket component\'i istemek işi Player ile sınırlar.'],
      ['Kontrol', 'Dosya ve kod özeti, sonucu hızlıca denetlemeyi sağlar.']
    ];
    root.innerHTML = '<div class="pr"><div class="pr-left"><div class="pr-card"><span class="wlab">Kötü prompt</span><p></p></div>' +
      '<div class="wrow pr-act"></div><div class="wrow pr-tags"></div></div>' +
      '<div class="pr-right"><span class="wlab">Neyi düzelttik?</span><ul class="pr-fix"></ul></div></div>';
    var card = root.querySelector('.pr-card');
    var lab = card.querySelector('.wlab');
    var p = card.querySelector('p');
    var tagRow = root.querySelector('.pr-tags');
    var fix = root.querySelector('.pr-fix');
    var tagEls = tags.map(function (t) {
      var s = el('span', 'ptag', t[0]);
      tagRow.appendChild(s);
      var li = el('li', null, '<b>' + t[0] + '</b> ' + t[1]);
      fix.appendChild(li);
      return [s, li];
    });
    var timers = [];
    var improved = false;
    function render() {
      timers.forEach(clearTimeout);
      timers = [];
      card.classList.toggle('good', improved);
      lab.textContent = improved ? 'Net prompt' : 'Kötü prompt';
      p.innerHTML = improved ? good : '“' + bad + '”';
      tagEls.forEach(function (t, i) {
        t[0].classList.remove('lit');
        t[1].classList.remove('lit');
        if (improved) {
          timers.push(setTimeout(function () {
            t[0].classList.add('lit');
            t[1].classList.add('lit');
          }, 350 + i * 450));
        }
      });
    }
    root.querySelector('.pr-act').appendChild(btn('İyileştir', function () {
      improved = !improved;
      render();
    }));
    render();
  };

  // ------------------------------------------------------------------ Ekip akışı
  W.team = function (root) {
    var boxes = ['İnsan: hedef ve karar', 'Orkestratör: böl ve dağıt', 'Keşifçi / Araştırmacı', 'Uygulayıcı', 'Doğrulayıcı / Eleştirmen', 'İnsan: son test'];
    var arrows = ['', 'brief', 'kısa rapor', 'kanıt', 'onay / red'];
    var html = '<div class="tm-row">';
    boxes.forEach(function (b, i) {
      html += '<div class="tm-box">' + b + '</div>';
      if (i < boxes.length - 1) html += '<div class="tm-arrow"><span>' + arrows[i] + '</span><i>→</i></div>';
    });
    html += '<div class="tm-job">◆</div></div><div class="tm-mem"><div class="tm-note">Görev notu</div><div class="tm-note tm-keep">Kalıcı hafıza</div></div><div class="wrow tm-act"></div>';
    root.innerHTML = html;
    var row = root.querySelector('.tm-row');
    var bx = [].slice.call(root.querySelectorAll('.tm-box'));
    var job = root.querySelector('.tm-job');
    var note = root.querySelector('.tm-note');
    var keep = root.querySelector('.tm-keep');
    var idx = 0;
    var back;
    function place() {
      var b = bx[idx];
      job.style.transform = 'translate(' + (b.offsetLeft + b.offsetWidth / 2 - job.offsetWidth / 2) + 'px,0)';
      bx.forEach(function (x, i) { x.classList.toggle('now', i === idx); });
      note.classList.toggle('glow', idx >= 1 && idx <= 4);
      keep.classList.toggle('glow', idx === 5);
      back.disabled = idx <= 3;
    }
    var act = root.querySelector('.tm-act');
    act.appendChild(btn('İleri', function () { if (idx < boxes.length - 1) { idx++; place(); } }));
    back = btn('Geri gönder', function () { if (idx > 3) { idx = 3; place(); } });
    act.appendChild(back);
    place();
    // ilk yerleşim ölçüleri slayt görünür olunca değişmez; yine de bir kare sonra yeniden hizala
    requestAnimationFrame(place);
  };

  // ------------------------------------------------------------------ Seviye seçimi
  W.effort = function (root) {
    var cards = [
      ['Bir dosyanın yerini bul', 0, 'Dosya bulmak kısa ve belirli bir iştir; Hafif yeter.'],
      ['Kararlaştırılmış ayar ekranını uygula', 1, 'Adımları belli bir uygulama işi için Orta yeter.'],
      ['İlk düzeltmesi tutmayan animasyon hatasını teşhis et', 2, 'İlk çözümü boşa çıkan belirsiz hata, Ağır akıl yürütme ister.'],
      ['Bir shader denklemi tasarla', 2, 'Shader denklemi kısa görünse de tasarım gerektirir; Ağır uygundur.']
    ];
    var levels = ['Hafif', 'Orta', 'Ağır'];
    root.innerHTML = '<div class="ef"><div class="ef-nav"><button class="btn ef-prev" type="button">‹</button><div class="ef-card"></div><button class="btn ef-next" type="button">›</button></div>' +
      '<div class="ef-dots"></div><div class="wrow ef-lv"></div><div class="ef-res"><b></b><span></span></div></div>';
    var cur = 0;
    var card = root.querySelector('.ef-card');
    var dots = root.querySelector('.ef-dots');
    var res = root.querySelector('.ef-res');
    var lv = root.querySelector('.ef-lv');
    var picked = [null, null, null, null];
    var ds = cards.map(function () { var d = el('i'); dots.appendChild(d); return d; });
    var bs = levels.map(function (l, i) {
      var b = btn(l, function () {
        picked[cur] = i;
        draw();
      });
      lv.appendChild(b);
      return b;
    });
    function draw() {
      var c = cards[cur];
      card.textContent = c[0];
      ds.forEach(function (d, i) { d.className = (i === cur ? 'cur ' : '') + (picked[i] == null ? '' : picked[i] === cards[i][1] ? 'ok' : 'no'); });
      bs.forEach(function (b, i) { b.classList.toggle('on', picked[cur] === i); });
      var p = picked[cur];
      res.className = 'ef-res' + (p == null ? '' : p === c[1] ? ' ok' : ' no');
      res.querySelector('b').textContent = p == null ? '' : p === c[1] ? 'Doğru seviye' : 'Tekrar düşün';
      res.querySelector('span').textContent = p == null ? '' : c[2];
    }
    function go(d) {
      cur = (cur + d + cards.length) % cards.length;
      draw();
    }
    [].forEach.call(root.querySelectorAll('.ef-prev,.ef-next'), function (b) {
      b.addEventListener('mousedown', function (e) { e.preventDefault(); });
    });
    root.querySelector('.ef-prev').addEventListener('click', function () { go(-1); });
    root.querySelector('.ef-next').addEventListener('click', function () { go(1); });
    draw();
  };

  // ------------------------------------------------------------------ Flexbox oyun alanı
  W.flex = function (root) {
    var st = { dir: 'row', main: 'flex-start', cross: 'flex-start', w: 100 };
    root.innerHTML = '<div class="fx-ctl"></div><div class="fx-read"></div><div class="fx-area"><div class="fx-box"><div class="fx-c a">1</div><div class="fx-c b">2</div><div class="fx-c c">3</div></div></div>';
    var ctl = root.querySelector('.fx-ctl');
    var read = root.querySelector('.fx-read');
    var box = root.querySelector('.fx-box');
    function upd() {
      box.style.flexDirection = st.dir;
      box.style.justifyContent = st.main;
      box.style.alignItems = st.cross;
      box.style.width = st.w + '%';
      read.innerHTML = '<code>flex-direction: ' + st.dir + '</code><code>justify-content: ' + st.main + '</code><code>align-items: ' + st.cross + '</code>';
    }
    ctl.appendChild(group('Yön', [['Yatay', 'row'], ['Dikey', 'column']], function (v) { st.dir = v; upd(); }, 0).row);
    ctl.appendChild(group('Ana eksen', [['Başta', 'flex-start'], ['Ortada', 'center'], ['Sonda', 'flex-end'], ['Aralıklı', 'space-between']], function (v) { st.main = v; upd(); }, 0).row);
    ctl.appendChild(group('Çapraz eksen', [['Başta', 'flex-start'], ['Ortada', 'center'], ['Sonda', 'flex-end'], ['Esnet', 'stretch']], function (v) { st.cross = v; upd(); }, 0).row);
    var r = el('div', 'wrow');
    r.appendChild(el('span', 'wlab', 'Ekranı daralt / genişlet'));
    r.appendChild(range(30, 100, 100, function (v) { st.w = v; upd(); }));
    ctl.appendChild(r);
    upd();
  };

  // ------------------------------------------------------------------ Ease laboratuvarı
  var EASE = {
    Linear: function (t) { return t; },
    InOutQuad: function (t) { return t < 0.5 ? 2 * t * t : 1 - Math.pow(-2 * t + 2, 2) / 2; },
    OutBack: function (t) { var c1 = 1.70158, c3 = c1 + 1; return 1 + c3 * Math.pow(t - 1, 3) + c1 * Math.pow(t - 1, 2); },
    OutElastic: function (t) { var c4 = (2 * Math.PI) / 3; return t === 0 ? 0 : t === 1 ? 1 : Math.pow(2, -10 * t) * Math.sin((t * 10 - 0.75) * c4) + 1; },
    OutBounce: function (t) {
      var n1 = 7.5625, d1 = 2.75;
      if (t < 1 / d1) return n1 * t * t;
      if (t < 2 / d1) return n1 * (t -= 1.5 / d1) * t + 0.75;
      if (t < 2.5 / d1) return n1 * (t -= 2.25 / d1) * t + 0.9375;
      return n1 * (t -= 2.625 / d1) * t + 0.984375;
    }
  };
  W.ease = function (root) {
    var names = Object.keys(EASE);
    var cur = 'OutBack';
    var dur = 1;
    var t = 0;
    var playing = false;
    var t0 = 0;
    root.innerHTML = '<div class="es-ctl"></div><div class="es-main"><div class="es-left"><div class="es-track"><div class="es-ball"></div></div>' +
      '<div class="es-plot"><canvas width="1200" height="560"></canvas><span class="es-x">Zaman</span><span class="es-y">İlerleme</span></div></div>' +
      '<div class="es-side"><div class="es-dur"></div><div class="es-name"></div></div></div>';
    var ctl = root.querySelector('.es-ctl');
    var ball = root.querySelector('.es-ball');
    var track = root.querySelector('.es-track');
    var cv = root.querySelector('canvas');
    var g = cv.getContext('2d');
    var durEl = root.querySelector('.es-dur');
    var nameEl = root.querySelector('.es-name');
    var row = group('Ease seç', names.map(function (n) { return [n, n]; }), function (v) { cur = v; t = 0; playing = false; draw(); }, 2);
    ctl.appendChild(row.row);
    var act = el('div', 'wrow');
    act.appendChild(btn('Oynat', function () { start(1); }));
    act.appendChild(btn('Başa al', function () { playing = false; t = 0; draw(); }));
    act.appendChild(btn('Yavaş oynat', function () { start(3); }));
    ctl.appendChild(act);
    function start(d) { dur = d; t = 0; t0 = performance.now(); playing = true; requestAnimationFrame(tick); draw(); }
    function tick(now) {
      if (!playing) return;
      t = Math.min(1, (now - t0) / (dur * 1000));
      draw();
      if (t < 1) requestAnimationFrame(tick); else playing = false;
    }
    function draw() {
      var f = EASE[cur];
      var p = f(t);
      ball.style.left = (p * (track.clientWidth - ball.offsetWidth)) + 'px';
      durEl.textContent = 'Süre: ' + dur + ' saniye';
      nameEl.textContent = cur;
      var cw = Math.round(cv.clientWidth * 2), ch = Math.round(cv.clientHeight * 2);
      if (cw > 0 && ch > 0 && (cv.width !== cw || cv.height !== ch)) { cv.width = cw; cv.height = ch; }
      var w = cv.width, h = cv.height, ml = 200, mb = 70, mt = 30, mr = 30;
      var pw = w - ml - mr, ph = h - mb - mt;
      var lo = -0.25, hi = 1.4;
      function X(u) { return ml + u * pw; }
      function Y(v) { return mt + (hi - v) / (hi - lo) * ph; }
      var cs = getComputedStyle(root);
      var ink = cs.getPropertyValue('--ink') || '#222';
      var line = cs.getPropertyValue('--line') || '#ccc';
      var acc = cs.getPropertyValue('--accent') || '#1f5fd6';
      g.clearRect(0, 0, w, h);
      g.lineWidth = 3;
      g.strokeStyle = line;
      g.beginPath();
      [0, 1].forEach(function (v) { g.moveTo(X(0), Y(v)); g.lineTo(X(1), Y(v)); });
      g.moveTo(X(1), Y(lo)); g.lineTo(X(1), Y(hi));
      g.stroke();
      g.strokeStyle = ink;
      g.lineWidth = 4;
      g.beginPath();
      g.moveTo(X(0), Y(hi)); g.lineTo(X(0), Y(lo)); g.lineTo(X(1), Y(lo));
      g.stroke();
      g.strokeStyle = acc;
      g.lineWidth = 6;
      g.beginPath();
      for (var i = 0; i <= 200; i++) {
        var u = i / 200;
        if (i === 0) g.moveTo(X(u), Y(f(u))); else g.lineTo(X(u), Y(f(u)));
      }
      g.stroke();
      g.fillStyle = '#2fbf6b';
      g.beginPath();
      g.arc(X(t), Y(p), 14, 0, Math.PI * 2);
      g.fill();
    }
    requestAnimationFrame(draw);
    draw();
  };

  // ------------------------------------------------------------------ Dissolve laboratuvarı
  W.dissolve = function (root) {
    var N = 240;
    var st = { t: 35, w: 8, glow: 70, noise: false, clip: false, edge: true, hi: 'Noise' };
    root.innerHTML = '<div class="ds"><div class="ds-view"><canvas width="' + N + '" height="' + N + '"></canvas></div><div class="ds-ctl"></div></div><div class="ds-cap"></div>';
    var cv = root.querySelector('canvas');
    var g = cv.getContext('2d');
    var img = g.createImageData(N, N);
    var ctl = root.querySelector('.ds-ctl');
    var cap = root.querySelector('.ds-cap');
    // değer gürültüsü: üç oktav
    var r = rng(7);
    var noise = new Float32Array(N * N);
    [8, 16, 32].forEach(function (cells, oi) {
      var gr = [];
      for (var i = 0; i <= cells * cells + cells * 2 + 2; i++) gr.push(r());
      var amp = [1, 0.5, 0.25][oi];
      function G(ix, iy) { return gr[iy * (cells + 1) + ix]; }
      for (var y = 0; y < N; y++) for (var x = 0; x < N; x++) {
        var fx = x / N * cells, fy = y / N * cells;
        var ix = Math.floor(fx), iy = Math.floor(fy);
        var tx = fx - ix, ty = fy - iy;
        tx = tx * tx * (3 - 2 * tx); ty = ty * ty * (3 - 2 * ty);
        var a = G(ix, iy) + (G(ix + 1, iy) - G(ix, iy)) * tx;
        var b = G(ix, iy + 1) + (G(ix + 1, iy + 1) - G(ix, iy + 1)) * tx;
        noise[y * N + x] += (a + (b - a) * ty) * amp;
      }
    });
    var mn = 1e9, mx = -1e9, i0;
    for (i0 = 0; i0 < noise.length; i0++) { if (noise[i0] < mn) mn = noise[i0]; if (noise[i0] > mx) mx = noise[i0]; }
    for (i0 = 0; i0 < noise.length; i0++) noise[i0] = (noise[i0] - mn) / (mx - mn);

    var stages = ['Noise', 'Threshold', 'Atılan piksel', 'Emission kenarı'];
    var capEls = stages.map(function (s) { var e = el('span', 'dcap', s); cap.appendChild(e); return e; });
    function highlight(list) {
      capEls.forEach(function (e, i) { e.classList.toggle('lit', list.indexOf(stages[i]) >= 0); });
    }

    function render() {
      var d = img.data;
      var t = st.t / 100 * 1.02;
      var w = st.w / 20 * 0.14;
      var glow = st.glow / 100;
      for (var y = 0; y < N; y++) for (var x = 0; x < N; x++) {
        var k = (y * N + x) * 4;
        var dx = (x - N / 2) / (N / 2), dy = (y - N / 2) / (N / 2);
        var inside = Math.max(Math.abs(dx), Math.abs(dy)) < 0.92;
        var n = noise[y * N + x];
        var R, G, B, A = 255;
        if (st.noise) {
          R = G = B = n * 255;
        } else if (!inside) {
          R = G = B = 0; A = 0;
        } else {
          var kept = n >= t;
          var edge = st.edge && kept && n < t + w;
          if (st.clip) {
            if (!kept) { R = 214; G = 60; B = 120; }
            else if (edge) { R = 255; G = 200; B = 60; }
            else { R = 255; G = 255; B = 255; }
          } else if (!kept) {
            R = G = B = 0; A = 0;
          } else {
            var u = (y / N);
            R = 226 - 70 * u; G = 120 + 40 * u; B = 70 + 120 * u;
            if (((x >> 4) + (y >> 4)) % 2 === 0) { R -= 12; G -= 12; B -= 12; }
            if (edge) {
              var f = 1 - (n - t) / w;
              var e = (0.35 + 0.65 * f) * (0.4 + glow * 1.6);
              R = Math.min(255, R * (1 - Math.min(1, e)) + 255 * e);
              G = Math.min(255, G * (1 - Math.min(1, e)) + 170 * e);
              B = Math.min(255, B * (1 - Math.min(1, e)) + 40 * e);
            }
          }
        }
        d[k] = R; d[k + 1] = G; d[k + 2] = B; d[k + 3] = A;
      }
      g.putImageData(img, 0, 0);
    }
    function slider(label, min, max, key, hi) {
      var row = el('div', 'wrow');
      row.appendChild(el('span', 'wlab', label));
      var val = el('b', 'wval', st[key]);
      row.appendChild(range(min, max, st[key], function (v) { st[key] = v; val.textContent = v; highlight(hi()); render(); }));
      row.appendChild(val);
      ctl.appendChild(row);
    }
    function toggle(label, key) {
      var b = btn(label, function () {
        st[key] = !st[key];
        b.classList.toggle('on', st[key]);
        highlight(hi());
        render();
      }, st[key] ? 'on' : '');
      ctl.appendChild(b);
    }
    function hi() {
      var l = [];
      if (st.noise) l.push('Noise');
      if (st.clip) { l.push('Threshold'); l.push('Atılan piksel'); }
      if (st.edge) l.push('Emission kenarı');
      if (!l.length) l.push('Threshold');
      return l;
    }
    slider('Erime', 0, 100, 't', function () { return st.clip ? ['Threshold', 'Atılan piksel'] : ['Threshold']; });
    slider('Kenar genişliği', 0, 20, 'w', function () { return ['Emission kenarı']; });
    slider('Kenar parlaklığı', 0, 100, 'glow', function () { return ['Emission kenarı']; });
    toggle('Gürültüyü göster', 'noise');
    toggle('Alpha clipping\'i göster', 'clip');
    toggle('Parlak kenar', 'edge');
    highlight(['Threshold', 'Emission kenarı']);
    render();
  };

  // ------------------------------------------------------------------ Atmosfer mikseri
  W.mixer = function (root) {
    var Wd = 480, Ht = 270;
    var defs = [
      ['Vignette', 'vig', 0, 100], ['Doygunluk', 'sat', -100, 100], ['Kontrast', 'con', -100, 100],
      ['Bloom', 'blm', 0, 100], ['Film tanesi', 'grn', 0, 100]
    ];
    var presets = [
      ['Nötr', { vig: 0, sat: 0, con: 0, blm: 0, grn: 0 }],
      ['Cozy', { vig: 35, sat: 25, con: 10, blm: 45, grn: 15 }],
      ['Hasar', { vig: 80, sat: -55, con: 35, blm: 10, grn: 25 }],
      ['Gerilim', { vig: 90, sat: -65, con: 45, blm: 0, grn: 45 }]
    ];
    var st = { vig: 0, sat: 0, con: 0, blm: 0, grn: 0 };
    var before = false;
    root.innerHTML = '<div class="mx"><div class="mx-view"><canvas width="' + Wd + '" height="' + Ht + '"></canvas></div><div class="mx-ctl"></div></div><div class="wrow mx-pre"></div>';
    var cv = root.querySelector('canvas');
    var g = cv.getContext('2d');
    var ctl = root.querySelector('.mx-ctl');

    // kaynak sahne
    var sc = document.createElement('canvas');
    sc.width = Wd; sc.height = Ht;
    var s = sc.getContext('2d');
    var sky = s.createLinearGradient(0, 0, 0, Ht * 0.7);
    sky.addColorStop(0, '#6d5aa8'); sky.addColorStop(0.55, '#e58a7b'); sky.addColorStop(1, '#ffd29a');
    s.fillStyle = sky; s.fillRect(0, 0, Wd, Ht);
    var sun = s.createRadialGradient(360, 120, 4, 360, 120, 46);
    sun.addColorStop(0, '#ffffff'); sun.addColorStop(0.35, '#fff2b8'); sun.addColorStop(1, 'rgba(255,200,120,0)');
    s.fillStyle = sun; s.beginPath(); s.arc(360, 120, 46, 0, 7); s.fill();
    s.fillStyle = '#5a4a86'; s.beginPath(); s.moveTo(0, 170); s.quadraticCurveTo(120, 110, 240, 165); s.quadraticCurveTo(350, 205, 480, 150); s.lineTo(480, Ht); s.lineTo(0, Ht); s.fill();
    s.fillStyle = '#3f5e4a'; s.beginPath(); s.moveTo(0, 205); s.quadraticCurveTo(160, 175, 300, 210); s.quadraticCurveTo(400, 235, 480, 200); s.lineTo(480, Ht); s.lineTo(0, Ht); s.fill();
    s.fillStyle = '#2b3d34'; s.fillRect(0, 238, Wd, 32);
    // ev
    s.fillStyle = '#6a3f36'; s.fillRect(90, 160, 110, 76);
    s.fillStyle = '#42241f'; s.beginPath(); s.moveTo(80, 162); s.lineTo(145, 118); s.lineTo(210, 162); s.fill();
    s.fillStyle = '#fff1b0'; s.fillRect(110, 182, 28, 26);
    s.fillStyle = '#ffe48a'; s.fillRect(158, 182, 28, 26);
    s.fillStyle = '#2a1a18'; s.fillRect(142, 200, 12, 36);
    // fener ve ağaçlar
    s.fillStyle = '#20281f'; s.fillRect(262, 176, 5, 62);
    s.fillStyle = '#fffbe0'; s.beginPath(); s.arc(264, 172, 9, 0, 7); s.fill();
    [[40, 224, 22], [300, 214, 26], [430, 220, 30]].forEach(function (t) {
      s.fillStyle = '#1f3a2c'; s.beginPath(); s.moveTo(t[0] - t[2], t[1]); s.lineTo(t[0], t[1] - t[2] * 2.2); s.lineTo(t[0] + t[2], t[1]); s.fill();
    });
    var src = s.getImageData(0, 0, Wd, Ht);
    var sd = src.data;
    // parlak alan geçişi + bulanıklık (bir kez hesaplanır)
    var lum = new Float32Array(Wd * Ht);
    var i, x, y;
    for (i = 0; i < lum.length; i++) {
      var l = (0.299 * sd[i * 4] + 0.587 * sd[i * 4 + 1] + 0.114 * sd[i * 4 + 2]) / 255;
      lum[i] = Math.max(0, (l - 0.78) / 0.22);
    }
    function blur(a, rad) {
      var tmp = new Float32Array(a.length), out = new Float32Array(a.length), acc, c;
      for (y = 0; y < Ht; y++) {
        acc = 0; c = 0;
        for (x = -rad; x <= rad; x++) { if (x >= 0 && x < Wd) { acc += a[y * Wd + x]; c++; } }
        for (x = 0; x < Wd; x++) {
          tmp[y * Wd + x] = acc / (2 * rad + 1);
          var a1 = x - rad, a2 = x + rad + 1;
          if (a1 >= 0) acc -= a[y * Wd + a1];
          if (a2 < Wd) acc += a[y * Wd + a2];
        }
      }
      for (x = 0; x < Wd; x++) {
        acc = 0;
        for (y = -rad; y <= rad; y++) { if (y >= 0 && y < Ht) acc += tmp[y * Wd + x]; }
        for (y = 0; y < Ht; y++) {
          out[y * Wd + x] = acc / (2 * rad + 1);
          var b1 = y - rad, b2 = y + rad + 1;
          if (b1 >= 0) acc -= tmp[b1 * Wd + x];
          if (b2 < Ht) acc += tmp[b2 * Wd + x];
        }
      }
      return out;
    }
    var bloomL = blur(blur(blur(lum, 9), 9), 9);
    var rr = rng(11);
    var grain = new Float32Array(Wd * Ht);
    for (i = 0; i < grain.length; i++) grain[i] = rr() * 2 - 1;
    var out = g.createImageData(Wd, Ht);

    function render() {
      if (before) { g.putImageData(src, 0, 0); return; }
      var od = out.data;
      var cf = 1 + st.con / 100 * 0.8;
      var sf = 1 + st.sat / 100;
      var bl = st.blm / 100 * 5.5;
      var gv = st.grn / 100 * 46;
      var vg = st.vig / 100;
      var cx = Wd / 2, cy = Ht / 2, md = Math.sqrt(cx * cx + cy * cy);
      for (y = 0; y < Ht; y++) for (x = 0; x < Wd; x++) {
        var p = y * Wd + x, k = p * 4;
        var r = sd[k], gg = sd[k + 1], b = sd[k + 2];
        r = (r - 128) * cf + 128; gg = (gg - 128) * cf + 128; b = (b - 128) * cf + 128;
        var gray = 0.299 * r + 0.587 * gg + 0.114 * b;
        r = gray + (r - gray) * sf; gg = gray + (gg - gray) * sf; b = gray + (b - gray) * sf;
        var add = bloomL[p] * bl * 255;
        r += add * 1.0; gg += add * 0.92; b += add * 0.78;
        var dd = Math.sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) / md;
        var v = 1 - vg * Math.pow(Math.max(0, (dd - 0.25) / 0.75), 1.6) * 1.25;
        if (v < 0) v = 0;
        var gn = grain[p] * gv;
        od[k] = r * v + gn; od[k + 1] = gg * v + gn; od[k + 2] = b * v + gn; od[k + 3] = 255;
      }
      g.putImageData(out, 0, 0);
    }
    var sliders = {};
    defs.forEach(function (d) {
      var row = el('div', 'wrow mx-row');
      row.appendChild(el('span', 'wlab', d[0]));
      var val = el('b', 'wval', '0');
      var r = range(d[2], d[3], 0, function (v) { st[d[1]] = v; val.textContent = v; render(); });
      row.appendChild(r);
      row.appendChild(val);
      var rb = btn('Sıfırla', function () { st[d[1]] = 0; r.value = 0; val.textContent = 0; render(); }, 'small');
      row.appendChild(rb);
      ctl.appendChild(row);
      sliders[d[1]] = [r, val];
    });
    var pre = root.querySelector('.mx-pre');
    var beforeBtn = btn('Önce / Sonra', function () { before = !before; beforeBtn.classList.toggle('on', before); render(); });
    pre.appendChild(beforeBtn);
    presets.forEach(function (p) {
      pre.appendChild(btn(p[0], function () {
        Object.keys(p[1]).forEach(function (k) { st[k] = p[1][k]; sliders[k][0].value = p[1][k]; sliders[k][1].textContent = p[1][k]; });
        before = false; beforeBtn.classList.remove('on');
        render();
      }));
    });
    render();
  };

  // ------------------------------------------------------------------ URP çizim sırası
  W.urp = function (root) {
    var CORRECT = ['Gölgeler', 'Depth hazırlığı', 'Opak objeler', 'Skybox', 'Saydam objeler', 'Post process', 'Son görüntü'];
    var order = ['Opak objeler', 'Son görüntü', 'Gölgeler', 'Saydam objeler', 'Skybox', 'Post process', 'Depth hazırlığı'];
    var info = ['Depth\'e yazar', 'Depth\'i test eder', 'Arkadan öne karışır', 'Tüm görüntüyü işler'];
    var which = {
      'Depth hazırlığı': [0], 'Opak objeler': [0], 'Skybox': [1], 'Saydam objeler': [1, 2], 'Post process': [3]
    };
    var step = 0, sel = null, dragFrom = -1;
    root.innerHTML = '<div class="up"><ol class="up-list"></ol><div class="up-right"><canvas width="560" height="340"></canvas></div></div>' +
      '<div class="wrow up-act"></div><div class="up-info"></div>';
    var ol = root.querySelector('.up-list');
    var cv = root.querySelector('canvas');
    var g = cv.getContext('2d');
    var act = root.querySelector('.up-act');
    var infoEl = root.querySelector('.up-info');
    var infoEls = info.map(function (t) { var e = el('span', 'uinfo', t); infoEl.appendChild(e); return e; });
    var W_ = cv.width, H_ = cv.height, HOR = 170;

    function objects(c) {
      // opak: kutu, küre, ağaç
      c.fillStyle = '#3d6fd1'; c.fillRect(120, 190, 90, 80);
      c.fillStyle = '#2a4f9c'; c.fillRect(120, 190, 90, 12);
      c.fillStyle = '#e8873a'; c.beginPath(); c.arc(330, 235, 42, 0, 7); c.fill();
      c.fillStyle = '#7a4a22'; c.fillRect(448, 190, 14, 80);
      c.fillStyle = '#2f8f4e'; c.beginPath(); c.arc(455, 170, 38, 0, 7); c.fill();
    }
    function silhouette(c, col) {
      c.fillStyle = col;
      c.fillRect(120, 190, 90, 80);
      c.beginPath(); c.arc(330, 235, 42, 0, 7); c.fill();
      c.fillRect(448, 190, 14, 80);
      c.beginPath(); c.arc(455, 170, 38, 0, 7); c.fill();
    }
    function draw() {
      var c = g;
      c.clearRect(0, 0, W_, H_);
      c.fillStyle = '#e9e7e0'; c.fillRect(0, 0, W_, H_);
      c.fillStyle = '#c9c6bb'; c.font = '20px sans-serif'; c.textAlign = 'center';
      var mask = document.createElement('canvas'); mask.width = W_; mask.height = H_;
      var m = mask.getContext('2d');
      var hasOpaque = false, finalImg = null;
      // zemin her zaman bir "boş sahne" olarak çizilir; katmanlar üstüne gelir
      c.fillStyle = '#8f9a8b'; c.fillRect(0, HOR, W_, H_ - HOR);
      for (var i = 0; i < step; i++) {
        var n = order[i];
        if (n === 'Gölgeler') {
          c.save(); c.fillStyle = 'rgba(20,30,20,0.38)';
          [[165, 272, 62, 12], [335, 276, 54, 11], [455, 272, 40, 9]].forEach(function (e) { c.beginPath(); c.ellipse(e[0], e[1], e[2], e[3], 0, 0, 7); c.fill(); });
          c.restore();
        } else if (n === 'Depth hazırlığı') {
          if (!hasOpaque) silhouette(c, '#5b5f66');
          silhouette(m, '#000');
        } else if (n === 'Opak objeler') {
          objects(c); silhouette(m, '#000'); hasOpaque = true;
        } else if (n === 'Skybox') {
          // depth testi: yalnız objelerin kapatmadığı yerlere
          var sky = document.createElement('canvas'); sky.width = W_; sky.height = HOR;
          var sc = sky.getContext('2d');
          var gr = sc.createLinearGradient(0, 0, 0, HOR); gr.addColorStop(0, '#5aa0e8'); gr.addColorStop(1, '#cfe6fb');
          sc.fillStyle = gr; sc.fillRect(0, 0, W_, HOR);
          sc.fillStyle = '#fff6c2'; sc.beginPath(); sc.arc(70, 50, 26, 0, 7); sc.fill();
          sc.globalCompositeOperation = 'destination-out';
          sc.drawImage(mask, 0, 0, W_, H_, 0, 0, W_, H_);
          c.drawImage(sky, 0, 0);
        } else if (n === 'Saydam objeler') {
          c.fillStyle = 'rgba(120,200,255,0.5)'; c.fillRect(170, 150, 220, 130);
          c.strokeStyle = 'rgba(40,120,200,0.9)'; c.lineWidth = 4; c.strokeRect(170, 150, 220, 130);
        } else if (n === 'Post process') {
          c.save();
          c.globalCompositeOperation = 'multiply'; c.fillStyle = 'rgba(255,170,110,1)'; c.globalAlpha = 0.3; c.fillRect(0, 0, W_, H_);
          c.globalAlpha = 1; c.globalCompositeOperation = 'source-over';
          var vg = c.createRadialGradient(W_ / 2, H_ / 2, H_ * 0.35, W_ / 2, H_ / 2, W_ * 0.62);
          vg.addColorStop(0, 'rgba(0,0,0,0)'); vg.addColorStop(1, 'rgba(0,0,0,0.55)');
          c.fillStyle = vg; c.fillRect(0, 0, W_, H_);
          c.restore();
        } else if (n === 'Son görüntü') {
          finalImg = document.createElement('canvas'); finalImg.width = W_; finalImg.height = H_;
          finalImg.getContext('2d').drawImage(cv, 0, 0);
        }
      }
      if (finalImg) { c.clearRect(0, 0, W_, H_); c.drawImage(finalImg, 0, 0); c.strokeStyle = '#1f9d55'; c.lineWidth = 8; c.strokeRect(4, 4, W_ - 8, H_ - 8); }
    }
    function list() {
      ol.innerHTML = '';
      order.forEach(function (n, i) {
        var li = el('li', 'ucard' + (i < step ? ' done' : '') + (sel === n ? ' sel' : ''), '<i>' + (i + 1) + '</i>' + n);
        li.draggable = true;
        li.addEventListener('dragstart', function (e) { dragFrom = i; e.dataTransfer.effectAllowed = 'move'; try { e.dataTransfer.setData('text/plain', n); } catch (x) {} li.classList.add('drag'); });
        li.addEventListener('dragend', function () { li.classList.remove('drag'); dragFrom = -1; });
        li.addEventListener('dragover', function (e) { e.preventDefault(); li.classList.add('over'); });
        li.addEventListener('dragleave', function () { li.classList.remove('over'); });
        li.addEventListener('drop', function (e) {
          e.preventDefault();
          if (dragFrom < 0 || dragFrom === i) return;
          var it = order.splice(dragFrom, 1)[0];
          order.splice(i, 0, it);
          sel = it;
          refresh();
        });
        li.addEventListener('click', function () { sel = n; refresh(); });
        ol.appendChild(li);
      });
    }
    function refresh() {
      list();
      draw();
      var hl = which[sel] || [];
      infoEls.forEach(function (e, i) { e.classList.toggle('lit', hl.indexOf(i) >= 0); });
    }
    act.appendChild(btn('Sonraki adım', function () { if (step < order.length) step++; refresh(); }));
    act.appendChild(btn('Başa dön', function () { step = 0; refresh(); }));
    act.appendChild(btn('Doğru sırayı göster', function () { order = CORRECT.slice(); step = order.length; refresh(); }));
    refresh();
  };

  // ------------------------------------------------------------------ Teknik kontrol paneli
  W.panel = function (root) {
    var items = ['Sahneler eklendi', 'Temiz açılış testi', 'Windows build', 'Web build', 'UI oran testi', 'Shader testi', 'Ses testi', 'Yedek build'];
    root.innerHTML = '<div class="pn-top"><div class="pn-count"></div><button class="btn" type="button">Tümünü sıfırla</button></div><div class="pn-grid"></div><div class="pn-msg"></div>';
    var grid = root.querySelector('.pn-grid');
    var count = root.querySelector('.pn-count');
    var msg = root.querySelector('.pn-msg');
    var done = items.map(function () { return false; });
    var tiles = items.map(function (t, i) {
      var b = el('button', 'pn-tile', '<i></i>' + t);
      b.type = 'button';
      b.addEventListener('mousedown', function (e) { e.preventDefault(); });
      b.addEventListener('click', function () { done[i] = !done[i]; upd(); });
      grid.appendChild(b);
      return b;
    });
    var reset = root.querySelector('.pn-top .btn');
    reset.addEventListener('mousedown', function (e) { e.preventDefault(); });
    reset.addEventListener('click', function () { done = items.map(function () { return false; }); upd(); });
    function upd() {
      var n = done.filter(Boolean).length;
      count.textContent = 'Hazırlık: ' + n + '/' + items.length;
      tiles.forEach(function (t, i) { t.classList.toggle('on', done[i]); t.firstChild.textContent = done[i] ? '✓' : ''; });
      var left = items.length - n;
      msg.className = 'pn-msg' + (n === items.length ? ' good' : left <= 3 ? ' warn' : '');
      msg.textContent = n === items.length ? 'Build hazır' : left <= 3 ? 'Teslimden önce tamamla' : '';
    }
    upd();
  };

  // ------------------------------------------------------------------ Odada kimler var? (el kaldırma anketi)
  W.room = function (root) {
    var slide = root.closest('.slide');
    var lis = [].slice.call(slide.querySelectorAll('.main li'));
    lis.forEach(function (li) { [].forEach.call(li.querySelectorAll('.rm-badge'), function (x) { x.remove(); }); });
    var qs = lis.map(function (li) { return li.innerHTML; });
    root.innerHTML = '<div class="rm-q"><button class="btn rm-prev" type="button">‹</button><div class="rm-card"></div><button class="btn rm-next" type="button">›</button></div>' +
      '<div class="rm-hand"><button class="btn rm-minus" type="button">−</button><b class="rm-n">0</b><button class="btn rm-plus" type="button">+</button></div>';
    var qi = 0, counts = qs.map(function () { return 0; });
    var card = root.querySelector('.rm-card');
    var nEl = root.querySelector('.rm-n');
    var badges = lis.map(function (li) {
      var b = document.createElement('span');
      b.className = 'rm-badge';
      li.appendChild(b);
      return b;
    });
    [].forEach.call(root.querySelectorAll('button'), function (b) { b.addEventListener('mousedown', function (e) { e.preventDefault(); }); });
    function draw() {
      card.innerHTML = qs[qi];
      nEl.textContent = counts[qi];
      lis.forEach(function (li, i) { li.classList.toggle('rm-cur', i === qi); badges[i].textContent = counts[i]; });
    }
    root.querySelector('.rm-prev').addEventListener('click', function () { qi = Math.max(0, qi - 1); draw(); });
    root.querySelector('.rm-next').addEventListener('click', function () { qi = Math.min(qs.length - 1, qi + 1); draw(); });
    root.querySelector('.rm-plus').addEventListener('click', function () { counts[qi]++; draw(); });
    root.querySelector('.rm-minus').addEventListener('click', function () { counts[qi] = Math.max(0, counts[qi] - 1); draw(); });
    draw();
  };

  // ------------------------------------------------------------------ Rol kartları
  W.roles = function (root) {
    var data = [
      ['Yazılımcı', "Oynanabilir build ve Inspector'dan ayarlanan değerler.", 'Unity, kod editörü ve Git.'],
      ['Game Designer', 'Hedef deneyim, oyun kuralları ve ayar değerleri.', 'Inspector, kısa tasarım notu ve playtest.'],
      ['Görsel Tasarımcı', "Ölçüsü, adı ve import ayarı hazır asset'ler.", '2D/3D üretim araçları ve Unity.'],
      ['Ses Tasarımcısı', 'Eylemleri anlaşılır kılan ses ve müzik dosyaları.', 'Ses editörü, kayıt araçları ve Unity.'],
      ['Producer', 'Güncel görevler, bağımlılıklar ve teslim planı.', 'Görev panosu, Git ve düzenli build.']
    ];
    root.innerHTML = '<div class="ro-cards"></div><div class="ro-panel"><div class="ro-f"><span class="wlab">Çıktısı ne?</span><p></p></div><div class="ro-f"><span class="wlab">Hangi araçlarla çalışır?</span><p></p></div></div>' +
      '<div class="ro-q"><b>Sıradaki rol senden ne bekler?</b><div class="wrow ro-tags"></div></div>';
    var cards = root.querySelector('.ro-cards');
    var ps = root.querySelectorAll('.ro-f p');
    var panel = root.querySelector('.ro-panel');
    var tags = root.querySelector('.ro-tags');
    var seen = {};
    var tagEls = ['Çıktı', 'Bağımlılık', 'Kontrol'].map(function (t) { var s = el('span', 'ptag', t); tags.appendChild(s); return s; });
    panel.style.visibility = 'hidden';
    var bs = data.map(function (d, i) {
      var b = btn(d[0], function () {
        bs.forEach(function (x) { x.classList.remove('on'); });
        b.classList.add('on');
        ps[0].textContent = d[1];
        ps[1].textContent = d[2];
        panel.style.visibility = 'visible';
        seen[i] = true;
        var all = Object.keys(seen).length === data.length;
        tagEls.forEach(function (t, k) { setTimeout(function () { t.classList.toggle('lit', all); }, all ? k * 350 : 0); });
      });
      cards.appendChild(b);
      return b;
    });
  };

  // ------------------------------------------------------------------ Bugünün haritası (piksel dünya haritası)
  // Etiketler build'den gelir (data-steps: [{n, t, go}]). Animasyon tamamen CSS; sıfırlama DOM'u yeniden kurar.
  W.qmap = function (root) {
    var steps = JSON.parse(root.getAttribute('data-steps') || '[]');
    // 12 durağa kadar 4 sütun, fazlası için 5 sütun (3 satır, yılan gibi kıvrılır)
    var COLS = steps.length > 12 ? 5 : 4;
    var X = COLS === 5 ? [200, 540, 880, 1220, 1560] : [270, 660, 1050, 1440], Y = [125, 382, 640];
    var SEG = COLS === 5 ? 340 : 392, TURN = 620, DRAW = 2.7;
    function pos(i) {
      var r = Math.floor(i / COLS), k = i % COLS;
      var c = r === 1 ? COLS - 1 - k : k;
      return [X[c], Y[r]];
    }
    var d = 'M' + pos(0).join(' ');
    var cum = [0];
    for (var i = 0; i < steps.length - 1; i++) {
      var a = pos(i), b = pos(i + 1);
      if (a[1] === b[1]) {
        var dir = b[0] > a[0] ? 1 : -1, s = i % 2 ? -1 : 1;
        d += ' C' + (a[0] + dir * 130) + ' ' + (a[1] - 50 * s) + ' ' + (b[0] - dir * 130) + ' ' + (a[1] + 50 * s) + ' ' + b[0] + ' ' + b[1];
        cum.push(cum[i] + SEG);
      } else {
        var ex = a[0] > 900 ? 1730 : -10;
        d += ' C' + ex + ' ' + a[1] + ' ' + ex + ' ' + b[1] + ' ' + b[0] + ' ' + b[1];
        cum.push(cum[i] + TURN);
      }
    }
    var total = cum[cum.length - 1] || 1;
    function esc(t) { return String(t).replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;'); }
    var html = '<svg class="qsvg" width="1760" height="810" viewBox="0 0 1760 810"><defs><mask id="qmk" maskUnits="userSpaceOnUse" x="0" y="0" width="1760" height="810">' +
      '<path class="qdraw" pathLength="1" d="' + d + '" fill="none" stroke="#fff" stroke-width="40" stroke-linecap="round"/></mask></defs>' +
      '<path class="qroad" d="' + d + '" fill="none" stroke-width="12" stroke-dasharray="22 16" mask="url(#qmk)"/></svg>';
    steps.forEach(function (st, k) {
      var p = pos(k);
      var g = k < Math.round(steps.length / 4) ? 'g1' : k < Math.round(steps.length * 0.6) ? 'g2' : 'g3';
      var delay = (0.05 + DRAW * cum[k] / total).toFixed(2);
      html += '<div class="qn ' + g + (k === steps.length - 1 ? ' qlast' : '') + '" role="link" tabindex="0" data-n="' + st.n + '" data-go="' + st.go + '" style="left:' + p[0] + 'px;top:' + (p[1] - 48) + 'px;--d:' + delay + 's">' +
        (k === 0 ? '<svg class="qhero" viewBox="0 0 8 10" width="48" height="60" shape-rendering="crispEdges"></svg>' : '') +
        '<b class="qt">' + st.n + '</b><span class="ql">' + esc(st.t) + '</span></div>';
    });
    root.innerHTML = '<div class="qm' + (COLS === 5 ? ' c5' : '') + '">' + html + '</div>';
    var qm = root.querySelector('.qm');
    var hold = location.search.match(/[?&]qhold=([\d.]+)/);
    if (hold) { qm.classList.add('hold'); qm.style.setProperty('--qt', hold[1] + 's'); }
    // karakter: 8x10 piksel
    var rows = ['..hhhh..', '.hhhhhh.', '.ssssss.', '.sesses.', '.ssssss.', '..tttt..', 'stttttts', '.tttttt.', '..n..n..', '..n..n..'];
    var pal = { h: '#7a4a2a', s: '#f2b88c', e: '#0f1c52', t: '#2ec4b6', n: '#2b3a8f' };
    var hero = root.querySelector('.qhero');
    if (hero) {
      var rects = '';
      rows.forEach(function (row, y) {
        for (var x = 0; x < 8; x++) if (pal[row[x]]) rects += '<rect x="' + x + '" y="' + y + '" width="1" height="1" fill="' + pal[row[x]] + '"/>';
      });
      hero.innerHTML = rects;
    }
    function go(n) { if (n && window.JAMGO) window.JAMGO(n); }
    [].forEach.call(root.querySelectorAll('.qn'), function (nd) {
      nd.addEventListener('click', function () { go(+nd.getAttribute('data-go')); });
      nd.addEventListener('keydown', function (e) { if (e.key === 'Enter') { e.stopPropagation(); go(+nd.getAttribute('data-go')); } });
    });
  };
})();
