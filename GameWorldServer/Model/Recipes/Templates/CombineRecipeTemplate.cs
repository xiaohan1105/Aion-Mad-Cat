using Common.Models;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Data.Templates.Models;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.Craft.Enums;
using System.Xml;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Recipes.Templates
{
    public class CombineRecipeTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("desc")]
        public string Desc { get; set; }
        [XmlIgnore]
        public ClientStringTemplate Description;
        [XmlElement("combineskill")]
        public CombineSkill CombineSkill { get; set; }
        [XmlElement("qualification_race")]
        public Race QualificationRace { get; set; }
        [XmlElement("required_skillpoint")]
        public short RequiredSkillpoint { get; set; }
        [XmlElement("auto_learn")]
        public int AutoLearn { get; set; }//0-1-2...6
        [XmlElement("task_type")]
        public bool TaskType { get; set; }//TODO
        [XmlElement("product")]
        public string Product { get; set; }
        [XmlElement("product_quantity")]
        public long ProductQuantity { get; set; }
        [XmlElement("combine_difficulty")]
        public int CombineDifficulty { get; set; }
        [XmlElement("combine_failure")]
        public int CombineFailure { get; set; }
        [XmlArray("combine_recipe_expansion")]
        [XmlArrayItem("data")]
        public CombineRecipeExpansion[] CombineRecipeExpansion { get; set; }
        [XmlElement("progress_success_adj")]
        public short ProgressSuccessAdj { get; set; }
        [XmlElement("progress_failure_adj")]
        public short ProgressFailureAdj { get; set; }
        [XmlElement("craft_delay_id")]
        public int? CraftDelayId { get; set; }
        [XmlElement("craft_delay_time")]
        public int CraftDelayTime { get; set; }
        [XmlElement("max_production_count")]
        public short? MaxProductionCount { get; set; }
        [XmlElement("require_dp")]
        public short? RequireDp { get; set; }

        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            Desc = Utility.Normalize(Desc);
            Description = DataManager.Instance.Strings[Desc];
            Product = Utility.Normalize(Product);
            if (CombineRecipeExpansion != null)
            {
                foreach (var recipe in CombineRecipeExpansion)
                {
                    recipe.PostDeserialize();
                }
            }
        }
    }
    public class CombineRecipeExpansion
    {
        [XmlElement("component_quantity")]
        public long ComponentQuantity { get; set; }
        [XmlElement("component1")]
        public string Component1 { get; set; }
        [XmlElement("compo1_quantity")]
        public long Compo1Quantity { get; set; }
        [XmlElement("compo1_recovery")]
        public long Compo1Recovery { get; set; }
        [XmlElement("component2")]
        public string Component2 { get; set; }
        [XmlElement("compo2_quantity")]
        public long Compo2Quantity { get; set; }
        [XmlElement("compo2_recovery")]
        public long Compo2Recovery { get; set; }
        [XmlElement("component3")]
        public string Component3 { get; set; }
        [XmlElement("compo3_quantity")]
        public long Compo3Quantity { get; set; }
        [XmlElement("compo3_recovery")]
        public long Compo3Recovery { get; set; }
        [XmlElement("component4")]
        public string Component4 { get; set; }
        [XmlElement("compo4_quantity")]
        public long Compo4Quantity { get; set; }
        [XmlElement("compo4_recovery")]
        public long Compo4Recovery { get; set; }
        [XmlElement("component5")]
        public string Component5 { get; set; }
        [XmlElement("compo5_quantity")]
        public long Compo5Quantity { get; set; }
        [XmlElement("compo5_recovery")]
        public long Compo5Recovery { get; set; }
        [XmlElement("component6")]
        public string Component6 { get; set; }
        [XmlElement("compo6_quantity")]
        public long Compo6Quantity { get; set; }
        [XmlElement("compo6_recovery")]
        public long Compo6Recovery { get; set; }
        [XmlElement("component7")]
        public string Component7 { get; set; }
        [XmlElement("compo7_quantity")]
        public long Compo7Quantity { get; set; }
        [XmlElement("compo7_recovery")]
        public long Compo7Recovery { get; set; }
        [XmlElement("component8")]
        public string Component8 { get; set; }
        [XmlElement("compo8_quantity")]
        public long Compo8Quantity { get; set; }
        [XmlElement("compo8_recovery")]
        public long Compo8Recovery { get; set; }

        public void PostDeserialize()
        {
            Component1 = Utility.Normalize(Component1);
            Component2 = Utility.Normalize(Component2);
            Component3 = Utility.Normalize(Component3);
            Component4 = Utility.Normalize(Component4);
            Component5 = Utility.Normalize(Component5);
            Component6 = Utility.Normalize(Component6);
            Component7 = Utility.Normalize(Component7);
            Component8 = Utility.Normalize(Component8);
        }
    }
}
