using Common.Models;
using Common.Utilities;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Jumping.Templates
{
    public class JumpingAddQuest : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlArray("addquest_expansion")]
        [XmlArrayItem("data")]
        public AddQuestExpansion[] AddQuestExpansions;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            if (AddQuestExpansions != null)
            {
                foreach (var addQuest in AddQuestExpansions)
                {
                    addQuest.PostDeserialize();
                }
            }
        }
        public class AddQuestExpansion
        {
            [XmlElement("add_quest")]
            public string AddQuest;
            public void PostDeserialize()
            {
                AddQuest = Utility.Normalize(AddQuest);
            }
        }
    }
}
