---
paths:
  - "Space-Escaper/Assets/**/Collectibles/**"
  - "Space-Escaper/Assets/Shaders/CardWindow.shader"
  - "Space-Escaper/Assets/Shaders/CardFoil.shader"
  - "Space-Escaper/Assets/Shaders/Glass.shader"
  - "Space-Escaper/Assets/Scripts/UI/Collectible*.cs"
  - "Space-Escaper/Assets/UI/CollectiblesAtlas.spriteatlasv2"
---

# Collectibles

## Im Run

Seit v1.8.0 treibt ab und zu statt einer Münze ein Fundstück auf der Strecke, zwischen drei Trümmern des Schiffs, das es
verloren hat. Fliegt das Schiff hindurch, ist es gefunden: Es klingt, das Handy vibriert, eine Einblendung zeigt, was es
ist, und die Achievements zählen es. Im Menü bekommt seine Kachel dann sein Bild, und ein Tipp darauf öffnet seine
Seite.

- **Wer was tut:** `CollectibleSpawner` unter `Systems` hört auf `TileManager.TileSpawned` und setzt das Stück auf den
  neuen Abschnitt. `CollectibleSchedule` sind die Regeln dafür, eine einfache Klasse, die Tests ohne Szene prüfen.
  `Collectible` ist das Stück auf der Strecke. Zu jedem Stück gibt es ein `CollectibleData` (ID, Name, Art, Symbol der
  Art, Modell, Bild der Kachel, Texte der Seite) in `Data/Collectibles/`. Der `CollectibleCatalog` daneben listet alle
  nach Art und zählt sie, je Art und zusammen, auch die gefundenen und die neuen eines Spielstands. Die ID steht im
  Spielstand (`save-data.md`).
- **Wie oft:** Es zählen die geflogenen Meter über alle Runs hinweg, wer weiter kommt, findet also schneller etwas. Bis
  zum ersten sind es im Mittel 1.000 m und mit jedem Fund 80 m mehr, jeweils zwischen der Hälfte und dem
  Anderthalbfachen. Ziel sind im Schnitt 30 bis 50 Runs für alle, am Anfang öfter (Moritz, 29.12.2026). Durchgerechnet
  mit den echten Abschnitten und drei von vier eingesammelt:

  | Ø-Run | das erste nach | alle elf nach |
  |---|---|---|
  | 30 s | 4 Runs | 76 Runs |
  | 45 s | 3 Runs | 50 Runs |
  | 60 s | 2 Runs | 37 Runs |
  | 90 s | 2 Runs | 23 Runs |

  Beide Zahlen stehen am `CollectibleSpawner` im Inspector. `track_scene.cs` setzt sie. Bei elf Stücken waren es 200 m
  pro Fund, die 80 sind für 15 (31.12.2026, aus der Tabelle für elf umgerechnet, nicht neu simuliert).
- **Welches:** eins, das noch fehlt, jedes gleich wahrscheinlich. Sind alle gefunden, kommt keins mehr. Es ist immer nur
  eins auf der Strecke.
- **Wo:** an der Stelle einer Münze, so ist es immer erreichbar, und an den Abschnitten ändert sich nichts. Nicht jede
  taugt (`CollectibleSpawner.FindPlaces`): Sie liegt genau auf einer Spur, denn zwischen zweien nähme das Schiff es im
  Vorbeiflug mit, und nicht in einem Ring, Tor oder Tunnel, dort verdeckt der Fels die Hälfte. 29 der 31 Abschnitte
  haben so eine, der nächste Fels ist überall mindestens 1,69 Einheiten weg (`ChunkTests`). Hat ein Abschnitt keine,
  kommt das Stück auf dem nächsten.
- **Es hängt am Abschnitt** wie die Münze, rückt also mit der Welt zurück und verschwindet mit ihm. Der Spielstand zählt
  Meter und merkt sich keinen Ort.
- **Verpasst** ist es 5 Einheiten hinter dem Schiff. Dann wird der Weg zum nächsten gezogen, und es kommt irgendwann
  wieder. Ein Crash davor nimmt nichts weg: Die übrigen Meter bleiben im Spielstand, der Revive oder der nächste Run
  bringt das Stück.
- **Gefunden** ist es sofort, auch wenn der Run mit „Exit“ endet. Der `CollectibleSpawner` trägt es in den Spielstand
  ein, löst `Found` aus und speichert erst dann (im Editor rund 1 ms), also mit allem, was der Fund freischaltet. Auf
  `Found` hören der `AchievementTracker` und die Spielanzeige. `FoundThisRun` hält für den Todesbildschirm, was der Run
  gefunden hat, auch vor einem Revive.
- **Einblendung** (Moritz, 30.12.2026: „ne kleine anzeige ingame, das man es eingesammelt hat“):
  `GameMenu/SafeArea/CollectiblePopup`, gebaut wie die der Achievements und am selben Platz, 2,5 s lang: das Symbol der
  Art, „NEW COLLECTIBLE“, der Name und rechts statt der Belohnung, wie viele es jetzt sind („1 / 11“). Beide kommen
  nacheinander, ein Fund vor den Achievements, die er freischaltet (`GameMenuScreen.ShowFindsAndAchievements`).
