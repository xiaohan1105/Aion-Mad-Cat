namespace QuestCore.Templates.Conditions
{
    public abstract class ACondition
    {
        public virtual void PostDeserialize()
        {
            
        }
        public virtual bool Validation(params object[] objects)
        {
            return false;
        }
    }
}
