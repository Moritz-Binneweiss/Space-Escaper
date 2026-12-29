using System.Runtime.CompilerServices;

// What is internal and not used by the game itself is there for the test menu and the tests, like the buttons the
// screens hand them, SaveSystem.LoadFrom and SafeArea.Fit.
[assembly: InternalsVisibleTo("SpaceEscaper.Editor")]
[assembly: InternalsVisibleTo("SpaceEscaper.Tests.EditMode")]
[assembly: InternalsVisibleTo("SpaceEscaper.Tests.PlayMode")]
