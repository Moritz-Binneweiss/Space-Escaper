---
paths:
  - "Space-Escaper/Assets/Data/Ships/**"
  - "Space-Escaper/Assets/Scripts/UI/ShopScreen.cs"
  - "Space-Escaper/Assets/Scripts/UI/ShipButton.cs"
  - "Space-Escaper/Assets/Scripts/UI/SelectOrBuy*.cs"
  - "Space-Escaper/Assets/Scripts/Ship/ShipCatalog.cs"
  - "Space-Escaper/Assets/Scripts/Ship/ShipData.cs"
  - "Space-Escaper/Assets/Scripts/Ship/ShipFamily*.cs"
  - "Space-Escaper/Assets/Scripts/World/Hangar.cs"
---

# Shop

Seit v1.4.8 beschreibt ein `ShipData`-Asset pro Schiff, was der Shop wissen muss: Familie, Preis, Modell und
Antriebsflamme. Seit v1.7.0 stehen dort auch der Lack und der abgerissene Flügel für das Wrack nach dem Crash (siehe
„Explosion beim Crash“ in `explosion.md`). Die Assets liegen in `Data/Ships/`, der `ShipCatalog` daneben listet alle
Schiffe in der Reihenfolge des Hangars: ARISTOCRAT, FREETER, VAGOR und FTR 500 (`ShipFamily`) mit je drei Skins, das
Startschiff vorn. Bis v1.4.7 hing der Shop an Kind-Indizes, mit 9 Kauf-Buttons, 11 Bildern, einer Preisliste im
`GameManager` und jedem Modell zweimal in Szene und Prefab.

- **Der Hangar liest die Daten:** Jeder Skin-Button trägt einen `ShipButton` mit seinem `ShipData` und meldet es beim
  Tipp, der `ShopScreen` zeigt dann dieses Schiff. Die Pfeile zeigen das erste Schiff der Familie davor oder danach
  (`ShipCatalog.GetFirstShipOfFamily`). Ein einziger Button, `UI/Shop/SafeArea/SelectOrBuyButton`, kauft oder wählt das
  gezeigte Schiff (`SelectOrBuyShownShip`). Seine Komponente `SelectOrBuyButton` zeigt den Preis aus dem `ShipData` mit
  Münze, SELECT oder SELECTED in der Leuchtfarbe (seit v1.5.1, bis dahin Bilder). Reichen die Münzen nicht, ist er halb
  durchsichtig (Canvas Group), ein Tipp kauft dann nichts und klingt seit v1.7.0 auch so (`PurchaseDenied`).
- **Die Plattform fährt wie auf einem Förderband** (seit v1.5.5, Moritz, 24.11.2026: „wie rausgeschoben auf einem
  förderband nach unten des bildschirms“): Ein Pfeil lässt `Hangar.SlideToFamily` Plattform
  (`Environment/Hangar/Platform`) und Ständer (`Environment/ShopShips`) zusammen auf dem Boden zur Hangar-Kamera hin
  fahren, also zum unteren Bildrand hinaus (0,26 s, ease-in). Sind sie außer Sicht, zeigt der `ShopScreen` die neue
  Familie, Name, Skins, Preis und Schiff, und sie kommt von dort zurück an ihren Platz (0,34 s, ease-out), bei beiden
  Pfeilen gleich. Wie weit, rechnet der `Hangar` aus dem Sichtfeld der Kamera: bis keine Ecke der Bounds von Plattform
  und Schiff mehr über der Ebene des unteren Bildrands liegt, plus 0,25, rund 14 Einheiten. Die Wände des Gebäudes
  stehen 7 neben der Mitte, die Plattform mit Radius 4,8 fährt zwischen ihnen. Bis zum Durchsehen fuhr sie wie im Hangar
  von Version 6 der Mockups zur Seite hinaus, dazwischen kurz senkrecht durch den Boden. Ein Tipp auf einen Pfeil
  während der Fahrt tut nichts (wie im Mockup), ein Skin wechselt weiter sofort. Schließt der Hangar mitten in der
  Fahrt, springt sie ans Ziel und zeigt die neue Familie. Die Fahrt läuft in der Zeit des Spiels. Ihr Sound
  (`PlatformSlide`, seit v1.7.0) startet mit ihr, folgt ihren Kurven und rastet nach 0,6 s ein. Wer ihre Zeiten ändert,
  muss ihn neu bauen.