- **Todesbildschirm** (Moritz, 30.12.2026: „man könnte schon hier das igwie einblenden wenn sonst nichts da steh“):
  `DeathMenu/SafeArea/Top/FoundCard` zeigt dasselbe an der Stelle der Karte der Achievements, aber nur, wenn der Run
  keins freigeschaltet hat. Dort wartet noch eine Belohnung, und den Fund hat der Run schon gezeigt. Mehr als einen
  zählt das Label als „· +1“.
- **Sound und Vibration** löst `Collectible` im Frame des Einsammelns aus: `CollectibleFound` aus der `AudioBank`
  (`audio.md`) und einen festeren Klick als bei der Münze (`vibration.md`).
- **Achievements:** BOOKWORM, CARTOGRAPHER und FORAGER brauchen alle Logbücher, Karten oder Pflanzen des Katalogs,
  COLLECTOR alle Stücke. Kommt eins dazu, wächst das Ziel mit (`achievements.md`).
- **Eigener Zufall** (`System.Random`): Mit dem `Random` von Unity bekämen Runs mit festem Zufall, also die Tests und
  jeder Vergleich, plötzlich andere Abschnitte.
- **`Collectible.prefab`** hat eine Kugel als Trigger, so groß wie die der Münze, und ist um 12° gekippt. Darin dreht
  sich `Model` mit 40°/s (`Spinner`), darunter kommt das Modell des Stücks. Eingesammelt schrumpft es wie die Münze in
  0,1 s weg.
- **Trümmer** (Moritz, 31.12.2026: „mach mit den drei teilen außen rum, aber die sammelt man nciht ein, die fliegen
  praktsich am schiff vorbei“): Um jedes Stück treiben drei abgerissene Teile. Sie haben keinen Collider und liegen so
  weit über oder unter der Bahn, dass das Schiff auf jeder Spur an ihnen vorbeifliegt. Beim Einsammeln hängt
  `Collectible` sie an die Strecke um: Sie schrumpfen nicht mit und verschwinden erst mit ihrem Abschnitt.
  - **Jedes Mal etwas anders** (Moritz: „vllt minimal anders aussehen, damit die nicht immer gleih sind“):
    `CollectibleDebris` kennt drei Wracks, weiß mit Rot, creme mit Petrol und grau mit Orange. Jedes hat ein großes
    Stück Rumpf, ein zweites Teil (Finne, Triebwerksring oder Strebe) und einen Splitter. Jedes Stück auf der Strecke
    bringt das nächste Wrack. Wo die Teile liegen, wie sie stehen, wie groß sie sind (± 10 %) und wie sie sich drehen,
    ist jedes Mal ausgelost.
  - **Ihren Platz suchen sie selbst,** denn an jeder fünften Stelle ist auf einer Seite Fels. Jedes Teil bekommt seine
    eigene Ecke um das Stück, solange dort Platz ist, und probiert je Ecke zehn Orte, im Schnitt sind es zusammen rund
    fünf. Frei heißt: mindestens 0,7 Einheiten plus eigene Größe über oder unter der Bahn (der FREETER, das höchste
    Schiff, reicht 0,64 hoch), außerhalb der Kugel, in der sich das Stück dreht, und außerhalb der Boxen um die Felsen.
    Findet ein Teil keinen, fehlt es, das ist bei 2 bis 3 von 100 Funden so.
  - **Ihre bemalte Seite schaut zur Kamera:** Sie stehen höchstens 25° schräg und drehen sich fast nur um die Achse der
    Strecke. Taumeln sie frei, sieht man im Vorbeiflug oft nur eine Kante.
  - **Wer an den Zahlen dreht** (Konstanten in `CollectibleDebris`), lässt danach `CollectibleDebrisTests` laufen. Er
    setzt sie an jede Stelle jedes Abschnitts und prüft mit den echten Schiffen, Felsen und Stücken, dass nichts etwas
    anderes berührt, während sich alles dreht. Fliegt das Schiff irgendwann auch nach oben und unten (Idee für v1.9.0),
    liegen sie ihm im Weg.
- **Classic Mode:** Dort kommt keins, und die Meter zählen nicht. Der `CollectibleSpawner` schaltet sich aus, also gibt
  es dort auch keine Einblendung und keinen Sound.
- **Was es kostet** (im Editor gemessen): Ein Stück samt Trümmern auf die Strecke zu setzen dauert 0,3 bis 0,6 ms, und
  das nur alle paar Runs. Die Meshes der ersten elf Modelle bleiben über den Katalog im Speicher, zusammen 7,4 MB, die
  der Trümmer brauchen 0,4 MB. Was ein Stück im Bild kostet, steht unten. Seine Trümmer kosten drei Draw Calls, keinen
  SetPass und 670 bis 1.060 Dreiecke, die Einblendung einen Draw Call, solange sie steht, die Karte auf dem
  Todesbildschirm keinen.
- **Ausprobieren:** „Space Escaper > Spawn Collectible“ setzt im Play Mode sofort eins vor das Schiff (`tests.md`).

## Übersicht

**Der Screen COLLECTIBLES** (seit v1.5.2, bis v1.8.0 nur mit Platzhaltern, Layout aus Version 6 der Mockups) öffnet über
das Paket neben LAUNCH im Hauptmenü, „Zurück“ zeigt den Screen des Zustands, also das Hauptmenü.

- **Kopf:** der der Achievements. Der Ring zeigt den Anteil der gefundenen an allen, abgerundet, 100 % heißt also alle.
  Beide Screens nutzen dafür dieselbe Komponente, `ProgressRing`.
