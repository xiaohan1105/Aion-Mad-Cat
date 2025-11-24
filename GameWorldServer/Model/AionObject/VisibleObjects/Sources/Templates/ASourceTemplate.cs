using Common.Models;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.VisibleObjects.Templates;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Sources.Templates
{
    public abstract class ASourceTemplate : IVisibleObjectTemplate, ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlIgnore]
        public int m_nameId = 0;
        [XmlElement("desc")]
        public string Desc;
        public int ModelId => Id;
        public int NameId => m_nameId;
        public virtual void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            if (Desc != null && DataManager.Instance.Strings.Contains(Desc))
            {
                m_nameId = DataManager.Instance.Strings.GetData(Desc).Id;
            }
            else if (Desc != null)
            {
                Log.Warn($"{Id} Not found desc by name: {Desc}");
            }
        }
    }
}
