using GamePrototype.Utils;

namespace GamePrototype.Items.EquipItems
{
    internal class RangeWeapon
    {
        public RangeWeapon(uint defence, uint durability, string name) : base(durability, name) => Defence = defence;

        public uint Defence { get; }

        public override EquipSlot Slot => EquipSlot.RangeWeapon;
    }
}
