namespace GameWorldServer.Model.AionObject.Teams.Enums
{
    public enum TeamType
    {
        Group,
        AutoGroup,
        Alliance,
        AllianceDef,
        AllianceOff
    }

    public static class TeamTypeFunctions
    {
        public static int GetId(this TeamType type)
        {
            switch (type)
            {
                case TeamType.Group:
                case TeamType.Alliance:
                case TeamType.AllianceDef:
                    return 0x3F;
                case TeamType.AllianceOff:
                case TeamType.AutoGroup:
                    return 0x02;
            }
            return 0;
        }
        public static int GetSubId(this TeamType type)
        {
            switch (type)
            {
                case TeamType.Group:
                case TeamType.Alliance:
                    return 0;
                case TeamType.AutoGroup:
                    return 1;
                case TeamType.AllianceOff:
                    return 3;
                case TeamType.AllianceDef:
                    return 4;
            }
            return 0;
        }
    }
}
