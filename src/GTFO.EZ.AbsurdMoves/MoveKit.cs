using Player;
using UnityEngine;

namespace GTFO.EZ.AbsurdMoves;

// What every move asks of the player and the game: whether the game has focus, whether the player is in the
// air, which way is flat forward, and moving a fall's start along with the player.
internal static class MoveKit
{
    internal static bool InPlay => FocusStateManager.CurrentState == eFocusState.FPS;

    internal static bool InAir(PlayerLocomotion loc) =>
        loc.m_currentStateEnum is PlayerLocomotion.PLOC_State.Jump or PlayerLocomotion.PLOC_State.Fall;

    internal static Vector3 FlatForward(PlayerAgent agent)
    {
        var forward = agent.FPSCamera != null ? agent.FPSCamera.FlatForward : agent.transform.forward;
        forward.y = 0f;
        return forward.sqrMagnitude > 0.0001f ? forward.normalized : Vector3.forward;
    }

    // Fall damage is measured from where the fall started, so a double jump moves that start
    // along with you: you only take damage for what you drop after it ends.
    internal static void ResetFallStart(PlayerAgent agent, PlayerLocomotion loc)
    {
        var fall = loc.CurrentState?.TryCast<PLOC_Fall>();
        if (fall != null) fall.m_startPos = agent.Position;
    }
}
