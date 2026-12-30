---
paths:
  - "Space-Escaper/Assets/Models/Ships/**"
  - "Space-Escaper/Assets/Materials/Ships/**"
  - "Space-Escaper/Assets/Prefabs/Ships/**"
  - "Space-Escaper/Assets/Textures/Ships/**"
  - "Space-Escaper/Assets/Shaders/Ship.shader"
  - "Space-Escaper/Assets/Shaders/EngineFlame.shader"
  - "Space-Escaper/Assets/Scripts/Ship/EngineFlame.cs"
  - "Space-Escaper/Assets/Scripts/Ship/LandingGear.cs"
  - "Space-Escaper/Assets/Scripts/Ship/PlayerShip.cs"
---

# Schiffe und Antriebsflammen

## ARISTOCRAT

**ARISTOCRAT** (neu in v1.7.0, alle drei Skins, auf Wunsch von Moritz von Claude gebaut, 26.12.2026: „Ja dann leg los
mit allen 3 skins für Aristocrat.“): dasselbe Schiff wie 2020, am Original vermessen, mit gebrochenen Kanten, echten
Fugen, Lüftern und Fenstern. `Models/Ships/2026/Aristocrat.fbx` (samt `.blend`) hat fünf Meshes, die drei Skins, die
Beine und den Schatten der Füße, die Prefabs liegen in `Prefabs/Ships/2026/`. Die Skins haben dieselbe Form und andere
Felder von PixPal, nur Skin 3 hat eigene Streifen (8.586 bis 8.894 Dreiecke).

- **Shader:** `ANIMO/Ship`, ein einziges Material (`Ship.mat`) für alle neuen Schiffe. Er ist der des Hangars mit
  Krümmung und liest aus PixPal auch den Glanz (`Attributes`): Lack glänzt kaum, Metall mehr, und Glas spiegelt den
  blauen Schein voraus. Er hat nur einen Pass, wie der der Münze. Die Collectibles nutzen ihn auch, mit eigenen
  Materialien (`collectibles.md`). Für sie gibt es `_WindowTest`, `_DstBlend` und `_Opacity`, an Schiffen bleiben sie
  auf „Always“, „Zero“ und 1, dann deckt der Shader wie zuvor.
- **Das Licht des Triebwerks** steht im Grün der Vertexfarbe, genau 1 heißt Glut. Wie hell es brennt, setzt
  `EngineFlame` für alle Schiffe (`_EngineLight`). Im Menü, im Hangar und nach dem Crash ist es 0, dann glimmt die Glut
  nur (`_Embers`).
- **Die Leiste hinter der Brücke** (Moritz: „ich hatte mir da mehr so eine leiste vorgestellt, ähnlich wie hier beim
  millenium falcon“): im Rumpf eine versenkte Glutfläche von Spitze zu Spitze mit feinen Rippen, dahinter
  `EngineBar.prefab`, ein kurzes Lichtband ohne Schweif. Es nutzt `ANIMO/EngineFlame`: `_GlowStraight` macht aus dem
  runden Schein ein Band, das sich mit dem Schiff neigt, und `_GlowAhead` lässt ihn nicht durch den Rumpf scheinen.
- **Beine** (Moritz: „herausfahren/ausklappen kann wenn es gelandet ist“, „einfach relativ gerade runter“): Aus vier
  Schächten der Unterseite kommen vier Stützen gerade nach unten. Auf dem Landeplatz und im Hangar steht das Schiff
  darauf, beim Start fährt `LandingGear` sie in 0,5 s ein, dabei schließen die Füße die Schächte. Die sitzen dafür
  weiter außen als 2020, die vorderen dort, wo die Hangar-Kamera links und rechts vom Cockpit unter das Schiff sieht.
  Den weichen Schatten der Füße zeichnet `ANIMO/SoftShadow`, er ist beim Start sofort aus.
- **Alle Füße enden 0,394 unter dem Drehpunkt,** so tief liegt der Landeplatz, das prüft `ShipCatalogTests`. Der Ständer
  im Hangar (`Environment/ShopShips`) steht seitdem so, dass sie die Plattform berühren: von der Kamera aus an derselben
  Stelle wie vorher, nur weiter weg und 1,26-mal so groß. Er ist um 1,5° gekippt und 0,17 zu hoch, denn Schiffe krümmen
  sich mit der Welt, der Hangar nicht.
