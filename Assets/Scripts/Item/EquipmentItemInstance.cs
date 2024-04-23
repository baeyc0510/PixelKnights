/*
 * Class: EquipmentItemInstance
 * Author: Yuchan Bae
 * Created: 2024년 4월 18일 목요일
 * Description: (Write DESCRIPTION)
 */

using AbilitySystem;

namespace Item
{
    public class EquipmentItemInstance : ItemInstance
    {
        public virtual void UnEquipItem()
        {
            if (Owner is not IAbilitySystemInterface ASI)
            {
                return;
            }

            foreach (var effectHandle in ItemEffectHandles)
            {
                ASI.GetAbilitySystemComponent().RemoveEffect(effectHandle);
            }
        }

        public virtual void EquipItem()
        {
            
        }
        protected override void UseItem_Implement()
        {
            base.UseItem_Implement();
        }
    }
}