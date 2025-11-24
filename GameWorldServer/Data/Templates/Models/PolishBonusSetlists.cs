using Common.Models;
using GameWorldServer.Model.AionObject.Items.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("polish_bonus_setlists")]
    public class PolishBonusSetlists : ITemplateFile<PolishBonusSetlist>
    {
        [XmlElement("polish_bonus_setlist")]
        public List<PolishBonusSetlist> Templates { get; set; }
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
