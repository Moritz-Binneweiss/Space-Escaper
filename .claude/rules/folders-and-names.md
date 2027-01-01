---
paths:
  - "Space-Escaper/Assets/**/*.meta"
  - "Space-Escaper/Assets/Branding/**"
---

# Ordner und Namen

## Ordnerstruktur

Seit v1.4.5 ist `Assets/` nach Asset-Typ sortiert, wie es Unitys Leitfaden zur Projektorganisation und die
Unity-Templates vorsehen. Im Root von `Assets/` liegen nur Ordner.

| Ordner | Inhalt |
|---|---|
| `Audio/` | Clips in `Classic/` und `New/`, die beiden Banks, der Mixer, in `New/` das Ableton-Projekt der neuen SFX |
| `Branding/` | App-Icon, Splash-Logos und Splash-Hintergrund (Player Settings), Banner, weitere Logos |
| `Data/` | ScriptableObjects mit Spieldaten, nach Gruppe (`Ships/`: ein `ShipData` pro Schiff und der `ShipCatalog`, `Achievements/`: ein `AchievementData` pro Achievement und der `AchievementCatalog`, `Collectibles/`: ein `CollectibleData` pro Fundstück und der `CollectibleCatalog`, `Colorways/`: ein `ColorwayData` pro Farbschema und der `ColorwayCatalog`, `Languages/`: ein `LanguageData` pro Sprache, ihre Texte als JSON und der `LanguageCatalog`, `ClassicMode/Resources/`: `ClassicLook` mit allem von 2020) |
| `Editor/` | Werkzeuge für den Editor: das Test-Menü und seine Assembly Definition |
| `Materials/` | Materialien, nach Gruppe |
| `Models/` | `.fbx` und `.blend`-Quellen samt ihren Texturen, nach Gruppe |
| `Plugins/` | `Android/Vibration.androidlib`, die Berechtigung zum Vibrieren (siehe `vibration.md`) |
| `Prefabs/` | nach Gruppe, dazu `Chunks/` (Streckenabschnitte), `AsteroidFields/` (Hintergrund) und `UI/` (Bausteine der Screens, siehe `ui.md`) |
| `Scenes/` | `Game.unity` |
| `Scripts/` | alle Skripte in Ordnern nach Bereich (siehe unten), im Root nur `SpaceEscaper.asmdef` und `AssemblyInfo.cs` |
| `Settings/` | URP-Asset, Renderer, Global Settings, Volume Profile |
| `Shaders/` | `BendWorld.shader`, seit v1.7.0 auch `ExplosionFire.shader`, `ExplosionWreck.shader`, `Glow.shader`, `Dust.shader`, `EngineFlame.shader`, `Coin.shader`, `CoinGlow.shader`, `Asteroid.shader`, `Sky.shader`, `Hangar.shader`, `Ship.shader`, `SoftShadow.shader`, `Spaceport.shader`, `PowerCore.shader` und `PowerGlow.shader`, seit v1.7.1 `SkyPicture.shader`, seit v1.8.0 `CardWindow.shader`, `CardFoil.shader` und `Glass.shader`, dazu `Space.hlsl`, Dunst und Krümmung für alle |
| `Tests/` | `EditMode/` und `PlayMode/`, je mit den Tests und ihrer Assembly Definition |
| `Textures/` | Texturen der Unity-Materialien, nach Gruppe |
| `UI/` | `Images/` nach Herkunft (siehe unten), `Fonts/` (Schriften, ihre Lizenztexte, ihre Font Assets für TextMesh Pro und seit v1.8.0 `TextStyles.asset`, die Stile für Stücke eines Texts), `UIAtlas.spriteatlasv2` (der Sprite Atlas der UI-Bilder, siehe `ui-layout.md`), `CollectiblesAtlas.spriteatlasv2` (der für die Kacheln der Fundstücke) und `ClassicUIAtlas.spriteatlasv2` (der des Classic Mode) |

