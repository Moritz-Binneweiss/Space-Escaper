---
paths:
  - "Space-Escaper/Assets/Tests/**"
  - "Space-Escaper/Assets/Editor/**"
  - "Space-Escaper/Assets/Scripts/Game/TestPanel.cs"
---

# Tests

Unity Test Framework 1.9.0. Die 402 EditMode-Tests in `Tests/EditMode/` prüfen Regeln, Daten, Szene und Layout ohne Play
Mode, in wenigen Sekunden. Die 40 PlayMode-Tests in `Tests/PlayMode/` spielen das Spiel über seine Buttons, zusammen gut
zwei Minuten (Stand v1.8.0, Schritte 1 bis 5).

- **Welche:** Beim Arbeiten und vor einem Commit nur die Tests, die zur Änderung gehören, alle zusammen vor dem Release
  einer Version und wenn eine Änderung überall wirkt, etwa ein Unity-Update (Moritz, 25.12.2026: „Meistens reichen nur
  die jweils nötigen für das feature“). `--filter <Teil des Namens>` wählt sie aus, auch eine ganze Klasse
  (`ShipTests`), einer pro Lauf, `|` geht nicht.
- **Ein neuer Test sollte einmal rot gewesen sein.** Den Bug dafür kurz wieder einbauen und prüfen, dass der Test ihn
  findet. Mehrere Fehler einzeln einbauen, zwei können sich gegenseitig aufheben. Ist er nur manchmal rot, verlangt er
  zu wenig. Welcher Test welchen eingebauten Fehler fand, steht bis v1.7.2 in der alten CLAUDE.md (`git show
  v1.7.2:CLAUDE.md`, Abschnitt „Tests“).
- **Am schnellsten testbar ist, was ohne laufende Szene geht.** Regeln gehören deshalb in einfache Klassen wie
  `SaveData` und `RunCoins`, nicht in MonoBehaviours. `SceneTests` sieht nur, wie die Szene verdrahtet ist, nicht, was
  sie im Spiel tut, das spielen die PlayMode-Tests durch. Was sonst nur im Spiel geht (dass der `ShopScreen` nach einem
  Kauf sofort speichert, Wischer mit einem echten Finger, Auto-Pause), bleibt beim Ausprobieren im Play Mode, siehe
  „Testen“ in `ship-flight.md` und `input.md`.

## Ausführen

- **Im Editor** unter Window > General > Test Runner, Reiter EditMode oder PlayMode.
- **Per CLI die EditMode-Tests** mit `unity command test run`. Grün ist ein Lauf bei Exit-Code 0, bei 6 ist ein Test
  rot, `--format json` gibt eine Zeile pro Test aus.
- **PlayMode-Tests nur asynchron:** `unity command test run --mode playmode --async-tests true`, dann `unity command
  test status --detail summary` abfragen, bis es nach `running` `completed` meldet. Bis der neue Lauf läuft, zeigt es
  noch das Ergebnis des letzten. Synchron lehnt die CLI sie ab, ein Domain Reload beim Start des Play Mode verlöre die
  Anfrage. `--mode all --async-tests true` führt beide Modi in einem Lauf aus.
- **Meldet ein asynchroner PlayMode-Lauf 0/0,** ist der alte Fehler des Test Frameworks zurück (siehe „Play Mode ohne
  Domain Reload“ in `unity-project.md`).
- Die CLI legt eine `TestResults.xml` neben den Spielstand, die darf weg.
- **Ist die offene Szene ungespeichert,** fragt der Test Runner vorher per Dialog, ob er sie speichern soll. Bis jemand
  klickt, steht Unity, und die CLI bricht nach ihrer Zeitgrenze ab.

## EditMode-Tests

