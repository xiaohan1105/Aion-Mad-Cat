using Brainiac.Design.Nodes;
using System.Collections.Generic;
using System.Drawing;
using static AiCore.Brainiac.Nodes.Node;

namespace AiCore.Brainiac.Nodes
{
	public class PatternSelector : StyledNode
	{
		private static Brush _theBackgroundBrush = new System.Drawing.SolidBrush(Color.FromArgb(79, 129, 189));
		private static Brush _theDraggedBackgroundBrush = new SolidBrush(Color.FromArgb(68, 111, 163));

		protected ConnectorPattern _genericChildren;

		public PatternSelector(string label, string description) : base(null, _theBackgroundBrush, _theDraggedBackgroundBrush, label, true, description)
		{
			_genericChildren = new ConnectorPattern(_children, "Try {0}", "GenericChildren");
		}
	}
}
