namespace GameWorldServer.Model.AionObject.Effects.Enums
{
    public enum SkillEffectStatus : short
    {
        None = 0,
        Stumble = 1,
        KnockBack = 2,
        OpenArial = 4,
        CloseArial = 8,
        Spin = 16,
        Block = 32,
        Parry = 64,
        Dodge = 128,
        Resist = 256
    }
}
