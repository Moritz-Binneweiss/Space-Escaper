---
paths:
  - "Space-Escaper/Assets/Scenes/**"
  - "Space-Escaper/Assets/Prefabs/Chunks/**"
  - "Space-Escaper/Assets/Prefabs/AsteroidFields/**"
  - "Space-Escaper/Assets/Scripts/World/FloatingOrigin.cs"
  - "Space-Escaper/Assets/Scripts/World/TileManager.cs"
  - "Space-Escaper/Assets/Scripts/World/Spin*.cs"
  - "Space-Escaper/ProjectSettings/TagManager.asset"
---

# Szene und Strecke

## Aufbau der Szene

Seit v1.4.5 ist `Game.unity` nach Rollen gruppiert. Die Gruppen sind leere Objekte im Ursprung (Position 0, keine
Rotation, Skalierung 1), ihre Kinder behalten dadurch ihre Weltposition.

| Root-Objekt | Inhalt |
|---|---|
| `Systems` | `GameManager`, `RunScore`, `AchievementTracker`, `Hangar`, `TileManager`, `FieldManager`, `CollectibleSpawner`, `SpinManager`, `FloatingOrigin`, `EventSystem`, `ColorwayManager`, `LanguageManager`, `AdaptiveResolution`, `ClassicMode` |
| `AudioSystem` | bleibt im Root, `DontDestroyOnLoad` wirkt nur auf Root-Objekte |
| `Playership` | bleibt im Root, eine leere Gruppe wie die anderen. Das Schiff selbst ist ihr Kind `Ship` (`CharacterController`, `PlayerMotor`, `PlayerShip`) und bewegt sich jeden Frame. Darin hält `Body` (`ShipTilt`, seit v1.7.0) Modell und Flamme, nur er neigt sich |
| `Cameras` | `MainCamera`, `ShopCamera`, seit v1.8.0 `CollectibleCamera` für die Seite eines Fundstücks (`collectibles.md`). An ist immer nur eine |
| `Environment` | `DirectionalLight`, `Spaceport`, `Hangar`, `ShopShips` |
| `UI` | Canvas mit `ScreenManager`, darin je ein Canvas pro Screen mit seiner Komponente: `DeathMenu` (`DeathMenuScreen`), `MainMenu` (`MainMenuScreen`), `GameMenu` (`GameMenuScreen`), `PauseMenu` (`PauseMenuScreen`, `PauseSwipe`), `Settings` (`SettingsScreen`), `Colorways` (`ColorwaysScreen`), `Credits` (`CreditsScreen`), `Achievements` (`AchievementsScreen`), `Collectibles` (`CollectiblesScreen`), `CollectiblePage` (`CollectiblePageScreen`), `Shop` (`ShopScreen`), in jedem ein Kind `SafeArea`, als letztes Kind die Blende `Curtain` (seit v1.5.5), siehe `ui.md` |

- **Neue Objekte** kommen in die passende Gruppe. Eine neue Gruppe gehört in den Ursprung, sonst verschiebt sie alle
  Kinder mit, und bleibt leer (nur der Transform): Daran erkennt der Floating Origin sie.
- **Szene per Skript ändern: vorher frisch laden.** Nach Play Mode und Kompilieren schrieb Unity in v1.5.5 beim
  Speichern getriebene Layoutwerte (Anker, Größe, Position) der Buttons im Hauptmenü, Prefab-Instanzen in
  Layout-Gruppen, als Overrides in die Szene, wo sonst 0 steht. Frisch von der Platte geladen blieb der Diff sauber:
  erst eine leere Szene öffnen (`EditorSceneManager.NewScene`), dann `Game.unity` mit `OpenScene`, so fragt kein Dialog.
  Nach jedem Speichern per Skript den Diff ansehen. Wer die Datei per Text ändert, tut das bei offener leerer Szene und
  ruft danach `AssetDatabase.Refresh()`, bevor er `Game.unity` öffnet. Sonst hält der Dialog „The open scene(s) have
  been modified externally“ den Editor an, bis jemand klickt (passiert in v1.6.0).
