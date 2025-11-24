using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace ServerFilesGenerator.FileFormats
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
