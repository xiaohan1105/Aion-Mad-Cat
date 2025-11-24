using AiCore.Templates.Conditions;
using Common.Utilities;

namespace GameWorldServer.Model.Ai.Templates.Conditions
{
    public class GameTestProbability : TestProbability
    {
        public override bool Validation(params object[] objects)
        {
            return Utility.Probability(Percent);
        }
    }
}
