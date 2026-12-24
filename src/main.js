import * as THREE from 'three';
import {
  CAMPUS_BOUNDS,
  COLLIDERS,
  LANDMARKS,
  WORLD_LABELS,
  highwayZAtX
} from './campusData.js';
import { buildGroundAndRoads } from './buildGroundAndRoads.js';
import { buildBuildings } from './buildBuildings.js';
import { buildEnvironment } from './buildEnvironment.js';
import { createMinimap } from './minimap.js';
import { setMaxAnisotropy } from './textures.js';
import { GLTFExporter } from 'three/examples/jsm/exporters/GLTFExporter.js';
import { EffectComposer } from 'three/examples/jsm/postprocessing/EffectComposer.js';
import { RenderPass } from 'three/examples/jsm/postprocessing/RenderPass.js';
import { UnrealBloomPass } from 'three/examples/jsm/postprocessing/UnrealBloomPass.js';
import { OutputPass } from 'three/examples/jsm/postprocessing/OutputPass.js';

const canvas = document.getElementById('campus-canvas');
const loaderEl = document.getElementById('loading-screen');
const loaderFill = document.getElementById('loader-fill');
const labelsLayer = document.getElementById('labels-layer');
const locationReadout = document.getElementById('location-readout');
const landmarkBar = document.getElementById('landmark-bar');
const hintPill = document.getElementById('hint-pill');

const btnMode = document.getElementById('btn-mode');
const btnTime = document.getElementById('btn-time');
const btnLabels = document.getElementById('btn-labels');
const btnPlaces = document.getElementById('btn-places');
const btnExport = document.getElementById('btn-export');
const btnJump = document.getElementById('btn-jump');
const btnSprint = document.getElementById('btn-sprint');
const btnUp = document.getElementById('btn-up');
const btnDown = document.getElementById('btn-down');
const minimapWrap = document.getElementById('minimap-wrap');
const titleOverlay = document.getElementById('title-overlay');
const menuExplore = document.getElementById('menu-explore');
const menuAerial = document.getElementById('menu-aerial');
const menuMap = document.getElementById('menu-map');

const isMobile = /Android|iPhone|iPad|iPod|Mobile/i.test(navigator.userAgent) || window.innerWidth < 768;

loaderFill.style.width = '35%';

// ---------- RENDERER ----------
const renderer = new THREE.WebGLRenderer({
  canvas,
  antialias: true,
  powerPreference: 'high-performance'
});
renderer.setPixelRatio(Math.min(window.devicePixelRatio || 1, isMobile ? 2 : 3));
setMaxAnisotropy(renderer.capabilities.getMaxAnisotropy());
renderer.setSize(window.innerWidth, window.innerHeight);
renderer.shadowMap.enabled = true;
renderer.shadowMap.type = THREE.PCFSoftShadowMap;
renderer.toneMapping = THREE.ACESFilmicToneMapping;
renderer.toneMappingExposure = 1.06;

// ---------- SCENE & LIGHTING ----------
const scene = new THREE.Scene();
const fog = new THREE.FogExp2(0xcde2f2, 0.0018);
scene.fog = fog;
scene.background = new THREE.Color(0xc5dff2);

const camera = new THREE.PerspectiveCamera(62, window.innerWidth / window.innerHeight, 0.4, 1200);
camera.rotation.order = 'YXZ';

const hemiLight = new THREE.HemisphereLight(0xdff0ff, 0x627352, 0.92);
scene.add(hemiLight);

const sunLight = new THREE.DirectionalLight(0xfff6e3, 2.0);
sunLight.position.set(-140, 175, 110);
sunLight.castShadow = true;
sunLight.shadow.mapSize.set(isMobile ? 2048 : 4096, isMobile ? 2048 : 4096);
sunLight.shadow.camera.near = 20;
sunLight.shadow.camera.far = 520;
const sBound = 185;
sunLight.shadow.camera.left = -sBound;
sunLight.shadow.camera.right = sBound;
sunLight.shadow.camera.top = sBound;
sunLight.shadow.camera.bottom = -sBound;
sunLight.shadow.bias = -0.00025;
sunLight.shadow.normalBias = 0.03;
scene.add(sunLight);
scene.add(sunLight.target);

// Soft fill rim light from opposite side
const fillLight = new THREE.DirectionalLight(0xaecff2, 0.45);
fillLight.position.set(160, 80, -140);
scene.add(fillLight);

