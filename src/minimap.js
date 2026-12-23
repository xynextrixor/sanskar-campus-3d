import {
  HIGHWAY,
  ROADS,
  CENTRAL_LAWN,
  SPORTS_GROUND,
  SCAP_QUAD,
  EXHIBITION_GROUND,
  BUILDINGS,
  SCET_COURTYARD
} from './campusData.js';

export function createMinimap(canvas) {
  const ctx = canvas.getContext('2d');
  const W = canvas.width;
  const H = canvas.height;

  const minX = -162;
  const maxX = 166;
  const minZ = -118;
  const maxZ = 166;

  const toMX = (x) => ((x - minX) / (maxX - minX)) * W;
  const toMY = (z) => ((z - minZ) / (maxZ - minZ)) * H;
  const sw = (w) => (w / (maxX - minX)) * W;
  const sh = (d) => (d / (maxZ - minZ)) * H;

  const drawBox = (b, color, stroke = null) => {
    ctx.fillStyle = color;
    const rx = toMX(b.x - b.w / 2);
    const ry = toMY(b.z - b.d / 2);
    ctx.fillRect(rx, ry, sw(b.w), sh(b.d));
    if (stroke) {
      ctx.strokeStyle = stroke;
      ctx.lineWidth = 0.8;
      ctx.strokeRect(rx, ry, sw(b.w), sh(b.d));
    }
  };

  return function renderMinimap(px, pz, yaw) {
    ctx.clearRect(0, 0, W, H);

    // Campus green base
    ctx.fillStyle = '#385d2d';
    ctx.fillRect(0, 0, W, H);

    // Diagonal N.H. 24 Highway
    ctx.save();
    ctx.translate(toMX(HIGHWAY.anchorX), toMY(HIGHWAY.anchorZ));
    ctx.rotate(-HIGHWAY.angle);
    ctx.fillStyle = '#2d3238';
    ctx.fillRect(-160, -8, 420, 14);
    ctx.restore();

    // Open lawns & grounds
    drawBox(CENTRAL_LAWN, '#588c43');
    drawBox(SCAP_QUAD, '#5c9146');
    drawBox(EXHIBITION_GROUND, '#609648');
    drawBox(SPORTS_GROUND, '#5a9442', 'rgba(255,255,255,0.55)');

    // Roads
    ctx.strokeStyle = '#9aa1a8';
    ctx.lineCap = 'round';
    ctx.lineWidth = 4;
    ctx.beginPath();
    ctx.moveTo(toMX(ROADS.boulevard.x1), toMY(0));
    ctx.lineTo(toMX(ROADS.boulevard.x2), toMY(0));
    ctx.stroke();

    ctx.lineWidth = 3.2;
    ctx.beginPath();
    ctx.moveTo(toMX(ROADS.centralCross.x), toMY(ROADS.centralCross.z1));
    ctx.lineTo(toMX(ROADS.centralCross.x), toMY(ROADS.centralCross.z2));
    ctx.moveTo(toMX(ROADS.westSpine.x), toMY(ROADS.westSpine.z1));
    ctx.lineTo(toMX(ROADS.westSpine.x), toMY(ROADS.westSpine.z2));
    ctx.moveTo(toMX(ROADS.eastOuter.x), toMY(ROADS.eastOuter.z1));
    ctx.lineTo(toMX(ROADS.eastOuter.x), toMY(ROADS.eastOuter.z2));
    ctx.moveTo(toMX(ROADS.roundabout1.x), toMY(0));
    ctx.lineTo(toMX(ROADS.roundabout1.x), toMY(-60));
    ctx.lineTo(toMX(0), toMY(-64));
    ctx.lineTo(toMX(92), toMY(-68));
    ctx.moveTo(toMX(ROADS.gateCenter.x), toMY(ROADS.gateCenter.z));
    ctx.lineTo(toMX(ROADS.roundabout1.x), toMY(0));
    ctx.stroke();

    // Roundabouts
    [ROADS.roundabout1, ROADS.roundabout2].forEach((r) => {
      ctx.fillStyle = '#9aa1a8';
      ctx.beginPath();
      ctx.arc(toMX(r.x), toMY(r.z), sw(r.outerR), 0, Math.PI * 2);
      ctx.fill();
      ctx.fillStyle = '#477237';
      ctx.beginPath();
      ctx.arc(toMX(r.x), toMY(r.z), sw(r.innerR), 0, Math.PI * 2);
      ctx.fill();
    });

    // Buildings
    drawBox(BUILDINGS.parkingShed, '#cfc6b8');
    drawBox(BUILDINGS.utilityHallA, '#cfc6b8');
    drawBox(BUILDINGS.utilityHallB, '#cfc6b8');
    drawBox(BUILDINGS.workshopLab, '#e5dfd4');

    drawBox(BUILDINGS.westBlockNorth, '#b24b3a');
    drawBox(BUILDINGS.westBlockMid, '#b24b3a');
    drawBox(BUILDINGS.westBlockSouth, '#b24b3a');

    drawBox(BUILDINGS.hostelWest, '#a85f40');
    drawBox(BUILDINGS.hostelEast, '#a85f40');
    drawBox(BUILDINGS.hostelNorth, '#a85f40');
    drawBox(BUILDINGS.hostelMid, '#a85f40');
    drawBox(BUILDINGS.hostelSouth, '#a85f40');

    drawBox(BUILDINGS.adminWest, '#d8d0c2', '#8f392d');
    drawBox(BUILDINGS.adminEast, '#d8d0c2', '#8f392d');
    drawBox(BUILDINGS.adminLink, '#9b3a2e');

    drawBox(BUILDINGS.scetWest, '#b24b3a');
    drawBox(BUILDINGS.scetEast, '#b24b3a');
    drawBox(BUILDINGS.scetSouth, '#b24b3a');
    drawBox(BUILDINGS.scetNorthLink, '#b24b3a');
    drawBox(SCET_COURTYARD, '#4d823b');

    drawBox(BUILDINGS.pharmacy, '#dfd8cc', '#7b4d3e');

    const d = BUILDINGS.donutOuter;
    drawBox(d, '#994335');
    drawBox({ x: d.x, z: d.z, w: d.w - d.wingT * 2, d: d.d - d.wingT * 2 }, '#385d2d');

    // Main gate gold dot
    ctx.fillStyle = '#f0b44c';
    ctx.beginPath();
    ctx.arc(toMX(ROADS.gateCenter.x), toMY(ROADS.gateCenter.z), 3.0, 0, Math.PI * 2);
    ctx.fill();

    // Player marker
    const ux = toMX(px);
    const uy = toMY(pz);
    ctx.save();
    ctx.translate(ux, uy);
    ctx.rotate(-yaw);
    ctx.fillStyle = '#ffffff';
    ctx.strokeStyle = '#7c1d21';
    ctx.lineWidth = 1.6;
    ctx.beginPath();
    ctx.moveTo(0, -6.5);
    ctx.lineTo(4.5, 4.5);
    ctx.lineTo(0, 2);
    ctx.lineTo(-4.5, 4.5);
    ctx.closePath();
    ctx.fill();
    ctx.stroke();
    ctx.restore();
  };
}
