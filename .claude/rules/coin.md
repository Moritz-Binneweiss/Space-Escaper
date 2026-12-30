---
paths:
  - "Space-Escaper/Assets/**/Coin/**"
  - "Space-Escaper/Assets/Scripts/World/Coin.cs"
  - "Space-Escaper/Assets/Shaders/Coin*.shader"
  - "Space-Escaper/Assets/Shaders/Dust.shader"
---

# Münze und Münzstaub

## Münze

**Münze** (neu in v1.7.0, auf Wunsch von Moritz von Claude gebaut, 25.12.2026: „ähnlich wie im mockup und so gold leicht
rostig mäßig wie bisher“): die Mutter von 2020 in Gold mit etwas Rost, mit gebrochenen Kanten, abgedrehten Ecken und
echtem Gewinde. Sie ist das erste Objekt im Stil „SpaceEscaper Midpoly“, halb realistisch gezeichnet wie die Explosion.
Das Prefab ist weiter `Prefabs/Coin/Coin.prefab`, darin `Models/Coin/2026/Coin.fbx` (samt `.blend`, 812 statt 2.024
Dreiecke, so groß wie die alte) und `Materials/Coin/2026/Coin.mat` mit allen Farben und Mengen.

- **Das Gold** nimmt `ANIMO/Coin` aus einer Matcap, `Textures/Coin/2026/CoinMatcap.png`: dem Bild einer goldenen Kugel
  in einem Studio, abgelesen nach der Richtung, in die eine Fläche von der Kamera aus gesehen zeigt. Im schwarzen
  Weltraum hätte Metall nichts zu spiegeln, so blitzt die Münze beim Drehen auf und wird nie dunkel (über eine Drehung
  im Mittel 37 bis 62 % hell). Vom Licht der Szene hängt nur der Rost ab. `_Bulge` wölbt die flachen Seiten ein wenig,
  sonst hätte jede nur eine einzige Farbe.
- **Der Rost** kommt aus dem Rauschen der Explosion, dessen langsame Wolken in zwei Größen Flecken mit bröckeligem Rand
  geben. `_Rust` regelt die Menge, `_RustInside`, wie viel mehr davon im Loch sitzt. Die feinere Größe (`_FineScale`)
  muss eine ganze Zahl sein, sonst hat das Gewinde eine Naht.
- **Das Mesh** bringt dafür mit: UV-Map „Metal“ (abgewickelt, in Wiederholungen des Rauschens, rund ums Gewinde genau
  eine), UV-Map „Edges“ (0 und 1 sind die Kanten einer Seite, dort ist das Gold blank gerieben) und im Rot der
  Vertexfarbe, wie viel Licht eine Stelle bekommt.
- **Nur das Modell dreht sich:** `Coin` und der Collider sitzen an der Wurzel, der `Spinner` am Kind `Mesh`. Bis dahin
  drehte sich die Trefferkugel mit, und die Physik zog ihre Pose in jedem Frame nach.
- **Queue `Geometry+1`:** Undurchsichtiges zeichnet Unity von vorn nach hinten, Münzen und Asteroiden also
  durcheinander, und jede Münze mit ihrem eigenen Shader kostete zwei Wechsel (14,4 statt 6,4 SetPass pro Frame). So
  kommen alle Münzen hintereinander nach den Asteroiden (7,4). Das gilt für jedes Objekt, das oft vorkommt und einen
  eigenen Shader hat.
- **Nur ein Pass:** Der Shader hat kein ShadowCaster, DepthOnly und DepthNormals wie `BendWorld`. Kommen Schatten oder
  eine Tiefentextur dazu, braucht er sie, mit derselben Krümmung.
- **Ein ganz leichtes Leuchten** (Moritz, 25.12.2026: „ganz leichten glow kannst mal hinzufügen“) zeichnet
  `ANIMO/CoinGlow` am Kind `Mesh/Glow`: eine Fläche, die zur Kamera zeigt, hinter der Münze liegt und ihrem Umriss
  folgt, von der Seite ist sie also schmal. Das Loch bleibt dunkel. Wie stark es leuchtet, regelt `_Strength` in
  `CoinGlow.mat` (0,05). Seit v1.8.0 leuchten Karten und Logbücher mit demselben Shader und Mesh (`collectibles.md`).
