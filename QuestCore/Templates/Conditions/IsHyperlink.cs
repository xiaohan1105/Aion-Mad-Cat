using Common.Utilities;
using System.Xml.Serialization;

namespace QuestCore.Templates.Conditions
{
    public class IsHyperlink : ACondition
    {
        [XmlElement("link")]
        public string LinkName;

        public override void PostDeserialize()
        {
            LinkName = Utility.Normalize(LinkName);
        }
    }
}
