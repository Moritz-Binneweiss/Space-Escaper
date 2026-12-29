---
paths:
  - "Space-Escaper/Assets/**/Explosion/**"
  - "Space-Escaper/Assets/Scripts/Ship/ShipWreck.cs"
  - "Space-Escaper/Assets/Shaders/Explosion*.shader"
  - "Space-Escaper/Assets/Shaders/Glow.shader"
---

# Explosion beim Crash

**Explosion beim Crash** (neu in v1.7.0, auf Wunsch von Moritz von Claude gebaut):
`Prefabs/Explosion/2026/Explosion.prefab`, eingetragen am `PlayerMotor`. Ihre Formen sind Midpoly, gezeichnet ist sie
halb realistisch (Moritz, 24.12.2026: „Midpoly aber semi realistisches aussehn“, „nciht nur stylised“). 15
Partikelsysteme zeigen 22 eigene Meshes (`Models/Explosion/2026/Explosion.fbx` samt `.blend`): Feuer und Rauch,
Wrackteile (Rumpf, Flügel, Gitterträger, Triebwerk, Tank, Splitter) und Brocken des Asteroiden, dazu Blitz, Schein,
Funken und Glut. Eine Druckwelle hat sie nicht, im Weltraum fehlt ihr die Luft.

- **Das Wrack ist das des Schiffs** (Moritz, 24.12.2026: „minimal individuell je nach schiff/skin“): Rumpfteile, Flügel
  und Splitter tragen seinen Lack, und die beiden Flügel haben die Form seiner Familie. Das Feuer ist bei allen gleich.
  Die zwei Farben und der Flügel stehen im `ShipData` (`Hull Color`, `Stripe Color`, `Torn Wing`), die Farben sind aus
  den Texturen der Schiffe abgelesen. Beim Crash gibt der `PlayerMotor` das geflogene Schiff an `ShipWreck` an der
  Wurzel der Explosion. Das setzt die Farben mit einem `MaterialPropertyBlock`, denn Partikel fasst der SRP Batcher
  ohnehin nicht zusammen, und tauscht das Mesh der Flügel. Das kostet einmal pro Crash 0,02 ms. Eine Explosion ohne
  `ShipWreck`, wie die von 2020, bleibt, wie sie ist.
- **Wo der Lack sitzt, steht in der Vertexfarbe:** Rot ist die Helligkeit, Grün der Anteil des Rumpflacks, Blau der der
  Streifen, Alpha der Schaden. Was weder Grün noch Blau hat, ist blankes Metall, Glas oder Stein in `_MetalColor`. Die
  Innenseiten der Rumpfteile sind Metall, die Flügel sind auf beiden Seiten lackiert.
- **Die Flügel sieht man bei jedem Crash:** Einer fliegt immer nach links weg, einer nach rechts. Ihr System `Wings`
  setzt zwei Teilchen mit „Burst Spread“ genau an die beiden Enden eines Kreisbogens. Ihre Meshes sind schon in Blender
  so gedreht, dass die lackierte Seite zur Kamera zeigt, und trudeln nur um die Blickachse, sonst sähe man sie von der
  Kante.
- **Feuer und Rauch** zeichnet `ANIMO/ExplosionFire` als durchsichtige Hüllen, in der Mitte dicht und am Umriss
  ausgefranst. Das Partikelsystem gibt über `Custom1` vor, wie heiß ein Ballen ist und wie weit er zerrissen ist, daraus
  rechnet der Shader das Licht wie auf Film: Heißes brennt zu Gelb und Weiß aus, Kühleres wird höchstens orange, denn
  Gelb hinter Rauch sieht oliv aus. Danach bleibt brauner, dann grauer Rauch. Umfärben geht am Material, das Abkühlen an
  den Kurven unter Custom Data.
- **Facetten kosten keine Eckpunkte:** Die Dreiecke eines Ballens teilen sich ihre Ecken (620 statt 3.708 Punkte), die
  flache Normale rechnet der Shader aus den Ableitungen der Position, und eine Zahl pro Dreieck (`nointerpolation`) gibt
  jeder Facette ihre eigene Hitze. Wie deutlich man sie sieht, regeln `_Facets` und `_FacetHeat`.
