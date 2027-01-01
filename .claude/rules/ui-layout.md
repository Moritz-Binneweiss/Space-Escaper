---
paths:
  - "Space-Escaper/Assets/UI/**"
  - "Space-Escaper/Assets/Prefabs/UI/**"
  - "Space-Escaper/Assets/Scripts/UI/SafeArea.cs"
  - "Space-Escaper/Assets/Tests/EditMode/LayoutTests.cs"
  - "Space-Escaper/Assets/Tests/EditMode/SpriteAtlasTests.cs"
---

# UI: Layout, Look und Bilder

## Layout für alle Seitenverhältnisse

**Layout für alle Seitenverhältnisse** (seit v1.5.1): Der `CanvasScaler` steht auf „Expand“ mit Referenz 450 × 800. Das
UI ist damit nie schmaler als 450 und nie niedriger als 800 Einheiten: Handys, die schmaler sind als 16:9, bekommen mehr
Höhe (20:9: 450 × 1000), Tablets mehr Breite (4:3: 600 × 800). Bis v1.5.0 skalierte er nach der Höhe (Referenz 800 ×
800), das UI war immer 800 hoch und auf schmalen Handys nur noch 360 (20:9) bis 289 Einheiten breit (Außendisplay eines
Klapphandys). Auf dem Pixel 9 Pro waren „SETTINGS“ und „PAUSED“ deshalb links angeschnitten, im Hangar standen „EXIT“
und die Pfeile am Rand. Auf 16:9 sieht alles aus wie vorher (Bilder aller Screens in 1080 × 1920 verglichen), auf
schmaleren Handys ist das UI kleiner als bis v1.5.0, auf 20:9 um 20 %.

- **Jedes Element hängt an dem, wozu es gehört.** Was an einer Kante steht, liegt in der `SafeArea` seines Screens und
  hängt an seiner Ecke, oben 24 Einheiten unter ihr (seit Schritt 3a von v1.5.1): Highscore und Münzen oben links,
  Zahnrad und Pause oben rechts, Zurück oben links und die Titel oben mittig, LAUNCH, Hangar-Button, Kaufen und die
  Buttons des Todesbildschirms unten, das Sheet der Pause am unteren Rand. Die Abschnitte der Settings sowie Titel und
  Score des Todesbildschirms hängen oben. Was über der 3D-Welt liegt, hängt direkt am Screen, an einem Anker auf seiner
  Höhe relativ zum Bildschirm: das Logo über dem Raumhafen, Skins und Pfeile im Hangar. Die Kameras halten ihr
  senkrechtes Sichtfeld (75° und 60°), die Welt wächst also mit der Bildhöhe, und diese Elemente bleiben über derselben
  Stelle. Die Skins liegen dafür bei y = 0 in ihren Familien, ihr Container hängt auf ihrer Höhe.
- **Safe Area:** Das Spiel zeichnet bis unter das Kameraloch („Render outside safe area“ in den Player Settings), das
  bleibt so. Die Komponente `SafeArea` zieht das gleichnamige Kind jedes Screens auf `Screen.safeArea`: beim Einschalten
  und, solange der Screen gezeigt wird, sobald sich Safe Area oder Bildschirmgröße ändern (Klapphandy, Gerätewechsel im
  Device Simulator). Hintergründe, die den ganzen Bildschirm decken, liegen daneben und reichen unter die Kamera.
  Außerhalb des Play Mode tut sie nichts, gespeichert ist die `SafeArea` über den ganzen Screen. Sie ist das letzte Kind
  ihres Screens, so liegen die Buttons an den Kanten über den Elementen der 3D-Welt, wie vorher.
- **Tippflächen** sind mindestens 60 Einheiten groß: 48 dp, wie Android sie empfiehlt, auf einem Handy mit 360 dp
  Breite, so schmal sind die schmalsten verbreiteten. Auf dem Außendisplay eines Klapphandys (320 dp) bleiben davon 43
  dp. Die kleinen Buttons (Zahnrad, Pause, Zurück, Prefab `IconButton`) zeigen 60 × 60 und nehmen Tipps über ein
  unsichtbares Kind `HitArea` auf 68 × 68 an, das sind auch dort 48 dp. Die Zeilen mit Schalter sind 60 hoch, die Regler
  nehmen Tipps über ihre `HitArea` auf 60 an, auch wo sie im Layout nur 44 einnehmen (Settings).
