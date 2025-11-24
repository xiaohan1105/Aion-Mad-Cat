using AiPatternEditor.Nodes;

namespace AiPatternEditor.Conditions
{
    public abstract class ACondition : ConditionConnectors
    {
        protected ACondition(string label, string description) : base(label, description)
        {
            
        }
    }
}