- **Das Wrack** zeichnet `ANIMO/ExplosionWreck`: verbeultes Metall mit Kratzern, Ruß und dem Glanz der Sonne, das Feuer
  beleuchtet es von der Seite, von der es kommt. An den Rissen glüht es. Lack glänzt weniger als Metall, und dunkler
  bekommt schwächere Kratzer, sonst ginge seine Farbe unter. Große Teile wachsen in den ersten 0,2 s aus dem Feuer
  heraus, sonst verdeckten sie es im hellsten Moment.
- **Die einzige Textur** ist `Textures/Explosion/2026/ExplosionNoise.png`: 256 × 256, nahtlos, vier Muster in vier
  Kanälen (Wölbungen, Flammen, Kratzer, Wolken), von drei Seiten aufgelegt. Sie ist unkomprimiert importiert (0,33 MiB
  mit Mipmaps), ETC2 mischte die Kanäle.
- **Vertex Streams,** in dieser Reihenfolge: Position, Normal, Color, UV, Custom1.xy, Velocity, StableRandom.x, beim
  Feuer dahinter Center.
- **Höchstens vier Meshes** zeigt ein Partikelsystem, ein fünftes lässt Unity mit einer Warnung weg. Das Wrack ist
  deshalb auf `Hull`, `Wings` und `Engine` verteilt.
- **Was nur leuchtet** (Blitz, Schein, Funken, Glut), addiert `ANIMO/Glow`, den auch Münzstaub und Flammen nutzen. Feuer
  und Licht schreiben keine Tiefe, was vorn liegt, legt `sortingFudge` pro System fest.
- **Alles rechnet lokal,** der Floating Origin verschiebt also nur die Wurzel. Alle drei Shader krümmen mit der Welt wie
  `BendWorld`. Read/Write ist am Modell an, denn Partikelsysteme lesen ihre Meshes auf der CPU.
- **Gemessen** im Editor (je dreimal 75 Frames im Wechsel, 720 × 1600): höchstens 15 zusätzliche Draw Calls, die von
  2020 braucht 7, höchstens 86.000 Dreiecke mehr statt 1.200 (die Szene hat dabei 218.000), 545 statt 599 Partikel,
  `ParticleSystem.Update` im Mittel 0,03 statt 0,12 ms, das Erzeugen einmalig 1,3 bis 1,6 statt 0,8 bis 1,2 ms. Lack und
  Flügel je Schiff kamen fast umsonst, davor waren es 14 Draw Calls. Ihre durchsichtigen Flächen decken den Bildschirm
  im Höhepunkt zusammen 2,7-mal, die von 2020 2,6-mal. Deren fünf Texturen (3,4 MiB) braucht das Spiel nicht mehr. Auf
  dem Handy ist noch nichts gemessen.
- **Cyan statt Feuer** zeigt der Editor in den ersten Frames, wenn die Shader gerade neu importiert wurden: So zeichnet
  Unity, bis die Variante übersetzt ist. Noch einmal crashen, dann stimmt es.
- **Die von 2020** (`BigExplosion.prefab` im Particle Pack) zeigt der Classic Mode. Der Umstieg auf URP hatte sie
  beschädigt, sie ist repariert (siehe „Effekte von 2020“ in `classic-mode.md`).
- **Neu bauen:** Die Skripte für Meshes (Blender), Rauschen und Sound (Python) und für Prefab samt Materialien (`script
  eval`) liegen mit einem Video und einem Bild aller neun Skins in `Space-Escaper/Recordings/Explosion/`, den Ordner
  ignoriert Git. Das Prefab-Skript überschreibt, was an Prefab und Materialien von Hand geändert wurde. Bekommt ein
  Schiff im Remaster andere Farben oder Flügel, den Lack im `ShipData` und den Flügel im Skript der Meshes nachziehen.
  Dort liegen auch die beiden Fassungen davor als Sicherung, `LowPoly/` mit großen Facetten und `Midpoly/` mit flachen
  Farben. `Realistic/` zeigt nur zum Vergleich, wie so eine Explosion im Vakuum wirklich aussähe und klänge.
