using QuestCore.Templates.Patterns.Handlers;

namespace QuestCore.Templates.Interfaces
{
    public interface IQuestAiPattern
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public EventHandlers EventHandlers { get; set; }
    }
}
