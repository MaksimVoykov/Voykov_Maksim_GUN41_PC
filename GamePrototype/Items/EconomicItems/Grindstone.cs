using GamePrototype.Items.EquipItems;
using GamePrototype.Units;

namespace GamePrototype.Items.EconomicItems
{
    public sealed class Grindstone : EconomicItem
    {
        public override bool Stackable => false;

        public Grindstone(string name) : base(name)
        {
        }

        public void UseGrindstone(Weapon weapon, Item item)
        {
            if (weapon != null)
            {
                weapon.Repair();
            }
            return item.TryRemove();
        }
    }
}
