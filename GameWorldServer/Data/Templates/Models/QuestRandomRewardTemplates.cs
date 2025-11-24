using Common.Models;
using Common.Utilities;
using GameWorldServer.Model.Quests.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("quest_random_rewards")]
    public class QuestRandomRewardTemplates : ITemplateFile<QuestRandomRewardTemplate>
    {
        [XmlElement("quest_random_reward")]
        public List<QuestRandomRewardTemplate> Templates { get; set; }
        public int Size => Templates.Count;

        public void PostDeserialize(string fileName)
        {
            foreach (var template in Templates)
            {
                template.PostDeserialize();
            }
        }
    }
    public class QuestRandomRewardTemplateSet : DataSet<QuestRandomRewardTemplate>
    {
        public QuestRandomRewardItem GetReward(string name)
        {
            var template = GetData(name);
            if (template == null) return null;

            foreach (var item in template.QuestRandomRewardItems)
            {
                if (Utility.Probability(item.Prob, 1000000)) return item;
            }
            return template.QuestRandomRewardItems[Utility.Random.Next(template.QuestRandomRewardItems.Length)];
        }
    }
}
