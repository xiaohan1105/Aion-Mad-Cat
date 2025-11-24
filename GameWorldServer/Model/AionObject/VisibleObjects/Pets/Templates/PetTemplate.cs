using Common.Models;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Pets.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Templates;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Pets.Templates
{
    public class PetTemplate : IVisibleObjectTemplate, ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("desc")]
        public string Desc;
        [XmlElement("func_type1")]
        public PetFunctionType FuncType1 = PetFunctionType.None;
        [XmlElement("func_type_name1")]
        public string FuncTypeName1;
        [XmlIgnore]
        public APetFunctionTemplate FunctionTemplate1;
        public PetDopingTemplate DopingFunction1 => FuncType1 == PetFunctionType.Doping ? FunctionTemplate1 as PetDopingTemplate : null;
        public PetBuffTemplate BuffFunction1 => FuncType1 == PetFunctionType.Buff ? FunctionTemplate1 as PetBuffTemplate : null;
        public PetMerchantTemplate MerchantFunction1 => FuncType1 == PetFunctionType.Merchant ? FunctionTemplate1 as PetMerchantTemplate : null;
        public PetWarehouseTemplate WarehouseFunction1 => FuncType1 == PetFunctionType.Warehouse ? FunctionTemplate1 as PetWarehouseTemplate : null;
        [XmlElement("func_type2")]
        public PetFunctionType FuncType2 = PetFunctionType.None;
        [XmlElement("func_type_name2")]
        public string FuncTypeName2;
        [XmlIgnore]
        public APetFunctionTemplate FunctionTemplate2;
        public PetDopingTemplate DopingFunction2 => FuncType2 == PetFunctionType.Doping ? FunctionTemplate2 as PetDopingTemplate : null;
        public PetBuffTemplate BuffFunction2 => FuncType2 == PetFunctionType.Buff ? FunctionTemplate2 as PetBuffTemplate : null;
        public PetMerchantTemplate MerchantFunction2 => FuncType2 == PetFunctionType.Merchant ? FunctionTemplate2 as PetMerchantTemplate : null;
        public PetWarehouseTemplate WarehouseFunction2 => FuncType2 == PetFunctionType.Warehouse ? FunctionTemplate2 as PetWarehouseTemplate : null;
        [XmlElement("enemy_alarm")]
        public bool EnemyAlarm = false;
        [XmlElement("pet_condition_reward")]
        public string PetConditionReward;
        [XmlElement("customize_color")]
        public string CustomizeColor;
        [XmlElement("color")]
        public string Color;
        [XmlElement("bag")]
        public string Bag;
        [XmlElement("customize_attach")]
        public bool CustomizeAttach;
        [XmlElement("attach_mesh_size")]
        public string AttachMeshSize;
        [XmlElement("combat_reaction")]
        public string CombatReaction;
        [XmlElement("iserect")]
        public bool Iserect;
        [XmlElement("bound_radius")]
        public BoundRadius BoundRadius;
        [XmlElement("scale")]
        public byte Scale;
        [XmlElement("altitude")]
        public float Altitude;
        [XmlElement("art_org_move_speed_normal_walk")]
        public float ArtOrgMoveSpeedNormalWalk;
        [XmlElement("art_org_speed_normal_run")]
        public float ArtOrgSpeedNormalRun;
        public int ModelId => Id;
        public int NameId => m_nameId;
        protected int m_nameId;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            Desc = Utility.Normalize(Desc);
            if (Desc != null && DataManager.Instance.Strings.Contains(Desc))
            {
                m_nameId = DataManager.Instance.Strings[Desc].Id;
            }
            else if (Desc != null)
            {
                Log.Warn($"{Id} Not found desc by name: {Desc}");
            }
            switch (FuncType1)
            {
                case PetFunctionType.Warehouse:
                    FunctionTemplate1 = DataManager.Instance.PetWarehouseTemplates[FuncTypeName1];
                    break;
                case PetFunctionType.Feeding:
                    break;
                case PetFunctionType.Doping:
                    FunctionTemplate1 = DataManager.Instance.PetDopingTemplates[FuncTypeName1];
                    break;
                case PetFunctionType.Buff:
                    FunctionTemplate1 = DataManager.Instance.PetBuffTemplates[FuncTypeName1];
                    break;
                case PetFunctionType.Merchant:
                    FunctionTemplate1 = DataManager.Instance.PetMerchantTemplates[FuncTypeName1];
                    break;
            }
            switch (FuncType2)
            {
                case PetFunctionType.Warehouse:
                    FunctionTemplate2 = DataManager.Instance.PetWarehouseTemplates[FuncTypeName2];
                    break;
                case PetFunctionType.Feeding:
                    break;
                case PetFunctionType.Doping:
                    FunctionTemplate2 = DataManager.Instance.PetDopingTemplates[FuncTypeName2];
                    break;
                case PetFunctionType.Buff:
                    FunctionTemplate2 = DataManager.Instance.PetBuffTemplates[FuncTypeName2];
                    break;
                case PetFunctionType.Merchant:
                    FunctionTemplate2 = DataManager.Instance.PetMerchantTemplates[FuncTypeName2];
                    break;
            }
            Bag = Utility.Normalize(Bag);
            PetConditionReward = Utility.Normalize(PetConditionReward);
        }
    }
}