// Sky dome gradient + PMREM environment reflections
const pmrem = new THREE.PMREMGenerator(renderer);
pmrem.compileEquirectangularShader();
let envRT = null;

const skyCanvas = document.createElement('canvas');
skyCanvas.width = 32;
skyCanvas.height = 256;
const skyCtx = skyCanvas.getContext('2d');
const skyTex = new THREE.CanvasTexture(skyCanvas);
skyTex.colorSpace = THREE.SRGBColorSpace;
skyTex.mapping = THREE.EquirectangularReflectionMapping;
const skyMesh = new THREE.Mesh(
  new THREE.SphereGeometry(680, 24, 16),
  new THREE.MeshBasicMaterial({ map: skyTex, side: THREE.BackSide, fog: false })
);
scene.add(skyMesh);

// ---------- POST-PROCESSING (Cinematic Bloom + ACES Output) ----------
const composer = new EffectComposer(renderer);
composer.addPass(new RenderPass(scene, camera));
const bloomPass = new UnrealBloomPass(
  new THREE.Vector2(window.innerWidth, window.innerHeight),
  0.38, // subtle warm bloom strength
  0.55, // radius
  0.80  // threshold so only sky/sun/lights glow
);
composer.addPass(bloomPass);
composer.addPass(new OutputPass());

// Subtle warm glowing sun disc + halo
const sunDisc = new THREE.Mesh(
  new THREE.SphereGeometry(18, 16, 16),
  new THREE.MeshBasicMaterial({ color: 0xfff5d8, fog: false })
);
scene.add(sunDisc);

// Soft feathered drifting cloud puffs overhead
const cloudCanvas = document.createElement('canvas');
cloudCanvas.width = 256;
cloudCanvas.height = 128;
const cCtx = cloudCanvas.getContext('2d');
cCtx.clearRect(0, 0, 256, 128);
[
  [82, 72, 48],
  [128, 58, 56],
  [174, 72, 46],
  [110, 78, 42],
  [152, 76, 40]
].forEach(([cx, cy, r]) => {
  const cg = cCtx.createRadialGradient(cx, cy, 4, cx, cy, r);
  cg.addColorStop(0, 'rgba(255,255,255,0.62)');
  cg.addColorStop(0.55, 'rgba(255,255,255,0.28)');
  cg.addColorStop(1, 'rgba(255,255,255,0)');
  cCtx.fillStyle = cg;
  cCtx.beginPath();
  cCtx.arc(cx, cy, r, 0, Math.PI * 2);
  cCtx.fill();
});
const cloudTex = new THREE.CanvasTexture(cloudCanvas);
cloudTex.colorSpace = THREE.SRGBColorSpace;

const cloudGroup = new THREE.Group();
const cloudMat = new THREE.MeshBasicMaterial({
  map: cloudTex,
  transparent: true,
  opacity: 0.72,
  depthWrite: false,
  side: THREE.DoubleSide,
  fog: true
});
for (let i = 0; i < 16; i++) {
  const puff = new THREE.Mesh(new THREE.PlaneGeometry(110 + (i % 3) * 38, 58 + (i % 2) * 20), cloudMat);
  puff.rotation.x = Math.PI / 2;
  puff.position.set(
    (i % 4 - 1.5) * 190 + ((i * 37) % 60),
    132 + (i % 3) * 20,
    Math.floor(i / 4 - 1.5) * 195 + ((i * 23) % 50)
  );
  puff.rotation.z = (i * 0.4) % 0.8;
  cloudGroup.add(puff);
}
scene.add(cloudGroup);

const lampBulbs = [];

