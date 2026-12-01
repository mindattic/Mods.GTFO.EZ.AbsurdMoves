using System.Collections.Generic;
using BepInEx.Configuration;
using MindAttic.GTFO.Shared;

namespace GTFO.EZ.AbsurdMoves;

/// <summary>
/// G.EZ-T145: the host's values for this mod's move settings (every number and switch outside the
/// per-player sections: which moves are on, ground pound's shockwave, bullet time...), while you're in
/// someone else's lobby. Every machine runs the moves from its own settings, so a team must play one
/// set. The swap itself is the family's one (<see cref="HostValues"/> in GTFO.EZ.Shared): host values
/// replace your own in memory, never in your .cfg, and leaving the lobby puts your own back.
///
/// GTFO.EZ fills this (by reflection, on this public type) from the host values its level-settings
/// sync already receives. Without GTFO.EZ nothing ever sets it, and your own values are used.
/// </summary>
public static class HostLevelSettings
{
    private static HostValues? _values;

    /// <summary>Whether host values are held (in someone else's lobby, after the host sent them).</summary>
    public static bool Active => _values?.Active ?? false;

    internal static void Init(ConfigFile config) => _values = new HostValues(config, Plugin.NAME);

    /// <summary>
    /// The host's values, keyed "Section/Key" as in this mod's .cfg (a bool as 1/0). A setting the
    /// host didn't send keeps your own value. Null or empty clears.
    /// </summary>
    public static void Set(IDictionary<string, float>? values) => _values?.Set(values);

    /// <summary>Back to your own values (left the lobby, or hosting yourself).</summary>
    public static void Clear() => _values?.Clear();
}
