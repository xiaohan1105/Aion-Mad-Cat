namespace QuestCore.Templates.Events
{
    public class OnLevelUp : OnBaseEvent
    {
        public override bool DoPatterns(params object[] objects) => true;
    }
}
