using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_InfluenceRatio : ServerPacket
    {
        float[] m_influenceGlobal;
        IEnumerable<KeyValuePair<uint, float[]>> m_influences;

        public SP_InfluenceRatio(float[] influenceGlobal, IEnumerable<KeyValuePair<uint, float[]>> influences)
        {
            m_influenceGlobal = influenceGlobal;
            m_influences = influences;
        }

        public override void WritePacket()
        {
            WriteInt(3600 - DateTime.Now.Second);
            WriteFloat(m_influenceGlobal[(int)Race.PcLight]);
            WriteFloat(m_influenceGlobal[(int)Race.PcDark]);
            WriteFloat(m_influenceGlobal[(int)Race.Dragon]);

            WriteShort(m_influences.Count());
            foreach (var influence in m_influences)
            {
                WriteUInt(influence.Key);
                WriteFloat(influence.Value[(int)Race.PcLight]);
                WriteFloat(influence.Value[(int)Race.PcDark]);
                WriteFloat(influence.Value[(int)Race.Dragon]);
            }
        }
    }
}