- **Linien schmaler als 0,018** zerfielen im Run in Striche. Seit v1.7.1 hält die Kantenglättung sie zusammen, dünner
  sollten sie trotzdem nicht werden: Ein schwaches Handy zeichnet die Welt nur mit 70 % der Auflösung.
- **Gemessen** im Editor, im Run im Wechsel mit dem alten: rund 3 Draw Calls und 5.200 Dreiecke mehr, samt Leiste. Pro
  Pixel 99 statt 40 Anweisungen und zwei Texturen statt einer, das Schiff füllt aber nur wenige Prozent des Bilds. Auf
  dem Handy ist noch nichts gemessen.
- **Das von 2020** (`Prefabs/Ships/AristocratSkin1.prefab` usw. mit Modellen, Materialien und Paletten) zeigt der
  Classic Mode.
- **Neu bauen:** Die Skripte liegen mit einem Vergleichsbild in `Space-Escaper/Recordings/Ships/`, den Ordner ignoriert
  Git, die Schritte stehen dort in `Scripts/Anleitung.md`. `hull.py` hat die Bausteine für alle Schiffe,
  `aristocrat_mesh.py`, `freeter_mesh.py`, `ftr500_mesh.py` und `vagor_mesh.py` die Maße und Teile je eines.

## VAGOR

**VAGOR** (neu in v1.7.0, alle drei Skins, auf Wunsch von Moritz von Claude gebaut wie der ARISTOCRAT, 26.12.2026: „Ja
du kannst VAGOR als nächstes machen“): dasselbe Schiff wie 2020, am Original vermessen. `Models/Ships/2026/Vagor.fbx`
(samt `.blend`) hat die drei Skins in derselben Form (10.058 Dreiecke), Beine und Schatten. Shader, Material, Glut und
Beine sind die des ARISTOCRAT.

- **Alle Skins sind gleich groß,** wie Skin 2 und 3 von 2020, der erste war damals etwas schmaler und länger. Das Schiff
  hängt 0,1 höher über seinem Drehpunkt als 2020, so haben die Beine darunter Platz.
- **Wenige Fugen, keine schwarzen** (Moritz: „etwas weniger schwarze fugen“): drei pro Flügel, eine um die Nase und eine
  um jedes Triebwerk, das Cockpit steht in zwei großen Platten. Jede ist ein dunkler Ton des Lacks daneben (`seam`,
  `seam2` und `seam3` in `vagor_mesh.py`) und so hell beleuchtet wie die Platten (`soft` in `hull.py`), sonst wäre sie
  im Hangar doch schwarz.
- **Neu sind** Fugen, Stege in den Fenstern und Ringe mit Glut in den Düsen. Der Keil zwischen den Triebwerken ist
  rundum in der Farbe der Streifen, wie in der `.blend` von 2020. Im Spiel fehlten bis dahin seine Seiten, ihre Normalen
  zeigten nach innen.
- **Farben im Spiel vergleichen, nicht in der Palette:** Das blaue Umgebungslicht verschiebt sie, vor allem Blau. Das
  Feld für die Flügel (`#14719f`) ist deshalb nach Bildern aus dem Spiel gewählt.
- **Gemessen** im Editor, im Run im Wechsel mit dem alten: 1 Draw Call mehr, dafür 40.000 Dreiecke und 74.000 Eckpunkte
  weniger. Auf dem Handy ist noch nichts gemessen.
- **Den alten gibt es nicht mehr,** auch nicht im Classic Mode: Er kam erst mit v1.3.0 (siehe „Was zum Look von 2020
  gehört“ in `classic-mode.md`).

## FREETER

**FREETER** (neu in v1.7.0, alle drei Skins, auf Wunsch von Moritz von Claude gebaut wie die anderen beiden, 26.12.2026:
„Dann mach mal den Freeter“): dasselbe Schiff wie 2020, am Original vermessen. `Models/Ships/2026/Freeter.fbx` (samt
`.blend`) hat die drei Skins in derselben Form (7.119 Dreiecke), Beine und Schatten. Shader, Material und Glut sind die
des ARISTOCRAT.

