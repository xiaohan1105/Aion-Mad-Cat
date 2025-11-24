using Common.Models;
using GameWorldServer.Model.Trade.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("client_npc_purchase_lists")]
    public class ClientPurchaseList : ITemplateFile<NpcGoodsList>
    {
        [XmlElement("client_npc_purchase_list")]
        public List<NpcGoodsList> Templates { get; set; }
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
