---
paths:
  - "Space-Escaper/Assets/Data/Languages/**"
  - "Space-Escaper/Assets/Scripts/Languages/**"
  - "Space-Escaper/Assets/Scripts/UI/LocalizedText.cs"
  - "Space-Escaper/Assets/Scripts/UI/UntranslatedText.cs"
  - "Space-Escaper/Assets/Scripts/UI/LanguageButton.cs"
  - "Space-Escaper/Assets/UI/Fonts/**"
---

# Texte und Sprachen

## Sprachen

**Sprachen** (seit v1.6.0, Entscheidungen in Schritt 0 von v1.6.0): Englisch und Deutsch, mit eigenem Code statt Unitys
Paket Localization (Moritz, 25.11.2026: „ja dann machen wir eigenen code weg“). Das Paket brächte Addressables,
Newtonsoft Json und Asset Bundles in den Build, startete asynchron und setzte über Addressables die Berechtigung
INTERNET.

- **Daten:** ein `LanguageData` pro Sprache in `Data/Languages/` mit ID (der Schlüssel im Spielstand, ihr Sprach-Tag),
  der Systemsprache eines Handys, das in ihr startet, und ihren Texten, einer JSON-Datei mit einem flachen Objekt aus
  Schlüssel und Text (`"settings.title": "SETTINGS"`). Der `LanguageCatalog` daneben hat Englisch zuerst, den Standard
  für Handys in anderen Sprachen und für jeden Text, der einer Sprache fehlt.
- **Lesen:** `FlatJson`, ein kleiner eigener Parser, denn `JsonUtility` kann keine Dictionaries. Ein Fehler in einer
  Datei nennt Zeile und Spalte. `LanguageTexts` hält die Texte einer Sprache mit denen des Standards dahinter, ein
  unbekannter Schlüssel zeigt sich selbst.
- **Wahl:** Der `LanguageManager` unter `Systems` kennt die gezeigte Sprache (`Current`) und meldet einen Wechsel
  (`LanguageChanged`), wie der `ColorwayManager` und wie er vor dem Rest der Szene (`DefaultExecutionOrder(-100)`). Bis
  eine Sprache gewählt ist, nimmt er die des Handys (`Application.systemLanguage`) oder Englisch. Die Texte liest er nur
  bei einem Wechsel, ein Neuladen der Szene behält sie. `LanguageManager.Get(key)` gibt den Text eines Schlüssels.
- **In den Settings** hat die Zeile LANGUAGE unter GAME einen Button je Sprache, EN und DE, mit einem `LanguageButton`
  (Moritz, 25.11.2026: „ein tipp einfach“). Ein Tipp wählt seine Sprache (`LanguageManager.Choose`), der Spielstand
  speichert sie sofort, und jedes `LocalizedText`, das an ist, zeigt gleich ihre Texte, die übrigen beim nächsten
  Einschalten. Der Button der gezeigten Sprache steht in der Leuchtfarbe wie LAUNCH, der andere weiß wie die übrigen
  Buttons. Das färbt der `SettingsScreen` beim Einschalten und bei jedem Wechsel über die Rollen des Buttons, wie SELECT
  im Hangar. Bis v1.6.0 war die Zeile ausgegraut, mit „SOON“.
- **Texte:** An einem festen Text sitzt ein `LocalizedText` mit seinem Schlüssel, er setzt den Text beim Einschalten und
  bei jedem Wechsel, über `text`, das einen gleichen Text nicht neu aufbaut (`SetText` baut immer neu). In der Szene
  steht Englisch, das prüft `SceneTests`. Ändert sich ein englischer Text, zieht `scene_texts.cs` in
  `Recordings/Collectibles/Scripts/` die Szene nach (`python -X utf8 run.py scene_texts.cs`), mehr ändert es an ihr
  nicht.
