---
paths:
  - "Space-Escaper/Builds/**"
---

# Messen auf dem Handy

Seit v1.5.0 gibt es Messwerte vom Handy, bisher von einem Gerät: Pixel 9 Pro (Android 17, Tensor G4 mit Mali-G715),
960×2142 bei „High resolution“, Display mit 60 bis 120 Hz. Mehr Handys kommen mit den Tests vor v2.0 (siehe
`CLAUDE.md`).

**Stand v1.5.0** (Messbuild, Menü, Hangar und Run, dazu ein Run über 10 Minuten):

- 60,0 FPS überall. Am Display kamen 0 bis 0,03 % der Frames zu spät an.
- Der Main Thread arbeitet in Menü und Hangar 5,5 ms, im Run 6,2 bis 7,3 ms, mit dem Tempo steigend, von 16,7 ms pro
  Frame. Die GPU braucht 5,5 bis 7 ms (abgelesen in den Läufen mit Vulkan und mit Multithreaded Rendering, siehe unten).
  Draw Calls: Menü 11, Hangar 12, Run 195.
- GC: 48 bis 134 Byte pro Frame, im Run ein inkrementeller Durchlauf pro Minute, keiner über 3 ms, Heap höchstens 4,5
  MB. Am meisten legt das Input System selbst an, dann der `TileManager` (jeder Abschnitt per `Instantiate`, der alte
  per `Destroy`, kein Pool), der Münzstaub und der Score-Text. Der Score-Text seit v1.5.1 nicht mehr (siehe „Texte“ in
  `texts-and-languages.md`), der Münzstaub entsteht seit v1.7.0 nur noch einmal pro Run, beides auf dem Handy noch nicht
  nachgemessen.
- Speicher über 10 Minuten ohne Anstieg. Der Release-Build belegt 313 bis 316 MB (PSS), v1.4.5 belegte 365 bis 373 MB,
  vor allem wegen der Texturen aus v1.4.12. Die APK hat 68,2 statt 73,0 MB.
- Nach 10 Minuten GPU 42 bis 43 °C, Gehäuse 34 °C, keine Drosselung.
- Die Font-Textur baut sich im Run bei fast jeder neuen Score-Zahl neu auf, bis 8-mal pro Sekunde, je 0,2 bis 0,4 ms
  (`Font.CacheFontForText`), im Menü nie. Seit v1.5.1 sind alle Texte TextMesh Pro: Im Editor lief
  `Font.CacheFontForText` in einem Run von 800 Frames kein einziges Mal mehr, vorher 126-mal in 53 Frames.

**Die Bildausgabe hat zwei Phasen.** Zeitweise wartet der Main Thread in jedem Frame 2 bis 3,5 ms im Blit auf einen
freien Bildpuffer statt in `WaitForTargetFPS`, und ein Bild braucht vom Abschicken bis aufs Display rund 37 statt 24 ms.
FPS bleiben 60. In den Messungen war das 22 bis 41 % der Zeit so, eingeleitet von einem Frame mit langem Blit.
Frame-Zeiten deshalb nicht direkt vergleichen, sondern die Arbeit: PlayerLoop minus `WaitForTargetFPS` minus
`Graphics.PresentAndSync`.

**Entschieden in v1.5.0** (Oktober 2026), jede Einstellung einzeln gegen denselben Messbuild gemessen:

| Einstellung | bleibt | gemessen |
|---|---|---|
| Blit Type | „Always“ | „Auto“ spart den Blit, aber das Warten wandert in den Render von URP, und die Bildfolge wird unruhig: 0,56 % der Frames kamen zu spät aufs Display |
| Optimized Frame Pacing | aus | hält die Bildausgabe gleichmäßig bei 25 ms. Unitys Frame-Zeiten und damit `Time.deltaTime` schwanken dafür stärker (99 % unter 22 bis 25 statt 18 ms), ob man das sieht, ist nicht geprüft |
| Multithreaded Rendering | aus | Main Thread im Run 6,4 statt 7,9 ms beschäftigt, aber jedes Bild kommt einen Frame später aufs Display (über 30 statt 24 ms). Zusammen mit Frame Pacing wieder 25 ms |
| Grafik-API | nur OpenGL ES 3 | Vulkan zeigte das Bild fehlerfrei, Main Thread 7,0 statt 7,9 ms, aber wie Multithreaded Rendering einen Frame später (rund 36 ms) |
| Run In Background | an | aus rendert das Spiel bei heruntergezogener Leiste nicht mehr (an: 60 FPS hinter der Leiste), die Auto-Pause greift trotzdem. Gilt aber auch im Editor, siehe unten |
| Frame Timing Stats | an | brauchen der Rendering Debugger („Display Stats“) und die Messung, vor v2.0 entscheiden |

