using Crytek.FileFormats.Pak;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace Crytek.FileFormats.Xml
{
    [XmlRoot("LevelData")]
    public class LevelData
    {
        public LevelInfo LevelInfo { get; set; }
        public Vegetation Vegetation { get; set; }
    }

    public class LevelInfo
    {
        [XmlAttribute("HeightmapUnitSize")]
        public short HeightmapUnitSize { get; set; }
        [XmlAttribute("HeightmapXSize")]
        public short HeightmapXSize { get; set; }
        [XmlAttribute("HeightmapYSize")]
        public short HeightmapYSize { get; set; }
        [XmlAttribute("WaterLevel")]
        public float WaterLevel { get; set; }
    }

    public class Vegetation
    {
        [XmlElement("Object")]
        public List<VObject> Objects { get; set; }
    }

    public class VObject
    {
        [XmlAttribute("FileName")]
        public string FileName { get; set; }
    }
    public static class LevelDataLoader
    {
        public static LevelData Load(DirManager levelDir, string levelFolder = "")
        {
            LevelData data = null;
            XmlSerializer ser = new XmlSerializer(typeof(LevelData));
            using (var stream = levelDir.OpenFile(Path.Combine(levelFolder, "leveldata.xml")))
            {
                if (stream != null)
                {
                    data = (LevelData)ser.Deserialize(stream);
                }
            }
            return data;
        }
    }
}
