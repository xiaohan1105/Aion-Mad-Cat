using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace NpcConverter
{
    class Program
    {
        static void Main(string[] args)
        {
            var ser = new XmlSerializer(typeof(NpcTemplates));
            var templates = (NpcTemplates)ser.Deserialize(File.OpenRead(@"C:\Users\Hikaru\Documents\Aion Mad Cat\GameWorldServer\Data\Templates\Npcs\npcs.xml"));
            var templatesById = new Dictionary<int, NpcTemplate>();
            foreach (var temp in templates.Templates)
            {
                templatesById.Add(temp.Id, temp);
            }
            var clientSer = new XmlSerializer(typeof(ClientNpcTemplates));
            var clientTemplates = (ClientNpcTemplates)clientSer.Deserialize(File.OpenRead(@"C:\Users\Hikaru\Documents\Aion Mad Cat\GameWorldServer\Data\Templates\Npcs\client_npcs_abyss_monster.xml"));
            var clientTemplatesById = new Dictionary<int, ClientNpcTemplate>();
            foreach (var temp in clientTemplates.Templates)
            {
                clientTemplatesById.Add(temp.Id, temp);
            }
            clientTemplates = (ClientNpcTemplates)clientSer.Deserialize(File.OpenRead(@"C:\Users\Hikaru\Documents\Aion Mad Cat\GameWorldServer\Data\Templates\Npcs\client_npcs_monster.xml"));
            foreach (var temp in clientTemplates.Templates)
            {
                clientTemplatesById.Add(temp.Id, temp);
            }
            clientTemplates = (ClientNpcTemplates)clientSer.Deserialize(File.OpenRead(@"C:\Users\Hikaru\Documents\Aion Mad Cat\GameWorldServer\Data\Templates\Npcs\client_npcs_npc.xml"));
            foreach (var temp in clientTemplates.Templates)
            {
                clientTemplatesById.Add(temp.Id, temp);
            }
            clientTemplates = (ClientNpcTemplates)clientSer.Deserialize(File.OpenRead(@"C:\Users\Hikaru\Documents\Aion Mad Cat\GameWorldServer\Data\Templates\Npcs\client_npcs_std_abyss_monster.xml"));
            foreach (var temp in clientTemplates.Templates)
            {
                clientTemplatesById.Add(temp.Id, temp);
            }
            clientTemplates = (ClientNpcTemplates)clientSer.Deserialize(File.OpenRead(@"C:\Users\Hikaru\Documents\Aion Mad Cat\GameWorldServer\Data\Templates\Npcs\client_npcs_std_monster.xml"));
            foreach (var temp in clientTemplates.Templates)
            {
                clientTemplatesById.Add(temp.Id, temp);
            }
            NpcTemplate addedTemp;
            int i = 0;
            foreach (var temp in clientTemplatesById.Values)
            {
                if (temp.Id == 210067)
                {

                }
                if (!templatesById.ContainsKey(temp.Id) && !templates.Templates.Any(t => t.m_name == temp.m_name))
                {
                    templatesById.Add(temp.Id, addedTemp = new NpcTemplate
                    {
                        Id = temp.Id,
                        m_name = temp.m_name,
                        Description = temp.Description,
                        NpcTitle = temp.NpcTitle,
                        VisibleEquipments = temp.VisibleEquipments,
                        BoundRadius = temp.BoundRadius,
                        MoveSpeedNormalWalk = temp.MoveSpeedNormalWalk,
                        MoveSpeedNormalRun = temp.MoveSpeedNormalRun,
                        MoveSpeedCombatRun = temp.MoveSpeedCombatRun,
                        pushed_range = temp.pushed_range,
                        dual = temp.dual,
                        level = temp.level,
                        m_exp = temp.m_exp,
                        dp = temp.dp,
                        max_hp = temp.max_hp,
                        hpgauge_level = temp.hpgauge_level,
                        hp_regen = temp.hp_regen,
                        physical_attack = temp.physical_attack,
                        physical_defend = temp.physical_defend,
                        magical_attack = temp.magical_attack,
                        magical_defend = temp.magical_defend,
                        magical_resist = temp.magical_resist,
                        min_damage = temp.min_damage,
                        max_damage = temp.max_damage,
                        magical_skill_boost = temp.magical_skill_boost,
                        magical_skill_boost_resist = temp.magical_skill_boost_resist,
                        hit_count = temp.hit_count,
                        attack_delay = temp.attack_delay,
                        hit_accuracy = temp.hit_accuracy,
                        magical_hit_accuracy = temp.magical_hit_accuracy,
                        critical = temp.critical,
                        magical_critical = temp.magical_critical,
                        concentration = temp.concentration,
                        dodge = temp.dodge,
                        parry = temp.parry,
                        block = temp.block,
                        dp_reduce = temp.dp_reduce,
                        abyss_point = temp.abyss_point,
                        abyss_rank = temp.abyss_rank,
                        cancel_level = temp.cancel_level,
                        AiName = temp.AiName,
                        QuestAiName = temp.QuestAiName,
                        Tribe = temp.Tribe,
                        RaceType = temp.RaceType,
                        m_npcFunctionType = temp.m_npcFunctionType,
                        max_enemy_count = temp.max_enemy_count,
                        SensoryRange = temp.SensoryRange,
                        sensory_range_short = temp.sensory_range_short,
                        SensoryAngle = temp.SensoryAngle,
                        TalkingDistance = temp.TalkingDistance,
                        AirlinesName = temp.AirlinesName,
                        NpcSkills = temp.NpcSkills,
                        ItemsInfos = temp.ItemsInfos,
                        TradeInfo = temp.TradeInfo,
                        AbyssTradeInfo = temp.AbyssTradeInfo,
                        ExtraCurrencyTradeInfo = temp.ExtraCurrencyTradeInfo,
                    });
                    templates.Templates.Add(addedTemp); i++;
                }
            }
            templates.Templates.Sort((temp1, temp2) => temp1.Id.CompareTo(temp2.Id));
            new XmlSerializer(typeof(NpcTemplates)).Serialize(new StreamWriter(@"C:\Users\Hikaru\Documents\Aion Mad Cat\GameWorldServer\Data\Templates\Npcs\npcs_new_58.xml", false), templates);
        }
    }
}