- **Was Skripte setzen,** geht über das `LocalizedText` des Texts: `Show(key)` zeigt einen anderen Schlüssel (ON und
  OFF, SELECT), `Show(key, a, b)` einen mit Zahlen und `ShowNumbers(a, b)` dieselben mit neuen Zahlen. Die Formate
  stehen in der Sprache (`"death.runEnded": "RUN ENDED · {0}:{1:00}"`), die Zahlen füllt `NumberFormat` mit den Trennern
  der Sprache ein (`number.groupSeparator`, `number.decimalSeparator`: „9,142“ und „9.142“, „×1,4“), in einen Puffer,
  den TextMesh Pro über `SetCharArray` nimmt, ohne neuen String. `SetText` kennt weder die Trenner einer Sprache noch
  Tausender. Bei einem Wechsel der Sprache zeigt das `LocalizedText` sein neues Format mit denselben Zahlen. In der
  Szene steht ein Beispiel auf Englisch (`RUN ENDED · 2:05`, `1,938 m`). Ein Skript, das den Text färbt, erreicht ihn
  über `LocalizedText.Text`, auch vor dessen `Awake`. Auch reine Zahlen gehen so, mit Formaten unter `number`:
  `number.whole` („{0}“: Score, Münzen, Highscore), `number.gain` („+{0}“: Münzen des Runs, Belohnungen), `number.time`
  („{0}:{1:00}“), `number.multiplier` („×{0:0.0}“) und `number.percent` („{0}%“, auf Deutsch „{0} %“ mit geschütztem
  Leerzeichen wie nach DIN 5008). Kein Skript schreibt Zahlen mehr mit `SetText`, einen Text mit Ziffern ohne Schlüssel
  meldet `SceneTests`. Setzt kein Skript die Zahlen eines Formats, zeigt es 0.
- **Schlüssel** nennen Screen und Element (`death.title`, `settings.classicMode.description`). Was auf mehreren Screens
  dasselbe meint, steht unter `common` (`common.soon`, `common.score`), ein Titel und ein Button mit demselben Wort
  haben je einen eigenen (`hangar.title`, `common.hangar`). In der Datei stehen sie nach Screens in der Reihenfolge des
  Spiels.
- **Was in jeder Sprache gleich bleibt,** trägt statt eines Schlüssels ein `UntranslatedText`: Namen von Personen,
  Schiffen, Farbschemata und Schriften, die Titel der Achievements und die Lizenzen in den Credits (Moritz, 25.11.2026).
  Eine Rolle in den Credits wird übersetzt, auch neben Namen („Icons · Cole Bemis · MIT License“). Seit Schritt 4b auch
  die Version in den Settings, seit v1.8.0 der Name eines Fundstücks auf seiner Seite.
- **Absätze** in einem langen Text trennt ein `\n` in der JSON-Datei, so auf den Seiten der Fundstücke. Den Abstand
  dazwischen setzt der Text in der Szene (`paragraphSpacing`).
- **Ein Stück Text mit eigenem Aussehen** steht in der JSON-Datei in `<style=Name>…</style>`, so das Beschädigte in den
  Logbüchern (`<style=Damaged>`, seit v1.8.0). Was ein Stil tut, etwa seine Farbe, sagt unser Style Sheet
  `UI/Fonts/TextStyles.asset`, es ist der Standard in den TMP Settings. So steht keine Farbe in den Texten. Einen Stil,
  den es nicht kennt, zeigt TextMesh Pro als Tag auf dem Screen, das meldet `LanguageCatalogTests`. „Normal“ ist der
  Stil aller übrigen Texte und bleibt darin.
