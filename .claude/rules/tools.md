---
paths:
  - "Space-Escaper/Packages/**"
  - "Space-Escaper/.vscode/**"
---

# Werkzeuge und Updates

- **Unity-CLI:** Sie steuert den laufenden Editor über das Paket `com.unity.pipeline` im Manifest, seit v1.7.0 in
  Version 1.2.0. Meldet die CLI, dass das Paket veraltet ist, hebt `unity pipeline upgrade` es an. Das ändert Manifest
  und Lock-Datei und gehört in einen eigenen Commit. Unity übernimmt es erst nach `unity command package resolve` oder
  wenn sein Fenster den Fokus bekommt. Seit 1.0.0 stehen die Befehle in Gruppen (`unity command script eval`, `test
  run`, `editor status` …), die Parameter in kebab-case. `unity command` listet die Gruppen, `unity command <Gruppe>`
  deren Befehle, `--help` dahinter die Parameter. `script eval` gibt den Rückgabewert direkt zurück, ein Fehler endet
  mit Exit-Code 6. Den Play Mode starten und beenden `unity command editor.playmode start` und `stop`, ob er läuft,
  zeigt `editor status` (`playMode`). Sind zwei Editoren offen, nennt `--project-path <Projektordner>` den gemeinten,
  sonst antwortet der, in dessen Projekt das Terminal steht. Ein einzelnes Paket ändert `unity command package add
  --name <Paket>@<Version> --confirm true`. Kam `--wait true` dazu, blieb es bei einer Probe ohne Änderung (gesehen mit
  der CLI 1.4.0).
- **VS Code** (seit v1.4.11): Das Paket „Visual Studio Editor“ (`com.unity.ide.visualstudio`, 2.0.31) hängt VS Code an
  Unity. Es fehlte vom Unity-6-Update am 17.01.2026 bis v1.4.10, so lange kannte VS Code die Unity-Typen nicht.
  - Unity schreibt nach Änderungen an Skripten oder Assemblies `Space-Escaper.slnx` und je Assembly ein `.csproj`
    (`SpaceEscaper`, `SpaceEscaper.Editor`, `SpaceEscaper.Tests.EditMode`, `SpaceEscaper.Tests.PlayMode`) nach
    `Space-Escaper/`. Alle sind erzeugt und von Git ignoriert. Von Hand neu schreiben: Preferences > External Tools >
    Regenerate project files. Bis v1.4.10 lag eine alte `.slnx` im Repo, die nur ein `Assembly-CSharp.csproj` nannte.
  - In VS Code braucht es die Unity-Erweiterung (`visualstudiotoolsforunity.vstuc`, empfohlen in
    `.vscode/extensions.json`), sie bringt C# Dev Kit mit. `dotnet.preferCSharpExtension` darf nicht auf `true` stehen,
    das schaltet C# Dev Kit ab. Bis v1.4.10 stand es so in `.vscode/settings.json`.
  - VS Code im Unity-Projektordner `Space-Escaper/` öffnen, so macht es Unity beim Doppelklick auf ein Skript oder über
    Assets > Open C# Project. Nur dort gelten `.vscode/settings.json` und „Attach to Unity“ (F5) aus
    `.vscode/launch.json`.
  - Prüfen ohne VS Code: `dotnet build Space-Escaper.slnx` in `Space-Escaper/` (.NET-SDK 10) baut alle vier Assemblies
    mit den Unity-Analyzern, die Ausgabe landet in `Temp/`. Stand v1.4.11: keine Fehler, keine Warnungen.
  - Die Analyzer liegen im Ordner der VS-Code-Erweiterung, ihr Pfad enthält deren Version. Nach einem Update der
    Erweiterung stimmt er erst wieder, wenn Unity die Projektdateien neu schreibt.
- **Recorder** (`com.unity.recorder` 5.1.8, seit v1.7.1, für den Trailer): nimmt den Play Mode als Film auf, mit
  gleichmäßiger Bildrate, auch wenn der Editor stockt, auf Wunsch mit Ton. Von Hand: Window > General > Recorder >
  Recorder Window. Die Qualität auf „Custom“ mit 40 Mbit/s stellen: „High“ gab in 1080 × 1920 nur 9, Felsen und Sterne
  verschmierten, sobald die Kamera schwenkte. Per Skript nimmt `Recordings/Ships/Scripts/flight_film.cs` einen kurzen
  Flug auf, ohne Ton und mit eigenem Spielstand. In einen Build kommen vom Paket 12 KB.
