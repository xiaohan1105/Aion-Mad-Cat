using Common.Database;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Database.Model;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Skills.Services;
using GameWorldServer.Model.Stats;
using GameWorldServer.Model.Stats.Enums;
using GameWorldServer.Network.Aion.Server;

namespace GameWorldServer.Model.AionObject.Items.ItemStones
{
    public class ItemGodstone : IStatOwner
    {
        #region Variables
        protected DBGodStone m_dBGodStone;
        protected ItemObject m_owner;
        protected ItemTemplate m_template;

        protected ActionObserver m_skillObserver;
        #endregion
        #region Properties       
        public DBGodStone DBGodStone => m_dBGodStone;
        public ItemObject OwnerItem => m_owner;
        public ItemTemplate Template { get => m_template; set { m_template = value; m_dBGodStone.TemplateId = value.Id; } }
        public int TemplateId => m_dBGodStone.TemplateId;
        public string SkillName => m_template.ProcEnchantSkill;
        public byte SkillLevel => m_template.ProcEnchantSkillLevel;
        public short SkillProb => m_template.ProcEnchantEffectOccurProb;
        public short LeftProb => m_template.ProcEnchantEffectOccurLeftProb;
        #endregion
        public ItemGodstone(DBGodStone dBGodStone)
        {
            m_dBGodStone = dBGodStone;
            m_template = DataManager.Instance.ItemTemplates[m_dBGodStone.TemplateId];
        }

        public ItemGodstone(ItemObject owner, ItemTemplate template)
        {
            m_dBGodStone = new DBGodStone(owner.ObjectId, template.Id);
            m_template = template;
            m_owner = owner;
        }
        public void SetOwner(ItemObject owner)
        {
            m_owner = owner;
            m_dBGodStone.OwnerItemObjectId = owner.ObjectId;
            m_dBGodStone.PersistentState = PersistentState.Updated;
        }
        public void ApplyEffect(PlayerObject player)
        {
            if (TemplateId == 0) return;
            player.ObserverController.AddObserver(m_skillObserver = ActionObserver.CreateAttackAction(c =>
            {
                if (Utility.Random.Next(1000) <= SkillProb - c.CreatureStats.GetStat(StatType.ProcReduceRate).Value - c.CreatureStats.GetStat(StatType.HiddenProcReduceRate).Value)
                {
                    SkillService.GetSkill(player, SkillName, c.ObjectId, SkillLevel)?.UseSkill();
                }
                if (Utility.Probability(LeftProb, 1000))
                {
                    // %1 equipped in %0 was fractured. %1 will be destroyed in 10 minutes even if it is unequipped.
                    player.PlayerController.DisplaySystemMessage(new SP_SystemMessage(1402536, new DescriptionId(m_owner.Template.Description.AionId), new DescriptionId(m_template.Description.AionId)));
                    // The %1 equipped in %0 will be destroyed in %2 minutes
                    player.PlayerController.DisplaySystemMessage(new SP_SystemMessage(1402537, new DescriptionId(m_owner.Template.Description.AionId), new DescriptionId(m_template.Description.AionId), 5), 300);
                    player.PlayerController.DisplaySystemMessage(new SP_SystemMessage(1402537, new DescriptionId(m_owner.Template.Description.AionId), new DescriptionId(m_template.Description.AionId), 2), 480);
                    // The %1 equipped in %0 will be destroyed in %2 seconds
                    player.PlayerController.DisplaySystemMessage(new SP_SystemMessage(1402538, new DescriptionId(m_owner.Template.Description.AionId), new DescriptionId(m_template.Description.AionId), 60), 540);
                    player.PlayerController.DisplaySystemMessage(new SP_SystemMessage(1402538, new DescriptionId(m_owner.Template.Description.AionId), new DescriptionId(m_template.Description.AionId), 30), 570);
                    player.PlayerController.DisplaySystemMessage(new SP_SystemMessage(1402538, new DescriptionId(m_owner.Template.Description.AionId), new DescriptionId(m_template.Description.AionId), 10), 590);

                    player.PlayerController.DisplaySystemMessage(new SP_SystemMessage(1402237, new DescriptionId(m_owner.Template.Description.AionId), new DescriptionId(m_template.Description.AionId)), 600);

                    ThreadPoolManager.Schedule($"{m_owner.ObjectId}_gs_destroy", () =>
                    {
                        UnapplyEffect(player);
                        m_dBGodStone.TemplateId = 0;
                        ItemService.UpdateItem(player, m_owner, ItemUpdateType.Charge);
                    }, 600 * 1000);
                }
            }));
        }
        public void UnapplyEffect(PlayerObject player)
        {
            player?.ObserverController.RemoveObserver(m_skillObserver);
        }
    }
}
