---
paths:
  - "Space-Escaper/Assets/Tests/EditMode/LayoutTests.cs"
  - "Space-Escaper/Assets/Tests/PlayMode/ScreenTests.cs"
---

# UI-Umbauten prüfen und Bilder aufnehmen

**UI-Umbauten prüfen:** Im Play Mode alle Zustände über die echten Buttons durchklicken und pro Zustand die sichtbaren
Grafiken auflisten, mit Rechteck auf dem Bildschirm, Farbe, Bild und Text, vorher und nachher. Ob ein Klick ankommt,
zeigt `EventSystem.RaycastAll` in der Mitte jedes Buttons, `onClick.Invoke()` umgeht das Raycasting. Ein Screen, der im
selben Frame eingeschaltet wurde, nimmt noch keine Raycasts an, seine Grafiken haben bis zum ersten Zeichnen keine Tiefe
(`depth` -1), also einen Frame später prüfen. Neu gebaute Canvases zählt ein `ProfilerRecorder` auf `Canvas.BuildBatch`
in der Kategorie `UI Render`. Mit einem `ProfilerMarker` desselben Namens zählt er immer 0, der legt einen eigenen an.
So in v1.4.10: 16 Zustände gleich, alle 53 Klicks kommen an. Zum Abschluss von v1.5.1 kamen alle 41 Tipps eines
Durchlaufs durch alle Zustände an, nach jedem Wechsel des Screens in einem neuen Aufruf von `script eval`. In v1.5.3
prüfen die Achievements die PlayMode-Tests über die echten Buttons (siehe `tests.md`), ihre vier Zustände Bilder einer
Kopie der UI in einer Vorschau-Szene wie in `LayoutTests`, in der die Einträge per `AchievementEntry.Show` jeden Zustand
bekommen. In v1.5.2 prüfte die Achievements ein Durchlauf mit 6 Tipps aus dem Hauptmenü (einer auf CLAIM) und einem
Wischer, die Collectibles einer mit 6 Tipps (ein Finger auf einer Kachel trifft nichts), die Credits einer mit 11 Tipps
aus Hauptmenü und Pause, dem Neubeginn am Ende und einem Wischer: `ExecuteEvents` mit `initializePotentialDrag`,
`beginDragHandler`, `dragHandler` und `endDragHandler` auf dem Ausschnitt, die Strecke in Pixeln ist die in Einheiten
mal `scaleFactor` des Root-Canvas.

**Texte** vergleicht man an ihren Glyphen: TextMesh Pro rechnet sie aus `textInfo.characterInfo` (Ursprung, Grundlinie,
Skalierung und Maße der Glyphe, die Eckpunkte dort enthalten das Padding des Atlas), ein Legacy-`Text` hatte sie in
`cachedTextGenerator.verts`.

**Draw Calls nur des UI:** im Play Mode alle Kameras auf `cullingMask` 0 mit einfarbigem Hintergrund stellen und je
Screen `UnityStats.drawCalls` lesen (`batches` hat Unity 6.6 dort nicht), so in v1.5.1 für den Atlas und zum Abschluss.
Leiste und Banner im Run schaltet die Spielanzeige gleich wieder aus, wenn nur der Screen gezeigt wird: Für die Messung
ihre Endzeit im `GameMenuScreen` vorstellen, bei stehender Zeit bleiben sie dann an.

**Andere Seitenverhältnisse:** das Game-Fenster im Play Mode auf eine feste Auflösung stellen (siehe „Bilder vorher und
nachher“ in `rendering.md`) oder auf den Device Simulator umschalten, nur dort gibt es eine Safe Area. Aus `eval` geht
beides per Reflection: `GameView.SetCustomResolution`, `PlayModeView.SwapMainWindow` (Game-Fenster zum Simulator und
zurück, wie das Dropdown im Reiter) und `DeviceSimulatorMain.deviceIndex`, auch im laufenden Play Mode. `ScreenCapture`
nimmt dort in der Auflösung des Geräts auf. Vorsicht beim Vergleichen: Wechselt die Auflösung, während ein Screen an
ist, behalten seine Texte die Kantenglättung der alten Auflösung, bis sich das Layout um sie ändert. Aus- und
Einschalten reicht nicht (gesehen in v1.5.1 im Hauptmenü, die Zahlen wurden weich). Erst die Auflösung setzen, dann den
Screen zeigen.