| Klasse | prüft |
|---|---|
| `SaveDataTests`, `RunCoinsTests` | Neuinstallation, ältere und unbekannte Spielstände, Kauf, Highscore, dass jede Einstellung Speichern und Laden übersteht, Münzen nach Crash und Revive |
| `ShipCatalogTests` | jedes `ShipData` genau einmal im Katalog, eindeutige IDs, Preise, Modell, Flamme mit Schweif, eigener Lack, Beine, die auf derselben Höhe enden, je Familie Schiffe, ein Flügel für das Wrack und ihr Name |
| `ShipWreckTests` | jedes Teil der Explosion mit Lack bekommt den des Schiffs, genau ein Partikelsystem zeigt seinen Flügel |
| `ChunkTests` | feste Collider tragen `Obstacle`, Trigger sind Münzen mit Staub, die sich drehen, kein Collider dreht sich, die Kugeln der Asteroiden sind gleich groß, fast jeder Abschnitt hat Platz für ein Collectible, Asteroidenfelder ohne Collider, nirgends Animatoren |
| `SceneTests` | `Game.unity`: kein fehlendes Skript, jede Referenz unserer Komponenten gesetzt, kein gespeicherter Button-Aufruf, Aufbau der Screens, nur das Hauptmenü an, Blende über allem, von jedem Manager genau einer, Himmel und Fog, je Schiff, Achievement, Fundstück, Farbschema und Sprache genau ein Element, das seine Daten zeigt, eine Rolle für jede Farbe, ein Schlüssel für jeden Text und jedes Zeichen in seiner Schrift |
| `LayoutTests` | jeden Screen in jeder Sprache auf zehn Displays: alles in der Safe Area, kein Text läuft über, auch nicht mit den längsten Zahlen, Bedienelemente ab 48 dp, die Settings ohne Scrollen, Karte und Popup mit jedem Achievement und jedem Fundstück, die Seite jedes Fundstücks mit Platz für so viele Einträge, wie der längste Text hat, und mindestens 300 Einheiten für es selbst |
| `SpriteAtlasTests` | jedes UI-Bild in einem Atlas, jeder Atlas im Build, ohne Drehen und enges Packen, kein ungenutztes Bild |
| `CreditsTests` | oben in der README stehen dieselben Credits wie im Spiel |
| `AchievementProgressTests`, `AchievementCatalogTests` | die Regeln an eigenen Achievements des Tests, dann die echten Daten |
| `CollectibleScheduleTests`, `CollectibleCatalogTests` | wie weit es bis zum nächsten ist und welches kommt, an eigenen Collectibles des Tests, dann die echten Daten: jedes einmal im Katalog, eindeutige IDs, 5, 3 und 3 je Art, Name und Symbol, ein eigenes Bild, Texte in den Sprachen, im Logbuch mindestens drei Einträge, jeder unter einer Überschrift, bei Karte und Pflanze Text und Einschätzung, Modelle ohne Collider und Skript, so leicht einzusammeln wie eine Münze |
| `CollectibleDebrisTests` | an jeder Stelle jedes Abschnitts: Die Trümmer liegen über oder unter jedem Schiff und berühren weder Fels noch Stück noch einander, während sich alles dreht, fast immer sind alle drei da. Jeder Fund sieht anders aus, kein Teil hat einen Collider |
| `ColorwayColorTests`, `ColorwayCatalogTests` | die Rechnung der Rollen an eigenen Schemata, dann die echten Daten samt Kontrast von mindestens 4,5:1 |
| `LanguageTextsTests`, `LanguageCatalogTests`, `NumberFormatTests` | Lesen der JSON-Dateien, gleiche Schlüssel, Platzhalter und Großbuchstaben in jeder Sprache, in den Texten nur Stile, die das Spiel kennt, welche Sprache ein Handy zeigt, Trenner und Runden der Zahlen |
| `AudioBankTests` | die `NewBank` hat jeden Sound, der Spurwechsel mehrere, alle sind klein importiert, Musik wird gestreamt |
| `EffectTests` | kein sichtbares Material braucht die Tiefentextur, Feuer und Staub von 2020 leuchten |
| `ClassicModeTests` | alles auf der Strecke hat sein Modell von 2020, die für die Ferne sind leicht und gleich groß, kein Bild ist verzerrt |
| `RenderPipelineTests`, `FrameRateTests`, `ResolutionControlTests` | 4x MSAA und volle Auflösung im Asset, die Bildrate je Display, höchstens 0,1 s pro Frame, simulierte Handys |
| `EasingTests`, `SwayEffectTests`, `ScreenFadeTests`, `DragThresholdTests` | die Kurven gegen Werte eines Browsers, das Pendeln gegen das Mockup, die Rechnung beim Überblenden, die Tippschwelle |
| `StaticFieldTests` | jedes statische Feld setzt sich beim Start des Play Mode zurück |

