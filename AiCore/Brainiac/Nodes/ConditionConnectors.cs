using Brainiac.Design.Nodes;
using static GameEditor.Ai.Nodes.Node;

namespace AiCore.Brainiac.Nodes
{
    public class ConditionConnectors : Condition
    {
        protected ConnectorPatternInteract _genericChildren;

        public ConditionConnectors(string label, string description) : base(label, description)
        {
            _genericChildren = new ConnectorPatternInteract(_children, "True", "GenericChildren");
        }
    }
}
