namespace QuestCore.Templates.Events
{
    public class OnKilledNpc : OnBaseEvent
    {
        public override bool DoPatterns(params object[] objects) => true;
    }
}
