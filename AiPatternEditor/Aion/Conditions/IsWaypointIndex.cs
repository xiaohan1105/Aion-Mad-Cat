using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Conditions
{
    public class IsWaypointIndex : ACondition
    {
        [DesignerShort("dir", "dir", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, short.MaxValue, 1, "index")]
        public short Index { get; set; }
        public IsWaypointIndex()
            : base("IsWaypointIndex", "IsWaypointIndex")

        {
        }
    }
}