- **Abschnitte:** LOGBOOKS, PLANETARY DATA CARDS (auf Deutsch PLANETEN-DATENKARTEN) und PLANTS untereinander, die Karten
  über den Pflanzen (Moritz, 19.11.2026). Jeder hat das Symbol seiner Art, eine Zahl wie „1 / 5“ und eine Reihe Kacheln.
  Wie viele es gibt, sagt der Katalog.
- **Kacheln** (`CollectibleTile`): eine pro Stück in der Szene, in der Reihenfolge des Katalogs und benannt wie das
  `CollectibleData`, auf das sie verweist. In jeder Reihe kommen die Planeten in derselben Reihenfolge, erst Nakyu, dann
  Sirato V, Wanybou, Valen-Ketu und Batu-Shan. Vor dem Fund zeigt sie ein Schloss ohne Namen und nimmt keine Tipps an,
  danach das Bild des Stücks und „NEW“ in Bernstein, bis seine Seite einmal offen war.
- **Größe:** Jede Reihe ist gleich breit, `page_scene.cs` rechnet daraus die Kacheln. Mit fünf pro Reihe sind Logbücher
  70 × 70, Karten und Pflanzen 70 × 95 (bei vieren waren es 93 × 126). Alles zusammen ist 431 hoch und passt auf jedes
  Display, eine Liste zum Scrollen braucht es nicht.
- **Am Paket im Hauptmenü** steht die Zahl der neuen, wie an der Medaille die der Belohnungen
  (`MainMenu/SafeArea/Bottom/CollectiblesButton/NewBadge`). Ohne neue ist sie aus.
- **Die Bilder der Kacheln** (`…Tile.png` in `UI/Images/2026/`) sind aus den Prefabs gerendert, mit durchsichtigem
  Grund, auch hinter dem Glas, 325 Pixel hoch, die der Logbücher 176. Sie liegen in einem eigenen Atlas,
  `UI/CollectiblesAtlas` (1024 × 1024 in ETC2, 1 MiB): Der `UIAtlas` ist zu 83 % voll, mit ihnen hätte er sich
  verdoppelt. Ändert sich ein Modell, braucht seine Kachel ein neues Bild (siehe „Neu bauen“).

## Seite eines Stücks

Ein Tipp auf ein gefundenes Stück öffnet seine Seite (Entscheidung von Moritz, 29.12.2026): oben das Stück selbst, groß
vor den Sternen, unten sein Name und etwas Lore. Sie ist ein eigener Screen, `UI/CollectiblePage` mit
`CollectiblePageScreen`. Weil dabei die Kamera wechselt, geht es wie beim Hangar hinter der Blende hin und zurück.

- **Das Stück steht nicht im UI,** sondern vor einer eigenen Kamera (`Cameras/CollectibleCamera` mit `CollectibleView`),
  500 Einheiten über der Welt. Sie zeichnet nur das Stück und den Himmel, die Hauptkamera ist so lange aus. Wo es steht
  und wie groß es ist, rechnet `PlaceInFrame` in jedem Frame aus dem Rahmen der Seite (`SafeArea/Frame`), so passt es
  auf jedes Display, auch wenn sich ein Klapphandy öffnet.
- **Drehen und Heranholen** (Moritz, 31.12.2026: „wenn man drauf tippt das drehen und ranzoomen leicht. aber automatisch
  drehen ganz langsam nur“): Von allein dreht es sich mit 8°/s, eine Runde dauert 45 s (`Turn Speed` im Inspector). Ein
  Finger dreht es und kippt es bis 80° nach oben und unten, zwei holen es bis 1,6-mal so nah heran, im Editor das
  Mausrad. Unter einem Finger steht es still, danach dreht es mit dessen Schwung weiter und beruhigt sich. Die Finger
  nimmt `CollectibleTouch` auf einer unsichtbaren Fläche über den ganzen Screen an, hinter Text und Zurück-Button.
- **Die Kamera schaut 16° nach links:** So steht kein Planet hinter dem Stück, die Sonne trifft seine Vorderseite, und
  der blaue Schein liegt unten rechts.
- **Das Feld unten** sieht aus wie das Sheet der Pause, 20 % der Höhe + 190 Einheiten hoch (350 auf 16:9, 390 auf 20:9).
  Darin stehen Symbol und Art, der Name (KORYLU-TRACCULENTIS passt gerade so in eine Zeile) und der Text, der scrollt,
  wenn er länger ist. Karten und Pflanzen passen ohne Scrollen, nur auf 16:9 ist die KORYLU-TRACCULENTIS anderthalb
  Zeilen zu lang, und die Karten von SIRATO V und VALEN-KETU und die RAMBUCHI sind es um fünf Einheiten, die deutsche
  Karte von BATU-SHAN um 28 (gemessen 01.01.2027). Ein Logbuch scrollt immer.
- **Der Zurück-Button hat hier eine dunkle Füllung** (`#202025`, Deckkraft 0,85, `Is Over World`), auf den anderen
  Screens ist sie weiß und fast durchsichtig. Holt man eine Pflanze heran, liegt ihre helle Box dahinter, und der weiße
  Pfeil hob sich dort nur noch 2:1 ab, jetzt mindestens 6:1. Vor den Sternen sieht er aus wie die anderen.
