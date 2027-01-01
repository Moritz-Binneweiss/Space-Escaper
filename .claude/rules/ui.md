---
paths:
  - "Space-Escaper/Assets/Scripts/UI/**"
  - "Space-Escaper/Assets/Prefabs/UI/**"
---

# UI: Screens, Übergänge und Bewegungen

Seit v1.4.10 ist jeder Screen ein eigener Canvas unter `UI`: `MainMenu`, `GameMenu` (die Anzeige im Run), `PauseMenu`,
`Settings`, `Colorways` (die Farbschemata, seit v1.5.4), `Credits`, `Achievements` und `Collectibles` (alle drei seit
v1.5.2), `CollectiblePage` (die Seite eines Fundstücks, seit v1.8.0), `Shop` und `DeathMenu`. Der Root-Canvas `UI` trägt
den `CanvasScaler` (Referenz 450 × 800, „Expand“, siehe „Layout für alle Seitenverhältnisse“ in `ui-layout.md`) und den
`ScreenManager`. Bis v1.4.9 lagen alle Screens auf einem Canvas, und sechs Animatoren schoben die gerade nicht
gebrauchten aus dem Bild.

- **Ein Screen ist an, während eines Übergangs zwei.** `ScreenManager.Show(GameState)` zeigt den Screen des
  Spielzustands (siehe `game-state.md`), `ShowSettings()` die Settings, `ShowColorways()` die Farbschemata,
  `ShowCredits()` die Credits, `ShowAchievements()` die Achievements, `ShowCollectibles()` die Collectibles und
  `ShowCollectiblePage()` die Seite von einem. Alle schalten ihn per `SetActive` ein und alle anderen aus, den
  bisherigen seit v1.5.5 erst am Ende des Übergangs (siehe „Übergänge“). Bis v1.5.4 wechselten sie ohne Übergang. Beim
  Start zeigt er das Hauptmenü, egal welcher Screen beim Bearbeiten an blieb. Gespeichert ist die Szene mit nur dem
  Hauptmenü an, so sieht sie im Editor aus wie beim Start. Zum Bearbeiten einen Screen einschalten, vor dem Speichern
  wieder nur das Hauptmenü. Das prüft seit v1.5.0 `SceneTests`: Ein anderer Screen wachte sonst mit der Szene auf,
  vielleicht bevor bereit ist, was er zeigt, etwa der `ShopScreen` vor dem `PlayerShip`, und erst danach schaltete der
  `ScreenManager` ihn aus.
- **Jeder Screen hat eine Komponente mit seinem Namen und `Screen` dahinter** (seit v1.5.0), etwa `MainMenuScreen` am
  `UI/MainMenu`. Sie verbindet die Buttons ihres Screens in `OnEnable` und löst sie in `OnDisable`, eine Zeile pro
  Button (`m_startButton.onClick.AddListener(m_gameManager.Play)`). Was ein Button tut, steht also in der Komponente
  seines Screens, im Inspector des Buttons steht nichts mehr. Die Screens erreichen `GameManager`, `ScreenManager` und
  den Rest über Referenzen im Inspector, wie die meisten Skripte hier. Die Skin-Buttons im Hangar tragen dazu je einen
  `ShipButton` mit ihrem Schiff (siehe `shop.md`). Ein neuer Button bekommt ein Feld in der Komponente seines Screens
  und je eine Zeile in `OnEnable` und `OnDisable`.
- **Die Komponente zeigt auch, was auf ihrem Screen steht** (seit v1.5.0, bis dahin setzte der `GameManager` alle
  Texte): Hauptmenü (Münzen, Highscore, seit v1.5.3 die Zahl an der Medaille, seit v1.8.0 die am Paket), Pause (Zeit,
  Score, Münzen, Highscore und Strecke des Runs, seit v1.5.1) und Todesbildschirm (Zeit, Score, „NEW HIGHSCORE“, Münzen,
  Strecke, Revive-Button nur, solange der Run ihn noch hat, seit v1.5.3 die Karte mit dem, was der Run freigeschaltet
  hat) setzen ihre Texte beim Einschalten, aus dem Spielstand, dem `RunScore` und dem `AchievementTracker`, das
  Hauptmenü auch bei `AchievementTracker.Unlocked`. Die Spiel-UI folgt dem `RunScore` in `LateUpdate`, also mit dem
  Score dieses Frames, und setzt einen Text nur, wenn sich seine Zahl ändert. Steigen die Münzen, poppt das Icon. Seit
  v1.5.3 hört auch sie auf `AchievementTracker.Unlocked`, für das Popup im Run. Der `ShopScreen` führt den Shop selbst
  (siehe `shop.md`).
