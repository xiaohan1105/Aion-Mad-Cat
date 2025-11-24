using GameWorldServer.Model.Ai.Attributes;
using GameWorldServer.Model.Ai.Enums;

namespace GameWorldServer.Model.Ai.Npc
{
    [AiName("noaction")]
    public class BlankNpcAi : ANpcAi
    {
        public override AttackIntention AttackIntention => AttackIntention.SimpleAttack;

        public override void DoNextAction()
        {

        }
    }
}
