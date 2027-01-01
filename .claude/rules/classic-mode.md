---
paths:
  - "Space-Escaper/Assets/**/ClassicMode/**"
  - "Space-Escaper/Assets/UI/Images/2020/**"
  - "Space-Escaper/Assets/UI/Images/2021/**"
  - "Space-Escaper/Assets/Audio/Classic/**"
  - "Space-Escaper/Assets/Effects/**"
---

# Classic Mode

Seit v1.7.2, zuerst als Versuch auf dem Branch `test`, seit dem 29.12.2026 steht fest, dass er bleibt (Moritz: „Ich
finde der Classic mode bleibt schon“). Ein Schalter in den Settings zeigt das Spiel wie das Original, gemeint ist v1.2
vom November 2020. Strecke, Treffer, Tempo, Kamera im Run, Preise und Spielstand bleiben, alles, was man sieht und hört,
kommt aus 2020: Himmel, Licht, Raumhafen, Hangar, Schiffe, Flammen, Felsen, Münzen, Effekte, Sounds und die UI. Auch das
Schiff fliegt wie damals.

- **Der Look geht vor** (Moritz, 29.12.2026: „es soll vorallem halt vom look und sound so sein wie og.“). Der Code darf
  neu sein, und die alten Modelle darf man reparieren und schlanker machen, „aber nichts was den look ändert“. Vorlagen
  sind fünf Screenshots von Moritz von damals und der Trailer, sie liegen in `Recordings/ClassicMode/`. Gemessen, nicht
  geschätzt: Platz und Größe jedes Knopfs, Kamera, Plattform und Schiff im Hangar.
- **Was es 2020 nicht gab, zeigt er nicht** (Moritz, 29.12.2026: „Genau so“). Das gilt auch für alles, was noch kommt,
  etwa das Schild (v1.9.0): Im Modus bleibt es weg und braucht dort keinen alten Look. Seit v1.8.0 treibt dort auch kein
  Collectible auf der Strecke, und die Meter bis zum nächsten stehen still.
- **Alles Alte steht in einem Asset,** `Data/ClassicMode/Resources/ClassicLook.asset`: Himmel, Licht, Raumhafen, Hangar,
  die Screens, Explosion und Münzstaub, zu jedem Schiff von 2020 Modell, Größe im Hangar und Flamme und zu jedem Modell
  der Strecke sein altes. Was die Szene oder ein `ShipData` verlinkt, läge immer im Speicher. Aus dem `Resources`-Ordner
  lädt das Spiel es erst, wenn der Modus an ist, und danach verschwindet es wieder. In den Build kommt es immer.
- **Entschieden wird einmal, wenn die Szene lädt:** `ClassicMode` unter `Systems` wacht vor allen anderen auf
  (`DefaultExecutionOrder(-200)`), liest `SaveData.IsClassicMode` und tauscht Himmel, Licht, Raumhafen, Hangar und
  Screens. Was erst später entsteht, fragt dort nach, wie es aussieht: `PlayerShip` und `Hangar` (`GetModel`,
  `GetEngineFlame`, `GetHangarScale`), `TileManager` (`DressTile`), `PlayerMotor` und `Coin` (`Look.Explosion`,
  `Look.CoinDust`), das `AudioSystem` nach der Bank (`IsOn`). Neues, das 2020 anders aussah, macht es genauso.
- **Die Strecke** entsteht wie heute, danach tauscht `ClassicTile` am Abschnitt an jedem `MeshFilter` Mesh und Material
  gegen die von 2020 (`ClassicTrackPiece`, im Editor 0,05 ms pro Abschnitt). Collider, `Spinner` und Plätze bleiben:
  Derselbe Run endete in beiden Looks auf den Zentimeter genau an derselben Stelle. Das Leuchten der Münze hat kein
  Vorbild und geht aus. Ein neues Modell auf der Strecke braucht hier auch ein altes, das prüft `ClassicModeTests`.
- **Geflogen wird wie 2020** (Moritz, 29.12.2026: „die neuen flight controls also so wie die barrel roll und so raus“):
  Neigung, Nase und Rolle sind aus. Beim Crash wackelt die Kamera nicht, und das Handy vibriert nicht, denn beides gab
  es damals auch nicht, und die alten Settings hätten keinen Schalter dafür. `ShipTilt`, `CameraMotor` und `Vibration`
  fragen `ClassicMode.IsOn`.
