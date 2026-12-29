---
paths:
  - "Space-Escaper/Assets/Textures/**"
  - "Space-Escaper/Assets/**/*.png.meta"
  - "Space-Escaper/Assets/**/*.jpg.meta"
---

# Texturen

**Jede Textur erscheint auf dem Handy höchstens in ihrer Importgröße.** Die Qualitätsstufe „Mobile“ hat seit v1.4.12
Texture Quality „Full Res“. Bis dahin stand sie auf „Half Res“ (`globalTextureMipmapLimit: 1`, so seit dem ersten Stand
des Repos): Jede Textur mit Mipmaps erschien nur in halber Importgröße, und die oberste Stufe lag ungenutzt in der APK.
Für Full Res sind die 22 betroffenen Texturen halb so groß importiert. So zeigt das Handy dieselbe Größe wie vorher, und
die Texturen belegen 20 MB weniger. UI-Sprites haben keine Mipmaps, und winzige Texturen wie die 2×2-Paletten der
Asteroiden 001 bis 015 hatte Unity von Half Res ausgenommen (`Texture2D.activeMipmapLimit` war 0). Der Editor nutzt
dieselbe Stufe und zeigt dasselbe wie das Handy.

**Kleiner importiert ist nicht bitgleich mit der halben Stufe.** Unity verkleinert beim Import in einem Schritt aus der
Quelle (Resize Algorithm „Mitchell“), Mipmaps entstehen per Box-Filter aus der Stufe darüber. „Bilinear“ lag beim
Sternenhimmel (Quelle 1920×1080) noch weiter weg. Gemessen in v1.4.12 im Play Mode in 1080×2400: Schiffe, Münzstaub und
Explosion praktisch gleich (in 24 Bildern zusammen 35 Pixel über 8 Stufen), in der Rost-Struktur der Münzen feines
Rauschen (0,3 % der Pixel, höchstens 38 Stufen), die Sterne minimal schwächer (0,2 %, höchstens 52).

**Nicht größer importieren als gezeigt** (seit v1.4.12): Die Max-Size richtet sich danach, wie groß eine Textur
höchstens auf dem Bildschirm erscheint. Gemessen in 1080×2400:

- `UI/Images/2026/CoinIcon.png` hat 128 px (seit v1.5.1): Die Münze ist im Canvas höchstens 30 Einheiten groß, mit dem
  Pop im Run 32, auf einem 3200 px hohen Display rund 100 px. Das Bild zeigt seit v1.7.0 die neue Münze von vorn, in
  2048 px gerendert, auf ihren Umriss zugeschnitten (2 px Rand) und über die Fläche gemittelt verkleinert, im linearen
  Licht. Bis dahin war es die Mutter aus `2020/CoinIcon.png`, ebenso zugeschnitten: Das alte Bild hat 2000 px, die
  Mutter darin nur 1067 × 924. Im UI füllte sie ihr Rechteck deshalb nur zur Hälfte und war kaum zu sehen.
- Die sechs Schiffspaletten 512 ohne Alphakanal, `Asteroid016To025Color.png` 256 (beide seit v1.7.0 nur noch für den
  Classic Mode), siehe Paletten.
- `Textures/Coin/CoinColor.jpg` 512: Münzen auf der Strecke nutzen höchstens die Mip-Stufe 256, eine Münze direkt vor
  der Kamera 512. Seit v1.7.0 braucht sie nur noch der Classic Mode. Die Matcap der neuen Münze (`CoinMatcap.png`) hat
  128 und ist unkomprimiert (64 KiB): Sie besteht nur aus weichen Verläufen, darin sähe man die Blöcke von ETC2.
- Münzstaub, Feuer und Rauch der Explosion von 2020 1024, seit v1.7.0 nur noch für den Classic Mode (die neuen Effekte
  teilen sich ein Rauschen mit 256, siehe `explosion.md`), der Sternenhintergrund 1024×512. Das Handy zeigt sie
  vergrößert: Ein Einzelbild des Feuers (6×6 Felder) hat 171 px, die Partikel werden bis zu 480 px groß, der Hintergrund
  läuft überall auf Mip-Stufe 0. Größer importiert wären sie schärfer, das gehört zum Remaster (v1.7.0).
- Aus der Explosion von 2020 `Debris` 128 und `shockwave` 256: nur halbiert, damit das Handy dieselbe Größe zeigt wie
  mit Half Res. Ob weniger reicht, ist nicht gemessen. Seit v1.7.0 zeigt das heutige Spiel sie nicht mehr.
- Die Paletten vom September 2020 (`HangarAlternativeColor`, `SpaceportPalette`) 512 ohne Alphakanal, seit v1.7.2 für
  den Classic Mode.
- Die UI-Bilder von 2020, die der Classic Mode zeigt, 128 bis 1152 statt 2048 (seit v1.7.2): so viel, dass auf eine
  Einheit der UI rund 2,5 Pixel ihrer Zeichnung kommen, auf 1080 Pixel Breite ist es also etwa 1:1.

