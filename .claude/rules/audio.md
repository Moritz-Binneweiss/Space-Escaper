---
paths:
  - "Space-Escaper/Assets/Audio/**"
  - "Space-Escaper/Assets/Scripts/Audio/**"
  - "Space-Escaper/Assets/Scripts/UI/ButtonClickSound.cs"
  - "Space-Escaper/Assets/Scripts/UI/SliderReleaseSound.cs"
---

# Audio-System

Zentral ist `AudioSystem` (DontDestroyOnLoad, Singleton) mit drei AudioSources: One-Shot-SFX, Motor-Loop, Musik. Alle
drei routen in `GameAudio.mixer` (Master → Music / SFX).

**Die Gruppe Master steht auf -3 dB** (seit v1.7.0, Moritz, 24.12.2026): Die neue Spielmusik ist bis 0 dB ausgesteuert,
mit Motor und Effekten darüber übersteuerte die Summe. In 32 s aus dem Spiel (siehe „Die fertige Mischung aufnehmen“)
läge sie mit 0 dB an 10 Stellen über der Grenze, mit -3 dB an keiner, die lauteste liegt bei -0,05 dB. Der Wert steht im
Snapshot des Mixers (`m_FloatValues`), die Regler im Spiel ändern nur Music und SFX.

**Clips liegen nicht im AudioSystem, sondern in `AudioBank`-ScriptableObjects** - `ClassicBank.asset`
(Originalsounds 2020) und `NewBank.asset`. Umschalten heißt Bank wechseln. Wichtig für die Erweiterung:

- **Einen neuen Sound hinzufügen = ein Feld mit Property in `AudioBank.cs`**, dazu eine `Play…`-Methode im AudioSystem.
  Beide Banks bieten den Slot dann automatisch an. Nicht zurück zu Einzelfeldern im AudioSystem gehen. Hört man einen
  Sound ständig, bekommt er mehrere Varianten in einer Liste wie `m_laneChanges`. Sie kommen reihum, denn Zufall aus
  `UnityEngine.Random` änderte die Strecke, die `RunTests` mit festem Zufall fliegt.
- Ein leerer Slot bleibt still, bis v1.7.1 sprang dann die andere Bank ein. Seit v1.7.0 hat `NewBank` in jedem Slot
  einen eigenen Sound: die zwei neuen Musikstücke, fünf SFX von Moritz (Button, Münze, Schiff wählen, kaufen und zu
  wenig Münzen, fürs Erste fertig) und acht von Claude (Explosion, Motor, Achievement, Start, Spurwechsel, Highscore,
  Plattform und seit v1.8.0 der Fund eines Collectibles, siehe unten). In Classic sind alle leer, die es 2020 nicht gab,
  nur Kaufen klingt wie `ShipSelect` (siehe `classic-mode.md`). Für Musik und Explosion hat jede Bank eine Lautstärke,
  in `NewBank` steht sie auf 1. Über Unity gespeichert ändert eine Bank nur die Zeilen, die sich ändern, der alte
  Eintrag `Assembly-CSharp::AudioBank` bleibt stehen (geprüft in v1.5.3 an Kopien beider Banks).
- **Zu wenig Münzen** klingt nach `PurchaseDenied.wav`, bis v1.7.0 `ShipDeselect.wav` (Moritz, 24.12.2026: „ShipDeselect
  in Kaufen ohne genug münzen umfunktionieren“): Ein Schiff abwählen gibt es im Spiel nicht, der Sound spielte also
  nirgends. Im Live-Set heißt seine Spur noch „Deselect“, der Export gehört unter den neuen Namen.