- **Deutsch** ist mein Entwurf, Moritz hat ihn fürs Erste abgenommen (27.11.2026: „ja passt erstmal fürs erste“). Er
  spricht mit „du“ im Imperativ („Fliege ein gekauftes Schiff“), Achievements heißen Erfolge wie bei Google Play,
  Collectibles Fundstücke, ein Run ein Flug. In Großbuchstaben steht „SS“ statt ẞ, Audiowide hat kein ẞ. Button der
  Pause und Titel der Settings heißen OPTIONEN, EINSTELLUNGEN war auf dem Button 2,8 Einheiten zu breit. Seit Schritt 6
  legt `LayoutTests` jeden Screen auch auf Deutsch aus. Der Titel der Farbschemata heißt FARBSCHEMA wie ihre Zeile in
  den Settings: FARBSCHEMATA passte, begann aber nur 9 Einheiten hinter dem Zurück-Button (Moritz, 27.11.2026).
- **Im Editor** meldet `Application.systemLanguage` die Sprache von Windows, hier Deutsch. Ein Test, der Texte prüft,
  setzt seine Sprache deshalb selbst.

## Texte

**Texte sind TextMesh Pro** (`TextMeshProUGUI`, seit v1.5.1, bis dahin Legacy-`Text`). Die Screens halten sie als
`TMP_Text`, Texte mit Wörtern oder Zahlen seit v1.6.0 als `LocalizedText` (siehe „Sprachen“): `NumberFormat` füllt die
Zahlen in einen Puffer, den TextMesh Pro über `SetCharArray` nimmt, ohne neuen String. Nur im Editor legt TextMesh Pro
dabei zusätzlich einen String für den Inspector an (`#if UNITY_EDITOR` im Paket), Allokationen also auf dem Handy
messen, nicht im Editor. Bis v1.6.0 schrieben die Screens Zahlen mit `SetText("{0}", zahl)`. Dort bekommen Kommazahlen
immer einen Punkt, egal welche Sprache das Handy hat, und Tausender keine Trenner. Ein neuer Legacy-`Text` fällt in
`SceneTests` auf.

- **Schriften** liegen als Font Asset neben ihrer Schriftdatei und deren Lizenztext in `UI/Fonts/` (seit Schritt 3 von
  v1.5.1): `TitleSDF` (Audiowide) für Titel, Buttons und Zahlen, `TextSDF` und `TextBoldSDF` (Exo 2 Regular und Bold)
  für kleine Texte, `TextSDF` verweist für Fett auf `TextBoldSDF`. Audiowide heißt als Font Asset neutral: Die Schrift
  hat einen Reserved Font Name, und ein Font Asset gilt nach der SIL Open Font License als geänderte Fassung, die nicht
  unter diesem Namen angeboten werden darf. Alle drei sind statisch und haben 117 Zeichen für Englisch und Deutsch:
  ASCII, Umlaute und ß, deutsche und englische Anführungszeichen, `…`, `·`, `×`, `©`, `®`, `°`, `€`, `•` und das
  geschützte Leerzeichen, Exo 2 dazu das große ẞ. Gerendert mit SDF16 aus Sampling-Größe 90 und Padding 9 in einen Atlas
  von 1024 × 1024, Shader `TextMeshPro/Mobile/Distance Field`, ohne Kerning: Die Schriften brächten 5.000 bis 12.600
  Paare mit, die Assets wären 4 bis 8 statt 2 MB groß, und in den Wörtern der Screens verschiebt es höchstens 6 % eines
  Buchstabens. Der Atlas ist nicht lesbar, liegt also nur auf der GPU, und die Schriftdatei selbst kommt nicht mehr in
  den Build. Ein fehlendes Zeichen zeichnet TextMesh Pro aus `LiberationSans SDF`, der Standardschrift in den TMP
  Settings, so das große ẞ in Audiowide. Seit v1.6.0 meldet `SceneTests` jedes solche Zeichen. `TitleSDFShadow` ist ein
  Material-Preset mit Schatten (Underlay) für den Score im Run. Neuropol X und Good Times, die Schriften bis v1.5.0,
  sind seit Schritt 4 von v1.5.1 samt Font Assets gelöscht, ihre kostenlose Lizenz deckt keine Apps ab. `ClassicSDF`
  (Bruno Ace, seit v1.7.2) hat nur die Zahlen und Buchstaben des Classic Mode, 26 Zeichen auf 512 × 512, gebaut von
  `classic_font.cs` (siehe `classic-mode.md`).
