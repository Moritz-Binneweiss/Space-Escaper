# Space Escaper

3-Lane Endless Runner für Android, Unity **6000.7.1f1** (6.7 LTS), URP 17.7.0. 2020 in Unity 2019.4 gebaut und im Play
Store veröffentlicht, heute ein Legacy-Projekt, das schrittweise modernisiert wird. Hobbyprojekt, kein Zeitdruck, Arbeit
passiert in unregelmäßigen Sessions. Ziel ist v2.0 als neuer Store-Eintrag, mit mindestens 60 FPS auf jedem Gerät.

## Regeldateien

Hier steht nur, was immer gilt. Alles Weitere liegt nach Themen in `.claude/rules/`. Claude Code lädt eine Regeldatei
von selbst, sobald es mit Read, Edit oder Write an eine Datei ihres Bereichs geht (`paths` oben in jeder Datei). Über
die Shell oder ein Skript im Editor passiert das nicht. **Vor der Arbeit an einem Thema also die passende Datei lesen.**

| Thema | Datei |
|---|---|
| C#-Stil, Umbenennen, statische Felder | `code-style.md` |
| Tests, Test-Menü, Unverwundbarkeit | `tests.md` |
| Ordner, Namen von Dateien und Objekten, Verschieben | `folders-and-names.md` |
| Szene, Strecke, Spawning, Floating Origin, Drehen, Tags, Maße | `scene.md` |
| Spielzustand, Ereignisse, Revive, Pause | `game-state.md` |
| Tempo, Kamera, Spurwechsel, Neigung, Rolle, Bewegung testen | `ship-flight.md` |
| Wischer, Tasten, Eingaben im Test | `input.md` |
| Spielstand, Preise, Neuinstallation testen | `save-data.md` |
| Hangar, Schiffsdaten, neues Schiff oder neue Familie | `shop.md` |
| Screens, Übergänge, Bewegungen, Einblendungen im Run | `ui.md` |
| Seitenverhältnisse, Tippflächen, Look der UI, Sprite Atlas | `ui-layout.md` |
| Sprachen, Zahlenformate, Schriften | `texts-and-languages.md` |
| Farbschemata | `colorways.md` |
| Achievements | `achievements.md` |
| Credits | `credits.md` |
| Collectibles: im Run, Übersicht, Seiten, Modelle, Glas | `collectibles.md` |
| UI-Umbauten prüfen, Bilder der Screens aufnehmen | `ui-checks.md` |
| Sounds, Musik, Mixer, Ableton-Projekt | `audio.md` |
| Vibration | `vibration.md` |
| Classic Mode, Look von 2020, was davon bleibt | `classic-mode.md` |
| Stil, Maße, Blender und Export neuer Modelle | `models.md` |
| Schiffe und Antriebsflammen | `ships.md` |
| Asteroiden, Münze und Münzstaub, Explosion | `asteroids.md`, `coin.md`, `explosion.md` |
| Himmel, Licht und Dunst, Hangar und Raumhafen | `sky.md`, `hangar-and-spaceport.md` |
| URP, Shader, MSAA, Auflösung, Bildrate | `rendering.md` |
| Texturen, Importgrößen, Paletten | `textures.md` |
| Messen auf dem Handy, Test-APKs | `measuring.md` |
| Git LFS, Assemblies, Projekteinstellungen | `unity-project.md` |
| Unity-CLI, VS Code, Recorder, Project Auditor, Unity aktualisieren | `tools.md` |
| Versionen, PRs, Tags, Releases, Play Store | `releases.md` |

- **Mitpflegen:** Nach jeder Änderung die Regeldatei ihres Themas nachziehen, vor allem Veraltetes korrigieren. Neues
  kommt dorthin, nicht hierher. Eine neue Regeldatei braucht `paths`, sonst lädt sie in jeder Sitzung, und eine Zeile
  oben.
- **Verweise** wie „Übergänge“ in `ui.md` meinen die Überschrift oder den fetten Anfang eines Punkts dort.
- **Bis v1.7.2** stand alles in dieser Datei: `git show v1.7.2:CLAUDE.md`.

## Aufbau

Repo-Root ≠ Unity-Projekt: das Unity-Projekt liegt in `Space-Escaper/`. Pfade wie `Assets/…` zählen hier und in den
Regeldateien ab dort.

- `Assets/Scripts/` - 116 Skripte im Namespace `SpaceEscaper`, in Ordnern nach Bereich. Einstiegspunkte:
  - `Game/GameManager.cs` (Spielzustand, auf seine Ereignisse hören fast alle anderen), `Game/RunScore.cs` (Score und
    Münzen eines Runs)
  - `Ship/PlayerMotor.cs` und `Ship/PlayerShip.cs` (das Schiff), `Ship/MobileInput.cs`, `Ship/ShipCatalog.cs`
  - `World/TileManager.cs` (Spawning), `World/CameraMotor.cs`, `World/Hangar.cs`
  - `UI/ScreenManager.cs` und je eine Komponente pro Screen (`UI/MainMenuScreen.cs` usw.)
  - `Save/SaveSystem.cs` und `Save/SaveData.cs`, `Audio/AudioSystem.cs`, `Achievements/AchievementTracker.cs`,
    `Collectibles/CollectibleSpawner.cs`, `Colorways/ColorwayManager.cs`, `Languages/LanguageManager.cs`,
    `ClassicMode/ClassicMode.cs`