- **Texte:** Jedes `CollectibleData` hat Einträge (`CollectibleEntry`), jeder mit dem Schlüssel seines Texts und, wenn
  er eine hat, seiner Überschrift. Beides steht in den Dateien der Sprachen unter `collectibles.`, der Name ist in jeder
  Sprache gleich. Die Seite hat so viele Felder (`Entry1` …) wie der längste Text Einträge.
  - **Logbücher** sind Teaser für die Story ihres Planeten, halb Tagebuch, halb Bordbuch, ohne Tage (Moritz, 31.12.2026:
    „einfach nur random einträge“, „nicht zu viele details. viel mit dem beschädigten und fehldenden sachen spielen und
    details zu stories immer recht wage und offen halten“). Oben steht, wem es gehört und wie viel davon noch lesbar
    ist, dann kommen mindestens drei Einträge mit Nummer und Stichwort („EINTRAG 44 | ÜBERFALL“). Jeder beginnt mit
    einer knappen Zeile wie aus einem Bordbuch.
  - **Beschädigtes** steht in `<style=Damaged>` (siehe „Ein Stück Text mit eigenem Aussehen“ in
    `texts-and-languages.md`), in Hellviolett, ganze Zeilen in eckigen Klammern. Es passt zum Schaden des Buchs: Bei Dan
    Bao spinnt der Speicher, dort fehlen Buchstaben als `#`, oder es stehen Codes da wie `4B 1F ## 0x7E ??`. Bei
    Oniponia Ederta ist er ausgetrocknet, dort sind sie weggebröselt, je einer ein `·`. Bei Lios Raba hat ein Laser
    Löcher hineingebrannt, das sind leere Klammern mit geschützten Leerzeichen (U+00A0) darin und davor, sonst bräche
    die Zeile in einem Loch um. Bei Ogana Rokolde sind Wörter am Ende verkohlt, dort steht `~~~`. Nur ab und zu, sonst
    wirkt es wie ein Fehler im Spiel.
  - **Karten und Pflanzen** berichten nüchtern und ohne Witze (Moritz: „nüchtern berichtend, einfach so besonderheiten,
    was geht da so ab, was hat es damit auf sich“) und enden mit einer EINSCHÄTZUNG in ein, zwei kurzen Sätzen.
  - **Stand:** Geschrieben sind die Texte zu Wanybou (Dan Bao, Karte, Korylu-Tracculentis), Nakyu (Oniponia Ederta,
    Karte, Ampuloris), Sirato V (Lios Raba, Karte, Yucao), Valen-Ketu (Ogana Rokolde, Karte, Rambuchi) und Batu-Shan
    (Rayo Andiris, Karte, Nymphelia).
- **Angesehen** ist ein Stück, sobald seine Seite aufgeht. Das speichert sofort, „NEW“ und die Zahl am Paket folgen.
- **Beim Verlassen der Szene** geht die Kamera vor dem Screen, `OnDisable` fragt deshalb erst, ob es sie noch gibt.
- **Was es kostet,** im Editor für das ganze Bild gezählt (31.12.2026). Übersicht und Seite bauen ihren Canvas dabei nie
  neu, auch nicht, während sich das Stück dreht:

  | | Draw Calls | SetPass | Dreiecke |
  |---|---|---|---|
  | Hauptmenü | 17 | 16 | 92.200 |
  | Übersicht | 13 | 12 | 92.000 |
  | Seite eines Logbuchs | 9 | 9 | 5.900 bis 6.700, bei Oniponia Ederta 8.400, bei Rayo Andiris 8.200, bei Lios Raba 9.800, bei Ogana Rokolde 14.300 |
  | Seite einer Karte | 13 | 13 | 15.300 bis 20.900 |
  | Seite der Yucao, der größten Pflanze | 10 | 9 | 22.200 |

**Ein neues Stück** braucht Modell und Prefab, eine Zeile in `track_assets.cs` (Daten und Katalog), ein Bild für die
Kachel, Texte in jeder Sprache und eine Kachel in der Szene, die setzt `page_scene.cs`. `track_assets.cs` verlangt das
Bild schon, `tiles.sh` rendert aber nur, was im Katalog steht: also erst irgendein Bild unter dem neuen Namen als Sprite
ablegen, danach `tiles.sh`. Was fehlt, melden
`CollectibleCatalogTests`, `SceneTests` und `LayoutTests`.

## Modelle

**Alle 15 Modelle sind da** (v1.8.0, auf Wunsch von Moritz von Claude gebaut, 30. und 31.12.2026): fünf Planetary Data
Cards, jede mit ihrem Planeten, fünf Logbücher und fünf Pflanzen. Karten und Logbücher sind in der dritten Version
(Moritz: „ja ist gut. passt so“), nur der Planet Batu-Shan in der zweiten, die Yucao in der vierten („ja so ist gut“),
die Rambuchi in der dritten, die Nymphelia in der zweiten, Ampuloris und Korylu-Tracculentis in der ersten. Alles sind
Dinge aus zerstörten Schiffen, deshalb sind sie so gebaut, dass sie im All bestehen.

**Fertig werden sie Planet für Planet,** immer Karte, Pflanze und Logbuch zusammen (Moritz, 31.12.2026: „one by one für
jede kombination“). Alle drei haben die Farbe des Planeten. Alle fünf Planeten sind fertig, als letzter Batu-Shan
(01.01.2027: „passen so erstmal“, auch die Trümmer).

**Was zu einer Kategorie gehört, ist ungefähr gleich detailliert** (Moritz, 31.12.2026). `Vergleich.jpg` zeigt dafür
alle 15 nebeneinander.

