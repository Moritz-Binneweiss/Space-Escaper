---
paths:
  - "Space-Escaper/Assets/Scripts/Save/**"
  - "Space-Escaper/Assets/Scripts/Game/RunCoins.cs"
  - "Space-Escaper/Assets/Tests/EditMode/SaveDataTests.cs"
---

# Spielstand (SaveData)

Seit v1.4.7 steht der ganze Spielstand in einer Klasse, `SaveData`: Münzen, Highscore, geflogenes Schiff, gekaufte
Schiffe und die Audio-Einstellungen (Entscheidung Oktober 2026). `SaveSystem` lädt ihn einmal beim Start, vor der ersten
Szene, und schreibt ihn als `SaveData.json` nach `Application.persistentDataPath`. Alle Skripte lesen und ändern ihn
über `SaveSystem.Data`, PlayerPrefs nutzt das Spiel nicht mehr.

- **Gespeichert wird sofort** beim Crash (einmal, im `GameManager`, siehe `game-state.md`), bei Kauf, Schiffswahl, den
  Schaltern für Ton, Vibration und Classic Mode, der Wahl eines Farbschemas oder einer Sprache, beim Fund eines
  Collectibles und beim Öffnen seiner Seite, dazu beim Pausieren und Beenden der App, für die Regler von Musik und
  Effekten (siehe `audio.md`). Bis dahin stehen Änderungen nur im Speicher.
- **Gesamtlautstärke weg** (seit Schritt 3b von v1.5.1): Statt `m_masterVolume` stehen `m_musicVolume` und `m_sfxVolume`
  im Spielstand, beide neu mit 1. Ein alter Stand behält seine Gesamtlautstärke als ungelesenen Schlüssel, Musik und
  Effekte stehen bei ihm also wieder auf 100 % (ohne Umwandlung, es gibt nur Test-Spielstände).
- **Achievements** (seit v1.5.3, siehe „Achievements“ in `achievements.md`): Der Spielstand zählt `m_flights` (jeder
  Start eines Runs, aus dem Hauptmenü und mit „Play again“, ein Revive nicht), `m_flightsInBoughtShips` (davon die in
  einem anderen Schiff als dem Startschiff), `m_crashes` (jeder Crash, auch vor einem Revive), `m_longestRun` (Meter des
  längsten Runs, gezählt, sobald der Run ihn überholt, ein Revive setzt den Run fort) und `m_coinsCollected` (beim
  Einsammeln; Belohnungen und „Add 1000 Coins“ zählen nicht). Beide zählen auch in einem Run, der über „Exit“ endet.
  Dazu die IDs der freigeschalteten und der abgeholten Achievements (`m_unlockedAchievementIds`,
  `m_claimedAchievementIds`). Alles neue Felder ohne neue Version: Ein Spielstand von davor beginnt mit 0, nur die
  Schiffe zählen, was er schon besitzt. Freigeschaltet bleibt freigeschaltet, auch wenn das Ziel später wächst, etwa mit
  einem neuen Schiff. Abgeholt wird einmal (`SaveData.TryClaimAchievement`), die Belohnung geht auf die Münzen.
- **Collectibles** (seit v1.8.0, siehe „Im Run“ in `collectibles.md`): die IDs der gefundenen (`m_foundCollectibleIds`)
  und der schon angesehenen (`m_viewedCollectibleIds`, sobald die Seite von einem aufgeht) und `m_metersToCollectible`,
  die Meter bis zum nächsten. Gefunden, aber nicht angesehen heißt neu (`IsCollectibleNew`). In den Metern steht -1, bis
  der erste Weg gezogen ist, auch in einem Spielstand von davor. Neue Felder ohne neue Version.
- **Farbschema** (seit v1.5.4, siehe „Farbschemata“ in `colorways.md`): `m_colorwayId` ist die ID des gewählten, leer,
  bis eins gewählt ist, auch in einem Spielstand von davor. Eine leere oder unbekannte ID zeigt TOXIC. Gespeichert wird
  sofort beim Wählen.
