/*
 * Class: CLASS
 * Author: Yuchan Bae
 * Created: DATE
 * Description: (Write DESCRIPTION)
 */

using AbilitySystem.Ability;

namespace Interaction
{
    public interface IInteractable
    {
        public void Interact(SceneObject target, AbilityBase ability);
    }
}