- **Szenen im Test:** Während des Laufs tauscht der Test Runner die offenen Szenen gegen eine leere und stellt sie
  danach wieder her. `SceneTests` öffnet `Game.unity` deshalb selbst daneben und schließt sie am Ende wieder.
  Ungespeicherte Änderungen sieht er nicht: Der Test Runner lädt die Szene beim Wiederherstellen von der Platte. Wer
  einen Test mit einer geänderten Szene rot sehen will, speichert sie und legt danach den alten Stand zurück.
- **Layout im Test:** `LayoutTests` legt eine Kopie der UI in eine Vorschau-Szene
  (`EditorSceneManager.NewPreviewScene`), so bleibt `Game.unity` unberührt, auch wenn sie offen ist.
  - **Pro Sprache des Katalogs** läuft er einmal (`TestFixtureSource`, Namen wie `LayoutTests("de")`) und liest ihre
    Texte frisch (`LanguageManager.Reload`), sonst behielte der Editor sie bis zum nächsten Kompilieren. Im Edit Mode
    ruft Unity `OnEnable` nicht auf, deshalb setzt der Test jedes `LocalizedText` selbst, mit den Zahlen seines
    Beispiels aus der Szene.
  - **Die längsten Zahlen** (`EveryNumberFitsAtItsLongest`) sind nach Moritz (27.11.2026) Score, Highscore und Münzen
    mit sechs Stellen, die Strecke mit fünf, „×99.9“, „59:59“ und 100 %.
  - **Die Displays** stehen oben im Test, die Safe Areas mit Kameraloch stammen aus dem Device Simulator. Der
    Root-Canvas der Kopie steht auf World Space, in der Größe, die der `CanvasScaler` dort ergäbe, und `SafeArea.Fit`
    bekommt die Safe Area.
  - **Jeder Screen ist in der Kopie an,** denn TextMesh Pro rechnet einen Text erst, wenn er einmal an war.
    Layout-Gruppen legt der Test vor dem Prüfen aus (`LayoutRebuilder.ForceRebuildLayoutImmediate`), und was eine
    `RectMask2D` abschneidet, zählt nicht.

## PlayMode-Tests

Seit v1.7.3 hat jedes Thema seine Klasse, alle erben von `PlayModeTest`. Dort steht, was alle brauchen: `LoadGame`,
`StartRun`, `FlyUntilCrash`, `FindAllCollectibles`, `Tap`, `WaitForScreens`, `WaitForReload`. Ein neuer Test kommt in
die Klasse seines Themas.

