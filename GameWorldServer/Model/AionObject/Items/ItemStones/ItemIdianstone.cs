using Common.Database;
using GameWorldServer.Data;
using GameWorldServer.Database.Model;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Stats;
using GameWorldServer.Model.Stats.Functions;
using GameWorldServer.Network.Aion.Server;
using System;
using System.Collections.Generic;

namespace GameWorldServer.Model.AionObject.Items.ItemStones
{
    public class ItemIdianstone : IStatOwner
    {
        public const int DefaultPolishCharge = 1000000;
        #region Variables
        protected DBIdianStone m_dBIdianStone;
        protected ItemObject m_owner;
        protected ItemTemplate m_template;
        protected List<AStatFunction> m_functions;

        protected ActionObserver m_attackObserver;
        protected ActionObserver m_attackedObserver;
        protected RandomAttrGroup m_attrGroup;
        #endregion
        #region Properties
        public DBIdianStone DBIdianStone => m_dBIdianStone;
        public ItemTemplate Template { get => m_template; set { m_template = value; m_dBIdianStone.TemplateId = value.Id; } }
        public byte GroupId { get => m_dBIdianStone.GroupId; set { m_dBIdianStone.GroupId = value; } }
        public int PolishCharge { get => m_dBIdianStone.Value; set { m_dBIdianStone.Value = value; } }
        #endregion
        public ItemIdianstone(DBIdianStone dBIdianStone)
        {
            m_dBIdianStone = dBIdianStone;
            m_template = DataManager.Instance.ItemTemplates[m_dBIdianStone.TemplateId];
            CalcFunctions();
        }

        public ItemIdianstone(ItemObject owner, ItemTemplate template, byte groupId, int polishCharge = DefaultPolishCharge)
        {
            m_dBIdianStone = new DBIdianStone(owner.ObjectId, template.Id, groupId, polishCharge);
            m_template = template;
            CalcFunctions();
        }

        protected void CalcFunctions()
        {
            m_functions = new List<AStatFunction>();
            m_attrGroup = Array.Find(m_template.PolishBonusSetlist.RandomAttrGroups, p => p.AttrGroupId == m_dBIdianStone.GroupId);
            foreach (var stat in m_attrGroup.Bonuses)
            {
                if (stat.Percent)
                    m_functions.Add(new StatPercentFunction(stat.Name, stat.Value, true));
                else
                    m_functions.Add(new StatAddFunction(stat.Name, stat.Value, true));
            }
        }
        public void SetOwner(ItemObject owner)
        {
            m_owner = owner;
            m_dBIdianStone.OwnerItemObjectId = owner.ObjectId;
            m_dBIdianStone.PersistentState = PersistentState.Updated;
        }
        public void ApplyEffect(PlayerObject player)
        {
            player.CreatureStats.AddStat(this, m_functions);
            player.ObserverController.AddObserver(m_attackObserver = ActionObserver.CreateAttackAction(c => DecreasePolishCharge(player, true)));
            player.ObserverController.AddObserver(m_attackedObserver = ActionObserver.CreateAttackedAction(c => DecreasePolishCharge(player, false)));
        }
        public void UnapplyEffect(PlayerObject player)
        {
            player.CreatureStats.RemoveStat(this);
            player.ObserverController.RemoveObserver(m_attackObserver);
            player.ObserverController.RemoveObserver(m_attackedObserver);
        }
        public bool DecreasePolishCharge(PlayerObject player, bool attack, int skillValue = 0)
        {
            if (PolishCharge <= 0) return false;

            int result;
            if (skillValue == 0)
                result = attack ? m_owner.Template.PolishBurnOnAttack : m_owner.Template.PolishBurnOnDefend;
            else
                result = skillValue;

            m_dBIdianStone.Value -= result;

            if (PolishCharge <= 0)
            {
                UnapplyEffect(player);
                player.PlayerController.DisplaySystemMessage(new SP_SystemMessage(1401652, new DescriptionId(m_owner.Template.Description.AionId)));
                ItemService.UpdateItem(player, m_owner, ItemUpdateType.StatsChange);
                return false;
            }

            return true;
        }
    }
}
