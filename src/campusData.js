/**
 * Sanskar Educational Group (SEG) — Blueprint Masterplan Data
 * -----------------------------------------------------------
 * Everything is aligned cleanly around CENTRAL ROUNDABOUT = (0, 0).
 *   +X = down-right along the Main Boulevard (Roundabout 1 -> Central Roundabout -> East)
 *   +Z = down-left along the Cross Roads (North -> South)
 *   1 unit = 1 meter.
 *
 * FUTURE EDITING: Edit any object's { x, z, w, d, h } here and the 3D scene,
 * collision boxes, floating labels, and minimap update automatically!
 */

// Campus outer compound approximate extent
export const CAMPUS_BOUNDS = {
  minX: -158,
  maxX: 162,
  minZ: -115,
  maxZ: 165
};

// N.H. 24 Highway runs diagonally across the North/NW edge (matches blueprint)
export const HIGHWAY = {
  // Center of highway segment right outside Main Gate
  anchorX: -94,
  anchorZ: -96,
  // Slight tilt in campus-aligned space (radians)
  angle: 0.24,
  length: 520,
  width: 24
};

export function highwayZAtX(x) {
  return HIGHWAY.anchorZ - Math.tan(HIGHWAY.angle) * (x - HIGHWAY.anchorX);
}

// ---------- ROADS & ROUNDABOUTS ----------
export const ROADS = {
  roundabout1: { x: -84, z: 0, outerR: 12.5, innerR: 5.5 },
  roundabout2: { x: 0, z: 0, outerR: 13.0, innerR: 5.8 },

  // Main Gate centered north of Roundabout 1 along N.H. 24
  gateCenter: { x: -94, z: -76 },

  // Main Boulevard running straight through both roundabouts to East Outer Road
  boulevard: { x1: -84, z1: 0, x2: 102, z2: 0, width: 10.5 },

  // Central Cross Road (between Sports Ground / Lawn and SCET / SCAP)
  centralCross: { x: 0, z1: -64, z2: 136, width: 9.5 },

  // West Spine Road (runs between Sports Ground/Hostel and Stepped West Building)
  westSpine: { x: -96, z1: -62, z2: 148, width: 9.0 },

  // East Outer Road (between SCET/Pharmacy and Donut Block/Exhibition Ground)
  eastOuter: { x: 92, z1: -72, z2: 102, width: 8.5 }
};

// ---------- OPEN GROUNDS & LAWNS ----------
export const CENTRAL_LAWN = {
  x: -44,
  z: -36,
  w: 68,
  d: 44
};

export const GAZEBO = {
  x: -44,
  z: -36,
  r: 5.2
};

export const SPORTS_GROUND = {
  // Large cricket ground framed by West Spine, Boulevard, and Central Cross Road
  x: -48,
  z: 52,
  w: 72,
  d: 82
};

export const AMPHITHEATER = {
  // Sweeping curved seating tucked into the SE corner of the Sports Ground
  x: -14,
  z: 89,
  innerR: 16,
  outerR: 32,
  tiers: 5
};

export const SCAP_QUAD = {
  // Open landscaped quad labeled "Sanskar College of Architecture & Planning"
  x: 32,
  z: -42,
  w: 44,
  d: 58
};

export const EXHIBITION_GROUND = {
  // "Exhibition / Event Ground" SE corner east of SCET
  x: 124,
  z: 54,
  w: 44,
  d: 72
};

