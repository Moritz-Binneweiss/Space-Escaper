---
paths:
  - "Space-Escaper/Assets/Settings/**"
  - "Space-Escaper/Assets/Shaders/**"
  - "Space-Escaper/Assets/Scripts/Game/FrameRate.cs"
  - "Space-Escaper/Assets/Scripts/Game/AdaptiveResolution.cs"
  - "Space-Escaper/Assets/Scripts/Game/ResolutionControl.cs"
  - "Space-Escaper/ProjectSettings/QualitySettings.asset"
  - "Space-Escaper/ProjectSettings/GraphicsSettings.asset"
---

# Rendering (URP) und Bildrate

Das Projekt lief bis September 2026 auf der Built-in Render Pipeline und wurde auf **URP** umgestellt (seit v1.7.0
Version 17.7.0). Die Migration ist abgeschlossen: Das URP Asset liegt unter
`Assets/Settings/UniversalRenderPipeline.asset` (Renderer: `UniversalRenderer.asset`) und ist in Project Settings >
Graphics zugewiesen, alle Materialien sind konvertiert.

**Eine Qualitätsstufe, „Mobile“** (seit v1.4.12). Bis dahin gab es die sechs Stufen aus Unitys Vorlage für die Built-in
Pipeline, „Fastest“ bis „Fantastic“. Genutzt hat das Spiel nur „Fastest“: Android, der Editor und alle anderen
Plattformen standen darauf. „Mobile“ ist diese Stufe unter neuem Namen und zeigte dasselbe (im Edit Mode gerendert:
Haupt- und Hangar-Kamera bitgleich). Danach kam Texture Quality „Full Res“ dazu, siehe `textures.md`.

- **In URP regelt die Stufe wenig.** Was auf dem Handy Leistung kostet, steht im URP-Asset, das die Stufe nutzt: Render
  Scale, MSAA, HDR, Schatten und Lichter. Die Stufe selbst bestimmt hier nur Texture Quality (siehe `textures.md`),
  anisotropes Filtern (aus) und vSync (aus, auf Android ohne Wirkung, siehe „Bildrate“).
- **Werte für Dinge, die das Spiel nicht hat,** stehen auf Unitys mittleren Werten statt auf denen von „Fastest“: LOD
  Bias 1 statt 0,3, Skin Weights 2 Bones statt 1, Particle Raycast Budget 256 statt 4. Es gibt keine LODs und keine
  Modelle mit Knochen, und die einzige Partikel-Kollision (Debris der Explosion von 2020) rechnete genau, ohne Budget
  (geprüft in v1.4.12: die Szene und alle 120 Prefabs und Modelle, die sie nutzt). Seit der neuen Explosion (v1.7.0)
  kollidiert kein Partikel mehr. Mit den alten Werten sähen neue Inhalte ab dem Remaster (v1.7.0) still schlechter aus.
- **Ändern** in Project Settings > Quality oder per Code wie das Quality-Fenster: `SerializedObject` auf
  `ProjectSettings/QualitySettings.asset`, danach `AssetDatabase.SaveAssets()`. So in v1.4.12.
- **Mehr Stufen erst mit Grund,** etwa wenn nach dem Remaster schwache Handys ruckeln: dann je Stufe ein eigenes
  URP-Asset, und das Spiel wählt die Stufe beim Start nach dem Gerät. Ein Grafikmenü im Spiel ist nicht geplant
  (Entscheidung Oktober 2026).
- **Ziel** (Moritz, 27.12.2026): „min 60FPS performance auf jedem gerät“. Was man kaum sieht, darf dafür wegbleiben.
  Statt „Low/Mid/High“ gibt es deshalb ein Optimum für alle.

## Bildrate

**Bildrate: 60 FPS** seit v1.4.5. `FrameRate.cs` setzt `Application.targetFrameRate` einmal beim Start, vor der ersten
Szene (`RuntimeInitializeOnLoadMethod`). Ohne Ziel rendert Android fest mit 30 FPS, vSync ignoriert es dort. „Optimized
Frame Pacing“ bleibt aus, siehe `measuring.md`. Im Editor gilt das Ziel nur fürs Game-Fenster.

