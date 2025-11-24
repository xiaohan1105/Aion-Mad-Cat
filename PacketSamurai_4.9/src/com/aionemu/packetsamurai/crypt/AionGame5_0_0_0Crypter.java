package com.aionemu.packetsamurai.crypt;

public class AionGame5_0_0_0Crypter extends AionGameCrypter
{
    public AionGame5_0_0_0Crypter() {
        super();
    }
    
    @Override
    int decodeOpcodec(final int op) {
        return (op ^ 0xD5) - 213;
    }
    
    @Override
    byte getStaticServerPacketCode() {
        return 0x56;
    }
    
    @Override
    byte getStaticClientPacketCode() {
        return 0x7D;
    }
}
