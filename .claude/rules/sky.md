---
paths:
  - "Space-Escaper/Assets/**/Skybox/**"
  - "Space-Escaper/Assets/Shaders/Sky*.shader"
  - "Space-Escaper/Assets/Shaders/Space.hlsl"
  - "Space-Escaper/Assets/Scripts/World/SkyPicture.cs"
---

# Himmel, Licht und Dunst

**Himmel, Licht und Dunst** (neu in v1.7.0, von Claude nach Look 8 gebaut, Moritz, 25.12.2026: „noc hetwas subtler wie
im bild“): ein tiefblauer Schein, wo die Strecke verschwindet, runde Sterne, ganz schwache Wolken und ein Planet mit
Ring, dazu eine etwas wärmere Sonne, blauere Schatten und Dunst über allem, was weit weg ist.

- **Himmel:** `Materials/Skybox/2026/Sky.mat` (`ANIMO/Sky`) an den `Skybox`-Komponenten aller Kameras und in den
  Lighting-Einstellungen, dort nur für die Scene View. Alles darin ist gerechnet, ohne Bild: Sterne bleiben in jeder
  Auflösung rund und scharf. Regler für Schein, Wolken, Sterne und den Platz des Planeten stehen am Material. Ihn
  beleuchtet die Sonne der Szene. Sterne und Wolken liegen auf zwei flachen Bildern, eins passt zur Kamera im Run, eins
  zum Menü, dazwischen liegt eine Naht, die nur beim Schwenk am Start kurz durchs Bild läuft. Die Kamera der Fundstücke
  (seit v1.8.0) schaut waagrecht, 16° nach links, so steht kein Planet hinter dem Stück (`collectibles.md`).
- **Der Schein und der Dunst haben dieselbe Farbe:** die Fog-Farbe der Szene (Window > Rendering > Lighting >
  Environment, Mode „Linear“, 40 bis 330 Einheiten). `Space.hlsl` rechnet daraus für jede Blickrichtung, wie blau es
  dort ist, so verschwindet Entferntes genau im Himmel dahinter. Ohne Fog wäre auch der Schein weg, das prüft
  `SceneTests`. Die Shader der Welt (`Asteroid`, `Coin`, `CoinGlow`) nehmen `GetHaze` statt Unitys `MixFog`, pro
  Eckpunkt. Ein neuer Shader für etwas Entferntes braucht es auch.
- **Neben der Strecke** (ab 9 Einheiten) liegt der Dunst so tief, als wäre alles 110 Einheiten weiter weg. Daran erkennt
  man Hintergrund und Hindernis, ohne eigene Materialien.
- **Licht:** Sonne `#FFFAF4` mit 1,05, ihre Richtung ist die alte. Umgebungslicht als Gradient (`#6C7C9C`, `#5C698C`,
  `#3F4565`), bis dahin kam es aus Unitys Standard-Himmel.
- **Nur einmal gerechnet** (seit v1.7.1, Moritz, 27.12.2026: „Ja hört sich gut an. Mache das“): Pro Pixel kostet der
  Himmel 109 Anweisungen, an Sternen und Planet bis zu 72 mehr, und im Run sind im Mittel 83 % der Pixel Himmel. Nach
  dem Schwenk am Start steht die Kamera aber fast still. `SkyPicture` an jeder Kamera malt ihn deshalb in ein Bild und
  zeigt danach nur noch das (`ANIMO/SkyPicture`, eine Textur). Was das spart, steht unter `rendering.md`.
  - **Das Bild** zeigt die Richtung, in der die Kamera zur Ruhe kommt (`CameraMotor.RestingRotation`), in der vollen
    Auflösung des Bildschirms und an jedem Rand 4 % weiter, so reicht es auch im Kamera-Shake. Es entsteht in 16
    Streifen, einer pro Frame, und belegt bei 1080 × 2400 12,6 MiB. Es gibt immer nur eins.
  - **Schaut die Kamera weiter weg,** also in den ersten 4 s eines Runs, rechnet sie den Himmel wie bisher.
  - **Neu gemalt** wird, wenn sich Ruhelage, Sichtfeld, Auflösung, Fog-Farbe oder Sonne ändern und wenn die App aus dem
    Hintergrund kommt, im Editor auch nach jeder Änderung am Material. Liest `Sky.shader` noch etwas anderes, gehört es
    in `SkyPicture.View`.
  - **Eigene Werte im Shader** (`_PicturePixel`, `_PictureSun`): URP schreibt seine globalen (`_ScreenParams`,
    `_MainLightPosition`) nur, wenn es glaubt, sie hätten sich geändert. Überschriebe das Bild sie, bliebe das für die
    ganze Welt stehen.
  - **Verglichen** im selben Frame (`sky_compare.cs`): in Ruhe höchstens 3 von 255 Stufen anders, das ist die Körnung.
    Solange sich die Kamera noch leicht dreht, weichen 0,2 % der Pixel ab, alles Sterne, auch vergrößert kaum zu sehen.
- **Der von 2020** (`Background.mat`, `Textures/Skybox/Background.png`) ist der des Classic Mode.
- **Bilder und Skripte** liegen in `Space-Escaper/Recordings/Sky/`, den Ordner ignoriert Git.