- **`Game.unity` steht seit v1.7.0 im Format von Unity 6.7,** in einem eigenen Commit: 1.668 geänderte Zeilen
  (`serializedVersion: 2` an 951 RectTransforms, `m_TextDirection` statt `m_isRightToLeft` und `m_EnableAdvancedText` an
  239 Texten), alle 99.142 Werte gleich. Der Diff zeigt seitdem nur noch, was sich wirklich ändert. Schreibt ein
  Unity-Update die Szene wieder um, kommt das genauso allein in einen Commit, vor jeder anderen Änderung an ihr. Was ein
  Speichern ändern würde, zeigt vorher eine Kopie: `EditorSceneManager.SaveScene(scene, "Temp/Copy.unity", true)`.
- **Was sich ständig bewegt, bleibt flach.** Unity aktualisiert Transforms pro Hierarchie, bewegte Kinder in großen
  Hierarchien kosten mehr. Deshalb liegt `Playership` mit dem Schiff im Root, und die Streckenabschnitte spawnen dort
  ebenfalls.
- **Code hängt kaum an der Hierarchie:** Skripte finden einander über Inspector-Referenzen, `FindAnyObjectByType` und
  den Tag `Player`, nicht über Pfade. Ausnahmen sind die Reihenfolge der Kinder im `SkinButtonContainer`, eins pro
  Familie (siehe `shop.md`), und Clips, die über einen Pfad animieren (siehe `folders-and-names.md`).

## Strecke

- **Spawning:** `Systems/TileManager` und `Systems/FieldManager` tragen dieselbe Komponente `TileManager` (seit v1.4.9,
  vorher zwei fast gleiche Klassen). Die eine legt die Streckenabschnitte vor das Schiff (`Chunk…`, 60 Einheiten lang, 4
  auf einmal), die andere die Asteroidenfelder im Hintergrund (`AsteroidField…`, 40 lang, 8 auf einmal). Wann ein
  passierter Abschnitt nach vorn wandert, legt `m_recycleDistance` fest: 55 bei der Strecke, 50 bei den Feldern. Nur die
  Strecke setzt ein Revive neu (`m_respawnsOnRevive`), siehe „Revive“ in `game-state.md`. Jeden neuen Abschnitt meldet
  seit v1.8.0 das Ereignis `TileManager.TileSpawned`, so kommen die Collectibles auf die Strecke (`collectibles.md`).
- **Floating Origin** (seit v1.4.13): Ist das Schiff 4800 Einheiten vom Ursprung entfernt, rückt
  `Systems/FloatingOrigin` Schiff und Welt um genau diese Strecke zurück, alles im selben Frame (`LateUpdate`), das Bild
  bleibt also gleich. `float` rechnet umso gröber, je weiter vom Ursprung: Ohne Zurückrücken wäre das Schiff nach 10
  Minuten (Tempo 37) bei rund 15.000 Einheiten und dort auf etwa ein Tausendstel genau, so bleibt alles unter rund 5100
  Einheiten. 4800 ist ein Vielfaches beider Abschnittslängen (60 und 40). Die Strecke steht als `m_distance` im
  Inspector und lässt sich zum Ausprobieren auch im Play Mode klein stellen.
  - Es rücken alle Root-Objekte außer dem UI. Die Gruppen der Szene (`Systems`, `Playership`, `Cameras`, `Environment`)
    bleiben dabei im Ursprung, ihre Kinder rücken: Schiff und Kamera bewegen sich in ihrer Gruppe, ihre lokale Position
    wüchse sonst mit der geflogenen Strecke, und die Genauigkeit wäre wieder weg. Welche Objekte Gruppen sind, merkt
    sich `FloatingOrigin` in `Awake`, bevor der erste Abschnitt spawnt, denn auch die Wurzeln der Abschnitte sind leer.
  - Partikel, die im Weltraum simulieren, verschiebt es selbst (den Staub der Münzen, bis v1.6.0 die Rauchspuren am
    Debris der Explosion), seit v1.7.0 auch die Punkte jedes `TrailRenderer`, danach gleicht `Physics.SyncTransforms()`
    die Collider ab. Die Punkte eines Schweifs rücken **vor** seinem Objekt: Den neuesten führt Unity mit dem Objekt
    mit, er rückte sonst doppelt und zöge eine Linie über den ganzen Bildschirm. Ein Schweif, der aus ist, behält seine
    Punkte und rückt nicht mit, deshalb leert `EngineFlame` ihn beim Einschalten.
  - Positionen, die nicht in einem Transform stehen, ziehen über das Event `FloatingOrigin.WorldShifted` nach, derzeit
    nur die Spawn-Position im `TileManager`. Neuer Code, der Positionen als Zahl speichert, meldet sich dort an. Nicht
    betroffen: `BendWorld` krümmt relativ zur Kamera, der Sternenhimmel ist eine Skybox, die Audio-Quellen sind 2D, und
    der Score hängt an der Zeit.
  - Geprüft in v1.4.13: Ein Run mit festem Zufall spawnte mit Zurückrücken alle 120 Einheiten dieselben 46 Abschnitte an
    denselben Stellen wie ohne. Die Explosion behielt beim Zurückrücken mitten im Effekt in jedem Frame ihre
    Partikelzahlen (kein Schwall durch „Emit over Distance“). Ein Bild bei z = 4800 und dasselbe nach dem Zurückrücken
    unterscheiden sich in 0,1 % der Pixel, einzeln und fast alle in Partikeln: Das ist die Rechengenauigkeit bei 4800
    selbst, und es betrifft nur diesen einen Frame. Ein Zurückrücken dauert im Editor 0,2 bis 0,4 ms.
