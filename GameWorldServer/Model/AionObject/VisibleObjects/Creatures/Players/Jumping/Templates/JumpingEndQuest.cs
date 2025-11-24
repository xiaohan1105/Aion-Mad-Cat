using Common.Models;
using Common.Utilities;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Jumping.Templates
{
    public class JumpingEndQuest : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlArray("endquest_expansion")]
        [XmlArrayItem("data")]
        public EndQuestExpansion[] EndQuestExpansions;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            if (EndQuestExpansions != null)
            {
                foreach (var endQuest in EndQuestExpansions)
                {
                    endQuest.PostDeserialize();
                }
            }
        }
        public class EndQuestExpansion
        {
            [XmlElement("end_quest")]
            public string EndQuest;
            public void PostDeserialize()
            {
                EndQuest = Utility.Normalize(EndQuest);
            }
        }
    }
}
