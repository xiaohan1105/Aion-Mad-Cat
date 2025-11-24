using Common.Models.Colors;
using GameWorldServer.Data;
using GameWorldServer.Database.Model;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Pets.Controllers;
using GameWorldServer.Model.AionObject.VisibleObjects.Pets.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Pets.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Pets.Templates;
using GameWorldServer.Model.Expirable;
using GameWorldServer.Network.Aion.Server;
using System;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Pets
{
    public class PetObject : VisibleObject, IExpirable
    {
        #region Variables
        protected DBPet m_dBPet;
        protected PlayerObject m_master;
        protected int[] m_petDoping;
        #endregion
        #region Properties
        public DBPet DBPet => m_dBPet;
        public PlayerObject Master => m_master;
        public PetTemplate PetTemplate => Template as PetTemplate;
        public PetController PetController => Controller as PetController;
        public override string Name => m_dBPet.Name;
        public PetHungryLevel HungryLevel => m_dBPet.HungryLevel;
        public int FeedProgress => m_dBPet.FeedProgress;
        public short LovedConsumed => (short)((m_dBPet.FeedProgress >> 4) & 0x3F);
        public short TotalPoints => (short)(((m_dBPet.FeedProgress >> 10) & 0x3FFF) << 2);
        public short RegularConsumed => (short)((m_dBPet.FeedProgress >> 24) & 0xFF);
        public DateTime ExpireTime => m_dBPet.ExpireTime.HasValue ? m_dBPet.ExpireTime.Value : DateTime.MinValue;
        public ColorRGB Color => (ColorRGB)m_dBPet.Color;
        public int GetDopingItem(int slot) => m_petDoping[slot];
        public int FoodItem => m_petDoping[0];
        public int DrinkItem => m_petDoping[1];
        public int Scroll1 => m_petDoping[2];
        public int Scroll2 => m_petDoping[3];
        public int Scroll3 => m_petDoping[4];
        public int Scroll4 => m_petDoping[5];
        public int Scroll5 => m_petDoping[6];
        public int Scroll6 => m_petDoping[7];
        public bool CanExpireNow => true;
        #endregion
        public PetObject(DBPet pet) : base(pet.ObjectId, DataManager.Instance.PetTemplates[pet.TemplateId], new PetController(new PlayerAwareNearbyList()))
        {
            m_dBPet = pet;
            InitDoping();
        }
        public PetObject(uint objectId, PetTemplate petTemplate, PlayerObject master, string name, int decoration, ColorRGB color, DateTime? expireTime) : this(new DBPet(objectId, master.ObjectId, petTemplate.ModelId, name, decoration, (int)color, expireTime))
        {
            m_master = master;
        }
        internal void SetMaster(PlayerObject master)
        {
            m_master = master;
        }

        public void ExpireEnd(PlayerObject player)
        {
            player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_PET_ABANDON_EXPIRE_TIME_COMPLETE(Name));
            PetService.SurrenderPet(player, ModelId);
        }
        public void ChangeDoping(int itemId, int slot)
        {
            m_petDoping[slot] = itemId;
            m_dBPet.DopingBag = string.Join(",", m_petDoping);
        }
        public void ChangeName(string newName)
        {
            m_dBPet.Name = newName;
        }
        protected void InitDoping()
        {
            m_petDoping = new int[8];
            var items = m_dBPet.DopingBag.Split(',');
            for (int i = 0; i < items.Length; i++)
            {
                m_petDoping[i] = int.Parse(items[i]);
            }
        }
    }
}
