using UnityEngine;

namespace Character
{
    public class Knight : CharacterBase
    {
        protected override void FixedUpdate()
        {
            base.FixedUpdate();
            Debug.Log(_isJumping);
        }
    }
}
