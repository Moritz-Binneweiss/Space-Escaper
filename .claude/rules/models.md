---
paths:
  - "Space-Escaper/Assets/Models/**"
  - "Space-Escaper/Assets/Materials/**"
  - "Space-Escaper/Assets/Textures/PixPal/**"
---

# 3D-Modelle

- **Stil neuer 3D-Objekte: „SpaceEscaper Midpoly“** (Moritz, 24.12.2026: „Ich finde die Midpoly richtung sehr gut“). Die
  Originale werden verbessert und nur minimal geändert: Umriss, Teile und Farben bleiben, Schiffe sehen im Prinzip
  genauso aus, jeder Asteroid behält seine eigene Form. Harte Kanten sind schmal gebrochen (siehe unten), Rundes hat 16
  bis 24 Ecken, Fugen, Lüfter und Fenster sind echte Flächen, Felsen haben kleine Facetten (die großen Hindernisse
  größere) und runde Dellen, die Farben kommen aus der PixPal-Palette. Vorlage ist der ARISTOCRAT. Lieber wenige große
  Formen als viele kleine: ein großes Fenster statt mehrerer, und kein Netz aus dunklen Linien (Moritz am FREETER,
  26.12.2026). Ein Schiff braucht eine klar erkennbare Kanzel, aus der man nach vorn sieht, und drei Farbschemata, neue
  passen im Look zu den anderen, sind nicht zu flach und halten sich auch bei der Schrift an die Skizze (Moritz am FTR
  500, 26. und 27.12.2026). Fugen sitzen nur dort, wo große Teile aneinanderstoßen, und sind schwarz, am VAGOR in einem
  dunklen Ton des Lacks. So sind im Spiel die Münze, ihr Staub, die Explosion, alle Asteroiden, der Hangar, der
  Raumhafen, alle vier Schiffe und die Antriebsflammen, jedes mit eigener Regeldatei. Alle außer den Flammen sind dazu
  halb realistisch gezeichnet, auch die Asteroiden (Moritz, 25.12.2026, zum ersten: „finde asteroid001 den neuen gut“).
  Seit v1.8.0 gibt es auch die Modelle der elf Collectibles, noch nicht im Spiel (`collectibles.md`).
- **Maße für neue Modelle** (aus dem Plan von v1.7.0, 1 m in Blender ist 1 Einheit):
  - **Schiff:** Nase nach +Y, rund 3 breit und 0,7 bis 1 hoch, bis 10.000 Dreiecke. Der Drehpunkt sitzt in der Mitte,
    auch in der Höhe, denn um ihn rollt es: Nase 1,7 bis 2,4 davor, Heck höchstens 2,9 dahinter, Unterseite höchstens
    0,39 darunter, dort liegt der Landeplatz. Die Unterseite gehört dazu, bei der Rolle sieht man sie. Skins sind
    dieselbe Form mit anderen Feldern der Palette (`AristocratSkin1` bis `3`), Beine ein eigenes Objekt (siehe
    „ARISTOCRAT“ in `ships.md`).
  - **Runder Asteroid:** 3 bis 3,8 lang, kein Punkt weiter als 1,9 vom Drehpunkt in seiner Mitte, 300 bis 1.000
    Dreiecke. Ist er kleiner, explodiert ein kurzes Schiff, bevor es ihn berührt, ist er größer, ragt er ins Schiff auf
    der Spur daneben.
  - **Großes Hindernis:** Löcher mindestens 4,6 breit und 3,5 hoch, so eng sind die engsten heute (`Asteroid025` und
    `006`). Soll die Kamera mit hindurch, braucht sie 8 über dem Schiff auch Platz. In Flugrichtung mindestens alle 10
    eine Kante, denn die Welt krümmt sich nur an den Eckpunkten. Bis 2.000 Dreiecke, ein Tunnel bis 6.000.
  - **Farben:** jede Fläche mitten in ihrem Feld von PixPal, dann braucht das Modell keine eigene Textur. Eine eigene
    ist quadratisch, ohne Transparenz, 512 für Farbfelder, und die UVs halten 1,5 % ihrer Breite Abstand vom Rand eines
    Felds.
  - **Ändert Moritz eine `.blend` in `2026/` selbst,** überschreiben die Skripte in `Recordings/` das beim nächsten
    Neubau. Dann vorher dort nachziehen.
- **Blender: die `.blend` ins Repo, ihre Sicherungen nicht.** Die `.blend` ist die Quelle zum Weiterarbeiten und liegt
  in LFS. Blender legt beim Speichern den vorherigen Stand als `.blend1` daneben (bei mehr „Save Versions“ auch
  `.blend2` usw.) und schreibt zuerst in eine `.blend@`, die nur nach einem abgebrochenen Speichern liegen bleibt. Git
  ignoriert beides samt der `.meta`, die Unity dafür anlegt (seit Oktober 2026). Eine `.meta` gehört nur zusammen mit
  ihrer Datei ins Repo, sonst löscht Unity sie nach einem Clone mit einer Warnung. Die LFS-Regel erfasst nur `*.blend`:
  `NEROUS SPACEPORT.blend1` (6,8 MB) lag von September 2025 bis Januar 2026 als normale Datei im Repo und steckt bis
  heute im Verlauf. Eigene Regeln stehen am Ende der `.gitignore` unter `### Space Escaper ###`, der Teil darüber ist
  generiert.
