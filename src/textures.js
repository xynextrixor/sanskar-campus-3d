import * as THREE from 'three';

let MAX_ANISO = 8;
export function setMaxAnisotropy(n) {
  MAX_ANISO = Math.max(1, Math.min(16, n || 8));
}

function makeCanvas(w, h) {
  const c = document.createElement('canvas');
  c.width = w;
  c.height = h;
  return c;
}

function makeTex(canvas, { repeatX = 1, repeatY = 1, srgb = true, clamp = false } = {}) {
  const tex = new THREE.CanvasTexture(canvas);
  tex.wrapS = clamp ? THREE.ClampToEdgeWrapping : THREE.RepeatWrapping;
  tex.wrapT = clamp ? THREE.ClampToEdgeWrapping : THREE.RepeatWrapping;
  tex.repeat.set(repeatX, repeatY);
  if (srgb) tex.colorSpace = THREE.SRGBColorSpace;
  tex.minFilter = THREE.LinearMipmapLinearFilter;
  tex.magFilter = THREE.LinearFilter;
  tex.generateMipmaps = true;
  tex.anisotropy = MAX_ANISO;
  return tex;
}

// Deterministic pseudo-random for crisp repeatable procedural maps
function mulberry32(seed) {
  let a = seed >>> 0;
  return () => {
    a |= 0;
    a = (a + 0x6d2b79f5) | 0;
    let t = Math.imul(a ^ (a >>> 15), 1 | a);
    t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}

/** Main Gate maroon beam sign: "SANSKAR Educational Group" */
export function makeMainGateSignTexture() {
  const c = makeCanvas(1024, 220);
  const ctx = c.getContext('2d');
  const g = ctx.createLinearGradient(0, 0, 0, 220);
  g.addColorStop(0, '#8d2226');
  g.addColorStop(0.5, '#7c1d21');
  g.addColorStop(1, '#5d1417');
  ctx.fillStyle = g;
  ctx.fillRect(0, 0, 1024, 220);

  // Subtle brushed metal/stone sheen
  const rand = mulberry32(42);
  for (let i = 0; i < 1200; i++) {
    ctx.fillStyle = rand() > 0.5 ? 'rgba(255,255,255,0.03)' : 'rgba(0,0,0,0.04)';
    ctx.fillRect(rand() * 1024, rand() * 220, 6, 2);
  }

  ctx.fillStyle = '#e7c175';
  ctx.fillRect(0, 14, 1024, 5);
  ctx.fillRect(0, 201, 1024, 5);

  ctx.fillStyle = '#ffffff';
  ctx.textAlign = 'center';
  ctx.textBaseline = 'middle';
  ctx.font = '800 94px "Segoe UI", Arial, sans-serif';
  ctx.shadowColor = 'rgba(0,0,0,0.45)';
  ctx.shadowBlur = 10;
  ctx.fillText('SANSKAR', 512, 86);

  ctx.shadowBlur = 5;
  ctx.fillStyle = '#f8e6c2';
  ctx.font = '600 42px "Segoe UI", Arial, sans-serif';
  ctx.fillText('Educational Group', 512, 158);

  return makeTex(c, { clamp: true });
}

/** Mounted facade signboard for individual campus blocks */
export function makeBlockSignTexture(title, subtitle = '', bg = '#721e21', accent = '#e8c170') {
  const c = makeCanvas(768, 160);
  const ctx = c.getContext('2d');
  ctx.fillStyle = bg;
  ctx.fillRect(0, 0, 768, 160);

  ctx.strokeStyle = accent;
  ctx.lineWidth = 6;
  ctx.strokeRect(8, 8, 752, 144);

  ctx.fillStyle = '#fbf8f2';
  ctx.textAlign = 'center';
  ctx.textBaseline = 'middle';
  ctx.font = subtitle ? '800 48px "Segoe UI", Arial, sans-serif' : '800 56px "Segoe UI", Arial, sans-serif';
  ctx.shadowColor = 'rgba(0,0,0,0.4)';
  ctx.shadowBlur = 6;
  ctx.fillText(title, 384, subtitle ? 64 : 82);

  if (subtitle) {
    ctx.fillStyle = '#f2deb1';
    ctx.font = '600 28px "Segoe UI", Arial, sans-serif';
    ctx.fillText(subtitle, 384, 118);
  }
  return makeTex(c, { clamp: true });
}

/** Circular blue/orange/gold Sanskar Educational Group Emblem */
export function makeEmblemTexture() {
  const c = makeCanvas(256, 256);
  const ctx = c.getContext('2d');
  ctx.clearRect(0, 0, 256, 256);

  ctx.beginPath();
  ctx.arc(128, 128, 120, 0, Math.PI * 2);
  ctx.fillStyle = '#f7f4ec';
  ctx.fill();

  ctx.lineWidth = 18;
  ctx.strokeStyle = '#184b8c';
  ctx.stroke();

  ctx.beginPath();
  ctx.arc(128, 128, 92, 0, Math.PI * 2);
  ctx.lineWidth = 10;
  ctx.strokeStyle = '#e27b26';
  ctx.stroke();

  ctx.fillStyle = '#184b8c';
  ctx.textAlign = 'center';
  ctx.textBaseline = 'middle';
  ctx.font = '900 62px "Segoe UI", Arial, sans-serif';
  ctx.fillText('SEG', 128, 118);

  ctx.fillStyle = '#8b2124';
  ctx.font = '700 22px "Segoe UI", Arial, sans-serif';
  ctx.fillText('SANSKAR', 128, 166);

  return makeTex(c, { clamp: true });
}

/** Running-bond terracotta brickwork PBR set (HD 512px albedo + bump) */
export function makeBrickPBR(baseHex = '#963b2f', repeatX = 2, repeatY = 2) {
  const S = 512;
  const col = makeCanvas(S, S);
  const bmp = makeCanvas(S, S);
  const ctx = col.getContext('2d');
  const btx = bmp.getContext('2d');
  const rand = mulberry32(101);

  ctx.fillStyle = '#c8bfb2';
  ctx.fillRect(0, 0, S, S);
  btx.fillStyle = '#404040';
  btx.fillRect(0, 0, S, S);

  const baseColor = new THREE.Color(baseHex);
  const rows = 12;
  const cols = 4;
  const rh = S / rows;
  const cw = S / cols;

  for (let r = 0; r < rows; r++) {
    const offset = r % 2 === 0 ? 0 : cw / 2;
    for (let i = -1; i <= cols; i++) {
      const shade = 0.86 + rand() * 0.24;
      const br = baseColor.clone().multiplyScalar(shade);
      ctx.fillStyle = `#${br.getHexString()}`;
      ctx.fillRect(i * cw + offset + 3, r * rh + 3, cw - 6, rh - 6);

      const bv = Math.floor(175 + rand() * 65);
      btx.fillStyle = `rgb(${bv},${bv},${bv})`;
      btx.fillRect(i * cw + offset + 3, r * rh + 3, cw - 6, rh - 6);
    }
  }

  return {
    map: makeTex(col, { repeatX, repeatY, srgb: true }),
    bumpMap: makeTex(bmp, { repeatX, repeatY, srgb: false })
  };
}

/**
 * Institutional multi-story facade PBR set (HD 1024px — crisp mullions, zero pixelation!)
 */
export function makeFacadePBR({
  floors = 3,
  bays = 4,
  wallColor = '#efe5d2',
  pierColor = '#93392d',
  bandColor = '#a14032',
  trimColor = '#f7f4ee',
  repeatX = 1,
  repeatY = 1,
  seed = 7
} = {}) {
  const S = 1024;
  const col = makeCanvas(S, S);
  const bmp = makeCanvas(S, S);
  const rgh = makeCanvas(S, S);
  const ctx = col.getContext('2d');
  const btx = bmp.getContext('2d');
  const rtx = rgh.getContext('2d');
  ctx.scale(2, 2);
  btx.scale(2, 2);
  rtx.scale(2, 2);
  const rand = mulberry32(seed);

  // Stucco base (rough = bright in roughness map, matte)
  ctx.fillStyle = wallColor;
  ctx.fillRect(0, 0, 512, 512);
  btx.fillStyle = '#bcbcbc';
  btx.fillRect(0, 0, 512, 512);
  rtx.fillStyle = '#e0e0e0';
  rtx.fillRect(0, 0, 512, 512);

  // Organic plaster grain & gentle rain streaks
  for (let i = 0; i < 1600; i++) {
    const x = rand() * 512;
    const y = rand() * 512;
    const a = 0.03 + rand() * 0.04;
    ctx.fillStyle = rand() > 0.5 ? `rgba(110,90,68,${a})` : `rgba(255,250,240,${a})`;
    ctx.fillRect(x, y, 4, 4);
    const gv = 165 + Math.floor(rand() * 45);
    btx.fillStyle = `rgb(${gv},${gv},${gv})`;
    btx.fillRect(x, y, 3, 3);
  }

  const floorH = 512 / floors;
  const bayW = 512 / bays;

  // Vertical brick-red piers with mortar lines
  for (let b = 0; b <= bays; b++) {
    const px = b * bayW - 11;
    ctx.fillStyle = pierColor;
    ctx.fillRect(px, 0, 22, 512);
    btx.fillStyle = '#e4e4e4';
    btx.fillRect(px, 0, 22, 512);
    rtx.fillStyle = '#d4d4d4';
    rtx.fillRect(px, 0, 22, 512);

    ctx.fillStyle = 'rgba(255,245,235,0.14)';
    btx.fillStyle = '#8a8a8a';
    for (let y = 0; y < 512; y += 14) {
      ctx.fillRect(px, y, 22, 1.5);
      btx.fillRect(px, y, 22, 1.5);
    }
  }

  for (let f = 0; f < floors; f++) {
    const fy = f * floorH;

    // Gentle ambient occlusion under each floor slab ledge
    const ao = ctx.createLinearGradient(0, fy + 22, 0, fy + 48);
    ao.addColorStop(0, 'rgba(35,24,18,0.28)');
    ao.addColorStop(1, 'rgba(35,24,18,0)');
    ctx.fillStyle = ao;
    ctx.fillRect(0, fy + 22, 512, 26);

    // Terracotta horizontal floor band
    ctx.fillStyle = bandColor;
    ctx.fillRect(0, fy, 512, 16);
    btx.fillStyle = '#f0f0f0';
    btx.fillRect(0, fy, 512, 16);

    // Crisp white cornice lip
    ctx.fillStyle = trimColor;
    ctx.fillRect(0, fy + 16, 512, 6);
    btx.fillStyle = '#ffffff';
    btx.fillRect(0, fy + 16, 512, 6);

    // Window sill band
    ctx.fillStyle = trimColor;
    ctx.fillRect(0, fy + floorH - 22, 512, 6);
    btx.fillStyle = '#e8e8e8';
    btx.fillRect(0, fy + floorH - 22, 512, 6);

    for (let b = 0; b < bays; b++) {
      const wx = b * bayW + 17;
      const ww = bayW - 34;
      const wy = fy + 33;
      const wh = floorH - 64;

      // Deep shadowed recessed reveal around frame
      ctx.fillStyle = 'rgba(28,22,18,0.52)';
      ctx.fillRect(wx - 5, wy - 5, ww + 10, wh + 10);
      btx.fillStyle = '#252525';
      btx.fillRect(wx - 4, wy - 4, ww + 8, wh + 8);

      // Anodized window frame
      ctx.fillStyle = '#383e45';
      ctx.fillRect(wx - 2, wy - 2, ww + 4, wh + 4);

      // Glass gradient (some subtle warm interior curtains/lights varied per window!)
      const gg = ctx.createLinearGradient(wx, wy, wx + ww, wy + wh);
      const lit = rand() > 0.72;
      if (lit) {
        gg.addColorStop(0, '#5a6f82');
        gg.addColorStop(0.55, '#4c463d');
        gg.addColorStop(1, '#2a2621');
      } else {
        gg.addColorStop(0, '#446b8a');
        gg.addColorStop(0.45, '#1e3346');
        gg.addColorStop(1, '#0f1c29');
      }
      ctx.fillStyle = gg;
      ctx.fillRect(wx, wy, ww, wh);

      // Subtle blinds inside top third
      if (rand() > 0.4) {
        ctx.fillStyle = 'rgba(220,210,192,0.16)';
        ctx.fillRect(wx, wy, ww, wh * (0.2 + rand() * 0.25));
      }

      // Glossy low roughness on glass panes so PMREM sky reflects crisply!
      rtx.fillStyle = '#181818';
      rtx.fillRect(wx, wy, ww, wh);

      // Mullions & transom bar
      ctx.fillStyle = '#cfc9be';
      btx.fillStyle = '#909090';
      rtx.fillStyle = '#a0a0a0';
      ctx.fillRect(wx + ww / 2 - 2, wy, 4, wh);
      ctx.fillRect(wx, wy + wh * 0.34, ww, 3.5);
      btx.fillRect(wx + ww / 2 - 2, wy, 4, wh);
      btx.fillRect(wx, wy + wh * 0.34, ww, 3.5);
      rtx.fillRect(wx + ww / 2 - 2, wy, 4, wh);
      rtx.fillRect(wx, wy + wh * 0.34, ww, 3.5);

      // Occasional crisp subtle diagonal glint
      ctx.fillStyle = 'rgba(255,255,255,0.1)';
      ctx.beginPath();
      ctx.moveTo(wx, wy + wh * 0.72);
      ctx.lineTo(wx + ww * 0.56, wy);
      ctx.lineTo(wx + ww * 0.74, wy);
      ctx.lineTo(wx, wy + wh * 0.92);
      ctx.closePath();
      ctx.fill();
    }
  }

  return {
    map: makeTex(col, { repeatX, repeatY, srgb: true }),
    bumpMap: makeTex(bmp, { repeatX, repeatY, srgb: false }),
    roughnessMap: makeTex(rgh, { repeatX, repeatY, srgb: false })
  };
}

/** Realistic organic grass/turf PBR set (HD 512px) */
export function makeGrassTexture(repeatX = 16, repeatY = 16, base = '#588a3f') {
  const c = makeCanvas(512, 512);
  const ctx = c.getContext('2d');
  ctx.scale(2, 2);
  const rand = mulberry32(202);
  ctx.fillStyle = base;
  ctx.fillRect(0, 0, 256, 256);

  // Soft mottled ground patches
  for (let i = 0; i < 45; i++) {
    const x = rand() * 256;
    const y = rand() * 256;
    const r = 18 + rand() * 34;
    const g = ctx.createRadialGradient(x, y, 2, x, y, r);
    g.addColorStop(0, rand() > 0.5 ? 'rgba(134, 178, 84, 0.14)' : 'rgba(42, 72, 28, 0.15)');
    g.addColorStop(1, 'rgba(0,0,0,0)');
    ctx.fillStyle = g;
    ctx.beginPath();
    ctx.arc(x, y, r, 0, Math.PI * 2);
    ctx.fill();
  }

  // Fine grass blade texture
  for (let i = 0; i < 3600; i++) {
    const x = rand() * 256;
    const y = rand() * 256;
    ctx.fillStyle = rand() > 0.48 ? 'rgba(138, 186, 86, 0.24)' : 'rgba(38, 68, 26, 0.24)';
    ctx.fillRect(x, y, 1.5, 4);
  }
  return makeTex(c, { repeatX, repeatY });
}

/** Mowed cricket field turf (HD 1024x2048 — crisp oval & pitch markings!) */
export function makeCricketFieldTexture() {
  const c = makeCanvas(1024, 2048);
  const ctx = c.getContext('2d');
  ctx.scale(2, 2);
  const rand = mulberry32(303);

  const stripes = 20;
  const sh = 1024 / stripes;
  for (let i = 0; i < stripes; i++) {
    ctx.fillStyle = i % 2 === 0 ? '#5c9341' : '#4f8237';
    ctx.fillRect(0, i * sh, 512, sh + 1);
  }

  for (let i = 0; i < 3500; i++) {
    ctx.fillStyle = rand() > 0.5 ? 'rgba(145,195,95,0.11)' : 'rgba(28,56,20,0.13)';
    ctx.fillRect(rand() * 512, rand() * 1024, 2, 3);
  }

  // Outer boundary rope (white oval)
  ctx.strokeStyle = 'rgba(250,250,244,0.92)';
  ctx.lineWidth = 7;
  ctx.beginPath();
  ctx.ellipse(256, 512, 222, 466, 0, 0, Math.PI * 2);
  ctx.stroke();

  // 30-yard inner circle (dashed white)
  ctx.strokeStyle = 'rgba(248,248,240,0.68)';
  ctx.lineWidth = 4;
  ctx.setLineDash([14, 12]);
  ctx.beginPath();
  ctx.ellipse(256, 512, 120, 198, 0, 0, Math.PI * 2);
  ctx.stroke();
  ctx.setLineDash([]);

  // Central rolled clay cricket pitch with soft edges
  const pg = ctx.createLinearGradient(196, 0, 316, 0);
  pg.addColorStop(0, '#ab9875');
  pg.addColorStop(0.5, '#d1bd96');
  pg.addColorStop(1, '#ab9875');
  ctx.fillStyle = pg;
  ctx.fillRect(196, 494, 120, 34);

  // Crease markings
  ctx.strokeStyle = 'rgba(255,255,255,0.85)';
  ctx.lineWidth = 2.5;
  ctx.beginPath();
  ctx.moveTo(212, 496); ctx.lineTo(212, 526);
  ctx.moveTo(300, 496); ctx.lineTo(300, 526);
  ctx.stroke();

  return makeTex(c, { clamp: true });
}

/** Realistic weathered asphalt road PBR (HD 512px albedo + bump) */
export function makeRoadPBR(repeatX = 1, repeatY = 8, tint = '#5e6368') {
  const col = makeCanvas(512, 512);
  const bmp = makeCanvas(512, 512);
  const ctx = col.getContext('2d');
  const btx = bmp.getContext('2d');
  ctx.scale(2, 2);
  btx.scale(2, 2);
  const rand = mulberry32(404);

  ctx.fillStyle = tint;
  ctx.fillRect(0, 0, 256, 256);
  btx.fillStyle = '#808080';
  btx.fillRect(0, 0, 256, 256);

  // Subtle darker tire tracks
  ctx.fillStyle = 'rgba(20,22,25,0.16)';
  ctx.fillRect(46, 0, 40, 256);
  ctx.fillRect(170, 0, 40, 256);

  for (let i = 0; i < 3200; i++) {
    const x = rand() * 256;
    const y = rand() * 256;
    ctx.fillStyle = rand() > 0.5 ? 'rgba(255,255,255,0.08)' : 'rgba(0,0,0,0.1)';
    ctx.fillRect(x, y, 2, 2);
    const v = 90 + Math.floor(rand() * 85);
    btx.fillStyle = `rgb(${v},${v},${v})`;
    btx.fillRect(x, y, 2, 2);
  }

  // Painted center dashed line & shoulder stripes
  ctx.fillStyle = 'rgba(244, 240, 224, 0.78)';
  ctx.fillRect(124, 14, 8, 92);
  ctx.fillRect(124, 142, 8, 92);
  ctx.fillStyle = 'rgba(235, 232, 222, 0.48)';
  ctx.fillRect(10, 0, 5, 256);
  ctx.fillRect(241, 0, 5, 256);

  return {
    map: makeTex(col, { repeatX, repeatY, srgb: true }),
    bumpMap: makeTex(bmp, { repeatX, repeatY, srgb: false })
  };
}

/** Realistic sandstone interlocking pavers PBR (HD 512px) */
export function makePavingPBR(repeatX = 6, repeatY = 6) {
  const col = makeCanvas(512, 512);
  const bmp = makeCanvas(512, 512);
  const ctx = col.getContext('2d');
  const btx = bmp.getContext('2d');
  ctx.scale(2, 2);
  btx.scale(2, 2);
  const rand = mulberry32(505);

  ctx.fillStyle = '#9c9282';
  ctx.fillRect(0, 0, 256, 256);
  btx.fillStyle = '#404040';
  btx.fillRect(0, 0, 256, 256);

  const step = 32;
  for (let y = 0; y < 256; y += step) {
    for (let x = 0; x < 256; x += step) {
      const alt = ((x / step + y / step) % 2 === 0);
      const base = alt ? 204 : 188;
      const j = Math.floor((rand() - 0.5) * 14);
      ctx.fillStyle = `rgb(${base + j}, ${base - 8 + j}, ${base - 22 + j})`;
      ctx.fillRect(x + 2, y + 2, step - 4, step - 4);

      btx.fillStyle = '#d8d8d8';
      btx.fillRect(x + 2, y + 2, step - 4, step - 4);
    }
  }
  return {
    map: makeTex(col, { repeatX, repeatY, srgb: true }),
    bumpMap: makeTex(bmp, { repeatX, repeatY, srgb: false })
  };
}

/** Corrugated steel roof PBR */
export function makeCorrugatedMetalPBR(repeatX = 6, repeatY = 2) {
  const col = makeCanvas(256, 256);
  const bmp = makeCanvas(256, 256);
  const ctx = col.getContext('2d');
  const btx = bmp.getContext('2d');
  for (let x = 0; x < 256; x += 8) {
    ctx.fillStyle = '#c4cbd1';
    ctx.fillRect(x, 0, 4, 256);
    ctx.fillStyle = '#8b949d';
    ctx.fillRect(x + 4, 0, 4, 256);
    btx.fillStyle = '#eeeeee';
    btx.fillRect(x, 0, 4, 256);
    btx.fillStyle = '#404040';
    btx.fillRect(x + 4, 0, 4, 256);
  }
  return {
    map: makeTex(col, { repeatX, repeatY, srgb: true }),
    bumpMap: makeTex(bmp, { repeatX, repeatY, srgb: false })
  };
}

/** Rooftop solar/skylight array texture */
export function makeSolarRoofTexture(repeatX = 2, repeatY = 1) {
  const c = makeCanvas(256, 256);
  const ctx = c.getContext('2d');
  ctx.fillStyle = '#9aa0a6';
  ctx.fillRect(0, 0, 256, 256);

  for (let y = 26; y < 232; y += 38) {
    const sg = ctx.createLinearGradient(0, y, 0, y + 22);
    sg.addColorStop(0, '#1d3752');
    sg.addColorStop(1, '#335980');
    ctx.fillStyle = sg;
    ctx.fillRect(16, y, 224, 22);
    ctx.strokeStyle = '#d3dae0';
    ctx.lineWidth = 2;
    ctx.strokeRect(16, y, 224, 22);
    for (let x = 44; x < 236; x += 28) {
      ctx.beginPath();
      ctx.moveTo(x, y);
      ctx.lineTo(x, y + 22);
      ctx.stroke();
    }
  }
  return makeTex(c, { repeatX, repeatY });
}

/** Highway asphalt PBR */
export function makeHighwayTexture(repeatX = 22, repeatY = 1) {
  const c = makeCanvas(256, 256);
  const ctx = c.getContext('2d');
  const rand = mulberry32(606);
  ctx.fillStyle = '#33383e';
  ctx.fillRect(0, 0, 256, 256);
  for (let i = 0; i < 2200; i++) {
    ctx.fillStyle = rand() > 0.5 ? 'rgba(255,255,255,0.06)' : 'rgba(0,0,0,0.08)';
    ctx.fillRect(rand() * 256, rand() * 256, 2, 2);
  }
  ctx.fillStyle = 'rgba(248, 248, 240, 0.85)';
  ctx.fillRect(0, 12, 256, 5);
  ctx.fillRect(0, 239, 256, 5);
  ctx.fillStyle = 'rgba(248, 248, 240, 0.65)';
  ctx.fillRect(20, 84, 96, 4);
  ctx.fillRect(148, 84, 96, 4);
  ctx.fillRect(20, 168, 96, 4);
  ctx.fillRect(148, 168, 96, 4);
  return makeTex(c, { repeatX, repeatY });
}

/** Soft dark ground contact shadow decal (instant architectural grounding!) */
export function makeSoftShadowTexture() {
  const c = makeCanvas(128, 128);
  const ctx = c.getContext('2d');
  const g = ctx.createRadialGradient(64, 64, 8, 64, 64, 60);
  g.addColorStop(0, 'rgba(12,18,12,0.42)');
  g.addColorStop(0.65, 'rgba(12,18,12,0.18)');
  g.addColorStop(1, 'rgba(12,18,12,0)');
  ctx.fillStyle = g;
  ctx.fillRect(0, 0, 128, 128);
  return makeTex(c, { clamp: true });
}

/** Botanical multi-leaf spray alpha card texture (HD 512px — crisp leaves!) */
export function makeLeafCardTexture() {
  const c = makeCanvas(512, 512);
  const ctx = c.getContext('2d');
  ctx.scale(2, 2);
  const rand = mulberry32(777);
  ctx.clearRect(0, 0, 256, 256);

  // Subtle branching twig base
  ctx.strokeStyle = '#4e3b28';
  ctx.lineWidth = 4;
  ctx.beginPath();
  ctx.moveTo(128, 246);
  ctx.quadraticCurveTo(128, 175, 118, 92);
  ctx.moveTo(126, 175);
  ctx.lineTo(74, 126);
  ctx.moveTo(126, 160);
  ctx.lineTo(182, 116);
  ctx.stroke();

  // Layered rich organic leaves with sunlit tops & deep interior shading
  for (let i = 0; i < 115; i++) {
    const ang = rand() * Math.PI * 2;
    const rad = Math.pow(rand(), 0.65) * 92;
    const x = 128 + Math.cos(ang) * rad;
    const y = 122 + Math.sin(ang) * rad * 0.92;
    const rx = 14 + rand() * 14;
    const ry = 8 + rand() * 8;
    const rot = rand() * Math.PI;

    const shade = Math.floor(0.55 + (1 - rad / 110) * 0.45);
    const r = 42 + Math.floor(rand() * 48) + shade * 10;
    const g = 92 + Math.floor(rand() * 68) + (y < 115 ? 20 : 0);
    const b = 30 + Math.floor(rand() * 28);

    ctx.save();
    ctx.translate(x, y);
    ctx.rotate(rot);
    ctx.fillStyle = `rgb(${r},${g},${b})`;
    ctx.beginPath();
    ctx.ellipse(0, 0, rx, ry, 0, 0, Math.PI * 2);
    ctx.fill();
    ctx.restore();
  }

  return makeTex(c, { clamp: true });
}

/** Realistic feathered Royal Palm frond alpha cutout (HD 256x512!) */
export function makePalmFrondTexture() {
  const c = makeCanvas(256, 512);
  const ctx = c.getContext('2d');
  ctx.scale(2, 2);
  ctx.clearRect(0, 0, 128, 256);

  // Central stem rib
  ctx.strokeStyle = '#6e8c3d';
  ctx.lineWidth = 6;
  ctx.beginPath();
  ctx.moveTo(64, 252);
  ctx.lineTo(64, 16);
  ctx.stroke();

  // Feathered leaflets on both sides
  for (let y = 26; y < 236; y += 9) {
    const t = (y - 26) / 210;
    const span = Math.sin(t * Math.PI) * 56 + 10;
    const g = 108 + Math.floor((1 - t) * 42);
    ctx.strokeStyle = `rgb(48, ${g}, 34)`;
    ctx.lineWidth = 5.5;
    for (const side of [-1, 1]) {
      ctx.beginPath();
      ctx.moveTo(64, y);
      ctx.quadraticCurveTo(64 + side * span * 0.6, y - 6, 64 + side * span, y + 10);
      ctx.stroke();
    }
  }

  return makeTex(c, { clamp: true });
}
