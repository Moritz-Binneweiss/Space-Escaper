---
paths:
  - "Space-Escaper/Assets/Scripts/Ship/PlayerMotor.cs"
  - "Space-Escaper/Assets/Scripts/Ship/ShipTilt.cs"
  - "Space-Escaper/Assets/Scripts/World/CameraMotor.cs"
---

# Flug und Kamera

- **Tempo:** Das Schiff startet mit 13 Einheiten pro Sekunde (bis v1.4.8 mit 11) und wird alle 5 s um 0,2 schneller,
  ohne Obergrenze. Seit v1.4.9 zählt `PlayerMotor` dafür nur die Zeit im Flug: Menü, Pause und Todesbildschirm bringen
  den nächsten Schritt nicht näher. Bis v1.4.8 maß er an `Time.time` ab App-Start, wer länger als 5 s im Menü blieb,
  bekam den ersten Schritt schon im ersten Frame des Runs.
- **Ein Hänger wirft das Schiff nicht weit voraus** (seit v1.7.3): Ein Frame zählt höchstens 0,1 s („Maximum Allowed
  Timestep“ in Project Settings > Time, bis dahin Unitys 0,33 s), beim Starttempo also 1,3 statt 4,3 Einheiten, bei
  Tempo 37 noch 3,7 statt 12,3. Den Rest des Hängers steht das Spiel. Das prüft `FrameRateTests`.
- **Kamera:** `CameraMotor` hält im Run den Abstand `m_offset` zum Schiff, derzeit 14 Einheiten dahinter und 8 darüber
  wie bis v1.4.8 (Entscheidung Oktober 2026), bei jedem Tempo und jeder Bildrate gleich (gemessen bei 30 und 60 FPS:
  14,00). Ihre Glättung (`k_FollowSharpness` = 1 pro Sekunde) ließe sie rund eine Sekunde Flug hinter diesem Platz
  herlaufen. Deshalb liest sie das Tempo bei `PlayerMotor.Speed` und zielt genau um diesen Nachlauf voraus. Bis v1.4.8
  rechnete sie die Tempo-Rampe mit eigener Uhr nach. Ihr Abstand hing deshalb am Starttempo (bei 11 rund 14 Einheiten,
  bei 13 rund 16) und schrumpfte nach einem Revive, weil ihre Rampe auch auf dem Todesbildschirm weiterlief. `m_offset`
  lässt sich im Inspector auch im Play Mode verstellen. Beim Start des Runs schwenkt sie in rund 3 s aus dem Menü hinter
  das Schiff. Nach einem Crash bremst sie bis `m_crashOffset` hinter dem Wrack ab, derzeit 8 Einheiten dahinter und 8
  darüber (seit v1.4.9, Entscheidung Oktober 2026). So bleibt die Explosion unter den Buttons des Todesbildschirms im
  Bild (Sichtfeld 75°, Neigung 20°). Damit sie dabei nicht ruckartig langsamer wird, schließt sie die Lücke mit Tempo
  geteilt durch den Abstand der beiden Offsets pro Sekunde und fährt so mit ihrem Flugtempo los. Nach 2 s steht sie, bei
  jedem Tempo. Bis v1.4.8 flog sie nach dem Tod weiter auf ihren Platz im Run zu und stand nach langen Runs über oder
  vor dem Wrack.
- **Kamera beim Spurwechsel** (seit v1.7.1, Moritz, 27.12.2026): Seitlich folgt sie so ruhig wie nach vorn. Beim
  schnellen Wechsel über zwei Spuren ragte das Schiff deshalb auf schmalen Handys aus dem Bild, der VAGOR auf 9:20 bis
  zu 0,75 s lang. Jetzt geht sie umso mehr mit, je weiter es ihr seitlich voraus ist (`GetSideStep` in `CameraMotor`).
  Wie viel Platz neben ihm bleibt, rechnet sie aus Sichtfeld und Seitenverhältnis, auf Tablets ändert sich fast nichts.
  `k_SpaceForShip` hält 2,2 Einheiten für Flügel, Neigung und etwas Luft frei, ein breiteres Schiff als der VAGOR (3,2)
  braucht mehr. Gerechnet mit VAGOR und ARISTOCRAT bei Tempo 13 bis 37, vom Tablet bis zum Außendisplay eines
  Klapphandys: höchstens 92 % bis zum Rand.
