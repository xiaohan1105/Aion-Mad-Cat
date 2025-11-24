using Common.Models;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates
{
    [XmlRoot("player_character_initial_data")]
    public class PlayerInitialData : ITemplateFile<PlayerInitialData>, ITemplate
    {
        public List<PlayerInitialData> Templates => new List<PlayerInitialData>(new PlayerInitialData[] { this });
        [XmlElement("start_point")]
        public StartPointTemplate[] StartPoints;
        [XmlElement("items")]
        public ItemList[] ItemLists;
        public int Id => 0;
        public string Name => string.Empty;
        public int Size => 1;
        public void PostDeserialize(string fileName)
        {

        }
    }
    public class PlayerInitialInfo : DataSet<PlayerInitialData>
    {
        protected PlayerInitialData m_initialData;
        public StartPointTemplate this[Race Race] => m_initialData.StartPoints.FirstOrDefault(i => i.Race == Race);
        public ItemList this[PlayerClass Class] => m_initialData.ItemLists.FirstOrDefault(i => i.PlayerCharacterClass == Class);
        protected override void InitData(ITemplateFile<PlayerInitialData> templateFile)
        {
            m_initialData = templateFile.Templates.ElementAt(0);
        }
    }
}