// ---------- TIME OF DAY PRESETS ----------
const TIME_PRESETS = [
  {
    name: 'Morning',
    skyTop: '#4e8ec8',
    skyMid: '#9ac9ea',
    skyHor: '#f4e8d2',
    fog: 0xe6e7de,
    fogDensity: 0.0021,
    sunPos: [160, 95, 120],
    sunColor: 0xffdfb0,
    sunInt: 1.75,
    hemiInt: 0.85,
    bulbInt: 0.25,
    exposure: 1.04
  },
  {
    name: 'Noon',
    skyTop: '#3c82c9',
    skyMid: '#8bc1eb',
    skyHor: '#dbeaf6',
    fog: 0xcde2f2,
    fogDensity: 0.0016,
    sunPos: [-120, 195, 105],
    sunColor: 0xfff8ea,
    sunInt: 2.1,
    hemiInt: 0.96,
    bulbInt: 0.12,
    exposure: 1.06
  },
  {
    name: 'Sunset',
    skyTop: '#212b4f',
    skyMid: '#b55d47',
    skyHor: '#f7c27d',
    fog: 0xdca16d,
    fogDensity: 0.0023,
    sunPos: [-200, 34, 65],
    sunColor: 0xffb86c,
    sunInt: 2.35,
    hemiInt: 0.74,
    bulbInt: 1.6,
    exposure: 1.08
  },
  {
    name: 'Evening',
    skyTop: '#0b1426',
    skyMid: '#182b47',
    skyHor: '#354b6e',
    fog: 0x182538,
    fogDensity: 0.0028,
    sunPos: [120, 110, -110],
    sunColor: 0x8fb4e8,
    sunInt: 0.72,
    hemiInt: 0.42,
    bulbInt: 2.8,
    exposure: 0.92
  }
];
let timeIndex = 2; // Golden-hour Sunset default

function applyTimePreset(idx) {
  const p = TIME_PRESETS[idx];
  const g = skyCtx.createLinearGradient(0, 0, 0, 256);
  g.addColorStop(0, p.skyTop);
  g.addColorStop(0.55, p.skyMid);
  g.addColorStop(1, p.skyHor);
  skyCtx.fillStyle = g;
  skyCtx.fillRect(0, 0, skyCanvas.width, skyCanvas.height);
  skyTex.needsUpdate = true;

  scene.background.setHex(p.fog);
  fog.color.setHex(p.fog);
  fog.density = p.fogDensity;
  sunLight.position.set(...p.sunPos);
  sunLight.color.setHex(p.sunColor);
  sunLight.intensity = p.sunInt;
  sunLight.shadow.normalBias = 0.04;
  hemiLight.intensity = p.hemiInt;
  renderer.toneMappingExposure = p.exposure;
  lampBulbs.forEach((m) => {
    m.emissiveIntensity = p.bulbInt;
  });

  // Update sun disc position & cloud tint
  sunDisc.position.set(p.sunPos[0] * 2.5, p.sunPos[1] * 2.2, p.sunPos[2] * 2.5);
  sunDisc.visible = p.name !== 'Evening';
  cloudMat.color.setHex(p.name === 'Sunset' ? 0xffd2b0 : p.name === 'Evening' ? 0x3b4d6b : 0xffffff);
  cloudMat.opacity = p.name === 'Evening' ? 0.22 : 0.42;

  // Bake real sky reflections into scene.environment (glass, roofs, cars, water!)
  if (envRT) envRT.dispose();
  envRT = pmrem.fromEquirectangular(skyTex);
  scene.environment = envRT.texture;
  scene.environmentIntensity = p.name === 'Evening' ? 0.35 : 0.85;

  btnTime.textContent = p.name;
}
applyTimePreset(timeIndex);

// ---------- BUILD CAMPUS ----------
loaderFill.style.width = '60%';
const groundCtrl = buildGroundAndRoads(scene, lampBulbs);
loaderFill.style.width = '78%';
buildBuildings(scene, lampBulbs);
loaderFill.style.width = '90%';
const envController = buildEnvironment(scene, lampBulbs);
const renderMinimap = createMinimap(document.getElementById('minimap'));

// ---------- FLOATING 3D LABELS ----------
let showLabels = true;
const labelEls = WORLD_LABELS.map((item) => {
  const el = document.createElement('div');
  el.className = item.primary ? 'world-label primary' : 'world-label';
  el.textContent = item.text;
  labelsLayer.appendChild(el);
  return { item, el, vec: new THREE.Vector3(item.x, item.y, item.z) };
});

// ---------- PLAYER / CAMERA STATE ----------
const MODES = ['walk', 'fly', 'map'];
let mode = 'walk';
const player = {
  x: -78,
  y: 1.75,
  z: -120,
  yaw: -0.62, // Facing slightly ESE toward the palm boulevard & SCET!
  pitch: -0.02,
  vy: 0,
  grounded: true,
  sprint: false
};
const EYE_HEIGHT = 1.75;
const PLAYER_RADIUS = 0.7;