- **Acht Sounds sind gerechnet statt aufgenommen** (seit v1.7.0, von Claude auf Wunsch von Moritz, 24.12.2026), in
  Python nur aus Rauschen und Sinus, ohne fremde Samples. Die Skripte liegen in `Space-Escaper/Recordings/`, unter
  `Explosion/Scripts/` und `Sounds/Scripts/`, den Ordner ignoriert Git.
  - **`New/Explosion.wav`** (gefällt Moritz): Knall, zwei Schläge, Grollen, Feuer, Druckwelle, klirrendes Metall,
    Knistern und etwas Raum. 2,9 s, so laut wie die von 2020 (-7,6 LUFS in den lautesten 400 ms). Was ein
    Handy-Lautsprecher davon wiedergibt (über 350 Hz), ist rechnerisch 2,6 dB lauter.
  - **`New/Engine.wav`:** eine Schleife von 6 s aus Triebwerksrauschen, Grollen und einem Brummton auf F, dem häufigsten
    Ton der neuen Spielmusik, so reibt er sich nicht mit ihr. Nahtlos ist sie, weil sich alles darin nach genau 6 s
    wiederholt, auch das Rauschen. Die Datei hat schon 22050 Hz, denn beim Umrechnen im Import entstünde eine Naht. -19
    LUFS: Unter der neuen Musik ist er rechnerisch so präsent wie der alte Motor unter der alten. Der liegt fast ganz
    unter 160 Hz, auf einem Handy-Lautsprecher kommt der neue rund 10 dB lauter an.
  - **`New/AchievementUnlocked.wav`:** ein dumpfer Schlag und vier schnelle Glockentöne (F, A, C, F) mit den Obertönen
    der neuen Münze, der letzte klingt mit einem leisen Akkord aus. 1,7 s, -16,5 LUFS, damit das Popup mitten im Run
    über der Musik zu hören ist.
  - **`New/Launch.wav`** (Moritz: „wo kurz so engine start kommt, aber so ohne klickern“): Das Triebwerk läuft an, 1,7 s
    lang. Rauschen, Brummen und Turbine steigen mit der Drehzahl, nach 0,37 s ist es am lautesten (-14 LUFS), dann
    bleibt der Motor übrig. Nichts darin tickt oder klingelt, nur im allerersten Run klingen die Glocken des
    Achievements LIFTOFF dazu.
  - **`New/LaneChange1.wav` bis `3`:** ein kurzer, leiser Luftzug (0,3 s, -27 LUFS).
  - **`New/NewHighscore.wav`** (Moritz: „aber subtle“): drei weiche Töne (F, C, F) mit leisem Akkord, 2,2 s, -21 LUFS.
  - **`New/PlatformSlide.wav`:** Rollen und Motor der Plattform, dann rastet sie ein, 1,05 s, -20,5 LUFS.
  - **`New/CollectibleFound.wav`** (seit v1.8.0, Moritz, 30.12.2026: „nen sound dafür darfst du erstmal createn fürs
    erste“): ein kurzer Sog, dann zwei gläserne Töne (A, E) wie ein Funkfeuer, das etwas Verlorenes meldet. Dreimal
    kommen sie als Echo zurück, alle 0,36 s, links, rechts und in der Mitte, jedes Mal leiser und dumpfer, dahinter ein
    leiser Akkord in F-Dur wie die Spielmusik. 2,4 s, -17,5 LUFS, also klar über der Münze (-26) und knapp unter dem
    Achievement: Ein Fund kommt nur alle paar Runs.
- **Der Motor blendet ein und aus** (seit v1.7.0): beim Start des Runs 1,2 s lang unter dem Startsound, sonst und ohne
  Startsound in 0,1 s, gerade langsam genug, dass nichts knackt. `Launch.wav` enthält nur, was der Loop in dieser Zeit
  noch nicht bringt, `k_LaunchFadeDuration` im `AudioSystem` und `FADE` im Skript des Sounds gehören also zusammen.
  Gerechnet wird mit der echten Uhr (`Time.realtimeSinceStartup`): Der Startsound läuft auch in den langen Ladeframes
  nach „Play again“ weiter, und in der Pause steht die Zeit des Spiels. Geht die App in den Hintergrund, ist der Motor
  sofort still, denn danach kommt vielleicht kein Frame mehr.