- **Die UI** ist ein Prefab mit sechs eigenen Screens, `Prefabs/ClassicMode/ClassicUI.prefab`: Hauptmenü, Run, Pause,
  Settings, Hangar und Tod. `ScreenManager.ChangeScreens` setzt sie an die Stelle der heutigen, Übergänge und Blende
  laufen wie heute.
  - **Skripte:** je ein kleines in `Scripts/ClassicMode/` (`ClassicScreen` und die davon erben). Nur der Hangar nimmt
    den heutigen `ShopScreen`, ihm fehlen dann Münzen und Familienname. Ein Prefab kann nicht in die Szene zeigen, die
    Screens suchen sich `GameManager` und Co. deshalb beim Aufwachen.
  - **Die Bilder von 2020** sind direkt drauf, mit ihren englischen Wörtern in Neuropol X. Die alte UI ist deshalb in
    jeder Sprache englisch. Text sind nur die Zahlen (ohne Tausenderpunkt, wie damals), „Tap to start“ und „Classic
    Mode“, in Bruno Ace. Auf dem Todesbildschirm standen die Zahlen 2020 in Good Times, etwas fetter. Das bleibt so
    (Moritz, 29.12.2026: „fein so“).
  - **Den Kopf „Settings“,** den Preisknopf ohne Preis und den grünen Knopf ohne Wort macht `classic_pictures.py` aus
    den alten Bildern. Der Kopf liegt als Flicken auf der Tafel der Pause, so braucht der Atlas die große Tafel nur
    einmal.
  - **Jedes Bild behält seinen durchsichtigen Rand:** „Select“, „Selected“ und der Preisknopf teilen sich einen Platz.
    Eng zugeschnitten war der Preisknopf darin zu einem hohen Block gezogen (gefunden von Moritz), das meldet jetzt
    `ClassicModeTests`.
  - **Im Hauptmenü** steht der Schriftzug „SPACE ESCAPER“, und „Tap to start“ sitzt zwischen Schiff und Hangar-Knopf
    (Moritz, 29.12.2026). Der Schriftzug ist der aus dem Menü von v1.3, so groß und so hoch wie dort. Das Logo von 2020
    mit Mutter, Schiff und Felsen liegt in `Branding/TitleLogo.png`.
  - **Nicht dabei,** weil es das 2020 nicht gab: Popups und Wisch-Hinweis im Run, Lautstärke, Sprache, Vibration,
    Farbschemata, Credits, Achievements und Collectibles. Achievements zählen trotzdem und warten an der Medaille des
    heutigen Menüs.
  - **Die Settings** kennen wir auf keinem Bild, sie folgen der Pause. Das bleibt so (Moritz, 29.12.2026: „ja passt so,
    mehr gab es nicht meine ich“).
- **Der Schalter** speichert und lädt die Szene hinter der Blende neu. In der heutigen Pause ist er ausgegraut (Canvas
  Group mit Alpha 0,16, im linearen Licht so hell wie 40 % in den Mockups), denn das Neuladen beendete den Run. Zurück
  geht es über den grünen Knopf „Classic Mode“ in den alten Settings, den es nur im Menü gibt.
- **Der Hangar** hat eine eigene Kamera: `ClassicHangar` nennt ihren Platz und ihr Sichtfeld, `Hangar.ChangeBuilding`
  stellt sie dorthin. Das Gebäude ist gekrümmt, die Plattform nicht. Sie steht still wie 2020, eine andere Familie ist
  sofort da. Bei der Fahrt ginge sie auf 16:9 und Tablets durch die Kisten vorn links.
- **Glanz wie im Standard-Shader** (`_GLOSS` in `ANIMO/BendWorld`): Raumhafen und Plattform hatten 2020 Unitys
  Standard-Shader mit einem weichen Glanz, der Raumhafen mit Smoothness 0,5, die Plattform mit 0 und Grau 0,8. Alles
  andere ist matt.