- **Kamera-Shake beim Crash** (seit v1.7.0, Moritz, 25.12.2026: „Ja genau so fürs erste“): Die Sicht wackelt 0,5 s und
  klingt dabei aus, zuerst um 1,2° (`m_crashShake` an der Kamera, 0 schaltet es ab). Sie steht wieder, bevor der
  Todesbildschirm kommt. Es dreht sich nur die Sicht, der Platz der Kamera bleibt: `BendWorld` krümmt relativ zu ihm,
  die ganze Welt schwankte sonst mit. Die Drehung ohne Wackeln merkt sich `CameraMotor` in `m_steadyRotation`, darauf
  glättet er weiter. Im Classic Mode wackelt nichts.
- **Spurwechsel:** `PlayerMotor.Move()` schließt die Lücke zur Zielspur exponentiell mit der geflogenen Strecke
  (`k_LaneChangeSharpness` = 1,25 pro Einheit). Ein Wechsel braucht damit bei jeder Geschwindigkeit dieselbe Strecke, 95
  % nach 2,4 Einheiten, und bei jeder Bildrate dieselbe Zeit: 0,18 s bei Startgeschwindigkeit, rund 0,1 s bei
  Geschwindigkeit 25. Das ist das Tempo des alten Spurwechsels bei 30 FPS auf dem Handy (Entscheidung Oktober 2026). Bis
  v1.4.5 schloss er pro Frame `Geschwindigkeit × Frame-Zeit` der Lücke, lief deshalb bei 60 FPS langsamer als bei 30 und
  schoss bei 30 FPS ab Geschwindigkeit 30 über die Spur hinaus.
- **Neigung beim Spurwechsel** (seit v1.7.0, Moritz, 25.12.2026: „wenn man halt wirklich lenken würde“): Das Schiff legt
  sich in die Kurve, bei einem Wechsel um 18 bis 19°, über zwei Spuren um knapp 20°, nie um mehr (`m_maxLeanAngle`).
  Dazu dreht sich die Nase leicht waagrecht in die Richtung, um gut 9°, nie um mehr als 10° (`m_maxTurnAngle`). Nach gut
  einer halben Sekunde fliegt es wieder gerade.
  - `ShipTilt` rechnet beide Winkel aus der Seitwärtsbewegung: Ein Punkt folgt dem Schiff mit Verzögerung, und je weiter
    es ihm voraus ist, desto schräger liegt es. So bleibt die Neigung bei jedem Tempo und jeder Bildrate fast gleich
    (gerechnet bei Tempo 13 bis 37 und 30 bis 144 FPS).
  - **Die Nase gehört dazu:** Die Kamera schaut von hinten oben auf das Schiff. Nur gekippt scheint es von der Spur weg
    zu zeigen, zu der es fliegt. Deshalb laufen auch beide Winkel zusammen ab: Stand die Nase früher wieder gerade als
    die Flügel, zeigte das Schiff kurz in die falsche Richtung (verglichen an Bildfolgen aus dem Spiel).
  - Es dreht sich nur `Playership/Ship/Body` mit Modell und Flamme. Das Schiff mit seinem Collider bleibt gerade, an den
    Treffern ändert sich nichts.
  - Die Clips von 2020 (20° zur Seite und zurück in 0,5 s) liefen seit mindestens 2021 nicht mehr, der Animator des
    Schiffs war aus, und sind seit v1.4.6 gelöscht. Im Classic Mode ist `ShipTilt` deshalb aus, Neigung und Rolle gibt
    es dort nicht.
- **Rolle** (seit v1.7.0, Moritz, 25.12.2026: „wie eine art seitliche rolle“): Zwei schnelle Wischer zur selben Seite
  drehen das Schiff einmal ganz um seine Längsachse, auf dem Weg über zwei Spuren und genauso am Rand, dort „einfach ne
  rolle auf der stelle“.
  - **Schnell** heißt höchstens 0,35 s auseinander (`m_rollInterval` am `PlayerMotor`). Wie beim Doppeltipp beginnt der
    Wischer, der ein Paar vollmacht, kein neues: Drei ergeben eine Rolle, vier zwei.
  - **Ablauf:** Sie geht schnell los und läuft weich aus. Nach 0,15 s ist das Schiff halb herum und fast auf seiner
    Spur, nach gut 0,5 s wieder gerade (`m_rollDuration` an `Body`, 0,6 s). `ShipTilt` rechnet sie zur Neigung dazu,
    eine zweite Rolle während der ersten kommt einfach obendrauf.
  - **Nur Optik:** Wie bei der Neigung dreht sich nur `Body`, an den Treffern ändert sich nichts. Sie klingt wie ein
    Spurwechsel, auch auf der Stelle.
  - **Für neue Schiffe:** Die Achse geht durch den Drehpunkt des Schiffs, das Modell muss also mittig um ihn sitzen
    (heute sitzen alle vier 0,1 bis 0,2 darüber). Und seine Unterseite ist jetzt im Spiel zu sehen. Die zwölf Schiffe
    von heute sind dort vollständig.

