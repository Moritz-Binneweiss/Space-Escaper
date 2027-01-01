---
paths:
  - "Space-Escaper/Assets/Data/Achievements/**"
  - "Space-Escaper/Assets/Scripts/Achievements/**"
  - "Space-Escaper/Assets/Scripts/UI/Achievement*.cs"
---

# Achievements

**Achievements** (der Screen seit v1.5.2, die Achievements selbst seit v1.5.3, Vorlage Version 6 der Mockups): geöffnet
über die Medaille neben LAUNCH im Hauptmenü, „Zurück“ zeigt den Screen des Zustands, also das Hauptmenü. Die 12
Achievements hat Moritz festgelegt (19.11.2026: „Die 12 reichen fürs erste mal“), Titel, Ziele und Münzen sind von ihm,
die Beschreibungen von mir. Nach dem Ansehen passten ihm Beschreibungen, Symbole („fürs erste in ordnung so“) und die
Größe der Titel. Die vier der Collectibles (BOOKWORM, CARTOGRAPHER, FORAGER, COLLECTOR) und SPACE ACHIEVER, der die 11
anderen zählt, waren „später“, bis v1.8.0 die Collectibles brachte. Seitdem ist es keins mehr, den Zustand behält das
Spiel für ein neues, das noch auf etwas wartet. FORAGER gibt seit der dritten Pflanze 300 statt 200 Münzen (Moritz,
30.12.2026).

- **Daten:** ein `AchievementData` pro Achievement in `Data/Achievements/`, mit ID, Titel, Beschreibung, Symbol, dem,
  was es zählt (`AchievementGoal`), Ziel, Fortschritt, Münzen und „später“. Beschreibung und Fortschritt sind seit
  v1.6.0 Schlüssel in den Dateien der Sprachen, `{0}` in der Beschreibung ist das Ziel (`Fly {0} m in one run`), der
  Fortschritt nennt die Einheit (`achievements.progressInMeters`). Der `AchievementCatalog` daneben hat sie in der
  Reihenfolge des Screens. Die ID ist der Schlüssel im Spielstand (siehe `save-data.md`). HOARDER, die vier der
  Collectibles und SPACE ACHIEVER brauchen alles, was es gibt (Schiffe, Stücke ihrer Art, andere Achievements), ihr Ziel
  im Asset bleibt 0.
- **Regeln** in der einfachen Klasse `AchievementProgress`: Fortschritt, Ziel, Zustand (`AchievementState`: unterwegs,
  abholbar, abgeholt, später), Freischalten und Anteil, geprüft von `AchievementProgressTests`. Zählen, freischalten und
  auszahlen tut der `AchievementTracker` unter `Systems` (siehe `game-state.md`): beim Start jedes Runs, bei jeder
  Münze, bei jedem Fund (seit v1.8.0, `CollectibleSpawner.Found`), während des Flugs, sobald der Run den längsten bisher
  überholt (in `LateUpdate`, bei kürzeren Runs tut er dort nichts), beim Crash, beim Schließen des Hangars (dort kauft
  man das letzte Schiff) und beim Laden der Szene (für einen Spielstand, der schon etwas erreicht hat). Was mitten im
  Run freischaltet, speichert er gleich, das kommt pro Achievement einmal vor (nach einem Fund speichert der
  `CollectibleSpawner`). SPACE ACHIEVER schaltet im selben Aufruf frei wie das letzte der anderen. Was neu
  freigeschaltet ist, meldet `AchievementTracker.Unlocked`, mit den gerade freigeschalteten. Hauptmenü und Spielanzeige
  hören darauf, denn sie gehen beim Wechsel des Zustands an, vor dem Ereignis des `GameManager`, das das Freischalten
  auslöst. Der Todesbildschirm hört seit v1.7.0 nicht mehr mit: Er kommt 0,6 s nach dem Crash, da ist alles gezählt.