- **Die Settings passen ohne Scrollen** (seit Schritt 3b von v1.5.1, Wunsch Moritz): Mit den Abständen von Version 6
  waren sie 750 Einheiten hoch, unter dem Titel bleiben auf 16:9 und Tablets aber nur 676 bis 700. Mit weniger Luft
  waren sie 633 hoch. Seit v1.5.4 sind sie mit der Zeile COLORWAY 677 hoch, dafür beginnen sie 94 statt 100 unter der
  Safe Area (unter dem Titel bleiben so 682 bis 706), die Abschnitte stehen 6 statt 10 auseinander, und unter dem
  letzten fehlen die 8 Luft. Mit „Invincible“ in Editor und Test-Builds sind sie 737 hoch und scrollen auch in einem
  Game-Fenster in 9:16 ein Stück. Weniger Luft heißt: 16 statt 28 unter dem Zurück-Button, die Abschnitte 6 statt 16
  auseinander und innen mit weniger Rand, die Zeilen von GAME direkt aufeinander, die Versionszeile 44 statt 60 hoch
  (sie nimmt keine Tipps an). Die Regler nehmen im Layout 44 statt 60, ihre `HitArea` und der Weg ihres Knopfs
  (`HandleSlideArea`) bleiben 60 hoch und reichen 8 über sie hinaus. Schriften und Tippflächen sind so groß wie vorher.
  Das prüft `LayoutTests.TheSettingsFitWithoutScrolling` auf allen zehn Displays, ohne „Invincible“, die Zeile entsteht
  erst im Spiel. Eine neue Zeile braucht also Platz von anderswo. Die Abschnitte liegen trotzdem in
  `Settings/SafeArea/Scroll`, einer senkrechten `ScrollRect` mit `RectMask2D` bis an den unteren Rand der Safe Area, auf
  „Clamped“: Eine Liste, die passt, bewegt sich nicht, nur mit „Invincible“ scrollt sie ein Stück. Ein unsichtbares Bild
  darauf nimmt die Wischer zwischen den Bedienelementen an.
- **Ein neues Element** kommt nach diesen Regeln in die `SafeArea` oder direkt an den Screen. Ob es auf allen Displays
  passt, prüft `LayoutTests` (siehe `tests.md`). Ansehen im Device Simulator (Window > General > Device Simulator), er
  hat Handys mit Kameraloch, ein Klapphandy und zwei Tablets. Auf dem Handy ist das neue Layout noch nicht nachgesehen.

## Look aus den Mockups

**Look aus den Mockups** (seit Schritt 3 von v1.5.1, Vorlage ist Version 6 der Mockups): Grund `#050607`, Leuchtfarbe
`#57ff5c` mit Schatten `#2b7f2e` und Text `#062b08` darauf, Sternenlicht `#ffad3d`, weiße Platten mit Text `#1b1a20` und
Schatten `#6f7380`. Das ist das Farbschema TOXIC (bis v1.5.3 „Giftig“), seit v1.5.4 eins von sechs. Die Farben stehen
seitdem als Rolle an jedem Element (siehe „Farbschemata“ in `colorways.md`).

- **Platten** sind ein einziges 9-Slice-Bild, `2026/Plate` (ein weißer Kreis mit 64 Pixel Rand): Der Radius ist 64 /
  `pixelsPerUnitMultiplier`. Mit großem Faktor zeichnet es auch Rechtecke aus dem Atlas, etwa die Abdunklungen, so
  bleiben sie im Draw Call des Atlas. Rahmen sind `PlateOutline` (2 Einheiten bei Radius 18) und `PlateOutlineThin` (1
  Einheit), ein Schatten ist eine zweite Platte 4 rechts und 6 tiefer. Dünner als rund 0,8 Einheiten sollte eine Linie
  nicht werden: Der Atlas hat keine Mipmaps, und in einem Game-Fenster, das das UI kaum vergrößert, fällt sie dann
  zwischen zwei Pixelreihen. So fehlte dem Chip des Multiplikators mit `PlateOutlineThin` bei Radius 12 (0,56 Einheiten)
  unten die Linie (gesehen von Moritz in v1.5.5), seitdem hat er `PlateOutline` (1,3).
- **Prefabs** in `Prefabs/UI/`: `Button` (weiße Platte mit Symbol und Text), `PrimaryButton` (Variante in der
  Leuchtfarbe), `IconButton` (siehe Tippflächen), `OnOffButton` (an oder aus mit Zustand, Komponente `OnOffButton`) und
  `SwitchRow` (Titel, Beschreibung und Schalter, die ganze Zeile ist das Toggle, Komponente `ToggleSwitch`, seit v1.5.5
  gleitet sein Knopf in 0,15 s und die Farbe der Spur geht mit). Text und Symbol bekommt jede Instanz selbst.
