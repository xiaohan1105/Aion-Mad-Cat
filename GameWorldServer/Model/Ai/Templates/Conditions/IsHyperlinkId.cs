using AiCore.Templates.Conditions;
using Common.Utilities;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Ai.Templates.Conditions
{
    public class GameIsHyperlinkId : IsHyperlinkId
    {
        public override bool Validation(params object[] objects)
        {
            AiEnv env = objects[1] as AiEnv;
            return env.HyperLink.Name == Utility.Normalize(HyperlinkId);
        }
    }
}
