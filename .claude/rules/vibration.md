---
paths:
  - "Space-Escaper/Assets/Scripts/Game/Vibration.cs"
  - "Space-Escaper/Assets/Plugins/**"
---

# Vibration

Seit v1.7.0 vibriert das Handy bei Münzen und beim Crash (Moritz, 25.12.2026: „Ja machen wir so.“), von Anfang an, seit
v1.8.0 auch beim Fund eines Collectibles. Der Schalter dafür steht in den Settings unter GAME, er speichert sofort und
vibriert beim Einschalten gleich einmal wie ein Crash.

- **Code:** die statische Klasse `Vibration` in `Scripts/Game/`. `Coin` ruft `VibrateForCoin`, `Collectible`
  `VibrateForCollectible`, der `PlayerMotor` `VibrateForCrash`. Sie spricht direkt mit dem Vibrator von Android, denn
  `Handheld.Vibrate` kennt keinen kurzen Impuls. Alles dafür entsteht einmal beim Start, eine Münze kostet nur noch den
  Aufruf. Scheitert das auf einem Handy, bleibt es dort bei einer Meldung beim Start und ohne Vibration (seit v1.7.3,
  bis dahin meldete jede Münze einen Fehler).
- **Münze:** der fertige Effekt `EFFECT_TICK`, vor Android 10 ein schwacher Impuls von 15 ms. **Collectible:** etwas
  kräftiger, `EFFECT_HEAVY_CLICK`, vor Android 10 ein Impuls von 30 ms mit drei Vierteln der Kraft. **Crash:** ein Stoß
  mit voller Kraft, der in 0,27 s abklingt und bei 0 endet, sonst schwingt der Motor nach. Ab Android 13 sagt jede
  Vibration dazu, wofür sie ist: `USAGE_MEDIA`, das ist auch für Spiele gedacht.
- **Die Berechtigung** `android.permission.VIBRATE` bringt `Plugins/Android/Vibration.androidlib` mit. Ihre
  `build.gradle` braucht zwei Dinge: einen Namespace, den lässt Unity in der weg, die es sonst selbst schreibt, und dann
  scheitert der ganze Build, und `minSdk`, sonst hält Android die Bibliothek für uralt, und die App fordert auch
  Telefonstatus und Speicherzugriff an. Geprüft an der APK eines kleinen Testprojekts (`aapt2 dump permissions`). Wer
  das Plugin ändert oder ein neues dazulegt, prüft es dort wieder.
- **Im Editor** passiert nichts, Tests hören auf `Vibration.Vibrated`. Im Classic Mode vibriert auch das Handy nicht.
- **Auf dem Handy** ist noch nichts gespürt oder gemessen: wie sich alle drei anfühlen, ob viele Münzen hintereinander
  stören und was ein Aufruf kostet.
