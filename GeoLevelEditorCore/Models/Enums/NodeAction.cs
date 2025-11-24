using System;

namespace GeoLevelEditorCore.Models.Enums
{
    [Flags]
    public enum NodeAction
    {
        None = 0,
        NodeDelete = 1,
        MeshDelete = 2,
        Update = 4,
    }
}
