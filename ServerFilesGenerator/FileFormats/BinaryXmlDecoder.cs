using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml;

namespace ServerFilesGenerator.FileFormats
{
    public class BinaryXmlDecoder
    {
        private static void WriteNode(XmlWriter xw, BinaryXmlNode node)
        {
            xw.WriteStartElement(node.Name);
            foreach (var kvp in node.Attributes)
                xw.WriteAttributeString(kvp.Key, kvp.Value);

            foreach (BinaryXmlNode node1 in node.Children)
                WriteNode(xw, node1);

            if (node.Value != null)
                xw.WriteValue(node.Value);
            xw.WriteEndElement();
        }
        public static Stream Decode(BinaryReader input, bool includeBom = false)
        {
            var binaryXmlFile = new BinaryXmlFile();
            binaryXmlFile.Read(input);

            var settings = new XmlWriterSettings();
            settings.Encoding = new UnicodeEncoding(false, includeBom);
            settings.NewLineHandling = NewLineHandling.Entitize;
            settings.Indent = true;

            // use a MemoryStream instead of string to preserve encoding.
            var ms = new MemoryStream();
            using (var xw = XmlWriter.Create(ms, settings))
            {
                xw.WriteStartDocument();
                WriteNode(xw, binaryXmlFile.Root);
                xw.WriteEndDocument();
                xw.Close();
            }

            // Output the XML
            ms.Position = 0;
            return ms;
        }
    }
}
