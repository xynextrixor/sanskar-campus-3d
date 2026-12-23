import * as THREE from 'three';
import { BUILDINGS, GAZEBO } from './campusData.js';
import {
  makeFacadePBR,
  makeBrickPBR,
  makeCorrugatedMetalPBR,
  makeSolarRoofTexture,
  makeEmblemTexture,
  makeBlockSignTexture
} from './textures.js';

/**
 * Rich architectural building module with:
 * - Raised dark sandstone plinth foundation
 * - Real 3D projecting floor belt-ledges between every story
 * - Real 3D corner brick pilasters (with bump-mapped brickwork)
 * - Overhanging parapet cornice + dark tar roof membrane + stone coping
 * - Rooftop details (stair bulkheads, AC condenser units, elevated water tanks)
 */
function addArchitecturalBuilding(parent, spec, wallMat, roofMat, parapetMat, trimMat, plinthMat, opts = {}) {
  const {
    floors = 3,
    addRoofDetails = true,
    addBalconies = false,
    balconySide = 'south'
  } = opts;

  const g = new THREE.Group();
  g.position.set(spec.x, 0, spec.z);

  // 1. Raised dark sandstone plinth base hugging the ground
  const plinth = new THREE.Mesh(
    new THREE.BoxGeometry(spec.w + 0.5, 0.85, spec.d + 0.5),
    plinthMat
  );
  plinth.position.y = 0.425;
  plinth.castShadow = true;
  plinth.receiveShadow = true;
  g.add(plinth);

  // 2. Main PBR-textured building mass (glass roughnessMap catches real sky reflections!)
  const body = new THREE.Mesh(new THREE.BoxGeometry(spec.w, spec.h, spec.d), [
    wallMat, wallMat, roofMat, roofMat, wallMat, wallMat
  ]);
  body.position.y = spec.h / 2;
  body.castShadow = true;
  body.receiveShadow = true;
  g.add(body);

  // 3. Real 3D projecting floor slab belt-ledges (creates crisp sunlight/shadow bands!)
  for (let f = 1; f < floors; f++) {
    const ly = (spec.h * f) / floors;
    const ledge = new THREE.Mesh(
      new THREE.BoxGeometry(spec.w + 0.48, 0.28, spec.d + 0.48),
      trimMat
    );
    ledge.position.y = ly;
    ledge.castShadow = true;
    ledge.receiveShadow = true;
    g.add(ledge);
  }

  // 4. Real 3D projecting brick corner pilasters
  const pSize = 0.65;
  for (const sx of [-1, 1]) {
    for (const sz of [-1, 1]) {
      const pilaster = new THREE.Mesh(
        new THREE.BoxGeometry(pSize, spec.h + 0.6, pSize),
        parapetMat
      );
      pilaster.position.set(sx * (spec.w / 2 - 0.1), (spec.h + 0.6) / 2, sz * (spec.d / 2 - 0.1));
      pilaster.castShadow = true;
      g.add(pilaster);
    }
  }

  // 5. Overhanging white cornice + parapet wall + coping cap
  const cornice = new THREE.Mesh(
    new THREE.BoxGeometry(spec.w + 0.9, 0.44, spec.d + 0.9),
    trimMat
  );
  cornice.position.y = spec.h - 0.08;
  cornice.castShadow = true;
  g.add(cornice);

  const pH = 1.05;
  const pT = 0.46;
  const pN = new THREE.Mesh(new THREE.BoxGeometry(spec.w, pH, pT), parapetMat);
  pN.position.set(0, spec.h + pH / 2, -spec.d / 2 + pT / 2);
  pN.castShadow = true;
  g.add(pN);
  const pS = pN.clone();
  pS.position.z = spec.d / 2 - pT / 2;
  g.add(pS);
  const pW = new THREE.Mesh(new THREE.BoxGeometry(pT, pH, spec.d - pT * 2), parapetMat);
  pW.position.set(-spec.w / 2 + pT / 2, spec.h + pH / 2, 0);
  pW.castShadow = true;
  g.add(pW);
  const pE = pW.clone();
  pE.position.x = spec.w / 2 - pT / 2;
  g.add(pE);

  // Subtle rooftop stone coping lip
  const coping = new THREE.Mesh(new THREE.BoxGeometry(spec.w + 0.25, 0.16, pT + 0.22), trimMat);
  coping.position.set(0, spec.h + pH + 0.08, -spec.d / 2 + pT / 2);
  g.add(coping);
  const copingS = coping.clone();
  copingS.position.z = spec.d / 2 - pT / 2;
  g.add(copingS);

  // 6. Optional projecting balconies (Hostel Block realism!)
  if (addBalconies && spec.w >= 14 && spec.d >= 12) {
    const railMat = new THREE.MeshStandardMaterial({ color: 0xe6e2da, roughness: 0.5, metalness: 0.3 });
    for (let f = 1; f < floors; f++) {
      const by = (spec.h * f) / floors;
      const isZ = balconySide === 'south' || balconySide === 'north';
      const sgn = balconySide === 'south' || balconySide === 'east' ? 1 : -1;
      const slabW = isZ ? spec.w - 3.6 : 1.15;
      const slabD = isZ ? 1.15 : spec.d - 3.6;
      const slab = new THREE.Mesh(new THREE.BoxGeometry(slabW, 0.22, slabD), trimMat);
      slab.position.set(
        isZ ? 0 : sgn * (spec.w / 2 + 0.5),
        by,
        isZ ? sgn * (spec.d / 2 + 0.5) : 0
      );
      slab.castShadow = true;
      g.add(slab);

      const rail = new THREE.Mesh(
        new THREE.BoxGeometry(isZ ? slabW : 0.1, 0.85, isZ ? 0.1 : slabD),
        railMat
      );
      rail.position.set(
        isZ ? 0 : sgn * (spec.w / 2 + 1.0),
        by + 0.55,
        isZ ? sgn * (spec.d / 2 + 1.0) : 0
      );
      g.add(rail);
    }
  }

  // 7. Realistic rooftop mechanical units, stair bulkheads & water tanks
  if (addRoofDetails && spec.w >= 12 && spec.d >= 12) {
    const acMat = new THREE.MeshStandardMaterial({ color: 0xd9d7d0, roughness: 0.55, metalness: 0.2 });
    const tankMat = new THREE.MeshStandardMaterial({ color: 0x2f3740, roughness: 0.45, metalness: 0.15 });
    // Stair bulkhead box
    const stair = new THREE.Mesh(new THREE.BoxGeometry(3.8, 2.5, 3.8), trimMat);
    stair.position.set(-spec.w * 0.26, spec.h + 1.25, -spec.d * 0.22);
    stair.castShadow = true;
    g.add(stair);
    const stairCap = new THREE.Mesh(new THREE.BoxGeometry(4.2, 0.22, 4.2), parapetMat);
    stairCap.position.set(-spec.w * 0.26, spec.h + 2.6, -spec.d * 0.22);
    g.add(stairCap);

    // Overhead black water tank
    const tank = new THREE.Mesh(new THREE.CylinderGeometry(0.95, 0.95, 1.65, 12), tankMat);
    tank.position.set(spec.w * 0.28, spec.h + 0.95, spec.d * 0.2);
    tank.castShadow = true;
    g.add(tank);

    // AC condenser cluster
    for (let i = 0; i < 2; i++) {
      const ac = new THREE.Mesh(new THREE.BoxGeometry(1.4, 0.95, 0.9), acMat);
      ac.position.set(spec.w * 0.08 + i * 2.1, spec.h + 0.5, -spec.d * 0.26);
      ac.castShadow = true;
      g.add(ac);
    }
  }

  parent.add(g);
  return g;
}

