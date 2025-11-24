using QuestPatternEditor.Aion;
using QuestPatternEditor.Aion.Events;
using static Brainiac.Design.Nodes.Node;

namespace AionPlugin.Nodes
{
    public partial class Node
    {
        public class ConnectorPattern : ConnectorMultiple
		{
			/// <summary>
			/// Creates a new connector which can hold a single child.
			/// </summary>
			/// <param name="connectedChildren">Usually the _children member of a node.</param>
			/// <param name="label">The label which is used to generate the individual label for each connected child. May contain {0} to include the index.</param>
			/// <param name="identifier">The identifier of the connector.</param>
			public ConnectorPattern(ConnectedChildren connectedChildren, string label, string identifier) : base(connectedChildren, label, identifier, 1, int.MaxValue)
			{
			}
			public override bool AcceptsChildren(Brainiac.Design.Nodes.Node child, int count)
			{
                if (Owner is AOnEvent && child is EventPattern)
                {
					return base.AcceptsChildren(child, count);
				}
				return false;
			}
		}
    }
}
