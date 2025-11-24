using Common.Models;
using Common.Utilities;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.Rankings.Abyss.Enums;
using GameWorldServer.Model.Rankings.Abyss.Templates;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace GameWorldServer.Data.Templates.Models
{
    [XmlRoot("abyss_ranks")]
    public class AbyssRanks : ITemplateFile<AbyssRankTemplate>
    {
        [XmlElement("abyss_rank")]
        public List<AbyssRankTemplate> Templates { get; set; }
        public int Size => Templates.Count;

        public void PostDeserialize(string fileName)
        {
            foreach (var template in Templates)
            {
                template.PostDeserialize();
            }
        }
    }
    public class AbyssRankSet : DataSet<AbyssRankTemplate>
    {
        protected List<AbyssRankTemplate> m_abyssPointTemplatesDark;
        protected List<AbyssRankTemplate> m_abyssPointTemplatesLight;
        protected List<AbyssRankTemplate> m_gloryPointTemplatesDark;
        protected List<AbyssRankTemplate> m_gloryPointTemplatesLight;
        protected override void InitData(ITemplateFile<AbyssRankTemplate> templateFile)
        {
            m_abyssPointTemplatesDark = new List<AbyssRankTemplate>();
            m_abyssPointTemplatesLight = new List<AbyssRankTemplate>();
            m_gloryPointTemplatesDark = new List<AbyssRankTemplate>();
            m_gloryPointTemplatesLight = new List<AbyssRankTemplate>();
            base.InitData(templateFile);
            m_abyssPointTemplatesDark.AddRange(m_dataByName.Where(r => r.Value.RequirePoint != 0 && r.Value.Race == Race.PcDark).Select(s => s.Value));
            m_abyssPointTemplatesLight.AddRange(m_dataByName.Where(r => r.Value.RequirePoint != 0 && r.Value.Race == Race.PcLight).Select(s => s.Value));
            m_gloryPointTemplatesDark.AddRange(m_dataByName.Where(r => r.Value.RequirePointGp != 0 && r.Value.Race == Race.PcDark).Select(s => s.Value));
            m_gloryPointTemplatesLight.AddRange(m_dataByName.Where(r => r.Value.RequirePointGp != 0 && r.Value.Race == Race.PcLight).Select(s => s.Value));

            m_abyssPointTemplatesDark.Sort(new FuncComparer<AbyssRankTemplate>((a, b) => -a.RequirePoint.CompareTo(b.RequirePoint)));
            m_abyssPointTemplatesLight.Sort(new FuncComparer<AbyssRankTemplate>((a, b) => -a.RequirePoint.CompareTo(b.RequirePoint)));
            m_gloryPointTemplatesDark.Sort(new FuncComparer<AbyssRankTemplate>((a, b) => -a.RequirePointGp.CompareTo(b.RequirePointGp)));
            m_gloryPointTemplatesLight.Sort(new FuncComparer<AbyssRankTemplate>((a, b) => -a.RequirePointGp.CompareTo(b.RequirePointGp)));
        }

        public AbyssRankTemplate GetAbyssRankTemplate(AbyssRankType rankType, Race race)
        {
            return m_dataByName.FirstOrDefault(r => r.Value.Rank == rankType && r.Value.Race == race).Value ?? null;
        }
        public IEnumerable<AbyssRankTemplate> GetAbyssPointTemplates(Race race)
        {
            return race == Race.PcLight ? m_abyssPointTemplatesLight : m_abyssPointTemplatesDark;
        }
        public IEnumerable<AbyssRankTemplate> GetGloryPointTemplates(Race race)
        {
            return race == Race.PcLight ? m_gloryPointTemplatesLight : m_gloryPointTemplatesDark;
        }
        public AbyssRankTemplate GetAbyssRankTemplate(long abyssPoint, int gloryPoint, Race race)
        {
            return m_dataByName.FirstOrDefault(r => r.Value.RequirePoint <= abyssPoint && r.Value.RequirePointGp <= gloryPoint && r.Value.Race == race).Value ?? null;
        }
    }
}