- **Transparenz im linearen Farbraum:** Das Projekt rendert linear, Unity mischt halbtransparentes UI deshalb im
  linearen Licht, der Browser der Mockups in sRGB: 7 % Weiß über Schwarz sieht hier aus wie 30 %. Halbtransparente
  Farben bekommen deshalb das Alpha, das über ihrem Untergrund aussieht wie im Mockup, etwa 0,014 statt 0,07 für die
  Kacheln und 0,90 statt 0,72 für die Abdunklung des Todesbildschirms. Die weichen Ränder von Logo und Leuchten
  (`SpaceEscaperLogo`, `PlateGlow`, `PlateGlowAmber`) sind pixelweise so umgerechnet, für dunklen Weltraum als
  Untergrund. Der Untergrund zählt: Die Einblendungen im Run liegen vor dem dunklen Himmel, mit dem Grau der Welt
  gerechnet sah die Füllung von „NEW HIGHSCORE!“ viel zu orange aus.
- **Leuchten:** `PlateGlow` ist gefüllt und für das Grün von LAUNCH gebacken (60 %), `PlateGlowAmber` (seit Schritt 3b)
  leuchtet nur außerhalb der Platte, wie ein `box-shadow` im Browser, gebacken für Bernstein mit 45 %. Unter einer
  durchsichtigen Platte wie der Leiste zum Highscore schiene ein gefülltes Leuchten durch. Beide halten einen Schein von
  30 Einheiten um eine Platte mit Radius 20 bei Faktor 2: Faktor 40 / Radius passt ihn an eine Platte an, er reicht dann
  1,5 Radien hinaus. Seit v1.5.4 hat jedes Farbschema eigene Leuchten (siehe „Farbschemata“ in `colorways.md`).
- **Was erst später kommt, ist ausgegraut** (seit Schritt 3b): seit v1.8.0 nur noch der Datenschutz in den Settings.
  Bis dahin waren es auch der Inhalt der Collectibles, ihre vier Achievements und SPACE ACHIEVER, bis v1.6.0 Sprache und
  Vibration, bis v1.5.2 Credits, Achievements und Collectibles. Ausgegraut heißt feste Farben, wie CSS `opacity: 0.4`
  auf dem Untergrund aussähe, keine Canvas Group: Mit halber Deckkraft scheinen übereinanderliegende Teile durcheinander
  durch, etwa der Schatten durch die Platte. Daneben steht ein graues „SOON“, nicht ausgegraut, über einem Button mit
  einem Ring in der Farbe des Grunds wie die Zahlen der Mockups. Die Buttons sind nicht `interactable`, ohne Übergang.
- **Maße aus den Mockups:** Die Mockups setzen Texte meist mit normaler Zeilenhöhe, Audiowide mit 1,275 Schriftgrößen,
  Exo 2 mit 1,2. Ein Text von Exo 2 hat seine Grundlinie deshalb 0,1 Schriftgrößen tiefer als in einem Kasten mit
  Zeilenhöhe 1. Das Bauen der Screens rechnet mit Kästen der Zeilenhöhe 1, Exo 2 rückt dort um 0,1 Schriftgrößen nach
  unten. Absolut gesetzte Kinder eines Kastens mit Rand zählen in CSS ab dessen Innenkante, im Sheet der Pause also 2
  Einheiten tiefer.
- **In Layout-Gruppen** bekommt ein Text die Höhe, die TextMesh Pro für ihn will, eine Zeile so hoch wie die normale
  Zeilenhöhe im Browser. Oben ausgerichtet (`Top`) sitzt er dann wie dort, „Midline“ zentriert stattdessen seine
  Glyphen: Die Zahlen der Achievements saßen damit eine halbe Einheit zu hoch (gesehen in v1.5.2). Ein Bild als Grund
  einer Layout-Gruppe liegt als Kind außerhalb des Layouts (`LayoutElement` mit „Ignore Layout“): Ein 9-Slice-Bild
  meldet seine Ränder als Wunschgröße, ohne den Faktor `pixelsPerUnitMultiplier`, bei `Plate` 122 Einheiten. Auf
  demselben Objekt wie die Gruppe gilt der größere Wert, ein Eintrag der Achievements war so erst 122 statt 82 hoch.
- **Bilder** entstehen aus HTML im Browser: Die Symbole sind die SVGs der Mockups (Feather und Lucide, ein paar eigene)
  als weiße PNGs von 128 Pixeln, im Spiel eingefärbt. Das Logo ist Bruno Ace SC als Bild mit 3 Pixeln pro Einheit, die
  Schrift selbst liegt nicht im Projekt. `SkinFrame`, die Ecken um den gezeigten Skin, ist ein 9-Slice mit 2 Pixeln pro
  Einheit. Nur die Münze und das Schiff der Credits sind kein HTML: Die Münze ist seit v1.7.0 ein Bild der neuen aus dem
  Spiel, bis dahin war sie die rostige Mutter von 2020, beide so zugeschnitten, dass sie ihr Rechteck füllen (siehe
  `textures.md`). Das Schiff (`CreditsShip`, seit v1.5.2) und die Bilder an den Skin-Buttons sind seit v1.7.0 die neuen
  Schiffe, wie sie im Hangar stehen. Das der Credits hat 122 × 124 Pixel und keine Platte.