- **Displays mit 90 oder 144 Hz** (seit v1.7.1): Passt das Ziel nicht glatt in die Bildwiederholrate, rundet Unity laut
  Doku ab, aus 60 würden bei 90 Hz 45 FPS. Im Unity-Forum melden das mehrere. Kann ein Display so eine Rate, bittet das
  Spiel Android deshalb um 60 Hz (`preferredRefreshRate` am Fenster, vor Android 14 muss es genau eine Rate des Displays
  sein) und strebt selbst 90 an: Das ergibt 60 bei 60 und 120 Hz, 90 bei 90 und 72 bei 144, also nie weniger als 60,
  auch wenn Android den Wunsch nicht erfüllt. Handys mit nur 60 und 120 Hz bleiben bei 60 und bitten um nichts.
- **Geprüft** sind die Regeln (`FrameRateTests`) und die Java-Aufrufe gegen das Android-SDK. Auf einem Handy mit 90 Hz
  ist es noch nie gelaufen. `Screen.SetResolution` ändert die Bildwiederholrate laut Doku nur unter Windows.

## Die Auflösung regelt sich selbst

**Die Auflösung regelt sich selbst** (seit v1.7.1): Schafft ein Handy keine 60 FPS, zeichnet es die 3D-Welt mit 90, 80
oder 70 % der Auflösung (`renderScale` im URP-Asset). Die UI bleibt immer scharf.

- **Die Regeln** stehen in der einfachen Klasse `ResolutionControl`. Es zählt der Schnitt jeder halben Sekunde ohne
  ihren längsten Frame. Liegt er zweimal hintereinander unter 57 FPS oder einmal unter 45, geht es herunter, gleich auf
  die Stufe, die danach reichen müsste. Spart das keine 10 %, bremst der Prozessor, dann geht es wieder hoch. Nach 5 s
  ohne Ruckeln versucht sie eine Stufe mehr. Jede Wartezeit verdoppelt sich, bis 5 Minuten, so wechselt das Bild nicht
  ständig.
- **`AdaptiveResolution`** unter `Systems` gibt ihr die Frames, außer denen in der ersten Sekunde einer Szene und 1,5 s
  nach einem Crash. Was das Handy schafft, bleibt über das Neuladen der Szene bekannt. Im Editor ist sie aus: Er ruckelt
  aus eigenen Gründen, und das Asset behielte den Wert nach dem Play Mode. Beim Laden der Szene stellt sie ihn dort auf
  1, ein Skript, das ihn ändern will, tut das danach.
- **Simuliert** an 28 Handys mit je 6,6 Minuten Spiel, auf einem echten noch nicht gemessen: Reicht der Grafikchip bei
  voller Auflösung nur für 28 FPS, werden es im Mittel 52, einem noch viel langsameren hilft es nicht immer. Bremst der
  Prozessor, bleibt die volle Auflösung.
- Unitys Dynamic Resolution ginge auf Android nur mit Vulkan.

## Kamera und Kantenglättung

**HDR ist aus** (seit v1.4.12, `m_SupportsHDR` im URP-Asset, das die Qualitätsstufe nutzt). Ohne Post-Processing
brauchte nichts den größeren Wertebereich. HDR ließ URP nur in eine Zwischentextur rendern und diese am Ende in den
Bildschirm kopieren (`BlitFinalToBackBuffer`, im Editor gezählt: mit HDR in jedem Frame, ohne keinmal). Ohne HDR kann
die Kamera direkt in den Bildschirm rendern, das spart auf dem Handy die Kopie und ihre Bandbreite. Mit 4x MSAA (seit
v1.7.1) geht das nur noch, wo das Handy die Kantenglättung selbst auflöst (`SystemInfo.supportsMultisampleAutoResolve`
und `supportsMultisampledBackBuffer`, nachgelesen in `UniversalRenderer.cs`). Im Editor nimmt URP dafür immer die
Zwischentextur, wie es auf Handys ist, zeigt erst der Test dort. Im Bildvergleich blieben Flammen, Menü und Hangar
gleich, bei der Explosion leuchten die Funken der ersten Zehntelsekunden etwas schwächer (unter 1 % der Pixel). An allen
drei Kameras steht HDR weiter an, das wirkt nur, wenn das Asset es erlaubt. Kommt Post-Processing dazu (etwa Bloom im
Remaster, v1.7.0), braucht es HDR wieder, dann Flammen und Explosion neu ansehen.

