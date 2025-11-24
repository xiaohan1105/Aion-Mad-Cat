using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Dialogs.Templates;

namespace GameWorldServer.Model.Quests
{
    public class QuestEnv
    {
        #region Variables
        protected PlayerObject m_owner;
        protected int m_questId;
        protected PlayerQuest m_playerQuest;
        protected ACreatureObject m_eventObject;
        protected ItemObject m_eventItemObject;
        protected HyperLink m_hyperlink;
        #endregion
        #region Properties
        public PlayerObject Owner => m_owner;
        public int QuestId => m_questId;
        public PlayerQuest PlayerQuest => m_playerQuest;
        public HyperLink HyperLink => m_hyperlink;
        public ACreatureObject EventObject => m_eventObject;
        public ItemObject EventItemObject => m_eventItemObject;
        #endregion
        public QuestEnv(PlayerObject owner, int questId = 0)
        {
            m_owner = owner;
            m_questId = questId;
            m_playerQuest = m_owner.QuestList.Contains(m_questId) ? m_owner.QuestList[m_questId] : null;
        }
        #region Events
        public static QuestEnv OnKilledNpc(PlayerObject player, NpcObject killedNpc, int questId) => new QuestEnv(player, questId)
        {
            m_eventObject = killedNpc
        };
        public static QuestEnv OnHyperlinkClicked(PlayerObject player, HyperLink hyperLink, int questId) => new QuestEnv(player, questId)
        {
            m_hyperlink = hyperLink
        };
        public static QuestEnv OnLevelUp(PlayerObject player) => new QuestEnv(player);
        public static QuestEnv OnUseItem(PlayerObject player, ItemObject itemObject, int questId) => new QuestEnv(player, questId)
        {
            m_eventItemObject = itemObject
        };
        #endregion
    }
}
