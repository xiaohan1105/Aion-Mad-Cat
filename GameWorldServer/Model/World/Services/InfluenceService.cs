using Common.Startup;
using Common.Startup.Attributes;
using Common.Startup.Enums;
using Common.Utilities.Patterns;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Network.Aion.Server;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace GameWorldServer.Model.World.Services
{
    [Startup(StartupType.Tenth)]
    public class InfluenceService : Singleton<InfluenceService>, IStartup
    {
        #region Variables
        ConcurrentDictionary<uint, float[]> m_influences;//worldid, [0] => Light [1] => Dark [2] => Npc
        float[] m_globalInfluence;//[0] => Light[1] => Dark[2] => Npc
        SP_InfluenceRatio m_cachedInfluences;
        #endregion
        /// <summary>
        /// Key => Worldid, [0] => Light [1] => Dark [2] => Npc
        /// </summary>
        public IEnumerable<KeyValuePair<uint, float[]>> Influences => m_influences;
        public float GlobalLightInfluence => m_globalInfluence[0];
        public float GlobalDarkInfluence => m_globalInfluence[1];
        public float GlobalDragonInfluence => m_globalInfluence[2];
        public SP_InfluenceRatio InfluencePacket => m_cachedInfluences;

        public InfluenceService()
        {
            m_influences = new ConcurrentDictionary<uint, float[]>();
            m_globalInfluence = new float[3];
        }

        public void Initialize()
        {
            UpdateInfluence();
        }
        public void UpdateInfluence()
        {
            var infos = WorldService.Instance.AbyssInfos;
            lock (m_globalInfluence)
            {
                m_influences.Clear();
                m_globalInfluence = new float[3];

                foreach (var info in infos)
                {
                    if (!m_influences.ContainsKey(info.Template.WorldId))
                        m_influences.TryAdd(info.Template.WorldId, new float[3]);

                    var influence = m_influences[info.Template.WorldId];

                    switch (info.Race)
                    {
                        case Race.PcLight:
                            influence[0] += info.Template.Value;
                            m_globalInfluence[0] += info.Template.Value;
                            break;
                        case Race.PcDark:
                            influence[1] += info.Template.Value;
                            m_globalInfluence[1] += info.Template.Value;
                            break;
                        case Race.Dragon:
                            influence[2] += info.Template.Value;
                            m_globalInfluence[2] += info.Template.Value;
                            break;
                        default:
                            break;
                    }
                }
                float sum;
                foreach (var influ in m_influences.Values)
                {
                    sum = influ.Sum();

                    influ[0] = influ[0] / sum;
                    influ[1] = influ[1] / sum;
                    influ[2] = influ[2] / sum;
                }

                sum = m_globalInfluence.Sum();
                m_globalInfluence[0] = m_globalInfluence[0] / sum;
                m_globalInfluence[1] = m_globalInfluence[1] / sum;
                m_globalInfluence[2] = m_globalInfluence[2] / sum;
            }
            m_cachedInfluences = new SP_InfluenceRatio(m_globalInfluence, m_influences);
        } 
    }
}