**Bilder mitten in einer Bewegung** (v1.5.5): Den Editor anhalten und einen Frame weitergehen (`EditorApplication.Step`)
half nicht, `capture game_view` und `ScreenCapture` zeigten dann den Frame davor. Was ging: im selben Aufruf von `script
eval` die Bewegung starten, ihre Zeit per Reflection auf die gewünschte Stelle setzen (`m_motionTime` im
`ScreenManager`, `m_time` in `Curtain`, `m_slideTime` im `Hangar`, `m_startTime` eines `DropEffect`) und
`ScreenCapture.CaptureScreenshot` rufen, das am Ende des nächsten Frames aufnimmt. Was in der Zeit des Spiels läuft
(Plattform, Einblendungen im Run), verlangsamt `Time.captureDeltaTime`, Übergänge und Blende nicht, sie laufen in
unskalierter Zeit.

**Bilder aller Screens in beiden Sprachen** (v1.6.0, 1080 × 2400 über `GameView.SetCustomResolution` per Reflection,
danach `selectedSizeIndex` zurück und die Größe mit `RemoveCustomSize` entfernen): Die Wahl einer Sprache speichert
sofort, die Bilder nehmen deshalb einen eigenen Spielstand wie die PlayMode-Tests. Eine vorbereitete `SaveData.json` in
einem Ordner unter `Application.temporaryCachePath`, `SaveSystem.LoadFrom` per Reflection, dann die Szene neu laden. Der
echte Spielstand blieb unberührt (Hash vorher und nachher gleich). Das `AudioSystem` überlebt das Neuladen mit den
Reglern des echten Spielstands, die Settings zeigen dessen Werte, bis man sie setzt (`SetMusicVolume`). Ebenso überlebt
`PlayerMotor.IsInvincible`, der Schalter steht nach einem Run mit Haken in den Settings an. Leiste und Popup im Run
stehen 2,5 s, kürzer, als ein paar Aufrufe der CLI dauern: ihre Endzeit vorstellen (`m_highscoreBarEndTime`,
`m_achievementPopupEndTime`, `m_collectiblePopupEndTime` im `GameMenuScreen`) und `Time.timeScale` auf 0, dann
aufnehmen. Die Credits stehen mit `m_speed` 0 in der `CreditsRoll`, die Rolle an der Stelle, die `anchoredPosition`
ihres Inhalts setzt.

**Ohne Play Mode und ohne die Welt dahinter** (seit v1.7.3) nimmt `ui_shots.cs` in 2 s jeden Screen in jeder Sprache an
einer Kopie der UI auf und schreibt zu jedem Text, wie hoch er steht. Die Collectibles zeigt es einmal ohne und einmal
mit allen Funden, ihre Seite je einmal mit Logbuch, Karte und Pflanze. `ui_compare.py` vergleicht zwei solche Läufe, vor
und nach einem Umbau. `score_steps.cs` misst in einem Run, ob der Score beim Zählen über 1.000 an seinem Platz bleibt.
Alle drei liegen in `Space-Escaper/Recordings/UI/Scripts/`, den Ordner ignoriert Git. Das Fundstück auf seiner Seite
fehlt dort, es steht nicht im UI, sondern vor einer eigenen Kamera. `page_shots.cs` (`Recordings/Collectibles/Scripts/`)
nimmt Hauptmenü, Übersicht und Seiten deshalb im echten Spiel auf, stumm und mit eigenem Spielstand.
