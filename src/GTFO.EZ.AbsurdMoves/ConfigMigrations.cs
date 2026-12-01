using BepInEx.Configuration;
using MindAttic.GTFO.Shared;

namespace GTFO.EZ.AbsurdMoves;

/// <summary>
/// This mod's changed defaults. BepInEx keeps whatever value is already in an existing .cfg, so a setting
/// still on its old default is moved to its new one once, by the family's one scheme
/// (<see cref="ConfigDefaults"/> in GTFO.EZ.Shared); a value a player set is never overwritten. Changing a
/// default: add a line with the next version number and the old default.
/// </summary>
internal static class ConfigMigrations
{
    private static readonly (int Version, string Section, string Key, object OldDefault)[] DefaultMigrations =
    {
        (1, "Slide", "Slide Duration (seconds)", 1.2f), // v14: twice the slide
        (2, "Moves Toggle", "ToggleAbsurdMovesKey", UnityEngine.KeyCode.End), // v16: End -> Home (AbsurdWeapons took End)
    };

    // After every setting is bound.
    internal static void Apply(ConfigFile config) => ConfigDefaults.Migrate(config, DefaultMigrations, Plugin.NAME);
}