- **Vorlagen** sind die Zeichnungen von Moritz aus den Jahren 2020 und 2021 und Bilder echter Pflanzen, alle in
  `Recordings/Collectibles/Vorlagen/`. Die Modelle erinnern daran, müssen aber nicht 1:1 so aussehen (Moritz,
  30.12.2026). Seine Texte dazu liegen in `xcollectibles sachen/` im Repo-Root. Beide Ordner sind privat und bleiben aus
  dem Repo, es ist öffentlich.
- **Planeten** (`Planets.fbx`: `Nakyu`, `SiratoV`, `Wanybou`, `ValenKetu`, `BatuShan`): Bei den ersten dreien ist die
  Seite, die man zuerst sieht, die Zeichnung, mit Land, Felsen, Quellen und Wolken an ihrem Platz. Die Rückseite ist
  neu. Das bedeuten die Farben darauf (Moritz, 30.12.2026):
  - **Nakyu:** braunes Land mit leichtem Rotstich, grüne Wälder, dunkelrote Seen, weiße Wolken. Woraus die Seen sind,
    bleibt offen, im Spiel sind sie „eine rötliche Flüssigkeit“, nicht Lava (Moritz, 31.12.2026).
  - **Sirato V:** giftgrüne Wolken, oranges Land mit Moos, dunkelgrüne Täler und Schluchten mit gelben Flüssen, auch
    hinten.
  - **Wanybou:** Wüste und Stein in kräftigem Orange, helle Wolken, viele mintgrüne Thermalquellen mit einem Rand wie
    aus Diamant.
  - **Valen-Ketu** (dritte Version, 31.12.2026) hat keine Zeichnung, nur Notizen: tropisch, viel Wasser, Karibik. Das
    Meer ist „ganz helles leichtes lachsrosa“ statt türkis, am Strand fast weiß mit einem Hauch davon, dafür sind die
    Wolken leicht türkis. Darin fünf große und viele kleine Inseln mit goldenen Stränden, Dschungel und Bergen aus
    lachsfarbenem Fels, davor Korallenriffe und fünf Atolle.
  - **Batu-Shan** (zweite Version, 31.12.2026) hat auch nur Notizen: tropischer Dschungel mit hohen Klippen wie Yuanyang
    und Zhangjiajie, in Rot, Lila, Jade und Weinrot. Durch den weinroten Dschungel läuft ein Netz aus jadegrünen
    Flüssen, mal breit, mal schmal, die zwei kleine Meere verbinden, eins vorn, eins hinten. Dazwischen liegen acht
    Gebirge aus lila Stein, gebaut wie die Berge von Valen-Ketu, 23 Felsen, die einzeln stehen, und vier Hügel mit
    Terrassen voller Wasser. Ein paar Gipfel und Felsen ragen über die leicht goldenen Wolken, darunter liegt etwas
    Nebel.
- **Alle haben dieselben Bausteine:** ruhige, glatte Flächen, darauf Land oder darin Becken mit niedriger Kante und
  feiner heller Randlinie, und nur kleine Flecken sind kantig und rau (Wald, Hochland, Kristall). An Sirato V war gut zu
  sehen, was dazwischen schiefgeht (Moritz, 30.12.2026): weiche Farbverläufe wirken „unscharf“, viele Grüntöne „sehr
  unruhig“, hohe Stufen wie „klare steinformationen“, ohne Kanten ist er „zu flach“. Er hat deshalb nur zwei Grün, eins
  für die Ebenen und ein klar dunkleres für die Schluchten, und die gehen tief hinunter.
- **Zu detailliert** wirkt ein Planet nicht durch seine Dreiecke, sondern durch dunkle Ränder und viele kleine Teile.
  Die erste Version von Batu-Shan hatte 65 gleich hohe Felssäulen rundum (Moritz: „Sieht bissl aus wie n virus“), die
  nächste war „im vergleich zu den anderen planeten sehr detailliert“. Ruhig wurde er mit Ufern, die kaum dunkler sind
  als der Dschungel, und mit weniger, dafür größeren Felsen, Wolken und Nebelbänken.
- **Die Wolken** sind bei allen gleich fein (Moritz: „mache eine mischung aus beiden detailgraden“) und leicht
  durchsichtig („bei allen noch leicht transparent“). Sie sind im Mesh das zweite Material, `CollectibleCloud`, auch auf
  `ANIMO/Ship`. `_Opacity` steht auf 0,65, zum Rand hin werden sie dünner. Gemischt wird linear, bei 0,8 sieht man davon
  noch nichts. Der Nebel von Batu-Shan ist dasselbe Material: Steht im Blau der Vertexfarbe eine 1, ist die Stelle
  überall so dünn wie eine Wolke nur am Rand.
- **Kleines ist auf Planeten nur angedeutet** (Moritz: „einzelne bäumge kann man halt eig nicht aus so einer ansicht auf
  einen planeten erkennen“): Wälder und Hochland sind raue Flächen in zwei, drei Tönen. Bäume, einzelne Steine und
  Kristalle gibt es nicht.
