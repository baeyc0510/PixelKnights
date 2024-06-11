using System.Collections.Generic;

namespace CustomEvents
{
    public enum EEventNames
    {
        None,
        AnimNotify,
        OnActivateAbility,
        OnEndAbility,
        OnCancelAbility,
        EndInteraction,
        Hit,
        // Die,
        // Jump,
        // Move,
        // MoveStart,
        // MoveStop,
        // Attack,
        // Dash
    }

    public class HitResult
    {
        public List<SceneObject> HitObjects = new List<SceneObject>();
        public int HitCount = 0;
    }
}