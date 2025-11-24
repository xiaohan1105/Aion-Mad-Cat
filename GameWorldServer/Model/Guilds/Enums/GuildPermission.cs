using System;

namespace GameWorldServer.Model.Guilds.Enums
{
    [Flags]
    public enum GuildPermission : ushort
    {
        WarehouseWithdrawal = 1 << 2,
        Invite = 1 << 3,
        Kick = 1 << 4,
        Edit = 1 << 9,
        Arifact = 1 << 10,
        GuardianStone = 1 << 11,
        WarehouseDeposit = 1 << 12,
        DeputyDefault = WarehouseWithdrawal | Invite | Kick | Edit | Arifact | GuardianStone | WarehouseDeposit,
        CenturionDefault = Invite | Arifact | GuardianStone | WarehouseDeposit,
        LegionaryDefault = GuardianStone | WarehouseDeposit,
        VolunteerDefault = GuardianStone,
    }
}
