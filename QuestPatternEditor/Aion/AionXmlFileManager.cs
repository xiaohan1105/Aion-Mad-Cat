using Brainiac.Design.Attributes;
using Brainiac.Design.FileManagers;
using Brainiac.Design.Nodes;
using QuestPatternEditor.Aion;
using QuestPatternEditor.Aion.Actions;
using QuestPatternEditor.Aion.Conditions;
using QuestPatternEditor.Aion.Events;
using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace AionPlugin
{
    public class AionXmlFileManager : FileManager
    {
        protected QuestAiPatterns m_questAiPatterns;
		protected XmlSerializer serializer;
		public AionXmlFileManager() : this(null, null)
		{
		}
		public AionXmlFileManager(string filename, BehaviorNode node) : base(filename, node)
		{
            try
            {
				serializer = new XmlSerializer(typeof(QuestAiPatterns));
			}
            catch (Exception e)
            {
				Console.WriteLine(e.Message);
                throw;
            }
		}
		public override BehaviorNode GetNewNode(string name)
		{
			QuestAiPattern pattern = null;
			BehaviorNode newNode = null;
			if (m_questAiPatterns != null)
            {
				m_questAiPatterns.Patterns.Add(pattern = new QuestAiPattern(name));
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
					m_questAiPatterns = (QuestAiPatterns)serializer.Deserialize(file);
				}
				_node = new List<BehaviorNode>();
				BehaviorNode newNode;
				int i = 0;
                foreach (var pattern in m_questAiPatterns.Patterns)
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
				foreach (Node child in ((QuestAiPattern)node).Children)
					SaveNode(node as Node, child);

				var id = ((QuestAiPattern)node).Id;
				for (int i = 0; i < m_questAiPatterns.Patterns.Count; i++)
				{
					if (m_questAiPatterns.Patterns[i].Id == id)
					{
						m_questAiPatterns.Patterns[i] = node as QuestAiPattern;
						break;
					}
				}
				using (var file = File.OpenWrite(_filename))
				{
					file.SetLength(0);
					serializer.Serialize(file, m_questAiPatterns);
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
            if (parent is QuestAiPattern)
            {
				var aiPattern = (QuestAiPattern)parent;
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


		protected Node CreateNode(QuestAiPattern questAiPattern)
        {
			// update the loaded behaviour member
			if (questAiPattern is BehaviorNode && _loadedBehavior == null)
				_loadedBehavior = questAiPattern;

			// initialise the properties
			IList<DesignerPropertyInfo> properties = questAiPattern.GetDesignerProperties();
			foreach (DesignerPropertyInfo property in properties)
			{
				if (property.Attribute.HasFlags(DesignerProperty.DesignerFlags.NoSave))
					continue;

				questAiPattern.PostPropertyInit(property);
			}

			// update node with properties
			questAiPattern.OnPropertyValueChanged(false);
			AOnEvent @event;
            foreach (var eventField in typeof(EventHandlers).GetFields())
            {
				@event = (AOnEvent)eventField.GetValue(questAiPattern.EventHandlers);
				if (@event == null) continue;
				questAiPattern.AddChildNotModified(questAiPattern.DefaultConnector, @event);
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
			if (questAiPattern.SubItems.Count > 0)
			{
				foreach (Brainiac.Design.Nodes.Node.SubItem sub in questAiPattern.SubItems)
				{
					questAiPattern.SelectedSubItem = sub;

					questAiPattern.OnSubItemPropertyValueChanged(false);
				}

				questAiPattern.SelectedSubItem = null;
			}

			return questAiPattern;
		}
    }
}
