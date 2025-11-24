using Common.Network.Packets.Aion;

namespace GameWorldServer.Network.Aion
{
    public class GameWorldCrypter : Crypter
    {
        public Crypt crypt = new Crypt();

        public override bool Decrypt(ref byte[] data, int offset, int size)
        {
            crypt.decrypt(ref data, offset, size);
            return true;
        }
        public override int Encrypt(ref byte[] data, int offset, int size)
        {
            crypt.encrypt(ref data, offset, size);
            return size;
        }
    }
}
