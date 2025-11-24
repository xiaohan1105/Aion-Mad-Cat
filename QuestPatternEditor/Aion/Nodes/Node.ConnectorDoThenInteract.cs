using QuestPatternEditor.Aion.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Brainiac.Design.Nodes.Node;

namespace QuestPatternEditor.Aion.Nodes
{
	public partial class Node
	{
		public class ConnectorDoThenInteract : ConnectorMultiple
		{
			/// <summary>
			/// Creates a new connector which can hold a single child.
			/// </summary>
			/// <param name="connectedChildren">Usually the _children member of a node.</param>
			/// <param name="label">The label which is used to generate the individual label for each connected child. May contain {0} to include the index.</param>
			/// <param name="identifier">The identifier of the connector.</param>
			public ConnectorDoThenInteract(ConnectedChildren connectedChildren, string label, string identifier) : base(connectedChildren, label, identifier, 1, int.MaxValue)
			{
			}
			public override bool AcceptsChildren(Brainiac.Design.Nodes.Node child, int count)
			{
				return (child is AOnEvent && !(Owner is AOnEvent)) && base.AcceptsChildren(child, count);
			}
		}
	}
}
