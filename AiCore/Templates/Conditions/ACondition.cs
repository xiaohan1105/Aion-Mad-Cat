using AiCore.Brainiac.Nodes;
using Common.Utilities;

namespace AiCore.Templates.Conditions
{
    public abstract class ACondition : ConditionConnectors
    {
        protected ACondition() : base("", "")
        {
            Label = GetType().Name;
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
        public virtual bool Validation(params object[] objects)
        {
            return false;
        }
    }
}
