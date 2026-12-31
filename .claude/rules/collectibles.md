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
  zum ersten sind es im Mittel 1.000 m und mit jedem Fund 200 m mehr, jeweils zwischen der Hälfte und dem
  Anderthalbfachen. Ziel sind im Schnitt 30 bis 50 Runs für alle, am Anfang öfter (Moritz, 29.12.2026). Durchgerechnet
  mit den echten Abschnitten und drei von vier eingesammelt:

  | Ø-Run | das erste nach | alle elf nach |
  |---|---|---|
  | 30 s | 4 Runs | 72 Runs |
  | 45 s | 3 Runs | 47 Runs |
  | 60 s | 2 Runs | 35 Runs |
  | 90 s | 2 Runs | 22 Runs |

  Beide Zahlen stehen am `CollectibleSpawner` im Inspector.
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
  das nur alle paar Runs. Die Meshes der elf Modelle bleiben über den Katalog im Speicher, zusammen 6,8 MB, die der
  Trümmer brauchen 0,4 MB. Was ein Stück im Bild kostet, steht unten. Seine Trümmer kosten drei Draw Calls, keinen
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
  `CollectibleData`, auf das sie verweist. Vor dem Fund zeigt sie ein Schloss ohne Namen und nimmt keine Tipps an,
  danach das Bild des Stücks und „NEW“ in Bernstein, bis seine Seite einmal offen war.
- **Größe:** Logbücher sind 70 × 70, so passen fünf nebeneinander, Karten und Pflanzen 125 × 140, kleiner erkennt man
  auf ihnen nichts. Alles zusammen ist 522 hoch und passt auf jedes Display, eine Liste zum Scrollen braucht es nicht.
- **Am Paket im Hauptmenü** steht die Zahl der neuen, wie an der Medaille die der Belohnungen
  (`MainMenu/SafeArea/Bottom/CollectiblesButton/NewBadge`). Ohne neue ist sie aus.
- **Die Bilder der Kacheln** (`…Tile.png` in `UI/Images/2026/`) sind aus den Prefabs gerendert, mit durchsichtigem
  Grund, auch hinter dem Glas, 368 Pixel hoch, die der Logbücher 176. Sie liegen in einem eigenen Atlas,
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
  wenn er länger ist. Karten und Pflanzen passen auf jedem Display ohne Scrollen, ein Logbuch mit drei Einträgen nicht.
- **Der Zurück-Button hat hier eine dunkle Füllung** (`#202025`, Deckkraft 0,85, `Is Over World`), auf den anderen
  Screens ist sie weiß und fast durchsichtig. Holt man eine Pflanze heran, liegt ihre helle Box dahinter, und der weiße
  Pfeil hob sich dort nur noch 2:1 ab, jetzt mindestens 6:1. Vor den Sternen sieht er aus wie die anderen.
- **Texte:** Jedes `CollectibleData` hat Einträge (`CollectibleEntry`) mit dem Schlüssel ihres Texts, bei Logbüchern
  dazu dem Tag. Die Texte stehen in den Dateien der Sprachen unter `collectibles.`, der Name ist in jeder Sprache
  gleich. Die der Karten und Pflanzen sind ein Entwurf, alle fünf Logbücher zeigen denselben Beispieltext
  (`collectibles.logbookExample…`). An beidem arbeiten Moritz und Claude noch zusammen (Moritz, 31.12.2026).
- **Angesehen** ist ein Stück, sobald seine Seite aufgeht. Das speichert sofort, „NEW“ und die Zahl am Paket folgen.
- **Beim Verlassen der Szene** geht die Kamera vor dem Screen, `OnDisable` fragt deshalb erst, ob es sie noch gibt.
- **Was es kostet,** im Editor für das ganze Bild gezählt (31.12.2026). Übersicht und Seite bauen ihren Canvas dabei nie
  neu, auch nicht, während sich das Stück dreht:

  | | Draw Calls | SetPass | Dreiecke |
  |---|---|---|---|
  | Hauptmenü | 17 | 16 | 92.200 |
  | Übersicht | 16 | 14 | 92.600 |
  | Seite eines Logbuchs | 9 | 9 | 5.200 |
  | Seite einer Karte | 12 | 13 | 15.200 bis 20.400 |
  | Seite der Yucao, der größten Pflanze | 9 | 9 | 21.600 |

**Ein neues Stück** braucht Modell und Prefab, eine Zeile in `track_assets.cs` (Daten und Katalog), ein Bild für die
Kachel, Texte in jeder Sprache und eine Kachel in der Szene, die setzt `page_scene.cs`. Was fehlt, melden
`CollectibleCatalogTests`, `SceneTests` und `LayoutTests`.

## Modelle

