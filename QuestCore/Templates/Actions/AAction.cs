using System;

namespace QuestCore.Templates.Actions
{
    public abstract class AAction
    {
        public virtual void PostDeserialize()
        {
            
        }

        public virtual void DoAction(params object[] objects)
        {

        }
    }
}