**Schatten und zusätzliche Lichter sind aus** (seit v1.4.12, im URP-Asset unter Lighting: „Cast Shadows“ des Main Light
aus, „Additional Lights“ auf „Disabled“). Das Spiel hat nur `Environment/DirectionalLight`, und das wirft keine
Schatten. Das Lights-Modul eines Partikelsystems in `BigExplosion` ist zwar an, hat aber kein Licht zugewiesen und
erzeugt keins. Trotzdem rechnete jeder beleuchtete Pixel beides mit: Für ein Licht ohne Schatten rendert URP eine leere
Shadow Map und schaltet `_MAIN_LIGHT_SHADOWS` trotzdem ein, so kommt es mit weniger Shader-Varianten aus.
`_ADDITIONAL_LIGHTS` startete in jedem Pixel eine Schleife über null Lichter. Jetzt sind beide Schlüsselwörter aus (nach
einem Kamera-Render ausgelesen), Haupt- und Hangar-Kamera rendern bitgleich wie vorher. Wie viel das auf dem Handy
spart, ist nicht einzeln gemessen, in v1.5.0 brauchte die GPU dort 5,5 bis 7 ms pro Frame (siehe `measuring.md`). Der
erste Build danach schrieb neue `m_Prefilter…`-Werte ins Asset, seit v1.5.0 im Repo: Builds lassen die Shader-Varianten
für Schatten und zusätzliche Lichter jetzt weg (siehe „Jeder Player-Build schreibt in zwei URP-Assets“). Kommen im
Remaster (v1.7.0) Schatten oder weitere Lichter dazu, beides hier wieder einschalten, sonst bleiben sie unsichtbar.

**Kantenglättung: MSAA 4x** (seit v1.7.1, `m_MSAA: 4` im URP-Asset und dieselbe Zahl in der Qualitätsstufe, sonst stellt
Unity beim Start um). Dabei färbt ein Dreieck auch Pixel, deren Mitte neben ihm liegt. Was es von seinen Ecken bekommt
(Licht, Lack, Dunst, Normalen), läuft dort über die Ecken hinaus, und an den Kanten stehen zu helle und zu dunkle
Punkte. Mit HDR und Bloom wurden daraus weiße Lichtbälle an den Asteroiden.

- **`centroid`** hält solche Werte im Dreieck, ein neuer Shader braucht es auch. Ohne bleiben die Position, aus der ein
  Shader Ableitungen rechnet, und der Platz im Rauschen. `BendWorld` hat es seit v1.7.2.
- **Facetten aus Ableitungen** (`Asteroid`, `ExplosionFire`, `PowerCore`) haben genau von der Seite gesehen keine
  Richtung, heraus kommt NaN. Das fängt `IsFinite` ab. Ein Vergleich wie `dot(n, n) > 0.5` reicht dafür nicht, den darf
  der Compiler umdrehen.
- **Gezählt** an 102 Momenten mit Fließkommawerten, mit 2x und 4x zusammen: vorher 188 Pixel NaN und rund 30 pro Bild
  unter null, nachher keiner. Ohne Kantenglättung blieb das Bild gleich, alte und neue Shader im selben Moment
  verglichen.
- **Bloom** bringt fast nichts, der Schein ist überall schon gezeichnet (verglichen in Menü, Hangar, Run und Explosion).
- **Was das Handy pro Bild rechnet,** gezählt an 19 Momenten als Pixel mal Anweisungen ihres Shaders, v1.7.0 ist 100:

  | | Run, erste 4 s | Run danach | Tunnel | Hangar | Menü | Explosion |
  |---|---|---|---|---|---|---|
  | nur das Bild vom Himmel | 100 | 32 | 100 | 82 | 61 | 69 |
  | dazu 4x, so ist es jetzt | 110 | 43 | 104 | 95 | 76 | 79 |
  | auf einem schwachen Handy (70 %) | 58 | 25 | 53 | 52 | 43 | 44 |

  4x allein kostet 4 bis 15 % mehr. Meta misst auf der Quest (Adreno) damit rund 10 bis 15 % mehr GPU-Zeit, das passt.
