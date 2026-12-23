import * as THREE from 'three';
import {
  HIGHWAY,
  ROADS,
  CENTRAL_LAWN,
  SPORTS_GROUND,
  AMPHITHEATER,
  SCAP_QUAD,
  EXHIBITION_GROUND,
  SCET_COURTYARD,
  PARKING_ZONES,
  highwayZAtX
} from './campusData.js';
import {
  makeGrassTexture,
  makeCricketFieldTexture,
  makeRoadPBR,
  makePavingPBR,
  makeHighwayTexture,
  makeMainGateSignTexture,
  makeEmblemTexture,
  makeBrickPBR
} from './textures.js';

function addRoadSegment(parent, x1, z1, x2, z2, width, y, mat) {
  const dx = x2 - x1;
  const dz = z2 - z1;
  const len = Math.hypot(dx, dz);
  const holder = new THREE.Group();
  holder.position.set((x1 + x2) / 2, y, (z1 + z2) / 2);
  holder.rotation.y = Math.atan2(dx, dz);

  const mesh = new THREE.Mesh(new THREE.PlaneGeometry(width, len), mat);
  mesh.rotation.x = -Math.PI / 2;
  mesh.receiveShadow = true;
  holder.add(mesh);

  parent.add(holder);
  return holder;
}

function addCurbStrip(parent, x1, z1, x2, z2, width, y, mat) {
  const dx = x2 - x1;
  const dz = z2 - z1;
  const len = Math.hypot(dx, dz);
  const holder = new THREE.Group();
  holder.position.set((x1 + x2) / 2, y, (z1 + z2) / 2);
  holder.rotation.y = Math.atan2(dx, dz);

  const mesh = new THREE.Mesh(new THREE.BoxGeometry(width, 0.24, len), mat);
  mesh.receiveShadow = true;
  mesh.castShadow = true;
  holder.add(mesh);
  parent.add(holder);
}

function addCrosswalk(parent, x, z, width, rotY = 0) {
  const g = new THREE.Group();
  g.position.set(x, 0.088, z);
  g.rotation.y = rotY;
  const mat = new THREE.MeshBasicMaterial({ color: 0xf4f2eb });
  for (let i = -3; i <= 3; i++) {
    const stripe = new THREE.Mesh(new THREE.PlaneGeometry(0.58, 2.8), mat);
    stripe.rotation.x = -Math.PI / 2;
    stripe.position.x = i * (width / 7.5);
    g.add(stripe);
  }
  parent.add(g);
}