function teleportTo(pos, look, targetMode = null) {
  player.x = pos.x;
  player.y = pos.y;
  player.z = pos.z;
  player.vy = 0;

  if (targetMode) setMode(targetMode);

  const dx = look.x - pos.x;
  const dy = look.y - pos.y;
  const dz = look.z - pos.z;
  const horiz = Math.hypot(dx, dz);
  player.yaw = Math.atan2(-dx, -dz);
  player.pitch = THREE.MathUtils.clamp(Math.atan2(dy, Math.max(0.01, horiz)), -1.48, 1.48);
  // Dynamic tight shadow frustum follows player (razor-sharp ~3cm shadows in Walk mode!)
  const sunOffset = TIME_PRESETS[timeIndex].sunPos;
  const targetBound = mode === 'walk' ? 68 : 185;
  if (sunLight.shadow.camera.right !== targetBound) {
    sunLight.shadow.camera.left = -targetBound;
    sunLight.shadow.camera.right = targetBound;
    sunLight.shadow.camera.top = targetBound;
    sunLight.shadow.camera.bottom = -targetBound;
    sunLight.shadow.camera.updateProjectionMatrix();
  }
  const snapX = mode === 'walk' ? Math.round(player.x / 2) * 2 : 0;
  const snapZ = mode === 'walk' ? Math.round(player.z / 2) * 2 : 10;
  sunLight.target.position.set(snapX, 0, snapZ);
  sunLight.position.set(snapX + sunOffset[0], sunOffset[1], snapZ + sunOffset[2]);

  syncCamera();
}

function setMode(nextMode) {
  mode = nextMode;
  btnMode.textContent = mode === 'walk' ? 'Walk' : mode === 'fly' ? 'Fly' : 'Map';
  const aerial = mode === 'fly' || mode === 'map';
  btnJump.classList.toggle('hidden', aerial);
  btnUp.classList.toggle('hidden', !aerial);
  btnDown.classList.toggle('hidden', !aerial);

  if (mode === 'walk') {
    player.y = EYE_HEIGHT;
    player.vy = 0;
    player.grounded = true;
    player.pitch = THREE.MathUtils.clamp(player.pitch, -0.95, 0.95);
  } else if (mode === 'fly' && player.y < 14) {
    player.y = 32;
    player.pitch = -0.35;
  } else if (mode === 'map') {
    player.x = 2;
    player.y = 305;
    player.z = 8;
    player.yaw = 0;
    player.pitch = -1.48;
  }
}

function syncCamera() {
  camera.position.set(player.x, player.y, player.z);
  camera.rotation.set(player.pitch, player.yaw, 0, 'YXZ');
}

// Start in crisp Aerial 3/4 view matching the user's blueprint orientation!
teleportTo(
  { x: -165, y: 145, z: 165 },
  { x: 10, y: 0, z: 10 },
  'fly'
);

// ---------- LANDMARK QUICK-JUMP BAR ----------
LANDMARKS.forEach((lm) => {
  const btn = document.createElement('button');
  btn.className = 'landmark-chip';
  btn.innerHTML = `<strong>${lm.name}</strong><span>${lm.sub}</span>`;
  btn.addEventListener('click', () => {
    teleportTo(lm.pos, lm.look, lm.mode);
    landmarkBar.classList.add('hidden');
    btnPlaces.classList.remove('active');
    hideHint();
  });
  landmarkBar.appendChild(btn);
});

// ---------- HUD BUTTONS ----------
btnMode.addEventListener('click', () => {
  const next = MODES[(MODES.indexOf(mode) + 1) % MODES.length];
  setMode(next);
  hideHint();
});

btnTime.addEventListener('click', () => {
  timeIndex = (timeIndex + 1) % TIME_PRESETS.length;
  applyTimePreset(timeIndex);
});

btnLabels.addEventListener('click', () => {
  showLabels = !showLabels;
  btnLabels.classList.toggle('active', showLabels);
  labelsLayer.style.display = showLabels ? 'block' : 'none';
});

btnPlaces.addEventListener('click', () => {
  const hidden = landmarkBar.classList.toggle('hidden');
  btnPlaces.classList.toggle('active', !hidden);
});

