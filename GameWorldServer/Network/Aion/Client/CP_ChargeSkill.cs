using Common.Network.Packets.Aion;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.Skills;

namespace GameWorldServer.Network.Aion.Client
{
    public class CP_ChargeSkill : ClientPacket
    {
        public override void RunProcessPacket()
        {
            var player = Connection.AionConnection().Player;
            if (player.CreatureController.CastingObject is SkillObject skill)
            {
                long delay = Utility.CurrentUnixMillisec - skill.StartCastTime;
                var charge = DataManager.Instance.SkillCharges[skill.Template.ChargeSetName];
                float castingSpeed = skill.Effector.CreatureStats.GetCastingSpeedWithSubType(skill.Template.SubType);
                skill.Charged = true;
                if (charge.SkillName3 != null && (charge.ChargeTime3 + charge.ChargeTime2 + charge.ChargeTime1) * castingSpeed < delay)
                {
                    player.CreatureController.UseChargeSkill(skill, charge.SkillName3);
                    if (player.IsAdmin) player.SendMessage($"Level 3: {(charge.ChargeTime3 + charge.ChargeTime2 + charge.ChargeTime1) * castingSpeed} {delay}");
                    return;
                }
                if (charge.SkillName2 != null && (charge.ChargeTime2 + charge.ChargeTime1) * castingSpeed < delay)
                {
                    player.CreatureController.UseChargeSkill(skill, charge.SkillName2);
                    if (player.IsAdmin) player.SendMessage($"Level 2: {(charge.ChargeTime2 + charge.ChargeTime1) * castingSpeed} {delay}");
                    return;
                }
                if (charge.SkillName1 != null && charge.ChargeTime1 * castingSpeed < delay)
                {
                    player.CreatureController.UseChargeSkill(skill, charge.SkillName1);
                    if (player.IsAdmin) player.SendMessage($"Level 1: {charge.ChargeTime1 * castingSpeed} {delay}");
                    return;
                }
                if (charge.MinChargeTime * castingSpeed < delay)
                {
                    skill.EndSkillCast();
                    if (player.IsAdmin) player.SendMessage($"Level 0: {charge.MinChargeTime * castingSpeed} {delay}");
                }
            }
        }
    }
}
