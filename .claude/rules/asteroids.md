---
paths:
  - "Space-Escaper/Assets/**/Asteroids/**"
  - "Space-Escaper/Assets/Prefabs/AsteroidFields/**"
  - "Space-Escaper/Assets/Shaders/Asteroid.shader"
---

# Asteroiden

**Asteroiden:** Alle 25 sind neu im Stil „SpaceEscaper Midpoly“ (v1.7.0, auf Wunsch von Moritz von Claude gebaut,
25.12.2026: „an sich sollen die Formen/looks von denen ähnlich bleiben nur eben im neuen artstyle und verbessert hat“),
20 runde (`Asteroid001` bis `004`, `008` bis `022` und `024`) und fünf große mit Löchern (siehe unten). Umriss, Kerben
und Löcher sitzen, wo sie waren, aus ausgefransten Löchern sind saubere Mulden mit Rand geworden, und gezeichnet sind
alle halb realistisch wie Münze und Explosion. Die Modelle sind `Models/Asteroids/2026/Asteroid001.fbx` usw. samt
`.blend`, die runden mit je 614 bis 694 Dreiecken und 444 bis 616 Eckpunkten (die alten 270 bis 2.430 und 754 bis
6.619). Es gibt sie an 355 Stellen, 103 auf der Strecke und 252 im Hintergrund, alle am selben Platz wie vorher.

- **Farben:** Jede ist ein Material in `Materials/Asteroids/2026/`, mit allen Farben und Mengen, nah an der des alten
  Felsens und nur aus der PixPal-Palette: `AsteroidGray` (001, 011, 012, 017, 018, 022), `AsteroidWhite` (002),
  `AsteroidPale` (009, 014, 015), `AsteroidLight` (008), `AsteroidDark` (013), `AsteroidBlack` (003), `AsteroidSand`
  (020), `AsteroidWarm` (010), `AsteroidClay` (021), `AsteroidBrown` (004, 016, 019) und `AsteroidMixed` (024). Nur der
  letzte ist bunt gefleckt, seine dunklen Stellen kommen aus der Farbtextur des alten (Grün der Vertexfarbe). Die großen
  haben eigene mit größeren Flecken und Buckeln: `AsteroidLargeDark` (005), `AsteroidLargeWarm` (006, 007, 025) und
  `AsteroidLargeSand` (023).
- **Die Facetten** kosten keine Eckpunkte: Das Mesh hat die weichen Normalen des Felsens, die flachen rechnet
  `ANIMO/Asteroid` aus den Ableitungen der Position. `_Facets` regelt, wie deutlich sie sind (über 1 übertrieben),
  `_Tones` gibt jeder ihre eigene Helligkeit. In der Ferne, wo eine Facette nur noch ein paar Pixel hat, bleibt der
  weiche Fels.
- **Zwei Fallen bei solchen Ableitungen:** Die Position zählt ab der Kamera, denn kurz bevor die Welt zurückrückt (z bis
  5100), sind Weltpositionen dafür zu grob, aus der Nähe blieben schwarze Flecken. Und in welche Richtung sie zeigen,
  hängt von Grafik-API und Ziel ab: Der Shader dreht die Normale deshalb immer zur Kamera, sonst lag der Fels in der
  Game View ohne Sonne da, in einem Kamera-Render aber richtig.
- **Ein wenig echter Stein:** Körnung, hellere Flecken und kleine Buckel kommen aus dem Rauschen der Explosion
  (`ExplosionNoise.png`).
- **Das Mesh** bringt dafür mit: die UV-Map (in Einheiten auf dem Fels, von der Seite gesehen, zu der ein Dreieck zeigt)
  und in der Vertexfarbe, wie viel Licht eine Stelle bekommt (Rot), den dunklen Grund der Mulden und Flecken (Grün),
  abgeriebene Kanten (Blau) und den Zufall für die Helligkeit (Alpha).
- **Queue `Geometry-1` und nur ein Pass,** aus denselben Gründen wie bei der Münze: So kommen alle hintereinander vor
  dem Rest. Seinen Dunst bekommt er aus `Space.hlsl` (siehe „Himmel, Licht und Dunst“ in `sky.md`).