- **Ein neuer Screen:** Objekt unter `UI` vor der Blende, auf den ganzen Canvas gestreckt (Anker 0 bis 1, Abstände 0),
  mit `Canvas`, `GraphicRaycaster`, Canvas Group und seiner eigenen `…Screen`-Komponente für die Buttons, als letztes
  Kind eine `SafeArea` (ebenso gestreckt, mit der gleichnamigen Komponente) für alles Bedienbare. Im `ScreenManager`
  bekommt er ein Feld und einen Platz in `m_screens`, dazu einen Fall in `GetScreen`, wenn er zu einem Zustand gehört,
  sonst eine eigene `Show…`-Methode wie `ShowSettings`. Er blendet über, soll er über einen anderen hereinfahren,
  bekommt er ein `SlidingPanel` mit seiner Kante, in `GetPanel` einen Fall für dieses Paar und im UI einen Platz nach
  ihm. Dass Canvas, Raycaster, Canvas Group und `m_screens` stimmen, prüft `SceneTests`.
- **Ein Canvas pro Screen,** damit eine Änderung nur ihren eigenen Screen neu baut. Im Run baut der Canvas nur noch neu,
  wenn sich Score oder Münzen ändern (gemessen in 2 von 30 Frames, vor Schritt 3b) und seit v1.5.1, wenn eine
  Einblendung kommt oder geht, in Pause, Tod und Hangar gar nicht, in den Settings beim Ziehen eines Reglers, in den
  Credits in jedem Frame, solange sie rollen, in den Achievements nur beim Ziehen der Liste und beim Abholen, in den
  Farbschemata beim Wählen, in den Collectibles nie, auf der Seite von einem nur beim Scrollen. Im Hauptmenü baut er in
  jedem Frame neu, für das Pulsieren um LAUNCH (gemessen in v1.5.5: ohne `PulseEffect` in keinem Frame, mit in jedem, je
  0,006 ms). Seit v1.5.5 bauen auch die Bewegungen neu, solange sie laufen: die beiden Screens eines Übergangs, die
  Blende, eine fallende oder steigende Einblendung, ein gleitender Schalter und die Spielanzeige, solange der
  Wisch-Hinweis pendelt (höchstens 6 s im ersten Run nach dem Start der App), je rund 0,006 ms. Bis v1.4.9 baute der
  ganze UI-Canvas in jedem Frame neu, außer in der Pause. Die Screen-Canvases erben Render Mode und Skalierung vom Root.
  Ihr eigener Render Mode steht trotzdem auf Overlay, falls ein Screen je aus `UI` herauswandert.
- **Jeder Screen braucht seinen eigenen `GraphicRaycaster`.** Ein Raycaster trifft nur die Grafiken seines Canvas, ohne
  ihn reagiert kein Button des Screens. Der Root hat seit v1.4.10 keinen mehr, direkt unter ihm liegt nichts Klickbares.
- **Die Reihenfolge im UI ist die Zeichenreihenfolge:** Spätere Geschwister liegen oben. Zwischen den Screens zählt sie
  seit v1.5.5 wieder, während eines Übergangs sind zwei an (siehe „Übergänge“): Ein Screen, der über einen anderen
  fährt, liegt nach ihm, und beim Überblenden liegt der spätere oben. Die Blende sortiert über ihre eigene Sortierung
  vor allen. Innerhalb eines Screens gilt die Reihenfolge weiter.
- **Unsichtbar heißt nicht kostenlos.** Eine Grafik mit Alpha 0 wird gezeichnet, solange „Cull Transparent Mesh“ an
  ihrem `CanvasRenderer` aus ist, auf dem Handy kostet das Füllrate. Seit v1.4.10 sind die unsichtbaren
  Vollbild-Hintergründe von Hauptmenü, Spiel-UI und Hangar weg, und die unsichtbaren Klickflächen der Buttons
  (`UISprite` mit Alpha 0) haben „Cull Transparent Mesh“ an. Klicks nehmen sie trotzdem an (geprüft per Raycast, die
  Tiefe bleibt erhalten). Neue unsichtbare Klickflächen genauso einstellen.
- Highscore-Leaderboard entfiel mit Google Play Games; es gibt nur noch den lokalen Highscore im Spielstand. Der Pokal
  im Hauptmenü bleibt trotzdem **bewusst sichtbar** (Entscheidung Oktober 2026), seit v1.5.1 als Symbol neben dem
  Highscore (`UI/MainMenu/SafeArea/Stats/TrophyIcon`) statt als Button ohne Funktion (Entscheidung 17.11.2026). Mit
  Google Play Games (v2.0) wird er wieder ein Button zur Rangliste.