/** Signature asymmetrical maroon/brick-red Sanskar Main Gate portal arch */
function buildMainGate(parent, lampBulbs) {
  const gateGroup = new THREE.Group();
  gateGroup.position.set(ROADS.gateCenter.x, 0, ROADS.gateCenter.z);
  gateGroup.rotation.y = HIGHWAY.angle;

  const brickPBR = makeBrickPBR('#7d1e22', 2, 2);
  const maroonMat = new THREE.MeshStandardMaterial({
    map: brickPBR.map,
    bumpMap: brickPBR.bumpMap,
    bumpScale: 0.14,
    roughness: 0.72
  });
  const creamMat = new THREE.MeshStandardMaterial({ color: 0xefe5d4, roughness: 0.75 });
  const ironMat = new THREE.MeshStandardMaterial({ color: 0x1e2226, roughness: 0.35, metalness: 0.8 });
  const goldMat = new THREE.MeshStandardMaterial({ color: 0xe7c175, roughness: 0.24, metalness: 0.88 });
  const glassMat = new THREE.MeshStandardMaterial({ color: 0x203c55, roughness: 0.1, metalness: 0.7 });

  const rightPier = new THREE.Mesh(new THREE.BoxGeometry(3.0, 8.6, 2.2), maroonMat);
  rightPier.position.set(9.2, 4.3, 0);
  rightPier.castShadow = true;
  gateGroup.add(rightPier);

  const pierShape = new THREE.Shape();
  pierShape.moveTo(-2.0, 0);
  pierShape.lineTo(2.0, 0);
  pierShape.lineTo(2.0, 8.6);
  pierShape.lineTo(-2.0, 8.6);
  pierShape.closePath();
  [2.1, 4.4, 6.7].forEach((cy) => {
    const hole = new THREE.Path();
    hole.absarc(-0.1, cy, 0.72, 0, Math.PI * 2, true);
    pierShape.holes.push(hole);
  });
  const leftPierGeo = new THREE.ExtrudeGeometry(pierShape, { depth: 2.0, bevelEnabled: false, curveSegments: 16 });
  leftPierGeo.translate(0, 0, -1.0);
  const leftPier = new THREE.Mesh(leftPierGeo, maroonMat);
  leftPier.position.set(-9.2, 0, 0);
  leftPier.castShadow = true;
  gateGroup.add(leftPier);

  const beam = new THREE.Mesh(new THREE.BoxGeometry(22.4, 2.45, 2.4), maroonMat);
  beam.position.set(0, 7.9, 0);
  beam.castShadow = true;
  gateGroup.add(beam);

  const overhang = new THREE.Mesh(new THREE.BoxGeometry(23.2, 0.34, 2.9), creamMat);
  overhang.position.set(0, 9.25, 0);
  gateGroup.add(overhang);

  const signMat = new THREE.MeshStandardMaterial({ map: makeMainGateSignTexture(), roughness: 0.38 });
  const signGeo = new THREE.PlaneGeometry(16.6, 2.15);
  const outerSign = new THREE.Mesh(signGeo, signMat);
  outerSign.position.set(0, 7.9, -1.23);
  outerSign.rotation.y = Math.PI;
  gateGroup.add(outerSign);
  const innerSign = new THREE.Mesh(signGeo, signMat);
  innerSign.position.set(0, 7.9, 1.23);
  gateGroup.add(innerSign);

  for (const side of [-1, 1]) {
    const leaf = new THREE.Group();
    leaf.position.set(side * 7.2, 0, 0.2);
    leaf.rotation.y = side * -1.05;
    const barRail = new THREE.Mesh(new THREE.BoxGeometry(6.2, 0.18, 0.16), ironMat);
    barRail.position.set(-side * 3.1, 0.4, 0);
    leaf.add(barRail);
    const topRail = barRail.clone();
    topRail.position.y = 2.9;
    leaf.add(topRail);
    for (let i = 0; i <= 10; i++) {
      const b = new THREE.Mesh(new THREE.BoxGeometry(0.08, 2.8, 0.08), ironMat);
      b.position.set(-side * (i * 0.6), 1.65, 0);
      leaf.add(b);
    }
    gateGroup.add(leaf);
  }

  // Approach bollards outside gate
  for (const bx of [-6.8, -5.2, 5.2, 6.8]) {
    const bollard = new THREE.Mesh(new THREE.CylinderGeometry(0.11, 0.13, 0.85, 8), goldMat);
    bollard.position.set(bx, 0.425, -4.5);
    bollard.castShadow = true;
    gateGroup.add(bollard);
  }

  const cabin = new THREE.Mesh(new THREE.BoxGeometry(4.4, 3.0, 3.8), creamMat);
  cabin.position.set(-9.5, 1.5, 12.5);
  cabin.castShadow = true;
  gateGroup.add(cabin);
  const cRoof = new THREE.Mesh(new THREE.BoxGeometry(5.0, 0.3, 4.4), maroonMat);
  cRoof.position.set(-9.5, 3.15, 12.5);
  gateGroup.add(cRoof);
  const cWin = new THREE.Mesh(new THREE.BoxGeometry(2.6, 1.2, 0.12), glassMat);
  cWin.position.set(-9.5, 1.8, 10.58);
  gateGroup.add(cWin);

  const ringArch = new THREE.Mesh(new THREE.TorusGeometry(6.2, 0.25, 12, 36, Math.PI), goldMat);
  ringArch.position.set(0, 0.1, 9.6);
  gateGroup.add(ringArch);
  const disc = new THREE.Mesh(
    new THREE.CircleGeometry(1.1, 24),
    new THREE.MeshStandardMaterial({ map: makeEmblemTexture(), side: THREE.DoubleSide, roughness: 0.3 })
  );
  disc.position.set(0, 6.4, 9.6);
  disc.rotation.y = Math.PI;
  gateGroup.add(disc);

  const bulbMat = new THREE.MeshStandardMaterial({ color: 0xfff3d0, emissive: 0xffc66e, emissiveIntensity: 0.2 });
  lampBulbs.push(bulbMat);
  for (const lx of [-8.8, 8.8]) {
    const bulb = new THREE.Mesh(new THREE.SphereGeometry(0.24, 8, 8), bulbMat);
    bulb.position.set(lx, 8.85, -1.32);
    gateGroup.add(bulb);
  }

  parent.add(gateGroup);
}

