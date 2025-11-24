using Common.Models;
using GameWorldServer.Model.AionObject.VisibleObjects.Rides.Templates;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("client_ride_datas")]
    public class RideTemplates : ITemplateFile<RideTemplate>
    {
        [XmlElement("client_ride_data")]
        public List<RideTemplate> Templates { get; set; }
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
