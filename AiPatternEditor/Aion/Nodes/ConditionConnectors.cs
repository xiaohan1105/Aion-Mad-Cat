using AiPatternEditor.Properties;
using Brainiac.Design.Nodes;
using static AiPatternEditor.Nodes.Node;

namespace AiPatternEditor.Nodes
{
    public class ConditionConnectors : Condition
	{
		protected ConnectorPatternInteract _genericChildren;

		public ConditionConnectors(string label, string description) : base(label, description)
		{
			_genericChildren = new ConnectorPatternInteract(_children, Resources.ConditionConnectorsTrue, "GenericChildren");
		}
	}
}