**Paletten** (Schiffe, Asteroiden-Atlas) sind Felder aus je einer Farbe, getrennt von dünnen Linien. Bei ihnen zählt
nicht die Größe auf dem Bildschirm, sondern wie weit die UVs von der nächsten Farbgrenze entfernt liegen: Je kleiner die
Textur, desto weiter verwischen bilineares Filtern und ETC2 die Grenzen. Stand v1.4.12 liegt kein Dreieck über einer
Grenze, die Schiffe halten mindestens 40 Quellpixel (von 3000) Abstand, die Asteroiden 60. Im Hangar änderten sich mit
512 statt 1024 auf dem Handy höchstens 2 Pixel, mit 256 bis zu 21 an einer Kante. Flächen ohne UV-Abwicklung (UV 0,0 an
allen Ecken, etwa bei Aristocrat Skin 1) nehmen die Farbe der vier Eckpixel an, also des schwarzen Rands. Bei kleinen
Texturen mischt sich dort das angrenzende Feld hinein. Ohne Transparenz brauchen Paletten keinen Alphakanal (Alpha
Source „None“), `ANIMO/BendWorld` liest ihn nicht.

**PixPal** (seit v1.7.0 im Hangar, am Raumhafen und an den neuen Schiffen) hat pro Farbe nur einen Pixel: 128 × 128,
Filter „Point“, ohne Kompression und Mipmaps, sonst verlaufen die Felder ineinander. Zwei Texturen daneben haben auf
denselben Feldern das Leuchten (`Emission`) und den Glanz (`Attributes`, Rot Metall, Grün Glätte, ohne sRGB importiert,
denn es sind Zahlen). Alle sind CC0 und müssen nicht in die Credits.

**Android-Format ist ETC2** (Player Settings), nicht ASTC: mit Alphakanal 1 Byte pro Pixel, ohne 0,5. In den Player
Settings steht als Format für Android zwar nur „ETC“ (`PlayerSettings.Android.textureCompressionFormats`), die Texturen
bekommen aber ETC2, ohne Alphakanal ETC2 RGB und mit ETC2 RGBA (geprüft in v1.5.1 an allen Texturen der Szene).
Kantenlängen müssen durch 4 teilbar sein, sonst bleibt eine Textur unkomprimiert (RGBA32). Das traf bis v1.5.0 35
UI-Bilder mit zusammen 10,4 MiB (etwa 648×207). Seit v1.5.1 liegen sie im Sprite Atlas, dessen Seite sich komprimieren
lässt (siehe „Bilder liegen im Sprite Atlas“ in `ui-layout.md`). Ein UI-Bild außerhalb des Atlas wäre wieder
unkomprimiert.

**Messen:**

- Größe im Android-Format über `TextureUtil.GetStorageMemorySizeLong` (intern, per Reflection), alle Texturen der Szene
  über `AssetDatabase.GetDependencies` auf `Game.unity`, auch die in den Font Assets. Stand v1.4.12: 73 Texturen, 17,4
  MB (vorher 62,6), Stand v1.7.0 mit allen neuen Modellen 65 Texturen, 7,5 MiB. Die Editor-Zahl von
  `Profiler.GetRuntimeMemorySizeLong` liegt höher, der Editor hält Kopien.
- Welche Mip-Stufe die GPU wählt: die Textur im Play Mode durch eine gleich große ersetzen, deren Stufen verschiedene
  Farben haben (rot, gelb, grün …), mit `ignoreMipmapLimit = true`, falls eine Qualitätsstufe die Auflösung senkt. Bei
  geteilten Materialien per `MaterialPropertyBlock`, nie am Material-Asset. Dann je ein Bild mit und ohne und die
  geänderten Pixel nach Farbton zählen.
- Ob eine Textur nach einer Änderung gleich aussieht: die oberste Stufe, die die GPU bekommt, per `Graphics.Blit` in
  eine Render Texture genau ihrer Größe kopieren und auslesen (in halber Größe die Stufe darunter), vorher und nachher
  Pixel für Pixel vergleichen. Das geht ohne Play Mode für alle Texturen auf einmal, so in v1.4.12 für die 22
  halbierten. Ein Sprite im Atlas liegt dort im Rechteck `textureRect` der gepackten Kopie aus `SpriteAtlas.GetSprites`.
  Gegenüber dem Original ist es um `textureRect` minus `textureRectOffset` verschoben, weil Unity durchsichtige Ränder
  abschneidet. So in v1.5.1 für alle 36 UI-Bilder.
- Partikelgrößen: die Zeit anhalten, den Effekt mit `ParticleSystem.Simulate` vorspulen und pro Teilchen
  `GetCurrentSize` durch die Tiefe zur Kamera teilen. Eine Aufzeichnung pro Frame verpasst die meisten Frames, wenn
  Unity im Hintergrund läuft.
- Bilder vorher und nachher wie unter `rendering.md`. Für Objekte und Effekte die Zeit anhalten, sie auf eine eigene
  Ebene legen und nur diese vor schwarzem Grund rendern (`cullingMask`, `clearFlags`), Partikel mit festem `randomSeed`
  per `Simulate` vorspulen. Die Explosion von 2020 nur bis etwa 1 s vergleichen: Danach prallt ihr Debris an den
  zufällig gespawnten Hindernissen ab, und die Bilder weichen auch ohne Änderung ab.

**`.meta` im alten Format** (Stand 29.12.2026 noch 30 Texturen mit `serializedVersion: 11`, darunter Schiffe, Münze und
Asteroiden) per Text ändern wie Prefabs (siehe `code-style.md`): Über den Importer gespeichert, schreibt Unity die ganze
Datei im neuen Format, rund 60 Zeilen Diff ohne inhaltliche Änderung. Die Max-Size steht im Eintrag
`DefaultTexturePlatform` (die gleichnamige Zeile weiter oben zieht Unity nicht mehr mit), der Alphakanal unter
`alphaUsage`, 0 heißt None. Danach `AssetDatabase.ImportAsset` mit `ImportAssetOptions.ForceUpdate`: Unity importiert
neu, schreibt die Datei aber nicht um.
