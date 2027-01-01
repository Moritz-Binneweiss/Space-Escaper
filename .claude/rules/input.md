---
paths:
  - "Space-Escaper/Assets/Scripts/Ship/MobileInput.cs"
  - "Space-Escaper/Assets/Scripts/UI/DragThreshold.cs"
  - "Space-Escaper/Assets/Scripts/UI/PauseSwipe.cs"
---

# Eingabe (Input System)

Seit Oktober 2026 (v1.4.2) läuft alle Eingabe über das **Input System Package** (`com.unity.inputsystem` 6.7.0, seit
Unity 6.7 ein Core-Paket, seine Version gehört also zum Editor). Active Input Handling steht auf „Input System Package
(New)" (`activeInputHandler: 1`), der alte Input Manager ist aus. Diese Einstellung zu ändern erfordert einen
Editor-Neustart.

- **Kein `UnityEngine.Input` mehr verwenden** (`Input.GetMouseButton`, `Input.touches`, `Input.GetKey` …). Das
  kompiliert weiterhin, wirft zur Laufzeit aber eine `InvalidOperationException`. Neuer Code liest Geräte über
  `UnityEngine.InputSystem`.
- `MobileInput` liest Touch und Maus über **einen** Codepfad: `Pointer.current` ist auf dem Handy der Touchscreen
  (erster Finger), im Editor die Maus. Die Wisch-Logik: 6 mm Deadzone, ein Wischer pro Berührung, ausgelöst schon
  während des Ziehens, spätestens beim Loslassen. Bis v1.4.5 ging ein kurzer, schneller Wischer verloren, der die
  Deadzone erst mit seiner letzten Bewegung verließ. Das Messen beim Loslassen klappt auch auf dem Handy: Der
  Touchscreen behält dann die letzte Position, das Input System setzt nur Delta und Tap-Zähler zurück. Die Richtung
  entscheidet die längere Achse, nur ein überwiegend waagrechter Wischer wechselt also die Spur. Bis v1.4.5 zählte
  allein das Vorzeichen von x, da reichte ein Wisch nach oben mit etwas Seitendrift.
- **`MobileInput` läuft vor dem Schiff** (seit v1.7.3, `DefaultExecutionOrder(-50)`), ein Wischer wirkt also noch im
  selben Frame. Bis dahin lief es danach, und jeder Spurwechsel begann einen Frame später, bei 60 FPS 17 ms. Das prüft
  `ShipTests.ASwipeMovesTheShipInTheSameFrame`.
- **Deadzone in Millimetern** (seit v1.4.6, vorher feste 100 px, je nach Display etwa 5 bis 9 mm Wischweg):
  `MobileInput` rechnet die 6 mm in `Awake` über `Screen.dpi` in Pixel um. Meldet ein Gerät keine dpi (`Screen.dpi` ist
  0), nimmt es 420 dpi an, ein typisches Handy, das ergibt knapp 100 px. Im Editor gilt die dpi des Monitors, hier 168,
  also 40 px. Ob sich 6 mm gut anfühlen, vor v2.0 auf dem Handy prüfen.
- **Für v1.9.0 vorbereitet:** `MobileInput` meldet auch senkrechte Wischer (`HasSwipedUp`, `HasSwipedDown`) und
  Doppeltipps (`HasDoubleTapped`), nur liest sie noch nichts im Spiel. Ein Doppeltipp sind zwei Berührungen, die
  höchstens 0,3 s nacheinander aufsetzen, die erste ohne Wischer losgelassen. Er zählt beim Aufsetzen der zweiten, und
  die startet keinen weiteren (wie bei Android).
- **Tasten zum Testen im Play Mode:** Die Pfeiltasten wirken wie Wischer, ←/→ wechseln also die Spur, zweimal schnell
  dieselbe ergibt eine Rolle. Zweimal Leertaste ist ein Doppeltipp, die Leertaste ist kein UI-Submit (das ist nur
  Enter). Gamepad-Steuerung und A/D gibt es bewusst nicht (Entscheidung Oktober 2026). Im Editor kommen Tastatur und
  Maus nur an, wenn das Game-Fenster den Fokus hat (Standardverhalten des Input Systems) - vorher einmal ins
  Game-Fenster klicken.
