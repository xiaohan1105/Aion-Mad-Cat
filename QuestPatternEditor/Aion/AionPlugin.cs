using Brainiac.Design;
using QuestPatternEditor.Aion;
using QuestPatternEditor.Aion.Actions;
using QuestPatternEditor.Aion.Conditions;
using QuestPatternEditor.Aion.Events;
using QuestPatternEditor.Properties;

namespace AionPlugin
{
    public class AionPlugin : Plugin
    {
        public AionPlugin()
        {
            // register resource manager
            AddResourceManager(Resources.ResourceManager);
            /*
             * GROUPS
            */
            NodeGroup actions = new NodeGroup(Resources.NodeGroupActions, NodeIcon.Action, null);
            _nodeGroups.Add(actions);

            NodeGroup conditions = new NodeGroup(Resources.NodeGroupConditions, NodeIcon.Condition, null);
            _nodeGroups.Add(conditions);

            //NodeGroup decorators = new NodeGroup(Resources.NodeGroupDecorators, NodeIcon.Decorator, null);
            //_nodeGroups.Add(decorators);

            NodeGroup events = new NodeGroup(Resources.NodeGroupSelectors, NodeIcon.Impulse, null);
            _nodeGroups.Add(events);

            //NodeGroup sequences = new NodeGroup(Resources.NodeGroupSequences, NodeIcon.Sequence, null);
            //_nodeGroups.Add(sequences);

            _nodeTags.Add(new NodeTag(NodeTagType.Node, typeof(EventPattern), "Pattern"));

            /*
             * ACTIONS
            */
            actions.Items.Add(typeof(CloseDialog));
            actions.Items.Add(typeof(CompleteQuest));
            //actions.Items.Add(typeof(DoThen));
            //actions.Items.Add(typeof(NonAction));
            actions.Items.Add(typeof(SetQuestState));
            actions.Items.Add(typeof(SetSection));
            actions.Items.Add(typeof(ShowHtmlPage));
            actions.Items.Add(typeof(StartQuest));

            /*
             * CONDITIONS
            */
            conditions.Items.Add(typeof(CollectedItems));
            conditions.Items.Add(typeof(IsTarget));
            conditions.Items.Add(typeof(IsQuestState));
            conditions.Items.Add(typeof(IsKilled));
            conditions.Items.Add(typeof(IsHyperlink));

            /*
             * EVENTS
            */
            events.Items.Add(typeof(OnHyperlinkClicked));
            events.Items.Add(typeof(OnKilledNpc));
            events.Items.Add(typeof(OnLevelUp));
            events.Items.Add(typeof(OnUseItem));


            // register all the file managers
            _fileManagers.Add(new FileManagerInfo(typeof(AionXmlFileManager), "Behaviour XML (*.xml)|*.xml", ".xml"));

            // register all the exporters
            _exporters.Add(new ExporterInfo(typeof(Brainiac.Design.Exporters.ExporterCs), "C# Behavior Exporter (Assign Properties)", true, "C#Properties"));
            _exporters.Add(new ExporterInfo(typeof(Brainiac.Design.Exporters.ExporterCsUseParameters), "C# Behavior Exporter (Use Parameters)", true, "C#Parameters"));
        }
    }
}