- **Gruppen heißen in allen Typ-Ordnern gleich:** `Asteroids`, `Coin`, `Collectibles` (seit v1.8.0), `Explosion` (seit
  v1.7.0), `Hangar`, `PixPal` (die gemeinsame Farbpalette, seit v1.7.0), `Ships`, `Spaceport`, `Skybox` und
  `ClassicMode` (nur, was der Modus eigens braucht, seit v1.7.2). Was zum Schiff gehört, liegt also in `Models/Ships/`,
  `Materials/Ships/`, `Textures/Ships/` und `Prefabs/Ships/`. `Animations/` gibt es seit Schritt 4 von v1.5.1 nicht
  mehr, sein letzter Inhalt war der Animator von „Tap to Start“ (siehe „Keine Animatoren für Übergänge oder kurze
  Effekte“ in `ui.md`). Ein neuer Clip bekäme den Ordner wieder, mit Gruppen wie oben.
- **Neue Assets** kommen in ihren Typ-Ordner und dort in die passende Gruppe, nicht lose in einen Typ-Ordner und nie in
  den Root von `Assets/`. Eine neue Gruppe bekommt in jedem Typ-Ordner, den sie braucht, denselben Namen.
- **Neues aus dem Remaster liegt nach Jahr** (seit v1.7.0, Moritz, 24.12.2026: „fürs erste erstmal überall dann so
  machen“): Neue Modelle, Materialien, Texturen, Prefabs und Effekte kommen in ihrer Gruppe in einen Unterordner ihres
  Jahres, etwa `Models/Ships/2026/` und `Textures/Ships/2026/`, wie die UI-Bilder. Das Alte bleibt, wo es ist, der
  Classic Mode zeigt es (siehe `classic-mode.md`). `Audio/` trennt dasselbe schon mit `Classic/` und `New/`.
- **Modellordner nur als Ganzes verschieben:** Die `.blend`-Quellen verlinken ihre Texturen relativ im eigenen Ordner
  (siehe „Benennung von Dateien und Objekten“), deshalb liegen sie in `Models/` beieinander und nicht in `Textures/`.
- **Skripte liegen nach Bereich** (seit v1.5.0, bis dahin flach, Entscheidung Oktober 2026): `Achievements/` (Daten,
  Regeln und Zählen der Achievements, seit v1.5.3), `Audio/` (`AudioSystem`, `AudioBank`), `ClassicMode/` (seit v1.7.2),
  `Collectibles/` (Daten und Regeln der Collectibles und das Stück auf der Strecke, seit v1.8.0), `Colorways/` (Daten,
  Rollen und Wahl der Farbschemata, seit v1.5.4), `Languages/` (Sprachen und ihre Texte, seit v1.6.0), `Game/`
  (Spielzustand, Score, Bildrate, Auflösung, Vibration, Test-Panel), `Save/` (Spielstand), `Ship/` (das Schiff, seine
  Eingabe, seine Neigung, sein Wrack und die Schiffsdaten), `UI/` (die Screens und ihre Bausteine) und `World/`
  (Strecke, Floating Origin, Drehen, Münze, Raumhafen, Hangar, Kamera, Himmel). Ein neues Skript kommt in den Ordner
  seines Bereichs, die Assembly `SpaceEscaper.asmdef` im Root gilt für alle Ordner darunter. Verschieben nur über Unity,
  siehe „Benennung von Dateien und Objekten“. Ordner, die zwischen `AssetDatabase.StartAssetEditing` und
  `StopAssetEditing` entstehen, kennt Unity erst danach, ein `MoveAsset` hinein scheitert vorher. Also erst die Ordner
  anlegen, dann gebündelt verschieben.
