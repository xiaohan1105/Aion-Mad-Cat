using AiCore.Templates;
using AiCore.Templates.Actions;
using AiCore.Templates.Conditions;
using Brainiac.Design;
using Common.Brainiac.Base.FileManagers;
using System;
using System.Reflection;
using System.Xml.Serialization;

namespace GameEditor.Ai
{
    public class AiPlugin : Plugin
    {
        public AiPlugin()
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

            NodeGroup events = new NodeGroup(Resources.NodeGroupSelectors, NodeIcon.Event, null);
            _nodeGroups.Add(events);

            //NodeGroup sequences = new NodeGroup(Resources.NodeGroupSequences, NodeIcon.Sequence, null);
            //_nodeGroups.Add(sequences);

            _nodeTags.Add(new NodeTag(NodeTagType.Node, typeof(EventPattern), "Pattern"));

            Type type = typeof(BaseEventPattern);
            foreach (var prop in type.GetProperties())
            {
                if (prop.IsDefined(typeof(XmlArrayItemAttribute), false))
                {
                    foreach (var attribute in prop.GetCustomAttributes<XmlArrayItemAttribute>())
                    {
                        /*
                         * CONDITIONS
                        */
                        if (attribute.Type.IsSubclassOf(typeof(ACondition)))
                            conditions.AddItem(attribute.Type);
                        /*
                         * ACTIONS
                        */
                        else if (attribute.Type.IsSubclassOf(typeof(AAction)))
                            actions.AddItem(attribute.Type);
                    }
                }
            }
            
            /*
             * EVENTS
            */
            type = typeof(BaseEventHandlers);
            foreach (var prop in type.GetProperties())
            {
                if (prop.IsDefined(typeof(XmlElementAttribute), false))
                {
                    events.AddItem(prop.GetCustomAttribute<XmlElementAttribute>().Type, prop.Name);
                }
            }


            // register all the file managers
            _fileManagers.Add(new FileManagerInfo(typeof(AiXmlFileManager), "Behaviour XML (*.xml)|*.xml", ".xml"));

            // register all the exporters
            //_exporters.Add(new ExporterInfo(typeof(Brainiac.Design.Exporters.ExporterCs), "C# Behavior Exporter (Assign Properties)", true, "C#Properties"));
            //_exporters.Add(new ExporterInfo(typeof(Brainiac.Design.Exporters.ExporterCsUseParameters), "C# Behavior Exporter (Use Parameters)", true, "C#Parameters"));
        }
    }
}
