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

    public class DamageResult
    {
        public HashSet<SceneObject> DamagedObjects = new HashSet<SceneObject>();
        public int DamageCount = 0;
    }
}