- **Effekte** (Staub beim Einsammeln einer Münze, Explosion beim Crash) entstehen zur Laufzeit im Root. Die Explosion
  löscht sich nach 3 s selbst (`k_ExplosionLifetime` in `PlayerMotor`), leer ist sie nach 2,8 s. Wer sie austauscht,
  passt die Zeit mit an. Den Staub gibt es seit v1.7.0 einmal pro Run für alle Münzen, bis dahin entstand für jede Münze
  ein Objekt, das sich nach 2 s löschte.
- **Drehen ohne Animator** (seit v1.4.12): Asteroiden und Münzen tragen einen `Spinner` mit Grad pro Sekunde um die x-,
  y- und z-Achse ihres Parents, und `Systems/SpinManager` dreht alle in einem einzigen `Update`. Mehrere Achsen lassen
  einen Asteroiden taumeln. Bis v1.4.11 drehte jedes Objekt ein eigener Animator auf „Always Animate“, rund 185
  gleichzeitig, mit Kurven aus Blender, die in jedem Durchlauf bis zum Stillstand abbremsten und wieder anliefen. Jetzt
  drehen sie gleichmäßig (Entscheidung Oktober 2026): jeder Asteroid um dieselben Achsen wie sein alter Clip und mit
  dessen mittlerem Tempo, die Münze mit 100°/s um die Senkrechte, so schnell, wie man sie vorher beim Einsammeln sah.
  `Asteroid005`, `006`, `007`, `017` und `025` drehen sich nicht, wie schon vorher. Eingesammelt schrumpft die Münze in
  0,1 s auf null (`Coin`, siehe „Münzstaub“ in `coin.md`). Ein neues drehendes Objekt bekommt einen `Spinner`, keinen
  Animator. Wie schnell, setzt ein Skript mit `DegreesPerSecond`, so bei den Trümmern der Collectibles. Seine erste
  Drehung gehört dann schon in `Instantiate`, denn der `Spinner` merkt sie sich in `Awake`.
- **Was der Animator in jedem Frame überschrieb, steht jetzt im Prefab:** die Startdrehung von `Asteroid001` (-90° um x,
  seit v1.7.0 steckt sie in seinem neuen Modell) und die Skalierung 1 statt 1,1 des alten Modells in `Asteroid021`. In
  `AsteroidField004` und `005` saßen drei Modelle versetzt zu ihrer Wurzel, im Spiel war das nie zu sehen, die
  Verschiebung ist weg. Geprüft in v1.4.12: Alle 564 Renderer in Chunks und Feldern standen beim Spawnen an derselben
  Stelle, gleich groß und höchstens 0,7° anders gedreht. Elf stehende `Asteroid001` in den Feldern (ohne `Spinner` und
  Collider) hatten die Startdrehung nie, sie stehen seit dem neuen Modell um 90° anders.
