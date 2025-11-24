using System.Collections.Generic;
using System.Xml.Serialization;

namespace QuestPatternEditor.Aion.Conditions
{
    public class IsKilled : ACondition
    {
        [XmlElement("who")]
        public List<string> WhoNames;//TODO
        public IsKilled() : base("IsKilled", "IsKilled")
        {

        }
    }
}
