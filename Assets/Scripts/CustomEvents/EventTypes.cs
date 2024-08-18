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
    }

    public class HitResult
    {
        public List<SceneObject> HitObjects = new List<SceneObject>();
        public int HitCount = 0;
    }
}