---
paths:
  - "Space-Escaper/Assets/**/Hangar/**"
  - "Space-Escaper/Assets/**/Spaceport/**"
  - "Space-Escaper/Assets/Scripts/World/Hangar.cs"
  - "Space-Escaper/Assets/Scripts/World/Spaceport.cs"
  - "Space-Escaper/Assets/Shaders/Hangar.shader"
  - "Space-Escaper/Assets/Shaders/Spaceport.shader"
  - "Space-Escaper/Assets/Shaders/Power*.shader"
  - "Space-Escaper/Assets/Shaders/SoftShadow.shader"
---

# Hangar und Raumhafen

## Hangar und Plattform

**Hangar und Plattform** (neu in v1.7.0, auf Wunsch von Moritz von Claude gebaut, 26.12.2026: „So wie du gemacht hast
ist fein“): dieselben Maße und Teile wie 2020, nur mit gebrochenen Kanten, echten Fugen, Lüftungsgittern und Lampen. Der
kleine Affe an der rechten Wand (Suzanne aus Blender) hängt dort seit 2020 und bleibt genau so. Das Prefab ist
`Prefabs/Hangar/2026/Hangar.prefab` mit `Building` und `Platform`, die Modelle liegen samt `.blend` in
`Models/Hangar/2026/`.

- **Farben kommen direkt aus PixPal** (`Textures/PixPal/2026/`): Jede Fläche zeigt mit ihrer UV-Map auf ein Feld der
  Palette, `ANIMO/Hangar` liest es pro Eckpunkt, auch das Leuchten der Lampen.
- **Das Licht steckt im Mesh,** in der Vertexfarbe: wie offen eine Stelle ist (Rot), wie viel Licht der Lampen sie
  bekommt (Grün), gebrochene Kanten (Blau) und ein Zufall pro Platte (Alpha). Wer Kisten, Wände oder Lampen verschiebt,
  baut das Modell deshalb neu. Auch der weiche Schatten unter dem Schiff liegt so in der Plattform, dort, wo das Schiff
  steht.
- **Die Lampen am Fenster spiegeln sich im Metall.** Wo das Fenster steht, weiß der Shader nur aus `_Window` am
  Material, in Weltkoordinaten. Wer den Hangar verschiebt, ändert sie mit.
- **Den Schatten der Plattform auf dem Boden** zeichnet `ANIMO/SoftShadow`, ihr zweites Material. Er ragt 1 Einheit über
  ihren Rand und zählt bei der Fahrt mit (siehe `shop.md`).
- **Vorn stehen keine Kisten mehr** (seit v1.7.1, Moritz, 27.12.2026): Durch die zwei vorn links fuhr die Plattform auf
  16:9 und Tablets hindurch. Der Platz zwischen ihr und der Kamera bleibt deshalb frei.
- **Gemessen** im Editor, im Wechsel mit dem alten: 9 statt 8 Draw Calls und mit dem ARISTOCRAT 37.000 statt 20.000
  Dreiecke. Pro Pixel 114 statt 92 Anweisungen, zwei Texturen wie bisher. Auf dem Handy ist noch nichts gemessen.
- **Den von 2020** (`Hangar2.fbx` mit `HangarAlternative.mat`) zeigt der Classic Mode. Seine Quelle ist
  `Models/Hangar/Hangar.blend`: ohne ihren Solidify-Modifier, der erst 2021 dazukam, Punkt für Punkt dasselbe Gebäude.
- **Neu bauen:** Die Skripte liegen mit einem Vergleichsbild in `Space-Escaper/Recordings/Hangar/`, den Ordner ignoriert
  Git, die Schritte stehen dort in `Scripts/Anleitung.md`.

## Raumhafen

**Raumhafen** (neu in v1.7.0, auf Wunsch von Moritz von Claude gebaut, 26.12.2026): dieselbe Station wie 2020, am
Original vermessen, mit gebrochenen Kanten und wenigen Fugen. Das Prefab ist `Prefabs/Spaceport/2026/Spaceport.prefab`
(Skalierung 1 statt 20), das Modell liegt samt `.blend` in `Models/Spaceport/2026/`. Seitdem zeigt das Spiel kein
Modell, kein Material und keine Textur von 2020 mehr.

- **Hangars im Ring** (Moritz: „mehrere Hangar eingänge“, sie „sollen schon so passen wie auch unsere hangar“): An jeder
  der vier Speichen sitzen drei, gebaut wie der echte im Kleinen, mit Lampenrahmen, rotem Fuß, Rippen, Kisten und
  Plattform. Die drei vorn sind offen, rechts steht ein FREETER und links ein VAGOR. Die anderen haben geschlossene
  Tore, man sieht sie höchstens von der Seite.
- **Die Stadt** (Moritz: „so ein bisschen ne stadt“) sind die zehn Gebäude von 2020 mit beleuchteten Fenstern,
  dazwischen 25 kleine Häuser, Brücken und Masten mit blinkenden Lampen.
- **Die Energie** (Moritz: „so power source“) kommt aus der Kugel, die sechs Klauen halten. Lichtpulse laufen von dort
  durch Säule, Stadt und Speichen bis zu den Hangars und Ringen. Wie weit der Weg bis zu einer Stelle ist, steht im Mesh
  (dritte UV-Map, y), den Rest rechnet `ANIMO/Spaceport` aus der Zeit, ohne Skript. Die Kugel zeichnet
  `ANIMO/PowerCore`, den Schein darum `ANIMO/PowerGlow`.
- **Keine Fensterbänder in den Ringen** (Moritz: „die schwarz gelben streifen [...] gefallen mir nicht so“). Auch das
  weiße Band der Säule ist jetzt eine einzige dunkle Scheibe, sonst ginge davor das „PER“ im Logo unter.
- **Das Licht steckt im Mesh** wie beim Hangar, hier auch, wohin die Sonne scheint (dritte UV-Map, x). In den Hangars
  scheint sie überall hin wie im echten, sonst wären sie zu dunkel. Wer Häuser oder Hangars verschiebt, baut das Modell
  neu.
- **Er krümmt sich nicht mit der Welt,** das geflogene Schiff schon. Der Landeplatz liegt deshalb so tief, dass die Füße
  ihn berühren (`bend` in `spaceport_mesh.py`). Die geparkten Schiffe haben `SpaceportShips.mat`, denselben Shader wie
  die Station.
- **Fehlt einem Mesh eine UV-Map,** die der Shader liest, bekommt er unter D3D11 nicht 0, sondern seine letzte
  vorhandene. Die geparkten Schiffe leuchteten so gelb und türkis, bis `_SunEverywhere` an ihrem Material die dritte
  ersetzte.
- **Gemessen** im Editor im Menü, im Wechsel mit dem alten: 12 statt 8 Draw Calls, im ganzen Bild 91.000 statt 184.000
  Dreiecke und 125.000 statt 175.000 Eckpunkte. Pro Pixel 103 statt 92 Anweisungen und zwei Texturen statt einer. Auf
  dem Handy ist noch nichts gemessen.
- **Der von 2020** (`NerousSpaceportLowPoly.fbx`) ist die Quelle für den des Classic Mode.
- **Neu bauen:** Die Skripte liegen mit einem Vergleichsbild in `Space-Escaper/Recordings/Spaceport/`, den Ordner
  ignoriert Git, die Schritte stehen dort in `Scripts/Anleitung.md`.