// ---------- BUILDINGS (Edit positions/sizes here anytime!) ----------
export const BUILDINGS = {
  // Main Entrance Parking + Utility Hall + Workshop & Labs (North of Central Lawn)
  parkingShed: { x: -64, z: -84, w: 18, d: 10, h: 4.5, label: 'Parking' },
  utilityHallA: { x: -42, z: -84, w: 14, d: 24, h: 6.2, label: 'Utility Hall' },
  utilityHallB: { x: -29, z: -84, w: 10, d: 24, h: 5.8, label: 'Utility Hall' },
  workshopLab: { x: -6, z: -92, w: 12, d: 12, h: 6.0, label: 'Workshop & Labs' },

  // Stepped Long Building (West of West Spine Road, bottom-left of blueprint)
  westBlockNorth: { x: -118, z: 38, w: 18, d: 34, h: 11.2, label: 'West Wing' },
  westBlockMid: { x: -122, z: 68, w: 20, d: 28, h: 11.8, label: 'West Wing' },
  westBlockSouth: { x: -118, z: 96, w: 18, d: 30, h: 11.2, label: 'West Wing' },

  // Hostel Block / Student Living (South of Sports Ground, multi-wing U/E layout)
  hostelWest: { x: -72, z: 124, w: 14, d: 44, h: 12.0, label: 'Hostel Block' },
  hostelEast: { x: -34, z: 124, w: 14, d: 44, h: 12.0, label: 'Hostel Block' },
  hostelNorth: { x: -53, z: 108, w: 28, d: 12, h: 12.0, label: 'Hostel Block' },
  hostelMid: { x: -53, z: 124, w: 18, d: 12, h: 11.5, label: 'Hostel Block' },
  hostelSouth: { x: -53, z: 140, w: 28, d: 12, h: 12.0, label: 'Hostel Block' },

  // Administration & Library (Front/north half of the main academic complex)
  adminWest: { x: 24, z: 24, w: 22, d: 24, h: 13.0, label: 'Admin & Library' },
  adminEast: { x: 58, z: 24, w: 24, d: 24, h: 13.0, label: 'Admin & Library' },
  adminLink: { x: 41, z: 20, w: 14, d: 14, h: 14.5, label: 'Admin Portico' },

  // Sanskar College of Engineering & Technology (SCET) connected south wings
  scetWest: { x: 20, z: 66, w: 14, d: 60, h: 12.6, label: 'SCET' },
  scetEast: { x: 64, z: 66, w: 14, d: 60, h: 12.6, label: 'SCET' },
  scetSouth: { x: 42, z: 89, w: 34, d: 14, h: 12.6, label: 'SCET' },
  scetNorthLink: { x: 42, z: 41, w: 34, d: 12, h: 12.2, label: 'SCET' },
  // Ribbed workshop/skylight wing tucked along inner west edge
  scetRibbedHall: { x: 26, z: 54, w: 10, d: 20, h: 7.4, label: 'Lab Bay' },

  // Pharmacy & Management Block (East edge of SCAP quad facing boulevard parking)
  pharmacy: { x: 64, z: -32, w: 24, d: 34, h: 12.4, label: 'Pharmacy & Management' },

  // Donut Square Courtyard Block (North of Exhibition Ground, east of East Outer Road)
  donutOuter: { x: 124, z: -22, w: 40, d: 46, wingT: 13, h: 12.4, label: 'Courtyard Block' }
};

// Courtyard centers inside SCET & Donut Block
export const SCET_COURTYARD = { x: 42, z: 66, w: 30, d: 38 };

// ---------- PARKING ZONES ----------
export const PARKING_ZONES = [
  { x: -94, z: -64, w: 24, d: 18, rot: 0, cars: 5 },      // Main Gate Forecourt
  { x: -64, z: -72, w: 22, d: 10, rot: 0, cars: 4 },      // North Parking
  { x: 64, z: -10, w: 26, d: 10, rot: 0, cars: 5 },       // Pharmacy Front Parking
  { x: 80, z: 50, w: 11, d: 68, rot: Math.PI / 2, cars: 7 }, // SCET East Side Parking
  { x: 124, z: -56, w: 42, d: 14, rot: 0, cars: 6 },      // NE Parking near Donut Block
  { x: -116, z: 16, w: 20, d: 10, rot: 0, cars: 4 }       // West Building North Parking
];

// ---------- AUTO-GENERATED AABB COLLIDERS ----------
const d = BUILDINGS.donutOuter;
const dt = d.wingT;
const offZ = (d.d - dt) / 2;
const offX = (d.w - dt) / 2;

export const COLLIDERS = [
  BUILDINGS.parkingShed,
  BUILDINGS.utilityHallA,
  BUILDINGS.utilityHallB,
  BUILDINGS.workshopLab,
  BUILDINGS.westBlockNorth,
  BUILDINGS.westBlockMid,
  BUILDINGS.westBlockSouth,
  BUILDINGS.hostelWest,
  BUILDINGS.hostelEast,
  BUILDINGS.hostelNorth,
  BUILDINGS.hostelMid,
  BUILDINGS.hostelSouth,
  BUILDINGS.adminWest,
  BUILDINGS.adminEast,
  BUILDINGS.adminLink,
  BUILDINGS.scetWest,
  BUILDINGS.scetEast,
  BUILDINGS.scetSouth,
  BUILDINGS.scetNorthLink,
  BUILDINGS.scetRibbedHall,
  BUILDINGS.pharmacy,
  // Donut Courtyard Block (4 hollow wings)
  { x: d.x, z: d.z - offZ, w: d.w, d: dt, h: d.h },
  { x: d.x, z: d.z + offZ, w: d.w, d: dt, h: d.h },
  { x: d.x - offX, z: d.z, w: dt, d: d.d - dt * 2, h: d.h },
  { x: d.x + offX, z: d.z, w: dt, d: d.d - dt * 2, h: d.h }
];

