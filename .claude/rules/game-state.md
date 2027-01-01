---
paths:
  - "Space-Escaper/Assets/Scripts/Game/GameManager.cs"
  - "Space-Escaper/Assets/Scripts/Game/GameState.cs"
  - "Space-Escaper/Assets/Scripts/Game/RunScore.cs"
  - "Space-Escaper/Assets/Scripts/UI/PauseMenuScreen.cs"
  - "Space-Escaper/Assets/Scripts/UI/PauseSwipe.cs"
  - "Space-Escaper/Assets/Scripts/UI/DeathMenuScreen.cs"
---

# Spielzustand und Pause

## Spielzustand (GameState)

Nicht zu verwechseln mit dem Spielstand (`SaveData`): Seit v1.5.0 hat das Spiel einen Zustand, `GameManager.State`, mit
den Werten `Menu`, `Hangar`, `Run`, `Paused` und `Dead` (`GameState`). Bis v1.4.13 verteilte er sich auf vier Schalter
(`m_isGameStarted` im `GameManager`, `PlayerMotor.IsRunning`, `CameraMotor.IsMoving` und `PauseMenu.IsPaused`). Weil der
erste davon nach dem Tod an blieb, zählte der Score hinter dem Todesbildschirm weiter, bis ein Revive ihn zurücksetzte.

- **Nur der `GameManager` ändert ihn,** in den Methoden, die die Buttons aufrufen: `Play` (Menu → Run), `OpenHangar` und
  `CloseHangar` (Menu ↔ Hangar), `Pause` und `Continue` (Run ↔ Paused), `HandleDeath` beim Crash, gemeldet vom
  `PlayerMotor` (Run → Dead), und `RequestRevive` (Dead → Run, einmal pro Run, siehe `CanRevive`). Passt ein Aufruf
  nicht zum Zustand, etwa eine Pause außerhalb des Runs, tut er nichts. `ReturnToMenu` lädt die Szene neu, der Zustand
  beginnt dann wieder bei `Menu`. Mehr macht der `GameManager` seit dem Aufteilen in v1.5.0 nicht. Bis dahin führte er
  auch den Shop, den Score und die Texte der Screens.
- **„Play again“ und „Hangar“ auf dem Todesbildschirm** (seit v1.5.1, `PlayAgain` und `ReturnToHangar`, nur aus `Dead`)
  laden die Szene neu wie `ReturnToMenu` und gehen dann gleich weiter wie ein Tipp im Hauptmenü: `GameManager.Start`
  ruft `Play` oder `OpenHangar`. Die neue Szene liegt dann noch hinter der geschlossenen Blende, der Hangar öffnet also
  ohne eigene Blende (siehe „Übergänge“ in `ui.md`). Was nach dem Neuladen kommt, merkt sich das statische Feld
  `s_reloadTarget`, es überlebt das Neuladen. In `Start` sind alle `Awake` und `OnEnable` der Szene gelaufen und noch
  kein `Update`, der Run startet also wie aus dem Menü, mit dem Schwenk der Kamera hinter das Schiff.
  - **Ladeframes:** Nach „Play again“ fliegt der Run erst ab dem dritten Frame der neuen Szene
    (`GameManager.IsShipFlying`, seit v1.5.2), Schiff, Kamera und Score stehen bis dahin. Die ersten beiden Frames
    bringen die Ladezeit als `Time.deltaTime` mit, gemessen im Editor 75 bis 114 ms je Frame, und im zweiten wiederholt
    Unity den Wert des ersten. Auf dem Handy sind es bis zu `Time.maximumDeltaTime` je Frame (0,1 s, bis v1.7.2 0,33 s).
    Bis dahin zählte der Run beide mit und begann rund 2 Einheiten und 0,2 s weit, sichtbar wurde das erst, als die
    Szene mit den Screens von v1.5.2 länger lud.
- **Jeder Wechsel** zeigt den Screen des Zustands (`ScreenManager.Show(GameState)`, seit v1.5.5 mit Übergang) und setzt
  `Time.timeScale`, 0 nur in der Pause. Nur der Todesbildschirm kommt seit v1.7.0 erst 0,6 s nach dem Crash (siehe
  „Übergänge“ in `ui.md`).