// 1-Click GLB Export for Unity 6 / Blender / Godot
btnExport.addEventListener('click', () => {
  btnExport.textContent = 'Exporting…';
  btnExport.disabled = true;

  // Export only the campus geometry groups (exclude sky dome, clouds, lights & UI)
  const exportRoot = new THREE.Group();
  exportRoot.name = 'SanskarCampus';
  ['ground-and-roads', 'blueprint-buildings', 'blueprint-environment'].forEach((name) => {
    const grp = scene.getObjectByName(name);
    if (grp) exportRoot.add(grp.clone(true));
  });

  const exporter = new GLTFExporter();
  exporter.parse(
    exportRoot,
    (result) => {
      const blob = new Blob([result], { type: 'model/gltf-binary' });
      const url = URL.createObjectURL(blob);
      const a = document.createElement('a');
      a.href = url;
      a.download = 'sanskar-campus.glb';
      a.click();
      setTimeout(() => URL.revokeObjectURL(url), 4000);
      btnExport.textContent = 'GLB ↓';
      btnExport.disabled = false;
    },
    (err) => {
      console.error('GLB export failed:', err);
      btnExport.textContent = 'Error';
      setTimeout(() => {
        btnExport.textContent = 'GLB ↓';
        btnExport.disabled = false;
      }, 2500);
    },
    { binary: true, onlyVisible: true }
  );
});

minimapWrap.addEventListener('click', () => {
  setMode(mode === 'map' ? 'walk' : 'map');
});

// ---------- CINEMATIC MENU STATE ----------
let menuOpen = true;
function openTitleMenu() {
  menuOpen = true;
  titleOverlay.classList.remove('hidden');
  document.body.classList.add('menu-active');
}
function startExperience(targetMode) {
  menuOpen = false;
  titleOverlay.classList.add('hidden');
  document.body.classList.remove('menu-active');
  setMode(targetMode);
  if (targetMode === 'fly') {
    teleportTo({ x: -110, y: 42, z: -135 }, { x: 10, y: 6, z: 25 }, 'fly');
  }
}
menuExplore.addEventListener('click', () => startExperience('walk'));
menuAerial.addEventListener('click', () => startExperience('fly'));
menuMap.addEventListener('click', () => startExperience('map'));

// ---------- INPUT: KEYBOARD ----------
const keys = new Set();
let flyUpPressed = false;
let flyDownPressed = false;

window.addEventListener('keydown', (e) => {
  const k = e.code;
  if (k === 'Escape') {
    if (menuOpen) startExperience(mode);
    else openTitleMenu();
    return;
  }
  if (menuOpen) return;
  keys.add(k);
  if (k === 'Space' && mode === 'walk' && player.grounded) {
    player.vy = 7.4;
    player.grounded = false;
  }
  if (k === 'KeyM') setMode(mode === 'map' ? 'walk' : 'map');
  if (k === 'KeyF') setMode(mode === 'fly' ? 'walk' : 'fly');
  hideHint();
});
window.addEventListener('keyup', (e) => keys.delete(e.code));

// ---------- INPUT: LOOK DRAG (Mouse + Touch) ----------
let lookPointerId = null;
let lastLookX = 0;
let lastLookY = 0;

function hideHint() {
  hintPill.classList.add('hidden');
}

canvas.addEventListener('pointerdown', (e) => {
  if (lookPointerId !== null) return;
  lookPointerId = e.pointerId;
  lastLookX = e.clientX;
  lastLookY = e.clientY;
  hideHint();
});

window.addEventListener('pointermove', (e) => {
  if (e.pointerId !== lookPointerId) return;
  const dx = e.clientX - lastLookX;
  const dy = e.clientY - lastLookY;
  lastLookX = e.clientX;
  lastLookY = e.clientY;

  const sens = mode === 'map' ? 0.0 : 0.0042;
  if (mode === 'map') {
    // Drag pans the top-down satellite map!
    player.x = THREE.MathUtils.clamp(player.x - dx * 0.42, -160, 160);
    player.z = THREE.MathUtils.clamp(player.z - dy * 0.42, -195, 165);
  } else {
    player.yaw -= dx * sens;
    player.pitch = THREE.MathUtils.clamp(player.pitch - dy * sens, -1.45, 1.45);
  }
});

const releaseLook = (e) => {
  if (e.pointerId === lookPointerId) lookPointerId = null;
};
window.addEventListener('pointerup', releaseLook);
window.addEventListener('pointercancel', releaseLook);