function addPitchedShed(parent, spec, wallMat, roofMat, doorMat, plinthMat) {
  const g = new THREE.Group();
  g.position.set(spec.x, 0, spec.z);

  const plinth = new THREE.Mesh(new THREE.BoxGeometry(spec.w + 0.4, 0.55, spec.d + 0.4), plinthMat);
  plinth.position.y = 0.275;
  g.add(plinth);

  const baseH = spec.h - 1.5;
  const body = new THREE.Mesh(new THREE.BoxGeometry(spec.w, baseH, spec.d), wallMat);
  body.position.y = baseH / 2;
  body.castShadow = true;
  body.receiveShadow = true;
  g.add(body);

  const ridgeH = 2.1;
  const halfD = spec.d / 2 + 0.65;
  const slopeLen = Math.hypot(halfD, ridgeH);
  const slopeAngle = Math.atan2(ridgeH, halfD);

  for (const side of [-1, 1]) {
    const roof = new THREE.Mesh(new THREE.BoxGeometry(spec.w + 0.8, 0.22, slopeLen), roofMat);
    roof.position.set(0, baseH + ridgeH / 2, side * (halfD / 2));
    roof.rotation.x = side * slopeAngle;
    roof.castShadow = true;
    roof.receiveShadow = true;
    g.add(roof);
  }

  // Steel roll-up doors & high clerestory vents
  const door = new THREE.Mesh(new THREE.BoxGeometry(4.0, 3.2, 0.16), doorMat);
  door.position.set(0, 1.6, spec.d / 2 + 0.05);
  g.add(door);

  parent.add(g);
}

