using GameWorldServer.Data;
using GameWorldServer.Database;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.Titles.Templates;
using GameWorldServer.Network.Aion.Server;
using GameWorldServer.Tasks.Manager;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.Titles.Services
{
    public sealed class TitleService
    {
        public static bool AddTitle(PlayerObject player, short titleId, bool questReward = false, int timeSec = 0)
        {
            if (!DataManager.Instance.TitleTemplates.Contains(titleId)) return false;
            var template = DataManager.Instance.TitleTemplates[titleId];
            return AddTitle(player, template, questReward, timeSec);
        }
        public static bool AddTitle(PlayerObject player, string titleName, bool questReward = false, int timeSec = 0)
        {
            if (!DataManager.Instance.TitleTemplates.Contains(titleName)) return false;
            var template = DataManager.Instance.TitleTemplates[titleName];
            return AddTitle(player, template, questReward, timeSec);
        }
        static bool AddTitle(PlayerObject player, TitleTemplate template, bool questReward, int timeSec)
        {
            var titles = player.Titles;
            PlayerTitle newTitle;
            if (!titles.AddTitle(template, timeSec, out newTitle))
            {
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_TOOLTIP_LEARNED_TITLE);
                return false;
            }
            if (questReward)
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_QUEST_GET_REWARD_TITLE(template.Description.AionId));
            else
                player.PlayerController.DisplaySystemMessage(SP_SystemMessage.STR_MSG_GET_CASH_TITLE(template.Description.AionId));

            if (newTitle.DispearTime.HasValue && newTitle.DispearTime != DateTime.MinValue)
                ExpirableTaskManager.Instance.Add(newTitle, player);

            player.PlayerController.OnUpdateTitles();
            player.PlayerController.UpdateWorldQuests();
            return true;
        }

        public static void RemoveTitle(PlayerObject player, short id)
        {
            var titles = player.Titles;
            PlayerTitle removedTitle;
            if (titles.Remove(id, out removedTitle))
            {
                if (id == (titles.ActiveNameTitle?.Id ?? -2))
                {
                    player.PlayerController.ChangeNameTitle(-1);
                }
                if (id == (titles.ActiveBonusTitle?.Id ?? -2))
                {
                    player.PlayerController.ChangeBonusTitle(-1);
                }
                player.PlayerController.OnUpdateTitles();
                GameDbCollection.Instance.Titles.RemoveObject(removedTitle.DBPlayerTitle);
            }
        }
        public static void RemoveTitles(PlayerObject player)
        {
            var removedTitles = new List<PlayerTitle>(player.Titles.Titles);
            player.PlayerController.ChangeNameTitle(-1);
            player.PlayerController.ChangeBonusTitle(-1);
            player.PlayerController.OnUpdateTitles();

            GameDbCollection.Instance.Titles.RemoveObjects(removedTitles.Select(t => t.DBPlayerTitle));
        }
    }
}