- **Project Auditor** (in Unity eingebaut, seine Regeln kommen seit Unity 6.7 aus dem Paket
  `com.unity.project-auditor-rules`, seit v1.7.1 im Projekt, nie im Build): `unity command diagnostics run_audit
  --output-path <Datei>.csv` startet ihn, `diagnostics audit_status` meldet nach wenigen Sekunden `completed`. Von Hand:
  Window > Analysis > Project Auditor.
  - **Stand 26.12.2026:** 339 Meldungen, keine ernste. Die 17 mit „Major“ gelten den Shadern von TextMesh Pro, die noch
    für die Built-in Pipeline geschrieben sind. Im UI laufen sie auch in URP.
  - **Meldet er, ist aber Absicht:** OpenGL ES statt Vulkan, Auto Sync Transforms, SFX mit „Preload Audio Data“ und
    „Decompress on Load“, `CoinGlow` ohne SRP Batcher und PixPal ohne Mipmaps.
  - **Verschoben auf v2.0** (Moritz, 27.12.2026): Managed Code Stripping steht auf „Low“, „Optimize Mesh Data“ und
    „Mipmap Stripping“ sind aus, der UI-Atlas ist zu 52 % leer (1 MB), und alle SFX sind in Stereo importiert.
- **Unity aktualisieren:** ab v1.7.0 immer mal wieder zwischendurch (Entscheidung 24.12.2026), auf die Version, die
  Unity empfiehlt (derzeit die LTS), mit allen Paketen in einem eigenen Commit. Zuletzt in v1.7.0 von 6000.6.0f1 auf
  6000.7.1f1.
  - **Erst in einer Kopie proben:** ein `git worktree` außerhalb des Projekts, dort mit der neuen Version importieren
    und testen. Der Pfad muss kurz sein, ab 260 Zeichen scheitern die Pakete, `subst` gibt einem tiefen Ordner einen
    eigenen Laufwerksbuchstaben. Nur den Spielstand teilt sich die Kopie mit dem echten Projekt. Ist dessen Editor zu,
    kommen genau die geprüften Dateien hinein.
  - **Vergleichen:** alle serialisierten Werte vorher und nachher, alle Tests, Bilder aller Screens, Warnungen in
    Konsole und Import-Log. In v1.7.0 waren von 329.510 Werten nur Versionsnummern, das iOS-Minimum und 8 Eckpunkte in
    `Vagor.blend` anders, das Spiel nutzt dort den FBX-Export. Crash-Stelle, Draw Calls und Dreiecke blieben gleich.
  - **Zu alte Formate** meldet Unity beim Import („below the supported minimum“). In v1.7.0 waren es 10 Dateien: Audio-,
    Physik- und 2D-Physik-Einstellungen und 7 Texturen der Explosion, Unity hat sie im heutigen Format neu geschrieben.
  - **Neue Dateien in `ProjectSettings/`** gehören ins Repo. `PackageManager.policy` legt seit 6.7 fest, welchen Paketen
    das Projekt vertraut, Unity will sie ausdrücklich dort.
  - **`Assets/TextMesh Pro/` zieht ein Update nicht nach,** der Ordner ist eine Kopie aus dem Paket `com.unity.ugui`
    (`Package Resources/TMP Essential Resources.unitypackage`, ein tar.gz mit einem Ordner pro GUID). Nach jedem Update
    vergleichen und nur die Shader übernehmen, `TMP Settings.asset` (darin seit v1.8.0 unser Style Sheet) und die
    Schrift bleiben unsere. In v1.7.0 waren drei Shader-Dateien noch vom Januar 2026. Im Shader aller Schriften
    (`TMP_SDF-Mobile.shader`) stand `#pragma enable_d3d11_debug_symbols`, und damit übersetzte Unity ihn auch für OpenGL
    ES 3 viel umständlicher: Ohne die Zeile ist er 39 % kleiner, pro Pixel 5 statt 11 Anweisungen, und alle Schriften
    sehen bitgleich aus. Auf dem Handy ist das nicht gemessen. Wer beim Vergleichen `LiberationSans SDF.asset` lädt, dem
    schreibt Unity die Datei beim nächsten Speichern ins neue Format um, ohne inhaltliche Änderung. Dann den Stand aus
    Git zurücklegen und neu importieren.