/** Mounted illuminated-style architectural block signboard */
function addMountedSign(parent, x, y, z, w, h, rotY, title, subtitle = '', bg = '#721e21') {
  const sign = new THREE.Mesh(
    new THREE.BoxGeometry(w, h, 0.22),
    [
      new THREE.MeshStandardMaterial({ color: 0x3b2c26, roughness: 0.6 }),
      new THREE.MeshStandardMaterial({ color: 0x3b2c26, roughness: 0.6 }),
      new THREE.MeshStandardMaterial({ color: 0x3b2c26, roughness: 0.6 }),
      new THREE.MeshStandardMaterial({ color: 0x3b2c26, roughness: 0.6 }),
      new THREE.MeshStandardMaterial({ map: makeBlockSignTexture(title, subtitle, bg), roughness: 0.38 }),
      new THREE.MeshStandardMaterial({ color: 0x3b2c26, roughness: 0.6 })
    ]
  );
  sign.position.set(x, y, z);
  sign.rotation.y = rotY;
  sign.castShadow = true;
  parent.add(sign);
}

/** Upgraded detailed Octagonal Gazebo in Central Lawn */
function buildGazebo(parent, creamMat, brickMat, lampBulbs) {
  const g = new THREE.Group();
  g.position.set(GAZEBO.x, 0, GAZEBO.z);

  // Two-step octagonal plinth
  const base1 = new THREE.Mesh(new THREE.CylinderGeometry(GAZEBO.r + 0.9, GAZEBO.r + 1.1, 0.4, 8), creamMat);
  base1.position.y = 0.2;
  base1.receiveShadow = true;
  g.add(base1);

  const deck = new THREE.Mesh(new THREE.CylinderGeometry(GAZEBO.r, GAZEBO.r + 0.25, 0.45, 8), creamMat);
  deck.position.y = 0.62;
  deck.castShadow = true;
  deck.receiveShadow = true;
  g.add(deck);

  const railMat = new THREE.MeshStandardMaterial({ color: 0xf0e9dc, roughness: 0.65 });
  for (let i = 0; i < 8; i++) {
    const ang = (i / 8) * Math.PI * 2;
    const cx = Math.cos(ang) * (GAZEBO.r - 0.55);
    const cz = Math.sin(ang) * (GAZEBO.r - 0.55);
    const col = new THREE.Mesh(new THREE.CylinderGeometry(0.17, 0.22, 3.9, 10), creamMat);
    col.position.set(cx, 2.75, cz);
    col.castShadow = true;
    g.add(col);

    // Railings on 7 of 8 sides (open entrance facing south toward boulevard!)
    if (i !== 2) {
      const nAng = ((i + 1) / 8) * Math.PI * 2;
      const mx = (cx + Math.cos(nAng) * (GAZEBO.r - 0.55)) / 2;
      const mz = (cz + Math.sin(nAng) * (GAZEBO.r - 0.55)) / 2;
      const segLen = Math.hypot(Math.cos(nAng) * (GAZEBO.r - 0.55) - cx, Math.sin(nAng) * (GAZEBO.r - 0.55) - cz);
      const rail = new THREE.Mesh(new THREE.BoxGeometry(segLen, 0.78, 0.14), railMat);
      rail.position.set(mx, 1.32, mz);
      rail.rotation.y = -Math.atan2(Math.sin(nAng) * (GAZEBO.r - 0.55) - cz, Math.cos(nAng) * (GAZEBO.r - 0.55) - cx);
      g.add(rail);
    }
  }

  // Double-tier terracotta roof + gold finial spire
  const roof1 = new THREE.Mesh(new THREE.ConeGeometry(GAZEBO.r + 1.0, 2.3, 8), brickMat);
  roof1.position.y = 5.65;
  roof1.castShadow = true;
  g.add(roof1);

  const roof2 = new THREE.Mesh(new THREE.ConeGeometry(GAZEBO.r * 0.48, 1.6, 8), brickMat);
  roof2.position.y = 6.9;
  roof2.castShadow = true;
  g.add(roof2);

  const spire = new THREE.Mesh(
    new THREE.SphereGeometry(0.32, 10, 10),
    new THREE.MeshStandardMaterial({ color: 0xe6be68, roughness: 0.25, metalness: 0.85 })
  );
  spire.position.y = 7.75;
  g.add(spire);

  // Warm interior hanging lantern
  const lanternMat = new THREE.MeshStandardMaterial({
    color: 0xfff3d0,
    emissive: 0xffc668,
    emissiveIntensity: 0.55
  });
  lampBulbs.push(lanternMat);
  const lantern = new THREE.Mesh(new THREE.SphereGeometry(0.28, 10, 10), lanternMat);
  lantern.position.y = 4.15;
  g.add(lantern);

  parent.add(g);
}

