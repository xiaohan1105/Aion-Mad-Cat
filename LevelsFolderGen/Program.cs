using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace LevelsFolderGen
{
    public class Program
    {
        //WorldId, zonemap
        public static string _fromFolderPath = @"C:\Users\Hikaru\Documents\Aion Mad Cat\GameWorldServer\Data\Templates\World\Zones";
        public static string _fromWorldPath = @"D:\Aion-LFP-Project\liveforplay-aion\LiveforPlay\LiveforPlay\bin\Debug\Client\Data\World\";
        public static string _toFolderPath = @"C:\Users\Hikaru\Documents\Aion Mad Cat\GeodataBuilder\bin\Debug\netcoreapp3.1\out";
        static void Main(string[] args)
        {
            XmlSerializer ser = new XmlSerializer(typeof(ClientWorld));
            ClientWorld clientWorld = (ClientWorld)ser.Deserialize(new StreamReader(Path.Combine(_fromWorldPath, "WorldId.xml")));
            clientWorld.PostDeserialize();
            foreach (var template in clientWorld.WorldDataTemplates)
            {
                if(File.Exists(Path.Combine(_fromFolderPath, $"client_world_{template.Name.ToLower()}.xml")))
                {
                    if (File.Exists(Path.Combine(_toFolderPath, $"{template.Id}.xml")))
                        File.Delete(Path.Combine(_toFolderPath, $"{template.Id}.xml"));
                    File.Copy(Path.Combine(_fromFolderPath, $"client_world_{template.Name.ToLower()}.xml"), Path.Combine(_toFolderPath, $"{template.Id}.xml"));
                }
                    
            }

            Console.ReadLine();
        }
    }
}
