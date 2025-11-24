using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Sources.Templates
{
    public class ItemSourceTemplate : ASourceTemplate
    {
        [XmlElement("tool_type")]
        public string ToolType;
        [XmlElement("price")]
        public string Price;
        [XmlElement("max_stack_count")]
        public string MaxStackCount;
        [XmlElement("quality")]
        public string Quality;
        [XmlElement("level")]
        public string Level;
        [XmlElement("lore")]
        public string Lore;
        [XmlElement("can_exchange")]
        public string CanExchange;
        [XmlElement("can_sell_to_npc")]
        public string CanSellToNpc;
        [XmlElement("can_deposit_to_character_warehouse")]
        public string Can_deposit_to_character_warehouse;
        [XmlElement("can_deposit_to_account_warehouse")]
        public string Can_deposit_to_account_warehouse;
        [XmlElement("breakable")]
        public string Breakable;
        [XmlElement("soul_bind")]
        public string SoulBind;
        [XmlElement("remove_when_logout")]
        public string RemoveWhenLogout;
        [XmlElement("combineskill")]
        public string Combineskill;
        [XmlElement("can_split")]
        public string Can_split;
        [XmlElement("item_drop_permitted")]
        public string Item_drop_permitted;
    }
}