- **Sprache** (seit v1.6.0, siehe „Sprachen“ in `texts-and-languages.md`): `m_languageId` ist die ID der gewählten
  (`en`, `de`), leer, bis eine gewählt ist. Bis dahin zeigt das Spiel die Sprache des Handys, wenn es sie hat, sonst
  Englisch.
- **Vibration** (seit v1.7.0, siehe `vibration.md`): `m_isVibrationOn`, an, bis man sie ausschaltet, auch in einem
  Spielstand von davor.
- **Classic Mode** (seit v1.7.2, siehe dort): `m_isClassicMode`, aus, bis man ihn einschaltet. Bis v1.7.1 stand dort
  `m_useNewSounds`, wer damals die alten Sounds gewählt hatte, beginnt also mit dem heutigen Spiel.
- **Versionsnummer:** Jede Datei trägt `m_version`, derzeit 2 (seit v1.4.8, Schiffe als ID statt als Nummer). Einen
  Stand mit anderer Version verwirft `SaveData.FromJson`, das Spiel fängt dann neu an (Entscheidung Oktober 2026, es
  gibt nur Test-Spielstände). Ab dem Store-Release (v2.0) ältere Stände stattdessen dort umwandeln. Fehlt ein Feld in
  der Datei, behält es beim Laden seinen Standardwert, ein neues Feld braucht also keine neue Version.
- **Feldnamen sind die Schlüssel in der Datei** (`m_coins`, `m_currentShipId` …). Ein umbenanntes Feld verliert seinen
  Wert in bestehenden Spielständen, außer es bekommt `[FormerlySerializedAs]`.
- **Kein halber Spielstand:** `SaveSystem.Save` schreibt erst `SaveData.json.tmp`, löscht dann die alte Datei und
  benennt die neue um. Wird die App mitten im Schreiben beendet, bleibt der alte Stand ganz, und liegt beim Start nur
  die `.tmp`-Datei da, lädt das Spiel sie. Eine unlesbare Datei ergibt eine Warnung in der Konsole und einen neuen
  Spielstand, der sie beim nächsten Speichern überschreibt.
- **Die Familie wird nicht gespeichert,** sie steht im `ShipData` des Schiffs. Bis v1.4.6 lag sie unter einem eigenen
  Schlüssel und konnte vom Schiff abweichen.
- **Alte Spielstände** aus den PlayerPrefs (bis v1.4.6) übernimmt das Spiel nicht, es gab nur Test-Spielstände
  (Entscheidung Oktober 2026). Die alten Schlüssel liegen ungenutzt weiter in der Registry und auf den Testhandys.

Mit v1.4.1 (Oktober 2026) wurden im Spielstand mehrere Bugs behoben. Seit v1.4.7 stecken die Regeln dahinter nicht mehr
im `GameManager`, sondern in `SaveData` und `RunCoins`, wo Tests sie ohne Szene prüfen können:

- Gekaufte Schiffe stehen als Liste von Schiffs-IDs in `m_unlockedShipIds` (bis v1.4.7 Nummern, bis v1.4.6 eine
  Bitmaske). Bis Januar 2026 lagen sie nur im Google-Play-Games-Cloud-Save und fielen mit GPG ersatzlos weg - gekaufte
  Schiffe waren danach nach jedem Szenen-Reload wieder gesperrt. Beim Laden gelten Startschiff und aktuelles Schiff
  immer als freigeschaltet und kommen sofort in die Liste (`SaveData.RepairShips`) - sonst wäre ein nur implizit
  besessenes Schiff nach einem Wechsel wieder gesperrt.
- Ein neuer Spielstand bekommt das Startschiff (`ShipCatalog.StarterShip`). Ist das gespeicherte Schiff unbekannt, fällt
  `SaveData.RepairShips` darauf zurück, die bekannten IDs übergibt der `PlayerShip` beim Laden der Szene aus dem
  `ShipCatalog`. Bis v1.4.0 war der Default 0, das zeigte auf `FlameContainer` statt auf ein Schiff und ließ das Spiel
  beim Start und beim Tod abstürzen. Lokal fiel das nie auf, weil der Spielstand gesetzt war - **Neuinstallation gezielt
  testen** (siehe unten).