/** N.H. 24 Diagonal Divided Highway */
function buildHighway(parent, lampBulbs) {
  const hw = new THREE.Group();
  hw.position.set(HIGHWAY.anchorX, 0, HIGHWAY.anchorZ);
  hw.rotation.y = HIGHWAY.angle;

  const hwMat = new THREE.MeshStandardMaterial({ map: makeHighwayTexture(22, 1), roughness: 0.86 });
  const svcPBR = makeRoadPBR(1, 20, '#5a5f64');
  const serviceMat = new THREE.MeshStandardMaterial({
    map: svcPBR.map,
    bumpMap: svcPBR.bumpMap,
    bumpScale: 0.08,
    roughness: 0.9
  });
  const medianMat = new THREE.MeshStandardMaterial({ color: 0x4f753a, roughness: 0.95 });

  const svc = new THREE.Mesh(new THREE.PlaneGeometry(HIGHWAY.length, 8.5), serviceMat);
  svc.rotation.x = -Math.PI / 2;
  svc.position.set(60, 0.04, 11.5);
  svc.receiveShadow = true;
  hw.add(svc);

  for (const zOff of [-1.5, -16.5]) {
    const lane = new THREE.Mesh(new THREE.PlaneGeometry(HIGHWAY.length, 11.5), hwMat);
    lane.rotation.x = -Math.PI / 2;
    lane.position.set(60, 0.05, zOff);
    lane.receiveShadow = true;
    hw.add(lane);
  }

  const median = new THREE.Mesh(new THREE.BoxGeometry(HIGHWAY.length, 0.38, 3.2), medianMat);
  median.position.set(60, 0.19, -9);
  hw.add(median);

  const poleMat = new THREE.MeshStandardMaterial({ color: 0x626c75, roughness: 0.42, metalness: 0.7 });
  const bulbMat = new THREE.MeshStandardMaterial({ color: 0xfff3d0, emissive: 0xffd27a, emissiveIntensity: 0.15 });
  lampBulbs.push(bulbMat);
  for (let lx = -160; lx <= 260; lx += 38) {
    const pole = new THREE.Mesh(new THREE.CylinderGeometry(0.12, 0.18, 8.0, 6), poleMat);
    pole.position.set(lx, 4.0, -9);
    hw.add(pole);
    const arm = new THREE.Mesh(new THREE.BoxGeometry(0.15, 0.15, 4.4), poleMat);
    arm.position.set(lx, 7.9, -9);
    hw.add(arm);
    for (const sz of [-2.1, 2.1]) {
      const lamp = new THREE.Mesh(new THREE.BoxGeometry(0.4, 0.16, 0.7), bulbMat);
      lamp.position.set(lx, 7.78, -9 + sz);
      hw.add(lamp);
    }
  }

  parent.add(hw);
}

function buildParkingZone(parent, zone) {
  const g = new THREE.Group();
  g.position.set(zone.x, 0.065, zone.z);

  const asphalt = new THREE.Mesh(
    new THREE.PlaneGeometry(zone.w, zone.d),
    new THREE.MeshStandardMaterial({ color: 0x4e5358, roughness: 0.9 })
  );
  asphalt.rotation.x = -Math.PI / 2;
  asphalt.receiveShadow = true;
  g.add(asphalt);

  const lineMat = new THREE.MeshBasicMaterial({ color: 0xf4f1e8 });
  const isVertical = zone.d > zone.w;
  const count = Math.max(3, Math.floor((isVertical ? zone.d : zone.w) / 4.2));
  for (let i = 0; i <= count; i++) {
    const t = i / count - 0.5;
    const stripe = new THREE.Mesh(
      new THREE.PlaneGeometry(isVertical ? zone.w - 1.2 : 0.16, isVertical ? 0.16 : zone.d - 1.2),
      lineMat
    );
    stripe.rotation.x = -Math.PI / 2;
    stripe.position.set(isVertical ? 0 : t * (zone.w - 1.5), 0.01, isVertical ? t * (zone.d - 1.5) : 0);
    g.add(stripe);
  }
  parent.add(g);
}

