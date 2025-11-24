namespace QuestCore.Templates.Events
{
    public class OnHyperlinkClicked : OnBaseEvent
    {
        public override bool DoPatterns(params object[] objects) => true;
    }
}