## Übergänge

**Übergänge** (seit v1.5.5, Entscheidungen in Schritt 0 von v1.5.5 und nach dem Durchsehen von Moritz am 24.11.2026, die
Zeiten wie die Plattform im Hangar von Version 6 der Mockups):

- **Wer was tut** (seit v1.7.3, bis dahin alles im `ScreenManager`): Der `ScreenManager` weiß, welcher Screen zu sehen
  ist, und bewegt ihn. `Curtain` ist die Blende, `PauseSwipe` der Finger, der die Pause wegwischt. Ein `SlidingPanel`
  kennt Platz und Weg eines Teils, das hinausfährt, und `ScreenTime` die Zeit, in der all das läuft.
- **Wer hereinfährt, sagt `ScreenManager.GetPanel`:** Die Achievements fahren von links über das Hauptmenü, die
  Collectibles von rechts, je von der Seite ihres Buttons neben LAUNCH (Moritz: „Achievments kann von links reinsliden,
  fände ich cooler“), und die Pause von unten über den Run, „wie eine art tablet die man ansieht“ (Moritz). Herein in
  0,34 s (ease-out), mit „Zurück“ und Continue auf demselben Weg hinaus (0,26 s, ease-in). Der Screen darunter zeigt
  dabei so viel, wie der darüber von ihm freilässt (sein Alpha folgt derselben Kurve), so scheinen seine hellen Teile
  nicht durch den fast deckenden Grund des oberen (98 %, gemessen rund 15 von 255 Stufen). Von der Pause fährt nur das
  Sheet (`ScreenManager.m_pauseSheet`), ihre Abdunklung auf dem Screen selbst blendet dabei über das Alpha ihres
  `CanvasRenderer` ein, das ihre Farbe aus dem Farbschema unberührt lässt.
- **Die Pause lässt sich wegwischen** (Moritz, 24.11.2026: „kann man auch den pause screen mit touch nach unten weg
  wischen“): `PauseSwipe` am `UI/PauseMenu` nimmt das Ziehen überall auf dem Screen an, auch auf seinen Buttons, die
  dann nicht klicken. Auf dem Sheet nimmt sonst nichts Berührungen an, deshalb ist die Abdunklung dahinter ein Raycast
  Target. Das Sheet folgt dem Finger, nach unten bis außer Sicht, nach oben nicht über seinen Platz, und die Abdunklung
  blendet mit. Lässt der Finger los, nachdem er das Sheet ein Viertel seines Wegs gezogen hat oder es mit seinem Tempo
  in 0,2 s dorthin brächte, geht es weiter wie mit Continue: Das Sheet fährt von dort hinab, mit ease-out, denn es ist
  schon in Bewegung, und der Run blendet erst ab da ein. Sonst federt es in 0,2 s zurück. Ruht der Finger vor dem
  Loslassen länger als 0,1 s, zählt sein Tempo nicht. Die Pause des Classic Mode hat kein `PauseSwipe`, 2020 gab es das
  nicht.
- **Alle anderen Wechsel blenden** in 0,2 s ineinander (ease-in-out): Hauptmenü, Run, Pause und Tod untereinander und
  seit dem Durchsehen auch Settings, Farbschemata und Credits (Moritz: „settings und credits könnten auch einfach
  überblenden“, die Farbschemata gleich mit, sie gehören zu den Settings wie die Credits). Bis dahin fuhren alle Screens
  über einem anderen von rechts herein. Der Screen oben, der spätere im UI, blendet mit der Kurve, der darunter zeigt
  durch dessen Grund genau, was der obere nicht zeigt (`ScreenManager.GetAlphaBelow`, geprüft von `ScreenFadeTests`).
  Einfaches Überblenden ließe hinter zwei fast deckenden Gründen in der Mitte ein Viertel der Welt durchscheinen, so
  bleibt es bei den 2 % eines Grunds. Liegt oben ein Screen ohne Grund, etwa die Spielanzeige über der Welt, ist es
  einfaches Überblenden.
- **Der Todesbildschirm wartet 0,6 s** (seit v1.7.0, Moritz, 24.12.2026: „damit man kruz die explosion noch ein bisschen
  mehr sieht“), denn er dunkelt die Welt ab. So lange bleibt die Spielanzeige stehen, nimmt aber keine Tipps mehr an
  (`k_DeathScreenDelay`, `WaitForDeathScreen`). Kommt vorher ein anderer Screen, etwa der des Runs nach einem Revive,
  fällt der Todesbildschirm aus, und die Spielanzeige nimmt wieder Tipps an.
