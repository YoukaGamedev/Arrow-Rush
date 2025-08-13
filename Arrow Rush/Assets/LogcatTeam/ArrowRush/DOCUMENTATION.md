# 🎯 Arrow Rush - Tap & Shoot Game Template

A lightweight, mobile-ready Unity game template with 1000 playable levels. Just tap to collect arrows, match colors, and shoot. No sound, no TextMeshPro, no extra dependencies — simple and clean, perfect for hyper-casual mobile games.

**APK Demo:** [Download Link](https://drive.google.com/drive/folders/1pFHPDfU6VLjCqxBciXF-nmj08S7n2oA0?usp=drive_link)

---

## 📦 Package Includes

- ✅ Full Unity project (2022.3.60f1)
- ✅ Clean and commented C# scripts
- ✅ 1000 prebuilt levels using `ArrowRushLevelDesignData` ScriptableObjects
- ✅ Arrow shooting and color-matching mechanic
- ✅ Mobile UI using Unity’s built-in UI (no TextMeshPro)
- ✅ Unity Ads integration (rewarded + interstitial)
- ✅ Custom Ads Settings window
- ✅ Editable UI via prefab: `Prefabs/UIs/ArrowUIHandler.prefab`
- ❌ No sound
- ❌ No 3rd-party plugins

---

## ⚙️ Requirements

- Unity 2022.3.60f1 or newer
- Unity built-in UI system (no TextMeshPro)
- Unity Ads enabled in Services

---

## 🚀 Getting Started

1. Open the project using Unity 2022.3.60f1
2. Load the scene: `Scenes/IngameScene.unity`
3. Press **Play** to test gameplay
4. To build: go to `File > Build Settings` → Select Android/iOS → Build

---

## 🎮 Gameplay

- Tap the screen to collect arrows that match the target color
- Arrows automatically shoot at the targets
- Finish a level by destroying all targets
- Levels increase in complexity and challenge

---

## 🧩 Customization

### 🔧 Editing Levels
- All level data is stored in `Resources/Levels/` as `ArrowRushLevelDesignData` assets
- You can use or duplicate existing `ArrowRushLevelDesignData` ScriptableObjects
- Modify arrow type, enemy positions, speed, and more

### 🎨 UI and Theme
- UI is managed in the prefab: `Prefabs/UIs/ArrowUIHandler.prefab`
- Replace UI sprites and backgrounds from the `Sprites/` folder
- All UI uses Unity’s built-in `Text`, `Image`, and `Canvas` components

---

## 📺 Unity Ads Setup

This template includes built-in support for **Unity Ads**, including both **interstitial** and **rewarded ads**, with a custom setup window.

### Setup Instructions:

1. Open Unity and go to:  
   **`Window > Logcat.team > AdsSettings`**
2. Enter your Unity Ads App IDs:
   - Android App ID: e.g., `1234567`
   - iOS App ID: e.g., `7654321`
3. Click **Save**
4. `ArrowRushLevelDesignData.cs` will automatically:
   - Initialize Unity Ads at runtime
   - Show interstitial ads between levels
   - Handle rewarded ad logic and rewards

> No coding needed — everything is ready via editor and runtime scripts.

---

## 📤 Publishing Notes

- Optimized for Android and iOS
- Small build size (<50MB)
- Fully offline, no external SDKs or plugins
- Can be extended with sound, analytics, or IAP

---

## 📧 Support

**Support :**  
✔ 24×7 support available.  
✔ Publishing and customization service available\*.

Feel free to contact us anytime for any bug, query, feedback, suggestion or feature request. We assure you of the best assistance and support.

**Email:** hifromlogcat@gmail.com