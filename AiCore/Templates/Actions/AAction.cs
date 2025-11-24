using Brainiac.Design.Nodes;
using Common.Utilities;
using static GameEditor.Ai.Nodes.Node;

namespace AiCore.Templates.Actions
{
    public abstract class AAction : Action
    {
        protected ConnectorPatternInteract _genericChildren;
        protected AAction() : base("", "")
        {
            Label = GetType().Name;
            _genericChildren = new ConnectorPatternInteract(_children, "", "GenericChildren");
        }
        public virtual void PostDeserialize()
        {
            foreach (var prop in GetType().GetProperties())
            {
                if (prop.PropertyType.Equals(typeof(string)))
                {
                    prop.SetMethod?.Invoke(this, new object[] { Utility.Normalize((string)prop.GetValue(this)) });
                }
            }
        }

        public virtual void DoAction(AiAction aiAction, params object[] objects)
        {

        }
        public virtual void DoBreakAction(AiAction aiAction, params object[] objects)
        {

        }
    }
}