// Pinch / wheel zoom for Fly & Map modes
canvas.addEventListener('wheel', (e) => {
  if (mode === 'map' || mode === 'fly') {
    player.y = THREE.MathUtils.clamp(player.y + e.deltaY * 0.08, 6, 380);
  }
}, { passive: true });

// ---------- INPUT: MOBILE VIRTUAL JOYSTICK ----------
const joyZone = document.getElementById('joystick-zone');
const joyKnob = document.getElementById('joystick-knob');
const joyState = { active: false, id: null, x: 0, y: 0, cx: 0, cy: 0 };
const MAX_R = 40;

joyZone.addEventListener('pointerdown', (e) => {
  e.stopPropagation();
  const rect = joyZone.getBoundingClientRect();
  joyState.active = true;
  joyState.id = e.pointerId;
  joyState.cx = rect.left + rect.width / 2;
  joyState.cy = rect.top + rect.height / 2;
  updateJoy(e.clientX, e.clientY);
  hideHint();
});

window.addEventListener('pointermove', (e) => {
  if (!joyState.active || e.pointerId !== joyState.id) return;
  updateJoy(e.clientX, e.clientY);
});

const endJoy = (e) => {
  if (!joyState.active || e.pointerId !== joyState.id) return;
  joyState.active = false;
  joyState.id = null;
  joyState.x = 0;
  joyState.y = 0;
  joyKnob.style.transform = 'translate(0px, 0px)';
};
window.addEventListener('pointerup', endJoy);
window.addEventListener('pointercancel', endJoy);

function updateJoy(px, py) {
  let dx = px - joyState.cx;
  let dy = py - joyState.cy;
  const dist = Math.hypot(dx, dy);
  if (dist > MAX_R) {
    dx = (dx / dist) * MAX_R;
    dy = (dy / dist) * MAX_R;
  }
  joyState.x = dx / MAX_R;
  joyState.y = dy / MAX_R;
  joyKnob.style.transform = `translate(${dx}px, ${dy}px)`;
}

// Action buttons
btnJump.addEventListener('pointerdown', (e) => {
  e.stopPropagation();
  if (mode === 'walk' && player.grounded) {
    player.vy = 7.4;
    player.grounded = false;
  }
});
btnSprint.addEventListener('click', (e) => {
  e.stopPropagation();
  player.sprint = !player.sprint;
  btnSprint.classList.toggle('active', player.sprint);
});
btnUp.addEventListener('pointerdown', (e) => { e.stopPropagation(); flyUpPressed = true; });
btnUp.addEventListener('pointerup', () => { flyUpPressed = false; });
btnUp.addEventListener('pointercancel', () => { flyUpPressed = false; });
btnDown.addEventListener('pointerdown', (e) => { e.stopPropagation(); flyDownPressed = true; });
btnDown.addEventListener('pointerup', () => { flyDownPressed = false; });
btnDown.addEventListener('pointercancel', () => { flyDownPressed = false; });

// ---------- COLLISION RESOLVER (Walk Mode) ----------
function resolveCollisions(nx, nz) {
  let rx = nx;
  let rz = nz;

  // Keep player inside campus compound, while letting them step out to the N.H. 24 Main Gate approach
  rx = THREE.MathUtils.clamp(rx, CAMPUS_BOUNDS.minX, CAMPUS_BOUNDS.maxX);
  const hwZ = highwayZAtX(rx) + 12;
  const nLimit = Math.max(CAMPUS_BOUNDS.minZ, hwZ);
  rz = THREE.MathUtils.clamp(rz, nLimit, CAMPUS_BOUNDS.maxZ);

  for (const box of COLLIDERS) {
    const hw = box.w / 2 + PLAYER_RADIUS;
    const hd = box.d / 2 + PLAYER_RADIUS;
    const dx = rx - box.x;
    const dz = rz - box.z;
    if (Math.abs(dx) < hw && Math.abs(dz) < hd) {
      const pushX = hw - Math.abs(dx);
      const pushZ = hd - Math.abs(dz);
      if (pushX < pushZ) {
        rx += dx >= 0 ? pushX : -pushX;
      } else {
        rz += dz >= 0 ? pushZ : -pushZ;
      }
    }
  }
  return { x: rx, z: rz };
}