- **Karten** (`Cards.fbx`, je `Card…` und `Window…`): flache Datenkarten aus dem Lesegerät eines Schiffs (Moritz: „sci
  fi datacards … aber auch eine mischung aus so holographic cards also flach halt“), mit Kerbe, Goldkontakten und
  leuchtender Kante. Im Fenster schwebt der Planet als Hologramm, darunter stehen sein Name und sein System als Reihe.
  Sirato V ist der fünfte in seinem, das sagt der Name, die Plätze der anderen und die Zahl der Planeten sind
  ausgedacht. Beide Seiten sind gleich, beim Drehen liest man den Namen also zweimal. Der Planet ist ein eigenes Kind
  (`Planet`) und kann sich allein drehen.
- **So passt eine Kugel in die flache Karte:** `ANIMO/CardWindow` zeichnet Sterne und Ringe ins Fenster und merkt sich
  im Stencil (Bit 64), wo man es sieht. Nur dort zeichnet `ANIMO/Ship` den Planeten und seine Wolken (Materialien
  `CollectiblePlanet` und `CollectibleCloud`, `_WindowTest` auf „Equal“, bei allen anderen „Always“). Zuletzt legt
  `ANIMO/CardFoil` eine Folie darüber, die beim Drehen in den Farben des Regenbogens schimmert.
  - **Die Reihenfolge** macht die Queue: Karte 2000, Münzen 2001, Fenster 2002, Planet 2003, seine Wolken 2004, Folie
    und Schein durchsichtig. Vor den Münzen darf das Fenster nicht kommen, sonst schimmert die Folie über einer Münze,
    die davor schwebt.
  - **Ein größerer Planet** braucht am Fenster ein größeres `_Behind` (0,75 bei einem Radius von 0,62). So weit schiebt
    es seine Tiefe hinter die Karte, sonst steckt der Planet darin.
  - **Zwei Karten hintereinander** kann das nicht, die Folie der hinteren schiene durch die vordere. Im Run gibt es
    immer nur ein Stück.
- **Logbücher** (`Logbooks.fbx`): halb Buch, halb Tablet (Moritz: „sci fi tablet mischung“), ein robustes Gerät aus
  einem Cockpit. Vorn ein großes Display mit Name und Kompass, hinten Kamera und Stern, an der Seite Tasten, leuchtende
  Seiten und der Verschluss, kein Papier.
  - **Wem sie gehören:** `Logbook3` Oniponia Ederta (Nakyu, blau), `1` Lios Raba (Sirato V, grün), `5` Dan Bao (Wanybou,
    orange), `2` Ogana Rokolde (Valen-Ketu, Licht in Koralle), `4` Rayo Andiris (Batu-Shan, Licht in Lila).
  - **Eigener Look, eigener Schaden** (Moritz, 31.12.2026): Beides passt zur Story des Buchs, der Look aber „nur
    wirklich dezent“. Form, Display und Aufteilung sind bei allen gleich, anders sind das Material und wenige Teile.
    Gebaut sind alle fünf.
  - **Dan Bao,** alter Westen („leder gläsern diamantig mäßig“): Sattelleder mit einer Naht am Rand, Riemen mit
    Messingnieten statt der Metallbänder, Ecken und Seiten wie die Diamanten an den Quellen von Wanybou. Sein Display
    ist kaputt wie das alte Handy von Moritz: ein schwarzer Fleck mit blauem und ausgefranstem lila Rand, ein heller
    Strich von oben und grün gewordenes Glas. Die Schichten des Schadens und die Nähte sind eigene Flächen, 0,001 bis
    0,002 über dem Glas und dem Leder.
  - **Oniponia Ederta,** Koralle: An den zwei freien Ecken wachsen Korallen um Deckel und Rücken, ausgebleicht (Moritz
    zu drei Tönen: „das ausgeblichene in der mitte sieht am besten aus“) und nach unten und zu den Spitzen hin fast
    weiß. Bänder, Rahmen und Verschluss schimmern wie Perlmutt, hinten sitzt statt des Sterns ein Seestern. Ihr Schaden
    ist „ausgetrocknet, bröckelig“: Der untere Teil des Displays ist gerissen wie der Grund eines Meers ohne Wasser,
    oben sind die Schollen noch blau, unten trocken und hell, manche sind schon zu Sand zerfallen. Feine Risse laufen
    hinauf ins heile Glas. Name und Kompass bleiben lesbar, auch in der Kachel.
  - **Lios Raba,** Solarpunk: An den zwei freien Ecken sitzen weiße, geschwungene Schalen mit kleinen Solarzellen
    (Moritz: „diese weiße modern solarpunk ecken oder so wie z.b die kristalle bei dem dan bao“, Blätter waren „a little
    too much“). Bänder, Rahmen, Seiten und Verschluss sind weiß, der Rücken trägt Solarzellen, und hinten liegen sie als
    Waben statt des Sterns. Sein Schaden sind drei Schüsse aus einem gelben Laser („gelbe laserschäden druchdrungen“):
    Sie gehen durch beide Deckel und alle Seiten, man schaut also wirklich hindurch, auch auf der Seite und in der
    Kachel. Der Rand glüht noch gelb, darum liegt Ruß. Was dabei hinter Deckeln und Seiten sichtbar wird, ist im Mesh
    wirklich da: die Wand jedes Lochs mit den verbrannten Seiten, sonst sähe man in ein leeres Buch.
  - **Ogana Rokolde,** Piratenschiff („so bissl hölzern looking“): Bretter um das ganze Buch, am Rücken wie die Dauben
    eines Fasses, darüber Bänder und Ecken aus Eisen mit goldenen Nägeln, ein goldener Rahmen um das Display und hinten
    ein Steuerrad. Ihr Schaden ist „so bissl angekokelt, verbrannt leicht so“: Unten rechts fehlt ein Stück der Ecke,
    dort und am oberen Ende des Rückens ist alles verkohlt, weiter außen braun, durch beide Deckel und die Seiten.
    Verkohlte Bretter sind geschrumpft und kürzer. Auf dem Display hat der Fleck einen versengten Rand. `burn` in
    `wood.py` schneidet dafür die Flächen entlang der Flecken und färbt sie um.
  - **Rayo Andiris,** Papyrus („so bissl asian papyrus oder so looking“): Deckel mit feinen Fasern, wie ein altes
    chinesisches Buch mit rotem Faden gebunden, Jade statt Metall, unten eine Ecke aus rotem Lack und hinten die Blüte
    der Nymphelia. Sein Schaden ist „so bissl zerfleddert mäßig, einige ecken abgebrochen, rausgerissen“: Oben rechts
    fehlt die Ecke von Deckeln und Seiten, an drei Rändern ein Stück, Fasern stehen heraus, und unten rechts ist der
    Film vom Display gerissen (`papyrus.py`).
