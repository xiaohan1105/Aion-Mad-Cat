using AionPlugin.Nodes;

namespace QuestPatternEditor.Aion.Conditions
{
    public abstract class ACondition : ConditionConnectors
    {
        protected ACondition(string label, string description) : base(label, description)
        {

        }
    }
}