- **Buchstabenabstand wie in den Mockups:** `characterSpacing` zählt in Hundertsteln der Schriftgröße, also 100 ×
  Abstand / Größe. Dazu kommt ein rechter Innenrand (`margin`) von einem Abstand: Der Browser setzt ihn auch nach dem
  letzten Buchstaben, TextMesh Pro lässt ihn aus der bevorzugten Breite, und in einer Layout-Gruppe ragte der Text sonst
  um einen Abstand aus seinem Rechteck.
- **Ein Zeichen dazunehmen:** im Inspector des Font Assets „Update Atlas Texture“. Das öffnet den Font Asset Creator mit
  den gespeicherten Einstellungen. Dort das Zeichen an die Custom Characters hängen, „Generate Font Atlas“ und über das
  bestehende Asset speichern, so bleiben GUID und alle Verweise.
- **Überlauf:** Die Texte stehen auf „Overflow“. Bei „Truncate“ verschwindet eine Zeile ganz, sobald sie nach den
  Zeilenmaßen von TextMesh Pro nicht in ihr Rechteck passt. Ob ein Text überläuft, meldet `TMP_Text.isTextOverflowing`.
- **Senkrecht:** Titel, Buttons, Zahlen und alles andere mit nur einer Zeile stehen auf „Capline“ (seit v1.7.3):
  TextMesh Pro setzt die Mitte der Großbuchstaben in die Mitte des Rechtecks. So steht ein Text in jeder Sprache und mit
  jeder Zahl gleich hoch. Dabei zählt nur die erste Zeile, Texte mit mehreren stehen deshalb auf „Top“.
  - **Nicht „Midline“:** Die zentriert die Glyphen, die gerade dastehen, samt Umlautpunkten und Kommas. Bis v1.7.2 saß
    ZERSTÖRT deshalb 2,9 Einheiten tiefer als CRASHED, und auf Englisch hüpfte der Score im Run bei 1,000 um 1,8 nach
    oben. Einen solchen Text meldet `SceneTests`.
  - **Die Screens von 2020** bleiben darauf: Sie sind immer englisch, und ihre Zahlen haben kein Komma.
- **Umgestellt in v1.5.1:** Alle 9 Texte stehen an derselben Stelle und sind gleich groß, gemessen im Play Mode an den
  Glyphen (Mitten höchstens 0,5 Einheiten verschoben). TextMesh Pro setzt die Laufweiten ungerundet, „Volume“ wurde
  dadurch 3 Einheiten breiter, und „Use new Sound“ brauchte 217 Einheiten, in seinem Rechteck von 214 brach es um. Sein
  Label reicht deshalb bis an den rechten Rand des Toggles (224). `ModifierText` lag bei x 472 außerhalb des Bildes
  (gefunden in v1.4.10). Seit Schritt 3a steht er als Multiplikator „×1.4“ in einem Chip neben dem Score, `LayoutTests`
  nimmt ihn nicht mehr aus.

- **UI-Texte bleiben auch skaliert scharf,** seit sie TextMesh Pro sind (v1.5.1, siehe „Texte“): Die Schrift kommt aus
  einem Signed Distance Field. Der Legacy-`Text` davor wurde in seiner Schriftgröße gerastert und dann hochgezogen,
  deshalb war der Toggle „Use new Sound“ von v1.4.0 bis v1.4.4 auf Skalierung 2 mit Schriftgröße 10 matschig. Größer
  heißt trotzdem Schriftgröße und Rect-Größe, Skalierung 1 lassen, sonst passen Rechteck und sichtbarer Text nicht
  zusammen.