- **Am teuersten** ist kurz die Explosion (gut fünfmal so viel wie der Run), dann Hangar, Tunnel und Menü (2 bis 3-mal).
- **So wird gezählt:** `cost.cs` gibt jedem Shader eine Kopie, die ihre Pixel in einen Puffer zählt. In seinen eigenen
  Durchgängen lässt URP das nicht zu, das Skript zeichnet die Szene deshalb selbst (im Run auf 0,00 % der Pixel gleich).
- Bilder, Film und Skripte liegen in `Space-Escaper/Recordings/Graphics/`, den Ordner ignoriert Git, die Schritte stehen
  dort in `Scripts/Anleitung.md`.

## Shader

Shader-Verteilung: 26 Materialien auf `ANIMO/BendWorld` (seit v1.7.0 nur noch Modelle von 2020), seit v1.7.0 46 für
Münze, Münzstaub, Explosion, Flammen, Asteroiden, Hangar, Raumhafen, Schiffe und seit v1.8.0 die Collectibles (14 auf
`ANIMO/Asteroid`, 5 auf `ANIMO/Glow`, 5 auf `ANIMO/Ship`, je 3 auf `ANIMO/EngineFlame` und `ANIMO/CoinGlow`, je 2 auf
`ANIMO/ExplosionWreck`, `ANIMO/Coin`, `ANIMO/SoftShadow` und `ANIMO/Spaceport`, je 1 auf `ANIMO/ExplosionFire`,
`ANIMO/Dust`, `ANIMO/Hangar`, `ANIMO/PowerCore`, `ANIMO/PowerGlow`, `ANIMO/CardWindow`, `ANIMO/CardFoil` und
`ANIMO/Glass`), 8 auf URP Particles (Lit/Unlit, nur noch in den Effekten von 2020), 3 TextMesh Pro (dazu das Material in
jedem Font Asset), 1 auf `ANIMO/Sky` (der Himmel, das Material für sein Bild entsteht erst zur Laufzeit), 1 auf dem
eingebauten `Unlit/Texture` (der Sternenhintergrund von 2020, `Materials/Skybox/Background.mat`).

**Den Stencil nutzen seit v1.8.0 die Karten der Collectibles** (Bit 64, `collectibles.md`). Die Masken der UI zählen von
1 hoch und kommen da nie hin. Dafür müssen „Disable Depth and Stencil“ (Player Settings) aus und das „Depth Attachment
Format“ im Renderer auf „Default“ bleiben, sonst ragt der Planet aus seiner Karte. Der Deferred-Renderer bräuchte das
Bit selbst.

**Always Included Shaders** (Project Settings > Graphics) kommen in jeden Build, auch wenn nichts sie nutzt. Seit
v1.4.12 stehen dort nur noch Unitys Helfer für UI, Cubemaps und `Hidden/Compositing`. „Legacy Shaders/Diffuse“ aus der
Built-in Pipeline nutzte kein Material, und kein Shader fällt darauf zurück (`BendWorld` fällt auf URP/Unlit zurück).
Die drei Video-Shader sind ebenfalls raus, und „Video“ steht auf „Referenced“: Sie kommen nur mit, wenn eine Szene ein
Video nutzt, das Spiel hat keins. Die Einstellung allein nimmt sie nicht aus der Liste, das ging nur von Hand.

**Die Krümmung der Welt** steht seit v1.7.3 einmal, als `GetBend` in `Space.hlsl`: Entferntes sinkt mit dem Quadrat
seines Abstands zur Kamera. Jeder Shader, der sich mitkrümmt, zieht es von der Höhe seiner Eckpunkte ab (`positionWS.y
-= GetBend(positionWS, _Curvature);`). `_Curvature` bleibt eine Property an jedem Material und muss überall gleich sein.
Beim Umzug blieb der übersetzte Code von zehn Shadern bitgleich, in `BendWorld` wanderte nur ein Minuszeichen.