- **Fugen nur zwischen großen Teilen** (Moritz: „mach ncith so viele schwarze streifen da rein“, danach „wie eben auch
  große teile an ei nschiff gebaut werden würden“): eine auf jeder Seite des glatten, runden Rings, wo eine Facette der
  Kuppel ihn trifft, und zwei an jeder Zinke. Sie sind schwarz wie beim ARISTOCRAT (Moritz: „damit es mehr oder weniger
  einheitlich ist“). Die Kuppel zeigt ihre Flächen über gebrochene Kanten, und die grauen Felder liegen tiefer.
- **Eine einzige Scheibe** läuft ohne Pfosten um die ganze Kanzel (Moritz: „einfach ein große scheibe“, „die ganze
  breite“).
- **Beine:** vorn zwei dünne dicht beieinander aus den zwei Kästen unter dem Cockpit, hinten zwei kräftige aus den
  dunklen Pyramiden der Unterseite. Die Stellen hat Moritz gewählt, die Teile gab es 2020 schon. Das Schiff hängt dafür
  0,17 höher über seinem Drehpunkt.
- **Zwei breite, offene Düsen,** dahinter ein Band aus Feuer statt einer runden Flamme (siehe „Antriebsflammen“).
- **Schwarzer Lack** bekommt in der Vertexfarbe nur 30 % Licht (`matt` in `hull.py`), sonst machte der Glanz der Sonne
  die Streifen von Skin 3 im Hangar grau.
- **Gemessen** im Editor, im Run im Wechsel mit dem alten: rund 1 Draw Call, 3.000 Dreiecke und 2.000 Eckpunkte mehr.
  Auf dem Handy ist noch nichts gemessen.
- **Der von 2020** (`Prefabs/Ships/FreeterSkin1.prefab` usw. mit Modell, Materialien und Paletten) zeigt der Classic
  Mode.

## FTR 500

**FTR 500** (neu in v1.7.1, auf Wunsch von Moritz von Claude gebaut, 26.12.2026: „wie eine andere variante des
freeters“): die vierte und letzte Familie im Hangar, nach den ersten beiden Skizzen des FREETER, eine von oben, eine von
unten. So heißt er überall (Moritz: „Ich würde ihn einfach als "FTR 500" nennen“), auch auf seinen Armen.
`Models/Ships/2026/Ftr500.fbx` (samt `.blend`) hat die drei Skins in derselben Form (6.118 Dreiecke), Beine und
Schatten. Shader, Material und Glut sind die des ARISTOCRAT.

- **Aus den Skizzen** kommen der Umriss und jede Linie: die beiden Arme mit „FTR“ und „500“, die doppelten Streifen, das
  V mit den zwei kleinen Düsen, die halbe Kuppel am Heck und unten das Kreuz mit den runden Luken. Neu sind Höhen und
  Farben und was die Teile sind: Das runde Viereck hinter der Kanzel ist der Deckel des Reaktors, hinter seinem Gitter
  glüht es.
- **Die Schrift** ist die der Skizze (Moritz: „könnten noch mehr angepasst sein an so wie es in meiner skizze damals
  war“): breite Buchstaben aus dünnen Strichen, der obere Balken des F schwebt, dem R fehlt der linke Strich, und die
  Nullen sind bauchig.
- **2,70 breit und 0,86 hoch:** Der erste Entwurf war 3,00 breit wie in der Skizze und nur 0,59 hoch, der flachste von
  allen, und wirkte dadurch auch zu breit (Moritz: „relativ flach“, „nicht etwas zu breit?“). Jetzt laufen die Arme als
  dicke Balken bis zum Heck, dazwischen steht das Deck höher und davor die Kanzel, und er ist 10 % schmaler (`WIDE` in
  `ftr500_mesh.py`).
- **Aus der Kanzel sieht man nach vorn** (Moritz: „das sollte schon gegeben sein“): eine einzige Scheibe vom Dach bis
  ganz nach vorn, darunter nur ein flaches Kinn.
- **Drei Beine,** vorn eins unter der Kanzel, hinten zwei aus den runden Luken. Das vordere steht so weit vorn, dass man
  im Hangar seinen Fuß sieht.
- **Eine große Flamme und zwei kleine,** die an den kleinen Düsen ohne Schweif (siehe „Antriebsflammen“).
- **Gemessen** im Editor, im Run im Wechsel mit dem FREETER: 2,5 Draw Calls und rund 300 Dreiecke mehr. Auf dem Handy
  ist noch nichts gemessen.

## Antriebsflammen

