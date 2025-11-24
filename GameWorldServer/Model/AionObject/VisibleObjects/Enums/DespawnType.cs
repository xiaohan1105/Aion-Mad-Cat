namespace GameWorldServer.Model.AionObject.VisibleObjects.Enums
{
    public enum DespawnType
    {
        DieRed,
        DieBlue,
        Hide,
        HideSlow
    }
    public static class DespawnTypeFunctions
    {
        public static byte GetTime(this DespawnType despawnType)
        {
            switch (despawnType)
            {
                case DespawnType.DieRed:
                case DespawnType.DieBlue:
                case DespawnType.HideSlow:
                    return 15;
                case DespawnType.Hide:
                    return 0;
            }
            return 0;
        }
        public static byte GetMask(this DespawnType despawnType)
        {
            switch (despawnType)
            {
                case DespawnType.DieRed:
                    return 1;
                case DespawnType.DieBlue:
                    return 0;
                case DespawnType.HideSlow:
                case DespawnType.Hide:
                    return 15;
            }
            return 0;
        }
    }
}
