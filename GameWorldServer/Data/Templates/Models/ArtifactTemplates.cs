using Common.Models;
using GameWorldServer.Model.Abyss.Artifact.Templates;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("artifacts")]
    public class ArtifactTemplates : ITemplateFile<ArtifactTemplate>
    {
        [XmlElement("artifact")]
        public List<ArtifactTemplate> Templates { get; set; }
        public int Size => Templates.Count;

        public void PostDeserialize(string fileName)
        {
            foreach (var template in Templates)
            {
                template.PostDeserialize();
            }
        }
    }
    public class ArtifactTemplateSet : DataSet<ArtifactTemplate>
    {
        public ArtifactTemplate GetTemplateByAbyssId(int abyssId)
        {
            return m_dataByName.FirstOrDefault(a => a.Value.AbyssId == abyssId).Value ?? null;
        }
    }
}
