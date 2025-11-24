using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Pets.Templates
{
    public class PetWarehouseTemplate : APetFunctionTemplate
    {
        [XmlElement("warehouse_slot_type")]
        public string WarehouseSlotType;//normal
        [XmlElement("warehouse_slot_count")]
        public byte WarehouseSlotCount;
    }
}
