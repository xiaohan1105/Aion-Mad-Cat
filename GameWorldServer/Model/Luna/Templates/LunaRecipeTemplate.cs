using Common.Models;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.Luna.Enums;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Luna.Templates
{
    public class LunaRecipeTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("set_group")]
        public LuneRecipeGroup SetGroup;
        [XmlElement("qualification_race")]
        public Race QualificationRace;
        [XmlElement("combine_rate")]
        public byte CombineRate;
        [XmlElement("product")]
        public string Product;
        [XmlIgnore]
        public int ProductId;
        [XmlElement("product_quantity")]
        public int ProductQuantity;
        [XmlElement("component_quantity")]
        public int ComponentQuantity;
        #region component1
        [XmlElement("component1")]
        public string Component1;
        [XmlElement("compo1_quantity")]
        public int Compo1Quantity;
        [XmlElement("compo1_recovery")]
        public int Compo1Recovery;
        #endregion
        #region component2
        [XmlElement("component2")]
        public string Component2;
        [XmlElement("compo2_quantity")]
        public int Compo2Quantity;
        [XmlElement("compo2_recovery")]
        public int Compo2Recovery;
        #endregion
        #region component3
        [XmlElement("component3")]
        public string Component3;
        [XmlElement("compo3_quantity")]
        public int Compo3Quantity;
        [XmlElement("compo3_recovery")]
        public int Compo3Recovery;
        #endregion
        #region component4
        [XmlElement("component4")]
        public string Component4;
        [XmlElement("compo4_quantity")]
        public int Compo4Quantity;
        [XmlElement("compo4_recovery")]
        public int Compo4Recovery;
        #endregion
        #region component5
        [XmlElement("component5")]
        public string Component5;
        [XmlElement("compo5_quantity")]
        public int Compo5Quantity;
        [XmlElement("compo5_recovery")]
        public int Compo5Recovery;
        #endregion
        [XmlIgnore]
        public LunaRecipeComponent[] Components;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            Product = Utility.Normalize(Product);
            ProductId = DataManager.Instance.ItemTemplates[Product]?.Id ?? 0;
            Component1 = Utility.Normalize(Component1);
            Component2 = Utility.Normalize(Component2);
            Component3 = Utility.Normalize(Component3);
            Component4 = Utility.Normalize(Component4);
            Component5 = Utility.Normalize(Component5);

            Components = new LunaRecipeComponent[ComponentQuantity];

            if (ComponentQuantity >= 1)
                Components[0] = new LunaRecipeComponent(Component1, Compo1Quantity, Compo1Recovery);
            if (ComponentQuantity >= 2)
                Components[1] = new LunaRecipeComponent(Component2, Compo2Quantity, Compo2Recovery);
            if (ComponentQuantity >= 3)
                Components[2] = new LunaRecipeComponent(Component3, Compo3Quantity, Compo3Recovery);
            if (ComponentQuantity >= 4)
                Components[3] = new LunaRecipeComponent(Component4, Compo4Quantity, Compo4Recovery);
            if (ComponentQuantity >= 5)
                Components[4] = new LunaRecipeComponent(Component5, Compo5Quantity, Compo5Recovery);
        }
    }
    public class LunaRecipeComponent
    {
        #region Variables
        protected string m_componentName;
        protected int m_quantity;
        protected int m_recovery;
        #endregion
        #region Properties
        public string ComponentName => m_componentName;
        public int Quantity => m_quantity;
        public int Recovery => m_recovery;
        #endregion
        public LunaRecipeComponent(string componentName, int quantity, int recovery)
        {
            m_componentName = componentName;
            m_quantity = quantity;
            m_recovery = recovery;
        }
    }
}