**Alle elf Modelle sind da** (v1.8.0, auf Wunsch von Moritz von Claude gebaut, 30.12.2026): drei Planetary Data Cards,
jede mit ihrem Planeten, und fünf Logbücher, beide in der dritten Version (Moritz: „ja ist gut. passt so“), dazu drei
Pflanzen, die Yucao in der vierten („ja so ist gut“), Ampuloris und Korylu-Tracculentis in der ersten. Alles sind Dinge
aus zerstörten Schiffen, deshalb sind sie so gebaut, dass sie im All bestehen.

- **Vorlagen** sind die Zeichnungen und Texte von Moritz aus den Jahren 2020 und 2021 in `xcollectibles sachen/`. Der
  Ordner ist privat und bleibt aus dem Repo, es ist öffentlich. Die Modelle erinnern daran, müssen aber nicht 1:1 so
  aussehen (Moritz, 30.12.2026).
- **Planeten** (`Planets.fbx`: `Nakyu`, `SiratoV`, `Wanybou`): Die Seite, die man zuerst sieht, ist die Zeichnung, mit
  Land, Felsen, Quellen und Wolken an ihrem Platz. Die Rückseite ist neu. Das bedeuten die Farben darauf (Moritz,
  30.12.2026):
  - **Nakyu:** braunes Land mit leichtem Rotstich, grüne Wälder, dunkelrote Seen aus Lava, weiße Wolken.
  - **Sirato V:** giftgrüne Wolken, oranges Land mit Moos, dunkelgrüne Täler und Schluchten mit gelben Flüssen, auch
    hinten.
  - **Wanybou:** Wüste und Stein in kräftigem Orange, helle Wolken, viele mintgrüne Thermalquellen mit einem Rand wie
    aus Diamant.
- **Alle drei haben dieselben Bausteine:** ruhige, glatte Flächen, darauf Land oder darin Becken mit niedriger Kante und
  feiner heller Randlinie, und nur kleine Flecken sind kantig und rau (Wald, Hochland, Kristall). An Sirato V war gut zu
  sehen, was dazwischen schiefgeht (Moritz, 30.12.2026): weiche Farbverläufe wirken „unscharf“, viele Grüntöne „sehr
  unruhig“, hohe Stufen wie „klare steinformationen“, ohne Kanten ist er „zu flach“. Er hat deshalb nur zwei Grün, eins
  für die Ebenen und ein klar dunkleres für die Schluchten, und die gehen tief hinunter.
- **Die Wolken** sind bei allen dreien gleich fein (Moritz: „mache eine mischung aus beiden detailgraden“) und leicht
  durchsichtig („bei allen noch leicht transparent“). Sie sind im Mesh das zweite Material, `CollectibleCloud`, auch auf
  `ANIMO/Ship`. `_Opacity` steht auf 0,65, zum Rand hin werden sie dünner. Gemischt wird linear, bei 0,8 sieht man davon
  noch nichts.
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
  Seiten und der Verschluss, kein Papier. `Logbook1` gehört Lios Raba (blau), `2` Ogana Rokolde (orange), `3` Oniponia
  Ederta (lila). `4` (grün) und `5` (rot) haben noch keinen Verfasser, dort steht „LOGBOOK“.
- **Pflanzen** (`Ampuloris.fbx`, `KoryluTracculentis.fbx` und `Yucao.fbx`, je `…Plant`, `…Box` und `…Glass`): eine von
  jedem Planeten, alle in derselben Transportbox mit Griff, Lampe und vier leicht getönten Scheiben (Moritz: „so einer
  art rechteckigen sci fi transport box“), denn ohne Glas gingen sie im All ein.
  - **Licht und Verschlüsse der Box** haben die Farbe des Planeten, dieselbe wie seine Karte: Nakyu blau, Sirato V grün,
    Wanybou orange (Moritz, 30.12.2026: „diese farben der kästen sollen die planeten bissl representen“).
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
  Buch bis 2.900, eine Pflanze samt Box 15.500 (Ampuloris), 15.900 (Korylu-Tracculentis) und 18.700 (Yucao).
- **Neu bauen:** `bash Space-Escaper/Recordings/Collectibles/Scripts/build.sh` macht alles in rund 10 Sekunden, mit
  `.blend`, Materialien und Prefabs, mit einem Namen dahinter nur dieses Stück (`… build.sh Yucao`). Die Bilder der
  Kacheln macht `tiles.sh` daneben, die Daten, `Collectible.prefab` und `Debris.prefab` samt den Wracks setzt
  `track_assets.cs`, die Objekte in der Szene `track_scene.cs`, `notice_scene.cs` und `page_scene.cs`. Den Ordner
  ignoriert Git, darin liegen auch `Anleitung.md`, `Vergleich.jpg` mit den Zeichnungen, den Modellen und Bildern aus dem
  Run, `Drehung.webp` mit den Stücken in Bewegung, `Im-Run.jpg` mit drei Funden Bild für Bild, `Truemmer.jpg` und
  `Truemmer.webp` mit den drei Wracks, `Einblendung.jpg` mit dem, was ein Fund zeigt, `Seiten.jpg` mit Übersicht und
  Seiten und in `v1/` bis `v3/` die früheren Versionen.
