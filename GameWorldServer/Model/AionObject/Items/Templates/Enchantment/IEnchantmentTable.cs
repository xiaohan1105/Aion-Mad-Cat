namespace GameWorldServer.Model.AionObject.Items.Templates.Enchantment
{
    public interface IEnchantmentTable
    {
        public EnchantAttr[] EnchantAttrs { get; }
        public byte StartLimitless { get; }
        public LimitlessAttr[] LimitlessAttrs { get; }
    }
}
