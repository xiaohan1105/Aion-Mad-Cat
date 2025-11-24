using System;
using System.Collections.Generic;
using System.Text;

namespace GeoLevelEditorCore.Models
{
    public abstract class ZoneInfo
    {
        public abstract string ZoneName { get; }
        public abstract PointsInfo ZonePointsInfo { get; }
    }
}