- **Die Modelle von 2020** liegen in `Models/ClassicMode/`: `ClassicTrack.fbx` mit den 25 Felsen und der Münze, fertig
  gedreht und so groß wie die heutigen, und `ClassicSpaceport.fbx`. Form, Normalen und UVs sind die von damals, das
  prüft `classic_track_check.cs` Dreieck für Dreieck.
  - **Mittig gesetzt** sind die runden Felsen, wie die heutigen. `003` und `004` ragten beim Drehen sonst ins Schiff auf
    der Spur daneben (2,19 und 2,13 statt höchstens 1,90).
  - **Repariert** sind 289 Dreiecke, die nach innen zeigten, man sah dort in das Modell hinein: 85 im Tunnel (`007`), 71
    an drei anderen Felsen und 133 am Raumhafen, vor allem an den Sockeln zweier Türme. Sie sind jetzt von beiden Seiten
    zu sehen (`classic_repairs.py`).
  - **Unverändert** sind Schiffe, Hangar und Plattform: Sie haben keinen sichtbaren Fehler, und im Hangar sind es samt
    Schiff nur 22.000 Eckpunkte.
  - **Flache Flächen teilen sich ihre Eckpunkte** (Moritz, 29.12.2026: „damit sie weniger eckpunkte haben“). 2020 hatte
    jede ihre eigenen, nur um flach zu sein. Jetzt rechnet `BendWorld` ihre Richtung aus den Ableitungen der Position
    (siehe „Zwei Fallen“ in `asteroids.md`), das sieht genauso aus: die Strecke 56.000 statt 115.000, der Raumhafen
    30.000 statt 68.000 Eckpunkte. Eine graue Ecke (Vertexfarbe 128) heißt flach. Flächen mit anderen Normalen und
    hauchdünne behalten ihre und sind weiß. Grau statt Schwarz, weil nirgends steht, ob ein Modell ohne Vertexfarben auf
    dem Handy als weiß oder als schwarz ankommt.
  - **Leichte Modelle für die Ferne:** Die runden Felsen und die Münze haben ein zweites (`Asteroid001Far` …, 100 bis
    590 Eckpunkte). `ClassicTile` zeigt es, bis das Schiff noch 90 Einheiten vom Abschnitt entfernt ist. Der Wechsel
    ändert im Bild nicht halb so viel wie der Flug von einem Frame zum nächsten. 42 der 252 Felsen im Hintergrund sind
    größer als ihr Modell, bis zu 17-mal, sie zeigen immer das volle: Beim ersten Versuch sah man an ihnen beim Schwenk
    am Start gröbere Flächen.
  - Unitys eigene Mesh LODs (seit 6.2) vereinfachen laut Doku Modelle aus vielen getrennten Stücken schlecht, wie es die
    alten sind.
  - **Wie 2020** verdeckt der rechte Pfeiler hinter dem Tor im Tunnel das Schiff 0,8 s lang, genau dort, wo man nach
    rechts muss. Das bleibt so, ebenso das wenige Licht (Moritz, 29.12.2026: „das ist in ordnung so, wie es gerade
    ist“).
- **Effekte:** `ClassicExplosion.prefab` ist eine Variante von `BigExplosion`, nach 2,2 s leer. Ihre Druckwelle
  verzerrte 2020 das Bild dahinter, zu sehen war davon ein dünner heller Ring. Den zeichnet jetzt ein Bild
  (`ClassicShockwave`). Das Feuer hat wieder das kräftige Gelb von damals (siehe „Die Leuchtfarbe“).
  `ClassicCoinDust.prefab` ist wie der heutige Staub ein Effekt für alle Münzen, sein unsichtbares Teilchen löst
  `DustExplosion` aus. Die Wolke bleibt stehen, wo die Münze war, und die schrumpft wieder in 0,25 s.
- **Sounds:** Was 2020 still war, ist im Modus still: Start, Spurwechsel, Highscore und zu wenig Münzen (Moritz,
  27.12.2026). Musik und Explosion sind so laut wie in der Szene von 2021 (0,72 im Menü, 0,905 im Run, 0,53), und der
  Motor ist gleich da.
- **VAGOR und FTR 500** gab es in v1.2 nicht, die Pfeile im Hangar überspringen sie (`HasShip`). Wer einen davon fliegt,
  startet mit dem ARISTOCRAT. Im Spielstand bleibt sein Schiff stehen, bis er im alten Hangar ein anderes wählt. Flüge
  in gekauften Schiffen zählt der `AchievementTracker` deshalb nach dem geflogenen Schiff, nicht nach dem im Spielstand.
