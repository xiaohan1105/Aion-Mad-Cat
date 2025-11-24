using Common.Database;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Database;
using GameWorldServer.Model.AionObject.Items;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.Items.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Jumping.Templates;
using GameWorldServer.Model.AionObject.VisibleObjects.Familiars;
using GameWorldServer.Model.Craft.Enums;
using GameWorldServer.Model.Skills.Containers;
using GameWorldServer.Model.Skills.Enums;
using GameWorldServer.Model.Skills.Templates;
using GameWorldServer.Network.Aion.Server;
using MathCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.Skills.Services
{
    public sealed class SkillService
    {
        public static PlayerSkillList GetPlayerSkillList(uint playerId)
        {
            var skills = GameDbCollection.Instance.Skills.FindAll(s => s.PlayerId, playerId).CastObjects<PlayerSkill>();
            var skinSkills = GameDbCollection.Instance.SkinSkills.FindAll(s => s.PlayerId, playerId).CastObjects<PlayerSkinSkill>();
            return new PlayerSkillList(playerId, skills, skinSkills);
        }
        public static PlayerSkillList GetStarterPlayerSkillList(uint playerId, Race race, PlayerClass playerClass, byte charLevel = 1)
        {
            List<PlayerSkill> playerSkills = new List<PlayerSkill>();
            SkillTemplate skillTemplate;
            var starterSkills = DataManager.Instance.SkillLearns.Values.Where(s => (s.Class == playerClass || s.Class == PlayerClass.All) && (s.Race == race || s.Race == Race.All) && s.CharLevel == charLevel);
            foreach (var starterSkill in starterSkills)
            {
                if (starterSkill.AutoLearn && starterSkill.PlayerSkillType == PlayerSkillType.Normal)
                {
                    skillTemplate = DataManager.Instance.SkillTemplates[starterSkill.SkillName];
                    if (skillTemplate != null)
                        playerSkills.Add(new PlayerSkill(playerId, skillTemplate, starterSkill.SkillLevel, starterSkill));
                    else
                        continue;
                }
            }
            foreach (CombineSkill skill in Enum.GetValues(typeof(CombineSkill)))
            {
                if (!skill.IsAutoLearn()) continue;
                if (skill.GetMinLevel() <= charLevel)
                {
                    skillTemplate = DataManager.Instance.SkillTemplates[skill.GetSkillId()];
                    playerSkills.Add(new PlayerSkill(playerId, skillTemplate, 1, false));
                }
            }
            var result = new PlayerSkillList(playerId, playerSkills, new List<PlayerSkinSkill>());
            return result;
        }
        public static PlayerSkillList GetJumpingPlayerSkillList(uint playerId, JumpingPlayer template)
        {
            var result = GetNewSkills(playerId, template.Race, template.Class, template.Level);

            if (template.AddSkill != null)
            {
                foreach (var skill in template.AddSkill)
                {
                    result.Add(new PlayerSkill(playerId, DataManager.Instance.SkillTemplates[skill], 1, false));
                }
            }

            return new PlayerSkillList(playerId, result, new List<PlayerSkinSkill>());
        }
        public static IEnumerable<PlayerSkill> GetRankerSkills(PlayerObject player)
        {
            List<PlayerSkill> rankerSkills = new List<PlayerSkill>();

            var template = DataManager.Instance.AbyssRanks.GetAbyssRankTemplate(player.AbyssRank.Rank, player.Race);

            if(template.RankerSkills != null)
            {
                foreach (var skill in template.RankerSkills)
                {
                    if(DataManager.Instance.SkillTemplates.Contains(skill.Name))
                    {
                        rankerSkills.Add(new PlayerSkill(player.ObjectId, DataManager.Instance.SkillTemplates[skill.Name], skill.Level, true));
                    }
                }
            }

            return rankerSkills;
        }
        public static ICollection<PlayerSkill> GetNewSkills(uint playerId, Race race, PlayerClass playerClass, byte charLevel = 1)
        {
            HashSet<PlayerSkill> skills = new HashSet<PlayerSkill>();
            SkillTemplate skillTemplate;
            var newSkills = DataManager.Instance.SkillLearns.Values.Where(s => (s.Class == playerClass || s.Class == PlayerClass.All) && (s.Race == race || s.Race == Race.All) && s.CharLevel <= charLevel);
            foreach (var newSkill in newSkills)
            {
                if (newSkill.AutoLearn)
                {
                    skillTemplate = DataManager.Instance.SkillTemplates[newSkill.SkillName];
                    if (newSkill.PlayerSkillType == PlayerSkillType.Normal)
                    {
                        skills.Add(new PlayerSkill(playerId, skillTemplate, newSkill.SkillLevel, newSkill));
                    }
                }
            }
            return skills;
        }
        public static void AddNewSkills(PlayerObject player)
        {
            PlayerSkill newPlayerSkill;
            SkillTemplate skillTemplate;
            var newSkills = GetNewSkills(player.ObjectId, player.Race, player.PlayerClass, player.Level);
            foreach (var skill in newSkills)
            {
                if (!player.SkillList.Contains(skill.Id))
                {
                    player.SkillList.Add(skill);
                    player.PlayerController.OnNewSkill(skill);
                }
            }
            foreach (CombineSkill skill in Enum.GetValues(typeof(CombineSkill)))
            {
                if (player.SkillList.Contains(skill.GetSkillId()))
                {
                    if (skill.GetMinLevel() < player.Level || skill.GetMaxLevel() >= player.Level)
                    {
                        PlayerSkill removedSkill;
                        if (player.SkillList.Remove(skill.GetSkillId(), out removedSkill))
                            player.PlayerController.OnRemoveSkill(removedSkill);

                        if (skill.GetTransform() != CombineSkill.None && skill.GetTransform().IsAutoLearn())
                        {
                            skillTemplate = DataManager.Instance.SkillTemplates[skill.GetTransform().GetSkillId()];
                            newPlayerSkill = player.SkillList.Add(skillTemplate, removedSkill.Level);
                            player.PlayerController.OnNewSkill(newPlayerSkill);
                        }
                    }
                }
                else
                {
                    if (skill.GetTransform().IsAutoLearn() && skill.GetMinLevel() >= player.Level && skill.GetMaxLevel() < player.Level)
                    {
                        skillTemplate = DataManager.Instance.SkillTemplates[skill.GetSkillId()];
                        newPlayerSkill = player.SkillList.Add(skillTemplate);
                        player.PlayerController.OnNewSkill(newPlayerSkill);
                    }
                }
            }
            if (player.Level == 55)
                CalcVisionStigma(player);
        }
        public static void InitializeStigmas(PlayerObject player)
        {
            var stigmas = player.Equipment.StigmaItems;
            CalcStigmaBonusLvl(player);
            foreach (var stigma in stigmas)
            {
                AddStigmaSkills(player, stigma, false);
            }
        }
        public static void AddStigmaSkills(PlayerObject player, ItemObject stigmaItem, bool showMsg = true)
        {
            string[] skillNames = new string[2];
            int i = 0;
            skillNames[i] = stigmaItem.Template.GainSkillGroup1;
        AddStigmaSkills:
            if (skillNames[i] == null) return;
            var skills = DataManager.Instance.SkillLearns.GetSkills(skillNames[i]);

            if (skills != null)
            {
                List<PlayerStigmaSkill> stigmaSkills = new List<PlayerStigmaSkill>();
                foreach (var skill in skills)
                {
                    if ((skill.Race != player.Race && skill.Race != Race.All) || skill.Class != player.PlayerClass || skill.CharLevel > player.Level) continue;
                    if (!DataManager.Instance.SkillTemplates.Contains(skill.SkillName)) continue;
                    stigmaSkills.Add(player.SkillList.AddStigma(stigmaItem, DataManager.Instance.SkillTemplates[skill.SkillName], skill.SkillLevel, skill));
                }

                player.PlayerController.OnNewStigmaSkills(stigmaSkills, showMsg);

                if (stigmaItem.Template.GainSkillGroup2 != null && skillNames[i] != stigmaItem.Template.GainSkillGroup2)
                {
                    skillNames[++i] = stigmaItem.Template.GainSkillGroup2;
                    goto AddStigmaSkills;
                }
            }
            if (stigmaItem.EquipSlot != EquipmentSlot.Stigma7 && CalcStigmaBonusLvl(player))
            {
                ResendStigmaBonusLvls(player, skillNames);
            }
            CalcVisionStigma(player, showMsg);
        }
        public static void UpdateStigmaSkills(PlayerObject player, ItemObject stigma)
        {
            UpdateSkills(player, stigma.Template.GainSkillGroup1);
            UpdateSkills(player, stigma.Template.GainSkillGroup2);

            if (stigma.EquipSlot != EquipmentSlot.Stigma7 && CalcStigmaBonusLvl(player))
            {
                ResendStigmaBonusLvls(player, stigma.Template.GainSkillGroup1, stigma.Template.GainSkillGroup2);
                CalcVisionStigma(player, false);
            }
        }
        public static void AddVisionSkill(PlayerObject player, string visionStigma, bool showMsg = true)
        {
            var skills = DataManager.Instance.SkillLearns.GetSkills(visionStigma);

            if (skills != null)
            {
                List<PlayerStigmaSkill> stigmaSkills = new List<PlayerStigmaSkill>();
                foreach (var skill in skills)
                {
                    if ((skill.Race != player.Race && skill.Race != Race.All) || skill.Class != player.PlayerClass || skill.CharLevel > player.Level) continue;
                    if (!DataManager.Instance.SkillTemplates.Contains(skill.SkillName)) continue;
                    stigmaSkills.Add(player.SkillList.AddVision(DataManager.Instance.SkillTemplates[skill.SkillName], skill.SkillLevel, skill));
                }

                player.PlayerController.OnNewVisionSkills(stigmaSkills, showMsg);
            }
        }
        public static void AddNewItemSkill(PlayerObject player, ItemObject item, bool showMsg = true)
        {
            if (item.ModelTemplate.SkinSkill != null)
            {
                if (DataManager.Instance.SkillTemplates.Contains(item.ModelTemplate.SkinSkill))
                    AddNewItemSkill(player, item, item.ModelTemplate.SkinSkill);
            }
            //todo skill sets
        }
        public static void AddNewItemSkill(PlayerObject player, ItemObject item, string skillName)
        {
            AddNewItemSkill(player, item, DataManager.Instance.SkillTemplates[skillName]);
        }
        public static void AddNewItemSkill(PlayerObject player, ItemObject item, int skillId)
        {
            AddNewItemSkill(player, item, DataManager.Instance.SkillTemplates[skillId]);
        }
        public static void AddNewItemSkill(PlayerObject player, ItemObject item, SkillTemplate template)
        {
            if (template == null) return;

            if (player.SkillList.Contains((ushort)template.Id)) return;

            var newSkill = player.SkillList.AddItem(item, template, 1);
            player.PlayerController.OnNewSkill(newSkill);
        }
        public static void AddNewSkill(PlayerObject player, int skillId, byte skillLevel = 1, bool unSave = false, int messageId = 0)
        {
            if (!DataManager.Instance.SkillTemplates.Contains(skillId)) return;
            var template = DataManager.Instance.SkillTemplates[skillId];
            AddNewSkill(player, template, skillLevel, unSave, messageId);
        }
        public static void AddNewSkill(PlayerObject player, string skillName, byte skillLevel = 1, bool unSave = false, int messageId = 0)
        {
            if (!DataManager.Instance.SkillTemplates.Contains(skillName)) return;
            var template = DataManager.Instance.SkillTemplates[skillName];
            AddNewSkill(player, template, skillLevel, unSave, messageId);
        }
        public static void AddNewSkill(PlayerObject player, SkillTemplate template, byte skillLevel = 1, bool unSave = false, int messageId = 0)
        {
            if (template == null) return;

            if (player.SkillList.Contains((ushort)template.Id)) return;

            var skill = DataManager.Instance.SkillLearns.Values.FirstOrDefault(s => s.SkillName == template.Name);
            var newSkill = player.SkillList.Add(template, skillLevel, skill, unSave);
            player.PlayerController.OnNewSkill(newSkill, messageId);
        }
        public static void AddNewHighSkill(PlayerObject player, SkillTemplate template, byte skillLevel = 1, byte bonusLvl = 0, byte cpBonusLvl = 0)
        {
            if (template == null) return;

            if (player.SkillList.Contains((ushort)template.Id)) return;

            var skill = DataManager.Instance.SkillLearns.Values.FirstOrDefault(s => s.SkillName == template.Name);
            var newSkill = player.SkillList.Add(template, skillLevel, skill, true);
            player.PlayerController.OnNewSkill(newSkill);
        }
        public static void AddFamiliarSkills(PlayerObject player, FamiliarObject familiar)
        {
            if (familiar.FamiliarTemplate.FamiliarSkill01 != null)
                AddNewSkill(player, familiar.FamiliarTemplate.FamiliarSkill01, 1, true);
            if (familiar.FamiliarTemplate.FamiliarSkill02 != null)
                AddNewSkill(player, familiar.FamiliarTemplate.FamiliarSkill02, 1, true);
        }
        public static void AddCombineSkill(PlayerObject player, CombineSkill combineSkill, ushort skillLevel = 1)
        {
            if (!DataManager.Instance.SkillTemplates.Contains(combineSkill.GetSkillId())) return;
            var template = DataManager.Instance.SkillTemplates[combineSkill.GetSkillId()];

            PlayerSkill newSkill;

            if (player.SkillList.Contains((ushort)template.Id))
            {
                newSkill = player.SkillList[(ushort)template.Id];
                UpdateCombineSkill(player, combineSkill, (ushort)(newSkill.Level + skillLevel));
                return;
            }
            else
                newSkill = player.SkillList.Add(template, skillLevel);

            player.PlayerController.OnNewSkill(newSkill, 1330004);
        }
        public static void UpdateCombineSkill(PlayerObject player, CombineSkill combineSkill, ushort newLvl)
        {
            if (!DataManager.Instance.SkillTemplates.Contains(combineSkill.GetSkillId())) return;
            var template = DataManager.Instance.SkillTemplates[combineSkill.GetSkillId()];

            PlayerSkill skill = null;

            if (player.SkillList.Contains((ushort)template.Id))
            {
                skill = player.SkillList[(ushort)template.Id];
                skill.Level = newLvl;

                UpdateSkill(player, skill, 1330005);
            }
            else
            {
                AddCombineSkill(player, combineSkill, newLvl);
            }
        }
        public static void UpdateSkill(PlayerObject player, int skillId, int messageId = 0)
        {
            UpdateSkill(player, player.SkillList[(ushort)skillId], messageId);
        }
        public static void UpdateSkill(PlayerObject player, string skillName, int messageId = 0)
        {
            UpdateSkill(player, player.SkillList[(ushort)(DataManager.Instance.SkillTemplates[skillName]?.Id ?? 0)], messageId);
        }
        public static void UpdateSkill(PlayerObject player, PlayerSkill skill, int messageId = 0)
        {
            if (skill == null) return;
            player.PlayerController.OnUpdateSkill(skill, messageId);
        }
        public static void UpdateSkillsBonusLvl(PlayerObject player, string skillName, int skillBonusLvl, bool addIfNotExist = false)
        {
            var template = DataManager.Instance.SkillTemplates[skillName];
            if (template == null) return;
            UpdateSkillsBonusLvl(player, template, skillBonusLvl, addIfNotExist);
        }
        public static void UpdateSkillsBonusLvl(PlayerObject player, int skillId, int skillBonusLvl, bool addIfNotExist = false)
        {
            var template = DataManager.Instance.SkillTemplates[skillId];
            if (template == null) return;

            UpdateSkillsBonusLvl(player, template, skillBonusLvl, addIfNotExist);
        }
        private static void UpdateSkillsBonusLvl(PlayerObject player, SkillTemplate template, int skillBonusLvl, bool addIfNotExist)
        {
            if (addIfNotExist && !player.SkillList.Contains((ushort)template.Id))
            {
                player.SkillList.Add(template, 1);
            }

            IEnumerable<PlayerSkill> skills;

            if (template.GroupName != null)
            {
                skills = player.SkillList[template.GroupName];
            }
            else
            {
                skills = new PlayerSkill[] { player.SkillList[(ushort)template.Id] };
            }

            foreach (var skill in skills)
            {
                skill.AddBonusLvl((byte)skillBonusLvl);
            }
            player.PlayerController.OnUpdateSkills(skills);
        }
        public static void UpdateSkills(PlayerObject player, string skillGroupName, int messageId = 0)
        {
            UpdateSkills(player, player.SkillList[skillGroupName], messageId);
        }
        public static void UpdateSkills(PlayerObject player, IEnumerable<PlayerSkill> skills, int messageId = 0)
        {
            if (skills == null || skills.Count() == 0) return;

            player.PlayerController.OnUpdateSkills(skills, messageId);
        }
        public static void RemoveSkill(PlayerObject player, int skillId)
        {
            RemoveSkill(player, DataManager.Instance.SkillTemplates[skillId]);
        }
        public static void RemoveSkill(PlayerObject player, string skillName)
        {
            RemoveSkill(player, DataManager.Instance.SkillTemplates[skillName]);
        }
        public static void RemoveSkill(PlayerObject player, SkillTemplate template)
        {
            if (template == null) return;

            PlayerSkill removedSkill;
            player.SkillList.Remove((ushort)template.Id, out removedSkill);
            player.PlayerController.OnRemoveSkill(removedSkill);
        }
        public static void RemoveSkills(PlayerObject player, IEnumerable<PlayerSkill> skills)
        {
            foreach (var skill in skills)
            {
                player.SkillList.Remove(skill.Id);
                player.PlayerController.OnRemoveSkill(skill);
            }
        }
        public static void RemoveStigmaSkill(PlayerObject player, ItemObject stigmaItem, EquipmentSlot oldSlot)
        {
            string skillName = stigmaItem.Template.GainSkillGroup1;
        RemoveStigmaSkills:
            var skills = player.SkillList[skillName];
            RemoveSkills(player, skills);
            player.EffectController.RemoveEffect(skillName);
            player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_STIGMA_YOU_CANNOT_USE_THIS_SKILL_AFTER_UNEQUIP_STIGMA_STONE(skills.First().NameId));
            if (stigmaItem.Template.GainSkillGroup2 != null && skillName != stigmaItem.Template.GainSkillGroup2)
            {
                skillName = stigmaItem.Template.GainSkillGroup2;
                goto RemoveStigmaSkills;
            }

            if (oldSlot != EquipmentSlot.Stigma7)
            {
                if (CalcStigmaBonusLvl(player))
                {
                    ResendStigmaBonusLvls(player);
                }
                RemoveVisionSkill(player);
                if (player.Equipment.Contains(EquipmentSlot.Stigma7))
                {
                    player.Equipment.UnEquipItem(player.Equipment.GetItem(EquipmentSlot.Stigma7));
                }
            }
        }
        public static void RemoveVisionSkill(PlayerObject player)
        {
            var skills = player.SkillList.VisionStigmaSkills;
            RemoveSkills(player, skills);
            player.EffectController.RemoveEffect(player.SkillList.VisionStigmaSkillName);
            SP_SystemMessage.STR_MSG_STIGMA_DELETE_HIDDEN_SKILL(skills.First().NameId, skills.First().Level);
        }
        public static void RemoveFamiliarSkills(PlayerObject player, FamiliarObject familiar)
        {
            if (familiar.FamiliarTemplate.FamiliarSkill01 != null)
                RemoveSkill(player, familiar.FamiliarTemplate.FamiliarSkill01);
            if (familiar.FamiliarTemplate.FamiliarSkill02 != null)
                RemoveSkill(player, familiar.FamiliarTemplate.FamiliarSkill02);
        }
        public static SkillObject GetSkill(ACreatureObject creature, ushort skillId, uint targetObjectId, ushort skillLevel = 1, byte targetType = 0, short hitTime = 0, Vector3F targetLocation = default, IEnumerable<ACreatureObject> targets = null, ItemTemplate itemTemplate = null)
        {
            if (!DataManager.Instance.SkillTemplates.Contains(skillId)) return null;
            return GetSkill(creature, DataManager.Instance.SkillTemplates[skillId], targetObjectId, skillLevel, targetType, hitTime, targetLocation, targets, itemTemplate);
        }
        public static SkillObject GetSkill(ACreatureObject creature, string skillName, uint targetObjectId, ushort skillLevel = 1, byte targetType = 0, short hitTime = 0, Vector3F targetLocation = default, IEnumerable<ACreatureObject> targets = null, ItemTemplate itemTemplate = null)
        {
            if (!DataManager.Instance.SkillTemplates.Contains(Utility.Normalize(skillName))) return null;
            return GetSkill(creature, DataManager.Instance.SkillTemplates[Utility.Normalize(skillName)], targetObjectId, skillLevel, targetType, hitTime, targetLocation, targets, itemTemplate);
        }
        public static SkillObject GetSkill(ACreatureObject creature, SkillTemplate template, uint targetObjectId, ushort skillLevel = 1, byte targetType = 0, short hitTime = 0, Vector3F targetLocation = default, IEnumerable<ACreatureObject> targets = null, ItemTemplate itemTemplate = null)
        {
            short skinId = 0;

            if (creature is PlayerObject)
                skinId = GetSkillSkinId(creature as PlayerObject, template.Id);

            SkillObject skill = new SkillObject(template, creature, targetObjectId, skillLevel, targetType, targetLocation, hitTime, skinId, targets, itemTemplate);
            return skill;
        }
        public static void AddSkinSkills(PlayerObject player, ItemObject item)
        {
            List<PlayerSkinSkill> skins = new List<PlayerSkinSkill>();

            PlayerSkinSkill tmp;

            DateTime? expireTime = item.Template.ExpireTime != 0 ? DateTime.Now.AddMinutes(item.Template.ExpireTime) : null;

            var template = DataManager.Instance.SkillSkinTemplates[item.Template.GainSkillCostume1];
            if (template != null)
            {
                tmp = player.SkillList.SkinSkillList.Add(template, expireTime);
                if (tmp != null)
                    skins.Add(tmp);
            }

            template = DataManager.Instance.SkillSkinTemplates[item.Template.GainSkillCostume2];
            if (template != null)
            {
                tmp = player.SkillList.SkinSkillList.Add(template, expireTime);
                if (tmp != null)
                    skins.Add(tmp);
            }

            player.PlayerController.OnUpdateSkinSkills(skins.ToArray());
        }
        public static short GetSkillSkinId(PlayerObject player, int skillId)
        {
            var skillTemplate = DataManager.Instance.SkillTemplates[skillId];
            if (skillTemplate == null || skillTemplate.GroupName == null) return 0;

            var skinTemplate = DataManager.Instance.SkillSkinTemplates.GetSkinTemplate(skillTemplate.GroupName);

            if (skinTemplate == null) return 0;

            var skinSkill = player.SkillList.SkinSkillList[(short)skinTemplate.Id];

            return (short)((skinSkill != null && skinSkill.Active) ? skinSkill.Id : 0);
        }
        public static void RemoveSkinSkill(PlayerObject player, short skinId)
        {
            PlayerSkinSkill skinSkill;

            if (player.SkillList.SkinSkillList.Remove(skinId, out skinSkill))
            {
                GameDbCollection.Instance.SkinSkills.RemoveObject(skinSkill.DBPlayerSkinSkill);
                player.PlayerController.OnUpdateSkinSkills(skinSkill);
            }
        }
        static bool CalcStigmaBonusLvl(PlayerObject player)
        {
            var old = player.SkillList.StigmaBonusLvl;
            var stigmas = player.Equipment.StigmaItems;
            if (stigmas.Count() >= 6)
            {
                switch (stigmas.Min(s => s.EnchantLevel))
                {
                    case 6:
                        player.SkillList.StigmaBonusLvl = 1;
                        break;
                    case 7:
                        player.SkillList.StigmaBonusLvl = 2;
                        break;
                    case 8:
                    case 9:
                        player.SkillList.StigmaBonusLvl = 3;
                        break;
                    case 10:
                        player.SkillList.StigmaBonusLvl = 5;
                        break;
                }
            }
            else
            {
                player.SkillList.StigmaBonusLvl = 0;
            }
            return player.SkillList.StigmaBonusLvl != old;
        }
        static void CalcVisionStigma(PlayerObject player, bool showMsg = true)
        {
            if (player.Level >= 55 && player.Equipment.StigmaItems.Count() >= 6)
            {
                string visionSkill = GetVisionSkillName(player);
                if (visionSkill != null)
                {
                    if (player.SkillList.HasVisionStigmaSkill && player.SkillList.VisionStigmaSkillName != visionSkill)
                    {
                        RemoveVisionSkill(player);
                    }
                    AddVisionSkill(player, visionSkill, showMsg);
                }
            }
        }
        static string GetVisionSkillName(PlayerObject player)
        {
            var greatStigmas = player.Equipment.GetItems(EquipmentSlot.Stigma4 | EquipmentSlot.Stigma5).ToArray();
            var majorStigma = player.Equipment.GetItem(EquipmentSlot.Stigma6);
            if (greatStigmas.Count() < 2 || majorStigma == null) return null;
            var tree = DataManager.Instance.VisionStigmaTrees[player.PlayerClass];
            string visionSkill = tree.DefaultSkill;
            foreach (var vision in tree.VisionStigmas)
            {
                if (vision.Required != majorStigma.Template.GainSkillGroup1) continue;
                if (Array.TrueForAll(greatStigmas, st => Array.Exists(vision.CostumStigmas, cs => cs == st.Template.GainSkillGroup1)))
                {
                    visionSkill = vision.VisionSkill;
                    break;
                }
            }
            return visionSkill;
        }
        static void ResendStigmaBonusLvls(PlayerObject player, params string[] excepts)
        {
            var stigmas = player.SkillList.StigmaSkills.GroupBy(s => s.GroupName);
            foreach (var group in stigmas)
            {
                if (!Array.Exists(excepts, e => e == group.Key))
                {
                    player.PlayerController.OnNewStigmaSkills(group.ToList(), false);
                }
            }
        }
    }
}