- **Hinter der Blende** (seit v1.5.5): Die Buttons zum Hangar und zurück, seit v1.8.0 auch zur Seite eines Fundstücks
  und zurück, und die, die die Szene neu laden (Exit in der Pause, Play again, Hangar und Menü auf dem Todesbildschirm),
  rufen ihre Methode über `ScreenManager.ChangeBehindCurtain` auf. Die Methode läuft also erst, wenn die Blende zu ist,
  0,2 s nach dem Tipp, und wechselt dann sofort wie bisher. Der `GameManager` weiß von der Blende nichts, ein direkter
  Aufruf (Tests, Test-Menü) wechselt ohne sie. LAUNCH, Pause, Continue und Revive wechseln gleich mit dem Tipp.
- **Settings, Farbschemata, Credits, Achievements und Collectibles sind kein Zustand,** sondern Screens über Hauptmenü
  oder Pause, Achievements und Collectibles nur über dem Hauptmenü. Der Zustand bleibt dabei stehen, „Zurück“ in den
  Settings, den Achievements und den Collectibles zeigt wieder seinen Screen, „Zurück“ in den Farbschemata und den
  Credits die Settings, auf der Seite eines Fundstücks (seit v1.8.0) die Collectibles.
- **Ereignisse,** statisch am `GameManager` wie `FloatingOrigin.WorldShifted`: `RunStarted`, `HangarOpened`,
  `HangarClosed`, `RunPaused`, `RunResumed`, `ShipCrashed` und `ShipRevived`. Sie kommen direkt nach dem Wechsel im
  selben Aufruf. Ein Tipp erreicht die Buttons vor allen `Update()`, beim Revive ist die Strecke also neu, bevor das
  Schiff in diesem Frame weiterfliegt. So braucht auch das `AudioSystem`, das den Reload überlebt, keine Referenz in die
  Szene.

| Wer | hört auf | und tut |
|---|---|---|
| `AudioSystem` | `RunStarted` | Spielmusik und Startsound, der Motor blendet darunter ein |
| | `RunPaused`, `RunResumed` | Motor blendet aus und wieder ein, die Musik läuft weiter (siehe „Pause“) |
| | `ShipCrashed` | Musik anhalten, Motor aus (siehe `audio.md`) |
| | `ShipRevived` | Musik an derselben Stelle weiter, Motor an |
| `RunScore` | `RunStarted` | den Highscore merken, den der Run schlagen kann |
| | `ShipCrashed` | Münzen des Runs gutschreiben, Highscore |
| `PlayerShip` | `RunStarted` | Flamme an |
| | `ShipCrashed`, `ShipRevived` | Modell und Flamme aus und wieder an |
| `CameraMotor` | `ShipCrashed` | wackelt 0,5 s (seit v1.7.0, siehe „Kamera-Shake beim Crash“ in `ship-flight.md`) |
| `AdaptiveResolution` | `ShipCrashed` | zählt 1,5 s lang keine Frames (seit v1.7.1, siehe „Die Auflösung regelt sich selbst“ in `rendering.md`) |
| `Spaceport` | `RunStarted` | schaltet sich 3 s später aus |
| `Hangar` | `HangarOpened`, `HangarClosed` | Hangar mit Hangar-Kamera oder Hauptkamera (bis v1.4.13 `CameraSwitch`, das Gebäude schaltete der `GameManager`) |
| `TileManager` | `ShipRevived` | neue Abschnitte, nur mit `m_respawnsOnRevive` (die Strecke) |
| `AchievementTracker` | `RunStarted` | den Flug zählen, freischalten, speichern (seit v1.5.3, siehe „Achievements“ in `achievements.md`) |
| | `ShipCrashed` | Crash und Strecke des Runs zählen, freischalten |
| | `HangarClosed` | freischalten, was die gekauften Schiffe erreicht haben |

- **Beim Crash speichert der `GameManager`,** einmal und nach allen, die auf `ShipCrashed` hören (seit v1.7.3, bis dahin
  `RunScore` und `AchievementTracker` jeder für sich). Wer beim Crash etwas in den Spielstand schreibt, speichert also
  nicht selbst.
- **Den Zustand lesen** `PlayerMotor` (fliegt nur in `Run`), `CameraMotor` (folgt in `Run`, bremst in `Dead`, steht
  sonst) und `RunScore` (zählt nur in `Run`), für den Run seit v1.5.2 über `GameManager.IsShipFlying`, das die
  Ladeframes von „Play again“ auslässt (siehe „Ladeframes“). Dazu die Zurück-Buttons im `SettingsScreen`,
  `AchievementsScreen` und `CollectiblesScreen` und die PlayMode-Tests. Die übrigen Screens brauchen ihn nicht: Der
  `ScreenManager` schaltet sie ein, und sie zeigen beim Einschalten, was gerade gilt (siehe `ui.md`).