function buildAmphitheater(parent) {
  const g = new THREE.Group();
  g.position.set(AMPHITHEATER.x, 0, AMPHITHEATER.z);

  const stepMat = new THREE.MeshStandardMaterial({ color: 0xd4cec2, roughness: 0.84 });
  const trimMat = new THREE.MeshStandardMaterial({ color: 0x93392d, roughness: 0.72 });

  const { innerR, outerR, tiers } = AMPHITHEATER;
  for (let i = 0; i < tiers; i++) {
    const r0 = innerR + ((outerR - innerR) * i) / tiers;
    const r1 = innerR + ((outerR - innerR) * (i + 1)) / tiers;
    const h = 0.75 + i * 0.65;

    const shape = new THREE.Shape();
    shape.absarc(0, 0, r1, Math.PI * 0.5, Math.PI, false);
    shape.lineTo(-r0, 0);
    shape.absarc(0, 0, r0, Math.PI, Math.PI * 0.5, true);
    shape.closePath();

    const geo = new THREE.ExtrudeGeometry(shape, { depth: h, bevelEnabled: false, curveSegments: 28 });
    geo.rotateX(-Math.PI / 2);
    const mesh = new THREE.Mesh(geo, i === tiers - 1 ? trimMat : stepMat);
    mesh.castShadow = true;
    mesh.receiveShadow = true;
    g.add(mesh);
  }
  parent.add(g);
}