`Assets/Shaders/BendWorld.shader` ist der handportierte Curved-World-Shader (vorher Surface Shader, jetzt URP mit
ForwardLit / ShadowCaster / DepthOnly / DepthNormals). Wichtig bei Änderungen daran:

- Die Krümmung (`BendObjectPosition`) muss in **jedem** Pass angewandt werden, sonst passen Schatten und Tiefe nicht zur
  sichtbaren Geometrie. Im Built-in erledigte das `addshadow`.
- Property-Namen `_MainTex` und `_Curvature` sind bewusst URP-untypisch beibehalten (statt `_BaseMap`), damit die 26
  Materialien ihre Zuweisungen und Werte behalten. Beim Umbenennen wären sie alle weg.
- Alle Properties gehören in den einen `UnityPerMaterial`-CBUFFER, sonst bricht die SRP-Batcher-Kompatibilitaet.
- Graue Ecken (Vertexfarbe 128) gehören seit v1.7.2 zu flachen Flächen, deren Richtung der Shader selbst rechnet (siehe
  „Die Modelle von 2020“ in `classic-mode.md`).

## Bilder und Builds

**Bilder vorher und nachher** nimmt im Play Mode `unity command capture game_view` auf (`--source screen` ist der
Standard), über den Bildschirm wie auf dem Handy. Die Aufnahme rendert aber nicht neu, sie skaliert nur das Game-Fenster
auf `--width` und `--height`. Für echte Handy-Auflösung das Game-Fenster vorher auf eine feste Größe stellen (intern
`GameView.SetCustomResolution`, per Reflection), danach die alte Größe wieder wählen und die neue löschen
(`GameViewSizeGroup.RemoveCustomSize` erwartet den Gesamtindex). Ohne `--output-path` kommt das Bild als Base64 zurück.
Mit `--output-path` (absolut oder relativ zum Projektordner) speichert die CLI es dort, außerhalb von `Assets/` ohne
`.meta`. Zeit anhalten (`Time.timeScale = 0`), UI ausblenden und zuerst zweimal hintereinander aufnehmen: Beide Bilder
müssen gleich sein. So in v1.4.12 für HDR, je ein Bild mit und ohne `Camera.allowHDR` (720×1280, im 9:16-Fenster also
nur leicht hochskaliert), und für die Texturen in 1080×2400. Ein Kamera-Render in eine eigene Render Texture (`--source
camera`) ignoriert HDR.

**Jeder Player-Build schreibt in zwei URP-Assets:** in `UniversalRenderPipeline.asset`, welche Shader-Varianten er
weglassen darf (`m_Prefilter…`), und in `UniversalRenderPipelineGlobalSettings.asset` die Liste der Einstellungen, die
ins Spiel mitgehen (`m_RuntimeSettings`). URP schreibt beides bei jedem Build neu, der Stand in Git ändert an der APK
also nichts. Seit v1.4.5 ist der Stand des Android-Builds committet, vorher standen dort nur Standardwerte. Ändert ein
späterer Build die Dateien erneut, etwa nach Änderungen an Qualitätsstufen oder Renderer, den neuen Stand in einem
eigenen Commit aufnehmen, nicht vermischt mit inhaltlichen Änderungen.

- **Grafik-API auf Android:** nur OpenGL ES 3 (Player Settings, „Auto Graphics API“ aus). Unity setzt dabei seit 6.6
  immer ES 3.1 voraus, der Haken „Require ES3.1“ wirkt nicht mehr (`PlayerSettings.openGLRequireES31` liefert fest
  `true`, egal was in `ProjectSettings.asset` steht). „Require ES3.1+AEP“ ist seit v1.4.12 aus: Das Android Extension
  Pack bringt Geometrie- und Tessellation-Shader, kein Shader im Projekt nutzt sie. Die Pflicht stand trotzdem im
  Manifest (`android.hardware.opengles.aep`, required), und der Play Store bietet eine App dann nur Geräten mit AEP an.
  Vulkan kommt vorerst nicht dazu: In v1.5.0 zeigte es auf dem Handy das Bild fehlerfrei, brachte es aber einen Frame
  später aufs Display (siehe `measuring.md`).
