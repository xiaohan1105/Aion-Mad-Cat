using System;
using System.IO;
using WorldInfoGenerator.FileFormats;

namespace WorldInfoGenerator.FileFormats.BinaryXml
{
    public class BinaryXmlStringTable
    {
        private byte[] m_data;

        public string getData(int index)
        {
            if (index == 0)
                return "";

            return ByteHelpers.ReadUTF16Z(m_data, index * 2);
        }

        public void Read(BinaryReader input)
        {
            int count = BinaryXmlFileHelpers.ReadPackedS32(input);
            m_data = input.ReadBytes(count);
        }
    }
}