| Klasse | spielt |
|---|---|
| `RunTests` | einen Run bis zum Crash und nach dem Revive weiter, während die Welt alle 20 statt 4800 Einheiten zurückrückt: nichts springt, der Score bleibt nach dem Crash stehen, alles ist gespeichert. Dazu ein Revive vor dem Todesbildschirm, der Wisch-Hinweis, „Play again“ und „Hangar“ |
| `ShipTests` | Wrack im Lack des Schiffs, Startsound und Motor, Beine, ein Wischer wirkt im selben Frame, Spurwechsel und ihre Sounds, Neigung, Rolle, das Schiff bleibt auf 9:20 im Bild |
| `CoinTests` | der Staub aller Münzen kommt aus einem Effekt, Münze und Crash vibrieren, ausgeschaltet nichts |
| `CollectibleTests` | ein fälliges Stück liegt statt einer Münze auf der Strecke, eingesammelt steht es sofort im Spielstand, klingt, vibriert und zeigt sich im Run und auf dem Todesbildschirm, verpasst oder nach einem Crash kommt es wieder. An seinen Trümmern fliegt das Schiff vorbei, sie bleiben auf der Strecke, und das nächste Stück bringt ein anderes Wrack. Das letzte schaltet seine Achievements frei, danach kommt keins mehr |
| `CollectiblesScreenTests` | ein neuer Fund führt vom Paket im Hauptmenü über seine Kachel auf seine Seite und zurück, danach ist er nicht mehr neu. Jede Seite zeigt so viele Einträge, wie es gibt, ein Finger dreht das Stück, zwei holen es heran |
| `AchievementTests` | Belohnungen warten an der Medaille, Popup im Run |
| `ScreenTests` | Übergänge und Blende, die Pause kommt von unten und lässt sich wegwischen, das Display bleibt in den Credits an |
| `HangarTests` | die Plattform fährt zur nächsten Familie, zu wenig Münzen |
| `SettingsTests` | Farbschema und Sprache wechseln, der Regler klingt beim Loslassen, der Knopf eines Schalters gleitet |
| `ClassicGameTests` | einmal durch den ganzen Classic Mode und zurück |
| `GraphicsTests` | das Bild vom Himmel gleicht dem gerechneten, ein langsames Handy zeichnet weniger Pixel, wenn das hilft |

