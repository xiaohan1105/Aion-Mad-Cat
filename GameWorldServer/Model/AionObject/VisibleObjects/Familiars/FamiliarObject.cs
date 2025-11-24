using GameWorldServer.Data;
using GameWorldServer.Database.Model;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Templates;
using GameWorldServer.Model.Skills.Services;
using GameWorldServer.Model.Stats;
using GameWorldServer.Model.Stats.Functions;
using System;
using System.Collections.Generic;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Familiars
{
    public class FamiliarObject : VisibleObject, IStatOwner
    {
        #region Variables
        protected DBFamiliar m_dBFamiliar;
        protected PlayerObject m_master;
        protected int[] m_familiarDoping;
        protected ItemUseEnv[] m_familiarDopingItemUses;
        protected List<AStatFunction> m_bonusStats;
        #endregion
        #region Properties
        public DBFamiliar DBFamiliar => m_dBFamiliar;
        public PlayerObject Master => m_master;
        public FamiliarTemplate FamiliarTemplate => Template as FamiliarTemplate;
        public FamiliarController FamiliarController => Controller as FamiliarController;
        public override string Name => m_dBFamiliar.Name;
        public DateTime Birthday => m_dBFamiliar.Birthday;
        public int Growth { get => m_dBFamiliar.Growth; set => m_dBFamiliar.Growth = value; }
        public bool Locked { get => m_dBFamiliar.Locked; set => m_dBFamiliar.Locked = value; }
        public ItemUseEnv[] DopingItemsUses => m_familiarDopingItemUses;
        public int[] DopingItems => m_familiarDoping;
        public int GetDopingItem(int slot) => m_familiarDoping[slot];
        public int FoodItem => m_familiarDoping[0];
        public int DrinkItem => m_familiarDoping[1];
        public int Scroll1 => m_familiarDoping[2];
        public int Scroll2 => m_familiarDoping[3];
        public int Scroll3 => m_familiarDoping[4];
        public int Scroll4 => m_familiarDoping[5];
        #endregion
        public FamiliarObject(DBFamiliar familiar) : base(familiar.ObjectId, DataManager.Instance.FamiliarTemplates[familiar.TemplateId], new FamiliarController(new PlayerAwareNearbyList()))
        {
            m_dBFamiliar = familiar;
            m_familiarDoping = new int[8];
            m_familiarDopingItemUses = new ItemUseEnv[m_familiarDoping.Length];
            InitDoping();
            CalculateBonus();
        }
        public FamiliarObject(uint objectId, FamiliarTemplate familiarTemplate, PlayerObject master) : this(new DBFamiliar(objectId, master.ObjectId, familiarTemplate.Id))
        {
            m_master = master;
        }
        internal void SetMaster(PlayerObject master)
        {
            m_master = master;
            RepairDoping();
        }
        protected void InitDoping()
        {
            var items = m_dBFamiliar.DopingBag.Split(',');
            for (int i = 0; i < items.Length; i++)
            {
                m_familiarDoping[i] = int.Parse(items[i]);
            }
        }
        protected void RepairDoping()
        {
            for (int i = 0; i < m_familiarDoping.Length; i++)
            {
                if (m_master.Inventory.GetCount(m_familiarDoping[i]) <= 0)
                {
                    ChangeDoping(0, i);
                }
            }
        }
        protected void CalculateBonus()
        {
            m_bonusStats = new List<AStatFunction>();
            foreach (var bonus in FamiliarTemplate.Bonuses)
            {
                if (bonus.Percent)
                {
                    m_bonusStats.Add(new StatPercentFunction(bonus.Name, bonus.Value, true));
                }
                else
                {
                    m_bonusStats.Add(new StatAddFunction(bonus.Name, bonus.Value, true));
                }
            }
        }
        public void ApplyBonus()
        {
            m_master.CreatureStats.AddStat(this, m_bonusStats);
            SkillService.AddFamiliarSkills(m_master, this);
        }
        public void UnapplyBonus()
        {
            m_master.CreatureStats.RemoveStat(this);
            SkillService.RemoveFamiliarSkills(m_master, this);
        }
        public void ChangeDoping(int itemId, int slot)
        {
            m_familiarDoping[slot] = itemId;
            m_dBFamiliar.DopingBag = string.Join(",", m_familiarDoping);
        }
        public void ChangeName(string newName)
        {
            m_dBFamiliar.Name = newName;
        }

        public void ChangeTemplate(FamiliarTemplate newTemplate)
        {
            m_template = newTemplate;
            m_dBFamiliar.TemplateId = newTemplate.Id;
            CalculateBonus();
        }
    }
}