- **Was der Hangar sonst zeigt** (seit v1.5.1): die Münzen oben rechts, den Namen der Familie über den Skins und an
  jedem Skin-Button Ecken, solange sein Schiff auf dem Ständer steht, und einen Haken, sobald es gekauft ist, grün unter
  dem geflogenen Schiff, hellgrau unter den anderen (Wunsch Moritz, 18.11.2026, `ShipButton.ShowState`). Der
  `ShopScreen` setzt das für alle zwölf Buttons, auch die der ausgeschalteten Familien, bei jedem gezeigten Schiff,
  jedem Kauf und jeder Wahl.
- **Modelle sind Prefabs** in `Prefabs/Ships/2026/` (`FreeterSkin1.prefab` …, die von 2020 liegen daneben in
  `Prefabs/Ships/`), mit ihrem Platz auf dem Schiff: Versatz und Skalierung stecken in der Wurzel. Der `PlayerShip`
  setzt das Modell des geflogenen Schiffs unter `Playership/Ship/Body` ein, der `Hangar` das des gezeigten unter
  `Environment/ShopShips`, dort in der Mitte und auf `ShipData.HangarScale` (1 bei Modellen in echter Größe), beim
  ersten Öffnen des Hangars. Beim Tod schaltet der `PlayerShip` das Modell aus, beim Revive wieder an. Hat es Beine
  (`LandingGear` an der Wurzel), fährt er sie beim Start des Runs ein, draußen sind sie erst nach dem Neuladen der Szene
  wieder.
- **IDs:** Jedes `ShipData` hat eine ID (`AristocratSkin1` …), unter der der Spielstand das Schiff speichert. Eine
  geänderte ID verliert das Schiff in bestehenden Spielständen. Das Startschiff legt `ShipCatalog.StarterShip` fest, die
  Reihenfolge im Katalog ist nur die des Hangars.
- **Ein neues Schiff:** Modell-Prefab im Ordner seines Jahres in `Prefabs/Ships/` anlegen, mit dem Material `Ship.mat`,
  das bei allen dasselbe ist, und mit Beinen, deren Füße 0,394 unter dem Drehpunkt enden (siehe „ARISTOCRAT“ in
  `ships.md`), ein `ShipData` in `Data/Ships/` mit ID, Familie, Preis, Modell, Hangar-Größe, Flamme, Lack und
  abgerissenem Flügel, das `ShipData` in den `ShipCatalog` eintragen und einen Skin-Button mit `ShipButton` und dem
  `ShipData` in die Gruppe der Familie legen, am einfachsten einen vorhandenen duplizieren. Der `ShopScreen` findet ihn
  beim ersten Öffnen des Hangars von selbst. Die `ShipCatalogTests` prüfen danach die Daten.
- `m_skinButtonContainer` hat ein Kind pro Familie, in der Reihenfolge von `ShipFamily`.
- **Eine neue Familie** (zuletzt der FTR 500 in v1.7.1): ihr Wert in `ShipFamily`, am einfachsten am Ende. Die
  `ShipData` speichern die Familie als Nummer, weiter vorn müssten alle dahinter ihre ändern, Spielstände kennen nur die
  IDs der Schiffe. Der FTR 500 steht hinter dem VAGOR, obwohl er weniger kostet (Moritz, 27.12.2026: „als letztes, also
  nach dem VAGOR“). Über den Skins steht der Name des Werts, einen mit Leerzeichen gibt ihr `ShipFamilyNames`. Dazu
  braucht sie einen abgerissenen Flügel, ein Flammen-Prefab und eine Gruppe mit drei Skin-Buttons. Daten und Buttons
  legen `new_family.cs` und `new_skin_buttons.cs` in `Recordings/Ships/Scripts/` an, die Schritte stehen dort in
  `Anleitung.md`.
- `PlayerShip.Ship` ist das *geflogene* Schiff, `m_shownShip` im `ShopScreen` das gerade im Hangar *angesehene*. Flammen
  und alles im Spiel gehören zum geflogenen - die Verwechslung zeigte früher eine falsche, neben dem Schiff schwebende
  Flamme.

**Der Preis ist Text** (seit v1.5.1): Der Shop zeigt `ShipData.Price`, ein neuer Preis im `ShipData` reicht. Bis dahin
waren Preisschilder Bilder (`2026/PriceTag…`, davor die Originale von v1.3 in `2021/`), das Feld `ShipData.PriceTag` ist
weg. Die Bilder sind seit Schritt 4 von v1.5.1 gelöscht.
