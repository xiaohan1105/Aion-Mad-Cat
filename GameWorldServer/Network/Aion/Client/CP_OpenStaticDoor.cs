using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_OpenStaticDoor : ClientPacket
    {
        int _doorId;

        public override void ReadProcessPacket()
        {
            _doorId = ReadInt();
        }

        public override void RunProcessPacket()
        {
            //((AionClientConnection)Connection).PlayerCharacter.SendPacket(new SP_Emotion(0, EmotionType.OpenDoor, 0x9));
        }
    }
}
