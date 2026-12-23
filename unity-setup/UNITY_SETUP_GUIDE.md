# Unity 6 (URP) Setup Guide — Sanskar Campus Mobile Game

Tailored for your exact laptop (**HP Victus 15 — i5-14450HX · 24 GB RAM · RTX 3050 6 GB**).
> **IMPORTANT:** Your `C:` drive only has ~34 GB free. Install **everything on `D:\`** (~157 GB free)!

---

## Step 1: Export Your 3D Campus (1 Click)
1. Open **http://localhost:5179/** in your browser.
2. Click **`GLB ↓`** in the top-right toolbar.
3. Wait 2–3 seconds — **`sanskar-campus.glb`** downloads straight to your Downloads folder!

---

## Step 2: Install Unity Hub & Unity 6 on `D:\`
1. Download **Unity Hub** from https://unity.com/download and install it.
2. Open Unity Hub → **Settings (⚙) → Installs**:
   - Change **Installs Location** to **`D:\Unity\Editors`**
   - Change **Downloads Location** to **`D:\Unity\Downloads`**
3. Click **Installs → Install Editor → Unity 6 (LTS)** and tick **ONLY** these modules:
   - ✅ **Android Build Support** (expand & tick **OpenJDK** + **Android SDK & NDK Tools**)
   - ✅ **Microsoft Visual Studio Community** *(skip if you already use VS Code)*
4. Click **Install** (takes ~15–20 min on Wi-Fi, ~12–15 GB on `D:\`).

---

## Step 3: Create Your Mobile 3D Project
1. In Unity Hub → **Projects → New Project**.
2. Choose **Universal 3D (URP)** *(best graphics + smooth mobile FPS!)*.
3. Name: **`SanskarCampus`**
4. Location: **`D:\Unity\Projects`**
5. Click **Create Project**.

---

## Step 4: Install `glTFast` (So Unity Reads `.glb` Files)
1. Inside Unity → top menu **Window → Package Manager**.
2. Click **`+` (top-left) → Install package by name…**
3. Paste: **`com.unity.cloud.gltfast`** and press **Install**.

---

## Step 5: Drop In Your Map + My Auto-Setup Scripts
Inside Unity's **Project** window (`Assets/`), create 3 folders and drag files in:
1. **`Assets/Models/`** ← drag **`sanskar-campus.glb`** (from Step 1)
2. **`Assets/Scripts/`** ← drag **`d:\game\unity-setup\CampusPlayerController.cs`**
3. **`Assets/Editor/`** ← drag **`d:\game\unity-setup\SetupSanskarCampus.cs`**

Wait 3 seconds for Unity to compile — then click top menu:
> **`Tools → Sanskar Campus → Auto-Setup Campus`**

It automatically spawns the campus, adds colliders to every road & building, sets up sunlit URP shadows + fog + Reflection Probe, and drops in a walking player!

Press **▶ PLAY** — walk with **WASD** + drag mouse to look + **Space** to jump!

---

## Step 6: Make It Look Ultra-Realistic in Unity (Free Upgrades!)
Once it opens in Unity, tell me and I can guide you (or write scripts) to add:
- **Free Realistic Trees & Grass** (Unity Asset Store → *Conifers / Stylized Nature / Realistic Grass*)
- **Free Seamless 2K PBR Textures** from https://ambientcg.com or https://polyhaven.com
- **Free Animated Student Character** from https://www.mixamo.com
- **Mobile On-Screen Joystick** (Unity Asset Store → *Joystick Pack*, free!)
- **Export Android APK** (**File → Build Profiles → Android → Switch Platform → Build**) to install directly on your phone!