- **Die fertige Mischung aufnehmen** (seit v1.7.0): `python record.py Run` in `Recordings/Sounds/Scripts/` spielt im
  offenen Editor einen Ablauf über die echten Buttons und schreibt `Recordings/Sounds/Run.wav`, in 35 s und ohne einen
  Ton aus den Lautsprechern. Es zeigt, wann welcher Sound spielt und ob etwas übersteuert, einen eigenen Ablauf nimmt es
  als zweites Argument. Was dabei zählt, falls man es ändert:
  - `AudioListener.volume` springt beim Start des Play Mode auf 1 zurück, still bleibt es nur über den Mute-Knopf der
    Game View (`EditorUtility.audioMasterMute`). Läuft `AudioRenderer`, gibt Unity nichts mehr an die Lautsprecher, erst
    dann löst das Skript ihn.
  - `AudioRenderer` braucht `Time.captureFramerate` und rechnet in Blöcken von 1024 Samples, ein Frame hat nur 800. Den
    Rest merkt es sich nur, wenn `Render` in jedem Frame läuft, auch mit 0 Samples, sonst kommt nie etwas.

Vier Fallen, die hier schon einmal Bugs verursacht haben:

- **Nichts in der Szene zeigt aufs AudioSystem.** Es überlebt den Reload per `DontDestroyOnLoad`, die Kopie aus der neu
  geladenen Szene zerstört sich in `Awake()`. Eine Inspector-Referenz oder ein persistenter OnClick-Aufruf darauf zeigt
  nach dem ersten Reload ins Leere. Alles geht deshalb über `AudioSystem.Instance`, und das AudioSystem selbst kennt
  nichts in der Szene:
  - Die Bedienelemente für den Ton verbindet seit v1.5.0 der Screen, auf dem sie stehen, in `OnEnable`, und zeigt dabei
    den Stand des AudioSystem: unter `UI/Settings` der `SettingsScreen` die Regler `MusicSlider` und `SfxSlider` (seit
    v1.5.1, bis dahin eine Gesamtlautstärke), bis v1.7.1 auch „Classic Mode“, der damals nur die Sounds wechselte, unter
    `UI/PauseMenu` der `PauseMenuScreen` die Schalter `MusicButton` und `SfxButton` (seit v1.5.1, bis dahin in den
    Settings), im Classic Mode hat der `ClassicSettingsScreen` die beiden Schalter. Ein neues Bedienelement für den Ton
    kommt in einen der beiden heutigen Screens. Am `SfxSlider` selbst sitzt seit v1.7.0 ein `SliderReleaseSound`: Beim
    Loslassen klingt eine Münze in der neuen Lautstärke. Die Musik braucht das nicht, sie läuft beim Ziehen. Bis v1.4.13
    hielt das AudioSystem die Referenzen selbst und übernahm sie nach jedem Reload von seiner Szenenkopie
    (`AdoptSceneReferencesFrom`). Geprüft in v1.5.0 über die echten Buttons: Öffnen aus Hauptmenü und Pause, alle vier
    Elemente umschalten, Szene neu laden, der neue Stand ist zu sehen und lässt sich zurückschalten.
  - Klicksounds kommen von der Komponente `ButtonClickSound` am jeweiligen Button. Die alten Klick-Events zeigten seit
    Februar 2026 ins Leere. Kauf-Buttons haben bewusst keinen Klick, sie spielen eigene Select-/Kauf-Sounds; der
    Start-Button hatte nie einen, seit v1.7.0 klingt dort der Startsound. Die beiden Stumm-Schalter spielen ihren Klick
    seit v1.5.0 über ihren Screen (seit v1.5.1 die Pause), nach dem Umschalten: Wer die SFX ausschaltet, hört keinen
    Klick, wer sie einschaltet, hört ihn. Vorher ergab sich das nur aus der Reihenfolge, in der die Listener dazukamen.
  - Auf den Spielverlauf hört es über die statischen Ereignisse des `GameManager` (seit v1.5.0, siehe `game-state.md`).
    Die brauchen keine Referenz und überleben den Reload. Die Kopie aus der neu geladenen Szene meldet sich gar nicht
    erst an.