- **Alle Münzen leuchten in einem Draw Call.** `CoinGlow.mat` hat GPU-Instancing an, und die Properties des Shaders
  stehen absichtlich nicht im CBUFFER `UnityPerMaterial`, sonst nähme Unity stattdessen den SRP Batcher. Im Editor
  kostet das Leuchten so im Mittel 1,4 Draw Calls und einen SetPass, einzeln gezeichnet waren es 24,6 Draw Calls. Das
  lohnt sich bei allem Durchsichtigen, das oft vorkommt.
- **Gemessen** im Editor (derselbe Run Frame für Frame, 200 Frames, im Mittel 7 Münzen voraus): Draw Calls gleich
  (182,5), SetPass 7,4 statt 6,4, im ganzen Bild 178.000 statt 209.000 Dreiecke. Pro Pixel liest der Shader drei
  Texturen statt einer, die Münzen decken aber im Mittel nur 2 % des Bilds und höchstens 6 %. Auf dem Handy ist noch
  nichts gemessen.
- **Die von 2020** (`CoinAnimated.fbx`, `Materials/Coin/Coin.mat`, `CoinColor.jpg`) zeigt der Classic Mode, auch ihr
  Icon aus `UI/Images/2020/`.
- **Neu bauen:** Die Skripte für Meshes und Matcap (Blender), Materialien, Münzstaub und Icon (`script eval`, Python)
  liegen mit Bildern und einem Video vorher gegen nachher in `Space-Escaper/Recordings/Coin/`, den Ordner ignoriert Git.
  Ändert sich die Münze, das Icon der UI neu rendern.

## Münzstaub

**Münzstaub** (neu in v1.7.0, von Claude gebaut, Moritz, 25.12.2026: „so eine mischung aus rostig-goldenen staub,
realismus im vakuum, gerne mit bissl funken und metallsplittern“, nach dem ersten Ansehen „ist das zu kleinteilig, das
muss etwas simpler sein“): `Prefabs/Coin/2026/CoinDust.prefab`, eingetragen an `Coin.prefab`. Die Münze zerbricht in
sechs Splitter, die im Kreis auseinanderfliegen, dazu vier Schwaden rostiger Staub und fünf Funken, zusammen 15
Teilchen. Im Vakuum bremst nichts und nichts quillt, der Staub wird nur weiter und dünner.

- **Ein Effekt für alle Münzen:** Die erste Münze eines Runs erzeugt ihn (`Coin.ThrowDust`), jede schickt ihm nur ein
  Teilchen an ihre Stelle. Das ist unsichtbar, seine Geburt löst die drei Systeme darunter aus (Sub Emitters, „Birth“):
  `Splinters`, `Cloud` und `Sparks`. Im Edit Mode braucht er vor `Emit` ein `Play()`, sonst bleibt er leer, im Play Mode
  nicht.
- **Er bleibt auf der Spur der Münze:** Alles nimmt einen Teil vom Tempo des Schiffs mit, wie viel, steht pro System
  unter „Inherit Velocity“. `Coin` gibt dafür nur das Tempo nach vorn weiter, sonst flöge der Staub beim Spurwechsel
  seitlich mit dem Schiff davon.
- **Die Münze ist nach 0,1 s weg** (`k_ShrinkDuration`, bis v1.6.0 0,25 s), sonst stünde sie noch ganz da, während ihre
  Splitter schon fliegen.
- **Shader:** Die Splitter zeichnet `ANIMO/Coin` wie die Münze selbst. Ihre Meshes `CoinSplinter1` bis `3` in
  `CoinEffects.fbx` sind Bruchstücke der Mutter mit denselben UV-Maps und Vertexfarben. Nur `_Bulge` steht auf 0: Ein
  Partikelsystem übergibt seine Meshes fertig in der Welt, eine Mitte zum Wölben gibt es dort nicht. Den Staub zeichnet
  `ANIMO/Dust`, weiche Flecken, die das Rauschen der Explosion in Fäden zerlegt, je dünner der Staub, desto weniger
  bleiben, die Funken `ANIMO/Glow`.
- **Gemessen** im Editor: Eine Münze kostet den Main Thread 0,01 ms, der Effekt entsteht einmal pro Run in 0,55 ms. Bei
  einer Münze alle 0,25 s sind es im Mittel 28 Partikel, 3 Draw Calls und 1.500 Dreiecke. Der von 2020 kostete 0,18 ms
  pro Münze, bei 70 Partikeln und 2,8 Draw Calls. Auf dem Handy ist noch nichts gemessen.
- **Neu bauen:** siehe „Münze“, erst `coin_material.cs`, dann `coin_dust_prefab.cs`.