function nearestZoneLabel(x, z) {
  if (z < -66 && x < -72) return 'Main Gate · N.H. 24';
  if (z < -68 && x >= -72 && x < 10) return 'Workshop & Labs';
  if (x > 10 && x < 76 && z > 8 && z < 38) return 'Administration & Library';
  if (x > 10 && x < 78 && z >= 38 && z < 100) return 'SCET · Engineering';
  if (x > 46 && x < 84 && z > -52 && z < -8) return 'Pharmacy & Management';
  if (x > 8 && x <= 46 && z > -72 && z < -8) return 'Architecture & Planning';
  if (x > 96 && z > -48 && z < 8) return 'Courtyard Block';
  if (x > 96 && z >= 8) return 'Exhibition Ground';
  if (x > -84 && x < -10 && z > 98) return 'Hostel Block';
  if (x > -88 && x < -10 && z > 8 && z <= 98) return 'Cricket Ground';
  if (x < -98 && z > 18) return 'West Wing';
  if (x > -80 && x < -10 && z < -10 && z > -60) return 'Central Lawn / Gazebo';
  if (Math.hypot(x + 84, z) < 18) return 'Roundabout 1';
  if (Math.hypot(x, z) < 18) return 'Central Roundabout';
  return 'Sanskar Campus';
}

// ---------- UPDATE LOOP ----------
const clock = new THREE.Clock();
let frameCount = 0;

function updateLabels() {
  if (!showLabels) return;
  const w = window.innerWidth;
  const h = window.innerHeight;
  const placed = [];

  // Project and sort primary labels first so important tags win space
  const items = labelEls
    .map((obj) => {
      const projected = obj.vec.clone().project(camera);
      if (projected.z > 1 || projected.z < -1) return null;
      const sx = (projected.x * 0.5 + 0.5) * w;
      const sy = (-projected.y * 0.5 + 0.5) * h;
      if (sx < 16 || sx > w - 16 || sy < 56 || sy > h - 24) return null;
      return { obj, sx, sy };
    })
    .filter(Boolean)
    .sort((a, b) => Number(b.obj.item.primary) - Number(a.obj.item.primary));

  const visibleSet = new Set();
  for (const entry of items) {
    let { sx, sy } = entry;
    const estW = entry.obj.item.text.length * 6.2 + 22;
    const estH = 26;

    // Gentle vertical dodge if overlapping an already-placed pill
    let blocked = false;
    for (const p of placed) {
      if (Math.abs(sx - p.x) < (estW + p.w) * 0.48 && Math.abs(sy - p.y) < estH) {
        if (!entry.obj.item.primary) {
          sy = p.y - estH;
          if (Math.abs(sy - p.y) < estH - 1 || sy < 64) {
            blocked = true;
            break;
          }
        } else {
          sy = p.y - estH;
        }
      }
    }
    if (blocked) continue;

    // Clamp cleanly inside viewport horizontally
    sx = THREE.MathUtils.clamp(sx, estW / 2 + 8, w - estW / 2 - 8);
    placed.push({ x: sx, y: sy, w: estW });
    visibleSet.add(entry.obj);
    entry.obj.el.style.opacity = '1';
    entry.obj.el.style.left = `${sx}px`;
    entry.obj.el.style.top = `${sy}px`;
  }

  for (const obj of labelEls) {
    if (!visibleSet.has(obj)) obj.el.style.opacity = '0';
  }
}

