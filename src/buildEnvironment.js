import * as THREE from 'three';
import {
  HIGHWAY,
  ROADS,
  CENTRAL_LAWN,
  SCAP_QUAD,
  PARKING_ZONES
} from './campusData.js';
import {
  makeLeafCardTexture,
  makePalmFrondTexture,
  makeSoftShadowTexture
} from './textures.js';

/**
 * Realistic Mobile-Optimized Campus Environment:
 * - Botanical multi-plane alpha-cutout LEAF-SPRAY shade trees (ZERO blocky balls!)
 * - Feathered pinnate alpha-cutout Royal Palms
 * - Ground contact shadows underneath trees
 * - Colorful flower beds around Roundabouts & Admin entrance
 * - Wood-and-iron benches, curved lamps, parked cars & bikes, animated N.H. 24 traffic w/ headlights
 */
export function buildEnvironment(scene, lampBulbs) {
  const envGroup = new THREE.Group();
  envGroup.name = 'blueprint-environment';
  const dummy = new THREE.Object3D();

  const softShadowTex = makeSoftShadowTexture();
  const shadowGeo = new THREE.PlaneGeometry(1, 1);
  shadowGeo.rotateX(-Math.PI / 2);
  const shadowMat = new THREE.MeshBasicMaterial({
    map: softShadowTex,
    transparent: true,
    depthWrite: false
  });

  // ---------- 1. REALISTIC FEATHERED ROYAL PALMS ----------
  const palmPositions = [];
  for (let x = -66; x <= -18; x += 12) {
    palmPositions.push({ x, z: -8.2, s: 1.0 });
    palmPositions.push({ x, z: 8.2, s: 1.0 });
  }
  for (let x = 18; x <= 78; x += 15) {
    palmPositions.push({ x, z: -8.2, s: 0.96 });
    palmPositions.push({ x, z: 8.2, s: 0.96 });
  }
  palmPositions.push({ x: ROADS.roundabout1.x, z: ROADS.roundabout1.z, s: 1.18 });
  palmPositions.push({ x: ROADS.roundabout2.x, z: ROADS.roundabout2.z, s: 1.28 });

  const trunkGeo = new THREE.CylinderGeometry(0.18, 0.36, 8.4, 8);
  trunkGeo.translate(0, 4.2, 0);
  const palmTrunks = new THREE.InstancedMesh(
    trunkGeo,
    new THREE.MeshStandardMaterial({ color: 0x7e6b56, roughness: 0.96 }),
    palmPositions.length
  );
  palmTrunks.castShadow = true;

  const frondGeo = new THREE.PlaneGeometry(1.7, 4.6);
  frondGeo.translate(0, 2.2, 0);
  const frondMat = new THREE.MeshStandardMaterial({
    map: makePalmFrondTexture(),
    alphaTest: 0.35,
    side: THREE.DoubleSide,
    roughness: 0.78
  });
  const frondsPerPalm = 9;
  const palmFronds = new THREE.InstancedMesh(frondGeo, frondMat, palmPositions.length * frondsPerPalm);
  palmFronds.castShadow = true;

  palmPositions.forEach((p, idx) => {
    dummy.position.set(p.x, 0, p.z);
    dummy.rotation.set(0, idx * 0.7, 0);
    dummy.scale.setScalar(p.s);
    dummy.updateMatrix();
    palmTrunks.setMatrixAt(idx, dummy.matrix);

    const crownY = 8.1 * p.s;
    for (let f = 0; f < frondsPerPalm; f++) {
      dummy.position.set(p.x, crownY, p.z);
      dummy.rotation.order = 'YXZ';
      dummy.rotation.set(1.08 + (f % 3) * 0.16, (f / frondsPerPalm) * Math.PI * 2 + idx * 0.3, 0);
      dummy.scale.setScalar(p.s);
      dummy.updateMatrix();
      palmFronds.setMatrixAt(idx * frondsPerPalm + f, dummy.matrix);
    }
  });
  dummy.rotation.order = 'XYZ';
  envGroup.add(palmTrunks, palmFronds);

  // ---------- 2. REALISTIC BOTANICAL SHADE TREES (Crossed Leaf-Spray Cards!) ----------
  const trees = [];
  const addTree = (x, z, s = 1.0) => trees.push({ x, z, s });
  const lineTrees = (x1, z1, x2, z2, step) => {
    const len = Math.hypot(x2 - x1, z2 - z1);
    const n = Math.max(1, Math.floor(len / step));
    for (let i = 0; i <= n; i++) {
      const t = i / n;
      addTree(
        x1 + (x2 - x1) * t + Math.sin(i * 3.1) * 1.1,
        z1 + (z2 - z1) * t + Math.cos(i * 2.3) * 1.1,
        0.92 + ((i * 7) % 5) * 0.08
      );
    }
  };

  lineTrees(CENTRAL_LAWN.x - 32, CENTRAL_LAWN.z - 21, CENTRAL_LAWN.x + 32, CENTRAL_LAWN.z - 21, 10.5);
  lineTrees(CENTRAL_LAWN.x - 32, CENTRAL_LAWN.z - 20, CENTRAL_LAWN.x - 32, CENTRAL_LAWN.z + 20, 11.5);
  lineTrees(CENTRAL_LAWN.x + 32, CENTRAL_LAWN.z - 20, CENTRAL_LAWN.x + 32, CENTRAL_LAWN.z + 20, 11.5);
  addTree(-56, -24, 1.05);
  addTree(-26, -28, 0.95);
  addTree(-30, -46, 0.92);

  lineTrees(-152, -74, -106, -68, 12);
  lineTrees(-152, -74, -152, 128, 14);
  lineTrees(-104, -56, -104, 10, 11);

  lineTrees(SCAP_QUAD.x - 21, SCAP_QUAD.z - 28, SCAP_QUAD.x + 21, SCAP_QUAD.z - 28, 10.5);
  lineTrees(SCAP_QUAD.x - 21, SCAP_QUAD.z - 26, SCAP_QUAD.x - 21, SCAP_QUAD.z + 24, 11.5);

  lineTrees(100, -46, 150, -44, 10.5);
  lineTrees(148, -42, 148, 92, 11.5);
  lineTrees(102, 14, 148, 14, 11.0);
  lineTrees(102, 92, 148, 92, 10.5);
  lineTrees(100, 18, 100, 44, 11.0);
  lineTrees(100, 66, 100, 92, 11.0);

  addTree(-18, -94, 0.95);
  addTree(6, -98, 1.05);
  addTree(14, -84, 0.9);
  addTree(28, -80, 1.0);
  lineTrees(10, 104, 78, 104, 12.5);
  lineTrees(-88, 148, -18, 148, 13.5);
  addTree(-84, 102, 0.9);

  const stTrunkGeo = new THREE.CylinderGeometry(0.24, 0.48, 4.1, 7);
  stTrunkGeo.translate(0, 2.05, 0);
  const shadeTrunks = new THREE.InstancedMesh(
    stTrunkGeo,
    new THREE.MeshStandardMaterial({ color: 0x5c4634, roughness: 0.96 }),
    trees.length
  );
  shadeTrunks.castShadow = true;

  const treeShadows = new THREE.InstancedMesh(shadowGeo, shadowMat, trees.length);

  // 4 layered intersecting alpha leaf-spray cards per tree crown!
  const cardGeo = new THREE.PlaneGeometry(7.2, 6.4);
  const leafCardMat = new THREE.MeshStandardMaterial({
    map: makeLeafCardTexture(),
    alphaTest: 0.42,
    side: THREE.DoubleSide,
    roughness: 0.85,
    color: 0xffffff
  });
  const cardsPerTree = 5;
  const leafCards = new THREE.InstancedMesh(cardGeo, leafCardMat, trees.length * cardsPerTree);
  leafCards.castShadow = true;
  leafCards.receiveShadow = true;

  const tints = [
    new THREE.Color(0xffffff),
    new THREE.Color(0xebf7df),
    new THREE.Color(0xd5ecd0),
    new THREE.Color(0xf6f0d8)
  ];

  trees.forEach((t, idx) => {
    dummy.position.set(t.x, 0, t.z);
    dummy.rotation.set(0, idx * 1.1, 0);
    dummy.scale.set(t.s, t.s, t.s);
    dummy.updateMatrix();
    shadeTrunks.setMatrixAt(idx, dummy.matrix);

    dummy.position.set(t.x, 0.06, t.z);
    dummy.rotation.set(0, 0, 0);
    dummy.scale.set(7.8 * t.s, 1, 7.8 * t.s);
    dummy.updateMatrix();
    treeShadows.setMatrixAt(idx, dummy.matrix);

    for (let c = 0; c < cardsPerTree; c++) {
      const yaw = (c / cardsPerTree) * Math.PI * 2 + idx * 0.45;
      const tilt = c === cardsPerTree - 1 ? Math.PI / 2 - 0.1 : 0.24;
      const push = c === cardsPerTree - 1 ? 0 : 0.55 * t.s;
      const yOff = c === cardsPerTree - 1 ? 6.1 * t.s : (4.8 + (c % 2) * 0.75) * t.s;
      dummy.position.set(
        t.x + Math.cos(yaw) * push,
        yOff,
        t.z + Math.sin(yaw) * push
      );
      dummy.rotation.order = 'YXZ';
      dummy.rotation.set(tilt, yaw, (c % 3 - 1) * 0.14);
      dummy.scale.setScalar(t.s * (c === cardsPerTree - 1 ? 0.96 : 1.02));
      dummy.updateMatrix();
      const mIdx = idx * cardsPerTree + c;
      leafCards.setMatrixAt(mIdx, dummy.matrix);
      leafCards.setColorAt(mIdx, tints[(idx + c) % tints.length]);
    }
  });
  dummy.rotation.order = 'XYZ';
  leafCards.instanceColor.needsUpdate = true;
  envGroup.add(shadeTrunks, treeShadows, leafCards);

  // ---------- 3. FLOWER BED ACCENTS (Roundabouts & Admin Entrance) ----------
  const flowerGeo = new THREE.DodecahedronGeometry(0.45, 0);
  const flowerMat = new THREE.MeshStandardMaterial({ color: 0xffffff, roughness: 0.82 });
  const flowers = [];
  [ROADS.roundabout1, ROADS.roundabout2].forEach((r) => {
    for (let i = 0; i < 16; i++) {
      const a = (i / 16) * Math.PI * 2;
      flowers.push({ x: r.x + Math.cos(a) * (r.innerR - 1.1), z: r.z + Math.sin(a) * (r.innerR - 1.1), c: i % 3 });
    }
  });
  const flowerColors = [new THREE.Color(0xe85d75), new THREE.Color(0xf2a541), new THREE.Color(0x9e479e)];
  const flowerMesh = new THREE.InstancedMesh(flowerGeo, flowerMat, flowers.length);
  flowers.forEach((f, idx) => {
    dummy.position.set(f.x, 0.42, f.z);
    dummy.rotation.set(0, idx, 0);
    dummy.scale.set(1.2, 0.65, 1.2);
    dummy.updateMatrix();
    flowerMesh.setMatrixAt(idx, dummy.matrix);
    flowerMesh.setColorAt(idx, flowerColors[f.c]);
  });
  flowerMesh.instanceColor.needsUpdate = true;
  envGroup.add(flowerMesh);

  // ---------- 4. CAMPUS STREET LAMPS ----------
  const lamps = [];
  for (let x = -66; x <= 84; x += 24) {
    if (Math.abs(x) < 12) continue;
    lamps.push({ x, z: -6.2 });
    lamps.push({ x, z: 6.2 });
  }
  for (let z = -54; z <= 116; z += 28) {
    if (Math.abs(z) < 14) continue;
    lamps.push({ x: -5.8, z });
    lamps.push({ x: 5.8, z });
  }

  const poleGeo = new THREE.CylinderGeometry(0.07, 0.13, 5.4, 8);
  poleGeo.translate(0, 2.7, 0);
  const poles = new THREE.InstancedMesh(
    poleGeo,
    new THREE.MeshStandardMaterial({ color: 0x262c32, roughness: 0.4, metalness: 0.78 }),
    lamps.length
  );
  const campusLampMat = new THREE.MeshStandardMaterial({
    color: 0xfff5d6,
    emissive: 0xffc668,
    emissiveIntensity: 0.2
  });
  lampBulbs.push(campusLampMat);
  const globes = new THREE.InstancedMesh(new THREE.SphereGeometry(0.26, 10, 10), campusLampMat, lamps.length);

  lamps.forEach((l, idx) => {
    dummy.position.set(l.x, 0, l.z);
    dummy.rotation.set(0, 0, 0);
    dummy.scale.set(1, 1, 1);
    dummy.updateMatrix();
    poles.setMatrixAt(idx, dummy.matrix);
    dummy.position.set(l.x, 5.55, l.z);
    dummy.updateMatrix();
    globes.setMatrixAt(idx, dummy.matrix);
  });
  envGroup.add(poles, globes);

  // ---------- 5. BENCHES (SCET Courtyard & Central Lawn) ----------
  const woodMat = new THREE.MeshStandardMaterial({ color: 0x7c4a2b, roughness: 0.8 });
  const ironBenchMat = new THREE.MeshStandardMaterial({ color: 0x2a2f34, roughness: 0.45, metalness: 0.7 });
  const benchCoords = [
    { x: 34, z: 58, r: Math.PI / 2 },
    { x: 50, z: 58, r: -Math.PI / 2 },
    { x: 34, z: 74, r: Math.PI / 2 },
    { x: 50, z: 74, r: -Math.PI / 2 },
    { x: -34, z: -36, r: Math.PI / 2 },
    { x: -54, z: -36, r: Math.PI / 2 }
  ];
  benchCoords.forEach((b) => {
    const bg = new THREE.Group();
    bg.position.set(b.x, 0, b.z);
    bg.rotation.y = b.r;
    const seat = new THREE.Mesh(new THREE.BoxGeometry(2.2, 0.1, 0.62), woodMat);
    seat.position.y = 0.46;
    seat.castShadow = true;
    bg.add(seat);
    const back = new THREE.Mesh(new THREE.BoxGeometry(2.2, 0.48, 0.08), woodMat);
    back.position.set(0, 0.78, -0.26);
    back.rotation.x = -0.15;
    bg.add(back);
    for (const lx of [-0.9, 0.9]) {
      const leg = new THREE.Mesh(new THREE.BoxGeometry(0.1, 0.46, 0.56), ironBenchMat);
      leg.position.set(lx, 0.23, 0);
      bg.add(leg);
    }
    envGroup.add(bg);
  });

  // ---------- 6. METALLIC CARS & LIVE N.H. 24 TRAFFIC WITH HEADLIGHTS ----------
  const carColors = [0xb92b27, 0x1d4e89, 0xf2f2ef, 0x3b4248, 0xc98a2c, 0x266c4b];
  const wheelGeo = new THREE.CylinderGeometry(0.36, 0.36, 0.26, 10);
  wheelGeo.rotateZ(Math.PI / 2);
  const wheelMat = new THREE.MeshStandardMaterial({ color: 0x181c20, roughness: 0.9 });
  const headlightMat = new THREE.MeshStandardMaterial({ color: 0xffffff, emissive: 0xfff0c0, emissiveIntensity: 0.6 });
  const taillightMat = new THREE.MeshStandardMaterial({ color: 0xff2b2b, emissive: 0xd91818, emissiveIntensity: 0.55 });
  lampBulbs.push(headlightMat);

  const makeCar = (color, isBus = false) => {
    const cg = new THREE.Group();
    const w = isBus ? 2.6 : 1.85;
    const h = isBus ? 2.15 : 0.74;
    const len = isBus ? 8.6 : 4.2;
    const body = new THREE.Mesh(
      new THREE.BoxGeometry(w, h, len),
      new THREE.MeshStandardMaterial({ color, roughness: 0.22, metalness: 0.62 })
    );
    body.position.y = isBus ? 1.4 : 0.64;
    body.castShadow = true;
    cg.add(body);

    if (!isBus) {
      const cabin = new THREE.Mesh(
        new THREE.BoxGeometry(1.62, 0.58, 2.2),
        new THREE.MeshStandardMaterial({ color: 0x182635, roughness: 0.08, metalness: 0.8 })
      );
      cabin.position.set(0, 1.24, -0.1);
      cabin.castShadow = true;
      cg.add(cabin);
    }

    // Headlights & taillights
    for (const sx of [-w * 0.33, w * 0.33]) {
      const hl = new THREE.Mesh(new THREE.BoxGeometry(0.32, 0.16, 0.08), headlightMat);
      hl.position.set(sx, isBus ? 0.72 : 0.68, len / 2 + 0.02);
      cg.add(hl);
      const tl = new THREE.Mesh(new THREE.BoxGeometry(0.34, 0.15, 0.08), taillightMat);
      tl.position.set(sx, isBus ? 0.72 : 0.68, -len / 2 - 0.02);
      cg.add(tl);
    }

    const wz = isBus ? 2.8 : 1.3;
    for (const wx of [-w / 2 + 0.04, w / 2 - 0.04]) {
      for (const zOff of [-wz, wz]) {
        const wheel = new THREE.Mesh(wheelGeo, wheelMat);
        wheel.position.set(wx, 0.36, zOff);
        cg.add(wheel);
      }
    }
    return cg;
  };

  PARKING_ZONES.forEach((zone, zIdx) => {
    const isVert = zone.d > zone.w;
    for (let i = 0; i < zone.cars; i++) {
      const car = makeCar(carColors[(i + zIdx * 2) % carColors.length]);
      const frac = zone.cars > 1 ? i / (zone.cars - 1) - 0.5 : 0;
      if (isVert) {
        car.position.set(zone.x, 0.06, zone.z + frac * (zone.d - 10));
        car.rotation.y = Math.PI / 2;
      } else {
        car.position.set(zone.x + frac * (zone.w - 6), 0.06, zone.z);
        car.rotation.y = 0;
      }
      envGroup.add(car);
    }
  });

  const traffic = new THREE.Group();
  traffic.position.set(HIGHWAY.anchorX, 0.06, HIGHWAY.anchorZ);
  traffic.rotation.y = HIGHWAY.angle;

  const vehicles = [];
  for (let i = 0; i < 12; i++) {
    const dir = i % 2 === 0 ? 1 : -1;
    const isBus = i === 0 || i === 7;
    const v = makeCar(isBus ? 0xeab035 : carColors[(i * 3) % carColors.length], isBus);
    v.rotation.y = dir === 1 ? Math.PI / 2 : -Math.PI / 2;
    const laneZ = dir === 1 ? -14.5 - (i % 3) * 2.0 : 0.5 - (i % 3) * 2.0;
    v.position.set(-180 + (i / 12) * 480, 0, laneZ);
    traffic.add(v);
    vehicles.push({ mesh: v, dir, speed: isBus ? 14 : 20 + (i % 4) * 4 });
  }
  envGroup.add(traffic);

  scene.add(envGroup);

  return {
    update(dt) {
      for (const v of vehicles) {
        v.mesh.position.x += v.dir * v.speed * dt;
        if (v.dir === 1 && v.mesh.position.x > 310) v.mesh.position.x = -190;
        if (v.dir === -1 && v.mesh.position.x < -190) v.mesh.position.x = 310;
      }
    }
  };
}
