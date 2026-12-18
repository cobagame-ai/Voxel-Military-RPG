import * as THREE from 'three';
import './style.css';

const root = document.querySelector('#app');
const toast = document.querySelector('#toast');
const mission = document.querySelector('#mission');
const xpUI = document.querySelector('#xp');
const scene = new THREE.Scene();
scene.background = new THREE.Color(0x9aa99b);
scene.fog = new THREE.Fog(0x9aa99b, 35, 100);

const camera = new THREE.PerspectiveCamera(72, innerWidth / innerHeight, 0.1, 160);
camera.position.set(0, 1.65, 0);
const renderer = new THREE.WebGLRenderer({ antialias: false, powerPreference: 'high-performance' });
renderer.setPixelRatio(Math.min(devicePixelRatio, 1.5));
renderer.setSize(innerWidth, innerHeight);
renderer.outputColorSpace = THREE.SRGBColorSpace;
root.prepend(renderer.domElement);

scene.add(new THREE.HemisphereLight(0xdde8dc, 0x394333, 2));
const sun = new THREE.DirectionalLight(0xffedcf, 2);
sun.position.set(-18, 30, 12);
scene.add(sun);

const mat = c => new THREE.MeshLambertMaterial({ color: c });
const M = {
  grass: mat(0x53684a), earth: mat(0x76684c), stone: mat(0x85887c),
  dark: mat(0x3d493e), green: mat(0x43583d), leaf: mat(0x294b31),
  crate: mat(0x987a46), gold: mat(0xf2c94c), intel: mat(0x57d6c4)
};
const cube = new THREE.BoxGeometry(1, 1, 1);
const colliders = [];

function block(x, y, z, sx, sy, sz, material, solid = false) {
  const o = new THREE.Mesh(cube, material);
  o.position.set(x, y, z);
  o.scale.set(sx, sy, sz);
  scene.add(o);
  if (solid) colliders.push({ minX: x - sx / 2, maxX: x + sx / 2, minZ: z - sz / 2, maxZ: z + sz / 2 });
  return o;
}

// Terrain and outpost
block(0, -0.55, 0, 90, 1, 90, M.grass);
for (let i = 0; i < 85; i++) {
  const x = Math.round((Math.random() - 0.5) * 26) * 3;
  const z = Math.round((Math.random() - 0.5) * 26) * 3;
  if (Math.abs(x) < 12 && z < 8 && z > -23) continue;
  block(x, -0.02, z, 2.8, 0.12, 2.8, Math.random() > 0.5 ? M.earth : M.grass);
}
block(-7, 1.1, -9, 10, 2.2, 7, M.stone, true);
block(-7, 2.3, -9, 10.5, 0.3, 7.5, M.dark, true);
block(8, 0.95, -10, 9, 1.9, 7, M.dark, true);
block(0, 1.4, -17, 30, 2.8, 0.8, M.stone, true);
block(-15, 1.4, -7, 0.8, 2.8, 20, M.stone, true);
block(15, 1.4, -7, 0.8, 2.8, 20, M.stone, true);
block(-4, 0.55, -4, 1, 1, 1, M.crate, true);
block(-2, 0.55, -4, 1, 1, 1, M.crate, true);
block(12, 0.55, -3, 1, 1, 1, M.crate, true);

function tree(x, z) {
  block(x, 1.2, z, 0.65, 2.4, 0.65, M.earth, true);
  block(x, 3, z, 3, 2.8, 3, M.leaf);
  block(x, 4.3, z, 2, 1.5, 2, M.green);
}
[[-23,-20],[23,-22],[-25,16],[24,20],[-18,27],[18,29],[30,2],[-31,0]].forEach(p => tree(...p));
block(8, 0.8, -6, 4.6, 1.25, 2.4, M.green, true);
block(7.8, 1.55, -6, 2.1, 0.6, 1.8, M.dark);

// Player and squad
const player = new THREE.Object3D();
player.position.set(0, 0, 7);
scene.add(player);
player.add(camera);
let yaw = 0;
let pitch = 0;
let move = { x: 0, y: 0 };
const squad = [];

function soldier(x, z, i) {
  const g = new THREE.Group();
  const uniform = mat(i === 1 ? 0x667052 : 0x4c5d43);
  const skin = mat(0xb18b6c);
  const body = new THREE.Mesh(cube, uniform);
  body.scale.set(0.55, 0.8, 0.34);
  body.position.y = 0.95;
  g.add(body);
  const head = new THREE.Mesh(cube, skin);
  head.scale.set(0.3, 0.3, 0.3);
  head.position.y = 1.52;
  g.add(head);
  const helmet = new THREE.Mesh(cube, M.dark);
  helmet.scale.set(0.42, 0.16, 0.42);
  helmet.position.y = 1.72;
  g.add(helmet);
  g.position.set(x, 0, z);
  scene.add(g);
  squad.push({ g, offset: new THREE.Vector3(x, 0, z) });
}
soldier(-2, 10, 0);
soldier(2, 10, 1);
soldier(0, 12, 2);

