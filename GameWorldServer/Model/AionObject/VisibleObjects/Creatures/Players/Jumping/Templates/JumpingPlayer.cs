using Common.Models;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using MathCore;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Jumping.Templates
{
    public class JumpingPlayer : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("race")]
        public Race Race;
        [XmlElement("class")]
        public PlayerClass Class;
        [XmlElement("level")]
        public byte Level;
        [XmlElement("inven")]
        public byte InventoryLvl;
        [XmlElement("item_set")]
        public string item_set;
        [XmlElement("item_set2")]
        public string item_set2;
        [XmlElement("item_set3")]
        public string item_set3;
        [XmlElement("title_set")]
        public string title_set;
        [XmlElement("addquest_set")]
        public string addquest_set;
        [XmlElement("endquest_set")]
        public string endquest_set;
        [XmlElement("world")]
        public string World;
        [XmlElement("coord")]
        public string Coord;
        [XmlElement("risen_world")]
        public string RisenWorld;
        [XmlElement("risen_coord")]
        public string RisenCoord;
        [XmlElement("quick_bar")]
        public string quick_bar;
        [XmlElement("add_skill")]
        public string add_skill;
        [XmlIgnore]
        public int WorldId;
        [XmlIgnore]
        public Vector3F Position;
        [XmlIgnore]
        public byte Heading;
        [XmlIgnore]
        public int RisenWorldId;
        [XmlIgnore]
        public Vector3F RisenPosition;
        [XmlIgnore]
        public byte RisenHeading;
        [XmlIgnore]
        public string[] ItemSet1;
        [XmlIgnore]
        public string[] ItemSet2;
        [XmlIgnore]
        public string[] ItemSet3;
        [XmlIgnore]
        public string[] TitleSet;
        [XmlIgnore]
        public string[] AddQuestSet;
        [XmlIgnore]
        public string[] EndQuestSet;
        [XmlIgnore]
        public string[] AddSkill;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            item_set = Utility.Normalize(item_set);
            item_set2 = Utility.Normalize(item_set2);
            item_set3 = Utility.Normalize(item_set3);
            title_set = Utility.Normalize(title_set);
            addquest_set = Utility.Normalize(addquest_set);
            endquest_set = Utility.Normalize(endquest_set);
            World = Utility.Normalize(World);
            RisenWorld = Utility.Normalize(RisenWorld);
            quick_bar = Utility.Normalize(quick_bar);
            add_skill = Utility.Normalize(add_skill);

            WorldId = DataManager.Instance.WorldIdTemplates[World]?.Id ?? 0;
            RisenWorldId = DataManager.Instance.WorldIdTemplates[RisenWorld]?.Id ?? 0;

            string[] temp = Coord.Split(" ");
            Position = new Vector3F(float.Parse(temp[0]), float.Parse(temp[1]), float.Parse(temp[2]));
            Heading = byte.Parse(temp[3]);

            temp = RisenCoord.Split(" ");
            RisenPosition = new Vector3F(float.Parse(temp[0]), float.Parse(temp[1]), float.Parse(temp[2]));
            RisenHeading = byte.Parse(temp[3]);

            if (item_set != null) ItemSet1 = item_set.Replace(" ", string.Empty).Split(",");
            if (item_set2 != null) ItemSet2 = item_set2.Replace(" ", string.Empty).Split(",");
            if (item_set3 != null) ItemSet3 = item_set3.Replace(" ", string.Empty).Split(",");

            if (title_set != null) TitleSet = title_set.Replace(" ", string.Empty).Split(",");

            if (addquest_set != null) AddQuestSet = addquest_set.Replace(" ", string.Empty).Split(",");
            if (endquest_set != null) EndQuestSet = endquest_set.Replace(" ", string.Empty).Split(",");

            if (add_skill != null) AddSkill = add_skill.Replace(" ", string.Empty).Split(",");
        }
    }
}
