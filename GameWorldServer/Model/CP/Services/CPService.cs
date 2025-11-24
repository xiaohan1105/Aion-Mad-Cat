using Common.Utilities;
using Common.Utilities.Patterns;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.CP.Enums;
using GameWorldServer.Model.Skills;
using GameWorldServer.Model.Skills.Services;
using GameWorldServer.Model.Stats;
using GameWorldServer.Model.Stats.Functions.CP;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.CP.Services
{
    public sealed class CPService
    {
        public static void InitializeCPs(PlayerObject player)
        {
            ApplyUseCps(player, player.PlayerCpList.PlayerCPs.ToArray());
        }
        public static void UseCps(PlayerObject player, params UseCp[] useCps)
        {
            IEnumerable<PlayerSkill> skills = ApplyUseCps(player, useCps);
            player.PlayerCpList.AddPoints(useCps);
            if (skills.Count() > 0)
            {
                SkillService.UpdateSkills(player, skills);
            }
            if (Array.Exists(useCps, c => c.Template.Category == CPCategory.StatUp))
            {
                player.PlayerStats.UpdateStatInfo();
            }
            player.PlayerController.OnApplyCpPoints(useCps);
        }
        public static void ResetCps(PlayerObject player)
        {
            HashSet<PlayerSkill> playerSkills = new HashSet<PlayerSkill>();
            IEnumerable<PlayerSkill> skills;
            bool hasStatUp = false;
            foreach (var cp in player.PlayerCpList.PlayerCPs)
            {
                switch (cp.Template.Category)
                {
                    case CPCategory.StatUp:
                        ApplyStatUp(player, cp);
                        hasStatUp = true;
                        break;
                    case CPCategory.LearnSkill:
                        skills = UnapplyLearnSkill(player, cp);
                        SkillService.RemoveSkills(player, skills);
                        foreach (var skill in skills)
                        {
                            playerSkills.Remove(skill);
                        }
                        break;
                    case CPCategory.EnchantSkill:
                        skills = UnapplyEnchantSkill(player, cp);
                        foreach (var skill in skills)
                        {
                            playerSkills.Add(skill);
                        }
                        break;
                    default:
                        break;
                }
                player.PlayerCpList.RemoveCp(cp.Template.Id);
            }
            if (playerSkills.Count > 0)
            {
                SkillService.UpdateSkills(player, playerSkills);
            }
            if (hasStatUp)
            {
                player.PlayerStats.UpdateStatInfo();
            }
            player.PlayerController.OnApplyCpPointsReset();
        }
        public static IEnumerable<PlayerSkill> ApplyUseCps(PlayerObject player, params UseCp[] useCps)
        {
            Array.Sort(useCps, new FuncComparer<UseCp>((a, b) => a.Template.Category.CompareTo(b.Template.Category)));
            HashSet<PlayerSkill> playerSkills = new HashSet<PlayerSkill>();
            IEnumerable<PlayerSkill> skills;
            foreach (var cp in useCps)
            {
                switch (cp.Template.Category)
                {
                    case CPCategory.StatUp:
                        ApplyStatUp(player, cp);
                        break;
                    case CPCategory.LearnSkill:
                        if (cp.Point > 0)
                        {
                            skills = ApplyLearnSkill(player, cp);
                            foreach (var skill in skills)
                            {
                                playerSkills.Add(skill);
                            }
                        }
                        else
                        {
                            skills = UnapplyLearnSkill(player, cp);
                            SkillService.RemoveSkills(player, skills);
                            foreach (var skill in skills)
                            {
                                playerSkills.Remove(skill);
                            }
                        }
                        break;
                    case CPCategory.EnchantSkill:
                        if (cp.Point > 0)
                            skills = ApplyEnchantSkill(player, cp);
                        else
                            skills = UnapplyEnchantSkill(player, cp);
                        foreach (var skill in skills)
                        {
                            playerSkills.Add(skill);
                        }
                        break;
                    default:
                        break;
                }
            }
            return playerSkills;
        }
        public static void ApplyStatUp(PlayerObject player, UseCp useCp)
        {
            switch (useCp.Template.Name)
            {
                case "hstr":
                    HStrOwner.Instance.StatUp(player, useCp.Point);
                    break;
                case "hvit":
                    HVitOwner.Instance.StatUp(player, useCp.Point);
                    break;
                case "hdex":
                    HDexOwner.Instance.StatUp(player, useCp.Point);
                    break;
                case "hagi":
                    HAgiOwner.Instance.StatUp(player, useCp.Point);
                    break;
                case "hkno":
                    HKnoOwner.Instance.StatUp(player, useCp.Point);
                    break;
                case "hwil":
                    HWilOwner.Instance.StatUp(player, useCp.Point);
                    break;
                default:
                    break;
            }
        }
        public static IEnumerable<PlayerSkill> ApplyLearnSkill(PlayerObject player, UseCp useCp)
        {
            List<PlayerSkill> skills = new List<PlayerSkill>();
            var templates = DataManager.Instance.SkillTemplates.GetGroupSkills(useCp.Template.EnchantName);
            PlayerSkill skill;
            foreach (var template in templates)
            {
                skill = player.SkillList.Add(template, (ushort)useCp.Point, null, true);
                skills.Add(skill);
            }
            if (useCp.Template.AdditionalLearnSkill != null)
            {
                templates = DataManager.Instance.SkillTemplates.GetGroupSkills(useCp.Template.AdditionalLearnSkill);
                foreach (var template in templates)
                {
                    skill = player.SkillList.Add(template, (ushort)useCp.Point, null, true);
                    skills.Add(skill);
                }
            }
            return skills;
        }
        public static IEnumerable<PlayerSkill> UnapplyLearnSkill(PlayerObject player, UseCp useCp)
        {
            IEnumerable<PlayerSkill> skills;
            IEnumerable<PlayerSkill> addSkills = null;
            player.SkillList.Remove(useCp.Template.EnchantName, out skills);
            if (useCp.Template.AdditionalLearnSkill != null)
            {
                player.SkillList.Remove(useCp.Template.AdditionalLearnSkill, out addSkills);
            }
            return addSkills != null ? skills.Concat(addSkills) : skills;
        }
        public static IEnumerable<PlayerSkill> ApplyEnchantSkill(PlayerObject player, UseCp useCp)
        {
            List<PlayerSkill> results = new List<PlayerSkill>();
            var skills = player.SkillList[useCp.Template.EnchantName];
            foreach (var skill in skills)
            {
                skill.CpBonusLvl = (byte)useCp.Point;
                results.Add(skill);
            }
            return results;
        }
        public static IEnumerable<PlayerSkill> UnapplyEnchantSkill(PlayerObject player, UseCp useCp)
        {
            List<PlayerSkill> results = new List<PlayerSkill>();
            var skills = player.SkillList[useCp.Template.EnchantName];
            foreach (var skill in skills)
            {
                skill.CpBonusLvl = 0;
                results.Add(skill);
            }
            return results;
        }
    }
    class HStrOwner : Singleton<HStrOwner>, IStatOwner
    {
        public void StatUp(PlayerObject player, int point)
        {
            player.CreatureStats.RemoveStat(this);
            if (point > 0)
            {
                player.CreatureStats.AddStatSingle(this, new HStrFunction(point));
            }
        }
    }
    class HVitOwner : Singleton<HVitOwner>, IStatOwner
    {
        public void StatUp(PlayerObject player, int point)
        {
            player.CreatureStats.RemoveStat(this);
            if (point > 0)
            {
                player.CreatureStats.AddStatSingle(this, new HVitFunction(point));
            }
        }
    }
    class HDexOwner : Singleton<HDexOwner>, IStatOwner
    {
        public void StatUp(PlayerObject player, int point)
        {
            player.CreatureStats.RemoveStat(this);
            if (point > 0)
            {
                player.CreatureStats.AddStatSingle(this, new HDexFunction(point));
            }
        }
    }
    class HAgiOwner : Singleton<HAgiOwner>, IStatOwner
    {
        public void StatUp(PlayerObject player, int point)
        {
            player.CreatureStats.RemoveStat(this);
            if (point > 0)
            {
                player.CreatureStats.AddStatSingle(this, new HAgiFunction(point));
            }
        }
    }
    class HKnoOwner : Singleton<HKnoOwner>, IStatOwner
    {
        public void StatUp(PlayerObject player, int point)
        {
            player.CreatureStats.RemoveStat(this);
            if (point > 0)
            {
                player.CreatureStats.AddStatSingle(this, new HKnoFunction(point));
            }
        }
    }
    class HWilOwner : Singleton<HWilOwner>, IStatOwner
    {
        public void StatUp(PlayerObject player, int point)
        {
            player.CreatureStats.RemoveStat(this);
            if (point > 0)
            {
                player.CreatureStats.AddStatSingle(this, new HWilFunction(point));
            }
        }
    }
}
