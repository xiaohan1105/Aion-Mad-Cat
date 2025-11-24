using Common.Models;
using GameWorldServer.Model.Luna.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;


namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("client_luna_consume_rewards")]
    public class LunaConsumeRewardTemplates : ITemplateFile<LunaConsumeRewardTemplate>
    {
        [XmlElement("client_luna_consume_reward")]
        public List<LunaConsumeRewardTemplate> Templates { get; set; }
        public int Size => Templates.Count;
        public void PostDeserialize(string fileName)
        {
            foreach (var template in Templates)
            {
                template.PostDeserialize();
            }
        }
    }
}
