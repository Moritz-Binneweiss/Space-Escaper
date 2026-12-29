---
paths:
  - "Space-Escaper/Assets/**/*.cs"
  - ".editorconfig"
---

# Code-Stil

Seit v1.4.5 folgen alle Skripte dem Unity-Styleguide „Use a C# style guide for clean and scalable game code“
(Unity-6-Ausgabe, 2025, PDF über unity.com/resources/c-sharp-style-guide-unity-6). Wo er die Wahl lässt, gilt hier:

- **Namespace** `SpaceEscaper` für alle Skripte. In `unity command script eval` deshalb `SpaceEscaper.GameManager` usw.
  schreiben. Veraltete APIs meldet `script eval` seit dem Update auf Unity 6.7 nur noch als Warnung, etwa
  `FindObjectsByType` mit `FindObjectsSortMode`. Was Unity schon gesperrt hat, etwa `GetInstanceID` (jetzt
  `GetEntityId`), kompiliert nicht.
- **Namen:** private Felder `m_camelCase`, private statische Felder `s_camelCase`, Konstanten `k_PascalCase`, Typen,
  Methoden und Properties PascalCase, lokale Variablen und Parameter camelCase. Booleans beginnen mit einem Verb
  (`m_isMusicMuted`, `HasSwipedLeft`), Methoden auch (`OpenHangar` statt `HangarOn`). Keine Abkürzungen außer in Mathe
  (`k_VolumeRangeDb`).
- **Keine öffentlichen Felder.** Was im Inspector stehen soll, ist `[SerializeField] private` (Attribut in derselben
  Zeile), andere Klassen lesen über Properties (`public bool IsMusicMuted => m_isMusicMuted;`).
- **Strings als Konstanten** oben in der Klasse: Animator-Trigger, Tags, Szenenname, Dateiname des Spielstands. Die
  Werte selbst sind Daten und bleiben, wie sie sind (etwa der Tag `Obstacle` oder `SaveData.json`), sonst brechen
  Prefabs und Spielstände.
- **Formatierung:** Allman-Klammern, 4 Leerzeichen, Klammern auch um einzelne Anweisungen, eine Deklaration pro Zeile,
  `private` immer ausgeschrieben, `switch` mit `default`, Zeilen höchstens 120 Zeichen, UTF-8 ohne BOM, LF. Die
  `.editorconfig` im Repo-Root hält das für die IDE fest.
- **Reihenfolge in der Klasse:** Konstanten, serialisierte Felder, private Felder, Properties, Events, Unity-Methoden
  (`Awake`, `Start`, `Update` …), öffentliche Methoden, private Methoden.
- **Events** (seit v1.4.13, das erste ist `FloatingOrigin.WorldShifted`) wie im Styleguide: `event Action<…>`, benannt
  als Verbphrase, im Partizip für „danach“ (`WorldShifted`). Ausgelöst wird es in einer Methode mit `On` davor
  (`OnWorldShifted`), Handler heißen `Subjekt_Event` (`FloatingOrigin_WorldShifted`). An- und abmelden in `OnEnable` und
  `OnDisable`.
- **Statische Felder setzen sich selbst zurück** (seit v1.5.0), denn der Editor startet den Play Mode ohne Domain Reload
  (siehe „Play Mode ohne Domain Reload“ in `unity-project.md`). Jede Klasse leert ihre statischen Felder, Events und
  Properties in einer Methode `ResetStaticState` mit
  `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]`, in Komponenten vor `Awake`. Die
  ruft Unity beim Start des Play Mode als Erstes auf, vor dem Laden der Szene. Konstanten und `static readonly`-Werte
  bleiben, wie sie sind, eine `static readonly`-Liste wird geleert (`SpinManager`). Ein neues statisches Feld gehört mit
  hinein, sonst meldet es `StaticFieldTests`. Unity 6.7 hat dafür etwas Eigenes, `[AutoStaticsCleanup]`, und warnt vor
  jedem statischen Feld ohne dieses oder das Gegenstück (UAL0010, UAL0013). Unsere Klassen räumen selbst auf und tragen
  deshalb seit v1.7.0 `[NoAutoStaticsCleanup]` aus `Unity.Scripting.LifecycleManagement`. Eine neue Klasse mit
  statischen Feldern bekommt beides, die Methode und das Attribut.