**Antriebsflammen** sind seit v1.7.0 neu, von Claude gebaut (Moritz, 25.12.2026: „flammen kannste erstmal so wie im look
8 machen, aber wird sich dann ändern wenn wir dann die schiffe gemacht haben“): heller Kern, orange Flamme, weicher
Schein und ein dünner Schweif. Sie liegen in `Prefabs/Ships/2026/`: `EngineFlame` ist die Flamme einer Düse,
`FlameAristocrat`, `FlameFreeter`, `FlameFtr500` und `FlameVagor` setzen sie an die Düsen ihrer Familie, VAGOR hat zwei,
der FTR 500 neben der großen zwei kleine ohne Schweif (`EngineFlameSmall`), der ARISTOCRAT dazu eine `EngineBar`, das
Lichtband hinter seiner Brücke, und der FREETER statt der runden Flamme ein `EngineBand`. Jedes `ShipData` verweist auf
die seiner Familie, die Skins teilen sie sich. Der `PlayerShip` setzt sie neben das Modell unter `Playership/Ship/Body`
und schaltet sie für jedes Schiff gleich, nur über das GameObject: aus im Menü und im Hangar, an vom Start des Runs bis
zum Crash und wieder nach einem Revive. Weil sie erst zur Laufzeit entsteht, kann die Szene sie nicht überschreiben. Bis
v1.4.7 lagen die Flammen im `Playership.prefab`, und ein versehentlicher Override in der Szene ließ den FREETER von
v1.4.0 bis v1.4.2 ohne sichtbaren Antrieb fliegen.

- **Das Feuer** ist ein einziges Mesh ohne Partikel (`Models/Ships/2026/EngineFlame.fbx` samt `.blend`, 714 Dreiecke).
  Seine Teile liegen darin in der Reihenfolge, in der sie gezeichnet werden: Schein, außen, Mitte, Kern. Deshalb ordnet
  Unity die Dreiecke beim Import nicht um („Optimize Mesh“ nur für die Eckpunkte). `ANIMO/EngineFlame` erkennt den Teil
  an der Vertexfarbe, lässt Streifen und Wülste nach hinten laufen, zerreißt die Spitze und dreht den Schein zur Kamera.
  Farben und Tempo stehen am Material.
- **Das Band des FREETER** (Moritz, 26.12.2026: „ein breiter streifen der sich nachsich nach hinten zieht“) ist dasselbe
  Feuer, nur flach und so breit wie beide Düsen (1.154 Dreiecke): mit ruhigerem Ende (`_Tongues` 0,2) und einem Schein,
  der als Streifen daneben liegt (`_GlowStraight`), nicht als Kugel darum. Sein Schweif ist 0,6 statt 0,2 breit.
- **Beim Einschalten** wächst das Feuer in 0,35 s aus der Düse (`EngineFlame.cs`), so lange braucht das Triebwerk im
  Startsound bis zur vollen Kraft. Genauso hell wird dabei die Glut an den neuen Schiffen: `EngineFlame` setzt dafür den
  globalen Shader-Wert `_EngineLight`, aus ist er 0.
- **Der Schweif** ist ein `TrailRenderer`, der 0,32 s des geflogenen Wegs zeigt. Einen Spurwechsel beginnt das Schiff
  sofort mit vollem Tempo, das gäbe eine harte Ecke. `EngineFlame` zieht deshalb in jedem Frame jeden Punkt zur Mitte
  seiner Nachbarn, so wird daraus eine Kurve (4 µs pro Schweif im Editor).
- **Gemessen** im Editor: 2,2 statt 0,9 zusätzliche Draw Calls, beim VAGOR 4,1 statt 1,9, und 884 Dreiecke mehr, beim
  VAGOR 1.662. Auf dem Handy ist noch nichts gemessen.
- **An ein neues Schiff anpassen:** ein Prefab mit einem `EngineFlame` (oder `EngineBand`) pro Düse. Platz und Größe
  stehen in echten Einheiten im Bau-Skript `flame_prefabs.cs`, es rechnet die Drehung und die Skalierung 0,085 von
  `Playership/Ship` ein. Es liegt mit dem fürs Mesh, Bildern und einem Video in `Space-Escaper/Recordings/Effects/`, den
  Ordner ignoriert Git.
- **Die von 2020** aus Partikeln (`Prefabs/Ships/FlameAristocrat.prefab` und `FlameFreeter.prefab`) zeigt der Classic
  Mode.
