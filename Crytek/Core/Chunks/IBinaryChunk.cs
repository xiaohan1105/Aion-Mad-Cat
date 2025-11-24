using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Crytek.Core.Chunks
{
    interface IBinaryChunk
    {
        void Read(BinaryReader reader);
        void Write(BinaryWriter writer);
    }
}
