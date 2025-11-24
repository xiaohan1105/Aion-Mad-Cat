using Common.Models;
using Common.Utilities;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Jumping.Templates
{
    public class JumpingTitle : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlArray("title_expansion")]
        [XmlArrayItem("data")]
        public TitleExpansion[] TitleExpansions;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            if (TitleExpansions != null)
            {
                foreach (var title in TitleExpansions)
                {
                    title.PostDeserialize();
                }
            }
        }
        public class TitleExpansion
        {
            [XmlElement("title")]
            public string Title;
            public void PostDeserialize()
            {
                Title = Utility.Normalize(Title);
            }
        }
    }
}
