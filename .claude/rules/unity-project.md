---
paths:
  - "Space-Escaper/ProjectSettings/**"
  - "Space-Escaper/Assets/**/*.asmdef"
  - "Space-Escaper/Assets/Scripts/AssemblyInfo.cs"
  - ".gitattributes"
  - ".gitignore"
---

# Unity-Projekt: Git, Assemblies und Einstellungen

## Git

- **Git LFS ist aktiv** (siehe `.gitattributes`), seit September 2026 aber **nur noch für echte Binärdateien**
  (Texturen, Audio, Meshes, Libraries). Unity-YAML wie `.unity`, `.prefab`, `.asset`, `.mat`, `.anim`, `.controller`
  liegt als Text im Repo und ist damit diffbar - das Projekt nutzt Force Text serialization. Diese Formate stehen
  bewusst auf `merge=binary`: Git würde bei einem Merge-Konflikt zeilenweise mischen und dabei kaputtes YAML erzeugen.
  Ein Konflikt soll deshalb hart fehlschlagen. Neue Textformate gehören **nicht** in LFS.
- **`.meta`-Dateien immer mit committen.** Nach einem Unity-Upgrade ändern sich massenhaft `.meta`-Dateien
  (serializedVersion-Bumps) - das ist normal und gehört in einen eigenen Upgrade-Commit, nicht vermischt mit
  inhaltlichen Änderungen.

## Assemblies

**Assembly Definitions** (seit v1.4.7): Alle Skripte liegen in der Assembly `SpaceEscaper`
(`Scripts/SpaceEscaper.asmdef`) statt in `Assembly-CSharp`, die Tests in `SpaceEscaper.Tests.EditMode` (seit v1.4.11 mit
`UnityEngine.UI` in den References, für `SceneTests`, seit v1.5.1 auch mit `Unity.TextMeshPro`, für `LayoutTests`) und
seit v1.4.11 `SpaceEscaper.Tests.PlayMode` (seit v1.5.3 mit `Unity.TextMeshPro`, für die Texte der Karte und der
Medaille, seit v1.7.3 mit `Unity.InputSystem`, für die Taste in `ShipTests`). Die PlayMode-Assembly gilt für alle
Plattformen, nur dann führt der Test Runner sie unter PlayMode. Das Test-Menü liegt seit v1.4.11 in
`SpaceEscaper.Editor` (`Editor/`, nur für den Editor). `Scripts/AssemblyInfo.cs` öffnet ihm und beiden Test-Assemblies
`internal` (`InternalsVisibleTo`). Was nur Tests und Test-Menü brauchen, etwa die Buttons der Screens,
`SaveSystem.LoadFrom` oder `ScreenManager.IsChanging`, ist deshalb `internal` statt `public`.

Test-Assemblies kommen an `Assembly-CSharp` nicht heran. Neue Skripte in `Scripts/` landen von selbst in `SpaceEscaper`.
**Nutzt ein Skript ein weiteres Paket**, gehört dessen Assembly in die References der `SpaceEscaper.asmdef`, sonst
findet der Compiler es nicht. Derzeit stehen dort `Unity.InputSystem`, `Unity.RenderPipelines.Core.Runtime` (für
`TestPanel`), `Unity.RenderPipelines.Universal.Runtime` (seit v1.7.1, für `AdaptiveResolution`), `Unity.TextMeshPro`
(seit v1.5.1, für die Texte der Screens) und `UnityEngine.UI`. Szene und Prefabs finden ihre Skripte über deren GUID,
der Umzug hat nichts gebrochen (geprüft: kein fehlendes Skript, alle 34 OnClick-Aufrufe finden ihre Methode).

## Einstellungen

- **Play Mode ohne Domain Reload** (seit v1.5.0): Project Settings > Editor, „When entering Play Mode“ steht auf „Reload
  Scene only“ (`m_EnterPlayModeOptions: 1` in `ProjectSettings/EditorSettings.asset`). Beim Start des Play Mode lädt
  Unity nur die Szene neu, alle Skripte nur noch nach dem Kompilieren. Gemessen in v1.5.0 im Editor: vom Start bis zum
  ersten Frame 0,07 statt 0,87 s, und die ersten gut 4 s liefen mit 60 statt rund 19 FPS, vermutlich weil nach einem
  Domain Reload der Code erst neu übersetzt wird (JIT).
  - **Statisches überlebt dafür den Start des Play Mode** und bleibt bis zum nächsten Kompilieren stehen: statische
    Felder und Events, Handler an statischen Ereignissen von Unity und vom Editor, `AppDomain`-Daten und Änderungen an
    der Player Loop (die letzten beiden geprüft in v1.5.0). Unsere Klassen setzen ihre statischen Felder deshalb selbst
    zurück (siehe `code-style.md`), sonst liefe etwa ein Handler aus dem letzten Play Mode weiter. Wer zum Testen die
    Player Loop oder Ereignisse von Unity ändert, stellt sie danach wieder her, wie `PlayModeTest` in `TearDown`.
  - **Editor-Code mit `[InitializeOnLoad]`** läuft nur noch nach dem Kompilieren, nicht bei jedem Start des Play Mode.
    Was bei jedem Start passieren soll, hängt an `EditorApplication.playModeStateChanged`: `EnteredPlayMode` kommt im
    ersten Frame, nach den `Awake` der Szene. So setzt das Test-Menü den Haken „Invincible“, bis v1.4.13 tat es das im
    statischen Konstruktor.
  - **Test Framework mindestens 1.9.0:** In 1.8.0 fanden PlayMode-Tests ohne Domain Reload nur im ersten Lauf nach dem
    Kompilieren ihre Tests, jeder weitere meldete 0 von 0. Unity hat das in 1.9.0 behoben (`PlayerTestAssemblyProvider`
    verwirft seine Liste jetzt beim Start des Play Mode), unser Umweg `TestFrameworkFix.cs` ist seit v1.7.0 weg. Geprüft
    mit zwei Läufen hintereinander, beide fanden alle Tests.
  - Mit Domain Reload läuft der Code genauso, die Einstellung lässt sich jederzeit zurückstellen.
