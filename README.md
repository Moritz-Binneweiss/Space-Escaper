# Space Escaper

An endless runner set in space, built for Android. Swipe to steer your ship across
three lanes, dodge asteroids and space debris, collect coins and chase your high
score. In the hangar you buy new ships and unlock skins.

Originally released on the Google Play Store in 2020, currently being reworked for
a re-release.

🎬 **[Release Trailer](https://youtu.be/XtdYrUWEQlk)** &nbsp;·&nbsp;
📺 **[ANIMO Games on YouTube](https://www.youtube.com/@animogames9579)** &nbsp;·&nbsp;
📷 **[@space_escaper on Instagram](https://www.instagram.com/space_escaper/)**

---

> [!NOTE]
> **Work in Progress** - as of January 2027
>
> This project is still actively being developed and may change frequently.

**Version:** 1.8.0 &nbsp;·&nbsp; **Unity:** 6000.7.1f1 &nbsp;·&nbsp; **Render Pipeline:** URP 17.7.0 &nbsp;·&nbsp; **Platform:** Android

---

## 🛠️ **Setup**

This repository uses **Git LFS** for textures, audio and models. Without LFS you
only get pointer files when cloning and the project will not open correctly.

```bash
git lfs install
git clone https://github.com/Moritz-Binneweiss/Space-Escaper.git
```

Then open the `Space-Escaper/` folder in **Unity 6000.7.1f1** and load the scene
`Assets/Scenes/Game.unity` - menu, hangar and gameplay all live in that one scene.

---

## 👥 **Credits**

_A game by ANIMO Games_

### **Current Team**

- **Moritz Binneweiß** - Developer, Designer, Sound Designer, Composer
- **Claude** - AI Co-Developer (Anthropic)

### **Previous Contributors**

- **Anian Geist** - Lead Developer (until v1.3.0)
- **Moritz Binneweiß** - Lead Designer (until v1.3.0)
- **Julian Daniel Görner** - Main Menu Instrumental
- **Hayden Folker** - “Cloud Nine” In-Game Instrumental

### **Third-Party Assets**

- **Audiowide** - Astigmatic · SIL Open Font License 1.1
- **Exo 2** - Natanael Gama · SIL Open Font License 1.1
- **Bruno Ace** - Logo, Classic Mode · Astigmatic · SIL Open Font License 1.1
- **Liberation Sans** - Fallback font · Red Hat · SIL Open Font License 1.1
- **Feather** - Icons · Cole Bemis · MIT License
- **Lucide** - Icons · Lucide Contributors · ISC License
- **Unity Particle Pack** - Effects · Unity Technologies · Unity Asset Store EULA

### **Made With**

- **Unity 6**

The full license texts roll at the end of the credits in the game and lie next to the fonts and icons:
`Assets/UI/Fonts/`, `Assets/UI/Images/2026/` and `Assets/TextMesh Pro/Fonts/`.

---

## 📜 **Version History & Roadmap**

### **v2.0.0** | Re-Release _(October 15, 2027)_

- Re-Release to Google Play Store
- Featuring all updates from 1.2.0 through 2.0.0
- [ ] New store listing with a new package name
- [ ] Release signing with a dedicated keystore instead of the debug key
- [ ] Android App Bundle (.aab) and target API level 36
- [ ] Android version code increased with every release
- [ ] Optional: Google Play Games integration, e.g. for the leaderboard

#### **v1.9.2** | Revive Mechanic Reworked _(------- --, 2027)_

<small>

- [ ] Revive Mechanic working again
- [ ] Re-check ship prices after the revive rework

</small>

#### **v1.9.1** | Marketing Material _(------- --, 2027)_

<small>

- [ ] New trailer
- [ ] New marketing materials
- [ ] New Logo, Icon, Branding

</small>

### **v1.9.0** | New Gameplay Features _(------- --, 2027)_

- [ ] Double tap shield mechanic
- [ ] Verticality in level design
- [ ] Vertical swipe controls
- [ ] Mini tutorial system
- [ ] All models checked and improved: nothing floats or clips through, and the same level of detail within a category

### **v1.8.0** | Collectibles _(January 1, 2027)_

- 📦 15 collectibles as rare finds in the run, floating between the debris of lost ships
- 📖 5 logbooks, each with a look and a story of its own
- 🪐 5 planetary data cards, each with its planet
- 🌿 5 plants, one from each planet, in their transport boxes
- 🔎 An overview and a page for every find: turn the model, bring it closer and read about it
- 🔔 A notice in the run, a new sound and vibration, and a card on the death screen
- 🏆 The four achievements of the collectibles can now be unlocked, and Space Achiever with them

#### **v1.7.3** | Small Fixes _(December 29, 2026)_

<small>

- 👆 Swipes move the ship one frame earlier
- ⏱️ After a stall the ship no longer jumps far ahead
- 🔤 Texts and numbers keep their height: German words with umlauts no longer sit lower, and the score no longer jumps up at 1,000
- 💾 A crash saves the game once instead of twice
- 📳 A phone that does not hand out its vibrator no longer logs an error with every coin
- 🔧 Screens, tests and project notes split up by topic, the bend of the world in one place for all shaders
- 🧹 Removed the models, materials and pictures of 2021 and other leftovers that nothing uses any more

</small>

#### **v1.7.2** | Classic Mode _(December 29, 2026)_

<small>

- 🕹️ Classic Mode: the 2020 original with today's code and prices
- 🎵 UI, sounds and music of 2020
- ☄️ Game objects and spaceships of 2020

</small>

#### **v1.7.1** | Graphics _(December 27, 2026)_

<small>

- ✨ Smooth edges with 4x anti-aliasing
- ⚡ Graphics tuned for 60 FPS on every phone: the sky is computed only once, the 3D world adapts its resolution, and the game asks 90 Hz displays for 60 Hz
- 🚀 New ship family: the FTR 500 with 3 skins for 1,000 coins each, after the first sketches of the FREETER
- 🎥 The ship stays in view on quick changes over two lanes, also on narrow phones
- 🛰️ The platform in the hangar no longer slides through two crates on tablets and 16:9 phones
- 📱 The screen stays on while the credits roll
- 🛠️ Unity Recorder for the trailer, rules for the Project Auditor

</small>

### **v1.7.0** | Art, Visuals & Sound _(December 26, 2026)_

- 🎨 All game objects remastered in a new look, close to the originals
- 🚀 All spaceships remastered: ARISTOCRAT, FREETER and VAGOR with 3 skins each
  - Landing legs that retract at takeoff
  - A glowing engine bar behind the bridge of the ARISTOCRAT, a wide band of fire behind the FREETER
- 🕹️ Ship tilts into lane changes and rolls on two quick swipes to the same side
- ☄️ All obstacles remastered: 20 round asteroids and 5 large ones
- 🪙 Coins remastered, with a faint glow
- 🛰️ Hangar and its platform remastered
- 🏙️ Spaceport remastered, with hangars in its ring, a city and flowing energy
- 🌌 New sky: a blue glow ahead, round stars, faint clouds and a planet
- ☀️ New light: a warmer sun, bluer shadows and haze over far asteroids
- 💥 New effects: an explosion with the wreck of the flown ship, engine flames and coin dust
- 📳 Camera shakes on a crash, the phone vibrates on crashes and coins, with a switch in the settings
- 🔊 New sounds for:
  - Explosion, launch, engine and lane change
  - New highscore and achievement unlocked
  - Buttons, coins and the hangar platform
  - Selecting a ship, buying one and not enough coins
- ⬆️ Update to Unity 6.7 LTS and the latest packages
- 🧹 Removed 23 unused files

### **v1.6.0** | Localization _(November 27, 2026)_

- 🌍 German and English language support
- 🔘 Choose the language in the settings, German phones start in German
- 🔢 Numbers in the format of the language, like 1,234 or 1.234
- 🪶 Lightweight own localization with one JSON file per language
- 📏 Every screen tested in both languages, also with the longest numbers

#### **v1.5.5** | Transitions & Polish _(November 24, 2026)_

<small>

- 🎞️ Smooth transitions and animations in the menus
- 🚀 Hangar: the platform slides out and the next ship family slides in
- ⬇️ Highscore bar slides in from the top, swipe hint arrows sway
- ✨ Small fixes and polish

</small>

#### **v1.5.4** | UI Colorways _(November 23, 2026)_

<small>

- 🎨 Six UI colorways to choose from in the settings, on a screen of their own with a card per colorway in its main colors
- 🧪 "TOXIC": black, toxic green and amber, the look so far
- 🕹️ "CLASSIC": the orange look of the 2020 original
- 🌙 "MIDNIGHT": midnight blue, cyan and amber
- 🌌 "NEBULA": violet, magenta and light yellow
- 🌊 "LAGOON": anthracite, turquoise and cream
- 🌸 "PASTEL": midnight blue, pink and cream

</small>

#### **v1.5.3** | Achievements _(November 19, 2026)_

<small>

- 🏆 Twelve achievements that count and unlock in the game
- 🪙 Coin rewards to claim on the achievements screen, counted on the medal in the main menu
- 🔔 Popup during the run when an achievement unlocks

</small>

#### **v1.5.2** | Credits, Achievements & Collectibles Screens _(November 19, 2026)_

<small>

- 🎬 Credits screen with the team, contributors, assets and licenses
- 🏅 Achievements screen with examples (achievements follow in v1.5.3)
- 📦 Collectibles screen with placeholders (collectibles follow in v1.8.0)
- 🐛 Fixed a new run from "Play again" counting the time the scene took to load

</small>

#### **v1.5.1** | UI Overhaul _(November 18, 2026)_

<small>

- 🎨 UI overhaul
- 🔤 Switch all UI text to TextMeshPro (needed for localization in v1.6.0)
- ✒️ New fonts implementation (Audiowide and Exo 2)
- 🏷️ Words on buttons and titles as text instead of images
- 📱 Layout fits narrow and wide displays
- 📷 Safe area support for notches and camera cutouts
- 🎚️ Separate volume for music and effects
- ⏱️ Time, distance and highscore progress of every run
- 🔁 Play again or open the hangar right from the death screen
- 🧹 Clean up unused UI images
- 🏆 Leaderboard button is now a symbol next to the highscore
- 🖼️ UI images in a sprite atlas, compressed and drawn in fewer batches
- 🧰 Updated the Unity Pipeline package to 1.0.0 for the Unity CLI

</small>

### **v1.5.0** | Refactoring _(October 16, 2026)_

- 🔧 Reworked and Refactored all Game Engine and Development related things
- 🔊 Audio settings menu connects itself to the audio system
- 🚦 One game state for menu, hangar, run, pause and death
- 🔗 Buttons connected in code instead of in the scene
- 🧩 GameManager split into smaller classes
- ⚡ Editor enters Play Mode without a domain reload, over ten times faster
- 📱 Performance measured on a phone

#### **v1.4.13** | Floating Origin _(October 14, 2026)_

<small>

- 🎯 Ship and world move back to the origin every few thousand units, so long runs stay precise

</small>

#### **v1.4.12** | Performance & Assets _(October 14, 2026)_

<small>

- 🖼️ Textures imported no larger than they are shown, for a smaller app
- ⚡ HDR off, the game uses no post-processing
- ⚙️ One quality level for mobile instead of Unity's six presets
- 🖼️ Full texture resolution, with textures imported one size smaller for a smaller app
- 💡 Shadows and additional lights off, the game uses neither
- 🧹 Incremental garbage collection, spread over several frames instead of one long pause
- 📱 No longer requires the OpenGL ES extension pack, which the game does not use
- 🗑️ Removed leftover define symbols, a missing settings object and unused built-in shaders
- 🧰 Editor saves prefabs only when asked, copied assets get the next free number without a space
- 📁 UI images sorted into folders by year of origin
- ☄️ Asteroids and coins spin evenly, without an animator on each

</small>

#### **v1.4.11** | Tools & Tests _(October 9, 2026)_

<small>

- 💻 VS Code connected to Unity again, with real errors and debugging
- 🧰 Editor menu for testing: reset the save, add coins, unlock all ships, invincibility
- 🧪 Test checks the button calls, scripts and references in the scene
- 🧪 PlayMode test for a run with a crash and a revive

</small>

#### **v1.4.10** | UI Screens _(October 9, 2026)_

<small>

- 🪟 Menus switch on and off instead of sliding, each on its own canvas

</small>

#### **v1.4.9** | Spawning & Camera _(October 9, 2026)_

<small>

- 🔧 One spawner for the track and the asteroid fields instead of two near copies
- 🐛 Fixed the first speed-up of a run coming too early
- ⏩ Faster start speed (13 instead of 11)
- 🎥 Camera takes the ship's speed instead of computing its own, the same at any frame rate
- 💥 Camera stops behind the wreck after a crash, so the explosion stays in view
- 🐛 Fixed coin dust and crash explosions staying in the scene after they have played
- 🐛 Fixed the ship getting stuck on one asteroid instead of crashing
- 🧪 Test checks the obstacle and coin tags of every track section

</small>

#### **v1.4.8** | Ship Data _(October 8, 2026)_

<small>

- 🗃️ One data asset per ship with family, price and price tag, read by the hangar
- 🚀 Ship models in the ship data instead of in the scene
- 🔥 Engine flames in the ship data, switched the same way for every ship
- 💾 Save stores ships by ID, older saves start over

</small>

#### **v1.4.7** | Save System _(October 8, 2026)_

<small>

- 💾 Everything saved in one file with a version number, audio settings included
- 🔧 Save rules from v1.4.1 moved out of the GameManager
- 🧪 EditMode tests for new installs, invalid ships, purchases and coins after a revive

</small>

#### **v1.4.6** | Swipe Controls _(October 7, 2026)_

<small>

- ⏱️ Lane changes take the same time at any frame rate
- 🗑️ Removed the unused ship animator and its tilt clips
- 📏 Swipe distance in millimeters, the same on every screen
- 🐛 Fixed short, quick swipes getting lost
- ↔️ Only mostly sideways swipes change lanes
- 👆 Input prepared for double taps and vertical swipes

</small>

#### **v1.4.5** | Pause, Code Style & 60 FPS _(October 7, 2026)_

<small>

- ⏸️ One shared pause state that only pauses during a run
- ⌨️ Removed the unused Escape key binding from the UI input
- 🔧 All scripts follow Unity's C# style guide
- 🏷️ Consistent names for scene objects and project files
- 📁 Project folders sorted by asset type
- 🗂️ Scene hierarchy grouped by role, unused components and tags removed
- 📱 Auto-pause when the app goes to the background
- ⚡ 60 FPS on Android instead of 30
- 🐛 Fixed the Unity logo showing as the app icon on Android
- 🏷️ App name is now "Space Escaper"

</small>

#### **v1.4.4** | Bug Fixes & Music Pause _(October 6, 2026)_

<small>

- 🐛 Fixed revive crashing the ship again right away
- 🐛 Fixed the blurry "Use new Sound" label in the settings
- 🎵 In-game music now pauses on death and continues after a revive

</small>

#### **v1.4.3** | Project Cleanup _(October 6, 2026)_

<small>

- 🗑️ Removed leftover Google Play Games files and the unused Google package registry
- 🗑️ Removed an unused duplicate settings component
- 🔧 Removed debug logs, empty update methods and unused imports
- 🏷️ Replaced the leftover tutorial app ID for desktop builds

</small>

#### **v1.4.2** | Input System & Engine Flame Fix _(October 5, 2026)_

<small>

- 🎮 Switched from the legacy Input Manager to the new Input System
- ⌨️ Added arrow key controls for testing in Play Mode
- 🐛 Fixed the missing engine flame on the Freeter

</small>

#### **v1.4.1** | Bug Fixes & Shop Prices _(October 5, 2026)_

<small>

- 🐛 Fixed purchased ships not being saved
- 🐛 Fixed invisible ship and crash on first launch
- 🐛 Fixed hangar showing the wrong ship and engine flame
- 🐛 Fixed highscore differing from the displayed score
- 🐛 Fixed coins being counted twice after a revive
- 🐛 Fixed missing click sounds on most buttons
- 💰 Rebalanced ship prices to the actual coin income (250 / 750 / 1250)

</small>

### **v1.4.0** | Audio System Rework _(September 10, 2026)_

- 🔊 Reworked the whole Audio System
- 🔀 Added audio toggle to switch between classic and new music/SFX
- 🎚️ Added master volume slider to the settings menu
- 🎵 New main menu music: **"Nerous Spaceport"**
- 🎵 New in-game music: **"Striving Through Space"**
- ⬆️ Switched Unity Version from **6000.2.6f2** to **6000.6.0f1**
- 🖼️ Switched Render Pipeline from **Built-in** to **URP 17.6.0**

#### **v1.3.2** | Refactoring _(January 18, 2026)_

<small>

- 🔧 Project refactoring and cleanup
- 🗑️ Removed Google Play Games integration
- 🗑️ Removed Unity Ads integration
- 🐛 Fixed MobileInput touch handling bug
- 🐛 Minor bug fixes and code improvements
- 📦 Cleaned up unused packages

</small>

#### **v1.3.1** | Unity Update _(January 17, 2026)_

<small>

- ⬆️ Updated project to Unity 6000.2.6f2
- 🔄 Migrated from Unity 2019.4.41f1
- 🛠️ Fixed deprecated API calls
- ✅ Ensured Unity 6 compatibility

</small>

### **v1.3.0** | UI & Vagor _(February 14, 2021)_

- 🎨 Full UI overhaul with improved layout and readability
- 🎨 Refined color palette for visual consistency
- 🚀 New playable spaceship: **Vagor**
  - 3 unique skins
  - Available in in-game shop
- 🛠️ Internal UI refactoring for future expansions

### **v1.2.0** | Leaderboard & Balancing _(November 13, 2020)_

- 🏆 Added global highscore leaderboard
- 💰 Rebalanced in-game shop prices
- ⚙️ Backend adjustments for leaderboard data

### **v1.1.0** | Content & Performance _(November 12, 2020)_

- 🧱 Added 10 new obstacles
- ☄️ Added 11 new asteroid chunks
- ⚡ Performance optimizations
- 🐛 Bug fixes and stability improvements

### **v1.0.0** | Initial Release _(October 15, 2020)_

- 🎉 First public release
- 🚀 Endless runner gameplay in space
- 🏆 Highscore system
- ☄️ Dodge asteroids and space debris
- 🪙 Collect coins during runs
- 🚀 Buy ships and unlock skins
- 🎮 Core controls and UI implemented

#### **v0.0.1** | Concept _(July 21, 2020)_

<small>

- 💡 Initial idea and concept development

</small>
