using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Model.Luna;
using GameWorldServer.Model.Luna.Services;
using GameWorldServer.Model.Luna.Templates;
using System;
using System.Collections.Generic;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_LunaInfo : ServerPacket
    {
        byte m_action;
        bool m_daily;
        PlayerLunaCost[] m_costs;

        public static SP_LunaInfo CreateLunaPointUpdate() => new SP_LunaInfo() { m_action = 0 };
        public static SP_LunaInfo CreateLunaCostUpdate(params PlayerLunaCost[] lunaCosts) => new SP_LunaInfo() { m_action = 1, m_costs = lunaCosts };
        public static SP_LunaInfo CreateLunaCraftTable(bool daily = false) => new SP_LunaInfo() { m_action = 2, m_daily = daily };
        public static SP_LunaInfo CreateLunaKeysUpdate() => new SP_LunaInfo() { m_action = 4 };
        public static SP_LunaInfo CreateLunaConsumeUpdate() => new SP_LunaInfo() { m_action = 5 };
        public static SP_LunaInfo CreateLunaUnk(byte action) => new SP_LunaInfo() { m_action = action };
        public override void WritePacket()
        {
            var player = Connection.AionConnection().Player;
            switch (m_action)
            {
                case 0:
                    WriteLong(Connection.Account.LunaPoint);
                    break;
                case 1:
                    WriteShort(m_costs.Length);
                    foreach (var cost in m_costs)
                    {
                        WriteInt(cost.CostId);
                        WriteInt(cost.Turns);
                    }
                    break;
                case 2:
                    WriteBool(m_daily);
                    ICollection<LunaRecipeTemplate> recipes;
                    if (m_daily)
                        recipes = LunaService.Instance.GetDailyRecipes(player.Race);
                    else
                        recipes = LunaService.Instance.GetDailyRecipes(player.Race);//Special
                    WriteInt(DateTime.Now.ToUnixSec());
                    WriteInt(0);
                    WriteInt(DateTime.Now.AddHours(24).ToUnixSec());
                    WriteInt(0);
                    WriteShort(recipes.Count);
                    foreach (var recipe in recipes)
                    {
                        WriteInt(recipe.Id);
                    }
                    break;
                case 4:
                    WriteInt(player.Luna.Keys);
                    break;
                case 5:
                    WriteInt(player.Luna.Consume);
                    break;
                case 7:
                    WriteBool(true);
                    WriteShort(100);//percent?
                    WriteBool(false);
                    break;
                case 8:
                    break;
                case 9:
                    WriteShort(-1);
                    WriteByte(0);
                    break;
                default:
                    break;
            }
        }
    }
}