- Frame Pacing, Multithreaded Rendering und Vulkan kommen mit den Tests auf mehr Handys vor v2.0 wieder auf den Tisch,
  am ehesten zusammen. Auf Displays mit 90 Hz braucht es Frame Pacing nicht, dort bittet das Spiel seit v1.7.1 selbst um
  60 Hz (siehe „Bildrate“ in `rendering.md`). Multithreaded Rendering war für Android schon im ersten Stand des Repos
  aus (`mobileMTRendering` nennt nur iPhone und tvOS), Unity hat es in neuen Projekten an.
- **„Run In Background“** steht in den Player Settings für alle Plattformen, auch für den Editor: Laut Unity-Forum hält
  der Editor den Play Mode dann an, sobald er den Fokus verliert, und die CLI-Tests laufen oft mit Unity im Hintergrund.
  Geprüft ist das nicht, beim Versuch in v1.5.0 hatte Unity den Fokus, und beide Einstellungen liefen gleich. Nur fürs
  Handy ginge es im Code (`Application.runInBackground`), ob Android den Wert zur Laufzeit übernimmt, ist nicht geprüft.

**So misst man** (Stand v1.5.0):

- **Messbuild:** Development Build mit Autoconnect Profiler und der Managed Code Variant „Checked“, sonst fehlen
  Test-Panel und der Haken „Invincible“ (siehe `tests.md`). Damit die Player Settings auf Release bleiben, ein eigenes
  Build-Profil als Kopie des Android-Profils anlegen, mit einem Player-Settings-Override und darin „Checked“. Per `eval`
  geht das über `BuildProfileDataSource.DuplicateAsset`, `BuildProfileModuleUtil.CreatePlayerSettingsFromGlobal` und
  `SerializePlayerSettings` (alle intern, per Reflection, `BuildProfile.CreateBuildProfile` scheitert aus `eval`), dann
  bei aktivem Profil `PlayerSettings.SetManagedCodeVariant`, das schreibt in den Override. Bauen mit `unity command
  build run --output-path Builds/<Name>.apk --profile-name <Name> --options '["Development","ConnectWithProfiler"]'
  --confirm true`: Das Kommando aktiviert das Profil, nimmt Development und Profiler aber nur aus `--options`, als
  JSON-Array.
- **Danach aufräumen:** `BuildProfile.SetActiveBuildProfile(null)`, das Profil samt dem Ordner löschen, den Unity dafür
  anlegt (`Assets/Settings/Build Profiles`, bis v1.7.2 lag er leer im Projekt und seine `.meta` allein im Repo), und die
  URP Global Settings zurücksetzen. Der Override ist eine vollständige Kopie der Player Settings und veraltet mit der
  nächsten Änderung dort, etwa der `bundleVersion`. Mess-Builds schreiben außerdem `RenderingDebuggerRuntimeResources`
  in die Global Settings, das gehört nicht ins Repo.
- **Profiler über USB:** `adb forward tcp:34999 localabstract:Unity-com.ANIMOGames.SpaceEscaper`, dann im Editor
  `ProfilerDriver.DirectIPConnect("127.0.0.1:34999")`. `adb` liegt im Android-SDK des Editors
  (`…/PlaybackEngines/AndroidPlayer/SDK/platform-tools/`).
- **Profiler per Unity-CLI** (seit v1.7.0, bisher nur im Editor ausprobiert, noch nicht mit dem Handy), alles unter
  `unity command diagnostics`: `profiler_targets` zeigt, womit er sich verbinden kann, `profiler_connect --target` wählt
  das Ziel. `profiler_record --frames 300 --output-path <Datei>.data` nimmt auf, bis `profiler_record_status`
  `completed` meldet. `profiler_session --capture <Datei>.data --confirm true` öffnet die Aufnahme und nennt ihre
  `sessionId`, damit lesen `profiler_summary`, `profiler_markers --filter PlayerLoop --sort total` und
  `profiler_counters --counters "Draw Calls Count"` sie aus. Am Ende `profiler_close --session all`. Von Hand: Window >
  Analysis > Profiler (Strg+7).
