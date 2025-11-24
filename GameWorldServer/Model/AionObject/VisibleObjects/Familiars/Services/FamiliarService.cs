using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Services;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Factories;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Pets.Services;
using GameWorldServer.Network.Aion.Server;
using GameWorldServer.Tasks.Manager;
using System;
using System.Linq;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Familiars.Services
{
    public sealed class FamiliarService
    {
        public static int FunctionDays = 30;
        public static int MaxSkillPoint = 50000;
        public static int ComposePrice = 50000;
        public static void AddFamiliar(PlayerObject player, FamiliarTemplate template, NewFamiliarType newFamiliarType = NewFamiliarType.New)
        {
            if (template == null) return;
            var familiar = FamiliarFactory.CreateFamiliar(player, template.Id);

            player.FamiliarList.Add(familiar, newFamiliarType);
        }
        public static void RemoveFamiliar(PlayerObject player, uint familiarObjectId, bool isMaterial = false)
        {
            if (player.FamiliarList.ActiveFailiar != null && player.FamiliarList.ActiveFailiar.ObjectId == familiarObjectId)
            {
                player.FamiliarList.ActiveFailiar.Controller.Delete();
            }
            player.FamiliarList.Remove(familiarObjectId, isMaterial);
        }
        public static void RenameFamiliar(PlayerObject player, uint familiarObjectId, string name)
        {
            if (!player.FamiliarList.Contains(familiarObjectId)) return;
            var familiar = player.FamiliarList[familiarObjectId];
            familiar.FamiliarController.ChangeName(name);
        }
        public static void LockFamiliar(PlayerObject player, uint familiarObjectId, bool locked)
        {
            if (!player.FamiliarList.Contains(familiarObjectId)) return;
            var familiar = player.FamiliarList[familiarObjectId];
            familiar.FamiliarController.Lock(locked);
        }
        public static void SummonFamiliar(PlayerObject player, uint familiarObjectId)
        {
            if (!player.FamiliarList.Contains(familiarObjectId)) return;

            if (player.PetList.ActivePet != null)
                PetService.DespawnPet(player, player.PetList.ActivePet.ModelId);

            var familiar = player.FamiliarList[familiarObjectId];
            familiar.FamiliarController.Summon();

            player.PlayerStats.UpdateStatInfo();
        }
        public static void DismissFamiliar(PlayerObject player)
        {
            if (player.FamiliarList.ActiveFailiar == null) return;

            player.FamiliarList.ActiveFailiar.FamiliarController.Delete();

            player.PlayerStats.UpdateStatInfo();
        }
        public static void GrowthUpFamiliar(PlayerObject player, uint familiarObjectId, params uint[] materialFamiliarObjetIds)
        {
            if (!player.FamiliarList.Contains(familiarObjectId)) return;

            int growthPoint = 0;
            long growthKinahCost = 0;

            var familiar = player.FamiliarList[familiarObjectId];
            var maxGrowth = familiar.FamiliarTemplate.MaxGrowthValue;

            FamiliarObject materialFamiliar;
            foreach (var materialId in materialFamiliarObjetIds)
            {
                if (materialId == 0) break;
                materialFamiliar = player.FamiliarList[materialId];
                if (materialFamiliar == null) continue;

                growthPoint += (materialFamiliar.FamiliarTemplate.GrowthPoint * (materialFamiliar.FamiliarTemplate.FamiliarGroupSet == familiar.FamiliarTemplate.FamiliarGroupSet || materialFamiliar.FamiliarTemplate.IsOnlyFeeds ? 2 : 1));

                growthKinahCost += materialFamiliar.FamiliarTemplate.GrowthCost;
            }
            if (growthPoint <= 0)
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_FAMILIAR_GROWTH_MSG_NOTSELECT);
                return;
            }
            if (!ItemService.RemoveKinah(player, growthKinahCost))
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_FAMILIAR_GROWTH_MSG_NOGOLD);
                return;
            }
            familiar.Growth = (familiar.Growth + growthPoint) >= maxGrowth ? maxGrowth : (familiar.Growth + growthPoint);

            familiar.FamiliarController.OnUpdateGrowth();

            foreach (var materialId in materialFamiliarObjetIds)
            {
                RemoveFamiliar(player, materialId, true);
            }
        }
        public static void EvolutionUpFamiliar(PlayerObject player, uint familiarObjectId)
        {
            if (!player.FamiliarList.Contains(familiarObjectId)) return;
            var familiar = player.FamiliarList[familiarObjectId];

            if (familiar.FamiliarTemplate.StarGrade >= 4)
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_FAMILIAR_EVOLVE_MSG_NOEVOLVE);
                return;
            }
            if (player.Inventory.Kinah < familiar.FamiliarTemplate.EvolveCost)
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_FAMILIAR_EVOLVE_MSG_NOGOLD);
                return;
            }
            if (player.Inventory.GetCount(familiar.FamiliarTemplate.EvolveItem) < familiar.FamiliarTemplate.EvolveItemNum)
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_FAMILIAR_EVOLVE_MSG_LACK_ITEM);
                return;
            }

            var newTemplate = DataManager.Instance.FamiliarTemplates.GetGroup(familiar.FamiliarTemplate.FamiliarGroupSet).FirstOrDefault(m => m.StarGrade == familiar.FamiliarTemplate.StarGrade + 1);

            if (newTemplate == null) return;

            if (ItemService.RemoveKinah(player, familiar.FamiliarTemplate.EvolveCost))
            {
                ItemService.DeleteItems(player, familiar.FamiliarTemplate.EvolveItem, familiar.FamiliarTemplate.EvolveItemNum, ItemRemoveType.Use);

                familiar.Growth = 0;

                familiar.UnapplyBonus();
                familiar.FamiliarController.UpdateTemplate(newTemplate);
                familiar.ApplyBonus();

                player.PlayerStats.UpdateStatInfo();
            }
        }
        public static void ComposeFamiliar(PlayerObject player, params uint[] materialFamiliarObjetIds)
        {
            FamiliarTierGrade grade = player.FamiliarList[materialFamiliarObjetIds[0]]?.FamiliarTemplate.TierGrade ?? FamiliarTierGrade.D;

            var rationTemplate = DataManager.Instance.FamiliarComposeRatios.Values.FirstOrDefault(c => c.ComposeTierGrade == grade);

            if (rationTemplate == null) return;
            else
            {
                var ration = rationTemplate.ComposeInfos.FirstOrDefault(c => c.ComposeInfoCount == materialFamiliarObjetIds.Length);
                if (ration == null) return;
                if (!ItemService.RemoveKinah(player, ComposePrice))
                {
                    player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_FAMILIAR_EVOLVE_MSG_NOGOLD);
                    return;
                }
                foreach (var materialId in materialFamiliarObjetIds)
                {
                    RemoveFamiliar(player, materialId, true);
                }

                bool success = false;

                if (Utility.Probability(ration.ComposeRatio, 10000)) success = true;

                AddFamiliar(player, GetFamiliarTemplate(success ? ration.SuccessContract : ration.FailContract), success ? NewFamiliarType.CombinationSuccess : NewFamiliarType.CombinationFailure);
            }

        }
        public static void AddDopingItem(PlayerObject player, uint familiarObjectId, int dopingItemId, int targetSlot)
        {
            if (!player.FamiliarList.Contains(familiarObjectId)) return;

            var familiar = player.FamiliarList[familiarObjectId];

            var item = DataManager.Instance.ItemTemplates[dopingItemId];

            if (item == null) return;//TODO Message

            familiar.FamiliarController.AddDopingItem(dopingItemId, targetSlot);
        }
        public static void RemoveDopingItem(PlayerObject player, uint familiarObjectId, int targetSlot)
        {
            if (!player.FamiliarList.Contains(familiarObjectId)) return;

            var familiar = player.FamiliarList[familiarObjectId];

            familiar.FamiliarController.RemoveDopingItem(targetSlot);
        }
        public static void MoveDopingItem(PlayerObject player, uint familiarObjectId, int targetSlot, int destinationSlot)
        {
            if (!player.FamiliarList.Contains(familiarObjectId)) return;

            var familiar = player.FamiliarList[familiarObjectId];

            familiar.FamiliarController.MoveDopingItem(targetSlot, destinationSlot);
        }
        public static void UseDopingItem(PlayerObject player, uint familiarObjectId, int dopingItemId, int targetSlot)
        {
            if (!player.FamiliarList.Contains(familiarObjectId)) return;

            var familiar = player.FamiliarList[familiarObjectId];

            if (familiar.GetDopingItem(targetSlot) != dopingItemId) return;

            if (familiar.DopingItemsUses[targetSlot] != null)
            {
                familiar.DopingItemsUses[targetSlot].UseItemWithFamiliar(targetSlot);
                return;
            }

            var template = DataManager.Instance.ItemTemplates[dopingItemId];

            if (template == null) return;//TODO Message

            var item = player.Inventory.GetItem(dopingItemId);
            familiar.DopingItemsUses[targetSlot] = new ItemUseEnv(player, item, template.ItemAction).UseItemWithFamiliar(targetSlot);
        }
        public static void UpdateUseDopingItem(PlayerObject player, int slot)//TODO UNK 14
        {
            if (player.FamiliarList.ActiveFailiar == null) return;

            var familiar = player.FamiliarList.ActiveFailiar;

            familiar.FamiliarController.OnUpdateDopingItem(slot);
        }
        public static void TriggerFamiliarLoot(PlayerObject player, uint familiarObjectId)
        {
            if (!player.FamiliarList.Contains(familiarObjectId)) return;

            var familiar = player.FamiliarList[familiarObjectId];

            familiar.FamiliarController.TriggerLoot();
        }
        public static void FunctionApply(PlayerObject player)
        {
            var expireTime = DateTime.Now.AddDays(FunctionDays);
            //TODO Price
            player.FamiliarFunction.ExpireTime = expireTime;

            ExpirableTaskManager.Instance.Add(player.FamiliarFunction, player);

            player.PlayerController.OnUpdateFamiliarFunctionTime();
            player.PlayerController.OnUpdateAutoFamiliarFunctionTime();
        }
        public static void ChargingSkillPoints(PlayerObject player, bool skillCharge, bool autoSkillCharge)
        {
            if (player.AutoFamiliarSkillCharge != autoSkillCharge)
                player.AutoFamiliarSkillCharge = autoSkillCharge;

            long price = (MaxSkillPoint - player.FamiliarSkillPoint) * 20;

            if (skillCharge)
            {
                if (!ItemService.RemoveKinah(player, price))
                {
                    player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_FAMILIAR_MSG_FENERGY_AUTOCHARGING_FAIL_BY_GOLD);
                    return;
                }
                if (player.AutoFamiliarSkillCharge)
                {
                    player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_FAMILIAR_MSG_FENERGY_AUTOCHARGING_NOTICE);
                }
                player.FamiliarSkillPoint = MaxSkillPoint;
                player.PlayerController.OnUpdateFamiliarSkillPoint();
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_FAMILIAR_MSG_FENERGY_CHARGE);
            }
            else
            {

            }
        }
        public static void FunctionUnapply(PlayerObject player)
        {
            ExpirableTaskManager.Instance.Remove(player.FamiliarFunction);

            player.FamiliarFunction.ExpireTime = DateTime.MinValue;

            //TODO Price backpay

            player.PlayerController.OnUpdateFamiliarFunctionTime();
            player.PlayerController.OnUpdateAutoFamiliarFunctionTime();
        }
        public static FamiliarTemplate GetFamiliarTemplate(FamiliarContract contractTemp)
        {
            if (contractTemp == null) return null;

            byte starGrade = 0;

            Search:
            foreach (var contract in contractTemp.Contracts)
            {
                if (Utility.Probability(contract.FamiliarRatio, 1000))
                {
                    if (Utility.Probability(contract.Ratio.StarGradeRatio_4, 10000))  starGrade = 4;
                    else if (Utility.Probability(contract.Ratio.StarGradeRatio_3, 10000)) starGrade = 3;
                    else if (Utility.Probability(contract.Ratio.StarGradeRatio_2, 10000)) starGrade = 2;
                    else if (Utility.Probability(contract.Ratio.StarGradeRatio_1, 10000)) starGrade = 1;

                    var templates = DataManager.Instance.FamiliarTemplates.GetGroup(contract.FamiliarGroupName);

                    return templates.FirstOrDefault(t => t.StarGrade == starGrade);
                }
            }

            goto Search;
        }
    }
}