- **Garbage Collection inkrementell** seit v1.4.12 (Player Settings > Other Settings > „Use incremental GC“, Unitys
  Standard für neue Projekte, hier war es aus). Der GC räumt dann in kleinen Schritten über mehrere Frames auf, statt
  das Spiel für einen ganzen Durchlauf anzuhalten. Bei 60 FPS hat ein Frame 16,7 ms, ein voller Durchlauf kann darüber
  liegen und ruckeln. Wie oft der GC überhaupt läuft, hängt daran, wie viel das Spiel pro Frame neu anlegt. Gemessen in
  v1.5.0 auf dem Handy: 48 bis 134 Byte pro Frame, im Run ein Durchlauf pro Minute, keiner über 3 ms (siehe
  `measuring.md`).
- **Diagnosedaten bleiben aus.** Unity 6.7 sammelt sie in Projekten mit Unity Cloud von selbst, das Update hatte sie
  hier eingeschaltet. Der Schalter „Diagnostic Data Collection“ gehört zum Build-Profil, der des Android-Profils liegt
  nur in `Library/`: Nach einem frischen Clone oder ohne `Library/` ist er wieder an und muss vor dem ersten Build aus
  (Build Profiles oder `EngineDiagnosticsSettings.enabled = false`). Für v2.0 braucht es ein Build-Profil im Repo, in
  dem er aus ist.
- **Compile API Level** (Player Settings, neu in 6.7): gegen welche Android-Version Unity baut, getrennt vom Target API
  Level. Seit v1.7.0 steht es auf „Automatic (Highest Installed)“, dem Standard in neuen Projekten, und nimmt
  Plattform 36. Das Update hatte es auf das Ziel gesetzt, 29. Damit brach jeder Build sofort ab: Unity verlangte genau
  Plattform 32, installiert sind 34, 36 und 37. Geprüft mit einem kleinen Testprojekt mit unseren Player Settings, die
  ganze APK ist seit Unity 6.7 noch nicht gebaut. Ob unsere Skripte für Android kompilieren, zeigt ohne APK in wenigen
  Sekunden `PlayerBuildInterface.CompilePlayerScripts` mit `BuildTarget.Android`, so zuletzt geprüft am 29.12.2026 in
  v1.7.3. Tests im Editor merken nicht, wenn `UnityEditor` außerhalb von `#if UNITY_EDITOR` steht.
- **App-Icon auf Android:** Unity 6 nimmt dafür nur die Android-Icons der Player Settings, nicht das Default Icon.
  Fehlen sie, steckt das Unity-Logo in der APK, so vom Wechsel auf Unity 6 bis v1.4.4. Bei `minSdkVersion` 26 gibt es
  nur noch adaptive Icons, die das Handy rund oder abgerundet eckig zuschneidet. Sichtbar ist nur die Mitte, 72 von 108
  dp. `Branding/AppIconAdaptive.png` ist deshalb `AppIcon.png` mit dunklem Rand (768 statt 512 px) und steckt in beiden
  Ebenen, so bleibt das ganze Schiff sichtbar. Beide Bilder sind unkomprimiert importiert, `AppIcon` dient weiter als
  Default Icon und TV-Banner. Das graue Unity-Icon (96 px), das daneben noch in der APK liegt, ist nur der Ersatz für
  Android vor 8 und wird nie angezeigt. Ein echtes adaptives Icon mit getrennten Ebenen kommt mit dem neuen Branding
  (v1.9.1).
- **Keine Define-Symbole** in den Player Settings (seit v1.4.12). Bis dahin standen dort für 19 Plattformen Überbleibsel
  entfernter Pakete, für Android `CROSS_PLATFORM_INPUT` und `MOBILE_INPUT` (Standard Assets),
  `UNITY_POST_PROCESSING_STACK_V2`, `SENTIS_ANALYTICS_ENABLED` und `APP_UI_EDITOR_ONLY`. Kein Code las sie, weder in
  `Assets/` noch in den Paketen. Ebenso weg ist der Eintrag `com.unity.dt.app-ui` in den Build Settings, er zeigte auf
  ein gelöschtes Asset. Ein neues Symbol nur zusammen mit Code, der es liest.
