using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Network.Aion.Server;
using QuestCore.Enums;
using QuestCore.Templates.Interfaces;
using QuestCore.Templates.Patterns.Hunt.Events;

namespace GameWorldServer.Model.Quests.Templates.Patterns.Hunt.Events
{
    public class OnKilledNpcHunt : OnKilledNpcH
    {
        public override bool DoPatterns(params object[] objects)
        {
            QuestEnv env = (QuestEnv)objects[0];
            var killedNpc = (NpcObject)env.EventObject;
            int num, total;
            byte section;
            foreach (var killNpcGroup in KillNpcsGroups)
            {
                if (killNpcGroup.KillNpcs.Contains(killedNpc.Name))
                {
                    total = 0;
                    num = killNpcGroup.Number;
                    section = killNpcGroup.Section;
                    do
                    {
                        env.PlayerQuest.GetSection(section);
                        total += env.PlayerQuest.GetSection(section) << (section - killNpcGroup.Section) * 6;
                        num >>= 6;
                        section++;
                    } while (num > 0);
                    total++;
                    if (total <= killNpcGroup.Number)
                    {
                        int value;
                        for (byte i = killNpcGroup.Section; i < section; i++)
                        {
                            value = total & 0x3F;
                            total >>= 6;
                            env.PlayerQuest.SetSection(value, i);
                        }
                        if (env.PlayerQuest.GetSection(0) == 0 && killNpcGroup.Section == 1 && section == 2 && env.PlayerQuest.GetSection(1) == killNpcGroup.Number)
                        {
                            env.PlayerQuest.SetSection(1, 0);
                            env.PlayerQuest.State = QuestState.Reward;
                            env.Owner.SendPacket(new SP_QuestAction(QuestAction.Steps, env.PlayerQuest));
                        }
                        else
                        {
                            env.Owner.SendPacket(new SP_QuestAction(QuestAction.Steps, env.PlayerQuest));
                        }
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
