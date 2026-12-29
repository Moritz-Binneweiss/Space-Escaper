---
paths:
  - "README.md"
---

# Versionen, PRs, Tags und Store

Versionsnummern wie in der README (`vMAJOR.MINOR.PATCH`). Seit Oktober 2026 gilt: **eine Version = ein PR von `develop`
nach `main`, getaggt wird immer dessen Merge-Commit.** Auf `main` stehen damit nur fertige Versionen, und jede Version
hat genau eine Tag-Stelle. Ablauf:

1. Auf `develop` fertig machen: README-Abschnitt, Versionszeile und `bundleVersion` hochziehen, dann der Versions-Commit
   (z. B. `fix: v1.4.3 …`). Eine Version darf auch aus mehreren Commits bestehen, einer pro README-Punkt (so bei
   v1.4.3). Ab v1.4.5 steht die Version dann schon während der Arbeit in der README, mit Checkboxen und ohne Datum, und
   jeder Commit hakt seinen Punkt ab. Der letzte macht daraus den fertigen Abschnitt mit Datum und Emoji-Punkten und
   zieht Versionszeile und `bundleVersion` hoch.
2. PR `develop` → `main` mit Titel `v1.4.3 | <Titel aus der README>`, Beschreibung = README-Abschnitt plus „Tagged as
   `v1.4.3` on the merge commit of this PR.“ Labels: `release` plus die passenden Typen (`bug`, `enhancement`,
   `refactoring`, `unity upgrade`).
3. Mergen mit **„Create a merge commit“**, nicht Squash oder Rebase - sonst entstehen auf `main` andere Commits als auf
   `develop`, und die Branches laufen auseinander.
4. Den Merge-Commit annotiert taggen (`git tag -a`), mit dem Commit-Datum als Tag-Datum (`GIT_COMMITTER_DATE`) und den
   README-Punkten als Beschreibung. Dann den Tag pushen, Tags gehen nicht automatisch mit.
5. GitHub-Release zum Tag anlegen: Titel wie der PR, Text = Datum · PR-Nummer und die README-Punkte, als „Latest“
   markieren. Erst, wenn der annotierte Tag remote liegt (`git ls-remote origin 'refs/tags/vX.Y.Z^{}'`): Fehlt er, legt
   GitHub beim Release selbst einen einfachen Tag auf `main` an. So passiert bei v1.4.3, als der Tag-Push an einem
   „Internal Server Error“ von GitHub scheiterte; der Tag wurde danach per `--force-with-lease` durch den annotierten
   ersetzt. Solche 500er beim Push verschwinden meist, wenn man die Refs einzeln erneut pusht.
6. `develop` und `test` per Fast-Forward auf `main` ziehen und pushen, damit alle Branches auf demselben Stand sind.

Keine PRs ohne eigene Version nach `main` (wie früher #1 und #4). Liegen auf `develop` schon Commits einer späteren
Version, bekommt die ältere einen kurzlebigen Branch `release/vX.Y.Z` auf ihrem Versions-Commit als PR-Quelle (so bei
v1.4.1, #6). Das README-Datum ist die Fertigstellung, das Tag-Datum der Merge - deshalb trägt v1.4.0 im Tag den 05.10.
statt des 10.09.

Stand (Oktober 2026 rückwirkend gesetzt, alte PR-Titel aufs Schema gebracht): v1.3.0 auf dem Import des Stands von 2021
(`c49e85f`), mit dem das Repo beginnt; v1.3.1, v1.3.2, v1.4.0, v1.4.1 und v1.4.2 auf den Merges der PRs #2, #3, #5, #6
und #7. Zu allen sechs Tags gibt es ein GitHub-Release, alle PRs tragen Labels, und `main`, `develop` und `test` stehen
auf demselben Commit. v1.0.0 bis v1.2.0 (2020) liegen vor dem Repo und haben keinen Tag. Ab v1.4.3 läuft jede Version
gleich nach diesem Ablauf. Der Android-`versionCode` bleibt bis zum neuen Store-Eintrag (v2.0) bei 8.

## Play Store

**Play Store kommt erst mit v2.0** - als *neuer* Store-Eintrag, nicht als Update des alten von 2020 (Entscheidung
Oktober 2026). Bis dahin bewusst offen: `AndroidTargetSdkVersion: 29` (Google verlangt seit 31.08.2026 API 36),
Debug-Signatur (`androidUseCustomKeystore: 0`), App Bundle. Wegen API 29 sperrt Google Play Protect eine Test-APK beim
Installieren erst („Unsafe app blocked“, „built for an older version of Android“), über „Install anyway“ geht es
trotzdem. Der alte Paketname `com.ANIMOGames.SpaceEscaper` bleibt bei Google Play dem alten Eintrag zugeordnet und ist
nicht wiederverwendbar - der neue Eintrag braucht einen neuen. Alte Spielstände müssen deshalb nicht migriert werden.
Die Standalone-App-ID nutzt seit v1.4.3 ebenfalls `com.ANIMOGames.SpaceEscaper` (vorher das Tutorial-Überbleibsel
`unity.DefaultCompany.FPS2`) und zieht mit dem neuen Paketnamen mit.
