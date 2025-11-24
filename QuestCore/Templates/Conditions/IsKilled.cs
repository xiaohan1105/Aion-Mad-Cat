using Common.Utilities;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace QuestCore.Templates.Conditions
{
    public class IsKilled : ACondition
    {
        [XmlElement("who")]
        public List<string> WhoNames;

        public override void PostDeserialize()
        {
            for (int i = 0; i < WhoNames.Count; i++)
            {
                WhoNames[i] = Utility.Normalize(WhoNames[i]);
            }
        }
    }
}
