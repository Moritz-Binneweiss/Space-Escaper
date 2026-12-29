---
paths:
  - "Space-Escaper/Assets/Data/Colorways/**"
  - "Space-Escaper/Assets/Scripts/Colorways/**"
  - "Space-Escaper/Assets/Scripts/UI/Colorway*.cs"
---

# Farbschemata

**Farbschemata** (seit v1.5.4, Moritz, 23.11.2026: ein eigener Screen, englische Namen, „Classic bleibt Classic“): sechs
zur Wahl, TOXIC (bis dahin „Giftig“, das Schema einer Neuinstallation), CLASSIC (das Orange von 2020), MIDNIGHT, NEBULA,
LAGOON und PASTEL (die vier aus Version 5 der Mockups). CLASSIC gilt nur für die neue UI, der Classic Mode zeigt die UI
von 2020 selbst, beides ist getrennt (Moritz). Von CLASSIC hat er nur die Farbe der Blende. Geöffnet über die Zeile
COLORWAY unter GAME in den Settings, sie zeigt den Namen des gewählten in seiner Leuchtfarbe. „Zurück“ zeigt die
Settings.

- **Daten:** ein `ColorwayData` pro Schema in `Data/Colorways/` mit ID (der Schlüssel im Spielstand), Titel, Grund,
  Leuchtfarbe samt Schatten und Text darauf, Sternenlicht samt Text darauf und den Bildern beider Leuchten. Platten, ihr
  Text und die Grautöne sind in jedem Schema gleich. Der `ColorwayCatalog` hat sie in der Reihenfolge des Screens, das
  erste ist das einer Neuinstallation. Die Farben der vier aus Version 5 stehen dort unter Tweaks („palette“). CLASSIC
  hat einen dunklen Grund im Blaugrau der Platten von 2020 (`#0c1013`), als Leuchtfarbe die Mitte ihrer orangen Buttons
  (`#ff6a00`) und als Sternenlicht das Gold der Reiter „Paused“ und „Settings“ (`#ffc93d`).
- **Rollen:** Der `ColorwayManager` unter `Systems` kennt das gezeigte Schema (`Current`, aus dem Spielstand) und meldet
  einen Wechsel (`ColorwayChanged`). Er wacht vor dem Rest der Szene auf (`DefaultExecutionOrder(-100)`), so findet
  jeder Screen das Schema schon beim Einschalten. An jedem farbigen Element sitzt ein `ColorwayTint` mit einer
  `ColorwayColor`: die Rolle (`ColorwayRole`, `Fixed` für eine feste Farbe), die Deckkraft wie in den Mockups, deckend
  gemischt oder durchsichtig, über dem Grund des Schemas oder über der Welt und wie viel Weiß dazwischen liegt. Der Tint
  färbt beim Einschalten und bei jedem Wechsel. Was Skripte nach Zustand färben, trägt die Rollen selbst: die vier
  `AchievementLook`, `OnOffButton`, `ToggleSwitch`, `SelectOrBuyButton` und seit v1.6.0 `LanguageButton`.
  `SelectOrBuyButton` setzt seine Farben bei jedem Einschalten neu, denn der Hangar zeigt sein Schiff nur beim ersten
  Öffnen und nach einem Tipp.
- **Durchsichtiges** rechnet `ColorwayColor.GetLinearAlpha` für den Grund jedes Schemas um (siehe „Transparenz im
  linearen Farbraum“ in `ui-layout.md`): auf das Alpha, bei dem Unitys Mischung im linearen Licht so hell ist wie die
  des Browsers, gemessen an der relativen Luminanz. Über einem helleren Grund braucht es mehr, über LAGOON rund 1,7-mal
  so viel wie über TOXIC. Was über der 3D-Welt liegt (Hauptmenü, Spielanzeige außerhalb ihrer Leisten, Hangar, Pause),
  rechnet mit dem Dunkel des Weltraums, `#050607` in jedem Schema. Ausgegrautes ist deckend gemischt, 40 % über dem
  Grund, in den Settings über dem Weiß ihrer Abschnitte (7 %).
- **In der Szene steht TOXIC.** Die Rollen wurden in v1.5.4 aus den Farben der Szene ermittelt, 262 Elemente, und jede
  ergibt in TOXIC genau die Farbe von davor. Ein neues farbiges Element bekommt einen `ColorwayTint` mit seiner Rolle.
  Fehlt er bei einer Farbe von TOXIC, meldet es `SceneTests`.
- **Leuchten:** Ihr Alpha ist für ihre Farbe gebacken (siehe „Leuchten“ in `ui-layout.md`), jedes Schema hat deshalb
  eigene Bilder, nach ihrer Farbe benannt, gefüllt für die Leuchtfarbe, nur außen für das Sternenlicht. MIDNIGHT nutzt
  `PlateGlowAmber` mit, PASTEL `PlateGlowCream` von LAGOON, die Farben liegen zu nah beieinander. Gebacken mit Python
  aus einem weichgezeichneten `box-shadow` um die Platte (204 Pixel, 2 Pixel pro Einheit, Kante 60,5 und 60 Pixel vom
  Rand, Radius 40, Gauß mit 32 und 29 Pixeln, Deckkraft 0,66 und 0,44, die Luminanz umgerechnet wie oben). Das Modell
  trifft `PlateGlow` und `PlateGlowAmber` im Mittel auf unter eine Stufe. Ein Tint mit „Is Glow“ nimmt das Bild seiner
  Farbe, sein Alpha bleibt dabei, wie es ist.
- **Screen:** Kopf wie die Credits, darunter die Karten untereinander (Moritz, 23.11.2026: „die volle breite sozusagen
  fast ausnutzen“), so breit wie die Abschnitte der Settings, 80 hoch und 12 auseinander. Jede zeigt die Hauptfarben
  ihres Schemas (`ColorwayCard`, Moritz: „die 2-3 main farb kombis“): Sie steht in seinem Grund, vorn je ein Punkt in
  seiner Leuchtfarbe und seinem Sternenlicht, dahinter der Titel. Die gewählte hat einen Rahmen in ihrer Leuchtfarbe und
  rechts einen Haken. Ein Tipp wählt, speichert sofort und färbt die ganze UI um, den Screen selbst gleich mit.
  Untereinander stellt sie die Layout-Gruppe `Cards`, senkrecht in ihre Mitte (Moritz, 23.11.2026: „vertikal
  zentirert“). Sie reicht von 94 unter der Safe Area bis 16 über deren unteren Rand, so bleibt über den Karten bis zur
  Linie unter dem Titel so viel Platz wie unter ihnen, auf 16:9 je 91 Einheiten, auf 20:9 je 191. Das tut sie, sobald
  der Screen an ist, in der gespeicherten Szene liegen die Karten deshalb übereinander in ihrer Mitte. Die Karten passen
  auf jedes Display. Gemessen im Editor: Draw Calls nur des UI 2.
- **Ein neues Schema:** ein `ColorwayData` mit Farben und Leuchten (neue Bilder aus dem Modell, in den Atlas) in den
  Katalog, im Screen eine Karte duplizieren und ihr das Schema geben, die Layout-Gruppe stellt sie unter die anderen.
  `ColorwayCatalogTests` prüft danach Daten und Kontraste, `SceneTests` die Karten. Gerechnet passen sieben Karten noch
  auf jedes Display (632 der mindestens 666 Einheiten zwischen Kopf und unterem Rand), acht nicht mehr. Das meldet dann
  `LayoutTests`, und die Karten brauchen eine Liste zum Scrollen wie die Achievements.