export function buildBuildings(scene, lampBulbs = []) {
  const group = new THREE.Group();
  group.name = 'blueprint-buildings';

  const trimMat = new THREE.MeshStandardMaterial({ color: 0xf4efe6, roughness: 0.72 });
  const roofMat = new THREE.MeshStandardMaterial({ color: 0x8b9096, roughness: 0.94 });
  const plinthMat = new THREE.MeshStandardMaterial({ color: 0x5c534b, roughness: 0.92 });
  const creamMat = new THREE.MeshStandardMaterial({ color: 0xefe5d2, roughness: 0.78 });
  const darkParapet = new THREE.MeshStandardMaterial({ color: 0x535a61, roughness: 0.82 });
  const steelMat = new THREE.MeshStandardMaterial({ color: 0x4b5560, roughness: 0.42, metalness: 0.65 });

  // PBR running-bond terracotta brickwork
  const brickPBR = makeBrickPBR('#93392d', 3, 2);
  const brickMat = new THREE.MeshStandardMaterial({
    map: brickPBR.map,
    bumpMap: brickPBR.bumpMap,
    bumpScale: 0.14,
    roughness: 0.82
  });

  // Corrugated steel roof PBR
  const metalPBR = makeCorrugatedMetalPBR(5, 2);
  const shedRoofMat = new THREE.MeshStandardMaterial({
    map: metalPBR.map,
    bumpMap: metalPBR.bumpMap,
    bumpScale: 0.16,
    roughness: 0.36,
    metalness: 0.62
  });
  const shedWallMat = new THREE.MeshStandardMaterial({ color: 0xe6dfd2, roughness: 0.86 });
  const solarRoofMat = new THREE.MeshStandardMaterial({
    map: makeSolarRoofTexture(2, 1),
    roughness: 0.38,
    metalness: 0.35
  });

  // PBR Multi-story facades (roughnessMap makes glass windows catch real sky reflections!)
  const makeWallMat = (opts) => {
    const pbr = makeFacadePBR(opts);
    return new THREE.MeshStandardMaterial({
      map: pbr.map,
      bumpMap: pbr.bumpMap,
      bumpScale: 0.18,
      roughnessMap: pbr.roughnessMap,
      roughness: 0.95,
      metalness: 0.08
    });
  };

  const scetWallMat = makeWallMat({ floors: 3, bays: 6, repeatX: 2, repeatY: 1, seed: 11 });
  const wingWallMat = makeWallMat({ floors: 3, bays: 4, repeatX: 1, repeatY: 1, seed: 22 });
  const adminWallMat = makeWallMat({ floors: 3, bays: 4, wallColor: '#f5efe2', pierColor: '#8d362c', bandColor: '#9c4034', seed: 33 });
  const pharmacyWallMat = makeWallMat({ floors: 3, bays: 5, wallColor: '#f2ece0', pierColor: '#7b4d3e', bandColor: '#8c5a4a', seed: 44 });
  const hostelWallMat = makeWallMat({ floors: 3, bays: 5, wallColor: '#ece1cd', pierColor: '#a25b3d', bandColor: '#8e4c32', seed: 55 });

  // ---------- 1. CENTRAL LAWN GAZEBO ----------
  buildGazebo(group, creamMat, brickMat, lampBulbs);

  // ---------- 2. ADMINISTRATION & LIBRARY + SCET COMPLEX ----------
  addArchitecturalBuilding(group, BUILDINGS.adminWest, adminWallMat, roofMat, brickMat, trimMat, plinthMat);
  addArchitecturalBuilding(group, BUILDINGS.adminEast, adminWallMat, roofMat, brickMat, trimMat, plinthMat);
  addArchitecturalBuilding(group, BUILDINGS.adminLink, brickMat, roofMat, creamMat, trimMat, plinthMat, { addRoofDetails: false });

  // Reflective curtain atrium glass on Admin front portico
  const atriumGlass = new THREE.Mesh(
    new THREE.BoxGeometry(8.6, 8.8, 0.3),
    new THREE.MeshStandardMaterial({ color: 0x1e3b55, roughness: 0.08, metalness: 0.65 })
  );
  atriumGlass.position.set(BUILDINGS.adminLink.x, 7.6, BUILDINGS.adminLink.z - BUILDINGS.adminLink.d / 2 - 0.1);
  group.add(atriumGlass);

  // Mounted signboard & emblem facing Central Roundabout
  addMountedSign(group, BUILDINGS.adminLink.x, 5.55, 11.4, 11.6, 1.85, Math.PI, 'ADMINISTRATION & LIBRARY', 'Sanskar Educational Group');
  const emblem = new THREE.Mesh(
    new THREE.CircleGeometry(1.75, 32),
    new THREE.MeshStandardMaterial({ map: makeEmblemTexture(), roughness: 0.28 })
  );
  emblem.rotation.y = Math.PI;
  emblem.position.set(BUILDINGS.adminLink.x, 12.6, BUILDINGS.adminLink.z - BUILDINGS.adminLink.d / 2 - 0.24);
  group.add(emblem);

  // Grand colonnade portico porch
  for (const cx of [36.2, 39.4, 42.6, 45.8]) {
    const col = new THREE.Mesh(new THREE.CylinderGeometry(0.32, 0.38, 4.7, 12), creamMat);
    col.position.set(cx, 2.35, 11.0);
    col.castShadow = true;
    group.add(col);
  }
  const porticoCanopy = new THREE.Mesh(new THREE.BoxGeometry(12.6, 0.55, 4.6), trimMat);
  porticoCanopy.position.set(41, 4.85, 11.5);
  porticoCanopy.castShadow = true;
  group.add(porticoCanopy);

  // SCET main multi-wing complex
  addArchitecturalBuilding(group, BUILDINGS.scetWest, scetWallMat, roofMat, brickMat, trimMat, plinthMat);
  addArchitecturalBuilding(group, BUILDINGS.scetEast, scetWallMat, roofMat, brickMat, trimMat, plinthMat);
  addArchitecturalBuilding(group, BUILDINGS.scetSouth, wingWallMat, roofMat, brickMat, trimMat, plinthMat);
  addArchitecturalBuilding(group, BUILDINGS.scetNorthLink, wingWallMat, roofMat, brickMat, trimMat, plinthMat);
  addPitchedShed(group, BUILDINGS.scetRibbedHall, shedWallMat, shedRoofMat, steelMat, plinthMat);

  // SCET Courtyard signboard
  addMountedSign(group, 42, 11.2, 81.8, 12.5, 1.9, Math.PI, 'SCET · ENGINEERING', 'College of Engineering & Technology');

  // Corner turrets with brick texture & white caps
  [
    { x: 14, z: 95 },
    { x: 70, z: 95 },
    { x: 14, z: 14 },
    { x: 69, z: 14 }
  ].forEach((t) => {
    const turret = new THREE.Mesh(new THREE.BoxGeometry(4.6, 16.0, 4.6), brickMat);
    turret.position.set(t.x, 8.0, t.z);
    turret.castShadow = true;
    group.add(turret);
    const band = new THREE.Mesh(new THREE.BoxGeometry(4.95, 1.6, 4.95), creamMat);
    band.position.set(t.x, 14.1, t.z);
    group.add(band);
    const cap = new THREE.Mesh(new THREE.BoxGeometry(5.3, 0.45, 5.3), trimMat);
    cap.position.set(t.x, 16.2, t.z);
    group.add(cap);
  });

  // ---------- 3. PHARMACY & MANAGEMENT BLOCK ----------
  addArchitecturalBuilding(group, BUILDINGS.pharmacy, pharmacyWallMat, roofMat, darkParapet, trimMat, plinthMat);
  const phCanopy = new THREE.Mesh(new THREE.BoxGeometry(11.0, 0.5, 3.8), trimMat);
  phCanopy.position.set(BUILDINGS.pharmacy.x, 4.2, BUILDINGS.pharmacy.z + BUILDINGS.pharmacy.d / 2 + 1.5);
  phCanopy.castShadow = true;
  group.add(phCanopy);
  addMountedSign(
    group,
    BUILDINGS.pharmacy.x,
    5.4,
    BUILDINGS.pharmacy.z + BUILDINGS.pharmacy.d / 2 + 0.16,
    12.0,
    1.75,
    0,
    'PHARMACY & MANAGEMENT',
    'SCOP · Management Studies',
    '#2a4054'
  );

  // ---------- 4. DONUT / HOLLOW COURTYARD BLOCK ----------
  const d = BUILDINGS.donutOuter;
  const dt = d.wingT;
  const offZ = (d.d - dt) / 2;
  const offX = (d.w - dt) / 2;
  addArchitecturalBuilding(group, { x: d.x, z: d.z - offZ, w: d.w, d: dt, h: d.h }, wingWallMat, solarRoofMat, brickMat, trimMat, plinthMat, { addRoofDetails: false });
  addArchitecturalBuilding(group, { x: d.x, z: d.z + offZ, w: d.w, d: dt, h: d.h }, wingWallMat, solarRoofMat, brickMat, trimMat, plinthMat, { addRoofDetails: false });
  addArchitecturalBuilding(group, { x: d.x - offX, z: d.z, w: dt, d: d.d - dt * 2, h: d.h }, wingWallMat, solarRoofMat, brickMat, trimMat, plinthMat, { addRoofDetails: false });
  addArchitecturalBuilding(group, { x: d.x + offX, z: d.z, w: dt, d: d.d - dt * 2, h: d.h }, wingWallMat, solarRoofMat, brickMat, trimMat, plinthMat, { addRoofDetails: false });
  const innerFloor = new THREE.Mesh(
    new THREE.PlaneGeometry(d.w - dt * 2, d.d - dt * 2),
    new THREE.MeshStandardMaterial({ color: 0xc2b9a9, roughness: 0.9 })
  );
  innerFloor.rotation.x = -Math.PI / 2;
  innerFloor.position.set(d.x, 0.08, d.z);
  innerFloor.receiveShadow = true;
  group.add(innerFloor);

  // ---------- 5. HOSTEL BLOCK / STUDENT LIVING (with real balconies!) ----------
  addArchitecturalBuilding(group, BUILDINGS.hostelWest, hostelWallMat, roofMat, brickMat, trimMat, plinthMat, { addBalconies: true, balconySide: 'west' });
  addArchitecturalBuilding(group, BUILDINGS.hostelEast, hostelWallMat, roofMat, brickMat, trimMat, plinthMat, { addBalconies: true, balconySide: 'east' });
  addArchitecturalBuilding(group, BUILDINGS.hostelNorth, hostelWallMat, roofMat, brickMat, trimMat, plinthMat, { addBalconies: true, balconySide: 'north' });
  addArchitecturalBuilding(group, BUILDINGS.hostelMid, hostelWallMat, roofMat, brickMat, trimMat, plinthMat, { addRoofDetails: false });
  addArchitecturalBuilding(group, BUILDINGS.hostelSouth, hostelWallMat, roofMat, brickMat, trimMat, plinthMat, { addBalconies: true, balconySide: 'south' });
  addMountedSign(group, -53, 10.6, 101.8, 10.5, 1.55, Math.PI, 'HOSTEL BLOCK', 'Student Living', '#7a3f28');

  // ---------- 6. STEPPED LONG WEST BUILDING ----------
  addArchitecturalBuilding(group, BUILDINGS.westBlockNorth, wingWallMat, roofMat, darkParapet, trimMat, plinthMat);
  addArchitecturalBuilding(group, BUILDINGS.westBlockMid, wingWallMat, roofMat, darkParapet, trimMat, plinthMat);
  addArchitecturalBuilding(group, BUILDINGS.westBlockSouth, wingWallMat, roofMat, darkParapet, trimMat, plinthMat);

  // ---------- 7. NORTH PARKING SHED, UTILITY HALLS & WORKSHOP/LABS ----------
  addPitchedShed(group, BUILDINGS.parkingShed, shedWallMat, shedRoofMat, steelMat, plinthMat);
  addPitchedShed(group, BUILDINGS.utilityHallA, shedWallMat, shedRoofMat, steelMat, plinthMat);
  addPitchedShed(group, BUILDINGS.utilityHallB, shedWallMat, shedRoofMat, steelMat, plinthMat);
  addArchitecturalBuilding(group, BUILDINGS.workshopLab, creamMat, roofMat, darkParapet, trimMat, plinthMat, { floors: 2, addRoofDetails: false });

  scene.add(group);
  return group;
}
