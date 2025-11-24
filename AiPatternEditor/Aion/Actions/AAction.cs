using Brainiac.Design.Nodes;
using static AiPatternEditor.Nodes.Node;

namespace AiPatternEditor.Actions
{
    public abstract class AAction : Action
    {
        protected ConnectorPatternInteract _genericChildren;
        protected AAction(string label, string description) : base(label, description)
        {
            _genericChildren = new ConnectorPatternInteract(_children, "", "GenericChildren");
        }
    }
}
