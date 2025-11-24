using Brainiac.Design.Nodes;
using static AionPlugin.Nodes.Node;

namespace QuestPatternEditor.Aion.Actions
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
