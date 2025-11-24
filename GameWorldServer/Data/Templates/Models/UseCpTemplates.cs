using Common.Models;
using GameWorldServer.Model.CP.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("client_use_cps")]
    public class UseCpTemplates : ITemplateFile<UseCpTemplate>
    {
        [XmlElement("client_use_cp")]
        public List<UseCpTemplate> Templates { get; set; }
        public int Size => Templates.Count;

        public void PostDeserialize(string fileName)
        {
            foreach (var template in Templates)
            {
                template.PostDeserialize();
            }
        }
    }
}