- **Münzen** melden sich über das statische Ereignis `Coin.Collected` (seit v1.5.0, bis dahin
  `GameManager.CollectCoin`), `RunScore` zählt sie, seit v1.5.3 auch der `AchievementTracker`, für die Achievements: Er
  schaltet dabei frei, was die Münze erreicht, und speichert dann gleich. Den Multiplikator rechnet `RunScore` aus dem
  Tempo (`PlayerMotor.SpeedGain`), bis v1.4.13 schickte der `PlayerMotor` ihn bei jeder Tempo-Stufe. Ein Fund meldet
  sich seit v1.8.0 über `CollectibleSpawner.Found`, ein Ereignis der Szene statt der Klasse (`collectibles.md`).
- **Neues, das auf den Spielverlauf reagiert,** meldet sich an einem Ereignis an (in `OnEnable`, ab in `OnDisable`) oder
  liest `State`, statt einen eigenen Schalter zu führen. Was mit dem Schiff mitläuft und `Time.deltaTime` zählt, liest
  `IsShipFlying`. Ein neuer Übergang ist eine Methode im `GameManager`: Zustand prüfen, `ChangeState`, dann das Ereignis
  auslösen.
- **Geprüft in v1.5.0** mit einem Klick-Durchlauf über die echten Buttons, vorher und nachher, mit festem Zufall und
  fester Bildrate: alle Übergänge, „Exit“ aus Pause und Tod und die Auto-Pause in jedem Zustand, 32 Schritte. Screens,
  Kameras, `Time.timeScale`, Musik, Motor, Hangar, Modell, Flamme, Revive und Crash-Stelle blieben gleich. Anders sind
  nur der Score nach dem Tod (der Bug) und der Frame des Pause-Tipps (siehe „Pause“).
- **Das Aufteilen** prüfte ein erweiterter Durchlauf mit eigenem Spielstand (1000 Münzen, nur das Startschiff), 57
  Schritte, auch durch den Shop (Familien, Skins, Kaufen, zu teuer, Auswählen) und mit Münzen, nach jedem Schritt mit
  allen sichtbaren Texten, Bildern, Modellen und dem Spielstand. Die Buttons findet er über ihren Pfad, das ging mit
  altem und neuem Code. Anders sind nur zwei Stellen: Das Modell auf dem Ständer entsteht erst beim ersten Öffnen des
  Hangars statt beim Laden, und eine Münze, die erst nach dem Crash gemeldet wird, behält nach dem Revive ihren Punkt
  (der Durchlauf hat das erzwungen, ob es beim Spielen vorkommt, ist nicht geprüft). Bis dahin nahm der Revive den Punkt
  zurück, der Score-Text zeigte ihn aber weiter.

## Revive

Revive-Mechanik ist funktionslos, seit Unity Ads entfernt wurde: `RequestRevive()` ruft `Revive()` ohne Gegenleistung
durch, einmal pro Run (`GameManager.CanRevive`, seit v1.5.0, bis dahin nur über den danach ausgeblendeten Button).
Danach setzt der `TileManager` der Strecke (`Systems/TileManager`, `m_respawnsOnRevive` an) seine Abschnitte neu, er
hört dafür auf `GameManager.ShipRevived` (seit v1.5.0, bis dahin ein zweiter OnClick-Aufruf am Revive-Button, der nur in
der Szene stand). Das Ereignis kommt mit dem Tipp, also vor allen `Update()`. `RespawnTiles` deaktiviert die alten
Abschnitte, bevor es sie löscht: `Destroy` greift erst am Frame-Ende, das Schiff fliegt aber im selben Frame wieder los.
Ohne das krachte es beim Revive sofort ins selbe Hindernis (zweite Explosion, Spiel-UI weg, Schiff unsichtbar; behoben
in v1.4.4). Seit v1.4.11 prüft `RunTests` das bei jedem Lauf.

## Pause

Seit v1.5.0 ist die Pause ein Zustand des Spiels, `GameState.Paused` (siehe „Spielzustand“). `GameManager.Pause()`
wechselt aus dem Run hinein, `Continue()` zurück. Der Zustand gehört zum `GameManager` und beginnt nach dem
Szenen-Reload hinter „Exit“ wieder im Hauptmenü. Von v1.4.5 bis v1.4.13 war die Pause ein eigenes statisches Flag,
`PauseMenu.IsPaused`. Bis v1.4.4 gab es zwei Flags, und eines davon blieb nach „Exit“ aus der Pause auf `true` stehen.