- **Die fünf großen** (25.12.2026, „Wir machen erstmal die großen noch“) haben große, klare Facetten: `005` ist ein C,
  zur Seite offen (1.248 Dreiecke statt 2.256), `006` ein Ring um eine Spur (1.132 statt 3.340), `007` der Berg mit dem
  Tunnel in Chunk007 (5.350 statt 19.996, 3.479 statt 41.168 Eckpunkte), `023` der Ring um die ganze Strecke (1.924
  statt 1.318) und `025` eine Wand mit einem Tor (1.606 statt 1.664).
  - Drehpunkt, Größe und Ausrichtung sind die alten, und alle 382 Collider in Chunks, Feldern und Prefabs stehen genau,
    wo sie waren (vorher und nachher verglichen).
  - Durch jede Öffnung passen Schiff und Kamera, und beim Crash steckt die Nase 0,5 bis 1,8 Einheiten im Fels. Das misst
    `asteroid_clearance.py`, nach jeder Änderung an ihrer Form laufen lassen. Nur wer in Chunk020 zwischen den Armen von
    `005` rollt, streift sie mit den Flügeln.
  - Wer im Tunnel gleich nach dem Tor nach rechts wechselte, flog bis v1.6.0 mit der Kamera durch die rechte Säule. Die
    neuen lehnen sich nach oben auseinander.
- **Größe:** Auf der Strecke ist jeder runde 3 bis 3,5 Einheiten lang und reicht höchstens 1,9 von seinem Drehpunkt weg.
  So explodiert das Schiff nicht sichtbar vor dem Fels, und der Fels ragt nicht ins Schiff auf der Spur daneben. Zehn zu
  kleine sind dafür gewachsen (am meisten `011`, um 22 %), zwei zu große (`003` und `004`) um 2 bis 4 % geschrumpft. Im
  Hintergrund sind alle mit eigener Größe so groß wie vorher.
- **Skalierung 1:** Die Modelle haben ihre echte Größe, die alten Prefabs hatten 1 bis 2,2, die großen 3 bis 32 (ihre
  Boxen und Kapseln sind umgerechnet). Bekommt ein runder so ein Modell, müssen vier Dinge mit: der Radius seiner Kugel
  (in der Welt 2,89, das prüft `ChunkTests`), die Kugel an die Wurzel (siehe „Kein Collider dreht sich“ in `scene.md`),
  die Skalierung in den Feldern (geteilt durch die alte) und Kopien ohne Prefab, in Chunk001 und Chunk002 stehen fünf.
- **Gemessen** im Editor (ein Run, alt und neu im Wechsel von Frame zu Frame): Draw Calls gleich (183), SetPass 8,1
  statt 7,1, 130.000 statt 176.000 Dreiecke und 112.000 statt 450.000 Eckpunkte. Die Felsen füllen im Mittel 11 % des
  Bilds, höchstens 20 %. In einem Run nur durch Abschnitte mit den großen sind es 136.000 statt 195.000 Dreiecke und
  113.000 statt 497.000 Eckpunkte, dort füllen sie im Mittel 51 % des Bilds und im Tunnel bis zu 96 %. Pro Pixel liest
  der Shader zwei Texturen statt einer und braucht 119 statt 23 Anweisungen, so viele wie das Wrack der Explosion. Auf
  dem Handy ist noch nichts gemessen, am meisten verlangt ihm der Tunnel ab.
- **Die von 2020** (`Asteroid001Animated.blend`, `Asteroid002Animated.fbx` usw.) sind die Quelle für die des Classic
  Mode, der sie mit ihren Materialien und Farbtexturen zeigt (siehe dort).
- **Neu bauen:** Die Skripte liegen mit Bildern und Videos vorher gegen nachher in
  `Space-Escaper/Recordings/Asteroids/`, den Ordner ignoriert Git, die Schritte stehen dort in `Scripts/Anleitung.md`.
  Bei den runden lesen sie die alte Skulptur als Höhe über einer Kugel und bauen sie neu, von Hand kommt nur, wo ihre
  Mulden sitzen. Durch die großen gehen Löcher ganz hindurch, sie entstehen deshalb als Volumen: außen die alte Skulptur
  mit gefüllten Löchern, darin die Öffnung neu ausgeschnitten.