## Bilder liegen im Sprite Atlas

**Bilder liegen im Sprite Atlas** `UI/UIAtlas.spriteatlasv2` (seit v1.5.1): alle UI-Bilder, die die Szene nutzt, seit
v1.7.1 60 auf einer Seite von 2048 × 1024 in ETC2, 2,0 MiB (mit den acht Leuchten der Farbschemata, siehe dort, und
zwölf Skin-Bildern). Beim Einführen waren es 36 alte Bilder auf 2048 × 2048, 4,0 MiB. Einzeln lagen 35 davon
unkomprimiert im Speicher, zusammen 10,7 MiB (siehe `textures.md`). Die Bilder eines Screens kommen damit in einem Draw
Call, gemessen im Editor nur fürs UI, beim Einführen: Menü 2 statt 7, Hangar 1 statt 7, Settings 6 statt 9, Run 3 statt
4, Pause 2 statt 5, Tod 3 statt 6. Mit dem neuen Design, gemessen zum Abschluss von v1.5.1: Menü 4, Hangar 4, Settings
8, Run 4 (mit der Leiste zum Highscore 7, mit „NEW HIGHSCORE!“ 6), Pause 3, Tod 3. In v1.5.2 kamen die Credits mit 4 bis
5 dazu, je nach Stelle der Rolle, die Achievements mit 6 und die Collectibles mit 3, das Menü hat ohne seine beiden
„SOON“ nur noch 3. In v1.5.3 hat das Menü mit der Zahl an der Medaille 5, der Todesbildschirm mit der Karte der
Achievements bleibt bei 3, der Run hat mit dem Popup der Achievements 5, mit Leiste und Popup 7 wie mit der Leiste
allein. In v1.5.4 kamen die Farbschemata mit 2 dazu, die Settings bleiben mit ihrer neuen Zeile bei 8. Seit Schritt 3a
sind alle Wörter Text, und eigene Draw Calls sind die Texte (ein Material pro Schrift) und was kein Bild aus dem Atlas
zeigt.

- **Ein neues Bild** kommt einzeln in den Atlas (im Inspector unter „Objects for Packing“), ein nicht mehr genutztes
  heraus. Keine Ordner: In `2020/` liegen auch Bilder, die nichts nutzt. Die des Classic Mode haben ihren eigenen,
  `UI/ClassicUIAtlas`, denn ein Atlas ist ganz im Speicher, sobald man eins seiner Bilder sieht. Die Kacheln der
  Fundstücke liegen seit v1.8.0 in `UI/CollectiblesAtlas` (1 MiB, `collectibles.md`): Der `UIAtlas` ist zu 83 % voll,
  ein größeres neues Bild sprengt ihn und verdoppelt seinen Speicher. Was fehlt oder zu viel ist, meldet
  `SpriteAtlasTests`.
- **Einstellungen:** nicht drehen und nicht eng packen, denn ein UI-Bild zeigt das Rechteck seines Sprites (ein neuer
  Atlas hat beides an). 4 Pixel Abstand, so teilen sich zwei Sprites nie einen 4×4-Block von ETC2. Alpha Dilation an,
  ohne Mipmaps, Kompressorqualität „Best“. Durchsichtige Ränder schneidet Unity beim Packen ab (648×207 wird 634×193),
  das UI gleicht das beim Zeichnen aus.
- **Qualität:** ETC2 ist verlustbehaftet, einzeln waren die Bilder verlustfrei. Gemessen an den Pixeln, die die GPU
  bekommt: im Schnitt 0,6 von 255 Stufen Abweichung, 0,5 % der Pixel weichen um mehr als 16 ab. Titel und Buttons sind
  praktisch gleich. Sichtbar wird es nur an den Schiffsbildern im Hangar, und erst vierfach vergrößert: leichte Treppen
  an weichen Kanten. „Best“ statt „Normal“ senkte die Abweichung nur von 0,77 auf 0,63 und kostet allein beim Packen
  Zeit.
- **Packen:** Der Sprite Packer steht auf „Sprite Atlas V2 - Enabled“ (Project Settings > Editor, bis v1.5.0 V1 „Enabled
  for Builds“, ohne Atlas). Unity packt damit auch im Editor, der Play Mode zeigt den Atlas wie das Handy. Neu gepackt
  wird nur, wenn sich der Atlas oder eines seiner Bilder ändert, mit „Best“ in gut 2 s. Beim Start des Play Mode packt
  Unity nicht neu, er dauert 0,1 s.
