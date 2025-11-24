using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Dialogs.Templates;
using QuestCore.Templates.Actions;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Quests.Templates.Actions
{
    public class GameShowHtmlPage : ShowHtmlPage
    {
        protected HtmlPage m_htmlPage;

        public override void PostDeserialize()
        {
            HtmlPage = Utility.Normalize(HtmlPage);
            HtmlPageName = Utility.Normalize(HtmlPageName);
            if(HtmlPage != null)
            {
                m_htmlPage = DataManager.Instance.HtmlPages[HtmlPage];
                HtmlPageId = m_htmlPage.Id;
            }
            if (HtmlPageName != null)
            {
                m_htmlPage = DataManager.Instance.HtmlPages[HtmlPageName];
                HtmlPageId = m_htmlPage.Id;
            }
        }

        public override void DoAction(params object[] objects)
        {
            QuestEnv env = objects[0] as QuestEnv;
            env.Owner.ShowHtmlPage((short)HtmlPageId, env.QuestId);
        }

        public override string ToString()
        {
            return $"{m_htmlPage.Id} {m_htmlPage.Name} {m_htmlPage.HtmlPageName}";
        }
    }
}
