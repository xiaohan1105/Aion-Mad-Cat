using System.Collections.Generic;
using System.Drawing;
using static AiPatternEditor.Nodes.Node;
using Brainiac.Design.Nodes;
using AiPatternEditor.Properties;

namespace AiPatternEditor.Nodes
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

		public override void CheckForErrors(BehaviorNode rootBehavior, List<ErrorCheck> result)
		{
            if (_genericChildren.ChildCount < 2)
                result.Add(new ErrorCheck(this, ErrorCheckLevel.Warning, Resources.SelectorOnlyOneChildError));
            else if (_genericChildren.ChildCount < 1)
                result.Add(new ErrorCheck(this, ErrorCheckLevel.Error, Resources.SelectorNoChildrenError));

            base.CheckForErrors(rootBehavior, result);
        }
	}
}