- **UI-Bilder liegen nach Herkunft** (seit v1.4.12): `UI/Images/2020/` hat die 38 Bilder von v1.0 bis v1.2, glänzend
  orange auf 2048er-Leinwänden. `2021/` hatte die 39 aus dem UI-Umbau von v1.3, flach und weiß, heute nur noch den
  Schriftzug `SpaceEscaperText` für den Classic Mode. `2026/` hat die 27 Symbole, Platten, Rahmen, Leuchten, das Logo
  und die Münze aus v1.5.1, die Preisschilder aus v1.4.1 sind seit Schritt 4 weg. Seit v1.5.2 liegen dort auch das
  Schiff am Ende der Credits (`CreditsShip`, seit v1.7.0 das neue, wie die zwölf Skin-Bilder) und die Lizenztexte der
  Symbole, `FeatherMIT.txt` und `LucideISC.txt`, wie die OFL-Texte neben den Schriften, und für die Achievements ihre
  Symbole (`NutIcon`, `ZapIcon`, `FlagIcon`, `BookOpenIcon`, `NavigationIcon`, `ShoppingBagIcon` aus den Beispielen von
  v1.5.2, seit v1.5.3 dazu `PlaneLandingIcon` aus Lucide und `CupIcon`, die Tasse von Feather ohne Dampf, alle nach
  ihrer Form benannt) und der Ring um ihren Anteil (`ProgressRing`), für die Collectibles das Schloss ihrer Plätze
  (`LockIcon`) und die Symbole zweier Abschnitte (`LeafIcon`, `StarCardIcon`). Buch, Blatt und Karte teilen sich
  Collectibles und Achievements, Paket und Medaille die Achievements mit dem Hauptmenü. Seit v1.8.0 hat jedes Fundstück
  ein Bild für seine Kachel, benannt nach ihm (`Logbook1Tile`, `CardNakyuTile`, `YucaoTile` …). Seit v1.5.4 hat jede
  Leuchtfarbe und jedes Sternenlicht eines Farbschemas eine eigene Leuchte, nach ihrer Farbe benannt (`PlateGlowOrange`,
  `PlateGlowCyan` … und `PlateGlowGold`, `PlateGlowYellow`, `PlateGlowCream`, siehe „Farbschemata“ in `colorways.md`).
  Die Münze zeigt seit v1.7.0 die neue aus dem Spiel, von vorn gerendert, bis dahin war es die aus `2020/`, auf die
  Mutter zugeschnitten (siehe „Nicht größer importieren als gezeigt“ in `textures.md`). Das Spiel nutzt 71 aus `2026/`.
  Der Classic Mode zeigt 27 der 38 aus `2020/`, an den Skin-Buttons sind es schlichte Farbfelder (`Skin1Button`,
  `FreeterSkin1` …), und drei aus `2026/`, die aus alten Bildern entstanden sind (`ClassicSettingsHeader`,
  `ClassicPriceButton`, `ClassicModeButton`), dazu im Hauptmenü den Schriftzug aus `2021/`. In den übrigen elf stecken
  vor allem die Preise von damals. Neue Bilder kommen in den Ordner ihres Jahres.
- **Woher die Zuordnung stammt** (die Namen verraten es nicht): Die Bilder von 2020 lagen auch im Ordner `GUI/` der
  Quelldateien des Originals, die im Januar 2026 ins Repo kamen (`84f02f9`). Sieben tragen einen PNG-Zeitstempel von
  August oder September 2020, und die Szene von v1.3 nutzte nur `CoinIcon`. Die Bilder von v1.3 sind exakt
  zugeschnitten, ihre `.meta` kannte schon iOS als Plattform, und die Vagor-Bilder gehören dazu (Vagor kam mit v1.3).
- Fremd-Pakete bleiben an ihrem Platz, Asset-Store-Updates erwarten sie dort.
- Assets, die nicht in einer Szene oder einem Prefab referenziert sind, landen nicht im Build - Aufräumen in `Assets/`
  ist also Repo-Hygiene, keine Build-Größen-Optimierung.
- Gleiche Texturen in `Models/` und `Textures/` sind Absicht: die einen gehören zu den `.blend`-Quellen, die anderen zu
  den Unity-Materialien.

## Benennung von Dateien und Objekten

Seit v1.4.5 heißen alle eigenen Dateien, Ordner und Objekte in Szene und Prefabs einheitlich: **PascalCase, Englisch,
ohne Leerzeichen und Sonderzeichen.** Fremd-Pakete (`TextMesh Pro/`, `Effects/EffectExamples/`) bleiben, wie sie
geliefert wurden.

