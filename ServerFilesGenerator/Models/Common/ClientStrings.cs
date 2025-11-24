using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ServerFilesGenerator.Models.Common
{
    [System.Xml.Serialization.XmlRoot("strings")]
    public class ClientStrings : IGameWorldTemplateFile
    {
        [XmlElement("string")]
        public List<ClientStringTemplate> Templates;

        [XmlIgnore]
        string _name;
        public override int Size => Templates.Count;

        public override string Name => _name;

        public override void PostDeserialize(string name)
        {
            _name = name;
            foreach (ClientStringTemplate template in Templates)
            {
                template.PostDeserialize();
                DataManager.StringsById.Add(template.Id, template);
                DataManager.StringsByName.Add(template.Name, template);
            }
            Templates.Clear();
        }

        public int GetSize()
        {
            return Templates.Count;
        }

    }
}
