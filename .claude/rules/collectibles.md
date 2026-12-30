---
paths:
  - "Space-Escaper/Assets/**/Collectibles/**"
  - "Space-Escaper/Assets/Shaders/CardWindow.shader"
  - "Space-Escaper/Assets/Shaders/CardFoil.shader"
  - "Space-Escaper/Assets/Shaders/Glass.shader"
  - "Space-Escaper/Assets/Scripts/UI/CollectiblesScreen.cs"
---

# Collectibles

## Screen

**Collectibles** (seit v1.5.2, Layout aus Version 6 der Mockups): geöffnet über das Paket neben LAUNCH im Hauptmenü,
„Zurück“ zeigt den Screen des Zustands, also das Hauptmenü. Die Collectibles selbst kommen erst mit v1.8.0 (Moritz,
19.11.2026: „keine actuals ... sonder nur so platzhalter aalso ausgegrautet boxen mit soon“), der Screen zeigt deshalb
nur ihre Plätze. Der Kopf ist der der Achievements, sein Ring leer, „0%“ ausgegraut. Darunter je Abschnitt (LOGBOOKS,
STAR-SYSTEM CARDS, PLANTS) Symbol, Name und „0 / 5“, „0 / 3“ oder „0 / 2“, ausgegraut wie alles, was später kommt. Die
Karten sind drei statt zwei wie im Mockup und stehen über den Plants statt darunter (Moritz, 19.11.2026). Je Abschnitt
folgt eine Reihe Kacheln, eine pro Collectible: wie die eines noch nicht gefundenen im Mockup, mit Schloss, aber ohne
„Not found“ darunter, und mit „SOON“ an der Ecke, wo das Mockup „NEW“ zeigt. Außer Zurück nimmt nichts Tipps an. Die
Abschnitte passen auf jedes Display, eine Liste zum Scrollen braucht es nicht. Gemessen im Editor: Draw Calls nur des UI
3, der Canvas baut nie neu.

**Was v1.8.0 daran ändert** (Moritz, 30.12.2026): Die Karten heißen „Planetary Data Cards“, eine zu jedem Planeten, und
es gibt drei Pflanzen, eine von jedem Planeten, zusammen also elf Stücke. Ein Tipp auf ein gefundenes öffnet eine Seite
mit seinem Namen, etwas Lore und dem Stück selbst, groß und zum Drehen.

## Modelle

**Alle elf Modelle sind da** (v1.8.0, auf Wunsch von Moritz von Claude gebaut, 30.12.2026): drei Planetary Data Cards,
jede mit ihrem Planeten, und fünf Logbücher, beide in der dritten Version (Moritz: „ja ist gut. passt so“), dazu drei
Pflanzen, die Yucao in der vierten („ja so ist gut“), Ampuloris und Korylu-Tracculentis in der ersten. Im Spiel kommen
sie noch nicht vor. Alles sind Dinge aus zerstörten Schiffen, deshalb sind sie so gebaut, dass sie im All bestehen.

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
- **Verlaufende Farben auf einer Fläche** gehen mit `ANIMO/Ship` nur, wenn jede Ecke ihr eigenes Feld von PixPal hat,
  der Shader mischt dazwischen. Benachbarte Felder dürfen dafür kaum verschieden hell sein, sonst entstehen helle
  Flecken.
- **Die Namen stehen im Mesh,** in Audiowide wie in der UI. In jeder Sprache heißen sie gleich, ein neuer Name braucht
  einen Neubau.
- **Prefabs** in `Prefabs/Collectibles/2026/`: nur, was man sieht, ohne Collider und Skript. Sie sind 1,35-mal so groß
  wie die Modelle, also rund 2 breit und 2,5 hoch (die Münze 1,3), kleiner erkennt man sie aus der Ferne schlecht. Die
  Vorderseite der Modelle zeigt in Blender nach -Y, im Prefab stehen sie umgedreht und schauen zur Kamera.
- **Materialien:** vier auf `ANIMO/Ship`, dem Shader der Schiffe (`ships.md`). `Collectible` nutzt sich ab wie ein
  Schiff (Karten, Bücher, Box), `CollectibleNature` hat keine Kratzer und mehr Licht im Schatten (die Pflanzen samt
  Boden und ein Planet ohne Karte), `CollectiblePlanet` ist dasselbe für den Planeten im Fenster und `CollectibleCloud`
  für seine Wolken. Den Dunst nimmt der Shader nicht, deshalb leuchten ihre Farben schon von weitem.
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
- **Nicht in einen Ring-Asteroiden setzen,** dort verdeckt der Rand sie zur Hälfte.
- **Neu bauen:** `bash Space-Escaper/Recordings/Collectibles/Scripts/build.sh` macht alles in rund 10 Sekunden, mit
  `.blend`, Materialien und Prefabs, mit einem Namen dahinter nur dieses Stück (`… build.sh Yucao`). Den Ordner
  ignoriert Git, darin liegen auch `Anleitung.md`, `Vergleich.jpg` mit den Zeichnungen, den Modellen und Bildern aus dem
  Run, `Drehung.webp` mit den Stücken in Bewegung und in `v1/` bis `v3/` die früheren Versionen.