- **Nummern in Serien dreistellig** (`Asteroid001`, `Chunk000`, `AsteroidField007`), Varianten einstellig
  (`AristocratSkin2`). Schiffsfamilien ausgeschrieben, keine Kürzel wie ACT oder VGR. Nur der FTR 500 (`Ftr500`) heißt
  wirklich so. Eine Kopie im Project-Fenster bekommt seit v1.4.12 die nächste freie Nummer ohne Leerzeichen (Project
  Settings > Editor, „Space Before Number in Asset Names“ aus): aus `Asteroid001.prefab` wird `Asteroid026.prefab`, aus
  `Coin.prefab` `Coin1.prefab`. Bis dahin hieß sie `Asteroid001 1.prefab`.
- **Animationsclips** heißen `Ziel_Zustand` (bis v1.5.1 `TapToStart_Pulse`), das ist der einzige erlaubte Unterstrich.
  Texturen enden auf `Color` (`Asteroid001Color.png`).
- **Ungenutzte Doppelgänger** einer benutzten Datei tragen `Unused` am Ende, damit sie beim Aufräumen auffallen (derzeit
  gibt es keine).
- **Sprachdateien heißen nach ihrem Sprach-Tag** (`en.json`, `de.json`, seit v1.6.0), wie Übersetzungswerkzeuge es
  erwarten, ihre `LanguageData` nach der Sprache (`English`, `German`).
- **Szene-Objekte nach ihrer Rolle:** `…Button`, `…Text`, `…Icon`, `Title`; die Grafik eines Buttons heißt `Image`.
  Kopien-Endungen wie `(1)` kommen weg (`Coin`, `Asteroid012`), Namen dürfen unter Geschwistern doppelt vorkommen.

Beim Umbenennen:

- **Dateien nur über Unity verschieben** (`AssetDatabase.MoveAsset`), nie im Explorer: So bleiben GUID und `.meta`
  erhalten, und keine Referenz bricht. Unity importiert Modelle dabei neu, bei vielen `.blend`-Dateien dauert das
  Minuten. Die CLI bricht einen Aufruf nach seiner Zeitgrenze ab (`--timeout`, bei `script eval` 30 s), die Arbeit läuft
  aber weiter. Danach warten, bis `script eval` wieder antwortet, und das Ergebnis selbst prüfen.
- **Nur Groß-/Kleinschreibung ändern** geht unter Windows in Unity nur über einen Zwischennamen und in Git nur per `git
  mv`. Sonst behält der Index den alten Namen, weil `core.ignorecase` an ist.
- **Texturen neben `.blend`-Quellen:** Blender verlinkt sie relativ über den Dateinamen. Nach dem Umbenennen die Links
  per Blender im Hintergrund nachziehen (`blender.exe -b --python …`, Blender liegt über Steam), sonst fehlen sie beim
  nächsten Öffnen. So in v1.4.5 bei 35 Dateien gemacht.
- **Objekte, die eine Animation über ihren Pfad ansteuert:** Ein Clip speichert den Pfad und einen Hash davon, ein
  Umbenennen bricht die Animation still. Mit `AnimationUtility` umhängen, nicht per Text. In der Szene animieren seit
  v1.4.10 alle Clips ihr eigenes Objekt, bis dahin steuerte `GameMenu_Show` auch `UI/GameMenu/CoinIcon` an.
- **Objekte in Prefabs per Text umbenennen** (`m_Name` der GameObjects, `value:` unter `propertyPath: m_Name`), aus
  demselben Grund wie unter `code-style.md`. Ältere Prefabs liegen auf der Platte noch mit CRLF, Git normalisiert das
  beim Commit. Damit ein Prefab nicht versehentlich neu geschrieben wird, speichert der Prefab Mode seit v1.4.12 nicht
  mehr von selbst (Project Settings > Editor, „Allow Auto Save“ aus). Beim Verlassen fragt Unity, ob gespeichert werden
  soll.
