namespace QuestCore.Templates.Events
{
    public class OnUseItem : OnBaseEvent
    {
        public override bool DoPatterns(params object[] objects) => true;
    }
}