- **Kopf:** der der Settings, der lange Titel wie im Mockup in 20 statt 24. Rechts zeigt ein Ring den Anteil der
  freigeschalteten an allen 12, abgeholt oder nicht (im Mockup 3 von 6 als 50 %), abgerundet, 100 % heißt also alle
  (`Achievements/SafeArea/Progress`): das Bild `ProgressRing` (4 Pixel pro Einheit) in 16 % Weiß und darüber dasselbe in
  Grün, radial gefüllt im Uhrzeigersinn von oben (`Image.Type.Filled`). Die Füllung endet gerade, zwei kleine `Plate`
  geben ihr die runden Enden des Mockups, die zweite sitzt am Ende der Füllung. Ohne Freigeschaltetes sind beide aus.
  Das alles setzt seit v1.8.0 die Komponente `ProgressRing`, auch für die Collectibles. Die Zahl darin ist seitdem 12
  statt 14 groß: „100 %“ mit seinem Leerzeichen lief auf Deutsch in den Ring (47,6 breit, innen sind 45 frei).
- **Liste:** `Achievements/SafeArea/Scroll` wie die Liste der Settings, eine senkrechte `ScrollRect` auf „Clamped“ mit
  `RectMask2D`, 114 unter der Safe Area bis an ihren unteren Rand, nach dem letzten Eintrag 24 Luft. Mit 12 Einträgen
  lässt sie sich auf jedem Display ziehen, beim Öffnen steht sie oben.
- **Einträge:** einer pro Achievement in der Szene, sein `AchievementEntry` verweist auf sein `AchievementData` und
  zeigt es in seinem Zustand, in dessen Farben (`AchievementLook`, die vier hält der Screen): unterwegs mit der
  Belohnung rechts und darunter der Leiste mit dem Stand (nicht bei einem Ziel von 1), abholbar in Bernstein mit dem
  grünen CLAIM-Button darunter, abgeholt mit grünem Symbol und Haken, später ausgegraut mit „SOON“ an der Ecke wie auf
  den Kacheln der Collectibles. Beim Öffnen sortiert der Screen sie: abholbar, unterwegs, später, abgeholt, in jedem
  Zustand in der Reihenfolge des Katalogs. CLAIM zahlt aus, speichert sofort und klingt wie eine Münze. Der Eintrag
  zeigt dann den Haken an seinem Platz, so springt die Liste nicht unter dem Finger. Grund und Rahmen liegen als
  `Background` und `Border` außerhalb des Layouts wie in den Settings (siehe „Maße aus den Mockups“ in `ui-layout.md`).
- **Titelzeile:** rechts ein Kasten `Side`, so breit wie die Belohnung, darin Belohnung oder Haken. So hat der Titel in
  jedem Zustand denselben Platz, auch in `LayoutTests`, das alles auf einmal einschaltet. Die Titel sind 12,5 statt 15
  groß, ihr Buchstabenabstand im selben Verhältnis (Moritz, 19.11.2026: „wenn die titel zu lang sind, dann machen wir
  die font größe eben etwas einheitlich kleiner“). Bei 15 passten LIFTOFF! WE HAVE A LIFTOFF! und IT’S WORKING! IT’S
  WORKING! nicht, am knappsten ist jetzt IT’S WORKING mit 228 von 230 Einheiten. Der Apostroph ist der typografische,
  alle drei Schriften haben ihn.
- **Szene und Daten zeigen dasselbe:** Der Eintrag nimmt Titel, Beschreibung, Symbol und Belohnung beim Öffnen aus
  seinem `AchievementData`, die Beschreibung in der Sprache der UI. Die Szene hält dieselben Texte, damit `LayoutTests`
  misst, was das Spiel zeigt, `SceneTests` prüft, dass sie übereinstimmen.
- **Ein neues Achievement:** ein `AchievementData` anlegen und in den Katalog eintragen, im Screen einen Eintrag
  duplizieren, ihm das neue `AchievementData` geben und Titel, Beschreibung, Symbol und Belohnung (auch die im
  CLAIM-Button, ab 1000 mit Trennern wie „+1,000“) angleichen, den Kasten `Side` so breit wie die Belohnung. Seine
  Beschreibung bekommt einen Text in jeder Sprache. Zählt es etwas Neues, bekommt `AchievementGoal` einen Wert am Ende
  (die Assets speichern seine Nummer) und `AchievementProgress.GetProgress` einen Fall. Ist sein Titel zu lang, meldet
  es `LayoutTests`.
