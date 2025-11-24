using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Pets.Templates
{
    public class PetMerchantTemplate : APetFunctionTemplate
    {
        [XmlElement("rate_price")]
        public byte RatePrice;
    }
}
