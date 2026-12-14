// Custom: Reagent Warding Spool
// Crafted by Tailors. Use it on an exceptional piece of clothing or armor in your
// backpack to give it 20% Lower Reagent Cost. Five warded pieces = 100% LRC.
// Install: see README.md (copy this file, then add the recipe to DefTailoring.cs
// with reagent-warding-spool.patch).

using ModernUO.Serialization;
using Server.Targeting;

namespace Server.Items;

[SerializationGenerator(0, false)]
public partial class ReagentWardingSpool : Item
{
    public const int LrcAmount = 20; // LRC granted per item (also the per-item cap)

    [Constructible]
    public ReagentWardingSpool() : base(0xFA0) // spool of thread graphic
    {
        Hue = 0x48D;
    }

    public override string DefaultName => "a reagent warding spool";

    public override double DefaultWeight => 1.0;

    public override void GetProperties(IPropertyList list)
    {
        base.GetProperties(list);
        list.Add("Grants 20% Lower Reagent Cost to exceptional clothing or armor");
    }

    public override void OnDoubleClick(Mobile from)
    {
        if (!IsChildOf(from.Backpack))
        {
            from.SendLocalizedMessage(1042001); // That must be in your pack for you to use it.
            return;
        }

        from.SendMessage("Select the exceptional clothing or armor you wish to ward.");
        from.Target = new WardTarget(this);
    }

    private class WardTarget : Target
    {
        private readonly ReagentWardingSpool _spool;

        public WardTarget(ReagentWardingSpool spool) : base(1, false, TargetFlags.None) => _spool = spool;

        protected override void OnTarget(Mobile from, object targeted)
        {
            if (_spool.Deleted || !_spool.IsChildOf(from.Backpack))
            {
                return;
            }

            AosAttributes attrs;
            bool exceptional;

            switch (targeted)
            {
                case BaseClothing clothing:
                    attrs = clothing.Attributes;
                    exceptional = clothing.Quality == ClothingQuality.Exceptional;
                    break;
                case BaseArmor armor when armor is not BaseShield:
                    attrs = armor.Attributes;
                    exceptional = armor.Quality == ArmorQuality.Exceptional;
                    break;
                default:
                    from.SendMessage("You can only ward clothing or armor.");
                    return;
            }

            var item = (Item)targeted;

            if (!item.IsChildOf(from.Backpack))
            {
                from.SendLocalizedMessage(1042001); // That must be in your pack for you to use it.
                return;
            }

            if (!exceptional)
            {
                from.SendMessage("Only items of exceptional quality can hold the ward.");
                return;
            }

            if (attrs.LowerRegCost >= LrcAmount)
            {
                from.SendMessage("That item already has as much reagent warding as it can hold.");
                return;
            }

            attrs.LowerRegCost = LrcAmount;
            item.InvalidateProperties();

            from.PlaySound(0x1F7);
            from.SendMessage(0x48, "You weave the ward into the item. It now has 20% Lower Reagent Cost.");

            _spool.Consume();
        }
    }
}
