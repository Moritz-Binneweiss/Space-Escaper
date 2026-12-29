# Space Escaper

3-Lane Endless Runner für Android, Unity **6000.7.1f1** (6.7 LTS), URP 17.7.0.
Ursprünglich 2020 in Unity 2019.4 gebaut und im Play Store veröffentlicht - aktuell
ein Legacy-Projekt, das schrittweise modernisiert wird. Hobbyprojekt, kein Zeitdruck,
Arbeit passiert in unregelmäßigen Sessions.

## Aufbau

Repo-Root ≠ Unity-Projekt: das Unity-Projekt liegt in `Space-Escaper/`.

- `Space-Escaper/Assets/Scripts/` - 98 Skripte, ~9700 Zeilen, alle im Namespace
  `SpaceEscaper` (Stil siehe „Code-Stil“), in Ordnern nach Bereich (siehe
  „Ordnerstruktur“). Einstiegspunkte: `Game/GameManager.cs` (Spielzustand),
  `Game/RunScore.cs` (Score und Münzen eines Runs), `Ship/PlayerMotor.cs` und
  `Ship/PlayerShip.cs` (das Schiff), je eine Komponente pro Screen in `UI/`
  (`MainMenuScreen.cs` usw., siehe „UI“), `Audio/AudioSystem.cs`,
  `Ship/MobileInput.cs`, `World/TileManager.cs` (Spawning), `Save/SaveSystem.cs` /
  `Save/SaveData.cs` (Spielstand), `Ship/ShipData.cs` / `Ship/ShipCatalog.cs`
  (Schiffe), `Achievements/AchievementTracker.cs` und
  `Achievements/AchievementProgress.cs` (Achievements, siehe „Achievements“ unter „UI“),
  `Colorways/ColorwayManager.cs` und `Colorways/ColorwayColor.cs` (Farbschemata, siehe
  „Farbschemata“ unter „UI“), `Languages/LanguageManager.cs` und `UI/LocalizedText.cs`
  (Sprachen, siehe „Sprachen“ unter „UI“), `ClassicMode/ClassicMode.cs` (siehe „Classic Mode“).
- `Space-Escaper/Assets/Tests/` - EditMode-Tests in `EditMode/`, die PlayMode-Tests in
  `PlayMode/`, siehe „Tests“.
- `Space-Escaper/Assets/Editor/` - das Test-Menü im Editor, siehe „Tests“.
- `Space-Escaper/Assets/Scenes/Game.unity` - **die einzige Szene**. Menü, Hangar/Shop
  und Gameplay laufen alle darin; "Quit" lädt die Szene komplett neu.
- `Space-Escaper/Assets/Audio/` - Audio-Clips in `Classic/` (Originale von 2020)
  und `New/`, dazu `ClassicBank.asset`, `NewBank.asset` und `GameAudio.mixer`, in
  `New/` außerdem das Ableton-Projekt der neuen SFX. Siehe Abschnitt „Audio-System“
  unten.
- Alle übrigen Ordner in `Assets/` sind nach Asset-Typ sortiert, siehe
  „Ordnerstruktur“. `TextMesh Pro/` und `Effects/EffectExamples/` sind
  Fremd-Pakete. Benennung siehe „Benennung von Dateien und Objekten“.
- `Space-Escaper/ProjectSettings/` - Android-Buildeinstellungen, Tags, Layer.

## Arbeitsweise

- **Unity ist die Wahrheit beim Kompilieren.** Seit v1.4.11 kennt VS Code die Projekte
  wieder und zeigt echte Fehler samt Unity-Analyzern (siehe „VS Code“ unter
  „Unity-Besonderheiten“), bis dahin sagten seine Warnungen nichts. Ob das Projekt baut,
  entscheidet trotzdem Unity, etwa nach neuen Skripten, bevor Unity die Projektdateien
  neu geschrieben hat.
- Änderungen klein und fokussiert halten; lieber die Ursache beheben als das Symptom.
- Bestehende Struktur und Namensgebung nicht ohne Anlass umbenennen.
- Kein Gameplay-System entfernen/umbenennen, ohne vorher alle Aufrufstellen zu prüfen -
  vieles hängt über Inspector-Referenzen und Unity-Events zusammen, nicht über Code-Aufrufe.
  Grep findet diese Verbindungen nicht; `Game.unity` und die Prefabs mitdurchsuchen.
- Keine destruktiven Git-/Dateioperationen ohne ausdrückliche Aufforderung.
- **Tests auf dem Handy** ausführlich erst kurz vor v2.0 (Entscheidung Oktober 2026).
  Bis dahin reichen Tests im Editor und kurze Stichproben auf dem Handy. Test-APKs
  nur bauen, wenn danach gefragt wird. Die letzte Stichprobe war v1.5.0, v1.5.1 bis v1.7.2
  sind nur im Editor geprüft (Moritz, 24.12.2026: „erstmal nicht“).

## Code-Stil

Seit v1.4.5 folgen alle Skripte dem Unity-Styleguide „Use a C# style guide for
clean and scalable game code“ (Unity-6-Ausgabe, 2025, PDF über
unity.com/resources/c-sharp-style-guide-unity-6). Wo er die Wahl lässt, gilt hier:

- **Namespace** `SpaceEscaper` für alle Skripte. In `unity command script eval` deshalb
  `SpaceEscaper.GameManager` usw. schreiben. Veraltete APIs meldet
  `script eval` seit dem Update auf Unity 6.7 nur noch als Warnung, etwa
  `FindObjectsByType` mit `FindObjectsSortMode`. Was Unity schon gesperrt hat, etwa
  `GetInstanceID` (jetzt `GetEntityId`), kompiliert nicht.
- **Namen:** private Felder `m_camelCase`, private statische Felder `s_camelCase`,
  Konstanten `k_PascalCase`, Typen, Methoden und Properties PascalCase, lokale
  Variablen und Parameter camelCase. Booleans beginnen mit einem Verb
  (`m_isMusicMuted`, `HasSwipedLeft`), Methoden auch (`OpenHangar` statt `HangarOn`).
  Keine Abkürzungen außer in Mathe (`k_VolumeRangeDb`).
- **Keine öffentlichen Felder.** Was im Inspector stehen soll, ist
  `[SerializeField] private` (Attribut in derselben Zeile), andere Klassen lesen
  über Properties (`public bool IsMusicMuted => m_isMusicMuted;`).
- **Strings als Konstanten** oben in der Klasse: Animator-Trigger, Tags,
  Szenenname, Dateiname des Spielstands. Die Werte selbst sind Daten und bleiben,
  wie sie sind (etwa der Tag `Obstacle` oder `SaveData.json`), sonst brechen
  Prefabs und Spielstände.
- **Formatierung:** Allman-Klammern, 4 Leerzeichen, Klammern auch um einzelne
  Anweisungen, eine Deklaration pro Zeile, `private` immer ausgeschrieben, `switch`
  mit `default`, Zeilen höchstens 120 Zeichen, UTF-8 ohne BOM, LF. Die
  `.editorconfig` im Repo-Root hält das für die IDE fest.
- **Reihenfolge in der Klasse:** Konstanten, serialisierte Felder, private Felder,
  Properties, Events, Unity-Methoden (`Awake`, `Start`, `Update` …), öffentliche
  Methoden, private Methoden.
- **Events** (seit v1.4.13, das erste ist `FloatingOrigin.WorldShifted`) wie im
  Styleguide: `event Action<…>`, benannt als Verbphrase, im Partizip für „danach“
  (`WorldShifted`). Ausgelöst wird es in einer Methode mit `On` davor
  (`OnWorldShifted`), Handler heißen `Subjekt_Event`
  (`FloatingOrigin_WorldShifted`). An- und abmelden in `OnEnable` und `OnDisable`.
- **Statische Felder setzen sich selbst zurück** (seit v1.5.0), denn der Editor startet
  den Play Mode ohne Domain Reload (siehe „Play Mode ohne Domain Reload“ unter
  „Unity-Besonderheiten“). Jede Klasse leert ihre statischen Felder, Events und
  Properties in einer Methode `ResetStaticState` mit
  `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]`,
  in Komponenten vor `Awake`. Die ruft Unity beim Start des Play Mode als Erstes auf,
  vor dem Laden der Szene. Konstanten und `static readonly`-Werte bleiben, wie sie
  sind, eine `static readonly`-Liste wird geleert (`SpinManager`). Ein neues
  statisches Feld gehört mit hinein, sonst meldet es `StaticFieldTests`. Unity 6.7 hat
  dafür etwas Eigenes, `[AutoStaticsCleanup]`, und warnt vor jedem statischen Feld ohne
  dieses oder das Gegenstück (UAL0010, UAL0013). Unsere Klassen räumen selbst auf und
  tragen deshalb seit v1.7.0 `[NoAutoStaticsCleanup]` aus
  `Unity.Scripting.LifecycleManagement`. Eine neue Klasse mit statischen Feldern bekommt
  beides, die Methode und das Attribut.
- **Kommentare** erklären das Warum, nicht das Was. `/// <summary>` nur an
  öffentlichen Membern, wo der Name nicht reicht, `[Tooltip]` statt Kommentar an
  serialisierten Feldern. Kein auskommentierter Code, keine `#region`, keine
  Trennlinien und keine Tagebuch-Kommentare („früher war …“), das gehört in die
  Commits.

**Umbenennen ist hier gefährlich**, weil Szene und Assets über Namen am Code hängen:

- **Serialisierte Felder:** Unity speichert Werte unter dem Feldnamen. Ein
  umbenanntes Feld verliert seine Inspector-Werte, außer es bekommt vorübergehend
  `[FormerlySerializedAs("alterName")]`. Danach die Szene speichern, betroffene
  Assets neu schreiben lassen und das Attribut wieder entfernen. Prefabs dabei
  lieber per Text anpassen: Unity 6.6 schreibt ältere Prefabs beim Speichern
  komplett im neuen Format, das gibt große Diffs ohne inhaltliche Änderung. Aus dem
  `Playership.prefab` kamen Modelle und Flammen in v1.4.8 deshalb per Text heraus.
  Wechselt ein Feld den Typ, etwa von `GameObject` zu einer Komponente (`Coin.m_dustVfx`
  in v1.7.0), braucht die Referenz im Prefab die fileID der Komponente. Erst das Skript
  kompilieren lassen, dann das Prefab ändern, sonst warnt Unity in jedem Prefab damit.
- **Buttons hängen seit v1.5.0 nicht mehr am Namen:** Jeder Screen verbindet seine
  Buttons im Code (siehe „UI“), ein Umbenennen prüft also der Compiler. Bis v1.4.13
  standen 23 OnClick-Aufrufe als Methodenname in `Game.unity`, ein umbenannter Button
  tat dann einfach nichts. Steht doch wieder ein Aufruf in der Szene, meldet ihn
  `SceneTests`, er liefe zusätzlich zum Code.
- **Klassen von Komponenten:** Datei und Klasse heißen gleich. Umbenennen über
  `AssetDatabase.RenameAsset`, dann bleibt die GUID, und jede Komponente in Szene und
  Prefabs findet ihr Skript. Den Eintrag `m_EditorClassIdentifier`
  (`SpaceEscaper::SpaceEscaper.Klasse`) schreibt Unity 6.6 an vorhandenen Komponenten
  dabei nicht neu, er behält den alten Namen. Per `SerializedObject` nachziehen, so in
  v1.5.0 beim Umbenennen von `AudioSettingsMenu` in `SettingsScreen`.
- **Felder in `SaveData`:** Ihre Namen sind die Schlüssel in der Spielstand-Datei,
  siehe „Spielstand“.
- **Absichern:** vor dem Umbau alle serialisierten Werte dumpen und hinterher
  vergleichen. So lief v1.4.5: 627 Werte, alle gleich. Seit v1.4.11 findet
  `SceneTests` fehlende Skripte und leere Referenzen von selbst. Ob die Werte gleich
  geblieben sind, zeigt weiter nur der Vergleich.

## Tests

Seit v1.4.7 gibt es EditMode-Tests mit dem Unity Test Framework (1.9.0, im
Manifest als direkte Abhängigkeit). Sie liegen in `Assets/Tests/EditMode/` und
prüfen die Regeln des Spielstands ohne Szene: Neuinstallation, älterer Spielstand,
unbekanntes Schiff, Kauf, Münzen nach einem Revive, Highscore, Audio-Einstellungen
und Versionsnummer. Seit v1.4.8 prüfen sie auch die Schiffsdaten
(`ShipCatalogTests`): jedes `ShipData` genau einmal im Katalog, das Startschiff
darin und gratis, alle anderen mit Preis, jedes mit eindeutiger ID,
Modell, Hangar-Größe und Antriebsflamme, jede Familie mit Schiffen. Seit v1.7.0 hat dort
auch jedes seinen eigenen Lack und jede Familie ihren eigenen Flügel für das Wrack nach dem
Crash, und jedes steht auf Beinen, die auf derselben Höhe enden. Seit v1.7.1 prüfen sie auch, wie jede
Familie im Hangar heißt. `ShipWreckTests` prüft dazu die Explosion: Jedes Teil mit Lack bekommt den des
Schiffs, und genau ein Partikelsystem zeigt seinen Flügel. Seit v1.4.9
prüfen sie die Streckenabschnitte (`ChunkTests`): Jeder feste Collider in einem
Chunk trägt `Obstacle`, jeder Trigger ist eine Münze (Tag `Coin` und Komponente
`Coin`), und die Asteroidenfelder haben keine Collider. Seit v1.4.12 haben Chunks
und Asteroidenfelder auch keine Animatoren (siehe „Drehen ohne Animator“ unter
„Aufbau der Szene“). Seit v1.4.11 prüft `SceneTests` die Szene `Game.unity`: kein
fehlendes Skript, jede Referenz unserer Komponenten ist gesetzt (auch in Listen),
jeder Screen unter `UI` hat `Canvas` und `GraphicRaycaster` und keinen Animator (seit
v1.5.5 auch eine Canvas Group, gespeichert ganz sichtbar und Tipps annehmend), und
der `ScreenManager` kennt jeden Screen genau einmal (seit v1.5.5 auch die Blende, die vor
allen Screens sortiert, und das Sheet der Pause, das in ihr liegt, siehe „Übergänge“ unter
„UI“). Seit v1.4.12 gibt es außerdem genau einen `SpinManager`, seit v1.4.13 genau einen
`FloatingOrigin` und seit v1.5.5 genau ein `EventSystem`, das mit `DragThreshold` wie Android
wartet, bevor eine Berührung zum Ziehen wird (siehe „Tippen und Ziehen“ unter „Eingabe“). Seit v1.5.0
steht in der Szene kein Aufruf mehr, den ein Button oder ein anderes Bedienelement
auslöst. Bis dahin prüfte der Test, dass jeder Button-Aufruf Ziel, Methode und
Argument findet. Seit v1.5.1 hat die Szene keinen Legacy-`Text` mehr, alle Texte sind
TextMesh Pro (siehe „Texte“ unter „UI“), und seit v1.7.3 richtet sich keiner mehr in der Höhe nach den
Glyphen, die gerade dastehen (siehe „Senkrecht“ dort). Ebenfalls seit v1.5.1 prüft `SpriteAtlasTests`,
dass jedes UI-Bild der Szene in einem Sprite Atlas liegt und der Packer dafür an ist,
dass jeder Atlas mit in den Build kommt, keiner dreht oder eng packt und keiner ein Bild
hält, das das Spiel nicht nutzt (siehe „Bilder liegen im Sprite Atlas“ unter „UI“).
Ebenso seit v1.5.1 legt `LayoutTests` die Screens so aus, wie zehn Displays sie zeigen,
von Tablets in 4:3 bis zum schmalen Außendisplay eines Klapphandys, fünf davon mit
Kameraloch oder Balken: Alles Sichtbare und jede Tippfläche liegt in der Safe Area, kein
Text läuft aus seinem Rechteck, und jedes Bedienelement nimmt Tipps auf mindestens 48 dp
an (siehe „Layout für alle Seitenverhältnisse“ unter „UI“). Was eine Maske abschneidet,
zählt dabei nicht (seit Schritt 3b von v1.5.1). Seit v1.6.0 prüft er jede Sprache des Katalogs, auch mit
den längsten Zahlen, die ein Text zeigen kann (siehe „Layout im Test“). Die Settings passen auf jedem der zehn
Displays ohne Scrollen unter ihren Titel (ebenso seit 3b).
Seit v1.5.2 prüft `CreditsTests`, dass oben in der README dieselben Credits stehen wie im
Screen der Credits: dieselben Abschnitte mit denselben Einträgen in derselben Reihenfolge
(Wunsch Moritz, 18.11.2026, siehe „Credits“ unter „UI“).
Seit v1.5.3 prüft `AchievementProgressTests` die Regeln der Achievements an eigenen
Achievements des Tests, so ändert eine Änderung an den echten nicht, was er prüft: was
zählt (Flüge, Flüge in gekauften Schiffen, Crashes über alle Runs, der längste Run statt
der Summe und schon, während er wächst, Münzen aus Runs ohne Belohnungen, alle Schiffe),
dass das für alle anderen im selben Aufruf nach dem letzten von ihnen freischaltet und auf
die späteren wartet, dass „später“ nie freischaltet, Freigeschaltetes freigeschaltet bleibt, eine Belohnung einmal
ausgezahlt wird und eine gesperrte gar nicht, und den Anteil im Ring. `AchievementCatalogTests`
prüft die Daten wie `ShipCatalogTests` die Schiffe: jedes `AchievementData` genau einmal im
Katalog, eindeutige IDs, Titel in Großbuchstaben, Beschreibung (seit v1.6.0 ein Schlüssel mit Text in Englisch,
und nennt sie das Ziel, hat es eins), Symbol, Belohnung, ein Ziel,
wo es zählt, und „später“ genau bei den vier der Collectibles und SPACE ACHIEVER.
`SaveDataTests` prüft dazu, dass die neuen Felder Speichern und Laden überstehen und ein
Spielstand von davor seine Münzen behält. `SceneTests` prüft, dass jedes Achievement genau
einen Eintrag hat, der in der Szene dieselben Texte, dasselbe Symbol und dieselbe Belohnung
zeigt wie seine Daten, `LayoutTests`, dass jedes Achievement auf die Karte des
Todesbildschirms passt und die Karte auf allen zehn Displays über REVIVE bleibt, und dass
jedes ins Popup im Run passt, ohne dass seine Belohnung ins Label reicht (siehe
„Achievements“ unter „UI“).
Seit v1.5.4 prüft `ColorwayCatalogTests` die Farbschemata wie `ShipCatalogTests` die Schiffe: jedes
`ColorwayData` genau einmal im Katalog, eindeutige IDs, Titel in Großbuchstaben, nur deckende
Farben, beide Leuchten, TOXIC als Schema einer Neuinstallation, eine unbekannte oder leere ID
findet es, und jeder Text erreicht in jedem Schema mindestens 4,5:1 Kontrast (WCAG AA): auf
Leuchtfarbe und Sternenlicht, beide auf dem Grund und Weiß, Beschreibungen und Labels darauf.
`ColorwayColorTests` prüft die Rollen an eigenen Schemata des Tests: Rolle und feste Farbe,
Durchsichtiges so hell wie im Browser, über einem helleren Grund mit mehr Alpha, über der Welt
unabhängig vom Grund, Ausgegrautes deckend gemischt über dem Abschnitt. `SceneTests` prüft, dass
jedes Element in einer Farbe von TOXIC eine Rolle hat (außer dem, was Skripte nach Zustand
färben, und den Karten), dass jede Rolle in der Szene TOXIC zeigt, auch die Bilder der Leuchten,
und dass es genau einen `ColorwayManager` mit dem Katalog gibt und je Schema eine Karte in seiner
Reihenfolge, die Titel und Farben ihrer Daten zeigt. `SaveDataTests` prüft die Wahl im Spielstand
(siehe „Farbschemata“ unter „UI“).
Seit v1.6.0 prüft `LanguageTextsTests` die Regeln der Sprachen an eigenen Sprachen des Tests: das
Lesen der JSON-Dateien samt Escapes, BOM und Zeichen jenseits von ASCII, dass ein Fehler in einer
Datei Zeile und Spalte nennt, dass ein fehlender Text aus der Standardsprache kommt und ein
unbekannter Schlüssel sich selbst zeigt. `LanguageCatalogTests` prüft die echten Daten: jede
`LanguageData` genau einmal im Katalog, eindeutige IDs und Systemsprachen, Englisch als Standard,
deutsche Handys starten deutsch und alle anderen englisch, die gewählte Sprache schlägt das Handy,
jede Sprache hat genau die Texte der Standardsprache, keinen leeren, mit denselben Platzhaltern,
und was dort in Großbuchstaben steht, steht in jeder Sprache so. `SaveDataTests` prüft die Wahl im
Spielstand, `SceneTests` genau einen `LanguageManager` mit dem Katalog und dass jeder `LocalizedText` einen
Schlüssel hat, den Englisch kennt, und in der Szene dessen Text zeigt, ein Text mit Zahlen ein Beispiel
davon. Jeder Text mit Buchstaben oder Ziffern hat einen Schlüssel oder bleibt mit `UntranslatedText` in jeder Sprache
gleich, nie beides. Die Settings haben je Sprache einen Button, in der Reihenfolge des Katalogs und mit ihrem
Kürzel darauf. Jedes Zeichen jedes Texts steht in jeder Sprache in seiner Schrift, ein Schlüssel, den nur
Skripte zeigen, in jeder Schrift der Texte mit Schlüssel. `NumberFormatTests` prüft die Zahlen in den Formaten:
Tausender ab 1000 mit dem Trenner der Sprache, auf Deutsch Punkt und Komma getauscht, Stellen, Nachkommastellen
und Runden, und dass ein `LocalizedText` sie so zeigt. Die Beispiele in der Szene haben die Trenner von Englisch.
Seit v1.7.0 prüft `AudioBankTests` die Sounds: Die `NewBank` hat in jedem Slot einen, für den Spurwechsel
mindestens zwei verschiedene, jeder Effekt beider Banks
ist klein importiert (Decompress on Load, höchstens 22050 Hz, Vorbis bis 0,6), die neuen laden vor dem ersten
Abspielen, und die Musik wird gestreamt (siehe „Import-Einstellungen“ unter „Audio-System“).
`SceneTests` prüft seitdem auch, dass beide Kameras den neuen Himmel zeigen und der Fog der Szene an ist (siehe „Himmel, Licht
und Dunst“). Seit v1.7.1 hat jedes Schiff genau einen Skin-Button, in der Reihenfolge des Katalogs, in der Gruppe seiner
Familie und mit seinem Bild. Ebenso seit v1.7.1 hat jede Kamera ihr Bild vom Himmel (`SkyPicture`), und es gibt genau eine
`AdaptiveResolution`. `FrameRateTests` prüft, welche Bildrate das Spiel auf welchem Display anstrebt und worum es Android
bittet. `ResolutionControlTests` lässt simulierte Handys zeichnen, `RenderPipelineTests` prüft 4x und die volle Auflösung im
URP-Asset (siehe „Die Auflösung regelt sich selbst“ unter „Render Pipeline: URP“).
Ebenso seit v1.7.0 prüft `EffectTests`, dass kein sichtbares Material des Spiels und des Classic Mode Soft
Particles nutzt, solange die Kamera keine Tiefentextur macht, und dass Feuer und Staub von 2020 leuchten (siehe
„Effekte von 2020“ unter „Render Pipeline: URP“). `ChunkTests` prüft, dass jede Münze ihren Staub hat und sich dreht,
dass sich auf der Strecke kein Collider dreht und dass die Kugeln, an denen das Schiff in einen Asteroiden crasht, alle
gleich groß sind, `ShipCatalogTests`, dass jede Antriebsflamme Feuer hat und jedes Schiff mindestens einen Schweif.
Seit v1.5.0 prüft `StaticFieldTests`, dass
sich jedes statische Feld des Spiels beim Start des Play Mode zurücksetzt (siehe
„Code-Stil“): Der Test füllt alle, Enums mit ihrem letzten Wert (seit v1.5.1), ruft die
Methoden mit `SubsystemRegistration` auf wie Unity und erwartet alle
wieder leer. Danach stellt er die alten Werte wieder her, der Editor liest sie auch.

Seit v1.4.11 gibt es außerdem einen PlayMode-Test in `Assets/Tests/PlayMode/`
(`RunTests`). Er spielt einen Run über die Buttons des Spiels: Play, geradeaus bis
zum ersten Hindernis, dann prüft er Todesbildschirm und Spielstand und seit v1.5.0,
dass der Score dort eine Sekunde lang stehen bleibt. Seit v1.5.1 prüft er dort auch
Strecke und Zeit des Runs (gegen den Weg und die Zeit, die das Schiff geflogen ist) und
„NEW HIGHSCORE“: Sein Spielstand beginnt mit Highscore 5, den der Run schlägt. Dann tippt er Revive
und prüft, dass das Schiff 25 Einheiten weiterfliegt, ohne wieder zu crashen. Mit
dem Revive-Bug aus v1.4.4 crashte es im Frame des Revive gleich wieder (siehe
„Bekannte Altlasten“). Seit v1.4.13 rückt die Welt dabei alle 20 statt alle 4800
Einheiten zurück (siehe „Floating Origin“ unter „Aufbau der Szene“), zweimal vor
dem Crash und einmal kurz nach dem Revive, während die Explosion noch brennt. In
jedem Frame prüft er, dass nichts springt: Das Schiff bleibt nahe am Ursprung,
Schiff und Kamera bewegen sich stetig, alles andere behält seinen Platz in der
Welt, die Gruppen der Szene bleiben im Ursprung, und die Abschnitte liegen
lückenlos hintereinander bis zur nächsten Spawn-Position. Ein zweiter Test
(`DeathScreenStartsANewRunOrOpensTheHangar`, seit v1.5.1) tippt nach einem Crash „Play
again“ und prüft, dass nach dem Neuladen gleich ein neuer Run läuft, ohne Münzen und seit
v1.5.2 nach den beiden Ladeframes ohne Zeit und Strecke (siehe „Play again“ unter
„Spielzustand“), dann nach dem nächsten Crash „Hangar“. Seit v1.5.3 prüfen beide nach jedem
Crash, was die Achievements im Spielstand zählen, und die Karte des Todesbildschirms: nach
dem ersten Run LIFTOFF, nach dem zweiten keine. Ein dritter
(`RewardsWaitOnTheMedalUntilTheyAreClaimed`) beginnt mit zwei Crashes im Spielstand, sein
Run schaltet also LIFTOFF und ANOTHER HAPPY LANDING frei. Er prüft die Karte mit „· +1“, tippt
MENU, prüft die 2 an der Medaille, öffnet die Achievements, findet beide oben, tippt CLAIM,
prüft Münzen und Spielstand und nach „Zurück“ die 1 an der Medaille. Ein vierter
(`AchievementsPopUpAsTheRunUnlocksThem`) beginnt eine Münze vor MONEY, MONEY, MONEY und legt eine
Münze aus der Strecke 15 Einheiten vor das Schiff, denn geradeaus bis zum ersten Hindernis liegt
keine. Er prüft das Popup mit LIFTOFF beim Start, dass der längste Run mitzählt, während der Run
wächst, dass die Münze ihr Achievement mitten im Run freischaltet und gleich speichert, dass es
nach LIFTOFF aufpoppt und die Karte danach „· +1“ zeigt. Ein fünfter
(`ColorwaysRecolorTheWholeUi`, seit v1.5.4) öffnet erst den Hangar, dann über die Settings die
Farbschemata und tippt NEBULA. Er prüft Spielstand und Haken und dass jedes Element mit Rolle auf
dem Screen sofort NEBULA zeigt, danach in Settings, Hauptmenü und Hangar samt dem Button unter
dem Schiff, und nach dem Neuladen der Szene noch immer. Seit v1.5.5 prüft ein sechster
(`ScreensSlideFadeAndChangeBehindTheCurtain`) die Übergänge: Die Szene beginnt hinter der Blende,
die Settings blenden über dem Hauptmenü ein und wieder aus und bleiben dabei an ihrem Platz, die
Achievements fahren von links herein, während das Hauptmenü noch an ist und keine Tipps mehr
annimmt, stehen danach in Ruhe, und mit „Zurück“ fahren sie nach links hinaus. Der Hangar
öffnet erst hinter der geschlossenen Blende, die bis dahin die Tipps abfängt. Ein siebter
(`ThePauseRisesFromBelowLikeATablet`) tippt im Run auf Pause: Das Sheet der Pause kommt von unten,
ihre Abdunklung blendet ein, und der Run nimmt keine Tipps mehr an. Nach Continue sinkt es wieder
hinab, am Ende stehen Sheet und Abdunklung wieder in Ruhe. Ein achter
(`ThePauseCanBeSwipedAway`) wischt die Pause mit einem Finger: Das Sheet folgt ihm, aber nicht über
seinen Platz, und die Abdunklung blendet mit. Ein kurzer Wisch, nach dem der Finger ruht, federt
zurück und lässt die Pause stehen, ein langer setzt den Run fort, und das Sheet fährt von dort
hinab, wo der Finger es losließ. Ein Finger erreicht die Pause auch dort, wo das Sheet nur seinen
Grund zeigt. Ein neunter (`TheHangarSlidesToTheNextFamily`) tippt den Pfeil im Hangar: Die Plattform
fährt auf dem Boden zum unteren Bildrand, die Familie wechselt erst, wenn Plattform und Schiff außer
Sicht sind (kein Renderer im Sichtfeld der Hangar-Kamera), die nächste kommt von dort zurück, ein
zweiter Tipp während der Fahrt ändert nichts, und am Ende stehen Plattform und Ständer wieder an
ihrem Platz. Ein zehnter (`SwitchesSlideTheirKnob`) tippt den Schalter der Vibration (bis v1.7.1 „Classic Mode“) und prüft,
dass sein Knopf gleitet, und der Test des Popups im Run, dass es von oben hereinfällt und dabei
sichtbar wird und nach seiner Zeit wieder hinaufsteigt und ausblendet, bevor das nächste kommt. Der
erste Test prüft seit v1.5.5 auch, dass „NEW HIGHSCORE“ und die Karte der Achievements auf dem
Todesbildschirm erst nach ihm hereinfallen (siehe „Bewegungen“ unter „UI“). Seit v1.6.0 tippt ein elfter
(`TheLanguageButtonsSwitchTheLanguage`) in den Settings DE und prüft Sprache, Spielstand, die Farben der
Buttons und die Texte des Screens, nach dem Neuladen der Szene noch einmal, dann wieder EN. Das Hauptmenü zeigt
dabei 1234 Münzen auf Englisch als „1,234“, nach dem Neuladen auf Deutsch als „1.234“. Seit v1.7.0 prüft der
erste Test auch, dass die Spielanzeige nach dem Crash noch 0,6 s stehen bleibt, ohne Tipps anzunehmen, bevor der
Todesbildschirm kommt (siehe „Übergänge“ unter „UI“). Ein zwölfter (`AReviveBeforeTheDeathScreenCallsItOff`)
belebt das Schiff in dieser Zeit wieder: Der Todesbildschirm bleibt dann weg, und die Anzeige nimmt wieder Tipps
an. Ein dreizehnter (`TheSwipeHintLeavesWithTheCrash`) stellt den ersten Run nach dem Start der App nach und
prüft, dass der Wisch-Hinweis mit dem Crash verschwindet. Ein vierzehnter (`TheWreckIsTheOneOfTheFlownShip`)
fliegt VAGOR Skin 2 in ein Hindernis 15 Einheiten vor dem Start und prüft Lack und Flügel des Wracks.
Vier weitere hören seit v1.7.0 mit, welcher Sound wann spielt (`AudioSystem.EffectPlayed`, verglichen mit den Slots
der `NewBank`). `TheLaunchFadesIntoTheEngine` prüft den Startsound beim Start des Runs, dass der Motor darunter erst
nach und nach kommt und seine Flamme aus der Düse wächst, dass er in der Pause ausblendet und mit Continue
zurückkommt, ohne neuen Startsound.
`LaneChangesTakeTurnsWithTheirSounds` wechselt die Spuren und verlangt jedes Mal eine andere Variante als davor und
keinen Sound, wenn es am Rand nicht weitergeht, außer das Schiff rollt dort. `TooFewCoinsDenyThePurchase` tippt im Hangar ohne Münzen auf den
Preis. `TheSfxSliderSoundsWhenLetGo` verschiebt den Regler der Effekte, die Münze klingt erst beim Loslassen. Der Test
des Popups im Run prüft dazu den Sound jedes Achievements und den des Highscores, der des Hangars einen pro Fahrt der
Plattform. Ein neunzehnter (`EveryCoinThrowsItsDustFromOneEffect`) legt zwei Münzen nacheinander vor das Schiff: Beide
werfen ihren Staub aus demselben Effekt und dort, wo das Schiff sie einsammelt, auch wenn der Staub der ersten längst
weg ist, und er rückt mit der Welt zurück. Der erste Test prüft seitdem auch, dass der Schweif der Flamme dabei hinter
dem Schiff bleibt. Ein zwanzigster (`TheShipLeansIntoALaneChange`) wechselt die Spur nach rechts und nach links und prüft
Richtung und Winkel der Neigung und wie weit sich die Nase mitdreht, dass Modell und Flamme beides zusammen machen, das
Schiff mit seinem Collider aber nicht, und dass es nach einer Sekunde wieder gerade fliegt. Ein einundzwanzigster
(`CrashesAndCoinsVibrateUnlessSwitchedOff`) hört auf
`Vibration.Vibrated`: Münze und Crash vibrieren, jedes auf seine Art, ausgeschaltet nichts, und beide Male steht der Schalter
gleich im Spielstand. Der erste Test prüft beim Crash auch, dass die Kamera ein wenig wackelt und beim Todesbildschirm
wieder ruhig ist. `SaveDataTests` prüft, dass die Vibration an ist, bis man sie ausschaltet, und seit v1.7.2, dass der
Classic Mode aus ist, bis man ihn einschaltet. Ebenso seit v1.7.2 prüft `ClassicModeTests`, dass alles auf der Strecke sein
Modell von 2020 hat, das Leuchten der Münzen im Modus ausgeht, das Startschiff eines von damals ist und kein Bild der alten
Screens verzerrt ist, dass die Modelle für die Ferne leicht und genauso groß sind und dass jedes sagt, welche Flächen flach sind.
`LayoutTests` und `SpriteAtlasTests` nehmen diese Screens mit auf. Ein zweiundzwanzigster
(`TwoQuickSwipesRollTheShip`) wischt zweimal schnell zur selben Seite, von der Mitte zum Rand, über zwei Spuren und am
Rand auf der Stelle. Das Schiff rollt jedes Mal genau einmal ganz herum, zur richtigen Seite und ohne seinen Collider,
auch bei einem dritten Wischer. Zwei langsame und zwei zu verschiedenen Seiten rollen es nicht. Der Test läuft mit fester
Bildrate, denn in einem langen Frame käme das Schiff mehr als halb herum. Ein dreiundzwanzigster
(`TheShipFoldsItsLegsAsItTakesOff`) prüft die Beine: Im Hangar und auf dem Landeplatz sind sie draußen, beim Start
fahren sie nach und nach ein, der Schatten der Füße ist sofort weg. Ein vierundzwanzigster
(`TheSkyIsPaintedOnceAndLooksTheSame`, seit v1.7.1) vergleicht das Bild vom Himmel in Menü und Hangar Pixel für Pixel mit dem
gerechneten und prüft, dass es beim Schwenk am Start fehlt, danach kommt und im Crash bleibt. Ein fünfundzwanzigster
(`SlowPhonesDrawFewerPixelsIfThatHelps`) bremst die Frames: Die Auflösung sinkt, und hilft das nicht, kommt sie zurück.
Ein sechsundzwanzigster (`TheShipStaysInViewAcrossTwoLanes`) wechselt auf 9:20 über zwei Spuren und prüft, dass die Flügel im
Bild bleiben, ein siebenundzwanzigster (`TheCreditsKeepTheScreenOn`), dass das Display nur in den Credits wach bleibt. Ein
achtundzwanzigster (`TheClassicModeShowsTheGameOf2020`, seit v1.7.2) schaltet den Classic Mode ein, geht über die alten Buttons
durch Hangar, Run, Pause, Crash und Revive und schaltet ihn wieder aus. Das Schiff fliegt dabei gerade, auch nach zwei schnellen
Wischern, beim Crash wackelt nichts, und nichts vibriert. Nur weit entfernte Abschnitte zeigen die leichten Modelle, auch nach dem
Revive.
Ebenfalls seit v1.5.5 prüft `EasingTests` die Kurven der Bewegungen gegen Werte, die ein
Browser für dieselben Kurven zeigt (unabhängig in Python mit exakten Brüchen gerechnet),
`SwayEffectTests` das Pendeln des Wisch-Hinweises gegen die Keyframes des Mockups,
`ScreenFadeTests` die Rechnung beim Überblenden (der untere Screen zeigt durch den Grund des oberen
genau, was der obere nicht zeigt, und hinter zwei fast deckenden Gründen scheint nichts durch) und
`DragThresholdTests` die Tippschwelle (siehe „Tippen und Ziehen“ unter „Eingabe“).

- **Welche:** Beim Arbeiten und vor einem Commit nur die Tests, die zur Änderung gehören,
  alle zusammen vor dem Release einer Version und wenn eine Änderung überall wirkt, etwa ein
  Unity-Update (Moritz, 25.12.2026: „Meistens reichen nur die jweils nötigen für das
  feature“). `--filter <Teil des Namens>` wählt sie aus, einer pro Lauf, `|` geht nicht.
- **Ausführen:** im Editor unter Window > General > Test Runner, Reiter EditMode
  oder PlayMode. Per CLI die EditMode-Tests mit `unity command test run`, alle zusammen
  dauern wenige Sekunden. Grün ist
  ein Lauf bei Exit-Code 0, bei 6 ist ein Test rot (gesehen in v1.5.2 mit dem
  Pipeline-Paket 1.0.0, davor 8), `--format json` gibt eine Zeile pro Test aus. Den
  PlayMode-Test nur asynchron:
  `unity command test run --mode playmode --async-tests true`, dann
  `unity command test status --detail summary` abfragen, bis es nach `running`
  `completed` meldet. Bis der neue Lauf läuft, zeigt es noch das Ergebnis des letzten.
  Synchron lehnt die CLI PlayMode-Tests ab, ein Domain Reload beim Start des Play Mode
  verlöre die Anfrage. `--mode all --async-tests true` führt beide Modi in einem Lauf
  aus (in v1.6.0 283 Tests in rund 50 s, in v1.7.0 316 in rund 90 s, in v1.7.2 374 in rund 130 s). Davon
  dauern die achtundzwanzig PlayMode-Tests rund 120 s. Einer oder mehrere davon gehören zu Run, Tod, Revive,
  Spawnen, Floating Origin, Achievements, Farbschemata, Sprachen, Übergängen, Hangar, Sounds,
  Flamme, Beinen, Münzstaub, Neigung, Rolle, Kamera-Shake, Vibration, Himmel, Auflösung und Classic Mode. Meldet ein asynchroner
  PlayMode-Lauf 0/0, ist der alte Fehler des Test Frameworks zurück (siehe „Play Mode
  ohne Domain Reload“ unter „Unity-Besonderheiten“). Die CLI legt eine
  `TestResults.xml` neben den Spielstand, die darf weg. Ist die offene Szene
  ungespeichert, fragt der Test Runner vorher per Dialog, ob er sie speichern soll.
  Bis jemand klickt, steht Unity, und die CLI bricht nach ihrer Zeitgrenze ab.
- **Szenen im Test:** Während des Laufs tauscht der Test Runner die offenen Szenen
  gegen eine leere und stellt sie danach wieder her. `SceneTests` öffnet
  `Game.unity` deshalb selbst daneben und schließt sie am Ende wieder. Ist sie schon
  geladen, prüft der Test sie, wie sie ist, und lässt sie offen. Ungespeicherte Änderungen
  sieht er trotzdem nicht: Der Test Runner lädt die Szene beim Wiederherstellen von der
  Platte (gesehen in v1.5.1). Wer einen Test mit einer geänderten Szene rot sehen will,
  speichert sie und legt danach den alten Stand zurück.
- **Layout im Test:** `LayoutTests` legt eine Kopie der UI in eine Vorschau-Szene
  (`EditorSceneManager.NewPreviewScene`), so bleibt `Game.unity` unberührt, auch wenn
  sie offen ist. Seit v1.6.0 läuft er einmal pro Sprache des Katalogs (`TestFixtureSource`, Namen wie
  `LayoutTests("de")`) und liest ihre Texte frisch (`LanguageManager.Reload`): Ohne Kompilieren behält der Editor
  die Texte einer gezeigten Sprache, auch nach einer Änderung an ihrer Datei. Im Edit Mode ruft Unity `OnEnable`
  nicht auf, die Kopie zeigte also in jeder Sprache die Szene, Englisch. Jedes `LocalizedText` zeigt deshalb seinen
  Schlüssel in der Sprache des Tests, mit den Zahlen seines Beispiels, die `TextWithNumbers` mit den Trennern von
  Englisch liest. Das prüft `EveryTextShowsTheLanguage`. `EveryNumberFitsAtItsLongest` setzt die längsten Zahlen
  ein, nach Moritz (27.11.2026) Score, Highscore und Münzen mit sechs Stellen, die Strecke mit fünf, „×99.9“,
  „59:59“ und 100 %, dazu einen Fortschritt eins unter seinem Ziel und an der Medaille alle Achievements.
  Der Root-Canvas der Kopie steht auf World Space, mit der Größe, die der
  `CanvasScaler` auf dem Display ergäbe, und `SafeArea.Fit` bekommt dessen Safe Area. In
  der Kopie ist jeder Screen an, denn TextMesh Pro rechnet einen Text erst, wenn er
  einmal an war. Die Displays stehen oben im Test, die Safe Areas mit Kameraloch stammen
  aus dem Device Simulator. Layout-Gruppen legt der Test vor dem Prüfen aus wie das Spiel
  vor dem Zeichnen (`LayoutRebuilder.ForceRebuildLayoutImmediate`, seit v1.5.1), sonst
  stünden ihre Texte noch in den Rechtecken der Vorlage. Eine `RectMask2D` zeichnet ihre
  Kinder nur in ihrem Rechteck und nimmt Tipps auf sie nur dort an, der Test schneidet
  sichtbare Rechtecke und Tippflächen deshalb an jeder Maske darüber ab.
- **Der PlayMode-Test spielt echt, aber stumm und ohne den echten Spielstand.** Ein
  Tod schreibt Münzen und Highscore, deshalb lenkt `SetUp` den Spielstand mit
  `SaveSystem.LoadFrom` in einen eigenen Ordner um, im Editor
  `%LOCALAPPDATA%\Temp\ANIMO Games\Space Escaper\PlayModeTests\`. Der beginnt leer
  wie eine Neuinstallation, nur mit Highscore 5 und seit v1.6.0 mit Englisch als gewählter Sprache,
  denn der Editor meldet die Sprache von Windows. Stumm ist der Test über
  `AudioListener.volume` 0 (seit v1.5.1, bis dahin über den Lautstärkeregler): Musik und
  Sounds laufen durch denselben Code wie im Spiel, man hört sie nur nicht. Ein Regler auf
  0 hielte die Musik an und spielte keine Sounds, das prüfte weniger. Den echten
  Spielstand fasst der Test nicht an (Hash vor und nach jedem Lauf gleich).
  Sichern und zurücklegen ginge nicht sauber: Beim Verlassen des Play Mode speichert
  `AudioSystem.OnApplicationQuit` noch einmal und überschriebe den zurückgelegten
  Stand. Die Umleitung gilt deshalb bis zum Ende des Play Mode, der nächste Start
  lädt wieder den echten Spielstand, auch ohne Domain Reload: `SaveSystem` lädt bei
  jedem Start des Play Mode neu.
- **Tippen wie ein Finger:** Der Test tippt jeden Button an seiner Mitte. Die Buttons
  reichen ihm die Screens (`MainMenuScreen.StartButton` usw., nur für Tests sichtbar).
  Seit v1.5.5 wartet er davor, bis kein Übergang und keine Blende mehr läuft
  (`ScreenManager.IsChanging`), wie ein Spieler, der wartet, bis der Screen steht: Ein Screen,
  der hereinfährt, steht noch nicht an seinem Platz. Auf das Neuladen wartet er in echten
  Sekunden statt in Frames, denn ein Neuladen über einen Button wartet erst, bis die Blende zu ist.
  Vorher prüft ein Raycast, dass der Tipp dort bei ihm ankommt und nichts darüber liegt.
  Der Tipp selbst kommt in `PreUpdate`, vor allen `Update()`, wie ein echter (siehe
  „Eingabe“). `Random.InitState` wählt immer dieselben Abschnitte, das Schiff
  crasht also immer an derselben Stelle (derzeit bei z = 56,8 nach rund 4,4 s, gezählt,
  als wäre die Welt nie zurückgerückt). Pausiert
  ein Fokuswechsel im Editor den Run, tippt der Test Continue und vermerkt das in
  seiner Ausgabe, seit v1.5.3 einen Frame später, wenn die Pause gezeichnet ist. Bis dahin
  tippte er im selben Frame und traf nichts, gesehen beim Lauf aller Tests, als ein
  Fokuswechsel den ersten PlayMode-Test gleich nach dem Start pausierte.
- **Am schnellsten testbar ist, was ohne laufende Szene geht.** Regeln gehören
  deshalb in einfache Klassen wie `SaveData` und `RunCoins`, nicht in MonoBehaviours.
  `SceneTests` sieht nur, wie die Szene verdrahtet ist, nicht, was sie im Spiel tut.
  Run, Tod und Revive spielt `RunTests` durch. Was sonst nur im Spiel geht (dass der
  `ShopScreen` nach einem Kauf sofort speichert, Wischer, Auto-Pause), bleibt beim
  Ausprobieren im Play Mode, siehe „Bewegung testen“ und „Eingabe“.
- **Test-Menü** (seit v1.4.11): in der Menüleiste unter „Space Escaper“, der Code
  in `Editor/TestMenu.cs`.
  - **Reset Save (New Install)** löscht nach einer Rückfrage den Spielstand, der
    nächste Start ist eine Neuinstallation. Im Play Mode beendet es zuerst den Play
    Mode und löscht danach, weil dessen Ende noch einmal speichert.
  - **Add 1000 Coins** und **Unlock All Ships** ändern außerhalb des Play Mode den
    Spielstand auf der Platte, im Play Mode den laufenden. Dort lädt die Szene
    danach neu wie nach „Exit“, damit Hauptmenü und Hangar die Änderung zeigen.
    Ein Run endet dabei.
  - **Invincible** lässt das Schiff durch Hindernisse fliegen: `PlayerMotor`
    ignoriert ein getroffenes Hindernis per `Physics.IgnoreCollision`, statt zu
    crashen, und sammelt weiter Münzen. Am Hindernis hängt es dabei einen Frame
    (gemessen: 3 Frames in 25 s Flug). Der Haken gilt für jeden Play Mode der
    Editor-Sitzung (`SessionState`): `PlayerMotor` schaltet die Unverwundbarkeit beim
    Start des Play Mode aus, das Test-Menü bei `EnteredPlayMode` wieder ein, und eine
    Zeile in der Konsole erinnert daran. Der PlayMode-Test schaltet sie für seinen Lauf
    aus, auch bei gesetztem Haken (geprüft in v1.5.0).
  - **Im Build** schaltet die Unverwundbarkeit ein Panel „Space Escaper“ im
    Rendering Debugger (`Scripts/Game/TestPanel.cs`), auf dem Handy per
    Dreifinger-Doppeltipp. Im Editor steht es im Play Mode unter Window > Analysis
    > Rendering Debugger und gilt nur für den laufenden Play Mode.
  - **In den Settings** steht seit v1.5.0 dafür auch ein Schalter „Invincible“. Der
    `SettingsScreen` legt ihn in `Awake` als Kopie der Zeile „Classic Mode“ an, mit eigenen
    Schlüsseln für seine Texte (seit v1.6.0, die Kopie hätte sonst die der Vorlage), die
    Layout-Gruppe ihres Abschnitts setzt ihn als letzte Zeile unter GAME (seit v1.5.1), in
    der Szene steht er nicht. Auf dem Handy ist er leichter zu treffen
    als der Dreifinger-Doppeltipp, der auf dem Pixel 9 Pro nicht immer klappte, und er
    braucht den Rendering Debugger nicht. Der ist in URP 17.6 mit UI Toolkit gebaut:
    Sein erstes Öffnen kostete dort einen Frame von 561 ms und 10 MB, danach legt er
    in jedem Frame weiter Speicher an, auch geschlossen.
  - **Nie im Release:** Schalter, Panel und Haken stehen unter
    `#if UNITY_EDITOR || UNITY_ENABLE_CHECKS`. `UNITY_ENABLE_CHECKS` setzen die
    Managed Code Variants „Checked“ und „Debug“, also genau die Builds, in denen
    es auch den Rendering Debugger gibt. `DEVELOPMENT_BUILD` meldet der
    Unity-Analyzer in Unity 6.6 als veraltet (UAC0009). Der Haken „Development
    Build“ allein setzt keine Variante, für Android steht sie in den Player
    Settings auf Release: Ein solcher Build hat weder Panel noch Rendering Debugger
    (geprüft in v1.4.12).
- **Ein neuer Test sollte einmal rot gewesen sein.** Den Bug dafür kurz wieder
  einbauen und prüfen, dass der Test ihn findet. So in v1.4.7: Mit dem alten
  Revive-Bug zeigte der Test 13 statt 8 Münzen, ohne den Rückfall aufs Startschiff
  scheiterten alle vier ungültigen Schiffe. In v1.4.9 schlug der Chunk-Test vor der
  Reparatur genau an den drei `Asteroid017` an. In v1.4.11 fand der Szenen-Test
  alle Fehler, die eine kaputt gespeicherte Kopie der Szene enthielt: eine
  umbenannte Methode, einen Skin-Button ohne `ShipData`, eine leere Referenz, eine
  Lücke in der Prefab-Liste des `TileManager`, einen Screen ohne Raycaster, einen
  mit Animator, das Hauptmenü doppelt im `ScreenManager` und ein fehlendes Skript.
  Der PlayMode-Test scheiterte mit `RespawnTiles` ohne das Ausschalten der alten
  Abschnitte im Frame des Revive. Tippte er dabei aus dem Test selbst, also nach
  `Update()`, blieb er grün: So wäre der Bug durchgerutscht. In v1.4.13 fand er vier
  eingebaute Fehler im Floating Origin: eine Spawn-Position, die nicht mitrückt,
  Gruppen, die als Ganzes rücken, eine Welt, die nie zurückrückt, und Abschnitte
  und Effekte, die stehen bleiben. Die Spawn-Position fiel erst mit dem Vergleich
  zum letzten Abschnitt auf: Das Schiff kommt lokal nie weit genug, um einen
  Abschnitt zu recyceln, eine Lücke entstand also nie. In v1.5.0 scheiterte die
  Prüfung des Scores mit dem alten Code: nach einer Sekunde Todesbildschirm 16,13 statt
  13,13, nach dem Aufteilen in ganzen Punkten des `RunScore` 16 statt 13. Seit v1.5.0
  fand der Szenen-Test in der Szene des Commits davor alle 23 Button-Aufrufe, und
  „nur das Hauptmenü ist an“ schlug an, sobald in einer Kopie der Szene der Shop an
  oder das Hauptmenü aus war. `StaticFieldTests` fand im Code davor alle 16 statischen
  Felder und ohne die Zeilen für `Coin.Collected` und die Liste des `SpinManager` genau
  diese beiden. In v1.5.1 fand `NoLegacyTextIsInTheScene` vor dem Umbau alle 9
  Legacy-Texte. `SpriteAtlasTests` fand vor dem Atlas den alten Packer-Modus und danach
  alle 36 UI-Bilder, mit eingebauten Fehlern ein ungenutztes Bild im Atlas, einen Atlas
  außerhalb des Builds, Drehen und enges Packen. `LayoutTests` fand vor dem Umbau auf
  20:9 die Titel „PAUSED“ und „SETTINGS“ (je 3 Einheiten links draußen), auf schmaleren
  Displays und unter Kameralöchern mehr, dazu sechs zu kleine Tippflächen. Mit
  eingebauten Fehlern fand er einen Text, der umbricht, einen ohne Umbruch, der zu breit
  ist, „EXIT“ im Hangar außerhalb der `SafeArea` (auf allen vier Displays mit Kameraloch)
  und einen Pokal mit 50 statt 60. Die Texte fand er erst, seit die Kopie alle Screens
  einschaltet, vorher prüfte er nur die des Hauptmenüs. In Schritt 3b von v1.5.1 konnte
  `StaticFieldTests` den neuen statischen Enum im `GameManager` erst nicht füllen und fand
  ohne die beiden neuen Zeilen in `ResetStaticState` genau `GameManager.s_reloadTarget` und
  `GameMenuScreen.s_hasShownSwipeHint`. `LayoutTests` meldete vor dem Abschneiden an Masken
  das Ende der Settings-Liste unter der Safe Area, danach mit einer Liste, die selbst unter
  die Safe Area reicht, den INFO-Abschnitt auf vier Displays. `TheSettingsFitWithoutScrolling`
  war mit den Abständen aus Version 6 auf 16:9, dem offenen Klapphandy und beiden Tablets
  rot (748,8 Einheiten hoch bei 676 bis 688 Platz). Der Test für „Play again“
  scheiterte, solange der `GameManager` nach dem Neuladen nichts tat. In v1.5.2 war
  `CreditsTests` gegen die alte README rot (0 statt 18 Zeilen) und mit einer README, in der
  bei Moritz „Composer“ fehlte (die Zeile an Index 1). Der Test für „Play again“ war in
  v1.5.2 erst nur in einem von zwei Läufen rot (Strecke 1 statt unter 1). Seit er Zeit und
  Strecke 0 nach den beiden Ladeframes verlangt, war er gegen den alten Code in jedem Lauf
  rot (0,081 s), mit `IsShipFlying` in drei Läufen hintereinander grün. In v1.5.3 war jeder
  neue Test der Achievements rot, mit eingebauten Fehlern in mehreren Runden. Im Spielstand:
  ein Flug, der immer als gekauftes Schiff zählt, Crashes, die nicht zählen, die Strecke als
  Summe (2400 statt 1000), eine Belohnung, die mehrfach, gesperrt und als gesammelte Münzen
  zählt, und eine neue Version, die alte Spielstände verwirft (0 statt 264 Münzen). In den
  Regeln: das für alle anderen im selben Durchgang wie sie, sein Ziel ohne die späteren,
  „später“ und „bleibt freigeschaltet“ im Zustand vergessen, der Anteil ohne Abgeholtes und
  das Ziel für alle Schiffe aus dem Asset. Zwei davon hoben sich zuerst auf, der Anteil
  stimmte zufällig, einzeln waren beide rot. In den Daten: ein doppelter Eintrag, eine
  doppelte ID, ein Titel in Kleinbuchstaben, ein Ziel bei HOARDER, SPACE ACHIEVER ohne „später“
  und ein Titel, der nicht auf die Karte passt (369 bei 261 Platz), in der Szene die Karte 40
  Einheiten tiefer (rot auf den vier kurzen Displays). Im PlayMode-Test: ein Crash, der nicht
  zählt, eine Karte, die nie oder mit dem Freigeschalteten des Spielstands statt des Runs
  erscheint, eine Liste ohne Sortierung, eine Medaille, die Abgeholtes mitzählt, und ein
  Abholen, das nicht speichert. Für das Popup im Run: der längste Run nur beim Crash und eine
  Münze, die nichts freischaltet, beides wie vorher, eine, die freischaltet, ohne zu speichern,
  eine Spielanzeige ohne Popup, eine, die verliert, was freischaltet, während eins zu sehen ist,
  und ein Popup von 300 statt 330 Breite (die Belohnung ab „+200“ rund 10 Einheiten im Label).
  In v1.5.4 war jeder neue Test der Farbschemata rot, mit eingebauten Fehlern in mehreren Runden.
  In den Daten: ein Schema, das im Katalog fehlt, eine doppelte ID, ein Titel in
  Kleinbuchstaben, CLASSIC als erstes Schema und Text auf dem Orange mit 2,18:1. Im Code: Sternenlicht
  als Leuchtfarbe, eine feste Farbe, die sich ändert, Durchsichtiges ohne Umrechnung (zu hell und
  über jedem Grund gleich), Ausgegrautes über dem Grund statt dem Abschnitt, „über der Welt“ über
  dem Grund des Schemas, eine unbekannte ID ohne Schema und eine Wahl, die der Spielstand nicht
  schreibt. In der Szene: LAUNCH ohne Rolle, GAME mit der Rolle Sternenlicht, zwei vertauschte
  Karten und drei Karten mit je einer falschen Farbe, am Punkt der Leuchtfarbe, am Punkt des
  Sternenlichts und am Haken. Im PlayMode-Test: Elemente, die nicht auf den Wechsel hören (der Screen der Farbschemata
  blieb TOXIC), der Button unter dem Schiff, der nur beim ersten Öffnen des Hangars färbt (so war es
  beim Bauen wirklich, gefunden an Bildern der Screens), und eine Wahl ohne Speichern.
  In v1.5.5 war `EasingTests` gegen ein `Easing`, das nur durchreicht, rot (bei 0,1 der Zeit 0,1
  statt 0,017), `SwayEffectTests` mit ease-in statt ease-in-out, ohne Kurve und mit vertauschten
  Seiten. `SceneTests` fand vor dem Umbau alle zehn Screens ohne Canvas Group, die Blende ohne
  Sortierung und die fehlenden Verweise. Der Test der Übergänge fand einen echten Fehler: Die Blende
  ließ Tipps auf das Hauptmenü durch, auch nachdem sie gezeichnet war. Treffer verschiedener
  Raycaster sortiert Unity nach der Sortierung ihres Canvas und dann danach, wann der Raycaster
  angemeldet wurde, und die Blende geht nach dem Screen an, den sie verdeckt. Seitdem sortiert sie
  vor den Screens (siehe „Übergänge“ unter „UI“). Mit eingebauten Fehlern fand er Screens ohne
  Bewegung, einen Screen, der beim Gehen weiter Tipps annimmt, den Hangar ohne Blende, eine Szene,
  die ohne Blende beginnt, und einen Wechsel bei halb geschlossener Blende. Den fand er erst, seit
  er die Blende im Frame vor dem Wechsel prüft, denn beim Wechsel steht sie immer auf voll. Der
  erste Test des Hangars, als die Plattform noch zur Seite fuhr, fand eine Familie, die ohne Fahrt
  wechselt, eine, die beim Losfahren wechselt, eine Fahrt nur halb hinaus (der Wechsel in Sicht),
  eine zweite Fahrt bei einem Tipp währenddessen und die falsche Richtung. Der Test der Schalter fand
  einen Knopf, der springt, und einen, der stehen bleibt, der des Popups eines, das gleich steht, und
  eines, das von unten kommt. Nach dem Durchsehen von Moritz fand der Test der Übergänge Settings,
  die noch hereinfahren, und Achievements von rechts, der Test der Pause eine Pause, die nur
  überblendet, eine, die samt Abdunklung fährt, eine Abdunklung, die nicht einblendet oder danach
  ausgeblendet bleibt, und ein Sheet, das unten liegen bleibt. Der Test der Plattform fand eine, die
  zur Seite fährt, eine Familie, die beim Losfahren wechselt, eine Fahrt nur halb hinunter (der
  Wechsel in Sicht), eine zweite Fahrt bei einem Tipp währenddessen (die Plattform kam nicht mehr an
  ihren Platz) und eine Familie, die von oben kommt. Der Test des Popups fand eines, das
  verschwindet, ohne hinaufzusteigen, `ScreenFadeTests` einfaches Überblenden und `SceneTests` ein
  Sheet außerhalb der Pause. Nach dem zweiten Durchsehen fand der Test des Hangars, seit die
  Plattform auf dem Boden zum unteren Bildrand fährt, eine, die zur Seite fährt, eine, die in den
  Boden sinkt, eine Familie, die beim Losfahren wechselt, eine Fahrt nur halb hinaus, eine zweite
  Fahrt bei einem Tipp währenddessen und eine Familie, die von hinten kommt. Der Test des
  Wegwischens fand ein Sheet, das dem Finger nicht folgt, über seinen Platz geht, nicht zurückfedert
  oder vor dem Hinausfahren an seinen Platz springt, eine Abdunklung, die nicht mitblendet, einen
  kurzen Wisch, der die Pause schließt, einen langen, der sie stehen lässt, und eine Abdunklung, die
  keine Berührungen annimmt. Der erste Test fand ein Badge, das mit dem Todesbildschirm kommt,
  Badge und Karte ohne Wartezeit und eine Karte, die gar nicht kommt, `DragThresholdTests` eine
  Schwelle von 10 Pixeln überall und einen Bildschirm ohne dpi, der als keiner zählt, und
  `SceneTests` ein EventSystem ohne `DragThreshold`. Mit seiner Toleranz für Plätze fand der erste
  Test noch eine Badge, die 0,1 Einheiten über ihrem Platz stehen bleibt. In v1.6.0 war jeder neue Test der
  Sprachen rot, mit 34 eingebauten Fehlern: im Parser vertauschte Schlüssel und Texte, ein BOM,
  nur Leerzeichen als Leerraum, ein leeres Objekt, falsch gelesene Escapes, nur ASCII, Zeilen und
  Spalten ab 0, ein Komma am Ende, ein doppelter Schlüssel, Text nach dem Objekt, ein Zeilenumbruch
  im Text und ein unbekanntes Escape, in den Texten kein Rückfall auf Englisch, nichts statt des
  Schlüssels und ein Schlüssel null, im Katalog ein Handy, das nicht zählt oder die Wahl schlägt,
  in den Daten ein fehlender, ein überzähliger und ein leerer Text, verlorene und geänderte
  Platzhalter, Kleinbuchstaben und ein ß in einem Titel, eine Sprache doppelt, Deutsch als
  Standard, Deutsch mit der ID und der Systemsprache von Englisch, eine Sprache, die der Spielstand
  nicht speichert oder schon gewählt hat, in `StaticFieldTests` die Texte aus dem letzten Play Mode
  und in `SceneTests` eine Szene ohne `LanguageManager`. Der Test der Schlüssel in `SceneTests` fand einen
  Schlüssel, den Englisch nicht hat, den Schlüssel eines anderen Texts, einen leeren Schlüssel, einen anderen
  Text in der Szene und einen Text, der in `en.json` fehlt. Für die Texte, die Skripte setzen, fanden die Tests
  einen Text ohne Schlüssel, einen mit Schlüssel und `UntranslatedText`, ein falsches Beispiel in der Szene,
  ein Format, zu dem das Beispiel nicht passt, einen Eintrag mit der Beschreibung eines anderen Achievements,
  ein anderes Ziel als in der Beschreibung, einen Eintrag mit dem falschen Fortschritt, eine Beschreibung und
  einen Fortschritt, die in `en.json` fehlen, eine Beschreibung mit `{0}` ohne Ziel und die Rollen ohne die
  Texte, die Skripte färben. Im Play Mode fand `RunTests` ein `LocalizedText`, das seine Zahlen verliert, und
  eins, das einen neuen Schlüssel nicht nimmt. Für die Wahl der Sprache fand `SceneTests` einen Button, den
  die Settings nicht kennen, vertauschte Buttons, ein falsches Kürzel und die Rollen ohne die Buttons der
  Sprachen, `RunTests` einen Tipp, der nichts wählt, eine Wahl ohne Speichern, Buttons, die beim Wechsel ihre
  Farben behalten oder sie vertauschen, und einen Test ohne eigene Sprache. Der Test der Zeichen fand ein ẞ in
  einem Titel in Audiowide und in einem Schlüssel, den nur Skripte zeigen. `NumberFormatTests` fand Zahlen ohne
  Gruppen, den Punkt von TextMesh Pro auf Deutsch, Zahlen ohne ihre Stellen, Runden zur geraden Zahl und ein
  `LocalizedText`, das noch `SetText` nimmt, `SceneTests` sechs Beispiele in der Szene ohne Trenner. Für die reinen
  Zahlen der Screens fand `SceneTests` vorher jeden Text mit Ziffern ohne Schlüssel, danach zehn Beispiele ohne
  Trenner, darunter die Belohnungen von COLLECTOR und SPACE ACHIEVER, `RunTests` ein Hauptmenü, das seine Münzen
  selbst mit `SetText` schreibt, und ein `LocalizedText` mit den Trennern von Englisch. In Schritt 6 fand `LayoutTests`
  eine Kopie, die in jeder Sprache die Szene zeigt, einen deutschen Titel, der nicht passt, und eine Strecke mit sechs
  Stellen auf dem Todesbildschirm. Ohne frisches Lesen blieb er nach einer Änderung an `de.json` grün, mit `Reload`
  war er rot. `EveryTextShowsTheLanguage` fand gleich zu Beginn einen Test, der das Label der Karte mit dem Schlüssel
  für mehrere Achievements zurückließ. In v1.7.0 fanden die Tests des Wracks einen Crash ohne `ShowShip`, Flügel, die
  niemand tauscht, Streifen in der Farbe des Rumpfs, Splitter ohne Lack, zwei Skins mit demselben Lack, einen Flügel
  der falschen Familie und einen, der fehlt, `RunTests` dazu einen Todesbildschirm, den ein Revive nicht absagt, und
  einen Wisch-Hinweis, der über der Explosion stehen bleibt. `AudioBankTests` fand die beiden leeren Slots der
  `NewBank` und die fünf Sounds von Moritz mit Unitys Standard-Import, mit verstellten Importen einen alten Effekt,
  der komprimiert im Speicher bleibt, und Musik, die nicht gestreamt oder nicht im Hintergrund geladen wird. Für die
  Sounds danach fand er einen leeren Slot, eine fehlende, eine einzige und eine doppelte Variante, `RunTests` jeden der
  neuen Sounds, wenn er fehlte, einen Spurwechsel, der am Rand klingt, sich wiederholt oder wie eine Münze klingt, eine
  Plattform, die bei jedem Tipp klingt, einen Kaufsound ohne Kauf, einen Regler, der schon beim Aufsetzen klingt, einen
  Highscore, der doppelt klingt, und einen Motor, der sofort oder zu früh da ist, nie ganz kommt, in der Pause
  weiterläuft, danach wegbleibt, leise bleibt oder noch einmal startet. Für Flammen und Münzstaub fand `RunTests` einen
  Schweif, der beim Zurückrücken der Welt stehen bleibt oder doppelt rückt, einen eigenen Effekt pro Münze, Staub am
  falschen Ort und Staub, der nicht mit zurückrückt, eine Flamme, die sofort da ist, und eine, die nie ganz groß wird,
  `ShipCatalogTests` eine Flamme von 2020 und `ChunkTests` Münzen ohne Staub. `EffectTests` fand schon beim ersten Lauf
  das unsichtbare Feuer der Explosion von 2020, das bis dahin niemandem aufgefallen war. Mit dem alten `Coin.prefab` fand
  `ChunkTests` alle Münzen, deren Collider sich mitdreht, mit dem alten Radius am neuen Modell alle sieben Kugeln von
  `Asteroid001`, die über das Prefab in den Abschnitten stehen, mit der Kugel am drehenden Modell alle zehn von
  `Asteroid003` und ohne `Spinner` alle Münzen. Für die Neigung fand `RunTests` eine zur falschen Seite,
  eine zu starke und eine zu schwache, eine, die den Collider mitdreht, die Flamme gerade lässt oder sich nicht wieder
  aufrichtet, dazu eine Nase, die sich zur falschen Seite, zu weit oder gar nicht mitdreht oder gedreht bleibt, für die
  Rolle eine, die fehlt, zur falschen Seite oder nur halb herum geht, nicht zu Ende kommt, den Collider mitdreht, am Rand
  ausbleibt oder dort stumm ist, eine bei zwei langsamen Wischern, bei zweien zu verschiedenen Seiten und eine zweite beim
  dritten Wischer, dazu einen langsamen Wischer am Rand, der klingt, für den Kamera-Shake einen, der fehlt, 2 s dauert
  oder achtmal so stark ist, für die Vibration einen Crash und eine Münze ohne, eine Münze, die wie ein Crash vibriert,
  einen Schalter, der nicht wirkt, nicht speichert, den Spielstand nicht zeigt oder beim Einschalten still bleibt.
  `SaveDataTests` fand eine Vibration, die am Anfang aus ist oder nicht im Spielstand steht, `StaticFieldTests` das neue
  Event ohne Zurücksetzen. Für die Beine fanden sie ein Schiff ohne Beine, eins ohne Schatten oder mit den Beinen im Rumpf, Beine, die
  niemand einzieht, die sofort weg sind, draußen bleiben, sich nicht bewegen oder nach unten fahren, und eine Flamme
  ohne Schweif. In v1.7.1 fand `SceneTests` eine neue Familie ohne Buttons und eine, deren Buttons am falschen Platz lagen,
  `ShipCatalogTests` eine Familie ohne Schiffe und ein „FTR500“ ohne Leerzeichen. Für Bildrate, Auflösung und Himmel fanden
  die Tests 33 eingebaute Fehler, darunter 45 FPS auf 90 Hz, eine Auflösung, die unten bleibt, obwohl das nichts bringt, oder
  im Asset stehen bleibt, und ein Himmelsbild, das verschoben ist, schon beim Schwenk oder im Crash nicht mehr zu sehen ist.
  In v1.7.3 war der Test für die Höhe der Texte vor dem Umstellen rot, 107 der 259 standen auf „Midline“.
- Die Tests brauchen eigene Assemblies, siehe „Assembly Definitions“ unter
  „Unity-Besonderheiten“.

## Ordnerstruktur

Seit v1.4.5 ist `Assets/` nach Asset-Typ sortiert, wie es Unitys Leitfaden zur
Projektorganisation und die Unity-Templates vorsehen. Im Root von `Assets/` liegen
nur Ordner.

| Ordner | Inhalt |
|---|---|
| `Audio/` | Clips in `Classic/` und `New/`, die beiden Banks, der Mixer, in `New/` das Ableton-Projekt der neuen SFX |
| `Branding/` | App-Icon, Splash-Logos und Splash-Hintergrund (Player Settings), Banner, weitere Logos |
| `Data/` | ScriptableObjects mit Spieldaten, nach Gruppe (`Ships/`: ein `ShipData` pro Schiff und der `ShipCatalog`, `Achievements/`: ein `AchievementData` pro Achievement und der `AchievementCatalog`, `Colorways/`: ein `ColorwayData` pro Farbschema und der `ColorwayCatalog`, `Languages/`: ein `LanguageData` pro Sprache, ihre Texte als JSON und der `LanguageCatalog`, `ClassicMode/Resources/`: `ClassicLook` mit allem von 2020) |
| `Editor/` | Werkzeuge für den Editor: das Test-Menü und seine Assembly Definition |
| `Materials/` | Materialien, nach Gruppe |
| `Models/` | `.fbx` und `.blend`-Quellen samt ihren Texturen, nach Gruppe |
| `Plugins/` | `Android/Vibration.androidlib`, die Berechtigung zum Vibrieren (siehe „Vibration“) |
| `Prefabs/` | nach Gruppe, dazu `Chunks/` (Streckenabschnitte), `AsteroidFields/` (Hintergrund) und `UI/` (Bausteine der Screens, siehe „UI“) |
| `Scenes/` | `Game.unity` |
| `Scripts/` | alle Skripte in Ordnern nach Bereich (siehe unten), im Root nur `SpaceEscaper.asmdef` und `AssemblyInfo.cs` |
| `Settings/` | URP-Asset, Renderer, Global Settings, Volume Profile |
| `Shaders/` | `BendWorld.shader`, seit v1.7.0 auch `ExplosionFire.shader`, `ExplosionWreck.shader`, `Glow.shader`, `Dust.shader`, `EngineFlame.shader`, `Coin.shader`, `CoinGlow.shader`, `Asteroid.shader`, `Sky.shader`, `Hangar.shader`, `Ship.shader`, `SoftShadow.shader`, `Spaceport.shader`, `PowerCore.shader` und `PowerGlow.shader`, seit v1.7.1 `SkyPicture.shader`, dazu `Space.hlsl`, der gemeinsame Dunst |
| `Tests/` | `EditMode/` und `PlayMode/`, je mit den Tests und ihrer Assembly Definition |
| `Textures/` | Texturen der Unity-Materialien, nach Gruppe |
| `UI/` | `Images/` nach Herkunft (siehe unten), `Fonts/` (Schriften, ihre Lizenztexte und ihre Font Assets für TextMesh Pro), `UIAtlas.spriteatlasv2` (der Sprite Atlas der UI-Bilder, siehe „UI“) und `ClassicUIAtlas.spriteatlasv2` (der des Classic Mode) |

- **Gruppen heißen in allen Typ-Ordnern gleich:** `Asteroids`, `Coin`, `Explosion` (seit
  v1.7.0), `Hangar`, `PixPal` (die gemeinsame Farbpalette, seit v1.7.0), `Ships`, `Spaceport`, `Skybox` und
  `ClassicMode` (nur, was der Modus eigens braucht, seit v1.7.2). Was zum
  Schiff gehört, liegt also in `Models/Ships/`, `Materials/Ships/`,
  `Textures/Ships/` und `Prefabs/Ships/`. `Animations/` gibt es seit Schritt 4 von
  v1.5.1 nicht mehr, sein letzter Inhalt war der Animator von „Tap to Start“ (siehe
  „Keine Animatoren für Übergänge oder kurze Effekte“ unter „UI“). Ein neuer Clip bekäme
  den Ordner wieder, mit Gruppen wie oben.
- **Neue Assets** kommen in ihren Typ-Ordner und dort in die passende Gruppe,
  nicht lose in einen Typ-Ordner und nie in den Root von `Assets/`. Eine neue
  Gruppe bekommt in jedem Typ-Ordner, den sie braucht, denselben Namen.
- **Neues aus dem Remaster liegt nach Jahr** (seit v1.7.0, Moritz, 24.12.2026: „fürs erste
  erstmal überall dann so machen“): Neue Modelle, Materialien, Texturen, Prefabs und
  Effekte kommen in ihrer Gruppe in einen Unterordner ihres Jahres, etwa
  `Models/Ships/2026/` und `Textures/Ships/2026/`, wie die UI-Bilder. Das Alte bleibt, wo
  es ist, der Classic Mode zeigt es (siehe dort). `Audio/` trennt dasselbe schon mit
  `Classic/` und `New/`.
- **Modellordner nur als Ganzes verschieben:** Die `.blend`-Quellen verlinken ihre
  Texturen relativ im eigenen Ordner (siehe „Benennung von Dateien und
  Objekten“), deshalb liegen sie in
  `Models/` beieinander und nicht in `Textures/`.
- **Skripte liegen nach Bereich** (seit v1.5.0, bis dahin flach, Entscheidung Oktober
  2026): `Achievements/` (Daten, Regeln und Zählen der Achievements, seit v1.5.3),
  `Audio/` (`AudioSystem`, `AudioBank`), `ClassicMode/` (seit v1.7.2), `Colorways/` (Daten, Rollen und Wahl der
  Farbschemata, seit v1.5.4), `Languages/` (Sprachen und ihre Texte, seit v1.6.0), `Game/`
  (Spielzustand, Score, Bildrate, Auflösung, Vibration,
  Test-Panel), `Save/` (Spielstand), `Ship/` (das Schiff, seine Eingabe, seine Neigung, sein
  Wrack und die Schiffsdaten), `UI/` (die Screens und ihre Bausteine) und `World/` (Strecke,
  Floating Origin, Drehen, Münze, Raumhafen, Hangar, Kamera, Himmel). Ein neues Skript kommt in
  den Ordner seines Bereichs, die Assembly `SpaceEscaper.asmdef` im Root gilt für alle
  Ordner darunter. Verschieben nur über Unity, siehe „Benennung von Dateien und
  Objekten“. Ordner, die zwischen `AssetDatabase.StartAssetEditing` und
  `StopAssetEditing` entstehen, kennt Unity erst danach, ein `MoveAsset` hinein
  scheitert vorher. Also erst die Ordner anlegen, dann gebündelt verschieben.
- **UI-Bilder liegen nach Herkunft** (seit v1.4.12): `UI/Images/2020/` hat die 38
  Bilder von v1.0 bis v1.2, glänzend orange auf 2048er-Leinwänden. `2021/` hatte die 39
  aus dem UI-Umbau von v1.3, flach und weiß, heute nur noch den Schriftzug `SpaceEscaperText`
  für den Classic Mode. `2026/` hat die 27 Symbole, Platten, Rahmen, Leuchten, das
  Logo und die Münze aus v1.5.1, die Preisschilder aus v1.4.1 sind seit Schritt 4 weg. Seit
  v1.5.2 liegen dort auch das Schiff am Ende der Credits (`CreditsShip`, seit v1.7.0 das neue,
  wie die zwölf Skin-Bilder) und die Lizenztexte der Symbole,
  `FeatherMIT.txt` und `LucideISC.txt`, wie die OFL-Texte neben den Schriften, und für die
  Achievements ihre Symbole (`NutIcon`, `ZapIcon`, `FlagIcon`, `BookOpenIcon`,
  `NavigationIcon`, `ShoppingBagIcon` aus den Beispielen von v1.5.2, seit v1.5.3 dazu
  `PlaneLandingIcon` aus Lucide und `CupIcon`, die Tasse von Feather ohne Dampf, alle nach
  ihrer Form benannt) und der Ring um ihren Anteil (`ProgressRing`), für die
  Collectibles das Schloss ihrer Plätze (`LockIcon`) und die Symbole zweier Abschnitte
  (`LeafIcon`, `StarCardIcon`). Buch, Blatt und Karte teilen sich Collectibles und
  Achievements, Paket und Medaille die Achievements mit dem Hauptmenü. Seit v1.5.4 hat jede
  Leuchtfarbe und jedes Sternenlicht eines Farbschemas eine eigene Leuchte, nach ihrer Farbe
  benannt (`PlateGlowOrange`, `PlateGlowCyan` … und `PlateGlowGold`, `PlateGlowYellow`,
  `PlateGlowCream`, siehe „Farbschemata“ unter „UI“). Die
  Münze zeigt seit v1.7.0 die neue aus dem Spiel, von vorn gerendert, bis dahin war es die aus
  `2020/`, auf die Mutter zugeschnitten (siehe „Nicht größer importieren als gezeigt“ unter
  „Texturen“). Das Spiel nutzt 60 aus `2026/`. Der Classic Mode zeigt 27 der 38 aus `2020/`, an den Skin-Buttons sind es
  schlichte Farbfelder (`Skin1Button`, `FreeterSkin1` …), und drei aus `2026/`, die aus alten Bildern entstanden sind
  (`ClassicSettingsHeader`, `ClassicPriceButton`, `ClassicModeButton`), dazu im Hauptmenü den Schriftzug aus `2021/`. In den
  übrigen elf stecken vor allem die Preise von damals.
  Neue Bilder kommen in den Ordner ihres Jahres.
- **Woher die Zuordnung stammt** (die Namen verraten es nicht): Die Bilder von 2020
  lagen auch im Ordner `GUI/` der Quelldateien des Originals, die im Januar 2026 ins
  Repo kamen (`84f02f9`). Sieben tragen einen PNG-Zeitstempel von August oder
  September 2020, und die Szene von v1.3 nutzte nur `CoinIcon`. Die Bilder von v1.3
  sind exakt zugeschnitten, ihre `.meta` kannte schon iOS als Plattform, und die
  Vagor-Bilder gehören dazu (Vagor kam mit v1.3).
- Fremd-Pakete bleiben an ihrem Platz, Asset-Store-Updates erwarten sie dort.

## Aufbau der Szene

Seit v1.4.5 ist `Game.unity` nach Rollen gruppiert. Die Gruppen sind leere
Objekte im Ursprung (Position 0, keine Rotation, Skalierung 1), ihre Kinder
behalten dadurch ihre Weltposition.

| Root-Objekt | Inhalt |
|---|---|
| `Systems` | `GameManager`, `RunScore`, `AchievementTracker`, `Hangar`, `TileManager`, `FieldManager`, `SpinManager`, `FloatingOrigin`, `EventSystem`, `ColorwayManager`, `LanguageManager`, `AdaptiveResolution`, `ClassicMode` |
| `AudioSystem` | bleibt im Root, `DontDestroyOnLoad` wirkt nur auf Root-Objekte |
| `Playership` | bleibt im Root, eine leere Gruppe wie die anderen. Das Schiff selbst ist ihr Kind `Ship` (`CharacterController`, `PlayerMotor`, `PlayerShip`) und bewegt sich jeden Frame. Darin hält `Body` (`ShipTilt`, seit v1.7.0) Modell und Flamme, nur er neigt sich |
| `Cameras` | `MainCamera`, `ShopCamera` |
| `Environment` | `DirectionalLight`, `Spaceport`, `Hangar`, `ShopShips` |
| `UI` | Canvas mit `ScreenManager`, darin je ein Canvas pro Screen mit seiner Komponente: `DeathMenu` (`DeathMenuScreen`), `MainMenu` (`MainMenuScreen`), `GameMenu` (`GameMenuScreen`), `PauseMenu` (`PauseMenuScreen`), `Settings` (`SettingsScreen`), `Colorways` (`ColorwaysScreen`), `Credits` (`CreditsScreen`), `Achievements` (`AchievementsScreen`), `Collectibles` (`CollectiblesScreen`), `Shop` (`ShopScreen`), in jedem ein Kind `SafeArea`, als letztes Kind die Blende `Curtain` (seit v1.5.5), siehe „UI“ |

- **Neue Objekte** kommen in die passende Gruppe. Eine neue Gruppe gehört in den
  Ursprung, sonst verschiebt sie alle Kinder mit, und bleibt leer (nur der
  Transform): Daran erkennt der Floating Origin sie.
- **Szene per Skript ändern: vorher frisch laden.** Nach Play Mode und Kompilieren schrieb Unity in
  v1.5.5 beim Speichern getriebene Layoutwerte (Anker, Größe, Position) der Buttons im Hauptmenü,
  Prefab-Instanzen in Layout-Gruppen, als Overrides in die Szene, wo sonst 0 steht. Frisch von der
  Platte geladen blieb der Diff sauber: erst eine leere Szene öffnen
  (`EditorSceneManager.NewScene`), dann `Game.unity` mit `OpenScene`, so fragt kein Dialog. Nach
  jedem Speichern per Skript den Diff ansehen. Wer die Datei per Text ändert, tut das bei offener leerer Szene
  und ruft danach `AssetDatabase.Refresh()`, bevor er `Game.unity` öffnet. Sonst hält der Dialog „The open
  scene(s) have been modified externally“ den Editor an, bis jemand klickt (passiert in v1.6.0).
- **`Game.unity` steht seit v1.7.0 im Format von Unity 6.7,** in einem eigenen Commit: 1.668 geänderte Zeilen
  (`serializedVersion: 2` an 951 RectTransforms, `m_TextDirection` statt `m_isRightToLeft` und
  `m_EnableAdvancedText` an 239 Texten), alle 99.142 Werte gleich. Der Diff zeigt seitdem nur noch, was sich
  wirklich ändert. Schreibt ein Unity-Update die Szene wieder um, kommt das genauso allein in einen Commit, vor
  jeder anderen Änderung an ihr. Was ein Speichern ändern würde, zeigt vorher eine Kopie:
  `EditorSceneManager.SaveScene(scene, "Temp/Copy.unity", true)`.
- **Was sich ständig bewegt, bleibt flach.** Unity aktualisiert Transforms pro
  Hierarchie, bewegte Kinder in großen Hierarchien kosten mehr. Deshalb liegt
  `Playership` mit dem Schiff im Root, und die Streckenabschnitte spawnen dort
  ebenfalls.
- **Spawning:** `Systems/TileManager` und `Systems/FieldManager` tragen dieselbe
  Komponente `TileManager` (seit v1.4.9, vorher zwei fast gleiche Klassen). Die
  eine legt die Streckenabschnitte vor das Schiff (`Chunk…`, 60 Einheiten lang, 4
  auf einmal), die andere die Asteroidenfelder im Hintergrund (`AsteroidField…`, 40
  lang, 8 auf einmal). Wann ein passierter Abschnitt nach vorn wandert, legt
  `m_recycleDistance` fest: 55 bei der Strecke, 50 bei den Feldern. Nur die Strecke
  setzt ein Revive neu (`m_respawnsOnRevive`), siehe „Bekannte Altlasten“.
- **Floating Origin** (seit v1.4.13): Ist das Schiff 4800 Einheiten vom Ursprung
  entfernt, rückt `Systems/FloatingOrigin` Schiff und Welt um genau diese Strecke
  zurück, alles im selben Frame (`LateUpdate`), das Bild bleibt also gleich. `float`
  rechnet umso gröber, je weiter vom Ursprung: Ohne Zurückrücken wäre das Schiff nach
  10 Minuten (Tempo 37) bei rund 15.000 Einheiten und dort auf etwa ein Tausendstel
  genau, so bleibt alles unter rund 5100 Einheiten. 4800 ist ein Vielfaches beider
  Abschnittslängen (60 und 40). Die Strecke steht als `m_distance` im Inspector und
  lässt sich zum Ausprobieren auch im Play Mode klein stellen.
  - Es rücken alle Root-Objekte außer dem UI. Die Gruppen der Szene (`Systems`,
    `Playership`, `Cameras`, `Environment`) bleiben dabei im Ursprung, ihre Kinder
    rücken: Schiff und Kamera bewegen sich in ihrer Gruppe, ihre lokale Position
    wüchse sonst mit der geflogenen Strecke, und die Genauigkeit wäre wieder weg.
    Welche Objekte Gruppen sind, merkt sich `FloatingOrigin` in `Awake`, bevor der
    erste Abschnitt spawnt, denn auch die Wurzeln der Abschnitte sind leer.
  - Partikel, die im Weltraum simulieren, verschiebt es selbst (den Staub der Münzen, bis
    v1.6.0 die Rauchspuren am Debris der Explosion), seit v1.7.0 auch die Punkte jedes
    `TrailRenderer`, danach gleicht `Physics.SyncTransforms()` die Collider ab. Die Punkte
    eines Schweifs rücken **vor** seinem Objekt: Den neuesten führt Unity mit dem Objekt mit,
    er rückte sonst doppelt und zöge eine Linie über den ganzen Bildschirm. Ein Schweif, der
    aus ist, behält seine Punkte und rückt nicht mit, deshalb leert `EngineFlame` ihn beim
    Einschalten.
  - Positionen, die nicht in einem Transform stehen, ziehen über das Event
    `FloatingOrigin.WorldShifted` nach, derzeit nur die Spawn-Position im
    `TileManager`. Neuer Code, der Positionen als Zahl speichert, meldet sich dort an.
    Nicht betroffen: `BendWorld` krümmt relativ zur Kamera, der Sternenhimmel ist eine
    Skybox, die Audio-Quellen sind 2D, und der Score hängt an der Zeit.
  - Geprüft in v1.4.13: Ein Run mit festem Zufall spawnte mit Zurückrücken alle 120
    Einheiten dieselben 46 Abschnitte an denselben Stellen wie ohne. Die Explosion
    behielt beim Zurückrücken mitten im Effekt in jedem Frame ihre Partikelzahlen
    (kein Schwall durch „Emit over Distance“). Ein Bild bei z = 4800 und dasselbe
    nach dem Zurückrücken unterscheiden sich in 0,1 % der Pixel, einzeln und fast
    alle in Partikeln: Das ist die Rechengenauigkeit bei 4800 selbst, und es betrifft
    nur diesen einen Frame. Ein Zurückrücken dauert im Editor 0,2 bis 0,4 ms.
- **Effekte** (Staub beim Einsammeln einer Münze, Explosion beim Crash) entstehen
  zur Laufzeit im Root. Die Explosion löscht sich nach 3 s selbst (`k_ExplosionLifetime` in
  `PlayerMotor`), leer ist sie nach 2,8 s. Wer sie austauscht, passt die Zeit mit an. Den
  Staub gibt es seit v1.7.0 einmal pro Run für alle Münzen, bis dahin entstand für jede
  Münze ein Objekt, das sich nach 2 s löschte.
- **Münze** (neu in v1.7.0, auf Wunsch von Moritz von Claude gebaut, 25.12.2026: „ähnlich wie im mockup
  und so gold leicht rostig mäßig wie bisher“): die Mutter von 2020 in Gold mit etwas Rost, mit
  gebrochenen Kanten, abgedrehten Ecken und echtem Gewinde. Sie ist das erste Objekt im Stil
  „SpaceEscaper Midpoly“, halb realistisch gezeichnet wie die Explosion. Das Prefab ist weiter
  `Prefabs/Coin/Coin.prefab`, darin `Models/Coin/2026/Coin.fbx` (samt `.blend`, 812 statt 2.024
  Dreiecke, so groß wie die alte) und `Materials/Coin/2026/Coin.mat` mit allen Farben und Mengen.
  - **Das Gold** nimmt `ANIMO/Coin` aus einer Matcap, `Textures/Coin/2026/CoinMatcap.png`: dem Bild
    einer goldenen Kugel in einem Studio, abgelesen nach der Richtung, in die eine Fläche von der
    Kamera aus gesehen zeigt. Im schwarzen Weltraum hätte Metall nichts zu spiegeln, so blitzt die
    Münze beim Drehen auf und wird nie dunkel (über eine Drehung im Mittel 37 bis 62 % hell). Vom
    Licht der Szene hängt nur der Rost ab. `_Bulge` wölbt die flachen Seiten ein wenig, sonst hätte
    jede nur eine einzige Farbe.
  - **Der Rost** kommt aus dem Rauschen der Explosion, dessen langsame Wolken in zwei Größen Flecken
    mit bröckeligem Rand geben. `_Rust` regelt die Menge, `_RustInside`, wie viel mehr davon im Loch
    sitzt. Die feinere Größe (`_FineScale`) muss eine ganze Zahl sein, sonst hat das Gewinde eine Naht.
  - **Das Mesh** bringt dafür mit: UV-Map „Metal“ (abgewickelt, in Wiederholungen des Rauschens, rund
    ums Gewinde genau eine), UV-Map „Edges“ (0 und 1 sind die Kanten einer Seite, dort ist das Gold
    blank gerieben) und im Rot der Vertexfarbe, wie viel Licht eine Stelle bekommt.
  - **Nur das Modell dreht sich:** `Coin` und der Collider sitzen an der Wurzel, der `Spinner` am Kind
    `Mesh`. Bis dahin drehte sich die Trefferkugel mit, und die Physik zog ihre Pose in jedem Frame nach.
  - **Queue `Geometry+1`:** Undurchsichtiges zeichnet Unity von vorn nach hinten, Münzen und Asteroiden
    also durcheinander, und jede Münze mit ihrem eigenen Shader kostete zwei Wechsel (14,4 statt 6,4
    SetPass pro Frame). So kommen alle Münzen hintereinander nach den Asteroiden (7,4). Das gilt für
    jedes Objekt, das oft vorkommt und einen eigenen Shader hat.
  - **Nur ein Pass:** Der Shader hat kein ShadowCaster, DepthOnly und DepthNormals wie `BendWorld`.
    Kommen Schatten oder eine Tiefentextur dazu, braucht er sie, mit derselben Krümmung.
  - **Ein ganz leichtes Leuchten** (Moritz, 25.12.2026: „ganz leichten glow kannst mal hinzufügen“)
    zeichnet `ANIMO/CoinGlow` am Kind `Mesh/Glow`: eine Fläche, die zur Kamera zeigt, hinter der Münze
    liegt und ihrem Umriss folgt, von der Seite ist sie also schmal. Das Loch bleibt dunkel. Wie stark
    es leuchtet, regelt `_Strength` in `CoinGlow.mat` (0,05).
  - **Alle Münzen leuchten in einem Draw Call.** `CoinGlow.mat` hat GPU-Instancing an, und die Properties
    des Shaders stehen absichtlich nicht im CBUFFER `UnityPerMaterial`, sonst nähme Unity stattdessen den
    SRP Batcher. Im Editor kostet das Leuchten so im Mittel 1,4 Draw Calls und einen SetPass, einzeln
    gezeichnet waren es 24,6 Draw Calls. Das lohnt sich bei allem Durchsichtigen, das oft vorkommt.
  - **Gemessen** im Editor (derselbe Run Frame für Frame, 200 Frames, im Mittel 7 Münzen voraus):
    Draw Calls gleich (182,5), SetPass 7,4 statt 6,4, im ganzen Bild 178.000 statt 209.000 Dreiecke.
    Pro Pixel liest der Shader drei Texturen statt einer, die Münzen decken aber im Mittel nur 2 % des
    Bilds und höchstens 6 %. Auf dem Handy ist noch nichts gemessen.
  - **Die von 2020** (`CoinAnimated.fbx`, `Materials/Coin/Coin.mat`, `CoinColor.jpg`) zeigt der Classic Mode, auch ihr
    Icon aus `UI/Images/2020/`.
  - **Neu bauen:** Die Skripte für Meshes und Matcap (Blender), Materialien, Münzstaub und Icon (`script
    eval`, Python) liegen mit Bildern und einem Video vorher gegen nachher in
    `Space-Escaper/Recordings/Coin/`, den Ordner ignoriert Git. Ändert sich die Münze, das Icon der UI neu
    rendern.
- **Münzstaub** (neu in v1.7.0, von Claude gebaut, Moritz, 25.12.2026: „so eine mischung aus
  rostig-goldenen staub, realismus im vakuum, gerne mit bissl funken und metallsplittern“, nach dem ersten
  Ansehen „ist das zu kleinteilig, das muss etwas simpler sein“): `Prefabs/Coin/2026/CoinDust.prefab`,
  eingetragen an `Coin.prefab`. Die Münze zerbricht in sechs Splitter, die im Kreis auseinanderfliegen,
  dazu vier Schwaden rostiger Staub und fünf Funken, zusammen 15 Teilchen. Im Vakuum bremst nichts und
  nichts quillt, der Staub wird nur weiter und dünner.
  - **Ein Effekt für alle Münzen:** Die erste Münze eines Runs erzeugt ihn (`Coin.ThrowDust`),
    jede schickt ihm nur ein Teilchen an ihre Stelle. Das ist unsichtbar, seine Geburt löst die
    drei Systeme darunter aus (Sub Emitters, „Birth“): `Splinters`, `Cloud` und `Sparks`. Im Edit Mode
    braucht er vor `Emit` ein `Play()`, sonst bleibt er leer, im Play Mode nicht.
  - **Er bleibt auf der Spur der Münze:** Alles nimmt einen Teil vom Tempo des Schiffs mit, wie viel,
    steht pro System unter „Inherit Velocity“. `Coin` gibt dafür nur das Tempo nach vorn weiter, sonst
    flöge der Staub beim Spurwechsel seitlich mit dem Schiff davon.
  - **Die Münze ist nach 0,1 s weg** (`k_ShrinkDuration`, bis v1.6.0 0,25 s), sonst stünde sie noch
    ganz da, während ihre Splitter schon fliegen.
  - **Shader:** Die Splitter zeichnet `ANIMO/Coin` wie die Münze selbst. Ihre Meshes `CoinSplinter1` bis
    `3` in `CoinEffects.fbx` sind Bruchstücke der Mutter mit denselben UV-Maps und Vertexfarben. Nur
    `_Bulge` steht auf 0: Ein Partikelsystem übergibt seine Meshes fertig in der Welt, eine Mitte zum
    Wölben gibt es dort nicht. Den Staub zeichnet `ANIMO/Dust`, weiche Flecken, die das Rauschen der
    Explosion in Fäden zerlegt, je dünner der Staub, desto weniger bleiben, die Funken `ANIMO/Glow`.
  - **Gemessen** im Editor: Eine Münze kostet den Main Thread 0,01 ms, der Effekt entsteht einmal pro
    Run in 0,55 ms. Bei einer Münze alle 0,25 s sind es im Mittel 28 Partikel, 3 Draw Calls und 1.500
    Dreiecke. Der von 2020 kostete 0,18 ms pro Münze, bei 70 Partikeln und 2,8 Draw Calls. Auf dem Handy
    ist noch nichts gemessen.
  - **Neu bauen:** siehe „Münze“, erst `coin_material.cs`, dann `coin_dust_prefab.cs`.
- **Explosion beim Crash** (neu in v1.7.0, auf Wunsch von Moritz von Claude gebaut):
  `Prefabs/Explosion/2026/Explosion.prefab`, eingetragen am `PlayerMotor`. Ihre Formen sind
  Midpoly, gezeichnet ist sie halb realistisch (Moritz, 24.12.2026: „Midpoly aber semi
  realistisches aussehn“, „nciht nur stylised“). 15 Partikelsysteme zeigen 22 eigene Meshes
  (`Models/Explosion/2026/Explosion.fbx` samt `.blend`): Feuer und Rauch, Wrackteile (Rumpf,
  Flügel, Gitterträger, Triebwerk, Tank, Splitter) und Brocken des Asteroiden, dazu Blitz,
  Schein, Funken und Glut. Eine Druckwelle hat sie nicht, im Weltraum fehlt ihr die Luft.
  - **Das Wrack ist das des Schiffs** (Moritz, 24.12.2026: „minimal individuell je nach
    schiff/skin“): Rumpfteile, Flügel und Splitter tragen seinen Lack, und die beiden Flügel
    haben die Form seiner Familie. Das Feuer ist bei allen gleich. Die zwei Farben und der
    Flügel stehen im `ShipData` (`Hull Color`, `Stripe Color`, `Torn Wing`), die Farben sind
    aus den Texturen der Schiffe abgelesen. Beim Crash gibt der `PlayerMotor` das geflogene
    Schiff an `ShipWreck` an der Wurzel der Explosion. Das setzt die Farben mit einem
    `MaterialPropertyBlock`, denn Partikel fasst der SRP Batcher ohnehin nicht zusammen, und
    tauscht das Mesh der Flügel. Das kostet einmal pro Crash 0,02 ms. Eine Explosion ohne
    `ShipWreck`, wie die von 2020, bleibt, wie sie ist.
  - **Wo der Lack sitzt, steht in der Vertexfarbe:** Rot ist die Helligkeit, Grün der Anteil des
    Rumpflacks, Blau der der Streifen, Alpha der Schaden. Was weder Grün noch Blau hat, ist
    blankes Metall, Glas oder Stein in `_MetalColor`. Die Innenseiten der Rumpfteile sind
    Metall, die Flügel sind auf beiden Seiten lackiert.
  - **Die Flügel sieht man bei jedem Crash:** Einer fliegt immer nach links weg, einer nach
    rechts. Ihr System `Wings` setzt zwei Teilchen mit „Burst Spread“ genau an die beiden Enden
    eines Kreisbogens. Ihre Meshes sind schon in Blender so gedreht, dass die lackierte Seite zur
    Kamera zeigt, und trudeln nur um die Blickachse, sonst sähe man sie von der Kante.
  - **Feuer und Rauch** zeichnet `ANIMO/ExplosionFire` als durchsichtige Hüllen, in der Mitte
    dicht und am Umriss ausgefranst. Das Partikelsystem gibt über `Custom1` vor, wie heiß ein
    Ballen ist und wie weit er zerrissen ist, daraus rechnet der Shader das Licht wie auf
    Film: Heißes brennt zu Gelb und Weiß aus, Kühleres wird höchstens orange, denn Gelb hinter
    Rauch sieht oliv aus. Danach bleibt brauner, dann grauer Rauch. Umfärben geht am Material,
    das Abkühlen an den Kurven unter Custom Data.
  - **Facetten kosten keine Eckpunkte:** Die Dreiecke eines Ballens teilen sich ihre Ecken (620
    statt 3.708 Punkte), die flache Normale rechnet der Shader aus den Ableitungen der Position,
    und eine Zahl pro Dreieck (`nointerpolation`) gibt jeder Facette ihre eigene Hitze. Wie
    deutlich man sie sieht, regeln `_Facets` und `_FacetHeat`.
  - **Das Wrack** zeichnet `ANIMO/ExplosionWreck`: verbeultes Metall mit Kratzern, Ruß und dem
    Glanz der Sonne, das Feuer beleuchtet es von der Seite, von der es kommt. An den Rissen
    glüht es. Lack glänzt weniger als Metall, und dunkler bekommt schwächere Kratzer, sonst
    ginge seine Farbe unter. Große Teile wachsen
    in den ersten 0,2 s aus dem Feuer heraus, sonst verdeckten sie es im hellsten Moment.
  - **Die einzige Textur** ist `Textures/Explosion/2026/ExplosionNoise.png`: 256 × 256, nahtlos,
    vier Muster in vier Kanälen (Wölbungen, Flammen, Kratzer, Wolken), von drei Seiten
    aufgelegt. Sie ist unkomprimiert importiert (0,33 MiB mit Mipmaps), ETC2 mischte die Kanäle.
  - **Vertex Streams,** in dieser Reihenfolge: Position, Normal, Color, UV, Custom1.xy, Velocity,
    StableRandom.x, beim Feuer dahinter Center.
  - **Höchstens vier Meshes** zeigt ein Partikelsystem, ein fünftes lässt Unity mit einer
    Warnung weg. Das Wrack ist deshalb auf `Hull`, `Wings` und `Engine` verteilt.
  - **Was nur leuchtet** (Blitz, Schein, Funken, Glut), addiert `ANIMO/Glow`, den auch Münzstaub und
    Flammen nutzen. Feuer und Licht schreiben keine Tiefe, was vorn liegt, legt `sortingFudge` pro
    System fest.
  - **Alles rechnet lokal,** der Floating Origin verschiebt also nur die Wurzel. Alle drei Shader
    krümmen mit der Welt wie `BendWorld`. Read/Write ist am Modell an, denn Partikelsysteme
    lesen ihre Meshes auf der CPU.
  - **Gemessen** im Editor (je dreimal 75 Frames im Wechsel, 720 × 1600): höchstens 15
    zusätzliche Draw Calls, die von 2020 braucht 7, höchstens 86.000 Dreiecke mehr statt 1.200
    (die Szene hat dabei 218.000), 545 statt 599 Partikel, `ParticleSystem.Update` im Mittel 0,03
    statt 0,12 ms, das Erzeugen einmalig 1,3 bis 1,6 statt 0,8 bis 1,2 ms. Lack und Flügel je
    Schiff kamen fast umsonst, davor waren es 14 Draw Calls. Ihre durchsichtigen Flächen decken den
    Bildschirm im Höhepunkt zusammen 2,7-mal, die von 2020 2,6-mal. Deren fünf Texturen (3,4 MiB)
    braucht das Spiel nicht mehr. Auf dem Handy ist noch nichts gemessen.
  - **Cyan statt Feuer** zeigt der Editor in den ersten Frames, wenn die Shader gerade neu
    importiert wurden: So zeichnet Unity, bis die Variante übersetzt ist. Noch einmal
    crashen, dann stimmt es.
  - **Die von 2020** (`BigExplosion.prefab` im Particle Pack) zeigt der Classic Mode. Der Umstieg auf
    URP hatte sie beschädigt, sie ist repariert (siehe „Effekte von 2020“ unter „Render Pipeline: URP“).
  - **Neu bauen:** Die Skripte für Meshes (Blender), Rauschen und Sound (Python) und für Prefab
    samt Materialien (`script eval`) liegen mit einem Video und einem Bild aller neun Skins in
    `Space-Escaper/Recordings/Explosion/`, den Ordner ignoriert Git. Das Prefab-Skript
    überschreibt, was an Prefab und Materialien von Hand geändert wurde. Bekommt ein Schiff im
    Remaster andere Farben oder Flügel, den Lack im `ShipData` und den Flügel im Skript der
    Meshes nachziehen. Dort liegen auch die
    beiden Fassungen davor als Sicherung, `LowPoly/` mit großen Facetten und `Midpoly/` mit
    flachen Farben. `Realistic/` zeigt nur zum Vergleich, wie so eine Explosion im Vakuum
    wirklich aussähe und klänge.
- **Asteroiden:** Alle 25 sind neu im Stil „SpaceEscaper Midpoly“ (v1.7.0, auf Wunsch von Moritz von Claude gebaut,
  25.12.2026: „an sich sollen die Formen/looks von denen ähnlich bleiben nur eben im neuen artstyle und verbessert
  hat“), 20 runde (`Asteroid001` bis `004`, `008` bis `022` und `024`) und fünf große mit Löchern (siehe unten).
  Umriss, Kerben und Löcher sitzen, wo sie waren, aus ausgefransten Löchern sind saubere Mulden mit Rand geworden,
  und gezeichnet sind alle halb realistisch wie Münze und Explosion. Die Modelle sind
  `Models/Asteroids/2026/Asteroid001.fbx` usw. samt `.blend`, die runden mit je 614 bis 694 Dreiecken und 444 bis 616
  Eckpunkten (die alten 270 bis 2.430 und 754 bis 6.619). Es gibt sie an 355 Stellen, 103 auf der Strecke und 252 im
  Hintergrund, alle am selben Platz wie vorher.
  - **Farben:** Jede ist ein Material in `Materials/Asteroids/2026/`, mit allen Farben und Mengen, nah an der des alten
    Felsens und nur aus der PixPal-Palette: `AsteroidGray` (001, 011, 012, 017, 018, 022), `AsteroidWhite` (002),
    `AsteroidPale` (009, 014, 015), `AsteroidLight` (008), `AsteroidDark` (013), `AsteroidBlack` (003), `AsteroidSand`
    (020), `AsteroidWarm` (010), `AsteroidClay` (021), `AsteroidBrown` (004, 016, 019) und `AsteroidMixed` (024). Nur
    der letzte ist bunt gefleckt, seine dunklen Stellen kommen aus der Farbtextur des alten (Grün der Vertexfarbe).
    Die großen haben eigene mit größeren Flecken und Buckeln: `AsteroidLargeDark` (005), `AsteroidLargeWarm` (006, 007,
    025) und `AsteroidLargeSand` (023).
  - **Die Facetten** kosten keine Eckpunkte: Das Mesh hat die weichen Normalen des Felsens, die flachen rechnet
    `ANIMO/Asteroid` aus den Ableitungen der Position. `_Facets` regelt, wie deutlich sie sind (über 1
    übertrieben), `_Tones` gibt jeder ihre eigene Helligkeit. In der Ferne, wo eine Facette nur noch ein paar
    Pixel hat, bleibt der weiche Fels.
  - **Zwei Fallen bei solchen Ableitungen:** Die Position zählt ab der Kamera, denn kurz bevor die Welt
    zurückrückt (z bis 5100), sind Weltpositionen dafür zu grob, aus der Nähe blieben schwarze Flecken. Und in
    welche Richtung sie zeigen, hängt von Grafik-API und Ziel ab: Der Shader dreht die Normale deshalb immer
    zur Kamera, sonst lag der Fels in der Game View ohne Sonne da, in einem Kamera-Render aber richtig.
  - **Ein wenig echter Stein:** Körnung, hellere Flecken und kleine Buckel kommen aus dem Rauschen der Explosion
    (`ExplosionNoise.png`).
  - **Das Mesh** bringt dafür mit: die UV-Map (in Einheiten auf dem Fels, von der Seite gesehen, zu der ein
    Dreieck zeigt) und in der Vertexfarbe, wie viel Licht eine Stelle bekommt (Rot), den dunklen Grund der Mulden
    und Flecken (Grün), abgeriebene Kanten (Blau) und den Zufall für die Helligkeit (Alpha).
  - **Queue `Geometry-1` und nur ein Pass,** aus denselben Gründen wie bei der Münze: So kommen alle
    hintereinander vor dem Rest. Seinen Dunst bekommt er aus `Space.hlsl` (siehe „Himmel, Licht und Dunst“).
  - **Die fünf großen** (25.12.2026, „Wir machen erstmal die großen noch“) haben große, klare Facetten: `005` ist ein C,
    zur Seite offen (1.248 Dreiecke statt 2.256), `006` ein Ring um eine Spur (1.132 statt 3.340), `007` der Berg mit
    dem Tunnel in Chunk007 (5.350 statt 19.996, 3.479 statt 41.168 Eckpunkte), `023` der Ring um die ganze Strecke
    (1.924 statt 1.318) und `025` eine Wand mit einem Tor (1.606 statt 1.664).
    - Drehpunkt, Größe und Ausrichtung sind die alten, und alle 382 Collider in Chunks, Feldern und Prefabs stehen
      genau, wo sie waren (vorher und nachher verglichen).
    - Durch jede Öffnung passen Schiff und Kamera, und beim Crash steckt die Nase 0,5 bis 1,8 Einheiten im Fels. Das
      misst `asteroid_clearance.py`, nach jeder Änderung an ihrer Form laufen lassen. Nur wer in Chunk020 zwischen den
      Armen von `005` rollt, streift sie mit den Flügeln.
    - Wer im Tunnel gleich nach dem Tor nach rechts wechselte, flog bis v1.6.0 mit der Kamera durch die rechte Säule.
      Die neuen lehnen sich nach oben auseinander.
  - **Größe:** Auf der Strecke ist jeder runde 3 bis 3,5 Einheiten lang und reicht höchstens 1,9 von seinem Drehpunkt
    weg. So explodiert das Schiff nicht sichtbar vor dem Fels, und der Fels ragt nicht ins Schiff auf der Spur daneben.
    Zehn zu kleine sind dafür gewachsen (am meisten `011`, um 22 %), zwei zu große (`003` und `004`) um 2 bis 4 %
    geschrumpft. Im Hintergrund sind alle mit eigener Größe so groß wie vorher.
  - **Skalierung 1:** Die Modelle haben ihre echte Größe, die alten Prefabs hatten 1 bis 2,2, die großen 3 bis 32 (ihre
    Boxen und Kapseln sind umgerechnet). Bekommt ein runder so ein Modell, müssen vier Dinge mit: der Radius seiner
    Kugel (in der Welt 2,89, das prüft `ChunkTests`), die Kugel an die Wurzel (siehe „Kein Collider dreht sich“), die
    Skalierung in den Feldern (geteilt durch die alte) und Kopien ohne Prefab, in Chunk001 und Chunk002 stehen fünf.
  - **Gemessen** im Editor (ein Run, alt und neu im Wechsel von Frame zu Frame): Draw Calls gleich (183), SetPass 8,1
    statt 7,1, 130.000 statt 176.000 Dreiecke und 112.000 statt 450.000 Eckpunkte. Die Felsen füllen im
    Mittel 11 % des Bilds, höchstens 20 %. In einem Run nur durch Abschnitte mit den großen sind es 136.000 statt
    195.000 Dreiecke und 113.000 statt 497.000 Eckpunkte, dort füllen sie im Mittel 51 % des Bilds und im Tunnel bis
    zu 96 %. Pro Pixel liest der Shader zwei Texturen statt einer und braucht 119 statt 23 Anweisungen, so viele wie das
    Wrack der Explosion. Auf dem Handy ist noch nichts gemessen, am meisten verlangt ihm der Tunnel ab.
  - **Die von 2020** (`Asteroid001Animated.blend`, `Asteroid002Animated.fbx` usw.) sind die Quelle für die des Classic
    Mode, der sie mit ihren Materialien und Farbtexturen zeigt (siehe dort).
  - **Neu bauen:** Die Skripte liegen mit Bildern und Videos vorher gegen nachher in
    `Space-Escaper/Recordings/Asteroids/`, den Ordner ignoriert Git, die Schritte stehen dort in
    `Scripts/Anleitung.md`. Bei den runden lesen sie die alte Skulptur als Höhe über einer Kugel und bauen sie neu, von
    Hand kommt nur, wo ihre Mulden sitzen. Durch die großen gehen Löcher ganz hindurch, sie entstehen deshalb als
    Volumen: außen die alte Skulptur mit gefüllten Löchern, darin die Öffnung neu ausgeschnitten.
- **Himmel, Licht und Dunst** (neu in v1.7.0, von Claude nach Look 8 gebaut, Moritz, 25.12.2026: „noc hetwas subtler wie im
  bild“): ein tiefblauer Schein, wo die Strecke verschwindet, runde Sterne, ganz schwache Wolken und ein Planet mit Ring,
  dazu eine etwas wärmere Sonne, blauere Schatten und Dunst über allem, was weit weg ist.
  - **Himmel:** `Materials/Skybox/2026/Sky.mat` (`ANIMO/Sky`) an den `Skybox`-Komponenten beider Kameras und in den
    Lighting-Einstellungen, dort nur für die Scene View. Alles darin ist gerechnet, ohne Bild: Sterne bleiben in jeder
    Auflösung rund und scharf. Regler für Schein, Wolken, Sterne und den Platz des Planeten stehen am Material. Ihn
    beleuchtet die Sonne der Szene. Sterne und Wolken liegen auf zwei flachen Bildern, eins passt zur Kamera im Run, eins zum
    Menü, dazwischen liegt eine Naht, die nur beim Schwenk am Start kurz durchs Bild läuft.
  - **Der Schein und der Dunst haben dieselbe Farbe:** die Fog-Farbe der Szene (Window > Rendering > Lighting >
    Environment, Mode „Linear“, 40 bis 330 Einheiten). `Space.hlsl` rechnet daraus für jede Blickrichtung, wie blau es dort
    ist, so verschwindet Entferntes genau im Himmel dahinter. Ohne Fog wäre auch der Schein weg, das prüft `SceneTests`.
    Die Shader der Welt (`Asteroid`, `Coin`, `CoinGlow`) nehmen `GetHaze` statt Unitys `MixFog`, pro Eckpunkt. Ein
    neuer Shader für etwas Entferntes braucht es auch.
  - **Neben der Strecke** (ab 9 Einheiten) liegt der Dunst so tief, als wäre alles 110 Einheiten weiter weg. Daran
    erkennt man Hintergrund und Hindernis, ohne eigene Materialien.
  - **Licht:** Sonne `#FFFAF4` mit 1,05, ihre Richtung ist die alte. Umgebungslicht als Gradient (`#6C7C9C`, `#5C698C`,
    `#3F4565`), bis dahin kam es aus Unitys Standard-Himmel.
  - **Nur einmal gerechnet** (seit v1.7.1, Moritz, 27.12.2026: „Ja hört sich gut an. Mache das“): Pro Pixel kostet der
    Himmel 109 Anweisungen, an Sternen und Planet bis zu 72 mehr, und im Run sind im Mittel 83 % der Pixel Himmel. Nach dem
    Schwenk am Start steht die Kamera aber fast still. `SkyPicture` an beiden Kameras malt ihn deshalb in ein Bild und zeigt
    danach nur noch das (`ANIMO/SkyPicture`, eine Textur). Was das spart, steht unter „Render Pipeline: URP“.
    - **Das Bild** zeigt die Richtung, in der die Kamera zur Ruhe kommt (`CameraMotor.RestingRotation`), in der vollen
      Auflösung des Bildschirms und an jedem Rand 4 % weiter, so reicht es auch im Kamera-Shake. Es entsteht in 16 Streifen,
      einer pro Frame, und belegt bei 1080 × 2400 12,6 MiB. Es gibt immer nur eins.
    - **Schaut die Kamera weiter weg,** also in den ersten 4 s eines Runs, rechnet sie den Himmel wie bisher.
    - **Neu gemalt** wird, wenn sich Ruhelage, Sichtfeld, Auflösung, Fog-Farbe oder Sonne ändern und wenn die App aus dem
      Hintergrund kommt, im Editor auch nach jeder Änderung am Material. Liest `Sky.shader` noch etwas anderes, gehört es in
      `SkyPicture.View`.
    - **Eigene Werte im Shader** (`_PicturePixel`, `_PictureSun`): URP schreibt seine globalen (`_ScreenParams`,
      `_MainLightPosition`) nur, wenn es glaubt, sie hätten sich geändert. Überschriebe das Bild sie, bliebe das für die ganze
      Welt stehen.
    - **Verglichen** im selben Frame (`sky_compare.cs`): in Ruhe höchstens 3 von 255 Stufen anders, das ist die Körnung.
      Solange sich die Kamera noch leicht dreht, weichen 0,2 % der Pixel ab, alles Sterne, auch vergrößert kaum zu sehen.
  - **Der von 2020** (`Background.mat`, `Textures/Skybox/Background.png`) ist der des Classic Mode.
  - **Bilder und Skripte** liegen in `Space-Escaper/Recordings/Sky/`, den Ordner ignoriert Git.
- **Hangar und Plattform** (neu in v1.7.0, auf Wunsch von Moritz von Claude gebaut, 26.12.2026: „So wie du gemacht hast
  ist fein“): dieselben Maße und Teile wie 2020, nur mit gebrochenen Kanten, echten Fugen, Lüftungsgittern und Lampen.
  Der kleine Affe an der rechten Wand (Suzanne aus Blender) hängt dort seit 2020 und bleibt genau so. Das Prefab ist
  `Prefabs/Hangar/2026/Hangar.prefab` mit `Building` und `Platform`, die Modelle liegen samt `.blend` in
  `Models/Hangar/2026/`.
  - **Farben kommen direkt aus PixPal** (`Textures/PixPal/2026/`): Jede Fläche zeigt mit ihrer UV-Map auf ein Feld der
    Palette, `ANIMO/Hangar` liest es pro Eckpunkt, auch das Leuchten der Lampen.
  - **Das Licht steckt im Mesh,** in der Vertexfarbe: wie offen eine Stelle ist (Rot), wie viel Licht der Lampen sie
    bekommt (Grün), gebrochene Kanten (Blau) und ein Zufall pro Platte (Alpha). Wer Kisten, Wände oder Lampen verschiebt,
    baut das Modell deshalb neu. Auch der weiche Schatten unter dem Schiff liegt so in der Plattform, dort, wo
    das Schiff steht.
  - **Die Lampen am Fenster spiegeln sich im Metall.** Wo das Fenster steht, weiß der Shader nur aus `_Window` am Material,
    in Weltkoordinaten. Wer den Hangar verschiebt, ändert sie mit.
  - **Den Schatten der Plattform auf dem Boden** zeichnet `ANIMO/SoftShadow`, ihr zweites Material. Er ragt 1 Einheit über
    ihren Rand und zählt bei der Fahrt mit (siehe „Shop“).
  - **Vorn stehen keine Kisten mehr** (seit v1.7.1, Moritz, 27.12.2026): Durch die zwei vorn links fuhr die Plattform auf 16:9
    und Tablets hindurch. Der Platz zwischen ihr und der Kamera bleibt deshalb frei.
  - **Gemessen** im Editor, im Wechsel mit dem alten: 9 statt 8 Draw Calls und mit dem ARISTOCRAT 37.000 statt 20.000
    Dreiecke. Pro Pixel 114 statt 92 Anweisungen, zwei Texturen wie bisher. Auf dem Handy ist noch nichts gemessen.
  - **Den von 2020** (`Hangar2.fbx` mit `HangarAlternative.mat`) zeigt der Classic Mode. Seine Quelle ist
    `Models/Hangar/Hangar.blend`: ohne ihren Solidify-Modifier, der erst 2021 dazukam, Punkt für Punkt dasselbe Gebäude.
  - **Neu bauen:** Die Skripte liegen mit einem Vergleichsbild in `Space-Escaper/Recordings/Hangar/`, den Ordner ignoriert
    Git, die Schritte stehen dort in `Scripts/Anleitung.md`.
- **Raumhafen** (neu in v1.7.0, auf Wunsch von Moritz von Claude gebaut, 26.12.2026): dieselbe Station wie 2020, am Original
  vermessen, mit gebrochenen Kanten und wenigen Fugen. Das Prefab ist `Prefabs/Spaceport/2026/Spaceport.prefab` (Skalierung 1
  statt 20), das Modell liegt samt `.blend` in `Models/Spaceport/2026/`. Seitdem zeigt das Spiel kein Modell, kein Material und
  keine Textur von 2020 mehr.
  - **Hangars im Ring** (Moritz: „mehrere Hangar eingänge“, sie „sollen schon so passen wie auch unsere hangar“): An jeder der
    vier Speichen sitzen drei, gebaut wie der echte im Kleinen, mit Lampenrahmen, rotem Fuß, Rippen, Kisten und Plattform. Die
    drei vorn sind offen, rechts steht ein FREETER und links ein VAGOR. Die anderen haben geschlossene Tore, man sieht sie höchstens
    von der Seite.
  - **Die Stadt** (Moritz: „so ein bisschen ne stadt“) sind die zehn Gebäude von 2020 mit beleuchteten Fenstern, dazwischen 25
    kleine Häuser, Brücken und Masten mit blinkenden Lampen.
  - **Die Energie** (Moritz: „so power source“) kommt aus der Kugel, die sechs Klauen halten. Lichtpulse laufen von dort durch
    Säule, Stadt und Speichen bis zu den Hangars und Ringen. Wie weit der Weg bis zu einer Stelle ist, steht im Mesh (dritte UV-Map,
    y), den Rest rechnet `ANIMO/Spaceport` aus der Zeit, ohne Skript. Die Kugel zeichnet `ANIMO/PowerCore`, den Schein darum
    `ANIMO/PowerGlow`.
  - **Keine Fensterbänder in den Ringen** (Moritz: „die schwarz gelben streifen [...] gefallen mir nicht so“). Auch das weiße
    Band der Säule ist jetzt eine einzige dunkle Scheibe, sonst ginge davor das „PER“ im Logo unter.
  - **Das Licht steckt im Mesh** wie beim Hangar, hier auch, wohin die Sonne scheint (dritte UV-Map, x). In den Hangars scheint sie
    überall hin wie im echten, sonst wären sie zu dunkel. Wer Häuser oder Hangars verschiebt, baut das Modell neu.
  - **Er krümmt sich nicht mit der Welt,** das geflogene Schiff schon. Der Landeplatz liegt deshalb so tief, dass die Füße ihn
    berühren (`bend` in `spaceport_mesh.py`). Die geparkten Schiffe haben `SpaceportShips.mat`, denselben Shader wie die Station.
  - **Fehlt einem Mesh eine UV-Map,** die der Shader liest, bekommt er unter D3D11 nicht 0, sondern seine letzte vorhandene. Die
    geparkten Schiffe leuchteten so gelb und türkis, bis `_SunEverywhere` an ihrem Material die dritte ersetzte.
  - **Gemessen** im Editor im Menü, im Wechsel mit dem alten: 12 statt 8 Draw Calls, im ganzen Bild 91.000 statt 184.000 Dreiecke
    und 125.000 statt 175.000 Eckpunkte. Pro Pixel 103 statt 92 Anweisungen und zwei Texturen statt einer. Auf dem Handy ist noch
    nichts gemessen.
  - **Der von 2020** (`NerousSpaceportLowPoly.fbx`) ist die Quelle für den des Classic Mode.
  - **Neu bauen:** Die Skripte liegen mit einem Vergleichsbild in `Space-Escaper/Recordings/Spaceport/`, den Ordner ignoriert Git,
    die Schritte stehen dort in `Scripts/Anleitung.md`.
- **ARISTOCRAT** (neu in v1.7.0, alle drei Skins, auf Wunsch von Moritz von Claude gebaut, 26.12.2026: „Ja dann leg los mit
  allen 3 skins für Aristocrat.“): dasselbe Schiff wie 2020, am Original vermessen, mit gebrochenen Kanten, echten Fugen,
  Lüftern und Fenstern. `Models/Ships/2026/Aristocrat.fbx` (samt `.blend`) hat fünf Meshes, die drei Skins, die Beine und den
  Schatten der Füße, die Prefabs liegen in `Prefabs/Ships/2026/`. Die Skins haben dieselbe Form und andere Felder von PixPal,
  nur Skin 3 hat eigene Streifen (8.586 bis 8.894 Dreiecke).
  - **Shader:** `ANIMO/Ship`, ein einziges Material (`Ship.mat`) für alle neuen Schiffe. Er ist der
    des Hangars mit Krümmung und liest aus PixPal auch den Glanz (`Attributes`): Lack glänzt kaum, Metall mehr, und Glas
    spiegelt den blauen Schein voraus. Er hat nur einen Pass, wie der der Münze.
  - **Das Licht des Triebwerks** steht im Grün der Vertexfarbe, genau 1 heißt Glut. Wie hell es brennt, setzt `EngineFlame` für
    alle Schiffe (`_EngineLight`). Im Menü, im Hangar und nach dem Crash ist es 0, dann glimmt die Glut nur (`_Embers`).
  - **Die Leiste hinter der Brücke** (Moritz: „ich hatte mir da mehr so eine leiste vorgestellt, ähnlich wie hier beim millenium
    falcon“): im Rumpf eine versenkte Glutfläche von Spitze zu Spitze mit feinen Rippen, dahinter `EngineBar.prefab`, ein kurzes
    Lichtband ohne Schweif. Es nutzt `ANIMO/EngineFlame`: `_GlowStraight` macht aus dem runden Schein ein Band, das sich mit dem
    Schiff neigt, und `_GlowAhead` lässt ihn nicht durch den Rumpf scheinen.
  - **Beine** (Moritz: „herausfahren/ausklappen kann wenn es gelandet ist“, „einfach relativ gerade runter“): Aus vier Schächten
    der Unterseite kommen vier Stützen gerade nach unten. Auf dem Landeplatz und im Hangar steht das Schiff darauf, beim Start
    fährt `LandingGear` sie in 0,5 s ein, dabei schließen die Füße die Schächte. Die sitzen dafür weiter außen als 2020, die
    vorderen dort, wo die Hangar-Kamera links und rechts vom Cockpit unter das Schiff sieht. Den weichen Schatten der Füße
    zeichnet `ANIMO/SoftShadow`, er ist beim Start sofort aus.
  - **Alle Füße enden 0,394 unter dem Drehpunkt,** so tief liegt der Landeplatz, das prüft `ShipCatalogTests`. Der Ständer im
    Hangar (`Environment/ShopShips`) steht seitdem so, dass sie die Plattform berühren: von der Kamera aus an derselben Stelle wie
    vorher, nur weiter weg und 1,26-mal so groß. Er ist um 1,5° gekippt und 0,17 zu hoch, denn Schiffe krümmen sich mit der
    Welt, der Hangar nicht.
  - **Linien schmaler als 0,018** zerfielen im Run in Striche. Seit v1.7.1 hält die Kantenglättung sie zusammen, dünner sollten
    sie trotzdem nicht werden: Ein schwaches Handy zeichnet die Welt nur mit 70 % der Auflösung.
  - **Gemessen** im Editor, im Run im Wechsel mit dem alten: rund 3 Draw Calls und 5.200 Dreiecke mehr, samt Leiste. Pro Pixel 99
    statt 40 Anweisungen und zwei Texturen statt einer, das Schiff füllt aber nur wenige Prozent des Bilds. Auf dem Handy ist noch
    nichts gemessen.
  - **Das von 2020** (`Prefabs/Ships/AristocratSkin1.prefab` usw. mit Modellen, Materialien und Paletten) zeigt der Classic Mode.
  - **Neu bauen:** Die Skripte liegen mit einem Vergleichsbild in `Space-Escaper/Recordings/Ships/`, den Ordner ignoriert Git, die
    Schritte stehen dort in `Scripts/Anleitung.md`. `hull.py` hat die Bausteine für alle Schiffe, `aristocrat_mesh.py`,
    `freeter_mesh.py`, `ftr500_mesh.py` und `vagor_mesh.py` die Maße und Teile je eines.
- **VAGOR** (neu in v1.7.0, alle drei Skins, auf Wunsch von Moritz von Claude gebaut wie der ARISTOCRAT, 26.12.2026: „Ja du kannst
  VAGOR als nächstes machen“): dasselbe Schiff wie 2020, am Original vermessen. `Models/Ships/2026/Vagor.fbx` (samt `.blend`) hat
  die drei Skins in derselben Form (10.058 Dreiecke), Beine und Schatten. Shader, Material, Glut und Beine sind die des ARISTOCRAT.
  - **Alle Skins sind gleich groß,** wie Skin 2 und 3 von 2020, der erste war damals etwas schmaler und länger. Das Schiff hängt
    0,1 höher über seinem Drehpunkt als 2020, so haben die Beine darunter Platz.
  - **Wenige Fugen, keine schwarzen** (Moritz: „etwas weniger schwarze fugen“): drei pro Flügel, eine um die Nase und eine um jedes
    Triebwerk, das Cockpit steht in zwei großen Platten. Jede ist ein dunkler Ton des Lacks daneben (`seam`, `seam2` und `seam3` in
    `vagor_mesh.py`) und so hell beleuchtet wie die Platten (`soft` in `hull.py`), sonst wäre sie im Hangar doch schwarz.
  - **Neu sind** Fugen, Stege in den Fenstern und Ringe mit Glut in den Düsen. Der Keil zwischen den Triebwerken ist rundum in der
    Farbe der Streifen, wie in der `.blend` von 2020. Im Spiel fehlten bis dahin seine Seiten, ihre Normalen zeigten nach innen.
  - **Farben im Spiel vergleichen, nicht in der Palette:** Das blaue Umgebungslicht verschiebt sie, vor allem Blau. Das Feld für
    die Flügel (`#14719f`) ist deshalb nach Bildern aus dem Spiel gewählt.
  - **Gemessen** im Editor, im Run im Wechsel mit dem alten: 1 Draw Call mehr, dafür 40.000 Dreiecke und 74.000 Eckpunkte weniger.
    Auf dem Handy ist noch nichts gemessen.
  - **Den alten gibt es nicht mehr,** auch nicht im Classic Mode: Er kam erst mit v1.3.0 (siehe „Bekannte Altlasten“).
- **FREETER** (neu in v1.7.0, alle drei Skins, auf Wunsch von Moritz von Claude gebaut wie die anderen beiden, 26.12.2026: „Dann
  mach mal den Freeter“): dasselbe Schiff wie 2020, am Original vermessen. `Models/Ships/2026/Freeter.fbx` (samt `.blend`) hat die
  drei Skins in derselben Form (7.119 Dreiecke), Beine und Schatten. Shader, Material und Glut sind die des ARISTOCRAT.
  - **Fugen nur zwischen großen Teilen** (Moritz: „mach ncith so viele schwarze streifen da rein“, danach „wie eben auch große teile
    an ei nschiff gebaut werden würden“): eine auf jeder Seite des glatten, runden Rings, wo eine Facette der Kuppel ihn trifft, und
    zwei an jeder Zinke. Sie sind schwarz wie beim ARISTOCRAT (Moritz: „damit es mehr oder weniger einheitlich ist“). Die Kuppel
    zeigt ihre Flächen über gebrochene Kanten, und die grauen Felder liegen tiefer.
  - **Eine einzige Scheibe** läuft ohne Pfosten um die ganze Kanzel (Moritz: „einfach ein große scheibe“, „die ganze breite“).
  - **Beine:** vorn zwei dünne dicht beieinander aus den zwei Kästen unter dem Cockpit, hinten zwei kräftige aus den dunklen
    Pyramiden der Unterseite. Die Stellen hat Moritz gewählt, die Teile gab es 2020 schon. Das Schiff hängt dafür 0,17 höher über
    seinem Drehpunkt.
  - **Zwei breite, offene Düsen,** dahinter ein Band aus Feuer statt einer runden Flamme (siehe „Antriebsflammen“ unter „Shop“).
  - **Schwarzer Lack** bekommt in der Vertexfarbe nur 30 % Licht (`matt` in `hull.py`), sonst machte der Glanz der Sonne die
    Streifen von Skin 3 im Hangar grau.
  - **Gemessen** im Editor, im Run im Wechsel mit dem alten: rund 1 Draw Call, 3.000 Dreiecke und 2.000 Eckpunkte mehr. Auf dem
    Handy ist noch nichts gemessen.
  - **Der von 2020** (`Prefabs/Ships/FreeterSkin1.prefab` usw. mit Modell, Materialien und Paletten) zeigt der Classic Mode.
- **FTR 500** (neu in v1.7.1, auf Wunsch von Moritz von Claude gebaut, 26.12.2026: „wie eine andere variante des freeters“): die
  vierte und letzte Familie im Hangar, nach den ersten beiden Skizzen des FREETER, eine von oben, eine von unten. So heißt er überall
  (Moritz: „Ich würde ihn einfach als "FTR 500" nennen“), auch auf seinen Armen. `Models/Ships/2026/Ftr500.fbx` (samt `.blend`) hat
  die drei Skins in derselben Form (6.118 Dreiecke), Beine und Schatten. Shader, Material und Glut sind die des ARISTOCRAT.
  - **Aus den Skizzen** kommen der Umriss und jede Linie: die beiden Arme mit „FTR“ und „500“, die doppelten Streifen, das V mit den
    zwei kleinen Düsen, die halbe Kuppel am Heck und unten das Kreuz mit den runden Luken. Neu sind Höhen und Farben und was die Teile
    sind: Das runde Viereck hinter der Kanzel ist der Deckel des Reaktors, hinter seinem Gitter glüht es.
  - **Die Schrift** ist die der Skizze (Moritz: „könnten noch mehr angepasst sein an so wie es in meiner skizze damals war“): breite
    Buchstaben aus dünnen Strichen, der obere Balken des F schwebt, dem R fehlt der linke Strich, und die Nullen sind bauchig.
  - **2,70 breit und 0,86 hoch:** Der erste Entwurf war 3,00 breit wie in der Skizze und nur 0,59 hoch, der flachste von allen, und
    wirkte dadurch auch zu breit (Moritz: „relativ flach“, „nicht etwas zu breit?“). Jetzt laufen die Arme als dicke Balken bis zum
    Heck, dazwischen steht das Deck höher und davor die Kanzel, und er ist 10 % schmaler (`WIDE` in `ftr500_mesh.py`).
  - **Aus der Kanzel sieht man nach vorn** (Moritz: „das sollte schon gegeben sein“): eine einzige Scheibe vom Dach bis ganz nach
    vorn, darunter nur ein flaches Kinn.
  - **Drei Beine,** vorn eins unter der Kanzel, hinten zwei aus den runden Luken. Das vordere steht so weit vorn, dass man im Hangar
    seinen Fuß sieht.
  - **Eine große Flamme und zwei kleine,** die an den kleinen Düsen ohne Schweif (siehe „Antriebsflammen“ unter „Shop“).
  - **Gemessen** im Editor, im Run im Wechsel mit dem FREETER: 2,5 Draw Calls und rund 300 Dreiecke mehr. Auf dem Handy ist noch
    nichts gemessen.
- **Drehen ohne Animator** (seit v1.4.12): Asteroiden und Münzen tragen einen
  `Spinner` mit Grad pro Sekunde um die x-, y- und z-Achse ihres Parents, und
  `Systems/SpinManager` dreht alle in einem einzigen `Update`. Mehrere Achsen lassen
  einen Asteroiden taumeln. Bis v1.4.11 drehte jedes Objekt ein eigener Animator auf
  „Always Animate“, rund 185 gleichzeitig, mit Kurven aus Blender, die in jedem
  Durchlauf bis zum Stillstand abbremsten und wieder anliefen. Jetzt drehen sie
  gleichmäßig (Entscheidung Oktober 2026): jeder Asteroid um dieselben Achsen wie sein
  alter Clip und mit dessen mittlerem Tempo, die Münze mit 100°/s um die Senkrechte, so
  schnell, wie man sie vorher beim Einsammeln sah. `Asteroid005`, `006`, `007`, `017`
  und `025` drehen sich nicht, wie schon vorher. Eingesammelt schrumpft die Münze in
  0,1 s auf null (`Coin`, siehe „Münzstaub“). Ein neues drehendes Objekt bekommt einen `Spinner`,
  keinen Animator.
- **Was der Animator in jedem Frame überschrieb, steht jetzt im Prefab:** die
  Startdrehung von `Asteroid001` (-90° um x, seit v1.7.0 steckt sie in seinem neuen Modell) und die
  Skalierung 1 statt 1,1 des alten Modells in `Asteroid021`. In `AsteroidField004` und `005` saßen drei Modelle
  versetzt zu ihrer Wurzel, im Spiel war das nie zu sehen, die Verschiebung ist weg. Geprüft in v1.4.12: Alle
  564 Renderer in Chunks und Feldern standen beim Spawnen an derselben Stelle, gleich groß und höchstens 0,7°
  anders gedreht. Elf stehende `Asteroid001` in den Feldern (ohne `Spinner` und Collider) hatten die
  Startdrehung nie, sie stehen seit dem neuen Modell um 90° anders.
- **Kein Collider dreht sich** (seit v1.7.0, das prüft `ChunkTests`): Bei Asteroiden und Münzen sitzt die Kugel an
  der Wurzel, der `Spinner` am Modell darunter. Bis dahin drehten die Kugeln mit, und die Physik zog ihre Pose in jedem
  Frame nach, obwohl sich eine Kugel um ihren Drehpunkt dabei nicht ändert. Still sparen die 16, die im Mittel da
  sind, im Editor 3 bis 4 % der Arbeit pro Frame (zwei Läufe, 0,79 statt 0,82 ms).
- **Was das Drehen kostet,** gemessen im Editor in v1.4.12 im Hauptmenü: mit den Animatoren 0,28 ms Animation pro
  Frame, ohne sie 0,065 ms (es blieb der Puls von „Tap to Start“), dafür 0,07 ms für den `SpinManager` mit 184
  Spinnern.
- **Die Reihenfolge im UI ist die Zeichenreihenfolge:** Spätere Geschwister
  liegen oben. Zwischen den Screens zählt sie seit v1.5.5 wieder, während eines Übergangs sind
  zwei an (siehe „Übergänge“ unter „UI“): Ein Screen, der über einen anderen fährt, liegt nach
  ihm, und beim Überblenden liegt der spätere oben. Die Blende sortiert über ihre eigene Sortierung
  vor allen.
  Innerhalb eines Screens gilt die Reihenfolge weiter.
- **Code hängt kaum an der Hierarchie:** Skripte finden einander über
  Inspector-Referenzen, `FindAnyObjectByType` und den Tag `Player`, nicht über
  Pfade. Ausnahmen sind die Reihenfolge der Kinder im `SkinButtonContainer`, eins
  pro Familie (siehe „Shop“), und Clips, die über einen Pfad animieren (siehe
  „Benennung von Dateien und Objekten“).
- **Tags:** `Player` (Schiff), `Obstacle` (Crash) und `MainCamera` (Unity-Standard)
  werden gebraucht, `Coin` steht an der Münze, das Spiel liest es nicht, nur
  `ChunkTests` prüft es. `Pause`, `Shop`, `TileManager`, `Audio` und `Shootable`
  las kein Code, sie sind seit v1.4.5 entfernt, ebenso das deaktivierte
  `SkinChange` an der `ShopCamera` und ein ungenutzter `CharacterController` am
  `TileManager`.
- **Hindernisse auf der Strecke:** `PlayerMotor` crasht nur an Collidern mit Tag
  `Obstacle`. Ein fester Collider ohne das Tag hält das Schiff bloß auf, es hängt
  dann fest, und der Score läuft weiter. So war es bis v1.4.8 an `Asteroid017` in
  Chunk023, Chunk027 und Chunk029. In den Asteroiden-Prefabs (`Prefabs/Asteroids/`)
  steht `Obstacle` an der Wurzel und am Modell darunter: Die runden haben ihre Kugel seit
  v1.7.0 an der Wurzel, die großen ihre Boxen und Kapseln am Modell. Der große Felsbogen
  `Asteroid023` (Chunk022, Chunk027) hat bewusst keinen Collider: Er lässt alle drei
  Spuren frei, das Schiff fliegt hindurch. Nach jedem neuen oder getauschten
  Hindernis (etwa im Remaster, v1.7.0) `ChunkTests` laufen lassen.
- **Maße, die zusammenpassen müssen** (gemessen in v1.7.0): Die Spuren liegen 3,5
  auseinander. Das Schiff trifft mit einer Kugel vom Radius 0,255 an seinem Drehpunkt, die
  Asteroiden mit einer vom Radius 2,89 (nur `Asteroid021` hat 2,63), die Münzen mit 2,1. Es
  crasht also 3,1 Einheiten vor der Mitte eines Asteroiden, die Nase der Schiffe (1,5 bis 2,4
  vor dem Drehpunkt) steckt dann meist schon in ihm. `Playership/Ship` ist um 180° gedreht und
  auf 0,085 skaliert, die Modelle haben ihre Nase deshalb bei -z (in Blender bei +y), und eines
  in echter Größe braucht in der Wurzel seines Prefabs Skalierung 11,76.
- **Tags nie bei offenem Editor aus der Mitte der Liste löschen.** In Dateien
  stehen Tags als Text, im Speicher als Nummer nach ihrer Position in der Liste.
  Als in v1.4.5 `Shootable` vorne wegfiel, rutschten `Coin` und `Obstacle` im
  laufenden Editor eine Stelle nach vorn: Asteroiden hießen „Undefined“, Münzen
  „Obstacle“, und im Play Mode tötete kein Asteroid mehr. Auf der Platte blieb
  alles richtig. Danach also alle Prefabs neu importieren (`ImportAsset` mit
  `ForceUpdate`) oder Unity neu starten, und vorher nichts speichern.
  Auch im Spieltest prüfen, ob das Schiff noch crasht.

## Benennung von Dateien und Objekten

Seit v1.4.5 heißen alle eigenen Dateien, Ordner und Objekte in Szene und Prefabs
einheitlich: **PascalCase, Englisch, ohne Leerzeichen und Sonderzeichen.**
Fremd-Pakete (`TextMesh Pro/`, `Effects/EffectExamples/`) bleiben, wie sie
geliefert wurden.

- **Nummern in Serien dreistellig** (`Asteroid001`, `Chunk000`,
  `AsteroidField007`), Varianten einstellig (`AristocratSkin2`). Schiffsfamilien
  ausgeschrieben, keine Kürzel wie ACT oder VGR. Nur der FTR 500 (`Ftr500`) heißt wirklich so. Eine Kopie im Project-Fenster
  bekommt seit v1.4.12 die nächste freie Nummer ohne Leerzeichen (Project Settings >
  Editor, „Space Before Number in Asset Names“ aus): aus `Asteroid001.prefab` wird
  `Asteroid026.prefab`, aus `Coin.prefab` `Coin1.prefab`. Bis dahin hieß sie
  `Asteroid001 1.prefab`.
- **Animationsclips** heißen `Ziel_Zustand` (bis v1.5.1 `TapToStart_Pulse`),
  das ist der einzige erlaubte Unterstrich. Texturen enden auf `Color`
  (`Asteroid001Color.png`).
- **Ungenutzte Doppelgänger** einer benutzten Datei tragen `Unused` am Ende, damit sie beim
  Aufräumen auffallen (derzeit gibt es keine).
- **Sprachdateien heißen nach ihrem Sprach-Tag** (`en.json`, `de.json`, seit v1.6.0), wie
  Übersetzungswerkzeuge es erwarten, ihre `LanguageData` nach der Sprache (`English`, `German`).
- **Szene-Objekte nach ihrer Rolle:** `…Button`, `…Text`, `…Icon`, `Title`; die
  Grafik eines Buttons heißt `Image`. Kopien-Endungen wie `(1)` kommen weg
  (`Coin`, `Asteroid012`), Namen dürfen unter Geschwistern doppelt vorkommen.

Beim Umbenennen:

- **Dateien nur über Unity verschieben** (`AssetDatabase.MoveAsset`), nie im
  Explorer: So bleiben GUID und `.meta` erhalten, und keine Referenz bricht. Unity
  importiert Modelle dabei neu, bei vielen `.blend`-Dateien dauert das Minuten.
  Die CLI bricht einen Aufruf nach seiner Zeitgrenze ab (`--timeout`, bei
  `script eval` 30 s), die Arbeit läuft aber weiter. Danach warten, bis
  `script eval` wieder antwortet, und das Ergebnis selbst prüfen.
- **Nur Groß-/Kleinschreibung ändern** geht unter Windows in Unity nur über einen
  Zwischennamen und in Git nur per `git mv`. Sonst behält der Index den alten
  Namen, weil `core.ignorecase` an ist.
- **Texturen neben `.blend`-Quellen:** Blender verlinkt sie relativ über den
  Dateinamen. Nach dem Umbenennen die Links per Blender im Hintergrund
  nachziehen (`blender.exe -b --python …`, Blender liegt über Steam), sonst fehlen
  sie beim nächsten Öffnen. So in v1.4.5 bei 35 Dateien gemacht.
- **Objekte, die eine Animation über ihren Pfad ansteuert:** Ein Clip speichert den
  Pfad und einen Hash davon, ein Umbenennen bricht die Animation still. Mit
  `AnimationUtility` umhängen, nicht per Text. In der Szene animieren seit v1.4.10
  alle Clips ihr eigenes Objekt, bis dahin steuerte `GameMenu_Show` auch
  `UI/GameMenu/CoinIcon` an.
- **Objekte in Prefabs per Text umbenennen** (`m_Name` der GameObjects, `value:`
  unter `propertyPath: m_Name`), aus demselben Grund wie unter „Code-Stil“. Ältere
  Prefabs liegen auf der Platte noch mit CRLF, Git normalisiert das beim Commit.
  Damit ein Prefab nicht versehentlich neu geschrieben wird, speichert der Prefab
  Mode seit v1.4.12 nicht mehr von selbst (Project Settings > Editor, „Allow Auto
  Save“ aus). Beim Verlassen fragt Unity, ob gespeichert werden soll.

## Versionen, PRs & Tags

Versionsnummern wie in der README (`vMAJOR.MINOR.PATCH`). Seit Oktober 2026 gilt:
**eine Version = ein PR von `develop` nach `main`, getaggt wird immer dessen
Merge-Commit.** Auf `main` stehen damit nur fertige Versionen, und jede Version hat
genau eine Tag-Stelle. Ablauf:

1. Auf `develop` fertig machen: README-Abschnitt, Versionszeile und `bundleVersion`
   hochziehen, dann der Versions-Commit (z. B. `fix: v1.4.3 …`). Eine Version darf
   auch aus mehreren Commits bestehen, einer pro README-Punkt (so bei v1.4.3).
   Ab v1.4.5 steht die Version dann schon während der Arbeit in der README, mit
   Checkboxen und ohne Datum, und jeder Commit hakt seinen Punkt ab. Der letzte
   macht daraus den fertigen Abschnitt mit Datum und Emoji-Punkten und zieht
   Versionszeile und `bundleVersion` hoch.
2. PR `develop` → `main` mit Titel `v1.4.3 | <Titel aus der README>`, Beschreibung =
   README-Abschnitt plus „Tagged as `v1.4.3` on the merge commit of this PR.“
   Labels: `release` plus die passenden Typen (`bug`, `enhancement`, `refactoring`,
   `unity upgrade`).
3. Mergen mit **„Create a merge commit“**, nicht Squash oder Rebase - sonst entstehen
   auf `main` andere Commits als auf `develop`, und die Branches laufen auseinander.
4. Den Merge-Commit annotiert taggen (`git tag -a`), mit dem Commit-Datum als
   Tag-Datum (`GIT_COMMITTER_DATE`) und den README-Punkten als Beschreibung. Dann den
   Tag pushen, Tags gehen nicht automatisch mit.
5. GitHub-Release zum Tag anlegen: Titel wie der PR, Text = Datum · PR-Nummer und die
   README-Punkte, als „Latest“ markieren. Erst, wenn der annotierte Tag remote liegt
   (`git ls-remote origin 'refs/tags/vX.Y.Z^{}'`): Fehlt er, legt GitHub beim Release
   selbst einen einfachen Tag auf `main` an. So passiert bei v1.4.3, als der Tag-Push
   an einem „Internal Server Error“ von GitHub scheiterte; der Tag wurde danach per
   `--force-with-lease` durch den annotierten ersetzt. Solche 500er beim Push
   verschwinden meist, wenn man die Refs einzeln erneut pusht.
6. `develop` und `test` per Fast-Forward auf `main` ziehen und pushen, damit alle
   Branches auf demselben Stand sind.

Keine PRs ohne eigene Version nach `main` (wie früher #1 und #4). Liegen auf
`develop` schon Commits einer späteren Version, bekommt die ältere einen kurzlebigen
Branch `release/vX.Y.Z` auf ihrem Versions-Commit als PR-Quelle (so bei v1.4.1, #6).
Das README-Datum ist die Fertigstellung, das Tag-Datum der Merge - deshalb trägt
v1.4.0 im Tag den 05.10. statt des 10.09.

Stand (Oktober 2026 rückwirkend gesetzt, alte PR-Titel aufs Schema gebracht):
v1.3.0 auf dem Import des Stands von 2021 (`c49e85f`), mit dem das Repo beginnt;
v1.3.1, v1.3.2, v1.4.0, v1.4.1 und v1.4.2 auf den Merges der PRs #2, #3, #5, #6
und #7. Zu allen sechs Tags gibt es ein GitHub-Release, alle PRs tragen Labels, und
`main`, `develop` und `test` stehen auf demselben Commit. v1.0.0 bis v1.2.0 (2020)
liegen vor dem Repo und haben keinen Tag. Ab v1.4.3 läuft jede Version gleich nach
diesem Ablauf. Der Android-`versionCode` bleibt bis zum neuen Store-Eintrag (v2.0)
bei 8.

## Unity-Besonderheiten in diesem Repo

- **Git LFS ist aktiv** (siehe `.gitattributes`), seit September 2026 aber **nur noch
  für echte Binärdateien** (Texturen, Audio, Meshes, Libraries). Unity-YAML wie
  `.unity`, `.prefab`, `.asset`, `.mat`, `.anim`, `.controller` liegt als Text im Repo
  und ist damit diffbar - das Projekt nutzt Force Text serialization.
  Diese Formate stehen bewusst auf `merge=binary`: Git würde bei einem Merge-Konflikt
  zeilenweise mischen und dabei kaputtes YAML erzeugen. Ein Konflikt soll deshalb
  hart fehlschlagen. Neue Textformate gehören **nicht** in LFS.
- **`.meta`-Dateien immer mit committen.** Nach einem Unity-Upgrade ändern sich massenhaft
  `.meta`-Dateien (serializedVersion-Bumps) - das ist normal und gehört in einen eigenen
  Upgrade-Commit, nicht vermischt mit inhaltlichen Änderungen.
- **Blender: die `.blend` ins Repo, ihre Sicherungen nicht.** Die `.blend` ist die
  Quelle zum Weiterarbeiten und liegt in LFS. Blender legt beim Speichern den
  vorherigen Stand als `.blend1` daneben (bei mehr „Save Versions“ auch `.blend2`
  usw.) und schreibt zuerst in eine `.blend@`, die nur nach einem abgebrochenen
  Speichern liegen bleibt. Git ignoriert beides samt der `.meta`, die Unity dafür
  anlegt (seit Oktober 2026). Eine `.meta` gehört nur zusammen mit ihrer Datei ins
  Repo, sonst löscht Unity sie nach einem Clone mit einer Warnung. Die LFS-Regel
  erfasst nur `*.blend`: `NEROUS SPACEPORT.blend1` (6,8 MB) lag von September 2025
  bis Januar 2026 als normale Datei im Repo und steckt bis heute im Verlauf. Eigene
  Regeln stehen am Ende der `.gitignore` unter `### Space Escaper ###`, der Teil
  darüber ist generiert.
- **Das Spiel nutzt die `.fbx`-Exporte, nicht die `.blend`.** Bis v1.6.0 war von den 38
  `.blend` eine direkt eingebunden, `Asteroid001Animated.blend`, seit dem neuen `Asteroid001`
  keine mehr. Eine Änderung kommt erst mit einem neuen FBX-Export ins Spiel. Drehungen
  kommen so an: Blender-x wird Unity-x, Blender-y wird Unity-z, Blender-z wird
  Unity -y, angewendet in Blenders Reihenfolge x, y, z (in v1.4.12 an den
  Asteroiden-Clips nachgemessen, auf 0,4° genau).
- **Die `.blend` der neuen Modelle zeigen den Look des Spiels** (seit v1.7.0, Wunsch Moritz,
  25.12.2026): `Coin`, `Explosion`, `EngineFlame`, `EngineBar`, `EngineBand`, `Hangar`, `Platform`, `Spaceport`,
  `Aristocrat`, `Freeter`, `Ftr500`, `Vagor` und die 25 Asteroiden in ihren
  `2026/`-Ordnern öffnen sich in Material Preview und sehen dort fast aus wie im Spiel. Jedes Material ist der
  Shader des Spiels als ein Node mit denselben Reglern, Rauschen, Matcap und Palette liegen in der Datei.
  - Regler in Blender ändern nur das Bild dort. Ins Spiel kommen Werte über das Material in Unity.
  - `GlowPreview` (Münze, Flamme) ist der Schein für die Ansicht, nicht auswählbar und nie im Export.
  - **Nach einem Neubau per Skript** und nach jeder Änderung an Shader, Material oder Licht
    `bash Space-Escaper/Recordings/Blender/Scripts/blend.sh <Datei.blend>` laufen lassen, sonst ist
    die Datei grau oder zeigt den alten Stand. Den Ordner ignoriert Git, die Anleitung liegt darin.
    Farben und Regler liest es aus dem Projekt, nur das Licht der Szene steht fest oben in
    `game_look.py`. Neue Werte dafür gibt `sky_values.cs` daneben im offenen Editor aus.
    Das Skript ersetzt alle Materialien der Datei und lehnt deshalb jede ab, die andere als diese hat,
    etwa die Originale.
- **FBX-Export aus Blender** (nachgemessen in v1.7.0): „Selected Objects“ an, Object Types
  nur „Mesh“, „Apply Transform“ an, „Bake Animation“ aus, sonst Standard (-Z Forward, Y Up).
  So sind alle 38 alten FBX exportiert, und mit Blender 5.3.1 kamen FREETER, VAGOR und
  Raumhafen Punkt für Punkt gleich an, offene Modifier wendet der Export an. Aus Blender
  (x, y, z) wird in Unity (-x, z, -y), 1 m ist 1 Einheit, die Wurzel hat Drehung 0 und
  Skalierung 1. Ohne „Apply Transform“ hat sie 270° um x und Skalierung 100, und ohne Strg+A
  > All Transforms vorher kommen Drehung, Größe und Position des Objekts mit. Per Skript geht
  es mit `blender.exe -b --factory-startup --python …` und `bpy.ops.export_scene.fbx`
  (`use_selection`, `object_types={"MESH"}`, `bake_space_transform=True`, `bake_anim=False`).
  Die alte `Aristocrat.blend` ist seit ihrem Export um 180° gedreht.
- **Stil neuer 3D-Objekte: „SpaceEscaper Midpoly“** (Moritz, 24.12.2026: „Ich finde die
  Midpoly richtung sehr gut“). Die Originale werden verbessert und nur minimal geändert:
  Umriss, Teile und Farben bleiben, Schiffe sehen im Prinzip genauso aus, jeder Asteroid
  behält seine eigene Form. Harte Kanten sind schmal gebrochen (siehe unten), Rundes hat 16
  bis 24 Ecken, Fugen, Lüfter und Fenster sind echte Flächen, Felsen haben kleine Facetten (die
  großen Hindernisse größere) und runde Dellen, die Farben kommen aus der PixPal-Palette. Vorlage
  ist der ARISTOCRAT. Lieber wenige große Formen als viele kleine: ein großes Fenster statt mehrerer, und kein Netz aus dunklen
  Linien (Moritz am FREETER, 26.12.2026). Ein Schiff braucht eine klar erkennbare Kanzel, aus der man nach vorn sieht, und drei
  Farbschemata, neue passen im Look zu den anderen, sind nicht zu flach und halten sich auch bei der Schrift an die Skizze (Moritz am
  FTR 500, 26. und 27.12.2026). Fugen sitzen nur dort, wo große
  Teile aneinanderstoßen, und sind schwarz, am VAGOR in einem dunklen Ton des Lacks. So sind im Spiel die Münze, ihr Staub, die Explosion,
  alle Asteroiden, der Hangar, der Raumhafen, alle vier Schiffe (siehe „Aufbau der Szene“) und die Antriebsflammen (siehe
  „Shop“). Alle außer den Flammen sind dazu halb realistisch gezeichnet, auch die Asteroiden (Moritz, 25.12.2026, zum ersten:
  „finde asteroid001 den neuen gut“).
- **Schmal gebrochene Kanten überstehen den Export** (geprüft in v1.7.0 in Blender, hinaus und
  wieder herein, und in Unity an der Münze: Ihre eigenen Normalen, die Vertexfarbe und die zweite
  UV-Map kamen an): Shade Smooth und ein Bevel-Modifier mit 1 Segment und
  „Harden Normals“ halten große Flächen ganz flach und runden nur die Kante. Shade Smooth allein
  kippt die Normalen auf ihnen um bis zu 29°. Unity nimmt bei allen Modellen die Normalen aus
  der Datei (Normals: Import).
- **Vor dem Export aufräumen** (geprüft in v1.7.0 an den drei Schiffen und dem Raumhafen):
  Kaputte Flächen wirft Unity beim Import weg und warnt „self-intersecting and has been
  discarded“. Keine Warnung kam mehr, nachdem Merge by Distance doppelte Punkte
  zusammengelegt hatte und Flächen mit mehr als vier Ecken in Dreiecke geteilt waren (nur
  für den Export, `mesh.select_face_by_sides` und `mesh.quads_convert_to_tris`). In manchen
  alten `.blend` steht dazu ein Solidify-Modifier auf Dicke 0, etwa in `Hangar.blend` und
  `AristocratSkin2.blend`. Er verdoppelt jede Fläche, am Hangar 12.400 statt 6.158 Dreiecke.
- **Maße für neue Modelle** (aus dem Plan von v1.7.0, 1 m in Blender ist 1 Einheit):
  - **Schiff:** Nase nach +Y, rund 3 breit und 0,7 bis 1 hoch, bis 10.000 Dreiecke. Der Drehpunkt sitzt in der
    Mitte, auch in der Höhe, denn um ihn rollt es: Nase 1,7 bis 2,4 davor, Heck höchstens 2,9 dahinter,
    Unterseite höchstens 0,39 darunter, dort liegt der Landeplatz. Die Unterseite gehört dazu, bei der
    Rolle sieht man sie. Skins sind dieselbe Form mit anderen Feldern der Palette (`AristocratSkin1` bis
    `3`), Beine ein eigenes Objekt (siehe „ARISTOCRAT“ unter „Aufbau der Szene“).
  - **Runder Asteroid:** 3 bis 3,8 lang, kein Punkt weiter als 1,9 vom Drehpunkt in seiner Mitte, 300 bis
    1.000 Dreiecke. Ist er kleiner, explodiert ein kurzes Schiff, bevor es ihn berührt, ist er größer, ragt
    er ins Schiff auf der Spur daneben.
  - **Großes Hindernis:** Löcher mindestens 4,6 breit und 3,5 hoch, so eng sind die engsten heute
    (`Asteroid025` und `006`). Soll die Kamera mit hindurch, braucht sie 8 über dem Schiff auch Platz. In
    Flugrichtung mindestens alle 10 eine Kante, denn die Welt krümmt sich nur an den Eckpunkten. Bis 2.000
    Dreiecke, ein Tunnel bis 6.000.
  - **Farben:** jede Fläche mitten in ihrem Feld von PixPal, dann braucht das Modell keine eigene Textur.
    Eine eigene ist quadratisch, ohne Transparenz, 512 für Farbfelder, und die UVs halten 1,5 % ihrer
    Breite Abstand vom Rand eines Felds.
  - **Ändert Moritz eine `.blend` in `2026/` selbst,** überschreiben die Skripte in `Recordings/` das beim
    nächsten Neubau. Dann vorher dort nachziehen.
- Assets, die nicht in einer Szene oder einem Prefab referenziert sind, landen nicht im
  Build - Aufräumen in `Assets/` ist also Repo-Hygiene, keine Build-Größen-Optimierung.
- **Assembly Definitions** (seit v1.4.7): Alle Skripte liegen in der Assembly
  `SpaceEscaper` (`Scripts/SpaceEscaper.asmdef`) statt in `Assembly-CSharp`, die
  Tests in `SpaceEscaper.Tests.EditMode` (seit v1.4.11 mit `UnityEngine.UI` in den
  References, für `SceneTests`, seit v1.5.1 auch mit `Unity.TextMeshPro`, für
  `LayoutTests`) und seit v1.4.11 `SpaceEscaper.Tests.PlayMode` (seit v1.5.3 mit
  `Unity.TextMeshPro`, für die Texte der Karte und der Medaille). Die
  PlayMode-Assembly gilt für alle Plattformen, nur dann führt der Test Runner sie
  unter PlayMode. Das Test-Menü liegt seit v1.4.11 in `SpaceEscaper.Editor`
  (`Editor/`, nur für den Editor). `Scripts/AssemblyInfo.cs` öffnet ihm und den
  PlayMode-Tests `internal` (`InternalsVisibleTo`), derzeit für
  `SaveSystem.LoadFrom` und `SaveSystem.Delete`, den PlayMode-Tests seit v1.4.13
  auch für `FloatingOrigin.Distance`, `TileManager.Tiles` und
  `TileManager.NextSpawnZ`, seit v1.5.0 für die Buttons der Screens
  (`MainMenuScreen.StartButton` usw.), seit v1.5.3 für Einträge, Karte, Medaille und Popup der
  Achievements, seit v1.5.4 für die Karten der Farbschemata, die Zeile der Settings und den
  Button unter dem Schiff im Hangar, seit v1.5.5 für `ScreenManager.IsChanging`, die Blende und
  das Sheet der Pause, Plattform, Ständer und Kamera des Hangars, den Pfeil, das gezeigte Schiff,
  den Schalter „Classic Mode“ und den Knopf eines Schalters, seit v1.6.0 für die Buttons der Sprachen und
  ihre Platten, seit v1.7.0 für den Wisch-Hinweis, `GameMenuScreen.ResetStaticState`, `PlayerMotor.ChangeLane`, den
  Regler der Effekte, `AudioSystem.NewSounds` und `EffectPlayed`, `EngineFlame.Fire`, den Schalter der Vibration,
  `Vibration.Vibrated` und die Beine samt Schatten (`LandingGear`), seit v1.7.1 für `SkyPicture.IsShown` und
  `AdaptiveResolution.Scale`, seit v1.7.2 für die beiden Grenzen in `ClassicTile`. Seit v1.5.1 öffnet sie auch den
  EditMode-Tests `internal`, für `SafeArea.Fit`, seit v1.5.3 für `DeathMenuScreen.ShowUnlocked` und
  `GameMenuScreen.ShowAchievement`, seit v1.5.5 für `Easing.CubicBezier`, `SwayEffect.GetOffset`,
  `ScreenManager.GetAlphaBelow` und `DragThreshold.GetPixels`, seit v1.6.0 für `LanguageManager.Show` und `Reload`,
  seit v1.7.0 für `EngineFlame.Fire` und `Streak`, seit v1.7.1 für `FrameRate.GetTarget` und `GetWish`, und `SceneTests` liest dort das
  Sheet der Pause (`ScreenManager.PauseSheet`). Test-Assemblies kommen an
  `Assembly-CSharp` nicht heran. Neue Skripte in `Scripts/` landen von selbst in
  `SpaceEscaper`. **Nutzt ein Skript ein weiteres Paket**, gehört dessen Assembly in
  die References der `SpaceEscaper.asmdef`, sonst findet der Compiler es nicht.
  Derzeit stehen dort `Unity.InputSystem`, `Unity.RenderPipelines.Core.Runtime` (für
  `TestPanel`), `Unity.RenderPipelines.Universal.Runtime` (seit v1.7.1, für
  `AdaptiveResolution`), `Unity.TextMeshPro` (seit v1.5.1, für die Texte der Screens) und
  `UnityEngine.UI`. Szene
  und Prefabs finden ihre Skripte über deren GUID, der Umzug
  hat nichts gebrochen (geprüft: kein fehlendes Skript, alle 34 OnClick-Aufrufe
  finden ihre Methode).
- **VS Code** (seit v1.4.11): Das Paket „Visual Studio Editor“
  (`com.unity.ide.visualstudio`, 2.0.31) hängt VS Code an Unity. Es fehlte vom
  Unity-6-Update am 17.01.2026 bis v1.4.10, so lange kannte VS Code die
  Unity-Typen nicht.
  - Unity schreibt nach Änderungen an Skripten oder Assemblies
    `Space-Escaper.slnx` und je Assembly ein `.csproj` (`SpaceEscaper`,
    `SpaceEscaper.Editor`, `SpaceEscaper.Tests.EditMode`,
    `SpaceEscaper.Tests.PlayMode`) nach `Space-Escaper/`. Alle sind erzeugt und von
    Git ignoriert. Von Hand neu schreiben: Preferences > External Tools >
    Regenerate project files. Bis v1.4.10 lag eine alte `.slnx` im Repo, die nur
    ein `Assembly-CSharp.csproj` nannte.
  - In VS Code braucht es die Unity-Erweiterung (`visualstudiotoolsforunity.vstuc`,
    empfohlen in `.vscode/extensions.json`), sie bringt C# Dev Kit mit.
    `dotnet.preferCSharpExtension` darf nicht auf `true` stehen, das schaltet
    C# Dev Kit ab. Bis v1.4.10 stand es so in `.vscode/settings.json`.
  - VS Code im Unity-Projektordner `Space-Escaper/` öffnen, so macht es Unity beim
    Doppelklick auf ein Skript oder über Assets > Open C# Project. Nur dort gelten
    `.vscode/settings.json` und „Attach to Unity“ (F5) aus `.vscode/launch.json`.
  - Prüfen ohne VS Code: `dotnet build Space-Escaper.slnx` in `Space-Escaper/`
    (.NET-SDK 10) baut alle vier Assemblies mit den Unity-Analyzern, die Ausgabe
    landet in `Temp/`. Stand v1.4.11: keine Fehler, keine Warnungen.
  - Die Analyzer liegen im Ordner der VS-Code-Erweiterung, ihr Pfad enthält deren
    Version. Nach einem Update der Erweiterung stimmt er erst wieder, wenn Unity die
    Projektdateien neu schreibt.
- **Unity-CLI:** Sie steuert den laufenden Editor über das Paket `com.unity.pipeline` im
  Manifest, seit v1.7.0 in Version 1.2.0. Meldet die CLI, dass das Paket veraltet ist,
  hebt `unity pipeline upgrade` es an. Das ändert Manifest und Lock-Datei und gehört in
  einen eigenen Commit. Unity übernimmt es erst nach `unity command package resolve` oder
  wenn sein Fenster den Fokus bekommt. Seit 1.0.0 stehen die Befehle in Gruppen
  (`unity command script eval`, `test run`, `editor status` …), die Parameter in
  kebab-case. `unity command` listet die Gruppen, `unity command <Gruppe>` deren Befehle,
  `--help` dahinter die Parameter. `script eval` gibt den Rückgabewert direkt zurück,
  ein Fehler endet mit Exit-Code 6. Den Play Mode starten und beenden
  `unity command editor.playmode start` und `stop`, ob er läuft, zeigt `editor status`
  (`playMode`). Sind zwei Editoren offen, nennt `--project-path <Projektordner>` den
  gemeinten, sonst antwortet der, in dessen Projekt das Terminal steht. Ein einzelnes
  Paket ändert `unity command package add --name <Paket>@<Version> --confirm true`. Kam
  `--wait true` dazu, blieb es bei einer Probe ohne Änderung (gesehen mit der CLI 1.4.0).
- **Recorder** (`com.unity.recorder` 5.1.8, seit v1.7.1, für den Trailer): nimmt den Play Mode als Film auf, mit
  gleichmäßiger Bildrate, auch wenn der Editor stockt, auf Wunsch mit Ton. Von Hand: Window > General > Recorder >
  Recorder Window. Die Qualität auf „Custom“ mit 40 Mbit/s stellen: „High“ gab in 1080 × 1920 nur 9, Felsen und Sterne
  verschmierten, sobald die Kamera schwenkte. Per Skript nimmt `Recordings/Ships/Scripts/flight_film.cs` einen kurzen Flug
  auf, ohne Ton und mit eigenem Spielstand. In einen Build kommen vom Paket 12 KB.
- **Project Auditor** (in Unity eingebaut, seine Regeln kommen seit Unity 6.7 aus dem Paket
  `com.unity.project-auditor-rules`, seit v1.7.1 im Projekt, nie im Build): `unity command diagnostics run_audit
  --output-path <Datei>.csv` startet ihn, `diagnostics audit_status` meldet nach wenigen Sekunden `completed`. Von Hand:
  Window > Analysis > Project Auditor.
  - **Stand 26.12.2026:** 339 Meldungen, keine ernste. Die 17 mit „Major“ gelten den Shadern von TextMesh Pro, die noch für
    die Built-in Pipeline geschrieben sind. Im UI laufen sie auch in URP.
  - **Meldet er, ist aber Absicht:** OpenGL ES statt Vulkan, Auto Sync Transforms, SFX mit „Preload Audio Data“ und
    „Decompress on Load“, `CoinGlow` ohne SRP Batcher und PixPal ohne Mipmaps.
  - **Verschoben auf v2.0** (Moritz, 27.12.2026): Managed Code Stripping steht auf „Low“, „Optimize Mesh Data“ und „Mipmap Stripping“ sind aus,
    der UI-Atlas ist zu 52 % leer (1 MB), und alle SFX sind in Stereo importiert.
- **Unity aktualisieren:** ab v1.7.0 immer mal wieder zwischendurch (Entscheidung
  24.12.2026), auf die Version, die Unity empfiehlt (derzeit die LTS), mit allen Paketen
  in einem eigenen Commit. Zuletzt in v1.7.0 von 6000.6.0f1 auf 6000.7.1f1.
  - **Erst in einer Kopie proben:** ein `git worktree` außerhalb des Projekts, dort mit der
    neuen Version importieren und testen. Der Pfad muss kurz sein, ab 260 Zeichen scheitern
    die Pakete, `subst` gibt einem tiefen Ordner einen eigenen Laufwerksbuchstaben. Nur den
    Spielstand teilt sich die Kopie mit dem echten Projekt. Ist dessen Editor zu, kommen
    genau die geprüften Dateien hinein.
  - **Vergleichen:** alle serialisierten Werte vorher und nachher, alle Tests, Bilder aller
    Screens, Warnungen in Konsole und Import-Log. In v1.7.0 waren von 329.510 Werten nur
    Versionsnummern, das iOS-Minimum und 8 Eckpunkte in `Vagor.blend` anders, das Spiel
    nutzt dort den FBX-Export. Crash-Stelle, Draw Calls und Dreiecke blieben gleich.
  - **Zu alte Formate** meldet Unity beim Import („below the supported minimum“). In v1.7.0
    waren es 10 Dateien: Audio-, Physik- und 2D-Physik-Einstellungen und 7 Texturen der
    Explosion, Unity hat sie im heutigen Format neu geschrieben.
  - **Neue Dateien in `ProjectSettings/`** gehören ins Repo. `PackageManager.policy` legt
    seit 6.7 fest, welchen Paketen das Projekt vertraut, Unity will sie ausdrücklich dort.
  - **`Assets/TextMesh Pro/` zieht ein Update nicht nach,** der Ordner ist eine Kopie aus dem
    Paket `com.unity.ugui` (`Package Resources/TMP Essential Resources.unitypackage`, ein
    tar.gz mit einem Ordner pro GUID). Nach jedem Update vergleichen und nur die Shader
    übernehmen, `TMP Settings.asset` und die Schrift bleiben unsere. In v1.7.0 waren drei
    Shader-Dateien noch vom Januar 2026. Im Shader aller Schriften (`TMP_SDF-Mobile.shader`)
    stand `#pragma enable_d3d11_debug_symbols`, und damit übersetzte Unity ihn auch für
    OpenGL ES 3 viel umständlicher: Ohne die Zeile ist er 39 % kleiner, pro Pixel 5 statt 11
    Anweisungen, und alle Schriften sehen bitgleich aus. Auf dem Handy ist das nicht
    gemessen. Wer beim Vergleichen `LiberationSans SDF.asset` lädt, dem schreibt Unity die
    Datei beim nächsten Speichern ins neue Format um, ohne inhaltliche Änderung. Dann den
    Stand aus Git zurücklegen und neu importieren.
- **Diagnosedaten bleiben aus.** Unity 6.7 sammelt sie in Projekten mit Unity Cloud von
  selbst, das Update hatte sie hier eingeschaltet. Der Schalter „Diagnostic Data
  Collection“ gehört zum Build-Profil, der des Android-Profils liegt nur in `Library/`:
  Nach einem frischen Clone oder ohne `Library/` ist er wieder an und muss vor dem ersten
  Build aus (Build Profiles oder `EngineDiagnosticsSettings.enabled = false`). Für v2.0
  braucht es ein Build-Profil im Repo, in dem er aus ist.
- **Compile API Level** (Player Settings, neu in 6.7): gegen welche Android-Version Unity
  baut, getrennt vom Target API Level. Seit v1.7.0 steht es auf „Automatic (Highest Installed)“,
  dem Standard in neuen Projekten, und nimmt Plattform 36. Das Update hatte es auf das Ziel
  gesetzt, 29. Damit brach jeder Build sofort ab: Unity verlangte genau Plattform 32, installiert
  sind 34, 36 und 37. Geprüft mit einem kleinen Testprojekt mit unseren Player Settings, die
  ganze APK ist seit Unity 6.7 noch nicht gebaut. Ob unsere Skripte für Android kompilieren,
  zeigt ohne APK in wenigen Sekunden `PlayerBuildInterface.CompilePlayerScripts` mit
  `BuildTarget.Android`, so zuletzt geprüft beim Release von v1.7.2. Tests im Editor merken nicht, wenn
  `UnityEditor` außerhalb von `#if UNITY_EDITOR` steht.
- **Play Mode ohne Domain Reload** (seit v1.5.0): Project Settings > Editor, „When
  entering Play Mode“ steht auf „Reload Scene only“ (`m_EnterPlayModeOptions: 1` in
  `ProjectSettings/EditorSettings.asset`). Beim Start des Play Mode lädt Unity nur die
  Szene neu, alle Skripte nur noch nach dem Kompilieren. Gemessen in v1.5.0 im Editor:
  vom Start bis zum ersten Frame 0,07 statt 0,87 s, und die ersten gut 4 s liefen mit
  60 statt rund 19 FPS, vermutlich weil nach einem Domain Reload der Code erst neu
  übersetzt wird (JIT).
  - **Statisches überlebt dafür den Start des Play Mode** und bleibt bis zum nächsten
    Kompilieren stehen: statische Felder und Events, Handler an statischen Ereignissen
    von Unity und vom Editor, `AppDomain`-Daten und Änderungen an der Player Loop (die
    letzten beiden geprüft in v1.5.0). Unsere Klassen setzen ihre statischen Felder
    deshalb selbst zurück (siehe „Code-Stil“), sonst liefe etwa ein Handler aus dem
    letzten Play Mode weiter. Wer zum Testen die Player Loop oder Ereignisse von Unity
    ändert, stellt sie danach wieder her, wie `RunTests` in `TearDown`.
  - **Editor-Code mit `[InitializeOnLoad]`** läuft nur noch nach dem Kompilieren, nicht
    bei jedem Start des Play Mode. Was bei jedem Start passieren soll, hängt an
    `EditorApplication.playModeStateChanged`: `EnteredPlayMode` kommt im ersten Frame,
    nach den `Awake` der Szene. So setzt das Test-Menü den Haken „Invincible“, bis
    v1.4.13 tat es das im statischen Konstruktor.
  - **Test Framework mindestens 1.9.0:** In 1.8.0 fanden PlayMode-Tests ohne Domain Reload
    nur im ersten Lauf nach dem Kompilieren ihre Tests, jeder weitere meldete 0 von 0. Unity
    hat das in 1.9.0 behoben (`PlayerTestAssemblyProvider` verwirft seine Liste jetzt beim
    Start des Play Mode), unser Umweg `TestFrameworkFix.cs` ist seit v1.7.0 weg. Geprüft mit
    zwei Läufen hintereinander, beide fanden alle Tests.
  - Mit Domain Reload läuft der Code genauso, die Einstellung lässt sich jederzeit
    zurückstellen.
- **UI-Texte bleiben auch skaliert scharf,** seit sie TextMesh Pro sind (v1.5.1,
  siehe „Texte“ unter „UI“): Die Schrift kommt aus einem Signed Distance Field. Der
  Legacy-`Text` davor wurde in seiner Schriftgröße gerastert und dann hochgezogen,
  deshalb war der Toggle „Use new Sound“ von v1.4.0 bis v1.4.4 auf Skalierung 2 mit
  Schriftgröße 10 matschig. Größer heißt trotzdem Schriftgröße und Rect-Größe,
  Skalierung 1 lassen, sonst passen Rechteck und sichtbarer Text nicht zusammen.
- **Bildrate: 60 FPS** seit v1.4.5. `FrameRate.cs` setzt
  `Application.targetFrameRate` einmal beim Start, vor der ersten Szene
  (`RuntimeInitializeOnLoadMethod`). Ohne Ziel rendert Android fest mit 30 FPS,
  vSync ignoriert es dort. „Optimized Frame Pacing“ bleibt aus, siehe „Messen auf dem
  Handy“. Im Editor gilt das Ziel nur fürs Game-Fenster.
  - **Displays mit 90 oder 144 Hz** (seit v1.7.1): Passt das Ziel nicht glatt in die
    Bildwiederholrate, rundet Unity laut Doku ab, aus 60 würden bei 90 Hz 45 FPS. Im
    Unity-Forum melden das mehrere. Kann ein Display so eine Rate, bittet das Spiel
    Android deshalb um 60 Hz (`preferredRefreshRate` am Fenster, vor Android 14 muss es
    genau eine Rate des Displays sein) und strebt selbst 90 an: Das ergibt 60 bei 60 und
    120 Hz, 90 bei 90 und 72 bei 144, also nie weniger als 60, auch wenn Android den Wunsch
    nicht erfüllt. Handys mit nur 60 und 120 Hz bleiben bei 60 und bitten um nichts.
  - **Geprüft** sind die Regeln (`FrameRateTests`) und die Java-Aufrufe gegen das
    Android-SDK. Auf einem Handy mit 90 Hz ist es noch nie gelaufen.
    `Screen.SetResolution` ändert die Bildwiederholrate laut Doku nur unter Windows.
- **Garbage Collection inkrementell** seit v1.4.12 (Player Settings > Other
  Settings > „Use incremental GC“, Unitys Standard für neue Projekte, hier war es
  aus). Der GC räumt dann in kleinen Schritten über mehrere Frames auf, statt das
  Spiel für einen ganzen Durchlauf anzuhalten. Bei 60 FPS hat ein Frame 16,7 ms,
  ein voller Durchlauf kann darüber liegen und ruckeln. Wie oft der GC überhaupt
  läuft, hängt daran, wie viel das Spiel pro Frame neu anlegt. Gemessen in v1.5.0
  auf dem Handy: 48 bis 134 Byte pro Frame, im Run ein Durchlauf pro Minute, keiner
  über 3 ms (siehe „Messen auf dem Handy“).
- **Auto Sync Transforms bleibt an** (Project Settings > Physics, Entscheidung
  Oktober 2026), anders als in neuen Unity-Projekten. Unity gleicht bewegte Collider
  damit vor jeder Physik-Abfrage ab, auch vor jedem `CharacterController.Move`. Aus
  brachte in v1.5.0 zu wenig für seine Nachteile:
  - Im Spiel änderte es nichts (Runs mit festem Zufall bei 30, 60 und 144 FPS Frame
    für Frame gleich, Crash und Münzen gleich) und sparte im Editor nur rund 6 µs pro
    Frame beim Abgleich.
  - Dafür übernähme der `CharacterController` eine direkt gesetzte Position erst nach
    dem nächsten Physik-Schritt (bei 120 FPS ging sie in 7 von 12 Frames verloren),
    und die Flugbahn hinge in der Rundung am Takt der Physik (bis 0,0003 Einheiten in
    15 s).
  - Der Floating Origin ruft `Physics.SyncTransforms()` trotzdem selbst auf und
    funktioniert auch mit aus. Neu prüfen, falls pro Frame viele Physik-Abfragen
    zwischen bewegten Collidern dazukommen.
  - Unity führt die Einstellung als veraltet (`Physics.autoSyncTransforms`, auch schon in
    6.6), in 6.7 wirkt sie noch (geprüft in v1.7.0). Fällt sie weg, muss der Code selbst
    abgleichen, vor allem dort, wo er Positionen direkt setzt.
  - **Physik-Einstellungen** stehen in `ProjectSettings/DynamicsManager.asset`, seit v1.7.0
    im heutigen Format (`serializedVersion: 24` statt 3, mit denselben Werten). Eine
    Änderung per Text übernimmt Unity mit `AssetDatabase.Refresh()`, ohne Neustart.
- **Spiellogik an die Zeit binden, nicht an Frames:** Bewegung mit
  `Time.deltaTime`, Abläufe mit `Time.time`. Vorsicht bei Glättungen, die pro
  Frame den Anteil `k × Time.deltaTime` der Reststrecke schließen: Sie hängen
  trotzdem an der Bildrate, umso stärker, je größer `k` ist, und schießen ab
  `k × Time.deltaTime` > 1 übers Ziel hinaus. Bildratenfest ist der Anteil
  `1 - Mathf.Exp(-k * Time.deltaTime)`. So glättet seit v1.4.9 `CameraMotor`,
  bis dahin wich der Abstand der Kamera zum Schiff zwischen 30 und 60 FPS um
  1,4 % ab.
- **Tempo:** Das Schiff startet mit 13 Einheiten pro Sekunde (bis v1.4.8 mit 11)
  und wird alle 5 s um 0,2 schneller, ohne Obergrenze. Seit v1.4.9 zählt `PlayerMotor` dafür nur die
  Zeit im Flug: Menü, Pause und Todesbildschirm bringen den nächsten Schritt nicht
  näher. Bis v1.4.8 maß er an `Time.time` ab App-Start, wer länger als 5 s im Menü
  blieb, bekam den ersten Schritt schon im ersten Frame des Runs.
- **Kamera:** `CameraMotor` hält im Run den Abstand `m_offset` zum Schiff, derzeit
  14 Einheiten dahinter und 8 darüber wie bis v1.4.8 (Entscheidung Oktober 2026),
  bei jedem Tempo und jeder Bildrate gleich (gemessen bei 30 und 60 FPS: 14,00).
  Ihre Glättung (`k_FollowSharpness` = 1 pro Sekunde) ließe sie rund eine Sekunde
  Flug hinter diesem Platz herlaufen. Deshalb liest sie das Tempo bei
  `PlayerMotor.Speed` und zielt genau um diesen Nachlauf voraus. Bis v1.4.8 rechnete
  sie die Tempo-Rampe mit eigener Uhr nach. Ihr Abstand hing deshalb am Starttempo
  (bei 11 rund 14 Einheiten, bei 13 rund 16) und schrumpfte nach einem Revive, weil
  ihre Rampe auch auf dem Todesbildschirm weiterlief. `m_offset` lässt sich im
  Inspector auch im Play Mode verstellen. Beim Start des Runs schwenkt sie in rund
  3 s aus dem Menü hinter das Schiff. Nach einem Crash bremst sie bis
  `m_crashOffset` hinter dem Wrack ab, derzeit 8 Einheiten dahinter und 8 darüber
  (seit v1.4.9, Entscheidung Oktober 2026). So bleibt die Explosion unter den
  Buttons des Todesbildschirms im Bild (Sichtfeld 75°, Neigung 20°). Damit sie dabei
  nicht ruckartig langsamer wird, schließt sie die Lücke mit Tempo geteilt durch den
  Abstand der beiden Offsets pro Sekunde und fährt so mit ihrem Flugtempo los. Nach
  2 s steht sie, bei jedem Tempo. Bis v1.4.8 flog sie nach dem Tod weiter auf ihren
  Platz im Run zu und stand nach langen Runs über oder vor dem Wrack.
- **Kamera beim Spurwechsel** (seit v1.7.1, Moritz, 27.12.2026): Seitlich folgt sie so ruhig wie nach vorn. Beim schnellen
  Wechsel über zwei Spuren ragte das Schiff deshalb auf schmalen Handys aus dem Bild, der VAGOR auf 9:20 bis zu 0,75 s lang.
  Jetzt geht sie umso mehr mit, je weiter es ihr seitlich voraus ist (`GetSideStep` in `CameraMotor`). Wie viel Platz neben ihm
  bleibt, rechnet sie aus Sichtfeld und Seitenverhältnis, auf Tablets ändert sich fast nichts. `k_SpaceForShip` hält 2,2 Einheiten
  für Flügel, Neigung und etwas Luft frei, ein breiteres Schiff als der VAGOR (3,2) braucht mehr. Gerechnet mit VAGOR und
  ARISTOCRAT bei Tempo 13 bis 37, vom Tablet bis zum Außendisplay eines Klapphandys: höchstens 92 % bis zum Rand.
- **Kamera-Shake beim Crash** (seit v1.7.0, Moritz, 25.12.2026: „Ja genau so fürs erste“): Die
  Sicht wackelt 0,5 s und klingt dabei aus, zuerst um 1,2° (`m_crashShake` an der Kamera, 0 schaltet
  es ab). Sie steht wieder, bevor der Todesbildschirm kommt. Es dreht sich nur die Sicht, der Platz
  der Kamera bleibt: `BendWorld` krümmt relativ zu ihm, die ganze Welt schwankte sonst mit. Die
  Drehung ohne Wackeln merkt sich `CameraMotor` in `m_steadyRotation`, darauf glättet er weiter. Im Classic
  Mode wackelt nichts.
- **Spurwechsel:** `PlayerMotor.Move()` schließt die Lücke zur Zielspur
  exponentiell mit der geflogenen Strecke (`k_LaneChangeSharpness` = 1,25 pro
  Einheit). Ein Wechsel braucht damit bei jeder Geschwindigkeit dieselbe Strecke,
  95 % nach 2,4 Einheiten, und bei jeder Bildrate dieselbe Zeit: 0,18 s bei
  Startgeschwindigkeit, rund 0,1 s bei Geschwindigkeit 25. Das ist das Tempo des
  alten Spurwechsels bei 30 FPS auf dem Handy (Entscheidung Oktober 2026). Bis
  v1.4.5 schloss er pro Frame `Geschwindigkeit × Frame-Zeit` der Lücke, lief
  deshalb bei 60 FPS langsamer als bei 30 und schoss bei 30 FPS ab
  Geschwindigkeit 30 über die Spur hinaus.
- **Neigung beim Spurwechsel** (seit v1.7.0, Moritz, 25.12.2026: „wenn man halt wirklich lenken
  würde“): Das Schiff legt sich in die Kurve, bei einem Wechsel um 18 bis 19°, über zwei Spuren um
  knapp 20°, nie um mehr (`m_maxLeanAngle`). Dazu dreht sich die Nase leicht waagrecht in die
  Richtung, um gut 9°, nie um mehr als 10° (`m_maxTurnAngle`). Nach gut einer halben Sekunde fliegt
  es wieder gerade.
  - `ShipTilt` rechnet beide Winkel aus der Seitwärtsbewegung: Ein Punkt folgt dem Schiff mit
    Verzögerung, und je weiter es ihm voraus ist, desto schräger liegt es. So bleibt die Neigung
    bei jedem Tempo und jeder Bildrate fast gleich (gerechnet bei Tempo 13 bis 37 und 30 bis 144 FPS).
  - **Die Nase gehört dazu:** Die Kamera schaut von hinten oben auf das Schiff. Nur gekippt scheint es
    von der Spur weg zu zeigen, zu der es fliegt. Deshalb laufen auch beide Winkel zusammen ab: Stand
    die Nase früher wieder gerade als die Flügel, zeigte das Schiff kurz in die falsche Richtung
    (verglichen an Bildfolgen aus dem Spiel).
  - Es dreht sich nur `Playership/Ship/Body` mit Modell und Flamme. Das Schiff mit seinem Collider
    bleibt gerade, an den Treffern ändert sich nichts.
  - Die Clips von 2020 (20° zur Seite und zurück in 0,5 s) liefen seit mindestens 2021 nicht mehr, der
    Animator des Schiffs war aus, und sind seit v1.4.6 gelöscht. Im Classic Mode ist `ShipTilt` deshalb
    aus, Neigung und Rolle gibt es dort nicht.
- **Rolle** (seit v1.7.0, Moritz, 25.12.2026: „wie eine art seitliche rolle“): Zwei schnelle Wischer zur
  selben Seite drehen das Schiff einmal ganz um seine Längsachse, auf dem Weg über zwei Spuren und
  genauso am Rand, dort „einfach ne rolle auf der stelle“.
  - **Schnell** heißt höchstens 0,35 s auseinander (`m_rollInterval` am `PlayerMotor`). Wie beim
    Doppeltipp beginnt der Wischer, der ein Paar vollmacht, kein neues: Drei ergeben eine Rolle, vier zwei.
  - **Ablauf:** Sie geht schnell los und läuft weich aus. Nach 0,15 s ist das Schiff halb herum und fast auf
    seiner Spur, nach gut 0,5 s wieder gerade (`m_rollDuration` an `Body`, 0,6 s). `ShipTilt` rechnet sie zur
    Neigung dazu, eine zweite Rolle während der ersten kommt einfach obendrauf.
  - **Nur Optik:** Wie bei der Neigung dreht sich nur `Body`, an den Treffern ändert sich nichts. Sie klingt
    wie ein Spurwechsel, auch auf der Stelle.
  - **Für neue Schiffe:** Die Achse geht durch den Drehpunkt des Schiffs, das Modell muss also mittig um ihn
    sitzen (heute sitzen alle vier 0,1 bis 0,2 darüber). Und seine Unterseite ist jetzt im Spiel
    zu sehen. Die zwölf Schiffe von heute sind dort vollständig.
- **Bewegung testen:** Am einfachsten mit „Space Escaper > Invincible“ (seit
  v1.4.11, siehe „Tests“): Das Schiff fliegt unten durch alle Hindernisse und
  sammelt Münzen, hängt an jedem aber einen Frame. Für genaue Messungen das Schiff
  im Play Mode auf y = 100 heben (`CharacterController` dafür kurz aus), dann
  trifft es nichts und fliegt normal weiter. Der erste zufällige Streckenabschnitt
  beginnt bei z = 60, seine Hindernisse reichen teils bis 57 zurück. Beim
  Starttempo ist das Schiff nach gut 4 s dort, bis dahin also heben oder die
  Collider der Hindernisse davor ausschalten. Soll es ohne den Schalter Münzen
  einsammeln, bleibt es unten, und alle festen Collider der Abschnitte (`Chunk…`
  im Root, ohne Trigger) gehen jeden Frame aus. Einen
  bestimmten Abschnitt testet man, indem man sein Prefab per `Instantiate` vor das
  Schiff setzt (etwa bei z = 100) und die übrigen festen Collider ausschaltet, so in
  v1.4.9 der Crash an `Asteroid017`.
  `Time.captureFramerate` legt die Frame-Zeit fest, egal wie schnell der
  Editor gerade läuft, und ein Handler an `Application.onBeforeRender` schreibt
  die Position pro Frame mit. So wurde der Spurwechsel in v1.4.6 bei 30, 60 und
  144 FPS gemessen. Für einen Vergleich vor und nach einem Umbau `Random.InitState`
  vor einem Szenen-Reload und noch einmal beim Start des Runs setzen, dann spawnen
  die `TileManager` dieselben Abschnitte (so in v1.4.9: alle 62 Ereignisse gleich).
  Mit fester Bildrate fliegt das Schiff dann bitgleich, Münzen zählen aber je nach
  Takt der Physik-Schritte einen Frame früher oder später (geprüft in v1.5.0).
  Eine Auto-Pause verschiebt dabei nur die Bildnummern. Ein Run im Test schreibt
  beim Tod Münzen und Highscore in den Spielstand. Ihn direkt vor jedem Lauf sichern
  und danach genau diese Sicherung zurücklegen, keine ältere: Dazwischen kann jemand
  im Editor gespielt haben (so ging in v1.4.9 ein Spielstand verloren). Seit v1.4.13
  springt z alle 4800 Einheiten zurück (siehe „Floating Origin“). Wer über längere
  Strecken misst, zählt die Verschiebungen über `FloatingOrigin.WorldShifted` mit, wie
  `RunTests`.
- **Test-APKs** baut die Unity-CLI asynchron: `unity command build run --output-path
  Builds/<Name>.apk --confirm true`, danach `unity command build status` abfragen, bis
  es `completed` meldet. Vorher den Play Mode beenden. Die Einstellungen kommen aus
  den Player Settings (IL2CPP für ARMv7 und ARM64, Debug-Signatur), ein Build
  dauert rund 6 Minuten. `Space-Escaper/Builds/` ist von Git ignoriert, der Ordner
  `…_BackUpThisFolder_ButDontShipItWithYourGame` neben der APK enthält nur
  Debug-Symbole. Ein Build ändert zwei URP-Assets, siehe „Render Pipeline: URP“.
  Messbuilds und wie man auf dem Handy misst, stehen unter „Messen auf dem Handy“.
- **App-Icon auf Android:** Unity 6 nimmt dafür nur die Android-Icons der Player
  Settings, nicht das Default Icon. Fehlen sie, steckt das Unity-Logo in der APK, so
  vom Wechsel auf Unity 6 bis v1.4.4. Bei `minSdkVersion` 26 gibt es nur noch adaptive
  Icons, die das Handy rund oder abgerundet eckig zuschneidet. Sichtbar ist nur die
  Mitte, 72 von 108 dp. `Branding/AppIconAdaptive.png` ist deshalb `AppIcon.png` mit
  dunklem Rand (768 statt 512 px) und steckt in beiden Ebenen, so bleibt das ganze
  Schiff sichtbar. Beide Bilder sind unkomprimiert importiert, `AppIcon` dient weiter
  als Default Icon und TV-Banner. Das graue Unity-Icon (96 px), das daneben noch in der
  APK liegt, ist nur der Ersatz für Android vor 8 und wird nie angezeigt. Ein echtes
  adaptives Icon mit getrennten Ebenen kommt mit dem neuen Branding (v1.9.1).
- **Grafik-API auf Android:** nur OpenGL ES 3 (Player Settings, „Auto Graphics API“
  aus). Unity setzt dabei seit 6.6 immer ES 3.1 voraus, der Haken „Require ES3.1“ wirkt
  nicht mehr (`PlayerSettings.openGLRequireES31` liefert fest `true`, egal was in
  `ProjectSettings.asset` steht). „Require ES3.1+AEP“ ist seit v1.4.12 aus: Das
  Android Extension Pack bringt Geometrie- und Tessellation-Shader, kein Shader im
  Projekt nutzt sie. Die Pflicht stand trotzdem im Manifest
  (`android.hardware.opengles.aep`, required), und der Play Store bietet eine App dann
  nur Geräten mit AEP an. Vulkan kommt vorerst nicht dazu: In v1.5.0 zeigte es auf
  dem Handy das Bild fehlerfrei, brachte es aber einen Frame später aufs Display
  (siehe „Messen auf dem Handy“).
- **Keine Define-Symbole** in den Player Settings (seit v1.4.12). Bis dahin standen
  dort für 19 Plattformen Überbleibsel entfernter Pakete, für Android
  `CROSS_PLATFORM_INPUT` und `MOBILE_INPUT` (Standard Assets),
  `UNITY_POST_PROCESSING_STACK_V2`, `SENTIS_ANALYTICS_ENABLED` und
  `APP_UI_EDITOR_ONLY`. Kein Code las sie, weder in `Assets/` noch in den Paketen.
  Ebenso weg ist der Eintrag `com.unity.dt.app-ui` in den Build Settings, er zeigte
  auf ein gelöschtes Asset. Ein neues Symbol nur zusammen mit Code, der es liest.

## Bekannte Altlasten (bewusst, noch offen)

- **Was zum Look von 2020 gehört, bleibt,** obwohl das Spiel es seit v1.7.0 nicht mehr nutzt
  (Entscheidung 18.11.2026): Der Classic Mode (v1.7.2, siehe dort) zeigt das Original von 2020,
  am Ende dessen UI, Sounds, Musik, Objekte und Schiffe, aber mit dem neuen Code und den
  heutigen Preisen. Das Remaster hat neue Modelle, Materialien, Texturen, Effekte und Sounds
  deshalb neben die alten gelegt, statt sie zu ersetzen. Die Texte im Spiel setzte 2020
  Neuropol X (`Branding/FontsUsed.txt`). Ihre kostenlose Lizenz deckt keine Apps ab, aber Bilder, auch
  Spielgrafik (nachgelesen am 29.12.2026). Die Schrift ist seit v1.5.1 gelöscht, die Knöpfe von damals mit ihren Wörtern
  zeigt der Classic Mode als Bilder, für die Zahlen nimmt er Bruno Ace.
  - **Hangar und Raumhafen von damals** sind `HangarAlternative.prefab` mit orangen Streifen, ohne
    Plattform, und `NerousSpaceportLowPoly.fbx` mit `SpaceportPalette.mat` in Weiß, Blau und Grün,
    beide vom September 2020, kurz vor dem ersten Release. Der Classic Mode zeigt sie, gemeint ist
    der Stand von v1.2 (Moritz, 27.12.2026).
  - **Die Spielmusik von 2020,** „Cloud Nine“ von Hayden Folker, darf ins Spiel: Das hat der Creator damals selbst
    bestätigt (Moritz, 27.12.2026).
  - **Wie alt eine Datei ist,** steht in ihr selbst: in einer FBX unter `CreationTimeStamp`, in
    einer PNG aus GIMP im Chunk `tIME`. Das Repo beginnt mit dem Stand von 2021 und verrät es
    nicht.
- **Aufgeräumt in v1.7.0:** 23 Dateien, die nichts nutzt und die kein Classic Mode braucht: 15
  doppelte oder leere Materialien, ein Entwurf des Tunnels (`Asteroid007`), eine Palette von 3 × 2
  Pixeln und die Skin-Bilder von ARISTOCRAT und FREETER aus `UI/Images/2021/`. Die UI hatte
  Schritt 4 von v1.5.1 aufgeräumt, bitgleiche Duplikate v1.4.5. Vor dem Löschen prüfen:
  `AssetDatabase.GetDependencies` über alle Dateien in `Assets/`, „Find References In Project“
  fand nur 2 von 31 Chunks mit der Münze, und dazu das Alter (siehe oben).
- **Aufgeräumt nach v1.7.2** (29.12.2026, Moritz: „ja kannst machen“): Hangar und Raumhafen vom
  Januar 2021 (v1.3.0, bis v1.6.0 im Spiel) und der alte VAGOR vom Dezember 2020 samt Flamme und
  Skin-Bildern, 35 Dateien mit 20 MB. Das heutige Spiel hat eigene, und für den Classic Mode sind
  sie zu jung. Was doch noch jemand braucht, holt `git restore --source=v1.7.2 -- <Pfad>` zurück,
  ohne es zu stagen, die `.meta` gehört dazu. Geblieben ist `Hangar.blend`, die Quelle für das
  Gebäude von 2020.
- Gleiche Texturen in `Models/` und `Textures/` sind Absicht: die einen gehören zu den
  `.blend`-Quellen, die anderen zu den Unity-Materialien.
- **Play Store kommt erst mit v2.0** - als *neuer* Store-Eintrag, nicht als Update des
  alten von 2020 (Entscheidung Oktober 2026). Bis dahin bewusst offen:
  `AndroidTargetSdkVersion: 29` (Google verlangt seit 31.08.2026 API 36),
  Debug-Signatur (`androidUseCustomKeystore: 0`), App Bundle. Wegen API 29 sperrt
  Google Play Protect eine Test-APK beim Installieren erst („Unsafe app blocked“,
  „built for an older version of Android“), über „Install anyway“ geht es trotzdem.
  Der alte Paketname `com.ANIMOGames.SpaceEscaper` bleibt bei Google Play dem alten
  Eintrag zugeordnet und ist nicht wiederverwendbar - der neue Eintrag braucht einen
  neuen. Alte
  Spielstände müssen deshalb nicht migriert werden. Die Standalone-App-ID nutzt seit
  v1.4.3 ebenfalls `com.ANIMOGames.SpaceEscaper` (vorher das Tutorial-Überbleibsel
  `unity.DefaultCompany.FPS2`) und zieht mit dem neuen Paketnamen mit.
- Revive-Mechanik ist funktionslos, seit Unity Ads entfernt wurde: `RequestRevive()`
  ruft `Revive()` ohne Gegenleistung durch, einmal pro Run (`GameManager.CanRevive`,
  seit v1.5.0, bis dahin nur über den danach ausgeblendeten Button). Danach setzt der
  `TileManager` der Strecke (`Systems/TileManager`, `m_respawnsOnRevive` an) seine
  Abschnitte neu, er hört dafür auf `GameManager.ShipRevived` (seit v1.5.0, bis dahin
  ein zweiter OnClick-Aufruf am Revive-Button, der nur in der Szene stand). Das
  Ereignis kommt mit dem Tipp, also vor allen `Update()`. `RespawnTiles`
  deaktiviert die alten Abschnitte, bevor es sie löscht: `Destroy` greift erst am
  Frame-Ende, das Schiff fliegt aber im selben Frame wieder los. Ohne das krachte es
  beim Revive sofort ins selbe Hindernis (zweite Explosion, Spiel-UI weg, Schiff
  unsichtbar; behoben in v1.4.4). Seit v1.4.11 prüft `RunTests` das bei jedem Lauf.
- Highscore-Leaderboard entfiel mit Google Play Games; es gibt nur noch den lokalen
  Highscore im Spielstand. Der Pokal im Hauptmenü bleibt trotzdem **bewusst sichtbar**
  (Entscheidung Oktober 2026), seit v1.5.1 als Symbol neben dem Highscore
  (`UI/MainMenu/SafeArea/Stats/TrophyIcon`) statt als Button ohne Funktion
  (Entscheidung 17.11.2026). Mit Google Play Games (v2.0) wird er wieder ein Button zur
  Rangliste.

## Spielstand (SaveData)

Seit v1.4.7 steht der ganze Spielstand in einer Klasse, `SaveData`: Münzen,
Highscore, geflogenes Schiff, gekaufte Schiffe und die Audio-Einstellungen
(Entscheidung Oktober 2026). `SaveSystem` lädt ihn einmal beim Start, vor der ersten
Szene, und schreibt ihn als `SaveData.json` nach `Application.persistentDataPath`.
Alle Skripte lesen und ändern ihn über `SaveSystem.Data`, PlayerPrefs nutzt das
Spiel nicht mehr.

- **Gespeichert wird sofort** bei Tod, Kauf, Schiffswahl, den Schaltern für Ton, Vibration und Classic Mode und der Wahl
  eines Farbschemas oder einer Sprache, dazu beim Pausieren und Beenden der App, für die Regler von Musik und Effekten (siehe
  „Audio-System“). Bis dahin stehen Änderungen nur im Speicher.
- **Gesamtlautstärke weg** (seit Schritt 3b von v1.5.1): Statt `m_masterVolume` stehen
  `m_musicVolume` und `m_sfxVolume` im Spielstand, beide neu mit 1. Ein alter Stand
  behält seine Gesamtlautstärke als ungelesenen Schlüssel, Musik und Effekte stehen bei
  ihm also wieder auf 100 % (ohne Umwandlung, es gibt nur Test-Spielstände).
- **Achievements** (seit v1.5.3, siehe „Achievements“ unter „UI“): Der Spielstand zählt
  `m_flights` (jeder Start eines Runs, aus dem Hauptmenü und mit „Play again“, ein Revive
  nicht), `m_flightsInBoughtShips` (davon die in einem anderen Schiff als dem Startschiff),
  `m_crashes` (jeder Crash, auch vor einem Revive), `m_longestRun` (Meter des längsten Runs,
  gezählt, sobald der Run ihn überholt, ein Revive setzt den Run fort) und
  `m_coinsCollected` (beim Einsammeln; Belohnungen und „Add 1000 Coins“ zählen nicht).
  Beide zählen auch in einem Run, der über „Exit“ endet. Dazu die
  IDs der freigeschalteten und der abgeholten Achievements (`m_unlockedAchievementIds`,
  `m_claimedAchievementIds`). Alles neue Felder ohne neue Version: Ein Spielstand von davor
  beginnt mit 0, nur die Schiffe zählen, was er schon besitzt. Freigeschaltet bleibt
  freigeschaltet, auch wenn das Ziel später wächst, etwa mit einem neuen Schiff. Abgeholt wird
  einmal (`SaveData.TryClaimAchievement`), die Belohnung geht auf die Münzen.
- **Farbschema** (seit v1.5.4, siehe „Farbschemata“ unter „UI“): `m_colorwayId` ist die ID
  des gewählten, leer, bis eins gewählt ist, auch in einem Spielstand von davor. Eine leere
  oder unbekannte ID zeigt TOXIC. Gespeichert wird sofort beim Wählen.
- **Sprache** (seit v1.6.0, siehe „Sprachen“ unter „UI“): `m_languageId` ist die ID der
  gewählten (`en`, `de`), leer, bis eine gewählt ist. Bis dahin zeigt das Spiel die Sprache des
  Handys, wenn es sie hat, sonst Englisch.
- **Vibration** (seit v1.7.0, siehe „Vibration“): `m_isVibrationOn`, an, bis man sie ausschaltet, auch in
  einem Spielstand von davor.
- **Classic Mode** (seit v1.7.2, siehe dort): `m_isClassicMode`, aus, bis man ihn einschaltet. Bis v1.7.1 stand dort
  `m_useNewSounds`, wer damals die alten Sounds gewählt hatte, beginnt also mit dem heutigen Spiel.
- **Versionsnummer:** Jede Datei trägt `m_version`, derzeit 2 (seit v1.4.8, Schiffe
  als ID statt als Nummer). Einen Stand mit anderer Version verwirft
  `SaveData.FromJson`, das Spiel fängt dann neu an (Entscheidung Oktober 2026, es
  gibt nur Test-Spielstände). Ab dem Store-Release (v2.0) ältere Stände stattdessen
  dort umwandeln. Fehlt ein Feld in der Datei, behält es beim Laden seinen
  Standardwert, ein neues Feld braucht also keine neue Version.
- **Feldnamen sind die Schlüssel in der Datei** (`m_coins`, `m_currentShipId` …). Ein
  umbenanntes Feld verliert seinen Wert in bestehenden Spielständen, außer es
  bekommt `[FormerlySerializedAs]`.
- **Kein halber Spielstand:** `SaveSystem.Save` schreibt erst `SaveData.json.tmp`,
  löscht dann die alte Datei und benennt die neue um. Wird die App mitten im
  Schreiben beendet, bleibt der alte Stand ganz, und liegt beim Start nur die
  `.tmp`-Datei da, lädt das Spiel sie. Eine unlesbare Datei ergibt eine Warnung in
  der Konsole und einen neuen Spielstand, der sie beim nächsten Speichern
  überschreibt.
- **Die Familie wird nicht gespeichert,** sie steht im `ShipData` des Schiffs. Bis
  v1.4.6 lag sie unter einem eigenen Schlüssel und konnte vom Schiff abweichen.
- **Alte Spielstände** aus den PlayerPrefs (bis v1.4.6) übernimmt das Spiel nicht,
  es gab nur Test-Spielstände (Entscheidung Oktober 2026). Die alten Schlüssel
  liegen ungenutzt weiter in der Registry und auf den Testhandys.

Mit v1.4.1 (Oktober 2026) wurden im Spielstand mehrere Bugs behoben. Seit v1.4.7
stecken die Regeln dahinter nicht mehr im `GameManager`, sondern in `SaveData` und
`RunCoins`, wo Tests sie ohne Szene prüfen können:

- Gekaufte Schiffe stehen als Liste von Schiffs-IDs in `m_unlockedShipIds` (bis
  v1.4.7 Nummern, bis v1.4.6 eine Bitmaske). Bis Januar 2026 lagen sie nur im
  Google-Play-Games-Cloud-Save und fielen mit GPG ersatzlos weg - gekaufte Schiffe
  waren danach nach jedem Szenen-Reload wieder gesperrt. Beim Laden gelten
  Startschiff und aktuelles Schiff immer als freigeschaltet und kommen sofort in die
  Liste (`SaveData.RepairShips`) - sonst wäre ein nur implizit besessenes Schiff nach
  einem Wechsel wieder gesperrt.
- Ein neuer Spielstand bekommt das Startschiff (`ShipCatalog.StarterShip`). Ist das
  gespeicherte Schiff unbekannt, fällt `SaveData.RepairShips` darauf zurück, die
  bekannten IDs übergibt der `PlayerShip` beim Laden der Szene aus dem `ShipCatalog`. Bis
  v1.4.0 war der Default 0, das zeigte auf `FlameContainer` statt auf ein Schiff und
  ließ das Spiel beim Start und beim Tod abstürzen. Lokal fiel das nie auf, weil der
  Spielstand gesetzt war - **Neuinstallation gezielt testen** (siehe unten).
- Ein Kauf (`SaveData.TryBuyShip`) zieht die Münzen ab und schaltet das Schiff frei,
  beides oder nichts. Danach speichert der `ShopScreen` sofort.
- Der Score wird überall abgeschnitten angezeigt und gespeichert (`RunScore.Score`),
  sonst weichen Todesbildschirm und Highscore voneinander ab.
- Münzen werden bei jedem Tod gutgeschrieben, nach einem Revive aber nur die seitdem
  gesammelten (`RunCoins.BankInto`).
- **Schiffspreise** (Oktober 2026 neu balanciert, vorher Testwerte von 1 Münze):
  ARISTOCRAT-Skins **250**, FREETER **750**, FTR 500 **1.000** (seit v1.7.1), VAGOR **1.250** -
  ein Preis pro Familie wie im Original. Grundlage: Ø 5,9 Münzen pro Abschnitt (60 Einheiten), Strecke
  nach T Sekunden = 11·T + 0,02·T², davon 60 % eingesammelt → ein Ø-Run von 60 s
  bringt ~40 Münzen. Ziel: erstes Skin in der ersten Session, erster FREETER nach
  ~45 min, erster VAGOR nach ~2 h, alles nach ~4,8 h (bis v1.7.0 ohne FTR 500 ~3,3 h). Die Originalpreise von 2021
  (3.500 / 6.000 / 8.000) hätten über 20 h gebraucht. Der derzeit kostenlose
  Revive hebt das Einkommen pro Run grob um 50-70 % - nach dessen Umbau (v1.9.2)
  die Preise gegenprüfen. Seit v1.4.9 startet das Schiff mit 13 statt 11: Ein
  gleich langer Run fliegt rund 15 % weiter und bringt entsprechend mehr Münzen,
  60 s also ~50 statt ~40. Ob Runs dadurch kürzer werden, zeigt das Spielen. Seit v1.5.3
  zahlen die Achievements dazu Belohnungen: bis v1.8.0 zusammen 1695 Münzen, davon 900 für
  den Besitz aller Schiffe, mit den vier der Collectibles und SPACE ACHIEVER 4695 (alle
  Schiffe kosten 9500, bis v1.7.0 6500).
- **Merkposten: Der Spielstand ist unverschlüsselt** (früher ein TODO im
  `GameManager`, in v1.4.3 hierher verschoben). Die Datei ist lesbares JSON und
  lässt sich mit Zugriff auf den Datenordner der App ändern. Ohne Echtgeld-Käufe und
  ohne Online-Rangliste betrifft das nur den Spieler selbst. Kommt eins davon (z. B.
  ein Leaderboard über Play Games in v2.0), neu bewerten: Verschlüsselung in der App
  hält nur Gelegenheits-Schummler ab, weil der Schlüssel mit ausgeliefert wird.
- **Wo der Spielstand liegt:** auf Android im Datenordner der App, „Speicher
  löschen“ in den App-Einstellungen setzt ihn zurück. Im Editor unter
  `%USERPROFILE%\AppData\LocalLow\ANIMO Games\Space Escaper\SaveData.json`. Der Pfad
  hängt an Firma und App-Name (`productName`), ein neuer App-Name lässt den
  Spielstand im Editor deshalb verschwinden. Der PlayMode-Test schreibt in einen
  eigenen Ordner, siehe „Tests“.
- **Neuinstallation im Editor testen:** „Space Escaper > Reset Save (New Install)“
  (seit v1.4.11), oder von Hand: Play Mode beenden und `SaveData.json` samt einer
  eventuellen `SaveData.json.tmp` wegschieben. Der nächste Start beginnt mit 0
  Münzen, Highscore 0, dem Startschiff, ohne Classic Mode, Musik, SFX und Vibration an und beiden
  Reglern auf 100 %.
- **Die alten PlayerPrefs** liegen in der Registry unter
  `HKCU\Software\Unity\UnityEditor\ANIMO Games\Space Escaper`, daneben noch der
  Schlüssel des App-Namens bis v1.4.4, `Space-Escaper`.

## Shop

Seit v1.4.8 beschreibt ein `ShipData`-Asset pro Schiff, was der Shop wissen muss:
Familie, Preis, Modell und Antriebsflamme. Seit v1.7.0 stehen dort auch der Lack und der
abgerissene Flügel für das Wrack nach dem Crash (siehe „Explosion beim Crash“ unter
„Aufbau der Szene“). Die Assets liegen in
`Data/Ships/`, der `ShipCatalog` daneben listet alle Schiffe in der Reihenfolge des
Hangars: ARISTOCRAT, FREETER, VAGOR und FTR 500 (`ShipFamily`) mit je drei Skins, das
Startschiff vorn. Bis v1.4.7 hing der Shop an Kind-Indizes, mit 9 Kauf-Buttons, 11
Bildern, einer Preisliste im `GameManager` und jedem Modell zweimal in Szene und
Prefab.

- **Der Hangar liest die Daten:** Jeder Skin-Button trägt einen `ShipButton` mit
  seinem `ShipData` und meldet es beim Tipp, der `ShopScreen` zeigt dann dieses Schiff.
  Die Pfeile zeigen das erste Schiff der
  Familie davor oder danach (`ShipCatalog.GetFirstShipOfFamily`). Ein einziger
  Button, `UI/Shop/SafeArea/SelectOrBuyButton`, kauft oder wählt das gezeigte Schiff
  (`SelectOrBuyShownShip`). Seine Komponente `SelectOrBuyButton` zeigt den Preis aus dem
  `ShipData` mit Münze, SELECT oder SELECTED in der Leuchtfarbe (seit v1.5.1, bis dahin
  Bilder). Reichen die Münzen nicht, ist er halb durchsichtig (Canvas Group), ein Tipp
  kauft dann nichts und klingt seit v1.7.0 auch so (`PurchaseDenied`).
- **Die Plattform fährt wie auf einem Förderband** (seit v1.5.5, Moritz, 24.11.2026: „wie
  rausgeschoben auf einem förderband nach unten des bildschirms“): Ein Pfeil lässt
  `Hangar.SlideToFamily` Plattform (`Environment/Hangar/Platform`) und Ständer
  (`Environment/ShopShips`) zusammen auf dem Boden zur Hangar-Kamera hin fahren, also zum unteren
  Bildrand hinaus (0,26 s, ease-in). Sind sie außer Sicht, zeigt der `ShopScreen` die neue Familie,
  Name, Skins, Preis und Schiff, und sie kommt von dort zurück an ihren Platz (0,34 s, ease-out),
  bei beiden Pfeilen gleich. Wie weit, rechnet der `Hangar` aus dem Sichtfeld der Kamera: bis keine
  Ecke der Bounds von Plattform und Schiff mehr über der Ebene des unteren Bildrands liegt, plus
  0,25, rund 14 Einheiten. Die Wände des Gebäudes stehen 7 neben der Mitte, die Plattform mit
  Radius 4,8 fährt zwischen ihnen. Bis zum Durchsehen fuhr sie wie im Hangar von Version 6 der Mockups zur Seite
  hinaus, dazwischen kurz senkrecht durch den Boden. Ein Tipp auf einen Pfeil während der Fahrt tut
  nichts (wie im Mockup), ein Skin wechselt weiter sofort. Schließt der Hangar mitten in der Fahrt,
  springt sie ans Ziel und zeigt die neue Familie. Die Fahrt läuft in der Zeit des Spiels. Ihr
  Sound (`PlatformSlide`, seit v1.7.0) startet mit ihr, folgt ihren Kurven und rastet nach
  0,6 s ein. Wer ihre Zeiten ändert, muss ihn neu bauen.
- **Was der Hangar sonst zeigt** (seit v1.5.1): die Münzen oben rechts, den Namen der
  Familie über den Skins und an jedem Skin-Button Ecken, solange sein Schiff auf dem
  Ständer steht, und einen Haken, sobald es gekauft ist, grün unter dem geflogenen Schiff,
  hellgrau unter den anderen (Wunsch Moritz, 18.11.2026, `ShipButton.ShowState`). Der
  `ShopScreen` setzt das für alle zwölf Buttons, auch die der ausgeschalteten Familien, bei
  jedem gezeigten Schiff, jedem Kauf und jeder Wahl.
- **Modelle sind Prefabs** in `Prefabs/Ships/2026/` (`FreeterSkin1.prefab` …, die von 2020 liegen daneben in
  `Prefabs/Ships/`), mit
  ihrem Platz auf dem Schiff: Versatz und Skalierung stecken in der Wurzel. Der
  `PlayerShip` setzt das Modell des geflogenen Schiffs unter `Playership/Ship/Body` ein, der
  `Hangar` das des gezeigten unter `Environment/ShopShips`, dort in der Mitte und auf
  `ShipData.HangarScale` (1 bei Modellen in echter Größe), beim ersten Öffnen des Hangars. Beim Tod schaltet der
  `PlayerShip` das Modell aus, beim Revive wieder an. Hat es Beine (`LandingGear` an der Wurzel), fährt er sie beim
  Start des Runs ein, draußen sind sie erst nach dem Neuladen der Szene wieder.
- **IDs:** Jedes `ShipData` hat eine ID (`AristocratSkin1` …), unter der der
  Spielstand das Schiff speichert. Eine geänderte ID verliert das Schiff in
  bestehenden Spielständen. Das Startschiff legt `ShipCatalog.StarterShip` fest, die
  Reihenfolge im Katalog ist nur die des Hangars.
- **Ein neues Schiff:** Modell-Prefab im Ordner seines Jahres in `Prefabs/Ships/` anlegen, mit dem Material `Ship.mat`, das bei
  allen dasselbe ist, und mit Beinen, deren Füße 0,394 unter dem Drehpunkt enden (siehe „ARISTOCRAT“ unter „Aufbau der Szene“), ein `ShipData` in
  `Data/Ships/` mit ID, Familie, Preis, Modell, Hangar-Größe, Flamme, Lack und abgerissenem Flügel, das `ShipData`
  in den `ShipCatalog` eintragen und einen Skin-Button mit
  `ShipButton` und dem `ShipData` in die Gruppe der Familie legen, am einfachsten einen
  vorhandenen duplizieren. Der `ShopScreen` findet ihn beim ersten Öffnen des Hangars
  von selbst. Die `ShipCatalogTests` prüfen danach die Daten.
- `m_skinButtonContainer` hat ein Kind pro Familie, in der Reihenfolge von
  `ShipFamily`.
- **Eine neue Familie** (zuletzt der FTR 500 in v1.7.1): ihr Wert in `ShipFamily`, am einfachsten am Ende. Die `ShipData` speichern
  die Familie als Nummer, weiter vorn müssten alle dahinter ihre ändern, Spielstände kennen nur die IDs der Schiffe. Der FTR 500
  steht hinter dem VAGOR, obwohl er weniger kostet (Moritz, 27.12.2026: „als letztes, also nach dem VAGOR“). Über den Skins steht
  der Name des Werts, einen mit Leerzeichen gibt ihr `ShipFamilyNames`. Dazu braucht sie einen abgerissenen Flügel, ein
  Flammen-Prefab und eine Gruppe mit drei Skin-Buttons. Daten und Buttons legen `new_family.cs` und `new_skin_buttons.cs` in
  `Recordings/Ships/Scripts/` an, die Schritte stehen dort in `Anleitung.md`.
- `PlayerShip.Ship` ist das *geflogene* Schiff, `m_shownShip` im `ShopScreen` das
  gerade im Hangar *angesehene*. Flammen und alles im Spiel gehören zum geflogenen -
  die Verwechslung zeigte früher eine falsche, neben dem Schiff schwebende Flamme.

**Antriebsflammen** sind seit v1.7.0 neu, von Claude gebaut (Moritz, 25.12.2026: „flammen kannste
erstmal so wie im look 8 machen, aber wird sich dann ändern wenn wir dann die schiffe gemacht haben“):
heller Kern, orange Flamme, weicher Schein und ein dünner Schweif. Sie liegen in `Prefabs/Ships/2026/`:
`EngineFlame` ist die Flamme einer Düse, `FlameAristocrat`, `FlameFreeter`, `FlameFtr500` und `FlameVagor` setzen sie an
die Düsen ihrer Familie, VAGOR hat zwei, der FTR 500 neben der großen zwei kleine ohne Schweif
(`EngineFlameSmall`), der ARISTOCRAT dazu eine `EngineBar`, das Lichtband hinter seiner Brücke, und der
FREETER statt der runden Flamme ein `EngineBand`. Jedes `ShipData` verweist auf die seiner Familie, die Skins
teilen sie sich. Der `PlayerShip` setzt sie neben das Modell unter `Playership/Ship/Body` und schaltet sie für
jedes Schiff gleich, nur über das GameObject: aus im Menü und im Hangar, an vom Start des Runs bis zum
Crash und wieder nach einem Revive. Weil sie erst zur Laufzeit entsteht, kann die Szene sie nicht
überschreiben. Bis v1.4.7 lagen die Flammen im `Playership.prefab`, und ein versehentlicher Override in
der Szene ließ den FREETER von v1.4.0 bis v1.4.2 ohne sichtbaren Antrieb fliegen.

- **Das Feuer** ist ein einziges Mesh ohne Partikel (`Models/Ships/2026/EngineFlame.fbx` samt `.blend`,
  714 Dreiecke). Seine Teile liegen darin in der Reihenfolge, in der sie gezeichnet werden: Schein, außen,
  Mitte, Kern. Deshalb ordnet Unity die Dreiecke beim Import nicht um („Optimize Mesh“ nur für die
  Eckpunkte). `ANIMO/EngineFlame` erkennt den Teil an der Vertexfarbe, lässt Streifen und Wülste nach
  hinten laufen, zerreißt die Spitze und dreht den Schein zur Kamera. Farben und Tempo stehen am Material.
- **Das Band des FREETER** (Moritz, 26.12.2026: „ein breiter streifen der sich nachsich nach hinten zieht“) ist dasselbe Feuer,
  nur flach und so breit wie beide Düsen (1.154 Dreiecke): mit ruhigerem Ende (`_Tongues` 0,2) und einem Schein, der als Streifen
  daneben liegt (`_GlowStraight`), nicht als Kugel darum. Sein Schweif ist 0,6 statt 0,2 breit.
- **Beim Einschalten** wächst das Feuer in 0,35 s aus der Düse (`EngineFlame.cs`), so lange braucht das
  Triebwerk im Startsound bis zur vollen Kraft. Genauso hell wird dabei die Glut an den neuen Schiffen: `EngineFlame` setzt
  dafür den globalen Shader-Wert `_EngineLight`, aus ist er 0.
- **Der Schweif** ist ein `TrailRenderer`, der 0,32 s des geflogenen Wegs zeigt. Einen Spurwechsel beginnt
  das Schiff sofort mit vollem Tempo, das gäbe eine harte Ecke. `EngineFlame` zieht deshalb in jedem Frame
  jeden Punkt zur Mitte seiner Nachbarn, so wird daraus eine Kurve (4 µs pro Schweif im Editor).
- **Gemessen** im Editor: 2,2 statt 0,9 zusätzliche Draw Calls, beim VAGOR 4,1 statt 1,9, und 884 Dreiecke
  mehr, beim VAGOR 1.662. Auf dem Handy ist noch nichts gemessen.
- **An ein neues Schiff anpassen:** ein Prefab mit einem `EngineFlame` (oder `EngineBand`) pro Düse. Platz und Größe stehen in
  echten Einheiten im Bau-Skript `flame_prefabs.cs`, es rechnet die Drehung und die Skalierung 0,085 von
  `Playership/Ship` ein. Es liegt mit dem fürs Mesh, Bildern und einem Video in
  `Space-Escaper/Recordings/Effects/`, den Ordner ignoriert Git.
- **Die von 2020** aus Partikeln (`Prefabs/Ships/FlameAristocrat.prefab` und `FlameFreeter.prefab`) zeigt der Classic Mode.

**Der Preis ist Text** (seit v1.5.1): Der Shop zeigt `ShipData.Price`, ein neuer Preis
im `ShipData` reicht. Bis dahin waren Preisschilder Bilder (`2026/PriceTag…`, davor die
Originale von v1.3 in `2021/`), das Feld `ShipData.PriceTag` ist weg. Die Bilder sind
seit Schritt 4 von v1.5.1 gelöscht.

## Spielzustand (GameState)

Nicht zu verwechseln mit dem Spielstand (`SaveData`): Seit v1.5.0 hat das Spiel einen
Zustand, `GameManager.State`, mit den Werten `Menu`, `Hangar`, `Run`, `Paused` und `Dead`
(`GameState`). Bis v1.4.13 verteilte er sich auf vier Schalter (`m_isGameStarted` im
`GameManager`, `PlayerMotor.IsRunning`, `CameraMotor.IsMoving` und
`PauseMenu.IsPaused`). Weil der erste davon nach dem Tod an blieb, zählte der Score
hinter dem Todesbildschirm weiter, bis ein Revive ihn zurücksetzte.

- **Nur der `GameManager` ändert ihn,** in den Methoden, die die Buttons aufrufen:
  `Play` (Menu → Run), `OpenHangar` und `CloseHangar` (Menu ↔ Hangar), `Pause` und
  `Continue` (Run ↔ Paused), `HandleDeath` beim Crash, gemeldet vom `PlayerMotor`
  (Run → Dead), und `RequestRevive` (Dead → Run, einmal pro Run, siehe `CanRevive`).
  Passt ein Aufruf nicht zum Zustand, etwa eine Pause außerhalb des Runs, tut er
  nichts. `ReturnToMenu` lädt die Szene neu, der Zustand beginnt dann wieder bei
  `Menu`. Mehr macht der `GameManager` seit dem Aufteilen in v1.5.0 nicht. Bis dahin
  führte er auch den Shop, den Score und die Texte der Screens.
- **„Play again“ und „Hangar“ auf dem Todesbildschirm** (seit v1.5.1, `PlayAgain` und
  `ReturnToHangar`, nur aus `Dead`) laden die Szene neu wie `ReturnToMenu` und gehen
  dann gleich weiter wie ein Tipp im Hauptmenü: `GameManager.Start` ruft `Play` oder
  `OpenHangar`. Die neue Szene liegt dann noch hinter der geschlossenen Blende, der Hangar
  öffnet also ohne eigene Blende (siehe „Übergänge“ unter „UI“). Was nach dem Neuladen kommt, merkt sich das statische Feld
  `s_reloadTarget`, es überlebt das Neuladen. In `Start` sind alle `Awake` und `OnEnable`
  der Szene gelaufen und noch kein `Update`, der Run startet also wie aus dem Menü, mit
  dem Schwenk der Kamera hinter das Schiff.
  - **Ladeframes:** Nach „Play again“ fliegt der Run erst ab dem dritten Frame der neuen
    Szene (`GameManager.IsShipFlying`, seit v1.5.2), Schiff, Kamera und Score stehen bis
    dahin. Die ersten beiden Frames bringen die Ladezeit als `Time.deltaTime` mit, gemessen
    im Editor 75 bis 114 ms je Frame, und im zweiten wiederholt Unity den Wert des ersten.
    Auf dem Handy sind es bis zu `Time.maximumDeltaTime` (0,33 s) je Frame. Bis dahin zählte
    der Run beide mit und begann rund 2 Einheiten und 0,2 s weit, sichtbar wurde das erst,
    als die Szene mit den Screens von v1.5.2 länger lud.
- **Jeder Wechsel** zeigt den Screen des Zustands (`ScreenManager.Show(GameState)`, seit v1.5.5
  mit Übergang) und setzt `Time.timeScale`, 0 nur in der Pause. Nur der Todesbildschirm kommt
  seit v1.7.0 erst 0,6 s nach dem Crash (siehe „Übergänge“ unter „UI“).
- **Hinter der Blende** (seit v1.5.5): Die Buttons zum Hangar und zurück und die, die die Szene
  neu laden (Exit in der Pause, Play again, Hangar und Menü auf dem Todesbildschirm), rufen ihre
  Methode über `ScreenManager.ChangeBehindCurtain` auf. Die Methode läuft also erst, wenn die Blende
  zu ist, 0,2 s nach dem Tipp, und wechselt dann sofort wie bisher. Der `GameManager` weiß von der
  Blende nichts, ein direkter Aufruf (Tests, Test-Menü) wechselt ohne sie. LAUNCH, Pause, Continue
  und Revive wechseln gleich mit dem Tipp.
- **Settings, Farbschemata, Credits, Achievements und Collectibles sind kein Zustand,** sondern
  Screens über Hauptmenü oder Pause, Achievements und Collectibles nur über dem Hauptmenü. Der
  Zustand bleibt dabei stehen, „Zurück“ in den Settings, den Achievements und den
  Collectibles zeigt wieder seinen Screen, „Zurück“ in den Farbschemata und den Credits die
  Settings.
- **Ereignisse,** statisch am `GameManager` wie `FloatingOrigin.WorldShifted`:
  `RunStarted`, `HangarOpened`, `HangarClosed`, `RunPaused`, `RunResumed`, `ShipCrashed`
  und `ShipRevived`. Sie kommen direkt nach dem Wechsel im selben Aufruf. Ein Tipp
  erreicht die Buttons vor allen `Update()`, beim Revive ist die Strecke also neu,
  bevor das Schiff in diesem Frame weiterfliegt. So braucht auch das `AudioSystem`, das
  den Reload überlebt, keine Referenz in die Szene.

| Wer | hört auf | und tut |
|---|---|---|
| `AudioSystem` | `RunStarted` | Spielmusik und Startsound, der Motor blendet darunter ein |
| | `RunPaused`, `RunResumed` | Motor blendet aus und wieder ein, die Musik läuft weiter (siehe „Pause“) |
| | `ShipCrashed` | Musik anhalten, Motor aus (siehe „Audio-System“) |
| | `ShipRevived` | Musik an derselben Stelle weiter, Motor an |
| `RunScore` | `RunStarted` | den Highscore merken, den der Run schlagen kann |
| | `ShipCrashed` | Münzen des Runs gutschreiben, Highscore, speichern |
| `PlayerShip` | `RunStarted` | Flamme an |
| | `ShipCrashed`, `ShipRevived` | Modell und Flamme aus und wieder an |
| `CameraMotor` | `ShipCrashed` | wackelt 0,5 s (seit v1.7.0, siehe „Kamera-Shake beim Crash“ unter „Unity-Besonderheiten“) |
| `AdaptiveResolution` | `ShipCrashed` | zählt 1,5 s lang keine Frames (seit v1.7.1, siehe „Die Auflösung regelt sich selbst“ unter „Render Pipeline: URP“) |
| `Spaceport` | `RunStarted` | schaltet sich 3 s später aus |
| `Hangar` | `HangarOpened`, `HangarClosed` | Hangar mit Hangar-Kamera oder Hauptkamera (bis v1.4.13 `CameraSwitch`, das Gebäude schaltete der `GameManager`) |
| `TileManager` | `ShipRevived` | neue Abschnitte, nur mit `m_respawnsOnRevive` (die Strecke) |
| `AchievementTracker` | `RunStarted` | den Flug zählen, freischalten, speichern (seit v1.5.3, siehe „Achievements“ unter „UI“) |
| | `ShipCrashed` | Crash und Strecke des Runs zählen, freischalten, speichern |
| | `HangarClosed` | freischalten, was die gekauften Schiffe erreicht haben |

- **Den Zustand lesen** `PlayerMotor` (fliegt nur in `Run`), `CameraMotor` (folgt in
  `Run`, bremst in `Dead`, steht sonst) und `RunScore` (zählt nur in `Run`), für den Run
  seit v1.5.2 über `GameManager.IsShipFlying`, das die Ladeframes von „Play again“
  auslässt (siehe oben). Dazu die Zurück-Buttons im `SettingsScreen`, `AchievementsScreen`
  und `CollectiblesScreen` und `RunTests`. Die übrigen Screens brauchen ihn nicht: Der `ScreenManager` schaltet sie
  ein, und sie zeigen beim Einschalten, was gerade gilt (siehe „UI“).
- **Münzen** melden sich über das statische Ereignis `Coin.Collected` (seit v1.5.0,
  bis dahin `GameManager.CollectCoin`), `RunScore` zählt sie, seit v1.5.3 auch der
  `AchievementTracker`, für die Achievements: Er schaltet dabei frei, was die Münze erreicht,
  und speichert dann gleich. Den Multiplikator rechnet
  `RunScore` aus dem Tempo (`PlayerMotor.SpeedGain`), bis v1.4.13 schickte der
  `PlayerMotor` ihn bei jeder Tempo-Stufe.
- **Neues, das auf den Spielverlauf reagiert,** meldet sich an einem Ereignis an (in
  `OnEnable`, ab in `OnDisable`) oder liest `State`, statt einen eigenen Schalter zu
  führen. Was mit dem Schiff mitläuft und `Time.deltaTime` zählt, liest `IsShipFlying`. Ein neuer Übergang ist eine Methode im `GameManager`: Zustand prüfen,
  `ChangeState`, dann das Ereignis auslösen.
- **Geprüft in v1.5.0** mit einem Klick-Durchlauf über die echten Buttons, vorher und
  nachher, mit festem Zufall und fester Bildrate: alle Übergänge, „Exit“ aus Pause und
  Tod und die Auto-Pause in jedem Zustand, 32 Schritte. Screens, Kameras,
  `Time.timeScale`, Musik, Motor, Hangar, Modell, Flamme, Revive und Crash-Stelle
  blieben gleich. Anders sind nur der Score nach dem Tod (der Bug) und der Frame des
  Pause-Tipps (siehe „Pause“).
- **Das Aufteilen** prüfte ein erweiterter Durchlauf mit eigenem Spielstand (1000
  Münzen, nur das Startschiff), 57 Schritte, auch durch den Shop (Familien, Skins,
  Kaufen, zu teuer, Auswählen) und mit Münzen, nach jedem Schritt mit allen sichtbaren
  Texten, Bildern, Modellen und dem Spielstand. Die Buttons findet er über ihren Pfad,
  das ging mit altem und neuem Code. Anders sind nur zwei Stellen: Das Modell auf dem
  Ständer entsteht erst beim ersten Öffnen des Hangars statt beim Laden, und eine
  Münze, die erst nach dem Crash gemeldet wird, behält nach dem Revive ihren Punkt
  (der Durchlauf hat das erzwungen, ob es beim Spielen vorkommt, ist nicht geprüft).
  Bis dahin nahm der Revive den Punkt zurück, der Score-Text zeigte ihn aber weiter.

## UI

Seit v1.4.10 ist jeder Screen ein eigener Canvas unter `UI`: `MainMenu`, `GameMenu`
(die Anzeige im Run), `PauseMenu`, `Settings`, `Colorways` (die Farbschemata, seit v1.5.4),
`Credits`, `Achievements` und `Collectibles` (alle drei seit v1.5.2), `Shop` und `DeathMenu`. Der
Root-Canvas
`UI` trägt den `CanvasScaler` (Referenz 450 × 800, „Expand“, siehe „Layout für alle
Seitenverhältnisse“) und den `ScreenManager`. Bis v1.4.9 lagen alle Screens auf einem
Canvas, und sechs Animatoren schoben die gerade nicht gebrauchten aus dem Bild.

- **Ein Screen ist an, während eines Übergangs zwei.** `ScreenManager.Show(GameState)` zeigt den
  Screen des Spielzustands (siehe „Spielzustand“), `ShowSettings()` die Settings,
  `ShowColorways()` die Farbschemata, `ShowCredits()` die Credits, `ShowAchievements()` die
  Achievements und
  `ShowCollectibles()` die Collectibles. Alle schalten ihn
  per `SetActive` ein und alle anderen aus, den bisherigen seit v1.5.5 erst am Ende des Übergangs
  (siehe „Übergänge“). Bis v1.5.4 wechselten sie ohne Übergang.
  Beim Start zeigt er das Hauptmenü, egal welcher Screen beim Bearbeiten an blieb.
  Gespeichert ist die Szene mit nur dem Hauptmenü an, so sieht sie im Editor aus wie beim
  Start.
  Zum Bearbeiten einen Screen einschalten, vor dem Speichern wieder nur das Hauptmenü.
  Das prüft seit v1.5.0 `SceneTests`: Ein anderer Screen wachte sonst mit der Szene
  auf, vielleicht bevor bereit ist, was er zeigt, etwa der `ShopScreen` vor dem
  `PlayerShip`, und erst danach schaltete der `ScreenManager` ihn aus.
- **Übergänge** (seit v1.5.5, Entscheidungen in Schritt 0 von v1.5.5 und nach dem Durchsehen von
  Moritz am 24.11.2026, die Zeiten wie die Plattform im Hangar von Version 6 der Mockups):
  - **Wer hereinfährt, sagt `ScreenManager.GetSide`:** Die Achievements fahren von links über das
    Hauptmenü, die Collectibles von rechts, je von der Seite ihres Buttons neben LAUNCH (Moritz:
    „Achievments kann von links reinsliden, fände ich cooler“), und die Pause von unten über den Run,
    „wie eine art tablet die man ansieht“ (Moritz). Herein in 0,34 s (ease-out), mit „Zurück“ und
    Continue auf demselben Weg hinaus (0,26 s, ease-in). Der Screen darunter zeigt dabei so viel, wie
    der darüber von ihm freilässt (sein Alpha folgt derselben Kurve), so scheinen seine hellen Teile
    nicht durch den fast deckenden Grund des oberen (98 %, gemessen rund 15 von 255 Stufen). Von der
    Pause fährt nur das Sheet (`ScreenManager.m_pauseSheet`), ihre Abdunklung auf dem Screen selbst
    blendet dabei über das Alpha ihres `CanvasRenderer` ein, das ihre Farbe aus dem Farbschema
    unberührt lässt.
  - **Die Pause lässt sich wegwischen** (Moritz, 24.11.2026: „kann man auch den pause screen mit
    touch nach unten weg wischen“): Der `PauseMenuScreen` nimmt das Ziehen überall auf dem Screen
    an, auch auf seinen Buttons, die dann nicht klicken. Auf dem Sheet nimmt sonst nichts
    Berührungen an, deshalb ist die Abdunklung dahinter ein Raycast Target. `DragPauseSheet` führt
    das Sheet mit dem Finger, nach unten bis außer Sicht, nach oben nicht über seinen Platz, und die
    Abdunklung blendet mit. Lässt der Finger los, nachdem er das Sheet ein Viertel seines Wegs gezogen
    hat oder es mit seinem Tempo in 0,2 s dorthin brächte (`IsPauseSheetSwipedAway`), geht es weiter
    wie mit Continue: Das Sheet fährt von dort hinab, mit ease-out, denn es ist schon in Bewegung, und
    der Run blendet erst ab da ein. Sonst federt es in 0,2 s zurück (`SettlePauseSheet`). Ruht der
    Finger vor dem Loslassen länger als 0,1 s, zählt sein Tempo nicht.
  - **Alle anderen Wechsel blenden** in 0,2 s ineinander (ease-in-out): Hauptmenü, Run, Pause und
    Tod untereinander und seit dem Durchsehen auch Settings, Farbschemata und Credits (Moritz:
    „settings und credits könnten auch einfach überblenden“, die Farbschemata gleich mit, sie gehören
    zu den Settings wie die Credits). Bis dahin fuhren alle Screens über einem anderen von rechts
    herein. Der Screen oben, der spätere im UI, blendet mit der Kurve, der darunter zeigt durch
    dessen Grund genau, was der obere nicht zeigt (`ScreenManager.GetAlphaBelow`, geprüft von
    `ScreenFadeTests`). Einfaches Überblenden ließe hinter zwei fast deckenden Gründen in der Mitte
    ein Viertel der Welt durchscheinen, so bleibt es bei den 2 % eines Grunds. Liegt oben ein Screen
    ohne Grund, etwa die Spielanzeige über der Welt, ist es einfaches Überblenden.
  - **Der Todesbildschirm wartet 0,6 s** (seit v1.7.0, Moritz, 24.12.2026: „damit man kruz die
    explosion noch ein bisschen mehr sieht“), denn er dunkelt die Welt ab. So lange bleibt die
    Spielanzeige stehen, nimmt aber keine Tipps mehr an (`k_DeathScreenDelay`,
    `WaitForDeathScreen`). Kommt vorher ein anderer Screen, etwa der des Runs nach einem Revive,
    fällt der Todesbildschirm aus, und die Spielanzeige nimmt wieder Tipps an.
  - **Jeder Screen hat eine Canvas Group** für Alpha und Tipps. Der Screen, der geht, nimmt sofort
    keine Tipps mehr an, der neue gleich. Ein Wechsel mitten in einem Übergang beendet den laufenden
    sofort. Am Ende ist der alte aus und der neue in Ruhe: Alpha 1, an seinem Platz, nimmt Tipps an.
    So ist er auch gespeichert, das prüft `SceneTests`.
  - **Die Blende** (`UI/Curtain`) deckt den Screen im Grund des Farbschemas: ein Canvas mit Raycaster,
    Canvas Group und einem deckenden `Plate` (Faktor 640) mit `ColorwayTint` in der Rolle Grund,
    gespeichert aus. `ChangeBehindCurtain` schließt sie in 0,2 s (ease-in), macht den Wechsel und
    öffnet sie in 0,3 s (ease-out). Sie verdeckt den Schnitt der Kamera zum Hangar und das Laden der
    Szene, jede Szene beginnt hinter ihr, auch beim Start der App. Was hinter der geschlossenen
    Blende wechselt, wechselt ohne Übergang. Solange sie zugeht, fängt sie die Tipps ab, so kommt ein
    Wechsel nur einmal. Dafür sortiert ihr Canvas über den Screens (Override Sorting, Order 1):
    Treffer verschiedener Raycaster sortiert Unity zuerst nach der Sortierung ihres Canvas, bei
    gleicher danach, wann der Raycaster angemeldet wurde. Die Screens haben keinen gemeinsamen
    Raycaster, und die Blende geht nach dem Screen an, den sie verdeckt, ohne eigene Sortierung lag
    sie in der Liste also hinter ihm (gefunden vom Test der Übergänge). Wie jeder Screen nimmt sie
    Tipps erst an, wenn sie einmal gezeichnet ist, einen Frame nach dem Einschalten.
  - **In unskalierter Zeit,** denn die Pause fährt bei stehender Zeit herein, und die Settings öffnen
    auch aus ihr. Ein Frame zählt dabei höchstens 1/30 s, so überspringt kein Ruckler einen
    Übergang, auch nicht die Ladeframes nach dem Neuladen (siehe „Play again“ unter „Spielzustand“).
    Continue setzt den Run sofort fort, die Pause sinkt dabei noch 0,26 s hinab.
  - **Für Tests** meldet `ScreenManager.IsChanging`, ob ein Übergang oder die Blende läuft, `RunTests`
    tippt erst danach (siehe „Tests“).
  - Gemessen im Editor: Während eines Übergangs bauen die beiden Canvases in jedem Frame neu, je rund
    0,006 ms, danach stehen sie wieder. Die Draw Calls der Screens in Ruhe sind gleich geblieben.
- **Jeder Screen hat eine Komponente mit seinem Namen und `Screen` dahinter** (seit
  v1.5.0), etwa `MainMenuScreen` am `UI/MainMenu`. Sie verbindet die Buttons ihres
  Screens in `OnEnable` und löst sie in `OnDisable`, eine Zeile pro Button
  (`m_startButton.onClick.AddListener(m_gameManager.Play)`). Was ein Button tut, steht
  also in der Komponente seines Screens, im Inspector des Buttons steht nichts mehr.
  Die Screens erreichen `GameManager`, `ScreenManager` und den Rest über Referenzen im
  Inspector, wie die meisten Skripte hier. Die Skin-Buttons im Hangar tragen dazu je
  einen `ShipButton` mit ihrem Schiff (siehe „Shop“). Ein neuer Button bekommt ein
  Feld in der Komponente seines Screens und je eine Zeile in `OnEnable` und
  `OnDisable`.
- **Die Komponente zeigt auch, was auf ihrem Screen steht** (seit v1.5.0, bis dahin
  setzte der `GameManager` alle Texte): Hauptmenü (Münzen, Highscore, seit v1.5.3 die Zahl
  an der Medaille), Pause (Zeit, Score, Münzen, Highscore und Strecke des Runs, seit v1.5.1)
  und Todesbildschirm (Zeit, Score, „NEW HIGHSCORE“, Münzen, Strecke, Revive-Button nur,
  solange der Run ihn noch hat, seit v1.5.3 die Karte mit dem, was der Run freigeschaltet
  hat) setzen ihre Texte beim Einschalten, aus dem Spielstand, dem `RunScore` und dem
  `AchievementTracker`, das Hauptmenü auch bei `AchievementTracker.Unlocked`. Die
  Spiel-UI folgt dem `RunScore` in `LateUpdate`, also mit dem Score dieses Frames, und
  setzt einen Text nur, wenn sich seine Zahl ändert. Steigen die Münzen, poppt das
  Icon. Seit v1.5.3 hört auch sie auf `AchievementTracker.Unlocked`, für das Popup im Run. Der
  `ShopScreen` führt den Shop selbst (siehe „Shop“).
- **Zeit, Strecke und Highscore des Runs** zählt der `RunScore` (seit v1.5.1): die Zeit
  nur im Run, die Strecke als Tempo mal Frame-Zeit statt aus der Position, die der
  Floating Origin zurückrückt (eine Einheit ist ein Meter), und den Highscore vom Start
  des Runs. Den braucht „NEW HIGHSCORE“, denn ab dem ersten Crash steht im Spielstand
  schon der Score dieses Runs. Der allererste Run hat keinen Highscore zu schlagen.
- **Einblendungen im Run** (seit v1.5.1): Alle 100 Punkte zeigt die Spiel-UI 2,5 s lang
  die Leiste bis zum Highscore (`m_highscoreBarStep` im Inspector), hat der Run ihn
  geschlagen, einmal „NEW HIGHSCORE!“, seit v1.7.0 mit einem leisen Sound. Im ersten Run nach dem Start der App steht „SWIPE
  TO CHANGE LANES“ über dem Schiff, bis zum ersten Wischer oder 6 s lang, seit v1.7.0 höchstens
  bis zum Crash, sonst läge es über der Explosion. Seit v1.5.3 kommt
  unter der Leiste 2,5 s lang, was der Run an Achievements freischaltet (siehe „Achievements“).
  Die Zeiten laufen über `Time.time`, sie stehen in der Pause also still. Gespeichert sind
  alle vier ausgeschaltet, `LayoutTests` prüft sie trotzdem, er schaltet in seiner Kopie alles
  ein. Seit v1.5.5 bewegen sie sich wie in Version 6 der Mockups (siehe „Bewegungen“): Leiste,
  „NEW HIGHSCORE!“, Popup und Wisch-Hinweis fallen in 0,5 s 14 Einheiten von oben herein und werden
  dabei sichtbar (`DropEffect` mit Canvas Group, `drop` im Mockup). Nach ihrer Zeit steigen sie in
  0,3 s wieder hinauf und blenden aus (ease-in, nach dem Durchsehen von Moritz, das Mockup zeigt das
  Gehen nicht). Eine Leiste, die noch zu sehen ist, bleibt stehen und bleibt nur länger, eine, die
  gerade geht, kommt zurück. Das nächste Popup der Achievements kommt, wenn das vorige draußen ist,
  und schlägt der Run den Highscore, steigt die Leiste hinaus, während „NEW HIGHSCORE!“ hereinfällt.
  Die Pfeile des Wisch-Hinweises pendeln in 1,2 s 5 Einheiten zu jeder Seite (`SwayEffect`, `sway`
  im Mockup). Ihr Bild liegt dafür in einem Kind `Image` unter
  `SwipeHint/Content/Icon`, denn `Icon` steht in einer Layout-Gruppe, die seine Position beim
  nächsten Layout wieder setzen würde. Beides läuft in der Zeit des Spiels und steht in der Pause.
- **Credits** (seit v1.5.2, Vorlage Version 6 der Mockups): geöffnet über die Zeile
  „Credits“ unter INFO in den Settings, die ganze Zeile ist der Button, ihr Label dunkelt
  beim Tippen ab wie der Schalter der Zeilen darüber. „Zurück“ zeigt die Settings. Der Kopf
  ist der der Settings, darunter rollt `CreditsRoll` den Inhalt mit 60 Einheiten pro Sekunde
  durch einen Ausschnitt (`Credits/SafeArea/Roll`), in unskalierter Zeit, denn die Settings
  öffnen auch aus der Pause. Die Rolle beginnt unter dem Ausschnitt und dort wieder, sobald
  alles oben hinaus ist, auf 20:9 nach rund 68 s.
  - **Wischen:** Der Ausschnitt ist eine `ScrollRect` ohne Grenzen (Unrestricted). Ein
    Wischer schiebt die Rolle, solange der Finger liegt, steht sie, danach läuft sie von dort
    weiter. Springt sie, ist nichts von ihr im Ausschnitt: vom Ende an den Anfang und nach
    einem Zug über den Anfang hinaus zurück auf ihn.
  - **Weiche Ränder:** Die `RectMask2D` des Ausschnitts blendet oben und unten aus. Unity
    blendet über die halbe `softness` aus, 190 ergeben also 95 Einheiten, im Mockup sind es
    Verläufe von 80 und 110. Mit 80 wie im Mockup war das Ausblenden kaum zu sehen.
  - **Inhalt** (Moritz, 18.11.2026): Logo, „A GAME BY ANIMO GAMES“, die Abschnitte CURRENT
    TEAM, PREVIOUS CONTRIBUTORS, THIRD-PARTY ASSETS und MADE WITH, je Eintrag Name und
    Rolle, dann die Lizenzen und „THANK YOU FOR PLAYING“ mit dem Schiff. Die Abschnitte
    stehen genauso oben in der README, eine Änderung braucht also beide (`CreditsTests`).
    Liberation Sans steht dabei, weil TextMesh Pro mit ihr fehlende Zeichen zeichnet (siehe
    „Texte“), die Sounds von 2020 brauchen vorerst keine Nennung (Moritz, 18.11.2026).
  - **Lizenzen:** die vollen Texte, die die Schriften (SIL Open Font License) und die Symbole
    (Feather: MIT, Lucide: ISC) in der App verlangen, mit den Copyright-Zeilen der vier
    Schriften. Sie stehen nur im Spiel und in den Dateien neben Schriften und Symbolen, je
    ein Text pro Absatz, so lässt die Maske die Absätze außerhalb des Ausschnitts weg. Gebaut
    wurden sie aus genau diesen Dateien. Von der Lizenz von Lucide gilt nur der ISC-Teil, die
    angehängte MIT-Lizenz betrifft die Symbole, die Lucide von Feather übernommen hat,
    Pokal und Blatt sind nicht darunter.
  - **Das Display bleibt an** (seit v1.7.1): Der `CreditsScreen` stellt `Screen.sleepTimeout` auf `NeverSleep` und beim Verlassen
    zurück auf den Wert davor. Auf dem Handy ist das noch nicht geprüft.
  - **Gemessen** im Editor: Draw Calls nur des UI 4 bis 5, je nach Stelle der Rolle. Der
    Canvas baut beim Rollen in jedem Frame neu, im Mittel 0,006 ms.
- **Achievements** (der Screen seit v1.5.2, die Achievements selbst seit v1.5.3, Vorlage
  Version 6 der Mockups): geöffnet über die Medaille neben LAUNCH im Hauptmenü, „Zurück“
  zeigt den Screen des Zustands, also das Hauptmenü. Die 12 Achievements hat Moritz
  festgelegt (19.11.2026: „Die 12 reichen fürs erste mal“), Titel, Ziele und Münzen sind von
  ihm, die Beschreibungen von mir. Nach dem Ansehen passten ihm Beschreibungen, Symbole („fürs
  erste in ordnung so“) und die Größe der Titel. Die vier der Collectibles (BOOKWORM,
  CARTOGRAPHER, FORAGER, COLLECTOR) sind „später“, bis die Collectibles mit v1.8.0 kommen.
  SPACE ACHIEVER zählt die 11 anderen, wartet also auf sie und ist bis dahin auch „später“
  (Moritz, 19.11.2026).
  - **Daten:** ein `AchievementData` pro Achievement in `Data/Achievements/`, mit ID, Titel,
    Beschreibung, Symbol, dem, was es zählt (`AchievementGoal`), Ziel, Fortschritt, Münzen und
    „später“. Beschreibung und Fortschritt sind seit v1.6.0 Schlüssel in den Dateien der Sprachen,
    `{0}` in der Beschreibung ist das Ziel (`Fly {0} m in one run`), der Fortschritt nennt die
    Einheit (`achievements.progressInMeters`). Der `AchievementCatalog` daneben hat sie in der
    Reihenfolge des Screens. Die ID
    ist der Schlüssel im Spielstand (siehe „Spielstand“). HOARDER und SPACE ACHIEVER zählen
    alle Schiffe und alle anderen Achievements, die es gibt, ihr Ziel im Asset bleibt 0.
  - **Regeln** in der einfachen Klasse `AchievementProgress`: Fortschritt, Ziel, Zustand
    (`AchievementState`: unterwegs, abholbar, abgeholt, später), Freischalten und Anteil,
    geprüft von `AchievementProgressTests`. Zählen, freischalten und auszahlen tut der
    `AchievementTracker` unter `Systems` (siehe „Spielzustand“): beim Start jedes Runs, bei
    jeder Münze, während des Flugs, sobald der Run den längsten bisher überholt (in
    `LateUpdate`, bei kürzeren Runs tut er dort nichts), beim Crash, beim Schließen des Hangars
    (dort kauft man das letzte Schiff) und beim Laden der Szene (für einen Spielstand, der schon
    etwas erreicht hat). Was mitten im Run freischaltet, speichert er gleich, das kommt pro
    Achievement einmal vor. SPACE ACHIEVER schaltet im selben Aufruf frei wie das letzte der
    anderen. Was neu freigeschaltet ist, meldet `AchievementTracker.Unlocked`, mit den gerade
    freigeschalteten. Hauptmenü und Spielanzeige hören darauf, denn sie gehen beim Wechsel des
    Zustands an, vor dem Ereignis des `GameManager`, das das Freischalten auslöst. Der
    Todesbildschirm hört seit v1.7.0 nicht mehr mit: Er kommt 0,6 s nach dem Crash, da ist alles
    gezählt.
  - **Kopf:** der der Settings, der lange Titel wie im Mockup in 20 statt 24. Rechts zeigt ein
    Ring den Anteil der freigeschalteten an allen 12, abgeholt oder nicht (im Mockup 3 von 6
    als 50 %), abgerundet, 100 % heißt also alle (`Achievements/SafeArea/Progress`):
    `ProgressRing` (4 Pixel pro Einheit) in 16 % Weiß und darüber dasselbe Bild in Grün,
    radial gefüllt im Uhrzeigersinn von oben (`Image.Type.Filled`). Die Füllung endet gerade,
    zwei kleine `Plate` geben ihr die runden Enden des Mockups, der Screen setzt die zweite ans
    Ende der Füllung. Ohne Freigeschaltetes sind beide aus.
  - **Liste:** `Achievements/SafeArea/Scroll` wie die Liste der Settings, eine senkrechte
    `ScrollRect` auf „Clamped“ mit `RectMask2D`, 114 unter der Safe Area bis an ihren unteren
    Rand, nach dem letzten Eintrag 24 Luft. Mit 12 Einträgen lässt sie sich auf jedem Display
    ziehen, beim Öffnen steht sie oben.
  - **Einträge:** einer pro Achievement in der Szene, sein `AchievementEntry` verweist auf
    sein `AchievementData` und zeigt es in seinem Zustand, in dessen Farben (`AchievementLook`,
    die vier hält der Screen): unterwegs mit der Belohnung rechts und darunter der Leiste mit
    dem Stand (nicht bei einem Ziel von 1), abholbar in Bernstein mit dem grünen CLAIM-Button
    darunter, abgeholt mit grünem Symbol und Haken, später ausgegraut mit „SOON“ an der Ecke
    wie auf den Kacheln der Collectibles. Beim Öffnen sortiert der Screen sie: abholbar,
    unterwegs, später, abgeholt, in jedem Zustand in der Reihenfolge des Katalogs. CLAIM zahlt
    aus, speichert sofort und klingt wie eine Münze. Der Eintrag zeigt dann den Haken an seinem
    Platz, so springt die Liste nicht unter dem Finger. Grund und Rahmen liegen als
    `Background` und `Border` außerhalb des Layouts wie in den Settings (siehe „Maße aus den
    Mockups“).
  - **Titelzeile:** rechts ein Kasten `Side`, so breit wie die Belohnung, darin Belohnung oder
    Haken. So hat der Titel in jedem Zustand denselben Platz, auch in `LayoutTests`, das alles
    auf einmal einschaltet. Die Titel sind 12,5 statt 15 groß, ihr Buchstabenabstand im selben
    Verhältnis (Moritz, 19.11.2026: „wenn die titel zu lang sind, dann machen wir die font
    größe eben etwas einheitlich kleiner“). Bei 15 passten LIFTOFF! WE HAVE A LIFTOFF! und
    IT’S WORKING! IT’S WORKING! nicht, am knappsten ist jetzt IT’S WORKING mit 228 von 230
    Einheiten. Der Apostroph ist der typografische, alle drei Schriften haben ihn.
  - **Szene und Daten zeigen dasselbe:** Der Eintrag nimmt Titel, Beschreibung, Symbol und
    Belohnung beim Öffnen aus seinem `AchievementData`, die Beschreibung in der Sprache der UI. Die Szene hält dieselben Texte, damit
    `LayoutTests` misst, was das Spiel zeigt, `SceneTests` prüft, dass sie übereinstimmen.
  - **Ein neues Achievement:** ein `AchievementData` anlegen und in den Katalog eintragen, im
    Screen einen Eintrag duplizieren, ihm das neue `AchievementData` geben und Titel,
    Beschreibung, Symbol und Belohnung (auch die im CLAIM-Button, ab 1000 mit Trennern wie „+1,000“)
    angleichen, den Kasten
    `Side` so breit wie die Belohnung. Seine Beschreibung bekommt einen Text in jeder Sprache.
    Zählt es etwas Neues, bekommt `AchievementGoal` einen
    Wert am Ende (die Assets speichern seine Nummer) und `AchievementProgress.GetProgress`
    einen Fall. Ist sein Titel zu lang, meldet es `LayoutTests`.
  - **Medaille:** die Zahl der abholbaren Belohnungen an ihrer Ecke wie im Mockup, Bernstein
    mit einem Ring von 3 in der Farbe des Grunds, Exo 2 Bold 14, 8 über die Ecke hinaus, ohne
    etwas zum Abholen aus (`MainMenu/SafeArea/Bottom/AchievementsButton/RewardsBadge`).
  - **Im Run** (Wunsch Moritz, 19.11.2026: ein Popup „ähnlich wie highscore anzeige alle paar
    hundert“): Was der Run freischaltet, zeigt die Spielanzeige 2,5 s lang 14 Einheiten unter
    der Leiste zum Highscore, wie die Spalte der Einblendungen in Version 6
    (`GameMenu/SafeArea/AchievementPopup`). Der Platz ist fest, so springt nichts, wenn beide
    zugleich kommen. Rahmen, Grund und Leuchten sind die der Leiste, Medaille, „ACHIEVEMENT
    UNLOCKED“, Titel und Belohnung die der Karte des Todesbildschirms, in Bernstein und Weiß. Es
    ist 330 statt 300 breit wie die Leiste, sonst stieße „+1000“ ans Label. Seit v1.5.5 fällt es
    herein und steigt wieder hinaus wie die Leiste (siehe „Einblendungen im Run“). Mehrere kommen
    nacheinander, in der Pause steht die Zeit. Beim Start des Runs kommen LIFTOFF, IT’S WORKING
    und IT’S JUST AN EMPTY CUP, mitten im Run FLY AWAY und MONEY, MONEY, MONEY. Was erst der
    Crash freischaltet (ANOTHER HAPPY LANDING), zeigt nur die Karte: Die Spielanzeige steht dann
    zwar noch, nimmt aber nur an, was im Zustand `Run` freischaltet, nach einem Revive kommt es also
    nicht noch einmal. Dazu klingt
    `AchievementUnlocked` aus der `AudioBank`, seit v1.7.0 ein eigener Sound (siehe „Audio-System“). Ob jedes Achievement
    hineinpasst, prüft `LayoutTests`.
  - **Todesbildschirm:** die Karte „ACHIEVEMENT UNLOCKED“ des Mockups unter den Kacheln
    (`DeathMenu/SafeArea/Top/UnlockedCard`), sobald der Run etwas freigeschaltet hat, auch vor
    einem Revive: das erste mit seiner Belohnung, mehr als eins zählt das Label als „· +1“. Ihr
    Titel ist 13,5 statt 16. `Top` reicht dafür bis 466 unter die Safe Area. Auf 16:9 bleiben
    bis REVIVE 24 Einheiten, auf dem Tablet mit Balken 12. Dass die Karte auf allen zehn
    Displays über REVIVE bleibt und jedes Achievement auf sie passt, prüft `LayoutTests`. Seit
    v1.5.5 fällt sie kurz nach dem Screen herein wie die Einblendungen im Run, 0,4 s nach ihm,
    „NEW HIGHSCORE“ schon nach 0,25 s (`DropEffect` mit Wartezeit, Moritz: „find ich gut, setz es
    um“), jedes Mal, wenn der Screen kommt, auch nach einem Revive.
  - **Gemessen** im Editor in v1.5.3: Draw Calls nur des UI im Screen 6 wie in v1.5.2, auf
    dem Todesbildschirm mit Karte 3, im Hauptmenü mit Zahl an der Medaille 5 statt 3 (Exo 2
    ist dort eine Schrift mehr, und die Zahl liegt zwischen Bildern), im Run mit dem Popup 5
    statt 4, mit Leiste und Popup 7 wie mit der Leiste allein. Der Canvas baut nicht
    neu, solange die Liste steht (gemessen in v1.5.2, der Screen hat kein `Update`, er ändert
    sich nur beim Öffnen, beim Ziehen und beim Abholen).
- **Collectibles** (seit v1.5.2, Layout aus Version 6 der Mockups): geöffnet über das Paket
  neben LAUNCH im Hauptmenü, „Zurück“ zeigt den Screen des Zustands, also das Hauptmenü. Die
  Collectibles selbst kommen erst mit v1.8.0 (Moritz, 19.11.2026: „keine actuals ... sonder
  nur so platzhalter aalso ausgegrautet boxen mit soon“), der Screen zeigt deshalb nur ihre
  Plätze.
  Der Kopf ist der der Achievements, sein Ring leer, „0%“ ausgegraut. Darunter je Abschnitt
  (LOGBOOKS, STAR-SYSTEM CARDS, PLANTS) Symbol, Name und „0 / 5“, „0 / 3“ oder „0 / 2“,
  ausgegraut wie alles, was später kommt. Die Karten sind drei statt zwei wie im Mockup und
  stehen über den Plants statt darunter (Moritz, 19.11.2026). Je Abschnitt folgt eine Reihe
  Kacheln, eine pro Collectible: wie die eines noch nicht gefundenen im Mockup, mit Schloss,
  aber ohne „Not found“ darunter, und mit „SOON“ an der Ecke, wo das Mockup „NEW“ zeigt.
  Außer Zurück nimmt nichts Tipps an. Die Abschnitte passen auf jedes Display, eine Liste zum
  Scrollen braucht es nicht. Gemessen im Editor: Draw Calls nur des UI 3, der Canvas baut nie
  neu.
- **Farbschemata** (seit v1.5.4, Moritz, 23.11.2026: ein eigener Screen, englische Namen,
  „Classic bleibt Classic“): sechs zur Wahl, TOXIC (bis dahin „Giftig“, das Schema einer
  Neuinstallation), CLASSIC (das Orange von 2020), MIDNIGHT, NEBULA, LAGOON und PASTEL (die
  vier aus Version 5 der Mockups). CLASSIC gilt nur für die neue UI, der Classic Mode zeigt
  die UI von 2020 selbst, beides ist getrennt (Moritz). Von CLASSIC hat er nur die Farbe der Blende. Geöffnet über die Zeile COLORWAY
  unter GAME in den Settings, sie zeigt den Namen des gewählten in seiner Leuchtfarbe. „Zurück“
  zeigt die Settings.
  - **Daten:** ein `ColorwayData` pro Schema in `Data/Colorways/` mit ID (der Schlüssel im
    Spielstand), Titel, Grund, Leuchtfarbe samt Schatten und Text darauf, Sternenlicht samt
    Text darauf und den Bildern beider Leuchten. Platten, ihr Text und die Grautöne sind in
    jedem Schema gleich. Der `ColorwayCatalog` hat sie in der Reihenfolge des Screens, das
    erste ist das einer Neuinstallation. Die Farben der vier aus Version 5 stehen dort unter
    Tweaks („palette“). CLASSIC hat einen dunklen Grund im Blaugrau der Platten von 2020
    (`#0c1013`), als Leuchtfarbe die Mitte ihrer orangen Buttons (`#ff6a00`) und als
    Sternenlicht das Gold der Reiter „Paused“ und „Settings“ (`#ffc93d`).
  - **Rollen:** Der `ColorwayManager` unter `Systems` kennt das gezeigte Schema (`Current`,
    aus dem Spielstand) und meldet einen Wechsel (`ColorwayChanged`). Er wacht vor dem Rest
    der Szene auf (`DefaultExecutionOrder(-100)`), so findet jeder Screen das Schema schon beim
    Einschalten. An jedem farbigen Element sitzt ein `ColorwayTint` mit einer `ColorwayColor`:
    die Rolle (`ColorwayRole`, `Fixed` für eine feste Farbe), die Deckkraft wie in den
    Mockups, deckend gemischt oder durchsichtig, über dem Grund des Schemas oder über der Welt
    und wie viel Weiß dazwischen liegt. Der Tint färbt beim Einschalten und bei jedem Wechsel.
    Was Skripte nach Zustand färben, trägt die Rollen selbst: die vier `AchievementLook`,
    `OnOffButton`, `ToggleSwitch`, `SelectOrBuyButton` und seit v1.6.0 `LanguageButton`. `SelectOrBuyButton` setzt seine Farben bei jedem
    Einschalten neu, denn der Hangar zeigt sein Schiff nur beim ersten Öffnen und nach einem
    Tipp.
  - **Durchsichtiges** rechnet `ColorwayColor.GetLinearAlpha` für den Grund jedes Schemas um
    (siehe „Transparenz im linearen Farbraum“): auf das Alpha, bei dem Unitys Mischung im
    linearen Licht so hell ist wie die des Browsers, gemessen an der relativen Luminanz. Über
    einem helleren Grund braucht es mehr, über LAGOON rund 1,7-mal so viel wie über TOXIC. Was
    über der 3D-Welt liegt (Hauptmenü, Spielanzeige außerhalb ihrer Leisten, Hangar, Pause),
    rechnet mit dem Dunkel des Weltraums, `#050607` in jedem Schema. Ausgegrautes ist deckend
    gemischt, 40 % über dem Grund, in den Settings über dem Weiß ihrer Abschnitte (7 %).
  - **In der Szene steht TOXIC.** Die Rollen wurden in v1.5.4 aus den Farben der Szene
    ermittelt, 262 Elemente, und jede ergibt in TOXIC genau die Farbe von davor. Ein neues
    farbiges Element bekommt einen `ColorwayTint` mit seiner Rolle. Fehlt er bei einer Farbe
    von TOXIC, meldet es `SceneTests`.
  - **Leuchten:** Ihr Alpha ist für ihre Farbe gebacken (siehe „Leuchten“ unter „Look aus den
    Mockups“), jedes Schema hat deshalb eigene Bilder, nach ihrer Farbe benannt, gefüllt für
    die Leuchtfarbe, nur außen für das Sternenlicht. MIDNIGHT nutzt `PlateGlowAmber` mit, PASTEL
    `PlateGlowCream` von LAGOON, die Farben liegen zu nah beieinander. Gebacken mit Python aus
    einem weichgezeichneten `box-shadow` um die Platte (204 Pixel, 2 Pixel pro Einheit, Kante
    60,5 und 60 Pixel vom Rand, Radius 40, Gauß mit 32 und 29 Pixeln, Deckkraft 0,66 und 0,44,
    die Luminanz umgerechnet wie oben). Das Modell trifft `PlateGlow` und `PlateGlowAmber` im
    Mittel auf unter eine Stufe. Ein Tint mit „Is Glow“ nimmt das Bild seiner Farbe, sein
    Alpha bleibt dabei, wie es ist.
  - **Screen:** Kopf wie die Credits, darunter die Karten untereinander (Moritz, 23.11.2026: „die
    volle breite sozusagen fast ausnutzen“), so breit wie die Abschnitte der Settings, 80 hoch und
    12 auseinander. Jede zeigt die Hauptfarben ihres Schemas (`ColorwayCard`, Moritz: „die 2-3 main
    farb kombis“): Sie steht in seinem Grund, vorn je ein Punkt in seiner Leuchtfarbe und seinem
    Sternenlicht, dahinter der Titel. Die gewählte hat einen Rahmen in ihrer Leuchtfarbe und rechts
    einen Haken. Ein Tipp wählt, speichert sofort und färbt die ganze UI um, den Screen selbst
    gleich mit. Untereinander stellt sie die Layout-Gruppe `Cards`, senkrecht in ihre Mitte
    (Moritz, 23.11.2026: „vertikal zentirert“). Sie reicht von 94 unter der Safe Area bis 16 über
    deren unteren Rand, so bleibt über den Karten bis zur Linie unter dem Titel so viel Platz wie
    unter ihnen, auf 16:9 je 91 Einheiten, auf 20:9 je 191. Das tut sie, sobald der Screen an ist,
    in der gespeicherten Szene liegen die Karten deshalb übereinander in ihrer Mitte. Die Karten
    passen auf jedes Display. Gemessen im Editor: Draw Calls nur des UI 2.
  - **Ein neues Schema:** ein `ColorwayData` mit Farben und Leuchten (neue Bilder aus dem
    Modell, in den Atlas) in den Katalog, im Screen eine Karte duplizieren und ihr das Schema
    geben, die Layout-Gruppe stellt sie unter die anderen. `ColorwayCatalogTests` prüft danach
    Daten und Kontraste, `SceneTests` die Karten. Gerechnet passen sieben Karten noch auf jedes
    Display (632 der mindestens 666 Einheiten zwischen Kopf und unterem Rand), acht nicht mehr. Das meldet dann
    `LayoutTests`, und die Karten brauchen eine Liste zum Scrollen wie die Achievements.
- **Sprachen** (seit v1.6.0, Entscheidungen in Schritt 0 von v1.6.0): Englisch und Deutsch, mit
  eigenem Code statt Unitys Paket Localization (Moritz, 25.11.2026: „ja dann machen wir eigenen
  code weg“). Das Paket brächte Addressables, Newtonsoft Json und Asset Bundles in den Build,
  startete asynchron und setzte über Addressables die Berechtigung INTERNET.
  - **Daten:** ein `LanguageData` pro Sprache in `Data/Languages/` mit ID (der Schlüssel im
    Spielstand, ihr Sprach-Tag), der Systemsprache eines Handys, das in ihr startet, und ihren
    Texten, einer JSON-Datei mit einem flachen Objekt aus Schlüssel und Text
    (`"settings.title": "SETTINGS"`). Der `LanguageCatalog` daneben hat Englisch zuerst, den
    Standard für Handys in anderen Sprachen und für jeden Text, der einer Sprache fehlt.
  - **Lesen:** `FlatJson`, ein kleiner eigener Parser, denn `JsonUtility` kann keine Dictionaries.
    Ein Fehler in einer Datei nennt Zeile und Spalte. `LanguageTexts` hält die Texte einer Sprache
    mit denen des Standards dahinter, ein unbekannter Schlüssel zeigt sich selbst.
  - **Wahl:** Der `LanguageManager` unter `Systems` kennt die gezeigte Sprache (`Current`) und
    meldet einen Wechsel (`LanguageChanged`), wie der `ColorwayManager` und wie er vor dem Rest der
    Szene (`DefaultExecutionOrder(-100)`). Bis eine Sprache gewählt ist, nimmt er die des Handys
    (`Application.systemLanguage`) oder Englisch. Die Texte liest er nur bei einem Wechsel, ein
    Neuladen der Szene behält sie. `LanguageManager.Get(key)` gibt den Text eines Schlüssels.
  - **In den Settings** hat die Zeile LANGUAGE unter GAME einen Button je Sprache, EN und DE, mit
    einem `LanguageButton` (Moritz, 25.11.2026: „ein tipp einfach“). Ein Tipp wählt seine Sprache
    (`LanguageManager.Choose`), der Spielstand speichert sie sofort, und jedes `LocalizedText`, das
    an ist, zeigt gleich ihre Texte, die übrigen beim nächsten Einschalten. Der Button der gezeigten
    Sprache steht in der Leuchtfarbe wie LAUNCH, der andere weiß wie die übrigen Buttons. Das färbt
    der `SettingsScreen` beim Einschalten und bei jedem Wechsel über die Rollen des Buttons, wie
    SELECT im Hangar. Bis v1.6.0 war die Zeile ausgegraut, mit „SOON“.
  - **Texte:** An einem festen Text sitzt ein `LocalizedText` mit seinem Schlüssel, er setzt den
    Text beim Einschalten und bei jedem Wechsel, über `text`, das einen gleichen Text nicht neu
    aufbaut (`SetText` baut immer neu). In der Szene steht Englisch, das prüft `SceneTests`.
  - **Was Skripte setzen,** geht über das `LocalizedText` des Texts: `Show(key)` zeigt einen
    anderen Schlüssel (ON und OFF, SELECT), `Show(key, a, b)` einen mit Zahlen und `ShowNumbers(a, b)`
    dieselben mit neuen Zahlen. Die Formate stehen in der Sprache
    (`"death.runEnded": "RUN ENDED · {0}:{1:00}"`), die Zahlen füllt `NumberFormat` mit den
    Trennern der Sprache ein (`number.groupSeparator`, `number.decimalSeparator`: „9,142“ und „9.142“,
    „×1,4“), in einen Puffer, den TextMesh Pro über `SetCharArray` nimmt, ohne neuen String. `SetText`
    kennt weder die Trenner einer Sprache noch Tausender. Bei einem Wechsel der Sprache zeigt das `LocalizedText` sein neues
    Format mit denselben Zahlen. In der Szene steht ein Beispiel auf Englisch (`RUN ENDED · 2:05`, `1,938 m`). Ein Skript,
    das den Text färbt, erreicht ihn über `LocalizedText.Text`, auch vor dessen `Awake`. Auch reine
    Zahlen gehen so, mit Formaten unter `number`: `number.whole` („{0}“: Score, Münzen, Highscore),
    `number.gain` („+{0}“: Münzen des Runs, Belohnungen), `number.time` („{0}:{1:00}“),
    `number.multiplier` („×{0:0.0}“) und `number.percent` („{0}%“, auf Deutsch „{0} %“ mit
    geschütztem Leerzeichen wie nach DIN 5008). Kein Skript schreibt Zahlen mehr mit `SetText`, einen Text mit
    Ziffern ohne Schlüssel meldet `SceneTests`. Setzt kein Skript die Zahlen eines Formats, zeigt es 0, so der
    Anteil der Collectibles („0%“).
  - **Schlüssel** nennen Screen und Element (`death.title`, `settings.classicMode.description`).
    Was auf mehreren Screens dasselbe meint, steht unter `common` (`common.soon`, `common.score`),
    ein Titel und ein Button mit demselben Wort haben je einen eigenen (`hangar.title`,
    `common.hangar`). In der Datei stehen sie nach Screens in der Reihenfolge des Spiels.
  - **Was in jeder Sprache gleich bleibt,** trägt statt eines Schlüssels ein `UntranslatedText`: Namen
    von Personen, Schiffen, Farbschemata und Schriften, die Titel der Achievements und die Lizenzen
    in den Credits (Moritz, 25.11.2026). Eine Rolle in den Credits wird übersetzt, auch neben Namen
    („Icons · Cole Bemis · MIT License“). Seit Schritt 4b auch die Version in den Settings und die Zähler
    der Collectibles („0 / 5“), bis v1.8.0 echte Zahlen bringt.
  - **Deutsch** ist mein Entwurf, Moritz hat ihn fürs Erste abgenommen (27.11.2026: „ja passt
    erstmal fürs erste“). Er spricht mit „du“ im Imperativ („Fliege ein gekauftes Schiff“), Achievements heißen Erfolge wie bei Google Play, ein Run
    ein Flug. In Großbuchstaben steht „SS“ statt ẞ, Audiowide hat kein ẞ. Button der Pause und Titel
    der Settings heißen OPTIONEN, EINSTELLUNGEN war auf dem Button 2,8 Einheiten zu breit. Seit Schritt 6
    legt `LayoutTests` jeden Screen auch auf Deutsch aus. Der Titel der Farbschemata heißt FARBSCHEMA wie ihre
    Zeile in den Settings: FARBSCHEMATA passte, begann aber nur 9 Einheiten hinter dem Zurück-Button (Moritz,
    27.11.2026).
  - **Im Editor** meldet `Application.systemLanguage` die Sprache von Windows, hier Deutsch. Ein
    Test, der Texte prüft, setzt seine Sprache deshalb selbst.
- **Texte sind TextMesh Pro** (`TextMeshProUGUI`, seit v1.5.1, bis dahin Legacy-`Text`).
  Die Screens halten sie als `TMP_Text`, Texte mit Wörtern oder Zahlen seit v1.6.0 als `LocalizedText` (siehe
  „Sprachen“): `NumberFormat` füllt die Zahlen in einen Puffer, den TextMesh Pro über `SetCharArray` nimmt,
  ohne neuen String. Nur im Editor legt TextMesh Pro dabei zusätzlich einen String für den Inspector an
  (`#if UNITY_EDITOR` im Paket), Allokationen also auf dem Handy messen, nicht im Editor. Bis v1.6.0 schrieben die
  Screens Zahlen mit `SetText("{0}", zahl)`. Dort bekommen Kommazahlen immer einen Punkt, egal welche Sprache das
  Handy hat, und Tausender keine Trenner. Ein neuer Legacy-`Text`
  fällt in `SceneTests` auf.
  - **Schriften** liegen als Font Asset neben ihrer Schriftdatei und deren Lizenztext
    in `UI/Fonts/` (seit Schritt 3 von v1.5.1): `TitleSDF` (Audiowide) für Titel,
    Buttons und Zahlen, `TextSDF` und `TextBoldSDF` (Exo 2 Regular und Bold) für kleine
    Texte, `TextSDF` verweist für Fett auf `TextBoldSDF`. Audiowide heißt als Font Asset
    neutral: Die Schrift hat einen Reserved Font Name, und ein Font Asset gilt nach der
    SIL Open Font License als geänderte Fassung, die nicht unter diesem Namen angeboten
    werden darf. Alle drei sind statisch und haben 117 Zeichen für Englisch und Deutsch:
    ASCII, Umlaute und ß, deutsche und englische Anführungszeichen, `…`, `·`, `×`, `©`,
    `®`, `°`, `€`, `•` und das geschützte Leerzeichen, Exo 2 dazu das große ẞ. Gerendert
    mit SDF16 aus Sampling-Größe 90 und Padding 9 in einen Atlas von 1024 × 1024, Shader
    `TextMeshPro/Mobile/Distance Field`, ohne Kerning: Die Schriften brächten 5.000 bis
    12.600 Paare mit, die Assets wären 4 bis 8 statt 2 MB groß, und in den Wörtern der
    Screens verschiebt es höchstens 6 % eines Buchstabens. Der Atlas ist nicht lesbar,
    liegt also nur auf der GPU, und die Schriftdatei selbst kommt nicht mehr in den Build.
    Ein fehlendes Zeichen zeichnet TextMesh Pro aus `LiberationSans SDF`, der
    Standardschrift in den TMP Settings, so das große ẞ in Audiowide. Seit v1.6.0 meldet
    `SceneTests` jedes solche Zeichen. `TitleSDFShadow`
    ist ein Material-Preset mit Schatten (Underlay) für den Score im Run. Neuropol X und
    Good Times, die Schriften bis v1.5.0, sind seit Schritt 4 von v1.5.1 samt Font Assets
    gelöscht, ihre kostenlose Lizenz deckt keine Apps ab. `ClassicSDF` (Bruno Ace, seit v1.7.2) hat nur die Zahlen und
    Buchstaben des Classic Mode, 26 Zeichen auf 512 × 512, gebaut von `classic_font.cs` (siehe „Classic Mode“).
  - **Buchstabenabstand wie in den Mockups:** `characterSpacing` zählt in Hundertsteln
    der Schriftgröße, also 100 × Abstand / Größe. Dazu kommt ein rechter Innenrand
    (`margin`) von einem Abstand: Der Browser setzt ihn auch nach dem letzten Buchstaben,
    TextMesh Pro lässt ihn aus der bevorzugten Breite, und in einer Layout-Gruppe ragte
    der Text sonst um einen Abstand aus seinem Rechteck.
  - **Ein Zeichen dazunehmen:** im Inspector des Font Assets „Update Atlas Texture“.
    Das öffnet den Font Asset Creator mit den gespeicherten Einstellungen. Dort das
    Zeichen an die Custom Characters hängen, „Generate Font Atlas“ und über das
    bestehende Asset speichern, so bleiben GUID und alle Verweise.
  - **Überlauf:** Die Texte stehen auf „Overflow“. Bei „Truncate“ verschwindet eine
    Zeile ganz, sobald sie nach den Zeilenmaßen von TextMesh Pro nicht in ihr Rechteck
    passt. Ob ein Text überläuft, meldet `TMP_Text.isTextOverflowing`.
  - **Senkrecht:** Titel, Buttons, Zahlen und alles andere mit nur einer Zeile stehen auf „Capline“ (seit v1.7.3):
    TextMesh Pro setzt die Mitte der Großbuchstaben in die Mitte des Rechtecks. So steht ein Text in jeder Sprache und mit
    jeder Zahl gleich hoch. Dabei zählt nur die erste Zeile, Texte mit mehreren stehen deshalb auf „Top“.
    - **Nicht „Midline“:** Die zentriert die Glyphen, die gerade dastehen, samt Umlautpunkten und Kommas. Bis v1.7.2 saß
      ZERSTÖRT deshalb 2,9 Einheiten tiefer als CRASHED, und auf Englisch hüpfte der Score im Run bei 1,000 um 1,8 nach
      oben. Einen solchen Text meldet `SceneTests`.
    - **Die Screens von 2020** bleiben darauf: Sie sind immer englisch, und ihre Zahlen haben kein Komma.
  - **Umgestellt in v1.5.1:** Alle 9 Texte stehen an derselben Stelle und sind gleich
    groß, gemessen im Play Mode an den Glyphen (Mitten höchstens 0,5 Einheiten
    verschoben). TextMesh Pro setzt die Laufweiten ungerundet, „Volume“ wurde dadurch
    3 Einheiten breiter, und „Use new Sound“ brauchte 217 Einheiten, in seinem Rechteck
    von 214 brach es um. Sein Label reicht deshalb bis an den rechten Rand des Toggles
    (224). `ModifierText` lag bei x 472 außerhalb des Bildes (gefunden in v1.4.10).
    Seit Schritt 3a steht er als Multiplikator „×1.4“ in einem Chip neben dem Score,
    `LayoutTests` nimmt ihn nicht mehr aus.
- **Bilder liegen im Sprite Atlas** `UI/UIAtlas.spriteatlasv2` (seit v1.5.1): alle
  UI-Bilder, die die Szene nutzt, seit v1.7.1 60 auf einer Seite von 2048 × 1024 in
  ETC2, 2,0 MiB (mit den acht Leuchten der Farbschemata, siehe dort, und zwölf Skin-Bildern). Beim Einführen waren es 36 alte Bilder auf 2048 × 2048, 4,0 MiB.
  Einzeln lagen 35 davon unkomprimiert im Speicher, zusammen 10,7 MiB (siehe
  „Texturen“). Die Bilder eines Screens kommen damit in einem Draw Call, gemessen im
  Editor nur fürs UI, beim Einführen: Menü 2 statt 7, Hangar 1 statt 7, Settings 6 statt
  9, Run 3 statt 4, Pause 2 statt 5, Tod 3 statt 6. Mit dem neuen Design, gemessen zum
  Abschluss von v1.5.1: Menü 4, Hangar 4, Settings 8, Run 4 (mit der Leiste zum Highscore
  7, mit „NEW HIGHSCORE!“ 6), Pause 3, Tod 3. In v1.5.2 kamen die Credits mit 4 bis 5 dazu,
  je nach Stelle der Rolle, die Achievements mit 6 und die Collectibles mit 3, das Menü hat
  ohne seine beiden „SOON“ nur noch 3. In v1.5.3 hat das Menü mit der Zahl an der Medaille 5,
  der Todesbildschirm mit der Karte der Achievements bleibt bei 3, der Run hat mit dem Popup
  der Achievements 5, mit Leiste und Popup 7 wie mit der Leiste allein. In v1.5.4 kamen die
  Farbschemata mit 2 dazu, die Settings bleiben mit ihrer neuen Zeile bei 8. Seit Schritt 3a sind alle Wörter Text, und eigene
  Draw Calls sind die Texte (ein Material pro Schrift) und was kein Bild aus dem Atlas zeigt.
  - **Ein neues Bild** kommt einzeln in den Atlas (im Inspector unter „Objects for
    Packing“), ein nicht mehr genutztes heraus. Keine Ordner: In `2020/` liegen auch
    Bilder, die nichts nutzt. Die des Classic Mode haben ihren eigenen, `UI/ClassicUIAtlas`, denn ein Atlas ist ganz im
    Speicher, sobald man eins seiner Bilder sieht. Was fehlt oder zu viel ist, meldet `SpriteAtlasTests`.
  - **Einstellungen:** nicht drehen und nicht eng packen, denn ein UI-Bild zeigt das
    Rechteck seines Sprites (ein neuer Atlas hat beides an). 4 Pixel Abstand, so teilen
    sich zwei Sprites nie einen 4×4-Block von ETC2. Alpha Dilation an, ohne Mipmaps,
    Kompressorqualität „Best“. Durchsichtige Ränder schneidet Unity beim Packen ab
    (648×207 wird 634×193), das UI gleicht das beim Zeichnen aus.
  - **Qualität:** ETC2 ist verlustbehaftet, einzeln waren die Bilder verlustfrei.
    Gemessen an den Pixeln, die die GPU bekommt: im Schnitt 0,6 von 255 Stufen
    Abweichung, 0,5 % der Pixel weichen um mehr als 16 ab. Titel und Buttons sind
    praktisch gleich. Sichtbar wird es nur an den Schiffsbildern im Hangar, und erst
    vierfach vergrößert: leichte Treppen an weichen Kanten. „Best“ statt „Normal“ senkte
    die Abweichung nur von 0,77 auf 0,63 und kostet allein beim Packen Zeit.
  - **Packen:** Der Sprite Packer steht auf „Sprite Atlas V2 - Enabled“ (Project
    Settings > Editor, bis v1.5.0 V1 „Enabled for Builds“, ohne Atlas). Unity packt damit
    auch im Editor, der Play Mode zeigt den Atlas wie das Handy. Neu gepackt wird nur,
    wenn sich der Atlas oder eines seiner Bilder ändert, mit „Best“ in gut 2 s. Beim
    Start des Play Mode packt Unity nicht neu, er dauert 0,1 s.
- **Layout für alle Seitenverhältnisse** (seit v1.5.1): Der `CanvasScaler` steht auf
  „Expand“ mit Referenz 450 × 800. Das UI ist damit nie schmaler als 450 und nie
  niedriger als 800 Einheiten: Handys, die schmaler sind als 16:9, bekommen mehr Höhe
  (20:9: 450 × 1000), Tablets mehr Breite (4:3: 600 × 800). Bis v1.5.0 skalierte er nach
  der Höhe (Referenz 800 × 800), das UI war immer 800 hoch und auf schmalen Handys nur
  noch 360 (20:9) bis 289 Einheiten breit (Außendisplay eines Klapphandys). Auf dem
  Pixel 9 Pro waren „SETTINGS“ und „PAUSED“ deshalb links angeschnitten, im Hangar
  standen „EXIT“ und die Pfeile am Rand. Auf 16:9 sieht alles aus wie vorher (Bilder
  aller Screens in 1080 × 1920 verglichen), auf schmaleren Handys ist das UI kleiner als
  bis v1.5.0, auf 20:9 um 20 %.
  - **Jedes Element hängt an dem, wozu es gehört.** Was an einer Kante steht, liegt in
    der `SafeArea` seines Screens und hängt an seiner Ecke, oben 24 Einheiten unter ihr
    (seit Schritt 3a von v1.5.1): Highscore und Münzen oben links, Zahnrad und Pause
    oben rechts, Zurück oben links und die Titel oben mittig, LAUNCH, Hangar-Button,
    Kaufen und die Buttons des Todesbildschirms unten, das Sheet der Pause am unteren
    Rand. Die Abschnitte der Settings sowie Titel und Score des Todesbildschirms hängen
    oben. Was über der 3D-Welt liegt, hängt direkt am Screen, an einem Anker auf seiner
    Höhe relativ zum Bildschirm: das Logo über dem Raumhafen, Skins und Pfeile im
    Hangar. Die Kameras halten ihr senkrechtes
    Sichtfeld (75° und 60°), die Welt wächst also mit der Bildhöhe, und diese Elemente
    bleiben über derselben Stelle. Die Skins liegen dafür bei y = 0 in ihren Familien,
    ihr Container hängt auf ihrer Höhe.
  - **Safe Area:** Das Spiel zeichnet bis unter das Kameraloch („Render outside safe
    area“ in den Player Settings), das bleibt so. Die Komponente `SafeArea` zieht das
    gleichnamige Kind jedes Screens auf `Screen.safeArea`: beim Einschalten und, solange
    der Screen gezeigt wird, sobald sich Safe Area oder Bildschirmgröße ändern
    (Klapphandy, Gerätewechsel im Device Simulator). Hintergründe, die den ganzen
    Bildschirm decken, liegen daneben und reichen unter die Kamera. Außerhalb des Play
    Mode tut sie nichts, gespeichert ist die `SafeArea` über den ganzen Screen. Sie ist
    das letzte Kind ihres Screens, so liegen die Buttons an den Kanten über den
    Elementen der 3D-Welt, wie vorher.
  - **Tippflächen** sind mindestens 60 Einheiten groß: 48 dp, wie Android sie
    empfiehlt, auf einem Handy mit 360 dp Breite, so schmal sind die schmalsten
    verbreiteten. Auf dem Außendisplay eines Klapphandys (320 dp) bleiben davon 43 dp.
    Die kleinen Buttons (Zahnrad, Pause, Zurück, Prefab `IconButton`) zeigen 60 × 60 und
    nehmen Tipps über ein unsichtbares Kind `HitArea` auf 68 × 68 an, das sind auch dort
    48 dp. Die Zeilen mit Schalter sind 60 hoch, die Regler nehmen Tipps über ihre
    `HitArea` auf 60 an, auch wo sie im Layout nur 44 einnehmen (Settings).
  - **Die Settings passen ohne Scrollen** (seit Schritt 3b von v1.5.1, Wunsch Moritz):
    Mit den Abständen von Version 6 waren sie 750 Einheiten hoch, unter dem Titel bleiben
    auf 16:9 und Tablets aber nur 676 bis 700. Mit weniger Luft waren sie 633 hoch. Seit
    v1.5.4 sind sie mit der Zeile COLORWAY 677 hoch, dafür beginnen sie 94 statt 100 unter der
    Safe Area (unter dem Titel bleiben so 682 bis 706), die Abschnitte stehen 6 statt 10
    auseinander, und unter dem letzten fehlen die 8 Luft. Mit „Invincible“ in Editor und
    Test-Builds sind sie 737 hoch und scrollen auch in einem Game-Fenster in 9:16 ein Stück.
    Weniger Luft heißt: 16 statt 28 unter dem Zurück-Button, die Abschnitte 6 statt 16
    auseinander und innen mit weniger Rand, die Zeilen von GAME direkt aufeinander, die
    Versionszeile 44 statt 60 hoch (sie nimmt keine Tipps an). Die Regler nehmen im Layout
    44 statt 60, ihre `HitArea` und der Weg ihres Knopfs (`HandleSlideArea`) bleiben 60 hoch
    und reichen 8 über sie hinaus. Schriften und Tippflächen sind so groß wie vorher. Das
    prüft `LayoutTests.TheSettingsFitWithoutScrolling` auf allen zehn Displays, ohne
    „Invincible“, die Zeile entsteht erst im Spiel. Eine neue Zeile braucht also Platz von
    anderswo. Die Abschnitte liegen trotzdem in `Settings/SafeArea/Scroll`, einer
    senkrechten `ScrollRect` mit `RectMask2D` bis an den unteren Rand der Safe Area, auf
    „Clamped“: Eine Liste, die passt, bewegt sich nicht, nur mit „Invincible“ scrollt sie ein
    Stück. Ein unsichtbares Bild
    darauf nimmt die Wischer zwischen den Bedienelementen an.
  - **Ein neues Element** kommt nach diesen Regeln in die `SafeArea` oder direkt an den
    Screen. Ob es auf allen Displays passt, prüft `LayoutTests` (siehe „Tests“). Ansehen
    im Device Simulator (Window > General > Device Simulator), er hat Handys mit
    Kameraloch, ein Klapphandy und zwei Tablets. Auf dem Handy ist das neue Layout noch
    nicht nachgesehen.
- **Look aus den Mockups** (seit Schritt 3 von v1.5.1, Vorlage ist Version 6 der
  Mockups): Grund `#050607`, Leuchtfarbe `#57ff5c` mit Schatten `#2b7f2e` und Text
  `#062b08` darauf, Sternenlicht `#ffad3d`, weiße Platten mit Text `#1b1a20` und
  Schatten `#6f7380`. Das ist das Farbschema TOXIC (bis v1.5.3 „Giftig“), seit v1.5.4 eins
  von sechs. Die Farben stehen seitdem als Rolle an jedem Element (siehe „Farbschemata“).
  - **Platten** sind ein einziges 9-Slice-Bild, `2026/Plate` (ein weißer Kreis mit 64
    Pixel Rand): Der Radius ist 64 / `pixelsPerUnitMultiplier`. Mit großem Faktor
    zeichnet es auch Rechtecke aus dem Atlas, etwa die Abdunklungen, so bleiben sie im
    Draw Call des Atlas. Rahmen sind `PlateOutline` (2 Einheiten bei Radius 18) und
    `PlateOutlineThin` (1 Einheit), ein Schatten ist eine zweite Platte 4 rechts und 6
    tiefer. Dünner als rund 0,8 Einheiten sollte eine Linie nicht werden: Der Atlas hat keine
    Mipmaps, und in einem Game-Fenster, das das UI kaum vergrößert, fällt sie dann zwischen zwei
    Pixelreihen. So fehlte dem Chip des Multiplikators mit `PlateOutlineThin` bei Radius 12 (0,56
    Einheiten) unten die Linie (gesehen von Moritz in v1.5.5), seitdem hat er `PlateOutline` (1,3).
  - **Prefabs** in `Prefabs/UI/`: `Button` (weiße Platte mit Symbol und Text),
    `PrimaryButton` (Variante in der Leuchtfarbe), `IconButton` (siehe Tippflächen),
    `OnOffButton` (an oder aus mit Zustand, Komponente `OnOffButton`) und `SwitchRow`
    (Titel, Beschreibung und Schalter, die ganze Zeile ist das Toggle, Komponente
    `ToggleSwitch`, seit v1.5.5 gleitet sein Knopf in 0,15 s und die Farbe der Spur geht mit).
    Text und Symbol bekommt jede Instanz selbst.
  - **Transparenz im linearen Farbraum:** Das Projekt rendert linear, Unity mischt
    halbtransparentes UI deshalb im linearen Licht, der Browser der Mockups in sRGB: 7 %
    Weiß über Schwarz sieht hier aus wie 30 %. Halbtransparente Farben bekommen deshalb
    das Alpha, das über ihrem Untergrund aussieht wie im Mockup, etwa 0,014 statt 0,07
    für die Kacheln und 0,90 statt 0,72 für die Abdunklung des Todesbildschirms. Die
    weichen Ränder von Logo und Leuchten (`SpaceEscaperLogo`, `PlateGlow`, `PlateGlowAmber`)
    sind pixelweise so umgerechnet, für dunklen Weltraum als Untergrund. Der Untergrund
    zählt: Die Einblendungen im Run liegen vor dem dunklen Himmel, mit dem Grau der Welt
    gerechnet sah die Füllung von „NEW HIGHSCORE!“ viel zu orange aus.
  - **Leuchten:** `PlateGlow` ist gefüllt und für das Grün von LAUNCH gebacken (60 %),
    `PlateGlowAmber` (seit Schritt 3b) leuchtet nur außerhalb der Platte, wie ein
    `box-shadow` im Browser, gebacken für Bernstein mit 45 %. Unter einer durchsichtigen
    Platte wie der Leiste zum Highscore schiene ein gefülltes Leuchten durch. Beide halten
    einen Schein von 30 Einheiten um eine Platte mit Radius 20 bei Faktor 2: Faktor
    40 / Radius passt ihn an eine Platte an, er reicht dann 1,5 Radien hinaus. Seit v1.5.4
    hat jedes Farbschema eigene Leuchten (siehe „Farbschemata“).
  - **Was erst später kommt, ist ausgegraut** (seit Schritt 3b): der
    Datenschutz in den Settings (bis v1.6.0 auch Sprache und Vibration), der Inhalt der Collectibles und seit v1.5.3 die vier
    Achievements der Collectibles und SPACE ACHIEVER (siehe oben), bis zu ihren Screens in
    v1.5.2 auch Credits, Achievements und Collectibles.
    Ausgegraut heißt feste Farben, wie CSS `opacity: 0.4` auf dem Untergrund aussähe, keine
    Canvas Group: Mit halber Deckkraft scheinen übereinanderliegende Teile durcheinander
    durch, etwa der Schatten durch die Platte. Daneben steht ein graues „SOON“, nicht
    ausgegraut, über einem Button mit einem Ring in der Farbe des Grunds wie die Zahlen der
    Mockups. Die Buttons sind nicht `interactable`, ohne Übergang.
  - **Maße aus den Mockups:** Die Mockups setzen Texte meist mit normaler Zeilenhöhe,
    Audiowide mit 1,275 Schriftgrößen, Exo 2 mit 1,2. Ein Text von Exo 2 hat seine
    Grundlinie deshalb 0,1 Schriftgrößen tiefer als in einem Kasten mit Zeilenhöhe 1. Das
    Bauen der Screens rechnet mit Kästen der Zeilenhöhe 1, Exo 2 rückt dort um 0,1
    Schriftgrößen nach unten. Absolut gesetzte Kinder eines Kastens mit Rand zählen in CSS
    ab dessen Innenkante, im Sheet der Pause also 2 Einheiten tiefer.
  - **In Layout-Gruppen** bekommt ein Text die Höhe, die TextMesh Pro für ihn will, eine
    Zeile so hoch wie die normale Zeilenhöhe im Browser. Oben ausgerichtet (`Top`) sitzt er
    dann wie dort, „Midline“ zentriert stattdessen seine Glyphen: Die Zahlen der Achievements
    saßen damit eine halbe Einheit zu hoch (gesehen in v1.5.2). Ein Bild als Grund einer
    Layout-Gruppe liegt als Kind außerhalb des Layouts (`LayoutElement` mit „Ignore Layout“):
    Ein 9-Slice-Bild meldet seine Ränder als Wunschgröße, ohne den Faktor
    `pixelsPerUnitMultiplier`, bei `Plate` 122 Einheiten. Auf demselben Objekt wie die Gruppe
    gilt der größere Wert, ein Eintrag der Achievements war so erst 122 statt 82 hoch.
  - **Bilder** entstehen aus HTML im Browser: Die Symbole sind die SVGs der Mockups
    (Feather und Lucide, ein paar eigene) als weiße PNGs von 128 Pixeln, im Spiel
    eingefärbt. Das Logo ist Bruno Ace SC als Bild mit 3 Pixeln pro Einheit, die Schrift
    selbst liegt nicht im Projekt. `SkinFrame`, die Ecken um den gezeigten Skin, ist ein
    9-Slice mit 2 Pixeln pro Einheit. Nur die Münze und das Schiff der Credits sind kein
    HTML: Die Münze ist seit v1.7.0 ein Bild der neuen aus dem Spiel, bis dahin war sie die
    rostige Mutter von 2020, beide so zugeschnitten, dass sie ihr Rechteck füllen (siehe
    „Texturen“). Das Schiff (`CreditsShip`, seit v1.5.2) und die Bilder
    an den Skin-Buttons sind seit v1.7.0 die neuen Schiffe, wie sie im Hangar stehen. Das der Credits hat
    122 × 124 Pixel und keine Platte.
- **Ein Canvas pro Screen,** damit eine Änderung nur ihren eigenen Screen neu baut. Im
  Run baut der Canvas nur noch neu, wenn sich Score oder Münzen ändern (gemessen in 2
  von 30 Frames, vor Schritt 3b) und seit v1.5.1, wenn eine Einblendung kommt oder geht,
  in Pause, Tod und Hangar gar nicht, in den Settings beim Ziehen eines Reglers, in den
  Credits in jedem Frame, solange sie rollen, in den Achievements nur beim Ziehen der Liste
  und beim Abholen, in den Farbschemata beim Wählen,
  in den Collectibles nie. Im Hauptmenü baut er in jedem Frame neu, für das Pulsieren um LAUNCH
  (gemessen in v1.5.5: ohne `PulseEffect` in keinem Frame, mit in jedem, je 0,006 ms). Seit v1.5.5
  bauen auch die Bewegungen neu, solange sie laufen: die beiden Screens eines Übergangs, die Blende,
  eine fallende oder steigende Einblendung, ein gleitender Schalter und die Spielanzeige, solange der
  Wisch-Hinweis pendelt (höchstens 6 s im ersten Run nach dem Start der App), je rund 0,006 ms. Bis
  v1.4.9 baute der ganze UI-Canvas in jedem Frame neu, außer in der Pause. Die
  Screen-Canvases erben
  Render Mode und Skalierung vom Root. Ihr eigener Render Mode steht trotzdem auf
  Overlay, falls ein Screen je aus `UI` herauswandert.
- **Jeder Screen braucht seinen eigenen `GraphicRaycaster`.** Ein Raycaster trifft nur
  die Grafiken seines Canvas, ohne ihn reagiert kein Button des Screens. Der Root hat
  seit v1.4.10 keinen mehr, direkt unter ihm liegt nichts Klickbares.
- **Ein neuer Screen:** Objekt unter `UI` vor der Blende, auf den ganzen Canvas gestreckt (Anker
  0 bis 1, Abstände 0), mit `Canvas`, `GraphicRaycaster`, Canvas Group und seiner eigenen
  `…Screen`-Komponente für die Buttons, als letztes Kind eine `SafeArea` (ebenso
  gestreckt, mit der gleichnamigen Komponente) für alles Bedienbare. Im `ScreenManager`
  bekommt er ein Feld und einen Platz in `m_screens`, dazu einen Fall in `GetScreen`, wenn er
  zu einem Zustand gehört, sonst eine eigene `Show…`-Methode wie `ShowSettings`. Er blendet über,
  soll er über einen anderen hereinfahren, bekommt er in `GetSide` für dieses Paar eine Seite und
  liegt im UI nach ihm. Dass Canvas, Raycaster, Canvas Group und `m_screens` stimmen, prüft
  `SceneTests`.
- **Keine Animatoren für Übergänge oder kurze Effekte.** Ein Animator am UI markiert
  seine Grafiken in jedem Frame neu, auch wenn sich nichts bewegt, und dann baut der
  ganze Canvas neu. In einem Screen fällt er außerdem bei jedem Einschalten auf seinen
  Startzustand zurück. Seit v1.5.1 hat das UI keinen Animator mehr: Das Leuchten um
  LAUNCH pulsiert per `PulseEffect` über das Alpha seines `CanvasRenderer`, die Farbe der
  Grafik bleibt dabei unberührt. Kurze Effekte laufen ebenso im Code, so der Münz-Pop:
  `PopEffect` an der Münze der Spielanzeige (`GameMenu/SafeArea/Hud/CoinRow/CoinIcon`)
  vergrößert sie für 0,25 s auf 115 % und färbt sie gelb. Bis v1.4.9 lief er über einen
  Animator, der das Icon nach der ersten Münze von 55 auf 65 wachsen ließ. Danach war 65
  die Ruhegröße, seit Schritt 3a von v1.5.1 sind es 28.
- **Bewegungen** (seit v1.5.5): eigener kleiner Code, keine Tween-Bibliothek (Entscheidung
  24.11.2026), also auch keine Lizenz für die Credits. `Easing` (in `Scripts/UI/`, der Hangar nutzt
  es mit) rechnet die Kurven der Mockups, CSS `ease-in`, `ease-out` und `ease-in-out`, als kubische
  Bézierkurven wie ein Browser: per Newton-Verfahren, wo die Kurve dafür zu flach ist, per
  Halbieren. Jede Bewegung ist eine kleine Komponente oder steckt in ihrer Komponente, mit eigenem
  `Update`: die Übergänge im `ScreenManager`, die Plattform im `Hangar`, `DropEffect` im Run und auf
  dem Todesbildschirm, `SwayEffect` im Run, der Knopf im `ToggleSwitch`. Was auch in der Pause
  läuft (Übergänge, Schalter), nimmt unskalierte Zeit, was im Run läuft, die Zeit des Spiels, so
  steht es in der Pause. Sitzt ein Element in einer Layout-Gruppe, bewegt sich ein Kind von ihm, wie bei den Pfeilen
  des Wisch-Hinweises. Version 6 der Mockups bewegt sonst nur noch die Flamme des Schiffs, die im
  Spiel ihr eigener Shader bewegt.
  **Fast gleiche Positionen übernimmt Unity nicht** (gesehen in v1.5.5): Ändert eine neue
  `anchoredPosition` die alte um weniger als rund ein Millionstel ihres Werts, bleibt die alte stehen,
  Alpha übernimmt es dagegen immer. Eine Bewegung, die sanft ausläuft, bleibt so manchmal um diesen
  Hauch vor ihrem Ziel stehen, bei -248,4 bis 0,00025 Einheiten. Zu sehen ist das nicht, Tests
  vergleichen Plätze fern von 0 deshalb mit Toleranz (`k_RestTolerance` in `RunTests`). Exakt verglichen
  war der erste Run-Test etwa jeden vierten Lauf an der Badge des Todesbildschirms rot.
- **Unsichtbar heißt nicht kostenlos.** Eine Grafik mit Alpha 0 wird gezeichnet, solange
  „Cull Transparent Mesh“ an ihrem `CanvasRenderer` aus ist, auf dem Handy kostet das
  Füllrate. Seit v1.4.10 sind die unsichtbaren Vollbild-Hintergründe von Hauptmenü,
  Spiel-UI und Hangar weg, und die unsichtbaren Klickflächen der Buttons (`UISprite`
  mit Alpha 0) haben „Cull Transparent Mesh“ an. Klicks nehmen sie trotzdem an
  (geprüft per Raycast, die Tiefe bleibt erhalten). Neue unsichtbare Klickflächen
  genauso einstellen.
- **UI-Umbauten prüfen:** Im Play Mode alle Zustände über die echten Buttons
  durchklicken und pro Zustand die sichtbaren Grafiken auflisten, mit Rechteck auf dem
  Bildschirm, Farbe, Bild und Text, vorher und nachher. Ob ein Klick ankommt, zeigt
  `EventSystem.RaycastAll` in der Mitte jedes Buttons, `onClick.Invoke()` umgeht das
  Raycasting. Ein Screen, der im selben Frame eingeschaltet wurde, nimmt noch keine
  Raycasts an, seine Grafiken haben bis zum ersten Zeichnen keine Tiefe (`depth` -1),
  also einen Frame später prüfen. Neu gebaute Canvases zählt ein `ProfilerRecorder` auf
  `Canvas.BuildBatch`.
  So in v1.4.10: 16 Zustände gleich, alle 53 Klicks kommen an. Zum Abschluss von v1.5.1
  kamen alle 41 Tipps eines Durchlaufs durch alle Zustände an, nach jedem Wechsel des
  Screens in einem neuen Aufruf von `script eval`. In v1.5.3 prüfen die Achievements die
  PlayMode-Tests über die echten Buttons (siehe „Tests“), ihre vier Zustände Bilder einer Kopie
  der UI in einer Vorschau-Szene wie in `LayoutTests`, in der die Einträge per
  `AchievementEntry.Show` jeden Zustand bekommen. In v1.5.2 prüfte die Achievements ein
  Durchlauf mit 6 Tipps aus dem Hauptmenü (einer auf CLAIM) und einem Wischer, die
  Collectibles einer mit 6 Tipps (ein Finger auf einer Kachel trifft nichts), die Credits
  einer mit 11 Tipps aus Hauptmenü und Pause, dem Neubeginn am Ende und einem Wischer:
  `ExecuteEvents` mit `initializePotentialDrag`, `beginDragHandler`, `dragHandler` und
  `endDragHandler` auf dem Ausschnitt, die Strecke in Pixeln ist die in Einheiten mal
  `scaleFactor` des Root-Canvas. Texte vergleicht man an
  ihren Glyphen: TextMesh Pro rechnet sie aus `textInfo.characterInfo` (Ursprung,
  Grundlinie, Skalierung und Maße der Glyphe, die Eckpunkte dort enthalten das Padding
  des Atlas), ein Legacy-`Text` hatte sie in `cachedTextGenerator.verts`. Draw Calls
  nur des UI: im Play Mode alle Kameras auf `cullingMask` 0 mit einfarbigem Hintergrund
  stellen und je Screen `UnityStats.drawCalls` lesen (`batches` hat Unity 6.6 dort nicht),
  so in v1.5.1 für den Atlas und zum Abschluss. Leiste und Banner im Run schaltet die
  Spielanzeige gleich wieder aus, wenn nur der Screen gezeigt wird: Für die Messung ihre
  Endzeit im `GameMenuScreen` vorstellen, bei stehender Zeit bleiben sie dann an.
  Andere Seitenverhältnisse: das Game-Fenster im Play Mode auf eine feste Auflösung
  stellen (siehe „Bilder vorher und nachher“ unter „Render Pipeline: URP“) oder auf den
  Device Simulator umschalten, nur dort gibt es eine Safe Area. Aus `eval` geht beides
  per Reflection: `GameView.SetCustomResolution`, `PlayModeView.SwapMainWindow`
  (Game-Fenster zum Simulator und zurück, wie das Dropdown im Reiter) und
  `DeviceSimulatorMain.deviceIndex`, auch im laufenden Play Mode. `ScreenCapture` nimmt
  dort in der Auflösung des Geräts auf. Vorsicht beim Vergleichen: Wechselt die
  Auflösung, während ein Screen an ist, behalten seine Texte die Kantenglättung der
  alten Auflösung, bis sich das Layout um sie ändert. Aus- und Einschalten reicht nicht
  (gesehen in v1.5.1 im Hauptmenü, die Zahlen wurden weich). Erst die Auflösung setzen,
  dann den Screen zeigen.
  **Bilder mitten in einer Bewegung** (v1.5.5): Den Editor anhalten und einen Frame weitergehen
  (`EditorApplication.Step`) half nicht, `capture game_view` und `ScreenCapture` zeigten dann den
  Frame davor. Was ging: im selben Aufruf von `script eval` die Bewegung starten, ihre Zeit per
  Reflection auf die gewünschte Stelle setzen (`m_motionTime` und `m_curtainTime` im
  `ScreenManager`, `m_slideTime` im `Hangar`, `m_startTime` eines `DropEffect`) und
  `ScreenCapture.CaptureScreenshot` rufen, das am Ende des nächsten Frames
  aufnimmt. Was in der Zeit des Spiels läuft (Plattform, Einblendungen im Run), verlangsamt
  `Time.captureDeltaTime`, Übergänge und Blende nicht, sie laufen in unskalierter Zeit.
  **Bilder aller Screens in beiden Sprachen** (v1.6.0, 1080 × 2400 über `GameView.SetCustomResolution` per
  Reflection, danach `selectedSizeIndex` zurück und die Größe mit `RemoveCustomSize` entfernen): Die Wahl einer
  Sprache speichert sofort, die Bilder nehmen deshalb einen eigenen Spielstand wie `RunTests`. Eine vorbereitete
  `SaveData.json` in einem Ordner unter `Application.temporaryCachePath`, `SaveSystem.LoadFrom` per Reflection, dann
  die Szene neu laden. Der echte Spielstand blieb unberührt (Hash vorher und nachher gleich). Das `AudioSystem`
  überlebt das Neuladen mit den Reglern des echten Spielstands, die Settings zeigen dessen Werte, bis man sie setzt
  (`SetMusicVolume`). Ebenso überlebt `PlayerMotor.IsInvincible`, der Schalter steht nach einem Run mit Haken
  in den Settings an. Leiste und Popup im Run stehen 2,5 s, kürzer, als ein paar Aufrufe der CLI dauern: ihre
  Endzeit vorstellen (`m_highscoreBarEndTime`, `m_achievementPopupEndTime` im `GameMenuScreen`) und
  `Time.timeScale` auf 0, dann aufnehmen. Die Credits stehen mit `m_speed` 0 in der `CreditsRoll`, die Rolle an der
  Stelle, die `anchoredPosition` ihres Inhalts setzt.
  **Ohne Play Mode und ohne die Welt dahinter** (seit v1.7.3) nimmt `ui_shots.cs` in 2 s jeden Screen in jeder Sprache an
  einer Kopie der UI auf und schreibt zu jedem Text, wie hoch er steht. `ui_compare.py` vergleicht zwei solche Läufe, vor
  und nach einem Umbau. `score_steps.cs` misst in einem Run, ob der Score beim Zählen über 1.000 an seinem Platz bleibt.
  Alle drei liegen in `Space-Escaper/Recordings/UI/Scripts/`, den Ordner ignoriert Git.

## Eingabe (Input System)

Seit Oktober 2026 (v1.4.2) läuft alle Eingabe über das **Input System Package**
(`com.unity.inputsystem` 6.7.0, seit Unity 6.7 ein Core-Paket, seine Version gehört also
zum Editor). Active Input Handling steht auf „Input System Package (New)"
(`activeInputHandler: 1`), der alte Input Manager ist aus. Diese Einstellung zu ändern
erfordert einen Editor-Neustart.

- **Kein `UnityEngine.Input` mehr verwenden** (`Input.GetMouseButton`, `Input.touches`,
  `Input.GetKey` …). Das kompiliert weiterhin, wirft zur Laufzeit aber eine
  `InvalidOperationException`. Neuer Code liest Geräte über `UnityEngine.InputSystem`.
- `MobileInput` liest Touch und Maus über **einen** Codepfad: `Pointer.current` ist
  auf dem Handy der Touchscreen (erster Finger), im Editor die Maus. Die Wisch-Logik:
  6 mm Deadzone, ein Wischer pro Berührung, ausgelöst schon während des Ziehens,
  spätestens beim Loslassen. Bis v1.4.5 ging ein kurzer, schneller Wischer
  verloren, der die Deadzone erst mit seiner letzten Bewegung verließ. Das Messen
  beim Loslassen klappt auch auf dem Handy: Der Touchscreen behält dann die
  letzte Position, das Input System setzt nur Delta und Tap-Zähler zurück.
  Die Richtung entscheidet die längere Achse, nur ein überwiegend waagrechter
  Wischer wechselt also die Spur. Bis v1.4.5 zählte allein das Vorzeichen von x,
  da reichte ein Wisch nach oben mit etwas Seitendrift.
- **Deadzone in Millimetern** (seit v1.4.6, vorher feste 100 px, je nach Display
  etwa 5 bis 9 mm Wischweg): `MobileInput` rechnet die 6 mm in `Awake` über
  `Screen.dpi` in Pixel um. Meldet ein Gerät keine dpi (`Screen.dpi` ist 0),
  nimmt es 420 dpi an, ein typisches Handy, das ergibt knapp 100 px. Im Editor
  gilt die dpi des Monitors, hier 168, also 40 px. Ob sich 6 mm gut anfühlen,
  vor v2.0 auf dem Handy prüfen.
- **Für v1.9.0 vorbereitet:** `MobileInput` meldet auch senkrechte Wischer
  (`HasSwipedUp`, `HasSwipedDown`) und Doppeltipps (`HasDoubleTapped`), nur liest
  sie noch nichts im Spiel. Ein Doppeltipp sind zwei Berührungen, die höchstens
  0,3 s nacheinander aufsetzen, die erste ohne Wischer losgelassen. Er zählt beim
  Aufsetzen der zweiten, und die startet keinen weiteren (wie bei Android).
- **Tasten zum Testen im Play Mode:** Die Pfeiltasten wirken wie Wischer, ←/→
  wechseln also die Spur, zweimal schnell dieselbe ergibt eine Rolle. Zweimal Leertaste ist ein Doppeltipp, die Leertaste
  ist kein UI-Submit (das ist nur Enter). Gamepad-Steuerung und A/D gibt es
  bewusst nicht (Entscheidung Oktober 2026). Im Editor kommen Tastatur und Maus
  nur an, wenn das Game-Fenster den Fokus hat (Standardverhalten des Input
  Systems) - vorher einmal ins Game-Fenster klicken.
- Das UI läuft über `InputSystemUIInputModule` am EventSystem, mit den
  Standardaktionen aus dem Paket (`DefaultInputActions`), außer „Cancel“ (Escape):
  Die ist seit v1.4.5 abgehängt, siehe „Pause“. Das alte
  `StandaloneInputModule` erkennt mit dem neuen Backend keinen Klick mehr - nicht
  zurücktauschen.
- **Tippen und Ziehen** (seit v1.5.5): Eine Berührung wird erst zum Ziehen, wenn der Finger sich
  so weit bewegt wie unter Android, 8 dp (`DragThreshold` am EventSystem, aus `Screen.dpi`, ohne
  dpi wie bei 420, nie unter Unitys 10 Pixeln), bei 420 dpi also 21 Pixel. Unitys 10 Pixel sind auf
  dem Handy unter einem Millimeter: Ein Tipp, der leicht wackelt, zöge sonst die Liste oder das
  Sheet, auf dem sein Button liegt, und der Button klickte nicht. Das betrifft die Pause, die sich
  seit v1.5.5 wegwischen lässt, die Listen der Settings und der Achievements und die Credits. Im
  Editor bleibt es bei 10 Pixeln.
- Eingaben lassen sich im Play Mode per `InputSystem.QueueStateEvent` simulieren
  (so wurde die Umstellung getestet: UI-Klick, Pfeiltasten, Maus-Wischer). Ohne
  Fokus aufs Game-Fenster dafür vorübergehend `InputSystem.settings`
  umstellen (`editorInputBehaviorInPlayMode = AllDeviceInputAlwaysGoesToGameView`,
  `backgroundBehavior = IgnoreFocus`) und danach zurücksetzen. Die Settings sind
  kein Asset, sie leben nur im Speicher. Solange sie umgestellt sind, landet auch
  jeder echte Klick im Editor im Spiel. Touch geht über einen virtuellen
  Touchscreen (`InputSystem.AddDevice<Touchscreen>()`, Ereignisse als
  `TouchState`), den man danach wieder entfernt. Abläufe über mehrere Frames
  (Wischer, Doppeltipp) spielt ein Handler an `Application.onBeforeRender` ab,
  ein Schritt pro Frame.
- **Vorsicht, Auto-Pause beim Simulieren:** Ein Fokuswechsel im Editor pausiert
  den Run, und mitten auf dem Bildschirm liegen dann Settings- und
  Continue-Button. Weitere simulierte Tipps in der Mitte klicken sich durch die
  Menüs. In v1.4.6 verstellte ein Test so Lautstärke und „Use new Sound“. Im Test
  bei einer Pause die restlichen Schritte verwerfen und den Spielstand vorher und
  nachher vergleichen.
- **Klicks für Tests so simulieren, nicht per `onClick.Invoke()` von außen.** Ein
  echter Klick läuft im EventSystem vor den `Update()`-Methoden der Spielskripte,
  im selben Frame (Execution Order -1000, eingetragen in der `.meta` von
  `EventSystem.cs` im Paket `com.unity.ugui`). Der Revive-Bug (v1.4.4) trat nur so
  auf - per `onClick.Invoke()` aus dem Editor sah alles gut aus. Kommen echte
  Eingaben nicht an, weil Unity im Hintergrund läuft, tut es ein eigenes System im
  `PlayerLoop` unter `PreUpdate`, das `ExecuteEvents.Execute` mit
  `pointerClickHandler` auf dem Button aufruft: Es läuft wie ein echter Klick vor
  allen `Update()`-Methoden. So wurde in v1.4.9 der Revive getestet, seit v1.4.11
  tippt `RunTests` genauso.

## Pause

Seit v1.5.0 ist die Pause ein Zustand des Spiels, `GameState.Paused` (siehe
„Spielzustand“). `GameManager.Pause()` wechselt aus dem Run hinein, `Continue()` zurück.
Der Zustand gehört zum `GameManager` und beginnt nach dem Szenen-Reload hinter „Exit“
wieder im Hauptmenü. Von v1.4.5 bis v1.4.13 war die Pause ein eigenes statisches Flag,
`PauseMenu.IsPaused`. Bis v1.4.4 gab es zwei Flags, und eines davon blieb nach „Exit“
aus der Pause auf `true` stehen.

- `Pause()` und `Continue()` sind von überall gefahrlos aufrufbar, nicht nur von
  den Buttons. `Pause()` greift nur im Run (also nicht im Menü, im Hangar oder auf
  dem Todesbildschirm) und nur einmal, `Continue()` nur aus der Pause. Darauf baut
  die Auto-Pause auf.
- **Die Pause hält alles im Frame des Tipps an** (seit v1.5.0): Schiff, Kamera und
  Score bewegen sich in diesem Frame nicht mehr. Bis v1.4.13 liefen sie noch einen
  Frame weiter, weil Unity die Frame-Zeit schon vor dem Tipp berechnet hatte, erst
  der nächste Frame stand still. Im Frame von „Continue“ bewegt sich weiterhin
  nichts, seine Frame-Zeit entstand noch in der Pause. Wischer in der Pause wirken
  nicht, der `PlayerMotor` liest sie nur im Run.
- **Auto-Pause** (seit v1.4.5): Der `GameManager` (bis v1.4.13 das `PauseMenu`)
  pausiert von selbst, sobald die App
  den Fokus verliert (`OnApplicationFocus(false)`) oder in den Hintergrund geht
  (`OnApplicationPause(true)`). Beim Verlassen der App meldet Android beides, eine
  heruntergezogene Benachrichtigungsleiste nur den Fokusverlust, und ohne Pause
  flöge das Schiff dabei weiter. Weiter geht es nur über „Continue“, nie von
  selbst. Im Editor zählt schon ein Klick außerhalb des Game-Fensters als
  Fokusverlust und pausiert den Run.
- **Auto-Pause testen:** Im Editor die beiden Methoden des `GameManager` per
  Reflection aufrufen, in jedem Zustand (Menü, Hangar, Run, Pause, Settings, Tod, nach
  Revive). Ein anderes
  Editor-Fenster per `EditorWindow.FocusWindowIfItsOpen` zu fokussieren, löst
  zwar echt aus, aber verzögert, solange Unity selbst nicht im Vordergrund ist.
  Den echten App-Wechsel gibt es nur auf dem Handy.
- Von Hand pausiert nur der Pause-Button. Eine Zurück-Geste auf Android oder
  Escape am PC gibt es bewusst nicht (Entscheidung Oktober 2026). Auch die
  Standardaktion „Cancel“ am `InputSystemUIInputModule`, die auf Escape lag, ist
  seit v1.4.5 abgehängt, weil kein UI-Element darauf reagierte.
- „Zurück“ in den Settings (`SettingsScreen`) zeigt den Screen des Zustands: Die
  Settings lassen ihn stehen, „Zurück“ führt also ins Pause- oder ins Hauptmenü.
- „Exit“ im Pause-Menü ruft `GameManager.ReturnToMenu`, also einen Szenen-Reload, seit v1.5.5
  hinter der Blende (siehe „Spielzustand“), die in unskalierter Zeit auch in der Pause zugeht.
  `GameManager.Awake` setzt dabei `Time.timeScale` zurück.
- **Die Pause kommt von unten** (seit v1.5.5, siehe „Übergänge“ unter „UI“): Ihr Sheet fährt herauf
  wie ein Tablet, und ihre Abdunklung blendet über dem stehenden Run ein. Mit Continue sinkt es wieder
  hinab, während der Run schon weiterläuft. Ein Finger kann es auch nach unten wegwischen, das wirkt
  wie Continue.
- Die Musik läuft in der Pause bewusst weiter (Entscheidung Oktober 2026), so hört
  man den Musikregler, wenn man die Settings aus der Pause öffnet. Beim Tod
  pausiert sie dagegen, siehe „Audio-System“.
- Die Pause zeigt den Run bisher (Zeit, Score, Münzen, Highscore, Strecke) und hat die
  Schalter für Musik und Effekte (seit v1.5.1, bis Schritt 3a standen sie in den
  Settings). Die Zahlen setzt der `PauseMenuScreen` beim Einschalten, der Run steht still.
- **Zum Testen das Schiff anhalten.** Ohne Steuerung kracht es nach 2-3 s ins
  erste Hindernis, und der Test landet auf dem Todesbildschirm. Den Run per Code
  starten und `PlayerMotor.m_speed` per Reflection auf 0 setzen: Der Run bleibt
  aktiv, das Schiff bewegt sich aber nicht. Der Punkte-Multiplikator wird dabei
  negativ (1 plus Geschwindigkeit minus Startgeschwindigkeit), ein Testartefakt.

## Audio-System

Zentral ist `AudioSystem` (DontDestroyOnLoad, Singleton) mit drei AudioSources:
One-Shot-SFX, Motor-Loop, Musik. Alle drei routen in `GameAudio.mixer`
(Master → Music / SFX).

**Die Gruppe Master steht auf -3 dB** (seit v1.7.0, Moritz, 24.12.2026): Die neue Spielmusik ist
bis 0 dB ausgesteuert, mit Motor und Effekten darüber übersteuerte die Summe. In 32 s aus dem
Spiel (siehe „Die fertige Mischung aufnehmen“) läge sie mit 0 dB an 10 Stellen über der Grenze,
mit -3 dB an keiner, die lauteste liegt bei -0,05 dB. Der Wert steht im Snapshot des Mixers
(`m_FloatValues`), die Regler im Spiel ändern nur Music und SFX.

**Clips liegen nicht im AudioSystem, sondern in `AudioBank`-ScriptableObjects** -
`ClassicBank.asset` (Originalsounds 2020) und `NewBank.asset`. Umschalten heißt
Bank wechseln. Wichtig für die Erweiterung:

- **Einen neuen Sound hinzufügen = ein Feld mit Property in `AudioBank.cs`**, dazu
  eine `Play…`-Methode im AudioSystem. Beide Banks bieten den Slot dann automatisch
  an. Nicht zurück zu Einzelfeldern im AudioSystem gehen. Hört man einen Sound ständig, bekommt
  er mehrere Varianten in einer Liste wie `m_laneChanges`. Sie kommen reihum, denn Zufall aus
  `UnityEngine.Random` änderte die Strecke, die `RunTests` mit festem Zufall fliegt.
- Ein leerer Slot bleibt still, bis v1.7.1 sprang dann die andere Bank ein. Seit v1.7.0 hat `NewBank` in
  jedem Slot einen eigenen Sound: die zwei neuen Musikstücke, fünf SFX von Moritz (Button,
  Münze, Schiff wählen, kaufen und zu wenig Münzen, fürs Erste fertig) und sieben von Claude
  (Explosion, Motor, Achievement, Start, Spurwechsel, Highscore und Plattform, siehe unten). In
  Classic sind alle leer, die es 2020 nicht gab, nur Kaufen klingt wie `ShipSelect` (siehe „Classic Mode“). Für Musik und Explosion hat jede Bank eine Lautstärke, in
  `NewBank` steht sie auf 1. Über
  Unity gespeichert ändert eine Bank nur die Zeilen, die sich ändern, der alte Eintrag
  `Assembly-CSharp::AudioBank` bleibt stehen (geprüft in v1.5.3 an Kopien beider Banks).
- **Zu wenig Münzen** klingt nach `PurchaseDenied.wav`, bis v1.7.0 `ShipDeselect.wav` (Moritz,
  24.12.2026: „ShipDeselect in Kaufen ohne genug münzen umfunktionieren“): Ein Schiff abwählen gibt
  es im Spiel nicht, der Sound spielte also nirgends. Im Live-Set heißt seine Spur noch „Deselect“,
  der Export gehört unter den neuen Namen.
- **Sieben Sounds sind gerechnet statt aufgenommen** (seit v1.7.0, von Claude auf Wunsch von
  Moritz, 24.12.2026), in Python nur aus Rauschen und Sinus, ohne fremde Samples. Die Skripte
  liegen in `Space-Escaper/Recordings/`, unter `Explosion/Scripts/` und `Sounds/Scripts/`, den
  Ordner ignoriert Git.
  - **`New/Explosion.wav`** (gefällt Moritz): Knall, zwei Schläge, Grollen, Feuer, Druckwelle,
    klirrendes Metall, Knistern und etwas Raum. 2,9 s, so laut wie die von 2020 (-7,6 LUFS in den
    lautesten 400 ms). Was ein Handy-Lautsprecher davon wiedergibt (über 350 Hz), ist rechnerisch
    2,6 dB lauter.
  - **`New/Engine.wav`:** eine Schleife von 6 s aus Triebwerksrauschen, Grollen und einem Brummton
    auf F, dem häufigsten Ton der neuen Spielmusik, so reibt er sich nicht mit ihr. Nahtlos ist
    sie, weil sich alles darin nach genau 6 s wiederholt, auch das Rauschen. Die Datei hat schon
    22050 Hz, denn beim Umrechnen im Import entstünde eine Naht. -19 LUFS: Unter der neuen Musik
    ist er rechnerisch so präsent wie der alte Motor unter der alten. Der liegt fast ganz unter 160 Hz,
    auf einem Handy-Lautsprecher kommt der neue rund 10 dB lauter an.
  - **`New/AchievementUnlocked.wav`:** ein dumpfer Schlag und vier schnelle Glockentöne (F, A, C, F)
    mit den Obertönen der neuen Münze, der letzte klingt mit einem leisen Akkord aus. 1,7 s,
    -16,5 LUFS, damit das Popup mitten im Run über der Musik zu hören ist.
  - **`New/Launch.wav`** (Moritz: „wo kurz so engine start kommt, aber so ohne klickern“): Das
    Triebwerk läuft an, 1,7 s lang. Rauschen, Brummen und Turbine steigen mit der Drehzahl, nach
    0,37 s ist es am lautesten (-14 LUFS), dann bleibt der Motor übrig. Nichts darin tickt oder
    klingelt, nur im allerersten Run klingen die Glocken des Achievements LIFTOFF dazu.
  - **`New/LaneChange1.wav` bis `3`:** ein kurzer, leiser Luftzug (0,3 s, -27 LUFS).
  - **`New/NewHighscore.wav`** (Moritz: „aber subtle“): drei weiche Töne (F, C, F) mit leisem Akkord,
    2,2 s, -21 LUFS.
  - **`New/PlatformSlide.wav`:** Rollen und Motor der Plattform, dann rastet sie ein, 1,05 s, -20,5 LUFS.
- **Der Motor blendet ein und aus** (seit v1.7.0): beim Start des Runs 1,2 s lang unter dem
  Startsound, sonst und ohne Startsound in 0,1 s, gerade langsam genug, dass nichts knackt. `Launch.wav` enthält nur,
  was der Loop in dieser Zeit noch nicht bringt, `k_LaunchFadeDuration` im `AudioSystem` und `FADE`
  im Skript des Sounds gehören also zusammen. Gerechnet wird mit der echten Uhr
  (`Time.realtimeSinceStartup`): Der Startsound läuft auch in den langen Ladeframes nach „Play
  again“ weiter, und in der Pause steht die Zeit des Spiels. Geht die App in den Hintergrund, ist
  der Motor sofort still, denn danach kommt vielleicht kein Frame mehr.
- **Die fertige Mischung aufnehmen** (seit v1.7.0): `python record.py Run` in
  `Recordings/Sounds/Scripts/` spielt im offenen Editor einen Ablauf über die echten Buttons und
  schreibt `Recordings/Sounds/Run.wav`, in 35 s und ohne einen Ton aus den Lautsprechern. Es zeigt,
  wann welcher Sound spielt und ob etwas übersteuert, einen eigenen Ablauf nimmt es als zweites
  Argument. Was dabei zählt, falls man es ändert:
  - `AudioListener.volume` springt beim Start des Play Mode auf 1 zurück, still bleibt es nur über
    den Mute-Knopf der Game View (`EditorUtility.audioMasterMute`). Läuft `AudioRenderer`, gibt
    Unity nichts mehr an die Lautsprecher, erst dann löst das Skript ihn.
  - `AudioRenderer` braucht `Time.captureFramerate` und rechnet in Blöcken von 1024 Samples, ein
    Frame hat nur 800. Den Rest merkt es sich nur, wenn `Render` in jedem Frame läuft, auch mit 0
    Samples, sonst kommt nie etwas.

Vier Fallen, die hier schon einmal Bugs verursacht haben:

- **Nichts in der Szene zeigt aufs AudioSystem.** Es überlebt den Reload per
  `DontDestroyOnLoad`, die Kopie aus der neu geladenen Szene zerstört sich in
  `Awake()`. Eine Inspector-Referenz oder ein persistenter OnClick-Aufruf darauf
  zeigt nach dem ersten Reload ins Leere. Alles geht deshalb über
  `AudioSystem.Instance`, und das AudioSystem selbst kennt nichts in der Szene:
  - Die Bedienelemente für den Ton verbindet seit v1.5.0 der Screen, auf dem sie stehen,
    in `OnEnable`, und zeigt dabei den Stand des AudioSystem: unter `UI/Settings` der
    `SettingsScreen` die Regler `MusicSlider` und `SfxSlider` (seit v1.5.1, bis dahin
    eine Gesamtlautstärke), bis v1.7.1 auch „Classic Mode“, der damals nur die Sounds wechselte, unter `UI/PauseMenu` der
    `PauseMenuScreen` die Schalter `MusicButton` und `SfxButton` (seit v1.5.1, bis dahin in
    den Settings), im Classic Mode hat der `ClassicSettingsScreen` die beiden Schalter. Ein neues Bedienelement für den Ton
    kommt in einen der beiden heutigen Screens. Am `SfxSlider`
    selbst sitzt seit v1.7.0 ein `SliderReleaseSound`: Beim Loslassen klingt eine Münze in der neuen
    Lautstärke. Die Musik braucht das nicht, sie läuft beim Ziehen. Bis v1.4.13
    hielt das AudioSystem die Referenzen selbst und übernahm sie nach jedem Reload
    von seiner Szenenkopie (`AdoptSceneReferencesFrom`). Geprüft in v1.5.0 über die
    echten Buttons: Öffnen aus Hauptmenü und Pause, alle vier Elemente umschalten,
    Szene neu laden, der neue Stand ist zu sehen und lässt sich zurückschalten.
  - Klicksounds kommen von der Komponente `ButtonClickSound` am jeweiligen Button.
    Die alten Klick-Events zeigten seit Februar 2026 ins Leere. Kauf-Buttons haben
    bewusst keinen Klick, sie spielen eigene Select-/Kauf-Sounds; der Start-Button
    hatte nie einen, seit v1.7.0 klingt dort der Startsound. Die beiden Stumm-Schalter spielen ihren Klick seit v1.5.0 über
    ihren Screen (seit v1.5.1 die Pause), nach dem Umschalten: Wer die SFX ausschaltet, hört
    keinen Klick, wer sie einschaltet, hört ihn. Vorher ergab sich das nur aus der
    Reihenfolge, in der die Listener dazukamen.
  - Auf den Spielverlauf hört es über die statischen Ereignisse des `GameManager`
    (seit v1.5.0, siehe „Spielzustand“). Die brauchen keine Referenz und überleben
    den Reload. Die Kopie aus der neu geladenen Szene meldet sich gar nicht erst an.
- **Musik und Motor regelt nur das AudioSystem,** nach dem Spielzustand (seit
  v1.5.0). Die Methoden dafür sind privat, Musik oder Motor von anderswo zu steuern,
  kompiliert also nicht. Bis v1.4.13 teilten sich `GameManager`,
  `PlayerMotor` und `PauseMenu` diese Aufgabe, und ein Musik-Stopp in
  `PlayerMotor.StartRunning()` würgte früher die gerade gestartete Spielmusik ab.
  Einzelne Sounds (Explosion, Münze, Klicks, Kauf, Spurwechsel, Highscore, Plattform) spielt
  weiter, wer sie auslöst, nur der Startsound gehört zum Motor.
- **Mute ist Pause, nicht Lautstärke 0.** Musik wird pausiert (Position bleibt
  erhalten, Dekodierung stoppt wirklich), SFX werden gar nicht erst abgespielt.
  Beim Tod hält das Spiel die Musik seit v1.4.4 genauso an (`PauseMusic`, heute bei
  `ShipCrashed`), ein Revive setzt sie an derselben Stelle fort (`ResumeMusic` bei
  `ShipRevived`).
  Ein eigenes Flag (`m_isMusicOnHold`) hält beides auseinander: Entstummen auf dem
  Todesbildschirm startet die Musik nicht, ein Revive startet keine
  stummgeschaltete. Zurück ins Menü hebt `PlayMenuMusic` den Hold auf. Ein Regler ganz
  unten wirkt wie Stummschalten (seit v1.5.1): Die Musik pausiert, Effekte und Motor
  schweigen, beides ohne den Schalter umzulegen.
- **Die Regler sind nicht linear.** `SetMusicVolume` und `SetSfxVolume` (seit v1.5.1,
  bis dahin eine Gesamtlautstärke über `AudioListener.volume`) bilden die
  Reglerposition exponentiell auf einen 40-dB-Bereich ab (`k_VolumeRangeDb`), sonst
  passiert die gesamte hörbare Änderung in den unteren 20 % des Wegs. Wichtig:
  Den Wert zu quadrieren hilft **nicht** - eine Potenzkurve streckt den dB-Bereich
  gleichmäßig und lässt das Ungleichgewicht bestehen. Die Lautstärke geht an die
  Gruppen Music und SFX in `GameAudio.mixer`, über deren freigegebene Parameter
  `MusicVolume` und `SfxVolume`, ganz unten mit -80 dB. So gilt sie für jede Quelle in
  der Gruppe, nicht nur für die drei des AudioSystem. Den Spielstand übernimmt der Mixer
  in `AudioSystem.Start`, nicht in `Awake`. Im Spielstand steht die
  Reglerposition, nicht die Amplitude. Beim Ziehen wird bewusst nicht gespeichert
  (60×/Sekunde Schreibzugriff): Der Wert steht nur in `SaveSystem.Data` und kommt in
  `OnApplicationPause`/`OnApplicationQuit` des `AudioSystem` auf die Platte. Freigegeben
  sind die Parameter per Text: `m_ExposedParameters` in `GameAudio.mixer` nennt je
  Parameter die GUID der Lautstärke seiner Gruppe (`m_Volume` des
  `AudioMixerGroupController`) und einen Namen. Nach `ImportAsset` mit `ForceUpdate` kennt
  Unity sie, ohne die Datei umzuschreiben.

**Import-Einstellungen** (September 2026 nach Unity-Empfehlung gesetzt): Musik auf
*Streaming* + Load In Background, SFX auf *Decompress on Load* mit 22050 Hz und
Vorbis-Qualität 0.6. Das hat den PCM-Speicher von ~75 MB auf ~0,8 MB gesenkt. Neue
Clips entsprechend importieren, sonst landen sie wieder komplett im RAM.

- **Die SFX der `NewBank` haben dazu „Preload Audio Data“ an** (seit v1.7.0). Sonst lädt jeder
  erst, wenn er zum ersten Mal spielt, und der Frame der Münze oder des Crashs wartet darauf (im
  Editor 0,2 bis 3,7 ms). Zusammen belegen sie 1,7 MB und 200 KB im Build. Die von 2020 laden
  weiter erst bei Bedarf, also nur im Classic Mode.
- **Eine neue WAV** importiert Unity mit voller Rate und Qualität 1, das meldet `AudioBankTests`.
  Ersetzt man eine unter demselben Namen, behält sie ihre Einstellungen.
- **Hörbar kostet das nichts:** Über 11 kHz, was bei 22050 Hz wegfällt, liegen Moritz' Sounds
  mindestens 45 dB unter dem Rest, und Pegel und Klang blieben gleich. Was Unity nach dem Import
  wirklich abspielt, gibt `AudioClip.GetData` her, damit ist auch die Naht des Motors geprüft.

**Ableton-Projekt der neuen SFX:** In `Audio/New/SoundEffects Project/` entstehen
die neuen Sounds als Live-Set (seit Oktober 2026). Es liegt bewusst in `Assets/`,
neben den fertigen Sounds (Entscheidung Oktober 2026).

- **Im Repo** sind `SoundEffects.als` (in LFS, jeder Commit hält einen Arbeitsstand
  fest), `Ableton Project Info/` und später `Samples/` mit eigenen Aufnahmen und
  gesammelten Samples. **Nicht im Repo,** jeweils samt `.meta`: `Backup/` mit
  Abletons eigenen Sicherungen (das Repo ersetzt sie), die `.asd`-Analysedateien, die
  Ableton neben Samples legt, und die `Desktop.ini` für das Ordner-Symbol. Aus
  `Samples/` kommen nur die Samples selbst ins Repo, keine `.meta`: Live legt die
  Ordner darin selbst an, oft leer, und Git hält keine leeren Ordner. Ihre `.meta`
  stünden nach einem Clone ohne Ordner da. Weil nichts im Spiel auf das Live-Projekt
  zeigt, schadet es nicht, dass Unity sie nach einem Clone neu anlegt (seit v1.4.9).
  Die Regeln stehen am Ende der `.gitignore`.
- **Zum Öffnen nach einem Clone** braucht es Ableton Live 11 mit Core Library
  (gespeichert mit 11.3 Standard) und das Plugin Unison Zen Master (VST3). Alle
  Samples des Sets stammen aus der Core Library, das Set verweist nur auf sie (Stand
  Oktober 2026). Kommen Samples von woanders dazu, holt File > Collect All and Save
  sie ins Projekt. Samples aus Core Library und Packs dabei nicht mitkopieren, das
  Repo ist öffentlich.
- **Lizenz der Samples** (EULA von Ableton, Abschnitt 5(3), ableton.com/en/eula, gelesen am
  26.12.2026): Klänge daraus dürfen ins Spiel, eine Nennung verlangt sie nicht. Verboten ist, die
  Samples weiterzugeben und ein unverändertes Sample ganz allein als Spielsound zu nehmen. Die
  fünf im Spiel sind kurze Stücke aus einem Loop oder mit einem Instrument gespielt, alle durch
  EQ, Kompressor und Sättigung bearbeitet.
- **Ins Spiel kommen nur die Exporte:** fertige SFX als WAV nach `Audio/New/`
  exportieren und wie oben importieren. Banks und Code zeigen nie auf Dateien im
  Projektordner.
- **Folge des Platzes in `Assets/`:** Unity legt für jede Datei im Projektordner eine
  `.meta` an und importiert Aufnahmen in `Samples/` als AudioClips. In den Build
  kommen sie nur, wenn etwas auf sie verweist.

## Vibration

Seit v1.7.0 vibriert das Handy bei Münzen und beim Crash (Moritz, 25.12.2026: „Ja machen wir so.“),
von Anfang an. Der Schalter dafür steht in den Settings unter GAME, er speichert sofort und vibriert beim
Einschalten gleich einmal wie ein Crash.

- **Code:** die statische Klasse `Vibration` in `Scripts/Game/`. `Coin` ruft `VibrateForCoin`, der `PlayerMotor`
  `VibrateForCrash`. Sie spricht direkt mit dem Vibrator von Android, denn `Handheld.Vibrate` kennt keinen kurzen
  Impuls. Alles dafür entsteht einmal beim Start, eine Münze kostet nur noch den Aufruf.
- **Münze:** der fertige Effekt `EFFECT_TICK`, vor Android 10 ein schwacher Impuls von 15 ms. **Crash:** ein Stoß mit
  voller Kraft, der in 0,27 s abklingt und bei 0 endet, sonst schwingt der Motor nach. Ab Android 13 sagt jede
  Vibration dazu, wofür sie ist: `USAGE_MEDIA`, das ist auch für Spiele gedacht.
- **Die Berechtigung** `android.permission.VIBRATE` bringt `Plugins/Android/Vibration.androidlib` mit. Ihre
  `build.gradle` braucht zwei Dinge: einen Namespace, den lässt Unity in der weg, die es sonst selbst schreibt, und
  dann scheitert der ganze Build, und `minSdk`, sonst hält Android die Bibliothek für uralt, und die App fordert auch
  Telefonstatus und Speicherzugriff an. Geprüft an der APK eines kleinen Testprojekts
  (`aapt2 dump permissions`). Wer das Plugin ändert oder ein neues dazulegt, prüft es dort wieder.
- **Im Editor** passiert nichts, Tests hören auf `Vibration.Vibrated`. Im Classic Mode vibriert auch das Handy nicht.
- **Auf dem Handy** ist noch nichts gespürt oder gemessen: wie sich beides anfühlt, ob viele Münzen hintereinander
  stören und was ein Aufruf kostet.

## Classic Mode

Seit v1.7.2, zuerst als Versuch auf dem Branch `test`, seit dem 29.12.2026 steht fest, dass er bleibt (Moritz: „Ich finde der
Classic mode bleibt schon“). Ein Schalter in den Settings zeigt das Spiel wie das Original, gemeint ist v1.2 vom November 2020.
Strecke, Treffer, Tempo, Kamera im Run, Preise und Spielstand bleiben, alles, was man sieht und hört, kommt aus 2020: Himmel,
Licht, Raumhafen, Hangar, Schiffe, Flammen, Felsen, Münzen, Effekte, Sounds und die UI. Auch das Schiff fliegt wie damals.

- **Der Look geht vor** (Moritz, 29.12.2026: „es soll vorallem halt vom look und sound so sein wie og.“). Der Code darf neu sein,
  und die alten Modelle darf man reparieren und schlanker machen, „aber nichts was den look ändert“. Vorlagen sind fünf
  Screenshots von Moritz von damals und der Trailer, sie liegen in `Recordings/ClassicMode/`. Gemessen, nicht geschätzt: Platz
  und Größe jedes Knopfs, Kamera, Plattform und Schiff im Hangar.
- **Was es 2020 nicht gab, zeigt er nicht** (Moritz, 29.12.2026: „Genau so“). Das gilt auch für alles, was noch kommt, etwa
  Collectibles (v1.8.0) und Schild (v1.9.0): Im Modus bleibt es weg und braucht dort keinen alten Look.
- **Alles Alte steht in einem Asset,** `Data/ClassicMode/Resources/ClassicLook.asset`: Himmel, Licht, Raumhafen, Hangar, die
  Screens, Explosion und Münzstaub, zu jedem Schiff von 2020 Modell, Größe im Hangar und Flamme und zu jedem Modell der Strecke
  sein altes. Was die Szene oder ein `ShipData` verlinkt, läge immer im Speicher. Aus dem `Resources`-Ordner lädt das Spiel es
  erst, wenn der Modus an ist, und danach verschwindet es wieder. In den Build kommt es immer.
- **Entschieden wird einmal, wenn die Szene lädt:** `ClassicMode` unter `Systems` wacht vor allen anderen auf
  (`DefaultExecutionOrder(-200)`), liest `SaveData.IsClassicMode` und tauscht Himmel, Licht, Raumhafen, Hangar und Screens. Was
  erst später entsteht, fragt dort nach, wie es aussieht: `PlayerShip` und `Hangar` (`GetModel`, `GetEngineFlame`,
  `GetHangarScale`), `TileManager` (`DressTile`), `PlayerMotor` und `Coin` (`Look.Explosion`, `Look.CoinDust`), das
  `AudioSystem` nach der Bank (`IsOn`). Neues, das 2020 anders aussah, macht es genauso.
- **Die Strecke** entsteht wie heute, danach tauscht `ClassicTile` am Abschnitt an jedem `MeshFilter` Mesh und Material gegen die
  von 2020 (`ClassicTrackPiece`, im Editor 0,05 ms pro Abschnitt). Collider, `Spinner` und Plätze bleiben: Derselbe Run endete in
  beiden Looks auf den Zentimeter genau an derselben Stelle. Das Leuchten der Münze hat kein Vorbild und geht aus. Ein neues
  Modell auf der Strecke braucht hier auch ein altes, das prüft `ClassicModeTests`.
- **Geflogen wird wie 2020** (Moritz, 29.12.2026: „die neuen flight controls also so wie die barrel roll und so raus“): Neigung,
  Nase und Rolle sind aus. Beim Crash wackelt die Kamera nicht, und das Handy vibriert nicht, denn beides gab es damals auch
  nicht, und die alten Settings hätten keinen Schalter dafür. `ShipTilt`, `CameraMotor` und `Vibration` fragen `ClassicMode.IsOn`.
- **Die UI** ist ein Prefab mit sechs eigenen Screens, `Prefabs/ClassicMode/ClassicUI.prefab`: Hauptmenü, Run, Pause, Settings,
  Hangar und Tod. `ScreenManager.ChangeScreens` setzt sie an die Stelle der heutigen, Übergänge und Blende laufen wie heute.
  - **Skripte:** je ein kleines in `Scripts/ClassicMode/` (`ClassicScreen` und die davon erben). Nur der Hangar nimmt den heutigen
    `ShopScreen`, ihm fehlen dann Münzen und Familienname. Ein Prefab kann nicht in die Szene zeigen, die Screens suchen sich
    `GameManager` und Co. deshalb beim Aufwachen.
  - **Die Bilder von 2020** sind direkt drauf, mit ihren englischen Wörtern in Neuropol X. Die alte UI ist deshalb in jeder
    Sprache englisch. Text sind nur die Zahlen (ohne Tausenderpunkt, wie damals), „Tap to start“ und „Classic Mode“, in Bruno Ace.
    Auf dem Todesbildschirm standen die Zahlen 2020 in Good Times, etwas fetter. Das bleibt so (Moritz, 29.12.2026: „fein so“).
  - **Den Kopf „Settings“,** den Preisknopf ohne Preis und den grünen Knopf ohne Wort macht `classic_pictures.py` aus den alten
    Bildern. Der Kopf liegt als Flicken auf der Tafel der Pause, so braucht der Atlas die große Tafel nur einmal.
  - **Jedes Bild behält seinen durchsichtigen Rand:** „Select“, „Selected“ und der Preisknopf teilen sich einen Platz. Eng
    zugeschnitten war der Preisknopf darin zu einem hohen Block gezogen (gefunden von Moritz), das meldet jetzt `ClassicModeTests`.
  - **Im Hauptmenü** steht der Schriftzug „SPACE ESCAPER“, und „Tap to start“ sitzt zwischen Schiff und Hangar-Knopf (Moritz,
    29.12.2026). Der Schriftzug ist der aus dem Menü von v1.3, so groß und so hoch wie dort. Das Logo von 2020 mit Mutter, Schiff
    und Felsen liegt in `Branding/TitleLogo.png`.
  - **Nicht dabei,** weil es das 2020 nicht gab: Popups und Wisch-Hinweis im Run, Lautstärke, Sprache, Vibration, Farbschemata,
    Credits, Achievements und Collectibles. Achievements zählen trotzdem und warten an der Medaille des heutigen Menüs.
  - **Die Settings** kennen wir auf keinem Bild, sie folgen der Pause. Das bleibt so (Moritz, 29.12.2026: „ja passt so, mehr gab
    es nicht meine ich“).
- **Der Schalter** speichert und lädt die Szene hinter der Blende neu. In der heutigen Pause ist er ausgegraut (Canvas Group mit
  Alpha 0,16, im linearen Licht so hell wie 40 % in den Mockups), denn das Neuladen beendete den Run. Zurück geht es über den
  grünen Knopf „Classic Mode“ in den alten Settings, den es nur im Menü gibt.
- **Der Hangar** hat eine eigene Kamera: `ClassicHangar` nennt ihren Platz und ihr Sichtfeld, `Hangar.ChangeBuilding` stellt sie
  dorthin. Das Gebäude ist gekrümmt, die Plattform nicht. Sie steht still wie 2020, eine andere Familie ist sofort da. Bei der
  Fahrt ginge sie auf 16:9 und Tablets durch die Kisten vorn links.
- **Glanz wie im Standard-Shader** (`_GLOSS` in `ANIMO/BendWorld`): Raumhafen und Plattform hatten 2020 Unitys Standard-Shader mit
  einem weichen Glanz, der Raumhafen mit Smoothness 0,5, die Plattform mit 0 und Grau 0,8. Alles andere ist matt.
- **Die Modelle von 2020** liegen in `Models/ClassicMode/`: `ClassicTrack.fbx` mit den 25 Felsen und der Münze, fertig gedreht und
  so groß wie die heutigen, und `ClassicSpaceport.fbx`. Form, Normalen und UVs sind die von damals, das prüft
  `classic_track_check.cs` Dreieck für Dreieck.
  - **Mittig gesetzt** sind die runden Felsen, wie die heutigen. `003` und `004` ragten beim Drehen sonst ins Schiff auf der
    Spur daneben (2,19 und 2,13 statt höchstens 1,90).
  - **Repariert** sind 289 Dreiecke, die nach innen zeigten, man sah dort in das Modell hinein: 85 im Tunnel (`007`), 71 an drei
    anderen Felsen und 133 am Raumhafen, vor allem an den Sockeln zweier Türme. Sie sind jetzt von beiden Seiten zu sehen
    (`classic_repairs.py`).
  - **Unverändert** sind Schiffe, Hangar und Plattform: Sie haben keinen sichtbaren Fehler, und im Hangar sind es samt Schiff nur
    22.000 Eckpunkte.
  - **Flache Flächen teilen sich ihre Eckpunkte** (Moritz, 29.12.2026: „damit sie weniger eckpunkte haben“). 2020 hatte jede ihre
    eigenen, nur um flach zu sein. Jetzt rechnet `BendWorld` ihre Richtung aus den Ableitungen der Position (siehe „Zwei Fallen“
    unter „Asteroiden“), das sieht genauso aus: die Strecke 56.000 statt 115.000, der Raumhafen 30.000 statt 68.000 Eckpunkte.
    Eine graue Ecke (Vertexfarbe 128) heißt flach. Flächen mit anderen Normalen und hauchdünne behalten ihre und sind weiß.
    Grau statt Schwarz, weil nirgends steht, ob ein Modell ohne Vertexfarben auf dem Handy als weiß oder als schwarz ankommt.
  - **Leichte Modelle für die Ferne:** Die runden Felsen und die Münze haben ein zweites (`Asteroid001Far` …, 100 bis 590
    Eckpunkte). `ClassicTile` zeigt es, bis das Schiff noch 90 Einheiten vom Abschnitt entfernt ist. Der Wechsel ändert im Bild
    nicht halb so viel wie der Flug von einem Frame zum nächsten. 42 der 252 Felsen im Hintergrund sind größer als ihr Modell, bis zu
    17-mal, sie zeigen immer das volle: Beim ersten Versuch sah man an ihnen beim Schwenk am Start gröbere Flächen.
  - Unitys eigene Mesh LODs (seit 6.2) vereinfachen laut Doku Modelle aus vielen getrennten Stücken schlecht, wie es die alten sind.
  - **Wie 2020** verdeckt der rechte Pfeiler hinter dem Tor im Tunnel das Schiff 0,8 s lang, genau dort, wo man nach rechts muss.
    Das bleibt so, ebenso das wenige Licht (Moritz, 29.12.2026: „das ist in ordnung so, wie es gerade ist“).
- **Effekte:** `ClassicExplosion.prefab` ist eine Variante von `BigExplosion`, nach 2,2 s leer. Ihre Druckwelle verzerrte 2020 das
  Bild dahinter, zu sehen war davon ein dünner heller Ring. Den zeichnet jetzt ein Bild (`ClassicShockwave`). Das Feuer hat
  wieder das kräftige Gelb von damals (siehe „Die Leuchtfarbe“ unter „Effekte von 2020“).
  `ClassicCoinDust.prefab` ist wie der heutige Staub ein Effekt für alle Münzen, sein unsichtbares Teilchen löst `DustExplosion`
  aus. Die Wolke bleibt stehen, wo die Münze war, und die schrumpft wieder in 0,25 s.
- **Sounds:** Was 2020 still war, ist im Modus still: Start, Spurwechsel, Highscore und zu wenig Münzen (Moritz, 27.12.2026).
  Musik und Explosion sind so laut wie in der Szene von 2021 (0,72 im Menü, 0,905 im Run, 0,53), und der Motor ist gleich da.
- **VAGOR und FTR 500** gab es in v1.2 nicht, die Pfeile im Hangar überspringen sie (`HasShip`). Wer einen davon fliegt,
  startet mit dem ARISTOCRAT. Im Spielstand bleibt sein Schiff stehen, bis er im alten Hangar ein anderes wählt. Flüge in
  gekauften Schiffen zählt der `AchievementTracker` deshalb nach dem geflogenen Schiff, nicht nach dem im Spielstand.
- **Licht gibt nur die Sonne,** weiß mit 1,0. Was sie nicht erreicht, ist schwarz, im Hangar auch der Fensterrahmen. So
  zeigt es der Trailer von 2020, und die Szene von 2021 (`c49e85f`, Unity 2019.4) erklärt es: „Auto Generate“ war aus und das
  Licht nie gebacken. Das blaue Umgebungslicht aus Unitys Standard-Himmel kam erst mit dem Update auf Unity 6. Am Flügel des
  ARISTOCRAT gemessen: im Trailer (168, 182, 187), im Modus (167, 182, 191), mit dem Umgebungslicht (180, 202, 224).
- **Der Dunst** beginnt im Modus erst in 10.000 Einheiten Entfernung. Den Fog auszuschalten reicht nicht, `Space.hlsl` liest
  seine Grenzen trotzdem.
- **Gezählt** im Editor, derselbe Run in beiden Looks: 174 statt 179 Draw Calls, 7 statt 14 SetPass, 143.000 statt 134.000
  Dreiecke und 132.000 statt 114.000 Eckpunkte. Ein Pixel Fels rechnet 43 statt 119 Anweisungen. Vor den leichteren Modellen
  waren es 216.000 Dreiecke, 474.000 Eckpunkte und 23 Anweisungen, damit lief v1.5.0 auf dem Pixel 9 Pro mit 60 FPS. Der Modus
  selbst lief noch auf keinem Handy.
- **Neu bauen und ansehen:** Die Skripte liegen mit Vorlagen und Bildern in `Space-Escaper/Recordings/ClassicMode/`, den Ordner
  ignoriert Git. Was sie überschreiben, behält seine IDs.
  - **Modelle:** `classic_track.cs`, dann `classic_repairs.py` und `classic_track.py` (Blender), zum Schluss
    `classic_track_check.cs`. `classic_track_sight.py` misst, wie lange der Pfeiler das Schiff verdeckt.
  - **UI:** `classic_pictures.py`, `classic_font.cs`, `classic_ui.cs`. Einzelbilder jedes Screens ohne Play Mode macht
    `classic_ui_shots.cs`.
  - **Der Rest:** `classic_assets.cs` baut Materialien, Prefabs und das Asset, `classic_scene.cs` das Objekt in der Szene.
  - **Ansehen:** `classic_shots.cs` spielt den Modus über seine Buttons durch, `classic_run.cs` fliegt dieselbe Strecke in beiden
    Looks, `classic_crash.cs` nimmt den Crash Bild für Bild auf, `classic_sounds.cs` hört Hangar und Start ab,
    `classic_cost.cs` zählt. `Vergleich-2020-Screens.jpg` zeigt die Screenshots von 2020 neben dem Modus,
    `Eckpunkte-vorher-nachher.jpg` denselben Moment mit den alten und den leichteren Modellen.

## Render Pipeline: URP

Das Projekt lief bis September 2026 auf der Built-in Render Pipeline und wurde auf
**URP** umgestellt (seit v1.7.0 Version 17.7.0). Die Migration ist abgeschlossen: Das URP
Asset liegt unter `Assets/Settings/UniversalRenderPipeline.asset` (Renderer:
`UniversalRenderer.asset`) und ist in Project Settings > Graphics zugewiesen, alle
Materialien sind konvertiert.

**Eine Qualitätsstufe, „Mobile“** (seit v1.4.12). Bis dahin gab es die sechs Stufen
aus Unitys Vorlage für die Built-in Pipeline, „Fastest“ bis „Fantastic“. Genutzt hat
das Spiel nur „Fastest“: Android, der Editor und alle anderen Plattformen standen
darauf. „Mobile“ ist diese Stufe unter neuem Namen und zeigte dasselbe (im Edit Mode
gerendert: Haupt- und Hangar-Kamera bitgleich). Danach kam Texture Quality „Full Res“
dazu, siehe „Texturen“.

- **In URP regelt die Stufe wenig.** Was auf dem Handy Leistung kostet, steht im
  URP-Asset, das die Stufe nutzt: Render Scale, MSAA, HDR, Schatten und Lichter. Die
  Stufe selbst bestimmt hier nur Texture Quality (siehe „Texturen“), anisotropes
  Filtern (aus) und vSync (aus, auf Android ohne Wirkung, siehe „Bildrate“).
- **Werte für Dinge, die das Spiel nicht hat,** stehen auf Unitys mittleren Werten
  statt auf denen von „Fastest“: LOD Bias 1 statt 0,3, Skin Weights 2 Bones statt 1,
  Particle Raycast Budget 256 statt 4. Es gibt keine LODs und keine Modelle mit
  Knochen, und die einzige Partikel-Kollision (Debris der Explosion von 2020) rechnete genau,
  ohne Budget (geprüft in v1.4.12: die Szene und alle 120 Prefabs und Modelle, die sie
  nutzt). Seit der neuen Explosion (v1.7.0) kollidiert kein Partikel mehr. Mit den alten Werten sähen neue Inhalte ab dem Remaster (v1.7.0) still
  schlechter aus.
- **Ändern** in Project Settings > Quality oder per Code wie das Quality-Fenster:
  `SerializedObject` auf `ProjectSettings/QualitySettings.asset`, danach
  `AssetDatabase.SaveAssets()`. So in v1.4.12.
- **Mehr Stufen erst mit Grund,** etwa wenn nach dem Remaster schwache Handys ruckeln:
  dann je Stufe ein eigenes URP-Asset, und das Spiel wählt die Stufe beim Start nach
  dem Gerät. Ein Grafikmenü im Spiel ist nicht geplant (Entscheidung Oktober 2026).
- **Ziel** (Moritz, 27.12.2026): „min 60FPS performance auf jedem gerät“. Was man kaum sieht, darf dafür
  wegbleiben. Statt „Low/Mid/High“ gibt es deshalb ein Optimum für alle.

**Die Auflösung regelt sich selbst** (seit v1.7.1): Schafft ein Handy keine 60 FPS, zeichnet es die 3D-Welt mit 90, 80 oder
70 % der Auflösung (`renderScale` im URP-Asset). Die UI bleibt immer scharf.

- **Die Regeln** stehen in der einfachen Klasse `ResolutionControl`. Es zählt der Schnitt jeder halben Sekunde ohne ihren
  längsten Frame. Liegt er zweimal hintereinander unter 57 FPS oder einmal unter 45, geht es herunter, gleich auf die Stufe,
  die danach reichen müsste. Spart das keine 10 %, bremst der Prozessor, dann geht es wieder hoch. Nach 5 s ohne Ruckeln
  versucht sie eine Stufe mehr. Jede Wartezeit verdoppelt sich, bis 5 Minuten, so wechselt das Bild nicht ständig.
- **`AdaptiveResolution`** unter `Systems` gibt ihr die Frames, außer denen in der ersten Sekunde einer Szene und 1,5 s nach
  einem Crash. Was das Handy schafft, bleibt über das Neuladen der Szene bekannt. Im Editor ist sie aus: Er ruckelt aus
  eigenen Gründen, und das Asset behielte den Wert nach dem Play Mode. Beim Laden der Szene stellt sie ihn dort auf 1, ein
  Skript, das ihn ändern will, tut das danach.
- **Simuliert** an 28 Handys mit je 6,6 Minuten Spiel, auf einem echten noch nicht gemessen: Reicht der Grafikchip bei voller
  Auflösung nur für 28 FPS, werden es im Mittel 52, einem noch viel langsameren hilft es nicht immer. Bremst der Prozessor,
  bleibt die volle Auflösung.
- Unitys Dynamic Resolution ginge auf Android nur mit Vulkan.

**HDR ist aus** (seit v1.4.12, `m_SupportsHDR` im URP-Asset, das die
Qualitätsstufe nutzt). Ohne Post-Processing brauchte nichts den größeren
Wertebereich. HDR ließ URP nur in eine Zwischentextur rendern und diese am Ende in
den Bildschirm kopieren (`BlitFinalToBackBuffer`, im Editor gezählt: mit HDR in
jedem Frame, ohne keinmal). Jetzt rendert die Kamera direkt in den Bildschirm, das
spart auf dem Handy die Kopie und ihre Bandbreite. Im Bildvergleich blieben Flammen,
Menü und Hangar gleich, bei der Explosion leuchten die Funken der ersten
Zehntelsekunden etwas schwächer (unter 1 % der Pixel). An beiden Kameras steht HDR
weiter an, das wirkt nur, wenn das Asset es erlaubt. Kommt Post-Processing dazu
(etwa Bloom im Remaster, v1.7.0), braucht es HDR wieder, dann Flammen und Explosion
neu ansehen.

**Schatten und zusätzliche Lichter sind aus** (seit v1.4.12, im URP-Asset unter
Lighting: „Cast Shadows“ des Main Light aus, „Additional Lights“ auf „Disabled“). Das
Spiel hat nur `Environment/DirectionalLight`, und das wirft keine Schatten. Das
Lights-Modul eines Partikelsystems in `BigExplosion` ist zwar an, hat aber kein Licht
zugewiesen und erzeugt keins. Trotzdem rechnete jeder beleuchtete Pixel beides mit:
Für ein Licht ohne Schatten rendert URP eine leere Shadow Map und schaltet
`_MAIN_LIGHT_SHADOWS` trotzdem ein, so kommt es mit weniger Shader-Varianten aus.
`_ADDITIONAL_LIGHTS` startete in jedem Pixel eine Schleife über null Lichter. Jetzt
sind beide Schlüsselwörter aus (nach einem Kamera-Render ausgelesen), Haupt- und
Hangar-Kamera rendern bitgleich wie vorher. Wie viel das auf dem Handy spart, ist
nicht einzeln gemessen, in v1.5.0 brauchte die GPU dort 5,5 bis 7 ms pro Frame (siehe
„Messen auf dem Handy“). Der erste Build danach schrieb neue `m_Prefilter…`-Werte ins
Asset, seit v1.5.0 im Repo: Builds lassen die Shader-Varianten für Schatten und
zusätzliche Lichter jetzt weg (siehe unten). Kommen im Remaster (v1.7.0) Schatten
oder weitere Lichter dazu, beides hier wieder einschalten, sonst bleiben sie
unsichtbar.

**Kantenglättung: MSAA 4x** (seit v1.7.1, `m_MSAA: 4` im URP-Asset und dieselbe Zahl in der Qualitätsstufe, sonst stellt Unity
beim Start um). Dabei färbt ein Dreieck auch Pixel, deren Mitte neben ihm liegt. Was es von seinen Ecken bekommt (Licht, Lack, Dunst,
Normalen), läuft dort über die Ecken hinaus, und an den Kanten stehen zu helle und zu dunkle Punkte. Mit HDR und Bloom
wurden daraus weiße Lichtbälle an den Asteroiden.

- **`centroid`** hält solche Werte im Dreieck, ein neuer Shader braucht es auch. Ohne bleiben die Position, aus der ein
  Shader Ableitungen rechnet, und der Platz im Rauschen. `BendWorld` hat es seit v1.7.2.
- **Facetten aus Ableitungen** (`Asteroid`, `ExplosionFire`, `PowerCore`) haben genau von der Seite gesehen keine
  Richtung, heraus kommt NaN. Das fängt `IsFinite` ab. Ein Vergleich wie `dot(n, n) > 0.5` reicht dafür nicht, den darf
  der Compiler umdrehen.
- **Gezählt** an 102 Momenten mit Fließkommawerten, mit 2x und 4x zusammen: vorher 188 Pixel NaN und rund 30 pro Bild
  unter null, nachher keiner. Ohne Kantenglättung blieb das Bild gleich, alte und neue Shader im selben Moment verglichen.
- **Bloom** bringt fast nichts, der Schein ist überall schon gezeichnet (verglichen in Menü, Hangar, Run und Explosion).
- **Was das Handy pro Bild rechnet,** gezählt an 19 Momenten als Pixel mal Anweisungen ihres Shaders, v1.7.0 ist 100:

  | | Run, erste 4 s | Run danach | Tunnel | Hangar | Menü | Explosion |
  |---|---|---|---|---|---|---|
  | nur das Bild vom Himmel | 100 | 32 | 100 | 82 | 61 | 69 |
  | dazu 4x, so ist es jetzt | 110 | 43 | 104 | 95 | 76 | 79 |
  | auf einem schwachen Handy (70 %) | 58 | 25 | 53 | 52 | 43 | 44 |

  4x allein kostet 4 bis 15 % mehr. Meta misst auf der Quest (Adreno) damit rund 10 bis 15 % mehr GPU-Zeit, das passt.
- **Am teuersten** ist kurz die Explosion (gut fünfmal so viel wie der Run), dann Hangar, Tunnel und Menü (2 bis 3-mal).
- **So wird gezählt:** `cost.cs` gibt jedem Shader eine Kopie, die ihre Pixel in einen Puffer zählt. In seinen eigenen
  Durchgängen lässt URP das nicht zu, das Skript zeichnet die Szene deshalb selbst (im Run auf 0,00 % der Pixel gleich).
- Bilder, Film und Skripte liegen in `Space-Escaper/Recordings/Graphics/`, den Ordner ignoriert Git, die Schritte stehen
  dort in `Scripts/Anleitung.md`.

**Bilder vorher und nachher** nimmt im Play Mode `unity command capture game_view` auf
(`--source screen` ist der Standard), über den Bildschirm wie auf dem Handy. Die Aufnahme rendert
aber nicht neu, sie skaliert nur das Game-Fenster auf `--width` und `--height`. Für
echte Handy-Auflösung das Game-Fenster vorher auf eine feste Größe stellen (intern
`GameView.SetCustomResolution`, per Reflection), danach die alte Größe wieder wählen
und die neue löschen (`GameViewSizeGroup.RemoveCustomSize` erwartet den Gesamtindex).
Ohne `--output-path` kommt das Bild als Base64 zurück. Mit `--output-path` (absolut
oder relativ zum Projektordner) speichert die CLI es dort, außerhalb von `Assets/` ohne
`.meta`. Zeit anhalten
(`Time.timeScale = 0`), UI ausblenden und zuerst zweimal hintereinander aufnehmen:
Beide Bilder müssen gleich sein. So in v1.4.12 für HDR, je ein Bild mit und ohne
`Camera.allowHDR` (720×1280, im 9:16-Fenster also nur leicht hochskaliert), und für
die Texturen in 1080×2400. Ein Kamera-Render in eine eigene Render Texture (`--source
camera`) ignoriert HDR.

**Jeder Player-Build schreibt in zwei URP-Assets:** in `UniversalRenderPipeline.asset`,
welche Shader-Varianten er weglassen darf (`m_Prefilter…`), und in
`UniversalRenderPipelineGlobalSettings.asset` die Liste der Einstellungen, die ins
Spiel mitgehen (`m_RuntimeSettings`). URP schreibt beides bei jedem Build neu, der
Stand in Git ändert an der APK also nichts. Seit v1.4.5 ist der Stand des
Android-Builds committet, vorher standen dort nur Standardwerte. Ändert ein späterer
Build die Dateien erneut, etwa nach Änderungen an Qualitätsstufen oder Renderer, den
neuen Stand in einem eigenen Commit aufnehmen, nicht vermischt mit inhaltlichen
Änderungen.

Shader-Verteilung: 26 Materialien auf `ANIMO/BendWorld` (seit v1.7.0 nur noch Modelle von 2020), seit v1.7.0 37 für
Münze, Münzstaub, Explosion, Flammen, Asteroiden, Hangar, Raumhafen und Schiffe (14 auf `ANIMO/Asteroid`, 5 auf `ANIMO/Glow`,
3 auf `ANIMO/EngineFlame`, je 2 auf `ANIMO/ExplosionWreck`, `ANIMO/Coin`, `ANIMO/SoftShadow` und `ANIMO/Spaceport`, je 1 auf
`ANIMO/ExplosionFire`, `ANIMO/Dust`, `ANIMO/CoinGlow`, `ANIMO/Hangar`, `ANIMO/PowerCore`, `ANIMO/PowerGlow` und
`ANIMO/Ship`), 8 auf URP Particles (Lit/Unlit, nur noch in den Effekten von 2020), 3 TextMesh Pro (dazu das Material in
jedem Font Asset), 1 auf `ANIMO/Sky` (der Himmel, das Material für sein Bild entsteht erst zur Laufzeit), 1 auf dem eingebauten `Unlit/Texture` (der Sternenhintergrund von 2020,
`Materials/Skybox/Background.mat`).

**Always Included Shaders** (Project Settings > Graphics) kommen in jeden Build, auch
wenn nichts sie nutzt. Seit v1.4.12 stehen dort nur noch Unitys Helfer für UI,
Cubemaps und `Hidden/Compositing`. „Legacy Shaders/Diffuse“ aus der Built-in Pipeline
nutzte kein Material, und kein Shader fällt darauf zurück (`BendWorld` fällt auf
URP/Unlit zurück). Die drei Video-Shader sind ebenfalls raus, und „Video“ steht auf
„Referenced“: Sie kommen nur mit, wenn eine Szene ein Video nutzt, das Spiel hat
keins. Die Einstellung allein nimmt sie nicht aus der Liste, das ging nur von Hand.

`Assets/Shaders/BendWorld.shader` ist der handportierte Curved-World-Shader (vorher
Surface Shader, jetzt URP mit ForwardLit / ShadowCaster / DepthOnly / DepthNormals).
Wichtig bei Änderungen daran:

- Die Krümmung (`BendObjectPosition`) muss in **jedem** Pass angewandt werden, sonst
  passen Schatten und Tiefe nicht zur sichtbaren Geometrie. Im Built-in erledigte
  das `addshadow`.
- Property-Namen `_MainTex` und `_Curvature` sind bewusst URP-untypisch beibehalten
  (statt `_BaseMap`), damit die 26 Materialien ihre Zuweisungen und Werte behalten.
  Beim Umbenennen wären sie alle weg.
- Alle Properties gehören in den einen `UnityPerMaterial`-CBUFFER, sonst bricht die
  SRP-Batcher-Kompatibilitaet.
- Graue Ecken (Vertexfarbe 128) gehören seit v1.7.2 zu flachen Flächen, deren Richtung der Shader selbst rechnet (siehe
  „Die Modelle von 2020“ unter „Classic Mode“).

**Effekte von 2020** (Explosion und Münzstaub aus dem Particle Pack, dazu die eigenen Flammen) zeigt
seit v1.7.0 nur noch der Classic Mode. Der Umstieg auf URP hatte Explosion
und Staub im September 2026 beschädigt. Gemerkt haben wir es erst in v1.7.0, dort sind `Explosion.mat`,
`Dust.mat` und `SmokeDark.mat` repariert, `EffectTests` passt darauf auf:

- **Soft Particles** brauchen die Tiefentextur der Kamera, und die macht das URP-Asset nicht. Ohne sie
  waren das Feuer der Explosion und der Staub unsichtbar. Sie sind jetzt aus.
- **„Preserve Specular Lighting“** ließ von jedem Teilchen einen grauen Glanz auf seinem ganzen Quadrat
  stehen, daher die eckigen, grauen Quadrate. Auch das ist aus.
- **Das Leuchten** (`_EMISSION`) hatte der Converter bei Feuer und Staub vergessen, ohne es war das Feuer
  schwarz. URP schaltet es seit 17.7 nach `globalIlluminationFlags` (`RealtimeDirectEmission`).
- **Die Leuchtfarbe** (seit v1.7.2 richtig): Der alte Partikel-Shader las `_EmissionColor` als sRGB, der von URP nimmt dieselben
  Zahlen als linear, denn dort ist sie `[HDR]`. Das Feuer hatte so zu viel Blau und war blass statt kräftig gelb, der Staub zu
  hell. Beide Farben sind umgerechnet (`Color.linear`), am Feuer gemessen im Mittel (246, 235, 33), auf Moritz' Screenshot von 2020
  (238, 225, 27), vorher (245, 217, 82). HDR war nicht die Ursache.
- **Solche Materialien per Code ändern:** die Werte setzen und danach `ValidateMaterial` des Inspectors
  rufen (`ParticlesLitShader` oder `ParticlesUnlitShader`, per Reflection). Es zieht Keywords und Blending
  nach, wie der Haken im Inspector.
- **Die Verzerrung** der Explosion kommt nicht wieder (Moritz, 25.12.2026), im Weltraum flimmert keine
  Luft. Im Built-in war sie ein GrabPass, den gibt es in URP nicht, und der Converter machte daraus einen
  hell-orangen Fleck. Das Alpha in `ExplosionDistortion.mat` steht deshalb auf 0, das Kind `Shockwave` in
  `BigExplosion.prefab` und `Shockwave.prefab` ist damit unsichtbar. Die des Classic Mode zeigt an seiner Stelle den hellen
  Ring, den man 2020 davon sah.

## Texturen

**Jede Textur erscheint auf dem Handy höchstens in ihrer Importgröße.** Die
Qualitätsstufe „Mobile“ hat seit v1.4.12 Texture Quality „Full Res“. Bis dahin stand
sie auf „Half Res“ (`globalTextureMipmapLimit: 1`, so seit dem ersten Stand des
Repos): Jede Textur mit Mipmaps erschien nur in halber Importgröße, und die oberste
Stufe lag ungenutzt in der APK. Für Full Res sind die 22 betroffenen Texturen halb so
groß importiert. So zeigt das Handy dieselbe Größe wie vorher, und die Texturen
belegen 20 MB weniger. UI-Sprites haben keine Mipmaps, und winzige Texturen wie die
2×2-Paletten der Asteroiden 001 bis 015 hatte Unity von Half Res ausgenommen
(`Texture2D.activeMipmapLimit` war 0). Der Editor nutzt dieselbe Stufe und zeigt
dasselbe wie das Handy.

**Kleiner importiert ist nicht bitgleich mit der halben Stufe.** Unity verkleinert
beim Import in einem Schritt aus der Quelle (Resize Algorithm „Mitchell“), Mipmaps
entstehen per Box-Filter aus der Stufe darüber. „Bilinear“ lag beim Sternenhimmel
(Quelle 1920×1080) noch weiter weg. Gemessen in v1.4.12 im Play Mode in 1080×2400:
Schiffe, Münzstaub und Explosion praktisch gleich (in 24 Bildern zusammen 35 Pixel
über 8 Stufen), in der Rost-Struktur der Münzen feines Rauschen (0,3 % der Pixel,
höchstens 38 Stufen), die Sterne minimal schwächer (0,2 %, höchstens 52).

**Nicht größer importieren als gezeigt** (seit v1.4.12): Die Max-Size richtet sich
danach, wie groß eine Textur höchstens auf dem Bildschirm erscheint. Gemessen in
1080×2400:

- `UI/Images/2026/CoinIcon.png` hat 128 px (seit v1.5.1): Die Münze ist im Canvas
  höchstens 30 Einheiten groß, mit dem Pop im Run 32, auf einem 3200 px hohen Display
  rund 100 px. Das Bild zeigt seit v1.7.0 die neue Münze von vorn, in 2048 px gerendert, auf
  ihren Umriss zugeschnitten (2 px Rand) und über die Fläche gemittelt verkleinert, im linearen
  Licht. Bis dahin war es die Mutter aus `2020/CoinIcon.png`, ebenso zugeschnitten: Das alte Bild
  hat 2000 px, die Mutter darin nur 1067 × 924. Im UI füllte sie ihr Rechteck deshalb nur zur
  Hälfte und war kaum zu sehen.
- Die sechs Schiffspaletten 512 ohne Alphakanal, `Asteroid016To025Color.png` 256 (beide seit
  v1.7.0 nur noch für den Classic Mode), siehe Paletten.
- `Textures/Coin/CoinColor.jpg` 512: Münzen auf der Strecke nutzen höchstens die
  Mip-Stufe 256, eine Münze direkt vor der Kamera 512. Seit v1.7.0 braucht sie nur noch der
  Classic Mode. Die Matcap der neuen Münze (`CoinMatcap.png`) hat 128 und ist unkomprimiert
  (64 KiB): Sie besteht nur aus weichen Verläufen, darin sähe man die Blöcke von ETC2.
- Münzstaub, Feuer und Rauch der Explosion von 2020 1024, seit v1.7.0 nur noch für den Classic
  Mode (die neuen Effekte teilen sich ein Rauschen mit 256, siehe „Aufbau der Szene“), der
  Sternenhintergrund 1024×512. Das Handy
  zeigt sie vergrößert: Ein Einzelbild des Feuers (6×6 Felder) hat 171 px, die
  Partikel werden bis zu 480 px groß, der Hintergrund läuft überall auf Mip-Stufe 0.
  Größer importiert wären sie schärfer, das gehört zum Remaster (v1.7.0).
- Aus der Explosion von 2020 `Debris` 128 und `shockwave` 256: nur halbiert, damit das Handy dieselbe Größe
  zeigt wie mit Half Res. Ob weniger reicht, ist nicht gemessen. Seit v1.7.0 zeigt das heutige Spiel sie nicht mehr.
- Die Paletten vom September 2020 (`HangarAlternativeColor`, `SpaceportPalette`) 512 ohne Alphakanal, seit v1.7.2 für den
  Classic Mode.
- Die UI-Bilder von 2020, die der Classic Mode zeigt, 128 bis 1152 statt 2048 (seit v1.7.2): so viel, dass auf eine Einheit
  der UI rund 2,5 Pixel ihrer Zeichnung kommen, auf 1080 Pixel Breite ist es also etwa 1:1.

**Paletten** (Schiffe, Asteroiden-Atlas) sind Felder aus je einer Farbe, getrennt von
dünnen Linien. Bei ihnen zählt nicht die Größe auf dem Bildschirm, sondern wie weit
die UVs von der nächsten Farbgrenze entfernt liegen: Je kleiner die Textur, desto
weiter verwischen bilineares Filtern und ETC2 die Grenzen. Stand v1.4.12 liegt kein
Dreieck über einer Grenze, die Schiffe halten mindestens 40 Quellpixel (von 3000)
Abstand, die Asteroiden 60. Im Hangar änderten sich mit 512 statt 1024 auf dem Handy
höchstens 2 Pixel, mit 256 bis zu 21 an einer Kante. Flächen ohne UV-Abwicklung (UV
0,0 an allen Ecken, etwa bei Aristocrat Skin 1) nehmen die Farbe
der vier Eckpixel an, also des schwarzen Rands. Bei kleinen Texturen mischt sich dort
das angrenzende Feld hinein. Ohne Transparenz brauchen Paletten keinen Alphakanal
(Alpha Source „None“), `ANIMO/BendWorld` liest ihn nicht.

**PixPal** (seit v1.7.0 im Hangar, am Raumhafen und an den neuen Schiffen) hat pro Farbe nur einen Pixel: 128 × 128, Filter „Point“,
ohne Kompression und Mipmaps, sonst verlaufen die Felder ineinander. Zwei Texturen daneben haben auf denselben Feldern
das Leuchten (`Emission`) und den Glanz (`Attributes`, Rot Metall, Grün Glätte, ohne sRGB importiert, denn es sind Zahlen).
Alle sind CC0 und müssen nicht in die Credits.

**Android-Format ist ETC2** (Player Settings), nicht ASTC: mit Alphakanal 1 Byte pro
Pixel, ohne 0,5. In den Player Settings steht als Format für Android zwar nur „ETC“
(`PlayerSettings.Android.textureCompressionFormats`), die Texturen bekommen aber ETC2,
ohne Alphakanal ETC2 RGB und mit ETC2 RGBA (geprüft in v1.5.1 an allen Texturen der
Szene). Kantenlängen müssen durch 4 teilbar sein, sonst bleibt eine Textur
unkomprimiert (RGBA32). Das traf bis v1.5.0 35 UI-Bilder mit zusammen 10,4 MiB (etwa
648×207). Seit v1.5.1 liegen sie im Sprite Atlas, dessen Seite sich komprimieren lässt
(siehe „Bilder liegen im Sprite Atlas“ unter „UI“). Ein UI-Bild außerhalb des Atlas wäre
wieder unkomprimiert.

**Messen:**

- Größe im Android-Format über `TextureUtil.GetStorageMemorySizeLong` (intern, per
  Reflection), alle Texturen der Szene über `AssetDatabase.GetDependencies` auf
  `Game.unity`, auch die in den Font Assets. Stand v1.4.12: 73 Texturen, 17,4 MB (vorher 62,6),
  Stand v1.7.0 mit allen neuen Modellen 65 Texturen, 7,5 MiB. Die Editor-Zahl
  von `Profiler.GetRuntimeMemorySizeLong` liegt höher, der Editor hält Kopien.
- Welche Mip-Stufe die GPU wählt: die Textur im Play Mode durch eine gleich große
  ersetzen, deren Stufen verschiedene Farben haben (rot, gelb, grün …), mit
  `ignoreMipmapLimit = true`, falls eine Qualitätsstufe die Auflösung senkt. Bei
  geteilten Materialien per `MaterialPropertyBlock`, nie am Material-Asset. Dann je
  ein Bild mit und ohne und die geänderten Pixel nach Farbton zählen.
- Ob eine Textur nach einer Änderung gleich aussieht: die oberste Stufe, die die GPU
  bekommt, per `Graphics.Blit` in eine Render Texture genau ihrer Größe kopieren und
  auslesen (in halber Größe die Stufe darunter), vorher und nachher Pixel für Pixel
  vergleichen. Das geht ohne Play Mode für alle Texturen auf einmal, so in v1.4.12 für
  die 22 halbierten. Ein Sprite im Atlas liegt dort im Rechteck `textureRect` der
  gepackten Kopie aus `SpriteAtlas.GetSprites`. Gegenüber dem Original ist es um
  `textureRect` minus `textureRectOffset` verschoben, weil Unity durchsichtige Ränder
  abschneidet. So in v1.5.1 für alle 36 UI-Bilder.
- Partikelgrößen: die Zeit anhalten, den Effekt mit `ParticleSystem.Simulate`
  vorspulen und pro Teilchen `GetCurrentSize` durch die Tiefe zur Kamera teilen. Eine
  Aufzeichnung pro Frame verpasst die meisten Frames, wenn Unity im Hintergrund
  läuft.
- Bilder vorher und nachher wie unter „Render Pipeline: URP“. Für Objekte und Effekte
  die Zeit anhalten, sie auf eine eigene Ebene legen und nur diese vor schwarzem Grund
  rendern (`cullingMask`, `clearFlags`), Partikel mit festem `randomSeed` per
  `Simulate` vorspulen. Die Explosion von 2020 nur bis etwa 1 s vergleichen: Danach
  prallt ihr Debris an den zufällig gespawnten Hindernissen ab, und die Bilder weichen auch ohne
  Änderung ab.

**`.meta` im alten Format** (Stand 29.12.2026 noch 30 Texturen mit `serializedVersion: 11`,
darunter Schiffe, Münze und Asteroiden) per Text ändern wie Prefabs (siehe
„Code-Stil“): Über den Importer gespeichert, schreibt Unity die ganze Datei im neuen
Format, rund 60 Zeilen Diff ohne inhaltliche Änderung. Die Max-Size steht im Eintrag
`DefaultTexturePlatform` (die gleichnamige Zeile weiter oben zieht Unity nicht mehr
mit), der Alphakanal unter `alphaUsage`, 0 heißt None. Danach
`AssetDatabase.ImportAsset` mit `ImportAssetOptions.ForceUpdate`: Unity importiert
neu, schreibt die Datei aber nicht um.

## Messen auf dem Handy

Seit v1.5.0 gibt es Messwerte vom Handy, bisher von einem Gerät: Pixel 9 Pro (Android
17, Tensor G4 mit Mali-G715), 960×2142 bei „High resolution“, Display mit 60 bis 120
Hz. Mehr Handys kommen mit den Tests vor v2.0 (siehe „Arbeitsweise“).

**Stand v1.5.0** (Messbuild, Menü, Hangar und Run, dazu ein Run über 10 Minuten):

- 60,0 FPS überall. Am Display kamen 0 bis 0,03 % der Frames zu spät an.
- Der Main Thread arbeitet in Menü und Hangar 5,5 ms, im Run 6,2 bis 7,3 ms, mit dem
  Tempo steigend, von 16,7 ms pro Frame. Die GPU braucht 5,5 bis 7 ms (abgelesen in
  den Läufen mit Vulkan und mit Multithreaded Rendering, siehe unten). Draw Calls:
  Menü 11, Hangar 12, Run 195.
- GC: 48 bis 134 Byte pro Frame, im Run ein inkrementeller Durchlauf pro Minute,
  keiner über 3 ms, Heap höchstens 4,5 MB. Am meisten legt das Input System selbst an,
  dann der `TileManager` (jeder Abschnitt per `Instantiate`, der alte per `Destroy`,
  kein Pool), der Münzstaub und der Score-Text. Der Score-Text seit v1.5.1 nicht mehr
  (siehe „Texte“ unter „UI“), der Münzstaub entsteht seit v1.7.0 nur noch einmal pro Run,
  beides auf dem Handy noch nicht nachgemessen.
- Speicher über 10 Minuten ohne Anstieg. Der Release-Build belegt 313 bis 316 MB
  (PSS), v1.4.5 belegte 365 bis 373 MB, vor allem wegen der Texturen aus v1.4.12. Die
  APK hat 68,2 statt 73,0 MB.
- Nach 10 Minuten GPU 42 bis 43 °C, Gehäuse 34 °C, keine Drosselung.
- Die Font-Textur baut sich im Run bei fast jeder neuen Score-Zahl neu auf, bis 8-mal
  pro Sekunde, je 0,2 bis 0,4 ms (`Font.CacheFontForText`), im Menü nie. Seit v1.5.1
  sind alle Texte TextMesh Pro: Im Editor lief `Font.CacheFontForText` in einem Run von
  800 Frames kein einziges Mal mehr, vorher 126-mal in 53 Frames.

**Die Bildausgabe hat zwei Phasen.** Zeitweise wartet der Main Thread in jedem Frame
2 bis 3,5 ms im Blit auf einen freien Bildpuffer statt in `WaitForTargetFPS`, und ein
Bild braucht vom Abschicken bis aufs Display rund 37 statt 24 ms. FPS bleiben 60. In
den Messungen war das 22 bis 41 % der Zeit so, eingeleitet von einem Frame mit langem
Blit. Frame-Zeiten deshalb nicht direkt vergleichen, sondern die Arbeit: PlayerLoop
minus `WaitForTargetFPS` minus `Graphics.PresentAndSync`.

**Entschieden in v1.5.0** (Oktober 2026), jede Einstellung einzeln gegen denselben
Messbuild gemessen:

| Einstellung | bleibt | gemessen |
|---|---|---|
| Blit Type | „Always“ | „Auto“ spart den Blit, aber das Warten wandert in den Render von URP, und die Bildfolge wird unruhig: 0,56 % der Frames kamen zu spät aufs Display |
| Optimized Frame Pacing | aus | hält die Bildausgabe gleichmäßig bei 25 ms. Unitys Frame-Zeiten und damit `Time.deltaTime` schwanken dafür stärker (99 % unter 22 bis 25 statt 18 ms), ob man das sieht, ist nicht geprüft |
| Multithreaded Rendering | aus | Main Thread im Run 6,4 statt 7,9 ms beschäftigt, aber jedes Bild kommt einen Frame später aufs Display (über 30 statt 24 ms). Zusammen mit Frame Pacing wieder 25 ms |
| Grafik-API | nur OpenGL ES 3 | Vulkan zeigte das Bild fehlerfrei, Main Thread 7,0 statt 7,9 ms, aber wie Multithreaded Rendering einen Frame später (rund 36 ms) |
| Run In Background | an | aus rendert das Spiel bei heruntergezogener Leiste nicht mehr (an: 60 FPS hinter der Leiste), die Auto-Pause greift trotzdem. Gilt aber auch im Editor, siehe unten |
| Frame Timing Stats | an | brauchen der Rendering Debugger („Display Stats“) und die Messung, vor v2.0 entscheiden |

- Frame Pacing, Multithreaded Rendering und Vulkan kommen mit den Tests auf mehr Handys
  vor v2.0 wieder auf den Tisch, am ehesten zusammen. Auf Displays mit 90 Hz braucht es
  Frame Pacing nicht, dort bittet das Spiel seit v1.7.1 selbst um 60 Hz (siehe
  „Bildrate“). Multithreaded Rendering war für Android
  schon im ersten Stand des Repos aus (`mobileMTRendering` nennt nur iPhone und tvOS),
  Unity hat es in neuen Projekten an.
- **„Run In Background“** steht in den Player Settings für alle Plattformen, auch für
  den Editor: Laut Unity-Forum hält der Editor den Play Mode dann an, sobald er den
  Fokus verliert, und die CLI-Tests laufen oft mit Unity im Hintergrund. Geprüft ist
  das nicht, beim Versuch in v1.5.0 hatte Unity den Fokus, und beide Einstellungen
  liefen gleich. Nur fürs Handy ginge es im Code (`Application.runInBackground`), ob
  Android den Wert zur Laufzeit übernimmt, ist nicht geprüft.

**So misst man** (Stand v1.5.0):

- **Messbuild:** Development Build mit Autoconnect Profiler und der Managed Code
  Variant „Checked“, sonst fehlen Test-Panel und der Haken „Invincible“ (siehe
  „Tests“). Damit die Player Settings auf Release bleiben, ein eigenes Build-Profil
  als Kopie des Android-Profils anlegen, mit einem Player-Settings-Override und darin
  „Checked“. Per `eval` geht das über `BuildProfileDataSource.DuplicateAsset`,
  `BuildProfileModuleUtil.CreatePlayerSettingsFromGlobal` und
  `SerializePlayerSettings` (alle intern, per Reflection,
  `BuildProfile.CreateBuildProfile` scheitert aus `eval`), dann bei aktivem Profil
  `PlayerSettings.SetManagedCodeVariant`, das schreibt in den Override. Bauen mit
  `unity command build run --output-path Builds/<Name>.apk --profile-name <Name> --options
  '["Development","ConnectWithProfiler"]' --confirm true`: Das Kommando aktiviert das
  Profil, nimmt Development und Profiler aber nur aus `--options`, als JSON-Array.
- **Danach aufräumen:** `BuildProfile.SetActiveBuildProfile(null)`, das Profil samt dem
  Ordner löschen, den Unity dafür anlegt (`Assets/Settings/Build Profiles`, bis v1.7.2 lag
  er leer im Projekt und seine `.meta` allein im Repo), und die URP Global Settings
  zurücksetzen. Der Override ist eine vollständige Kopie
  der Player Settings und veraltet mit der nächsten Änderung dort, etwa der
  `bundleVersion`. Mess-Builds schreiben außerdem `RenderingDebuggerRuntimeResources`
  in die Global Settings, das gehört nicht ins Repo.
- **Profiler über USB:** `adb forward tcp:34999
  localabstract:Unity-com.ANIMOGames.SpaceEscaper`, dann im Editor
  `ProfilerDriver.DirectIPConnect("127.0.0.1:34999")`. `adb` liegt im Android-SDK des
  Editors (`…/PlaybackEngines/AndroidPlayer/SDK/platform-tools/`).
- **Profiler per Unity-CLI** (seit v1.7.0, bisher nur im Editor ausprobiert, noch nicht mit
  dem Handy), alles unter `unity command diagnostics`: `profiler_targets` zeigt, womit er
  sich verbinden kann, `profiler_connect --target` wählt das Ziel. `profiler_record --frames
  300 --output-path <Datei>.data` nimmt auf, bis `profiler_record_status` `completed`
  meldet. `profiler_session --capture <Datei>.data --confirm true` öffnet die Aufnahme und
  nennt ihre `sessionId`, damit lesen `profiler_summary`, `profiler_markers --filter
  PlayerLoop --sort total` und `profiler_counters --counters "Draw Calls Count"` sie aus.
  Am Ende `profiler_close --session all`. Von Hand: Window > Analysis > Profiler (Strg+7).
- **Im Editor misst der Profiler den Editor mit:** Draw Calls, Dreiecke, Speicher und
  Garbage enthalten Scene View und Fenster. Brauchbar ist dort nur die Arbeit des Spiels,
  PlayerLoop minus `WaitForTargetFPS`. Vor dem Remaster (24.12.2026) waren das im Menü 1,3 ms
  und im Run 1,6 ms pro Frame.
- **Memory Profiler** (`com.unity.memoryprofiler` 1.2.2, am 26.12.2026 einmal benutzt und wieder entfernt, denn ein Teil des
  Pakets käme in jeden Build): In Menü, Hangar und Run liegen dieselben 74 Meshes, 58 Texturen und 23 Sounds im Speicher, im
  Run kommen nur Felsen, Münzen und Texte dazu, und nichts bleibt liegen. Auf Android belegen sie gerechnet 14,6 MB (die Modelle
  von 2020 waren 31,6), 7,6 und 1,7 MB. Auf dem Handy ist das nicht gemessen. Aufnehmen geht auch ohne das Paket, mit
  `unity command diagnostics memory_snapshot`, zum Auswerten braucht es das.
- **Android misst selbst,** auch in Release-Builds: `dumpsys SurfaceFlinger --timestats`
  (wann jedes Bild am Display ankam), `dumpsys meminfo com.ANIMOGames.SpaceEscaper`
  (Speicher als PSS) und `dumpsys thermalservice` (Temperaturen, Drosselung).
- **APK-Größe** aus den Einträgen der APK zählen, nicht aus der Dateigröße:
  Inkrementelle Builds lassen bis 20 MB Lücken in der Datei. Ein Messbuild (123 MB) ist
  nicht mit der Release-APK vergleichbar.
- **Spielen per adb:** `adb shell input tap x y` auf Punkte, die man pro Handy und
  Auflösung aus einem Screenshot abliest (`adb exec-out screencap -p`). Für Runs über
  Minuten den Haken „Invincible“ setzen und in den Entwickleroptionen „Wach bleiben“
  an, das Spiel hält das Display nur in den Credits wach. Eine Benachrichtigung oben fängt
  Taps ab, vorher `adb shell cmd statusbar collapse`. Ob ein Tap ankam, per Screenshot
  prüfen: In v1.5.0 ging einmal auch ohne Benachrichtigung einer verloren.
- **Vergleichen:** Varianten erst messen, wenn das Handy wieder auf Ruhetemperatur ist
  (am Ladekabel GPU rund 43 °C), und die Basis zur Gegenprobe noch einmal. Die GPU-Zeit
  aus Frame Timing taugt nicht als absolute Zahl: Die GPU taktet herunter, bis ihre
  Arbeit gerade in den Frame passt (im Basis-Build 16 bis 20 ms).
- **Im Log** (`adb logcat -s Unity`) steht beim Start ein `ClassNotFoundException` für
  `com.google.android.play.core.assetpacks.AssetPackManager`: Unity sucht Play Asset
  Delivery, das Spiel nutzt es nicht. Ähnliches meldeten laut Unity auch leere
  Projekte, das Spiel läuft danach normal.

## Sprache

Antworten auf Deutsch. Code, Bezeichner und Commit-Messages auf Englisch
(bestehende Konvention: `add:`, `edit:`, `fix:`, `refactor:`).

Keine langen Gedankenstriche (Geviert- und Halbgeviertstrich, U+2014 und U+2013),
weder in Doku, Commits, PRs, Releases und Tags noch in Antworten. Im Text steht
stattdessen `-`, als Trenner in Titeln `|` (z. B. `v1.4.2 | Input System & Engine
Flame Fix`).