- Ein Kauf (`SaveData.TryBuyShip`) zieht die Münzen ab und schaltet das Schiff frei, beides oder nichts. Danach
  speichert der `ShopScreen` sofort.
- Der Score wird überall abgeschnitten angezeigt und gespeichert (`RunScore.Score`), sonst weichen Todesbildschirm und
  Highscore voneinander ab.
- Münzen werden bei jedem Tod gutgeschrieben, nach einem Revive aber nur die seitdem gesammelten (`RunCoins.BankInto`).
- **Schiffspreise** (Oktober 2026 neu balanciert, vorher Testwerte von 1 Münze): ARISTOCRAT-Skins **250**, FREETER
  **750**, FTR 500 **1.000** (seit v1.7.1), VAGOR **1.250** - ein Preis pro Familie wie im Original. Grundlage: Ø 5,9
  Münzen pro Abschnitt (60 Einheiten), Strecke nach T Sekunden = 11·T + 0,02·T², davon 60 % eingesammelt → ein Ø-Run von
  60 s bringt ~40 Münzen. Ziel: erstes Skin in der ersten Session, erster FREETER nach ~45 min, erster VAGOR nach ~2 h,
  alles nach ~4,8 h (bis v1.7.0 ohne FTR 500 ~3,3 h). Die Originalpreise von 2021 (3.500 / 6.000 / 8.000) hätten über 20
  h gebraucht. Der derzeit kostenlose Revive hebt das Einkommen pro Run grob um 50-70 % - nach dessen Umbau (v1.9.2) die
  Preise gegenprüfen. Seit v1.4.9 startet das Schiff mit 13 statt 11: Ein gleich langer Run fliegt rund 15 % weiter und
  bringt entsprechend mehr Münzen, 60 s also ~50 statt ~40. Ob Runs dadurch kürzer werden, zeigt das Spielen. Seit
  v1.5.3 zahlen die Achievements dazu Belohnungen: bis v1.8.0 zusammen 1695 Münzen, davon 900 für den Besitz aller
  Schiffe, mit den vier der Collectibles und SPACE ACHIEVER 4795 (alle Schiffe kosten 9500, bis v1.7.0 6500).
- **Merkposten: Der Spielstand ist unverschlüsselt** (früher ein TODO im `GameManager`, in v1.4.3 hierher verschoben).
  Die Datei ist lesbares JSON und lässt sich mit Zugriff auf den Datenordner der App ändern. Ohne Echtgeld-Käufe und
  ohne Online-Rangliste betrifft das nur den Spieler selbst. Kommt eins davon (z. B. ein Leaderboard über Play Games in
  v2.0), neu bewerten: Verschlüsselung in der App hält nur Gelegenheits-Schummler ab, weil der Schlüssel mit
  ausgeliefert wird.
- **Wo der Spielstand liegt:** auf Android im Datenordner der App, „Speicher löschen“ in den App-Einstellungen setzt ihn
  zurück. Im Editor unter `%USERPROFILE%\AppData\LocalLow\ANIMO Games\Space Escaper\SaveData.json`. Der Pfad hängt an
  Firma und App-Name (`productName`), ein neuer App-Name lässt den Spielstand im Editor deshalb verschwinden. Der
  PlayMode-Test schreibt in einen eigenen Ordner, siehe `tests.md`.
- **Neuinstallation im Editor testen:** „Space Escaper > Reset Save (New Install)“ (seit v1.4.11), oder von Hand: Play
  Mode beenden und `SaveData.json` samt einer eventuellen `SaveData.json.tmp` wegschieben. Der nächste Start beginnt mit
  0 Münzen, Highscore 0, dem Startschiff, ohne Classic Mode, Musik, SFX und Vibration an und beiden Reglern auf 100 %.
- **Die alten PlayerPrefs** liegen in der Registry unter `HKCU\Software\Unity\UnityEditor\ANIMO Games\Space Escaper`,
  daneben noch der Schlüssel des App-Namens bis v1.4.4, `Space-Escaper`.
