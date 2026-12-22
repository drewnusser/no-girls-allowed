// Draws the App Store scenes from the game's own sprites. Most sprites are small (192 px frames), so each one is
// enlarged and its edges re-sharpened to keep the cartoon outlines crisp at App Store sizes.
const ART = '../../Assets/Resources/images/';
const load = src => new Promise((ok, no) => { const i = new Image(); i.onload = () => ok(i); i.onerror = () => no(new Error('missing ' + src)); i.src = ART + src; });

// Moves blurred edge pixels towards the darker or lighter side they sit between.
function sharpen(ctx, w, h, r) {
  const img = ctx.getImageData(0, 0, w, h), s = img.data, n = w * h;
  const pm = new Float32Array(n * 4), out = new Float32Array(n * 4), key = new Float32Array(n);
  for (let i = 0; i < n; i++) {
    const a = s[i*4+3] / 255;
    pm[i*4] = s[i*4] * a; pm[i*4+1] = s[i*4+1] * a; pm[i*4+2] = s[i*4+2] * a; pm[i*4+3] = s[i*4+3];
  }
  const off = []; for (let k = 0; k < 12; k++) { const t = k * Math.PI / 6; off.push([Math.round(Math.cos(t) * r), Math.round(Math.sin(t) * r)]); }
  // Pass 1 sharpens the silhouette (alpha), pass 2 the colours inside it.
  for (const pass of ['alpha', 'luma']) {
    for (let i = 0; i < n; i++) key[i] = pass === 'alpha' ? pm[i*4+3] : pm[i*4] * .3 + pm[i*4+1] * .59 + pm[i*4+2] * .11 + (255 - pm[i*4+3]);
    for (let y = 0; y < h; y++) for (let x = 0; x < w; x++) {
      const i = y * w + x; let lo = i, hi = i;
      for (const [dx, dy] of off) {
        const X = x + dx, Y = y + dy; if (X < 0 || Y < 0 || X >= w || Y >= h) continue;
        const j = Y * w + X; if (key[j] < key[lo]) lo = j; if (key[j] > key[hi]) hi = j;
      }
      const range = key[hi] - key[lo];
      if (range < 14) { for (let c = 0; c < 4; c++) out[i*4+c] = pm[i*4+c]; continue; }
      let t = (key[i] - key[lo]) / range; t = Math.min(1, Math.max(0, (t - .5) * 3.2 + .5));
      for (let c = 0; c < 4; c++) out[i*4+c] = pm[lo*4+c] + (pm[hi*4+c] - pm[lo*4+c]) * t;
    }
    pm.set(out);
  }
  for (let i = 0; i < n; i++) {
    const a = pm[i*4+3] / 255;
    for (let c = 0; c < 3; c++) s[i*4+c] = a > .004 ? pm[i*4+c] / a : 0;
    s[i*4+3] = pm[i*4+3];
  }
  ctx.putImageData(img, 0, 0);
}

// Cuts one frame out of a sheet, trims it, and returns it scaled to the given height (or width).
async function sprite({ src, grid = 1, col = 0, row = 0, h, w, soft = .8 }) {
  const im = await load(src), cw = im.width / grid, ch = im.height / grid;
  const c = document.createElement('canvas'); c.width = cw; c.height = ch;
  const g = c.getContext('2d', { willReadFrequently: true }); g.drawImage(im, -col * cw, -row * ch);
  const d = g.getImageData(0, 0, cw, ch).data; let x0 = cw, y0 = ch, x1 = 0, y1 = 0;
  for (let y = 0; y < ch; y++) for (let x = 0; x < cw; x++) if (d[(y * cw + x) * 4 + 3] > 20) { x0 = Math.min(x0, x); x1 = Math.max(x1, x); y0 = Math.min(y0, y); y1 = Math.max(y1, y); }
  x0 = Math.max(0, x0 - 2); y0 = Math.max(0, y0 - 2); x1 = Math.min(cw - 1, x1 + 2); y1 = Math.min(ch - 1, y1 + 2);
  const sw = x1 - x0 + 1, sh = y1 - y0 + 1, k = h ? h / sh : w / sw;
  const o = document.createElement('canvas'); o.width = Math.round(sw * k); o.height = Math.round(sh * k);
  const og = o.getContext('2d', { willReadFrequently: true }); og.imageSmoothingQuality = 'high';
  og.drawImage(c, x0, y0, sw, sh, 0, 0, o.width, o.height);
  if (k > 1.2) sharpen(og, o.width, o.height, Math.max(1, Math.round(k * soft)));
  return o;
}