// ---------- FLOATING 3D LABELS ----------
export const WORLD_LABELS = [
  { id: 'gate', text: 'Main Gate · N.H. 24', x: ROADS.gateCenter.x, y: 12.5, z: ROADS.gateCenter.z, primary: true },
  { id: 'admin', text: 'Administration & Library', x: 41, y: 18.5, z: 24, primary: true },
  { id: 'scet', text: 'SCET · Engineering & Tech', x: 42, y: 16.8, z: 74, primary: true },
  { id: 'scap', text: 'Architecture & Planning', x: SCAP_QUAD.x, y: 6.5, z: SCAP_QUAD.z, primary: true },
  { id: 'pharmacy', text: 'Pharmacy & Management', x: BUILDINGS.pharmacy.x, y: 16.5, z: BUILDINGS.pharmacy.z, primary: true },
  { id: 'hostel', text: 'Hostel Block · Student Living', x: -53, y: 16.0, z: 124, primary: false },
  { id: 'ground', text: 'Sports Ground · Cricket', x: SPORTS_GROUND.x, y: 5.5, z: SPORTS_GROUND.z, primary: false },
  { id: 'lawn', text: 'Central Lawn / Gazebo', x: GAZEBO.x, y: 9.5, z: GAZEBO.z, primary: false },
  { id: 'workshop', text: 'Workshop & Labs', x: -24, y: 10.5, z: -86, primary: false },
  { id: 'donut', text: 'Pharmacy Courtyard Block', x: d.x, y: 16.5, z: d.z, primary: false },
  { id: 'event', text: 'Exhibition / Event Ground', x: EXHIBITION_GROUND.x, y: 5.5, z: EXHIBITION_GROUND.z, primary: false },
  { id: 'r1', text: 'Roundabout 1', x: ROADS.roundabout1.x, y: 6, z: ROADS.roundabout1.z, primary: false },
  { id: 'r2', text: 'Central Roundabout', x: ROADS.roundabout2.x, y: 6.5, z: ROADS.roundabout2.z, primary: false }
];

// ---------- QUICK-JUMP LANDMARKS ----------
export const LANDMARKS = [
  {
    id: 'topdown',
    name: 'Top-Down Blueprint',
    sub: 'Match Plan View',
    mode: 'map',
    pos: { x: 0, y: 310, z: 18 },
    look: { x: 0, y: 0, z: 10 }
  },
  {
    id: 'overview',
    name: 'Aerial Campus',
    sub: '3/4 Drone View',
    mode: 'fly',
    pos: { x: -165, y: 145, z: 165 },
    look: { x: 10, y: 0, z: 10 }
  },
  {
    id: 'gate',
    name: 'Main Gate',
    sub: 'N.H. 24 Entrance',
    mode: 'fly',
    pos: { x: -102, y: 4.8, z: -116 },
    look: { x: -94, y: 5.5, z: -76 }
  },
  {
    id: 'r1',
    name: 'Roundabout 1',
    sub: 'Main Boulevard Start',
    mode: 'walk',
    pos: { x: -68, y: 2.2, z: 2 },
    look: { x: 0, y: 4, z: 0 }
  },
  {
    id: 'r2',
    name: 'Central Roundabout',
    sub: 'Gazebo · Admin · SCET',
    mode: 'walk',
    pos: { x: 26, y: 2.8, z: -8 },
    look: { x: 41, y: 8.2, z: 16 }
  },
  {
    id: 'scet',
    name: 'SCET Courtyard',
    sub: 'Engineering Complex',
    mode: 'walk',
    pos: { x: 42, y: 1.9, z: 54 },
    look: { x: 42, y: 5, z: 74 }
  },
  {
    id: 'pharmacy',
    name: 'Pharmacy & SCAP',
    sub: 'NE Academic Zone',
    mode: 'walk',
    pos: { x: 26, y: 2.2, z: -12 },
    look: { x: 64, y: 7, z: -32 }
  },
  {
    id: 'ground',
    name: 'Cricket Ground',
    sub: 'Amphitheater Corner',
    mode: 'walk',
    pos: { x: -72, y: 2.0, z: 24 },
    look: { x: -24, y: 4, z: 82 }
  },
  {
    id: 'hostel',
    name: 'Hostel Block',
    sub: 'Student Living',
    mode: 'fly',
    pos: { x: -98, y: 26, z: 168 },
    look: { x: -53, y: 5, z: 124 }
  },
  {
    id: 'event',
    name: 'Exhibition Ground',
    sub: 'Donut Block & Lawn',
    mode: 'fly',
    pos: { x: 86, y: 38, z: 98 },
    look: { x: 124, y: 4, z: 20 }
  }
];