- `Pause()` und `Continue()` sind von überall gefahrlos aufrufbar, nicht nur von den Buttons. `Pause()` greift nur im
  Run (also nicht im Menü, im Hangar oder auf dem Todesbildschirm) und nur einmal, `Continue()` nur aus der Pause.
  Darauf baut die Auto-Pause auf.
- **Die Pause hält alles im Frame des Tipps an** (seit v1.5.0): Schiff, Kamera und Score bewegen sich in diesem Frame
  nicht mehr. Bis v1.4.13 liefen sie noch einen Frame weiter, weil Unity die Frame-Zeit schon vor dem Tipp berechnet
  hatte, erst der nächste Frame stand still. Im Frame von „Continue“ bewegt sich weiterhin nichts, seine Frame-Zeit
  entstand noch in der Pause. Wischer in der Pause wirken nicht, der `PlayerMotor` liest sie nur im Run.
- **Auto-Pause** (seit v1.4.5): Der `GameManager` (bis v1.4.13 das `PauseMenu`) pausiert von selbst, sobald die App den
  Fokus verliert (`OnApplicationFocus(false)`) oder in den Hintergrund geht (`OnApplicationPause(true)`). Beim Verlassen
  der App meldet Android beides, eine heruntergezogene Benachrichtigungsleiste nur den Fokusverlust, und ohne Pause
  flöge das Schiff dabei weiter. Weiter geht es nur über „Continue“, nie von selbst. Im Editor zählt schon ein Klick
  außerhalb des Game-Fensters als Fokusverlust und pausiert den Run.
- **Auto-Pause testen:** Im Editor die beiden Methoden des `GameManager` per Reflection aufrufen, in jedem Zustand
  (Menü, Hangar, Run, Pause, Settings, Tod, nach Revive). Ein anderes Editor-Fenster per
  `EditorWindow.FocusWindowIfItsOpen` zu fokussieren, löst zwar echt aus, aber verzögert, solange Unity selbst nicht im
  Vordergrund ist. Den echten App-Wechsel gibt es nur auf dem Handy.
- Von Hand pausiert nur der Pause-Button. Eine Zurück-Geste auf Android oder Escape am PC gibt es bewusst nicht
  (Entscheidung Oktober 2026). Auch die Standardaktion „Cancel“ am `InputSystemUIInputModule`, die auf Escape lag, ist
  seit v1.4.5 abgehängt, weil kein UI-Element darauf reagierte.
- „Zurück“ in den Settings (`SettingsScreen`) zeigt den Screen des Zustands: Die Settings lassen ihn stehen, „Zurück“
  führt also ins Pause- oder ins Hauptmenü.
- „Exit“ im Pause-Menü ruft `GameManager.ReturnToMenu`, also einen Szenen-Reload, seit v1.5.5 hinter der Blende (siehe
  „Spielzustand“), die in unskalierter Zeit auch in der Pause zugeht. `GameManager.Awake` setzt dabei `Time.timeScale`
  zurück.
- **Die Pause kommt von unten** (seit v1.5.5, siehe „Übergänge“ in `ui.md`): Ihr Sheet fährt herauf wie ein Tablet, und
  ihre Abdunklung blendet über dem stehenden Run ein. Mit Continue sinkt es wieder hinab, während der Run schon
  weiterläuft. Ein Finger kann es auch nach unten wegwischen, das wirkt wie Continue.
- Die Musik läuft in der Pause bewusst weiter (Entscheidung Oktober 2026), so hört man den Musikregler, wenn man die
  Settings aus der Pause öffnet. Beim Tod pausiert sie dagegen, siehe `audio.md`.
- Die Pause zeigt den Run bisher (Zeit, Score, Münzen, Highscore, Strecke) und hat die Schalter für Musik und Effekte
  (seit v1.5.1, bis Schritt 3a standen sie in den Settings). Die Zahlen setzt der `PauseMenuScreen` beim Einschalten,
  der Run steht still.
- **Zum Testen das Schiff anhalten.** Ohne Steuerung kracht es nach 2-3 s ins erste Hindernis, und der Test landet auf
  dem Todesbildschirm. Den Run per Code starten und `PlayerMotor.m_speed` per Reflection auf 0 setzen: Der Run bleibt
  aktiv, das Schiff bewegt sich aber nicht. Der Punkte-Multiplikator wird dabei negativ (1 plus Geschwindigkeit minus
  Startgeschwindigkeit), ein Testartefakt.
