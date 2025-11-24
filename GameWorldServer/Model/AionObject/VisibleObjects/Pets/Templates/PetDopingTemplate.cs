using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Pets.Templates
{
    public class PetDopingTemplate : APetFunctionTemplate
    {
        [XmlElement("use_doping_drink")]
        public bool UseDopingDrink = false;
        [XmlElement("use_doping_food")]
        public bool UseDopingFood = false;
        [XmlElement("use_doping_scroll")]
        public byte UseDopingScroll;
    }
}