- **Jeder Screen hat eine Canvas Group** für Alpha und Tipps. Der Screen, der geht, nimmt sofort keine Tipps mehr an,
  der neue gleich. Ein Wechsel mitten in einem Übergang beendet den laufenden sofort. Am Ende ist der alte aus und der
  neue in Ruhe: Alpha 1, an seinem Platz, nimmt Tipps an. So ist er auch gespeichert, das prüft `SceneTests`.
- **Die Blende** (`UI/Curtain`) deckt den Screen im Grund des Farbschemas: ein Canvas mit Raycaster, Canvas Group und
  einem deckenden `Plate` (Faktor 640) mit `ColorwayTint` in der Rolle Grund, gespeichert aus. `Curtain.ChangeBehind`
  schließt sie in 0,2 s (ease-in), macht den Wechsel und öffnet sie in 0,3 s (ease-out). Sie verdeckt den Schnitt der
  Kamera zum Hangar und zur Seite eines Fundstücks (seit v1.8.0) und das Laden der Szene, jede Szene beginnt hinter ihr,
  auch beim Start der App. Was hinter der geschlossenen Blende wechselt, wechselt ohne Übergang. Solange sie zugeht,
  fängt sie die Tipps ab, so kommt ein Wechsel nur einmal. Dafür sortiert ihr Canvas über den Screens (Override Sorting,
  Order 1): Treffer verschiedener Raycaster sortiert Unity zuerst nach der Sortierung ihres Canvas, bei gleicher danach,
  wann der Raycaster angemeldet wurde. Die Screens haben keinen gemeinsamen Raycaster, und die Blende geht nach dem
  Screen an, den sie verdeckt, ohne eigene Sortierung lag sie in der Liste also hinter ihm (gefunden vom Test der
  Übergänge). Wie jeder Screen nimmt sie Tipps erst an, wenn sie einmal gezeichnet ist, einen Frame nach dem
  Einschalten.
- **In unskalierter Zeit,** denn die Pause fährt bei stehender Zeit herein, und die Settings öffnen auch aus ihr. Ein
  Frame zählt dabei höchstens 1/30 s (`ScreenTime.Step`), so überspringt kein Ruckler einen Übergang, auch nicht die
  Ladeframes nach dem Neuladen (siehe „Play again“ in `game-state.md`). Continue setzt den Run sofort fort, die Pause
  sinkt dabei noch 0,26 s hinab.
- **Für Tests** meldet `ScreenManager.IsChanging`, ob ein Übergang oder die Blende läuft, die PlayMode-Tests tippen erst
  danach (siehe `tests.md`).
- Gemessen im Editor: Während eines Übergangs bauen die beiden Canvases in jedem Frame neu, je rund 0,006 ms, danach
  stehen sie wieder. Die Draw Calls der Screens in Ruhe sind gleich geblieben.

## Bewegungen

- **Keine Animatoren für Übergänge oder kurze Effekte.** Ein Animator am UI markiert seine Grafiken in jedem Frame neu,
  auch wenn sich nichts bewegt, und dann baut der ganze Canvas neu. In einem Screen fällt er außerdem bei jedem
  Einschalten auf seinen Startzustand zurück. Seit v1.5.1 hat das UI keinen Animator mehr: Das Leuchten um LAUNCH
  pulsiert per `PulseEffect` über das Alpha seines `CanvasRenderer`, die Farbe der Grafik bleibt dabei unberührt. Kurze
  Effekte laufen ebenso im Code, so der Münz-Pop: `PopEffect` an der Münze der Spielanzeige
  (`GameMenu/SafeArea/Hud/CoinRow/CoinIcon`) vergrößert sie für 0,25 s auf 115 % und färbt sie gelb. Bis v1.4.9 lief er
  über einen Animator, der das Icon nach der ersten Münze von 55 auf 65 wachsen ließ. Danach war 65 die Ruhegröße, seit
  Schritt 3a von v1.5.1 sind es 28.
