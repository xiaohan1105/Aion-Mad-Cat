using Common.Utilities;
using QuestCore.Templates.Events;
using QuestCore.Templates.Interfaces;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace QuestCore.Templates.Patterns.Hunt.Events
{
    public class OnKilledNpcH : OnKilledNpc
    {
        [XmlElement("kill_npcs_group")]
        public virtual List<KillNpcsGroup> KillNpcsGroups { get; set; }
        public override void PostDeserialize(IQuestAiPattern questAiPattern)
        {
            base.PostDeserialize(questAiPattern);
            foreach (var killNpcGroup in KillNpcsGroups)
            {
                killNpcGroup.PostDeserialize();
            }
        }
    }
    public class KillNpcsGroup
    {
        [XmlAttribute("section")]
        public virtual byte Section { get; set; }
        [XmlAttribute("num")]
        public virtual short Number { get; set; }
        [XmlElement("kill_npc")]
        public virtual List<string> KillNpcs { get; set; }
        public void PostDeserialize()
        {
            for (int i = 0; i < KillNpcs.Count; i++)
            {
                KillNpcs[i] = Utility.Normalize(KillNpcs[i]);
            }
        }
    }
}
