using AiCore.Templates.Conditions;
using GameWorldServer.Model.Ai;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Ai.Templates.Conditions
{
    public class GameIsMessage : IsMessage
    {
        public override bool Validation(params object[] objects)
        {
            AiEnv env = objects[1] as AiEnv;
            return env.AiMessage.MessageType == MessageType;
        }
    }
}
