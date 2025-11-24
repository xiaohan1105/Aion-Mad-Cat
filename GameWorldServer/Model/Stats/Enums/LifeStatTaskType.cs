using System;

namespace GameWorldServer.Model.Stats.Enums
{
    [Flags]
    public enum LifeStatTaskType
    {
        None = 0,
        HealthPointRestore = 1,
        ManaPointRestore = 1 << 1,
        FlyPointRestore = 1 << 2,
        FlyPointReduct = 1 << 3,
        All = HealthPointRestore | ManaPointRestore | FlyPointRestore
    }
}
