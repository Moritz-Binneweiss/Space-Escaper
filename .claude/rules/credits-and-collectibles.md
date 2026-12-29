---
paths:
  - "Space-Escaper/Assets/Scripts/UI/Credits*.cs"
  - "Space-Escaper/Assets/Scripts/UI/CollectiblesScreen.cs"
---

# Credits und Collectibles

## Credits

**Credits** (seit v1.5.2, Vorlage Version 6 der Mockups): geöffnet über die Zeile „Credits“ unter INFO in den Settings,
die ganze Zeile ist der Button, ihr Label dunkelt beim Tippen ab wie der Schalter der Zeilen darüber. „Zurück“ zeigt die
Settings. Der Kopf ist der der Settings, darunter rollt `CreditsRoll` den Inhalt mit 60 Einheiten pro Sekunde durch
einen Ausschnitt (`Credits/SafeArea/Roll`), in unskalierter Zeit, denn die Settings öffnen auch aus der Pause. Die Rolle
beginnt unter dem Ausschnitt und dort wieder, sobald alles oben hinaus ist, auf 20:9 nach rund 68 s.

- **Wischen:** Der Ausschnitt ist eine `ScrollRect` ohne Grenzen (Unrestricted). Ein Wischer schiebt die Rolle, solange
  der Finger liegt, steht sie, danach läuft sie von dort weiter. Springt sie, ist nichts von ihr im Ausschnitt: vom Ende
  an den Anfang und nach einem Zug über den Anfang hinaus zurück auf ihn.
- **Weiche Ränder:** Die `RectMask2D` des Ausschnitts blendet oben und unten aus. Unity blendet über die halbe
  `softness` aus, 190 ergeben also 95 Einheiten, im Mockup sind es Verläufe von 80 und 110. Mit 80 wie im Mockup war das
  Ausblenden kaum zu sehen.
- **Inhalt** (Moritz, 18.11.2026): Logo, „A GAME BY ANIMO GAMES“, die Abschnitte CURRENT TEAM, PREVIOUS CONTRIBUTORS,
  THIRD-PARTY ASSETS und MADE WITH, je Eintrag Name und Rolle, dann die Lizenzen und „THANK YOU FOR PLAYING“ mit dem
  Schiff. Die Abschnitte stehen genauso oben in der README, eine Änderung braucht also beide (`CreditsTests`).
  Liberation Sans steht dabei, weil TextMesh Pro mit ihr fehlende Zeichen zeichnet (siehe „Texte“ in
  `texts-and-languages.md`), die Sounds von 2020 brauchen vorerst keine Nennung (Moritz, 18.11.2026).
- **Lizenzen:** die vollen Texte, die die Schriften (SIL Open Font License) und die Symbole (Feather: MIT, Lucide: ISC)
  in der App verlangen, mit den Copyright-Zeilen der vier Schriften. Sie stehen nur im Spiel und in den Dateien neben
  Schriften und Symbolen, je ein Text pro Absatz, so lässt die Maske die Absätze außerhalb des Ausschnitts weg. Gebaut
  wurden sie aus genau diesen Dateien. Von der Lizenz von Lucide gilt nur der ISC-Teil, die angehängte MIT-Lizenz
  betrifft die Symbole, die Lucide von Feather übernommen hat, Pokal und Blatt sind nicht darunter.
- **Das Display bleibt an** (seit v1.7.1): Der `CreditsScreen` stellt `Screen.sleepTimeout` auf `NeverSleep` und beim
  Verlassen zurück auf den Wert davor. Auf dem Handy ist das noch nicht geprüft.
- **Gemessen** im Editor: Draw Calls nur des UI 4 bis 5, je nach Stelle der Rolle. Der Canvas baut beim Rollen in jedem
  Frame neu, im Mittel 0,006 ms.

## Collectibles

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