- Das UI läuft über `InputSystemUIInputModule` am EventSystem, mit den Standardaktionen aus dem Paket
  (`DefaultInputActions`), außer „Cancel“ (Escape): Die ist seit v1.4.5 abgehängt, siehe `game-state.md`. Das alte
  `StandaloneInputModule` erkennt mit dem neuen Backend keinen Klick mehr - nicht zurücktauschen.
- **Tippen und Ziehen** (seit v1.5.5): Eine Berührung wird erst zum Ziehen, wenn der Finger sich so weit bewegt wie
  unter Android, 8 dp (`DragThreshold` am EventSystem, aus `Screen.dpi`, ohne dpi wie bei 420, nie unter Unitys 10
  Pixeln), bei 420 dpi also 21 Pixel. Unitys 10 Pixel sind auf dem Handy unter einem Millimeter: Ein Tipp, der leicht
  wackelt, zöge sonst die Liste oder das Sheet, auf dem sein Button liegt, und der Button klickte nicht. Das betrifft
  die Pause, die sich seit v1.5.5 wegwischen lässt, die Listen der Settings und der Achievements und die Credits. Im
  Editor bleibt es bei 10 Pixeln. Ein Fundstück auf seiner Seite folgt dem Finger dagegen ab dem ersten Pixel, dort gibt
  es nichts zu tippen (`CollectibleTouch`, seit v1.8.0).
- Eingaben lassen sich im Play Mode per `InputSystem.QueueStateEvent` simulieren (so wurde die Umstellung getestet:
  UI-Klick, Pfeiltasten, Maus-Wischer). Ohne Fokus aufs Game-Fenster dafür vorübergehend `InputSystem.settings`
  umstellen (`editorInputBehaviorInPlayMode = AllDeviceInputAlwaysGoesToGameView`, `backgroundBehavior = IgnoreFocus`)
  und danach zurücksetzen. Die Settings sind kein Asset, sie leben nur im Speicher. Solange sie umgestellt sind, landet
  auch jeder echte Klick im Editor im Spiel. Touch geht über einen virtuellen Touchscreen
  (`InputSystem.AddDevice<Touchscreen>()`, Ereignisse als `TouchState`), den man danach wieder entfernt, eine Taste
  genauso über ein virtuelles `Keyboard` (so in `ShipTests`). Abläufe über mehrere Frames (Wischer, Doppeltipp) spielt
  ein Handler an `Application.onBeforeRender` ab, ein Schritt pro Frame.
- **Vorsicht, Auto-Pause beim Simulieren:** Ein Fokuswechsel im Editor pausiert den Run, und mitten auf dem Bildschirm
  liegen dann Settings- und Continue-Button. Weitere simulierte Tipps in der Mitte klicken sich durch die Menüs. In
  v1.4.6 verstellte ein Test so Lautstärke und „Use new Sound“. Im Test bei einer Pause die restlichen Schritte
  verwerfen und den Spielstand vorher und nachher vergleichen.
- **Klicks für Tests so simulieren, nicht per `onClick.Invoke()` von außen.** Ein echter Klick läuft im EventSystem vor
  den `Update()`-Methoden der Spielskripte, im selben Frame (Execution Order -1000, eingetragen in der `.meta` von
  `EventSystem.cs` im Paket `com.unity.ugui`). Der Revive-Bug (v1.4.4) trat nur so auf - per `onClick.Invoke()` aus dem
  Editor sah alles gut aus. Kommen echte Eingaben nicht an, weil Unity im Hintergrund läuft, tut es ein eigenes System
  im `PlayerLoop` unter `PreUpdate`, das `ExecuteEvents.Execute` mit `pointerClickHandler` auf dem Button aufruft: Es
  läuft wie ein echter Klick vor allen `Update()`-Methoden. So wurde in v1.4.9 der Revive getestet, seit v1.4.11 tippen
  die PlayMode-Tests genauso (`PlayModeTest.Tap`).