- **Kommentare** erklären das Warum, nicht das Was. `/// <summary>` nur an öffentlichen Membern, wo der Name nicht
  reicht, `[Tooltip]` statt Kommentar an serialisierten Feldern. Kein auskommentierter Code, keine `#region`, keine
  Trennlinien und keine Tagebuch-Kommentare („früher war …“), das gehört in die Commits.
- **Spiellogik an die Zeit binden, nicht an Frames:** Bewegung mit `Time.deltaTime`, Abläufe mit `Time.time`. Vorsicht
  bei Glättungen, die pro Frame den Anteil `k × Time.deltaTime` der Reststrecke schließen: Sie hängen trotzdem an der
  Bildrate, umso stärker, je größer `k` ist, und schießen ab `k × Time.deltaTime` > 1 übers Ziel hinaus. Bildratenfest
  ist der Anteil `1 - Mathf.Exp(-k * Time.deltaTime)`. So glättet seit v1.4.9 `CameraMotor`, bis dahin wich der Abstand
  der Kamera zum Schiff zwischen 30 und 60 FPS um 1,4 % ab.

## Umbenennen

**Umbenennen ist hier gefährlich**, weil Szene und Assets über Namen am Code hängen:

- **Serialisierte Felder:** Unity speichert Werte unter dem Feldnamen. Ein umbenanntes Feld verliert seine
  Inspector-Werte, außer es bekommt vorübergehend `[FormerlySerializedAs("alterName")]`. Danach die Szene speichern,
  betroffene Assets neu schreiben lassen und das Attribut wieder entfernen. Prefabs dabei lieber per Text anpassen:
  Unity 6.6 schreibt ältere Prefabs beim Speichern komplett im neuen Format, das gibt große Diffs ohne inhaltliche
  Änderung. Aus dem `Playership.prefab` kamen Modelle und Flammen in v1.4.8 deshalb per Text heraus. Wechselt ein Feld
  den Typ, etwa von `GameObject` zu einer Komponente (`Coin.m_dustVfx` in v1.7.0), braucht die Referenz im Prefab die
  fileID der Komponente. Erst das Skript kompilieren lassen, dann das Prefab ändern, sonst warnt Unity in jedem Prefab
  damit.
- **Buttons hängen seit v1.5.0 nicht mehr am Namen:** Jeder Screen verbindet seine Buttons im Code (siehe `ui.md`), ein
  Umbenennen prüft also der Compiler. Bis v1.4.13 standen 23 OnClick-Aufrufe als Methodenname in `Game.unity`, ein
  umbenannter Button tat dann einfach nichts. Steht doch wieder ein Aufruf in der Szene, meldet ihn `SceneTests`, er
  liefe zusätzlich zum Code.
- **Klassen von Komponenten:** Datei und Klasse heißen gleich. Umbenennen über `AssetDatabase.RenameAsset`, dann bleibt
  die GUID, und jede Komponente in Szene und Prefabs findet ihr Skript. Den Eintrag `m_EditorClassIdentifier`
  (`SpaceEscaper::SpaceEscaper.Klasse`) schreibt Unity 6.6 an vorhandenen Komponenten dabei nicht neu, er behält den
  alten Namen. Per `SerializedObject` nachziehen, so in v1.5.0 beim Umbenennen von `AudioSettingsMenu` in
  `SettingsScreen`.
- **Felder in `SaveData`:** Ihre Namen sind die Schlüssel in der Spielstand-Datei, siehe `save-data.md`.
- **Absichern:** vor dem Umbau alle serialisierten Werte dumpen und hinterher vergleichen. So lief v1.4.5: 627 Werte,
  alle gleich. Seit v1.4.11 findet `SceneTests` fehlende Skripte und leere Referenzen von selbst. Ob die Werte gleich
  geblieben sind, zeigt weiter nur der Vergleich.