## Testen

- **Bewegung testen:** Am einfachsten mit „Space Escaper > Invincible“ (seit v1.4.11, siehe `tests.md`): Das Schiff
  fliegt unten durch alle Hindernisse und sammelt Münzen, hängt an jedem aber einen Frame. Für genaue Messungen das
  Schiff im Play Mode auf y = 100 heben (`CharacterController` dafür kurz aus), dann trifft es nichts und fliegt normal
  weiter. Der erste zufällige Streckenabschnitt beginnt bei z = 60, seine Hindernisse reichen teils bis 57 zurück. Beim
  Starttempo ist das Schiff nach gut 4 s dort, bis dahin also heben oder die Collider der Hindernisse davor ausschalten.
  Soll es ohne den Schalter Münzen einsammeln, bleibt es unten, und alle festen Collider der Abschnitte (`Chunk…` im
  Root, ohne Trigger) gehen jeden Frame aus. Einen bestimmten Abschnitt testet man, indem man sein Prefab per
  `Instantiate` vor das Schiff setzt (etwa bei z = 100) und die übrigen festen Collider ausschaltet, so in v1.4.9 der
  Crash an `Asteroid017`. `Time.captureFramerate` legt die Frame-Zeit fest, egal wie schnell der Editor gerade läuft,
  und ein Handler an `Application.onBeforeRender` schreibt die Position pro Frame mit. So wurde der Spurwechsel in
  v1.4.6 bei 30, 60 und 144 FPS gemessen. Für einen Vergleich vor und nach einem Umbau `Random.InitState` vor einem
  Szenen-Reload und noch einmal beim Start des Runs setzen, dann spawnen die `TileManager` dieselben Abschnitte (so in
  v1.4.9: alle 62 Ereignisse gleich). Mit fester Bildrate fliegt das Schiff dann bitgleich, Münzen zählen aber je nach
  Takt der Physik-Schritte einen Frame früher oder später (geprüft in v1.5.0). Eine Auto-Pause verschiebt dabei nur die
  Bildnummern. Ein Run im Test schreibt beim Tod Münzen und Highscore in den Spielstand. Ihn direkt vor jedem Lauf
  sichern und danach genau diese Sicherung zurücklegen, keine ältere: Dazwischen kann jemand im Editor gespielt haben
  (so ging in v1.4.9 ein Spielstand verloren). Seit v1.4.13 springt z alle 4800 Einheiten zurück (siehe „Floating
  Origin“ in `scene.md`). Wer über längere Strecken misst, zählt die Verschiebungen über `FloatingOrigin.WorldShifted`
  mit, wie `PlayModeTest`.

## Physik

- **Auto Sync Transforms bleibt an** (Project Settings > Physics, Entscheidung Oktober 2026), anders als in neuen
  Unity-Projekten. Unity gleicht bewegte Collider damit vor jeder Physik-Abfrage ab, auch vor jedem
  `CharacterController.Move`. Aus brachte in v1.5.0 zu wenig für seine Nachteile:
  - Im Spiel änderte es nichts (Runs mit festem Zufall bei 30, 60 und 144 FPS Frame für Frame gleich, Crash und Münzen
    gleich) und sparte im Editor nur rund 6 µs pro Frame beim Abgleich.
  - Dafür übernähme der `CharacterController` eine direkt gesetzte Position erst nach dem nächsten Physik-Schritt (bei
    120 FPS ging sie in 7 von 12 Frames verloren), und die Flugbahn hinge in der Rundung am Takt der Physik (bis 0,0003
    Einheiten in 15 s).
  - Der Floating Origin ruft `Physics.SyncTransforms()` trotzdem selbst auf und funktioniert auch mit aus. Neu prüfen,
    falls pro Frame viele Physik-Abfragen zwischen bewegten Collidern dazukommen.
  - Unity führt die Einstellung als veraltet (`Physics.autoSyncTransforms`, auch schon in 6.6), in 6.7 wirkt sie noch
    (geprüft in v1.7.0). Fällt sie weg, muss der Code selbst abgleichen, vor allem dort, wo er Positionen direkt setzt.
  - **Physik-Einstellungen** stehen in `ProjectSettings/DynamicsManager.asset`, seit v1.7.0 im heutigen Format
    (`serializedVersion: 24` statt 3, mit denselben Werten). Eine Änderung per Text übernimmt Unity mit
    `AssetDatabase.Refresh()`, ohne Neustart.