- **Musik und Motor regelt nur das AudioSystem,** nach dem Spielzustand (seit v1.5.0). Die Methoden dafür sind privat,
  Musik oder Motor von anderswo zu steuern, kompiliert also nicht. Bis v1.4.13 teilten sich `GameManager`, `PlayerMotor`
  und `PauseMenu` diese Aufgabe, und ein Musik-Stopp in `PlayerMotor.StartRunning()` würgte früher die gerade gestartete
  Spielmusik ab. Einzelne Sounds (Explosion, Münze, Fund, Klicks, Kauf, Spurwechsel, Highscore, Plattform) spielt
  weiter, wer sie auslöst, nur der Startsound gehört zum Motor.
- **Mute ist Pause, nicht Lautstärke 0.** Musik wird pausiert (Position bleibt erhalten, Dekodierung stoppt wirklich),
  SFX werden gar nicht erst abgespielt. Beim Tod hält das Spiel die Musik seit v1.4.4 genauso an (`PauseMusic`, heute
  bei `ShipCrashed`), ein Revive setzt sie an derselben Stelle fort (`ResumeMusic` bei `ShipRevived`). Ein eigenes Flag
  (`m_isMusicOnHold`) hält beides auseinander: Entstummen auf dem Todesbildschirm startet die Musik nicht, ein Revive
  startet keine stummgeschaltete. Zurück ins Menü hebt `PlayMenuMusic` den Hold auf. Ein Regler ganz unten wirkt wie
  Stummschalten (seit v1.5.1): Die Musik pausiert, Effekte und Motor schweigen, beides ohne den Schalter umzulegen.
- **Die Regler sind nicht linear.** `SetMusicVolume` und `SetSfxVolume` (seit v1.5.1, bis dahin eine Gesamtlautstärke
  über `AudioListener.volume`) bilden die Reglerposition exponentiell auf einen 40-dB-Bereich ab (`k_VolumeRangeDb`),
  sonst passiert die gesamte hörbare Änderung in den unteren 20 % des Wegs. Wichtig: Den Wert zu quadrieren hilft
  **nicht** - eine Potenzkurve streckt den dB-Bereich gleichmäßig und lässt das Ungleichgewicht bestehen. Die Lautstärke
  geht an die Gruppen Music und SFX in `GameAudio.mixer`, über deren freigegebene Parameter `MusicVolume` und
  `SfxVolume`, ganz unten mit -80 dB. So gilt sie für jede Quelle in der Gruppe, nicht nur für die drei des AudioSystem.
  Den Spielstand übernimmt der Mixer in `AudioSystem.Start`, nicht in `Awake`. Im Spielstand steht die Reglerposition,
  nicht die Amplitude. Beim Ziehen wird bewusst nicht gespeichert (60×/Sekunde Schreibzugriff): Der Wert steht nur in
  `SaveSystem.Data` und kommt in `OnApplicationPause`/`OnApplicationQuit` des `AudioSystem` auf die Platte. Freigegeben
  sind die Parameter per Text: `m_ExposedParameters` in `GameAudio.mixer` nennt je Parameter die GUID der Lautstärke
  seiner Gruppe (`m_Volume` des `AudioMixerGroupController`) und einen Namen. Nach `ImportAsset` mit `ForceUpdate` kennt
  Unity sie, ohne die Datei umzuschreiben.

**Import-Einstellungen** (September 2026 nach Unity-Empfehlung gesetzt): Musik auf *Streaming* + Load In Background, SFX
auf *Decompress on Load* mit 22050 Hz und Vorbis-Qualität 0.6. Das hat den PCM-Speicher von ~75 MB auf ~0,8 MB gesenkt.
Neue Clips entsprechend importieren, sonst landen sie wieder komplett im RAM.