- `Assets/Scenes/Game.unity` - **die einzige Szene**. Menü, Hangar und Gameplay laufen alle darin, „Exit“ lädt sie neu.
- `Assets/Tests/` und `Assets/Editor/` - Tests und Test-Menü.
- Alle übrigen Ordner in `Assets/` sind nach Asset-Typ sortiert, darin nach Gruppe (`Ships`, `Coin` …) und Neues nach
  Jahr (`2026/`). `TextMesh Pro/` und `Effects/EffectExamples/` sind Fremd-Pakete.
- `Recordings/` - Bau-Skripte für Modelle, Sounds, Prefabs und Bilder samt Vergleichsbildern. Git ignoriert den Ordner,
  und das bleibt so (Moritz, 29.12.2026).

## Arbeitsweise

- **Unity ist die Wahrheit beim Kompilieren.** VS Code zeigt echte Fehler samt Unity-Analyzern, ob das Projekt baut,
  entscheidet trotzdem Unity, etwa nach neuen Skripten, bevor es die Projektdateien neu geschrieben hat.
- Änderungen klein und fokussiert halten, lieber die Ursache beheben als das Symptom.
- Bestehende Struktur und Namensgebung nicht ohne Anlass umbenennen.
- Kein Gameplay-System entfernen oder umbenennen, ohne vorher alle Aufrufstellen zu prüfen. Vieles hängt über
  Inspector-Referenzen zusammen, nicht über Code-Aufrufe. Grep in den Skripten findet diese Verbindungen nicht,
  `Game.unity` und die Prefabs mitdurchsuchen.
- Keine destruktiven Git-/Dateioperationen ohne ausdrückliche Aufforderung.
- **Tests:** beim Arbeiten nur die, die zur Änderung gehören, alle zusammen vor dem Release einer Version.
- **Auf dem Handy** ausführlich erst kurz vor v2.0 testen (Entscheidung Oktober 2026), bis dahin reicht der Editor.
  Test-APKs nur bauen, wenn danach gefragt wird. Die letzte Stichprobe war v1.5.0, alles danach ist nur im Editor
  geprüft (Moritz, 24.12.2026: „erstmal nicht“).

## Was leicht schiefgeht

- **Szene und Assets hängen über Namen am Code.** Ein umbenanntes serialisiertes Feld verliert seine Werte, ein
  umbenanntes Feld in `SaveData` den Spielstand (`code-style.md`, `save-data.md`).
- **Dateien nur über Unity verschieben oder umbenennen** (`AssetDatabase.MoveAsset`), jede mit ihrer `.meta` committen.
- **`Game.unity` per Skript ändern:** vorher frisch laden, danach den Diff ansehen, gespeichert ist nur das Hauptmenü an
  (`scene.md`).
- **Statische Felder** überleben den Start des Play Mode. Jede Klasse setzt ihre in `ResetStaticState` zurück und trägt
  `[NoAutoStaticsCleanup]` (`code-style.md`).
- **`UnityEngine.Input` wirft zur Laufzeit,** alle Eingabe läuft über das Input System.
- **Ein neues UI-Element** braucht eine Rolle für seine Farbe (`ColorwayTint`), sein Text einen Schlüssel
  (`LocalizedText`) oder `UntranslatedText`, sein Bild einen Platz im Sprite Atlas. Zahlen schreibt kein Skript selbst
  mit `SetText`.
- **Kein Animator** für UI oder Drehen. Im UI baut er den Canvas in jedem Frame neu, auf der Strecke kostet jeder für
  sich. Dafür gibt es kleine Komponenten (`Easing`, `Spinner`).
- **Ein neuer Shader der Welt** krümmt mit `GetBend`, nimmt den Dunst mit `GetHaze` aus `Space.hlsl` und seine Werte aus
  den Ecken mit `centroid` (`rendering.md`).
- **Der Classic Mode zeigt nur, was es 2020 gab.** Neues bekommt dort keinen alten Look, sondern bleibt weg, und nichts,
  was zum Look von 2020 gehört, wird gelöscht (`classic-mode.md`).
- **Ein Build ändert zwei URP-Assets** in `Assets/Settings/`, nicht mit anderem zusammen committen (`rendering.md`).

## Unity-CLI

Sie steuert den offenen Editor (`tools.md`):

```bash
unity command editor status --project-path Space-Escaper
unity command test run --filter ShipCatalogTests --project-path Space-Escaper
unity command script eval --project-path Space-Escaper "return SpaceEscaper.SaveSystem.Data.Coins;"
```

## Sprache

Antworten auf Deutsch. Code, Bezeichner und Commit-Messages auf Englisch (bestehende Konvention: `add:`, `edit:`,
`fix:`, `refactor:`).

Keine langen Gedankenstriche (Geviert- und Halbgeviertstrich, U+2014 und U+2013), weder in Doku, Commits, PRs, Releases
und Tags noch in Antworten. Im Text steht stattdessen `-`, als Trenner in Titeln `|` (z. B. `v1.4.2 | Input System &
Engine Flame Fix`).
