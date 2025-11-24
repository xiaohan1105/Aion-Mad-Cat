namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Enums
{
    public enum NpcObjectType : short
    {
        Normal = 1,
        Summon = 1 << 1,
        Homing = 1 << 4,
        Trap = 1 << 5,
        SkillArea = 1 << 6,
        Totem = 1 << 7,
        GroupGate = 1 << 8,
        Servant = 1 << 10,
        Pet = 1 << 11
    }
}