- **Bewegungen** (seit v1.5.5): eigener kleiner Code, keine Tween-Bibliothek (Entscheidung 24.11.2026), also auch keine
  Lizenz für die Credits. `Easing` (in `Scripts/UI/`, der Hangar nutzt es mit) rechnet die Kurven der Mockups, CSS
  `ease-in`, `ease-out` und `ease-in-out`, als kubische Bézierkurven wie ein Browser: per Newton-Verfahren, wo die Kurve
  dafür zu flach ist, per Halbieren. Jede Bewegung ist eine kleine Komponente oder steckt in ihrer Komponente, mit
  eigenem `Update`: die Übergänge im `ScreenManager`, die Blende in `Curtain`, das Zurückfedern in `PauseSwipe`, die
  Plattform im `Hangar`, `DropEffect` im Run und auf dem Todesbildschirm, `SwayEffect` im Run, der Knopf im
  `ToggleSwitch`. Was auch in der Pause läuft (Übergänge, Schalter), nimmt unskalierte Zeit, was im Run läuft, die Zeit
  des Spiels, so steht es in der Pause. Sitzt ein Element in einer Layout-Gruppe, bewegt sich ein Kind von ihm, wie bei
  den Pfeilen des Wisch-Hinweises. Version 6 der Mockups bewegt sonst nur noch die Flamme des Schiffs, die im Spiel ihr
  eigener Shader bewegt. **Fast gleiche Positionen übernimmt Unity nicht** (gesehen in v1.5.5): Ändert eine neue
  `anchoredPosition` die alte um weniger als rund ein Millionstel ihres Werts, bleibt die alte stehen, Alpha übernimmt
  es dagegen immer. Eine Bewegung, die sanft ausläuft, bleibt so manchmal um diesen Hauch vor ihrem Ziel stehen, bei
  -248,4 bis 0,00025 Einheiten. Zu sehen ist das nicht, Tests vergleichen Plätze fern von 0 deshalb mit Toleranz
  (`k_RestTolerance` in `RunTests`). Exakt verglichen war der erste Run-Test etwa jeden vierten Lauf an der Badge des
  Todesbildschirms rot.

## Anzeige im Run

- **Zeit, Strecke und Highscore des Runs** zählt der `RunScore` (seit v1.5.1): die Zeit nur im Run, die Strecke als
  Tempo mal Frame-Zeit statt aus der Position, die der Floating Origin zurückrückt (eine Einheit ist ein Meter), und den
  Highscore vom Start des Runs. Den braucht „NEW HIGHSCORE“, denn ab dem ersten Crash steht im Spielstand schon der
  Score dieses Runs. Der allererste Run hat keinen Highscore zu schlagen.
- **Einblendungen im Run** (seit v1.5.1): Alle 100 Punkte zeigt die Spiel-UI 2,5 s lang die Leiste bis zum Highscore
  (`m_highscoreBarStep` im Inspector), hat der Run ihn geschlagen, einmal „NEW HIGHSCORE!“, seit v1.7.0 mit einem leisen
  Sound. Im ersten Run nach dem Start der App steht „SWIPE TO CHANGE LANES“ über dem Schiff, bis zum ersten Wischer oder
  6 s lang, seit v1.7.0 höchstens bis zum Crash, sonst läge es über der Explosion. Seit v1.5.3 kommt unter der Leiste
  2,5 s lang, was der Run an Achievements freischaltet (siehe „Achievements“ in `achievements.md`), seit v1.8.0 an
  derselben Stelle auch ein Fund (`collectibles.md`). Die Zeiten laufen über `Time.time`, sie stehen in der Pause also
  still. Gespeichert sind alle fünf ausgeschaltet, `LayoutTests` prüft sie trotzdem, er schaltet in seiner Kopie alles
  ein. Seit v1.5.5 bewegen sie sich wie in Version 6 der Mockups (siehe „Bewegungen“): Leiste, „NEW HIGHSCORE!“, die
  Popups und der Wisch-Hinweis fallen in 0,5 s 14 Einheiten von oben herein und werden dabei sichtbar (`DropEffect` mit
  Canvas Group, `drop` im Mockup). Nach ihrer Zeit steigen sie in 0,3 s wieder hinauf und blenden aus (ease-in, nach dem
  Durchsehen von Moritz, das Mockup zeigt das Gehen nicht). Eine Leiste, die noch zu sehen ist, bleibt stehen und bleibt
  nur länger, eine, die gerade geht, kommt zurück. Das nächste Popup eines Fundes oder Achievements kommt, wenn das
  vorige draußen ist, der Fund zuerst, und schlägt der Run den Highscore, steigt die Leiste hinaus, während „NEW
  HIGHSCORE!“ hereinfällt. Die Pfeile des Wisch-Hinweises pendeln in 1,2 s 5 Einheiten zu jeder Seite (`SwayEffect`,
  `sway` im Mockup). Ihr Bild liegt dafür in einem Kind `Image` unter `SwipeHint/Content/Icon`, denn `Icon` steht in
  einer Layout-Gruppe, die seine Position beim nächsten Layout wieder setzen würde. Beides läuft in der Zeit des Spiels
  und steht in der Pause.