- **Die SFX der `NewBank` haben dazu „Preload Audio Data“ an** (seit v1.7.0). Sonst lädt jeder erst, wenn er zum ersten
  Mal spielt, und der Frame der Münze oder des Crashs wartet darauf (im Editor 0,2 bis 3,7 ms). Zusammen belegen sie 2
  MB und 225 KB im Build. Die von 2020 laden weiter erst bei Bedarf, also nur im Classic Mode.
- **Eine neue WAV** importiert Unity mit voller Rate und Qualität 1, das meldet `AudioBankTests`. Ersetzt man eine unter
  demselben Namen, behält sie ihre Einstellungen.
- **Hörbar kostet das nichts:** Über 11 kHz, was bei 22050 Hz wegfällt, liegen Moritz' Sounds mindestens 45 dB unter dem
  Rest, und Pegel und Klang blieben gleich. Was Unity nach dem Import wirklich abspielt, gibt `AudioClip.GetData` her,
  damit ist auch die Naht des Motors geprüft.

**Ableton-Projekt der neuen SFX:** In `Audio/New/SoundEffects Project/` entstehen die neuen Sounds als Live-Set (seit
Oktober 2026). Es liegt bewusst in `Assets/`, neben den fertigen Sounds (Entscheidung Oktober 2026).

- **Im Repo** sind `SoundEffects.als` (in LFS, jeder Commit hält einen Arbeitsstand fest), `Ableton Project Info/` und
  später `Samples/` mit eigenen Aufnahmen und gesammelten Samples. **Nicht im Repo,** jeweils samt `.meta`: `Backup/`
  mit Abletons eigenen Sicherungen (das Repo ersetzt sie), die `.asd`-Analysedateien, die Ableton neben Samples legt,
  und die `Desktop.ini` für das Ordner-Symbol. Aus `Samples/` kommen nur die Samples selbst ins Repo, keine `.meta`:
  Live legt die Ordner darin selbst an, oft leer, und Git hält keine leeren Ordner. Ihre `.meta` stünden nach einem
  Clone ohne Ordner da. Weil nichts im Spiel auf das Live-Projekt zeigt, schadet es nicht, dass Unity sie nach einem
  Clone neu anlegt (seit v1.4.9). Die Regeln stehen am Ende der `.gitignore`.
- **Zum Öffnen nach einem Clone** braucht es Ableton Live 11 mit Core Library (gespeichert mit 11.3 Standard) und das
  Plugin Unison Zen Master (VST3). Alle Samples des Sets stammen aus der Core Library, das Set verweist nur auf sie
  (Stand Oktober 2026). Kommen Samples von woanders dazu, holt File > Collect All and Save sie ins Projekt. Samples aus
  Core Library und Packs dabei nicht mitkopieren, das Repo ist öffentlich.
- **Lizenz der Samples** (EULA von Ableton, Abschnitt 5(3), ableton.com/en/eula, gelesen am 26.12.2026): Klänge daraus
  dürfen ins Spiel, eine Nennung verlangt sie nicht. Verboten ist, die Samples weiterzugeben und ein unverändertes
  Sample ganz allein als Spielsound zu nehmen. Die fünf im Spiel sind kurze Stücke aus einem Loop oder mit einem
  Instrument gespielt, alle durch EQ, Kompressor und Sättigung bearbeitet.
- **Ins Spiel kommen nur die Exporte:** fertige SFX als WAV nach `Audio/New/` exportieren und wie oben importieren.
  Banks und Code zeigen nie auf Dateien im Projektordner.
- **Folge des Platzes in `Assets/`:** Unity legt für jede Datei im Projektordner eine `.meta` an und importiert
  Aufnahmen in `Samples/` als AudioClips. In den Build kommen sie nur, wenn etwas auf sie verweist.
