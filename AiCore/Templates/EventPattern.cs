using AiCore.Templates.Actions;
using AiCore.Templates.Conditions;
using AiCore.Templates.Enums;
using Brainiac.Design.Attributes;
using Brainiac.Design.Nodes;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Xml;
using System.Xml.Serialization;
using static GameEditor.Ai.Nodes.Node;

namespace AiCore.Templates
{
    public class EventPattern : StyledNode, IComparable<EventPattern>
    {
        [DesignerInteger("Priority", "Priority", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "")]
        [XmlElement("priority", Order = 1)]
        public int Priority { get; set; }
        [DesignerEnum("Action Category", "Action Category", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, null)]
        [XmlElement("action_category", Order = 2)]
        public EventActionCategory ActionCategory { get; set; }
        [DesignerString("Comment", "Comment", "CategoryBasic", DesignerProperty.DisplayMode.NoDisplay, 0, DesignerProperty.DesignerFlags.NoFlags)]
        [XmlElement("comment", Order = 3)]
        public override string CommentText { get => base.CommentText; set => base.CommentText = value; }
        [XmlIgnore]
        public virtual List<ACondition> Conditions { get; set; }
        [XmlIgnore]
        public virtual List<AAction> Actions { get; set; }
        public bool ActionsSpecified { get => Actions.Count > 0; }
        private static Brush _theBackgroundBrush = new SolidBrush(Color.FromArgb(149, 55, 53));
        private static Brush _theDraggedBackgroundBrush = new SolidBrush(Color.FromArgb(123, 45, 44));

        protected ConnectorPatternInteract _genericChildren;
        public ConnectorPatternInteract GenericChildren => _genericChildren;
        public EventPattern() : this("Pattern", "Pattern")
        {
            Conditions = new List<ACondition>();
            Actions = new List<AAction>();
        }
        public EventPattern(string label, string description) : base(null, _theBackgroundBrush, _theDraggedBackgroundBrush, label, true, description)
        {
            _genericChildren = new ConnectorPatternInteract(_children, string.Empty, "GenericChildren");
        }
        public virtual void PostDeserialize()
        {
            foreach (var condi in Conditions)
            {
                condi.PostDeserialize();
            }
            foreach (var action in Actions)
            {
                action.PostDeserialize();
            }
        }
        public bool Validation(params object[] objects)
        {
            foreach (var condition in Conditions)
            {
                if (!condition.Validation(objects)) return false;
            }
            return true;
        }
        public int CompareTo([AllowNull] EventPattern other)
        {
            return -Priority.CompareTo(other.Priority);
        }
    }
}
