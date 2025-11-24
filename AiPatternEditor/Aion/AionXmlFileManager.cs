using AiPatternEditor.Actions;
using AiPatternEditor.Conditions;
using AiPatternEditor.Events;
using Brainiac.Design.Attributes;
using Brainiac.Design.FileManagers;
using Brainiac.Design.Nodes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace AiPatternEditor.Aion
{
    public class AionXmlFileManager : FileManager
    {
        protected NpcAiPatterns m_npcAiPatterns;
        protected XmlSerializer serializer;
        public AionXmlFileManager() : this(null, null)
        {
        }
        public AionXmlFileManager(string filename, BehaviorNode node) : base(filename, node)
        {
            serializer = new XmlSerializer(typeof(NpcAiPatterns));
        }
        public override BehaviorNode GetNewNode(string name)
        {
            NpcAiPattern pattern = null;
            BehaviorNode newNode = null;
            if (m_npcAiPatterns != null)
            {
                m_npcAiPatterns.Patterns.Add(pattern = new NpcAiPattern(name));
                pattern.Id = _node.Count;
                _node.Add(newNode = (BehaviorNode)CreateNode(pattern));
                newNode.FileManager = this;
            }
            return newNode;
        }
        public override void Load()
        {
            try
            {
                using (var file = File.OpenRead(_filename))
                {
                    m_npcAiPatterns = (NpcAiPatterns)serializer.Deserialize(file);
                }
                _node = new List<BehaviorNode>();
                BehaviorNode newNode;
                int i = 0;
                foreach (var pattern in m_npcAiPatterns.Patterns)
                {
                    pattern.Id = i++;
                    _node.Add(newNode = (BehaviorNode)CreateNode(pattern));
                    newNode.FileManager = this;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        public override void Save(BehaviorNode node)
        {
            try
            {
                foreach (Node child in ((NpcAiPattern)node).Children)
                    SaveNode(node as Node, child);

                var id = ((NpcAiPattern)node).Id;
                for (int i = 0; i < m_npcAiPatterns.Patterns.Count; i++)
                {
                    if (m_npcAiPatterns.Patterns[i].Id == id)
                    {
                        m_npcAiPatterns.Patterns[i] = node as NpcAiPattern;
                        break;
                    }
                }
                using (var file = File.OpenWrite(_filename))
                {
                    file.SetLength(0);
                    serializer.Serialize(file, m_npcAiPatterns);
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                throw;
            }
        }

        /// <summary>
        /// Saves a node to the XML file.
        /// </summary>
        /// <param name="root">The XML node we want to attach the node to.</param>
        /// <param name="node">The node we want to save.</param>
        protected void SaveNode(Node parent, Node node)
        {
            if (parent is EventPattern)
            {
                var pattern = (EventPattern)parent;
                if (node is ACondition)
                {
                    pattern.Conditions.Add(node as ACondition);
                    foreach (var interact in node.Children)
                    {
                        SaveNode(parent, interact);
                    }
                }
                if (node is AAction)
                {
                    pattern.Actions.Add(node as AAction);
                    foreach (var interact in node.Children)
                    {
                        SaveNode(parent, interact);
                    }
                }
            }
            if (parent is AOnEvent)
            {
                var onEvent = (AOnEvent)parent;
                if (node is EventPattern)
                {
                    onEvent.EventPatterns.Add(node as EventPattern);
                    ((EventPattern)node).Actions.Clear();
                    ((EventPattern)node).Conditions.Clear();
                    foreach (var interact in node.Children)
                    {
                        SaveNode(node, interact);
                    }
                }
            }
            if (parent is NpcAiPattern)
            {
                var aiPattern = (NpcAiPattern)parent;
                if (node is AOnEvent)
                {
                    typeof(EventHandlers).GetField(node.GetType().Name + "Event").SetValue(aiPattern.EventHandlers, node);
                    ((AOnEvent)node).EventPatterns.Clear();
                    foreach (var eventPattern in node.Children)
                    {
                        SaveNode(node, eventPattern);
                    }
                }
            }
        }


        protected Node CreateNode(NpcAiPattern npcAiPattern)
        {
            // update the loaded behaviour member
            if (npcAiPattern is BehaviorNode && _loadedBehavior == null)
                _loadedBehavior = npcAiPattern;

            // initialise the properties
            IList<DesignerPropertyInfo> properties = npcAiPattern.GetDesignerProperties();
            foreach (DesignerPropertyInfo property in properties)
            {
                if (property.Attribute.HasFlags(DesignerProperty.DesignerFlags.NoSave))
                    continue;

                npcAiPattern.PostPropertyInit(property);
            }

            // update node with properties
            npcAiPattern.OnPropertyValueChanged(false);
            AOnEvent @event;
            foreach (var eventField in typeof(EventHandlers).GetFields())
            {
                @event = (AOnEvent)eventField.GetValue(npcAiPattern.EventHandlers);
                if (@event == null) continue;
                npcAiPattern.AddChildNotModified(npcAiPattern.DefaultConnector, @event);
                foreach (var item in @event.EventPatterns)
                {
                    @event.AddChildNotModified(@event.DefaultConnector, item);
                    Node lastNode = item;
                    item.OnPropertyValueChanged(false);
                    foreach (var cond in item.Conditions)
                    {
                        lastNode.AddChildNotModified(lastNode.DefaultConnector, cond);
                        cond.OnPropertyValueChanged(false);
                        lastNode = cond;
                    }
                    foreach (var action in item.Actions)
                    {
                        lastNode.AddChildNotModified(lastNode.DefaultConnector, action);
                        action.OnPropertyValueChanged(false);
                        lastNode = action;
                    }
                }
            }

            // update events with attributes
            if (npcAiPattern.SubItems.Count > 0)
            {
                foreach (Node.SubItem sub in npcAiPattern.SubItems)
                {
                    npcAiPattern.SelectedSubItem = sub;

                    npcAiPattern.OnSubItemPropertyValueChanged(false);
                }

                npcAiPattern.SelectedSubItem = null;
            }

            return npcAiPattern;
        }
    }
}
