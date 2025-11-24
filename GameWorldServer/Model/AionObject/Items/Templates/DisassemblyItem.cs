using Common.Models;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.Items.Templates
{
    public class DisassemblyItem : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlArray("disassemble_set_list")]
        [XmlArrayItem("data")]
        public DisassembleSet[] DisassembleSetList;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            if(DisassembleSetList != null)
            {
                foreach (var set in DisassembleSetList)
                {
                    set.PostDeserialize();
                }
            }
        }
    }
    public class DisassembleSet
    {
        [XmlElement("set_list_name_")]
        public string Name;
        [XmlElement("rate_")]
        public short Rate;//10000 = 100%
        [XmlElement("apply_level_")]
        public string m_applyLevel;
        [XmlElement("apply_class_")]
        public string m_applyClass;
        [XmlElement("apply_race_")]
        public Race Race = Race.All;
        [XmlIgnore]
        public byte MinLvl;
        [XmlIgnore]
        public byte MaxLvl;
        [XmlIgnore]
        public List<PlayerClass> PlayerClasses;
        [XmlIgnore]
        public DisassemblySetList DisassemblySetList;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            MinLvl = byte.MinValue;
            MaxLvl = byte.MaxValue;
            PlayerClasses = new List<PlayerClass>();
            string[] container;
            if(m_applyLevel != null)
            {
                container = m_applyLevel.Trim().Split("-");
                MinLvl = byte.Parse(container[0]);
                MaxLvl = byte.Parse(container[1]);
            }
            if (m_applyClass != null)
            {
                container = m_applyClass.Trim().Split(" ");
                foreach (var className in container)
                {
                    PlayerClasses.Add(Enum.Parse<PlayerClass>(className, true));
                }
            }
            DisassemblySetList = DataManager.Instance.DisassemblySetLists[Name];
        }
    }
}