export function buildGroundAndRoads(scene, lampBulbs) {
  const group = new THREE.Group();
  group.name = 'ground-and-roads';

  const outer = new THREE.Mesh(
    new THREE.PlaneGeometry(1400, 1400),
    new THREE.MeshStandardMaterial({ map: makeGrassTexture(44, 44, '#567a42'), roughness: 0.98 })
  );
  outer.rotation.x = -Math.PI / 2;
  outer.position.y = -0.1;
  outer.receiveShadow = true;
  group.add(outer);

  const campusBase = new THREE.Mesh(
    new THREE.PlaneGeometry(340, 290),
    new THREE.MeshStandardMaterial({ map: makeGrassTexture(22, 18, '#5a8b42'), roughness: 0.95 })
  );
  campusBase.rotation.x = -Math.PI / 2;
  campusBase.position.set(2, 0.0, 26);
  campusBase.receiveShadow = true;
  group.add(campusBase);

  const lawn = new THREE.Mesh(
    new THREE.PlaneGeometry(CENTRAL_LAWN.w, CENTRAL_LAWN.d),
    new THREE.MeshStandardMaterial({ map: makeGrassTexture(6, 4, '#639b48'), roughness: 0.92 })
  );
  lawn.rotation.x = -Math.PI / 2;
  lawn.position.set(CENTRAL_LAWN.x, 0.04, CENTRAL_LAWN.z);
  lawn.receiveShadow = true;
  group.add(lawn);

  const scapPave = new THREE.Mesh(
    new THREE.PlaneGeometry(SCAP_QUAD.w, SCAP_QUAD.d),
    new THREE.MeshStandardMaterial({ map: makeGrassTexture(4, 5, '#629747'), roughness: 0.92 })
  );
  scapPave.rotation.x = -Math.PI / 2;
  scapPave.position.set(SCAP_QUAD.x, 0.04, SCAP_QUAD.z);
  scapPave.receiveShadow = true;
  group.add(scapPave);

  const pavePBR = makePavingPBR(5, 2);
  const pathMat = new THREE.MeshStandardMaterial({
    map: pavePBR.map,
    bumpMap: pavePBR.bumpMap,
    bumpScale: 0.1,
    roughness: 0.88
  });
  addRoadSegment(group, SCAP_QUAD.x - 18, SCAP_QUAD.z, SCAP_QUAD.x + 18, SCAP_QUAD.z, 3.6, 0.055, pathMat);
  addRoadSegment(group, SCAP_QUAD.x, SCAP_QUAD.z - 22, SCAP_QUAD.x, SCAP_QUAD.z + 26, 3.6, 0.055, pathMat);

  const eventLawn = new THREE.Mesh(
    new THREE.PlaneGeometry(EXHIBITION_GROUND.w, EXHIBITION_GROUND.d),
    new THREE.MeshStandardMaterial({ map: makeGrassTexture(4, 6, '#659e4a'), roughness: 0.92 })
  );
  eventLawn.rotation.x = -Math.PI / 2;
  eventLawn.position.set(EXHIBITION_GROUND.x, 0.04, EXHIBITION_GROUND.z);
  eventLawn.receiveShadow = true;
  group.add(eventLawn);

  const cricket = new THREE.Mesh(
    new THREE.PlaneGeometry(SPORTS_GROUND.w, SPORTS_GROUND.d),
    new THREE.MeshStandardMaterial({ map: makeCricketFieldTexture(), roughness: 0.92 })
  );
  cricket.rotation.x = -Math.PI / 2;
  cricket.position.set(SPORTS_GROUND.x, 0.05, SPORTS_GROUND.z);
  cricket.receiveShadow = true;
  group.add(cricket);

  // Subtle cricket wickets at both ends of central pitch
  const wicketMat = new THREE.MeshStandardMaterial({ color: 0xf4e3be, roughness: 0.6 });
  for (const wx of [SPORTS_GROUND.x - 9.0, SPORTS_GROUND.x + 9.0]) {
    for (const wz of [-0.14, 0, 0.14]) {
      const stump = new THREE.Mesh(new THREE.CylinderGeometry(0.03, 0.03, 0.78, 5), wicketMat);
      stump.position.set(wx, 0.39, SPORTS_GROUND.z + wz);
      group.add(stump);
    }
  }

  buildAmphitheater(group);

  // SCET Central Courtyard with reflective fountain basin & animated jet!
  const scetLawn = new THREE.Mesh(
    new THREE.PlaneGeometry(SCET_COURTYARD.w, SCET_COURTYARD.d),
    new THREE.MeshStandardMaterial({ map: makeGrassTexture(4, 4, '#5a9140'), roughness: 0.92 })
  );
  scetLawn.rotation.x = -Math.PI / 2;
  scetLawn.position.set(SCET_COURTYARD.x, 0.05, SCET_COURTYARD.z);
  scetLawn.receiveShadow = true;
  group.add(scetLawn);

  addRoadSegment(group, SCET_COURTYARD.x - 14, SCET_COURTYARD.z, SCET_COURTYARD.x + 14, SCET_COURTYARD.z, 3.2, 0.065, pathMat);
  addRoadSegment(group, SCET_COURTYARD.x, SCET_COURTYARD.z - 18, SCET_COURTYARD.x, SCET_COURTYARD.z + 18, 3.2, 0.065, pathMat);

  const curbMat = new THREE.MeshStandardMaterial({ color: 0xe6dfd0, roughness: 0.76 });
  const waterMat = new THREE.MeshStandardMaterial({ color: 0x2a88b5, roughness: 0.06, metalness: 0.45 });
  const fBase = new THREE.Mesh(new THREE.CylinderGeometry(3.8, 3.9, 0.5, 32), curbMat);
  fBase.position.set(SCET_COURTYARD.x, 0.25, SCET_COURTYARD.z);
  fBase.castShadow = true;
  fBase.receiveShadow = true;
  group.add(fBase);
  const fRing = new THREE.Mesh(new THREE.TorusGeometry(3.5, 0.32, 12, 32), curbMat);
  fRing.rotation.x = Math.PI / 2;
  fRing.position.set(SCET_COURTYARD.x, 0.54, SCET_COURTYARD.z);
  group.add(fRing);
  const fWater = new THREE.Mesh(new THREE.CylinderGeometry(3.3, 3.3, 0.14, 32), waterMat);
  fWater.position.set(SCET_COURTYARD.x, 0.5, SCET_COURTYARD.z);
  group.add(fWater);
  const fJet = new THREE.Mesh(new THREE.CylinderGeometry(0.28, 0.5, 1.5, 12), curbMat);
  fJet.position.set(SCET_COURTYARD.x, 0.95, SCET_COURTYARD.z);
  group.add(fJet);

  // Sparkling animated water spray plume
  const sprayGeo = new THREE.ConeGeometry(0.95, 2.2, 12, 1, true);
  sprayGeo.rotateX(Math.PI);
  const sprayMat = new THREE.MeshStandardMaterial({
    color: 0xdff5ff,
    transparent: true,
    opacity: 0.55,
    roughness: 0.1,
    side: THREE.DoubleSide
  });
  const fountainSpray = new THREE.Mesh(sprayGeo, sprayMat);
  fountainSpray.position.set(SCET_COURTYARD.x, 2.05, SCET_COURTYARD.z);
  group.add(fountainSpray);

  // ---------- PBR ROAD NETWORK ----------
  const blvdPBR = makeRoadPBR(1, 10, '#5e6368');
  const blvdMat = new THREE.MeshStandardMaterial({
    map: blvdPBR.map,
    bumpMap: blvdPBR.bumpMap,
    bumpScale: 0.08,
    roughness: 0.88
  });
  const crossPBR = makeRoadPBR(1, 12, '#585d62');
  const crossMat = new THREE.MeshStandardMaterial({
    map: crossPBR.map,
    bumpMap: crossPBR.bumpMap,
    bumpScale: 0.08,
    roughness: 0.9
  });
  const curbStripMat = new THREE.MeshStandardMaterial({ color: 0xd8d1c2, roughness: 0.8 });

  addRoadSegment(group, ROADS.boulevard.x1, 0, ROADS.boulevard.x2, 0, ROADS.boulevard.width, 0.075, blvdMat);
  addRoadSegment(group, ROADS.centralCross.x, ROADS.centralCross.z1, ROADS.centralCross.x, ROADS.centralCross.z2, ROADS.centralCross.width, 0.072, crossMat);
  addRoadSegment(group, ROADS.westSpine.x, ROADS.westSpine.z1, ROADS.westSpine.x, ROADS.westSpine.z2, ROADS.westSpine.width, 0.072, crossMat);
  addRoadSegment(group, ROADS.eastOuter.x, ROADS.eastOuter.z1, ROADS.eastOuter.x, ROADS.eastOuter.z2, ROADS.eastOuter.width, 0.072, crossMat);

  addRoadSegment(group, ROADS.roundabout1.x, 0, ROADS.roundabout1.x, -60, 9.2, 0.072, crossMat);
  addRoadSegment(group, ROADS.roundabout1.x, -60, 0, -64, 8.2, 0.072, crossMat);
  addRoadSegment(group, ROADS.gateCenter.x, highwayZAtX(ROADS.gateCenter.x) + 12, ROADS.roundabout1.x, 0, 12.2, 0.074, crossMat);
  addRoadSegment(group, -12, -64, -12, -88, 6.2, 0.068, pathMat);
  addRoadSegment(group, 0, -64, 92, -68, 7.6, 0.07, crossMat);
  addRoadSegment(group, 92, 54, 108, 54, 6.0, 0.065, pathMat);

  // Zebra crosswalks at key campus junctions
  addCrosswalk(group, -16, 0, 8.5, Math.PI / 2);
  addCrosswalk(group, 16, 0, 8.5, Math.PI / 2);
  addCrosswalk(group, 0, 16, 8.0, 0);
  addCrosswalk(group, 0, -16, 8.0, 0);

  // Boulevard curbs
  addCurbStrip(group, -70, -5.6, -13, -5.6, 0.35, 0.14, curbStripMat);
  addCurbStrip(group, -70, 5.6, -13, 5.6, 0.35, 0.14, curbStripMat);
  addCurbStrip(group, 13, -5.6, 86, -5.6, 0.35, 0.14, curbStripMat);
  addCurbStrip(group, 13, 5.6, 86, 5.6, 0.35, 0.14, curbStripMat);

  const asphaltCircle = new THREE.MeshStandardMaterial({ color: 0x585d62, roughness: 0.88 });
  const redCurb = new THREE.MeshStandardMaterial({ color: 0x93392d, roughness: 0.72 });
  const islandGreen = new THREE.MeshStandardMaterial({ color: 0x568d3e, roughness: 0.92 });

  [ROADS.roundabout1, ROADS.roundabout2].forEach((r, idx) => {
    const pad = new THREE.Mesh(new THREE.CylinderGeometry(r.outerR, r.outerR, 0.15, 40), asphaltCircle);
    pad.position.set(r.x, 0.02, r.z);
    pad.receiveShadow = true;
    group.add(pad);

    const ring = new THREE.Mesh(new THREE.TorusGeometry(r.innerR, 0.32, 10, 36), idx === 1 ? redCurb : curbMat);
    ring.rotation.x = Math.PI / 2;
    ring.position.set(r.x, 0.24, r.z);
    ring.castShadow = true;
    group.add(ring);

    const grass = new THREE.Mesh(new THREE.CylinderGeometry(r.innerR, r.innerR + 0.1, 0.34, 36), islandGreen);
    grass.position.set(r.x, 0.17, r.z);
    grass.receiveShadow = true;
    group.add(grass);
  });

  PARKING_ZONES.forEach((zone) => buildParkingZone(group, zone));
  buildMainGate(group, lampBulbs);
  buildHighway(group, lampBulbs);

  scene.add(group);
  return {
    updateFountain(t) {
      const s = 0.92 + Math.sin(t * 7.5) * 0.12;
      fountainSpray.scale.set(s, 0.95 + Math.cos(t * 6.0) * 0.1, s);
      fountainSpray.rotation.y = t * 1.4;
    }
  };
}
