using Common.Network.Packets.Aion;
using OpenSSL.Crypto;
using System;
using System.Collections.Generic;
using System.Text;

namespace AuthenticationServer.Network.Aion
{
    public class AuthenticationCrypter : Crypter
    {
        static Random rnd = new Random();
        public RSA Rsa;
        public byte[] EncryptedRSAModulus;
        BlowfishCipher Cipher;

        public byte[] PlayerKey = new byte[16];
        public AuthenticationCrypter()
        {
            rnd.NextBytes(PlayerKey);
            Cipher = new BlowfishCipher(PlayerKey);
            Rsa = new RSA();
            Rsa.GenerateKeys(1024, 65537, null, null);

            // Encrypt modulus
            EncryptedRSAModulus = Rsa.PublicModulus; ;
            if (EncryptedRSAModulus.Length == 0x81 && EncryptedRSAModulus[0] == 0x00)
            {
                byte[] tmp = new byte[0x80];
                Array.Copy(EncryptedRSAModulus, 1, tmp, 0, 0x80);
                EncryptedRSAModulus = tmp;
            }
            for (int i = 0; i < 4; i++)
            {
                byte temp = EncryptedRSAModulus[i];
                EncryptedRSAModulus[i] = EncryptedRSAModulus[0x4d + i];
                EncryptedRSAModulus[0x4d + i] = temp;
            }
            for (int i = 0; i < 0x40; i++)
            {
                EncryptedRSAModulus[i] = (byte)(EncryptedRSAModulus[i] ^ EncryptedRSAModulus[0x40 + i]);
            }
            for (int i = 0; i < 4; i++)
            {
                EncryptedRSAModulus[0x0d + i] = (byte)(EncryptedRSAModulus[0x0d + i] ^ EncryptedRSAModulus[0x34 + i]);
            }

            for (int i = 0; i < 0x40; i++)
            {
                EncryptedRSAModulus[0x40 + i] = (byte)(EncryptedRSAModulus[0x40 + i] ^ EncryptedRSAModulus[i]);
            }
        }
        public override bool Decrypt(ref byte[] data, int offset, int size)
        {
            Cipher.decipher(ref data, offset, size);
            return VerifyChecksum(ref data, offset, size);
        }
        public override int Encrypt(ref byte[] data, int offset, int size)
        {
            size += 8 - size % 8;
            AppendChecksum(ref data, offset, size);
            Cipher.cipher(ref data, offset, size);
            return size;
        }
        private void EncXORPass(ref byte[] data, int offset, int length, int key)
        {
            int stop = length - 8;
            int pos = 4 + offset;
            int edx;
            int ecx = key;

            while (pos < stop)
            {
                edx = data[pos] & 0xFF;
                edx |= (data[pos + 1] & 0xFF) << 8;
                edx |= (data[pos + 2] & 0xFF) << 16;
                edx |= (data[pos + 3] & 0xFF) << 24;
                ecx += edx;
                edx ^= ecx;
                data[pos++] = (byte)(edx & 0xFF);
                data[pos++] = (byte)(edx >> 8 & 0xFF);
                data[pos++] = (byte)(edx >> 16 & 0xFF);
                data[pos++] = (byte)(edx >> 24 & 0xFF);
            }

            data[pos++] = (byte)(ecx & 0xFF);
            data[pos++] = (byte)(ecx >> 8 & 0xFF);
            data[pos++] = (byte)(ecx >> 16 & 0xFF);
            data[pos] = (byte)(ecx >> 24 & 0xFF);
        }
        private bool VerifyChecksum(ref byte[] raw, int offset, int length)
        {
            if ((length & 3) != 0 || length <= 4)
            {
                return false;
            }

            long chksum = 0;
            int count = length - 4;
            long check;
            int i;

            for (i = offset; i < count; i += 4)
            {
                check = raw[i] & 0xff;
#pragma warning disable CS0675 // Bitwise-or operator used on a sign-extended operand
                check |= raw[i + 1] << 8 & 0xff00;
#pragma warning restore CS0675 // Bitwise-or operator used on a sign-extended operand
#pragma warning disable CS0675 // Bitwise-or operator used on a sign-extended operand
                check |= raw[i + 2] << 0x10 & 0xff0000;
#pragma warning restore CS0675 // Bitwise-or operator used on a sign-extended operand
                check |= raw[i + 3] << 0x18 & 0xff000000;
                chksum ^= check;
            }

            check = raw[i] & 0xff;
#pragma warning disable CS0675 // Bitwise-or operator used on a sign-extended operand
            check |= raw[i + 1] << 8 & 0xff00;
#pragma warning restore CS0675 // Bitwise-or operator used on a sign-extended operand
#pragma warning disable CS0675 // Bitwise-or operator used on a sign-extended operand
            check |= raw[i + 2] << 0x10 & 0xff0000;
#pragma warning restore CS0675 // Bitwise-or operator used on a sign-extended operand
            check |= raw[i + 3] << 0x18 & 0xff000000;
            check = raw[i] & 0xff;
#pragma warning disable CS0675 // Bitwise-or operator used on a sign-extended operand
            check |= raw[i + 1] << 8 & 0xff00;
#pragma warning restore CS0675 // Bitwise-or operator used on a sign-extended operand
#pragma warning disable CS0675 // Bitwise-or operator used on a sign-extended operand
            check |= raw[i + 2] << 0x10 & 0xff0000;
#pragma warning restore CS0675 // Bitwise-or operator used on a sign-extended operand
            check |= raw[i + 3] << 0x18 & 0xff000000;

            return 0 == chksum;
        }
        private void AppendChecksum(ref byte[] raw, int offset, int length)
        {
            long chksum = 0;
            int count = length - 4;
            long ecx;
            int i;

            for (i = offset; i < count; i += 4)
            {
                ecx = raw[i] & 0xff;
#pragma warning disable CS0675 // Bitwise-or operator used on a sign-extended operand
                ecx |= raw[i + 1] << 8 & 0xff00;
#pragma warning restore CS0675 // Bitwise-or operator used on a sign-extended operand
#pragma warning disable CS0675 // Bitwise-or operator used on a sign-extended operand
                ecx |= raw[i + 2] << 0x10 & 0xff0000;
#pragma warning restore CS0675 // Bitwise-or operator used on a sign-extended operand
                ecx |= raw[i + 3] << 0x18 & 0xff000000;
                chksum ^= ecx;
            }

            ecx = raw[i] & 0xff;
#pragma warning disable CS0675 // Bitwise-or operator used on a sign-extended operand
            ecx |= raw[i + 1] << 8 & 0xff00;
#pragma warning restore CS0675 // Bitwise-or operator used on a sign-extended operand
#pragma warning disable CS0675 // Bitwise-or operator used on a sign-extended operand
            ecx |= raw[i + 2] << 0x10 & 0xff0000;
#pragma warning restore CS0675 // Bitwise-or operator used on a sign-extended operand
            ecx |= raw[i + 3] << 0x18 & 0xff000000;
            raw[i] = (byte)(chksum & 0xff);
            raw[i + 1] = (byte)(chksum >> 0x08 & 0xff);
            raw[i + 2] = (byte)(chksum >> 0x10 & 0xff);
            raw[i + 3] = (byte)(chksum >> 0x18 & 0xff);
        }
    }
}