- **Medaille:** die Zahl der abholbaren Belohnungen an ihrer Ecke wie im Mockup, Bernstein mit einem Ring von 3 in der
  Farbe des Grunds, Exo 2 Bold 14, 8 über die Ecke hinaus, ohne etwas zum Abholen aus
  (`MainMenu/SafeArea/Bottom/AchievementsButton/RewardsBadge`).
- **Im Run** (Wunsch Moritz, 19.11.2026: ein Popup „ähnlich wie highscore anzeige alle paar hundert“): Was der Run
  freischaltet, zeigt die Spielanzeige 2,5 s lang 14 Einheiten unter der Leiste zum Highscore, wie die Spalte der
  Einblendungen in Version 6 (`GameMenu/SafeArea/AchievementPopup`). Der Platz ist fest, so springt nichts, wenn beide
  zugleich kommen. Rahmen, Grund und Leuchten sind die der Leiste, Medaille, „ACHIEVEMENT UNLOCKED“, Titel und Belohnung
  die der Karte des Todesbildschirms, in Bernstein und Weiß. Es ist 330 statt 300 breit wie die Leiste, sonst stieße
  „+1000“ ans Label. Seit v1.5.5 fällt es herein und steigt wieder hinaus wie die Leiste (siehe „Einblendungen im Run“
  in `ui.md`). Mehrere kommen nacheinander, seit v1.8.0 auch mit einem Fund, der denselben Platz hat
  (`collectibles.md`), in der Pause steht die Zeit. Beim Start des Runs kommen LIFTOFF, IT’S WORKING und IT’S JUST AN
  EMPTY CUP, mitten im Run FLY AWAY, MONEY, MONEY, MONEY und die der Collectibles. Was erst der Crash freischaltet
  (ANOTHER HAPPY LANDING), zeigt nur die Karte: Die Spielanzeige steht dann zwar noch, nimmt aber nur an, was im Zustand
  `Run` freischaltet, nach einem Revive kommt es also nicht noch einmal. Dazu klingt `AchievementUnlocked` aus der
  `AudioBank`, seit v1.7.0 ein eigener Sound (siehe `audio.md`). Ob jedes Achievement hineinpasst, prüft `LayoutTests`.
- **Todesbildschirm:** die Karte „ACHIEVEMENT UNLOCKED“ des Mockups unter den Kacheln
  (`DeathMenu/SafeArea/Top/UnlockedCard`), sobald der Run etwas freigeschaltet hat, auch vor einem Revive: das erste mit
  seiner Belohnung, mehr als eins zählt das Label als „· +1“. Ihr Titel ist 13,5 statt 16. `Top` reicht dafür bis 466
  unter die Safe Area. Auf 16:9 bleiben bis REVIVE 24 Einheiten, auf dem Tablet mit Balken 12. Dass die Karte auf allen
  zehn Displays über REVIVE bleibt und jedes Achievement auf sie passt, prüft `LayoutTests`. Seit v1.5.5 fällt sie kurz
  nach dem Screen herein wie die Einblendungen im Run, 0,4 s nach ihm, „NEW HIGHSCORE“ schon nach 0,25 s (`DropEffect`
  mit Wartezeit, Moritz: „find ich gut, setz es um“), jedes Mal, wenn der Screen kommt, auch nach einem Revive. Hat der
  Run nichts freigeschaltet, steht dort seit v1.8.0, was er gefunden hat (`collectibles.md`).
- **Gemessen** im Editor in v1.5.3: Draw Calls nur des UI im Screen 6 wie in v1.5.2, auf dem Todesbildschirm mit Karte
  3, im Hauptmenü mit Zahl an der Medaille 5 statt 3 (Exo 2 ist dort eine Schrift mehr, und die Zahl liegt zwischen
  Bildern), im Run mit dem Popup 5 statt 4, mit Leiste und Popup 7 wie mit der Leiste allein. Der Canvas baut nicht neu,
  solange die Liste steht (gemessen in v1.5.2, der Screen hat kein `Update`, er ändert sich nur beim Öffnen, beim Ziehen
  und beim Abholen).
