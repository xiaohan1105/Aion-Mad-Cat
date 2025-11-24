using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Templates;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Templates
{
    public class NpcEquipments
    {
        [XmlElement("torso")]
        public string Torso;
        [XmlElement("leg")]
        public string Leg;
        [XmlElement("foot")]
        public string Foot;
        [XmlElement("shoulder")]
        public string Shoulder;
        [XmlElement("glove")]
        public string Glove;
        [XmlElement("main")]
        public string Main;
        [XmlElement("sub")]
        public string Sub;

        [XmlAnyElement]
        public List<XmlElement> OtherElements;

        [XmlIgnore]
        public EquipmentSlot EquipSlots;
        [XmlIgnore]
        public List<int> ItemIds;

        public void PostDeserialize()
        {
            EquipSlots = 0;
            ItemIds = new List<int>();
            ItemTemplate template;
            Torso = Utility.Normalize(Torso);
            Leg = Utility.Normalize(Leg);
            Foot = Utility.Normalize(Foot);
            Shoulder = Utility.Normalize(Shoulder);
            Glove = Utility.Normalize(Glove);
            Main = Utility.Normalize(Main);
            Sub = Utility.Normalize(Sub);
            if (Main != null)
            {
                if (DataManager.Instance.ItemTemplates.Contains(Main))
                {
                    template = DataManager.Instance.ItemTemplates.GetData(Main);
                    EquipSlots |= EquipmentSlot.MainHand;
                    ItemIds.Add(template.Id);
                }
                else
                {
                    //Log.Warn($"Not found npc equip item name: {Main}");
                }
            }
            if (Sub != null)
            {
                if (DataManager.Instance.ItemTemplates.Contains(Sub))
                {
                    template = DataManager.Instance.ItemTemplates.GetData(Sub);
                    EquipSlots |= EquipmentSlot.SubHand;
                    ItemIds.Add(template.Id);
                }
                else
                {
                    //Log.Warn($"Not found npc equip item name: {Sub}");
                }
            }
            if (Torso != null)
            {
                if (DataManager.Instance.ItemTemplates.Contains(Torso))
                {
                    template = DataManager.Instance.ItemTemplates.GetData(Torso);
                    EquipSlots |= EquipmentSlot.Torso;
                    ItemIds.Add(template.Id);
                }
                else
                {
                    //Log.Warn($"Not found npc equip item name: {Torso}");
                }
            }
            if (Glove != null)
            {
                if (DataManager.Instance.ItemTemplates.Contains(Glove))
                {
                    template = DataManager.Instance.ItemTemplates.GetData(Glove);
                    EquipSlots |= EquipmentSlot.Hands;
                    ItemIds.Add(template.Id);
                }
                else
                {
                    //Log.Warn($"Not found npc equip item name: {Glove}");
                }
            }
            if (Foot != null)
            {
                if (DataManager.Instance.ItemTemplates.Contains(Foot))
                {
                    template = DataManager.Instance.ItemTemplates.GetData(Foot);
                    EquipSlots |= EquipmentSlot.Foot;
                    ItemIds.Add(template.Id);
                }
                else
                {
                    //Log.Warn($"Not found npc equip item name: {Foot}");
                }
            }
            if (Shoulder != null)
            {
                if (DataManager.Instance.ItemTemplates.Contains(Shoulder))
                {
                    template = DataManager.Instance.ItemTemplates.GetData(Shoulder);
                    EquipSlots |= EquipmentSlot.Shoulders;
                    ItemIds.Add(template.Id);
                }
                else
                {
                    //Log.Warn($"Not found npc equip item name: {Shoulder}");
                }
            }
            if (Leg != null)
            {
                if (DataManager.Instance.ItemTemplates.Contains(Leg))
                {
                    template = DataManager.Instance.ItemTemplates.GetData(Leg);
                    EquipSlots |= EquipmentSlot.Legs;
                    ItemIds.Add(template.Id);
                }
                else
                {
                    //Log.Warn($"Not found npc equip item name: {Leg}");
                }
            }
        }
    }
}
