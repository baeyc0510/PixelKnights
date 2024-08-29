using System.Collections.Generic;

namespace CustomEvents
{
    public enum EAnimationEvent
    {
        Attack,
        Breath,
        Poison,
    }
    public class DamageResult
    {
        public HashSet<SceneObject> DamagedObjects = new HashSet<SceneObject>();
        public int DamageCount = 0;
    }
}