- **Licht gibt nur die Sonne,** weiß mit 1,0. Was sie nicht erreicht, ist schwarz, im Hangar auch der Fensterrahmen. So
  zeigt es der Trailer von 2020, und die Szene von 2021 (`c49e85f`, Unity 2019.4) erklärt es: „Auto Generate“ war aus
  und das Licht nie gebacken. Das blaue Umgebungslicht aus Unitys Standard-Himmel kam erst mit dem Update auf Unity 6.
  Am Flügel des ARISTOCRAT gemessen: im Trailer (168, 182, 187), im Modus (167, 182, 191), mit dem Umgebungslicht (180,
  202, 224).
- **Der Dunst** beginnt im Modus erst in 10.000 Einheiten Entfernung. Den Fog auszuschalten reicht nicht, `Space.hlsl`
  liest seine Grenzen trotzdem.
- **Gezählt** im Editor, derselbe Run in beiden Looks: 174 statt 179 Draw Calls, 7 statt 14 SetPass, 143.000 statt
  134.000 Dreiecke und 132.000 statt 114.000 Eckpunkte. Ein Pixel Fels rechnet 43 statt 119 Anweisungen. Vor den
  leichteren Modellen waren es 216.000 Dreiecke, 474.000 Eckpunkte und 23 Anweisungen, damit lief v1.5.0 auf dem Pixel 9
  Pro mit 60 FPS. Der Modus selbst lief noch auf keinem Handy.
- **Neu bauen und ansehen:** Die Skripte liegen mit Vorlagen und Bildern in `Space-Escaper/Recordings/ClassicMode/`, den
  Ordner ignoriert Git. Was sie überschreiben, behält seine IDs.
  - **Modelle:** `classic_track.cs`, dann `classic_repairs.py` und `classic_track.py` (Blender), zum Schluss
    `classic_track_check.cs`. `classic_track_sight.py` misst, wie lange der Pfeiler das Schiff verdeckt.
  - **UI:** `classic_pictures.py`, `classic_font.cs`, `classic_ui.cs`. Einzelbilder jedes Screens ohne Play Mode macht
    `classic_ui_shots.cs`.
  - **Der Rest:** `classic_assets.cs` baut Materialien, Prefabs und das Asset, `classic_scene.cs` das Objekt in der
    Szene.
  - **Ansehen:** `classic_shots.cs` spielt den Modus über seine Buttons durch, `classic_run.cs` fliegt dieselbe Strecke
    in beiden Looks, `classic_crash.cs` nimmt den Crash Bild für Bild auf, `classic_sounds.cs` hört Hangar und Start ab,
    `classic_cost.cs` zählt. `Vergleich-2020-Screens.jpg` zeigt die Screenshots von 2020 neben dem Modus,
    `Eckpunkte-vorher-nachher.jpg` denselben Moment mit den alten und den leichteren Modellen.

## Effekte von 2020

**Effekte von 2020** (Explosion und Münzstaub aus dem Particle Pack, dazu die eigenen Flammen) zeigt seit v1.7.0 nur
noch der Classic Mode. Der Umstieg auf URP hatte Explosion und Staub im September 2026 beschädigt. Gemerkt haben wir es
erst in v1.7.0, dort sind `Explosion.mat`, `Dust.mat` und `SmokeDark.mat` repariert, `EffectTests` passt darauf auf:

- **Soft Particles** brauchen die Tiefentextur der Kamera, und die macht das URP-Asset nicht. Ohne sie waren das Feuer
  der Explosion und der Staub unsichtbar. Sie sind jetzt aus.
- **„Preserve Specular Lighting“** ließ von jedem Teilchen einen grauen Glanz auf seinem ganzen Quadrat stehen, daher
  die eckigen, grauen Quadrate. Auch das ist aus.
- **Das Leuchten** (`_EMISSION`) hatte der Converter bei Feuer und Staub vergessen, ohne es war das Feuer schwarz. URP
  schaltet es seit 17.7 nach `globalIlluminationFlags` (`RealtimeDirectEmission`).
- **Die Leuchtfarbe** (seit v1.7.2 richtig): Der alte Partikel-Shader las `_EmissionColor` als sRGB, der von URP nimmt
  dieselben Zahlen als linear, denn dort ist sie `[HDR]`. Das Feuer hatte so zu viel Blau und war blass statt kräftig
  gelb, der Staub zu hell. Beide Farben sind umgerechnet (`Color.linear`), am Feuer gemessen im Mittel (246, 235, 33),
  auf Moritz' Screenshot von 2020 (238, 225, 27), vorher (245, 217, 82). HDR war nicht die Ursache.
