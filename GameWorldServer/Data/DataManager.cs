using Common.Models;
using Common.Startup;
using Common.Startup.Attributes;
using Common.Startup.Enums;
using Common.Utilities;
using Common.Utilities.Patterns;
using GameWorldServer.Data.Templates.Models;
using GameWorldServer.Model.Abyss.Templates;
using GameWorldServer.Model.Ai.Templates;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.AionObject.Items.Templates.Enchantment;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Jumping.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Pets.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Rides.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Sources.Templates;
using GameWorldServer.Model.Borad.Templates;
using GameWorldServer.Model.CP.Templates;
using GameWorldServer.Model.Dialogs.Templates;
using GameWorldServer.Model.Luna.Templates;
using GameWorldServer.Model.Quests.Templates;
using GameWorldServer.Model.Recipes.Templates;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Model.Stats.Templates;
using GameWorldServer.Model.Titles.Templates;
using GameWorldServer.Model.Trade.Templates;
using GameWorldServer.Model.World.Templates;
using QuestCore.Templates;
using System;
using System.IO;

namespace GameWorldServer.Data
{
    [Startup(StartupType.Data)]
    public class DataManager : Singleton<DataManager>, IStartup
    {
        #region Data sets
        public DataSet<HyperLink> HyperLinks = new DataSet<HyperLink>();
        public DataSet<HtmlPage> HtmlPages = new DataSet<HtmlPage>();
        public CustomAnimations CustomAnimations = new CustomAnimations();
        public DataSet<QuestAiPattern> QuestAiPatterns = new DataSet<QuestAiPattern>();
        public QuestRandomRewardTemplateSet QuestRandomRewardTemplates = new QuestRandomRewardTemplateSet();
        public DataSet<GameNpcAiPattern> NpcAiPatterns = new DataSet<GameNpcAiPattern>();
        public DataSet<ClientStringTemplate> Strings = new DataSet<ClientStringTemplate>();
        public DataSet<WorldIdTemplate> WorldIdTemplates = new DataSet<WorldIdTemplate>();
        public DataSet<AbyssTemplate> AbyssTemplates = new DataSet<AbyssTemplate>();
        public ArtifactTemplateSet ArtifactTemplates = new ArtifactTemplateSet();
        public DataSet<QuestWorldTemplate> QuestWorlds = new DataSet<QuestWorldTemplate>();
        public DataSet<WorldTemplate> WorldTemplates = new DataSet<WorldTemplate>();
        public DataSet<DisassemblySetList> DisassemblySetLists = new DataSet<DisassemblySetList>();
        public DataSet<DisassemblyItem> DisassemblyItems = new DataSet<DisassemblyItem>();
        public DataSet<RobotTemplate> Robots = new DataSet<RobotTemplate>();
        public DataSet<GatherSrcTemplate> GatherSrcs = new DataSet<GatherSrcTemplate>();
        public DataSet<HousingBuildSrcTemplate> HousingBuildSrcs = new DataSet<HousingBuildSrcTemplate>();
        public DataSet<HousingObjSrcTemplate> HousingObjSrcs = new DataSet<HousingObjSrcTemplate>();
        public DataSet<ItemSourceTemplate> ItemSrcs = new DataSet<ItemSourceTemplate>();
        public DataSet<ExceedSkillSet> ExceedSkillSets = new DataSet<ExceedSkillSet>();
        public DataSet<EnchantSkillBoost> ItemEnchantSkillBoosts = new DataSet<EnchantSkillBoost>();
        public DataSet<MultiReturnTemplate> MultiReturnTemplates = new DataSet<MultiReturnTemplate>();
        public DataSet<ItemTemplate> ItemTemplates = new DataSet<ItemTemplate>();
        public DataSet<ItemCustomSetTemplate> ItemCustomSetTemplates = new DataSet<ItemCustomSetTemplate>();
        public DataSet<CombineRecipeTemplate> CombineRecipes = new DataSet<CombineRecipeTemplate>();
        public DataSet<BoardTemplate> BoardTemplates = new DataSet<BoardTemplate>();
        public DataSet<NpcTemplate> NpcTemplates = new DataSet<NpcTemplate>();
        public FamiliarTemplateSet FamiliarTemplates = new FamiliarTemplateSet();
        public DataSet<FamiliarStarGradeRatio> FamiliarStarGradeRatios = new DataSet<FamiliarStarGradeRatio>();
        public DataSet<FamiliarComposeRatio> FamiliarComposeRatios = new DataSet<FamiliarComposeRatio>();
        public DataSet<FamiliarContract> FamiliarContracts = new DataSet<FamiliarContract>();
        public DataSet<PetTemplate> PetTemplates = new DataSet<PetTemplate>();
        public DataSet<PetMerchantTemplate> PetMerchantTemplates = new DataSet<PetMerchantTemplate>();
        public DataSet<PetDopingTemplate> PetDopingTemplates = new DataSet<PetDopingTemplate>();
        public DataSet<PetWarehouseTemplate> PetWarehouseTemplates = new DataSet<PetWarehouseTemplate>();
        public DataSet<PetBuffTemplate> PetBuffTemplates = new DataSet<PetBuffTemplate>();
        public DataSet<RideTemplate> RideTemplates = new DataSet<RideTemplate>();
        public DataSet<Airport> Airports = new DataSet<Airport>();
        public DataSet<Airline> Airlines = new DataSet<Airline>();
        public DataSet<Hotspot> Hotspots = new DataSet<Hotspot>();
        public DataSet<ItemEnchantTemplate> ItemEnchantTable = new DataSet<ItemEnchantTemplate>();
        public DataSet<ItemAuthorizeTemplate> ItemAuthorizeTable = new DataSet<ItemAuthorizeTemplate>();
        public DataSet<EnchantCpstoneTemplate> EnchantCpstones = new DataSet<EnchantCpstoneTemplate>();
        public DataSet<CommonDrop> CommonDrops = new DataSet<CommonDrop>();
        public DataSet<NpcGoodsList> GoodsList = new DataSet<NpcGoodsList>();
        public DataSet<NpcGoodsList> PurchaseList = new DataSet<NpcGoodsList>();
        public DataSet<NpcGoodsList> TradeList = new DataSet<NpcGoodsList>();
        public DataSet<TribeRelation> TribeRelations = new DataSet<TribeRelation>();
        public SkillTemplateSet SkillTemplates = new SkillTemplateSet();
        public SkillLearnTemplateSet SkillLearns = new SkillLearnTemplateSet();
        public SkillSkinTemplateSet SkillSkinTemplates = new SkillSkinTemplateSet();
        public VisionStigmaTreesInfo VisionStigmaTrees = new VisionStigmaTreesInfo();
        public DataSet<SkillChargeTemplate> SkillCharges = new DataSet<SkillChargeTemplate>();
        public DataSet<PolishBonusSetlist> PolishBonusSetlists = new DataSet<PolishBonusSetlist>();
        public DataSet<UseCpTemplate> UseCpTemplates = new DataSet<UseCpTemplate>();
        public DataSet<GameQuestTemplate> QuestTemplates = new DataSet<GameQuestTemplate>();
        public DataSet<TitleTemplate> TitleTemplates = new DataSet<TitleTemplate>();
        public DataSet<AssemblyItemTemplate> AssemblyItems = new DataSet<AssemblyItemTemplate>();
        public DataSet<LunaCostTemplate> LunaCostTemplates = new DataSet<LunaCostTemplate>();
        public DataSet<LunaConsumeRewardTemplate> LunaConsumeRewardTemplates = new DataSet<LunaConsumeRewardTemplate>();
        public LunaRecipeTemplateSet LunaRecipeTemplates = new LunaRecipeTemplateSet();
        public AbyssRankSet AbyssRanks = new AbyssRankSet();
        public PlayerLevelLimitSet PlayerLevelLimitSet = new PlayerLevelLimitSet();
        public PlayerExperienceSet PlayerExperienceSet = new PlayerExperienceSet();
        public PlayerCharacterStatSet PlayerCharacterStatSet = new PlayerCharacterStatSet();
        public PlayerMoveInfo PlayerMoveInfo = new PlayerMoveInfo();
        public PlayerInitialInfo PlayerInitialInfo = new PlayerInitialInfo();
        public DataSet<HighdevaFirstStatTemplate> HighdevaFirstStatTemplates = new DataSet<HighdevaFirstStatTemplate>();
        public DataSet<JumpingAddQuest> JumpingAddQuests = new DataSet<JumpingAddQuest>();
        public DataSet<JumpingEndQuest> JumpingEndQuests = new DataSet<JumpingEndQuest>();
        public DataSet<JumpingItem> JumpingItems = new DataSet<JumpingItem>();
        public DataSet<JumpingTitle> JumpingTitles = new DataSet<JumpingTitle>();
        public DataSet<JumpingPlayer> JumpingPlayers = new DataSet<JumpingPlayer>();
        #endregion
        public void Initialize()
        {
            Log.Info("===== Loading Data Client Templates ... =====");
            long start = DateTime.Now.ToUnixSec();

            HyperLinks.Initialize("HyperLinks.xml", typeof(ClientHyperLinks));

            HtmlPages.Initialize("HtmlPages.xml", typeof(ClientHtmlPages));

            CustomAnimations.Initialize("Custom_Animation.xml", typeof(CustomAnimationTemplates));

            QuestRandomRewardTemplates.Initialize("quest_random_rewards.xml", typeof(QuestRandomRewardTemplates));

            QuestAiPatterns.Initialize("QuestPatterns*.xml", typeof(QuestAiPatterns));

            NpcAiPatterns.Initialize("NpcAIPatterns*.xml", typeof(NpcAiPatterns));

            Strings.Initialize("client_strings_*.xml", typeof(ClientStrings));

            WorldIdTemplates.Initialize("world_ids.xml", typeof(WorldIdTemplates));

            AbyssTemplates.Initialize("abyss.xml", typeof(AbyssTemplates));

            ArtifactTemplates.Initialize("artifact.xml", typeof(ArtifactTemplates));

            QuestWorlds.Initialize("client_quest_world.xml", typeof(ClientQuestWorlds));

            SkillTemplates.Initialize("client_skills.xml", typeof(ClientSkills));

            SkillLearns.Initialize("client_skill_learns.xml", typeof(ClientSkillLearns));

            SkillSkinTemplates.Initialize("client_pc_skill_skin.xml", typeof(SkillSkinTemplates));

            VisionStigmaTrees.Initialize("vision_stigma_trees.xml", typeof(VisionStigmaTreeTemplates));

            SkillCharges.Initialize("client_skill_charge.xml", typeof(ClientSkillCharges));

            foreach (var world in WorldIdTemplates.Values)
            {
                WorldTemplates.Initialize($"{world.Name}.xml", typeof(WorldTemplate));
            }

            DisassemblySetLists.Initialize("disassembly_item_SetList.xml", typeof(DisassemblySetLists));

            DisassemblyItems.Initialize("disassembly_item.xml", typeof(DisassemblyItems));

            Robots.Initialize("robot.xml", typeof(Robots));

            GatherSrcs.Initialize("gather_src.xml", typeof(GatherSrcs));

            HousingBuildSrcs.Initialize("housing_building.xml", typeof(HousingBuildSrcs));

            HousingObjSrcs.Initialize("housing_object.xml", typeof(HousingObjSrcs));

            ItemSrcs.Initialize("item_srcs.xml", typeof(ItemSrcs));

            FamiliarStarGradeRatios.Initialize("familiar_sgrade_ratio.xml", typeof(FamiliarStarGradeRatios));
            FamiliarContracts.Initialize("familiar_contract.xml", typeof(FamiliarContracts));
            FamiliarComposeRatios.Initialize("familiar_compose_ratio.xml", typeof(FamiliarComposeRatios));
            FamiliarTemplates.Initialize("familiars.xml", typeof(FamiliarsTemplates));

            PetMerchantTemplates.Initialize("toypet_merchant.xml", typeof(PetMerchantTemplates));
            PetWarehouseTemplates.Initialize("toypet_warehouse.xml", typeof(PetWarehouseTemplates));
            PetDopingTemplates.Initialize("toypet_doping.xml", typeof(PetDopingTemplates));
            PetBuffTemplates.Initialize("toypet_buff.xml", typeof(PetBuffTemplates));
            PetTemplates.Initialize("toypets.xml", typeof(PetTemplates));

            RideTemplates.Initialize("rides.xml", typeof(RideTemplates));

            CombineRecipes.Initialize("combine_recipe.xml", typeof(CombineRecipes));

            ItemEnchantTable.Initialize("item_enchanttable.xml", typeof(ItemEnchantTable));

            ItemAuthorizeTable.Initialize("item_authorizetable.xml", typeof(ItemAuthorizeTable));

            EnchantCpstones.Initialize("client_enchant_cpstone.xml", typeof(EnchantCpstoneTemplates));

            ExceedSkillSets.Initialize("exceed_skillset.xml", typeof(ExceedSkillSets));

            ItemEnchantSkillBoosts.Initialize("item_skill_enhance.xml", typeof(ItemEnchantSkillBoosts));

            PolishBonusSetlists.Initialize("polish_bonus_setlist.xml", typeof(PolishBonusSetlists));

            ItemCustomSetTemplates.Initialize("ItemCustomSet.xml", typeof(ItemCustomSetTemplates));

            MultiReturnTemplates.Initialize("item_multi_return.xml", typeof(MultiReturnTemplates));
            
            ItemTemplates.Initialize("items_*.xml", typeof(ItemTemplates));

            if (ItemTemplates.Contains(Utility.Normalize("all_f6_costumematerial_l01")))
            {

            }

            foreach (var set in ItemCustomSetTemplates.Values)
            {
                set.CustomOptionSlot1Template = ItemTemplates[set.CustomOptionSlot_1];
                set.CustomOptionSlot2Template = ItemTemplates[set.CustomOptionSlot_2];
                set.CustomOptionSlot3Template = ItemTemplates[set.CustomOptionSlot_3];
                set.CustomOptionSlot4Template = ItemTemplates[set.CustomOptionSlot_4];
                set.CustomOptionSlot5Template = ItemTemplates[set.CustomOptionSlot_5];
                set.CustomOptionSlot6Template = ItemTemplates[set.CustomOptionSlot_6];
            }

            foreach (var setList in DisassemblySetLists.Values)
            {
                foreach (var item in setList.DisassembleCreates)
                {
                    item.ItemTemplate = ItemTemplates[item.Name];
                }
            }

            BoardTemplates.Initialize("board_bm.xml", typeof(BoardTemplates));

            NpcTemplates.Initialize("npcs.xml", typeof(NpcTemplates));

            Airports.Initialize("airports.xml", typeof(Airports));

            Airlines.Initialize("airline.xml", typeof(Airlines));

            Hotspots.Initialize("client_zonemap_hotspot.xml", typeof(ClientHotspots));

            CommonDrops.Initialize("CommonDropItems.xml", typeof(CommonDrops));

            GoodsList.Initialize("client_npc_goodslist.xml", typeof(ClientGoodsList));

            PurchaseList.Initialize("client_npc_purchase_list.xml", typeof(ClientPurchaseList));

            TradeList.Initialize("client_npc_trade_in_list.xml", typeof(ClientTradeList));

            TribeRelations.Initialize("npc_tribe_relation.xml", typeof(ClientTribeRelations));

            foreach (var tribe in TribeRelations.Values)
            {
                tribe.SetBaseTribe();
            }

            QuestTemplates.Initialize("quest.xml", typeof(ClientQuests));

            TitleTemplates.Initialize("client_titles.xml", typeof(TitleTemplates));

            AssemblyItems.Initialize("client_assembly_items.xml", typeof(ClientAssemblyItems));

            LunaCostTemplates.Initialize("client_luna_cost.xml", typeof(LunaCostTemplates));
            LunaConsumeRewardTemplates.Initialize("client_luna_consume_reward.xml", typeof(LunaConsumeRewardTemplates));
            LunaRecipeTemplates.Initialize("client_luna_recipe.xml", typeof(LunaRecipeTemplates));

            AbyssRanks.Initialize("abyss_rank.xml", typeof(AbyssRanks));

            UseCpTemplates.Initialize("client_use_cp.xml", typeof(UseCpTemplates));

            PlayerInitialInfo.Initialize("player_character_initial_data.xml", typeof(PlayerInitialData));

            PlayerMoveInfo.Initialize("PCs.xml", typeof(PlayerMoveData));

            PlayerCharacterStatSet.Initialize("player_absolute_stats.xml", typeof(PlayerCharacterStatData));

            PlayerExperienceSet.Initialize("client_pcexp_table.xml", typeof(PlayerExperience));

            HighdevaFirstStatTemplates.Initialize("client_highdeva_first_stat.xml", typeof(HighdevaFirstStatTemplates));

            PlayerLevelLimitSet.Initialize("PC_Lv_Limit.xml", typeof(PlayerLevelLimits));

            JumpingAddQuests.Initialize("jumping_addquest.xml", typeof(JumpingAddQuests));
            JumpingEndQuests.Initialize("jumping_endquest.xml", typeof(JumpingEndQuests));
            JumpingItems.Initialize("jumping_item.xml", typeof(JumpingItems));
            JumpingTitles.Initialize("jumping_title.xml", typeof(JumpingTitles));
            JumpingPlayers.Initialize("jumping_pc.xml", typeof(JumpingPlayers));

            long time = DateTime.Now.ToUnixSec() - start;
            Log.Info("===== Loaded Data Store in " + time + " seconds. =====\n");
        }
        static void LoadWorldZoneFiles()
        {
            DirectoryInfo directory = new DirectoryInfo("Data\\Templates\\World");

            #region Init Datas

            //ZoneMaps = (ClientZoneMaps)DeserializeTemplateXML(directory.GetFiles("zonemap.xml", SearchOption.AllDirectories)[0].FullName, typeof(ClientZoneMaps));


            //PakReader pakReader;
            //ClientLevel clientLevel;
            //foreach (var pakFile in directory.GetFiles("*.pak", SearchOption.AllDirectories))
            //{
            //    pakReader = new PakReader(pakFile.FullName);
            //    using (var ms = new MemoryStream(pakReader.GetFile("leveldata.xml")))
            //    {
            //        clientLevel = (ClientLevel)DeserializeTemplate(new XmlSerializer(typeof(ClientLevel)), ms);
            //        clientLevel.PostDeserialize();
            //    }
            //    clientLevels.Add(clientLevel.LevelInfo.Name, clientLevel);
            //}

            foreach (var file in directory.GetFiles("client_world_*.xml", SearchOption.AllDirectories))
            {
                //ClientZones zone = (ClientZones)DeserializeTemplateXML(file.FullName, typeof(ClientZones));
                //uint worldId = WorldIdTemplatesById.Values.First(w => w.Name.ToLower() == file.Name.Substring(13, file.Name.Length - 17).ToLower()).Id;
                //ZonesByWorldId.Add(worldId, zone);
            }
            #endregion
        }
    }
}