// Intel objects and mission beacon
const intelItems = [];
[[-4, -4], [-2, -4], [12, -3]].forEach(([x, z], i) => {
  const item = new THREE.Group();
  item.position.set(x, 0, z);
  const core = new THREE.Mesh(new THREE.BoxGeometry(0.55, 0.55, 0.55), M.intel);
  core.position.y = 0.9;
  item.add(core);
  const halo = new THREE.Mesh(new THREE.TorusGeometry(0.55, 0.055, 5, 16), M.gold);
  halo.rotation.x = Math.PI / 2;
  halo.position.y = 0.9;
  item.add(halo);
  scene.add(item);
  intelItems.push({ group: item, collected: false, phase: i });
});

const marker = new THREE.Group();
marker.position.set(0, 0, -27);
const beacon = new THREE.Mesh(new THREE.BoxGeometry(1.5, 2.4, 1.5), M.gold);
beacon.position.y = 1.2;
marker.add(beacon);
const ring = new THREE.Mesh(new THREE.TorusGeometry(2.2, 0.12, 4, 12), M.gold);
ring.rotation.x = Math.PI / 2;
ring.position.y = 0.15;
marker.add(ring);
scene.add(marker);

let stage = 0; // 0 collect intel, 1 reach recon point, 2 return to base, 3 complete
let xp = 0;
function setMission(title, detail) {
  mission.innerHTML = `${title}<small>${detail}</small>`;
}
function notify(message) {
  toast.textContent = message;
  toast.classList.add('show');
  clearTimeout(notify.timer);
  notify.timer = setTimeout(() => toast.classList.remove('show'), 2200);
}
function updateHud() {
  xpUI.textContent = `XP ${String(xp).padStart(3, '0')}`;
}
function interact() {
  if (stage === 0) {
    const target = intelItems.find(item => !item.collected && player.position.distanceTo(item.group.position) < 2.3);
    if (!target) {
      notify('CARI 3 INTEL DATA · DEKATI PENANDA HIJAU');
      return;
    }
    target.collected = true;
    scene.remove(target.group);
    xp += 25;
    updateHud();
    const count = intelItems.filter(item => item.collected).length;
    notify(`INTEL ${count}/3 DIAMANKAN · XP +25`);
    if (count === 3) {
      stage = 1;
      setMission('MISSION 01 · RECON', 'Semua intel terkumpul. Pergi ke titik recon kuning.');
    }
    return;
  }
  if (stage === 1 && player.position.distanceTo(marker.position) < 3.5) {
    stage = 2;
    xp += 75;
    updateHud();
    setMission('MISSION 02 · EXTRACTION', 'Recon selesai. Kembali ke titik awal dan kumpul dengan squad.');
    notify('RECON DATA SECURED · XP +75');
    return;
  }
  if (stage === 2 && player.position.distanceTo(new THREE.Vector3(0, 0, 7)) < 3) {
    stage = 3;
    xp += 100;
    updateHud();
    setMission('MISSION COMPLETE', 'Operasi selesai. Squad kembali dengan selamat.');
    notify('EXTRACTION COMPLETE · XP +100');
    return;
  }
  notify('BELUM ADA OBJEKTIF DI DEKATMU');
}
document.querySelector('#interact').addEventListener('click', interact);

// Touch-first controls: independent movement and look pointers, so both work together.
const LOOK_SENSITIVITY = 0.0032;
const MAX_PITCH = 1.18;
function look(dx, dy) {
  yaw -= dx * LOOK_SENSITIVITY;
  pitch = THREE.MathUtils.clamp(pitch - dy * LOOK_SENSITIVITY, -MAX_PITCH, MAX_PITCH);
  player.rotation.y = yaw;
  camera.rotation.x = pitch;
}

const lookPad = document.querySelector('#look');
let lookId = null;
let lx = 0;
let ly = 0;
lookPad.addEventListener('pointerdown', e => {
  if (lookId !== null) return;
  lookId = e.pointerId;
  lx = e.clientX;
  ly = e.clientY;
  lookPad.setPointerCapture(e.pointerId);
  e.preventDefault();
});
lookPad.addEventListener('pointermove', e => {
  if (e.pointerId !== lookId) return;
  look(e.clientX - lx, e.clientY - ly);
  lx = e.clientX;
  ly = e.clientY;
});
function endLook(e) {
  if (e.pointerId === lookId) lookId = null;
}
lookPad.addEventListener('pointerup', endLook);
lookPad.addEventListener('pointercancel', endLook);

const keys = new Set();
addEventListener('keydown', e => {
  const key = e.key.toLowerCase();
  if (['w','a','s','d','arrowup','arrowdown','arrowleft','arrowright',' '].includes(key)) e.preventDefault();
  keys.add(key);
});
addEventListener('keyup', e => keys.delete(e.key.toLowerCase()));
addEventListener('blur', () => { keys.clear(); resetStick(); sprintHeld = false; });

