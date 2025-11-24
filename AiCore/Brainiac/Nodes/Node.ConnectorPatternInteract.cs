using AiCore.Templates;
using AiCore.Templates.Actions;
using AiCore.Templates.Conditions;
using AiCore.Templates.Events;
using static Brainiac.Design.Nodes.Node;

namespace GameEditor.Ai.Nodes
{
    public partial class Node
	{
		public class ConnectorPatternInteract : ConnectorSingle
		{
			/// <summary>
			/// Creates a new connector which can hold a single child.
			/// </summary>
			/// <param name="connectedChildren">Usually the _children member of a node.</param>
			/// <param name="label">The label which is used to generate the individual label for each connected child. May contain {0} to include the index.</param>
			/// <param name="identifier">The identifier of the connector.</param>
			public ConnectorPatternInteract(ConnectedChildren connectedChildren, string label, string identifier) : base(connectedChildren, label, identifier)
			{
			}
			public override bool AcceptsChildren(Brainiac.Design.Nodes.Node child, int count)
			{
                if (child is OnBaseEvent) return false;
                if ((Owner is ACondition || Owner is AAction) && child is AAction)//akció csak feltételhez vagy akcióhoz csatlakozik
                {
                    if (Child != null && Child is ACondition)
                    {
                        return false;
                    }
                    return base.AcceptsChildren(child, count);
                }
                if (Owner is EventPattern)
                {
                    if (child is EventPattern)
                    {
                        return false;
                    }
                    if (child is AAction && (Child == null || !(Child is ACondition) || Owner.NextNode is AAction))
                    {
                        return base.AcceptsChildren(child, count);
                    }
                }
                if ((Owner is ACondition || Owner is EventPattern) && child is ACondition)//feltétel csak másik feltételhez vagy patternhez kapcsolódhat
                {
                    return base.AcceptsChildren(child, count);
                }
                return false;
			}
		}
	}
}
