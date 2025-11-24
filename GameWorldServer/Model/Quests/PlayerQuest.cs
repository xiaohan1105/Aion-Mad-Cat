using GameWorldServer.Data;
using GameWorldServer.Database.Model;
using QuestCore.Enums;
using QuestCore.Templates;
using System;

namespace GameWorldServer.Model.Quests
{
    public class PlayerQuest
    {
        #region Variables
        protected DBPlayerQuest m_dBPlayerQuest;
        protected QuestTemplate m_template;
        protected int[] m_sections;
        #endregion
        #region Properties
        public DBPlayerQuest DBPlayerQuest => m_dBPlayerQuest;
        public uint PlayerId { get => m_dBPlayerQuest.PlayerId; internal set => m_dBPlayerQuest.PlayerId = value; }
        public int Id => m_dBPlayerQuest.Id;
        public QuestTemplate QuestTemplate => m_template;
        public QuestState State { get => m_dBPlayerQuest.State; set => m_dBPlayerQuest.State = value; }
        public int Sections => m_dBPlayerQuest.Sections;
        public byte CompletedCount { get => m_dBPlayerQuest.CompletedCount; set => m_dBPlayerQuest.CompletedCount = value; }
        public DateTime? CompletedDate => m_dBPlayerQuest.CompletedDate;
        public DateTime? NextRepeatDate => m_dBPlayerQuest.NextRepeatDate;
        #endregion
        public PlayerQuest(DBPlayerQuest dBPlayerQuest)
        {
            m_sections = new int[6];
            m_dBPlayerQuest = dBPlayerQuest;
            SetSection(m_dBPlayerQuest.Sections);
            if (DataManager.Instance.QuestTemplates.Contains(Id))
                m_template = DataManager.Instance.QuestTemplates.GetData(Id);
        }

        public PlayerQuest(uint playerId, int questId, QuestState state = QuestState.None, int sections = 0)
        {
            m_sections = new int[6];
            m_dBPlayerQuest = new DBPlayerQuest(playerId, questId, state, sections, 0, null, null);
            SetSection(sections);
            if (DataManager.Instance.QuestTemplates.Contains(questId))
                m_template = DataManager.Instance.QuestTemplates.GetData(questId);
        }
        public int GetSection(byte index = 0)
        {
            return m_sections[index];
        }
        public void SetSection(int value, byte? index = 0)
        {
            if(index != null)
            {
                m_sections[(byte)index] = value;
            }
            else
            {
                for (int i = 0; i <= 5; i++)
                {
                    m_sections[i] = value & 0x3F;
                    value >>= 0x06;
                }
            }
            m_dBPlayerQuest.Sections = 0;
            for (int i = 5; i >= 0; i--)
            {
                m_dBPlayerQuest.Sections <<= 0x06;
                m_dBPlayerQuest.Sections |= m_sections[i];
            }
        }

        public bool CanRepeat()
        {
            if (State != QuestState.None && CompletedCount != 0 && (State != QuestState.Succeed || (CompletedCount >= m_template.MaxRepeatCount && m_template.MaxRepeatCount != 255)))
            {
                return false;
            }
            if (m_dBPlayerQuest.Sections != 0 || State == QuestState.Acquired || State == QuestState.Reward)
            {
                return false;
            }
            if (State == QuestState.Succeed && m_template.MaxRepeatCount == 1)
            {
                return false;
            }
            //if (template.isTimeBased() && nextRepeatTime != null)
            //{
            //    Timestamp currentTime = new Timestamp(System.currentTimeMillis());
            //    if (currentTime.before(nextRepeatTime))
            //    {
            //        return false;
            //    }
            //}
            return true;
        }
    }
}