- **Pflanzen** (`Ampuloris.fbx`, `KoryluTracculentis.fbx`, `Yucao.fbx`, `Rambuchi.fbx` und `Nymphelia.fbx`, je `…Plant`,
  `…Box` und `…Glass`): eine von jedem Planeten, alle in derselben Transportbox mit Griff, Lampe und vier leicht
  getönten Scheiben (Moritz: „so einer art rechteckigen sci fi transport box“), denn ohne Glas gingen sie im All ein.
  - **Licht und Verschlüsse der Box** haben die Farbe des Planeten, dieselbe wie seine Karte: Nakyu blau, Sirato V grün,
    Wanybou orange, Valen-Ketu Koralle, Batu-Shan lila (Moritz, 30.12.2026: „diese farben der kästen sollen die planeten
    bissl representen“).
  - **Der Boden** ist nur Beiwerk (Moritz: „nur so bissl wie wenn man halt die ausgegraben hätte und bissl drum herum
    mitgenommen einfach. mäßig“): Erde in drei Schichten, etwas Moos oder Sand und ein paar Steine. Im Blick steht die
    Pflanze, und alle drei sind gleich fein.
  - **Ampuloris** von Nakyu, eine Mischung aus Titanenwurz und der Kannenpflanze Nepenthes ampullaria: olive Urnen mit
    dunkelroten Flecken, zwei gezackten Leisten und einem Deckel, darauf ein gefältelter, innen weinroter Kragen und ein
    gelber Kolben. Die größte sitzt auf dem Stamm, sechs kleinere stehen darum im Moos, von zwei Blättern läuft eine
    Ranke zu ihrer Urne. Der Boden ist dunkler Schlamm mit einer Pfütze.
  - **Yucao** von Sirato V: von vorn die Zeichnung, Ast für Ast. Die Blätter sind flache Ellipsen mit den Rippen einer
    jungen Monstera (Moritz: „tellerförmig elliptischer“, davor waren sie „regenschirmmäßig“ und dann zu herzförmig).
    Die Früchte sind eine Mischung aus Drachenfrucht und der Zeichnung `Yucao Fruit.png`: Lila und Pink, die
    ineinanderlaufen („nicht so klare vertikale streifen“), mintgrüne Noppen und unten ein pinker Kranz. Die Samen der
    Zeichnung fehlen („erstmal egal“). Statt im grauen Topf der Zeichnung steht sie in oranger Erde mit Moos und einem
    Farn.
  - **Korylu-Tracculentis** von Wanybou, eine Mischung aus Sukkulenten und Trachyandra tortilis: eine Rosette aus dicken
    Blättern mit rötlichen Spitzen, daraus sechs Blätter, die sich in Schlangenlinien nach oben winden (unten rotbraun,
    dann grün, oben blaugrün), und ein Stiel mit hellrosa Blüten. Sie steht in orangem Sand mit ein paar der Diamanten
    von Wanybou. Wer eins der sechs Blätter ändert, sieht danach alle an: Ihre Zahlen hat eine Suche gefunden, damit
    keins durch ein anderes, den Stiel oder eine Blüte läuft.
  - **Rambuchi** von Valen-Ketu (dritte Version): eine Heliconia, ein großer Blütenstand vorn und ein kleiner versetzt
    daneben. Die spitzen Hochblätter gehen von Rot über Lila bis Blau und haben einen goldenen Rand. An jeder Spitze
    hängt eine kleine Frucht, rund wie eine Lychee mit den weichen Haaren einer Rambutan, gelb und grün. „Leicht
    kaktusartig“ ist das Material: dicke, wächserne Blätter mit Dornen, die Stiele blau bis lila und gerippt wie ein
    Säulenkaktus. Sie steht in goldenem Sand mit ein paar Stücken Koralle.
  - **Nymphelia** von Batu-Shan (zweite Version): eine Lilie auf Seerosenblättern, beide mit Punkten, laut ihrem Text
    bis zu 30 cm groß. Sechs große Blütenblätter in Gold-Weiß (Moritz) mit weinroten Schnörkeln, ihre Spitzen rollen
    sich zurück, innen sechs schmale wie bei einer Seerose, dunkelrote Staubbeutel, daneben eine Knospe. In ihrer Box
    ist Wasser statt Boden, darunter eine Schicht Schlamm, mit ein paar lila Steinen.