// Items: x is the centre; y is the feet (or the centre with mid:true).
async function drawScene(W, H, items, backdrop) {
  const c = document.getElementById('c'); c.width = W; c.height = H;
  const g = c.getContext('2d', { alpha: false }); backdrop(g);
  for (const it of items) {
    if (it.draw) { it.draw(g); continue; }
    const s = await sprite(it);
    if (it.shadow) { g.fillStyle = 'rgba(70,45,10,.28)'; g.beginPath(); g.ellipse(it.x, it.y - 6, Math.min(s.width * .42, it.h * .42), it.shadow, 0, 0, 7); g.fill(); }
    if (it.tree) { g.fillStyle = '#006800'; g.beginPath(); g.ellipse(it.x + s.width / 2 - it.h * .022, it.y - it.h * .583, it.h * .03, it.h * .036, 0, 0, 7); g.fill(); } // the art is cut off flat at the right edge
    g.save(); g.translate(it.x, it.mid ? it.y : it.y - s.height / 2); g.rotate((it.rot || 0) * Math.PI / 180); if (it.flip) g.scale(-1, 1);
    if (it.drop) { g.shadowColor = 'rgba(0,30,0,.45)'; g.shadowBlur = it.drop; g.shadowOffsetY = it.drop * .5; }
    g.drawImage(s, -s.width / 2, -s.height / 2); g.restore();
  }
  document.title = 'done';
}

// The game's sunny backyard, redrawn as shapes so it stays sharp at any size. ground = top of the dirt trail.
function backyard(W, H, ground, u) {
  return g => {
    const sky = g.createLinearGradient(0, 0, 0, ground); sky.addColorStop(0, '#2FC6F5'); sky.addColorStop(.75, '#CFF3FE'); sky.addColorStop(1, '#F2FCFF');
    g.fillStyle = sky; g.fillRect(0, 0, W, H);
    const hill = (cx, top, rx, line) => {
      const p = new Path2D(); p.moveTo(cx - rx, H); p.lineTo(cx - rx, ground);
      p.bezierCurveTo(cx - rx * .55, ground, cx - rx * .45, top, cx, top); p.bezierCurveTo(cx + rx * .45, top, cx + rx * .55, ground, cx + rx, ground); p.lineTo(cx + rx, H); p.closePath();
      const f = g.createLinearGradient(0, top, 0, ground); f.addColorStop(0, '#23934F'); f.addColorStop(1, '#7DD067');
      g.fillStyle = f; g.fill(p); g.strokeStyle = '#5BFF0A'; g.lineWidth = line; g.stroke(p);
    };
    for (const [x, t, r] of [[.12, 500, 1500], [.88, 520, 1500], [.5, 560, 1500], [.31, 400, 1250], [.70, 390, 1250], [-.02, 330, 1100], [1.02, 330, 1100]]) hill(x * W, ground - t * u, r * u, 9 * u);
    const wavy = (y, a, col) => { g.fillStyle = col; g.beginPath(); g.moveTo(0, H); g.lineTo(0, y); for (let x = 0; x <= W; x += 20) g.lineTo(x, y + Math.sin(x / (170 * u)) * a + Math.sin(x / (61 * u)) * a * .5); g.lineTo(W, H); g.fill(); };
    wavy(ground - 60 * u, 7 * u, '#A87B32'); wavy(ground - 48 * u, 7 * u, '#D3A050'); wavy(ground + 150 * u, 8 * u, '#B98A3E'); wavy(ground + 162 * u, 8 * u, '#98E06E');
  };
}

function cloud(x, y, s) {
  return { draw: g => { g.fillStyle = '#fff'; g.beginPath(); for (const [a, b, r] of [[-150, 0, 60], [-80, -45, 75], [10, -70, 90], [95, -35, 72], [160, 0, 55]]) { g.moveTo(x + (a + r) * s, y + b * s); g.arc(x + a * s, y + b * s, r * s, 0, 7); } g.fill(); g.fillRect(x - 150 * s, y - 20 * s, 310 * s, 78 * s); } };
}

function headline(text, x, y, size) {
  return { draw: g => { g.font = `${size}px BradBun`; g.textAlign = 'center'; g.lineJoin = 'round'; g.lineWidth = size * .24; g.strokeStyle = '#111'; g.strokeText(text, x, y); g.fillStyle = '#fff'; g.fillText(text, x, y); } };
}