const stick = document.querySelector('#stick');
const knob = document.querySelector('#knob');
let stickId = null;
const STICK_RADIUS = 42;
const STICK_DEADZONE = 0.09;
function stickMove(e) {
  const rect = stick.getBoundingClientRect();
  let dx = e.clientX - rect.left - rect.width / 2;
  let dy = e.clientY - rect.top - rect.height / 2;
  const length = Math.hypot(dx, dy);
  if (length > STICK_RADIUS) {
    dx = dx / length * STICK_RADIUS;
    dy = dy / length * STICK_RADIUS;
  }
  const magnitude = Math.min(length / STICK_RADIUS, 1);
  if (magnitude < STICK_DEADZONE) move = { x: 0, y: 0 };
  else {
    const scaled = (magnitude - STICK_DEADZONE) / (1 - STICK_DEADZONE);
    move = { x: dx / Math.max(length, 0.001) * scaled, y: dy / Math.max(length, 0.001) * scaled };
  }
  knob.style.transform = `translate(${dx}px, ${dy}px)`;
}
stick.addEventListener('pointerdown', e => {
  if (stickId !== null) return;
  stickId = e.pointerId;
  stick.setPointerCapture(e.pointerId);
  stickMove(e);
  e.preventDefault();
});
stick.addEventListener('pointermove', e => { if (e.pointerId === stickId) stickMove(e); });
function resetStick(e) {
  if (e && e.pointerId !== stickId) return;
  stickId = null;
  move = { x: 0, y: 0 };
  knob.style.transform = 'translate(0,0)';
}
stick.addEventListener('pointerup', resetStick);
stick.addEventListener('pointercancel', resetStick);

const sprintButton = document.querySelector('#sprint');
let sprintHeld = false;
sprintButton.addEventListener('pointerdown', e => { sprintHeld = true; sprintButton.classList.add('active'); sprintButton.setPointerCapture(e.pointerId); e.preventDefault(); });
function stopSprint() { sprintHeld = false; sprintButton.classList.remove('active'); }
sprintButton.addEventListener('pointerup', stopSprint);
sprintButton.addEventListener('pointercancel', stopSprint);
sprintButton.addEventListener('lostpointercapture', stopSprint);

// Circle-vs-AABB collision with axis sliding.
const PLAYER_RADIUS = 0.38;
function collides(x, z) {
  for (const box of colliders) {
    const nearX = THREE.MathUtils.clamp(x, box.minX, box.maxX);
    const nearZ = THREE.MathUtils.clamp(z, box.minZ, box.maxZ);
    const dx = x - nearX;
    const dz = z - nearZ;
    if (dx * dx + dz * dz < PLAYER_RADIUS * PLAYER_RADIUS) return true;
  }
  return false;
}
function movePlayer(dx, dz) {
  const nextX = THREE.MathUtils.clamp(player.position.x + dx, -43, 43);
  const nextZ = THREE.MathUtils.clamp(player.position.z + dz, -43, 43);
  if (!collides(nextX, player.position.z)) player.position.x = nextX;
  if (!collides(player.position.x, nextZ)) player.position.z = nextZ;
}

const clock = new THREE.Clock();
function frame() {
  requestAnimationFrame(frame);
  const dt = Math.min(clock.getDelta(), 0.04);
  const forward = (keys.has('w') || keys.has('arrowup') ? -1 : 0) + (keys.has('s') || keys.has('arrowdown') ? 1 : 0) + move.y;
  const side = (keys.has('d') || keys.has('arrowright') ? 1 : 0) - (keys.has('a') || keys.has('arrowleft') ? 1 : 0) + move.x;
  const direction = new THREE.Vector3(side, 0, forward);
  if (direction.lengthSq() > 1) direction.normalize();
  direction.applyAxisAngle(new THREE.Vector3(0, 1, 0), yaw);
  const sprinting = sprintHeld || keys.has('shift');
  const speed = sprinting ? 8.2 : 5.2;
  movePlayer(direction.x * dt * speed, direction.z * dt * speed);

  for (const ally of squad) {
    const target = player.position.clone().add(ally.offset.clone().applyAxisAngle(new THREE.Vector3(0, 1, 0), yaw));
    const velocity = target.sub(ally.g.position);
    velocity.y = 0;
    if (velocity.length() > 1.7) ally.g.position.addScaledVector(velocity.normalize(), dt * 3.2);
    if (velocity.lengthSq() > 0.1) ally.g.rotation.y = Math.atan2(velocity.x, velocity.z);
  }

  intelItems.forEach((item, i) => {
    if (!item.collected) {
      item.group.rotation.y += dt * 0.8;
      item.group.position.y = Math.sin(performance.now() * 0.002 + i) * 0.08;
    }
  });
  marker.rotation.y += dt * 0.5;
  renderer.render(scene, camera);
}
frame();

addEventListener('resize', () => {
  camera.aspect = innerWidth / innerHeight;
  camera.updateProjectionMatrix();
  renderer.setSize(innerWidth, innerHeight);
});
notify('SQUAD READY · KUMPULKAN 3 INTEL DATA');
