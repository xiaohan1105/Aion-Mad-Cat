using Common.Models;
using Common.Utilities;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot(ElementName = "npc_tribe_relations")]
    public class ClientTribeRelations : ITemplateFile<TribeRelation>
    {
        [XmlElement("tribe")]
        public List<TribeRelation> Templates { get; set; }
        public int Size => Templates.Count;
        public void PostDeserialize(string fileName)
        {
            foreach (var tribeRelation in Templates)
            {
                tribeRelation.PostDeserialize();
            }
        }
    }
    public class TribeRelation : ITemplate
    {
        public int Id => 0;
        [XmlAttribute("Tribe")]
        public string Name { get; set; }
        [XmlElement("aggressive")]
        public string AggressiveString = null;
        [XmlElement("hostile")]
        public string HostileString = null;
        [XmlElement("neutral")]
        public string NeutralString = null;
        [XmlElement("friendly")]
        public string FriendlyString = null;
        [XmlElement("support")]
        public string SupportString = null;
        [XmlElement("none")]
        public string NoneString = null;
        [XmlElement("base_tribe")]
        public string BaseTribeString = null;

        [XmlIgnore]
        public TribeRelation BaseTribe { get; private set; } = null;
        [XmlIgnore]
        public HashSet<string> AggressiveTribes { get; private set; } = new HashSet<string>();
        [XmlIgnore]
        public HashSet<string> HostileTribes { get; private set; } = new HashSet<string>();
        [XmlIgnore]
        public HashSet<string> NeutralTribes { get; private set; } = new HashSet<string>();
        [XmlIgnore]
        public HashSet<string> FriendlyTribes { get; private set; } = new HashSet<string>();
        [XmlIgnore]
        public HashSet<string> SupportTribes { get; private set; } = new HashSet<string>();
        [XmlIgnore]
        public HashSet<string> NoneTribes { get; private set; } = new HashSet<string>();
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            BaseTribeString = Utility.Normalize(BaseTribeString);
            if (AggressiveString != null)
            {
                AggressiveString = Utility.Normalize(AggressiveString);
                AggressiveTribes = new HashSet<string>(AggressiveString.Split(','));
            }
            if (HostileString != null)
            {
                HostileString = Utility.Normalize(HostileString);
                HostileTribes = new HashSet<string>(HostileString.Split(','));
            }
            if (NeutralString != null)
            {
                NeutralString = Utility.Normalize(NeutralString);
                NeutralTribes = new HashSet<string>(NeutralString.Split(','));
            }
            if (FriendlyString != null)
            {
                FriendlyString = Utility.Normalize(FriendlyString);
                FriendlyTribes = new HashSet<string>(FriendlyString.Split(','));
            }
            if (SupportString != null)
            {
                SupportString = Utility.Normalize(SupportString);
                SupportTribes = new HashSet<string>(SupportString.Split(','));
            }
            if (NoneString != null)
            {
                NoneString = Utility.Normalize(NoneString);
                NoneTribes = new HashSet<string>(NoneString.Split(','));
            }
        }
        public bool IsAggressive(TribeRelation tribe)
        {
            if (tribe == null) return false;
            if (AggressiveTribes.Contains(tribe.Name) || AggressiveTribes.Contains("ALL"))
            {
                return true;
            }
            if(BaseTribe != null && BaseTribe.IsAggressive(tribe))
            {
                return true;
            }
            if(tribe.BaseTribe != null && IsAggressive(tribe.BaseTribe))
            {
                return true;
            }
            return false;
        }
        public bool IsFriendly(TribeRelation tribe)
        {
            if (tribe == null) return false;
            if (tribe.Name == Name || FriendlyTribes.Contains("ALL")) return true;
            if (FriendlyTribes.Contains(tribe.Name))
            {
                return true;
            }
            if (BaseTribe != null && BaseTribe.IsFriendly(tribe))
            {
                return true;
            }
            if (tribe.BaseTribe != null && IsFriendly(tribe.BaseTribe))
            {
                return true;
            }
            return false;
        }
        public bool IsSupport(TribeRelation tribe)
        {
            if (tribe == null) return false;
            if (SupportTribes.Contains(tribe.Name) || SupportTribes.Contains("ALL"))
            {
                return true;
            }
            if (BaseTribe != null && BaseTribe.IsSupport(tribe))
            {
                return true;
            }
            if (tribe.BaseTribe != null && IsSupport(tribe.BaseTribe))
            {
                return true;
            }
            return false;
        }
        public bool IsNone(TribeRelation tribe)
        {
            if (tribe == null) return false;
            if (IsAggressive(tribe)) return false;

            if (NoneTribes.Contains(tribe.Name) || NoneTribes.Contains("ALL"))
            {
                return true;
            }
            if (BaseTribe != null && BaseTribe.IsNone(tribe))
            {
                return true;
            }
            if (tribe.BaseTribe != null && IsNone(tribe.BaseTribe))
            {
                return true;
            }
            return false;
        }
        public bool IsNeutral(TribeRelation tribe)
        {
            if (tribe == null) return false;
            if (NeutralTribes.Contains(tribe.Name) || NeutralTribes.Contains("ALL"))
            {
                return true;
            }
            if (BaseTribe != null && BaseTribe.IsNeutral(tribe))
            {
                return true;
            }
            if (tribe.BaseTribe != null && IsNeutral(tribe.BaseTribe))
            {
                return true;
            }
            return false;
        }
        public bool IsHostile(TribeRelation tribe)
        {
            if (tribe == null) return false;
            if (HostileTribes.Contains(tribe.Name) || HostileTribes.Contains("ALL"))
            {
                return true;
            }
            if (BaseTribe != null && BaseTribe.IsHostile(tribe))
            {
                return true;
            }
            if (tribe.BaseTribe != null && IsHostile(tribe.BaseTribe))
            {
                return true;
            }
            return false;
        }
        internal void SetBaseTribe()
        {
            if (BaseTribeString != null)
            {
                BaseTribe = DataManager.Instance.TribeRelations.GetData(BaseTribeString);
            }
        }
    }
}