- **Solche Materialien per Code ändern:** die Werte setzen und danach `ValidateMaterial` des Inspectors rufen
  (`ParticlesLitShader` oder `ParticlesUnlitShader`, per Reflection). Es zieht Keywords und Blending nach, wie der Haken
  im Inspector.
- **Die Verzerrung** der Explosion kommt nicht wieder (Moritz, 25.12.2026), im Weltraum flimmert keine Luft. Im Built-in
  war sie ein GrabPass, den gibt es in URP nicht, und der Converter machte daraus einen hell-orangen Fleck. Das Alpha in
  `ExplosionDistortion.mat` steht deshalb auf 0, das Kind `Shockwave` in `BigExplosion.prefab` und `Shockwave.prefab`
  ist damit unsichtbar. Die des Classic Mode zeigt an seiner Stelle den hellen Ring, den man 2020 davon sah.

## Was zum Look von 2020 gehört

- **Was zum Look von 2020 gehört, bleibt,** obwohl das Spiel es seit v1.7.0 nicht mehr nutzt (Entscheidung 18.11.2026):
  Der Classic Mode zeigt das Original von 2020, am Ende dessen UI, Sounds, Musik, Objekte und Schiffe, aber mit dem
  neuen Code und den heutigen Preisen. Das Remaster hat neue Modelle, Materialien, Texturen, Effekte und Sounds deshalb
  neben die alten gelegt, statt sie zu ersetzen. Die Texte im Spiel setzte 2020 Neuropol X (`Branding/FontsUsed.txt`).
  Ihre kostenlose Lizenz deckt keine Apps ab, aber Bilder, auch Spielgrafik (nachgelesen am 29.12.2026). Die Schrift ist
  seit v1.5.1 gelöscht, die Knöpfe von damals mit ihren Wörtern zeigt der Classic Mode als Bilder, für die Zahlen nimmt
  er Bruno Ace.
  - **Hangar und Raumhafen von damals** sind `Hangar2.fbx` mit `HangarAlternative.mat`, mit orangen Streifen, und
    `NerousSpaceportLowPoly.fbx` mit `SpaceportPalette.mat` in Weiß, Blau und Grün, beide vom September 2020, kurz vor
    dem ersten Release. Der Classic Mode zeigt sie in eigenen Prefabs, gemeint ist der Stand von v1.2 (Moritz,
    27.12.2026).
  - **Die Spielmusik von 2020,** „Cloud Nine“ von Hayden Folker, darf ins Spiel: Das hat der Creator damals selbst
    bestätigt (Moritz, 27.12.2026).
  - **Wie alt eine Datei ist,** steht in ihr selbst: in einer FBX unter `CreationTimeStamp`, in einer PNG aus GIMP im
    Chunk `tIME`. Das Repo beginnt mit dem Stand von 2021 und verrät es nicht.
- **Aufgeräumt in v1.7.0:** 23 Dateien, die nichts nutzt und die kein Classic Mode braucht: 15 doppelte oder leere
  Materialien, ein Entwurf des Tunnels (`Asteroid007`), eine Palette von 3 × 2 Pixeln und die Skin-Bilder von ARISTOCRAT
  und FREETER aus `UI/Images/2021/`. Die UI hatte Schritt 4 von v1.5.1 aufgeräumt, bitgleiche Duplikate v1.4.5. Vor dem
  Löschen prüfen: `AssetDatabase.GetDependencies` über alle Dateien in `Assets/`, „Find References In Project“ fand nur
  2 von 31 Chunks mit der Münze, und dazu das Alter (siehe „Wie alt eine Datei ist“).
- **Aufgeräumt nach v1.7.2** (29.12.2026, Moritz: „ja kannst machen“): Hangar und Raumhafen vom Januar 2021 (v1.3.0, bis
  v1.6.0 im Spiel) und der alte VAGOR vom Dezember 2020 samt Flamme und Skin-Bildern, 35 Dateien mit 20 MB. Das heutige
  Spiel hat eigene, und für den Classic Mode sind sie zu jung. Was doch noch jemand braucht, holt `git restore
  --source=v1.7.2 -- <Pfad>` zurück, ohne es zu stagen, die `.meta` gehört dazu. Geblieben ist `Hangar.blend`, die
  Quelle für das Gebäude von 2020. In v1.7.3 folgte `HangarAlternative.prefab`, das nichts mehr nutzte, der Modus hat
  `ClassicHangar.prefab`.