- **Kein Collider dreht sich** (seit v1.7.0, das prüft `ChunkTests`): Bei Asteroiden und Münzen sitzt die Kugel an der
  Wurzel, der `Spinner` am Modell darunter. Bis dahin drehten die Kugeln mit, und die Physik zog ihre Pose in jedem
  Frame nach, obwohl sich eine Kugel um ihren Drehpunkt dabei nicht ändert. Still sparen die 16, die im Mittel da sind,
  im Editor 3 bis 4 % der Arbeit pro Frame (zwei Läufe, 0,79 statt 0,82 ms).
- **Was das Drehen kostet,** gemessen im Editor in v1.4.12 im Hauptmenü: mit den Animatoren 0,28 ms Animation pro Frame,
  ohne sie 0,065 ms (es blieb der Puls von „Tap to Start“), dafür 0,07 ms für den `SpinManager` mit 184 Spinnern.
- **Hindernisse auf der Strecke:** `PlayerMotor` crasht nur an Collidern mit Tag `Obstacle`. Ein fester Collider ohne
  das Tag hält das Schiff bloß auf, es hängt dann fest, und der Score läuft weiter. So war es bis v1.4.8 an
  `Asteroid017` in Chunk023, Chunk027 und Chunk029. In den Asteroiden-Prefabs (`Prefabs/Asteroids/`) steht `Obstacle` an
  der Wurzel und am Modell darunter: Die runden haben ihre Kugel seit v1.7.0 an der Wurzel, die großen ihre Boxen und
  Kapseln am Modell. Der große Felsbogen `Asteroid023` (Chunk022, Chunk027) hat bewusst keinen Collider: Er lässt alle
  drei Spuren frei, das Schiff fliegt hindurch. Nach jedem neuen oder getauschten Hindernis (etwa im Remaster, v1.7.0)
  `ChunkTests` laufen lassen.
- **Maße, die zusammenpassen müssen** (gemessen in v1.7.0): Die Spuren liegen 3,5 auseinander. Das Schiff trifft mit
  einer Kugel vom Radius 0,255 an seinem Drehpunkt, die Asteroiden mit einer vom Radius 2,89 (nur `Asteroid021` hat
  2,63), die Münzen mit 2,1. Es crasht also 3,1 Einheiten vor der Mitte eines Asteroiden, die Nase der Schiffe (1,5 bis
  2,4 vor dem Drehpunkt) steckt dann meist schon in ihm. `Playership/Ship` ist um 180° gedreht und auf 0,085 skaliert,
  die Modelle haben ihre Nase deshalb bei -z (in Blender bei +y), und eines in echter Größe braucht in der Wurzel seines
  Prefabs Skalierung 11,76.

## Tags

- **Tags:** `Player` (Schiff), `Obstacle` (Crash) und `MainCamera` (Unity-Standard) werden gebraucht, `Coin` steht an
  der Münze, das Spiel liest es nicht, nur `ChunkTests` prüft es. `Pause`, `Shop`, `TileManager`, `Audio` und
  `Shootable` las kein Code, sie sind seit v1.4.5 entfernt, ebenso das deaktivierte `SkinChange` an der `ShopCamera` und
  ein ungenutzter `CharacterController` am `TileManager`.
- **Tags nie bei offenem Editor aus der Mitte der Liste löschen.** In Dateien stehen Tags als Text, im Speicher als
  Nummer nach ihrer Position in der Liste. Als in v1.4.5 `Shootable` vorne wegfiel, rutschten `Coin` und `Obstacle` im
  laufenden Editor eine Stelle nach vorn: Asteroiden hießen „Undefined“, Münzen „Obstacle“, und im Play Mode tötete kein
  Asteroid mehr. Auf der Platte blieb alles richtig. Danach also alle Prefabs neu importieren (`ImportAsset` mit
  `ForceUpdate`) oder Unity neu starten, und vorher nichts speichern. Auch im Spieltest prüfen, ob das Schiff noch
  crasht.
