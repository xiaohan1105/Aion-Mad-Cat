using AiCore.Templates;
using AiCore.Templates.Actions;
using AiCore.Templates.Conditions;
using AiCore.Templates.Events;
using static Brainiac.Design.Nodes.Node;

namespace GameEditor.Ai.Nodes
{
    public partial class Node
	{
		public class ConnectorEvent : ConnectorMultiple
		{
			/// <summary>
			/// Creates a new connector which can hold a single child.
			/// </summary>
			/// <param name="connectedChildren">Usually the _children member of a node.</param>
			/// <param name="label">The label which is used to generate the individual label for each connected child. May contain {0} to include the index.</param>
			/// <param name="identifier">The identifier of the connector.</param>
			public ConnectorEvent(ConnectedChildren connectedChildren, string label, string identifier) : base(connectedChildren, label, identifier, 1, int.MaxValue)
			{
			}
			public override bool AcceptsChildren(Brainiac.Design.Nodes.Node child, int count)
			{
				if (child is AAction || child is ACondition) return false;
				if (child is OnBaseEvent)
                {
					if (Owner is BaseNpcAiPattern pattern)
					{
						if (pattern.Children.Contains(child)) return false;
					}
					else if (Owner is OnBaseEvent) return false;
                }
				if (child is EventPattern && Owner is BaseNpcAiPattern) return false;
				return base.AcceptsChildren(child, count);
			}
		}
	}
}
