using MindAttic.GTFO.Shared;
using UnityEngine;

namespace GTFO.EZ.AbsurdMoves;

/// <summary>
/// Drives this mod's looping sounds (bullet time's loop): the loops themselves are the family's one
/// <see cref="LoopSoundSet"/> in GTFO.EZ.Shared, and this component only ticks it every frame, so a loop
/// stops a moment after nothing touches it. (Il2Cpp injects types by full name, so each mod keeps its
/// own MonoBehaviour; one-shot sounds go straight to <see cref="GameSounds"/>.)
/// </summary>
internal sealed class LoopSounds : MonoBehaviour
{
    private static readonly LoopSoundSet Set = new(Plugin.NAME);

    public LoopSounds(IntPtr ptr) : base(ptr) { }

    internal static void Touch(string key, string startEvent, string stopEvent, Vector3 position) =>
        Set.Touch(key, startEvent, stopEvent, position);

    private void Update() => Set.Tick();
}
