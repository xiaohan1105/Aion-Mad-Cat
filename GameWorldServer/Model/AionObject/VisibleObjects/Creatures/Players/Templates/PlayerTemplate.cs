using Common.Models.Enums;
using GameWorldServer.Data;
using GameWorldServer.Database.Model;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars;
using GameWorldServer.Model.AionObject.VisibleObjects.Pets;
using GameWorldServer.Model.Animations.Containers;
using GameWorldServer.Model.Borad;
using GameWorldServer.Model.CP.Containers;
using GameWorldServer.Model.Luna;
using GameWorldServer.Model.Mail.Containers;
using GameWorldServer.Model.Quests.Containers;
using GameWorldServer.Model.Recipes.Containers;
using GameWorldServer.Model.Skills.Containers;
using GameWorldServer.Model.Titles.Containers;
using GameWorldServer.Model.World;
using MathCore;
using System;
using System.Collections.Generic;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates
{
    public class PlayerTemplate : ICreatureTemplate
    {
        #region DBPlayer
        protected DBPlayer m_dBPlayer;
        protected byte m_level;
        protected ClientSetting m_clientSettings;
        protected PlayerAppearance m_appearance;
        protected WorldBindPosition m_bindPosition;
        protected PlayerSkillList m_skillList;
        protected PlayerCpList m_cpList;
        protected PlayerQuestList m_questList;
        protected List<ItemObject> m_playerItems;
        protected PlayerRecipeList m_recipeList;
        protected PlayerTitles m_titles;
        protected PlayerAnimations m_animations;
        protected PlayerLuna m_luna;
        protected PlayerBoard m_board;
        protected PlayerMails m_mails;
        protected IEnumerable<PetObject> m_pets;
        protected IEnumerable<FamiliarObject> m_familiars;
        #endregion
        #region Properties
        public DBPlayer DBPlayer => m_dBPlayer;
        public uint Id => m_dBPlayer.Id;
        public int AccountId => m_dBPlayer.AccountId;
        public string Name { get => m_dBPlayer.Name; set => m_dBPlayer.Name = value; }
        public int NameId => 0;
        public byte Level { get => m_level; set => m_level = value; }
        public Race Race { get => m_dBPlayer.Race; set => m_dBPlayer.Race = value; }
        public PlayerClass Class { get => m_dBPlayer.Class; set => m_dBPlayer.Class = value; }
        public Gender Gender { get => m_dBPlayer.Gender; set => m_dBPlayer.Gender = value; }
        public DateTime LastOnlineTime { get => m_dBPlayer.LastOnlineTime; set => m_dBPlayer.LastOnlineTime = value; }
        public DateTime? DeletetionTime { get => m_dBPlayer.DeletetionTime; set => m_dBPlayer.DeletetionTime = value; }
        public int WorldId { get => m_dBPlayer.WorldId; set => m_dBPlayer.WorldId = value; }
        public float X { get => m_dBPlayer.X; set => m_dBPlayer.X = value; }
        public float Y { get => m_dBPlayer.Y; set => m_dBPlayer.Y = value; }
        public float Z { get => m_dBPlayer.Z; set => m_dBPlayer.Z = value; }
        public Vector3F Position { get => m_dBPlayer.Position; set => m_dBPlayer.Position = value; }
        public byte Heading { get => m_dBPlayer.Heading; set => m_dBPlayer.Heading = value; }
        public string Note { get => m_dBPlayer.Note; set => m_dBPlayer.Note = value; }
        public byte StorageCubeLvl { get => m_dBPlayer.StorageCubeLvl; set { m_dBPlayer.StorageCubeLvl = value; } }
        public uint? TeamId { get => m_dBPlayer.TeamId; set => m_dBPlayer.TeamId = value; }
        public uint? GuildId { get => m_dBPlayer.GuildId; set => m_dBPlayer.GuildId = value; }
        public short NameTitle { get => m_dBPlayer.NameTitle; set => m_dBPlayer.NameTitle = value; }
        public short BonusTitle { get => m_dBPlayer.BonusTitle; set => m_dBPlayer.BonusTitle = value; }
        public long Experience { get => m_dBPlayer.Experience; set => m_dBPlayer.Experience = value; }
        public long ExperienceRecoverable { get => m_dBPlayer.ExperienceRecoverable; set => m_dBPlayer.ExperienceRecoverable = value; }
        public long ExperienceOverflow { get => m_dBPlayer.ExperienceOverflow; set => m_dBPlayer.ExperienceOverflow = value; }
        public long ExperienceShow => Experience - DataManager.Instance.PlayerExperienceSet.GetLevelMaxExp(Level, Race);
        public long ExperienceNeed => DataManager.Instance.PlayerExperienceSet.GetLevelMaxExp((byte)(Level + 1), Race) - DataManager.Instance.PlayerExperienceSet.GetLevelMaxExp(Level, Race);
        public int ModelId => 100000 + (int)Race * 2 + (int)Gender;
        public string TribeName => Race == Race.PcLight ? TribeRelationBases.PC.ToString().ToLowerInvariant() : TribeRelationBases.PC_Dark.ToString().ToLowerInvariant();
        public DateTime? FamiliarFunctionExpireTime { get => m_dBPlayer.FamiliarFunctionExpireTime; set { m_dBPlayer.FamiliarFunctionExpireTime = value; } }
        public bool AutoFamiliarFunction { get => m_dBPlayer.AutoFamiliarFunction; set { m_dBPlayer.AutoFamiliarFunction = value; } }
        public int FamiliarSkillPoint { get => m_dBPlayer.FamiliarSkillPoint; set { m_dBPlayer.FamiliarSkillPoint = value; } }
        public bool AutoFamiliarSkillCharge { get => m_dBPlayer.AutoFamiliarSkillCharge; set { m_dBPlayer.AutoFamiliarSkillCharge = value; } }
        public ClientSetting ClientSetting => m_clientSettings;
        public PlayerAppearance Appearance => m_appearance;
        public WorldBindPosition BindPosition => m_bindPosition;
        public PlayerSkillList SkillList => m_skillList;
        public PlayerCpList PlayerCpList => m_cpList;
        public PlayerQuestList QuestList => m_questList;
        public List<ItemObject> Items => m_playerItems;
        public PlayerRecipeList RecipeList => m_recipeList;
        public PlayerTitles Titles => m_titles;
        public PlayerAnimations Animations => m_animations;
        public PlayerLuna Luna => m_luna;
        public PlayerBoard Board => m_board;
        public PlayerMails Mails => m_mails;
        public IEnumerable<PetObject> Pets => m_pets;
        public IEnumerable<FamiliarObject> Familiars => m_familiars;
        public BoundRadius BoundRadius => DataManager.Instance.PlayerMoveInfo.BoundRadius;
        #endregion
        public PlayerTemplate(DBPlayer dBPlayer)
        {
            m_dBPlayer = dBPlayer;
            m_clientSettings = new ClientSetting(dBPlayer.Id);
            m_appearance = new PlayerAppearance(dBPlayer.Id);
            m_bindPosition = new WorldBindPosition(dBPlayer.Id);
            m_skillList = new PlayerSkillList(dBPlayer.Id);
            m_questList = new PlayerQuestList(dBPlayer.Id);
            m_playerItems = new List<ItemObject>();
            m_recipeList = new PlayerRecipeList(dBPlayer.Id);
            m_pets = new List<PetObject>();
            m_familiars = new List<FamiliarObject>();
            m_level = DataManager.Instance.PlayerExperienceSet.GetLevelFromExp(m_dBPlayer.Experience, m_dBPlayer.Race);
        }
        public PlayerTemplate(DBPlayer dBPlayer, PlayerAppearance appearance, IEnumerable<ItemObject> playerEquipment, PlayerMails mails, ClientSetting setting)
        {
            m_dBPlayer = dBPlayer;
            m_appearance = appearance;
            m_playerItems = new List<ItemObject>(playerEquipment);
            m_mails = mails;
            m_clientSettings = setting;
            m_level = DataManager.Instance.PlayerExperienceSet.GetLevelFromExp(m_dBPlayer.Experience, m_dBPlayer.Race);
        }
        public PlayerTemplate(DBPlayer dBPlayer, PlayerAppearance appearance, WorldBindPosition bindPosition, PlayerSkillList skillList, PlayerCpList cpList, PlayerRecipeList recipeList, PlayerQuestList questList, PlayerTitles titles, PlayerAnimations animations, PlayerLuna luna, PlayerBoard board, PlayerMails mails, List<ItemObject> playerItems, IEnumerable<PetObject> pets, IEnumerable<FamiliarObject> familiars, ClientSetting setting)
        {
            m_dBPlayer = dBPlayer;
            m_appearance = appearance;
            m_bindPosition = bindPosition;
            m_skillList = skillList;
            m_cpList = cpList;
            m_recipeList = recipeList;
            m_questList = questList;
            m_titles = titles;
            m_animations = animations;
            m_luna = luna;
            m_board = board;
            m_mails = mails;
            m_clientSettings = setting;
            m_playerItems = playerItems;
            m_pets = pets;
            m_familiars = familiars;
            m_level = DataManager.Instance.PlayerExperienceSet.GetLevelFromExp(m_dBPlayer.Experience, m_dBPlayer.Race);
        }
    }
}