function tick() {
  requestAnimationFrame(tick);
  const dt = Math.min(clock.getDelta(), 0.05);

  // Movement inputs
  let moveF = 0;
  let moveR = 0;
  if (keys.has('KeyW') || keys.has('ArrowUp')) moveF += 1;
  if (keys.has('KeyS') || keys.has('ArrowDown')) moveF -= 1;
  if (keys.has('KeyD') || keys.has('ArrowRight')) moveR += 1;
  if (keys.has('KeyA') || keys.has('ArrowLeft')) moveR -= 1;

  if (joyState.active) {
    moveF -= joyState.y;
    moveR += joyState.x;
  }

  const sprinting = player.sprint || keys.has('ShiftLeft') || keys.has('ShiftRight');

  if (mode === 'walk') {
    const speed = sprinting ? 19 : 10.5;
    const sin = Math.sin(player.yaw);
    const cos = Math.cos(player.yaw);
    const dx = (-sin * moveF + cos * moveR) * speed * dt;
    const dz = (-cos * moveF - sin * moveR) * speed * dt;
    const resolved = resolveCollisions(player.x + dx, player.z + dz);
    player.x = resolved.x;
    player.z = resolved.z;

    // Gravity & jumping
    player.vy -= 19.5 * dt;
    player.y += player.vy * dt;
    if (player.y <= EYE_HEIGHT) {
      player.y = EYE_HEIGHT;
      player.vy = 0;
      player.grounded = true;
    }
  } else if (mode === 'fly') {
    const speed = sprinting ? 78 : 42;
    const sin = Math.sin(player.yaw);
    const cos = Math.cos(player.yaw);
    player.x = THREE.MathUtils.clamp(player.x + (-sin * moveF + cos * moveR) * speed * dt, -260, 260);
    player.z = THREE.MathUtils.clamp(player.z + (-cos * moveF - sin * moveR) * speed * dt, -280, 260);
    if (keys.has('KeyE') || keys.has('Space') || flyUpPressed) player.y += speed * 0.7 * dt;
    if (keys.has('KeyQ') || flyDownPressed) player.y -= speed * 0.7 * dt;
    player.y = THREE.MathUtils.clamp(player.y, 4, 340);
  } else {
    // Top-down satellite map pan
    const speed = 110;
    player.x = THREE.MathUtils.clamp(player.x + moveR * speed * dt, -180, 180);
    player.z = THREE.MathUtils.clamp(player.z - moveF * speed * dt, -210, 180);
    if (keys.has('KeyE') || flyUpPressed) player.y = Math.min(380, player.y + 120 * dt);
    if (keys.has('KeyQ') || flyDownPressed) player.y = Math.max(85, player.y - 120 * dt);
  }

  // Dynamic tight shadow frustum follows player (razor-sharp ~3cm shadows in Walk mode!)
  const sunOffset = TIME_PRESETS[timeIndex].sunPos;
  const targetBound = mode === 'walk' ? 68 : 185;
  if (sunLight.shadow.camera.right !== targetBound) {
    sunLight.shadow.camera.left = -targetBound;
    sunLight.shadow.camera.right = targetBound;
    sunLight.shadow.camera.top = targetBound;
    sunLight.shadow.camera.bottom = -targetBound;
    sunLight.shadow.camera.updateProjectionMatrix();
  }
  const snapX = mode === 'walk' ? Math.round(player.x / 2) * 2 : 0;
  const snapZ = mode === 'walk' ? Math.round(player.z / 2) * 2 : 10;
  sunLight.target.position.set(snapX, 0, snapZ);
  sunLight.position.set(snapX + sunOffset[0], sunOffset[1], snapZ + sunOffset[2]);

  if (menuOpen) {
    // Gentle cinematic camera breathing on the live 3D title screen
    const t = clock.elapsedTime;
    camera.position.set(
      player.x + Math.sin(t * 0.18) * 2.4,
      player.y + 1.8 + Math.sin(t * 0.25) * 0.35,
      player.z + Math.cos(t * 0.18) * 1.4
    );
    camera.rotation.y = player.yaw + Math.sin(t * 0.14) * 0.04;
    camera.rotation.x = player.pitch + 0.03;
  } else {
    syncCamera();
  }
  envController.update(dt);
  groundCtrl.updateFountain(clock.elapsedTime);
  cloudGroup.position.x = (cloudGroup.position.x + dt * 2.2) % 300;
  composer.render();
  updateLabels();

  if (frameCount % 2 === 0) {
    renderMinimap(player.x, player.z, player.yaw);
    locationReadout.textContent =
      mode === 'map'
        ? 'Top-Down Blueprint'
        : mode === 'fly' && player.y > 45
          ? 'Aerial Overview'
          : nearestZoneLabel(player.x, player.z);
  }
  frameCount++;
}

// ---------- RESIZE ----------
window.addEventListener('resize', () => {
  camera.aspect = window.innerWidth / window.innerHeight;
  camera.updateProjectionMatrix();
  renderer.setSize(window.innerWidth, window.innerHeight);
  composer.setSize(window.innerWidth, window.innerHeight);
});

// Hide splash cleanly after first frame
loaderFill.style.width = '100%';
requestAnimationFrame(() => {
  tick();
  setTimeout(() => loaderEl.classList.add('fade-out'), 260);
});