- **Das Spiel nutzt die `.fbx`-Exporte, nicht die `.blend`.** Bis v1.6.0 war von den 38 `.blend` eine direkt
  eingebunden, `Asteroid001Animated.blend`, seit dem neuen `Asteroid001` keine mehr. Eine Änderung kommt erst mit einem
  neuen FBX-Export ins Spiel. Drehungen kommen so an: Blender-x wird Unity-x, Blender-y wird Unity-z, Blender-z wird
  Unity -y, angewendet in Blenders Reihenfolge x, y, z (in v1.4.12 an den Asteroiden-Clips nachgemessen, auf 0,4°
  genau).
- **Die `.blend` der neuen Modelle zeigen den Look des Spiels** (seit v1.7.0, Wunsch Moritz, 25.12.2026): `Coin`,
  `Explosion`, `EngineFlame`, `EngineBar`, `EngineBand`, `Hangar`, `Platform`, `Spaceport`, `Aristocrat`, `Freeter`,
  `Ftr500`, `Vagor`, die 25 Asteroiden und seit v1.8.0 `Planets`, `Cards`, `Logbooks`, `Ampuloris`, `KoryluTracculentis`
  und `Yucao` in ihren `2026/`-Ordnern öffnen sich in Material Preview und sehen dort fast aus wie im Spiel. Jedes
  Material ist der Shader des Spiels als ein Node mit denselben Reglern, Rauschen, Matcap und Palette liegen in der
  Datei.
  - Regler in Blender ändern nur das Bild dort. Ins Spiel kommen Werte über das Material in Unity.
  - `GlowPreview` (Münze, Flamme) ist der Schein für die Ansicht, nicht auswählbar und nie im Export.
  - **Nach einem Neubau per Skript** und nach jeder Änderung an Shader, Material oder Licht `bash
    Space-Escaper/Recordings/Blender/Scripts/blend.sh <Datei.blend>` laufen lassen, sonst ist die Datei grau oder zeigt
    den alten Stand. Den Ordner ignoriert Git, die Anleitung liegt darin. Farben und Regler liest es aus dem Projekt,
    nur das Licht der Szene steht fest oben in `game_look.py`. Neue Werte dafür gibt `sky_values.cs` daneben im offenen
    Editor aus. Das Skript ersetzt alle Materialien der Datei und lehnt deshalb jede ab, die andere als diese hat, etwa
    die Originale.
- **FBX-Export aus Blender** (nachgemessen in v1.7.0): „Selected Objects“ an, Object Types nur „Mesh“, „Apply Transform“
  an, „Bake Animation“ aus, sonst Standard (-Z Forward, Y Up). So sind alle 38 alten FBX exportiert, und mit Blender
  5.3.1 kamen FREETER, VAGOR und Raumhafen Punkt für Punkt gleich an, offene Modifier wendet der Export an. Aus Blender
  (x, y, z) wird in Unity (-x, z, -y), 1 m ist 1 Einheit, die Wurzel hat Drehung 0 und Skalierung 1. Ohne „Apply
  Transform“ hat sie 270° um x und Skalierung 100, und ohne Strg+A > All Transforms vorher kommen Drehung, Größe und
  Position des Objekts mit. Per Skript geht es mit `blender.exe -b --factory-startup --python …` und
  `bpy.ops.export_scene.fbx` (`use_selection`, `object_types={"MESH"}`, `bake_space_transform=True`, `bake_anim=False`).
  Die alte `Aristocrat.blend` ist seit ihrem Export um 180° gedreht.
- **Schmal gebrochene Kanten überstehen den Export** (geprüft in v1.7.0 in Blender, hinaus und wieder herein, und in
  Unity an der Münze: Ihre eigenen Normalen, die Vertexfarbe und die zweite UV-Map kamen an): Shade Smooth und ein
  Bevel-Modifier mit 1 Segment und „Harden Normals“ halten große Flächen ganz flach und runden nur die Kante. Shade
  Smooth allein kippt die Normalen auf ihnen um bis zu 29°. Unity nimmt bei allen Modellen die Normalen aus der Datei
  (Normals: Import).
- **Vor dem Export aufräumen** (geprüft in v1.7.0 an den drei Schiffen und dem Raumhafen): Kaputte Flächen wirft Unity
  beim Import weg und warnt „self-intersecting and has been discarded“. Keine Warnung kam mehr, nachdem Merge by
  Distance doppelte Punkte zusammengelegt hatte und Flächen mit mehr als vier Ecken in Dreiecke geteilt waren (nur für
  den Export, `mesh.select_face_by_sides` und `mesh.quads_convert_to_tris`). In manchen alten `.blend` steht dazu ein
  Solidify-Modifier auf Dicke 0, etwa in `Hangar.blend` und `AristocratSkin2.blend`. Er verdoppelt jede Fläche, am
  Hangar 12.400 statt 6.158 Dreiecke.