- **Im Editor misst der Profiler den Editor mit:** Draw Calls, Dreiecke, Speicher und Garbage enthalten Scene View und
  Fenster. Brauchbar ist dort nur die Arbeit des Spiels, PlayerLoop minus `WaitForTargetFPS`. Vor dem Remaster
  (24.12.2026) waren das im Menü 1,3 ms und im Run 1,6 ms pro Frame.
- **Memory Profiler** (`com.unity.memoryprofiler` 1.2.2, am 26.12.2026 einmal benutzt und wieder entfernt, denn ein Teil
  des Pakets käme in jeden Build): In Menü, Hangar und Run liegen dieselben 74 Meshes, 58 Texturen und 23 Sounds im
  Speicher, im Run kommen nur Felsen, Münzen und Texte dazu, und nichts bleibt liegen. Auf Android belegen sie gerechnet
  14,6 MB (die Modelle von 2020 waren 31,6), 7,6 und 1,7 MB. Auf dem Handy ist das nicht gemessen. Aufnehmen geht auch
  ohne das Paket, mit `unity command diagnostics memory_snapshot`, zum Auswerten braucht es das.
- **Android misst selbst,** auch in Release-Builds: `dumpsys SurfaceFlinger --timestats` (wann jedes Bild am Display
  ankam), `dumpsys meminfo com.ANIMOGames.SpaceEscaper` (Speicher als PSS) und `dumpsys thermalservice` (Temperaturen,
  Drosselung).
- **APK-Größe** aus den Einträgen der APK zählen, nicht aus der Dateigröße: Inkrementelle Builds lassen bis 20 MB Lücken
  in der Datei. Ein Messbuild (123 MB) ist nicht mit der Release-APK vergleichbar.
- **Spielen per adb:** `adb shell input tap x y` auf Punkte, die man pro Handy und Auflösung aus einem Screenshot
  abliest (`adb exec-out screencap -p`). Für Runs über Minuten den Haken „Invincible“ setzen und in den
  Entwickleroptionen „Wach bleiben“ an, das Spiel hält das Display nur in den Credits wach. Eine Benachrichtigung oben
  fängt Taps ab, vorher `adb shell cmd statusbar collapse`. Ob ein Tap ankam, per Screenshot prüfen: In v1.5.0 ging
  einmal auch ohne Benachrichtigung einer verloren.
- **Vergleichen:** Varianten erst messen, wenn das Handy wieder auf Ruhetemperatur ist (am Ladekabel GPU rund 43 °C),
  und die Basis zur Gegenprobe noch einmal. Die GPU-Zeit aus Frame Timing taugt nicht als absolute Zahl: Die GPU taktet
  herunter, bis ihre Arbeit gerade in den Frame passt (im Basis-Build 16 bis 20 ms).
- **Im Log** (`adb logcat -s Unity`) steht beim Start ein `ClassNotFoundException` für
  `com.google.android.play.core.assetpacks.AssetPackManager`: Unity sucht Play Asset Delivery, das Spiel nutzt es nicht.
  Ähnliches meldeten laut Unity auch leere Projekte, das Spiel läuft danach normal.

## Test-APKs

**Test-APKs** baut die Unity-CLI asynchron: `unity command build run --output-path Builds/<Name>.apk --confirm true`,
danach `unity command build status` abfragen, bis es `completed` meldet. Vorher den Play Mode beenden. Die Einstellungen
kommen aus den Player Settings (IL2CPP für ARMv7 und ARM64, Debug-Signatur), ein Build dauert rund 6 Minuten.
`Space-Escaper/Builds/` ist von Git ignoriert, der Ordner `…_BackUpThisFolder_ButDontShipItWithYourGame` neben der APK
enthält nur Debug-Symbole. Ein Build ändert zwei URP-Assets, siehe `rendering.md`. Messbuilds und wie man auf dem Handy
misst, stehen oben.
