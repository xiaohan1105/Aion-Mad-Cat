using Brainiac.Design.Attributes;
using Brainiac.Design.Nodes;
using QuestPatternEditor.Aion.Actions;
using QuestPatternEditor.Aion.Conditions;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Xml.Serialization;
using static AionPlugin.Nodes.Node;

namespace QuestPatternEditor.Aion
{
    public class EventPattern : StyledNode, IComparable<EventPattern>
    {
        [DesignerInteger("Priority", "Priority", "CategoryBasic", DesignerProperty.DisplayMode.Parameter, 0, DesignerProperty.DesignerFlags.NoFlags, 0, int.MaxValue, 1, "")]
        [XmlElement("priority", Order = 1)]
        public int Priority { get; set; }
        [XmlArray("conditions", Order = 2)]
        #region Conditions
        [XmlArrayItem("is_hyperlink", typeof(IsHyperlink))]
        [XmlArrayItem("is_quest_state", typeof(IsQuestState))]
        [XmlArrayItem("is_target", typeof(IsTarget))]
        [XmlArrayItem("collected_items", typeof(CollectedItems))]
        #endregion
        public List<ACondition> Conditions;

        [XmlArray("actions", Order = 3)]
        #region Actions
        [XmlArrayItem("show_html_page", typeof(ShowHtmlPage))]
        [XmlArrayItem("close_dialog", typeof(CloseDialog))]
        [XmlArrayItem("start_quest", typeof(StartQuest))]
        [XmlArrayItem("set_section", typeof(SetSection))]
        [XmlArrayItem("set_quest_state", typeof(SetQuestState))]
        [XmlArrayItem("complete_quest", typeof(CompleteQuest))]
        #endregion
        public List<AAction> Actions;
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
        public int CompareTo(EventPattern other) => Priority.CompareTo(other.Priority);
    }
}
