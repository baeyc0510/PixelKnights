using Inventory;

namespace Character
{
    public class PlayerBase : CharacterBase, IInventoryInterface
    {
        private InventoryComponent _inventory = null;
        protected override void Awake()
        {
            base.Awake();
            _inventory = new InventoryComponent();
        }

        public InventoryComponent GetInventory()
        {
            return _inventory;
        }
    }
}