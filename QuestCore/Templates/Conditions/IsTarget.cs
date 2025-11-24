using Common.Utilities;
using System.Xml.Serialization;

namespace QuestCore.Templates.Conditions
{
    public class IsTarget : ACondition
    {
        [XmlElement("who")]
        public virtual string WhoName { get; set; }

        public override void PostDeserialize()
        {
            WhoName = Utility.Normalize(WhoName);
        }
    }
}