- **Sie spielen echt, aber stumm und ohne den echten Spielstand.** Ein Tod schreibt Münzen und Highscore, deshalb lenkt
  `SetUp` den Spielstand mit `SaveSystem.LoadFrom` in einen eigenen Ordner um, im Editor `%LOCALAPPDATA%\Temp\ANIMO
  Games\Space Escaper\PlayModeTests\`. Der beginnt leer wie eine Neuinstallation, nur mit Highscore 5 und Englisch als
  Sprache, denn der Editor meldet die von Windows. Stumm sind sie über `AudioListener.volume` 0, so laufen Musik und
  Sounds durch denselben Code wie im Spiel. Ein Regler auf 0 hielte sie an.
- **Nicht sichern und zurücklegen:** Beim Verlassen des Play Mode speichert `AudioSystem.OnApplicationQuit` noch einmal
  und überschriebe den zurückgelegten Stand. Die Umleitung gilt deshalb bis zum Ende des Play Mode, der nächste Start
  lädt wieder den echten Spielstand.
- **Tippen wie ein Finger:** `Tap` tippt einen Button an seiner Mitte. Die Buttons reichen ihm die Screens
  (`MainMenuScreen.StartButton` usw., nur für Tests sichtbar). Davor wartet er, bis kein Übergang und keine Blende mehr
  läuft (`ScreenManager.IsChanging`), und prüft per Raycast, dass der Tipp bei ihm ankommt. Der Tipp selbst kommt in
  `PreUpdate`, vor allen `Update()`, wie ein echter (siehe `input.md`). Ein Tipp aus dem Test selbst käme danach und
  übersähe Fehler, die nur im Frame des Tipps auftreten, so den Revive-Bug von v1.4.4.
- **Immer dieselbe Strecke:** `LoadGame` setzt `Random.InitState`, das Schiff crasht geradeaus also immer an derselben
  Stelle (derzeit bei z = 56,8 nach rund 4,4 s, gezählt, als wäre die Welt nie zurückgerückt).
- **Pausiert ein Fokuswechsel im Editor den Run,** tippt der Test Continue und vermerkt das in seiner Ausgabe.
- **Auf Zeiten achten:** Auf das Neuladen wartet ein Test in echten Sekunden, denn die Blende geht erst zu. Was sich in
  einem langen Frame überspringen lässt, wie die Rolle, läuft mit fester Bildrate (`Time.captureFramerate`).

## Test-Menü

**Test-Menü** (seit v1.4.11): in der Menüleiste unter „Space Escaper“, der Code in `Editor/TestMenu.cs`.

- **Reset Save (New Install)** löscht nach einer Rückfrage den Spielstand, der nächste Start ist eine Neuinstallation.
  Im Play Mode beendet es zuerst den Play Mode und löscht danach, weil dessen Ende noch einmal speichert.
- **Add 1000 Coins** und **Unlock All Ships** ändern außerhalb des Play Mode den Spielstand auf der Platte, im Play Mode
  den laufenden. Dort lädt die Szene danach neu wie nach „Exit“, damit Hauptmenü und Hangar die Änderung zeigen. Ein Run
  endet dabei.
- **Invincible** lässt das Schiff durch Hindernisse fliegen: `PlayerMotor` ignoriert ein getroffenes Hindernis per
  `Physics.IgnoreCollision`, statt zu crashen, und sammelt weiter Münzen. Am Hindernis hängt es dabei einen Frame
  (gemessen: 3 Frames in 25 s Flug). Der Haken gilt für jeden Play Mode der Editor-Sitzung (`SessionState`):
  `PlayerMotor` schaltet die Unverwundbarkeit beim Start des Play Mode aus, das Test-Menü bei `EnteredPlayMode` wieder
  ein, und eine Zeile in der Konsole erinnert daran. Die PlayMode-Tests schalten sie für ihren Lauf aus, auch bei
  gesetztem Haken (geprüft in v1.5.0).
- **Spawn Collectible** (seit v1.8.0) setzt im Play Mode sofort ein Collectible aufs nächste Stück Strecke, mindestens
  40 Einheiten vor das Schiff, und schreibt in die Konsole, welches. Es kommt eins, das noch fehlt, und erst, wenn alle
  gefunden sind, irgendeins. Der Klick nach oben pausiert den Run, nach „Continue“ kommt es entgegen. Im Classic Mode
  ist der Punkt aus.
- **Im Build** schaltet die Unverwundbarkeit ein Panel „Space Escaper“ im Rendering Debugger
  (`Scripts/Game/TestPanel.cs`), auf dem Handy per Dreifinger-Doppeltipp. Im Editor steht es im Play Mode unter Window >
  Analysis > Rendering Debugger und gilt nur für den laufenden Play Mode.
- **In den Settings** steht seit v1.5.0 dafür auch ein Schalter „Invincible“. Der `SettingsScreen` legt ihn in `Awake`
  als Kopie der Zeile „Classic Mode“ an, mit eigenen Schlüsseln für seine Texte (seit v1.6.0, die Kopie hätte sonst die
  der Vorlage), die Layout-Gruppe ihres Abschnitts setzt ihn als letzte Zeile unter GAME (seit v1.5.1), in der Szene
  steht er nicht. Auf dem Handy ist er leichter zu treffen als der Dreifinger-Doppeltipp, der auf dem Pixel 9 Pro nicht
  immer klappte, und er braucht den Rendering Debugger nicht. Der ist in URP 17.6 mit UI Toolkit gebaut: Sein erstes
  Öffnen kostete dort einen Frame von 561 ms und 10 MB, danach legt er in jedem Frame weiter Speicher an, auch
  geschlossen.
- **Nie im Release:** Schalter, Panel und Haken stehen unter `#if UNITY_EDITOR || UNITY_ENABLE_CHECKS`.
  `UNITY_ENABLE_CHECKS` setzen die Managed Code Variants „Checked“ und „Debug“, also genau die Builds, in denen es auch
  den Rendering Debugger gibt. `DEVELOPMENT_BUILD` meldet der Unity-Analyzer in Unity 6.6 als veraltet (UAC0009). Der
  Haken „Development Build“ allein setzt keine Variante, für Android steht sie in den Player Settings auf Release: Ein
  solcher Build hat weder Panel noch Rendering Debugger (geprüft in v1.4.12).