- **Trümmer** (`Debris.fbx`, neun Teile, benannt nach Teil und Wrack, etwa `DebrisHullRed`): dünne Platten im Lack der
  Schiffe, an zwei Rändern gezackt abgerissen, innen dunkel mit Spanten. Sie haben schon die Größe, die sie im Run
  haben, und ihre bemalte Seite zeigt schon im Mesh zur Kamera, sie brauchen also keine halbe Drehung wie die Stücke.
  `Debris.prefab` ist ein einzelnes Teil ohne Mesh, das kommt im Run dazu, mit dem Material `Collectible`.
- **Verlaufende Farben auf einer Fläche** gehen mit `ANIMO/Ship` nur, wenn jede Ecke ihr eigenes Feld von PixPal hat,
  der Shader mischt dazwischen. Benachbarte Felder dürfen dafür kaum verschieden hell sein, sonst entstehen helle
  Flecken.
- **Die Namen stehen im Mesh,** in Audiowide wie in der UI. In jeder Sprache heißen sie gleich, ein neuer Name braucht
  einen Neubau.
- **Prefabs** in `Prefabs/Collectibles/2026/`: nur, was man sieht, ohne Collider und Skript. Sie sind 1,35-mal so groß
  wie die Modelle, also rund 2 breit und 2,5 hoch (die Münze 1,3), kleiner erkennt man sie aus der Ferne schlecht. Die
  Vorderseite der Modelle zeigt in Blender nach -Y, im Prefab stehen sie umgedreht und schauen zur Kamera.
- **Materialien:** vier auf `ANIMO/Ship`, dem Shader der Schiffe (`ships.md`). `Collectible` nutzt sich ab wie ein
  Schiff (Karten, Bücher, Box, Trümmer), `CollectibleNature` hat keine Kratzer und mehr Licht im Schatten (die Pflanzen
  samt Boden und ein Planet ohne Karte), `CollectiblePlanet` ist dasselbe für den Planeten im Fenster und
  `CollectibleCloud` für seine Wolken. Den Dunst nimmt der Shader nicht, deshalb leuchten ihre Farben schon von weitem.
- **Der Schein** hinter Karten und Büchern ist der der Münze in Hellblau: `ANIMO/CoinGlow` auf dem Mesh `CoinGlow` aus
  `CoinEffects.fbx`. Wer dort etwas ändert, ändert beides. `CollectibleGlow` ist so dick wie die Bücher,
  `CollectibleCardGlow` so dünn wie die Karten, sonst hat er von der Kante gesehen ein dunkles Loch. Die Box leuchtet
  selbst.
- **Glas** zeichnet `ANIMO/Glass`, für flache Scheiben: Es legt nur Licht über das, was dahinter liegt, einen Hauch
  Farbe, am Rand mehr, Streifen, die beim Drehen über die Scheibe gleiten, und ein Blitzen in der Sonne. Gezeichnet wird
  nur die Seite zur Kamera.
- **Was sie kosten,** im Editor im Wechsel mit der Münze gezählt, an deren Stelle sie standen (30.12.2026): eine Karte 5
  bis 6 Draw Calls und 6 SetPass mehr, ein Buch 1 bis 3 und 2, eine Pflanze 2 bis 3 und 2. Dazu kommen bis zu 19.000
  Dreiecke zu den 140.000 des Bilds. Ein Planet hat samt Wolken 9.800 bis 14.500, eine Karte ohne ihn bis 3.100, ein
  Buch bis 2.900, das von Dan Bao 3.500, das von Oniponia Ederta 5.800, das von Rayo Andiris 5.400, das von Lios Raba
  6.700 und das von Ogana Rokolde 11.300, eine Pflanze samt Box 15.500 (Ampuloris), 15.900 (Korylu-Tracculentis), 14.700
  (Rambuchi), 12.200 (Nymphelia) und 18.700 (Yucao).
- **Neu bauen:** `bash Space-Escaper/Recordings/Collectibles/Scripts/build.sh` macht alles in unter einer Minute, mit
  `.blend`, Materialien und Prefabs, mit einem Namen dahinter nur dieses Stück (`… build.sh Yucao`). Die Bilder der
  Kacheln macht `tiles.sh` daneben, die Daten, `Collectible.prefab` und `Debris.prefab` samt den Wracks setzt
  `track_assets.cs`, die Objekte in der Szene `track_scene.cs`, `notice_scene.cs` und `page_scene.cs`. Die Seite steht
  in der Szene mit den Texten von Dan Bao, ändern die sich, zieht `scene_texts.cs` sie nach. Den Ordner ignoriert Git,
  darin liegen auch `Anleitung.md`, `Vergleich.jpg` mit allen 15 Stücken nebeneinander, von vorn, von hinten und mit
  ihren Dreiecken (`compare.sh`), `Drehung.webp` mit den Stücken in Bewegung, `Im-Run.jpg` mit drei Funden Bild für
  Bild, `Truemmer.jpg` und `Truemmer.webp` mit den drei Wracks, `Einblendung.jpg` mit dem, was ein Fund zeigt,
  `Seiten.jpg` mit Übersicht und Seiten, `Wanybou.jpg`, `Nakyu.jpg`, `SiratoV.jpg`, `ValenKetu.jpg` und `BatuShan.jpg`
  mit den drei Stücken von dort samt ihren Texten und in `v1/` bis `v4/` die früheren Versionen.
