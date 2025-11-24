using Brainiac.Design.Attributes;
using System.Xml.Serialization;

namespace AiPatternEditor.Actions
{
    public class RandomMove : AAction
    {
        [DesignerInteger("TimeToMove", "TimeToMove", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "Millisec")]
        [XmlElement("time_to_move")]
        public virtual int TimeToMove { get; set; }
        public RandomMove() : base("RandomMove ", "RandomMove")
        {

        }
    }
}
