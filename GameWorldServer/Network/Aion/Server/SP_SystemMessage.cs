using Common.Network.Packets.Aion;
using GameWorldServer.Model;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Npcs;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;

namespace GameWorldServer.Network.Aion.Server
{
    public class DescriptionId
    {
        public readonly int Id;

        public DescriptionId(int id)
        {
            Id = id;
        }
    }
    public class SP_SystemMessage : ServerPacket
    {
        ChatType m_type;
        ACreatureObject m_sender;
        int m_aionId;
        object[] m_params;

        public SP_SystemMessage(ChatType type, ACreatureObject sender, int aionId, params object[] @params)
        {
            m_type = type;
            m_sender = sender;
            m_aionId = aionId;
        }

        public SP_SystemMessage(int id, params object[] @params)
        {
            m_aionId = id;
            m_params = @params;
            m_type = ChatType.System;
        }

        public override void WritePacket()
        {
            WriteShort((short)m_type);
            WriteUInt(m_sender?.ObjectId ?? 0);
            WriteInt(m_aionId);
            WriteByte((byte)(m_params?.Length ?? 0));

            if (m_params != null)
            {
                foreach (var param in m_params)
                {
                    if (param is DescriptionId)
                    {
                        WriteAionDescription(((DescriptionId)param).Id);
                    }
                    else
                    {
                        WriteString(param.ToString());
                    }
                }
            }

            WriteBool(m_type == ChatType.Shout && m_sender is NpcObject);
        }

        static DescriptionId CalculateNameId(int id) => new DescriptionId(id * 2 + 1);

        /// <summary>
        /// Skin Animation
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_COSTUME_SKILL_ALREADY_HAS_COSTUME = new SP_SystemMessage(1403683);
        /// <summary>
        /// You are bleeding.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_BLEED_BEGIN = new SP_SystemMessage(1200214);
        /// <summary>
        /// You are no longer bleeding.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_BLEED_END = new SP_SystemMessage(1200215);
        /// <summary>
        /// You cannot see.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_BLIND_BEGIN = new SP_SystemMessage(1200216);
        /// <summary>
        /// You can see again.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_BLIND_END = new SP_SystemMessage(1200217);
        /// <summary>
        /// You are charmed.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_CHARM_BEGIN = new SP_SystemMessage(1200218);
        /// <summary>
        /// You are no longer charmed.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_CHARM_END = new SP_SystemMessage(1200219);
        /// <summary>
        /// You are confused.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_CONFUSE_BEGIN = new SP_SystemMessage(1200220);
        /// <summary>
        /// You are no longer confused.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_CONFUSE_END = new SP_SystemMessage(1200221);
        /// <summary>
        /// A defense wall has been created to convert received damage into HP.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_CONVERT_HEAL_BEGIN = new SP_SystemMessage(1200222);
        /// <summary>
        /// The defense wall that converts received damage into HP has expired.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_CONVERT_HEAL_END = new SP_SystemMessage(1200223);
        /// <summary>
        /// A defense wall that absorbs damage has been created.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_SHIELD_MAGIC_BEGIN = new SP_SystemMessage(1200224);
        /// <summary>
        /// The defense wall that absorbs damage has expired.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_SHIELD_MAGIC_END = new SP_SystemMessage(1200225);
        /// <summary>
        /// You are cursed.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_CURSE_BEGIN = new SP_SystemMessage(1200226);
        /// <summary>
        /// You are no longer cursed.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_CURSE_END = new SP_SystemMessage(1200227);
        /// <summary>
        /// You are diseased.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_DISEASE_BEGIN = new SP_SystemMessage(1200228);
        /// <summary>
        /// You recovered from the disease.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_DISEASE_END = new SP_SystemMessage(1200229);
        /// <summary>
        /// You are struck by fear.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_FEAR_BEGIN = new SP_SystemMessage(1200230);
        /// <summary>
        /// You recovered from your fear.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_FEAR_END = new SP_SystemMessage(1200231);
        /// <summary>
        /// You are invisible.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_INVISIBLE_BEGIN = new SP_SystemMessage(1200232);
        /// <summary>
        /// You are no longer invisible.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_INVISIBLE_END = new SP_SystemMessage(1200233);
        /// <summary>
        /// You are paralyzed.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_PARALYZE_BEGIN = new SP_SystemMessage(1200234);
        /// <summary>
        /// You are no longer paralyzed.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_PARALYZE_END = new SP_SystemMessage(1200235);
        /// <summary>
        /// You are petrified.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_PETRIFICATION_BEGIN = new SP_SystemMessage(1200236);
        /// <summary>
        /// You are no longer petrified.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_PETRIFICATION_END = new SP_SystemMessage(1200237);
        /// <summary>
        /// You are poisoned.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_POISON_BEGIN = new SP_SystemMessage(1200238);
        /// <summary>
        /// You are no longer poisoned.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_POISON_END = new SP_SystemMessage(1200239);
        /// <summary>
        /// You are immobilized.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_ROOT_BEGIN = new SP_SystemMessage(1200240);
        /// <summary>
        /// You are no longer immobilized.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_ROOT_END = new SP_SystemMessage(1200241);
        /// <summary>
        /// You fell asleep.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_SLEEP_BEGIN = new SP_SystemMessage(1200242);
        /// <summary>
        /// You woke up.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_SLEEP_END = new SP_SystemMessage(1200243);
        /// <summary>
        /// You have been stunned.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_STUN_BEGIN = new SP_SystemMessage(1200244);
        /// <summary>
        /// You are no longer stunned.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_STUN_END = new SP_SystemMessage(1200245);
        /// <summary>
        /// You are silenced.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_SILENCE_BEGIN = new SP_SystemMessage(1200246);
        /// <summary>
        /// You are no longer silenced.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_SILENCE_END = new SP_SystemMessage(1200247);
        /// <summary>
        /// You are snared in mid-air.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_OPEN_AERIAL_BEGIN = new SP_SystemMessage(1200248);
        /// <summary>
        /// You are released from the Aerial Snare.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_OPEN_AERIAL_END = new SP_SystemMessage(1200249);
        /// <summary>
        /// Your movement speed has decreased.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_SNARE_BEGIN = new SP_SystemMessage(1200250);
        /// <summary>
        /// You have normal movement speed.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_SNARE_END = new SP_SystemMessage(1200251);
        /// <summary>
        /// Your attack speed is decreased.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_SLOW_BEGIN = new SP_SystemMessage(1200252);
        /// <summary>
        /// You have normal attack speed.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_SLOW_END = new SP_SystemMessage(1200253);
        /// <summary>
        /// You are spinning from shock.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_SPIN_BEGIN = new SP_SystemMessage(1200254);
        /// <summary>
        /// You are no longer in shock.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_SPIN_END = new SP_SystemMessage(1200255);
        /// <summary>
        /// You fell down from shock.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_STUMBLE_BEGIN = new SP_SystemMessage(1200256);
        /// <summary>
        /// You are no longer in shock.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_STUMBLE_END = new SP_SystemMessage(1200257);
        /// <summary>
        /// You are stunned.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_STAGGER_BEGIN = new SP_SystemMessage(1200258);
        /// <summary>
        /// You are no longer stunned.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_STAGGER_END = new SP_SystemMessage(1200259);
        /// <summary>
        /// You are bound.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_BIND_BEGIN = new SP_SystemMessage(1200260);
        /// <summary>
        /// You are no longer bound.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_BIND_END = new SP_SystemMessage(1200261);
        /// <summary>
        /// You are being pulled.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_PULLED_BEGIN = new SP_SystemMessage(1200262);
        /// <summary>
        /// You are no longer being pulled.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_EFFECT_PULLED_END = new SP_SystemMessage(1200263);
        /// <summary>
        /// You can see again
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Blind_END_ME_TO_SELF = new SP_SystemMessage(1200289);
        /// <summary>
        /// You are no longer confused.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Confuse_END_ME_TO_SELF = new SP_SystemMessage(1200290);
        /// <summary>
        /// You are no longer diseased.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Disease_END_ME_TO_SELF = new SP_SystemMessage(1200291);
        /// <summary>
        /// You recovered from your fear.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Fear_END_ME_TO_SELF = new SP_SystemMessage(1200292);
        /// <summary>
        /// You are no longer paralyzed.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Paralyze_END_ME_TO_SELF = new SP_SystemMessage(1200293);
        /// <summary>
        /// You are no longer immobilized.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Root_END_ME_TO_SELF = new SP_SystemMessage(1200294);
        /// <summary>
        /// You are no longer silenced.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Silence_END_ME_TO_SELF = new SP_SystemMessage(1200295);
        /// <summary>
        /// You woke up.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Sleep_END_ME_TO_SELF = new SP_SystemMessage(1200296);
        /// <summary>
        /// You have stopped spinning.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Spin_END_ME_TO_SELF = new SP_SystemMessage(1200297);
        /// <summary>
        /// You are no longer staggering.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Stagger_END_ME_TO_SELF = new SP_SystemMessage(1200298);
        /// <summary>
        /// You are no longer shocked.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Stumble_END_ME_TO_SELF = new SP_SystemMessage(1200299);
        /// <summary>
        /// You are no longer stunned.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Stun_END_ME_TO_SELF = new SP_SystemMessage(1200300);
        /// <summary>
        /// You are no longer bound
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Bind_END_ME_TO_SELF = new SP_SystemMessage(1200316);
        /// <summary>
        /// You are no longer bleeding.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Bleed_END_ME_TO_SELF = new SP_SystemMessage(1200317);
        /// <summary>
        /// You are released from the cursed state.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Curse_END_ME_TO_SELF = new SP_SystemMessage(1200318);
        /// <summary>
        /// You are able to fly again.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_NoFly_END_ME_TO_SELF = new SP_SystemMessage(1200319);
        /// <summary>
        /// You are released from the Aerial Snare.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_OpenAerial_END_ME_TO_SELF = new SP_SystemMessage(1200320);
        /// <summary>
        /// You are no longer petrified.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Petrification_END_ME_TO_SELF = new SP_SystemMessage(1200321);
        /// <summary>
        /// You are no longer poisoned.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Poison_END_ME_TO_SELF = new SP_SystemMessage(1200322);
        /// <summary>
        /// Your attack speed is restored to normal.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Slow_END_ME_TO_SELF = new SP_SystemMessage(1200323);
        /// <summary>
        /// Your movement speed is restored to normal.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Snare_END_ME_TO_SELF = new SP_SystemMessage(1200324);
        /// <summary>
        /// You can see again
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Blind_END_A_TO_ME = new SP_SystemMessage(1200595);
        /// <summary>
        /// You are no longer confused.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Confuse_END_A_TO_ME = new SP_SystemMessage(1200596);
        /// <summary>
        /// You are no longer diseased.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Disease_END_A_TO_ME = new SP_SystemMessage(1200597);
        /// <summary>
        /// You recovered from your fear.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Fear_END_A_TO_ME = new SP_SystemMessage(1200598);
        /// <summary>
        /// You are no longer paralyzed.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Paralyze_END_A_TO_ME = new SP_SystemMessage(1200599);
        /// <summary>
        /// You are no longer immobilized.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Root_END_A_TO_ME = new SP_SystemMessage(1200600);
        /// <summary>
        /// You are no longer silenced.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Silence_END_A_TO_ME = new SP_SystemMessage(1200601);
        /// <summary>
        /// You woke up.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Sleep_END_A_TO_ME = new SP_SystemMessage(1200602);
        /// <summary>
        /// You have stopped spinning.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Spin_END_A_TO_ME = new SP_SystemMessage(1200603);
        /// <summary>
        /// You are no longer staggering.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Stagger_END_A_TO_ME = new SP_SystemMessage(1200604);
        /// <summary>
        /// You are no longer shocked.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Stumble_END_A_TO_ME = new SP_SystemMessage(1200605);
        /// <summary>
        /// You are no longer stunned.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Stun_END_A_TO_ME = new SP_SystemMessage(1200606);
        /// <summary>
        /// You are no longer bound
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Bind_END_A_TO_ME = new SP_SystemMessage(1200622);
        /// <summary>
        /// You are no longer bleeding.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Bleed_END_A_TO_ME = new SP_SystemMessage(1200623);
        /// <summary>
        /// You are released from the cursed state.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Curse_END_A_TO_ME = new SP_SystemMessage(1200624);
        /// <summary>
        /// You are able to fly again.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_NoFly_END_A_TO_ME = new SP_SystemMessage(1200625);
        /// <summary>
        /// You are released from the Aerial Snare.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_OpenAerial_END_A_TO_ME = new SP_SystemMessage(1200626);
        /// <summary>
        /// You are no longer petrified.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Petrification_END_A_TO_ME = new SP_SystemMessage(1200627);
        /// <summary>
        /// You are no longer poisoned.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Poison_END_A_TO_ME = new SP_SystemMessage(1200628);
        /// <summary>
        /// Your attack speed is restored to normal.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Slow_END_A_TO_ME = new SP_SystemMessage(1200629);
        /// <summary>
        /// Your movement speed is restored to normal.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Snare_END_A_TO_ME = new SP_SystemMessage(1200630);
        /// <summary>
        /// You can see again
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Blind_END_ME = new SP_SystemMessage(1201105);
        /// <summary>
        /// You are no longer confused.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Confuse_END_ME = new SP_SystemMessage(1201106);
        /// <summary>
        /// You are no longer diseased.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Disease_END_ME = new SP_SystemMessage(1201107);
        /// <summary>
        /// You recovered from your fear.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Fear_END_ME = new SP_SystemMessage(1201108);
        /// <summary>
        /// You are no longer paralyzed.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Paralyze_END_ME = new SP_SystemMessage(1201109);
        /// <summary>
        /// You are no longer immobilized.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Root_END_ME = new SP_SystemMessage(1201110);
        /// <summary>
        /// You are no longer silenced.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Silence_END_ME = new SP_SystemMessage(1201111);
        /// <summary>
        /// You woke up.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Sleep_END_ME = new SP_SystemMessage(1201112);
        /// <summary>
        /// You have stopped spinning.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Spin_END_ME = new SP_SystemMessage(1201113);
        /// <summary>
        /// You are no longer staggering.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Stagger_END_ME = new SP_SystemMessage(1201114);
        /// <summary>
        /// You are no longer shocked.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Stumble_END_ME = new SP_SystemMessage(1201115);
        /// <summary>
        /// You are no longer stunned.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Stun_END_ME = new SP_SystemMessage(1201116);
        /// <summary>
        /// You are no longer bound.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Bind_END_ME = new SP_SystemMessage(1201117);
        /// <summary>
        /// You are no longer bleeding.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Bleed_END_ME = new SP_SystemMessage(1201118);
        /// <summary>
        /// You recovered from the cursed state.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Curse_END_ME = new SP_SystemMessage(1201119);
        /// <summary>
        /// You are able to fly again.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_NoFly_END_ME = new SP_SystemMessage(1201120);
        /// <summary>
        /// You are released from the Aerial Snare.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_OpenAerial_END_ME = new SP_SystemMessage(1201121);
        /// <summary>
        /// You are no longer petrified.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Petrification_END_ME = new SP_SystemMessage(1201122);
        /// <summary>
        /// You are no longer poisoned.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Poison_END_ME = new SP_SystemMessage(1201123);
        /// <summary>
        /// Your attack speed is restored to normal.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Slow_END_ME = new SP_SystemMessage(1201124);
        /// <summary>
        /// Your movement speed is restored to normal.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUCC_Snare_END_ME = new SP_SystemMessage(1201125);
        /// <summary>
        /// The weapon has been changed.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CHANGE_WEAPON = new SP_SystemMessage(1300000);
        /// <summary>
        /// You can use it after registering it on the Quickbar.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_NEED_TO_REGIST_SHORTCUT = new SP_SystemMessage(1300001);
        /// <summary>
        /// You do not have much flight time left. Please land on a secure place.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_WARNING_FLY = new SP_SystemMessage(1300002);
        /// <summary>
        /// Warning! You do not have much flight time left.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_WARNING_FLY_Notice = new SP_SystemMessage(1300003);
        /// <summary>
        /// You suffered damage as you have submerged deep in the water. Please get
        /// out of the water.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_WARNING_Swim = new SP_SystemMessage(1300004);
        /// <summary>
        /// Warning! You suffered damage as you have submerged deep in the water.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_WARNING_Swim_Notice = new SP_SystemMessage(1300005);
        /// <summary>
        /// No target has been selected.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_NO_TARGET = new SP_SystemMessage(1300006);
        /// <summary>
        /// Invalid target. You can only use this on objects.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_INVALID_TARGET_OBJECT_ONLY = new SP_SystemMessage(1300007);
        /// <summary>
        /// Invalid target. You can only use this on NPCs.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_INVALID_TARGET_NPC_ONLY = new SP_SystemMessage(1300008);
        /// <summary>
        /// Invalid target. You can only use this only on other players.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_INVALID_TARGET_PC_ONLY = new SP_SystemMessage(1300009);
        /// <summary>
        /// Invalid target. You can only use this on spirits.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_INVALID_TARGET_PET_ONLY = new SP_SystemMessage(1300010);
        /// <summary>
        /// Invalid target. You can only use this on group members.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_INVALID_TARGET_PARTY_ONLY = new SP_SystemMessage(1300011);
        /// <summary>
        /// You can only use this on living targets.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_TARGET_IS_NOT_ALIVE = new SP_SystemMessage(1300012);
        /// <summary>
        /// Invalid target.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_TARGET_IS_NOT_VALID = new SP_SystemMessage(1300013);
        /// <summary>
        /// You do not have enough health to use that skill.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_NOT_ENOUGH_HP = new SP_SystemMessage(1300014);
        /// <summary>
        /// You do not have enough mana to use that skill.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_NOT_ENOUGH_MP = new SP_SystemMessage(1300015);
        /// <summary>
        /// You do not have enough DP to use that skill.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_NOT_ENOUGH_DP = new SP_SystemMessage(1300016);
        /// <summary>
        /// You cannot learn the design because your skill level is not high enough.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_NOT_ENOUGH_DP_LEVEL = new SP_SystemMessage(1300017);
        /// <summary>
        /// You need to equip another weapon to use that skill.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_NO_WEAPON = new SP_SystemMessage(1300019);
        /// <summary>
        /// You are not ready to use that skill.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_NOT_READY = new SP_SystemMessage(1300021);
        /// <summary>
        /// You are too far from the target to use that skill.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_TOO_FAR = new SP_SystemMessage(1300022);
        /// <summary>
        /// The skill was cancelled.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CANCELED = new SP_SystemMessage(1300023);
        /// <summary>
        /// You have failed to use the skill because the target disappeared.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_TARGET_LOST = new SP_SystemMessage(1300024);
        /// <summary>
        /// You are using too many skills simultaneously.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_TOO_MANY_COOLING = new SP_SystemMessage(1300025);
        /// <summary>
        /// You can use the skill only during combat.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CANT_CAST_NOT_IN_COMBAT_MODE = new SP_SystemMessage(1300027);
        /// <summary>
        /// That skill does not exist.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CANT_CAST_NO_SUCH_SKILL = new SP_SystemMessage(1300028);
        /// <summary>
        /// The skill has failed.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_FAILED = new SP_SystemMessage(1300029);
        /// <summary>
        /// You cannot use that because there is an obstacle in the way.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_OBSTACLE = new SP_SystemMessage(1300030);
        /// <summary>
        /// You do not have a proper target for that skill.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CANT_FIND_VALID_TARGET = new SP_SystemMessage(1300031);
        /// <summary>
        /// The target is too far away.
        /// </summary>
        public static readonly SP_SystemMessage STR_ATTACK_TOO_FAR_FROM_TARGET = new SP_SystemMessage(1300032);
        /// <summary>
        /// You cannot attack as there is an obstacle in the way.
        /// </summary>
        public static readonly SP_SystemMessage STR_ATTACK_OBSTACLE_EXIST = new SP_SystemMessage(1300033);
        /// <summary>
        /// You cannot attack.
        /// </summary>
        public static readonly SP_SystemMessage STR_ATTACK_CANT_FINT_VALID_TARGET = new SP_SystemMessage(1300034);
        /// <summary>
        /// A survey has arrived. Click the icon to open the survey window.
        /// </summary>
        public static readonly SP_SystemMessage STR_GMPOLL_GOT_POLL = new SP_SystemMessage(1300036);
        /// <summary>
        /// There is no remaining survey to take part in.
        /// </summary>
        public static readonly SP_SystemMessage STR_GMPOLL_NO_POLL_REMAINED = new SP_SystemMessage(1300037);
        /// <summary>
        /// You cannot remove the equipped item because the inventory is full.
        /// </summary>
        public static readonly SP_SystemMessage STR_UI_INVENTORY_FULL = new SP_SystemMessage(1300042);
        /// <summary>
        /// You left the group.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_SECEDE = new SP_SystemMessage(1300043);
        /// <summary>
        /// A dead person cannot be invited to a group.
        /// </summary>
        public static readonly SP_SystemMessage STR_UI_PARTY_DEAD = new SP_SystemMessage(1300044);
        /// <summary>
        /// You cannot check the information on characters of another race.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ASK_PCINFO_OTHER_RACE = new SP_SystemMessage(1300045);
        /// <summary>
        /// That person is not logged on.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ASK_PCINFO_LOGOFF = new SP_SystemMessage(1300046);
        /// <summary>
        /// That skill is not being used.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_TOGGLE_SKILL_ALREADY_TURNED_OFF = new SP_SystemMessage(1300052);
        /// <summary>
        /// That skill is not being used.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_MAINTAIN_SKILL_ALREADY_TURNED_OFF = new SP_SystemMessage(1300054);
        /// <summary>
        /// You have not learned the skill to equip this weapon.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_NO_WEAPON_MASTERY_SKILL = new SP_SystemMessage(1300060);
        /// <summary>
        /// You have not learned the skill to equip this armor.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_NO_ARMOR_MASTERY_SKILL = new SP_SystemMessage(1300061);
        /// <summary>
        /// You cannot cast spells while silenced.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CANT_CAST_MAGIC_SKILL_WHILE_SILENCED = new SP_SystemMessage(1300062);
        /// <summary>
        /// You cannot use physical skills while in a state of fear or restraint.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CANT_CAST_PHYSICAL_SKILL_IN_FEAR = new SP_SystemMessage(1300063);
        /// <summary>
        /// You cannot use the skill while in an Altered State.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CANT_CAST_IN_ABNORMAL_STATE = new SP_SystemMessage(1300064);
        /// <summary>
        /// Your actions are limited while in an Altered State.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_NOT_ACT_WHILE_IN_ABNORMAL_STATE = new SP_SystemMessage(1300065);
        /// <summary>
        /// You cannot attack while in an Altered State.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_NOT_ATTACK_WHILE_IN_ABNORMAL_STATE = new SP_SystemMessage(1300066);
        /// <summary>
        /// You cannot gather while in an Altered State.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_NOT_GATHER_WHILE_IN_ABNORMAL_STATE = new SP_SystemMessage(1300067);
        /// <summary>
        /// You cannot use the item while in an Altered State.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_NOT_USE_ITEM_WHILE_IN_ABNORMAL_STATE = new SP_SystemMessage(1300068);
        /// <summary>
        /// You cannot equip the item while in an Altered State.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_NOT_EQUIP_ITEM_WHILE_IN_ABNORMAL_STATE = new SP_SystemMessage(1300069);
        /// <summary>
        /// You already have a spirit following you.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUMMON_ALREADY_HAVE_A_FOLLOWER = new SP_SystemMessage(1300072);
        /// <summary>
        /// As the spirit is too far, your summon has been forcibly canceled.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUMMON_UNSUMMON_BY_TOO_DISTANCE = new SP_SystemMessage(1300073);
        /// <summary>
        /// You are too far from the spirit is to issue an order.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUMMON_CANT_ORDER_BY_TOO_DISTANCE = new SP_SystemMessage(1300074);
        /// <summary>
        /// You have not learned the Advanced Dual-Wielding skill.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_NO_WEAPON_DUEL_SKILL = new SP_SystemMessage(1300075);
        /// <summary>
        /// The target cannot be charmed.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_ENSLAVE_TARGET_CANT_BE_ENSLAVED = new SP_SystemMessage(1300076);
        /// <summary>
        /// You have failed to charm the target.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_ENSLAVE_FAILED_TO_ENSLAVE = new SP_SystemMessage(1300077);
        /// <summary>
        /// You have charmed the target.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_ENSLAVE_SUCCEDED_TO_ENSLAVE = new SP_SystemMessage(1300078);
        /// <summary>
        /// You have no dead pets.
        /// </summary>
        public static readonly SP_SystemMessage STR_ENSLAVE_RESURRECT_PET_DONT_HAVE_DEAD_STONE = new SP_SystemMessage(1300079);
        /// <summary>
        /// You do not have enough Kinah to resurrect the Charm Stone.
        /// </summary>
        public static readonly SP_SystemMessage STR_ENSLAVE_RESURRECT_PET_NOT_ENOUGH_MONEY = new SP_SystemMessage(1300080);
        /// <summary>
        /// You are too far from the NPC to resurrect it.
        /// </summary>
        public static readonly SP_SystemMessage STR_ENSLAVE_RESURRECT_PET_TOO_FAR_FROM_NPC = new SP_SystemMessage(1300081);
        /// <summary>
        /// You have resurrected the pet.
        /// </summary>
        public static readonly SP_SystemMessage STR_ENSLAVE_RESURRECT_PET_SUCCEEDED = new SP_SystemMessage(1300082);
        /// <summary>
        /// Please try again after you have closed other dialog boxes.
        /// </summary>
        public static readonly SP_SystemMessage STR_ENSLAVE_RESURRECT_PET_RETRY_WHEN_CLOSE_OTHER_QUESTION_WND = new SP_SystemMessage(1300083);
        /// <summary>
        /// You cannot transfer XP.
        /// </summary>
        public static readonly SP_SystemMessage STR_ENSLAVE_GIVE_EXP_TO_PET_DONT_HAVE_PET = new SP_SystemMessage(1300084);
        /// <summary>
        /// The amount of XP you have transferred to the spirit is not enough.
        /// </summary>
        public static readonly SP_SystemMessage STR_ENSLAVE_GIVE_EXP_TO_PET_NOT_ENOUGH_EXP = new SP_SystemMessage(1300085);
        /// <summary>
        /// There is no target.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUMMON_NO_TARGET = new SP_SystemMessage(1300087);
        /// <summary>
        /// Invalid target.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_SUMMON_IS_NOT_VALID = new SP_SystemMessage(1300088);
        /// <summary>
        /// You cannot use this on enemies.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_INVALID_TARGET_NOTENEMY_ONLY = new SP_SystemMessage(1300089);
        /// <summary>
        /// You can only use this on enemies.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_INVALID_TARGET_ENEMY_ONLY = new SP_SystemMessage(1300090);
        /// <summary>
        /// You are already fighting a duel with another opponent.
        /// </summary>
        public static readonly SP_SystemMessage STR_DUEL_YOU_ARE_IN_DUEL_ALREADY = new SP_SystemMessage(1300093);
        /// <summary>
        /// There is no one for you to challenge to a duel.
        /// </summary>
        public static readonly SP_SystemMessage STR_DUEL_NO_USER_TO_REQUEST = new SP_SystemMessage(1300096);
        /// <summary>
        /// You cannot find the user you have challenged to a duel.
        /// </summary>
        public static readonly SP_SystemMessage STR_DUEL_LOST_REQUEST_DUEL_PARTNER = new SP_SystemMessage(1300102);
        /// <summary>
        /// You are not ready to start a duel.
        /// </summary>
        public static readonly SP_SystemMessage STR_DUEL_NOT_READY_TO_START_DUEL = new SP_SystemMessage(1300103);
        /// <summary>
        /// You cannot use that on your target.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CANT_CAST_TO_CURRENT_TARGET = new SP_SystemMessage(1300105);
        /// <summary>
        /// You can use it only when you are in Counterattack mode.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CANT_CAST_IN_NONE_COUNTER_STATUS = new SP_SystemMessage(1300106);
        /// <summary>
        /// This skill can only be used as part of a Chain Skill.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CANT_CAST_IN_NONE_CHAINSKILL_STATUS = new SP_SystemMessage(1300107);
        /// <summary>
        /// You can only cast that on a group member who is using a Special Attack.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_CAST_ONLY_TO_MY_PARTY_CASTING_ULTRASKILL = new SP_SystemMessage(1300108);
        /// <summary>
        /// You interrupted the target's skill.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_TARGET_SKILL_CANCELED = new SP_SystemMessage(1300109);
        /// <summary>
        /// You must be equipped with a shield to use this skill.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_NEED_SHIELD = new SP_SystemMessage(1300110);
        /// <summary>
        /// You must be equipped with an Off-hand Weapon to use the skill.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_NEED_DUAL_WEAPON = new SP_SystemMessage(1300111);
        /// <summary>
        /// This skill can only be used from the rear of your opponent.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_USE_TO_TARGETS_BACK_ONLY = new SP_SystemMessage(1300112);
        /// <summary>
        /// You can use this skill only while flying.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_RESTRICTION_FLY_ONLY = new SP_SystemMessage(1300113);
        /// <summary>
        /// You cannot use a skill while you are flying.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_RESTRICTION_NO_FLY = new SP_SystemMessage(1300114);
        /// <summary>
        /// The attacker or the target is in a different area.
        /// </summary>
        public static readonly SP_SystemMessage STR_ATTACK_INVALID_POSITION = new SP_SystemMessage(1300115);
        /// <summary>
        /// Invalid target.
        /// </summary>
        public static readonly SP_SystemMessage STR_ATTACK_IMPROPER_TARGET = new SP_SystemMessage(1300116);
        /// <summary>
        /// You cannot equip the shield as you have not learned the Equip Shield
        /// skill.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_NO_SHIELD_MASTERY_SKILL = new SP_SystemMessage(1300117);
        /// <summary>
        /// You cannot attack in your current stance.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_NOT_ATTACK_WHILE_IN_CURRENT_STANCE = new SP_SystemMessage(1300118);
        /// <summary>
        /// You cannot gather in your current stance.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_NOT_GATHER_WHILE_IN_CURRENT_STANCE = new SP_SystemMessage(1300119);
        /// <summary>
        /// You cannot use that item in your current stance.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_NOT_USE_ITEM_WHILE_IN_CURRENT_STANCE = new SP_SystemMessage(1300120);
        /// <summary>
        /// You cannot change your equipment in your current stance.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_NOT_EQUIP_ITEM_WHILE_IN_CURRENT_STANCE = new SP_SystemMessage(1300121);
        /// <summary>
        /// You cannot craft in your current stance.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_NOT_COMBINE_WHILE_IN_CURRENT_STANCE = new SP_SystemMessage(1300122);
        /// <summary>
        /// You cannot use that skill in your current stance.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_NOT_CAST_IN_CURRENT_STANCE = new SP_SystemMessage(1300123);
        /// <summary>
        /// You cannot change mode in your current stance.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_NOT_CHANGE_MODE__WHILE_IN_CURRENT_STANCE = new SP_SystemMessage(1300124);
        /// <summary>
        /// You are too close to the target to use that skill.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_TOO_CLOSE = new SP_SystemMessage(1300125);
        /// <summary>
        /// You cannot use the magic passage while flying.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_NOT_USE_GROUPGATE_WHEN_FLYING = new SP_SystemMessage(1300126);
        /// <summary>
        /// You can only use that when you have a spirit.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CANT_USE_THIS_SKILL_WITHOUT_A_PET = new SP_SystemMessage(1300127);
        /// <summary>
        /// You can only use it when your spirit is in attack mode.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CANT_USE_THIS_SKILL_WHEN_PET_IS_NOT_ATTACK_MODE = new SP_SystemMessage(1300128);
        /// <summary>
        /// You use the skill on yourself instead of the currently selected target.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_AUTO_CHANGE_TARGET_TO_MY = new SP_SystemMessage(1300129);
        /// <summary>
        /// Your spirit has no skill.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CANT_USE_THIS_SKILL_TO_A_PET_THAT_HAS_NO_ULTRASKILL = new SP_SystemMessage(1300130);
        /// <summary>
        /// You cannot use this skill during combat.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CANT_CAST_IN_COMBAT_STATE = new SP_SystemMessage(1300131);
        /// <summary>
        /// You cannot learn this skill.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILLLEARNBOOK_CANT_USE_NO_SKILL = new SP_SystemMessage(1300141);
        /// <summary>
        /// You have already learned this skill.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILLLEARNBOOK_CANT_USE_ALREADY_HAS_SKILL = new SP_SystemMessage(1300142);
        /// <summary>
        /// You cannot use that item here.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_NOT_USE_ITEM_IN_CURRENT_POSITION = new SP_SystemMessage(1300143);
        /// <summary>
        /// You cannot craft here.
        /// </summary>
        public static readonly SP_SystemMessage STR_COMBINE_CAN_NOT_COMBINE_IN_CURRENT_POSITION = new SP_SystemMessage(1300144);
        /// <summary>
        /// You cannot gather here.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_NOT_GATHER_IN_CURRENT_POSTION = new SP_SystemMessage(1300145);
        /// <summary>
        /// You cannot use the skill here.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CANT_CAST_IN_CURRENT_POSTION = new SP_SystemMessage(1300146);
        /// <summary>
        /// You cannot take off in your current stance.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_NOT_TAKE_OFF__WHILE_IN_CURRENT_STANCE = new SP_SystemMessage(1300147);
        /// <summary>
        /// You cannot use this skill while transformed.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_NOT_CAST_IN_SHAPECHANGE = new SP_SystemMessage(1300149);
        /// <summary>
        /// You have no right to use the selected Magic Passage.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_NOT_USE_GROUPGATE_NO_RIGHT = new SP_SystemMessage(1300150);
        /// <summary>
        /// This skill can only be used in the Abyss.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_NOT_CAST_IN_NOT_ABYSS_WORLD = new SP_SystemMessage(1300151);
        /// <summary>
        /// You cannot invite any more group members.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_CANT_ADD_NEW_MEMBER = new SP_SystemMessage(1300152);
        /// <summary>
        /// Only the group leader can transfer authority to another person.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_ONLY_LEADER_CAN_CHANGE_LEADER = new SP_SystemMessage(1300153);
        /// <summary>
        /// You have become the new group leader.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_YOU_BECOME_NEW_LEADER = new SP_SystemMessage(1300155);
        /// <summary>
        /// Only the group leader can change the item distribution method.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_ONLY_LEADER_CAN_CHANGE_LOOTING = new SP_SystemMessage(1300156);
        /// <summary>
        /// The item distribution method of the group has been changed to Manual.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_LOOTING_CHANGED_TO_MANUAL = new SP_SystemMessage(1300157);
        /// <summary>
        /// The item distribution method of the group has been changed to Auto.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_LOOTING_CHANGED_TO_AUTO = new SP_SystemMessage(1300158);
        /// <summary>
        /// The user you invited to the group is currently offline.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_NO_USER_TO_INVITE = new SP_SystemMessage(1300159);
        /// <summary>
        /// Only group leader can invite.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_ONLY_LEADER_CAN_INVITE = new SP_SystemMessage(1300160);
        /// <summary>
        /// You cannot invite yourself to a group.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_CAN_NOT_INVITE_SELF = new SP_SystemMessage(1300162);
        /// <summary>
        /// You cannot issue an invitation while you are dead.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_CANT_INVITE_WHEN_DEAD = new SP_SystemMessage(1300163);
        /// <summary>
        /// The selected group member is currently offline.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_OFFLINE_MEMBER = new SP_SystemMessage(1300164);
        /// <summary>
        /// Only the group leader can kick a member out.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_ONLY_LEADER_CAN_BANISH = new SP_SystemMessage(1300165);
        /// <summary>
        /// You have been kicked out of the group.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_YOU_ARE_BANISHED = new SP_SystemMessage(1300166);
        /// <summary>
        /// The group has been disbanded.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_IS_DISPERSED = new SP_SystemMessage(1300167);
        /// <summary>
        /// You are not in any group.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_YOU_ARE_NOT_PARTY_MEMBER = new SP_SystemMessage(1300171);
        /// <summary>
        /// You are not a group member.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_NOT_PARTY_MEMBER = new SP_SystemMessage(1300172);
        /// <summary>
        /// The rare item distribution method of the group has been changed to
        /// Free-for-All.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_RARE_LOOTING_CHANGED_TO_MANUAL = new SP_SystemMessage(1300178);
        /// <summary>
        /// The rare item distribution method of the group has been changed to Auto.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_RARE_LOOTING_CHANGED_TO_AUTO = new SP_SystemMessage(1300179);
        /// <summary>
        /// The rare item distribution method of the group has been changed to Dice
        /// Roll.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_RARE_LOOTING_CHANGED_TO_DICE = new SP_SystemMessage(1300180);
        /// <summary>
        /// A group member cannot be kicked out before the completion of loot
        /// distribution.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_CANNOT_BANISH_ITEMPOOL_NOT_EMPTY = new SP_SystemMessage(1300181);
        /// <summary>
        /// You can roll the dice once more if the rolled number is less than 100.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_ITEM_DICE_AGAIN = new SP_SystemMessage(1300183);
        /// <summary>
        /// The item distribution method of the group has been changed to
        /// Free-for-All.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_LOOTING_CHANGED_TO_FREEFORALL = new SP_SystemMessage(1300184);
        /// <summary>
        /// The item distribution method of the group has been changed to
        /// Round-robin.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_LOOTING_CHANGED_TO_ROUNDROBIN = new SP_SystemMessage(1300185);
        /// <summary>
        /// The item distribution method of the group has been changed to Group
        /// Leader.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_LOOTING_CHANGED_TO_LEADERONLY = new SP_SystemMessage(1300186);
        /// <summary>
        /// You cannot invite members of other race.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_CANT_INVITE_OTHER_RACE = new SP_SystemMessage(1300188);
        /// <summary>
        /// You cannot invite any more as the alliance is full.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_ALLIANCE_CANT_ADD_NEW_MEMBER = new SP_SystemMessage(1300196);
        /// <summary>
        /// Only the group leader can leave the alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_ALLIANCE_ONLY_PARTY_LEADER_CAN_LEAVE_ALLIANCE = new SP_SystemMessage(1300197);
        /// <summary>
        /// Your group is not part of an alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_ALLIANCE_YOUR_PARTY_IS_NOT_ALLIANCE_MEMBER = new SP_SystemMessage(1300198);
        /// <summary>
        /// Your group has left the alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_ALLIANCE_MY_PARTY_LEAVE_ALLIANCE = new SP_SystemMessage(1300200);
        /// <summary>
        /// The alliance has been disbanded.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_ALLIANCE_DISPERSED = new SP_SystemMessage(1300201);
        /// <summary>
        /// The item distribution method of the alliance has been changed to
        /// Free-for-All.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_ALLIANCE_LOOTING_CHANGED_TO_FREE = new SP_SystemMessage(1300206);
        /// <summary>
        /// The item distribution method of the alliance has been changed to Auto.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_ALLIANCE_LOOTING_CHANGED_TO_RANDOM = new SP_SystemMessage(1300207);
        /// <summary>
        /// Your request to change the item distribution method is being processed.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_ALLIANCE_CHANGE_LOOT_PROCESSING_YOUR_REQUEST = new SP_SystemMessage(1300209);
        /// <summary>
        /// You asked the alliance Captain to change the item distribution method.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_ALLIANCE_CHANGE_LOOT_ASK_SUBMITTED = new SP_SystemMessage(1300212);
        /// <summary>
        /// The request cannot be processed, as there are already too many requests
        /// pending approval by the alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_ALLIANCE_TOO_MANY_VOTE = new SP_SystemMessage(1300220);
        /// <summary>
        /// You are not a member of an alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_YOU_ARE_NOT_PARTY_ALLIANCE_MEMBER = new SP_SystemMessage(1300221);
        /// <summary>
        /// Only the alliance captain can change the item distribution method.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_ALLIANCE_ONLY_LEADER_CAN_CHANGE_LOOTING = new SP_SystemMessage(1300223);
        /// <summary>
        /// The item distribution method of the alliance has been changed to
        /// Free-for-All.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_ALLIANCE_LOOTING_CHANGED_TO_FREEFORALL = new SP_SystemMessage(1300224);
        /// <summary>
        /// The item distribution method of the alliance has been changed to
        /// Round-robin.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_ALLIANCE_LOOTING_CHANGED_TO_ROUNDROBIN = new SP_SystemMessage(1300225);
        /// <summary>
        /// The item distribution method of the alliance has been changed to Captain.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_ALLIANCE_LOOTING_CHANGED_TO_LEADERONLY = new SP_SystemMessage(1300226);
        /// <summary>
        /// You cannot invite the selected player as he or she is too busy.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_INVITE_OTHER_IS_BUSY = new SP_SystemMessage(1300227);
        /// <summary>
        /// That name is invalid. Please try another.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CREATE_INVALID_GUILD_NAME = new SP_SystemMessage(1300228);
        /// <summary>
        /// You are too far from the NPC to create a Legion.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CREATE_TOO_FAR_FROM_CREATOR_NPC = new SP_SystemMessage(1300229);
        /// <summary>
        /// Please try again after you have closed other dialog boxes.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CREATE_RETRY_WHEN_CLOSE_OTHER_QUESTION_WND = new SP_SystemMessage(1300230);
        /// <summary>
        /// You do not have enough Kinah to create a Legion.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CREATE_NOT_ENOUGH_MONEY = new SP_SystemMessage(1300231);
        /// <summary>
        /// You cannot create a Legion as you are already a member of another Legion.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CREATE_ALREADY_BELONGS_TO_GUILD = new SP_SystemMessage(1300232);
        /// <summary>
        /// That name is invalid. Please try another..
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CREATE_SAME_GUILD_EXIST = new SP_SystemMessage(1300233);
        /// <summary>
        /// You cannot create a new Legion as the grace period between creating
        /// Legions has not expired.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CREATE_LAST_DAY_CHECK = new SP_SystemMessage(1300234);
        /// <summary>
        /// You cannot leave your Legion during a war.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_LEAVE_CANT_LEAVE_WHILE_WAR = new SP_SystemMessage(1300236);
        /// <summary>
        /// You cannot leave your Legion while using the Legion Warehouse.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_LEAVE_CANT_LEAVE_GUILD_WHILE_USING_WAREHOUSE = new SP_SystemMessage(1300237);
        /// <summary>
        /// You cannot leave your Legion unless you transfer Brigade General
        /// authority to someone else.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_LEAVE_MASTER_CANT_LEAVE_BEFORE_CHANGE_MASTER = new SP_SystemMessage(1300238);
        /// <summary>
        /// You are not a member of a Legion.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_LEAVE_I_AM_NOT_BELONG_TO_GUILD = new SP_SystemMessage(1300239);
        /// <summary>
        /// You are not a member of a Legion.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_BANISH_I_AM_NOT_BELONG_TO_GUILD = new SP_SystemMessage(1300242);
        /// <summary>
        /// You cannot kick yourself out from a Legion.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_BANISH_CANT_BANISH_SELF = new SP_SystemMessage(1300243);
        /// <summary>
        /// You do not have the authority to kick out a Legion member.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_BANISH_DONT_HAVE_RIGHT_TO_BANISH = new SP_SystemMessage(1300244);
        /// <summary>
        /// You cannot kick a Legion member out during a war.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_BANISH_CANT_BAN_MEMBER_WHILE_WAR = new SP_SystemMessage(1300245);
        /// <summary>
        /// You cannot kick out the Legion Brigade General.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_BANISH_CAN_BANISH_MASTER = new SP_SystemMessage(1300249);
        /// <summary>
        /// You cannot issue a Legion invitation while you are dead.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_INVITE_CANT_INVITE_WHEN_DEAD = new SP_SystemMessage(1300250);
        /// <summary>
        /// You are not a member of a Legion.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_INVITE_I_AM_NOT_BELONG_TO_GUILD = new SP_SystemMessage(1300251);
        /// <summary>
        /// You have no authority to invite others to the Legion.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_INVITE_DONT_HAVE_RIGHT_TO_INVITE = new SP_SystemMessage(1300252);
        /// <summary>
        /// There is no user to invite to your Legion.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_INVITE_NO_USER_TO_INVITE = new SP_SystemMessage(1300253);
        /// <summary>
        /// You cannot invite yourself to a Legion.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_INVITE_CAN_NOT_INVITE_SELF = new SP_SystemMessage(1300254);
        /// <summary>
        /// There is no room in the Legion for more members.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_INVITE_CAN_NOT_ADD_MEMBER_ANY_MORE = new SP_SystemMessage(1300257);
        /// <summary>
        /// You are not a member of a Legion.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CHANGE_MEMBER_RANK_I_AM_NOT_BELONG_TO_GUILD = new SP_SystemMessage(1300261);
        /// <summary>
        /// You cannot change the ranks of Legion members because you are not the
        /// Legion Brigade General.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CHANGE_MEMBER_RANK_DONT_HAVE_RIGHT = new SP_SystemMessage(1300262);
        /// <summary>
        /// The Legion Brigade General cannot change its own rank.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CHANGE_MEMBER_RANK_ERROR_SELF = new SP_SystemMessage(1300263);
        /// <summary>
        /// There is no one to change rank.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CHANGE_MEMBER_RANK_NO_USER = new SP_SystemMessage(1300264);
        /// <summary>
        /// You do not have the authority to change the Legion Brigade General.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CHANGE_MASTER_DONT_HAVE_RIGHT = new SP_SystemMessage(1300269);
        /// <summary>
        /// You cannot transfer your Brigade General authority to an offline user.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CHANGE_MASTER_NO_SUCH_USER = new SP_SystemMessage(1300270);
        /// <summary>
        /// You are already the Legion Brigade General.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CHANGE_MASTER_ERROR_SELF = new SP_SystemMessage(1300271);
        /// <summary>
        /// You cannot join the alliance because you are not the Legion Brigade
        /// General.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_JOIN_CLAN_DONT_HAVE_RIGHT = new SP_SystemMessage(1300274);
        /// <summary>
        /// You cannot leave the alliance because you are not the Legion Brigade
        /// General.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_LEAVE_CLAN_DONT_HAVE_RIGHT = new SP_SystemMessage(1300275);
        /// <summary>
        /// You do not have the authority to modify the Legion Announcement.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_WRITE_NOTICE_DONT_HAVE_RIGHT = new SP_SystemMessage(1300276);
        /// <summary>
        /// The Legion Announcement has been modified.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_WRITE_NOTICE_DONE = new SP_SystemMessage(1300277);
        /// <summary>
        /// You must be a Legion member to use the Legion warehouse.
        /// </summary>
        public static readonly SP_SystemMessage STR_NO_GUILD_TO_DEPOSIT = new SP_SystemMessage(1300278);
        /// <summary>
        /// You cannot use the Legion warehouse.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANT_USE_GUILD_STORAGE = new SP_SystemMessage(1300279);
        /// <summary>
        /// Another Legion member is using the warehouse. Please try again later.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_WAREHOUSE_IN_USE = new SP_SystemMessage(1300280);
        /// <summary>
        /// You are not a member of a Legion.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_WRITE_INTRO_NOT_BELONG_TO_GUILD = new SP_SystemMessage(1300281);
        /// <summary>
        /// Your Character Information has been modified.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_WRITE_INTRO_DONE = new SP_SystemMessage(1300282);
        /// <summary>
        /// You have no authority to change the Legion authority settings.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CHANGE_RIGHT_DONT_HAVE_RIGHT = new SP_SystemMessage(1300283);
        /// <summary>
        /// The Legion authority has been modified.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CHANGE_RIGHT_DONE = new SP_SystemMessage(1300284);
        /// <summary>
        /// You do not have enough Kinah for cancellation.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CREATE_NOT_ENOUGH_MONEY_1 = new SP_SystemMessage(1300286);
        /// <summary>
        /// There is no room in the Legion for more members.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_INVITE_CAN_NOT_JOIN_TO_GUILD_BY_SIZE_LIMIT = new SP_SystemMessage(1300287);
        /// <summary>
        /// You cannot join the Legion.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_INVITE_CAN_NOT_JOIN_TO_GUILD = new SP_SystemMessage(1300288);
        /// <summary>
        /// You cannot join the Legion as the player who invited you is dead.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_INVITE_CAN_NOT_JOIN_TO_GUILD_INVITOR_IS_DEAD = new SP_SystemMessage(1300289);
        /// <summary>
        /// Currently, the selected player cannot be invited to join your Legion.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_INVITE_CANT_INVITE_WHEN_HE_IS_QUESTION_ASKED = new SP_SystemMessage(1300290);
        /// <summary>
        /// The target is not valid. Please select a player.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_INVITE_INCORRECT_TARGET = new SP_SystemMessage(1300291);
        /// <summary>
        /// This authority cannot be granted to the rank.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CHANGE_RIGHT_CANT_GIVE_RIGHT = new SP_SystemMessage(1300292);
        /// <summary>
        /// You are not a member of a Legion.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_I_AM_NOT_BELONG_TO_GUILD = new SP_SystemMessage(1300293);
        /// <summary>
        /// You are not a member of a Legion.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_DISPERSE_STAYMODE_CANCEL_I_AM_NOT_BELONG_TO_GUILD = new SP_SystemMessage(1300294);
        /// <summary>
        /// Please try again after you have closed other dialog boxes.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_DISPERSE_STAYMODE_CANCEL_RETRY_WHEN_CLOSE_OTHER_QUESTION_WND = new SP_SystemMessage(1300295);
        /// <summary>
        /// You are too far from the NPC to cancel the Legion disbanding.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_DISPERSE_STAYMODE_CANCEL_TOO_FAR_FROM_NPC = new SP_SystemMessage(1300296);
        /// <summary>
        /// You cannot disband the Legion during a war.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_DISPERSE_CANT_DISPERSE_WHILE_WAR = new SP_SystemMessage(1300297);
        /// <summary>
        /// You cannot disband your Legion while you are using the Legion warehouse.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_DISPERSE_CANT_DISPERSE_GUILD_WHILE_USING_WAREHOUSE = new SP_SystemMessage(1300298);
        /// <summary>
        /// You cannot disband a Legion that has a fortress or hideout.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_DISPERSE_CANT_DISPERSE_GULILD_HAVING_HOUSE = new SP_SystemMessage(1300299);
        /// <summary>
        /// You have no authority to disband the Legion.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_DISPERSE_ONLY_MASTER_CAN_DISPERSE = new SP_SystemMessage(1300300);
        /// <summary>
        /// You are not a member of a Legion.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_DISPERSE_I_AM_NOT_BELONG_TO_GUILD = new SP_SystemMessage(1300301);
        /// <summary>
        /// You have already requested to disband the Legion.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_DISPERSE_ALREADY_REQUESTED = new SP_SystemMessage(1300304);
        /// <summary>
        /// You are too far from the NPC to disband the Legion.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_DISPERSE_TOO_FAR_FROM_NPC = new SP_SystemMessage(1300305);
        /// <summary>
        /// You cannot delete a character that joined a Legion. Please try again
        /// after it has left the Legion or the Legion is disbanded.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_DISPERSE_STAYMODE_CANCEL_1 = new SP_SystemMessage(1300306);
        /// <summary>
        /// The Legion disbanding mode has been cancelled.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_DISPERSE_CANCEL = new SP_SystemMessage(1300307);
        /// <summary>
        /// Only the Legion Brigade General can cancel the disbanding mode.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_DISPERSE_STAYMODE_CANCEL_ONLY_MASTER_CAN_CANCEL = new SP_SystemMessage(1300309);
        /// <summary>
        /// The Legion is not waiting to be disbanded.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_DISPERSE_STAYMODE_CANCEL_YOUR_GUILD_IS_NOT_DISPERS_REQUESTED = new SP_SystemMessage(1300310);
        /// <summary>
        /// You cannot invite members of other race.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_INVITE_CAN_NOT_INVITE_OTHER_RACE = new SP_SystemMessage(1300311);
        /// <summary>
        /// You are not a member of a Legion.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CHANGE_MEMBER_NICKNAME_I_AM_NOT_BELONG_TO_GUILD = new SP_SystemMessage(1300312);
        /// <summary>
        /// You have no authority to bestow a title.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CHANGE_MEMBER_NICKNAME_DONT_HAVE_RIGHT_TO_CHANGE_NICKNAME = new SP_SystemMessage(1300313);
        /// <summary>
        /// Only the Legion Brigade General can request to raise the level.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CHANGE_LEVEL_DONT_HAVE_RIGHT = new SP_SystemMessage(1300315);
        /// <summary>
        /// The Legion is already at the highest level.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CHANGE_LEVEL_CANT_LEVEL_UP = new SP_SystemMessage(1300316);
        /// <summary>
        /// You do not have enough Contribution Points.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CHANGE_LEVEL_NOT_ENOUGH_POINT = new SP_SystemMessage(1300317);
        /// <summary>
        /// Your Legion does not have enough members.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CHANGE_LEVEL_NOT_ENOUGH_MEMBER = new SP_SystemMessage(1300318);
        /// <summary>
        /// You do not have enough Kinah.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CHANGE_LEVEL_NOT_ENOUGH_MONEY = new SP_SystemMessage(1300319);
        /// <summary>
        /// Please try again after you have closed other input boxes.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CHANGE_LEVEL_RETRY_WHEN_CLOSE_OTHER_QUESTION_WND = new SP_SystemMessage(1300321);
        /// <summary>
        /// You do not have the authority to use the Legion warehouse.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_WAREHOUSE_NO_RIGHT = new SP_SystemMessage(1300322);
        /// <summary>
        /// The Legion warehouse is now loading. Please try again later.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_WAREHOUSE_IN_LOADING = new SP_SystemMessage(1300323);
        /// <summary>
        /// Your Legion does not have enough funds.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_WAREHOUSE_NOT_ENOUGH_FUND = new SP_SystemMessage(1300324);
        /// <summary>
        /// The target is busy and cannot be invited at the moment.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_INVITE_OTHER_IS_BUSY = new SP_SystemMessage(1300325);
        /// <summary>
        /// You are too far from the NPC to raise the Legion level.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CHANGE_LEVEL_TOO_FAR_FROM_NPC = new SP_SystemMessage(1300326);
        /// <summary>
        /// You are already a member of a Legion.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_INVITE_YOU_ARE_ALREADY_BELONGS_TO_GUILD = new SP_SystemMessage(1300327);
        /// <summary>
        /// You cannot join another Legion while waiting for your Legion to be
        /// created.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_INVITE_YOU_ARE_WAITING_FOR_GUILD_CREATE = new SP_SystemMessage(1300328);
        /// <summary>
        /// The Legion you were to join no longer exists.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_INVITE_CAN_NOT_JOIN_NOT_EXISTS = new SP_SystemMessage(1300329);
        /// <summary>
        /// You cannot request the selected player to become the Legion Brigade
        /// General.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CHANGE_MASTER_SENT_CANT_OFFER_WHEN_HE_IS_QUESTION_ASKED = new SP_SystemMessage(1300331);
        /// <summary>
        /// You cannot use the Legion warehouse during the disbandment waiting
        /// period.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_WAREHOUSE_CANT_USE_WHILE_DISPERSE = new SP_SystemMessage(1300333);
        /// <summary>
        /// Limited edition items are all sold out.
        /// </summary>
        public static readonly SP_SystemMessage STR_BUY_SELL_ITEM_SOLD_OUT = new SP_SystemMessage(1300334);
        /// <summary>
        /// You cannot buy this item.
        /// </summary>
        public static readonly SP_SystemMessage STR_BUY_SELL_USER_BUY_FAILED = new SP_SystemMessage(1300335);
        /// <summary>
        /// You are too away to trade.
        /// </summary>
        public static readonly SP_SystemMessage STR_BUY_SELL_TOO_FAR_TO_TRADE = new SP_SystemMessage(1300338);
        /// <summary>
        /// You do not have enough Kinah to buy the item.
        /// </summary>
        public static readonly SP_SystemMessage STR_BUY_SELL_NOT_ENOUGH_MONEY_TO_BUY_ITEM = new SP_SystemMessage(1300339);
        /// <summary>
        /// You have bought the item.
        /// </summary>
        public static readonly SP_SystemMessage STR_BUY_SELL_USER_BOUGHT_ITEMS = new SP_SystemMessage(1300340);
        /// <summary>
        /// Sales complete.
        /// </summary>
        public static readonly SP_SystemMessage STR_BUY_SELL_USER_SELL_ITEMS = new SP_SystemMessage(1300341);
        /// <summary>
        /// You cannot sell equipped items.
        /// </summary>
        public static readonly SP_SystemMessage STR_BUY_SELL_CAN_NOT_SELL_EQUIPED_ITEM = new SP_SystemMessage(1300342);
        /// <summary>
        /// The price of the item has changed. Please try buying it again after you
        /// have checked the changed price.
        /// </summary>
        public static readonly SP_SystemMessage STR_BUY_SELL_PRICE_CHANGED_RETRY_PLEASE = new SP_SystemMessage(1300343);
        /// <summary>
        /// You cannot register any more items.
        /// </summary>
        public static readonly SP_SystemMessage STR_BUY_SELL_FULL_BASKET = new SP_SystemMessage(1300345);
        /// <summary>
        /// You are too far to have a conversation.
        /// </summary>
        public static readonly SP_SystemMessage STR_DIALOG_TOO_FAR_TO_TALK = new SP_SystemMessage(1300346);
        /// <summary>
        /// You are already trading with someone else.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXCHANGE_YOU_ARE_ALREADY_EXCHANGING = new SP_SystemMessage(1300347);
        /// <summary>
        /// You cannot trade while you are invisible.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXCHANGE_CANT_EXCHANGE_WHILE_INVISIBLE = new SP_SystemMessage(1300348);
        /// <summary>
        /// You cannot trade with an invisible player.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXCHANGE_CANT_EXCHANGE_WITH_INVISIBLE_USER = new SP_SystemMessage(1300349);
        /// <summary>
        /// You cannot trade as you are overburdened with items.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXCHANGE_TOO_HEAVY_TO_TRADE = new SP_SystemMessage(1300350);
        /// <summary>
        /// You have no one to trade with.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXCHANGE_NO_ONE_TO_EXCHANGE = new SP_SystemMessage(1300351);
        /// <summary>
        /// You are too far from the target to trade.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXCHANGE_TOO_FAR_TO_EXCHANGE = new SP_SystemMessage(1300352);
        /// <summary>
        /// The target is already trading with someone else.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXCHANGE_PARTNER_IS_EXCHANGING_WITH_OTHER = new SP_SystemMessage(1300355);
        /// <summary>
        /// You cannot trade with the target as the target is carrying too many
        /// items.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTNER_TOO_HEAVY_TO_EXCHANGE = new SP_SystemMessage(1300357);
        /// <summary>
        /// You cannot trade with the target as you are carrying too many items.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXCHANGE_CANT_EXCHANGE_HEAVY_TO_ADD_EXCHANGE_ITEM = new SP_SystemMessage(1300359);
        /// <summary>
        /// The trade is complete.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXCHANGE_COMPLETE = new SP_SystemMessage(1300361);
        /// <summary>
        /// The other player has pressed the Lock List button.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXCHANGE_OTHER_PRESSED_CHECK = new SP_SystemMessage(1300362);
        /// <summary>
        /// The other player has pressed the Final Confirmation button.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXCHANGE_OTHER_PRESSED_OK = new SP_SystemMessage(1300363);
        /// <summary>
        /// The trade has been cancelled.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXCHANGE_CANCELED = new SP_SystemMessage(1300364);
        /// <summary>
        /// You cannot sell equipped items.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXCHANGE_CANT_SELL_EQUIPPED_ITEM = new SP_SystemMessage(1300365);
        /// <summary>
        /// You cannot trade any more as your inventory is full.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXCHANGE_FULL_INVENTORY = new SP_SystemMessage(1300366);
        /// <summary>
        /// You cannot register any more items.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXCHANGE_FULL_BASKET = new SP_SystemMessage(1300367);
        /// <summary>
        /// This item cannot be registered.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXCHANGE_CAN_NOT_REGISTER_ITEM = new SP_SystemMessage(1300368);
        /// <summary>
        /// This is not a tradable item.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXCHANGE_ITEM_CAN_NOT_BE_EXCHANGED = new SP_SystemMessage(1300369);
        /// <summary>
        /// Your Class cannot use the selected item.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_ITEM_INVALID_CLASS = new SP_SystemMessage(1300371);
        /// <summary>
        /// Your race cannot use this item.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_ITEM_INVALID_RACE = new SP_SystemMessage(1300373);
        /// <summary>
        /// Your nationality prevents you from using this item.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_ITEM_INVALID_NATION = new SP_SystemMessage(1300374);
        /// <summary>
        /// This item cannot be used by your gender.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_ITEM_INVALID_GENDER = new SP_SystemMessage(1300375);
        /// <summary>
        /// You are too overburdened to pick up any more items.
        /// </summary>
        public static readonly SP_SystemMessage STR_TOO_HEAVY = new SP_SystemMessage(1300376);
        /// <summary>
        /// Another player has the first chance to pick up this item.
        /// </summary>
        public static readonly SP_SystemMessage STR_PICKUP_ITEM_FAILED_NOT_MY_ITEM = new SP_SystemMessage(1300377);
        /// <summary>
        /// You are too far away to pick up the item.
        /// </summary>
        public static readonly SP_SystemMessage STR_PICKUP_ITEM_FAILED_TOO_FAR = new SP_SystemMessage(1300378);
        /// <summary>
        /// You cannot put down any more items at this place.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANT_DROP_THE_LOC = new SP_SystemMessage(1300379);
        /// <summary>
        /// You cannot discard equipped items.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANT_DROP_WORN = new SP_SystemMessage(1300380);
        /// <summary>
        /// You cannot give equipped items.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANT_GIVE_WORN = new SP_SystemMessage(1300383);
        /// <summary>
        /// You are too overburdened to fight.
        /// </summary>
        public static readonly SP_SystemMessage STR_TOO_HEAVY_TO_ATTACK = new SP_SystemMessage(1300384);
        /// <summary>
        /// You do not have enough Kinah.
        /// </summary>
        public static readonly SP_SystemMessage STR_NOT_ENOUGH_MONEY = new SP_SystemMessage(1300388);
        /// <summary>
        /// That item is limited to one per person, and you already have one in your
        /// inventory.
        /// </summary>
        public static readonly SP_SystemMessage STR_CAN_NOT_BUY_LORE_ITEM = new SP_SystemMessage(1300392);
        /// <summary>
        /// You cannot attack because you have no arrow.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANT_ATTACK_NO_ARROW = new SP_SystemMessage(1300397);
        /// <summary>
        /// You must board the robot to use this skill.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_NO_ROBOT = new SP_SystemMessage(1301067);
        /// <summary>
        /// You do not have a weapon to modify the appearance of.
        /// </summary>
        public static readonly SP_SystemMessage STR_ERROR_CHANGE_WEAPON_SKIN__THERE_IS_NO_WEAPON = new SP_SystemMessage(1300398);
        /// <summary>
        /// You cannot modify the appearance of the selected item as it is not a
        /// weapon.
        /// </summary>
        public static readonly SP_SystemMessage STR_ERROR_CHANGE_WEAPON_SKIN__SELECTED_ITEM_IS_NOT_WEAPON = new SP_SystemMessage(1300399);
        /// <summary>
        /// You can only modify the appearance of the weapon to another of the same
        /// type.
        /// </summary>
        public static readonly SP_SystemMessage STR_ERROR_CHANGE_WEAPON_SKIN__DIFFERENT_WEAPON_TYPE = new SP_SystemMessage(1300400);
        /// <summary>
        /// You need help from a Stigma Master to equip the Stigma Stone.
        /// </summary>
        public static readonly SP_SystemMessage STR_STIGMA_TO_EQUIP_STONE_TALK_WITH_STIGMA_NPC = new SP_SystemMessage(1300404);
        /// <summary>
        /// You need help from a Stigma Master to remove the Stigma Stone.
        /// </summary>
        public static readonly SP_SystemMessage STR_STIGMA_TO_UNEQUIP_STONE_TALK_WITH_STIGMA_NPC = new SP_SystemMessage(1300405);
        /// <summary>
        /// There is no Stigma slot available.
        /// </summary>
        public static readonly SP_SystemMessage STR_STIGMA_SLOT_IS_NOT_OPENED = new SP_SystemMessage(1300408);
        /// <summary>
        /// You do not have enough Kinah to equip the Stigma Stone.
        /// </summary>
        public static readonly SP_SystemMessage STR_STIGMA_NOT_ENOUGH_MONEY = new SP_SystemMessage(1300413);
        /// <summary>
        /// This Stigma Stone cannot be equipped.
        /// </summary>
        public static readonly SP_SystemMessage STR_STIGMA_CANNOT_EQUIP_STONE = new SP_SystemMessage(1300415);
        /// <summary>
        /// You are carrying too many items.
        /// </summary>
        public static readonly SP_SystemMessage STR_WAREHOUSE_TOO_MANY_ITEMS_INVENTORY = new SP_SystemMessage(1300416);
        /// <summary>
        /// There is no space in the warehouse.
        /// </summary>
        public static readonly SP_SystemMessage STR_WAREHOUSE_TOO_MANY_ITEMS_WAREHOUSE = new SP_SystemMessage(1300417);
        /// <summary>
        /// You cannot store this in the warehouse.
        /// </summary>
        public static readonly SP_SystemMessage STR_WAREHOUSE_CANT_DEPOSIT_ITEM = new SP_SystemMessage(1300418);
        /// <summary>
        /// You are too far from the NPC.
        /// </summary>
        public static readonly SP_SystemMessage STR_WAREHOUSE_TOO_FAR_FROM_NPC = new SP_SystemMessage(1300419);
        /// <summary>
        /// Equipped items cannot be stored in the warehouse.
        /// </summary>
        public static readonly SP_SystemMessage STR_WAREHOUSE_DEPOSIT_EQUIPPED_ITEM = new SP_SystemMessage(1300420);
        /// <summary>
        /// There is no space in the warehouse.
        /// </summary>
        public static readonly SP_SystemMessage STR_WAREHOUSE_DEPOSIT_FULL_BASKET = new SP_SystemMessage(1300421);
        /// <summary>
        /// There are no dropped items nearby.
        /// </summary>
        public static readonly SP_SystemMessage STR_ITEM_NO_DROP_ITEM = new SP_SystemMessage(1300425);
        /// <summary>
        /// You cannot use that item here.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_ITEM_INVALID_LOCATION = new SP_SystemMessage(1300426);
        /// <summary>
        /// The other player is carrying too many items.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXCHANGE_PARTNER_HAS_TOON_MANY_ITEMS_INVENTORY = new SP_SystemMessage(1300428);
        /// <summary>
        /// There are too many items in the target's trade window. The total number
        /// of items will exceed the size of your inventory after trading.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXCHANGE_EXCHANGE_RESULT_WILL_BE_OVER_YOUR_INVENTORY_SIZE = new SP_SystemMessage(1300429);
        /// <summary>
        /// Your cube cannot be further expanded.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXTEND_INVENTORY_CANT_EXTEND_MORE = new SP_SystemMessage(1300430);
        /// <summary>
        /// Your private warehouse cannot be further expanded.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXTEND_CHAR_WAREHOUSE_CANT_EXTEND_MORE = new SP_SystemMessage(1300432);
        /// <summary>
        /// Your account warehouse cannot be further expanded.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXTEND_ACCOUNT_WAREHOUSE_CANT_EXTEND_MORE = new SP_SystemMessage(1300434);
        /// <summary>
        /// Your cube cannot be upgraded any further through quests.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXTEND_INVENTORY_CANT_EXTEND_MORE_BY_QUEST = new SP_SystemMessage(1300442);
        /// <summary>
        /// You are too far away to view the inventory.
        /// </summary>
        public static readonly SP_SystemMessage STR_VIEW_OTHER_INVENTORY_TOO_FAR_FROM_TARGET = new SP_SystemMessage(1300443);
        /// <summary>
        /// The Stigma Stone cannot be removed: All items currently equipped via the
        /// skills acquired through this Stigma Stone must be removed first.
        /// </summary>
        public static readonly SP_SystemMessage STR_STIGMA_CANNT_UNEQUIP_STONE_FIRST_UNEQUIP_CURRENT_EQUIPPED_ITEM = new SP_SystemMessage(1300444);
        /// <summary>
        /// Cannot find the item.
        /// </summary>
        public static readonly SP_SystemMessage STR_DECOMPOSE_ITEM_NO_TARGET_ITEM = new SP_SystemMessage(1300445);
        /// <summary>
        /// You must have at least one empty space in your cube before you can
        /// extract an item.
        /// </summary>
        public static readonly SP_SystemMessage STR_DECOMPOSE_ITEM_INVENTORY_IS_FULL = new SP_SystemMessage(1300447);
        /// <summary>
        /// Cannot find the item.
        /// </summary>
        public static readonly SP_SystemMessage STR_ENCHANT_ITEM_NO_TARGET_ITEM = new SP_SystemMessage(1300452);
        /// <summary>
        /// Cannot find the item.
        /// </summary>
        public static readonly SP_SystemMessage STR_GIVE_ITEM_OPTION_NO_TARGET_ITEM = new SP_SystemMessage(1300459);
        /// <summary>
        /// You are too far from the NPC to remove the manastone.
        /// </summary>
        public static readonly SP_SystemMessage STR_REMOVE_ITEM_OPTION_FAR_FROM_NPC = new SP_SystemMessage(1300467);
        /// <summary>
        /// Cannot find the item.
        /// </summary>
        public static readonly SP_SystemMessage STR_REMOVE_ITEM_OPTION_NO_TARGET_ITEM = new SP_SystemMessage(1300468);
        /// <summary>
        /// You are too far from the NPC to modify the appearance of the item.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHANGE_ITEM_SKIN_FAR_FROM_NPC = new SP_SystemMessage(1300475);
        /// <summary>
        /// You must be at least level 20 before you can modify the appearance of
        /// items.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHANGE_ITEM_SKIN_PC_LEVEL_LIMIT = new SP_SystemMessage(1300476);
        /// <summary>
        /// Cannot find the item.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHANGE_ITEM_SKIN_NO_TARGET_ITEM = new SP_SystemMessage(1300477);
        /// <summary>
        /// Please try the soul-binding again after you have closed other input
        /// boxes.
        /// </summary>
        public static readonly SP_SystemMessage STR_SOUL_BOUND_CLOSE_OTHER_MSG_BOX_AND_RETRY = new SP_SystemMessage(1300488);
        /// <summary>
        /// You do not have a Power Shard equipped.
        /// </summary>
        public static readonly SP_SystemMessage STR_WEAPON_BOOST_NO_BOOSTER_EQUIPED = new SP_SystemMessage(1300490);
        /// <summary>
        /// You activate the Power Shard.
        /// </summary>
        public static readonly SP_SystemMessage STR_WEAPON_BOOST_BOOST_MODE_STARTED = new SP_SystemMessage(1300491);
        /// <summary>
        /// You deactivate the Power Shard.
        /// </summary>
        public static readonly SP_SystemMessage STR_WEAPON_BOOST_BOOST_MODE_ENDED = new SP_SystemMessage(1300492);
        /// <summary>
        /// You cannot use the item.
        /// </summary>
        public static readonly SP_SystemMessage STR_ITEM_IS_NOT_USABLE = new SP_SystemMessage(1300493);
        /// <summary>
        /// You cannot use the item as its cooldown time has not expired yet.
        /// </summary>
        public static readonly SP_SystemMessage STR_ITEM_CANT_USE_UNTIL_DELAY_TIME = new SP_SystemMessage(1300494);
        /// <summary>
        /// You must be next to a postbox and click it to use the post service.
        /// </summary>
        public static readonly SP_SystemMessage STR_MAIL_CLICK_POSTBOX_TO_USE = new SP_SystemMessage(1300495);
        /// <summary>
        /// You cannot mail equipped items.
        /// </summary>
        public static readonly SP_SystemMessage STR_MAIL_SEND_CAN_NOT_SEND_EQUIPPED_ITEM = new SP_SystemMessage(1300496);
        /// <summary>
        /// You cannot mail items that are not tradable.
        /// </summary>
        public static readonly SP_SystemMessage STR_MAIL_SEND_ITEM_CAN_NOT_BE_EXCHANGED = new SP_SystemMessage(1300497);
        /// <summary>
        /// You cannot mail items that you have already used.
        /// </summary>
        public static readonly SP_SystemMessage STR_MAIL_SEND_USED_ITEM = new SP_SystemMessage(1300498);
        /// <summary>
        /// You cannot register any more items.
        /// </summary>
        public static readonly SP_SystemMessage STR_MAIL_SEND_FULL_BASKET = new SP_SystemMessage(1300499);
        /// <summary>
        /// The selected NPC cannot add ability to the item.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_GIVE_ITEM_PROC_CANT_GIVE_PROC_BY_THIS_NPC = new SP_SystemMessage(1300500);
        /// <summary>
        /// You are too far from the NPC to add abilities to the item.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_GIVE_ITEM_PROC_FAR_FROM_NPC = new SP_SystemMessage(1300501);
        /// <summary>
        /// Failed to find the target item to add the ability to.
        /// </summary>
        public static readonly SP_SystemMessage STR_GIVE_ITEM_PROC_NO_TARGET_ITEM = new SP_SystemMessage(1300502);
        /// <summary>
        /// You cannot add an ability to equipped items.
        /// </summary>
        public static readonly SP_SystemMessage STR_GIVE_ITEM_PROC_CANNOT_GIVE_PROC_TO_EQUIPPED_ITEM = new SP_SystemMessage(1300503);
        /// <summary>
        /// Cannot find the item to add ability to.
        /// </summary>
        public static readonly SP_SystemMessage STR_GIVE_ITEM_PROC_NO_PROC_GIVE_ITEM = new SP_SystemMessage(1300505);
        /// <summary>
        /// The item has not been dyed.
        /// </summary>
        public static readonly SP_SystemMessage STR_ITEM_COLOR_REMOVE_ERROR_CANNOTREMOVE = new SP_SystemMessage(1300513);
        /// <summary>
        /// The item cannot be found.
        /// </summary>
        public static readonly SP_SystemMessage STR_ITEM_COLOR_ERROR = new SP_SystemMessage(1300514);
        /// <summary>
        /// You cannot dye equipped items.
        /// </summary>
        public static readonly SP_SystemMessage STR_ITEM_COLOR_CANNOT_CHANGE_EQUIPPED_ITEM = new SP_SystemMessage(1300515);
        /// <summary>
        /// The target is busy and cannot trade at the moment.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXCHANGE_START_OHER_IS_BUSY = new SP_SystemMessage(1300516);
        /// <summary>
        /// You are already a member.
        /// </summary>
        public static readonly SP_SystemMessage STR_FACTION_CAN_NOT_JOIN = new SP_SystemMessage(1300525);
        /// <summary>
        /// The Jeridises
        /// </summary>
        public static readonly SP_SystemMessage STR_FACTION_ZERIDITH = new SP_SystemMessage(1300527);
        /// <summary>
        /// The Brugons
        /// </summary>
        public static readonly SP_SystemMessage STR_FACTION_BRUGON = new SP_SystemMessage(1300528);
        /// <summary>
        /// The Timoris
        /// </summary>
        public static readonly SP_SystemMessage STR_FACTION_TIMORITH = new SP_SystemMessage(1300529);
        /// <summary>
        /// A connection cannot be established with the Petition Server. Please try
        /// again later.
        /// </summary>
        public static readonly SP_SystemMessage STR_PETITION_SERVER_DOWN = new SP_SystemMessage(1300537);
        /// <summary>
        /// The petition is too short. A Support Petition must be at least 5 words in
        /// length.
        /// </summary>
        public static readonly SP_SystemMessage STR_TOO_SHORT_PETITION_MSG = new SP_SystemMessage(1300538);
        /// <summary>
        /// Your Support request has failed. Please try again later.
        /// </summary>
        public static readonly SP_SystemMessage STR_SUBMIT_PETITION_FAILED = new SP_SystemMessage(1300546);
        /// <summary>
        /// A Support Petition has already been received. Please wait for a reply.
        /// </summary>
        public static readonly SP_SystemMessage STR_SUBMIT_PETITION_FAILED_ALREADY_SUBMITTED = new SP_SystemMessage(1300548);
        /// <summary>
        /// Failed to cancel the petition. Please try again later.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANCEL_PETITION_FAIL = new SP_SystemMessage(1300555);
        /// <summary>
        /// The Support Petition is already being processed.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANCEL_PETITION_FAIL_FORBIDDEN = new SP_SystemMessage(1300556);
        /// <summary>
        /// Support Petitions cannot be submitted at the moment.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANCEL_PETITION_FAIL_NOT_SERVICE_TIME = new SP_SystemMessage(1300557);
        /// <summary>
        /// You are not in a consultation with the GM.
        /// </summary>
        public static readonly SP_SystemMessage STR_NOT_IN_PETITION_CHAT = new SP_SystemMessage(1300562);
        /// <summary>
        /// An error has occurred while transmitting the conversation log to the GM.
        /// Please try again later.
        /// </summary>
        public static readonly SP_SystemMessage STR_PETITION_CHAT_ERROR = new SP_SystemMessage(1300563);
        /// <summary>
        /// Only the group leader can receive this quest.
        /// </summary>
        public static readonly SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_PARTY_LEADER_ONLY = new SP_SystemMessage(1300566);
        /// <summary>
        /// Only the Legion Brigade General can receive the quest.
        /// </summary>
        public static readonly SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_GUILD_MASTER_ONLY = new SP_SystemMessage(1300568);
        /// <summary>
        /// Your race cannot receive this quest.
        /// </summary>
        public static readonly SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_RACE = new SP_SystemMessage(1300575);
        /// <summary>
        /// Your nationality prevents you from receiving this quest.
        /// </summary>
        public static readonly SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_NATION = new SP_SystemMessage(1300576);
        /// <summary>
        /// Only males can receive this quest.
        /// </summary>
        public static readonly SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_MAN_ONLY = new SP_SystemMessage(1300577);
        /// <summary>
        /// Only females can receive this quest.
        /// </summary>
        public static readonly SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_WOMAN_ONLY = new SP_SystemMessage(1300578);
        /// <summary>
        /// Your gender prevents you from receiving this quest.
        /// </summary>
        public static readonly SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_GENDER = new SP_SystemMessage(1300579);
        /// <summary>
        /// Your class prevents you from receiving this quest.
        /// </summary>
        public static readonly SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_CLASS = new SP_SystemMessage(1300580);
        /// <summary>
        /// You are not in the altered state required to receive this quest.
        /// </summary>
        public static readonly SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_ABNORMAL_STATUS = new SP_SystemMessage(1300591);
        /// <summary>
        /// You cannot receive a quest that you are already working on.
        /// </summary>
        public static readonly SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_WORKING_QUEST = new SP_SystemMessage(1300597);
        /// <summary>
        /// You cannot receive quests while you are dead.
        /// </summary>
        public static readonly SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_DIE = new SP_SystemMessage(1300598);
        /// <summary>
        /// You cannot get a quest reward while you are dead.
        /// </summary>
        public static readonly SP_SystemMessage STR_QUEST_GET_REWARD_ERROR_DEAD = new SP_SystemMessage(1300601);
        /// <summary>
        /// Please try destroying the quest item again after you have closed other
        /// dialog boxes.
        /// </summary>
        public static readonly SP_SystemMessage STR_QUEST_GIVEUP_WHEN_DELETE_QUEST_ITEM_RETRY = new SP_SystemMessage(1300605);
        /// <summary>
        /// No Quest selected
        /// </summary>
        public static readonly SP_SystemMessage STR_QUEST_NO_QUEST = new SP_SystemMessage(1300606);
        /// <summary>
        /// Quest Indicator
        /// </summary>
        public static readonly SP_SystemMessage STR_QUIEST_INDICATOR = new SP_SystemMessage(1300607);
        /// <summary>
        /// Quest
        /// </summary>
        public static readonly SP_SystemMessage STR_QUEST_SYSTEMMSG_QUEST = new SP_SystemMessage(1300608);
        /// <summary>
        /// You cannot learn this design.
        /// </summary>
        public static readonly SP_SystemMessage STR_RECIPEITEM_CANT_USE_NO_RECIPE = new SP_SystemMessage(1300621);
        /// <summary>
        /// You cannot receive any more quests.
        /// </summary>
        public static readonly SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_MAX_NORMAL = new SP_SystemMessage(1300622);
        /// <summary>
        /// There is going to be an important announcement from the GM. Please be
        /// patient for a while.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANT_CHAT_DURING_NOTIFICATION = new SP_SystemMessage(1300626);
        /// <summary>
        /// Nothing happened.
        /// </summary>
        public static readonly SP_SystemMessage STR_NOTHING_HAPPEN = new SP_SystemMessage(1300630);
        /// <summary>
        /// You cannot use teleport here.
        /// </summary>
        public static readonly SP_SystemMessage STR_NO_TELEPORT = new SP_SystemMessage(1300631);
        /// <summary>
        /// There are no blocked users.
        /// </summary>
        public static readonly SP_SystemMessage STR_NO_EXCLUDES = new SP_SystemMessage(1300635);
        /// <summary>
        /// You have too many users listed as friends.
        /// </summary>
        public static readonly SP_SystemMessage STR_TOO_MANY_INCLUDE = new SP_SystemMessage(1300638);
        /// <summary>
        /// You have no chat friends.
        /// </summary>
        public static readonly SP_SystemMessage STR_NO_INCLUDES = new SP_SystemMessage(1300640);
        /// <summary>
        /// You may now chat again.
        /// </summary>
        public static readonly SP_SystemMessage STR_CAN_CHAT_NOW = new SP_SystemMessage(1300644);
        /// <summary>
        /// Please do not flood chat. Blocked for a short while.
        /// </summary>
        public static readonly SP_SystemMessage STR_GLOBAL_CHAT_DISABLED_FOR = new SP_SystemMessage(1300645);
        /// <summary>
        /// You cannot create a general channel at your discretion.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANT_MAKE_GENERALCHANNEL = new SP_SystemMessage(1300646);
        /// <summary>
        /// You do not have enough Kinah to pay the fee.
        /// </summary>
        public static readonly SP_SystemMessage STR_VENDOR_NOT_ENOUGH_FEE = new SP_SystemMessage(1300648);
        /// <summary>
        /// You cannot register any more items as there is no space available.
        /// </summary>
        public static readonly SP_SystemMessage STR_VENDOR_FULL_ITEM = new SP_SystemMessage(1300649);
        /// <summary>
        /// You cannot register items that have already been used.
        /// </summary>
        public static readonly SP_SystemMessage STR_VENDOR_REGISTER_USED_ITEM = new SP_SystemMessage(1300650);
        /// <summary>
        /// You cannot register equipped items.
        /// </summary>
        public static readonly SP_SystemMessage STR_VENDOR_REGISTER_EQUIPPED_ITEM = new SP_SystemMessage(1300651);
        /// <summary>
        /// You cannot list an untradeable item.
        /// </summary>
        public static readonly SP_SystemMessage STR_VENDOR_REGISTER_CANNOT_BE_EXCHANGED = new SP_SystemMessage(1300652);
        /// <summary>
        /// You cannot register any more items.
        /// </summary>
        public static readonly SP_SystemMessage STR_VENDOR_REGISTER_FULL_BASKET = new SP_SystemMessage(1300653);
        /// <summary>
        /// You cannot continue trading as your inventory is full.
        /// </summary>
        public static readonly SP_SystemMessage STR_VENDOR_FULL_INVENTORY = new SP_SystemMessage(1300654);
        /// <summary>
        /// You cannot register this item.
        /// </summary>
        public static readonly SP_SystemMessage STR_VENDOR_CAN_NOT_REGISTER_ITEM = new SP_SystemMessage(1300655);
        /// <summary>
        /// This item is already registered.
        /// </summary>
        public static readonly SP_SystemMessage STR_PERSONAL_SHOP_ALREADY_REGISTERED = new SP_SystemMessage(1300656);
        /// <summary>
        /// Items for Sale! The best value around!
        /// </summary>
        public static readonly SP_SystemMessage STR_PERSONAL_SHOP_DEFAULT_ADVERTISE_MSG = new SP_SystemMessage(1300657);
        /// <summary>
        /// You start doing business at your private store.
        /// </summary>
        public static readonly SP_SystemMessage STR_PERSONAL_SHOP_START = new SP_SystemMessage(1300658);
        /// <summary>
        /// You stop doing business at your private store.
        /// </summary>
        public static readonly SP_SystemMessage STR_PERSONAL_SHOP_END = new SP_SystemMessage(1300659);
        /// <summary>
        /// You cannot sell equipped items.
        /// </summary>
        public static readonly SP_SystemMessage STR_PERSONAL_SHOP_CAN_NOT_SELL_EQUIPED_ITEM = new SP_SystemMessage(1300660);
        /// <summary>
        /// You cannot sell items that cannot be traded with other users.
        /// </summary>
        public static readonly SP_SystemMessage STR_PERSONAL_SHOP_CANNOT_BE_EXCHANGED = new SP_SystemMessage(1300661);
        /// <summary>
        /// You cannot sell used items.
        /// </summary>
        public static readonly SP_SystemMessage STR_PERSONAL_SHOP_CAN_NOT_SELL_USED_ITEM = new SP_SystemMessage(1300662);
        /// <summary>
        /// You cannot open a private store while fighting.
        /// </summary>
        public static readonly SP_SystemMessage STR_PERSONAL_SHOP_DISABLED_IN_COMBAT_MODE = new SP_SystemMessage(1300663);
        /// <summary>
        /// As you cannot open a private store while fighting, it will be closed
        /// automatically.
        /// </summary>
        public static readonly SP_SystemMessage STR_PERSONAL_SHOP_CLOSED_FOR_COMBAT_MODE = new SP_SystemMessage(1300664);
        /// <summary>
        /// You cannot register any more items.
        /// </summary>
        public static readonly SP_SystemMessage STR_PERSONAL_SHOP_FULL_BASKET = new SP_SystemMessage(1300666);
        /// <summary>
        /// You have not opened Quickbar No.2.
        /// </summary>
        public static readonly SP_SystemMessage STR_QUICKBAR_NOT_OPEN_SECONDBAR = new SP_SystemMessage(1300667);
        /// <summary>
        /// You have not opened Quickbar No.3.
        /// </summary>
        public static readonly SP_SystemMessage STR_QUICKBAR_NOT_OPEN_THIRDBAR = new SP_SystemMessage(1300668);
        /// <summary>
        /// As there is no registered bind point, you will resurrect in the city.
        /// </summary>
        public static readonly SP_SystemMessage STR_DEATH_NOT_REGISTERED_RESURRECT_POINT = new SP_SystemMessage(1300669);
        /// <summary>
        /// Please try again after you have closed other dialog boxes.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_ASK_RECOVER_EXPERIENCE_BY_OTHER_QUESTION = new SP_SystemMessage(1300671);
        /// <summary>
        /// You do not have enough Kinah to recover your XP.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_RECOVER_EXPERIENCE_NOT_ENOUGH_FEE = new SP_SystemMessage(1300672);
        /// <summary>
        /// You are too far from a healer to receive Soul Healing.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_RECOVER_EXPERIENCE_FAR_FROM_NPC = new SP_SystemMessage(1300673);
        /// <summary>
        /// You received Soul Healing.
        /// </summary>
        public static readonly SP_SystemMessage STR_SUCCESS_RECOVER_EXPERIENCE = new SP_SystemMessage(1300674);
        /// <summary>
        /// You are too far to change the PVP zone.
        /// </summary>
        public static readonly SP_SystemMessage STR_PVPZONE_CANNOT_MOVE_PVPZONE_FAR_FROM_NPC = new SP_SystemMessage(1300675);
        /// <summary>
        /// You cannot change the PVP zone because you have no means to move.
        /// </summary>
        public static readonly SP_SystemMessage STR_PVPZONE_CANNOT_MOVE_PVPZONE_NPC_NOT_CORRECT = new SP_SystemMessage(1300676);
        /// <summary>
        /// The target is invalid. Please select a player.
        /// </summary>
        public static readonly SP_SystemMessage STR_ASSISTKEY_INCORRECT_TARGET = new SP_SystemMessage(1300677);
        /// <summary>
        /// The person you want to assist does not have a target.
        /// </summary>
        public static readonly SP_SystemMessage STR_ASSISTKEY_NO_USER = new SP_SystemMessage(1300678);
        /// <summary>
        /// The person you want to assist is too far from the target.
        /// </summary>
        public static readonly SP_SystemMessage STR_ASSISTKEY_TOO_FAR = new SP_SystemMessage(1300679);
        /// <summary>
        /// The map is now loading.
        /// </summary>
        public static readonly SP_SystemMessage STR_WORLDMAP_INFO = new SP_SystemMessage(1300681);
        /// <summary>
        /// You do not have any XP to recover.
        /// </summary>
        public static readonly SP_SystemMessage STR_DONOT_HAVE_RECOVER_EXPERIENCE = new SP_SystemMessage(1300682);
        /// <summary>
        /// You can respond to the survey only in this server.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_POLL_ANSWER_IS_NOT_ORG_SERVER = new SP_SystemMessage(1300683);
        /// <summary>
        /// There is no survey underway.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_FIND_POLL = new SP_SystemMessage(1300684);
        /// <summary>
        /// You have already responded to this survey.
        /// </summary>
        public static readonly SP_SystemMessage STR_ALREADY_ANSWER_THIS_POLL = new SP_SystemMessage(1300685);
        /// <summary>
        /// You do not have enough Kinah to register this location as a bind point.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_REGISTER_RESURRECT_POINT_NOT_ENOUGH_FEE = new SP_SystemMessage(1300686);
        /// <summary>
        /// You cannot bind from here.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_REGISTER_RESURRECT_POINT_FAR_FROM_NPC = new SP_SystemMessage(1300687);
        /// <summary>
        /// You have already bound at this location.
        /// </summary>
        public static readonly SP_SystemMessage STR_ALREADY_REGISTER_THIS_RESURRECT_POINT = new SP_SystemMessage(1300688);
        /// <summary>
        /// You do not have enough Kinah for teleport.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_MOVE_TO_AIRPORT_NOT_ENOUGH_FEE = new SP_SystemMessage(1300689);
        /// <summary>
        /// You cannot use it as the required quest has not been completed.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_MOVE_TO_AIRPORT_NEED_FINISH_QUEST = new SP_SystemMessage(1300690);
        /// <summary>
        /// You cannot move to that destination.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_MOVE_TO_AIRPORT_NO_ROUTE = new SP_SystemMessage(1300691);
        /// <summary>
        /// The NPC you selected does not have the ability to teleport you.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_MOVE_TO_AIRPORT_WRONG_NPC = new SP_SystemMessage(1300692);
        /// <summary>
        /// You are too far from the NPC to teleport.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_MOVE_TO_AIRPORT_FAR_FROM_NPC = new SP_SystemMessage(1300693);
        /// <summary>
        /// You can bind here by clicking the Obelisk.
        /// </summary>
        public static readonly SP_SystemMessage STR_NOTIFY_RESURRECT_POINT = new SP_SystemMessage(1300694);
        /// <summary>
        /// You are already experiencing the resurrection effect.
        /// </summary>
        public static readonly SP_SystemMessage STR_OTHER_USER_USE_RESURRECT_SKILL_ALREADY = new SP_SystemMessage(1300695);
        /// <summary>
        /// You cannot teleport to a bind point while flying.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_AIRPORT_WHEN_FLYING = new SP_SystemMessage(1300696);
        /// <summary>
        /// The server is being shut down for an update.
        /// </summary>
        public static readonly SP_SystemMessage STR_SHUTDOWN_REASON_UPDATE = new SP_SystemMessage(1300697);
        /// <summary>
        /// The account usage time has expired.
        /// </summary>
        public static readonly SP_SystemMessage STR_KICK_TIME_EXPIRED = new SP_SystemMessage(1300699);
        /// <summary>
        /// Another user has tried to log in.
        /// </summary>
        public static readonly SP_SystemMessage STR_KICK_ANOTHER_USER_TRY_LOGIN = new SP_SystemMessage(1300700);
        /// <summary>
        /// You do not have enough Kinah to use the artifact.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_ARTIFACT_NOT_ENOUGH_FEE = new SP_SystemMessage(1300701);
        /// <summary>
        /// The Artifact cannot be used at this time.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_ARTIFACT_OUT_OF_ORDER = new SP_SystemMessage(1300702);
        /// <summary>
        /// You have no authority to use the Artifact.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_ARTIFACT_HAVE_NO_AUTHORITY = new SP_SystemMessage(1300703);
        /// <summary>
        /// You cannot use the Artifact from this place.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_ARTIFACT_FAR_FROM_NPC = new SP_SystemMessage(1300704);
        /// <summary>
        /// This is not a usable Artifact.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_ARTIFACT_IS_NOT_ARTIFACT = new SP_SystemMessage(1300705);
        /// <summary>
        /// You have no authority to go through the door.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_DOOR_HAVE_NO_AUTHORITY = new SP_SystemMessage(1300706);
        /// <summary>
        /// You cannot use the door from here.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_DOOR_FAR_FROM_NPC = new SP_SystemMessage(1300707);
        /// <summary>
        /// Your quest tracker is full.
        /// </summary>
        public static readonly SP_SystemMessage STR_QUEST_IND_EXCESS = new SP_SystemMessage(1300708);
        /// <summary>
        /// Macro canceled.
        /// </summary>
        public static readonly SP_SystemMessage STR_MACRO_MSG_CANCEL = new SP_SystemMessage(1300709);
        /// <summary>
        /// Macro complete.
        /// </summary>
        public static readonly SP_SystemMessage STR_MACRO_MSG_END = new SP_SystemMessage(1300710);
        /// <summary>
        /// Mail has arrived.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_RECEIVE_MAIL = new SP_SystemMessage(1300711);
        /// <summary>
        /// All items are already confirmed. You cannot register any more items.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_EXCHANGE_ALREADY_READY = new SP_SystemMessage(1300712);
        /// <summary>
        /// You cannot split items in the inventory during a trade.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INVENTORY_SPLIT_DURING_TRADE = new SP_SystemMessage(1300713);
        /// <summary>
        /// You cannot open the private store on a moving object.
        /// </summary>
        public static readonly SP_SystemMessage STR_PERSONAL_SHOP_DISABLED_IN_MOVING_OBJECT = new SP_SystemMessage(1300714);
        /// <summary>
        /// This Rift is not usable.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_DIRECT_PORTAL_NO_PORTAL = new SP_SystemMessage(1300715);
        /// <summary>
        /// You cannot use a Rift here.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_DIRECT_PORTAL_FAR_FROM_NPC = new SP_SystemMessage(1300716);
        /// <summary>
        /// You cannot use a Rift at your level.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_DIRECT_PORTAL_LEVEL_LIMIT = new SP_SystemMessage(1300717);
        /// <summary>
        /// The Rift has already had the maximum number of people travel through it.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_DIRECT_PORTAL_USE_COUNT_LIMIT = new SP_SystemMessage(1300718);
        /// <summary>
        /// Please use the key near the door.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_KEY_ITEM = new SP_SystemMessage(1300721);
        /// <summary>
        /// You need a key to open the door.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_OPEN_DOOR_NEED_KEY_ITEM = new SP_SystemMessage(1300723);
        /// <summary>
        /// Trade Broker
        /// </summary>
        public static readonly SP_SystemMessage STR_VENDOR_RETURN_MAIL_FROM = new SP_SystemMessage(1300724);
        /// <summary>
        /// Your item has been returned as the sales period has ended.
        /// </summary>
        public static readonly SP_SystemMessage STR_VENDOR_RETURN_MAIL_CONTENT = new SP_SystemMessage(1300725);
        /// <summary>
        /// You have no authority to use it as you are not a member of the Conquering
        /// Legion.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_DOOR_REPAIR_HAVE_NO_AUTHORITY = new SP_SystemMessage(1300726);
        /// <summary>
        /// You cannot use that as the cooldown time has not expired yet.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_DOOR_REPAIR_OUT_OF_COOLTIME = new SP_SystemMessage(1300727);
        /// <summary>
        /// Moving to Area EE2.
        /// </summary>
        public static readonly SP_SystemMessage STR_TP_EE2_TP0_L_TOEE2 = new SP_SystemMessage(1300730);
        /// <summary>
        /// Moving to Dungeon D3.
        /// </summary>
        public static readonly SP_SystemMessage STR_TP_EE2_TP0_L_TOD3_DUN = new SP_SystemMessage(1300731);
        /// <summary>
        /// Moving to the Instanced Dungeon.
        /// </summary>
        public static readonly SP_SystemMessage STR_TP_EE2_TP0_L_TOINSTANT_DUN = new SP_SystemMessage(1300732);
        /// <summary>
        /// Moving to Eltnen.
        /// </summary>
        public static readonly SP_SystemMessage STR_TP_LF1A_TP0_L_TOLF2 = new SP_SystemMessage(1300733);
        /// <summary>
        /// Moving to Verteron.
        /// </summary>
        public static readonly SP_SystemMessage STR_TP_LF2_TP0_L_TOLF1A = new SP_SystemMessage(1300734);
        /// <summary>
        /// You cannot use any items while flying.
        /// </summary>
        public static readonly SP_SystemMessage STR_FLYING_DISABLE_1 = new SP_SystemMessage(1300735);
        /// <summary>
        /// You cannot use the skill while flying.
        /// </summary>
        public static readonly SP_SystemMessage STR_FLYING_DISABLE_2 = new SP_SystemMessage(1300736);
        /// <summary>
        /// You have died.
        /// </summary>
        public static readonly SP_SystemMessage STR_DEATH_MESSAGE_ME = new SP_SystemMessage(1300737);
        /// <summary>
        /// You have resurrected.
        /// </summary>
        public static readonly SP_SystemMessage STR_REBIRTH_MASSAGE_ME = new SP_SystemMessage(1300738);
        /// <summary>
        /// Use a skill to resurrect.
        /// </summary>
        public static readonly SP_SystemMessage STR_RESURRECT_DIALOG__SKILL = new SP_SystemMessage(1300741);
        /// <summary>
        /// Use an item to resurrect.
        /// </summary>
        public static readonly SP_SystemMessage STR_RESURRECT_DIALOG__ITEM = new SP_SystemMessage(1300742);
        /// <summary>
        /// Press "OK" to resurrect.
        /// </summary>
        public static readonly SP_SystemMessage STR_RESURRECT_DIALOG__BIND = new SP_SystemMessage(1300743);
        /// <summary>
        /// It is at a hard-to-find location.
        /// </summary>
        public static readonly SP_SystemMessage STR_FIND_POS_UNKNOWN_NAME = new SP_SystemMessage(1300747);
        /// <summary>
        /// Searching for the location. Please wait (max. 30 seconds).
        /// </summary>
        public static readonly SP_SystemMessage STR_FIND_POS_FINDING_PLEASE_WAIT = new SP_SystemMessage(1300753);
        /// <summary>
        /// You cannot quit the game during the battle.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANNOT_QUIT = new SP_SystemMessage(1300755);
        /// <summary>
        /// A one-way Rift into Elysea has appeared.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LIGHT_SIDE_DIRECT_PORTAL_OPEN = new SP_SystemMessage(1300756);
        /// <summary>
        /// Trade Failed
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_TITLE_TRADE_FAIL = new SP_SystemMessage(1300758);
        /// <summary>
        /// You do not have enough Kinah.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_NOT_ENOUGH_MONEY = new SP_SystemMessage(1300759);
        /// <summary>
        /// This item cannot be traded.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANNOT_EXCHANGE = new SP_SystemMessage(1300761);
        /// <summary>
        /// You cannot trade as your inventory is full.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_FULL_INVENTORY = new SP_SystemMessage(1300762);
        /// <summary>
        /// You cannot register any more items.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_FULL_BASKET = new SP_SystemMessage(1300763);
        /// <summary>
        /// You already have this limited possession item.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_OWNED_LORE_ITEM = new SP_SystemMessage(1300764);
        /// <summary>
        /// Confirm Registration
        /// </summary>
        public static readonly SP_SystemMessage STR_VENDOR_MSG_TITLE_REGISTER_OK = new SP_SystemMessage(1300765);
        /// <summary>
        /// Registration Failed
        /// </summary>
        public static readonly SP_SystemMessage STR_VENDOR_MSG_TITLE_REGISTER_ERROR = new SP_SystemMessage(1300766);
        /// <summary>
        /// You do not have enough Kinah to pay the fee.
        /// </summary>
        public static readonly SP_SystemMessage STR_VENDOR_MSG_NOT_ENOUGH_FEE = new SP_SystemMessage(1300767);
        /// <summary>
        /// You entered the PvP zone.
        /// </summary>
        public static readonly SP_SystemMessage STR_PVP_ZONE_ENTERED = new SP_SystemMessage(1300768);
        /// <summary>
        /// You left the PvP zone.
        /// </summary>
        public static readonly SP_SystemMessage STR_PVP_ZONE_EXITED = new SP_SystemMessage(1300769);
        /// <summary>
        /// Start Duel!
        /// </summary>
        public static readonly SP_SystemMessage STR_DUEL_START = new SP_SystemMessage(1300770);
        /// <summary>
        /// Stop Duel
        /// </summary>
        public static readonly SP_SystemMessage STR_DUEL_STOP = new SP_SystemMessage(1300771);
        /// <summary>
        /// You cannot destroy equipped items.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANT_DESTROY_EQUIP_ITEM = new SP_SystemMessage(1300772);
        /// <summary>
        /// Permanently Acquired Title
        /// </summary>
        public static readonly SP_SystemMessage STR_TITLE_PERMANENT = new SP_SystemMessage(1300773);
        /// <summary>
        /// Temporarily Acquired Title
        /// </summary>
        public static readonly SP_SystemMessage STR_TITLE_TEMPORARY = new SP_SystemMessage(1300774);
        /// <summary>
        /// You are already destroying another item.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ALREADY_DESTROY_ITEM = new SP_SystemMessage(1300776);
        /// <summary>
        /// The World Map is currently being prepared.
        /// </summary>
        public static readonly SP_SystemMessage STR_WORLDMAP_UNDER_CONSTRUCTION = new SP_SystemMessage(1300778);
        /// <summary>
        /// You are already chatting with someone.
        /// </summary>
        public static readonly SP_SystemMessage STR_ALREADY_TALKING_TO_SOMEONE = new SP_SystemMessage(1300780);
        /// <summary>
        /// Your builder level is too low to open the selected window.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANNOT_OPEN_DIALOG_BY_BUILDER_LEVEL = new SP_SystemMessage(1300794);
        /// <summary>
        /// Petitions are not accepted right now.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PETITION_STATUS_NO_IDLE = new SP_SystemMessage(1300796);
        /// <summary>
        /// It is outside the petition submission hours.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PETITION_STATUS_NO_SUBMIT = new SP_SystemMessage(1300797);
        /// <summary>
        /// You cannot open a private store while flying.
        /// </summary>
        public static readonly SP_SystemMessage STR_PERSONAL_SHOP_DISABLED_IN_FLY_MODE = new SP_SystemMessage(1300798);
        /// <summary>
        /// You cannot use this Kisk.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_REGISTER_BINDSTONE_HAVE_NO_AUTHORITY = new SP_SystemMessage(1300799);
        /// <summary>
        /// You cannot use the Kisk here.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_REGISTER_BINDSTONE_FAR_FROM_NPC = new SP_SystemMessage(1300800);
        /// <summary>
        /// You cannot use the Kisk.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_REGISTER_BINDSTONE_NOT_BINDSTONE = new SP_SystemMessage(1300801);
        /// <summary>
        /// The Kisk has been destroyed.
        /// </summary>
        public static readonly SP_SystemMessage STR_BINDSTONE_IS_DESTROYED = new SP_SystemMessage(1300802);
        /// <summary>
        /// The Kisk has been dismantled.
        /// </summary>
        public static readonly SP_SystemMessage STR_BINDSTONE_IS_REMOVED = new SP_SystemMessage(1300803);
        /// <summary>
        /// You cannot install the Kisk as it is too close to an Artifact.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_BINDSTONE_ITEM_NOT_PROPER_AREA = new SP_SystemMessage(1300804);
        /// <summary>
        /// You can only use the Kisk when the PvP is On.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_BINDSTONE_ITEM_NOT_PROPER_TIME = new SP_SystemMessage(1300805);
        /// <summary>
        /// You cannot use a Kisk while flying.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_BINDSTONE_ITEM_WHILE_FLYING = new SP_SystemMessage(1300806);
        /// <summary>
        /// You are now allowed to move.
        /// </summary>
        public static readonly SP_SystemMessage STR_INGAME_BLOCK_DISABLE_NO_MOVE = new SP_SystemMessage(1300810);
        /// <summary>
        /// You are now allowed to chat.
        /// </summary>
        public static readonly SP_SystemMessage STR_INGAME_BLOCK_DISABLE_NO_CHAT = new SP_SystemMessage(1300811);
        /// <summary>
        /// You now allowed to open a private store.
        /// </summary>
        public static readonly SP_SystemMessage STR_INGAME_BLOCK_DISABLE_NO_SHOP = new SP_SystemMessage(1300812);
        /// <summary>
        /// Unknown Error
        /// </summary>
        public static readonly SP_SystemMessage STR_ERROR_UNKNOWN = new SP_SystemMessage(1300816);
        /// <summary>
        /// Database Error
        /// </summary>
        public static readonly SP_SystemMessage STR_LOGIN_ERROR_DATABASE_FAIL = new SP_SystemMessage(1300817);
        /// <summary>
        /// Please select the type of your petition.
        /// </summary>
        public static readonly SP_SystemMessage STR_PETITION_NO_SELECT = new SP_SystemMessage(1300818);
        /// <summary>
        /// Please enter your petition.
        /// </summary>
        public static readonly SP_SystemMessage STR_PETITION_NO_INPUT = new SP_SystemMessage(1300819);
        /// <summary>
        /// You are not allowed to evaluate the reply of a Support Petition.
        /// </summary>
        public static readonly SP_SystemMessage STR_PETITION_CANT_EVAL = new SP_SystemMessage(1300820);
        /// <summary>
        /// There are unfinished replies.
        /// </summary>
        public static readonly SP_SystemMessage STR_GM_POLL_ANSWERS_NOT_COMPLETED = new SP_SystemMessage(1300821);
        /// <summary>
        /// Abandon Selected Quest
        /// </summary>
        public static readonly SP_SystemMessage STR_QUEST_ABANDON = new SP_SystemMessage(1300822);
        /// <summary>
        /// Invalid target.
        /// </summary>
        public static readonly SP_SystemMessage STR_INVALID_TARGET = new SP_SystemMessage(1300823);
        /// <summary>
        /// You cannot use this menu when you are dead.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_IN_DEAD_STATE = new SP_SystemMessage(1300824);
        /// <summary>
        /// You cannot destroy items while you are a corpse.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DEAD_BODY_CANT_DESTROY_ITEM = new SP_SystemMessage(1300825);
        /// <summary>
        /// You cannot use certain chat functions while you are dead.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANT_CHAT_IN_DEAD_STATE = new SP_SystemMessage(1300826);
        /// <summary>
        /// /CreateChannel [ChannelName] [OptionalPassword]: Creates a private
        /// channel. /JoinChannel [ChannelName] [Password]: Enters an existing
        /// private channel. Password required if one was set. /LeaveChannel
        /// [ChannelNumber]: Leaves a private channel. /ChannelMemberInfo
        /// [ChannelNumber]: Shows who's in a channel. /ChannelInfo [ChannelNumber]:
        /// Shows information for a channel you are in. /ChannelBanInfo
        /// [ChannelNumber]: Shows who is banned from a channel. /BanFromChannel
        /// [ChannelNumber] [CharacterName]: The channel owner can permanently remove
        /// a character from the channel. /UnbanFromChannel [ChannelNumber]
        /// [CharacterName]: The channel owner can reinstate a banned character's
        /// access to a channel. /ChangeChannelLeader [ChannelNumber]
        /// [CharacterName]: The channel owner makes another character the channel
        /// owner. /ChangeChannelPassword [ChannelNumber] [Password]: The channel
        /// owner can change the password. /ChannelHelp: Shows the commands available
        /// for channels.
        /// </summary>
        public static readonly SP_SystemMessage STR_CURRENT_STANCE_DOES_NOT_SUPPORTS = new SP_SystemMessage(1300827);
        /// <summary>
        /// You are too close to attack.
        /// </summary>
        public static readonly SP_SystemMessage STR_TOO_CLOSE_TO_ATTACK = new SP_SystemMessage(1300828);
        /// <summary>
        /// Someone is already looting that.
        /// </summary>
        public static readonly SP_SystemMessage STR_LOOT_FAIL_ONLOOTING = new SP_SystemMessage(1300829);
        /// <summary>
        /// You are too far from the target.
        /// </summary>
        public static readonly SP_SystemMessage STR_LOOT_FAIL_TOO_FAR = new SP_SystemMessage(1300830);
        /// <summary>
        /// You do not have enough Kinah to expand the cube.
        /// </summary>
        public static readonly SP_SystemMessage STR_WAREHOUSE_EXPAND_NOT_ENOUGH_MONEY = new SP_SystemMessage(1300831);
        /// <summary>
        /// Cannot find the emblem.bmp file in the Aion Game folder.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_WARN_NO_EMBLEM_FILE = new SP_SystemMessage(1300832);
        /// <summary>
        /// You must pass the Expert promotion test in order to be promoted.
        /// </summary>
        public static readonly SP_SystemMessage STR_CRAFT_CANT_EXTEND_MONEY = new SP_SystemMessage(1300834);
        /// <summary>
        /// Upload of the Legion emblem file to the server successful.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_WARN_SUCCESS_UPLOAD_EMBLEM = new SP_SystemMessage(1300835);
        /// <summary>
        /// Upload of the Legion emblem file to the server failed.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_WARN_FAILURE_UPLOAD_EMBLEM = new SP_SystemMessage(1300836);
        /// <summary>
        /// Failed to read the Legion emblem file.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_WARN_CORRUPT_EMBLEM_FILE = new SP_SystemMessage(1300837);
        /// <summary>
        /// The size of the Legion emblem file is not 24bit 256X256.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_WARN_IMPROPER_SIZE_EMBLEM_FILE = new SP_SystemMessage(1300838);
        /// <summary>
        /// Skill Penalty
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_PENALTY_TITLE = new SP_SystemMessage(1300839);
        /// <summary>
        /// Reduces Evasion, Parry, and Block
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_PENALTY_ACTIVED_EFEND = new SP_SystemMessage(1300840);
        /// <summary>
        /// Reduces Physical Defense and Magical Resistance
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_PENALTY_DEFEND = new SP_SystemMessage(1300841);
        /// <summary>
        /// You cannot open or join any more private channels.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_CREATE_FAILED_MAXROOM = new SP_SystemMessage(1300846);
        /// <summary>
        /// Incorrect password.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_CREATE_FAILED_WRONG_PASSWORD = new SP_SystemMessage(1300847);
        /// <summary>
        /// You do not have enough DP for conversion.
        /// </summary>
        public static readonly SP_SystemMessage STR_CONVERT_SKILL_NOT_ENOUGH_DP = new SP_SystemMessage(1300848);
        /// <summary>
        /// You must have learned the skill to activate it.
        /// </summary>
        public static readonly SP_SystemMessage STR_CRAFT_MSG_CANT_WORK = new SP_SystemMessage(1300849);
        /// <summary>
        /// That private channel does not exist.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_JOIN_FAIL_ROOM_NOT_FOUND = new SP_SystemMessage(1300851);
        /// <summary>
        /// You cannot enter the private channel as it is full.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_JOIN_FAIL_TOO_MANY_ROOM = new SP_SystemMessage(1300852);
        /// <summary>
        /// An expelled character cannot enter the same private channel again.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_JOIN_FAIL_BANNED_USER = new SP_SystemMessage(1300853);
        /// <summary>
        /// You have no authority.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_ADMIN_NO_AUTHORITY = new SP_SystemMessage(1300862);
        /// <summary>
        /// Cannot find the character in this private channel.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_MEMBER_VOID = new SP_SystemMessage(1300863);
        /// <summary>
        /// The name of that private channel is invalid.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_INVALID_CHANNEL_NAME = new SP_SystemMessage(1300868);
        /// <summary>
        /// You have been kicked out.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_KICKED_OUT = new SP_SystemMessage(1300869);
        /// <summary>
        /// The channel has been set as public.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_PROPERTYCHANGE_TOPUBLIC = new SP_SystemMessage(1300871);
        /// <summary>
        /// The channel has been set as private.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_PROPERTYCHANGE_TOPRIVATE = new SP_SystemMessage(1300872);
        /// <summary>
        /// You are not participating in any channels.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_NO_JOINED_CHATROOM = new SP_SystemMessage(1300874);
        /// <summary>
        /// /CreateChannel [ChannelName] [OptionalPassword]: Creates a private
        /// channel. /JoinChannel [ChannelName] [Password]: Enters an existing
        /// private channel. Password required if one was set. /LeaveChannel
        /// [ChannelNumber]: Leaves a private channel. /ChannelMemberInfo
        /// [ChannelNumber]: Shows who's in a channel. /ChannelInfo [ChannelNumber]:
        /// Shows information for a channel you are in. /ChannelBanInfo
        /// [ChannelNumber]: Shows who is banned from a channel. /BanFromChannel
        /// [ChannelNumber] [CharacterName]: The channel owner can permanently remove
        /// a character from the channel. /UnbanFromChannel [ChannelNumber]
        /// [CharacterName]: The channel owner can reinstate a banned character's
        /// access to a channel. /ChangeChannelLeader [ChannelNumber]
        /// [CharacterName]: The channel owner makes another character the channel
        /// owner. /ChangeChannelPassword [ChannelNumber] [Password]: The channel
        /// owner can change the password. /ChannelHelp: Shows the commands available
        /// for channels.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_HELP = new SP_SystemMessage(1300875);
        /// <summary>
        /// You cannot learn a design written in an incomprehensible language.
        /// </summary>
        public static readonly SP_SystemMessage STR_CRAFTRECIPE_RACE_CHECK = new SP_SystemMessage(1300876);
        /// <summary>
        /// An express courier has already arrived.
        /// </summary>
        public static readonly SP_SystemMessage STR_POSTMAN_ALREADY_SUMMONED = new SP_SystemMessage(1300877);
        /// <summary>
        /// Please wait for a while before you call for the courier again.
        /// </summary>
        public static readonly SP_SystemMessage STR_POSTMAN_UNABLE_IN_COOLTIME = new SP_SystemMessage(1300878);
        /// <summary>
        /// You cannot call a courierwhile flying.
        /// </summary>
        public static readonly SP_SystemMessage STR_POSTMAN_UNABLE_IN_FLIGHT = new SP_SystemMessage(1300879);
        /// <summary>
        /// You cannot call a courier here.
        /// </summary>
        public static readonly SP_SystemMessage STR_POSTMAN_UNABLE_POSITION = new SP_SystemMessage(1300880);
        /// <summary>
        /// That character does not exist.
        /// </summary>
        public static readonly SP_SystemMessage STR_BUDDYLIST_CHARACTER_NONEXISIT = new SP_SystemMessage(1300881);
        /// <summary>
        /// That person is not logged on.
        /// </summary>
        public static readonly SP_SystemMessage STR_BUDDYLIST_NO_OFFLINE_CHARACTER = new SP_SystemMessage(1300882);
        /// <summary>
        /// The character is already on your Friends List.
        /// </summary>
        public static readonly SP_SystemMessage STR_BUDDYLIST_ALREADY_IN_LIST = new SP_SystemMessage(1300883);
        /// <summary>
        /// A blocked character cannot also be a Friend.
        /// </summary>
        public static readonly SP_SystemMessage STR_BUDDYLIST_NO_BLOCKED_CHARACTER = new SP_SystemMessage(1300884);
        /// <summary>
        /// Your Friends List is full.
        /// </summary>
        public static readonly SP_SystemMessage STR_BUDDYLIST_LIST_FULL = new SP_SystemMessage(1300887);
        /// <summary>
        /// The character is not on your Friends List.
        /// </summary>
        public static readonly SP_SystemMessage STR_BUDDYLIST_NOT_IN_LIST = new SP_SystemMessage(1300889);
        /// <summary>
        /// You cannot block a character who is currently on your Friends List.
        /// </summary>
        public static readonly SP_SystemMessage STR_BLOCKLIST_NO_BUDDY = new SP_SystemMessage(1300891);
        /// <summary>
        /// That character does not exist.
        /// </summary>
        public static readonly SP_SystemMessage STR_BLOCKLIST_CHARACTER_NONEXIST = new SP_SystemMessage(1300893);
        /// <summary>
        /// That character is already blocked.
        /// </summary>
        public static readonly SP_SystemMessage STR_BLOCKLIST_ALREADY_BLOCKED = new SP_SystemMessage(1300894);
        /// <summary>
        /// Enter the name of the character you want to block.
        /// </summary>
        public static readonly SP_SystemMessage STR_BLOCKLIST_ENTER_CHARACTER_NAME = new SP_SystemMessage(1300895);
        /// <summary>
        /// The character is not blocked.
        /// </summary>
        public static readonly SP_SystemMessage STR_BLOCKLIST_NOT_IN_LIST = new SP_SystemMessage(1300897);
        /// <summary>
        /// You must level up to raise your skill level.
        /// </summary>
        public static readonly SP_SystemMessage STR_CRAFT_INFO_MAXPOINT_UP = new SP_SystemMessage(1300898);
        /// <summary>
        /// Express mail has arrived.
        /// </summary>
        public static readonly SP_SystemMessage STR_POSTMAN_NOTIFY = new SP_SystemMessage(1300899);
        /// <summary>
        /// You have been disconnected from the server.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_AUTH_CONNECTION_LOST = new SP_SystemMessage(1300902);
        /// <summary>
        /// A private channel with the same name already exists.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_ROOM_EXISTS = new SP_SystemMessage(1300903);
        /// <summary>
        /// That private channel already exists.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_CHANNEL_EXISTS = new SP_SystemMessage(1300904);
        /// <summary>
        /// You have already joined the private channel.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_ALREADY_JOINED_CHANNEL = new SP_SystemMessage(1300905);
        /// <summary>
        /// The character has been banned from this channel.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_ALREADY_BANNED_MEMBER = new SP_SystemMessage(1300906);
        /// <summary>
        /// You cannot kick yourself out of the channel.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_CANNOT_BAN_SELF = new SP_SystemMessage(1300907);
        /// <summary>
        /// You cannot nominate yourself as a room master.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_CANNOT_PROMOTE_SELF = new SP_SystemMessage(1300908);
        /// <summary>
        /// The character is not on the Ban List.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_NOT_A_BANNED_CHARACTER = new SP_SystemMessage(1300909);
        /// <summary>
        /// Your Block List is full.
        /// </summary>
        public static readonly SP_SystemMessage STR_BLOCKLIST_LIST_FULL = new SP_SystemMessage(1300912);
        /// <summary>
        /// You cannot block yourself.
        /// </summary>
        public static readonly SP_SystemMessage STR_BLOCKLIST_CANNOT_BLOCK_SELF = new SP_SystemMessage(1300913);
        /// <summary>
        /// You cannot use a Macro yet.
        /// </summary>
        public static readonly SP_SystemMessage STR_MACRO_MSG_CANNOT_READY_TO_USE = new SP_SystemMessage(1300914);
        /// <summary>
        /// The selected character is already dead.
        /// </summary>
        public static readonly SP_SystemMessage STR_BUDDYLIST_DEAD = new SP_SystemMessage(1300918);
        /// <summary>
        /// You cannot equip or remove items while in action.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANT_EQUIP_ITEM_IN_ACTION = new SP_SystemMessage(1300920);
        /// <summary>
        /// Macro: Cannot find the skill.
        /// </summary>
        public static readonly SP_SystemMessage STR_MACRO_MSG_CANNOT_FIND_SKILL = new SP_SystemMessage(1300922);
        /// <summary>
        /// There is a reply to your petition.
        /// </summary>
        public static readonly SP_SystemMessage STR_TOOLTIP_PETITION_MESSAGE_NOTICE = new SP_SystemMessage(1300924);
        /// <summary>
        /// You are in a chat with the GM.
        /// </summary>
        public static readonly SP_SystemMessage STR_PETITION_CHAT_MESSAGE = new SP_SystemMessage(1300925);
        /// <summary>
        /// Macro: Cannot find the item.
        /// </summary>
        public static readonly SP_SystemMessage STR_MACRO_MSG_CANNOT_FIND_ITEM = new SP_SystemMessage(1300926);
        /// <summary>
        /// You do not have enough Abyss Points.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_NOT_ENOUGH_ABYSSPOINT = new SP_SystemMessage(1300927);
        /// <summary>
        /// You cannot change the channel during a battle.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANT_CHANGE_CHANNEL_IN_COMBAT = new SP_SystemMessage(1300928);
        /// <summary>
        /// You cannot change the channel now.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANT_CHANGE_CHANNEL_NOW = new SP_SystemMessage(1300929);
        /// <summary>
        /// Start Punishment
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAR_PUNISH_START_TIME = new SP_SystemMessage(1300931);
        /// <summary>
        /// End Punishment
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAR_PUNISH_END_TIME = new SP_SystemMessage(1300932);
        /// <summary>
        /// Macro: There is no item registered in the Quickbar.
        /// </summary>
        public static readonly SP_SystemMessage STR_MACRO_MSG_CANNOT_FIND_SHORTCUT = new SP_SystemMessage(1300933);
        /// <summary>
        /// Macro: Cannot find the target.
        /// </summary>
        public static readonly SP_SystemMessage STR_MACRO_MSG_CANNOT_FIND_TARGET = new SP_SystemMessage(1300934);
        /// <summary>
        /// Macro: The sentence cannot be parsed.
        /// </summary>
        public static readonly SP_SystemMessage STR_MACRO_MSG_CANNOT_PARSE = new SP_SystemMessage(1300935);
        /// <summary>
        /// The channel name must be between 2 and 10 characters.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_CHANNELNAME_SIZE_LIMIT = new SP_SystemMessage(1300939);
        /// <summary>
        /// You cannot resurrect the target due to its insufficient Abyss Points.
        /// </summary>
        public static readonly SP_SystemMessage STR_ABYSS_RESURRECT_FAILED = new SP_SystemMessage(1300940);
        /// <summary>
        /// You have too few Abyss points to continue the battle.
        /// </summary>
        public static readonly SP_SystemMessage STR_ABYSS_RESURRECT = new SP_SystemMessage(1300941);
        /// <summary>
        /// The same item is already registered.
        /// </summary>
        public static readonly SP_SystemMessage STR_PERSONAL_SHOP_ALREAY_REGIST_ITEM = new SP_SystemMessage(1300942);
        /// <summary>
        /// You cannot register items in the private store while equipped with
        /// Stigma.
        /// </summary>
        public static readonly SP_SystemMessage STR_PERSONAL_SHOP_CANNOT_REGIST_DURING_STIGMA = new SP_SystemMessage(1300943);
        /// <summary>
        /// You cannot register items as you are already selling other items.
        /// </summary>
        public static readonly SP_SystemMessage STR_PERSONAL_SHOP_CANNOT_REGIST_DURING_SELLING = new SP_SystemMessage(1300944);
        /// <summary>
        /// Starting the voice chatting.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_VOICE_START_SUCCESS = new SP_SystemMessage(1300948);
        /// <summary>
        /// Failed to start the voice chatting.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_VOICE_START_FAILED = new SP_SystemMessage(1300949);
        /// <summary>
        /// Ending the voice chatting.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_VOICE_FINISH_SUCCESS = new SP_SystemMessage(1300950);
        /// <summary>
        /// Failed to end the voice chatting.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_VOICE_FINISH_FAILED = new SP_SystemMessage(1300951);
        /// <summary>
        /// You cannot use private channels before you change your Class.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_REQUIREMENT_UNFULLFILLED = new SP_SystemMessage(1300952);
        /// <summary>
        /// The password for this private channel has been removed. You can now join
        /// the channel without entering the password.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_ROOM_PASSWORD_DELETED = new SP_SystemMessage(1300955);
        /// <summary>
        /// You can only send mails to other users of your race.
        /// </summary>
        public static readonly SP_SystemMessage STR_MAIL_MSG_DIFFERENT_RACE = new SP_SystemMessage(1300958);
        /// <summary>
        /// You cannot fly in this area.
        /// </summary>
        public static readonly SP_SystemMessage STR_FLYING_FORBIDDEN_ZONE = new SP_SystemMessage(1300959);
        /// <summary>
        /// You cannot fly in this area.
        /// </summary>
        public static readonly SP_SystemMessage STR_FLYING_FORBIDDEN_HERE = new SP_SystemMessage(1300960);
        /// <summary>
        /// Flight cooldown time has not expired yet.
        /// </summary>
        public static readonly SP_SystemMessage STR_FLYING_TIME_NOT_READY = new SP_SystemMessage(1300961);
        /// <summary>
        /// Your petition is being processed.
        /// </summary>
        public static readonly SP_SystemMessage STR_PETITION_OPEN_MESSAGE = new SP_SystemMessage(1300962);
        /// <summary>
        /// Some options are applied when the game is restarted.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_APPLY_OPTION_WHEN_RESTART = new SP_SystemMessage(1300963);
        /// <summary>
        /// You cannot use special characters in channel name and password.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_INVALID_CHANNEL_NAME_SPECIAL_LETTER = new SP_SystemMessage(1300964);
        /// <summary>
        /// There is not enough room in the alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_INVITE_FAILED_NOT_ENOUGH_SLOT = new SP_SystemMessage(1300975);
        /// <summary>
        /// You have no authority in the alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_RIGHT_NOT_HAVE = new SP_SystemMessage(1300976);
        /// <summary>
        /// You have left the alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_LEAVE_ME = new SP_SystemMessage(1300977);
        /// <summary>
        /// The alliance has disbanded due to a lack of members.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_DISPERSED = new SP_SystemMessage(1300983);
        /// <summary>
        /// You have failed to change the alliance group as another person is already
        /// trying to change it. Please try again later.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_GROUP_FAILED_ALREADY_CHANGED = new SP_SystemMessage(1300987);
        /// <summary>
        /// You have failed to change the group because there was no group to change.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_GROUP_FAILED_ALREADY_LEAVE = new SP_SystemMessage(1300988);
        /// <summary>
        /// Checking the readiness of the alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_CHECK_START = new SP_SystemMessage(1300989);
        /// <summary>
        /// All alliance members are ready.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_CHECK_COMPLETE = new SP_SystemMessage(1300991);
        /// <summary>
        /// Currently Absent:
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_CHECK_OUT = new SP_SystemMessage(1300992);
        /// <summary>
        /// Ready:
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_CHECK_READY = new SP_SystemMessage(1300993);
        /// <summary>
        /// Not Ready:
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_CHECK_DENIED = new SP_SystemMessage(1300994);
        /// <summary>
        /// You cancelled the request to check the readiness of the alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_CHECK_CANCEL = new SP_SystemMessage(1300995);
        /// <summary>
        /// You cannot invite any more members to the alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_CANT_ADD_NEW_MEMBER = new SP_SystemMessage(1300996);
        /// <summary>
        /// Only the alliance Captain can make another person the Captain.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_ONLY_LEADER_CAN_CHANGE_LEADER = new SP_SystemMessage(1300997);
        /// <summary>
        /// You are now the alliance captain.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_YOU_BECOME_NEW_LEADER = new SP_SystemMessage(1300999);
        /// <summary>
        /// Only the alliance captain can change the item distribution method.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_ONLY_LEADER_CAN_CHANGE_LOOTING = new SP_SystemMessage(1301000);
        /// <summary>
        /// The item distribution method of the alliance has been changed to Manual.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_LOOTING_CHANGED_TO_MANUAL = new SP_SystemMessage(1301001);
        /// <summary>
        /// The item distribution method of the alliance has been changed to Auto.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_LOOTING_CHANGED_TO_AUTO = new SP_SystemMessage(1301002);
        /// <summary>
        /// There is no target to invite to the alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_NO_USER_TO_INVITE = new SP_SystemMessage(1301003);
        /// <summary>
        /// Only the alliance Captain and vice Captain can invite people to the
        /// alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_ONLY_LEADER_CAN_INVITE = new SP_SystemMessage(1301004);
        /// <summary>
        /// You cannot invite yourself to the alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_CAN_NOT_INVITE_SELF = new SP_SystemMessage(1301006);
        /// <summary>
        /// You cannot issue invitations while you are dead.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_CANT_INVITE_WHEN_DEAD = new SP_SystemMessage(1301007);
        /// <summary>
        /// The selected alliance member is currently offline.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_OFFLINE_MEMBER = new SP_SystemMessage(1301008);
        /// <summary>
        /// Only the alliance captain can kick out a member.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_ONLY_LEADER_CAN_BANISH = new SP_SystemMessage(1301009);
        /// <summary>
        /// You have been kicked out of the alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_YOU_ARE_BANISHED = new SP_SystemMessage(1301010);
        /// <summary>
        /// The alliance has been disbanded.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_IS_DISPERSED = new SP_SystemMessage(1301011);
        /// <summary>
        /// You are not in an alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_YOU_ARE_NOT_FORCE_MEMBER = new SP_SystemMessage(1301015);
        /// <summary>
        /// You are not an alliance member.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_NOT_FORCE_MEMBER = new SP_SystemMessage(1301016);
        /// <summary>
        /// The rare item distribution method of the alliance has been changed to
        /// Free-for-All.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_RARE_LOOTING_CHANGED_TO_MANUAL = new SP_SystemMessage(1301022);
        /// <summary>
        /// The rare item distribution method of the alliance has been changed to
        /// Auto.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_RARE_LOOTING_CHANGED_TO_AUTO = new SP_SystemMessage(1301023);
        /// <summary>
        /// The rare item distribution method of the alliance has been changed to
        /// Dice Roll.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_RARE_LOOTING_CHANGED_TO_DICE = new SP_SystemMessage(1301024);
        /// <summary>
        /// An alliance member cannot be kicked out before the items have been
        /// distributed.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_CANNOT_BANISH_ITEMPOOL_NOT_EMPTY = new SP_SystemMessage(1301025);
        /// <summary>
        /// You can roll the dice once more if the rolled number is less than 100.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_ITEM_DICE_AGAIN = new SP_SystemMessage(1301027);
        /// <summary>
        /// The item distribution method of the alliance has been changed to
        /// Free-for-All.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_LOOTING_CHANGED_TO_FREEFORALL = new SP_SystemMessage(1301028);
        /// <summary>
        /// The item distribution method of the alliance has been changed to
        /// Round-robin.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_LOOTING_CHANGED_TO_ROUNDROBIN = new SP_SystemMessage(1301029);
        /// <summary>
        /// The item distribution method of the alliance has been changed to Captain.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_LOOTING_CHANGED_TO_LEADERONLY = new SP_SystemMessage(1301030);
        /// <summary>
        /// You cannot fly while you are banned from flying.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANT_FLY_NOW_DUE_TO_NOFLY = new SP_SystemMessage(1301032);
        /// <summary>
        /// The Dredgion has disgorged a horde of Balaur troopers.
        /// </summary>
        public static readonly SP_SystemMessage STR_ABYSS_CARRIER_DROP_DRAGON = new SP_SystemMessage(1301042);
        /// <summary>
        /// The Balaur Teleport Raiders appeared.
        /// </summary>
        public static readonly SP_SystemMessage STR_ABYSS_WARP_DRAGON = new SP_SystemMessage(1301043);
        /// <summary>
        /// A dredgion has appeared.
        /// </summary>
        public static readonly SP_SystemMessage STR_ABYSS_CARRIER_SPAWN = new SP_SystemMessage(1301044);
        /// <summary>
        /// Cannot find the target to use the item.
        /// </summary>
        public static readonly SP_SystemMessage STR_ITEM_CANT_FIND_VALID_TARGET = new SP_SystemMessage(1301045);
        /// <summary>
        /// The Castle Gate is under attack.
        /// </summary>
        public static readonly SP_SystemMessage STR_ABYSS_DOOR_ATTACKED = new SP_SystemMessage(1301050);
        /// <summary>
        /// The Castle Gate is in danger.
        /// </summary>
        public static readonly SP_SystemMessage STR_ABYSS_DOOR_ATSTAKE = new SP_SystemMessage(1301051);
        /// <summary>
        /// The Aetheric Field Generator is under attack.
        /// </summary>
        public static readonly SP_SystemMessage STR_ABYSS_SHIELD_ATTACKED = new SP_SystemMessage(1301052);
        /// <summary>
        /// The Gate Guardian Stone is under attack.
        /// </summary>
        public static readonly SP_SystemMessage STR_ABYSS_REPAIR_ATTACKED = new SP_SystemMessage(1301053);
        /// <summary>
        /// The Guardian General is under attack.
        /// </summary>
        public static readonly SP_SystemMessage STR_ABYSS_BOSS_ATTACKED = new SP_SystemMessage(1301055);
        /// <summary>
        /// You cannot start gliding as you are moving too slowly.
        /// </summary>
        public static readonly SP_SystemMessage STR_GLIDE_NOT_ENOUGH_SPEED_FOR_GLIDE = new SP_SystemMessage(1301056);
        /// <summary>
        /// You cannot start gliding while in an Altered State.
        /// </summary>
        public static readonly SP_SystemMessage STR_GLIDE_CANNOT_GLIDE_ABNORMAL_STATUS = new SP_SystemMessage(1301057);
        /// <summary>
        /// You cannot change to the combat mode while gliding.
        /// </summary>
        public static readonly SP_SystemMessage STR_GLIDE_CANNOT_GLIDE_COMBAT_MODE = new SP_SystemMessage(1301058);
        /// <summary>
        /// You can glide when you become a Daeva.
        /// </summary>
        public static readonly SP_SystemMessage STR_GLIDE_ONLY_DEVA_CAN = new SP_SystemMessage(1301059);
        /// <summary>
        /// You cannot appoint any more vice captains. The alliance can have a
        /// maximum of 4.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_CANNOT_PROMOTE_MANAGER = new SP_SystemMessage(1301061);
        /// <summary>
        /// You are already under the same effect.
        /// </summary>
        public static readonly SP_SystemMessage STR_ITEM_SAME_EFFECT_ALREADY_TAKEN = new SP_SystemMessage(1301063);
        /// <summary>
        /// You are currently unable to chat.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_DISABLED = new SP_SystemMessage(1310000);
        /// <summary>
        /// You are unable to chat for 2 minutes as you interrupted the game play
        /// through unnecessary chatting.
        /// </summary>
        public static readonly SP_SystemMessage STR_FLOODING = new SP_SystemMessage(1310001);
        /// <summary>
        /// You have too many users blocked from chatting with you.
        /// </summary>
        public static readonly SP_SystemMessage STR_TOO_MANY_EXCLUDE = new SP_SystemMessage(1310003);
        /// <summary>
        /// The NPC server is down. Please restore it soon.
        /// </summary>
        public static readonly SP_SystemMessage STR_NPC_SERVER_DOWN = new SP_SystemMessage(1310005);
        /// <summary>
        /// The connection with the cache server has been severed. Please restore it
        /// soon.
        /// </summary>
        public static readonly SP_SystemMessage STR_CACHE_SERVER_DOWN = new SP_SystemMessage(1310006);
        /// <summary>
        /// The connection with the authorization server has been severed. Please
        /// restore it soon.
        /// </summary>
        public static readonly SP_SystemMessage STR_AUTH_SERVER_DOWN = new SP_SystemMessage(1310007);
        /// <summary>
        /// The connection with the ittem billing server has been severed. Please
        /// restore it soon.
        /// </summary>
        public static readonly SP_SystemMessage STR_ITEM_BILLING_SERVER_DOWN = new SP_SystemMessage(1310008);
        /// <summary>
        /// This is an Assist Target Key. Use it after you have selected a target.
        /// </summary>
        public static readonly SP_SystemMessage STR_ASSISTKEY_THIS_IS_ASSISTKEY = new SP_SystemMessage(1310010);
        /// <summary>
        /// Please use the right NPC for your race to register items.
        /// </summary>
        public static readonly SP_SystemMessage STR_VENDOR_RACECHECK = new SP_SystemMessage(1310011);
        /// <summary>
        /// You cannot chat while you are dead.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_CHAT_AT_DIE = new SP_SystemMessage(1310012);
        /// <summary>
        /// An error has occurred while restoring the login list on the Billing
        /// server.
        /// </summary>
        public static readonly SP_SystemMessage STR_KICK_BILLGATES_ERROR = new SP_SystemMessage(1310014);
        /// <summary>
        /// A dual login error has occurred while trying to enter the world.
        /// </summary>
        public static readonly SP_SystemMessage STR_KICK_DUAL_LOGIN_ON_ABOUT_TO_PLAY = new SP_SystemMessage(1310015);
        /// <summary>
        /// Your account has been banned.
        /// </summary>
        public static readonly SP_SystemMessage STR_KICK_BANNED = new SP_SystemMessage(1310016);
        /// <summary>
        /// You have been disconnected from the server.
        /// </summary>
        public static readonly SP_SystemMessage STR_KICK_CHARACTER = new SP_SystemMessage(1310017);
        /// <summary>
        /// Your World access time limit has been exceeded.
        /// </summary>
        public static readonly SP_SystemMessage STR_KICK_ABOUT_TO_PLAY_TIMER_EXPIRED = new SP_SystemMessage(1310018);
        /// <summary>
        /// The requested target no longer exists.
        /// </summary>
        public static readonly SP_SystemMessage STR_SEARCH_NOT_EXIST = new SP_SystemMessage(1310019);
        /// <summary>
        /// The user you requested is currently offline.
        /// </summary>
        public static readonly SP_SystemMessage STR_SEARCH_DISCONNECT = new SP_SystemMessage(1310020);
        /// <summary>
        /// Only Daevas can use that.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_NOT_USE_GROUPGATE_BEFORE_CHANGE_CLASS = new SP_SystemMessage(1310021);
        /// <summary>
        /// You do not have enough credit left in the account.
        /// </summary>
        public static readonly SP_SystemMessage STR_LOGIN_ERROR_NOT_PAID = new SP_SystemMessage(1310022);
        /// <summary>
        /// Invalid session info.
        /// </summary>
        public static readonly SP_SystemMessage STR_LOGIN_ERROR_INVALID_SESSION = new SP_SystemMessage(1310023);
        /// <summary>
        /// The server list info in the server is incorrect.
        /// </summary>
        public static readonly SP_SystemMessage STR_LOGIN_ERROR_SERVERLIST_INCORRECT = new SP_SystemMessage(1310024);
        /// <summary>
        /// Failed to create the character due to a World DB error.
        /// </summary>
        public static readonly SP_SystemMessage STR_LOGIN_ERROR_WORLD_DB_FAIL = new SP_SystemMessage(1310025);
        /// <summary>
        /// You are disconnected from the game server.
        /// </summary>
        public static readonly SP_SystemMessage STR_ERROR_WORLD_CONNECTION_LOST = new SP_SystemMessage(1310026);
        /// <summary>
        /// Failed to connect to the game server.
        /// </summary>
        public static readonly SP_SystemMessage STR_ERROR_WORLD_CONNECTION_FAIL = new SP_SystemMessage(1310027);
        /// <summary>
        /// The client version is not compatible with the game server.
        /// </summary>
        public static readonly SP_SystemMessage STR_ERROR_WORLD_VERSION_FAIL = new SP_SystemMessage(1310028);
        /// <summary>
        /// Characters of different races exist in the same server.
        /// </summary>
        public static readonly SP_SystemMessage STR_ERROR_WORLD_HAS_MULTIPLE_RACE = new SP_SystemMessage(1310029);
        /// <summary>
        /// The NPC script version is not compatible with the game server.
        /// </summary>
        public static readonly SP_SystemMessage STR_ERROR_NPC_SCRIPT_VERSION_FAIL = new SP_SystemMessage(1310030);
        /// <summary>
        /// An unknown error has occurred while checking the game server version.
        /// </summary>
        public static readonly SP_SystemMessage STR_ERROR_UNKNOWN_VERSION_FAIL = new SP_SystemMessage(1310031);
        /// <summary>
        /// Failed to delete the character.
        /// </summary>
        public static readonly SP_SystemMessage STR_LOGIN_ERROR_DEL_CHAR_FAIL = new SP_SystemMessage(1310032);
        /// <summary>
        /// Cannot connect to the login server.
        /// </summary>
        public static readonly SP_SystemMessage STR_LOGIN_ERROR_CONNECTION_FAIL = new SP_SystemMessage(1310033);
        /// <summary>
        /// That character does not exist.
        /// </summary>
        public static readonly SP_SystemMessage STR_LOGIN_ERROR_CHAR_NOT_EXIST = new SP_SystemMessage(1310034);
        /// <summary>
        /// That character is already set to be deleted.
        /// </summary>
        public static readonly SP_SystemMessage STR_LOGIN_ERROR_CHAR_ALREADY_DELETED = new SP_SystemMessage(1310035);
        /// <summary>
        /// Failed to create the character.
        /// </summary>
        public static readonly SP_SystemMessage STR_LOGIN_ERROR_FAILED_TO_CREATE_CHAR = new SP_SystemMessage(1310036);
        /// <summary>
        /// A character with that name already exists.
        /// </summary>
        public static readonly SP_SystemMessage STR_LOGIN_ERROR_CHARACTER_EXIST = new SP_SystemMessage(1310037);
        /// <summary>
        /// You cannot create any more characters on this server.
        /// </summary>
        public static readonly SP_SystemMessage STR_LOGIN_ERROR_NO_AVAILABLE_SLOT = new SP_SystemMessage(1310038);
        /// <summary>
        /// Invalid server ID.
        /// </summary>
        public static readonly SP_SystemMessage STR_LOGIN_ERROR_INVALID_SERVERID = new SP_SystemMessage(1310039);
        /// <summary>
        /// Too many users on the game server. You cannot access the game.
        /// </summary>
        public static readonly SP_SystemMessage STR_LOGIN_ERROR_TOO_MANY_USER = new SP_SystemMessage(1310040);
        /// <summary>
        /// The game server memory is full. You cannot access the game.
        /// </summary>
        public static readonly SP_SystemMessage STR_LOGIN_ERROR_OUT_OF_MEMORY = new SP_SystemMessage(1310041);
        /// <summary>
        /// The selected character is already playing on the selected server.
        /// </summary>
        public static readonly SP_SystemMessage STR_LOGIN_ERROR_ALREADY_PLAYING = new SP_SystemMessage(1310042);
        /// <summary>
        /// You cannot create any more characters on that account.
        /// </summary>
        public static readonly SP_SystemMessage STR_LOGIN_ERROR_MAX_CHAR_COUNT = new SP_SystemMessage(1310043);
        /// <summary>
        /// Invalid character name.
        /// </summary>
        public static readonly SP_SystemMessage STR_LOGIN_ERROR_INVALID_NAME = new SP_SystemMessage(1310044);
        /// <summary>
        /// Invalid character gender.
        /// </summary>
        public static readonly SP_SystemMessage STR_LOGIN_ERROR_INVALID_GENDER = new SP_SystemMessage(1310045);
        /// <summary>
        /// Invalid character class.
        /// </summary>
        public static readonly SP_SystemMessage STR_LOGIN_ERROR_INVALID_CLASS = new SP_SystemMessage(1310046);
        /// <summary>
        /// The game server is down.
        /// </summary>
        public static readonly SP_SystemMessage STR_LOGIN_ERROR_SERVER_DOWN = new SP_SystemMessage(1310047);
        /// <summary>
        /// The Billing server is down.
        /// </summary>
        public static readonly SP_SystemMessage STR_LOGIN_ERROR_BILLGATES_DOWN = new SP_SystemMessage(1310048);
        /// <summary>
        /// Internal game server error
        /// </summary>
        public static readonly SP_SystemMessage STR_LOGIN_ERROR_INTERNAL_SERVER_ERROR = new SP_SystemMessage(1310049);
        /// <summary>
        /// You have been disconnected from the server by request of the PlayNC
        /// Homepage.
        /// </summary>
        public static readonly SP_SystemMessage STR_L2AUTH_S_KICKED_BY_WEB = new SP_SystemMessage(1310050);
        /// <summary>
        /// You are not old enough to play the game.
        /// </summary>
        public static readonly SP_SystemMessage STR_L2AUTH_S_UNDER_AGE = new SP_SystemMessage(1310051);
        /// <summary>
        /// Double login attempts have been detected.
        /// </summary>
        public static readonly SP_SystemMessage STR_L2AUTH_S_KICKED_DOUBLE_LOGIN = new SP_SystemMessage(1310052);
        /// <summary>
        /// You are already logged in.
        /// </summary>
        public static readonly SP_SystemMessage STR_L2AUTH_S_ALREADY_PLAY_GAME = new SP_SystemMessage(1310053);
        /// <summary>
        /// Sorry, the queue is full. Please try another server.
        /// </summary>
        public static readonly SP_SystemMessage STR_L2AUTH_S_LIMIT_EXCEED = new SP_SystemMessage(1310054);
        /// <summary>
        /// The server is currently unavailable. Please try again later.
        /// </summary>
        public static readonly SP_SystemMessage STR_L2AUTH_S_SEVER_CHECK = new SP_SystemMessage(1310055);
        /// <summary>
        /// Please login to the game after you have changed your password.
        /// </summary>
        public static readonly SP_SystemMessage STR_L2AUTH_S_MODIFY_PASSWORD = new SP_SystemMessage(1310056);
        /// <summary>
        /// Either the usage period has expired or we are experiencing a temporary
        /// connection difficulty. For more information, please contact the
        /// administrators or our customer center.
        /// </summary>
        public static readonly SP_SystemMessage STR_L2AUTH_S_NOT_PAID = new SP_SystemMessage(1310057);
        /// <summary>
        /// You have used up your allocated time and there is no time left on this
        /// account.
        /// </summary>
        public static readonly SP_SystemMessage STR_L2AUTH_S_NO_SPECIFICTIME = new SP_SystemMessage(1310058);
        /// <summary>
        /// System error.
        /// </summary>
        public static readonly SP_SystemMessage STR_L2AUTH_S_SYSTEM_ERROR = new SP_SystemMessage(1310059);
        /// <summary>
        /// You cannot open a private store in the arena.
        /// </summary>
        public static readonly SP_SystemMessage STR_PvPZONE_CANNOT_OPEN_MARKET = new SP_SystemMessage(1310060);
        /// <summary>
        /// You cannot continue unless you stop flying.
        /// </summary>
        public static readonly SP_SystemMessage STR_QUEST_CANNOT_PROCESS_IN_FLIGHT = new SP_SystemMessage(1310061);
        /// <summary>
        /// A one-way Rift into Asmodae has appeared.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DARK_SIDE_DIRECT_PORTAL_OPEN = new SP_SystemMessage(1320001);
        /// <summary>
        /// Someone is already gathering it.
        /// </summary>
        public static readonly SP_SystemMessage STR_GATHER_OUCCPIED_BY_OTHER = new SP_SystemMessage(1330000);
        /// <summary>
        /// You are too far from the object to gather it.
        /// </summary>
        public static readonly SP_SystemMessage STR_GATHER_TOO_FAR_FROM_GATHER_SOURCE = new SP_SystemMessage(1330002);
        /// <summary>
        /// You cannot gather as there are obstacles blocking the way.
        /// </summary>
        public static readonly SP_SystemMessage STR_GATHER_OBSTACLE_EXIST = new SP_SystemMessage(1330003);
        /// <summary>
        /// You do not have the basic gathering tools.
        /// </summary>
        public static readonly SP_SystemMessage STR_GATHER_NO_TOOL_1_BASIC = new SP_SystemMessage(1330006);
        /// <summary>
        /// You do not have the harvesting tools.
        /// </summary>
        public static readonly SP_SystemMessage STR_GATHER_NO_TOOL_2_GATHER = new SP_SystemMessage(1330007);
        /// <summary>
        /// You do not have the mining tools.
        /// </summary>
        public static readonly SP_SystemMessage STR_GATHER_NO_TOOL_3_MINING = new SP_SystemMessage(1330008);
        /// <summary>
        /// You do not have the fishing tools.
        /// </summary>
        public static readonly SP_SystemMessage STR_GATHER_NO_TOOL_4_FISHING = new SP_SystemMessage(1330009);
        /// <summary>
        /// You do not have the forestry tools.
        /// </summary>
        public static readonly SP_SystemMessage STR_GATHER_NO_TOOL_5_FORESTRY = new SP_SystemMessage(1330010);
        /// <summary>
        /// You have stopped gathering.
        /// </summary>
        public static readonly SP_SystemMessage STR_GATHER_CANCEL_1_BASIC = new SP_SystemMessage(1330026);
        /// <summary>
        /// You have stopped harvesting.
        /// </summary>
        public static readonly SP_SystemMessage STR_GATHER_CANCEL_2_GATHER = new SP_SystemMessage(1330027);
        /// <summary>
        /// You have stopped mining.
        /// </summary>
        public static readonly SP_SystemMessage STR_GATHER_CANCEL_3_MINING = new SP_SystemMessage(1330028);
        /// <summary>
        /// You have stopped fishing.
        /// </summary>
        public static readonly SP_SystemMessage STR_GATHER_CANCEL_4_FISHING = new SP_SystemMessage(1330029);
        /// <summary>
        /// You have stopped felling.
        /// </summary>
        public static readonly SP_SystemMessage STR_GATHER_CANCEL_5_FORESTRY = new SP_SystemMessage(1330030);
        /// <summary>
        /// You must be equipped with the basic gathering tools.
        /// </summary>
        public static readonly SP_SystemMessage STR_GATHER_EQUIP_1_BASIC = new SP_SystemMessage(1330031);
        /// <summary>
        /// You must be equipped with a hoe.
        /// </summary>
        public static readonly SP_SystemMessage STR_GATHER_EQUIP_2_GATHER = new SP_SystemMessage(1330032);
        /// <summary>
        /// You must be equipped with a pick.
        /// </summary>
        public static readonly SP_SystemMessage STR_GATHER_EQUIP_3_MINING = new SP_SystemMessage(1330033);
        /// <summary>
        /// You must be equipped with a fishing rod.
        /// </summary>
        public static readonly SP_SystemMessage STR_GATHER_EQUIP_4_FISHING = new SP_SystemMessage(1330034);
        /// <summary>
        /// You must be equipped with an axe.
        /// </summary>
        public static readonly SP_SystemMessage STR_GATHER_EQUIP_5_FORESTRY = new SP_SystemMessage(1330035);
        /// <summary>
        /// You must have at least one free space in your cube to gather.
        /// </summary>
        public static readonly SP_SystemMessage STR_GATHER_INVENTORY_IS_FULL = new SP_SystemMessage(1330036);
        /// <summary>
        /// You must have at least one free space in your cube to craft.
        /// </summary>
        public static readonly SP_SystemMessage STR_COMBINE_INVENTORY_IS_FULL = new SP_SystemMessage(1330037);
        /// <summary>
        /// You cannot craft while in an altered state.
        /// </summary>
        public static readonly SP_SystemMessage STR_COMBINE_CAN_NOT_COMBINE_WHILE_IN_ABNORMAL_STATE = new SP_SystemMessage(1330038);
        /// <summary>
        /// You are already crafting.
        /// </summary>
        public static readonly SP_SystemMessage STR_COMBINE_ALREADY_COMBINING = new SP_SystemMessage(1330039);
        /// <summary>
        /// Cannot find the design.
        /// </summary>
        public static readonly SP_SystemMessage STR_COMBINE_CAN_NOT_FIND_RECIPE = new SP_SystemMessage(1330043);
        /// <summary>
        /// You cannot craft as you do not have a required item.
        /// </summary>
        public static readonly SP_SystemMessage STR_COMBINE_NO_COMPONENT_ITEM_IN_RECIPE = new SP_SystemMessage(1330045);
        /// <summary>
        /// You stopped crafting.
        /// </summary>
        public static readonly SP_SystemMessage STR_COMBINE_CANCEL = new SP_SystemMessage(1330051);
        /// <summary>
        /// You cannot start crafting as there are obstacles blocking the way.
        /// </summary>
        public static readonly SP_SystemMessage STR_CRAFT_OBSTACLE_EXIST = new SP_SystemMessage(1330055);
        /// <summary>
        /// You cannot craft while in combat.
        /// </summary>
        public static readonly SP_SystemMessage STR_CRAFT_DISABLED_IN_COMBAT_MODE = new SP_SystemMessage(1330056);
        /// <summary>
        /// As you cannot craft while in combat mode, it will be closed
        /// automatically.
        /// </summary>
        public static readonly SP_SystemMessage STR_CRAFT_CLOSED_FOR_COMBAT_MODE = new SP_SystemMessage(1330057);
        /// <summary>
        /// You have gathered successfully.
        /// </summary>
        public static readonly SP_SystemMessage STR_GATHERING_SUCCESS_GETEXP = new SP_SystemMessage(1330058);
        /// <summary>
        /// You have crafted successfully.
        /// </summary>
        public static readonly SP_SystemMessage STR_CRAFT_SUCCESS_GETEXP = new SP_SystemMessage(1330059);
        /// <summary>
        /// You have already learned this design.
        /// </summary>
        public static readonly SP_SystemMessage STR_CRAFT_RECIPE_LEARNED_ALREADY = new SP_SystemMessage(1330060);
        /// <summary>
        /// You cannot learn the design because your skill level is not high enough.
        /// </summary>
        public static readonly SP_SystemMessage STR_CRAFT_RECIPE_CANT_LEARN_SKILLPOINT = new SP_SystemMessage(1330063);
        /// <summary>
        /// Only Daevas can craft it.
        /// </summary>
        public static readonly SP_SystemMessage STR_CRAFT_MSG_CAN_WORK_ONLY_DEVA = new SP_SystemMessage(1330065);
        /// <summary>
        /// You are a Daeva now. Leave this resource for Humans to use.
        /// </summary>
        public static readonly SP_SystemMessage STR_GATHER_INCORRECT_SKILL = new SP_SystemMessage(1330066);
        /// <summary>
        /// You cannot be promoted any more.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_COMBINE_CBT_CAP = new SP_SystemMessage(1330069);
        /// <summary>
        /// You cannot be promoted any more.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GATHER_CBT_CAP = new SP_SystemMessage(1330070);
        /// <summary>
        /// You cannot gather while afflicted with an altered state.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_NOT_EXTRACT_GATHER_WHILE_IN_ABNORMAL_STATE = new SP_SystemMessage(1330071);
        /// <summary>
        /// You cannot gather while in the current stance.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_NOT_EXTRACT_GATHER_WHILE_IN_CURRENT_STANCE = new SP_SystemMessage(1330072);
        /// <summary>
        /// You cannot gather while in the current position.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_NOT_EXTRACT_GATHER_IN_CURRENT_POSITION = new SP_SystemMessage(1330073);
        /// <summary>
        /// Someone else is gathering that object.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXTRACT_GATHER_OCCUPIED_BY_OTHER = new SP_SystemMessage(1330074);
        /// <summary>
        /// You are too far from the target to gather it.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXTRACT_GATHER_TOO_FAR_FROM_GATHER_SOURCE = new SP_SystemMessage(1330075);
        /// <summary>
        /// You cannot gather because an obstacle is in the way.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXTRACT_GATHER_OBSTACLE_EXIST = new SP_SystemMessage(1330076);
        /// <summary>
        /// You have stopped gathering.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXTRACT_GATHER_CANCEL_1_BASIC = new SP_SystemMessage(1330080);
        /// <summary>
        /// You cannot gather unless there is at least one free space in your cube.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXTRACT_GATHER_INVENTORY_IS_FULL = new SP_SystemMessage(1330081);
        /// <summary>
        /// You have gained experience from gathering.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXTRACT_GATHERING_SUCCESS_GETEXP = new SP_SystemMessage(1330082);
        /// <summary>
        /// You cannot use the item until its gathering timer expires.
        /// </summary>
        public static readonly SP_SystemMessage STR_EXTRACT_GATHERING_CANT_USE_UNTIL_DELAY_TIME = new SP_SystemMessage(1330083);
        /// <summary>
        /// You have died.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_COMBAT_MY_DEATH = new SP_SystemMessage(1340000);
        /// <summary>
        /// You cannot close the Craft window while crafting.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANT_CLOSE_MAKING_DIALOG_DURING_COMBINE = new SP_SystemMessage(1390105);
        /// <summary>
        /// You cannot change target while crafting.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANT_SELECT_TARGET_DURING_COMBINE = new SP_SystemMessage(1390106);
        /// <summary>
        /// You cannot open a private store while fighting.
        /// </summary>
        public static readonly SP_SystemMessage STR_PERSONAL_SHOP_DISABLED_IN_EXCHANGE = new SP_SystemMessage(1390107);
        /// <summary>
        /// Group members cannot organize an alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PARTY_MEMBER_CANT_ORGANIZE_FORCE = new SP_SystemMessage(1390108);
        /// <summary>
        /// You cannot organize an alliance by inviting your own group members.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANT_ORGANIZE_FORCE_INVITED_PARTY_MEMBER = new SP_SystemMessage(1390109);
        /// <summary>
        /// Please select a target.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_NEED_TARGET = new SP_SystemMessage(1390110);
        /// <summary>
        /// Invalid name.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_NOT_CORRECT_CHAR_NAME = new SP_SystemMessage(1390111);
        /// <summary>
        /// The character name does not exist. Please check the recipient again.
        /// </summary>
        public static readonly SP_SystemMessage STR_MAIL_MSG_RECIPIENT_UNKNOWN = new SP_SystemMessage(1390112);
        /// <summary>
        /// A reply to your petition has arrived.
        /// </summary>
        public static readonly SP_SystemMessage STR_PETITION_GOT_MESSAGE = new SP_SystemMessage(1390123);
        /// <summary>
        /// You did not set Your Note.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_NOSET_TODAY_WORDS = new SP_SystemMessage(1390125);
        /// <summary>
        /// Your Note has been cleared.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CLEAR_TODAY_WORDS = new SP_SystemMessage(1390126);
        /// <summary>
        /// You did not set the Legion Announcement.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_NOSET_GUILD_NOTICE = new SP_SystemMessage(1390127);
        /// <summary>
        /// Legion Announcement has been cleared.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CLEAR_GUILD_NOTICE = new SP_SystemMessage(1390128);
        /// <summary>
        /// You did not set the Self Intro.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_NOSET_GUILD_MEMBER_INTRO = new SP_SystemMessage(1390129);
        /// <summary>
        /// Your Self Intro has been cleared.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CLEAR_GUILD_MEMBER_INTRO = new SP_SystemMessage(1390130);
        /// <summary>
        /// You have no authority to modify the Legion emblem.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CHANGE_EMBLEM_DONT_HAVE_RIGHT = new SP_SystemMessage(1390136);
        /// <summary>
        /// The Legion emblem has been changed.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CHANGE_EMBLEM = new SP_SystemMessage(1390137);
        /// <summary>
        /// Please enter the name of the member to change the rank.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CHANGE_MEMBER_RANK_NO_NAME = new SP_SystemMessage(1390138);
        /// <summary>
        /// The rank to change is incorrect.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_CHANGE_MEMBER_RANK_INCORRECT_RIGHT = new SP_SystemMessage(1390139);
        /// <summary>
        /// You cannot use a Rift while flying.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_DIRECT_PORTAL_WHILE_FLYING = new SP_SystemMessage(1390140);
        /// <summary>
        /// You are Tired, and the XP or item rewards gained are reduced to 50% of
        /// normal. Please log out and take a break for your health.
        /// </summary>
        public static readonly SP_SystemMessage STR_TIRED_REMAIN_PLAYTIME = new SP_SystemMessage(1390143);
        /// <summary>
        /// You are Exhausted, and the XP or item rewards gained are reduced to 0%.
        /// Please log out and take a break for your health. It will be returned to
        /// normal when the accumulated logout time reaches 5 hours.
        /// </summary>
        public static readonly SP_SystemMessage STR_PENALTY_REMAIN_PLAYTIME = new SP_SystemMessage(1390144);
        /// <summary>
        /// You do not have enough Kinah to pay the fee.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_SEND_MAIL_NOT_ENOUGH_FEE = new SP_SystemMessage(1390147);
        /// <summary>
        /// You do not have the authority to use the Alert Chat.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_NO_AUTHORITY = new SP_SystemMessage(1390148);
        /// <summary>
        /// You do not have enough space in the inventory.
        /// </summary>
        public static readonly SP_SystemMessage STR_WAREHOUSE_FULL_INVENTORY = new SP_SystemMessage(1390149);
        /// <summary>
        /// You cannot use items while crafting.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANNOT_USE_ITEM_DURING_COMBINE = new SP_SystemMessage(1390150);
        /// <summary>
        /// You cannot use the entrance to the enemy territory.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANNOT_TELEPORT_OPPOSITE_RACIAL = new SP_SystemMessage(1390151);
        /// <summary>
        /// You must first complete the Abyss Entry Quest.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANNOT_TELEPORT_TO_ABYSS = new SP_SystemMessage(1390152);
        /// <summary>
        /// You cannot use the skill in the current form.
        /// </summary>
        public static readonly SP_SystemMessage STR_SKILL_CAN_NOT_CAST_IN_THIS_FORM = new SP_SystemMessage(1390154);
        /// <summary>
        /// You could not remove the skill effect as your Dispel skill level is too
        /// low.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_NOT_ENOUGH_DISPELLEVEL = new SP_SystemMessage(1390156);
        /// <summary>
        /// You could not remove all the skill effects as you do not have sufficient
        /// Dispel skill count.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_NOT_ENOUGH_DISPELCOUNT = new SP_SystemMessage(1390157);
        /// <summary>
        /// The Kisk you registered as a resurrection bind point has been destroyed.
        /// </summary>
        public static readonly SP_SystemMessage STR_BINDSTONE_DESTROYED = new SP_SystemMessage(1390158);
        /// <summary>
        /// You registered the current location as a resurrection bind point.
        /// </summary>
        public static readonly SP_SystemMessage STR_BINDSTONE_REGISTER = new SP_SystemMessage(1390159);
        /// <summary>
        /// You can install only one Kisk at a time.
        /// </summary>
        public static readonly SP_SystemMessage STR_BINDSTONE_ALREADY_INSTALLED = new SP_SystemMessage(1390160);
        /// <summary>
        /// You have already bound at this location.
        /// </summary>
        public static readonly SP_SystemMessage STR_BINDSTONE_ALREADY_REGISTERED = new SP_SystemMessage(1390161);
        /// <summary>
        /// You gave up rolling the dice.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DICE_GIVEUP_ME = new SP_SystemMessage(1390164);
        /// <summary>
        /// The Kisk you registered is under attack.
        /// </summary>
        public static readonly SP_SystemMessage STR_BINDSTONE_IS_ATTACKED = new SP_SystemMessage(1390166);
        /// <summary>
        /// Items subjected to the group's quality item distribution have been
        /// changed to Superior rank or above.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PARTY_LOOTING_CHANGED_TO_RARE_QUALITY = new SP_SystemMessage(1390167);
        /// <summary>
        /// Items subjected to the alliance's quality item distribution have been
        /// changed to Superior rank or above.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_FORCE_LOOTING_CHANGED_TO_RARE_QUALITY = new SP_SystemMessage(1390168);
        /// <summary>
        /// Items subjected to the group's quality item distribution have been
        /// changed to Heroic rank or above.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PARTY_LOOTING_CHANGED_TO_LEGEND_QUALITY = new SP_SystemMessage(1390169);
        /// <summary>
        /// Items subjected to the alliance's quality item distribution have been
        /// changed to Heroic rank or above.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_FORCE_LOOTING_CHANGED_TO_LEGEND_QUALITY = new SP_SystemMessage(1390170);
        /// <summary>
        /// Items subjected to the group's quality item distribution have been
        /// changed to Fabled rank or above.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PARTY_LOOTING_CHANGED_TO_UNIQUE_QUALITY = new SP_SystemMessage(1390171);
        /// <summary>
        /// Items subjected to the alliance's quality item distribution have been
        /// changed to Fabled rank or above.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_FORCE_LOOTING_CHANGED_TO_UNIQUE_QUALITY = new SP_SystemMessage(1390172);
        /// <summary>
        /// You cannot add any more on the quality item distribution list. Please try
        /// again later.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LOOTING_LIMIT_NUMBER = new SP_SystemMessage(1390173);
        /// <summary>
        /// The group's quality item distribution rules have been changed to Normal.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PARTY_LOOTING_CHANGED_TO_DEFAULT = new SP_SystemMessage(1390174);
        /// <summary>
        /// The alliance's quality item distribution rules have been changed to
        /// Normal.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_FORCE_LOOTING_CHANGED_TO_DEFAULT = new SP_SystemMessage(1390175);
        /// <summary>
        /// The group's quality item distribution rules have been changed to Dice
        /// Roll.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PARTY_LOOTING_CHANGED_TO_DICE = new SP_SystemMessage(1390176);
        /// <summary>
        /// The alliance's quality item distribution rules have been changed to Dice
        /// Roll.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_FORCE_LOOTING_CHANGED_TO_DICE = new SP_SystemMessage(1390177);
        /// <summary>
        /// The group's quality item distribution rules have been changed to Bidding.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PARTY_LOOTING_CHANGED_TO_PAY = new SP_SystemMessage(1390178);
        /// <summary>
        /// The alliance's quality item distribution rules have been changed to
        /// Bidding.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_FORCE_LOOTING_CHANGED_TO_PAY = new SP_SystemMessage(1390179);
        /// <summary>
        /// You cannot acquire the item because there is no space in the inventory.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DICE_INVEN_ERROR = new SP_SystemMessage(1390182);
        /// <summary>
        /// The account was instantly settled.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PAY_RESULT_ME = new SP_SystemMessage(1390183);
        /// <summary>
        /// The distribution resumes as the pause time is over.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LOOT_PAUSE_CALCEL = new SP_SystemMessage(1390192);
        /// <summary>
        /// You can use it only after the cooldown time is over.
        /// </summary>
        public static readonly SP_SystemMessage STR_ARTIFACT_COOL_TIME = new SP_SystemMessage(1390198);
        /// <summary>
        /// The Balaur have killed the Guardian General.
        /// </summary>
        public static readonly SP_SystemMessage STR_ABYSS_DRAGON_BOSS_KILLED = new SP_SystemMessage(1390199);
        /// <summary>
        /// The Balaur have destroyed the Castle Gate.
        /// </summary>
        public static readonly SP_SystemMessage STR_ABYSS_DRAGON_DOOR_BROKEN = new SP_SystemMessage(1390200);
        /// <summary>
        /// The Balaur have destroyed the Gate Guardian Stone.
        /// </summary>
        public static readonly SP_SystemMessage STR_ABYSS_DRAGON_REPAIR_BROKEN = new SP_SystemMessage(1390201);
        /// <summary>
        /// The Balaur have killed the Aetheric Field Generator.
        /// </summary>
        public static readonly SP_SystemMessage STR_ABYSS_DRAGON_SHIELD_BROKEN = new SP_SystemMessage(1390202);
        /// <summary>
        /// The dredgion has vanished.
        /// </summary>
        public static readonly SP_SystemMessage STR_ABYSS_CARRIER_DESPAWN = new SP_SystemMessage(1390205);
        /// <summary>
        /// Starts the auto-distribution of miscellaneous items.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_JUNK_DISTRIBUTE_ON = new SP_SystemMessage(1390210);
        /// <summary>
        /// Ends the auto-distribution of miscellaneous items.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_JUNK_DISTRIBUTE_OF = new SP_SystemMessage(1390211);
        /// <summary>
        /// You cannot disband your Legion while you have items or money left in the
        /// Legion warehouse.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_DISPERSE_CANT_DISPERSE_GUILD_STORE_ITEM_IN_WAREHOUSE = new SP_SystemMessage(1390212);
        /// <summary>
        /// You do not have the ownership of this item.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LOOT_ANOTHER_OWNER_ITEM = new SP_SystemMessage(1390220);
        /// <summary>
        /// Items subjected to the group's quality item distribution have been
        /// changed to Common rank or above.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PARTY_LOOTING_CHANGED_TO_COMMON_QUALITY = new SP_SystemMessage(1390222);
        /// <summary>
        /// Items subjected to the alliance's quality item distribution have been
        /// changed to Common rank or above.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_FORCE_LOOTING_CHANGED_TO_COMMON_QUALITY = new SP_SystemMessage(1390223);
        /// <summary>
        /// You cannot connect to the game during the character reservation period.
        /// </summary>
        public static readonly SP_SystemMessage STR_ERROR_WORLD_CONNECTION_FAIL_BY_CHAR_RES = new SP_SystemMessage(1390225);
        /// <summary>
        /// Everyone gave up the Dice Roll.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DICE_ALL_GIVEUP = new SP_SystemMessage(1390226);
        /// <summary>
        /// Everyone gave up the Bidding.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PAY_ALL_GIVEUP = new SP_SystemMessage(1390227);
        /// <summary>
        /// You gave up the Bidding.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PAY_GIVEUP_ME = new SP_SystemMessage(1390228);
        /// <summary>
        /// You cannot be promoted as your skill level is too low.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DONT_RANK_UP = new SP_SystemMessage(1390233);
        /// <summary>
        /// An Expert cannot take on a Work Order.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DONT_GET_COMBINETASK = new SP_SystemMessage(1390234);
        /// <summary>
        /// Only available to alliances.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANNOT_SPLIT_FORCE = new SP_SystemMessage(1390237);
        /// <summary>
        /// Please enter the amount of Kinah to distribute.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ENTER_SPLIT_GOLD = new SP_SystemMessage(1390238);
        /// <summary>
        /// You give up the Bidding as you do not have enough Kinah.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PAY_NOT_ENOUGH_MONEY = new SP_SystemMessage(1390239);
        /// <summary>
        /// You cannot join the Legion as the player who invited you is no longer a
        /// member of the Legion.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_INVITE_CAN_NOT_JOIN_TO_GUILD_INVITOR_IS_LEFT = new SP_SystemMessage(1390240);
        /// <summary>
        /// You cannot kick out a Legion member of equal or higher rank.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_BANISH_CAN_NOT_BANISH_SAME_MEMBER_RANK = new SP_SystemMessage(1390241);
        /// <summary>
        /// Usage time for the [Lodas Amulet] Bonus 20%% XP has expired.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DELETE_CASH_XPBOOST_BY_TIMEOUT = new SP_SystemMessage(1390246);
        /// <summary>
        /// You cannot be promoted anymore as you are an Expert.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DONT_RANK_UP_MASTER = new SP_SystemMessage(1390252);
        /// <summary>
        /// You cannot be promoted anymore as you are at the highest rank.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DONT_RANK_UP_GATHERING = new SP_SystemMessage(1390253);
        /// <summary>
        /// You have not acquired this quest.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANT_OPEN_QUEST_LINK = new SP_SystemMessage(1390254);
        /// <summary>
        /// Your skill level does not increase with low level crafting as you are an
        /// Expert.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DONT_GET_COMBINE_EXP = new SP_SystemMessage(1390255);
        /// <summary>
        /// This area is only accessible to groups.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ENTER_ONLY_PARTY_DON = new SP_SystemMessage(1390256);
        /// <summary>
        /// You do not have enough Medals.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_NOT_ENOUGH_MEDAL = new SP_SystemMessage(1390257);
        /// <summary>
        /// You have joined the group.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_ENTERED_PARTY = new SP_SystemMessage(1390262);
        /// <summary>
        /// You have joined the alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_ENTERED_FORCE = new SP_SystemMessage(1390263);
        /// <summary>
        /// Please complete your current quest first.
        /// </summary>
        public static readonly SP_SystemMessage STR_QUEST_ANOTHER_SINGLE_STEP_NOT_COMPLETED = new SP_SystemMessage(1390264);
        /// <summary>
        /// You cannot join once it has started.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_LOCKED = new SP_SystemMessage(1390265);
        /// <summary>
        /// You rolled the highest.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GET_ITEM_PARTYNOTICE_DICE_WIN = new SP_SystemMessage(1390268);
        /// <summary>
        /// Everyone passed on rolling the dice.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GET_ITEM_PARTYNOTICE_DICE_GIVEUP_ROLL_ALL = new SP_SystemMessage(1390269);
        /// <summary>
        /// The selected Instanced Zone's cooldown time can't be reset.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANT_INSTANCE_COOL_TIME_INIT = new SP_SystemMessage(1390272);
        /// <summary>
        /// You shout "%0".
        /// </summary>
        public static readonly SP_SystemMessage STR_CMD_SHOUT_INPUT = new SP_SystemMessage(1400004);
        /// <summary>
        /// You shout for help.
        /// </summary>
        public static readonly SP_SystemMessage STR_CMD_SHOUT_INPUT1 = new SP_SystemMessage(1400005);
        /// <summary>
        /// Your group has joined the alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_ALLIANCE_MY_PARTY_ENTERED_ALLIANCE = new SP_SystemMessage(1400015);
        /// <summary>
        /// You have joined a group belonging to an alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_ALLIANCE_ENTERY_PARTY_AND_ALLIANCE = new SP_SystemMessage(1400016);
        /// <summary>
        /// Please report after you select a character from the same race.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DO_NOT_ACCUSE = new SP_SystemMessage(1400020);
        /// <summary>
        /// You cannot use a Rift.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_DIRECT_PORTAL = new SP_SystemMessage(1400022);
        /// <summary>
        /// Changing Game Preferences to Pseudo Full Screen mode for convenient
        /// access of the website.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_TEMP_PSEUDO_FULLSCREEN = new SP_SystemMessage(1400033);
        /// <summary>
        /// You cannot gain any Abyss Points for a while as you have gained too many
        /// Abyss Points in too short a period of time.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_GET_AP_TIMEBASE_LIMIT = new SP_SystemMessage(1400035);
        /// <summary>
        /// The Macro has been registered.
        /// </summary>
        public static readonly SP_SystemMessage STR_MACRO_MSG_REGIST = new SP_SystemMessage(1400039);
        /// <summary>
        /// You cannot register any more Macro.
        /// </summary>
        public static readonly SP_SystemMessage STR_MACRO_MSG_CANNOT_REGIST = new SP_SystemMessage(1400040);
        /// <summary>
        /// You cannot get any Abyss Point from the current target for a while.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_GET_AP_TARGET_LIMIT = new SP_SystemMessage(1400041);
        /// <summary>
        /// As you are not currently a member of the group for the Instanced Zone,
        /// you will be leaving the zone shortly.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LEAVE_INSTANCE_NOT_PARTY = new SP_SystemMessage(1400042);
        /// <summary>
        /// The zone has been reset. Once reset, you cannot enter the zone again
        /// until the reentry time expires. You can check the reentry time by typing
        /// '/CheckEntry'.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANNOT_MAKE_INSTANCE_COOL_TIME = new SP_SystemMessage(1400043);
        /// <summary>
        /// This account has been suspended for not paying the Internet Cafe usage
        /// charge.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_BLOCK_PC_ROOM_COMPLAIN = new SP_SystemMessage(1400047);
        /// <summary>
        /// standing
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ACT_STATE_STANDING = new SP_SystemMessage(1400053);
        /// <summary>
        /// flying
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ACT_STATE_PATH_FLYING = new SP_SystemMessage(1400054);
        /// <summary>
        /// flying
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ACT_STATE_FREE_FLYING = new SP_SystemMessage(1400055);
        /// <summary>
        /// riding
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ACT_STATE_RIDING = new SP_SystemMessage(1400056);
        /// <summary>
        /// resting
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ACT_STATE_SITTING = new SP_SystemMessage(1400057);
        /// <summary>
        /// sitting
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ACT_STATE_SITTING_ON_CHAIR = new SP_SystemMessage(1400058);
        /// <summary>
        /// dead
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ACT_STATE_DEAD = new SP_SystemMessage(1400059);
        /// <summary>
        /// dead
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ACT_STATE_FLY_DEAD = new SP_SystemMessage(1400060);
        /// <summary>
        /// running a Private Store
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ACT_STATE_PERSONAL_SHOP = new SP_SystemMessage(1400061);
        /// <summary>
        /// looting
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ACT_STATE_LOOTING = new SP_SystemMessage(1400062);
        /// <summary>
        /// looting
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ACT_STATE_FLY_LOOTING = new SP_SystemMessage(1400063);
        /// <summary>
        /// in your current status
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ACT_STATE_DEFAULT = new SP_SystemMessage(1400064);
        /// <summary>
        /// You cannot register items of other races.
        /// </summary>
        public static readonly SP_SystemMessage STR_VENDOR_OTHER_RACE = new SP_SystemMessage(1400065);
        /// <summary>
        /// This account has been reported for not paying an internet caf? usage
        /// charge. If you believe this is an error, please contact customer support.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_BLOCK_PC_ROOM_COMPLAIN2 = new SP_SystemMessage(1400066);
        /// <summary>
        /// The Stigma is already equipped.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_STIGMA_ALREADY_EQUIP_STONE = new SP_SystemMessage(1400067);
        /// <summary>
        /// You have consumed all equipped Power Shards.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_WEAPON_BOOST_MODE_BURN_OUT = new SP_SystemMessage(1400075);
        /// <summary>
        /// You are in normal state.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ACCUSE_INFO_NORMAL = new SP_SystemMessage(1400076);
        /// <summary>
        /// You cannot delete the letter because items or Kinah are attached.
        /// </summary>
        public static readonly SP_SystemMessage STR_MAIL_ITEM_DEL_DENIED = new SP_SystemMessage(1400077);
        /// <summary>
        /// You cannot open a private store while trading.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANT_OPEN_STORE_DURING_CRAFTING = new SP_SystemMessage(1400078);
        /// <summary>
        /// in combat
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ASF_COMBAT = new SP_SystemMessage(1400079);
        /// <summary>
        /// moving
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ASF_MOVE_TYPE_WALK = new SP_SystemMessage(1400080);
        /// <summary>
        /// using a skill
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ASF_CASTING_SKILL = new SP_SystemMessage(1400081);
        /// <summary>
        /// gliding
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ASF_GLIDE = new SP_SystemMessage(1400082);
        /// <summary>
        /// You returned to the normal state as you played fair for a certain period
        /// of time. Please continue to play the game in a proper manner.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ACCUSE_DEGRADE_NORMAL_LEVEL = new SP_SystemMessage(1400083);
        /// <summary>
        /// You cannot send auto hunting reports right now.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANNOT_ACCUSE = new SP_SystemMessage(1400085);
        /// <summary>
        /// You cannot report auto hunting in the current region.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANNOT_ACCUSE_CITY = new SP_SystemMessage(1400086);
        /// <summary>
        /// You have already learned this emote.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_SOCIALACTION_ALREADY_HAS_SKILL = new SP_SystemMessage(1400088);
        /// <summary>
        /// This item has not been appearance modified.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CHANGE_ITEM_SKIN_CANNOT_INVALID_ITEM = new SP_SystemMessage(1400089);
        /// <summary>
        /// You cannot report as you have exceeded the number of auto hunting reports
        /// allowed.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ACCUSE_CANT_SUBMIT_BY_NO_COUNT = new SP_SystemMessage(1400090);
        /// <summary>
        /// The selected user cannot be invited to a group or a force.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ACCUSE_CANT_BE_INVITED = new SP_SystemMessage(1400092);
        /// <summary>
        /// You have been reported too many times, and cannot issue an invitation.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ACCUSE_CANT_INVITE_OTHER = new SP_SystemMessage(1400093);
        /// <summary>
        /// You cannot join the group as you have been reported too many times for
        /// auto hunting.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ACCUSE_CANT_JOIN_PARTY = new SP_SystemMessage(1400094);
        /// <summary>
        /// You cannot join the Alliance as you have been reported too many times for
        /// auto hunting.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ACCUSE_CANT_JOIN_FORCE = new SP_SystemMessage(1400095);
        /// <summary>
        /// You cannot use the manastone on the selected item as the manastone level
        /// is too high.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GIVE_ITEM_OPTION_CANT_FOR_TOO_HIGH_LEVEL = new SP_SystemMessage(1400096);
        /// <summary>
        /// The gift has been delivered successfully.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INGAMESHOP_GIFT_SUCCESS = new SP_SystemMessage(1400104);
        /// <summary>
        /// You have failed to purchase the item.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INGAMESHOP_ERROR = new SP_SystemMessage(1400105);
        /// <summary>
        /// You have chosen an invalid target to give the gift.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INGAMESHOP_NO_USER_TO_GIFT = new SP_SystemMessage(1400106);
        /// <summary>
        /// The item is not on the list.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INGAMESHOP_INVALID_GOODS = new SP_SystemMessage(1400107);
        /// <summary>
        /// You do not have enough Cash Points.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INGAMESHOP_NOT_ENOUGH_POINT = new SP_SystemMessage(1400108);
        /// <summary>
        /// Your race cannot purchase the selected item.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INGAMESHOP_INVALID_RACE = new SP_SystemMessage(1400109);
        /// <summary>
        /// Your gender cannot purchase the selected item.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INGAMESHOP_INVALID_GENDER = new SP_SystemMessage(1400110);
        /// <summary>
        /// Your Class cannot purchase the selected item.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INGAMESHOP_INVALID_CLASS = new SP_SystemMessage(1400111);
        /// <summary>
        /// You already have the selected title.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INGAMESHOP_DUPLICATED_TITLE = new SP_SystemMessage(1400112);
        /// <summary>
        /// You already have the selected emote.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INGAMESHOP_DUPLICATED_SOCIAL = new SP_SystemMessage(1400113);
        /// <summary>
        /// You have purchased the cube expansion item.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INGAMESHOP_DUPLICATED_CUBE = new SP_SystemMessage(1400114);
        /// <summary>
        /// You cannot give gifts to yourself.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INGAMESHOP_CANNOT_GIVE_TO_ME = new SP_SystemMessage(1400116);
        /// <summary>
        /// You cannot remove a registered item.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_EXCHANGE_CANNOT_UNREGISTER_ITEM = new SP_SystemMessage(1400119);
        /// <summary>
        /// You cannot register an amount of Kinah that is lower than the registered
        /// amount.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_EXCHANGE_CANNOT_DECREASE_MONEY = new SP_SystemMessage(1400120);
        /// <summary>
        /// The client's regional code is not compatible with the game server.
        /// </summary>
        public static readonly SP_SystemMessage STR_ERROR_WORLD_LOCAL_CODE_FAIL = new SP_SystemMessage(1400121);
        /// <summary>
        /// You cannot get any PVP XP from the current target for a while.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_GET_PVP_EXP_TARGET_LIMIT = new SP_SystemMessage(1400122);
        /// <summary>
        /// You cannot get any PVP XP for a while as you have gained too many PVP XP
        /// in too short a period of time.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_GET_PVP_EXP_TIMEBASE_LIMIT = new SP_SystemMessage(1400123);
        /// <summary>
        /// You cannot register the target as your Friend as you have been blocked by
        /// the player.
        /// </summary>
        public static readonly SP_SystemMessage STR_BUDDYLIST_CANNOT_BLOCK_ME = new SP_SystemMessage(1400124);
        /// <summary>
        /// You cannot invite the player to the force as the group leader of the
        /// player is in an Instanced Zone.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_CANT_INVITE_WHEN_HE_IS_IN_INSTANCE = new SP_SystemMessage(1400128);
        /// <summary>
        /// You cannot use the selected function in the current restriction phase.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ACCUSE_TARGET_IS_NOT_VALID = new SP_SystemMessage(1400129);
        /// <summary>
        /// You cannot preview this item as it can only be used by the opposite sex,
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PREVIEW_INVALID_GENDER = new SP_SystemMessage(1400130);
        /// <summary>
        /// You have item(s) left to settle at the Broker.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_VENDOR_ACCOUNT_IS_NOT_EMPTY = new SP_SystemMessage(1400131);
        /// <summary>
        /// You cannot use a Rift until the curse is removed.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_USE_DIRECT_PORTAL_BY_SLAYER = new SP_SystemMessage(1400132);
        /// <summary>
        /// You can now use the chatting functions again.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CAN_CHAT_NOW = new SP_SystemMessage(1400136);
        /// <summary>
        /// The curse of Empyrean Lord has been removed because you haven't
        /// slaughtered the lower level targets for a certain time.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_SLAYER_DEGRADE_TO_NOMAL_LEVEL = new SP_SystemMessage(1400139);
        /// <summary>
        /// Only the Legion Brigade General can change his Legion name.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_EDIT_GUILD_NAME_ERROR_ONLY_MASTER_CAN_CHANGE_NAME = new SP_SystemMessage(1400150);
        /// <summary>
        /// Invalid character name.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_EDIT_CHAR_NAME_ERROR_WRONG_INPUT = new SP_SystemMessage(1400151);
        /// <summary>
        /// Invalid Legion name.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_EDIT_GUILD_NAME_ERROR_WRONG_INPUT = new SP_SystemMessage(1400152);
        /// <summary>
        /// The character name is already in use. Enter another name.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_EDIT_CHAR_NAME_ERROR_SAME_YOUR_NAME = new SP_SystemMessage(1400153);
        /// <summary>
        /// The Legion name is already in use. Enter another name.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_EDIT_GUILD_NAME_ERROR_SAME_YOUR_NAME = new SP_SystemMessage(1400154);
        /// <summary>
        /// A character is using the name. Enter another name.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_EDIT_CHAR_NAME_ALREADY_EXIST = new SP_SystemMessage(1400155);
        /// <summary>
        /// A Legion is using the name. Enter another name.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_EDIT_GUILD_NAME_ALREADY_EXIST = new SP_SystemMessage(1400156);
        /// <summary>
        /// You cannot change the Legion name while occupying the fortress or
        /// Artifact.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_EDIT_GUILD_NAME_CANT_FOR_HAVING_HOUSE = new SP_SystemMessage(1400160);
        /// <summary>
        /// You can neither talk with NPCs nor use any useful functions in your
        /// current Restriction Phase.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_BOT_CANNOT_USE_NPC_UTILITY = new SP_SystemMessage(1400161);
        /// <summary>
        /// You cannot trade with other characters in your current Restriction Phase.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_BOT_CANNOT_USE_PC_TRADE = new SP_SystemMessage(1400162);
        /// <summary>
        /// You are automatically excluded from the group because the auto hunting
        /// reports have accumulated to the limit.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ACCUSE_BANISHED_FROM_PARTY = new SP_SystemMessage(1400163);
        /// <summary>
        /// You are automatically excluded from the force because the auto hunting
        /// reports have accumulated to the limit.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ACCUSE_BANISHED_FROM_FORCE = new SP_SystemMessage(1400164);
        /// <summary>
        /// The Energy of Repose is ineffective in your current Restriction Phase.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_BOT_CANNOT_RECEIVE_VITAL_BONUS = new SP_SystemMessage(1400165);
        /// <summary>
        /// The selected user cannot do any trading at the moment.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANNOT_USE_PC_TRADE_TO_BOT = new SP_SystemMessage(1400166);
        /// <summary>
        /// You cannot glide in this area.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_NOGLIDE_AREA = new SP_SystemMessage(1400167);
        /// <summary>
        /// You are forced to stop gliding because you've entered the no glide area.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_NOGLIDE_AREA_STOP = new SP_SystemMessage(1400168);
        /// <summary>
        /// You cannot change the name of the Legion during the disbanding mode.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_EDIT_GUILD_NAME_CANT_FOR_DISPERSING_GUILD = new SP_SystemMessage(1400170);
        /// <summary>
        /// You cannot report auto hunting in the current region.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANNOT_ACCUSE_IN_THIS_ZONE = new SP_SystemMessage(1400171);
        /// <summary>
        /// You have purchased the warehouse expansion item.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INGAMESHOP_DUPLICATED_WAREHOUSE = new SP_SystemMessage(1400172);
        /// <summary>
        /// Channel Host
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_CHANNEL_HOST = new SP_SystemMessage(1400173);
        /// <summary>
        /// As your character name has changed, you are removed from all joined
        /// channels.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_CHANNEL_CHAR_NAME_CHANGED1 = new SP_SystemMessage(1400174);
        /// <summary>
        /// As your character name has changed, you are removed from all joined
        /// channels. (including any participating private channels)
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_CHANNEL_CHAR_NAME_CHANGED2 = new SP_SystemMessage(1400175);
        /// <summary>
        /// Group
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_CHANNEL_PARTY = new SP_SystemMessage(1400176);
        /// <summary>
        /// You cannot enter the selected Instanced Zone at your level.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANT_INSTANCE_ENTER_LEVEL = new SP_SystemMessage(1400179);
        /// <summary>
        /// Only the force captain, vice captain or group leader can apply for group
        /// entry.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANT_INSTANCE_NOT_LEADER = new SP_SystemMessage(1400182);
        /// <summary>
        /// You are not able to enter the Instanced Zone right now.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANT_INSTANCE_ENTER_STATE = new SP_SystemMessage(1400185);
        /// <summary>
        /// You have failed to make an entry application.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANT_INSTANCE_ENTER_NOTICE = new SP_SystemMessage(1400186);
        /// <summary>
        /// That player is already being resurrected.
        /// </summary>
        public static readonly SP_SystemMessage STR_OTHER_USER_USE_RESURRECTDEBUFF_SKILL_ALREADY = new SP_SystemMessage(1400193);
        /// <summary>
        /// You have successfully made an entry application.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_REGISTER_SUCCESS = new SP_SystemMessage(1400194);
        /// <summary>
        /// Infiltration of Dark Poeta now commences.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_START_IDLF1 = new SP_SystemMessage(1400196);
        /// <summary>
        /// The group or force no longer exists.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PARTY_MATCH_NOT_EXIST = new SP_SystemMessage(1400200);
        /// <summary>
        /// The effective time has expired and the link is no longer active.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CMD_LINK_EXPIRED = new SP_SystemMessage(1400206);
        /// <summary>
        /// You cannot preview this item as it can only be used by the other race.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PREVIEW_INVALID_RACE = new SP_SystemMessage(1400208);
        /// <summary>
        /// You cannot preview this item as you can't use this appearance modifying
        /// item.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PREVIEW_INVALID_COSMETIC = new SP_SystemMessage(1400209);
        /// <summary>
        /// You cannot preview this item as there is no appearance image.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PREVIEW_NO_EXIST_COSMETIC_DATA = new SP_SystemMessage(1400210);
        /// <summary>
        /// There is no Greater Stigma slot available.
        /// </summary>
        public static readonly SP_SystemMessage STR_ENHANCED1_STIGMA_SLOT_IS_NOT_OPENED = new SP_SystemMessage(1400211);
        /// <summary>
        /// You cannot use invite, leave or kick commands related to your group or
        /// force in this region.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_CANT_OPERATE_PARTY_COMMAND = new SP_SystemMessage(1400212);
        /// <summary>
        /// It's a shame, but let's play together next time. Have a good time in
        /// Aion!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PARTY_MATCH_DECLINED = new SP_SystemMessage(1400217);
        /// <summary>
        /// It's a shame, but let's play together next time. Have a good time in
        /// Aion!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_FORCE_MATCH_DECLINED = new SP_SystemMessage(1400218);
        /// <summary>
        /// You cannot enter as you do not have the required item.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_CANT_ENTER_WITHOUT_ITEM = new SP_SystemMessage(1400219);
        /// <summary>
        /// The Portside Defense Shield has been generated at the Ready Room 1.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LEFTWALL_CREATED_IDAB1_DREADGION = new SP_SystemMessage(1400226);
        /// <summary>
        /// The Starboard Defense Shield has been generated at the Ready Room 2.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_RIGHTWALL_CREATED_IDAB1_DREADGION = new SP_SystemMessage(1400227);
        /// <summary>
        /// A Portside Central Teleporter has been generated at the Escape Hatch.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LEFTTELEPORTER_CREATED_IDAB1_DREADGION = new SP_SystemMessage(1400228);
        /// <summary>
        /// A Starboard Central Teleporter has been generated at the Secondary Escape
        /// Hatch.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_RIGHTTELEPORTER_CREATED_IDAB1_DREADGION = new SP_SystemMessage(1400229);
        /// <summary>
        /// The Portside Door of Captain's Cabin has been destroyed.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LEFTDOOR_DESTROYED_IDAB1_DREADGION = new SP_SystemMessage(1400230);
        /// <summary>
        /// The Starboard Door of Captain's Cabin has been destroyed.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_RIGHTDOOR_DESTROYED_IDAB1_DREADGION = new SP_SystemMessage(1400231);
        /// <summary>
        /// Prepare for Battle!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_PREPARE_TIME = new SP_SystemMessage(1400233);
        /// <summary>
        /// Prepare for combat! Enemies approaching!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_Tames_Solo_A_Start = new SP_SystemMessage(1402780);
        /// <summary>
        /// Prepare for combat! More enemies swarming in!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDRaksha_solo_WaveMid = new SP_SystemMessage(1402832);
        /// <summary>
        /// Only a few enemies left!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDRaksha_solo_WaveLast01 = new SP_SystemMessage(1402834);
        /// <summary>
        /// A Captain's Cabin Teleport Device that can be used for 3 minutes has been
        /// generated at the end of the Central Passage.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_BOSSTELEPORTER_CREATED_IDAB1_DREADGION = new SP_SystemMessage(1400234);
        /// <summary>
        /// You cannot open a private store in this region.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANT_OPEN_STORE_IN_THIS_ZONE = new SP_SystemMessage(1400238);
        /// <summary>
        /// The protective magic ward of Balaur has been activated.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_START_IDABRE = new SP_SystemMessage(1400243);
        /// <summary>
        /// All the treasure chests of Balaur have disappeared.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_TREASUREBOX_DESPAWN_ALL = new SP_SystemMessage(1400244);
        /// <summary>
        /// One treasure chest of Balaur has disappeared.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_TREASUREBOX_DESPAWN_ONE = new SP_SystemMessage(1400245);
        /// <summary>
        /// You cannot register because the limit of characters that can register on
        /// the Kisk has been reached.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_REGISTER_BINDSTONE_FULL = new SP_SystemMessage(1400247);
        /// <summary>
        /// Grogget's Safe door is open and you can now access Grogget's Safe.
        /// </summary>
        public static readonly SP_SystemMessage STR_IDSHULACKSHIP_OPEN_DOOR_01 = new SP_SystemMessage(1400248);
        /// <summary>
        /// The Brig door is open and you can now access The Brig.
        /// </summary>
        public static readonly SP_SystemMessage STR_IDSHULACKSHIP_OPEN_DOOR_02 = new SP_SystemMessage(1400249);
        /// <summary>
        /// The Generator Chamber access door is open and you can now access the
        /// Drana Generator Chamber.
        /// </summary>
        public static readonly SP_SystemMessage STR_IDSHULACKSHIP_OPEN_DOOR_03 = new SP_SystemMessage(1400250);
        /// <summary>
        /// The Large Gun Deck door is open and you can now access the Large Gun
        /// Deck.
        /// </summary>
        public static readonly SP_SystemMessage STR_IDSHULACKSHIP_OPEN_DOOR_04 = new SP_SystemMessage(1400251);
        /// <summary>
        /// The infiltration route into Dredgion is open.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_OPEN_IDAB1_DREADGION = new SP_SystemMessage(1400252);
        /// <summary>
        /// The Abyss Gate will operate for 5 minutes only.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_PORTAL_TIME = new SP_SystemMessage(1400253);
        /// <summary>
        /// You cannot gain any more Abyss Points because you reached the maximum
        /// Abyss Points you can get for your current level.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANNOT_GET_AP_LEVELBASE_LIMIT = new SP_SystemMessage(1400256);
        /// <summary>
        /// You may only battle Tahabata Pyrelord within the given time limit.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_S_RANK_BATTLE_TIME = new SP_SystemMessage(1400257);
        /// <summary>
        /// Tahabata Pyrelord has left the battle.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_S_RANK_BATTLE_END = new SP_SystemMessage(1400258);
        /// <summary>
        /// You may only battle Lord of Flame Calindi within the given time limit.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_A_RANK_BATTLE_TIME = new SP_SystemMessage(1400259);
        /// <summary>
        /// Lord of Flame Calindi has left the battle.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_A_RANK_BATTLE_END = new SP_SystemMessage(1400260);
        /// <summary>
        /// The Steel Beard Pirates have begun hiding the Key Boxes.
        /// </summary>
        public static readonly SP_SystemMessage STR_IDSHULACKSHIP_TIMER_START = new SP_SystemMessage(1400262);
        /// <summary>
        /// All the Key Boxes have disappeared.
        /// </summary>
        public static readonly SP_SystemMessage STR_IDSHULACKSHIP_TIMER_END = new SP_SystemMessage(1400263);
        /// <summary>
        /// A Nuclear Control Room Teleporter has been created at the Emergency Exit.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_NUCLEARTELEPORTER_CREATED_IDAB1_DREADGION = new SP_SystemMessage(1400265);
        /// <summary>
        /// You have recovered from poisoning and can extract again.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CAPTCHA_RECOVERED = new SP_SystemMessage(1400269);
        /// <summary>
        /// You chanted a spell to cleanse the poison from your body. You can now
        /// extract again.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CAPTCHA_UNRESTRICT = new SP_SystemMessage(1400270);
        /// <summary>
        /// Your incantation was incorrect; you failed to purify the poison.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CAPTCHA_UNRESTRICT_FAILED = new SP_SystemMessage(1400272);
        /// <summary>
        /// You are able to extract.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CAPTCHA_NOT_RESTRICTED = new SP_SystemMessage(1400274);
        /// <summary>
        /// A dimensional corridor that leads to the Indratu Fortress has appeared.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_PORTAL_OPEN_IDLF3_Castle_Indratoo = new SP_SystemMessage(1400275);
        /// <summary>
        /// A dimensional corridor that leads to the Draupnir Cave has appeared.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_PORTAL_OPEN_IDDF3_Dragon = new SP_SystemMessage(1400276);
        /// <summary>
        /// You cannot fly while your pet is banned from flying.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANT_FLY_NOW_DUE_TO_NOFLY_FROM_PET = new SP_SystemMessage(1400278);
        /// <summary>
        /// You cannot extract from equipped items.
        /// </summary>
        public static readonly SP_SystemMessage STR_DECOMPOSE_EQUIP_ITEM_CAN_NOT_BE_DECOMPOSED = new SP_SystemMessage(1400279);
        /// <summary>
        /// You do not have enough Jewels of Eternity to buy the item.
        /// </summary>
        public static readonly SP_SystemMessage STR_BUY_SELL_NOT_ENOUGH_AIONJEWELS_TO_BUY_ITEM = new SP_SystemMessage(1400281);
        /// <summary>
        /// You must pass the Expert test in order to be promoted.
        /// </summary>
        public static readonly SP_SystemMessage STR_GATHER_CANT_EXTEND_MASTER = new SP_SystemMessage(1400284);
        /// <summary>
        /// You must pass the Artisan test in order to be promoted.
        /// </summary>
        public static readonly SP_SystemMessage STR_CRAFT_CANT_EXTEND_HIGH_MASTER = new SP_SystemMessage(1400285);
        /// <summary>
        /// You must pass the Master test in order to be promoted.
        /// </summary>
        public static readonly SP_SystemMessage STR_CRAFT_CANT_EXTEND_GRAND_MASTER = new SP_SystemMessage(1400286);
        /// <summary>
        /// The level of the item to be combined must be higher than that of the one
        /// to be extracted.
        /// </summary>
        public static readonly SP_SystemMessage STR_COMPOUND_ERROR_MAIN_REQUIRE_HIGHER_LEVEL = new SP_SystemMessage(1400288);
        /// <summary>
        /// All fortresses in Inggison and Gelkmaros have changed to the Capturable
        /// State.
        /// </summary>
        public static readonly SP_SystemMessage STR_FIELDABYSS_PVP_ON = new SP_SystemMessage(1400292);
        /// <summary>
        /// The Guardian General is under attack.
        /// </summary>
        public static readonly SP_SystemMessage STR_FIELDABYSS_BOSS_ATTACKED = new SP_SystemMessage(1400294);
        /// <summary>
        /// The Balaur have killed the Guardian General.
        /// </summary>
        public static readonly SP_SystemMessage STR_FIELDABYSS_DRAGON_BOSS_KILLED = new SP_SystemMessage(1400296);
        /// <summary>
        /// The Castle Gate is under attack.
        /// </summary>
        public static readonly SP_SystemMessage STR_FIELDABYSS_DOOR_ATTACKED = new SP_SystemMessage(1400303);
        /// <summary>
        /// The Castle Gate is in danger.
        /// </summary>
        public static readonly SP_SystemMessage STR_FIELDABYSS_DOOR_ATSTAKE = new SP_SystemMessage(1400304);
        /// <summary>
        /// The Balaur have destroyed the Castle Gate.
        /// </summary>
        public static readonly SP_SystemMessage STR_FIELDABYSS_DRAGON_DOOR_BROKEN = new SP_SystemMessage(1400306);
        /// <summary>
        /// The Gate Guardian Stone is under attack.
        /// </summary>
        public static readonly SP_SystemMessage STR_FIELDABYSS_REPAIR_ATTACKED = new SP_SystemMessage(1400307);
        /// <summary>
        /// The Balaur have destroyed the Gate Guardian Stone.
        /// </summary>
        public static readonly SP_SystemMessage STR_FIELDABYSS_DRAGON_REPAIR_BROKEN = new SP_SystemMessage(1400309);
        /// <summary>
        /// The Balaur Dredgion has appeared.
        /// </summary>
        public static readonly SP_SystemMessage STR_FIELDABYSS_CARRIER_SPAWN = new SP_SystemMessage(1400310);
        /// <summary>
        /// The Dredgion has dropped Balaur Troopers.
        /// </summary>
        public static readonly SP_SystemMessage STR_FIELDABYSS_CARRIER_DROP_DRAGON = new SP_SystemMessage(1400311);
        /// <summary>
        /// The Balaur Dredgion has disappeared.
        /// </summary>
        public static readonly SP_SystemMessage STR_FIELDABYSS_CARRIER_DESPAWN = new SP_SystemMessage(1400312);
        /// <summary>
        /// Kaisinel's Agent Veille has appeared.
        /// </summary>
        public static readonly SP_SystemMessage STR_FIELDABYSS_LIGHTBOSS_SPAWN = new SP_SystemMessage(1400317);
        /// <summary>
        /// Marchutan's Agent Mastarius has appeared.
        /// </summary>
        public static readonly SP_SystemMessage STR_FIELDABYSS_DARKBOSS_SPAWN = new SP_SystemMessage(1400318);
        /// <summary>
        /// Kaisinel's Agent Veille has disappeared.
        /// </summary>
        public static readonly SP_SystemMessage STR_FIELDABYSS_LIGHTBOSS_DESPAWN = new SP_SystemMessage(1400319);
        /// <summary>
        /// Marchutan's Agent Mastarius has disappeared.
        /// </summary>
        public static readonly SP_SystemMessage STR_FIELDABYSS_DARKBOSS_DESPAWN = new SP_SystemMessage(1400320);
        /// <summary>
        /// Kaisinel's Agent Veille is under attack!
        /// </summary>
        public static readonly SP_SystemMessage STR_FIELDABYSS_LIGHTBOSS_ATTACKED = new SP_SystemMessage(1400321);
        /// <summary>
        /// Marchutan's Agent Mastarius is under attack!
        /// </summary>
        public static readonly SP_SystemMessage STR_FIELDABYSS_DARKBOSS_ATTACKED = new SP_SystemMessage(1400322);
        /// <summary>
        /// Silentera Westgate, the entrance from Inggison to Silentera Canyon, has
        /// opened.
        /// </summary>
        public static readonly SP_SystemMessage STR_FIELDABYSS_LIGHTUNDERPASS_SPAWN = new SP_SystemMessage(1400328);
        /// <summary>
        /// Silentera Eastgate, the entrance from Gelkmaros to Silentera Canyon, has
        /// opened.
        /// </summary>
        public static readonly SP_SystemMessage STR_FIELDABYSS_DARKUNDERPASS_SPAWN = new SP_SystemMessage(1400329);
        /// <summary>
        /// Silentera Westgate, the entrance from Inggison to Silentera Canyon, has
        /// closed.
        /// </summary>
        public static readonly SP_SystemMessage STR_FIELDABYSS_LIGHTUNDERPASS_DESPAWN = new SP_SystemMessage(1400330);
        /// <summary>
        /// Silentera Eastgate, the entrance from Gelkmaros to Silentera Canyon, has
        /// closed.
        /// </summary>
        public static readonly SP_SystemMessage STR_FIELDABYSS_DARKUNDERPASS_DESPAWN = new SP_SystemMessage(1400331);
        /// <summary>
        /// You cannot extract because you do not have the item required for
        /// Essencetapping.
        /// </summary>
        public static readonly SP_SystemMessage STR_GATHERING_REQUIRE_ITEM = new SP_SystemMessage(1400332);
        /// <summary>
        /// You have selected more items than there are remaining.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LIMITED_SALE_CANT_SELECT_OVER_ITEMS = new SP_SystemMessage(1400351);
        /// <summary>
        /// This item is no longer available.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LIMITED_SALE_CANT_SELECT_NO_ITEMS = new SP_SystemMessage(1400352);
        /// <summary>
        /// You cannot purchase the item because you have exceeded the purchase
        /// limit.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LIMITED_BUYING_CANT_SELECT_NO_ITEMS = new SP_SystemMessage(1400353);
        /// <summary>
        /// You have selected more than the purchase limit of the item.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LIMITED_BUYING_CANT_SELECT_OVER_ITEMS = new SP_SystemMessage(1400354);
        /// <summary>
        /// You cannot store this item in the Legion warehouse.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_WAREHOUSE_CANT_LEGION_DEPOSIT = new SP_SystemMessage(1400355);
        /// <summary>
        /// You cannot store this item in the account warehouse.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_WAREHOUSE_CANT_ACCOUNT_DEPOSIT = new SP_SystemMessage(1400356);
        /// <summary>
        /// You can only enter after the Group Leader has created the instance.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_DUNGEON_CANT_ENTER_NOT_OPENED = new SP_SystemMessage(1400361);
        /// <summary>
        /// You can only use this item in a cube.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_REQUIRE_IN_INVENTORY = new SP_SystemMessage(1400362);
        /// <summary>
        /// Your cube is full.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DECOMPRESS_INVENTORY_IS_FULL = new SP_SystemMessage(1400363);
        /// <summary>
        /// You cannot combine different weapon types.
        /// </summary>
        public static readonly SP_SystemMessage STR_COMPOUND_ERROR_DIFFERENT_TYPE = new SP_SystemMessage(1400364);
        /// <summary>
        /// This item cannot be registered for comparison.
        /// </summary>
        public static readonly SP_SystemMessage STR_COMPOUND_ERROR_NOT_COMPARABLE_ITEM = new SP_SystemMessage(1400365);
        /// <summary>
        /// The Seal of Uniformity has been weakened.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDTP_FANATIC_Die_Keynamed = new SP_SystemMessage(1400366);
        /// <summary>
        /// You can now enter the Chamber of Unity.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDTP_FANATIC_DieAll_Keynamed = new SP_SystemMessage(1400367);
        /// <summary>
        /// You have sent too many mails at once and have been termporarily blocked.
        /// Please try again later.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANT_SEND_OVER_MAILS = new SP_SystemMessage(1400375);
        /// <summary>
        /// Optimize Fortress Battle function has been toggled on for smooth game
        /// play. Characters in the vicinity are displayed in simplified forms.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CHAR_HIDE_AUTO_ON = new SP_SystemMessage(1400378);
        /// <summary>
        /// You are being blown away by the wind!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_WindPathIN = new SP_SystemMessage(1400379);
        /// <summary>
        /// Manadar's hidden trap has been tripped!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_Boss_BombDrakan_TargetMSG = new SP_SystemMessage(1400380);
        /// <summary>
        /// The Subjugated Souls have been released!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_Boss_Spectre_Buff = new SP_SystemMessage(1400381);
        /// <summary>
        /// Captain Lakhara is preparing his readonly strike!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_Boss_TombDrakan = new SP_SystemMessage(1400382);
        /// <summary>
        /// Isbariya the Resolute is tapping into his true power!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_Boss_ArchPriest2_01 = new SP_SystemMessage(1400383);
        /// <summary>
        /// The treasure chest vanished because you did not destroy the monsters
        /// within the time limit.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDAbRe_Core_Oops_Reward_Is_Gone = new SP_SystemMessage(1400384);
        /// <summary>
        /// The wind is too strong--you can't break away!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_WindPathNoOUT = new SP_SystemMessage(1400385);
        /// <summary>
        /// Soulcaller's eyes glimmer!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_Boss_Summoner_Reflect = new SP_SystemMessage(1400386);
        /// <summary>
        /// Soulcaller casts the Powerful Smite skill!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_Boss_Summoner_DeadlyCasting = new SP_SystemMessage(1400387);
        /// <summary>
        /// Flarestorm is unleashing an unknown power.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_Boss_ElementalFire_Buff = new SP_SystemMessage(1400388);
        /// <summary>
        /// Someone in this village is selling unique items.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LIMIT_SALE_TEST_DESC03 = new SP_SystemMessage(1400390);
        /// <summary>
        /// Your request has been registered on the Recruit Group Member List.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_MATCH_OFFER_PARTY_POSTED = new SP_SystemMessage(1400392);
        /// <summary>
        /// Your request has been registered on the Apply For Group List.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_MATCH_SEEK_PARTY_POSTED = new SP_SystemMessage(1400393);
        /// <summary>
        /// Your Find Group request was removed because it has not been updated.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_MATCH_POST_DELETED_TOO_OLD = new SP_SystemMessage(1400394);
        /// <summary>
        /// Your Find Group request was removed because you have joined a Group or
        /// Alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_MATCH_POST_DELETED_ENTERED_PARTY = new SP_SystemMessage(1400395);
        /// <summary>
        /// Your Find Group request was removed because your Group or Alliance is
        /// full.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_MATCH_POST_DELETED_PARTY_FULL = new SP_SystemMessage(1400396);
        /// <summary>
        /// Your Find Group request was removed because the Group or Alliance
        /// disbanded.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_MATCH_POST_DELETED_PARTY_BROKE = new SP_SystemMessage(1400397);
        /// <summary>
        /// Captain Adhati has appeared in the Captain's Cabin.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_BOSS_SPAWN_IDAB1_DREADGION = new SP_SystemMessage(1400405);
        /// <summary>
        /// Matches meeting your search conditions have been found.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_MATCH_SEARCH_FOUND = new SP_SystemMessage(1400407);
        /// <summary>
        /// 10 persons have gathered their power.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_DEATHBLOW_COUNT_10 = new SP_SystemMessage(1400408);
        /// <summary>
        /// 20 persons have gathered their power.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_DEATHBLOW_COUNT_20 = new SP_SystemMessage(1400409);
        /// <summary>
        /// 30 persons have gathered their power.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_DEATHBLOW_COUNT_30 = new SP_SystemMessage(1400410);
        /// <summary>
        /// 40 persons have gathered their power.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_DEATHBLOW_COUNT_40 = new SP_SystemMessage(1400411);
        /// <summary>
        /// 50 persons have gathered their power.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_DEATHBLOW_COUNT_50 = new SP_SystemMessage(1400412);
        /// <summary>
        /// 60 persons have gathered their power.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_DEATHBLOW_COUNT_60 = new SP_SystemMessage(1400413);
        /// <summary>
        /// 70 persons have gathered their power.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_DEATHBLOW_COUNT_70 = new SP_SystemMessage(1400414);
        /// <summary>
        /// 80 persons have gathered their power.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_DEATHBLOW_COUNT_80 = new SP_SystemMessage(1400415);
        /// <summary>
        /// 90 persons have gathered their power.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_DEATHBLOW_COUNT_90 = new SP_SystemMessage(1400416);
        /// <summary>
        /// 91 persons have gathered their power.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_DEATHBLOW_COUNT_91 = new SP_SystemMessage(1400417);
        /// <summary>
        /// 92 persons have gathered their power.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_DEATHBLOW_COUNT_92 = new SP_SystemMessage(1400418);
        /// <summary>
        /// 93 persons have gathered their power.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_DEATHBLOW_COUNT_93 = new SP_SystemMessage(1400419);
        /// <summary>
        /// 94 persons have gathered their power.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_DEATHBLOW_COUNT_94 = new SP_SystemMessage(1400420);
        /// <summary>
        /// 95 persons have gathered their power. The Empyrean Avatar has appeared.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_DEATHBLOW_COUNT_95 = new SP_SystemMessage(1400421);
        /// <summary>
        /// 96 persons have gathered their power.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_DEATHBLOW_COUNT_96 = new SP_SystemMessage(1400422);
        /// <summary>
        /// 97 persons have gathered their power.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_DEATHBLOW_COUNT_97 = new SP_SystemMessage(1400423);
        /// <summary>
        /// 98 persons have gathered their power.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_DEATHBLOW_COUNT_98 = new SP_SystemMessage(1400424);
        /// <summary>
        /// 99 persons have gathered their power.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_DEATHBLOW_COUNT_99 = new SP_SystemMessage(1400425);
        /// <summary>
        /// 100 persons have gathered their power. You can now use the Empyrean
        /// Avatar.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_DEATHBLOW_COUNT_100 = new SP_SystemMessage(1400426);
        /// <summary>
        /// You have failed to use the Empyrean Avatar. You will need to gather power
        /// and summon it again.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_DEATHBLOW_FAIL = new SP_SystemMessage(1400427);
        /// <summary>
        /// The first Sphere of Mirage has been activated.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_BUFF_FIRST_OBJECT_ON = new SP_SystemMessage(1400428);
        /// <summary>
        /// The second Sphere of Mirage has been activated. Kaisinel's Agent Veille
        /// prepares to cast the Empyrean Lord's blessing.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_BUFF_SECOND_OBJECT_ON = new SP_SystemMessage(1400429);
        /// <summary>
        /// You may use the Sphere of Mirage again.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_BUFF_CAN_USE_OBJECT = new SP_SystemMessage(1400430);
        /// <summary>
        /// You need more people to activate the Sphere of Mirage.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_BUFF_CANT_USE_OBJECT_NOT_ENOUGH_MEMBER = new SP_SystemMessage(1400431);
        /// <summary>
        /// You are marked as Unavailable. Please reset the setting in System
        /// Preferences to accept the invitation.
        /// </summary>
        public static readonly SP_SystemMessage STR_INFORM_INVITE_REJECT_STATE = new SP_SystemMessage(1400434);
        /// <summary>
        /// You cannot join this race.
        /// </summary>
        public static readonly SP_SystemMessage STR_FACTION_JOIN_ERROR_RACE = new SP_SystemMessage(1400437);
        /// <summary>
        /// Devoted Anurati has appeared in the Great Chapel.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDTP_FANATIC_DrakanNamed_SpawnMSG = new SP_SystemMessage(1400442);
        /// <summary>
        /// Malicious Obscura exhausts the HP of nearby enemies!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_Normal_Stalker_DrainHealth = new SP_SystemMessage(1400443);
        /// <summary>
        /// Misguiding Obscura crouches!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_Normal_Stalker_Sanctuary = new SP_SystemMessage(1400444);
        /// <summary>
        /// Grave Slime is splitting in two!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_Normal_Slime_Isolation = new SP_SystemMessage(1400445);
        /// <summary>
        /// Thurzon the Undying stops its assault and begins reviving.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_Boss_BoneDrake_Sanctuary = new SP_SystemMessage(1400446);
        /// <summary>
        /// Your Apply For Group List request was deleted because you have joined a
        /// Group or Alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_MATCH_SEEK_POST_DELETED_ENTERED_PARTY = new SP_SystemMessage(1400447);
        /// <summary>
        /// You are in normal state.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_FATIGUE_INFO_0_LEVEL = new SP_SystemMessage(1400449);
        /// <summary>
        /// A Level 1 Fatigue Penalty has been applied because you have played too
        /// long. Please log out and take a break.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_FATIGUE_INFO_1_LEVEL = new SP_SystemMessage(1400450);
        /// <summary>
        /// A Level 2 Fatigue Penalty has been applied because you have played too
        /// long. Please log out and take a break.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_FATIGUE_INFO_2_LEVEL = new SP_SystemMessage(1400451);
        /// <summary>
        /// Ride Restriction
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ATTACK_RESTRICTION_RIDE = new SP_SystemMessage(1401093);
        public static readonly SP_SystemMessage STR_MSG_ITEM_RESTRICTION_RIDE = new SP_SystemMessage(1401094);
        public static readonly SP_SystemMessage STR_MSG_PERSONAL_SHOP_RESTRICTION_RIDE = new SP_SystemMessage(1401095);
        public static readonly SP_SystemMessage STR_MSG_GATHER_RESTRICTION_RIDE = new SP_SystemMessage(1401096);
        public static readonly SP_SystemMessage STR_MSG_COMBINE_RESTRICTION_RIDE = new SP_SystemMessage(1401097);
        public static readonly SP_SystemMessage STR_MSG_CANNOT_RIDE_INVALID_LOCATION = new SP_SystemMessage(1401099);
        public static readonly SP_SystemMessage STR_MSG_SKILL_RESTRICTION_RIDE = new SP_SystemMessage(1401132);
        public static readonly SP_SystemMessage STR_MSG_NORIDE_AREA_STOP = new SP_SystemMessage(1401170);
        public static readonly SP_SystemMessage STR_MSG_CANT_SELL_WHILE_IN_RIDE = new SP_SystemMessage(1401210);
        public static readonly SP_SystemMessage STR_MSG_CANT_RIDE = new SP_SystemMessage(1401211);
        public static readonly SP_SystemMessage STR_MSG_NORIDE_TIME_EXPIRE = new SP_SystemMessage(1401220);
        public static readonly SP_SystemMessage STR_MSG_UNRIDE_ABNORMAL_STATE = new SP_SystemMessage(1401254);
        public static readonly SP_SystemMessage STR_MSG_CANNOT_RIDE_ABNORMAL_STATE = new SP_SystemMessage(1401255);
        public static readonly SP_SystemMessage STR_MSG_UNRIDE_DESTROY_ITEM = new SP_SystemMessage(1401426);
        public static readonly SP_SystemMessage STR_MSG_CANNOT_RIDE_NEARBY_CEILING = new SP_SystemMessage(1402950);
        public static readonly SP_SystemMessage STR_MSG_CANT_ENCHANT_ITEM = new SP_SystemMessage(1403363);
        /// <summary>
        /// The Divine Artifact has been activated!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_Boss_ArchPriest_Artifact_Light = new SP_SystemMessage(1400454);
        /// <summary>
        /// The Magic Artifact has been activated!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_Boss_ArchPriest_Artifact_Dark = new SP_SystemMessage(1400455);
        /// <summary>
        /// Isbariya taps into his power to cause a massive explosion!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_Boss_ArchPriest_Artifact_LightBoom = new SP_SystemMessage(1400456);
        /// <summary>
        /// Isbariya releases his magical power!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_Boss_ArchPriest_Artifact_DarkBoom = new SP_SystemMessage(1400457);
        /// <summary>
        /// Isbariya the Resolute has boosted his attack power!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_Boss_ArchPriest_2phase = new SP_SystemMessage(1400459);
        /// <summary>
        /// Isbariya the Resolute has boosted his recovery power!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_Boss_ArchPriest_3phase = new SP_SystemMessage(1400460);
        /// <summary>
        /// Isbariya the Resolute unleashes an intense power.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_Boss_ArchPriest_4phase = new SP_SystemMessage(1400461);
        /// <summary>
        /// Isbariya the Resolute has summoned a Bodyguard Commissioned Officer.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_Boss_ArchPriest_5phase = new SP_SystemMessage(1400462);
        /// <summary>
        /// Isbariya the Resolute inflicts a devastating curse.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_Boss_ArchPriest_6phase = new SP_SystemMessage(1400463);
        /// <summary>
        /// The Warrior Monument has been destroyed. Ahbana the Wicked is on alert.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_NmdSpecter_Spawn = new SP_SystemMessage(1400465);
        /// <summary>
        /// Macunbello's power is weakening.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_NmdLich_weakness1 = new SP_SystemMessage(1400466);
        /// <summary>
        /// Macunbello's power has weakened.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_NmdLich_weakness2 = new SP_SystemMessage(1400467);
        /// <summary>
        /// Macunbello has been crippled.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_NmdLich_weakness3 = new SP_SystemMessage(1400468);
        /// <summary>
        /// Macunbello has left his sanctuary.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_NmdLich_Leave = new SP_SystemMessage(1400469);
        /// <summary>
        /// Ahbana the Wicked has appeared in the Watcher's Nexus.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_NmdSpecter_Start = new SP_SystemMessage(1400470);
        /// <summary>
        /// Hiding Lupukin has appeared.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_NmdShulack_Rufukin = new SP_SystemMessage(1400471);
        /// <summary>
        /// The Aetheric Field Activation Stone is under attack!
        /// </summary>
        public static readonly SP_SystemMessage STR_FIELDABYSS_SHIELD_ATTACKED = new SP_SystemMessage(1400472);
        /// <summary>
        /// The Balaur have destroyed the Aetheric Field Activation Stone.
        /// </summary>
        public static readonly SP_SystemMessage STR_FIELDABYSS_DRAGON_SHIELD_BROKEN = new SP_SystemMessage(1400474);
        /// <summary>
        /// The cocoons are wriggling--something's inside!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDELIM_COCOON_INFO = new SP_SystemMessage(1400475);
        /// <summary>
        /// Cracks appear on the surface of Queen Mosqua's egg.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDELIM_EGG_BREAK = new SP_SystemMessage(1400476);
        /// <summary>
        /// An ascending air current is rising from the spot where the egg was. You
        /// can fly vertically up by spreading your wings and riding the current.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDELIM_WIND_INFO = new SP_SystemMessage(1400477);
        /// <summary>
        /// You are unable to obtain items at the current time.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_RESTRICTED_STATE_CANT_GET_ITEM = new SP_SystemMessage(1400478);
        /// <summary>
        /// You are unable to obtain items at the current time, and cannot
        /// participate in the roll.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_RESTRICTED_STATE_CANT_THROW_DICE = new SP_SystemMessage(1400479);
        /// <summary>
        /// The Seal Protector has fallen. The Rift Orb shines while the seal
        /// weakens.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCatacombs_BigOrb_Spawn = new SP_SystemMessage(1400480);
        /// <summary>
        /// You can only acquire daily quests once per day.
        /// </summary>
        public static readonly SP_SystemMessage STR_FACTION_CAN_NOT_RECEIVE_QUEST_TWICE_A_DAY = new SP_SystemMessage(1400483);
        /// <summary>
        /// Water erupts from the geyser.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_JUMP_TRIGGER_ON_INFO = new SP_SystemMessage(1400485);
        /// <summary>
        /// A gust of air bursts forth.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_WINDBOX_TRIGGER_ON_INFO = new SP_SystemMessage(1400486);
        /// <summary>
        /// Sematariux has cast defensive magic. You will be removed from
        /// Sematariux's Hideout in 2 hours.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_OUT_TIMER_120M = new SP_SystemMessage(1400487);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 1 hour and 30 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_OUT_TIMER_90M = new SP_SystemMessage(1400488);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 1 hour.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_OUT_TIMER_60M = new SP_SystemMessage(1400489);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 30 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_OUT_TIMER_30M = new SP_SystemMessage(1400490);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 15 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_OUT_TIMER_15M = new SP_SystemMessage(1400491);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 10 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_OUT_TIMER_10M = new SP_SystemMessage(1400492);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 5 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_OUT_TIMER_5M = new SP_SystemMessage(1400493);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 3 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_OUT_TIMER_3M = new SP_SystemMessage(1400494);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 2 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_OUT_TIMER_2M = new SP_SystemMessage(1400495);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 1 minute.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_OUT_TIMER_1M = new SP_SystemMessage(1400496);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 30 seconds.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_OUT_TIMER_30S = new SP_SystemMessage(1400497);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 15 seconds.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_OUT_TIMER_15S = new SP_SystemMessage(1400498);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 10 seconds.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_OUT_TIMER_10S = new SP_SystemMessage(1400499);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 5 seconds.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_OUT_TIMER_5S = new SP_SystemMessage(1400500);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 4 seconds.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_OUT_TIMER_4S = new SP_SystemMessage(1400501);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 3 seconds.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_OUT_TIMER_3S = new SP_SystemMessage(1400502);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 2 seconds.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_OUT_TIMER_2S = new SP_SystemMessage(1400503);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 1 second.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_OUT_TIMER_1S = new SP_SystemMessage(1400504);
        /// <summary>
        /// You have been forcibly removed from Sematariux's Hideout by Sematariux's
        /// defensive magic.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_OUT_TIMER_0S = new SP_SystemMessage(1400505);
        /// <summary>
        /// Padmarashka has cast defensive magic. You will be removed from
        /// Padmarashka's Cave in 2 hours.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_OUT_TIMER_120M = new SP_SystemMessage(1400506);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 1 hour and 30 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_OUT_TIMER_90M = new SP_SystemMessage(1400507);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 1 hour.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_OUT_TIMER_60M = new SP_SystemMessage(1400508);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 30 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_OUT_TIMER_30M = new SP_SystemMessage(1400509);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 15 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_OUT_TIMER_15M = new SP_SystemMessage(1400510);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 10 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_OUT_TIMER_10M = new SP_SystemMessage(1400511);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 5 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_OUT_TIMER_5M = new SP_SystemMessage(1400512);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 3 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_OUT_TIMER_3M = new SP_SystemMessage(1400513);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 2 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_OUT_TIMER_2M = new SP_SystemMessage(1400514);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 1 minute.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_OUT_TIMER_1M = new SP_SystemMessage(1400515);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 30 seconds.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_OUT_TIMER_30S = new SP_SystemMessage(1400516);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 15 seconds.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_OUT_TIMER_15S = new SP_SystemMessage(1400517);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 10 seconds.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_OUT_TIMER_10S = new SP_SystemMessage(1400518);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 5 seconds.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_OUT_TIMER_5S = new SP_SystemMessage(1400519);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 4 seconds.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_OUT_TIMER_4S = new SP_SystemMessage(1400520);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 3 seconds.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_OUT_TIMER_3S = new SP_SystemMessage(1400521);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 2 seconds.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_OUT_TIMER_2S = new SP_SystemMessage(1400522);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 1 second.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_OUT_TIMER_1S = new SP_SystemMessage(1400523);
        /// <summary>
        /// You have been forcibly removed from Padmarashka's Cave by Padmarashka's
        /// defensive magic.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_OUT_TIMER_0S = new SP_SystemMessage(1400524);
        /// <summary>
        /// Sematariux is about to lay eggs.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_LAY_EGG = new SP_SystemMessage(1400525);
        /// <summary>
        /// Padmarashka is about to lay eggs.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_LAY_EGG = new SP_SystemMessage(1400526);
        /// <summary>
        /// Lowly Daevas such as you would dare?
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_START_1 = new SP_SystemMessage(1400527);
        /// <summary>
        /// You have leapt into certain death!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_START_1 = new SP_SystemMessage(1400528);
        /// <summary>
        /// Kaisinel's Agent Veille has engaged in battle to defend Inggison.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_GODELITE_START_1 = new SP_SystemMessage(1400529);
        /// <summary>
        /// Kaisinel's Agent Veille has engaged in battle to defend Inggison.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_GODELITE_START_2 = new SP_SystemMessage(1400530);
        /// <summary>
        /// Kaisinel's Agent Veille has engaged in battle to defend Inggison.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_GODELITE_START_3 = new SP_SystemMessage(1400531);
        /// <summary>
        /// Kaisinel's Agent Veille has engaged in battle to defend Inggison.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_GODELITE_START_4 = new SP_SystemMessage(1400532);
        /// <summary>
        /// Marchutan's Agent Mastarius has engaged in battle to defend Gelkmaros.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_GODELITE_START_1 = new SP_SystemMessage(1400533);
        /// <summary>
        /// Marchutan's Agent Mastarius has engaged in battle to defend Gelkmaros.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_GODELITE_START_2 = new SP_SystemMessage(1400534);
        /// <summary>
        /// Marchutan's Agent Mastarius has engaged in battle to defend Gelkmaros.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_GODELITE_START_3 = new SP_SystemMessage(1400535);
        /// <summary>
        /// Marchutan's Agent Mastarius has engaged in battle to defend Gelkmaros.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_GODELITE_START_4 = new SP_SystemMessage(1400536);
        /// <summary>
        /// I grieve for I couldn't become a dragon!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_START_2 = new SP_SystemMessage(1400537);
        /// <summary>
        /// I never cared much for the responsibility of breeding!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_START_3 = new SP_SystemMessage(1400538);
        /// <summary>
        /// I laugh at you pathetic Daevas who think you can defeat me!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_START_4 = new SP_SystemMessage(1400539);
        /// <summary>
        /// The responsibility of breeding is my will!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_START_2 = new SP_SystemMessage(1400540);
        /// <summary>
        /// I must protect the eggs!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_START_3 = new SP_SystemMessage(1400541);
        /// <summary>
        /// You will never see the light of day again!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_START_4 = new SP_SystemMessage(1400542);
        /// <summary>
        /// You must be in an Alliance to access this area.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ENTER_ONLY_FORCE_DON = new SP_SystemMessage(1400544);
        /// <summary>
        /// You can advance to level 10 only after you have completed the class
        /// change quest.
        /// </summary>
        public static readonly SP_SystemMessage STR_LEVEL_LIMIT_QUEST_NOT_FINISHED1 = new SP_SystemMessage(1400545);
        /// <summary>
        /// Cannot perform path finding--the cooldown timer has not expired.
        /// </summary>
        public static readonly SP_SystemMessage STR_FIND_POS_CANT_USE_UNTIL_DELAYTIME = new SP_SystemMessage(1400551);
        /// <summary>
        /// You cannot invite anymore as the Alliance League is full.
        /// </summary>
        public static readonly SP_SystemMessage STR_UNION_CANT_ADD_NEW_MEMBER = new SP_SystemMessage(1400565);
        /// <summary>
        /// You have don't have permission to invite people to the League.
        /// </summary>
        public static readonly SP_SystemMessage STR_UNION_ONLY_LEADER_CAN_INVITE = new SP_SystemMessage(1400566);
        /// <summary>
        /// You cannot invite your own alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_UNION_CANT_INVITE_SELF = new SP_SystemMessage(1400568);
        /// <summary>
        /// The player you invited to the Alliance League is currently offline.
        /// </summary>
        public static readonly SP_SystemMessage STR_UNION_OFFLINE_MEMBER = new SP_SystemMessage(1400569);
        /// <summary>
        /// You cannot use the Alliance League invitation function while you are
        /// dead.
        /// </summary>
        public static readonly SP_SystemMessage STR_UNION_CANT_INVITE_WHEN_DEAD = new SP_SystemMessage(1400570);
        /// <summary>
        /// You have left the Alliance League.
        /// </summary>
        public static readonly SP_SystemMessage STR_UNION_LEAVE_ME = new SP_SystemMessage(1400571);
        /// <summary>
        /// Only an alliance captain can leave the Alliance League.
        /// </summary>
        public static readonly SP_SystemMessage STR_UNION_ONLY_LEADER_CAN_LEAVE = new SP_SystemMessage(1400573);
        /// <summary>
        /// Only the league leader can kick out an alliance from the Alliance League.
        /// </summary>
        public static readonly SP_SystemMessage STR_UNION_ONLY_LEADER_CAN_BAN = new SP_SystemMessage(1400577);
        /// <summary>
        /// You cannot remove your own Alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_UNION_CANT_BAN_SELF = new SP_SystemMessage(1400578);
        /// <summary>
        /// The Alliance League has disbanded due to an insufficient number of
        /// alliances.
        /// </summary>
        public static readonly SP_SystemMessage STR_UNION_DISPERSED = new SP_SystemMessage(1400579);
        /// <summary>
        /// You are now the League leader.
        /// </summary>
        public static readonly SP_SystemMessage STR_UNION_YOU_BECOME_NEW_LEADER = new SP_SystemMessage(1400582);
        /// <summary>
        /// Only the league leader can transfer the league leader authority to an
        /// alliance captain.
        /// </summary>
        public static readonly SP_SystemMessage STR_UNION_ONLY_LEADER_CAN_CHANGE_LEADER = new SP_SystemMessage(1400583);
        /// <summary>
        /// You cannot transfer the league leadership to someone who isn't an
        /// alliance captain.
        /// </summary>
        public static readonly SP_SystemMessage STR_UNION_ONLY_CAN_CHANGE_LEADER_TO_FORCE_LEADER = new SP_SystemMessage(1400584);
        /// <summary>
        /// You cannot transfer leadership to yourself.
        /// </summary>
        public static readonly SP_SystemMessage STR_UNION_CANT_CHANGE_LEADER_SELF = new SP_SystemMessage(1400585);
        /// <summary>
        /// You cannot transfer the leadership to a player outside your League.
        /// </summary>
        public static readonly SP_SystemMessage STR_UNION_CANT_CHANGE_LEADER_OTHER_UNION = new SP_SystemMessage(1400586);
        /// <summary>
        /// You are now the League leader.
        /// </summary>
        public static readonly SP_SystemMessage STR_UNION_YOU_BECOME_NEW_LEADER_TIMEOUT = new SP_SystemMessage(1400587);
        /// <summary>
        /// You cannot change it to an unclaimed alliance number.
        /// </summary>
        public static readonly SP_SystemMessage STR_UNION_CANT_CHANGE_FORCE_NUMBER = new SP_SystemMessage(1400591);
        /// <summary>
        /// You cannot change the league leader's alliance number.
        /// </summary>
        public static readonly SP_SystemMessage STR_UNION_CANT_CHANGE_LEADER_NUMBER = new SP_SystemMessage(1400592);
        /// <summary>
        /// Only the League leader can change the Alliance number.
        /// </summary>
        public static readonly SP_SystemMessage STR_UNION_ONLY_LEADER_CAN_CHANGE_FORCE_NUMBER = new SP_SystemMessage(1400593);
        /// <summary>
        /// The bulkhead has been activated and the passage between the First Armory
        /// and Gravity Control has been sealed.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_SHIELD_A_SPAWN_IDAB1_Dreadgion01 = new SP_SystemMessage(1400595);
        /// <summary>
        /// The bulkhead has been activated and the passage between the Second Armory
        /// and Gravity Control has been sealed.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_SHIELD_B_SPAWN_IDAB1_Dreadgion01 = new SP_SystemMessage(1400596);
        /// <summary>
        /// You are not in an Alliance League.
        /// </summary>
        public static readonly SP_SystemMessage STR_UNION_YOU_ARE_NOT_UNION_MEMBER = new SP_SystemMessage(1400601);
        /// <summary>
        /// The alliance captain is not part of the Alliance League.
        /// </summary>
        public static readonly SP_SystemMessage STR_UNION_ONLY_CAN_BAN_FORCE_LEADER = new SP_SystemMessage(1400602);
        /// <summary>
        /// The bulkhead has been activated and the passage between the First Armory
        /// and Gravity Control has been sealed.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_SHIELD_A_SPAWN_IDDreadgion02 = new SP_SystemMessage(1400604);
        /// <summary>
        /// The bulkhead has been activated and the passage between the Second Armory
        /// and Gravity Control has been sealed.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_SHIELD_B_SPAWN_IDDreadgion02 = new SP_SystemMessage(1400605);
        /// <summary>
        /// Omega summons a creature.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_RaidShowTime_Phase1 = new SP_SystemMessage(1400606);
        /// <summary>
        /// Omega summons a powerful creature.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_RaidShowTime_Phase2 = new SP_SystemMessage(1400607);
        /// <summary>
        /// Omega summons a healing creature.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_RaidShowTime_Phase3 = new SP_SystemMessage(1400608);
        /// <summary>
        /// Omega summons a creature that creates barriers.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_RaidShowTime_Phase4 = new SP_SystemMessage(1400609);
        /// <summary>
        /// Attack of poison and paralysis begins.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_RaidShowTime_Phase1 = new SP_SystemMessage(1400610);
        /// <summary>
        /// Attack that restricts physical and magical assaults begins.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_RaidShowTime_Phase2 = new SP_SystemMessage(1400611);
        /// <summary>
        /// Ragnarok's acidic fluid appears.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_RaidShowTime_Phase3 = new SP_SystemMessage(1400612);
        /// <summary>
        /// Powerful continuous attacks and reflections begin.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_RaidShowTime_Phase4 = new SP_SystemMessage(1400613);
        /// <summary>
        /// You cannot invite someone who doesn't belong to an alliance to the
        /// league.
        /// </summary>
        public static readonly SP_SystemMessage STR_UNION_ONLY_INVITE_FORCE_MEMBER = new SP_SystemMessage(1400614);
        /// <summary>
        /// Only available while in an Alliance League.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANNOT_SPLIT_UNION = new SP_SystemMessage(1400625);
        /// <summary>
        /// An infiltration passage into the Chantra Dredgion has opened.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_OPEN_IDDREADGION_02 = new SP_SystemMessage(1400628);
        /// <summary>
        /// An infiltration passage into the Terath Dredgion has opened.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_OPEN_IDDREADGION_03 = new SP_SystemMessage(1401398);
        /// <summary>
        /// An infiltration passage into the Durga Dredgion has opened.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_OPEN_IDDREADGION_04 = new SP_SystemMessage(1401894);
        /// <summary>
        /// An infiltration passage into the Kamar Battlefield has opened.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_OPEN_IDKAMAR = new SP_SystemMessage(1401730);
        /// <summary>
        /// You can now participate in the Ophidan Bridge battle.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_OPEN_OPHIDAN_WAR = new SP_SystemMessage(1401947);
        /// <summary>
        /// You aborted the action of applying returned results.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_REIDENTIFY_APPLY_NO = new SP_SystemMessage(1401911);
        /// <summary>
        /// You can take part in the Runatorium Battle.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_OPEN_IDLDF5_Fortress_Re = new SP_SystemMessage(1402192);
        /// <summary>
        /// You may participate in the Iron Wall Warfront.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_OPEN_BASTION_WAR = new SP_SystemMessage(1402032);
        /// <summary>
        /// The Destroyer Kunax will stop focusing its target and return to its
        /// original position.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDLDF5_FORTRESS_RE_RETURNTOSP = new SP_SystemMessage(1402578);
        /// <summary>
        /// You can save one of the two Reians imprisoned in the cocoon.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDELIM_Cocoon_Yell = new SP_SystemMessage(1400630);
        /// <summary>
        /// Supplies Storage teleport device has been created at Escape Hatch.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_WAREHOUSETELEPORTER_CREATED_IDDREADGION_02_01 = new SP_SystemMessage(1400631);
        /// <summary>
        /// Captain Zanata has appeared in the Captain's Cabin.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_BOSS_SPAWN_IDDREADGION_02 = new SP_SystemMessage(1400632);
        /// <summary>
        /// Officer Kamanya has appeared in Gravity Control.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_BONUSNPC_SPAWN_IDDREADGION_02 = new SP_SystemMessage(1400633);
        /// <summary>
        /// A treasure chest will appear if you defeat Ebonsoul within one minute.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDAbRe_Core_NmdC_Light_Die = new SP_SystemMessage(1400634);
        /// <summary>
        /// A treasure chest will appear if you defeat Rukril within one minute.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDAbRe_Core_NmdC_Dark_Die = new SP_SystemMessage(1400635);
        /// <summary>
        /// A treasure chest has appeared.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDAbRe_Core_NmdC_BoxSpawn = new SP_SystemMessage(1400636);
        /// <summary>
        /// Yamennes opens the Spawn Gate and begins to summon his minions.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDAbRe_Core_NmdD_SummonStart = new SP_SystemMessage(1400637);
        /// <summary>
        /// There is no space in the Pet Pouch.
        /// </summary>
        public static readonly SP_SystemMessage STR_WAREHOUSE_TOO_MANY_ITEMS_TOYPET_WAREHOUSE = new SP_SystemMessage(1400638);
        /// <summary>
        /// Your Favorites list is full.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_COMBINE_FAVORIT_LIST_FULL = new SP_SystemMessage(1400639);
        /// <summary>
        /// Supplies Storage teleport device has been created at the Secondary Escape
        /// Hatch.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_WAREHOUSETELEPORTER_CREATED_IDDREADGION_02_02 = new SP_SystemMessage(1400641);
        /// <summary>
        /// This is not a usable pet egg.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PET_NOT_PET_COUPON = new SP_SystemMessage(1400642);
        /// <summary>
        /// That name is invalid. Please try another..
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PET_NOT_AVALIABE_NAME = new SP_SystemMessage(1400643);
        /// <summary>
        /// You cannot put this item in the Pet Pouch.
        /// </summary>
        public static readonly SP_SystemMessage STR_WAREHOUSE_CANT_DEPOSIT_ITEM_TOYPET_WAREHOUSE = new SP_SystemMessage(1400647);
        /// <summary>
        /// You cannot combine equipped items.
        /// </summary>
        public static readonly SP_SystemMessage STR_COMPOUND_ERROR_EQUIPED_ITEM = new SP_SystemMessage(1400648);
        /// <summary>
        /// Life energy begins to course through your body.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_BARD_BUFF_LIFE = new SP_SystemMessage(1400649);
        /// <summary>
        /// You feel all your muscles becoming harder.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_BARD_BUFF_PROTECTION = new SP_SystemMessage(1400650);
        /// <summary>
        /// You already have the selected pet.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_TOYPET_ALREADY_TAMED_PET = new SP_SystemMessage(1400651);
        /// <summary>
        /// Captain's Cabin teleport device has been created at the end of the
        /// Central Passage.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_BOSSTELEPORTER_CREATED_IDDREDAGION_02 = new SP_SystemMessage(1400652);
        /// <summary>
        /// There is an object of great power nearby.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCROMEDE_SKILL = new SP_SystemMessage(1400653);
        /// <summary>
        /// You can use a Silver Blade Rotan to destroy the rock door leading to the
        /// Temple Vault.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCROMEDE_DOOR = new SP_SystemMessage(1400654);
        /// <summary>
        /// You have acquired the 'Cool Water' effect from the garden fountain.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCROMEDE_BUFF_01 = new SP_SystemMessage(1400655);
        /// <summary>
        /// You have acquired the 'Sweet Fruit' effect from the fruit basket.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCROMEDE_BUFF_02 = new SP_SystemMessage(1400656);
        /// <summary>
        /// You have acquired the 'Tasty Meat' effect from the Porgus Barbecue.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCROMEDE_BUFF_03 = new SP_SystemMessage(1400657);
        /// <summary>
        /// You have acquired the 'Prophet's Blessing' effect from the Prophet's
        /// Tower.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCROMEDE_BUFF_04 = new SP_SystemMessage(1400658);
        /// <summary>
        /// You sense a movement in Taloc's Roots. You won't be able to meet him
        /// unless you hurry.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDELIM_HYAS_SPAWN_INFO = new SP_SystemMessage(1400659);
        /// <summary>
        /// Smoke is being discharged. Exposure to smoke will destroy Kinquid's
        /// Barrier.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDELIM_GAS_INFO = new SP_SystemMessage(1400660);
        /// <summary>
        /// Sematariux has died. You will be removed from Sematariux's Hideout in 30
        /// minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_KILLED_OUT_TIMER_30M = new SP_SystemMessage(1400661);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 25 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_KILLED_OUT_TIMER_25M = new SP_SystemMessage(1400662);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 20 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_KILLED_OUT_TIMER_20M = new SP_SystemMessage(1400663);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 15 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_KILLED_OUT_TIMER_15M = new SP_SystemMessage(1400664);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 10 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_KILLED_OUT_TIMER_10M = new SP_SystemMessage(1400665);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 5 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_KILLED_OUT_TIMER_5M = new SP_SystemMessage(1400666);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 4 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_KILLED_OUT_TIMER_4M = new SP_SystemMessage(1400667);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 3 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_KILLED_OUT_TIMER_3M = new SP_SystemMessage(1400668);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 2 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_KILLED_OUT_TIMER_2M = new SP_SystemMessage(1400669);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 1 minute.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_KILLED_OUT_TIMER_1M = new SP_SystemMessage(1400670);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 30 seconds.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_KILLED_OUT_TIMER_30S = new SP_SystemMessage(1400671);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 15 seconds.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_KILLED_OUT_TIMER_15S = new SP_SystemMessage(1400672);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 10 seconds.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_KILLED_OUT_TIMER_10S = new SP_SystemMessage(1400673);
        /// <summary>
        /// You will be removed from Sematariux's Hideout in 5 seconds.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_KILLED_OUT_TIMER_5S = new SP_SystemMessage(1400674);
        /// <summary>
        /// Padmarashka has died. You will be removed from Padmarashka's Cave in 30
        /// minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_KILLED_OUT_TIMER_30M = new SP_SystemMessage(1400675);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 25 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_KILLED_OUT_TIMER_25M = new SP_SystemMessage(1400676);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 20 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_KILLED_OUT_TIMER_20M = new SP_SystemMessage(1400677);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 15 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_KILLED_OUT_TIMER_15M = new SP_SystemMessage(1400678);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 10 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_KILLED_OUT_TIMER_10M = new SP_SystemMessage(1400679);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 5 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_KILLED_OUT_TIMER_5M = new SP_SystemMessage(1400680);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 4 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_KILLED_OUT_TIMER_4M = new SP_SystemMessage(1400681);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 3 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_KILLED_OUT_TIMER_3M = new SP_SystemMessage(1400682);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 2 minutes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_KILLED_OUT_TIMER_2M = new SP_SystemMessage(1400683);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 1 minute.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_KILLED_OUT_TIMER_1M = new SP_SystemMessage(1400684);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 30 seconds.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_KILLED_OUT_TIMER_30S = new SP_SystemMessage(1400685);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 15 seconds.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_KILLED_OUT_TIMER_15S = new SP_SystemMessage(1400686);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 10 seconds.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_KILLED_OUT_TIMER_10S = new SP_SystemMessage(1400687);
        /// <summary>
        /// You will be removed from Padmarashka's Cave in 5 seconds.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_KILLED_OUT_TIMER_5S = new SP_SystemMessage(1400688);
        /// <summary>
        /// The destruction of the Huge Aether Fragment has destabilized the
        /// artifact!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDAbRe_Core_Artifact_Die_01 = new SP_SystemMessage(1400689);
        /// <summary>
        /// The destruction of the Huge Aether Fragment has put the artifact
        /// protector on alert!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDAbRe_Core_Artifact_Die_02 = new SP_SystemMessage(1400690);
        /// <summary>
        /// The destruction of the Huge Aether Fragment has caused abnormality on the
        /// artifact. The artifact protector is furious!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDAbRe_Core_Artifact_Die_03 = new SP_SystemMessage(1400691);
        /// <summary>
        /// The pet has been renamed.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_TOYPET_NAME_CHANGED = new SP_SystemMessage(1400693);
        /// <summary>
        /// You already have a pet of the same name. Please choose another name.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_TOYPET_EXISTING_NAME = new SP_SystemMessage(1400694);
        /// <summary>
        /// You cannot feed it right now.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_TOYPET_FEED_CANT_NOW = new SP_SystemMessage(1400695);
        /// <summary>
        /// You are too far from your pet to feed it.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSGBOX_TOYPET_FEED_CANT_FEED_TOO_FAR = new SP_SystemMessage(1400699);
        /// <summary>
        /// You cannot feed your pet while moving.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSGBOX_TOYPET_FEED_CANT_FEED_WHEN_MOVING = new SP_SystemMessage(1400700);
        /// <summary>
        /// You have obtained an object with great power. For quick access, drag the
        /// item from your Cube to your Quickbar.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDCROMEDE_SKILL_01 = new SP_SystemMessage(1400701);
        /// <summary>
        /// You have obtained a new item from the selected target.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GET_QUEST_ITEM = new SP_SystemMessage(1400703);
        /// <summary>
        /// You must destroy the enemies of Taloc. It allows you to acquire objects
        /// with great power.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_NOTICE_LOOT_SKILL_ITEM = new SP_SystemMessage(1400704);
        /// <summary>
        /// You cannot kick yourself out of the channel.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_CANT_BAN_SELF = new SP_SystemMessage(1400705);
        /// <summary>
        /// You cannot kick yourself out of the channel.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_CANT_BAN_SELF = new SP_SystemMessage(1400706);
        /// <summary>
        /// You cannot transfer leadership to yourself.
        /// </summary>
        public static readonly SP_SystemMessage STR_PARTY_CANT_CHANGE_LEADER_SELF = new SP_SystemMessage(1400707);
        /// <summary>
        /// You cannot transfer leadership to yourself.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_CANT_CHANGE_LEADER_SELF = new SP_SystemMessage(1400708);
        /// <summary>
        /// You cannot use it because the version of your package is too low.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_NO_RIGHT_PACKAGE_VERSION = new SP_SystemMessage(1400709);
        /// <summary>
        /// Items stored in the surrendered pet's bag have been returned to your
        /// cube.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_TOYPET_RETURN_MASTER_ITEM = new SP_SystemMessage(1400710);
        /// <summary>
        /// You must defeat the protector within the time limit to wake Padmarashka
        /// from the Protective Slumber.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_GUARDIAN_START = new SP_SystemMessage(1400711);
        /// <summary>
        /// Padmarashka has summoned the protector once again.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_GUARDIAN_FAIL = new SP_SystemMessage(1400712);
        /// <summary>
        /// Hamerun has dropped a treasure chest.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDNOVICE_HAMEROON_TREASUREBOX_SPAWN = new SP_SystemMessage(1400713);
        /// <summary>
        /// Cannot find the item to combine.
        /// </summary>
        public static readonly SP_SystemMessage STR_COMPOUND_ITEM_NO_TARGET_ITEM = new SP_SystemMessage(1400717);
        /// <summary>
        /// Cannot find the item to remove the combination from.
        /// </summary>
        public static readonly SP_SystemMessage STR_DECOMPOUND_ITEM_NO_TARGET_ITEM = new SP_SystemMessage(1400718);
        /// <summary>
        /// You cannot expel the alliance captain.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_CANT_BANISH_LEADER = new SP_SystemMessage(1400719);
        /// <summary>
        /// You cannot appoint yourself as an alliance vice captain.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_CANT_PROMOTE_MANAGER_SELF = new SP_SystemMessage(1400720);
        /// <summary>
        /// You are already appointed as an alliance vice captain.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_CANT_PROMOTE_MANAGER_AGAIN = new SP_SystemMessage(1400721);
        /// <summary>
        /// You cannot demote yourself to an alliance member.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_CANT_DEMOTE_MANAGER_SELF = new SP_SystemMessage(1400722);
        /// <summary>
        /// You cannot demote an alliance member.
        /// </summary>
        public static readonly SP_SystemMessage STR_FORCE_CANT_DEMOTE_MANAGER_AGAIN = new SP_SystemMessage(1400723);
        /// <summary>
        /// Thunder Storm has appeared.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_SUMMON_THUNDER = new SP_SystemMessage(1400724);
        /// <summary>
        /// Terra Blast has appeared.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_SUMMON_EARTH = new SP_SystemMessage(1400725);
        /// <summary>
        /// Acid mist has covered some areas.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_SUMMON_POISON = new SP_SystemMessage(1400726);
        /// <summary>
        /// Sematariux has awoken from the Protective Slumber.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LF4_DRAMATA_AWAKENING = new SP_SystemMessage(1400727);
        /// <summary>
        /// Padmarashka has awoken from the Protective Slumber.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF4_DRAMATA_AWAKENING = new SP_SystemMessage(1400728);
        /// <summary>
        /// Yamennes's threat level has been reset!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDAbRe_Core_NmdD_ResetAggro = new SP_SystemMessage(1400729);
        /// <summary>
        /// A summoned Lapilima is healing Yamennes!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDAbRe_Core_NmdD_Heal = new SP_SystemMessage(1400730);
        /// <summary>
        /// Yamennes Blindsight has appeared!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDAbRe_Core_NmdD_Wakeup = new SP_SystemMessage(1400731);
        /// <summary>
        /// Yamennes Painflare has appeared!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDAbRe_Core_NmdDH_Wakeup = new SP_SystemMessage(1400732);
        /// <summary>
        /// You are in an altered state and cannot summon a pet.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_TOYPET_CANT_SUMMON_ABNORMAL_STATE = new SP_SystemMessage(1400734);
        /// <summary>
        /// You are in an altered state and cannot dismiss a pet.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_TOYPET_CANT_UNSUMMON_ABNORMAL_STATE = new SP_SystemMessage(1400736);
        /// <summary>
        /// Item couldn't be registered due to a change in the fees.
        /// </summary>
        public static readonly SP_SystemMessage STR_VENDOR_CAN_NOT_REGISTER_ITEM_FEE_CHANGED = new SP_SystemMessage(1400738);
        /// <summary>
        /// The first Sphere of Destiny has been activated.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_BUFF_FIRST_OBJECT_ON_DF = new SP_SystemMessage(1400739);
        /// <summary>
        /// The second Sphere of Destiny has been activated. Marchutan's Agent
        /// Mastarius prepares to cast the Empyrean Lord's blessing.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_BUFF_SECOND_OBJECT_ON_DF = new SP_SystemMessage(1400740);
        /// <summary>
        /// You may use the Sphere of Destiny again.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_BUFF_CAN_USE_OBJECT_DF = new SP_SystemMessage(1400741);
        /// <summary>
        /// You need more people to activate the Sphere of Destiny.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GODELITE_BUFF_CANT_USE_OBJECT_NOT_ENOUGH_MEMBER_DF = new SP_SystemMessage(1400742);
        /// <summary>
        /// Such basic crafting doesn't affect your skill level, Master.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DONT_GET_COMBINE_EXP_GRAND_MASTER = new SP_SystemMessage(1400743);
        /// <summary>
        /// You cannot modify equipped items.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CHANGE_ITEM_SKIN_CANT_CHANGE_EQUIPED_ITEM_SKIN = new SP_SystemMessage(1400744);
        /// <summary>
        /// You cannot preview an item that you cannot equip.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CHANGE_ITEM_SKIN_PREVIEW_INVALID_COSMETIC = new SP_SystemMessage(1400745);
        /// <summary>
        /// High Elder Roamim's threat level has reset!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_Underpass_Nephilim_Raid_ResetAggro = new SP_SystemMessage(1400746);
        /// <summary>
        /// High Elder Roamim is furious!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_Underpass_Nephilim_Raid_Rage = new SP_SystemMessage(1400747);
        /// <summary>
        /// High Elder Roamim has summoned players.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_Underpass_Nephilim_Raid_Recall = new SP_SystemMessage(1400748);
        /// <summary>
        /// You do not have the authority to make this decision.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PARTY_FORCE_NO_RIGHT_TO_DECIDE = new SP_SystemMessage(1400749);
        /// <summary>
        /// You cannot buy an item you have registered yourself.
        /// </summary>
        public static readonly SP_SystemMessage STR_VENDOR_CAN_NOT_BUY_MY_REGISTER_ITEM = new SP_SystemMessage(1400750);
        /// <summary>
        /// Commander Bakarma has appeared at Beritra's Oracle.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_BOSS_SPAWN_IDDF3_DRAGON = new SP_SystemMessage(1400751);
        /// <summary>
        /// An object of great power waits in your cube. Transform into a mighty
        /// being with Taloc's Fruit.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_KASPAFRUIT_INFO = new SP_SystemMessage(1400752);
        /// <summary>
        /// An object of great power waits in your cube. Launch a powerful aerial
        /// attack with Taloc's Tears.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_KASPATEAR_INFO = new SP_SystemMessage(1400753);
        /// <summary>
        /// An object of great power waits in Shishir's carcass. Obtain it, then
        /// register it in the skill window.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_SHISHIR_INFO = new SP_SystemMessage(1400754);
        /// <summary>
        /// An object of great power waits in Gellmar's carcass. Obtain it, then
        /// register it in the skill window.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GELMAR_INFO = new SP_SystemMessage(1400755);
        /// <summary>
        /// An object of great power waits in Neith's carcass. Obtain it, then
        /// register it in the skill window.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_RAGOS_INFO = new SP_SystemMessage(1400756);
        /// <summary>
        /// You must kill Afrane, Saraswati, Lakshmi, and Nimbarka to make Commander
        /// Bakarma appear.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_BOSS_SPAWN_IDDF3_DRAGON_1 = new SP_SystemMessage(1400757);
        /// <summary>
        /// You must kill 3 more Adjutants to make Commander Bakarma appear.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_BOSS_SPAWN_IDDF3_DRAGON_2 = new SP_SystemMessage(1400758);
        /// <summary>
        /// You must kill 2 more Adjutants to make Commander Bakarma appear.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_BOSS_SPAWN_IDDF3_DRAGON_3 = new SP_SystemMessage(1400759);
        /// <summary>
        /// You must kill 1 more Adjutant to make Commander Bakarma appear.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_BOSS_SPAWN_IDDF3_DRAGON_4 = new SP_SystemMessage(1400760);
        /// <summary>
        /// You are now a Mentor.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_MENTOR_START = new SP_SystemMessage(1400762);
        /// <summary>
        /// You are no longer a Mentor.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_MENTOR_END = new SP_SystemMessage(1400764);
        /// <summary>
        /// The Tainted Inina is now open.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Li_01 = new SP_SystemMessage(1400775);
        /// <summary>
        /// You cannot open it because there are no users of levels 10 - 19.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Li_02 = new SP_SystemMessage(1400776);
        /// <summary>
        /// You cannot open that without a Mentor.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Li_03 = new SP_SystemMessage(1400777);
        /// <summary>
        /// Speak to the Kaidan Head Priest while disguised as a Draconute Guard to
        /// receive a Tribute Chest.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Li_04 = new SP_SystemMessage(1400778);
        /// <summary>
        /// The Tribute Chest can only be opened by someone disguised as a Drakan
        /// Envoy.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Li_05 = new SP_SystemMessage(1400779);
        /// <summary>
        /// The Lepharist Revolutionary hideout is now open.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Li_06 = new SP_SystemMessage(1400780);
        /// <summary>
        /// You cannot open it because there are no users of levels 20 - 29.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Li_07 = new SP_SystemMessage(1400781);
        /// <summary>
        /// You cannot open that without a Mentor.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Li_08 = new SP_SystemMessage(1400782);
        /// <summary>
        /// The Asmodian hideout is now open.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Li_09 = new SP_SystemMessage(1400783);
        /// <summary>
        /// You cannot open it because there are no users of levels 30 - 39.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Li_10 = new SP_SystemMessage(1400784);
        /// <summary>
        /// You cannot open that without a Mentor.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Li_11 = new SP_SystemMessage(1400785);
        /// <summary>
        /// The Ward Orb is now open.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Da_01 = new SP_SystemMessage(1400786);
        /// <summary>
        /// You cannot open it because there are no users of levels 10 - 19.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Da_02 = new SP_SystemMessage(1400787);
        /// <summary>
        /// You cannot open that without a Mentor.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Da_03 = new SP_SystemMessage(1400788);
        /// <summary>
        /// Speak to the Mau High Priest while disguised as a Draconute Guard to
        /// receive a Tribute.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Da_04 = new SP_SystemMessage(1400789);
        /// <summary>
        /// The Tribute Chest can only be opened by someone disguised as a High Rank
        /// Drakan Envoy.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Da_05 = new SP_SystemMessage(1400790);
        /// <summary>
        /// The Ward Globe is now open.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Da_06 = new SP_SystemMessage(1400791);
        /// <summary>
        /// You cannot open it because there are no users of levels 20 - 29.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Da_07 = new SP_SystemMessage(1400792);
        /// <summary>
        /// You cannot open that without a Mentor.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Da_08 = new SP_SystemMessage(1400793);
        /// <summary>
        /// The Morheim Observatory Auxiliary Device is now open.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Da_09 = new SP_SystemMessage(1400794);
        /// <summary>
        /// You cannot open it because there are no users of levels 30 - 39.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Da_10 = new SP_SystemMessage(1400795);
        /// <summary>
        /// You cannot open that without a Mentor.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Da_11 = new SP_SystemMessage(1400796);
        /// <summary>
        /// Are you sure you want to seal it?
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_CONFIRM_START = new SP_SystemMessage(1400799);
        /// <summary>
        /// Are you sure you want to unseal it?
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_CONFIRM_UNSEAL = new SP_SystemMessage(1400800);
        /// <summary>
        /// The seal will be removed immediately.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_CONFIRM_UNSEALINSTANT = new SP_SystemMessage(1400801);
        /// <summary>
        /// Sealed Item
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_STATUS = new SP_SystemMessage(1400802);
        /// <summary>
        /// Unseal Pending
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_STATUS_UNSEALWAIT = new SP_SystemMessage(1400803);
        /// <summary>
        /// You cannot seal an item that is already sealed.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_RESEAL = new SP_SystemMessage(1400810);
        /// <summary>
        /// You cannot trade sealed items.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_TRADE = new SP_SystemMessage(1400811);
        /// <summary>
        /// You cannot sell sealed items in a private store.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_SHOP = new SP_SystemMessage(1400812);
        /// <summary>
        /// You cannot sell sealed items at the Broker.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_AUCTION = new SP_SystemMessage(1400813);
        /// <summary>
        /// You cannot mail sealed items.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_MAIL = new SP_SystemMessage(1400814);
        /// <summary>
        /// You cannot store sealed items in the account warehouse.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_ACCOUNT = new SP_SystemMessage(1400815);
        /// <summary>
        /// You cannot store sealed items in the legion warehouse.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_GUILD = new SP_SystemMessage(1400816);
        /// <summary>
        /// You cannot enhance sealed items with enchantment stones.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_UP = new SP_SystemMessage(1400817);
        /// <summary>
        /// You cannot enhance sealed items with manastones.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_UP_MSTONE = new SP_SystemMessage(1400818);
        /// <summary>
        /// You cannot enhance sealed items with godstones.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_UP_GSTONE = new SP_SystemMessage(1400819);
        /// <summary>
        /// You cannot modify the appearance of sealed items.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_LOOKCHANGE = new SP_SystemMessage(1400820);
        /// <summary>
        /// You cannot combine sealed items.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_MERGE = new SP_SystemMessage(1400821);
        /// <summary>
        /// You cannot destroy sealed items.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_DESTROY = new SP_SystemMessage(1400822);
        /// <summary>
        /// You cannot sell sealed items.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_SELL = new SP_SystemMessage(1400823);
        /// <summary>
        /// You cannot extract sealed items.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_EXTRACT = new SP_SystemMessage(1400824);
        /// <summary>
        /// You cannot remove manastones from sealed items.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_REMOVE = new SP_SystemMessage(1400825);
        /// <summary>
        /// You must unseal your items to complete that quest.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_QUESTFINISH = new SP_SystemMessage(1400826);
        /// <summary>
        /// You cannot stack sealed items.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_OVERLAP = new SP_SystemMessage(1400827);
        /// <summary>
        /// Cancel the pending unsealing of another item, and then try again.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_TRYAGAIN = new SP_SystemMessage(1400832);
        /// <summary>
        /// The Seal Obliterator has vanished.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_SCROLLDESTROY = new SP_SystemMessage(1400834);
        /// <summary>
        /// You cannot use sealed consumable items.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_CANTUSE = new SP_SystemMessage(1400835);
        /// <summary>
        /// Group Leader Loot is not available when the group leader is a Mentor.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DONT_SELECT_LEADER_LOOTING_BY_MENTOR = new SP_SystemMessage(1400837);
        /// <summary>
        /// You cannot be a Mentor because all the other Group Members are Mentors.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANT_BE_MENTOR_BY_LAST_MENTEE = new SP_SystemMessage(1400838);
        /// <summary>
        /// Not available when the Group Leader is a Mentor.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LEADER_LOOTING_IS_UNAVAILABLE = new SP_SystemMessage(1400839);
        /// <summary>
        /// You have stopped Mentoring because the lowest level group member must be
        /// at least 10 levels lower than you.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANT_BE_MENTOR_BY_LEVEL_LIMIT = new SP_SystemMessage(1400840);
        /// <summary>
        /// You have stopped Mentoring because no group members need your help.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_MENTOR_PARTY_END_BY_LEAVE_ALL_MENTEE = new SP_SystemMessage(1400841);
        /// <summary>
        /// The Mentor group has been converted to an alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_MENTOR_PARTY_END_BY_CONVERT_BY_FORCE = new SP_SystemMessage(1400842);
        /// <summary>
        /// You cannot join the group/alliance because your character name is
        /// invalid.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANT_JOIN_PARTY_FORCE_NOT_NORMAL_CHAR_NAME = new SP_SystemMessage(1400843);
        /// <summary>
        /// You cannot seal a quest item.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_START_FAIL3 = new SP_SystemMessage(1400846);
        /// <summary>
        /// You can only Mentor a group member at least 10 levels below you.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_MENTOR_CANT_START_WITHOUT_MENTOR_TARGET = new SP_SystemMessage(1400848);
        /// <summary>
        /// You can only be a Mentor when you're in a group.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_MENTOR_CANT_START_WHEN_NOT_IN_PARTY = new SP_SystemMessage(1400849);
        /// <summary>
        /// You belong to a Mentor Group. Use the [/Recruit Mentor [your text here]]
        /// command to post a message to <Recruit Mentor Group>.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANT_REGISTER_NORMAL_PARTY_IN_MENTOR_PARTY = new SP_SystemMessage(1400850);
        /// <summary>
        /// Because you belong to an Alliance, you cannot post a <Recruit Group>
        /// message. Use /RecruitAllianceMember and the <Recruit Alliance> window
        /// instead.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANT_REGISTER_NORMAL_PARTY_IN_FORCE = new SP_SystemMessage(1400851);
        /// <summary>
        /// Your posting to the Find Group window was canceled because you already
        /// belong to a Group or Alliance.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANT_REGISTER_APPLY_IN_PARTY_OR_FORCE = new SP_SystemMessage(1400852);
        /// <summary>
        /// You cannot combine items that are temporarily tradable.
        /// </summary>
        public static readonly SP_SystemMessage STR_COMPOUND_ERROR_TEMPORARY_EXCHANGE_ITEM = new SP_SystemMessage(1400853);
        /// <summary>
        /// You can receive the daily quest.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_QUEST_LIMIT_RESET_DAILY = new SP_SystemMessage(1400854);
        /// <summary>
        /// You can receive the weekly quest.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_QUEST_LIMIT_RESET_WEEK = new SP_SystemMessage(1400856);
        /// <summary>
        /// You cannot soul bind a sealed item.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_CANT_SOUL_BIND = new SP_SystemMessage(1400858);
        /// <summary>
        /// That doesn't work without a user of level 35-45.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Li_12 = new SP_SystemMessage(1400861);
        /// <summary>
        /// That doesn't work without a Mentor.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Li_13 = new SP_SystemMessage(1400862);
        /// <summary>
        /// That doesn't work without a user of level 25 - 35.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Da_12 = new SP_SystemMessage(1400863);
        /// <summary>
        /// That doesn't work without a Mentor.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Da_13 = new SP_SystemMessage(1400864);
        /// <summary>
        /// You cannot issue a command when your cube is full.
        /// </summary>
        public static readonly SP_SystemMessage STR_PET_CONDITION_REWARD_FULL_INVEN = new SP_SystemMessage(1400870);
        /// <summary>
        /// You cannot glide while you are transformed.
        /// </summary>
        public static readonly SP_SystemMessage STR_GLIDE_CANNOT_GLIDE_POLYMORPH_STATUS = new SP_SystemMessage(1400872);
        /// <summary>
        /// You cannot fly while you are transformed.
        /// </summary>
        public static readonly SP_SystemMessage STR_FLY_CANNOT_FLY_POLYMORPH_STATUS = new SP_SystemMessage(1400873);
        /// <summary>
        /// Pets cannot use this item.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DOPING_PET_CANNOT_USE = new SP_SystemMessage(1400874);
        /// <summary>
        /// You cannot list an unusable item.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DOPING_PET_MESSAGE02 = new SP_SystemMessage(1400875);
        /// <summary>
        /// The pet will now automatically loot items on your behalf, except for
        /// items that require confirmation (such as Dice Roll items.)
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LOOTING_PET_MESSAGE01 = new SP_SystemMessage(1400876);
        /// <summary>
        /// The pet can't pick up items that can be shared with other group members.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LOOTING_PET_MESSAGE02 = new SP_SystemMessage(1400877);
        /// <summary>
        /// You cannot use the Pet Loot function when the group is using the
        /// Free-for-All loot setting.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LOOTING_PET_MESSAGE03 = new SP_SystemMessage(1400878);
        /// <summary>
        /// Pet Auto-Buffing activated. Your pet automatically uses Buff Bag items to
        /// buff you as old buffs expire.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DOPING_PET_USE_START_MESSAGE = new SP_SystemMessage(1400879);
        /// <summary>
        /// Stop Pet Auto-Buffing.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DOPING_PET_USE_STOP_MESSAGE = new SP_SystemMessage(1400880);
        /// <summary>
        /// Deactivates the Pet Loot function.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LOOTING_PET_USE_STOP_MESSAGE = new SP_SystemMessage(1400881);
        /// <summary>
        /// The pet can only eat food.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DOPING_PET_USE_CATEGORY_FOOD = new SP_SystemMessage(1400882);
        /// <summary>
        /// The pet can only drink beverages.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DOPING_PET_USE_CATEGORY_DRINK = new SP_SystemMessage(1400883);
        /// <summary>
        /// The pet can only use scrolls.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DOPING_PET_USE_CATEGORY_SCROLL = new SP_SystemMessage(1400884);
        /// <summary>
        /// Your pet cannot pick up items that require your confirmation.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LOOTING_PET_ITEM_REMAIN = new SP_SystemMessage(1400885);
        /// <summary>
        /// Your pet cannot pick up items that you must share with other Group
        /// Members.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LOOTING_PET_ITEM_REMAIN02 = new SP_SystemMessage(1400886);
        /// <summary>
        /// All equipped items are already conditioned. You cannot condition them
        /// further.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_CHARGE_ALL_FAIL_ALREADY_CHARGED = new SP_SystemMessage(1400890);
        /// <summary>
        /// The trade has been cancelled.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_CHARGE_CANCELED = new SP_SystemMessage(1400891);
        /// <summary>
        /// Successfully conditioned equipped item(s).
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_CHARGE_ALL_COMPLETE = new SP_SystemMessage(1400892);
        /// <summary>
        /// None of the equipped items are conditionable.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_CHARGE_ALL_FAIL_NO_CHARGEABLE_EQUIPMENT = new SP_SystemMessage(1400895);
        /// <summary>
        /// While the Pet Auto-Buffing is active, you cannot change the contents of
        /// the Buff Bag.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DOPING_PET_MESSAGE03 = new SP_SystemMessage(1400896);
        /// <summary>
        /// Please log out of the game and take a break.
        /// </summary>
        public static readonly SP_SystemMessage STR_TIRED_REMAIN_PLAYTIME_CHINA_1 = new SP_SystemMessage(1400897);
        /// <summary>
        /// Your in-game gains have been reduced to 50% of normal values. Please log
        /// out and taking a break.
        /// </summary>
        public static readonly SP_SystemMessage STR_TIRED_REMAIN_PLAYTIME_CHINA_2 = new SP_SystemMessage(1400898);
        /// <summary>
        /// You can't acquire any quest while fatigued. Please take a break until
        /// your fatigue level decreases, and then resume play.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANT_ACQUIRE_QUEST_FATIGUE = new SP_SystemMessage(1400899);
        /// <summary>
        /// Quests can't be continued or completed while you are fatigued. Please log
        /// out and take a break until your fatigue level decreases.
        /// </summary>
        public static readonly SP_SystemMessage STR_CANT_PROCEED_QUEST_FATIGUE = new SP_SystemMessage(1400900);
        /// <summary>
        /// You may be unable to use certain skills or items in this area.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ENTERED_SKILL_ITEM_RESTRICTED_AREA = new SP_SystemMessage(1400904);
        /// <summary>
        /// You have already learned this motion.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CUSTOMANIMATION_ALREADY_HAS_MOTION = new SP_SystemMessage(1400907);
        /// <summary>
        /// The Outer Protective Wall is gone, and Weapon H is waking from its
        /// dormant state.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDStation_HugenNM_00 = new SP_SystemMessage(1400909);
        /// <summary>
        /// The Energy Generator is becoming unstable.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDStation_HugenNM_01 = new SP_SystemMessage(1400910);
        /// <summary>
        /// The Energy Generator has been destroyed and the power of the Protective
        /// Shield has been reduced.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDStation_HugenNM_02 = new SP_SystemMessage(1400911);
        /// <summary>
        /// The Energy Generator has been destroyed and the power of the Protective
        /// Shield has been greatly reduced.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDStation_HugenNM_03 = new SP_SystemMessage(1400912);
        /// <summary>
        /// The Energy Generator has been destroyed and the Protective Shield has
        /// disappeared.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDStation_HugenNM_04 = new SP_SystemMessage(1400913);
        /// <summary>
        /// You pet is sulky and can't feel better until you interact with it.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PET_CONDITION_CARE_END = new SP_SystemMessage(1400914);
        /// <summary>
        /// You need the aid of a Mentor to open it.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Ask_Mentor = new SP_SystemMessage(1400915);
        /// <summary>
        /// You need the aid of a lower level Group Member to open it.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DailyQuest_Ask_Mentee = new SP_SystemMessage(1400916);
        /// <summary>
        /// The Bridge to the Drana Production Lab has been raised.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDF4Re_Drana_01 = new SP_SystemMessage(1400918);
        /// <summary>
        /// Defeat all Drana Production Lab Section Managers to open the Laboratory
        /// Yard door.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDF4Re_Drana_02 = new SP_SystemMessage(1400919);
        /// <summary>
        /// The door to the Laboratory Yard is now open.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDF4Re_Drana_03 = new SP_SystemMessage(1400920);
        /// <summary>
        /// The door to the Laboratory Air Conditioning Room is now open.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDF4Re_Drana_04 = new SP_SystemMessage(1400921);
        /// <summary>
        /// The Laboratory Air Conditioning Room Ventilator is now open.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDF4Re_Drana_05 = new SP_SystemMessage(1400922);
        /// <summary>
        /// The Drana Production Lab walkway is now open.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDF4Re_Drana_06 = new SP_SystemMessage(1400923);
        /// <summary>
        /// The outer wall of the Bio Lab has collapsed.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDF4Re_Drana_07 = new SP_SystemMessage(1400924);
        /// <summary>
        /// The Airship Weapon has appeared in your cube. Register it to the Skill
        /// Window to use it.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDStation_Zone3_Morph_01 = new SP_SystemMessage(1400925);
        /// <summary>
        /// The Recharger is filling your whole body with energy. It seems to be
        /// increasing!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDStation_Doping_01 = new SP_SystemMessage(1400926);
        /// <summary>
        /// The Shulack Drink is energizing you!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDStation_Doping_02 = new SP_SystemMessage(1400927);
        /// <summary>
        /// You failed the training and have been sent to the Ready Room.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_MOVE_BIRTHAREA_ME_IDARENA = new SP_SystemMessage(1400932);
        /// <summary>
        /// You cannot use that because the wind has weakened.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_WindPathOff = new SP_SystemMessage(1400935);
        /// <summary>
        /// You cannot re-enter the Crucible until the cooldown time has expired.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANNOT_REENTER_INSTANCE_IDARENA = new SP_SystemMessage(1400936);
        /// <summary>
        /// The item you bought has arrived.
        /// </summary>
        public static readonly SP_SystemMessage STR_POSTMAN_NOTIFY_CASH = new SP_SystemMessage(1400940);
        /// <summary>
        /// Your trading partner has reached the daily Private Store trading limit,
        /// so the trade cannot be completed.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DAY_CANNOT_PARTNER_SHOP = new SP_SystemMessage(1400941);
        /// <summary>
        /// Your trading partner has reached the daily Trading limit, so the trade
        /// cannot be completed.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DAY_CANNOT_PARTNER_TRADE = new SP_SystemMessage(1400943);
        /// <summary>
        /// Your trading partner has reached the daily Trading limit, so the trade
        /// has been canceled.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DAY_CANNOT_PARTNER_TRADE_LIMIT = new SP_SystemMessage(1400950);
        /// <summary>
        /// You have reached the daily Trading limit, so the trade cannot be
        /// completed.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DAY_CANNOT_OWN_TRADE_LIMIT = new SP_SystemMessage(1400951);
        /// <summary>
        /// The treasure chest has disappeared because you failed to destroy the
        /// monsters within the time limit.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDABRECORE_OOPS_REWARD_IS_GONE = new SP_SystemMessage(1400957);
        /// <summary>
        /// The Dredgion Generator has been destroyed. Its Protector is coming soon!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDStation_Zone2_Tower_01 = new SP_SystemMessage(1400958);
        /// <summary>
        /// Cannot find the Supplements.
        /// </summary>
        public static readonly SP_SystemMessage STR_ITEM_ENCHANT_ASSISTANT_CANNOT_FIND = new SP_SystemMessage(1400959);
        /// <summary>
        /// You cannot use sealed Supplements.
        /// </summary>
        public static readonly SP_SystemMessage STR_ITEM_ENCHANT_ASSISTANT_SEALED = new SP_SystemMessage(1400960);
        /// <summary>
        /// You cannot use those Supplements.
        /// </summary>
        public static readonly SP_SystemMessage STR_ITEM_ENCHANT_ASSISTANT_NO_RIGHT_ITEM = new SP_SystemMessage(1400961);
        /// <summary>
        /// Training is in progress. You must stay in the Ready Room until you can
        /// join.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ENTERED_BIRTHAREA_IDARENA = new SP_SystemMessage(1400963);
        /// <summary>
        /// You do not have enough kinah to condition that item.
        /// </summary>
        public static readonly SP_SystemMessage STR_ITEM_CHARGE_NOT_ENOUGH_GOLD = new SP_SystemMessage(1400965);
        /// <summary>
        /// You have reached maximum Fatigue, and so can obtain only limited XP, AP,
        /// and items.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_FATIGUE_STATE_INFO_STATE_CHANGE = new SP_SystemMessage(1400967);
        /// <summary>
        /// You are very Fatigued, and so can obtain only limited XP, AP, and items.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_FATIGUE_STATE_INFO = new SP_SystemMessage(1400968);
        /// <summary>
        /// You feel refreshed, and your Fatigue is gone.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_FATIGUE_RESET = new SP_SystemMessage(1400969);
        /// <summary>
        /// Looted!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PET_LOOTING_DIALOG = new SP_SystemMessage(1400972);
        /// <summary>
        /// Buff the Master!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_PET_DOPING_DIALOG = new SP_SystemMessage(1400973);
        /// <summary>
        /// A Worthiness Ticket Box has appeared in the Illusion Stadium.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_S1_ResurBox1_01 = new SP_SystemMessage(1400975);
        /// <summary>
        /// A Worthiness Ticket Box has appeared in the Ready Room.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_S3_ResurBox1_01 = new SP_SystemMessage(1400976);
        /// <summary>
        /// A Worthiness Ticket Box has appeared in the Ready Room.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_S6_ResurBox1_01 = new SP_SystemMessage(1400977);
        /// <summary>
        /// You can earn an additional reward if you catch the Saam King.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_S2_SAAM_CTRL_01 = new SP_SystemMessage(1400978);
        /// <summary>
        /// King Saam will disappear in 30 seconds!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_S2_Saam1_01 = new SP_SystemMessage(1400979);
        /// <summary>
        /// King Saam will disappear in 10 seconds!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_S2_Saam1_02 = new SP_SystemMessage(1400980);
        /// <summary>
        /// King Saam will disappear in 5 seconds!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_S2_Saam1_03 = new SP_SystemMessage(1400981);
        /// <summary>
        /// The Drakies will appear soon!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_S4_Draky_CTRL_01 = new SP_SystemMessage(1400982);
        /// <summary>
        /// The Ornate Treasure Chest has appeared in the Illusion Stadium!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_S7_BookBox_01 = new SP_SystemMessage(1400983);
        /// <summary>
        /// Lightning Drakie has appeared!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_S9_DuskDraky_55_Ah_01 = new SP_SystemMessage(1400984);
        /// <summary>
        /// Administrator Arminos has appeared!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_S3_Elemeltal_CTRL_01 = new SP_SystemMessage(1400986);
        /// <summary>
        /// Administrator Arminos has appeared!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_S4_Draky_CTRL_00 = new SP_SystemMessage(1400987);
        /// <summary>
        /// 3...
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_S4_Draky_CTRL_02 = new SP_SystemMessage(1400988);
        /// <summary>
        /// 2...
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_S4_Draky_CTRL_03 = new SP_SystemMessage(1400989);
        /// <summary>
        /// 1...
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_S4_Draky_CTRL_04 = new SP_SystemMessage(1400990);
        /// <summary>
        /// Administrator Arminos has appeared!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_S6_Ghost_55_Ah_01 = new SP_SystemMessage(1400991);
        /// <summary>
        /// Lightning Drakie has disappeared!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_S9_DuskDraky_55_Ah_02 = new SP_SystemMessage(1400992);
        /// <summary>
        /// You must have a Mentor with you in order to complete this quest.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DONT_KILL_COUNT_WITHOUT_MENTOR = new SP_SystemMessage(1400993);
        /// <summary>
        /// You must be Mentoring someone in order to complete this quest.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DONT_KILL_COUNT_WITHOUT_MENTEE = new SP_SystemMessage(1400994);
        /// <summary>
        /// Cannot find the location for the selected quest step.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_NEW_MAP_QUEST_CANT_FIND_NPC = new SP_SystemMessage(1400995);
        /// <summary>
        /// The Surkana Supplier has overloaded.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDF4Re_Drana_08 = new SP_SystemMessage(1400996);
        /// <summary>
        /// The Surkana Steam Jet has generated an updraft.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDF4Re_Drana_09 = new SP_SystemMessage(1400997);
        /// <summary>
        /// Management Director Surama uses Collapsing Earth.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDF4Re_Drana_10 = new SP_SystemMessage(1400998);
        /// <summary>
        /// A large number of Balaur Troopers descend from the Dredgion.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_01 = new SP_SystemMessage(1400999);
        /// <summary>
        /// Kamara explodes.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_02 = new SP_SystemMessage(1401000);
        /// <summary>
        /// Norris's eyes turn red.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_03 = new SP_SystemMessage(1401001);
        /// <summary>
        /// The eyes of King Consierd turn red.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_04 = new SP_SystemMessage(1401002);
        /// <summary>
        /// The eyes of Takun the Terrible turn red.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_05 = new SP_SystemMessage(1401003);
        /// <summary>
        /// The eyes of Gojira turn red.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_06 = new SP_SystemMessage(1401004);
        /// <summary>
        /// The eyes of Andre turn red.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_07 = new SP_SystemMessage(1401005);
        /// <summary>
        /// The eyes of Kamara turn red.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_08 = new SP_SystemMessage(1401006);
        /// <summary>
        /// Unlimited Battle Temporary System Message
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_09 = new SP_SystemMessage(1401007);
        /// <summary>
        /// Unlimited Battle Temporary System Message
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_10 = new SP_SystemMessage(1401008);
        /// <summary>
        /// A Worthiness Ticket has appeared in your cube.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ResurBox = new SP_SystemMessage(1401009);
        /// <summary>
        /// Spirits will disappear in 30 seconds!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_S3_Bonus_01 = new SP_SystemMessage(1401010);
        /// <summary>
        /// Spirits will disappear in 10 seconds!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_S3_Bonus_02 = new SP_SystemMessage(1401011);
        /// <summary>
        /// Spirits will disappear in 5 seconds!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_S3_Bonus_03 = new SP_SystemMessage(1401012);
        /// <summary>
        /// Drakies will disappear in 30 seconds!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_S4_Bonus_01 = new SP_SystemMessage(1401013);
        /// <summary>
        /// Drakies will disappear in 10 seconds!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_S4_Bonus_02 = new SP_SystemMessage(1401014);
        /// <summary>
        /// Drakies will disappear in 5 seconds!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_S4_Bonus_03 = new SP_SystemMessage(1401015);
        /// <summary>
        /// Administrator Arminos will disappear in 30 seconds!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_S6_Bonus_01 = new SP_SystemMessage(1401016);
        /// <summary>
        /// Administrator Arminos will disappear in 10 seconds!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_S6_Bonus_02 = new SP_SystemMessage(1401017);
        /// <summary>
        /// Administrator Arminos will disappear in 5 seconds!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_S6_Bonus_03 = new SP_SystemMessage(1401018);
        /// <summary>
        /// Lightning Drakie will disappear in 30 seconds!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_S9_Bonus_01 = new SP_SystemMessage(1401019);
        /// <summary>
        /// Lightning Drakie will disappear in 10 seconds!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_S9_Bonus_02 = new SP_SystemMessage(1401020);
        /// <summary>
        /// Lightning Drakie will disappear in 5 seconds!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_S9_Bonus_03 = new SP_SystemMessage(1401021);
        /// <summary>
        /// Because you belong to an Alliance, you cannot post a
        /// <Recruit Mentor Group> message. Use /RecruitAllianceMember and the
        /// <Recruit Alliance> window instead.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANT_REGISTER_MENTOR_PARTY_IN_FORCE = new SP_SystemMessage(1401022);
        /// <summary>
        /// You can see Omega's Recharger. Certainly there would be no harm in trying
        /// it.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDStation_Doping_01_AD = new SP_SystemMessage(1401023);
        /// <summary>
        /// You can see the Energy Drink Can that Shulacks often drink. Certainly
        /// there would be no harm in trying it.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDStation_Doping_02_AD = new SP_SystemMessage(1401024);
        /// <summary>
        /// You failed to purchase the item. Please try again later.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CASH_PURCHASE_ERROR_FAILED_RECEIVING_PRODUCT = new SP_SystemMessage(1401025);
        /// <summary>
        /// That item is invalid.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CASH_PURCHASE_ERROR_INVALID_PRODUCT = new SP_SystemMessage(1401026);
        /// <summary>
        /// One of the Distribution Targets has reached the daily Trading limit, so
        /// the trade cannot be completed.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DAY_CANNOT_SHARE_TRADE_LIMIT = new SP_SystemMessage(1401034);
        /// <summary>
        /// Dalia Charlands has vanished.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDF4Re_Drana_11 = new SP_SystemMessage(1401036);
        /// <summary>
        /// The Surkana Supplier has been broken.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDF4Re_Drana_12 = new SP_SystemMessage(1401037);
        /// <summary>
        /// System error. Please try again later.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CASH_PURCHASE_ERROR_SYSTEM_ERROR = new SP_SystemMessage(1401038);
        /// <summary>
        /// Your cube is full.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CASH_PURCHASE_ERROR_NOT_ENOUGH_SPACE = new SP_SystemMessage(1401039);
        /// <summary>
        /// You cannot summon a pet here.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_TOYPET_CANT_SUMMON_MOVING_STATE = new SP_SystemMessage(1401040);
        /// <summary>
        /// You cannot fight a duel here.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DUEL_CANT_IN_THIS_ZONE = new SP_SystemMessage(1401047);
        /// <summary>
        /// You have been disconnected from the Bid Withdrawal Server. Please try
        /// again later.
        /// </summary>
        public static readonly SP_SystemMessage STR_ITEM_BILLING_SERVER_DOWN_SA2 = new SP_SystemMessage(1401051);
        /// <summary>
        /// You can not verify Pet Status in the current state.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_TOYPET_CANT_SHOPOPEN_STATE = new SP_SystemMessage(1401052);
        /// <summary>
        /// You cannot make more entry requests.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANT_INSTANCE_NO_MORE_REGISTER = new SP_SystemMessage(1401054);
        /// <summary>
        /// NEW
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_NOTICE_BLANK = new SP_SystemMessage(1401057);
        /// <summary>
        /// The time for group member recruitment has expired. You cannot recruit
        /// more group members.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_CANT_REINFORCE_MEMBER = new SP_SystemMessage(1401058);
        /// <summary>
        /// You cannot use the commands Invite to Group or Invite to Legion right
        /// now.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_CANT_INVITE_PARTY_COMMAND = new SP_SystemMessage(1401059);
        /// <summary>
        /// You cannot use the commands Assign Group Leader and Make Alliance Captain
        /// right now.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_CANT_CHANGE_LEADER_PARTY_COMMAND = new SP_SystemMessage(1401060);
        /// <summary>
        /// You cannot use the commands Leave Group or Leave Alliance right now.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_CANT_QUIT_PARTY_COMMAND = new SP_SystemMessage(1401061);
        /// <summary>
        /// You cannot use the commands Ban Group or Ban from Alliance right now.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_CANT_BANISH_PARTY_COMMAND = new SP_SystemMessage(1401062);
        /// <summary>
        /// You cannot use the commands Distribute Cash to Group or Distribute Cash
        /// to Alliance settings right now.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_CANT_LOOT_PARTY_COMMAND = new SP_SystemMessage(1401063);
        /// <summary>
        /// You cannot change group or alliance members right now.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_CANT_ARRANGE_MEMBER_FORCE_COMMAND = new SP_SystemMessage(1401064);
        /// <summary>
        /// Poppy is running from the Dukaki Cooks. Eliminate them and help Poppy to
        /// reach the refuge.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_Solo_SB1_START_BROADCAST = new SP_SystemMessage(1401067);
        /// <summary>
        /// There are 5 Dukaki Cooks remaining.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_Solo_SB1_5Dead_BROADCAST = new SP_SystemMessage(1401068);
        /// <summary>
        /// Careful! Poppy's health is very low.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_Solo_SB1_AllDead_BROADCAST = new SP_SystemMessage(1401069);
        /// <summary>
        /// Poppy has almost reached the refuge. Just a little bit further!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_Solo_SB1_HideNear_BROADCAST = new SP_SystemMessage(1401070);
        /// <summary>
        /// Poppy has reached the refuge safely. A successful rescue!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_Solo_SB1_HideSucc_BROADCAST = new SP_SystemMessage(1401071);
        /// <summary>
        /// You have eliminated all of the Dukaki Cooks and successfully rescued
        /// Poppy!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_Solo_SB1_Succ_BROADCAST = new SP_SystemMessage(1401072);
        /// <summary>
        /// You already have a pet of this type.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_TOYPET_CANT_USE_ALREADY_HAS_PET = new SP_SystemMessage(1401073);
        /// <summary>
        /// You already have a pack pet with this functionality.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_TOYPET_ALREADY_SAME_WAREHOUSE_PET = new SP_SystemMessage(1401074);
        /// <summary>
        /// Poppy was captured by the Dukaki Cooks... and roasted whole!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_Solo_SB1_Failed_BROADCAST = new SP_SystemMessage(1401075);
        /// <summary>
        /// The Dukaki Cooks attacked and wounded Poppy!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_Solo_SB1_LowHP_BROADCAST = new SP_SystemMessage(1401082);
        /// <summary>
        /// Poppy was attacked by the Dukaki Cooks. They're planning to roast Poppy
        /// for dinner!
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDArena_Solo_SB1_LowHP2_BROADCAST = new SP_SystemMessage(1401083);
        /// <summary>
        /// Smash the Meat Barrel to lure and destroy the Starved Karnifs.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_IDArena_Solo_S4_System1 = new SP_SystemMessage(1401084);
        /// <summary>
        /// Smash the Aether Barrel to lure and destroy the Thirsty Spirits.
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_IDArena_Solo_S4_System2 = new SP_SystemMessage(1401085);
        /// <summary>
        /// Stop Gomju from perpetrating a senseless massacre!
        /// </summary>
        public static readonly SP_SystemMessage STR_CHAT_IDArena_Solo_S4_System5 = new SP_SystemMessage(1401086);
        /// <summary>
        /// You cannot use the commands /RecruitGroupMember or /RecruitAllianceMember
        /// right now.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_CANT_POST_PARTY_COMMAND = new SP_SystemMessage(1401098);
        /// <summary>
        /// This emblem is already registered.
        /// </summary>
        public static readonly SP_SystemMessage STR_GUILD_ALREADY_POSTED_THIS_EMBLEM = new SP_SystemMessage(1401142);
        /// <summary>
        /// A Master cannot take Work Orders.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DONT_GET_COMBINETASK_MASTER = new SP_SystemMessage(1401182);
        /// <summary>
        /// You have already learned this title.
        /// </summary>
        public static readonly SP_SystemMessage STR_TOOLTIP_LEARNED_TITLE = new SP_SystemMessage(901714);
        /// <summary>
        /// You have already learned this emote.
        /// </summary>
        public static readonly SP_SystemMessage STR_TOOLTIP_LEARNED_EMOTION = new SP_SystemMessage(901713);
        /// <summary>
        /// You can only use this when you have a Plastic Surgery Ticket.
        /// </summary>
        public static readonly SP_SystemMessage STR_EDIT_CHAR_ALL_CANT_NO_ITEM = new SP_SystemMessage(901752);
        /// <summary>
        /// You can only use this when you have a Gender Switch Ticket.
        /// </summary>
        public static readonly SP_SystemMessage STR_EDIT_CHAR_GENDER_CANT_NO_ITEM = new SP_SystemMessage(901754);
        /// <summary>
        /// Busy in game
        /// </summary>
        public static readonly SP_SystemMessage STR_BUDDYLIST_BUSY = new SP_SystemMessage(900847);
        /// <summary>
        /// You cannot use it because you belong to a different race.
        /// </summary>
        public static readonly SP_SystemMessage STR_MOVE_PORTAL_ERROR_INVALID_RACE = new SP_SystemMessage(901354);
        /// <summary>
        /// Only the conquering Legion may enter.
        /// </summary>
        public static readonly SP_SystemMessage STR_MOVE_PORTAL_ERROR_INVALID_LEGION = new SP_SystemMessage(904641);
        /// <summary>
        /// You are not authorized to examine the corpse.
        /// </summary>
        public static readonly SP_SystemMessage STR_LOOT_NO_RIGHT = new SP_SystemMessage(901338);
        // Housing messages
        public static readonly SP_SystemMessage STR_MSG_HOUSING_INS_OWN_SUCCESS = new SP_SystemMessage(1401275);
        /// <summary>
        /// You are not authorized to enter.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_CANT_ENTER_NO_RIGHT2 = new SP_SystemMessage(1401364);
        /// <summary>
        /// You cannot enter the house until it sells.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_CANT_ENTER_HAVE_TO_RECREATE = new SP_SystemMessage(1401365);
        /// <summary>
        /// You are too far away.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_OBJECT_TOO_FAR_TO_USE = new SP_SystemMessage(1401297);
        /// <summary>
        /// Only the owner can use it.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_OBJECT_IS_ONLY_FOR_OWNER_VALID = new SP_SystemMessage(1401298);
        /// <summary>
        /// It is unavailable.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_OBJECT_ALL_CANT_USE = new SP_SystemMessage(1401296);
        /// <summary>
        /// You have reached the maximum usage count.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_OBJECT_ACHIEVE_USE_COUNT = new SP_SystemMessage(1401295);
        /// <summary>
        /// The item's cooldown time has yet to expire.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_CANNOT_USE_FLOWERPOT_COOLTIME = new SP_SystemMessage(1401280);
        /// <summary>
        /// Another cabinet is already open.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ALREADY_OPEN_ANOTHER_STORAGE = new SP_SystemMessage(1401282);
        /// <summary>
        /// You can use it only once a day.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_OBJECT_CANT_USE_PER_DAY = new SP_SystemMessage(1401260);
        /// <summary>
        /// It is already occupied.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_OBJECT_OCCUPIED_BY_OTHER = new SP_SystemMessage(1401256);
        /// <summary>
        /// Your cube is full.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANT_USE_HOUSE_OBJECT_INVENTORY_IS_FULL = new SP_SystemMessage(1401200);
        /// <summary>
        /// You freed the object.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_OBJECT_CANCEL_USE = new SP_SystemMessage(1401258);
        /// <summary>
        /// Changed House Settings.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_ORDER_OPEN_DOOR = new SP_SystemMessage(1401379);
        /// <summary>
        /// Changed House Settings.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_ORDER_CLOSE_DOOR_WITHOUT_FRIENDS = new SP_SystemMessage(1401380);
        /// <summary>
        /// Changed House Settings.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_ORDER_CLOSE_DOOR_ALL = new SP_SystemMessage(1401381);
        /// <summary>
        /// Only Friends and Legion Members remain.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_ORDER_OUT_WITHOUT_FRIENDS = new SP_SystemMessage(1401382);
        /// <summary>
        /// All were kicked out.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_ORDER_OUT_ALL = new SP_SystemMessage(1401383);
        /// <summary>
        /// You were evicted by the house's owner.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_REQUEST_OUT = new SP_SystemMessage(1401384);
        /// <summary>
        /// The house's owner has changed.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_CHANGE_OWNER = new SP_SystemMessage(1401385);
        /// <summary>
        /// You need a house for that.
        /// </summary>
        public static readonly SP_SystemMessage STR_HOUSING_TELEPORT_NEED_HOUSE = new SP_SystemMessage(1401357);
        /// <summary>
        /// You need a studio to enter.
        /// </summary>
        public static readonly SP_SystemMessage STR_HOUSING_ENTER_NEED_HOUSE = new SP_SystemMessage(1401359);
        /// <summary>
        /// You cannot decorate in the current state.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_MODE_CANNOT_START = new SP_SystemMessage(1401358);
        /// <summary>
        /// Only house owners and their friends may enter.
        /// </summary>
        public static readonly SP_SystemMessage STR_HOUSING_TELEPORT_CANT_USE = new SP_SystemMessage(1401244);
        /// <summary>
        /// You haven't had any interactions recently.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_NO_RELATIONSHIP_RECENTLY = new SP_SystemMessage(1401504);
        /// <summary>
        /// You have been passed over in favor of a higher bid.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_BID_CANCEL = new SP_SystemMessage(1401266);
        /// <summary>
        /// Already listed. Please refresh your list.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_AUCTION_FAIL_ALREADY_REGISTED = new SP_SystemMessage(1401372);
        /// <summary>
        /// You cannot make a bid now.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_CANT_BID_TIMEOUT = new SP_SystemMessage(1401274);
        /// <summary>
        /// You cannot register now.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_CANT_AUCTION_TIMEOUT = new SP_SystemMessage(1401308);
        /// <summary>
        /// You already have a house.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_INS_CANT_OWN_MORE_HOUSE = new SP_SystemMessage(1401276);
        /// <summary>
        /// You cannot place this bid because the amount exceeds the bid limit.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_CANT_BID_EXCESS_ACCOUNT = new SP_SystemMessage(1401497);
        /// <summary>
        /// You cannot make a bid for your own house.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_CANT_BID_MY_HOUSE = new SP_SystemMessage(1401221);
        /// <summary>
        /// You can only bid on a house one time.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_CANT_BID_SUCC_BID_HOUSE = new SP_SystemMessage(1401222);
        /// <summary>
        /// You are currently the highest bidder for another house.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_CANT_BID_OTHER_HOUSE = new SP_SystemMessage(1401223);
        /// <summary>
        /// You may bid after the grace period ends on your other house.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_CANT_BID_GRACE_HOUSE = new SP_SystemMessage(1401224);
        /// <summary>
        /// Your housing payment is due. Please pay your maintenance costs.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_OVERDUE = new SP_SystemMessage(1401226);
        /// <summary>
        /// Your house has been seized against your unpaid maintenance fees.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_SEQUESTRATE = new SP_SystemMessage(1401227);
        /// <summary>
        /// You cannot bid until you pay the maintenance fees on your house.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_CANT_BID_OVERDUE = new SP_SystemMessage(1401349);
        /// <summary>
        /// There is no need to pay a maintenance fee for this house.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_F2P_CASH_HOUSE_FEE_FREE = new SP_SystemMessage(1401445);
        /// <summary>
        /// You need to pay the maintenance fee to list it.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_CANT_AUCTION_OVERDUE = new SP_SystemMessage(1401317);
        /// <summary>
        /// The script is too long to apply here.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOUSING_SCRIPT_OVERFLOW = new SP_SystemMessage(1401399);
        /// <summary>
        /// Danaria 4.3
        /// </summary>
        public static readonly SP_SystemMessage STR_LDF5B_6021_OUT_DOOR_01_DESPAWN = new SP_SystemMessage(1401690);
        public static readonly SP_SystemMessage STR_LDF5B_6021_OUT_DOOR_02_DESPAWN = new SP_SystemMessage(1401691);
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_DUNGEON_COUNT_USE = new SP_SystemMessage(1402084);
        public static readonly SP_SystemMessage STR_REGISTER_ITEM_MSG_UPGRADE_CANNOT_NEED_AP = new SP_SystemMessage(1402571);
        public static readonly SP_SystemMessage STR_REGISTER_ITEM_MSG_UPGRADE_CANNOT_NEED_QINA = new SP_SystemMessage(1402572);
        /// <summary>
        /// Atreian Passport
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_NEW_PASSPORT_AVAIBLE = new SP_SystemMessage(1402601);
        /// <summary>
        /// Linkgate Foundry
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDLDF4_Re_01_Time_01 = new SP_SystemMessage(1402453);
        public static readonly SP_SystemMessage STR_MSG_IDLDF4_Re_01_Time_02 = new SP_SystemMessage(1402454);
        public static readonly SP_SystemMessage STR_MSG_IDLDF4_Re_01_Time_03 = new SP_SystemMessage(1402455);
        public static readonly SP_SystemMessage STR_MSG_IDLDF4_Re_01_Time_04 = new SP_SystemMessage(1402456);
        public static readonly SP_SystemMessage STR_MSG_IDLDF4_Re_01_Time_05 = new SP_SystemMessage(1402457);
        public static readonly SP_SystemMessage STR_MSG_IDLDF4_Re_01_Time_06 = new SP_SystemMessage(1402458);
        public static readonly SP_SystemMessage STR_MSG_IDLDF4_Re_01_Time_07 = new SP_SystemMessage(1402461);
        public static readonly SP_SystemMessage STR_MSG_IDLDF4Re_01_DoorOpen_01 = new SP_SystemMessage(1402440);
        public static readonly SP_SystemMessage STR_MSG_IDLDF4Re_01_DoorOpen_02 = new SP_SystemMessage(1402441);
        public static readonly SP_SystemMessage STR_MSG_IDLDF4Re_01_DoorOpen_03 = new SP_SystemMessage(1402442);
        public static readonly SP_SystemMessage STR_MSG_IDLDF4_Re_01_secret_room_03 = new SP_SystemMessage(1402603);
        /// <summary>
        /// Agent Fight
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_GodElite = new SP_SystemMessage(1402543);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_GodElite_time_01 = new SP_SystemMessage(1402544);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_GodElite_time_02 = new SP_SystemMessage(1402545);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_GodElite_time_03 = new SP_SystemMessage(1402546);
        public static readonly SP_SystemMessage STR_MSG_PACK_ITEM_NEED_IDENTIFY = new SP_SystemMessage(1402030);
        /// <summary>
        /// Upgrade Arcade Game
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GACHA_ITEM_CHECK = new SP_SystemMessage(1402581, "[item:" + 186000389 + "]"); // frenzy_coins
        public static readonly SP_SystemMessage STR_MSG_GACHA_FEVERTIME_START = new SP_SystemMessage(1402608);
        public static readonly SP_SystemMessage STR_MSG_GACHA_TIME_END = new SP_SystemMessage(14025858);
        /// <summary>
        /// Illuminary Obelisk
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDF5_U3_Hard_Door_Open = new SP_SystemMessage(1402423);
        public static readonly SP_SystemMessage STR_MSG_IDF5_U3_DEFENCE_01_ATTACKED = new SP_SystemMessage(1402220);
        public static readonly SP_SystemMessage STR_MSG_IDF5_U3_DEFENCE_02_ATTACKED = new SP_SystemMessage(1402221);
        public static readonly SP_SystemMessage STR_MSG_IDF5_U3_DEFENCE_03_ATTACKED = new SP_SystemMessage(1402222);
        public static readonly SP_SystemMessage STR_MSG_IDF5_U3_DEFENCE_04_ATTACKED = new SP_SystemMessage(1402223);
        /// <summary>
        /// Dimensional Vortex 3.5
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DARK_SIDE_INVADE_DIRECT_PORTAL_OPEN = new SP_SystemMessage(1401446);
        public static readonly SP_SystemMessage STR_MSG_LIGHT_SIDE_INVADE_DIRECT_PORTAL_OPEN = new SP_SystemMessage(1401447);
        public static readonly SP_SystemMessage STR_CANNOT_USE_INVADE_DIRECT_PORTAL_LEVEL_LIMIT = new SP_SystemMessage(1401448);
        public static readonly SP_SystemMessage STR_CANNOT_USE_INVADE_DIRECT_PORTAL_USE_COUNT_LIMIT = new SP_SystemMessage(1401449);
        public static readonly SP_SystemMessage STR_MSG_INVADE_DIRECT_PORTAL_CLOSE_TIMER = new SP_SystemMessage(1401450);
        public static readonly SP_SystemMessage STR_MSG_INVADE_DIRECT_PORTAL_CLOSE_COMPULSION_TELEPORT = new SP_SystemMessage(1401451);
        public static readonly SP_SystemMessage STR_MSG_COMPULSION_TELEPORT_NOT_FORCE = new SP_SystemMessage(1401452);
        public static readonly SP_SystemMessage STR_MSG_INVADE_DIRECT_PORTAL_CLOSE = new SP_SystemMessage(1401453);
        public static readonly SP_SystemMessage STR_MSG_INVADE_DIRECT_PORTAL_OPEN_NOTICE = new SP_SystemMessage(1401454);
        public static readonly SP_SystemMessage STR_MSG_INVADE_DIRECT_PORTAL_OUT_NOTICE = new SP_SystemMessage(1401455);
        public static readonly SP_SystemMessage STR_MSG_INVADE_DIRECT_PORTAL_OUT_COMPULSION = new SP_SystemMessage(1401474);
        public static readonly SP_SystemMessage STR_MSG_INVADE_DIRECT_PORTAL_DEFENSE_FORCE_OUT = new SP_SystemMessage(1401476);
        public static readonly SP_SystemMessage STR_MSG_INVADE_DIRECT_PORTAL_CLOSE_TIMER_90M = new SP_SystemMessage(1401478);
        public static readonly SP_SystemMessage STR_MSG_INVADE_DIRECT_PORTAL_CLOSE_TIMER_60M = new SP_SystemMessage(1401479);
        public static readonly SP_SystemMessage STR_MSG_INVADE_DIRECT_PORTAL_CLOSE_TIMER_30M = new SP_SystemMessage(1401480);
        public static readonly SP_SystemMessage STR_MSG_INVADE_DIRECT_PORTAL_CLOSE_TIMER_15M = new SP_SystemMessage(1401481);
        public static readonly SP_SystemMessage STR_MSG_INVADE_DIRECT_PORTAL_CLOSE_TIMER_10M = new SP_SystemMessage(1401482);
        public static readonly SP_SystemMessage STR_MSG_INVADE_DIRECT_PORTAL_CLOSE_TIMER_5M = new SP_SystemMessage(1401483);
        public static readonly SP_SystemMessage STR_MSG_INVADE_DIRECT_PORTAL_CLOSE_TIMER_3M = new SP_SystemMessage(1401484);
        public static readonly SP_SystemMessage STR_MSG_INVADE_DIRECT_PORTAL_CLOSE_TIMER_2M = new SP_SystemMessage(1401485);
        public static readonly SP_SystemMessage STR_MSG_INVADE_DIRECT_PORTAL_CLOSE_TIMER_1M = new SP_SystemMessage(1401486);
        public static readonly SP_SystemMessage STR_MSG_INVADE_DIRECT_PORTAL_CLOSE_TIMER_30S = new SP_SystemMessage(1401487);
        public static readonly SP_SystemMessage STR_MSG_INVADE_DIRECT_PORTAL_CLOSE_TIMER_15S = new SP_SystemMessage(1401488);
        public static readonly SP_SystemMessage STR_MSG_INVADE_DIRECT_PORTAL_CLOSE_TIMER_10S = new SP_SystemMessage(1401489);
        public static readonly SP_SystemMessage STR_MSG_INVADE_DIRECT_PORTAL_CLOSE_TIMER_5S = new SP_SystemMessage(1401490);
        public static readonly SP_SystemMessage STR_CHAT_INVADEPORTL_KEEPER_SYSTEM_MSG01 = new SP_SystemMessage(1401493);
        public static readonly SP_SystemMessage STR_CHAT_INVADEPORTL_KEEPER_SYSTEM_MSG02 = new SP_SystemMessage(1401494);
        public static readonly SP_SystemMessage STR_CHAT_INVADEPORTL_KEEPER_SYSTEM_MSG03 = new SP_SystemMessage(1401495);
        /// <summary>
        /// You cannot open a private store while hiding
        /// </summary>
        public static readonly SP_SystemMessage STR_PERSONAL_SHOP_DISABLED_IN_HIDDEN_MODE = new SP_SystemMessage(1401969);
        /// <summary>
        /// Your private store closed automatically because you are currently hiding
        /// </summary>
        public static readonly SP_SystemMessage STR_PERSONAL_SHOP_CLOSED_FOR_HIDDEN_MODE = new SP_SystemMessage(1401970);
        /// <summary>
        /// Pets Buff 4.8
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_BUFF_PET_USE_START_MESSAGE = new SP_SystemMessage(1402606);
        public static readonly SP_SystemMessage STR_MSG_BUFF_PET_USE_STOP_MESSAGE = new SP_SystemMessage(1402607);
        public static readonly SP_SystemMessage STR_MSG_BUFF_PET_USE_STOP_MESSAGE_03 = new SP_SystemMessage(1402672);
        /// <summary>
        /// Beritra Invasion 4.7
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_WORLDRAID_MESSAGE_01 = new SP_SystemMessage(1402383);
        public static readonly SP_SystemMessage STR_MSG_WORLDRAID_MESSAGE_02 = new SP_SystemMessage(1402384);
        public static readonly SP_SystemMessage STR_MSG_WORLDRAID_MESSAGE_03 = new SP_SystemMessage(1402385);
        public static readonly SP_SystemMessage STR_MSG_WORLDRAID_MESSAGE_04 = new SP_SystemMessage(1402386);
        public static readonly SP_SystemMessage STR_MSG_WORLDRAID_MESSAGE_DIE_01 = new SP_SystemMessage(1402387);
        public static readonly SP_SystemMessage STR_MSG_WORLDRAID_MESSAGE_DIE_02 = new SP_SystemMessage(1402388);
        public static readonly SP_SystemMessage STR_MSG_WORLDRAID_MESSAGE_DIE_03 = new SP_SystemMessage(1402389);
        public static readonly SP_SystemMessage STR_MSG_WORLDRAID_MESSAGE_DIE_04 = new SP_SystemMessage(1402390);
        public static readonly SP_SystemMessage STR_MSG_WORLDRAID_MESSAGE_DIE_05 = new SP_SystemMessage(1402391);
        public static readonly SP_SystemMessage STR_MSG_WORLDRAID_MESSAGE_DIE_06 = new SP_SystemMessage(1402392);
        public static readonly SP_SystemMessage STR_MSG_WORLDRAID_INVADE_VRITRA = new SP_SystemMessage(1402459);
        public static readonly SP_SystemMessage STR_MSG_WORLDRAID_INVADE_VRITRA_SPECIAL = new SP_SystemMessage(1402460);
        public static readonly SP_SystemMessage STR_MSG_LDF4_ADVANCE_FNAMED_FAIL = new SP_SystemMessage(1402539);
        public static readonly SP_SystemMessage STR_MSG_LDF4_ADVANCE_FNAMED_SPAWN = new SP_SystemMessage(1402540);
        public static readonly SP_SystemMessage STR_MSG_LDF4_ADVANCE_FNAMED_SPAWN_ITEM = new SP_SystemMessage(1402541);
        public static readonly SP_SystemMessage STR_MSG_LDF4_ADVANCE_SUMMON_NAMED_TIME = new SP_SystemMessage(1402602);
        public static readonly SP_SystemMessage STR_MSG_Telepoter_Under_User = new SP_SystemMessage(1402945);
        public static readonly SP_SystemMessage STR_MSG_LIGHT_SIDE_LEGION_DIRECT_PORTAL_OPEN = new SP_SystemMessage(1402877);
        public static readonly SP_SystemMessage STR_MSG_DARK_SIDE_LEGION_DIRECT_PORTAL_OPEN = new SP_SystemMessage(1402878);
        /// <summary>
        /// Hotspot Location 4.7
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_HOTSPOT_NOT_ENOUGH_COST = new SP_SystemMessage(1402443);
        public static readonly SP_SystemMessage STR_MSG_HOTSPOT_CANT_MOVE_THIS_STANCE = new SP_SystemMessage(1402444);
        public static readonly SP_SystemMessage STR_MSG_HOTSPOT_CANT_MOVE_NOW = new SP_SystemMessage(1402445);
        public static readonly SP_SystemMessage STR_MSG_HOTSPOT_CANCEL_MOVE = new SP_SystemMessage(1402446);
        /// <summary>
        /// Mentor
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CANT_BE_MENTEE_BY_LEVEL_LIMIT = new SP_SystemMessage(1402835);
        /// <summary>
        /// Bases
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_chief_v01 = new SP_SystemMessage(1402506);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_chief_v02 = new SP_SystemMessage(1402507);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_chief_v03 = new SP_SystemMessage(1402508);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_chief_v04 = new SP_SystemMessage(1402509);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_chief_v05 = new SP_SystemMessage(1402510);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_chief_v06 = new SP_SystemMessage(1402511);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_chief_v07 = new SP_SystemMessage(1402512);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_chief_v08 = new SP_SystemMessage(1402513);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_chief_v09 = new SP_SystemMessage(1402514);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_chief_v10 = new SP_SystemMessage(1402515);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_chief_v11 = new SP_SystemMessage(1402516);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_chief_v12 = new SP_SystemMessage(1402517);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_chief_v13 = new SP_SystemMessage(1402518);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_killer_v01 = new SP_SystemMessage(1402519);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_killer_v02 = new SP_SystemMessage(1402520);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_killer_v03 = new SP_SystemMessage(1402521);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_killer_v04 = new SP_SystemMessage(1402522);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_killer_v05 = new SP_SystemMessage(1402523);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_killer_v06 = new SP_SystemMessage(1402524);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_killer_v07 = new SP_SystemMessage(1402525);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_killer_v08 = new SP_SystemMessage(1402526);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_killer_v09 = new SP_SystemMessage(1402527);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_killer_v10 = new SP_SystemMessage(1402528);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_killer_v11 = new SP_SystemMessage(1402529);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_killer_v12 = new SP_SystemMessage(1402530);
        public static readonly SP_SystemMessage STR_MSG_LDF4_Advance_killer_v13 = new SP_SystemMessage(1402531);
        public static readonly SP_SystemMessage STR_MSG_WEAK_RACE_BUFF_LIGHT_GAIN = new SP_SystemMessage(1402588);
        public static readonly SP_SystemMessage STR_MSG_WEAK_RACE_BUFF_DARK_GAIN = new SP_SystemMessage(1402592);
        /// <summary>
        /// Panesterra 4.7
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_Gab1_START01 = new SP_SystemMessage(1402609);
        public static readonly SP_SystemMessage STR_MSG_Gab1_START02 = new SP_SystemMessage(1402610);
        public static readonly SP_SystemMessage STR_MSG_Gab1_START03 = new SP_SystemMessage(1402611);
        public static readonly SP_SystemMessage STR_MSG_Gab1_START04 = new SP_SystemMessage(1402612);
        public static readonly SP_SystemMessage STR_MSG_Gab1_START05 = new SP_SystemMessage(1402613);
        public static readonly SP_SystemMessage STR_MSG_Telepoter_GAb1_User = new SP_SystemMessage(1402283);
        public static readonly SP_SystemMessage STR_MSG_Telepoter_GAb1_User02 = new SP_SystemMessage(1402284);
        public static readonly SP_SystemMessage STR_MSG_Telepoter_GAb1_User03 = new SP_SystemMessage(1402291);
        public static readonly SP_SystemMessage STR_MSG_Telepoter_GAb1_User04 = new SP_SystemMessage(1402364);
        public static readonly SP_SystemMessage STR_MSG_Telepoter_GAb1_User05 = new SP_SystemMessage(1402370);
        public static readonly SP_SystemMessage STR_MSG_Telepoter_GAb1_User06 = new SP_SystemMessage(1402382);
        public static readonly SP_SystemMessage STR_MSG_Telepoter_GAb1_User07 = new SP_SystemMessage(1402420);
        public static readonly SP_SystemMessage STR_MSG_LDF5_Gab1_End01 = new SP_SystemMessage(1402620);
        public static readonly SP_SystemMessage STR_MSG_LDF5_Gab1_End02 = new SP_SystemMessage(1402621);
        public static readonly SP_SystemMessage STR_MSG_LDF5_Gab1_End03 = new SP_SystemMessage(1402622);
        public static readonly SP_SystemMessage STR_MSG_LDF5_Gab1_End04 = new SP_SystemMessage(1402623);
        public static readonly SP_SystemMessage STR_MSG_LDF5_Gab1_End05 = new SP_SystemMessage(1402624);
        public static readonly SP_SystemMessage STR_MSG_LDF5_Gab1_End06 = new SP_SystemMessage(1402982);
        public static readonly SP_SystemMessage STR_MSG_LDF5_Gab1_End07 = new SP_SystemMessage(1402983);
        public static readonly SP_SystemMessage STR_MSG_LDF5_Gab1_End08 = new SP_SystemMessage(1402984);
        public static readonly SP_SystemMessage STR_MSG_LDF5_Gab1_End09 = new SP_SystemMessage(1402985);
        public static readonly SP_SystemMessage STR_MSG_LDF5_Gab1_End10 = new SP_SystemMessage(1402986);
        public static readonly SP_SystemMessage STR_MSG_LDF5_Gab1_End11 = new SP_SystemMessage(1403013);
        public static readonly SP_SystemMessage STR_Gab1_ARTIFACT_CASTING = new SP_SystemMessage(1402547);
        public static readonly SP_SystemMessage STR_MSG_SVS_INVADE_DIRECT_PORTAL_OPEN = new SP_SystemMessage(1402399);
        public static readonly SP_SystemMessage STR_CANNOT_USE_SVS_DIRECT_PORTAL_LEVEL_LIMIT = new SP_SystemMessage(1402400);
        public static readonly SP_SystemMessage STR_CANNOT_USE_SVS_DIRECT_PORTAL_USE_COUNT_LIMIT = new SP_SystemMessage(1402401);
        public static readonly SP_SystemMessage STR_MSG_SVS_DIRECT_PORTAL_CLOSE_TIMER = new SP_SystemMessage(1402402);
        public static readonly SP_SystemMessage STR_MSG_SVS_DIRECT_PORTAL_COMPULSION = new SP_SystemMessage(1402403);
        public static readonly SP_SystemMessage STR_MSG_SVS_DIRECT_PORTAL_OPEN_NOTICE = new SP_SystemMessage(1402404);
        public static readonly SP_SystemMessage STR_MSG_SVS_DIRECT_PORTAL_CLOSE_COMPULSION_TELEPORT = new SP_SystemMessage(1402405);
        public static readonly SP_SystemMessage STR_MSG_SVS_DIRECT_PORTAL_CLOSE_TIMER_90M = new SP_SystemMessage(1402406);
        public static readonly SP_SystemMessage STR_MSG_SVS_DIRECT_PORTAL_CLOSE_TIMER_60M = new SP_SystemMessage(1402407);
        public static readonly SP_SystemMessage STR_MSG_SVS_DIRECT_PORTAL_CLOSE_TIMER_30M = new SP_SystemMessage(1402408);
        public static readonly SP_SystemMessage STR_MSG_SVS_DIRECT_PORTAL_CLOSE_TIMER_15M = new SP_SystemMessage(1402409);
        public static readonly SP_SystemMessage STR_MSG_SVS_DIRECT_PORTAL_CLOSE_TIMER_10M = new SP_SystemMessage(1402410);
        public static readonly SP_SystemMessage STR_MSG_SVS_DIRECT_PORTAL_CLOSE_TIMER_5M = new SP_SystemMessage(1402411);
        public static readonly SP_SystemMessage STR_MSG_SVS_DIRECT_PORTAL_CLOSE_TIMER_3M = new SP_SystemMessage(1402412);
        public static readonly SP_SystemMessage STR_MSG_SVS_DIRECT_PORTAL_CLOSE_TIMER_2M = new SP_SystemMessage(1402413);
        public static readonly SP_SystemMessage STR_MSG_SVS_DIRECT_PORTAL_CLOSE_TIMER_1M = new SP_SystemMessage(1402414);
        public static readonly SP_SystemMessage STR_MSG_SVS_DIRECT_PORTAL_CLOSE_TIMER_30S = new SP_SystemMessage(1402415);
        public static readonly SP_SystemMessage STR_MSG_SVS_DIRECT_PORTAL_CLOSE_TIMER_15S = new SP_SystemMessage(1402416);
        public static readonly SP_SystemMessage STR_MSG_SVS_DIRECT_PORTAL_CLOSE_TIMER_10S = new SP_SystemMessage(1402417);
        public static readonly SP_SystemMessage STR_MSG_SVS_DIRECT_PORTAL_CLOSE_TIMER_5S = new SP_SystemMessage(1402418);
        /// <summary>
        /// Transidium Annex
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GAB1_SUB_TANK_A_ATTACKED = new SP_SystemMessage(1402258);
        public static readonly SP_SystemMessage STR_MSG_GAB1_SUB_TANK_B_ATTACKED = new SP_SystemMessage(1402259);
        public static readonly SP_SystemMessage STR_MSG_GAB1_SUB_TANK_C_ATTACKED = new SP_SystemMessage(1402260);
        public static readonly SP_SystemMessage STR_MSG_GAB1_SUB_TANK_D_ATTACKED = new SP_SystemMessage(1402261);
        public static readonly SP_SystemMessage STR_MSG_GAB1_SUB_PORTAL_DEST_69_ATTACKED = new SP_SystemMessage(1402266);
        public static readonly SP_SystemMessage STR_MSG_GAB1_SUB_PORTAL_DEST_70_ATTACKED = new SP_SystemMessage(1402267);
        public static readonly SP_SystemMessage STR_MSG_GAB1_SUB_PORTAL_DEST_71_ATTACKED = new SP_SystemMessage(1402268);
        public static readonly SP_SystemMessage STR_MSG_GAB1_SUB_PORTAL_DEST_72_ATTACKED = new SP_SystemMessage(1402269);
        public static readonly SP_SystemMessage STR_CANNOT_USE_DIRECT_PORTAL_NOT_TITLE = new SP_SystemMessage(1402286);
        public static readonly SP_SystemMessage STR_MSG_GAB1_SUB_ALARM_01 = new SP_SystemMessage(1402252);
        public static readonly SP_SystemMessage STR_MSG_GAB1_SUB_ALARM_02 = new SP_SystemMessage(1402253);
        public static readonly SP_SystemMessage STR_MSG_GAB1_SUB_ALARM_03 = new SP_SystemMessage(1402254);
        public static readonly SP_SystemMessage STR_MSG_GAB1_SUB_ALARM_04 = new SP_SystemMessage(1402255);
        public static readonly SP_SystemMessage STR_MSG_GAB1_SUB_ALARM_05 = new SP_SystemMessage(1402256);
        public static readonly SP_SystemMessage STR_MSG_GAB1_SUB_ALARM_06 = new SP_SystemMessage(1402257);
        public static readonly SP_SystemMessage STR_MSG_GAB1_SUB_ALARM_07 = new SP_SystemMessage(1402586);
        public static readonly SP_SystemMessage STR_MSG_GAB1_SUB_ALARM_08 = new SP_SystemMessage(1402587);
        public static readonly SP_SystemMessage STR_MSG_GAB1_SUB_ALARM_11 = new SP_SystemMessage(1402639);
        public static readonly SP_SystemMessage STR_MSG_GAB1_SUB_ALARM_12 = new SP_SystemMessage(1402640);
        /// <summary>
        /// Upper Abyss
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_Ab1_Crotan_Named_Spawn = new SP_SystemMessage(1403049);
        public static readonly SP_SystemMessage STR_MSG_Ab1_Crotan_Named_Spawn_In = new SP_SystemMessage(1403142);
        public static readonly SP_SystemMessage STR_MSG_Ab1_Crotan_Named_Spawn_System = new SP_SystemMessage(1403050);
        public static readonly SP_SystemMessage STR_MSG_Ab1_Crotan_Named_Spawn_Item = new SP_SystemMessage(1403051);
        public static readonly SP_SystemMessage STR_Ab1_BossNamed_65_Al_Spawn_Crotan = new SP_SystemMessage(1403112);
        public static readonly SP_SystemMessage STR_Ab1_BossNamed_65_Al_Despawn_Crotan = new SP_SystemMessage(1403113);
        public static readonly SP_SystemMessage STR_Ab1_BossNamed_65_Al_Die_Crotan = new SP_SystemMessage(1403114);
        public static readonly SP_SystemMessage STR_MSG_Ab1_Lamiren_Named_Spawn = new SP_SystemMessage(1403052);
        public static readonly SP_SystemMessage STR_MSG_Ab1_Lamiren_Named_Spawn_In = new SP_SystemMessage(1403143);
        public static readonly SP_SystemMessage STR_MSG_Ab1_Lamiren_Named_Spawn_System = new SP_SystemMessage(1403053);
        public static readonly SP_SystemMessage STR_MSG_Ab1_Lamiren_Named_Spawn_Item = new SP_SystemMessage(1403054);
        public static readonly SP_SystemMessage STR_Ab1_BossNamed_65_Al_Spawn_lamiren = new SP_SystemMessage(1403115);
        public static readonly SP_SystemMessage STR_Ab1_BossNamed_65_Al_Despawn_lamiren = new SP_SystemMessage(1403116);
        public static readonly SP_SystemMessage STR_Ab1_BossNamed_65_Al_Die_lamiren = new SP_SystemMessage(1403117);
        public static readonly SP_SystemMessage STR_MSG_Ab1_Dkisas_Named_Spawn = new SP_SystemMessage(1403055);
        public static readonly SP_SystemMessage STR_MSG_Ab1_Dkisas_Named_Spawn_In = new SP_SystemMessage(1403144);
        public static readonly SP_SystemMessage STR_MSG_Ab1_Dkisas_Named_Spawn_System = new SP_SystemMessage(1403056);
        public static readonly SP_SystemMessage STR_MSG_Ab1_Dkisas_Named_Spawn_Item = new SP_SystemMessage(1403057);
        public static readonly SP_SystemMessage STR_Ab1_BossNamed_65_Al_Spawn_dkisas = new SP_SystemMessage(1403118);
        public static readonly SP_SystemMessage STR_Ab1_BossNamed_65_Al_Despawn_dkisas = new SP_SystemMessage(1403119);
        public static readonly SP_SystemMessage STR_Ab1_BossNamed_65_Al_Die_dkisas = new SP_SystemMessage(1403120);
        /// <summary>
        /// Ereshkigal Invasion
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_WORLDRAID_Ere_MESSAGE_01 = new SP_SystemMessage(1403069);
        public static readonly SP_SystemMessage STR_MSG_WORLDRAID_Ere_MESSAGE_02 = new SP_SystemMessage(1403070);
        public static readonly SP_SystemMessage STR_MSG_WORLDRAID_Ere_MESSAGE_03 = new SP_SystemMessage(1403071);
        public static readonly SP_SystemMessage STR_MSG_WORLDRAID_Ere_MESSAGE_04 = new SP_SystemMessage(1403072);
        public static readonly SP_SystemMessage STR_MSG_WORLDRAID_Ere_MESSAGE_DIE_01 = new SP_SystemMessage(1403073);
        /// <summary>
        /// Abyss Landing
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_Ab1_Fortress_Entrance_In01 = new SP_SystemMessage(1403044);
        public static readonly SP_SystemMessage STR_MSG_Ab1_Fortress_Entrance_In02 = new SP_SystemMessage(1403045);
        public static readonly SP_SystemMessage STR_MSG_Ab1_Named_Spawn_Fail01 = new SP_SystemMessage(1403046);
        public static readonly SP_SystemMessage STR_MSG_Ab1_Named_Spawn_Fail02 = new SP_SystemMessage(1403047);
        public static readonly SP_SystemMessage STR_MSG_Ab1_Named_Spawn_Fail03 = new SP_SystemMessage(1403048);
        public static readonly SP_SystemMessage STR_MSG_ABYSS_OP_LEVEL_UP_LIGHT = new SP_SystemMessage(1403077);
        public static readonly SP_SystemMessage STR_MSG_ABYSS_OP_LEVEL_DOWN = new SP_SystemMessage(1403078);
        public static readonly SP_SystemMessage STR_MSG_ABYSS_OP_LEVEL_UP_DARK = new SP_SystemMessage(1403107);
        /// <summary>
        /// Stigma
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_STIGMA_OPEN_NORMAL_SLOT = new SP_SystemMessage(1402933);
        public static readonly SP_SystemMessage STR_MSG_STIGMA_OPEN_ENHANCED1_SLOT = new SP_SystemMessage(1402934);
        public static readonly SP_SystemMessage STR_MSG_STIGMA_OPEN_ENHANCED2_SLOT = new SP_SystemMessage(1402935);
        public static readonly SP_SystemMessage STR_MSG_STIGMA_OPEN_SLOT_BY_QUEST = new SP_SystemMessage(1402942);
        /// <summary>
        /// Remove Soulbind
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_REMOVE_SOULBIND_CANNOT = new SP_SystemMessage(1403324);
        public static readonly SP_SystemMessage STR_MSG_REMOVE_SOULBIND_WRONG_COMPOSITION = new SP_SystemMessage(1403325);
        public static readonly SP_SystemMessage STR_MSG_REMOVE_SOULBIND_WRONG_EQUIPED = new SP_SystemMessage(1403326);
        public static readonly SP_SystemMessage STR_MSG_REMOVE_SOULBIND_WRONG_SEAL = new SP_SystemMessage(1403327);
        public static readonly SP_SystemMessage STR_MSG_REMOVE_SOULBIND_WRONG_NOT_SOULBIND = new SP_SystemMessage(1403328);
        public static readonly SP_SystemMessage STR_MSG_REMOVE_SOULBIND_INVALID_STANCE = new SP_SystemMessage(1403329);
        public static readonly SP_SystemMessage STR_MSG_REMOVE_SOULBIND_NO_TARGET_ITEM = new SP_SystemMessage(1403330);
        public static readonly SP_SystemMessage STR_MSG_REMOVE_SOULBIND_NEED_IDENTIFY = new SP_SystemMessage(1403331);
        public static readonly SP_SystemMessage STR_CANNOT_GET_AP_TIMEBASE_LIMIT_ABSOLUTEAP = new SP_SystemMessage(1404025);
        public static readonly SP_SystemMessage STR_MSG_ABSOLUTEEXP_BONUS_50_END = new SP_SystemMessage(1403401);
        public static readonly SP_SystemMessage STR_MSG_CANT_PLUS_ABSOLUTEEXP_BONUS = new SP_SystemMessage(1402615);
        public static readonly SP_SystemMessage STR_MSG_ABSOLUTEAP_BONUS_END = new SP_SystemMessage(1404031);
        /// <summary>
        /// You can take part in the battle on the Balaur Marching Route.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_OPEN_IDLDF5_Under_02_War = new SP_SystemMessage(1403403);
        /// <summary>
        /// You can take part in the Runatorium Ruins Battle.
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_OPEN_IDLDF5_Fortress_War = new SP_SystemMessage(1403404);
        /// <summary>
        /// Reduction Level 5.1
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_EQUIPLEVEL_ADJ_WRONG_SEAL = new SP_SystemMessage(1403593);
        public static readonly SP_SystemMessage STR_MSG_EQUIPLEVEL_ADJ_WRONG_PACK = new SP_SystemMessage(1403594);
        public static readonly SP_SystemMessage STR_MSG_EQUIPLEVEL_ADJ_INVALID_STANCE = new SP_SystemMessage(1403595);
        public static readonly SP_SystemMessage STR_MSG_EQUIPLEVEL_ADJ_NO_TARGET_ITEM = new SP_SystemMessage(1403596);
        public static readonly SP_SystemMessage STR_MSG_EQUIPLEVEL_ADJ_NEED_IDENTIFY = new SP_SystemMessage(1403597);
        /// <summary>
        /// Seal/Unseal
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_POLISH = new SP_SystemMessage(1401659);
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_IDENTIFY = new SP_SystemMessage(1401660);
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_AP_EXTRACTION = new SP_SystemMessage(1401662);
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_AUTHORIZE = new SP_SystemMessage(1402164);
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_AUTHORIZE_RESET = new SP_SystemMessage(1402167);
        public static readonly SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_UP_TYPE_OPTION = new SP_SystemMessage(1402246);
        /// <summary>
        /// Golden Arena/Crusible
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_INSTANCE_OPEN_IDTM_Lobby01 = new SP_SystemMessage(1403979);
        public static readonly SP_SystemMessage STR_F2P_MSG_PACK_EXPIRED = new SP_SystemMessage(1700042);
        /// <summary>
        /// Warship Invasion
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_DF6_B_G2_Spawn = new SP_SystemMessage(1403150);
        public static readonly SP_SystemMessage STR_MSG_DF6_B2_G2_Spawn = new SP_SystemMessage(1403151);
        public static readonly SP_SystemMessage STR_MSG_DF6_C_G2_Spawn = new SP_SystemMessage(1403152);
        public static readonly SP_SystemMessage STR_MSG_DF6_D_G2_Spawn = new SP_SystemMessage(1403153);
        public static readonly SP_SystemMessage STR_MSG_DF6_E_G2_Spawn = new SP_SystemMessage(1403154);
        public static readonly SP_SystemMessage STR_MSG_DF6_F_G2_Spawn = new SP_SystemMessage(1403155);
        public static readonly SP_SystemMessage STR_MSG_DF6_F2_G2_Spawn = new SP_SystemMessage(1403156);
        public static readonly SP_SystemMessage STR_MSG_DF6_G_G2_Spawn = new SP_SystemMessage(1403157);
        public static readonly SP_SystemMessage STR_MSG_DF6_H_G2_Spawn = new SP_SystemMessage(1403158);
        public static readonly SP_SystemMessage STR_MSG_DF6_I_G2_Spawn = new SP_SystemMessage(1403159);
        public static readonly SP_SystemMessage STR_MSG_LF6_B_G2_Spawn = new SP_SystemMessage(1403160);
        public static readonly SP_SystemMessage STR_MSG_LF6_B2_G2_Spawn = new SP_SystemMessage(1403161);
        public static readonly SP_SystemMessage STR_MSG_LF6_C_G2_Spawn = new SP_SystemMessage(1403162);
        public static readonly SP_SystemMessage STR_MSG_LF6_D_G2_Spawn = new SP_SystemMessage(1403163);
        public static readonly SP_SystemMessage STR_MSG_LF6_E_G2_Spawn = new SP_SystemMessage(1403164);
        public static readonly SP_SystemMessage STR_MSG_LF6_F_G2_Spawn = new SP_SystemMessage(1403165);
        public static readonly SP_SystemMessage STR_MSG_LF6_F2_G2_Spawn = new SP_SystemMessage(1403166);
        public static readonly SP_SystemMessage STR_MSG_LF6_G_G2_Spawn = new SP_SystemMessage(1403167);
        public static readonly SP_SystemMessage STR_MSG_LF6_H_G2_Spawn = new SP_SystemMessage(1403168);
        public static readonly SP_SystemMessage STR_MSG_LF6_I_G2_Spawn = new SP_SystemMessage(1403169);
        public static readonly SP_SystemMessage STR_MSG_DF6_G1_Spawn_01 = new SP_SystemMessage(1403178);
        public static readonly SP_SystemMessage STR_MSG_DF6_G1_Spawn_02 = new SP_SystemMessage(1403179);
        public static readonly SP_SystemMessage STR_MSG_DF6_G1_Spawn_03 = new SP_SystemMessage(1403180);
        public static readonly SP_SystemMessage STR_MSG_DF6_G1_Spawn_04 = new SP_SystemMessage(1403181);
        public static readonly SP_SystemMessage STR_MSG_DF6_G1_Spawn_05 = new SP_SystemMessage(1403170);
        public static readonly SP_SystemMessage STR_MSG_LF6_G1_Spawn_01 = new SP_SystemMessage(1403182);
        public static readonly SP_SystemMessage STR_MSG_LF6_G1_Spawn_02 = new SP_SystemMessage(1403183);
        public static readonly SP_SystemMessage STR_MSG_LF6_G1_Spawn_03 = new SP_SystemMessage(1403184);
        public static readonly SP_SystemMessage STR_MSG_LF6_G1_Spawn_04 = new SP_SystemMessage(1403185);
        public static readonly SP_SystemMessage STR_MSG_LF6_G1_Spawn_05 = new SP_SystemMessage(1403171);
        public static readonly SP_SystemMessage STR_MSG_DF6_G2_Event_Start = new SP_SystemMessage(1403190);
        public static readonly SP_SystemMessage STR_MSG_LF6_G2_Event_Start = new SP_SystemMessage(1403191);
        public static readonly SP_SystemMessage STR_DF6_Event_G1_Defence_Failed = new SP_SystemMessage(1403204);
        public static readonly SP_SystemMessage STR_LF6_Event_G1_Defence_Failed = new SP_SystemMessage(1403205);
        public static readonly SP_SystemMessage STR_DF6_Event_G2_Start_01 = new SP_SystemMessage(1403216);
        public static readonly SP_SystemMessage STR_DF6_Event_G2_Start_02 = new SP_SystemMessage(1403217);
        public static readonly SP_SystemMessage STR_DF6_Event_G2_Start_03 = new SP_SystemMessage(1403218);
        public static readonly SP_SystemMessage STR_LF6_Event_G2_Start_01 = new SP_SystemMessage(1403219);
        public static readonly SP_SystemMessage STR_LF6_Event_G2_Start_02 = new SP_SystemMessage(1403220);
        public static readonly SP_SystemMessage STR_LF6_Event_G2_Start_03 = new SP_SystemMessage(1403221);
        public static readonly SP_SystemMessage STR_DF6_Event_G1_Wave_Start_01 = new SP_SystemMessage(1403226);
        public static readonly SP_SystemMessage STR_LF6_Event_G1_Wave_Start_01 = new SP_SystemMessage(1403227);
        public static readonly SP_SystemMessage STR_MSG_F6_Invasion_3rd_Bonus_01 = new SP_SystemMessage(1403271);
        public static readonly SP_SystemMessage STR_MSG_F6_Invasion_3rd_Bonus_02 = new SP_SystemMessage(1403272);
        public static readonly SP_SystemMessage STR_MSG_F6_Invasion_3rd_Bonus_03 = new SP_SystemMessage(1403273);
        public static readonly SP_SystemMessage STR_MSG_F6_Invasion_3rd_Bonus_04 = new SP_SystemMessage(1403274);
        public static readonly SP_SystemMessage STR_MSG_DF6_G1_Boss_Spawn_01 = new SP_SystemMessage(1403290);
        public static readonly SP_SystemMessage STR_MSG_LF6_G1_Boss_Spawn_01 = new SP_SystemMessage(1403292);
        public static readonly SP_SystemMessage STR_MSG_DF6_Evett_G1_Time_End_01 = new SP_SystemMessage(1403367);
        public static readonly SP_SystemMessage STR_MSG_DF6_Evett_G1_Time_End_02 = new SP_SystemMessage(1403368);
        public static readonly SP_SystemMessage STR_MSG_DF6_Evett_G1_Time_End_03 = new SP_SystemMessage(1403369);
        public static readonly SP_SystemMessage STR_MSG_LF6_Evett_G1_Time_End_01 = new SP_SystemMessage(1403370);
        public static readonly SP_SystemMessage STR_MSG_LF6_Evett_G1_Time_End_02 = new SP_SystemMessage(1403371);
        public static readonly SP_SystemMessage STR_MSG_LF6_Evett_G1_Time_End_03 = new SP_SystemMessage(1403372);
        public static readonly SP_SystemMessage STR_MSG_F6_Event_G1_Po_Time_Start_01 = new SP_SystemMessage(1403373);
        public static readonly SP_SystemMessage STR_MSG_DF6_G1_Windpath_Off_01 = new SP_SystemMessage(1403293);
        public static readonly SP_SystemMessage STR_MSG_LF6_G1_Windpath_Off_01 = new SP_SystemMessage(1403291);
        /// <summary>
        /// R.v.R
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_RVR_DIRECT_PORTAL_OPEN = new SP_SystemMessage(1403215);
        public static readonly SP_SystemMessage STR_MSG_RVR_DIRECT_PORTAL_OPEN_NOTICE = new SP_SystemMessage(1403222);
        public static readonly SP_SystemMessage STR_MSG_RVR_DIRECT_PORTAL = new SP_SystemMessage(1403223);
        public static readonly SP_SystemMessage STR_MSG_RVR_DIRECT_PORTAL_OUT_NOTICE = new SP_SystemMessage(1403228);
        public static readonly SP_SystemMessage STR_CONFIRM_RVR_DIRECT_PORTAL_OUT = new SP_SystemMessage(1403229);
        public static readonly SP_SystemMessage STR_MSG_RVR_LF3_BOSS_HEAL_NOTICE_01 = new SP_SystemMessage(1403248);
        public static readonly SP_SystemMessage STR_MSG_RVR_LF3_BOSS_HEAL_NOTICE_02 = new SP_SystemMessage(1403249);
        public static readonly SP_SystemMessage STR_MSG_RVR_LF3_BOSS_HEAL_NOTICE_03 = new SP_SystemMessage(1403250);
        public static readonly SP_SystemMessage STR_MSG_RVR_LF3_BOSS_KILL_NOTICE_01 = new SP_SystemMessage(1403251);
        public static readonly SP_SystemMessage STR_MSG_RVR_LF3_BOSS_KILL_NOTICE_02 = new SP_SystemMessage(1403252);
        public static readonly SP_SystemMessage STR_MSG_RVR_LF3_BOSS_KILL_NOTICE_03 = new SP_SystemMessage(1403253);
        public static readonly SP_SystemMessage STR_MSG_RVR_DF3_BOSS_HEAL_NOTICE_01 = new SP_SystemMessage(1403254);
        public static readonly SP_SystemMessage STR_MSG_RVR_DF3_BOSS_HEAL_NOTICE_02 = new SP_SystemMessage(1403255);
        public static readonly SP_SystemMessage STR_MSG_RVR_DF3_BOSS_HEAL_NOTICE_03 = new SP_SystemMessage(1403256);
        public static readonly SP_SystemMessage STR_MSG_RVR_DF3_BOSS_KILL_NOTICE_01 = new SP_SystemMessage(1403257);
        public static readonly SP_SystemMessage STR_MSG_RVR_DF3_BOSS_KILL_NOTICE_02 = new SP_SystemMessage(1403258);
        public static readonly SP_SystemMessage STR_MSG_RVR_DF3_BOSS_KILL_NOTICE_03 = new SP_SystemMessage(1403259);
        public static readonly SP_SystemMessage STR_MSG_RVR_TIMER_NOTICE_01 = new SP_SystemMessage(1403275);
        public static readonly SP_SystemMessage STR_MSG_RVR_TIMER_NOTICE_02 = new SP_SystemMessage(1403276);
        public static readonly SP_SystemMessage STR_MSG_RVR_TIMER_NOTICE_03 = new SP_SystemMessage(1403277);
        public static readonly SP_SystemMessage STR_MSG_RVR_TIMER_NOTICE_04 = new SP_SystemMessage(1403278);
        public static readonly SP_SystemMessage STR_MSG_RVR_TIMER_NOTICE_05 = new SP_SystemMessage(1403279);
        public static readonly SP_SystemMessage STR_MSG_RVR_TIMER_NOTICE_06 = new SP_SystemMessage(1403280);
        public static readonly SP_SystemMessage STR_MSG_RVR_CLOSING_NOTICE_01 = new SP_SystemMessage(1403281);
        public static readonly SP_SystemMessage STR_MSG_RVR_DIRECT_PORTAL_CLOSE_COMPULSION_TELEPORT = new SP_SystemMessage(1403282);
        public static readonly SP_SystemMessage STR_MSG_LEGION_APPLICATION_DENIED = new SP_SystemMessage(1403109);
        public static readonly SP_SystemMessage STR_MSG_LEGION_APPLICATION_ACCEPTED = new SP_SystemMessage(1403110);
        public static readonly SP_SystemMessage STR_MSG_LEGION_JOIN_SERVER_CHANGE = new SP_SystemMessage(1403111);
        /// <summary>
        /// Drakenseer's Lair
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDF6_Dragon_Attack_Tower = new SP_SystemMessage(1403378);
        public static readonly SP_SystemMessage STR_MSG_NoticeFlyingArea = new SP_SystemMessage(1401526);
        /// <summary>
        /// Ophidan Bridge
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDLDF5_U_01_RA_Wi_Start = new SP_SystemMessage(1402848);
        public static readonly SP_SystemMessage STR_MSG_IDLDF5_U_01_RA_Wi_Point_01 = new SP_SystemMessage(1402849);
        public static readonly SP_SystemMessage STR_MSG_IDLDF5_U_01_RA_Wi_Point_02 = new SP_SystemMessage(1402850);
        public static readonly SP_SystemMessage STR_MSG_IDLDF5_U_01_RA_Wi_Point_03 = new SP_SystemMessage(1402851);
        public static readonly SP_SystemMessage STR_MSG_IDLDF5_U_01_RA_Pr_Start = new SP_SystemMessage(1402852);
        public static readonly SP_SystemMessage STR_MSG_IDLDF5_U_01_RA_Pr_Point_01 = new SP_SystemMessage(1402853);
        public static readonly SP_SystemMessage STR_MSG_IDLDF5_U_01_RA_Pr_Point_02 = new SP_SystemMessage(1402854);
        public static readonly SP_SystemMessage STR_MSG_IDLDF5_U_01_RA_Pr_Point_03 = new SP_SystemMessage(1402855);
        public static readonly SP_SystemMessage STR_MSG_IDLDF5_U_01_RA_As_Start = new SP_SystemMessage(1402856);
        public static readonly SP_SystemMessage STR_MSG_IDLDF5_U_01_RA_As_Point_01 = new SP_SystemMessage(1402857);
        public static readonly SP_SystemMessage STR_MSG_IDLDF5_U_01_RA_As_Point_02 = new SP_SystemMessage(1402858);
        public static readonly SP_SystemMessage STR_MSG_IDLDF5_U_01_RA_As_Point_03 = new SP_SystemMessage(1402859);
        /// <summary>
        /// Archives Of Eternity
        /// </summary>
        public static readonly SP_SystemMessage STR_IDEternity_01_Shield = new SP_SystemMessage(1403210);
        public static readonly SP_SystemMessage STR_IDEternity_01_Shield_Remove = new SP_SystemMessage(1403211);
        public static readonly SP_SystemMessage STR_IDEternity_01_Artifact_Turn = new SP_SystemMessage(1403212);
        public static readonly SP_SystemMessage STR_IDEternity_01_Artifact_Turn_On = new SP_SystemMessage(1403213);
        public static readonly SP_SystemMessage STR_IDEternity_01_Artifact_Turn_Off = new SP_SystemMessage(1403214);
        public static readonly SP_SystemMessage STR_IDEternity_01_Road_Set = new SP_SystemMessage(1403235);
        public static readonly SP_SystemMessage STR_IDEternity_01_Artifact_Countdown = new SP_SystemMessage(1403236);
        public static readonly SP_SystemMessage STR_IDEternity_01_Cannon = new SP_SystemMessage(1403237);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_01_Magic_Die = new SP_SystemMessage(1403269);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_01_Phy_Die = new SP_SystemMessage(1403270);
        public static readonly SP_SystemMessage STR_IDEternity_01_Cannon_Die = new SP_SystemMessage(1403285);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_01_Artifact_Warning = new SP_SystemMessage(1403314);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_01_Cannon_Warning = new SP_SystemMessage(1403315);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_01_Artifact_01_Turn_On = new SP_SystemMessage(1403316);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_01_Artifact_01_Turn_Off = new SP_SystemMessage(1403317);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_01_Artifact_02_Turn_On = new SP_SystemMessage(1403318);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_01_Artifact_02_Turn_Off = new SP_SystemMessage(1403319);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_01_Artifact_03_Turn_On = new SP_SystemMessage(1403320);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_01_Artifact_03_Turn_Off = new SP_SystemMessage(1403321);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_01_Artifact_04_Turn_On = new SP_SystemMessage(1403322);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_01_Artifact_04_Turn_Off = new SP_SystemMessage(1403323);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_01_Start = new SP_SystemMessage(1403340);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_01_Summon_Ctrl_01_On = new SP_SystemMessage(1403341);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_01_Summon_Ctrl_01_Off = new SP_SystemMessage(1403342);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_01_Summon_Ctrl_02_On = new SP_SystemMessage(1403343);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_01_Summon_Ctrl_02_Off = new SP_SystemMessage(1403344);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_01_Summon_Ctrl_03_On = new SP_SystemMessage(1403345);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_01_Summon_Ctrl_03_Off = new SP_SystemMessage(1403346);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_01_Summon_Ctrl_04_On = new SP_SystemMessage(1403347);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_01_Summon_Ctrl_04_Off = new SP_SystemMessage(1403348);
        public static readonly SP_SystemMessage STR_IDEternity_02_SYSTEM_MSG_11 = new SP_SystemMessage(1403511);
        public static readonly SP_SystemMessage STR_IDEternity_02_SYSTEM_MSG_12 = new SP_SystemMessage(1403512);
        public static readonly SP_SystemMessage STR_IDEternity_02_SYSTEM_MSG_13 = new SP_SystemMessage(1403513);
        public static readonly SP_SystemMessage STR_IDEternity_02_SYSTEM_MSG_14 = new SP_SystemMessage(1403514);
        public static readonly SP_SystemMessage STR_IDEternity_02_SYSTEM_MSG_37 = new SP_SystemMessage(1403589);
        public static readonly SP_SystemMessage STR_IDEternity_02_SYSTEM_MSG_41 = new SP_SystemMessage(1403606);
        public static readonly SP_SystemMessage STR_IDEternity_02_Nepilim_Summon_MSG_01 = new SP_SystemMessage(1403582);
        public static readonly SP_SystemMessage STR_IDEternity_02_Nepilim_Summon_MSG_02 = new SP_SystemMessage(1403583);
        public static readonly SP_SystemMessage STR_IDEternity_02_Nepilim_Summon_MSG_03 = new SP_SystemMessage(1403584);
        /// <summary>
        /// Estima 5.1
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_WARNING_EQUIP_ITEM_ENCHANT_CPSTONE = new SP_SystemMessage(1403639);
        public static readonly SP_SystemMessage STR_MSG_CPSTONE_OPEN_SLOT = new SP_SystemMessage(1403684);
        /// <summary>
        /// Creativity Panel 5.1
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_GIVE_CP_ENCHANT = new SP_SystemMessage(1403230);
        public static readonly SP_SystemMessage STR_MSG_GIVE_CP_ENCHANT_CANNOT = new SP_SystemMessage(1403231);
        public static readonly SP_SystemMessage STR_MSG_GIVE_CP_ENCHANT_NOT_ENOUGH = new SP_SystemMessage(1403232);
        public static readonly SP_SystemMessage STR_MSG_GET_CP_LINK = new SP_SystemMessage(1403233);
        public static readonly SP_SystemMessage STR_MSG_CANNOT_USE_CP_UI_START_MENU = new SP_SystemMessage(1403234);
        /// <summary>
        /// Aura Of Growth
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_CHARGE_EXP_POINT = new SP_SystemMessage(1403189);
        /// <summary>
        /// Luna Shop
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_LUNA_REWARD_RESTRICTION_RIDE = new SP_SystemMessage(1403487);
        public static readonly SP_SystemMessage STR_LUNA_CRAFT_MATERIAL_INVENTORY_IS_FULL = new SP_SystemMessage(1403585);
        /// <summary>
        /// Kroban Base 5.1
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDF6_LF1_Start_NOTICE_01 = new SP_SystemMessage(1403414);
        public static readonly SP_SystemMessage STR_MSG_IDF6_LF1_Start_NOTICE_02 = new SP_SystemMessage(1403415);
        public static readonly SP_SystemMessage STR_MSG_IDF6_LF1_Start_NOTICE_03 = new SP_SystemMessage(1403416);
        public static readonly SP_SystemMessage STR_MSG_IDF6_LF1_Start_NOTICE_04 = new SP_SystemMessage(1403417);
        public static readonly SP_SystemMessage STR_MSG_IDF6_LF1_Play_NOTICE_01 = new SP_SystemMessage(1403418);
        public static readonly SP_SystemMessage STR_MSG_IDF6_LF1_End_NOTICE_01 = new SP_SystemMessage(1403419);
        public static readonly SP_SystemMessage STR_MSG_IDF6_LF1_End_NOTICE_02 = new SP_SystemMessage(1403420);
        public static readonly SP_SystemMessage STR_MSG_IDF6_LF1_End_NOTICE_03 = new SP_SystemMessage(1403421);
        public static readonly SP_SystemMessage STR_MSG_IDF6_LF1_Tension_NOTICE_01 = new SP_SystemMessage(1403422);
        public static readonly SP_SystemMessage STR_MSG_IDF6_LF1_Tension_NOTICE_02 = new SP_SystemMessage(1403423);
        public static readonly SP_SystemMessage STR_MSG_IDF6_LF1_Tension_NOTICE_03 = new SP_SystemMessage(1403424);
        public static readonly SP_SystemMessage STR_MSG_IDF6_LF1_Retry_NOTICE_01 = new SP_SystemMessage(1403442);
        public static readonly SP_SystemMessage STR_MSG_IDF6_LF1_Retry_NOTICE_02 = new SP_SystemMessage(1403443);
        public static readonly SP_SystemMessage STR_MSG_IDF6_LF1_Success_NOTICE_01 = new SP_SystemMessage(1403444);
        public static readonly SP_SystemMessage STR_MSG_IDF6_LF1_Success_NOTICE_02 = new SP_SystemMessage(1403445);
        public static readonly SP_SystemMessage STR_MSG_IDF6_LF1_AnuHelp_NOTICE_01 = new SP_SystemMessage(1403456);
        /// <summary>
        /// Tower of Challenge
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_IDInfinity_02 = new SP_SystemMessage(1404398);
        /// <summary>
        /// Museum of Knowledge
        /// </summary>
        public static readonly SP_SystemMessage STR_MSG_junk_ideternity03_zone1_book_01 = new SP_SystemMessage(1404076);
        public static readonly SP_SystemMessage STR_MSG_junk_ideternity03_zone2_book_01 = new SP_SystemMessage(1404077);
        public static readonly SP_SystemMessage STR_MSG_junk_ideternity03_zone3_book_01 = new SP_SystemMessage(1404078);
        public static readonly SP_SystemMessage STR_MSG_junk_ideternity03_zone4_book_01 = new SP_SystemMessage(1404079);
        public static readonly SP_SystemMessage STR_MSG_junk_ideternity03_zone1_book_02 = new SP_SystemMessage(1404100);
        public static readonly SP_SystemMessage STR_MSG_junk_ideternity03_zone2_book_02 = new SP_SystemMessage(1404101);
        public static readonly SP_SystemMessage STR_MSG_junk_ideternity03_zone3_book_02 = new SP_SystemMessage(1404102);
        public static readonly SP_SystemMessage STR_MSG_junk_ideternity03_zone4_book_02 = new SP_SystemMessage(1404103);
        public static readonly SP_SystemMessage STR_MSG_junk_ideternity03_zone1_book_03 = new SP_SystemMessage(1404104);
        public static readonly SP_SystemMessage STR_MSG_junk_ideternity03_zone2_book_03 = new SP_SystemMessage(1404105);
        public static readonly SP_SystemMessage STR_MSG_junk_ideternity03_zone3_book_03 = new SP_SystemMessage(1404106);
        public static readonly SP_SystemMessage STR_MSG_junk_ideternity03_zone4_book_03 = new SP_SystemMessage(1404107);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_03_teleporter_1 = new SP_SystemMessage(1404156);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_03_teleporter_2 = new SP_SystemMessage(1404157);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_03_teleporter_3 = new SP_SystemMessage(1404158);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_03_teleporter_4 = new SP_SystemMessage(1404159);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_03_teleporter_5 = new SP_SystemMessage(1404160);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_03_Dimension_01 = new SP_SystemMessage(1404259);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_03_Dimension_02 = new SP_SystemMessage(1404260);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_03_Dimension_03 = new SP_SystemMessage(1404300);
        public static readonly SP_SystemMessage STR_MSG_IDEternity_03_Dimension_04 = new SP_SystemMessage(1404379);
        /// <summary>
        /// Minions
        /// </summary>
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_GET_FAMILIAR = new SP_SystemMessage(1404316);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_CANNOT_CONTRACT_COMBAT_MODE = new SP_SystemMessage(1404317);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_CANNOT_CONTRACT_RIDE_MODE = new SP_SystemMessage(1404318);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_CANNOT_CONTRACT_CURRENT_STATE = new SP_SystemMessage(1404319);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_CANNOT_CONTRACT_CURRENT_POSITION = new SP_SystemMessage(1404320);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_CANNOT_CONTRACT_CURRENT_MOTION = new SP_SystemMessage(1404321);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_CANNOT_CONTRACT_BY_MAXUNIT = new SP_SystemMessage(1404322);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_CANCEL_CONTRACT = new SP_SystemMessage(1404323);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_CALL_FAMILIAR = new SP_SystemMessage(1404324);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_DISMISS_FAMILIAR = new SP_SystemMessage(1404325);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_CANNOT_USE_FSKILL_BY_LACK_FENERGY = new SP_SystemMessage(1404326);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_FENERGY_CHARGE = new SP_SystemMessage(1404327);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_FENERGY_AUTOCHARGING = new SP_SystemMessage(1404328);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_FENERGY_AUTOCHARGING_NOTICE = new SP_SystemMessage(1404329);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_FENERGY_AUTOCHARGING_FAIL_BY_GOLD = new SP_SystemMessage(1404330);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_FENERGY_CHARGE_FAIL_BY_AUTOCHARGE = new SP_SystemMessage(1404331);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_FFUNCTION_END = new SP_SystemMessage(1404332);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_FFUNCTION_AUTOCONTINUE_FAIL_BY_GOLD = new SP_SystemMessage(1404334);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_FAIL_CHANGE_NAME_OVERLAB = new SP_SystemMessage(1404335);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_FAIL_CHANGE_NAME_OVERLENGTH = new SP_SystemMessage(1404336);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_FAIL_CHANGE_NAME_CALLING = new SP_SystemMessage(1404337);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_FAIL_CHANGE_NAME_CONFIRM = new SP_SystemMessage(1404338);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_UNLOCK_CONFIRM = new SP_SystemMessage(1404339);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_FAIL_DELETE_CALLING = new SP_SystemMessage(1404340);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_DELETE_CONFIRM = new SP_SystemMessage(1404341);
        public static readonly SP_SystemMessage STR_FAMILIAR_MSG_FFUNCTION_USE_FAIL_BY_GOLD = new SP_SystemMessage(1404342);
        public static readonly SP_SystemMessage STR_FAMILIAR_GROWTH_MSG_OVERSELECT = new SP_SystemMessage(1404343);
        public static readonly SP_SystemMessage STR_FAMILIAR_GROWTH_MSG_OVERGROWTH = new SP_SystemMessage(1404344);
        public static readonly SP_SystemMessage STR_FAMILIAR_GROWTH_MSG_NOTSELECT = new SP_SystemMessage(1404345);
        public static readonly SP_SystemMessage STR_FAMILIAR_GROWTH_MSG_NOGOLD = new SP_SystemMessage(1404346);
        public static readonly SP_SystemMessage STR_FAMILIAR_EVOLVE_MSG_LACK_ITEM = new SP_SystemMessage(1404347);
        public static readonly SP_SystemMessage STR_FAMILIAR_EVOLVE_MSG_NOGOLD = new SP_SystemMessage(1404348);
        public static readonly SP_SystemMessage STR_FAMILIAR_EVOLVE_MSG_NOEVOLVE = new SP_SystemMessage(1404349);
        public static readonly SP_SystemMessage STR_FAMILIAR_EVOLVE_MSG_EVOLVE_RESULT = new SP_SystemMessage(1404350);
        public static readonly SP_SystemMessage STR_MSG_CANT_ENCHANT_EQUIPED = new SP_SystemMessage(1403358);
        /// <summary>
/// You inflicted %num1 damage on %0.
/// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_MY_ATTACK(int num1, string value0) => new SP_SystemMessage(1200000, num1, value0);

        /// <summary>
        /// Critical Hit! You inflicted %num1 critical damage on %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_MY_CRITICAL(int num1, string value0) => new SP_SystemMessage(1200001, num1, value0);

        public static SP_SystemMessage STR_MSG_ITEM_REIDENTIFY_CANCELED(int nameId) => new SP_SystemMessage(1401638, new DescriptionId(nameId));

        public static SP_SystemMessage STR_MSG_ITEM_IDENTIFY_SUCCEED(int nameId) => new SP_SystemMessage(1401626, new DescriptionId(nameId));

        public static SP_SystemMessage STR_MSG_ITEM_REIDENTIFY_SUCCEED(int nameId) => new SP_SystemMessage(1401639, new DescriptionId(nameId));

        /// <summary>
        /// %0 inflicted %num2 damage on %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_MY_SUMMONED_ATTACK(string value0, int num2, string value1) => new SP_SystemMessage(1200002, value0, num2, value1);

        /// <summary>
        /// Critical Hit! %0 inflicted %num2 critical damage on %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_MY_SUMMONED_CRITICAL(string value0, int num2, string value1) => new SP_SystemMessage(1200003, value0, num2, value1);

        /// <summary>
        /// %1 received %num2 damage from %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_MY_SUMMONED_ENEMY_ATTACK(string value1, int num2, string value0) => new SP_SystemMessage(1200004, value1, num2, value0);

        /// <summary>
        /// Critical Hit! %0 inflicted %num2 critical damage on %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_MY_SUMMONED_ENEMY_CRITICAL(string value0, int num2, string value1) => new SP_SystemMessage(1200005, value0, num2, value1);

        /// <summary>
        /// %0 has been dismissed.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUMMON_UNSUMMONED(int value0) => new SP_SystemMessage(1200006, CalculateNameId(value0));

        /// <summary>
        /// %0 is in Stand-by mode.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUMMON_STAY_MODE(string value0) => new SP_SystemMessage(1200007, value0);

        /// <summary>
        /// %0 starts to attack the enemy.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUMMON_ATTACK_MODE(int value0) => new SP_SystemMessage(1200008, CalculateNameId(value0));

        /// <summary>
        /// %0 is in Guard mode.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUMMON_GUARD_MODE(int value0) => new SP_SystemMessage(1200009, CalculateNameId(value0));

        /// <summary>
        /// %0 is in Resting mode.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUMMON_REST_MODE(int value0) => new SP_SystemMessage(1200010, CalculateNameId(value0));

        /// <summary>
        /// You unsummon %0.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUMMON_UNSUMMON_FOLLOWER(int value0) => new SP_SystemMessage(1200011, CalculateNameId(value0));

        /// <summary>
        /// You summon %0 Spirit. Cooldown time begins when it is unsummoned, and
        /// takes longer when the spirit is killed by an enemy.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUMMON_COOLDOWN(string value0) => new SP_SystemMessage(1200012, value0);

        /// <summary>
        /// You became blinded after using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Blind_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200277, skillname);

        /// <summary>
        /// You became confused after using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Confuse_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200278, skillname);

        /// <summary>
        /// You became diseased after using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Disease_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200279, skillname);

        /// <summary>
        /// You are struck with fear after using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Fear_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200280, skillname);

        /// <summary>
        /// You became paralyzed after using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Paralyze_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200281, skillname);

        /// <summary>
        /// You became immobilized after using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Root_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200282, skillname);

        /// <summary>
        /// You became silenced after using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Silence_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200283, skillname);

        /// <summary>
        /// You fell asleep after using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Sleep_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200284, skillname);

        /// <summary>
        /// You are spinning after using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Spin_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200285, skillname);

        /// <summary>
        /// You were knocked back from a shock after using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stagger_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200286, skillname);

        /// <summary>
        /// You fell down from shock after using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stumble_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200287, skillname);

        /// <summary>
        /// You became stunned after using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stun_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200288, skillname);

        /// <summary>
        /// Your loot rate has increased because you used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostDropRate_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200301, skillname);

        /// <summary>
        /// Your visual range has reduced because you used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OutofSight_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200302, skillname);

        /// <summary>
        /// You exchanged your enmity with the spirit's by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SwitchHostile_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200303, skillname);

        /// <summary>
        /// You used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ReturnHome_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200304, skillname);

        /// <summary>
        /// You began using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Aura_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200305, skillname);

        /// <summary>
        /// You stopped using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Aura_END_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200306, skillname);

        /// <summary>
        /// You used [%SkillName] and became bound.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Bind_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200307, skillname);

        /// <summary>
        /// You are bleeding after using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Bleed_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200308, skillname);

        /// <summary>
        /// You are cursed after using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Curse_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200309, skillname);

        /// <summary>
        /// You are unable to fly because you used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_NoFly_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200310, skillname);

        /// <summary>
        /// You are snared in mid-air after using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OpenAerial_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200311, skillname);

        /// <summary>
        /// You became petrified after using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Petrification_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200312, skillname);

        /// <summary>
        /// You became poisoned after using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Poison_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200313, skillname);

        /// <summary>
        /// Your attack speed has decreased after you used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Slow_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200314, skillname);

        /// <summary>
        /// Your movement speed has decreased after you used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Snare_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200315, skillname);

        /// <summary>
        /// You boosted your block by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysBlock_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200325, skillname);

        /// <summary>
        /// You boosted your evasion by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysDodge_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200326, skillname);

        /// <summary>
        /// You boosted your accuracy by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysHit_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200327, skillname);

        /// <summary>
        /// You removed your elemental defense by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysNoResist_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200328, skillname);

        /// <summary>
        /// You boosted your parry by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysParry_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200329, skillname);

        /// <summary>
        /// You boosted your elemental defense by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysResist_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200330, skillname);

        /// <summary>
        /// You boosted your recovery by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostHealEffect_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200331, skillname);

        /// <summary>
        /// You changed your casting speed by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostSkillCastingTime_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200332, skillname);

        /// <summary>
        /// You changed your MP consumption by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostSkillCost_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200333, skillname);

        /// <summary>
        /// You reduced your MP consumption for mantra skills by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostSkillToggleCost_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200334, skillname);

        /// <summary>
        /// You boosted your spell skill by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostSpellAttackEffect_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200335, skillname);

        /// <summary>
        /// You inflicted %num0 damage on yourself by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BackDashATK_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200336, num0, skillname);

        /// <summary>
        /// You %0d your enmity by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostHate_ME_TO_SELF(string value0d, string skillname) => new SP_SystemMessage(1200337, value0d, skillname);

        /// <summary>
        /// You inflicted %num0 damage and the rune carve effect on yourself by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_CarveSignet_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200338, num0, skillname);

        /// <summary>
        /// You received the HP recovery effect by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_CaseHeal_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200339, skillname);

        /// <summary>
        /// You recovered %num0 HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_CaseHeal_INTERVAL_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200340, num0, skillname);

        /// <summary>
        /// You %0d your enmity by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ChangeHateOnAttacked_ME_TO_SELF(string value0d, string skillname) => new SP_SystemMessage(1200341, value0d, skillname);

        /// <summary>
        /// You are released from the Aerial Snare by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_CloseAerial_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200342, skillname);

        /// <summary>
        /// You recovered from the transformation by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ConvertHeal_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200343, skillname);

        /// <summary>
        /// You recovered HP by %num0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ConvertHeal_INTERVAL_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200344, num0, skillname);

        /// <summary>
        /// You inflicted %num0 damage on yourself by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DashATK_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200345, num0, skillname);

        /// <summary>
        /// You inflicted %num0 damage on yourself by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DeathBlow_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200346, num0, skillname);

        /// <summary>
        /// Your recovery amount changed after using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DeboostHealAmount_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200347, skillname);

        /// <summary>
        /// You transformed yourself into a(n) %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Deform_ME_TO_SELF(string value0, string skillname) => new SP_SystemMessage(1200348, value0, skillname);

        /// <summary>
        /// You decreased your own flight time by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedFPATK_Instant_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200349, skillname);

        /// <summary>
        /// You reduced your flight time by %num0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedFPATK_Instant_INTERVAL_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200350, num0, skillname);

        /// <summary>
        /// You will inflict damage on yourself in a moment because you used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedSpellATK_Instant_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200351, skillname);

        /// <summary>
        /// You reduced your flight time by %num0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedSpellATK_Instant_INTERVAL_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200352, num0, skillname);

        /// <summary>
        /// You dispelled the magic effect by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Dispel_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200353, skillname);

        /// <summary>
        /// You dispelled magical buffs by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelBuff_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200354, skillname);

        /// <summary>
        /// You suffered %num0 damage and dispelled some of the magical buffs by
        /// using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelBuffCounterATK_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200355, num0, skillname);

        /// <summary>
        /// You dispelled magical debuffs by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelDeBuff_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200356, skillname);

        /// <summary>
        /// You removed abnormal mental conditions by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelDeBuffMental_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200357, skillname);

        /// <summary>
        /// You removed abnormal physical conditions by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelDeBuffPhysical_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200358, skillname);

        /// <summary>
        /// You transferred %num0 DP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DPTransfer_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200359, num0, skillname);

        /// <summary>
        /// You expanded the range of mantra by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ExtendAuraRange_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200360, skillname);

        /// <summary>
        /// You were forced to crash by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Fall_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200361, skillname);

        /// <summary>
        /// You decreased your own flight time by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPATK_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200362, skillname);

        /// <summary>
        /// You reduced your flight time by %num0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPATK_INTERVAL_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200363, num0, skillname);

        /// <summary>
        /// Your flight time has increased by %num0 because you used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPATK_Instant_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200364, num0, skillname);

        /// <summary>
        /// Your flight time has been restored by [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPHeal_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200365, skillname);

        /// <summary>
        /// You increased your flight time by %num0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPHeal_INTERVAL_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200366, num0, skillname);

        /// <summary>
        /// You increased the flight time by %num0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPHeal_Instant_HEAL_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200367, num0, skillname);

        /// <summary>
        /// You are continuously recovering HP because of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Heal_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200368, skillname);

        /// <summary>
        /// You recovered %num0 HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Heal_INTERVAL_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200369, num0, skillname);

        /// <summary>
        /// You recovered %num0 HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Heal_Instant_HEAL_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200370, num0, skillname);

        /// <summary>
        /// You converted damage to healing by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HealCastorOnAttacked_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200371, skillname);

        /// <summary>
        /// You recovered %num0 HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HealCastorOnAttacked_INTERVAL_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200372, num0, skillname);

        /// <summary>
        /// You converted death to healing by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HealCastorOnTargetDead_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200373, skillname);

        /// <summary>
        /// You recovered %num0 HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HealCastorOnTargetDead_INTERVAL_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200374, num0, skillname);

        /// <summary>
        /// You hid yourself by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Hide_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200375, skillname);

        /// <summary>
        /// You %0d your enmity by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HostileUp_ME_TO_SELF(string value0d, string skillname) => new SP_SystemMessage(1200376, value0d, skillname);

        /// <summary>
        /// You made a magical counterattack by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MagicCounterATK_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200377, skillname);

        /// <summary>
        /// You inflicted %num0 damage on yourself by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MagicCounterATK_INTERVAL_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200378, num0, skillname);

        /// <summary>
        /// You received %num0 damage due to [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MoveBehindATK_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200379, num0, skillname);

        /// <summary>
        /// You recovered %num0 MP after using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPAttack_Instant_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200380, num0, skillname);

        /// <summary>
        /// You recovered MP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPHeal_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200381, skillname);

        /// <summary>
        /// You recovered %num0 MP due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPHeal_INTERVAL_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200382, num0, skillname);

        /// <summary>
        /// You recovered %num0 MP after using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPHeal_Instant_HEAL_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200383, num0, skillname);

        /// <summary>
        /// You boosted your recovery by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OneTimeBoostHealEffect_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200384, skillname);

        /// <summary>
        /// You boosted your skill by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OneTimeBoostSkillAttack_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200385, skillname);

        /// <summary>
        /// You boosted your critical hit skill by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OneTimeBoostSkillCritical_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200386, skillname);

        /// <summary>
        /// You boosted your skill by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OneTimeTypeBoostSkillLevel_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200387, skillname);

        /// <summary>
        /// You made the spirit use its skills by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_PetOrderUseUltraSkill_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200388, skillname);

        /// <summary>
        /// You have transformed into %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Polymorph_ME_TO_SELF(string value0, string skillname) => new SP_SystemMessage(1200389, value0, skillname);

        /// <summary>
        /// You received %num0 damage due to [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ProcATK_Instant_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200390, num0, skillname);

        /// <summary>
        /// You received %num0 damage due to [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ProcATK_Instant_Ratio_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200391, num0, skillname);

        /// <summary>
        /// You increased the flight time by %num0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_PROCFPHeal_Instant_HEAL_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200392, num0, skillname);

        /// <summary>
        /// You recovered %num0 HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_PROCHeal_Instant_HEAL_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200393, num0, skillname);

        /// <summary>
        /// You recovered %num0 MP after using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_PROCMPHeal_Instant_HEAL_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200394, num0, skillname);

        /// <summary>
        /// You protected yourself by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Protect_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200395, skillname);

        /// <summary>
        /// You protected yourself from %num0 damage by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Protect_INTERVAL_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200396, num0, skillname);

        /// <summary>
        /// You received the effect by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Provoker_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200397, skillname);

        /// <summary>
        /// You inflicted %num0 damage and the pull effect on yourself by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Pulled_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200398, num0, skillname);

        /// <summary>
        /// You teleported yourself by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_RandomMoveLoc_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200399, skillname);

        /// <summary>
        /// You ensured resurrection by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Rebirth_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200400, skillname);

        /// <summary>
        /// You gave yourself the reflection effect by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Reflector_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200401, skillname);

        /// <summary>
        /// You reflected %num0 damage by the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Reflector_INTERVAL_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200402, num0, skillname);

        /// <summary>
        /// You resurrected yourself by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Resurrect_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200403, skillname);

        /// <summary>
        /// You resurrected and telerported yourself by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ResurrectPositional_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200404, skillname);

        /// <summary>
        /// You received the see-through effect by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Search_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200405, skillname);

        /// <summary>
        /// You have transformed into %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ShapeChange_ME_TO_SELF(string value0, string skillname) => new SP_SystemMessage(1200406, value0, skillname);

        /// <summary>
        /// You gave yourself a defense shield by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Shield_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200407, skillname);

        /// <summary>
        /// You protected yourself from %num0 damage by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Shield_INTERVAL_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200408, num0, skillname);

        /// <summary>
        /// You received %num0 damage due to [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SignetBurst_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200409, num0, skillname);

        /// <summary>
        /// You received %num0 damage due to [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SkillATK_Instant_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200410, num0, skillname);

        /// <summary>
        /// You absorb %num0 HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SkillATKDrain_Instant_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200411, num0, skillname);

        /// <summary>
        /// You received continuous damage due to [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATK_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200412, skillname);

        /// <summary>
        /// You received %num0 damage due to [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATK_Instant_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200413, num0, skillname);

        /// <summary>
        /// You absorb %num0 HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATKDrain_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200414, num0, skillname);

        /// <summary>
        /// You absorb %num0 HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATKDrain_Instant_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1200415, num0, skillname);

        /// <summary>
        /// Your movement speed has been increased by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Sprint_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200416, skillname);

        /// <summary>
        /// Your %0 has been weakened by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_StatDown_ME_TO_SELF(string value0, string skillname) => new SP_SystemMessage(1200417, value0, skillname);

        /// <summary>
        /// Your %0 has been boosted by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_StatUp_ME_TO_SELF(string value0, string skillname) => new SP_SystemMessage(1200418, value0, skillname);

        /// <summary>
        /// Your %0 resistance effects are weakened after using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SubTypeBoostResist_ME_TO_SELF(string value0, string skillname) => new SP_SystemMessage(1200419, value0, skillname);

        /// <summary>
        /// You changed the duration of %0 skills by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SubTypeExtendDuration_ME_TO_SELF(string value0, string skillname) => new SP_SystemMessage(1200420, value0, skillname);

        /// <summary>
        /// You summoned %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Summon_ME_TO_SELF(string value0, string skillname) => new SP_SystemMessage(1200421, value0, skillname);

        /// <summary>
        /// You summoned %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonBindingGroupGate_ME_TO_SELF(string value0, string skillname) => new SP_SystemMessage(1200422, value0, skillname);

        /// <summary>
        /// You summoned %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonGroupGate_ME_TO_SELF(string value0, string skillname) => new SP_SystemMessage(1200423, value0, skillname);

        /// <summary>
        /// You summoned %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonHoming_ME_TO_SELF(string value0, string skillname) => new SP_SystemMessage(1200424, value0, skillname);

        /// <summary>
        /// You summoned %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonServant_ME_TO_SELF(string value0, string skillname) => new SP_SystemMessage(1200425, value0, skillname);

        /// <summary>
        /// You summoned %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonTotem_ME_TO_SELF(string value0, string skillname) => new SP_SystemMessage(1200426, value0, skillname);

        /// <summary>
        /// You summoned %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonTrap_ME_TO_SELF(string value0, string skillname) => new SP_SystemMessage(1200427, value0, skillname);

        /// <summary>
        /// You exchanged your MP with your HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SwitchHPMP_Instant_ME_TO_SELF(string skillname) => new SP_SystemMessage(1200428, skillname);

        /// <summary>
        /// %0 was changed using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_WeaponStatUp_ME_TO_SELF(string value0, string skillname) => new SP_SystemMessage(1200429, value0, skillname);

        /// <summary>
        /// You blinded [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Blind_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200430, skilltarget, skillname);

        /// <summary>
        /// You confused [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Confuse_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200431, skilltarget, skillname);

        /// <summary>
        /// You diseased [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Disease_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200432, skilltarget, skillname);

        /// <summary>
        /// You made [%SkillTarget] afraid by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Fear_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200433, skilltarget, skillname);

        /// <summary>
        /// You paralyzed [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Paralyze_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200434, skilltarget, skillname);

        /// <summary>
        /// You immobilized [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Root_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200435, skilltarget, skillname);

        /// <summary>
        /// You silenced [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Silence_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200436, skilltarget, skillname);

        /// <summary>
        /// You put [%SkillTarget] to sleep by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Sleep_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200437, skilltarget, skillname);

        /// <summary>
        /// You span [%SkillTarget] around by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Spin_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200438, skilltarget, skillname);

        /// <summary>
        /// You knocked [%SkillTarget] back by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stagger_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200439, skilltarget, skillname);

        /// <summary>
        /// You knocked [%SkillTarget] over by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stumble_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200440, skilltarget, skillname);

        /// <summary>
        /// You stunned [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stun_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200441, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] is no longer blind.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Blind_END_ME_TO_B(string skilltarget) => new SP_SystemMessage(1200442, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer confused.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Confuse_END_ME_TO_B(string skilltarget) => new SP_SystemMessage(1200443, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer diseased.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Disease_END_ME_TO_B(string skilltarget) => new SP_SystemMessage(1200444, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer afraid.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Fear_END_ME_TO_B(string skilltarget) => new SP_SystemMessage(1200445, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer paralyzed.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Paralyze_END_ME_TO_B(string skilltarget) => new SP_SystemMessage(1200446, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer immobilized.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Root_END_ME_TO_B(string skilltarget) => new SP_SystemMessage(1200447, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer silenced.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Silence_END_ME_TO_B(string skilltarget) => new SP_SystemMessage(1200448, skilltarget);

        /// <summary>
        /// [%SkillTarget] woke up.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Sleep_END_ME_TO_B(string skilltarget) => new SP_SystemMessage(1200449, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer spinning.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Spin_END_ME_TO_B(string skilltarget) => new SP_SystemMessage(1200450, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer staggering.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stagger_END_ME_TO_B(string skilltarget) => new SP_SystemMessage(1200451, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer shocked.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stumble_END_ME_TO_B(string skilltarget) => new SP_SystemMessage(1200452, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer stunned.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stun_END_ME_TO_B(string skilltarget) => new SP_SystemMessage(1200453, skilltarget);

        /// <summary>
        /// [%SkillTarget] was resurrected as you used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostDropRate_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200454, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget]'s visual range has decreased because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OutofSight_ME_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200455, skilltarget, skillcaster, skillname);

        /// <summary>
        /// You exchanged [%SkillTarget]'s enmity with the spirit's by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SwitchHostile_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200456, skilltarget, skillname);

        /// <summary>
        /// You used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ReturnHome_ME_TO_B(string skillname) => new SP_SystemMessage(1200457, skillname);

        /// <summary>
        /// You start using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Aura_ME_TO_B(string skillname) => new SP_SystemMessage(1200458, skillname);

        /// <summary>
        /// You stop using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Aura_END_ME_TO_B(string skillname) => new SP_SystemMessage(1200459, skillname);

        /// <summary>
        /// You used [%SkillName] and [%SkillTarget] became bound.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Bind_ME_TO_B(string skillname, string skilltarget) => new SP_SystemMessage(1200460, skillname, skilltarget);

        /// <summary>
        /// You caused [%SkillTarget] to bleed by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Bleed_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200461, skilltarget, skillname);

        /// <summary>
        /// You cursed [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Curse_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200462, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] is unable to fly because you used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_NoFly_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200463, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] became snared in mid-air because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OpenAerial_ME_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200464, skilltarget, skillcaster, skillname);

        /// <summary>
        /// You petrified [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Petrification_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200465, skilltarget, skillname);

        /// <summary>
        /// You poisoned [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Poison_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200466, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget]'s attack speed has decreased because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Slow_ME_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200467, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget]'s movement speed decreased as you used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Snare_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200468, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] is no longer bound
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Bind_END_ME_TO_B(string skilltarget) => new SP_SystemMessage(1200469, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer bleeding.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Bleed_END_ME_TO_B(string skilltarget) => new SP_SystemMessage(1200470, skilltarget);

        /// <summary>
        /// [%SkillTarget] recovered from the cursed state.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Curse_END_ME_TO_B(string skilltarget) => new SP_SystemMessage(1200471, skilltarget);

        /// <summary>
        /// [%SkillTarget] is able to fly again.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_NoFly_END_ME_TO_B(string skilltarget) => new SP_SystemMessage(1200472, skilltarget);

        /// <summary>
        /// [%SkillTarget] is released from the Aerial Snare.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OpenAerial_END_ME_TO_B(string skilltarget) => new SP_SystemMessage(1200473, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer petrified.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Petrification_END_ME_TO_B(string skilltarget) => new SP_SystemMessage(1200474, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer poisoned.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Poison_END_ME_TO_B(string skilltarget) => new SP_SystemMessage(1200475, skilltarget);

        /// <summary>
        /// [%SkillTarget]'s attack speed is restored to normal.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Slow_END_ME_TO_B(string skilltarget) => new SP_SystemMessage(1200476, skilltarget);

        /// <summary>
        /// [%SkillTarget]'s movement speed is restored to normal.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Snare_END_ME_TO_B(string skilltarget) => new SP_SystemMessage(1200477, skilltarget);

        /// <summary>
        /// [%SkillCaster] has boosted [%SkillTarget]'s block by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysBlock_ME_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1200478, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] has boosted [%SkillTarget]'s evasion by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysDodge_ME_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1200479, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] has boosted [%SkillTarget]'s parry by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysHit_ME_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1200480, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%Skillcaster] removed [%SkillTarget]'s elemental defense by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysNoResist_ME_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1200481, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] has boosted [%SkillTarget]'s parry by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysParry_ME_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1200482, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] is in the elemental maximum defense state because
        /// [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysResist_ME_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200483, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has boosted [%SkillTarget]'s recovery skill by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostHealEffect_ME_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1200484, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget]'s casting time increased as you used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostSkillCastingTime_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200485, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget]'s movement speed decreased as you used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostSkillCost_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200486, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget]'s movement speed decreased as you used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostSkillToggleCost_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200487, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] has boosted [%SkillTarget]'s spell skill by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostSpellAttackEffect_ME_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1200488, skillcaster, skilltarget, skillname);

        /// <summary>
        /// You inflicted %num0 damage on [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BackDashATK_ME_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200489, num0, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] %0d [%SkillTarget]'s enmity %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostHate_ME_TO_B(string skillcaster, string value0d, string skilltarget, string value0, string skillname) => new SP_SystemMessage(1200490, skillcaster, value0d, skilltarget, value0, skillname);

        /// <summary>
        /// You inflicted %num0 damage and the rune carve effect on [%SkillTarget] by
        /// using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_CarveSignet_ME_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200491, num0, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] is recovering HP as you used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_CaseHeal_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200492, skilltarget, skillname);

        /// <summary>
        /// You restored %num0 of [%SkillTarget]'s HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_CaseHeal_INTERVAL_ME_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200493, num0, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] %0d [%SkillTarget]'s enmity %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ChangeHateOnAttacked_ME_TO_B(string skillcaster, string value0d, string skilltarget, string value0, string skillname) => new SP_SystemMessage(1200494, skillcaster, value0d, skilltarget, value0, skillname);

        /// <summary>
        /// You released [%SkillTarget] from the Aerial Snare by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_CloseAerial_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200495, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] received the transformation recovery effect as you used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ConvertHeal_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200496, skilltarget, skillname);

        /// <summary>
        /// You restored %num0 of [%SkillTarget]'s HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ConvertHeal_INTERVAL_ME_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200497, num0, skilltarget, skillname);

        /// <summary>
        /// You inflicted %num0 damage on [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DashATK_ME_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200498, num0, skilltarget, skillname);

        /// <summary>
        /// You inflicted %num0 damage on [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DeathBlow_ME_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200499, num0, skilltarget, skillname);

        /// <summary>
        /// You changed [%SkillTarget]'s recovery amount by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DeboostHealAmount_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200500, skilltarget, skillname);

        /// <summary>
        /// You transformed [%SkillTarget] into %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Deform_ME_TO_B(string skilltarget, string value0, string skillname) => new SP_SystemMessage(1200501, skilltarget, value0, skillname);

        /// <summary>
        /// In a moment, [%SkillTarget]'s flight time will decrease because you used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedFPATK_Instant_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200502, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget]'s flight time decreased by %num0 due to the effect of
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedFPATK_Instant_INTERVAL_ME_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1200503, skilltarget, num0, skillname);

        /// <summary>
        /// [%SkillTarget] received the Delayed Blast effect as you used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedSpellATK_Instant_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200504, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget]'s flight time decreased by %num0 due to the effect of
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedSpellATK_Instant_INTERVAL_ME_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1200505, skilltarget, num0, skillname);

        /// <summary>
        /// You dispelled the magic effect from [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Dispel_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200506, skilltarget, skillname);

        /// <summary>
        /// You dispelled magical buffs from [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelBuff_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200507, skilltarget, skillname);

        /// <summary>
        /// You inflicted %num0 damage on [%SkillTarget] and dispelled some of its
        /// magical buffs by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelBuffCounterATK_ME_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200508, num0, skilltarget, skillname);

        /// <summary>
        /// You dispelled magical debuffs from [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelDeBuff_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200509, skilltarget, skillname);

        /// <summary>
        /// You removed abnormal mental conditions from [%SkillTarget] by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelDeBuffMental_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200510, skilltarget, skillname);

        /// <summary>
        /// You removed abnormal physical conditions from [%SkillTarget] by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelDeBuffPhysical_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200511, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] is in the DP recovery state because you used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DPTransfer_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200512, skilltarget, skillname);

        /// <summary>
        /// You expanded [%SkillTarget]'s mantra range by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ExtendAuraRange_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200513, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] received the forced crash effect as you used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Fall_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200514, skilltarget, skillname);

        /// <summary>
        /// In a moment, [%SkillTarget]'s flight time will decrease because you used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPATK_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200515, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget]'s flight time decreased by %num0 due to the effect of
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPATK_INTERVAL_ME_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1200516, skilltarget, num0, skillname);

        /// <summary>
        /// [%SkillTarget]'s flight time has decreased by %num0 because you used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPATK_Instant_ME_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1200517, skilltarget, num0, skillname);

        /// <summary>
        /// You restored [%SkillTarget]'s flight time by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPHeal_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200518, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget]'s flight time increased by %num0 due to the effect of
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPHeal_INTERVAL_ME_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1200519, skilltarget, num0, skillname);

        /// <summary>
        /// [%SkillTarget]'s flight time has increased by %num0 because you used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPHeal_Instant_HEAL_ME_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1200520, skilltarget, num0, skillname);

        /// <summary>
        /// [%SkillCaster] has caused [%SkillTarget] to recover HP over time by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Heal_ME_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1200521, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] recovered its HP by %num0 due to the effect of
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Heal_INTERVAL_ME_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1200522, skilltarget, num0, skillname);

        /// <summary>
        /// You restored %num0 of [%SkillTarget]'s HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Heal_Instant_HEAL_ME_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200523, num0, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] converted [%SkillTarget]'s damage to healing by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HealCastorOnAttacked_ME_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1200524, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] has recovered %num0 HP due to [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HealCastorOnAttacked_INTERVAL_ME_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1200525, skilltarget, num0, skillname);

        /// <summary>
        /// [%SkillTarget] converted death to healing by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HealCastorOnTargetDead_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200526, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] has recovered %num0 HP due to [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HealCastorOnTargetDead_INTERVAL_ME_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1200527, skilltarget, num0, skillname);

        /// <summary>
        /// You hid [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Hide_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200528, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] %0d [%SkillTarget]'s enmity %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HostileUp_ME_TO_B(string skillcaster, string value0d, string skilltarget, string value0, string skillname) => new SP_SystemMessage(1200529, skillcaster, value0d, skilltarget, value0, skillname);

        /// <summary>
        /// You granted [%SkillTarget] a magical counterattack by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MagicCounterATK_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200530, skilltarget, skillname);

        /// <summary>
        /// You inflicted %num0 damage on [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MagicCounterATK_INTERVAL_ME_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200531, num0, skilltarget, skillname);

        /// <summary>
        /// You inflicted %num0 damage on [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MoveBehindATK_ME_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200532, num0, skilltarget, skillname);

        /// <summary>
        /// You reduced [%SkillTarget]'s MP by %num0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPAttack_Instant_ME_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1200533, skilltarget, num0, skillname);

        /// <summary>
        /// [%SkillCaster] has boosted [%SkillTarget]'s MP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPHeal_ME_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1200534, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] recovered %num0 MP due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPHeal_INTERVAL_ME_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1200535, skilltarget, num0, skillname);

        /// <summary>
        /// [%SkillTarget] recovered %num0 MP because you used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPHeal_Instant_HEAL_ME_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1200536, skilltarget, num0, skillname);

        /// <summary>
        /// [%SkillCaster] has boosted [%SkillTarget]'s recovery skill by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OneTimeBoostHealEffect_ME_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1200537, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] received the boost skill effect as you used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OneTimeBoostSkillAttack_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200538, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] received the critical hit effect as you used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OneTimeBoostSkillCritical_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200539, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] received the boost skill effect as you used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OneTimeTypeBoostSkillLevel_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200540, skilltarget, skillname);

        /// <summary>
        /// Your spirit uses its skills on [%SkillTarget] as you used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_PetOrderUseUltraSkill_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200541, skilltarget, skillname);

        /// <summary>
        /// You transformed [%SkillTarget] into %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Polymorph_ME_TO_B(string skilltarget, string value0, string skillname) => new SP_SystemMessage(1200542, skilltarget, value0, skillname);

        /// <summary>
        /// You inflicted %num0 damage on [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ProcATK_Instant_ME_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200543, num0, skilltarget, skillname);

        /// <summary>
        /// You inflicted %num0 damage on [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ProcATK_Instant_Ratio_ME_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200544, num0, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget]'s flight time has increased by %num0 because you used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_PROCFPHeal_Instant_HEAL_ME_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1200545, skilltarget, num0, skillname);

        /// <summary>
        /// You restored %num0 of [%SkillTarget]'s HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_PROCHeal_Instant_HEAL_ME_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200546, num0, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] recovered MP by %num0 due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_PROCMPHeal_Instant_HEAL_ME_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1200547, skilltarget, num0, skillname);

        /// <summary>
        /// You protected [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Protect_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200548, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] blocked %num0 damage due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Protect_INTERVAL_ME_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1200549, skilltarget, num0, skillname);

        /// <summary>
        /// You affected [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Provoker_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200550, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] received %num0 damage and the pull effect as you used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Pulled_ME_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1200551, skilltarget, num0, skillname);

        /// <summary>
        /// [%SkillTarget] teleported as you used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_RandomMoveLoc_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200552, skilltarget, skillname);

        /// <summary>
        /// You placed [%SkillTarget] in the reserved resurrection state as by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Rebirth_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200553, skilltarget, skillname);

        /// <summary>
        /// You gave [%SkillTarget] the reflection effect by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Reflector_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200554, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] reflected %num0 damage due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Reflector_INTERVAL_ME_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1200555, skilltarget, num0, skillname);

        /// <summary>
        /// [%SkillTarget] has resurrected as you used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Resurrect_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200556, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] is in the resurrection state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ResurrectPositional_ME_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200557, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the see-through state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Search_ME_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200558, skilltarget, skillcaster, skillname);

        /// <summary>
        /// You transformed [%SkillTarget] into %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ShapeChange_ME_TO_B(string skilltarget, string value0, string skillname) => new SP_SystemMessage(1200559, skilltarget, value0, skillname);

        /// <summary>
        /// [%SkillTarget] received the defense shield effect as you used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Shield_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200560, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] blocked %num0 damage due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Shield_INTERVAL_ME_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1200561, skilltarget, num0, skillname);

        /// <summary>
        /// You inflicted %num0 damage on [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SignetBurst_ME_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200562, num0, skilltarget, skillname);

        /// <summary>
        /// You inflicted %num0 damage on [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SkillATK_Instant_ME_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200563, num0, skilltarget, skillname);

        /// <summary>
        /// You inflicted %num0 damage on [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SkillATKDrain_Instant_ME_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200564, num0, skilltarget, skillname);

        /// <summary>
        /// You inflicted continuous damage on [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATK_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200565, skilltarget, skillname);

        /// <summary>
        /// You inflicted %num0 damage on [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATK_Instant_ME_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200566, num0, skilltarget, skillname);

        /// <summary>
        /// You start to absorb [%SkillTarget]'s HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATKDrain_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200567, skilltarget, skillname);

        /// <summary>
        /// You inflicted %num0 damage on [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATKDrain_Instant_ME_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200568, num0, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] is in the movement speed increase state because
        /// [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Sprint_ME_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200569, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has weakened [%SkillTarget]'s %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_StatDown_ME_TO_B(string skillcaster, string skilltarget, string value0, string skillname) => new SP_SystemMessage(1200570, skillcaster, skilltarget, value0, skillname);

        /// <summary>
        /// [%SkillCaster] has boosted [%SkillTarget]'s Physical Def by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_StatUp_ME_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1200571, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget]'s %0 resistance effects were weakened as you used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SubTypeBoostResist_ME_TO_B(string skilltarget, string value0, string skillname) => new SP_SystemMessage(1200572, skilltarget, value0, skillname);

        /// <summary>
        /// You changed [%SkillTarget]'s %0 skill duration by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SubTypeExtendDuration_ME_TO_B(string skilltarget, string value0, string skillname) => new SP_SystemMessage(1200573, skilltarget, value0, skillname);

        /// <summary>
        /// You summoned %0 to [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Summon_ME_TO_B(string value0, string skilltarget, string skillname) => new SP_SystemMessage(1200574, value0, skilltarget, skillname);

        /// <summary>
        /// You summoned %0 to [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonBindingGroupGate_ME_TO_B(string value0, string skilltarget, string skillname) => new SP_SystemMessage(1200575, value0, skilltarget, skillname);

        /// <summary>
        /// You summoned %0 to [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonGroupGate_ME_TO_B(string value0, string skilltarget, string skillname) => new SP_SystemMessage(1200576, value0, skilltarget, skillname);

        /// <summary>
        /// You summoned %0 by using [%SkillName] to let it attack [%SkillTarget].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonHoming_ME_TO_B(string value0, string skillname, string skilltarget) => new SP_SystemMessage(1200577, value0, skillname, skilltarget);

        /// <summary>
        /// You summoned %0 by using [%SkillName] to let it attack [%SkillTarget].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonServant_ME_TO_B(string value0, string skillname, string skilltarget) => new SP_SystemMessage(1200578, value0, skillname, skilltarget);

        /// <summary>
        /// You summoned %0 to [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonTotem_ME_TO_B(string value0, string skilltarget, string skillname) => new SP_SystemMessage(1200579, value0, skilltarget, skillname);

        /// <summary>
        /// You summoned %0 to [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonTrap_ME_TO_B(string value0, string skilltarget, string skillname) => new SP_SystemMessage(1200580, value0, skilltarget, skillname);

        /// <summary>
        /// You caused [%SkillTarget] to exchange MP with HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SwitchHPMP_Instant_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1200581, skilltarget, skillname);

        /// <summary>
        /// You changed [%SkillTarget]'s %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_WeaponStatUp_ME_TO_B(string skilltarget, string value0, string skillname) => new SP_SystemMessage(1200582, skilltarget, value0, skillname);

        /// <summary>
        /// [%SkillCaster] has blinded you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Blind_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200583, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has confused you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Confuse_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200584, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has diseased you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Disease_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200585, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has made you afraid by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Fear_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200586, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has diseased you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Paralyze_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200587, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has immobilized you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Root_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200588, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has silenced you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Silence_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200589, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has put you to sleep by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Sleep_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200590, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has spun you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Spin_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200591, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has knocked you back by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stagger_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200592, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has knocked you down by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stumble_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200593, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has stunned you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stun_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200594, skillcaster, skillname);

        /// <summary>
        /// Your loot rate has increased because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostDropRate_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200607, skillcaster, skillname);

        /// <summary>
        /// Your visual range has decreased because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OutofSight_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200608, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] caused you to exchange your enmity with the spirit's by
        /// using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SwitchHostile_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200609, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] used [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ReturnHome_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200610, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] started using [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Aura_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200611, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] stops using [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Aura_END_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200612, skillcaster, skillname);

        /// <summary>
        /// You became bound because [%SkillCaster] used [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Bind_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200613, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] caused you to bleed by using [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Bleed_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200614, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has cursed you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Curse_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200615, skillcaster, skillname);

        /// <summary>
        /// You are unable to fly because [%SkillCaster] used [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_NoFly_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200616, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has snared you in mid-air by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OpenAerial_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200617, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has petrified you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Petrification_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200618, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has poisoned you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Poison_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200619, skillcaster, skillname);

        /// <summary>
        /// Your attack speed has decreased because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Slow_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200620, skillcaster, skillname);

        /// <summary>
        /// Your movement speed has decreased because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Snare_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200621, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has boosted your block by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysBlock_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200631, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has boosted your evasion by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysDodge_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200632, skillcaster, skillname);

        /// <summary>
        /// You received the boost accuracy effect because [%SkillCaster] used
        /// [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysHit_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200633, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has removed your elemental defense by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysNoResist_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200634, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has boosted your parry by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysParry_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200635, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has maximized your elemental defense by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysResist_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200636, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has boosted your recovery skill by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostHealEffect_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200637, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has changed your casting speed by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostSkillCastingTime_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200638, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has changed your MP consumption by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostSkillCost_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200639, skillcaster, skillname);

        /// <summary>
        /// Your mantra skill MP consumption has changed because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostSkillToggleCost_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200640, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has boosted your spell skill by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostSpellAttackEffect_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200641, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has inflicted %num0 damage on you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BackDashATK_A_TO_ME(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200642, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] inflicted enmity %0 on you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostHate_A_TO_ME(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200643, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] inflicted %num0 damage and the rune carve effect on you by
        /// using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_CarveSignet_A_TO_ME(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200644, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] has boosted [%SkillTarget]'s HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_CaseHeal_A_TO_ME(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1200645, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] recovered %num0 HP because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_CaseHeal_INTERVAL_A_TO_ME(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200646, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] inflicted enmity %0 on you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ChangeHateOnAttacked_A_TO_ME(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200647, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] released you from the aerial snare by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_CloseAerial_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200648, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] restored you from the transformation by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ConvertHeal_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200649, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] recovered %num0 HP because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ConvertHeal_INTERVAL_A_TO_ME(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200650, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] has inflicted %num0 damage on you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DashATK_A_TO_ME(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200651, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] has inflicted %num0 damage on you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DeathBlow_A_TO_ME(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200652, skillcaster, num0, skillname);

        /// <summary>
        /// Your recovery amount has changed because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DeboostHealAmount_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200653, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] transformed you into a(n) %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Deform_A_TO_ME(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200654, skillcaster, value0, skillname);

        /// <summary>
        /// In a moment, [%SkillCaster] will decrease your flight time because they
        /// used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedFPATK_Instant_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200655, skillcaster, skillname);

        /// <summary>
        /// Your flight time has increased by %num0 because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedFPATK_Instant_INTERVAL_A_TO_ME(int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200656, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has inflicted a Delayed Blast on you by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedSpellATK_Instant_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200657, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster]'s flight time has decreased by %num0 because he used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedSpellATK_Instant_INTERVAL_A_TO_ME(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200658, skillcaster, num0, skillname);

        /// <summary>
        /// Your magic effect was dispelled because [%SkillCaster] used [%SkillName]
        /// on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Dispel_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200659, skillcaster, skillname);

        /// <summary>
        /// Your magical buffs were dispelled because [%SkillCaster] used
        /// [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelBuff_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200660, skillcaster, skillname);

        /// <summary>
        /// You suffered %num0 damage and lost some of your magical buffs because
        /// [%SkillCaster] used [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelBuffCounterATK_A_TO_ME(int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200661, num0, skillcaster, skillname);

        /// <summary>
        /// Your magical debuffs were dispelled because [%SkillCaster] used
        /// [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelDeBuff_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200662, skillcaster, skillname);

        /// <summary>
        /// Your abnormal mental conditions were removed because [%SkillCaster] used
        /// [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelDeBuffMental_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200663, skillcaster, skillname);

        /// <summary>
        /// Your abnormal physical conditions were removed because [%SkillCaster]
        /// used [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelDeBuffPhysical_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200664, skillcaster, skillname);

        /// <summary>
        /// You received %num0 DP because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DPTransfer_A_TO_ME(int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200665, num0, skillcaster, skillname);

        /// <summary>
        /// Your aura range has expanded because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ExtendAuraRange_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200666, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] forced you to crash by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Fall_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200667, skillcaster, skillname);

        /// <summary>
        /// In a moment, [%SkillCaster] will decrease your flight time because they
        /// used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPATK_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200668, skillcaster, skillname);

        /// <summary>
        /// Your flight time decreased by %num0 due to the effect of [%SkillName]
        /// used by [%SkillCaster].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPATK_INTERVAL_A_TO_ME(int num0, string skillname, string skillcaster) => new SP_SystemMessage(1200669, num0, skillname, skillcaster);

        /// <summary>
        /// Your flight time decreased by %num0 due to the effect of [%SkillName]
        /// used by [%SkillCaster].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPATK_Instant_A_TO_ME(int num0, string skillname, string skillcaster) => new SP_SystemMessage(1200670, num0, skillname, skillcaster);

        /// <summary>
        /// [%SkillCaster] restored your flight time by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPHeal_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200671, skillcaster, skillname);

        /// <summary>
        /// Your flight time has increased by %num0 because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPHeal_INTERVAL_A_TO_ME(int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200672, num0, skillcaster, skillname);

        /// <summary>
        /// Your flight time has increased by %num0 because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPHeal_Instant_HEAL_A_TO_ME(int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200673, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] is continuously restoring your HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Heal_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200674, skillcaster, skillname);

        /// <summary>
        /// You recovered %num0 HP because [%SkillCaster] used [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Heal_INTERVAL_A_TO_ME(int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200675, num0, skillcaster, skillname);

        /// <summary>
        /// You recovered %num0 HP because [%SkillCaster] used [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Heal_Instant_HEAL_A_TO_ME(int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200676, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has converted damage dealt to you to healing by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HealCastorOnAttacked_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200677, skillcaster, skillname);

        /// <summary>
        /// You recovered %num0 HP because [%SkillCaster] used [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HealCastorOnAttacked_INTERVAL_A_TO_ME(int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200678, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has converted death dealt to you to healing by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HealCastorOnTargetDead_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200679, skillcaster, skillname);

        /// <summary>
        /// You recovered %num0 HP because [%SkillCaster] used [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HealCastorOnTargetDead_INTERVAL_A_TO_ME(int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200680, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has hidden you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Hide_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200681, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] inflicted enmity %0 on you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HostileUp_A_TO_ME(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200682, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] has given you a magical counterattack by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MagicCounterATK_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200683, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has inflicted %num0 damage on you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MagicCounterATK_INTERVAL_A_TO_ME(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200684, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] has inflicted %num0 damage on you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MoveBehindATK_A_TO_ME(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200685, skillcaster, num0, skillname);

        /// <summary>
        /// Your MP has decreased by %num0 because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPAttack_Instant_A_TO_ME(int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200686, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has restored your MP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPHeal_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200687, skillcaster, skillname);

        /// <summary>
        /// You recovered %num0 MP because [%SkillCaster] used [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPHeal_INTERVAL_A_TO_ME(int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200688, num0, skillcaster, skillname);

        /// <summary>
        /// You recovered %num0 HP because [%SkillCaster] used [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPHeal_Instant_HEAL_A_TO_ME(int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200689, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has boosted your recovery skill by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OneTimeBoostHealEffect_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200690, skillcaster, skillname);

        /// <summary>
        /// You received the boost skill effect because [%SkillCaster] used
        /// [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OneTimeBoostSkillAttack_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200691, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has boosted your parry by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OneTimeBoostSkillCritical_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200692, skillcaster, skillname);

        /// <summary>
        /// You received the boost skill effect because [%SkillCaster] used
        /// [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OneTimeTypeBoostSkillLevel_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200693, skillcaster, skillname);

        /// <summary>
        /// The spirit uses its skills because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_PetOrderUseUltraSkill_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200694, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has transformed you into a(n) %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Polymorph_A_TO_ME(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200695, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] has inflicted %num0 damage on you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ProcATK_Instant_A_TO_ME(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200696, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] has inflicted %num0 damage on you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ProcATK_Instant_Ratio_A_TO_ME(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200697, skillcaster, num0, skillname);

        /// <summary>
        /// Your flight time has increased by %num0 because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_PROCFPHeal_Instant_HEAL_A_TO_ME(int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200698, num0, skillcaster, skillname);

        /// <summary>
        /// You recovered %num0 HP because [%SkillCaster] used [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_PROCHeal_Instant_HEAL_A_TO_ME(int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200699, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] recovered %num0 MP due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_PROCMPHeal_Instant_HEAL_A_TO_ME(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200700, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] has protected you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Protect_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200701, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] blocked %num0 damage through the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Protect_INTERVAL_A_TO_ME(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200702, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster]'s [%SkillName] affected you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Provoker_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200703, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has inflicted %num0 damage and pulled you by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Pulled_A_TO_ME(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200704, skillcaster, num0, skillname);

        /// <summary>
        /// You teleported because [%SkillCaster] used [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_RandomMoveLoc_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200705, skillcaster, skillname);

        /// <summary>
        /// You entered the reserved resurrection state because [%SkillCaster] used
        /// [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Rebirth_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200706, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has cast a reflector on you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Reflector_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200707, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] reflected %num0 damage through to the effect of
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Reflector_INTERVAL_A_TO_ME(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200708, skillcaster, num0, skillname);

        /// <summary>
        /// You resurrected as [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Resurrect_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200709, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has decreased your movement speed by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ResurrectPositional_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200710, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has put a see-through effect on you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Search_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200711, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has transformed you into a(n) %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ShapeChange_A_TO_ME(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200712, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] has put a defense shield on you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Shield_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200713, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] blocked %num0 damage through the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Shield_INTERVAL_A_TO_ME(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200714, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] has inflicted %num0 damage on you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SignetBurst_A_TO_ME(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200715, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] has inflicted %num0 damage on you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SkillATK_Instant_A_TO_ME(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200716, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] has inflicted %num0 damage on you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SkillATKDrain_Instant_A_TO_ME(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200717, skillcaster, num0, skillname);

        /// <summary>
        /// You received continuous damage because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATK_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200718, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has inflicted %num0 damage on you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATK_Instant_A_TO_ME(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200719, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] has begun draining your HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATKDrain_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200720, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has inflicted %num0 damage on you by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATKDrain_Instant_A_TO_ME(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200721, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] has increased your movement speed by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Sprint_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200722, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has weakened [%SkillTarget]'s %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_StatDown_A_TO_ME(string skillcaster, string skilltarget, string value0, string skillname) => new SP_SystemMessage(1200723, skillcaster, skilltarget, value0, skillname);

        /// <summary>
        /// [%SkillCaster] has boosted your %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_StatUp_A_TO_ME(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200724, skillcaster, value0, skillname);

        /// <summary>
        /// Your %0 resistance effect was weakened because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SubTypeBoostResist_A_TO_ME(string value0, string skillcaster, string skillname) => new SP_SystemMessage(1200725, value0, skillcaster, skillname);

        /// <summary>
        /// Your %0 skill duration has changed because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SubTypeExtendDuration_A_TO_ME(string value0, string skillcaster, string skillname) => new SP_SystemMessage(1200726, value0, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has caused you to summon %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Summon_A_TO_ME(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200727, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] has caused you to summon %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonBindingGroupGate_A_TO_ME(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200728, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] has caused you to summon %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonGroupGate_A_TO_ME(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200729, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] has caused you to summon %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonHoming_A_TO_ME(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200730, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] has caused you to summon %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonServant_A_TO_ME(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200731, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] has caused you to summon %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonTotem_A_TO_ME(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200732, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] has caused you to summon %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonTrap_A_TO_ME(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200733, skillcaster, value0, skillname);

        /// <summary>
        /// You exchanged HP with MP because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SwitchHPMP_Instant_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1200734, skillcaster, skillname);

        /// <summary>
        /// Your %0 has changed because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_WeaponStatUp_A_TO_ME(string value0, string skillcaster, string skillname) => new SP_SystemMessage(1200735, value0, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] became blinded because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Blind_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200736, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] became confused because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Confuse_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200737, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] became diseased because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Disease_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200738, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] was put in the fear state because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Fear_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200739, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] became paralyzed because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Paralyze_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200740, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] became immobilized because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Root_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200741, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] became silenced because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Silence_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200742, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] fell asleep because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Sleep_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200743, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] is spinning because it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Spin_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200744, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] was knocked back from shock because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stagger_A_TO_SELF(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200745, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] fell down from shock because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stumble_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200746, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] became stunned because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stun_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200747, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is no longer blind.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Blind_END_A_TO_SELF(string skilltarget) => new SP_SystemMessage(1200748, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer confused.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Confuse_END_A_TO_SELF(string skilltarget) => new SP_SystemMessage(1200749, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer diseased.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Disease_END_A_TO_SELF(string skilltarget) => new SP_SystemMessage(1200750, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer afraid.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Fear_END_A_TO_SELF(string skilltarget) => new SP_SystemMessage(1200751, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer paralyzed.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Paralyze_END_A_TO_SELF(string skilltarget) => new SP_SystemMessage(1200752, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer immobilized.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Root_END_A_TO_SELF(string skilltarget) => new SP_SystemMessage(1200753, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer silenced.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Silence_END_A_TO_SELF(string skilltarget) => new SP_SystemMessage(1200754, skilltarget);

        /// <summary>
        /// [%SkillTarget] woke up.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Sleep_END_A_TO_SELF(string skilltarget) => new SP_SystemMessage(1200755, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer spinning.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Spin_END_A_TO_SELF(string skilltarget) => new SP_SystemMessage(1200756, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer staggering.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stagger_END_A_TO_SELF(string skilltarget) => new SP_SystemMessage(1200757, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer shocked.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stumble_END_A_TO_SELF(string skilltarget) => new SP_SystemMessage(1200758, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer stunned.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stun_END_A_TO_SELF(string skilltarget) => new SP_SystemMessage(1200759, skilltarget);

        /// <summary>
        /// [%SkillCaster]'s loot rate has increased because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostDropRate_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200760, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster]'s visual range has reduced because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OutofSight_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200761, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] exchanged its enmity with the spirit's by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SwitchHostile_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200762, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] used [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ReturnHome_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200763, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] started using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Aura_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200764, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] stops using [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Aura_END_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200765, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] used [%SkillName] and became bound.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Bind_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200766, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] is bleeding because it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Bleed_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200767, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] is cursed because it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Curse_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200768, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] is unable to fly because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_NoFly_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200769, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] became snared in mid-air because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OpenAerial_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200770, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] became petrified because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Petrification_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200771, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] became poisoned because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Poison_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200772, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster]'s attack speed has decreased because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Slow_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200773, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster]'s movement speed has decreased because he used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Snare_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200774, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is no longer bound
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Bind_END_A_TO_SELF(string skilltarget) => new SP_SystemMessage(1200775, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer bleeding.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Bleed_END_A_TO_SELF(string skilltarget) => new SP_SystemMessage(1200776, skilltarget);

        /// <summary>
        /// [%SkillTarget] is released from the cursed state.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Curse_END_A_TO_SELF(string skilltarget) => new SP_SystemMessage(1200777, skilltarget);

        /// <summary>
        /// [%SkillTarget] is able to fly again.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_NoFly_END_A_TO_SELF(string skilltarget) => new SP_SystemMessage(1200778, skilltarget);

        /// <summary>
        /// [%SkillTarget] is released from the Aerial Snare.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OpenAerial_END_A_TO_SELF(string skilltarget) => new SP_SystemMessage(1200779, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer petrified.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Petrification_END_A_TO_SELF(string skilltarget) => new SP_SystemMessage(1200780, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer poisoned.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Poison_END_A_TO_SELF(string skilltarget) => new SP_SystemMessage(1200781, skilltarget);

        /// <summary>
        /// [%SkillTarget] restored its attack speed.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Slow_END_A_TO_SELF(string skilltarget) => new SP_SystemMessage(1200782, skilltarget);

        /// <summary>
        /// [%SkillTarget] restored its movement speed.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Snare_END_A_TO_SELF(string skilltarget) => new SP_SystemMessage(1200783, skilltarget);

        /// <summary>
        /// [%SkillTarget] is in the boost block state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysBlock_A_TO_SELF(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200784, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] is in the boost evasion state as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysDodge_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200785, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] is in the boost accuracy state as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysHit_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200786, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the no elemental defense state because
        /// [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysNoResist_A_TO_SELF(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200787, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] is in the boost parry state as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysParry_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200788, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the elemental maximum defense state because
        /// [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysResist_A_TO_SELF(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200789, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] is in the boost recovery skill state because he used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostHealEffect_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200790, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster]'s casting speed has changed because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostSkillCastingTime_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200791, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster]'s MP consumption has changed because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostSkillCost_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200792, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster]'s mantra skill MP consumption has decreased because he
        /// used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostSkillToggleCost_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200793, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] is in the boost recovery skill state because he used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostSpellAttackEffect_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200794, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] received %num0 damage as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BackDashATK_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200795, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] is in the enmity %0 state as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostHate_A_TO_SELF(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200796, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] inflicted %num0 damage and the rune carve effect on
        /// themselves by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_CarveSignet_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200797, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] recovered HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_CaseHeal_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200798, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] recovered %num0 HP because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_CaseHeal_INTERVAL_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200799, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] is in the enmity %0 state as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ChangeHateOnAttacked_A_TO_SELF(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200800, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] was released from the aerial snare by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_CloseAerial_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200801, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] recovered from the transformation by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ConvertHeal_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200802, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] recovered %num0 HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ConvertHeal_INTERVAL_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200803, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] received %num0 damage as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DashATK_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200804, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] received %num0 damage as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DeathBlow_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200805, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] changed his own recovery amount by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DeboostHealAmount_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200806, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has transformed into %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Deform_A_TO_SELF(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200807, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] will receive the decrease flight time effect in a moment
        /// because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedFPATK_Instant_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200808, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster]'s flight time decreased by %num0 as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedFPATK_Instant_INTERVAL_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200809, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] will receive damage in a moment because he used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedSpellATK_Instant_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200810, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster]'s flight time decreased by %num0 as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedSpellATK_Instant_INTERVAL_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200811, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] dispelled its magic effect by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Dispel_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200812, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] dispelled its magical buffs by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelBuff_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200813, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] suffered %num0 damage and dispelled some of its magical
        /// buffs by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelBuffCounterATK_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200814, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] dispelled its magical debuffs by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelDeBuff_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200815, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] removed its abnormal mental conditions by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelDeBuffMental_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200816, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] removed its abnormal physical conditions by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelDeBuffPhysical_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200817, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] transferred %num0 DP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DPTransfer_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200818, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] boosted his mantra range by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ExtendAuraRange_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200819, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] is in the forced crash state as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Fall_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200820, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] will receive the decrease flight time effect in a moment
        /// because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPATK_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200821, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster]'s flight time decreased by %num0 as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPATK_INTERVAL_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200822, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster]'s flight time decreased by %num0 as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPATK_Instant_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200823, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] is in the flight time recovery state because he used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPHeal_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200824, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster]'s flight time increased by %num0 as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPHeal_INTERVAL_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200825, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster]'s flight time increased by %num0 as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPHeal_Instant_HEAL_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200826, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] is in the continuous healing state because he used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Heal_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200827, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] recovered %num0 HP because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Heal_INTERVAL_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200828, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] recovered %num0 HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Heal_Instant_HEAL_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200829, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] is in the convert damage healing state because he used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HealCastorOnAttacked_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200830, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] recovered %num0 HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HealCastorOnAttacked_INTERVAL_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200831, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] is in the convert death healing state because he used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HealCastorOnTargetDead_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200832, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] recovered %num0 HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HealCastorOnTargetDead_INTERVAL_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200833, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] is in the hide state as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Hide_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200834, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] is in the enmity %0 state as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HostileUp_A_TO_SELF(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200835, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] is in the magical counterattack state as it used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MagicCounterATK_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200836, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] received %num0 damage as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MagicCounterATK_INTERVAL_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200837, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] received %num0 damage as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MoveBehindATK_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200838, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster]'s MP was reduced by %num0 as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPAttack_Instant_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200839, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] is in the Mana Treatment state because he used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPHeal_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200840, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] recovered %num0 MP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPHeal_INTERVAL_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200841, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] recovered %num0 MP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPHeal_Instant_HEAL_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200842, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] is in the boost recovery skill state because he used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OneTimeBoostHealEffect_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200843, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] is in the boost skill state because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OneTimeBoostSkillAttack_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200844, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] is in the critical hit state because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OneTimeBoostSkillCritical_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200845, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] is in the boost skill state because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OneTimeTypeBoostSkillLevel_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200846, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] caused the spirit to use its skill by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_PetOrderUseUltraSkill_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200847, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has transformed into %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Polymorph_A_TO_SELF(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200848, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] received %num0 damage as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ProcATK_Instant_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200849, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] received %num0 damage as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ProcATK_Instant_Ratio_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200850, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster]'s flight time increased by %num0 as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_PROCFPHeal_Instant_HEAL_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200851, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] recovered %num0 HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_PROCHeal_Instant_HEAL_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200852, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] recovered %num0 MP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_PROCMPHeal_Instant_HEAL_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200853, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] is in the protection state as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Protect_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200854, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] blocked %num0 damage by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Protect_INTERVAL_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200855, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] was affected by its own [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Provoker_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200856, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] received %num0 damage and was put in the pull state
        /// because he used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Pulled_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200857, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] is in the teleport state as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_RandomMoveLoc_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200858, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] is in the reserved resurrection state as it used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Rebirth_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200859, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] is in the reflection state as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Reflector_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200860, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] reflected %num0 damage by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Reflector_INTERVAL_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200861, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] is in the resurrection state as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Resurrect_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200862, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] is in the summon-resurrection state as it used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ResurrectPositional_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200863, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the see-through state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Search_A_TO_SELF(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200864, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] has transformed into %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ShapeChange_A_TO_SELF(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200865, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] is in the defense shield state as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Shield_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200866, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] blocked %num0 damage by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Shield_INTERVAL_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200867, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] received %num0 damage as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SignetBurst_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200868, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] received %num0 damage as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SkillATK_Instant_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200869, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] received %num0 damage as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SkillATKDrain_Instant_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200870, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] received the continuous damage effect because he used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATK_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200871, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] received %num0 damage as it used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATK_Instant_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200872, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] absorbed %num0 HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATKDrain_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200873, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] absorbed %num0 HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATKDrain_Instant_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1200874, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillTarget] is in the movement speed increase state because
        /// [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Sprint_A_TO_SELF(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200875, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the weaken %0 state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_StatDown_A_TO_SELF(string skilltarget, string value0, string skillcaster, string skillname) => new SP_SystemMessage(1200876, skilltarget, value0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the boost %0 state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_StatUp_A_TO_SELF(string skilltarget, string value0, string skillcaster, string skillname) => new SP_SystemMessage(1200877, skilltarget, value0, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster]'s %0 resistance effects are weakened as it used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SubTypeBoostResist_A_TO_SELF(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200878, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] changed his %0 skill duration by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SubTypeExtendDuration_A_TO_SELF(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200879, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] summoned %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Summon_A_TO_SELF(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200880, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] summoned %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonBindingGroupGate_A_TO_SELF(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200881, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] summoned %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonGroupGate_A_TO_SELF(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200882, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] summoned %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonHoming_A_TO_SELF(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200883, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] summoned %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonServant_A_TO_SELF(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200884, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] summoned %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonTotem_A_TO_SELF(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200885, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] summoned %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonTrap_A_TO_SELF(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200886, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] exchanged his HP and MP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SwitchHPMP_Instant_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1200887, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] changed his %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_WeaponStatUp_A_TO_SELF(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1200888, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillTarget] became blinded because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Blind_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200889, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] became confused because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Confuse_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200890, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] became diseased because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Disease_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200891, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the fear state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Fear_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200892, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] became paralyzed because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Paralyze_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200893, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is unable to fly because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Root_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200894, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] became silenced because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Silence_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200895, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] fell asleep because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Sleep_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200896, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is spinning because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Spin_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200897, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] was knocked back from shock because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stagger_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200898, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] fell down from shock because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stumble_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200899, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] became stunned because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stun_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200900, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is no longer blind.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Blind_END_A_TO_B(string skilltarget) => new SP_SystemMessage(1200901, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer confused.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Confuse_END_A_TO_B(string skilltarget) => new SP_SystemMessage(1200902, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer diseased.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Disease_END_A_TO_B(string skilltarget) => new SP_SystemMessage(1200903, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer afraid.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Fear_END_A_TO_B(string skilltarget) => new SP_SystemMessage(1200904, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer paralyzed.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Paralyze_END_A_TO_B(string skilltarget) => new SP_SystemMessage(1200905, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer immobilized.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Root_END_A_TO_B(string skilltarget) => new SP_SystemMessage(1200906, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer silenced.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Silence_END_A_TO_B(string skilltarget) => new SP_SystemMessage(1200907, skilltarget);

        /// <summary>
        /// [%SkillTarget] woke up.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Sleep_END_A_TO_B(string skilltarget) => new SP_SystemMessage(1200908, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer spinning.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Spin_END_A_TO_B(string skilltarget) => new SP_SystemMessage(1200909, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer staggering.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stagger_END_A_TO_B(string skilltarget) => new SP_SystemMessage(1200910, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer shocked.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stumble_END_A_TO_B(string skilltarget) => new SP_SystemMessage(1200911, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer stunned.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stun_END_A_TO_B(string skilltarget) => new SP_SystemMessage(1200912, skilltarget);

        /// <summary>
        /// [%SkillTarget]'s loot rate has increased because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostDropRate_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200913, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget]'s visual range has decreased because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OutofSight_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200914, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] exchanged his enmity toward [%SkillTarget] with his
        /// spirit's by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SwitchHostile_A_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1200915, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ReturnHome_A_TO_B(string skillcaster, string skillname) => new SP_SystemMessage(1200916, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] started using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Aura_A_TO_B(string skillcaster, string skillname) => new SP_SystemMessage(1200917, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] stopped using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Aura_END_A_TO_B(string skillcaster, string skillname) => new SP_SystemMessage(1200918, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] became bound because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Bind_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200919, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is bleeding because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Bleed_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200920, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is cursed because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Curse_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200921, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is unable to fly because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_NoFly_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200922, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] became snared in mid-air because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OpenAerial_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200923, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] became petrified because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Petrification_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200924, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] became poisoned because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Poison_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200925, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget]'s attack speed has decreased because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Slow_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200926, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget]'s attack speed has decreased because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Snare_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200927, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is no longer bound
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Bind_END_A_TO_B(string skilltarget) => new SP_SystemMessage(1200928, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer bleeding.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Bleed_END_A_TO_B(string skilltarget) => new SP_SystemMessage(1200929, skilltarget);

        /// <summary>
        /// [%SkillTarget] recovered from the cursed state.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Curse_END_A_TO_B(string skilltarget) => new SP_SystemMessage(1200930, skilltarget);

        /// <summary>
        /// [%SkillTarget] is able to fly again.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_NoFly_END_A_TO_B(string skilltarget) => new SP_SystemMessage(1200931, skilltarget);

        /// <summary>
        /// [%SkillTarget] is released from the aerial snare.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OpenAerial_END_A_TO_B(string skilltarget) => new SP_SystemMessage(1200932, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer petrified.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Petrification_END_A_TO_B(string skilltarget) => new SP_SystemMessage(1200933, skilltarget);

        /// <summary>
        /// [%SkillTarget] is no longer poisoned.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Poison_END_A_TO_B(string skilltarget) => new SP_SystemMessage(1200934, skilltarget);

        /// <summary>
        /// [%SkillTarget]'s attack speed is restored to normal.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Slow_END_A_TO_B(string skilltarget) => new SP_SystemMessage(1200935, skilltarget);

        /// <summary>
        /// [%SkillTarget]'s movement speed is restored to normal.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Snare_END_A_TO_B(string skilltarget) => new SP_SystemMessage(1200936, skilltarget);

        /// <summary>
        /// [%SkillTarget] is in the boost block state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysBlock_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200937, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the boost evasion state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysDodge_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200938, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the boost accuracy state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysHit_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200939, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the no elemental defense state because
        /// [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysNoResist_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200940, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the boost parry state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysParry_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200941, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the elemental maximum defense state because
        /// [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_AlwaysResist_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200942, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the boost recovery skill state because
        /// [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostHealEffect_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200943, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] changed [%SkillTarget]'s casting speed by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostSkillCastingTime_A_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1200944, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] changed [%SkillTarget]'s MP consumption by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostSkillCost_A_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1200945, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget]'s mantra skill MP consumption has decreased because
        /// [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostSkillToggleCost_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200946, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the boost spell skill state because [%SkillCaster]
        /// used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostSpellAttackEffect_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200947, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] inflicted %num0 damage on [%SkillTarget] by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BackDashATK_A_TO_B(string skillcaster, int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200948, skillcaster, num0, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] is in the spinning state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_BoostHate_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200949, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] inflicted %num0 damage on [%SkillTarget] and caused the
        /// Rune Carve effect by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_CarveSignet_A_TO_B(string skillcaster, int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200950, skillcaster, num0, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] is recovering HP because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_CaseHeal_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200951, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] recovered %num0 HP because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_CaseHeal_INTERVAL_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200952, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the spinning state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ChangeHateOnAttacked_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200953, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] was released from the aerial snare because [%SkillCaster]
        /// used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_CloseAerial_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200954, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the transformation recovery state because
        /// [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ConvertHeal_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200955, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] recovered %num0 HP because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ConvertHeal_INTERVAL_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200956, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] inflicted %num0 damage on [%SkillTarget] by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DashATK_A_TO_B(string skillcaster, int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200957, skillcaster, num0, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] inflicted %num0 damage on [%SkillTarget] by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DeathBlow_A_TO_B(string skillcaster, int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200958, skillcaster, num0, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] changed [%SkillTarget]'s recovery amount by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DeboostHealAmount_A_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1200959, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] has transformed into %0 because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Deform_A_TO_B(string skilltarget, string value0, string skillcaster, string skillname) => new SP_SystemMessage(1200960, skilltarget, value0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] will receive the decrease flight time effect in a moment
        /// because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedFPATK_Instant_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200961, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget]'s flight time has decreased by %num0 because
        /// [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedFPATK_Instant_INTERVAL_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200962, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] received the Delayed Blast effect because [%SkillCaster]
        /// used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedSpellATK_Instant_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200963, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget]'s flight time has decreased by %num0 because
        /// [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedSpellATK_Instant_INTERVAL_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200964, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] dispelled the magic effect from [%SkillTarget] by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Dispel_A_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1200965, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] dispelled the magical buffs from [%SkillTarget] by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelBuff_A_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1200966, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] inflicted %num0 damage on [%SkillTarget] and dispelled
        /// some of its magical buffs by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelBuffCounterATK_A_TO_B(string skillcaster, int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200967, skillcaster, num0, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] dispelled the magical debuffs from [%SkillTarget] by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelDeBuff_A_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1200968, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] removed abnormal mental conditions from [%SkillTarget] by
        /// using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelDeBuffMental_A_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1200969, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] removed abnormal physical conditions from [%SkillTarget]
        /// by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelDeBuffPhysical_A_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1200970, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] transferred %num0 DP because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DPTransfer_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200971, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] boosted [%SkillTarget]'s mantra range by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ExtendAuraRange_A_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1200972, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] was put in the forced crash state because [%SkillCaster]
        /// used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Fall_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200973, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] will receive the decrease flight time effect in a moment
        /// because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPATK_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200974, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget]'s flight time has decreased by %num0 because
        /// [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPATK_INTERVAL_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200975, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget]'s flight time has decreased by %num0 because
        /// [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPATK_Instant_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200976, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the flight time recovery state because
        /// [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPHeal_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200977, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget]'s flight time increased by %num0 because [%SkillCaster]
        /// used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPHeal_INTERVAL_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200978, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget]'s flight time increased by %num0 because [%SkillCaster]
        /// used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPHeal_Instant_HEAL_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200979, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the continuous healing state because [%SkillCaster]
        /// used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Heal_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200980, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] recovered %num0 HP because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Heal_INTERVAL_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200981, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] recovered %num0 HP because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Heal_Instant_HEAL_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200982, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the convert damage healing state because
        /// [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HealCastorOnAttacked_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200983, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] recovered %num0 HP because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HealCastorOnAttacked_INTERVAL_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200984, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the convert death healing state because
        /// [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HealCastorOnTargetDead_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200985, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] recovered %num0 HP because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HealCastorOnTargetDead_INTERVAL_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200986, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the spinning state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Hide_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200987, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the spinning state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HostileUp_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200988, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] was put in the magical counterattack state because
        /// [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MagicCounterATK_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200989, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] inflicted %num0 damage on [%SkillTarget] by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MagicCounterATK_INTERVAL_A_TO_B(string skillcaster, int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200990, skillcaster, num0, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] inflicted %num0 damage on [%SkillTarget] by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MoveBehindATK_A_TO_B(string skillcaster, int num0, string skilltarget, string skillname) => new SP_SystemMessage(1200991, skillcaster, num0, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget]'s MP was reduced by %num0 because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPAttack_Instant_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200992, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the Mana Treatment state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPHeal_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200993, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] recovered %num0 MP because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPHeal_INTERVAL_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200994, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] recovered %num0 MP because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPHeal_Instant_HEAL_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1200995, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the boost recovery skill state because
        /// [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OneTimeBoostHealEffect_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200996, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the boost skill state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OneTimeBoostSkillAttack_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200997, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the critical hit state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OneTimeBoostSkillCritical_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200998, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the boost skill state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OneTimeTypeBoostSkillLevel_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1200999, skilltarget, skillcaster, skillname);

        /// <summary>
        /// The spirit used a skill on [%SkillTarget] because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_PetOrderUseUltraSkill_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1201000, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] has transformed into %0 because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Polymorph_A_TO_B(string skilltarget, string value0, string skillcaster, string skillname) => new SP_SystemMessage(1201001, skilltarget, value0, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] inflicted %num0 damage on [%SkillTarget] by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ProcATK_Instant_A_TO_B(string skillcaster, int num0, string skilltarget, string skillname) => new SP_SystemMessage(1201002, skillcaster, num0, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] inflicted %num0 damage on [%SkillTarget] by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ProcATK_Instant_Ratio_A_TO_B(string skillcaster, int num0, string skilltarget, string skillname) => new SP_SystemMessage(1201003, skillcaster, num0, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget]'s flight time increased by %num0 because [%SkillCaster]
        /// used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_PROCFPHeal_Instant_HEAL_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1201004, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] recovered %num0 HP because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_PROCHeal_Instant_HEAL_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1201005, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] recovered %num0 MP because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_PROCMPHeal_Instant_HEAL_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1201006, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the protection state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Protect_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1201007, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] blocked %num0 damage because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Protect_INTERVAL_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1201008, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] was affected because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Provoker_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1201009, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] received %num0 damage and was put in the pull state
        /// because [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Pulled_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1201010, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the teleport state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_RandomMoveLoc_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1201011, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] entered the reserved resurrection state because
        /// [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Rebirth_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1201012, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the reflection state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Reflector_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1201013, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] reflected %num0 damage because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Reflector_INTERVAL_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1201014, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the resurrection state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Resurrect_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1201015, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the resurrection summoning state because
        /// [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ResurrectPositional_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1201016, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the see-through state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Search_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1201017, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] has transformed into %0 because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ShapeChange_A_TO_B(string skilltarget, string value0, string skillcaster, string skillname) => new SP_SystemMessage(1201018, skilltarget, value0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the defense shield state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Shield_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1201019, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] blocked %num0 damage because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Shield_INTERVAL_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1201020, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] inflicted %num0 damage on [%SkillTarget] by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SignetBurst_A_TO_B(string skillcaster, int num0, string skilltarget, string skillname) => new SP_SystemMessage(1201021, skillcaster, num0, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] inflicted %num0 damage on [%SkillTarget] by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SkillATK_Instant_A_TO_B(string skillcaster, int num0, string skilltarget, string skillname) => new SP_SystemMessage(1201022, skillcaster, num0, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] inflicted %num0 damage on [%SkillTarget] by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SkillATKDrain_Instant_A_TO_B(string skillcaster, int num0, string skilltarget, string skillname) => new SP_SystemMessage(1201023, skillcaster, num0, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] used [%SkillName] to inflict the continuous damage effect
        /// on [%SkillTarget].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATK_A_TO_B(string skillcaster, string skillname, string skilltarget) => new SP_SystemMessage(1201024, skillcaster, skillname, skilltarget);

        /// <summary>
        /// [%SkillCaster] inflicted %num0 damage on [%SkillTarget] by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATK_Instant_A_TO_B(string skillcaster, int num0, string skilltarget, string skillname) => new SP_SystemMessage(1201025, skillcaster, num0, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] absorbs [%SkillTarget]'s HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATKDrain_A_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1201026, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] inflicted %num0 damage on [%SkillTarget] by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATKDrain_Instant_A_TO_B(string skillcaster, int num0, string skilltarget, string skillname) => new SP_SystemMessage(1201027, skillcaster, num0, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget]'s movement speed increased because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Sprint_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1201028, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the weaken %0 state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_StatDown_A_TO_B(string skilltarget, string value0, string skillcaster, string skillname) => new SP_SystemMessage(1201029, skilltarget, value0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is in the boost %0 state because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_StatUp_A_TO_B(string skilltarget, string value0, string skillcaster, string skillname) => new SP_SystemMessage(1201030, skilltarget, value0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget]'s %0 resistance effects were weakened because
        /// [%SkillCaster] used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SubTypeBoostResist_A_TO_B(string skilltarget, string value0, string skillcaster, string skillname) => new SP_SystemMessage(1201031, skilltarget, value0, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget]'s %0 skill durations changed because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SubTypeExtendDuration_A_TO_B(string skilltarget, string value0, string skillcaster, string skillname) => new SP_SystemMessage(1201032, skilltarget, value0, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] summoned %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Summon_A_TO_B(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1201033, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] summoned %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonBindingGroupGate_A_TO_B(string skillcaster, string value0, string skillname) => new SP_SystemMessage(1201034, skillcaster, value0, skillname);

        /// <summary>
        /// [%SkillCaster] has summoned %0 to [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonGroupGate_A_TO_B(string skillcaster, string value0, string skilltarget, string skillname) => new SP_SystemMessage(1201035, skillcaster, value0, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] has summoned %0 to attack [%SkillTarget] by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonHoming_A_TO_B(string skillcaster, string value0, string skilltarget, string skillname) => new SP_SystemMessage(1201036, skillcaster, value0, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] has summoned %0 to attack [%SkillTarget] by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonServant_A_TO_B(string skillcaster, string value0, string skilltarget, string skillname) => new SP_SystemMessage(1201037, skillcaster, value0, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] has summoned %0 to [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonTotem_A_TO_B(string skillcaster, string value0, string skilltarget, string skillname) => new SP_SystemMessage(1201038, skillcaster, value0, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] has summoned %0 to [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonTrap_A_TO_B(string skillcaster, string value0, string skilltarget, string skillname) => new SP_SystemMessage(1201039, skillcaster, value0, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] exchanged [%SkillTarget]'s HP and MP by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SwitchHPMP_Instant_A_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1201040, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] changed [%SkillTarget]'s %0 by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_WeaponStatUp_A_TO_B(string skillcaster, string skilltarget, string value0, string skillname) => new SP_SystemMessage(1201041, skillcaster, skilltarget, value0, skillname);

        /// <summary>
        /// [%SkillTarget] received %num0 bleeding damage after you used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Bleed_INTERVAL_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1201042, skilltarget, num0, skillname);

        /// <summary>
        /// You received %num0 bleeding damage due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Bleed_INTERVAL_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201043, num0, skillname);

        /// <summary>
        /// You restored %num0 of [%SkillTarget]'s HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_CaseHeal_INTERVAL_HEAL_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1201044, num0, skilltarget, skillname);

        /// <summary>
        /// You recovered %num0 HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_CaseHeal_INTERVAL_HEAL_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201045, num0, skillname);

        /// <summary>
        /// You restored %num0 of [%SkillTarget]'s HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ConvertHeal_INTERVAL_HEAL_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1201046, num0, skilltarget, skillname);

        /// <summary>
        /// You recovered %num0 HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ConvertHeal_INTERVAL_HEAL_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201047, num0, skillname);

        /// <summary>
        /// [%SkillTarget] recovered %num0 MP due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ConvertHeal_INTERVAL_HEAL_MP_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1201048, skilltarget, num0, skillname);

        /// <summary>
        /// You recovered %num0 MP due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ConvertHeal_INTERVAL_HEAL_MP_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201049, num0, skillname);

        /// <summary>
        /// [%SkillTarget]'s flight time decreased by %num0 due to the effect of
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedFPATK_Instant_INTERVAL_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1201050, skilltarget, num0, skillname);

        /// <summary>
        /// Your flight time decreased by %num0 due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedFPATK_Instant_INTERVAL_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201051, num0, skillname);

        /// <summary>
        /// [%SkillTarget] received %num0 damage due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedSpellATK_Instant_INTERVAL_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1201052, skilltarget, num0, skillname);

        /// <summary>
        /// You received %num0 damage due to [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedSpellATK_Instant_INTERVAL_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201053, num0, skillname);

        /// <summary>
        /// [%SkillTarget]'s flight time decreased by %num0 due to the effect of
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPATK_INTERVAL_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1201054, skilltarget, num0, skillname);

        /// <summary>
        /// Your flight time decreased by %num0 due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPATK_INTERVAL_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201055, num0, skillname);

        /// <summary>
        /// [%SkillTarget]'s flight time increased by %num0 due to the effect of
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPHeal_INTERVAL_HEAL_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1201056, skilltarget, num0, skillname);

        /// <summary>
        /// Your flight time increased by %num0 due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_FPHeal_INTERVAL_HEAL_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201057, num0, skillname);

        /// <summary>
        /// You restored %num0 of [%SkillTarget]'s HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Heal_INTERVAL_HEAL_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1201058, num0, skilltarget, skillname);

        /// <summary>
        /// You recovered %num0 HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Heal_INTERVAL_HEAL_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201059, num0, skillname);

        /// <summary>
        /// You restored %num0 of [%SkillTarget]'s HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HealCastorOnAttacked_INTERVAL_HEAL_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1201060, num0, skilltarget, skillname);

        /// <summary>
        /// You recovered %num0 HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HealCastorOnAttacked_INTERVAL_HEAL_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201061, num0, skillname);

        /// <summary>
        /// You restored %num0 of [%SkillTarget]'s HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HealCastorOnTargetDead_INTERVAL_HEAL_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1201062, num0, skilltarget, skillname);

        /// <summary>
        /// You recovered %num0 HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_HealCastorOnTargetDead_INTERVAL_HEAL_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201063, num0, skillname);

        /// <summary>
        /// [%SkillTarget] received %num0 damage due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MagicCounterATK_INTERVAL_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1201064, skilltarget, num0, skillname);

        /// <summary>
        /// You receive %num0 damage due to [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MagicCounterATK_INTERVAL_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201065, num0, skillname);

        /// <summary>
        /// [%SkillTarget] recovered %num0 MP due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPHeal_INTERVAL_HEAL_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1201066, skilltarget, num0, skillname);

        /// <summary>
        /// You recovered %num0 MP due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPHeal_INTERVAL_HEAL_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201067, num0, skillname);

        /// <summary>
        /// [%SkillTarget] received %num0 poisoning damage after you used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Poison_INTERVAL_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1201068, skilltarget, num0, skillname);

        /// <summary>
        /// You received %num0 poisoning damage due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Poison_INTERVAL_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201069, num0, skillname);

        /// <summary>
        /// [%SkillTarget] blocked %num0 damage through the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Protect_INTERVAL_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1201070, skilltarget, num0, skillname);

        /// <summary>
        /// You blocked %num0 damage through the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Protect_INTERVAL_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201071, num0, skillname);

        /// <summary>
        /// [%SkillTarget] reflected %num0 damage.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Reflector_INTERVAL_TO_B(string skilltarget, int num0) => new SP_SystemMessage(1201072, skilltarget, num0);

        /// <summary>
        /// You reflected %num0 damage.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Reflector_INTERVAL_TO_ME(int num0) => new SP_SystemMessage(1201073, num0);

        /// <summary>
        /// [%SkillTarget] blocked %num0 damage.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Shield_INTERVAL_TO_B(string skilltarget, int num0) => new SP_SystemMessage(1201074, skilltarget, num0);

        /// <summary>
        /// You blocked %num0 damage.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Shield_INTERVAL_TO_ME(int num0) => new SP_SystemMessage(1201075, num0);

        /// <summary>
        /// You restored %num0 of [%SkillTarget]'s HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SkillATKDrain_Instant_INTERVAL_HEAL_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1201076, num0, skilltarget, skillname);

        /// <summary>
        /// You recovered %num0 HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SkillATKDrain_Instant_INTERVAL_HEAL_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201077, num0, skillname);

        /// <summary>
        /// [%SkillTarget] absorbed [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_ABSORBED_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1201078, skilltarget, skillname);

        /// <summary>
        /// [%SkillName] conflicted with [%SkillTarget]'s existing skill.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_CONFLICT_ME_TO_B(string skillname, string skilltarget) => new SP_SystemMessage(1201079, skillname, skilltarget);

        /// <summary>
        /// %0 evaded the attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_DODGED_ME_TO_B(string value0) => new SP_SystemMessage(1201080, value0);

        /// <summary>
        /// [%SkillTarget] resisted [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_RESISTED_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1201081, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] is immune to your [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_IMMUNED_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1201082, skilltarget, skillname);

        /// <summary>
        /// [%SkillName] was cancelled as [%SkillTarget] is under too many effects.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_NO_AVAILABLE_SLOT_ME_TO_B(string skillname, string skilltarget) => new SP_SystemMessage(1201083, skillname, skilltarget);

        /// <summary>
        /// %0 blocked the attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_BLOCK_ME_TO_B(string value0) => new SP_SystemMessage(1201084, value0);

        /// <summary>
        /// %0 parried the attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_PARRY_ME_TO_B(string value0) => new SP_SystemMessage(1201085, value0);

        /// <summary>
        /// You absorbed [%SkillCaster]'s [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_ABSORBED_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1201086, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster]'s [%SkillName] conflicted with your existing skill.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_CONFLICT_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1201087, skillcaster, skillname);

        /// <summary>
        /// You evaded %0's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_DODGED_A_TO_ME(string value0) => new SP_SystemMessage(1201088, value0);

        /// <summary>
        /// You resisted [%SkillCaster]'s [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_RESISTED_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1201089, skillcaster, skillname);

        /// <summary>
        /// You are immune to [%SkillCaster]'s [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_IMMUNED_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1201090, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster]'s [%SkillName] was cancelled as you are under too many
        /// effects.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_NO_AVAILABLE_SLOT_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1201091, skillcaster, skillname);

        /// <summary>
        /// You blocked %0's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_BLOCK_A_TO_ME(string value0) => new SP_SystemMessage(1201092, value0);

        /// <summary>
        /// You parried %0's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_PARRY_A_TO_ME(string value0) => new SP_SystemMessage(1201093, value0);

        /// <summary>
        /// [%SkillTarget] was affected by [%SkillCaster]'s [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_ABSORBED_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1201094, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster]'s [%SkillName] conflicted with [%SkillTarget]'s existing
        /// skill.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_CONFLICT_A_TO_B(string skillcaster, string skillname, string skilltarget) => new SP_SystemMessage(1201095, skillcaster, skillname, skilltarget);

        /// <summary>
        /// %0 evaded %1's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_DODGED_A_TO_B(string value0, string value1) => new SP_SystemMessage(1201096, value0, value1);

        /// <summary>
        /// [%SkillTarget] resisted [%SkillCaster]'s [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_RESISTED_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1201097, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is immune to [%SkillCaster]'s [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_IMMUNED_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1201098, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster]'s [%SkillName] was cancelled as [%SkillTarget] is under
        /// too many effects.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_NO_AVAILABLE_SLOT_A_TO_B(string skillcaster, string skillname, string skilltarget) => new SP_SystemMessage(1201099, skillcaster, skillname, skilltarget);

        /// <summary>
        /// %0 blocked %1's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_BLOCK_A_TO_B(string value0, string value1) => new SP_SystemMessage(1201100, value0, value1);

        /// <summary>
        /// %0 parried %1's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_PARRY_A_TO_B(string value0, string value1) => new SP_SystemMessage(1201101, value0, value1);

        /// <summary>
        /// [%SkillTarget] evaded [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_DODGED_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1201102, skilltarget, skillname);

        /// <summary>
        /// You evaded [%SkillCaster]'s [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_DODGED_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1201103, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] evaded [%SkillCaster]'s [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_DODGED_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1201104, skilltarget, skillcaster, skillname);

        /// <summary>
        /// %0 is no longer blinded.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Blind_END_A(string value0) => new SP_SystemMessage(1201126, value0);

        /// <summary>
        /// %0 is no longer confused.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Confuse_END_A(string value0) => new SP_SystemMessage(1201127, value0);

        /// <summary>
        /// %0 is no longer diseased.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Disease_END_A(string value0) => new SP_SystemMessage(1201128, value0);

        /// <summary>
        /// %0 is no longer afraid.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Fear_END_A(string value0) => new SP_SystemMessage(1201129, value0);

        /// <summary>
        /// %0 is no longer paralyzed.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Paralyze_END_A(string value0) => new SP_SystemMessage(1201130, value0);

        /// <summary>
        /// %0 is no longer immobilized.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Root_END_A(string value0) => new SP_SystemMessage(1201131, value0);

        /// <summary>
        /// %0 is no longer silenced.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Silence_END_A(string value0) => new SP_SystemMessage(1201132, value0);

        /// <summary>
        /// %0 woke up.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Sleep_END_A(string value0) => new SP_SystemMessage(1201133, value0);

        /// <summary>
        /// %0 is no longer spinning.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Spin_END_A(string value0) => new SP_SystemMessage(1201134, value0);

        /// <summary>
        /// %0 is no longer staggering.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stagger_END_A(string value0) => new SP_SystemMessage(1201135, value0);

        /// <summary>
        /// %0 is no longer shocked.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stumble_END_A(string value0) => new SP_SystemMessage(1201136, value0);

        /// <summary>
        /// %0 is no longer stunned.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Stun_END_A(string value0) => new SP_SystemMessage(1201137, value0);

        /// <summary>
        /// %0 is no longer bound.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Bind_END_A(string value0) => new SP_SystemMessage(1201138, value0);

        /// <summary>
        /// %0 is no longer bleeding.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Bleed_END_A(string value0) => new SP_SystemMessage(1201139, value0);

        /// <summary>
        /// %0 recovered from the cursed state.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Curse_END_A(string value0) => new SP_SystemMessage(1201140, value0);

        /// <summary>
        /// %0 is able to fly again.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_NoFly_END_A(string value0) => new SP_SystemMessage(1201141, value0);

        /// <summary>
        /// %0 is released from the Aerial Snare.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_OpenAerial_END_A(string value0) => new SP_SystemMessage(1201142, value0);

        /// <summary>
        /// %0 recovered from the petrified state.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Petrification_END_A(string value0) => new SP_SystemMessage(1201143, value0);

        /// <summary>
        /// %0 is no longer poisoned.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Poison_END_A(string value0) => new SP_SystemMessage(1201144, value0);

        /// <summary>
        /// %0's attack speed is restored to normal.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Slow_END_A(string value0) => new SP_SystemMessage(1201145, value0);

        /// <summary>
        /// %0's movement speed is restored to normal.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Snare_END_A(string value0) => new SP_SystemMessage(1201146, value0);

        /// <summary>
        /// You use [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonSkillArea_ME_TO_SELF(string skillname) => new SP_SystemMessage(1201147, skillname);

        /// <summary>
        /// [%SkillCaster] uses [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonSkillArea_ME_TO_B(string skillcaster, string skillname) => new SP_SystemMessage(1201148, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] uses [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonSkillArea_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1201149, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] uses [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonSkillArea_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1201150, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] uses [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SummonSkillArea_A_TO_B(string skillcaster, string skillname) => new SP_SystemMessage(1201151, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] received %num0 damage due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATK_INTERVAL_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1201152, skilltarget, num0, skillname);

        /// <summary>
        /// You receive %num0 damage due to [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATK_INTERVAL_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201153, num0, skillname);

        /// <summary>
        /// You restored %num0 of [%SkillTarget]'s HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATKDrain_Instant_INTERVAL_HEAL_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1201154, num0, skilltarget, skillname);

        /// <summary>
        /// You recovered %num0 HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATKDrain_Instant_INTERVAL_HEAL_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201155, num0, skillname);

        /// <summary>
        /// [%SkillTarget] recovered %num0 MP due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATKDrain_Instant_INTERVAL_HEAL_MP_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1201156, skilltarget, num0, skillname);

        /// <summary>
        /// You recovered %num0 MP due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATKDrain_Instant_INTERVAL_HEAL_MP_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201157, num0, skillname);

        /// <summary>
        /// [%SkillTarget] received %num0 damage due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATKDrain_INTERVAL_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1201158, skilltarget, num0, skillname);

        /// <summary>
        /// You receive %num0 damage due to [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATKDrain_INTERVAL_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201159, num0, skillname);

        /// <summary>
        /// You restored %num0 of [%SkillTarget]'s HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATKDrain_INTERVAL_HEAL_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1201160, num0, skilltarget, skillname);

        /// <summary>
        /// You recovered %num0 HP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATKDrain_INTERVAL_HEAL_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201161, num0, skillname);

        /// <summary>
        /// [%SkillTarget] recovered %num0 MP due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATKDrain_INTERVAL_HEAL_MP_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1201162, skilltarget, num0, skillname);

        /// <summary>
        /// You recovered %num0 MP due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SpellATKDrain_INTERVAL_HEAL_MP_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201163, num0, skillname);

        /// <summary>
        /// You received %num0 damage as the [%SkillName] you used on [%SkillTarget]
        /// was reflected back at you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Reflector_PROTECT_SKILL_ME_to_B(int num0, string skillname, string skilltarget) => new SP_SystemMessage(1201164, num0, skillname, skilltarget);

        /// <summary>
        /// [%SkillCaster] inflicted %num0 damage on [%SkillTarget] by reflecting
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Reflector_PROTECT_SKILL_A_to_ME(string skillcaster, int num0, string skilltarget, string skillname) => new SP_SystemMessage(1201165, skillcaster, num0, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] inflicted %num0 damage on [%SkillCaster] by reflecting
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Reflector_PROTECT_SKILL_A_to_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1201166, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// Your attack on [%SkillTarget] was reflected and inflicted %num0 damage on
        /// you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Reflector_PROTECT_ME_to_B(string skilltarget, int num0) => new SP_SystemMessage(1201167, skilltarget, num0);

        /// <summary>
        /// [%SkillTarget] inflicted %num0 damage on [%SkillCaster] by reflecting the
        /// attack.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Reflector_PROTECT_A_to_ME(string skilltarget, int num0, string skillcaster) => new SP_SystemMessage(1201168, skilltarget, num0, skillcaster);

        /// <summary>
        /// [%SkillTarget] inflicted %num0 damage on [%SkillCaster] by reflecting the
        /// attack.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Reflector_PROTECT_A_to_B(string skilltarget, int num0, string skillcaster) => new SP_SystemMessage(1201169, skilltarget, num0, skillcaster);

        /// <summary>
        /// [%SkillName] was blocked by the protective shield effect cast on
        /// [%SkillTarget].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Shield_PROTECT_SKILL_ME_to_B(string skillname, string skilltarget) => new SP_SystemMessage(1201170, skillname, skilltarget);

        /// <summary>
        /// You blocked the [%SkillName] used by [%SkillCaster] with the protective
        /// shield effect.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Shield_PROTECT_SKILL_A_to_ME(string skillname, string skillcaster) => new SP_SystemMessage(1201171, skillname, skillcaster);

        /// <summary>
        /// [%SkillTarget] blocked the [%SkillName] used by [%SkillCaster] with the
        /// protective shield effect.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Shield_PROTECT_SKILL_A_to_B(string skilltarget, string skillname, string skillcaster) => new SP_SystemMessage(1201172, skilltarget, skillname, skillcaster);

        /// <summary>
        /// The attack was blocked by the protective shield effect cast on
        /// [%SkillTarget].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Shield_PROTECT_ME_to_B(string skilltarget) => new SP_SystemMessage(1201173, skilltarget);

        /// <summary>
        /// You blocked [%SkillCaster]'s attack with the protective shield effect.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Shield_PROTECT_A_to_ME(string skillcaster) => new SP_SystemMessage(1201174, skillcaster);

        /// <summary>
        /// [%SkillTarget] blocked [%SkillCaster]'s attack with the protective shield
        /// effect.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Shield_PROTECT_A_to_B(string skilltarget, string skillcaster) => new SP_SystemMessage(1201175, skilltarget, skillcaster);

        /// <summary>
        /// You received the %num0 damage inflicted on [%SkillTarget] by
        /// [%SkillCaster]'s [%SkillName], because of the protection effect you cast
        /// on it.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_protect_PROTECT_SKILL_A_to_B(int num0, string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1201176, num0, skilltarget, skillcaster, skillname);

        /// <summary>
        /// You received the %num0 damage inflicted on [%SkillTarget] by
        /// [%SkillCaster], because of the protection effect you cast on it.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_protect_PROTECT_A_to_B(int num0, string skilltarget, string skillcaster) => new SP_SystemMessage(1201177, num0, skilltarget, skillcaster);

        /// <summary>
        /// [%Protector] received the %num0 damage inflicted on [%SkillTarget] by a
        /// [%SkillName], because of the protection effect cast on it.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_protect_PROTECT_SKILL_HEAL_ME_to_B(string protector, int num0, string skilltarget, string skillname) => new SP_SystemMessage(1201178, protector, num0, skilltarget, skillname);

        /// <summary>
        /// [%Protector] received the %num0 damage inflicted by [%SkillCaster] 's
        /// [%SkillName], because of the protection effect.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_protect_PROTECT_SKILL_HEAL_A_to_ME(string protector, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1201179, protector, num0, skillcaster, skillname);

        /// <summary>
        /// [%Protector] received the %num0 damage inflicted on [%SkillTarget] by
        /// [%SkillCaster]'s [%SkillName], because of the protection effect cast on
        /// it.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_protect_PROTECT_SKILL_HEAL_A_to_B(string protector, int num0, string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1201180, protector, num0, skilltarget, skillcaster, skillname);

        /// <summary>
        /// [%Protector] received %num0 damage inflicted on [%SkillTarget], because
        /// of the protection effect cast on it.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_protect_PROTECT_HEAL_ME_to_B(string protector, int num0, string skilltarget) => new SP_SystemMessage(1201181, protector, num0, skilltarget);

        /// <summary>
        /// [%Protector] received %num0 damage inflicted on you by [%SkillCaster],
        /// because of the protection effect.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_protect_PROTECT_HEAL_A_to_ME(string protector, int num0, string skillcaster) => new SP_SystemMessage(1201182, protector, num0, skillcaster);

        /// <summary>
        /// [%Protector] received %num0 damage inflicted on [%SkillTarget] by
        /// [%SkillCaster], because of the protection effect cast on it.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_protect_PROTECT_HEAL_A_to_B(string protector, int num0, string skilltarget, string skillcaster) => new SP_SystemMessage(1201183, protector, num0, skilltarget, skillcaster);

        /// <summary>
        /// You recovered %num0 MP.
        /// </summary>
        public static SP_SystemMessage STR_MSG_MPHeal_TO_ME(int num0) => new SP_SystemMessage(1201196, num0);

        /// <summary>
        /// You restored your flight time by %num0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_FPHeal_TO_ME(int num0) => new SP_SystemMessage(1201197, num0);

        /// <summary>
        /// You recovered %num0 HP.
        /// </summary>
        public static SP_SystemMessage STR_MSG_Heal_TO_ME(int num0) => new SP_SystemMessage(1201198, num0);

        /// <summary>
        /// %0 restored %num1 MP.
        /// </summary>
        public static SP_SystemMessage STR_MSG_MPHeal_TO_OTHER(string value0, int num1) => new SP_SystemMessage(1201199, value0, num1);

        /// <summary>
        /// %0 restored his flight time by %num1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_FPHeal_TO_OTHER(string value0, int num1) => new SP_SystemMessage(1201200, value0, num1);

        /// <summary>
        /// [%SkillTarget] received %num0 damage due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ProcATK_Instant_INTERVAL_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1201201, skilltarget, num0, skillname);

        /// <summary>
        /// You receive %num0 damage due to [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ProcATK_Instant_INTERVAL_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201202, num0, skillname);

        /// <summary>
        /// %0 restored %num1 HP.
        /// </summary>
        public static SP_SystemMessage STR_MSG_Heal_TO_OTHER(string value0, int num1) => new SP_SystemMessage(1201203, value0, num1);

        /// <summary>
        /// You released [%SkillTarget]'s spirit by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_PetOrderUnSummon_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1201204, skilltarget, skillname);

        /// <summary>
        /// Your spirit was unsummoned by the effect of [%SkillName] used by
        /// [%SkillCaster].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_PetOrderUnSummon_A_TO_ME(string skillname, string skillcaster) => new SP_SystemMessage(1201205, skillname, skillcaster);

        /// <summary>
        /// [%SkillCaster] released [%SkillTarget]'s spirit by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_PetOrderUnSummon_A_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1201206, skillcaster, skilltarget, skillname);

        /// <summary>
        /// You inflicted continuous damage on [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPAttack_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1201207, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] has reduced your MP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPAttack_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1201208, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] gave [%SkillTarget] the continuous MP reduction effect by
        /// using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPAttack_A_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1201209, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget]'s MP decreased by %num0 due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPAttack_INTERVAL_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1201210, skilltarget, num0, skillname);

        /// <summary>
        /// Your MP decreased by %num0 due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_MPAttack_INTERVAL_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201211, num0, skillname);

        /// <summary>
        /// You gave yourself an XP bonus by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_XPBoost_ME_TO_SELF(string skillname) => new SP_SystemMessage(1201212, skillname);

        /// <summary>
        /// You gave [%SkillTarget] an XP bonus by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_XPBoost_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1201213, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] gave you an XP bonus by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_XPBoost_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1201214, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] gave themselves an XP bonus by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_XPBoost_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1201215, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] gave [%SkillTarget] an XP bonus by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_XPBoost_A_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1201216, skillcaster, skilltarget, skillname);

        /// <summary>
        /// You made yourself more resistant to crashing and prohibitions on flying
        /// by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_InvulnerableWing_ME_TO_SELF(string skillname) => new SP_SystemMessage(1201217, skillname);

        /// <summary>
        /// You gave [%SkillTarget] the crash and flying prohibition resistance
        /// effects by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_InvulnerableWing_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1201218, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] made you more resistant to crashing and prohibitions on
        /// flying by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_InvulnerableWing_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1201219, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] made themselves more resistant to crashing and
        /// prohibitions on flying by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_InvulnerableWing_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1201220, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] made [%SkillTarget] more resistant to crashing and
        /// prohibitions on flying by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_InvulnerableWing_A_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1201221, skillcaster, skilltarget, skillname);

        /// <summary>
        /// You recovered %num0 DP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DPHeal_Instant_HEAL_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1201222, num0, skillname);

        /// <summary>
        /// [%SkillTarget] recovered %num0 DP because you used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DPHeal_Instant_HEAL_ME_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1201223, skilltarget, num0, skillname);

        /// <summary>
        /// You recovered %num0 DP because [%SkillCaster] used [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DPHeal_Instant_HEAL_A_TO_ME(int num0, string skillcaster, string skillname) => new SP_SystemMessage(1201224, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] recovered %num0 DP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DPHeal_Instant_HEAL_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1201225, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillTarget] recovered %num0 DP because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DPHeal_Instant_HEAL_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1201226, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// You recovered some DP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DPHeal_HEAL_ME_TO_SELF(string skillname) => new SP_SystemMessage(1201227, skillname);

        /// <summary>
        /// You restored some of [%SkillTarget]'s DP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DPHeal_HEAL_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1201228, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] has boosted [%SkillTarget]'s DP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DPHeal_HEAL_A_TO_ME(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1201229, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] restored some DP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DPHeal_HEAL_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1201230, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] restored some of [%SkillTarget]'s DP by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DPHeal_HEAL_A_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1201231, skillcaster, skilltarget, skillname);

        /// <summary>
        /// You restored %num0 of [%SkillTarget]'s DP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DPHeal_INTERVAL_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1201232, num0, skilltarget, skillname);

        /// <summary>
        /// You recovered %num0 MP due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DPHeal_INTERVAL_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201233, num0, skillname);

        /// <summary>
        /// You recovered %num0 DP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ProcDPHeal_Instant_HEAL_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1201234, num0, skillname);

        /// <summary>
        /// [%SkillTarget] recovered %num0 DP because you used [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ProcDPHeal_Instant_HEAL_ME_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1201235, skilltarget, num0, skillname);

        /// <summary>
        /// You recovered %num0 DP because [%SkillCaster] used [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ProcDPHeal_Instant_HEAL_A_TO_ME(int num0, string skillcaster, string skillname) => new SP_SystemMessage(1201236, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] recovered %num0 DP by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ProcDPHeal_Instant_HEAL_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1201237, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillTarget] recovered %num0 DP because [%SkillCaster] used
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ProcDPHeal_Instant_HEAL_A_TO_B(string skilltarget, int num0, string skillcaster, string skillname) => new SP_SystemMessage(1201238, skilltarget, num0, skillcaster, skillname);

        /// <summary>
        /// You caused [%SkillTarget] to forcibly resurrect at the bind point by
        /// using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ResurrectBase_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1201239, skilltarget, skillname);

        /// <summary>
        /// You are forced to resurrect at the bind point because [%SkillCaster] used
        /// [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ResurrectBase_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1201240, skillcaster, skillname);

        /// <summary>
        /// [%SkillTarget] is forced to resurrect at the bind point because
        /// [%SkillCaster] used [%SkillName] on it.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_ResurrectBase_A_TO_B(string skilltarget, string skillcaster, string skillname) => new SP_SystemMessage(1201241, skilltarget, skillcaster, skillname);

        /// <summary>
        /// You requested [%SkillTarget] to be summoned by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Recall_Instant_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1201242, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] requested you to be summoned by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Recall_Instant_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1201243, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] requested [%SkillTarget] to be summoned by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_Recall_Instant_A_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1201244, skillcaster, skilltarget, skillname);

        /// <summary>
        /// You dispelled magical buffs by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelNPCBuff_ME_TO_SELF(string skillname) => new SP_SystemMessage(1201245, skillname);

        /// <summary>
        /// You dispelled magical debuffs by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelNPCDeBuff_ME_TO_SELF(string skillname) => new SP_SystemMessage(1201246, skillname);

        /// <summary>
        /// You removed abnormal mental conditions by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelNPCDeBuffMental_ME_TO_SELF(string skillname) => new SP_SystemMessage(1201247, skillname);

        /// <summary>
        /// You removed abnormal physical conditions by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelNPCDeBuffPhysical_ME_TO_SELF(string skillname) => new SP_SystemMessage(1201248, skillname);

        /// <summary>
        /// You dispelled magical buffs from [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelNPCBuff_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1201249, skilltarget, skillname);

        /// <summary>
        /// You dispelled magical debuffs from [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelNPCDeBuff_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1201250, skilltarget, skillname);

        /// <summary>
        /// You removed abnormal mental conditions from [%SkillTarget] by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelNPCDeBuffMental_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1201251, skilltarget, skillname);

        /// <summary>
        /// You removed abnormal physical conditions from [%SkillTarget] by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelNPCDeBuffPhysical_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1201252, skilltarget, skillname);

        /// <summary>
        /// Your magical buffs were dispelled because [%SkillCaster] used
        /// [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelNPCBuff_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1201253, skillcaster, skillname);

        /// <summary>
        /// Your magical debuffs were dispelled because [%SkillCaster] used
        /// [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelNPCDeBuff_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1201254, skillcaster, skillname);

        /// <summary>
        /// Your abnormal mental conditions were removed because [%SkillCaster] used
        /// [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelNPCDeBuffMental_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1201255, skillcaster, skillname);

        /// <summary>
        /// Your abnormal physical conditions were removed because [%SkillCaster]
        /// used [%SkillName] on you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelNPCDeBuffPhysical_A_TO_ME(string skillcaster, string skillname) => new SP_SystemMessage(1201256, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] dispelled its magical buffs by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelNPCBuff_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1201257, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] dispelled its magical debuffs by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelNPCDeBuff_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1201258, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] removed its abnormal mental conditions by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelNPCDeBuffMental_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1201259, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] removed its abnormal physical conditions by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelNPCDeBuffPhysical_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1201260, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] dispelled the magical buffs from [%SkillTarget] by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelNPCBuff_A_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1201261, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] dispelled the magical debuffs from [%SkillTarget] by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelNPCDeBuff_A_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1201262, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] removed abnormal mental conditions from [%SkillTarget] by
        /// using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelNPCDeBuffMental_A_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1201263, skillcaster, skilltarget, skillname);

        /// <summary>
        /// [%SkillCaster] removed abnormal physical conditions from [%SkillTarget]
        /// by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DispelNPCDeBuffPhysical_A_TO_B(string skillcaster, string skilltarget, string skillname) => new SP_SystemMessage(1201264, skillcaster, skilltarget, skillname);

        /// <summary>
        /// You received a delayed chain effect by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedSkill_ME_TO_SELF(string skillname) => new SP_SystemMessage(1201265, skillname);

        /// <summary>
        /// [%SkillTarget] received a delayed chain effect from [%SkillName] used by
        /// you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedSkill_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1201266, skilltarget, skillname);

        /// <summary>
        /// You received a delayed chain effect from [%SkillName] used by
        /// [%SkillCaster].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedSkill_A_TO_ME(string skillname, string skillcaster) => new SP_SystemMessage(1201267, skillname, skillcaster);

        /// <summary>
        /// [%SkillCaster] used [%SkillName] and received a delayed chain effect.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedSkill_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1201268, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] used [%SkillName] to give [%SkillTarget] a delayed chain
        /// effect.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_DelayedSkill_A_TO_B(string skillcaster, string skillname, string skilltarget) => new SP_SystemMessage(1201269, skillcaster, skillname, skilltarget);

        /// <summary>
        /// You received a periodic chain effect by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_InteralSkill_ME_TO_SELF(string skillname) => new SP_SystemMessage(1201270, skillname);

        /// <summary>
        /// [%SkillTarget] received a periodic chain effect from [%SkillName] used by
        /// you.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_InteralSkill_ME_TO_B(string skilltarget, string skillname) => new SP_SystemMessage(1201271, skilltarget, skillname);

        /// <summary>
        /// You received a periodic chain effect from [%SkillName] used by
        /// [%SkillCaster].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_InteralSkill_A_TO_ME(string skillname, string skillcaster) => new SP_SystemMessage(1201272, skillname, skillcaster);

        /// <summary>
        /// [%SkillCaster] used [%SkillName] and received a periodic chain effect.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_InteralSkill_A_TO_SELF(string skillcaster, string skillname) => new SP_SystemMessage(1201273, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] used [%SkillName] to give [%SkillTarget] a periodic chain
        /// effect.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_InteralSkill_A_TO_B(string skillcaster, string skillname, string skilltarget) => new SP_SystemMessage(1201274, skillcaster, skillname, skilltarget);

        /// <summary>
        /// You suffer %num0 damage from [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_NoReduceSpellATK_Instant_ME_TO_SELF(int num0, string skillname) => new SP_SystemMessage(1201275, num0, skillname);

        /// <summary>
        /// You inflicted %num0 damage on [%SkillTarget] by using [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_NoReduceSpellATK_Instant_ME_TO_B(int num0, string skilltarget, string skillname) => new SP_SystemMessage(1201276, num0, skilltarget, skillname);

        /// <summary>
        /// You receive %num0 damage from [%SkillCaster]'s [%SkillName] effect.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_NoReduceSpellATK_Instant_A_TO_ME(int num0, string skillcaster, string skillname) => new SP_SystemMessage(1201277, num0, skillcaster, skillname);

        /// <summary>
        /// [%SkillCaster] suffers %num0 damage from [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_NoReduceSpellATK_Instant_A_TO_SELF(string skillcaster, int num0, string skillname) => new SP_SystemMessage(1201278, skillcaster, num0, skillname);

        /// <summary>
        /// [%SkillCaster] inflicted %num0 damage on [%SkillTarget] by using
        /// [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_NoReduceSpellATK_Instant_A_TO_B(string skillcaster, int num0, string skilltarget, string skillname) => new SP_SystemMessage(1201279, skillcaster, num0, skilltarget, skillname);

        /// <summary>
        /// [%SkillTarget] recovered %num0 MP due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SkillATKDrain_Instant_INTERVAL_HEAL_MP_TO_B(string skilltarget, int num0, string skillname) => new SP_SystemMessage(1201280, skilltarget, num0, skillname);

        /// <summary>
        /// You recovered %num0 MP due to the effect of [%SkillName].
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SUCC_SkillATKDrain_Instant_INTERVAL_HEAL_MP_TO_ME(int num0, string skillname) => new SP_SystemMessage(1201281, num0, skillname);

        /// <summary>
        /// You blocked %0's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_MY_BLOCK(string value0) => new SP_SystemMessage(1210000, value0);

        /// <summary>
        /// You parried %0's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_MY_PARRY(string value0) => new SP_SystemMessage(1210001, value0);

        /// <summary>
        /// You evaded %0's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_MY_DODGE(string value0) => new SP_SystemMessage(1210002, value0);

        /// <summary>
        /// You resisted [%SkillCaster]'s magic.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_RESISTED_MAGIC_MY(string skillcaster) => new SP_SystemMessage(1210003, skillcaster);

        /// <summary>
        /// You are immune to [%SkillCaster]'s magic.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_IMMUNED_MAGIC_MY(string skillcaster) => new SP_SystemMessage(1210004, skillcaster);

        /// <summary>
        /// You absorbed [%SkillCaster]'s magic.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_ABSORBED_MY(string skillcaster) => new SP_SystemMessage(1210005, skillcaster);

        /// <summary>
        /// You received %num1 damage from %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_ENEMY_ATTACK(int num1, string value0) => new SP_SystemMessage(1210006, num1, value0);

        /// <summary>
        /// Critical Hit! You received %num1 damage from %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_ENEMY_CRITICAL(int num1, string value0) => new SP_SystemMessage(1210007, num1, value0);

        /// <summary>
        /// %0 blocked your attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_ENEMY_BLOCK(string value0) => new SP_SystemMessage(1210224, value0);

        /// <summary>
        /// %0 parried your attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_ENEMY_PARRY(string value0) => new SP_SystemMessage(1210225, value0);

        /// <summary>
        /// %0 evaded your attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_ENEMY_DODGE(string value0) => new SP_SystemMessage(1210226, value0);

        /// <summary>
        /// [%SkillTarget] resisted your magic.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_RESISTED_MAGIC_TARGET(string skilltarget) => new SP_SystemMessage(1210227, skilltarget);

        /// <summary>
        /// [%SkillTarget] is immune to your magic.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_IMMUNED_MAGIC_TARGET(string skilltarget) => new SP_SystemMessage(1210228, skilltarget);

        /// <summary>
        /// [%SkillTarget] absorbed your magic.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_ABSORBED_TARGET(string skilltarget) => new SP_SystemMessage(1210229, skilltarget);

        /// <summary>
        /// %0 inflicted %num2 damage on %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_PARTY_ATTACK(string value0, int num2, string value1) => new SP_SystemMessage(1220000, value0, num2, value1);

        /// <summary>
        /// Critical Hit! %0 inflicted %num2 critical damage on %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_PARTY_CRITICAL(string value0, int num2, string value1) => new SP_SystemMessage(1220001, value0, num2, value1);

        /// <summary>
        /// %0 blocked %1's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_PARTY_BLOCK(string value0, string value1) => new SP_SystemMessage(1220219, value0, value1);

        /// <summary>
        /// %0 parried %1's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_PARTY_PARRY(string value0, string value1) => new SP_SystemMessage(1220220, value0, value1);

        /// <summary>
        /// %0 evaded %1's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_PARTY_DODGE(string value0, string value1) => new SP_SystemMessage(1220221, value0, value1);

        /// <summary>
        /// [%SkillTarget] resisted [%SkillCaster]'s magic.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_RESISTED_TO_MAGIC_PARTY(string skilltarget, string skillcaster) => new SP_SystemMessage(1220222, skilltarget, skillcaster);

        /// <summary>
        /// [%SkillTarget] is immune to [%SkillCaster]'s magic.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_IMMUNED_MAGIC_PARTY(string skilltarget, string skillcaster) => new SP_SystemMessage(1220223, skilltarget, skillcaster);

        /// <summary>
        /// [%SkillTarget] absorbed [%SkillCaster]'s magic.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_ABSORBED_PARTY(string skilltarget, string skillcaster) => new SP_SystemMessage(1220224, skilltarget, skillcaster);

        /// <summary>
        /// %1 received %num2 damage from %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_PARTY_ENEMY_ATTACK(string value1, int num2, string value0) => new SP_SystemMessage(1230000, value1, num2, value0);

        /// <summary>
        /// Critical Hit! %1 received %num2 critical damage from %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_PARTY_ENEMY_CRITICAL(string value1, int num2, string value0) => new SP_SystemMessage(1230001, value1, num2, value0);

        /// <summary>
        /// %0 blocked %1's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_PARTY_ENEMY_BLOCK(string value0, string value1) => new SP_SystemMessage(1230218, value0, value1);

        /// <summary>
        /// %0 parried %1's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_PARTY_ENEMY_PARRY(string value0, string value1) => new SP_SystemMessage(1230219, value0, value1);

        /// <summary>
        /// %0 evaded %1's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_PARTY_ENEMY_DODGE(string value0, string value1) => new SP_SystemMessage(1230220, value0, value1);

        /// <summary>
        /// [%SkillTarget] resisted [%SkillCaster]'s magic.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_RESISTED_MAGIC_PARTY_ENEMY(string skilltarget, string skillcaster) => new SP_SystemMessage(1230221, skilltarget, skillcaster);

        /// <summary>
        /// [%SkillTarget] is immune to [%SkillCaster]'s magic.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_IMMUNED_MAGIC_PARTY_ENEMY(string skilltarget, string skillcaster) => new SP_SystemMessage(1230222, skilltarget, skillcaster);

        /// <summary>
        /// [%SkillTarget] absorbed [%SkillCaster]'s magic.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_ABSORBED_PARTY_ENEMY(string skilltarget, string skillcaster) => new SP_SystemMessage(1230223, skilltarget, skillcaster);

        /// <summary>
        /// %0 inflicted %num2 damage on %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_OTHER_FRIENDLY_ATTACK(string value0, int num2, string value1) => new SP_SystemMessage(1240000, value0, num2, value1);

        /// <summary>
        /// Critical Hit! %0 inflicted %num2 critical damage on %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_OTHER_FRIENDLY_CRITICAL(string value0, int num2, string value1) => new SP_SystemMessage(1240001, value0, num2, value1);

        /// <summary>
        /// %0 blocked %1's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_OTHER_FRIENDLY_BLOCK(string value0, string value1) => new SP_SystemMessage(1240217, value0, value1);

        /// <summary>
        /// %0 parried %1's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_OTHER_FRIENDLY_PARRY(string value0, string value1) => new SP_SystemMessage(1240218, value0, value1);

        /// <summary>
        /// %0 evaded %1's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_OTHER_FRIENDLY_DODGE(string value0, string value1) => new SP_SystemMessage(1240219, value0, value1);

        /// <summary>
        /// [%SkillTarget] resisted [%SkillCaster]'s magic.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_RESISTED_MAGIC_OTHER_FRIENDLY(string skilltarget, string skillcaster) => new SP_SystemMessage(1240220, skilltarget, skillcaster);

        /// <summary>
        /// [%SkillTarget] is immune to [%SkillCaster]'s magic.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_IMMUNED_MAGIC_OTHER_FRIENDLY(string skilltarget, string skillcaster) => new SP_SystemMessage(1240221, skilltarget, skillcaster);

        /// <summary>
        /// [%SkillTarget] absorbed [%SkillCaster]'s magic.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_ABSORBED_OTHER_FRIENDLY(string skilltarget, string skillcaster) => new SP_SystemMessage(1240222, skilltarget, skillcaster);

        /// <summary>
        /// %0 inflicted %num2 damage on %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_OTHER_HOSTILE_ATTACK(string value0, int num2, string value1) => new SP_SystemMessage(1250000, value0, num2, value1);

        /// <summary>
        /// Critical Hit! %0 inflicted %num2 critical damage on %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_OTHER_HOSTILE_CRITICAL(string value0, int num2, string value1) => new SP_SystemMessage(1250001, value0, num2, value1);

        /// <summary>
        /// %0 blocked %1's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_OTHER_HOSTILE_BLOCK(string value0, string value1) => new SP_SystemMessage(1250217, value0, value1);

        /// <summary>
        /// %0 parried %1's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_OTHER_HOSTILE_PARRY(string value0, string value1) => new SP_SystemMessage(1250218, value0, value1);

        /// <summary>
        /// %0 evaded %1's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_OTHER_HOSTILE_DODGE(string value0, string value1) => new SP_SystemMessage(1250219, value0, value1);

        /// <summary>
        /// [%SkillTarget] resisted [%SkillCaster]'s magic.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_RESISTED_MAGIC_OTHER_HOSTILE(string skilltarget, string skillcaster) => new SP_SystemMessage(1250220, skilltarget, skillcaster);

        /// <summary>
        /// [%SkillTarget] is immune to [%SkillCaster]'s magic.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_IMMUNED_MAGIC_OTHER_HOSTILE(string skilltarget, string skillcaster) => new SP_SystemMessage(1250221, skilltarget, skillcaster);

        /// <summary>
        /// [%SkillTarget] absorbed [%SkillCaster]'s magic.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_ABSORBED_OTHER_HOSTILE(string skilltarget, string skillcaster) => new SP_SystemMessage(1250222, skilltarget, skillcaster);

        /// <summary>
        /// %0 inflicted %num2 damage on %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_OTHER_NPC_ATTACK(string value0, int num2, string value1) => new SP_SystemMessage(1260000, value0, num2, value1);

        /// <summary>
        /// Critical Hit! %0 inflicted %num2 critical damage on %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_OTHER_NPC_CRITICAL(string value0, int num2, string value1) => new SP_SystemMessage(1260001, value0, num2, value1);

        /// <summary>
        /// %0 blocked %1's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_OTHER_NPC_BLOCK(string value0, string value1) => new SP_SystemMessage(1260217, value0, value1);

        /// <summary>
        /// %0 parried %1's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_OTHER_NPC_PARRY(string value0, string value1) => new SP_SystemMessage(1260218, value0, value1);

        /// <summary>
        /// %0 evaded %1's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_OTHER_NPC_DODGE(string value0, string value1) => new SP_SystemMessage(1260219, value0, value1);

        /// <summary>
        /// [%SkillTarget] resisted [%SkillCaster]'s magic.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_RESISTED_MAGIC_OTHER_NPC(string skilltarget, string skillcaster) => new SP_SystemMessage(1260220, skilltarget, skillcaster);

        /// <summary>
        /// [%SkillTarget] is immune to [%SkillCaster]'s magic.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_IMMUNED_MAGIC_OTHER_NPC(string skilltarget, string skillcaster) => new SP_SystemMessage(1260221, skilltarget, skillcaster);

        /// <summary>
        /// [%SkillTarget] absorbed [%SkillCaster]'s magic.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_ABSORBED_OTHER_NPC(string skilltarget, string skillcaster) => new SP_SystemMessage(1260222, skilltarget, skillcaster);

        /// <summary>
        /// You do not have enough %0 necessary to use the skill.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_NOT_ENOUGH_ITEM(int nameId) => new SP_SystemMessage(1300018, new DescriptionId(nameId));

        /// <summary>
        /// You have not learned the %0 skill.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_NOT_LEARNED(string value0) => new SP_SystemMessage(1300020, value0);

        /// <summary>
        /// You cannot do that while you are %0.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_CANT_CAST(string value0) => new SP_SystemMessage(1300026, value0);

        /// <summary>
        /// You acquired the %0 title as a quest reward.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_GET_REWARD_TITLE(int nameId) => new SP_SystemMessage(1300035, new DescriptionId(nameId));

        /// <summary>
        /// %0 is running away.
        /// </summary>
        public static SP_SystemMessage STR_UI_COMBAT_NPC_FLEE(string value0) => new SP_SystemMessage(1300038, value0);

        /// <summary>
        /// %0 gives up the pursuit.
        /// </summary>
        public static SP_SystemMessage STR_UI_COMBAT_NPC_RETURN(int nameId) => new SP_SystemMessage(1300039, CalculateNameId(nameId));

        /// <summary>
        /// You have discovered [%subzone].
        /// </summary>
        public static SP_SystemMessage STR_UI_DISCOVERY_NEWZONE(string subzone) => new SP_SystemMessage(1300040, subzone);

        /// <summary>
        /// You cannot leave the group in %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_CANNOT_LEAVE_PARTY_DURING_PATH_FLYING(string value0) => new SP_SystemMessage(1300047, value0);

        /// <summary>
        /// You cannot use an item while %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_CANNOT_USE_ITEM_DURING_PATH_FLYING(int nameId) => new SP_SystemMessage(1300048, new DescriptionId(nameId));

        /// <summary>
        /// %0 gives up the attack.
        /// </summary>
        public static SP_SystemMessage STR_UI_COMBAT_NPC_RETURN_NOMOVE(string value0) => new SP_SystemMessage(1300049, value0);

        /// <summary>
        /// You learned %0 (Level %1).
        /// </summary>
        public static SP_SystemMessage STR_SKILL_LEARNED_NEW_SKILL(string value0, string value1) => new SP_SystemMessage(1300050, value0, value1);

        /// <summary>
        /// You stopped using %0.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_TOGGLE_SKILL_TURNED_OFF(string value0) => new SP_SystemMessage(1300051, value0);

        /// <summary>
        /// You stopped using %0 skill.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_MAINTAIN_SKILL_TURNED_OFF(string value0) => new SP_SystemMessage(1300053, value0);

        /// <summary>
        /// The %0 skill effect has been removed.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_ABSTATUS_SKILL_TURNED_OFF(string value0) => new SP_SystemMessage(1300055, value0);

        /// <summary>
        /// The %0 skill effect cannot be removed.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_ABSTATUS_SKILL_CAN_NOT_BE_TURNED_OFF_BY_TARGET(string value0) => new SP_SystemMessage(1300056, value0);

        /// <summary>
        /// The %0 skill effect cannot be removed.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_ABSTATUS_SKILL_CAN_NOT_BE_TURNED_OFF_BY_CASTOR(string value0) => new SP_SystemMessage(1300057, value0);

        /// <summary>
        /// You cured the altered state caused by %0 skill.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_TURN_OFF_ABNORMAL_STATUS(string value0) => new SP_SystemMessage(1300058, value0);

        /// <summary>
        /// The %0 skill was cancelled as %1 is already under a more powerful skill.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_CONFLICT_WITH_OTHER_SKILL(string value0, string value1) => new SP_SystemMessage(1300059, value0, value1);

        /// <summary>
        /// The %0 skill failed as there are already too many skills in effect.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_SLOT_FULL(string value0) => new SP_SystemMessage(1300070, value0);

        /// <summary>
        /// You cannot use the %0 skill in your current stance.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_CANT_CAST_THIS_SKILL_IN_CURRENT_STANCE(string value0) => new SP_SystemMessage(1300071, value0);

        /// <summary>
        /// %0 has reached level %1.
        /// </summary>
        public static SP_SystemMessage STR_ENSLAVE_PET_LEVEL_CHANGE(string value0, string value1) => new SP_SystemMessage(1300086, value0, value1);

        /// <summary>
        /// You cannot duel with %0.
        /// </summary>
        public static SP_SystemMessage STR_DUEL_PARTNER_INVALID(string value0) => new SP_SystemMessage(1300091, value0);

        /// <summary>
        /// %0 is already fighting a duel with another opponent.
        /// </summary>
        public static SP_SystemMessage STR_DUEL_PARTNER_IN_DUEL_ALREADY(string value0) => new SP_SystemMessage(1300092, value0);

        /// <summary>
        /// You challenged %0 to a duel.
        /// </summary>
        public static SP_SystemMessage STR_DUEL_REQUEST_TO_PARTNER(string value0) => new SP_SystemMessage(1300094, value0);

        /// <summary>
        /// %0 is answering another request and cannot respond.
        /// </summary>
        public static SP_SystemMessage STR_DUEL_CANT_REQUEST_WHEN_HE_IS_ASKED_QUESTION(string value0) => new SP_SystemMessage(1300095, value0);

        /// <summary>
        /// %0 declined your challenge.
        /// </summary>
        public static SP_SystemMessage STR_DUEL_HE_REJECT_DUEL(string value0) => new SP_SystemMessage(1300097, value0);

        /// <summary>
        /// You won the duel against %0.
        /// </summary>
        public static SP_SystemMessage STR_DUEL_YOU_WIN(string value0) => new SP_SystemMessage(1300098, value0);

        /// <summary>
        /// You lost the duel against %0.
        /// </summary>
        public static SP_SystemMessage STR_DUEL_YOU_LOSE(string value0) => new SP_SystemMessage(1300099, value0);

        /// <summary>
        /// The duel with %0 ended due to the time limit.
        /// </summary>
        public static SP_SystemMessage STR_DUEL_TIMEOUT(string value0) => new SP_SystemMessage(1300100, value0);

        /// <summary>
        /// You are too far from %0 to start a duel.
        /// </summary>
        public static SP_SystemMessage STR_DUEL_PARTNER_TOO_FAR_FOR_START(string value0) => new SP_SystemMessage(1300101, value0);

        /// <summary>
        /// The duel with %0 ended due to the time limit.
        /// </summary>
        public static SP_SystemMessage STR_DUEL_TIMEOUT_WITHOUT_PARTNER(string value0) => new SP_SystemMessage(1300104, value0);

        /// <summary>
        /// %0 is running away.
        /// </summary>
        public static SP_SystemMessage STR_UI_COMBAT_NPC_FLEE_ORG(string value0) => new SP_SystemMessage(1300132, value0);

        /// <summary>
        /// %0 gives up the pursuit.
        /// </summary>
        public static SP_SystemMessage STR_UI_COMBAT_NPC_RETURN_ORG(string value0) => new SP_SystemMessage(1300133, value0);

        /// <summary>
        /// %0 has withdrawn the challenge for a duel.
        /// </summary>
        public static SP_SystemMessage STR_DUEL_REQUESTER_WITHDRAW_REQUEST(string value0) => new SP_SystemMessage(1300134, value0);

        /// <summary>
        /// You have withdrawn the challenge to %0 for a duel.
        /// </summary>
        public static SP_SystemMessage STR_DUEL_WITHDRAW_REQUEST(string value0) => new SP_SystemMessage(1300135, value0);

        /// <summary>
        /// A duel between %0 and %1 has started.
        /// </summary>
        public static SP_SystemMessage STR_DUEL_START_BROADCAST(string value0, string value1) => new SP_SystemMessage(1300136, value0, value1);

        /// <summary>
        /// %0 defeated %1 in a duel.
        /// </summary>
        public static SP_SystemMessage STR_DUEL_STOP_BROADCAST(string value0, string value1) => new SP_SystemMessage(1300137, value0, value1);

        /// <summary>
        /// The duel between %0 and %1 was a draw.
        /// </summary>
        public static SP_SystemMessage STR_DUEL_TIMEOUT_BROADCAST(string value0, string value1) => new SP_SystemMessage(1300138, value0, value1);

        /// <summary>
        /// The duel ends in %0 seconds.
        /// </summary>
        public static SP_SystemMessage STR_DUEL_TIMEOUT_NOTIFY(string value0) => new SP_SystemMessage(1300139, value0);

        /// <summary>
        /// You cannot request a duel to %0 as the player is currently busy.
        /// </summary>
        public static SP_SystemMessage STR_DUEL_START_OTHER_IS_BUSY(string value0) => new SP_SystemMessage(1300140, value0);

        /// <summary>
        /// You have cancelled using the item.
        /// </summary>
        public static SP_SystemMessage STR_ITEM_CANCELED(int id) => new SP_SystemMessage(1300427, new DescriptionId(id));

        /// <summary>
        /// %0 has logged out.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ASK_OTHER_HAS_LOGOUT(string value0) => new SP_SystemMessage(1300148, value0);

        /// <summary>
        /// %0 has become the new group leader.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_HE_IS_NEW_LEADER(string value0) => new SP_SystemMessage(1300154, value0);

        /// <summary>
        /// %0 has declined your invitation.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_HE_REJECT_INVITATION(string value0) => new SP_SystemMessage(1300161, value0);

        /// <summary>
        /// %0 has left your group.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_HE_LEAVE_PARTY(string value0) => new SP_SystemMessage(1300168, value0);

        /// <summary>
        /// %0 is already a member of another group.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_HE_IS_ALREADY_MEMBER_OF_OTHER_PARTY(string value0) => new SP_SystemMessage(1300169, value0);

        /// <summary>
        /// %0 is already a member of your group.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_HE_IS_ALREADY_MEMBER_OF_OUR_PARTY(string value0) => new SP_SystemMessage(1300170, value0);

        /// <summary>
        /// You have invited %0 to join your group.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_INVITED_HIM(string value0) => new SP_SystemMessage(1300173, value0);

        /// <summary>
        /// Currently, %0 cannot accept your group invitation.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_CANT_INVITE_WHEN_HE_IS_ASKED_QUESTION(string value0) => new SP_SystemMessage(1300174, value0);

        /// <summary>
        /// %0 has been disconnected.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_HE_BECOME_OFFLINE(string value0) => new SP_SystemMessage(1300175, value0);

        /// <summary>
        /// %0 has been offline for too long and is automatically excluded from the
        /// group.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_HE_BECOME_OFFLINE_TIMEOUT(string value0) => new SP_SystemMessage(1300176, value0);

        /// <summary>
        /// %0 has been kicked out of your group.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_HE_IS_BANISHED(string value0) => new SP_SystemMessage(1300177, value0);

        /// <summary>
        /// %0 rolled the dice and got a %num1.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ITEM_DICE(string value0, int num1) => new SP_SystemMessage(1300182, value0, num1);

        /// <summary>
        /// %0 rolled the dice and got a %num1 (max. %num2).
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ITEM_DICE_CUSTOM(string value0, int num1, int num2) => new SP_SystemMessage(1300187, value0, num1, num2);

        /// <summary>
        /// You have invited %0's group to the alliance.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_INVITED_HIS_PARTY(string value0) => new SP_SystemMessage(1300189, value0);

        /// <summary>
        /// %0 has declined your invitation to join the alliance.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_HE_REJECT_INVITATION(string value0) => new SP_SystemMessage(1300190, value0);

        /// <summary>
        /// Currently, %0 cannot accept your invitation to join the alliance.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_CANT_INVITE_WHEN_HE_IS_ASKED_QUESTION(string value0) => new SP_SystemMessage(1300191, value0);

        /// <summary>
        /// %0 is already a member of another alliance.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_HE_IS_ALREADY_MEMBER_OF_OTHER_ALLIANCE(string value0) => new SP_SystemMessage(1300192, value0);

        /// <summary>
        /// %0 is already a member of your alliance.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_HE_IS_ALREADY_MEMBER_OF_OUR_ALLIANCE(string value0) => new SP_SystemMessage(1300193, value0);

        /// <summary>
        /// You cannot invite %0 to the alliance as he or she is not a group leader.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_CAN_NOT_INVITE_HIM_HE_IS_NOT_PARTY_LEADER(string value0) => new SP_SystemMessage(1300194, value0);

        /// <summary>
        /// You cannot invite %0 to the alliance.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_CAN_NOT_INVITE_HIM(string value0) => new SP_SystemMessage(1300195, value0);

        /// <summary>
        /// %0's group has left the alliance.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_HIS_PARTY_LEAVE_ALLIANCE(string value0) => new SP_SystemMessage(1300199, value0);

        /// <summary>
        /// %0 has left the alliance.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_HE_LEAVED_PARTY(string value0) => new SP_SystemMessage(1300202, value0);

        /// <summary>
        /// %0 has been offline for too long and has been automatically kicked out of
        /// the group and the alliance.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_HE_LEAVED_PARTY_OFFLINE_TIMEOUT(string value0) => new SP_SystemMessage(1300203, value0);

        /// <summary>
        /// %0 has been kicked out of the group and thus the alliance.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_HE_IS_BANISHED(string value0) => new SP_SystemMessage(1300204, value0);

        /// <summary>
        /// %0 has become the new group leader.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_HE_BECOME_PARTY_LEADER(string value0) => new SP_SystemMessage(1300205, value0);

        /// <summary>
        /// %0 has already requested the item distribution method to be changed.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_CHANGE_LOOT_PROCESSING_HIS_REQUEST(string value0) => new SP_SystemMessage(1300208, value0);

        /// <summary>
        /// %0 denied %1's request to change the item distribution method.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_CHANGE_LOOT_HE_DENIED_HIS_ASK(string value0, string value1) => new SP_SystemMessage(1300210, value0, value1);

        /// <summary>
        /// %0's request to change the item distribution method has been denied.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_CHANGE_LOOT_HE_DENIED_MY_ASK(string value0) => new SP_SystemMessage(1300211, value0);

        /// <summary>
        /// %0's request to change the item distribution method timed out.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_CHANGE_LOOT_TIMEOUT(string value0) => new SP_SystemMessage(1300213, value0);

        /// <summary>
        /// You asked the alliance Captain for permission to pick up %0.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_PICKUP_ITEM_ASK_SUBMITTED(string value0) => new SP_SystemMessage(1300214, value0);

        /// <summary>
        /// Your request for permission to pick up %0 is being processed.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_PICKUP_ITEM_PROCESSING_YOUR_REQUEST(string value0) => new SP_SystemMessage(1300215, value0);

        /// <summary>
        /// %0's request for permission to pick up %1 was approved.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_PICKUP_ITEM_ALL_ACCEPT_HIM(string value0, string value1) => new SP_SystemMessage(1300216, value0, value1);

        /// <summary>
        /// %0 denied %1's request for permission to pick up %2.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_PICKUP_ITEM_HE_DENIED(string value0, string value1, string value2) => new SP_SystemMessage(1300217, value0, value1, value2);

        /// <summary>
        /// %0 denied your request for permission to pick up %1.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_PICKUP_ITEM_HE_DENIED_MY_ASK(string value0, string value1) => new SP_SystemMessage(1300218, value0, value1);

        /// <summary>
        /// %0's request for permission to pick up %1 timed out.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_PICKUP_ITEM_TIMEOUT(string value0, string value1) => new SP_SystemMessage(1300219, value0, value1);

        /// <summary>
        /// %0 has been disconnected.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_HE_BECOME_OFFLINE(string value0) => new SP_SystemMessage(1300222, value0);

        /// <summary>
        /// The %0 Legion has been created.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_CREATED(string value0) => new SP_SystemMessage(1300235, value0);

        /// <summary>
        /// %0 has left the Legion.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_LEAVE_HE_LEFT(string value0) => new SP_SystemMessage(1300240, value0);

        /// <summary>
        /// You have left the %0 Legion.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_LEAVE_DONE(string value0) => new SP_SystemMessage(1300241, value0);

        /// <summary>
        /// You have been kicked out of the %0 Legion.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_BANISHIED_FROM_GUILD_BY_HIM(string value0) => new SP_SystemMessage(1300246, value0);

        /// <summary>
        /// %0 kicked %1 out of the Legion.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_BANSIH_HE_BANISHED_HIM(string value0, string value1) => new SP_SystemMessage(1300247, value0, value1);

        /// <summary>
        /// %0 is not a member of your Legion.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_BANISH_HE_IS_NOT_MY_GUILD_MEMBER(string value0) => new SP_SystemMessage(1300248, value0);

        /// <summary>
        /// %0 is already a member of your Legion.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_INVITE_HE_IS_MY_GUILD_MEMBER(string value0) => new SP_SystemMessage(1300255, value0);

        /// <summary>
        /// %0 is a member of another Legion.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_INVITE_HE_IS_OTHER_GUILD_MEMBER(string value0) => new SP_SystemMessage(1300256, value0);

        /// <summary>
        /// You have sent a Legion invitation to %0.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_INVITE_SENT_INVITE_MSG_TO_HIM(string value0) => new SP_SystemMessage(1300258, value0);

        /// <summary>
        /// %0 has declined your Legion invitation.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_INVITE_HE_REJECTED_INVITATION(string value0) => new SP_SystemMessage(1300259, value0);

        /// <summary>
        /// %0 has joined your Legion.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_INVITE_HE_JOINED(string value0) => new SP_SystemMessage(1300260, value0);

        /// <summary>
        /// %0 is not a member of your Legion.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_CHANGE_MEMBER_RANK_HE_IS_NOT_MY_GUILD_MEMBER(string value0) => new SP_SystemMessage(1300265, value0);

        /// <summary>
        /// %0 has become the Legion Brigade General.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_CHANGE_MEMBER_RANK_DONE_1_GUILD_MASTER(string value0) => new SP_SystemMessage(1300266, value0);

        /// <summary>
        /// %0 has become a Legion Centurion.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_CHANGE_MEMBER_RANK_DONE_2_GUILD_OFFICER(string value0) => new SP_SystemMessage(1300267, value0);

        /// <summary>
        /// %0 has become a Legionary.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_CHANGE_MEMBER_RANK_DONE_3_GUILD_MEMBER(string value0) => new SP_SystemMessage(1300268, value0);

        /// <summary>
        /// %0 is not a member of your Legion.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_CHANGE_MASTER_NOT_MY_GUILD_MEMBER(string value0) => new SP_SystemMessage(1300272, value0);

        /// <summary>
        /// %0 has become the Legion Brigade General.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_CHANGE_MASTER_DONE(string value0) => new SP_SystemMessage(1300273, value0);

        /// <summary>
        /// Legion Information: %0
        /// </summary>
        public static SP_SystemMessage STR_GUILD_INTRO(string value0) => new SP_SystemMessage(1300285, value0);

        /// <summary>
        /// The %0 Legion has been disbanded.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_DISPERSE_DONE(string value0) => new SP_SystemMessage(1300302, value0);

        /// <summary>
        /// The Brigade General has requested to disband the Legion. The expected
        /// time of disbanding is %DATETIME0.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_DISPERSE_REQUESTED(string datetime0) => new SP_SystemMessage(1300303, datetime0);

        /// <summary>
        /// Time remaining until disbanding: %DURATIONDAY0
        /// </summary>
        public static SP_SystemMessage STR_GUILD_DISPERSE_TIME(string durationday0) => new SP_SystemMessage(1300308, durationday0);

        /// <summary>
        /// %0 is not a member of your Legion.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_CHANGE_MEMBER_NICKNAME_HE_IS_NOT_MY_GUILD_MEMBER(string value0) => new SP_SystemMessage(1300314, value0);

        /// <summary>
        /// You need to complete the %0 legion task to level up the legion.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_LEVEL_UP_CHALLENGE_TASK(int currentLevel) => new SP_SystemMessage(904452, currentLevel);

        /// <summary>
        /// Your Legion is now at level %0.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_CHANGE_LEVEL_DONE(string value0) => new SP_SystemMessage(1300320, value0);

        /// <summary>
        /// You nominated %0 as the next Legion Brigade General.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_CHANGE_MASTER_SENT_OFFER_MSG_TO_HIM(string value0) => new SP_SystemMessage(1300330, value0);

        /// <summary>
        /// %0 has declined to become the Legion Brigade General.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_CHANGE_MASTER_HE_DECLINE_YOUR_OFFER(string value0) => new SP_SystemMessage(1300332, value0);

        /// <summary>
        /// %0 does not sell items.
        /// </summary>
        public static SP_SystemMessage STR_BUY_SELL_HE_DOES_NOT_SELL_ITEM(string value0) => new SP_SystemMessage(1300336, value0);

        /// <summary>
        /// %0 does not buy items.
        /// </summary>
        public static SP_SystemMessage STR_BUY_SELL_HE_DOES_NOT_BUY_ITEM(string value0) => new SP_SystemMessage(1300337, value0);

        /// <summary>
        /// %0 is not an item that can be sold.
        /// </summary>
        public static SP_SystemMessage STR_BUY_SELL_ITEM_CAN_NOT_BE_SELLED_TO_NPC(int aionId) => new SP_SystemMessage(1300344, new DescriptionId(aionId));

        /// <summary>
        /// You sent a trade message to %0.
        /// </summary>
        public static SP_SystemMessage STR_EXCHANGE_ASKED_EXCHANGE_TO_HIM(string value0) => new SP_SystemMessage(1300353, value0);

        /// <summary>
        /// %0 declined your trade offer.
        /// </summary>
        public static SP_SystemMessage STR_EXCHANGE_HE_REJECTED_EXCHANGE(string value0) => new SP_SystemMessage(1300354, value0);

        /// <summary>
        /// %0 cannot trade at the moment.
        /// </summary>
        public static SP_SystemMessage STR_EXCHANGE_CANT_ASK_WHEN_HE_IS_ASKED_QUESTION(string value0) => new SP_SystemMessage(1300356, value0);

        /// <summary>
        /// %0 is not a tradable item.
        /// </summary>
        public static SP_SystemMessage STR_EXCHANGE_ITEM_CANNOT_BE_EXCHANGED(string value0) => new SP_SystemMessage(1300358, value0);

        /// <summary>
        /// You cannot trade as the target already has the limited possession item
        /// %0.
        /// </summary>
        public static SP_SystemMessage STR_EXCHANGE_CANT_EXCHANGE_PARTNER_HAS_LORE_ITEM(string value0) => new SP_SystemMessage(1300360, value0);

        /// <summary>
        /// You cannot use the selected item until you reach the %0 rank.
        /// </summary>
        public static SP_SystemMessage STR_CANNOT_USE_ITEM_INVALID_RANK(int value0) => new SP_SystemMessage(1300370, new DescriptionId(value0));
       
        /// <summary>
        /// You cannot use %1 until you reach level %0.
        /// </summary>
        public static SP_SystemMessage STR_CANNOT_USE_ITEM_TOO_LOW_LEVEL_MUST_BE_THIS_LEVEL(int value1, int value0) => new SP_SystemMessage(1300372, value0, new DescriptionId(value1));

        /// <summary>
        /// You cannot discard %0.
        /// </summary>
        public static SP_SystemMessage STR_UNBREAKABLE_ITEM(int nameId) => new SP_SystemMessage(1300381, new DescriptionId(nameId));

        /// <summary>
        /// %0 is currently refusing to accept items.
        /// </summary>
        public static SP_SystemMessage STR_IS_NOT_WILLING_TO_RECEIVE(string value0) => new SP_SystemMessage(1300382, value0);

        /// <summary>
        /// The boost effect of the %1 skill was activated by equipping %0%.
        /// </summary>
        public static SP_SystemMessage STR_MSG_SKILL_ENCAHNT_ABLE_EQUIPED(int itemDescId, int skillNameId) => new SP_SystemMessage(1403286, new DescriptionId(itemDescId), new DescriptionId(skillNameId));

        /// <summary>
        /// The boost effect of the %1 skill was removed because %0% was discarded.
        /// </summary>
        public static SP_SystemMessage STR_MSG_SKILL_ENCAHNT_DISABLE_UNEQUIPED(int itemDescId, int skillNameId) => new SP_SystemMessage(1403287, new DescriptionId(itemDescId), new DescriptionId(skillNameId));

        /// <summary>
        /// You ate %0.
        /// </summary>
        public static SP_SystemMessage STR_EAT(string value0) => new SP_SystemMessage(1300385, value0);

        /// <summary>
        /// You cannot equip %0.
        /// </summary>
        public static SP_SystemMessage STR_CANT_EQUIP(string value0) => new SP_SystemMessage(1300386, value0);

        /// <summary>
        /// You do not buy %0.
        /// </summary>
        public static SP_SystemMessage STR_SELL_TO_NPC_NO_INTEREST_IN(string value0) => new SP_SystemMessage(1300387, value0);

        /// <summary>
        /// %0 cannot be discarded.
        /// </summary>
        public static SP_SystemMessage STR_ITEM_CANNOT_BE_DROPPED(string value0) => new SP_SystemMessage(1300389, value0);

        /// <summary>
        /// %0 cannot be given to others.
        /// </summary>
        public static SP_SystemMessage STR_ITEM_CANNOT_BE_GIVEN(string value0) => new SP_SystemMessage(1300390, value0);

        /// <summary>
        /// %0 gave you %1.
        /// </summary>
        public static SP_SystemMessage STR_GIVE_ITEM_TO_YOU(string value0, string value1) => new SP_SystemMessage(1300391, value0, value1);

        /// <summary>
        /// You cannot use %0.
        /// </summary>
        public static SP_SystemMessage STR_CANT_USE_ITEM(int nameId) => new SP_SystemMessage(1300393, new DescriptionId(nameId));

        /// <summary>
        /// You cannot use %0 as you have already used it to its maximum usage count.
        /// </summary>
        public static SP_SystemMessage STR_CANT_USE_ITEM_OUT_OF_USABLE_COUNT(string value0) => new SP_SystemMessage(1300394, value0);

        /// <summary>
        /// You cannot use %0 to the maximum usage count as the item is currently
        /// equipped.
        /// </summary>
        public static SP_SystemMessage STR_CANT_USE_WORN_ITEM_OUT_OF_USABLE_COUNT(string value0) => new SP_SystemMessage(1300395, value0);

        /// <summary>
        /// You have acquired %0.
        /// </summary>
        public static SP_SystemMessage STR_GET_ITEM(string value0) => new SP_SystemMessage(1300396, value0);

        /// <summary>
        /// You have equipped the Stigma Stone and acquired the %0 skill (Level %1).
        /// </summary>
        public static SP_SystemMessage STR_STIGMA_YOU_CAN_USE_THIS_SKILL_BY_STIGMA_STONE(string value0, string value1) => new SP_SystemMessage(1300401, value0, value1);

        /// <summary>
        /// You have removed the Stigma Stone, but you can still use the %0 skill
        /// (Level %1) as you are equipped with another stone.
        /// </summary>
        public static SP_SystemMessage STR_STIGMA_AFTER_UNEQUIP_STONE_YOU_CAN_USE_THIS_SKILL_LEVEL_BY_OTHER_STONE(string value0, string value1) => new SP_SystemMessage(1300402, value0, value1);

        /// <summary>
        /// You have removed the Stigma Stone and can no longer use the %0 skill.
        /// </summary>
        public static SP_SystemMessage STR_STIGMA_YOU_CANNOT_USE_THIS_SKILL_AFTER_UNEQUIP_STIGMA_STONE(int nameId) => new SP_SystemMessage(1300403, new DescriptionId(nameId));

        /// <summary>
        /// You need %0 Stigma Shard(s) to equip this Stone.
        /// </summary>
        public static SP_SystemMessage STR_STIGMA_CANNT_EQUIP_STONE_OUT_OF_AVAILABLE_STIGMA_POINT(string value0) => new SP_SystemMessage(1300406, value0);

        /// <summary>
        /// You cannot equip that Stigma Stone because you have not learned the %0
        /// skill.
        /// </summary>
        public static SP_SystemMessage STR_STIGMA_CANNT_EQUIP_STONE_YOU_DO_NOT_HAVE_THIS_SKILL(string value0) => new SP_SystemMessage(1300407, value0);

        /// <summary>
        /// %0 cannot be equipped as its rank exceeds the maximum rank of the Stigma
        /// slot.
        /// </summary>
        public static SP_SystemMessage STR_STIGMA_TOO_HIGH_STONE_RANK_FOR_SLOT(string value0) => new SP_SystemMessage(1300409, value0);

        /// <summary>
        /// You cannot remove the Stigma Stone because %1 is a prerequisite for the
        /// %0th Stigma Stone.
        /// </summary>
        public static SP_SystemMessage STR_STIGMA_CANNT_UNEQUIP_STONE_OTHER_STONE_NEED_ITS_SKILL(string value1, string value0) => new SP_SystemMessage(1300410, value1, value0);

        /// <summary>
        /// You have spent %num0sp.
        /// </summary>
        public static SP_SystemMessage STR_STIGMA_EXHAUST(int num0sp) => new SP_SystemMessage(1300411, num0sp);

        /// <summary>
        /// %num0sp has been returned to you.
        /// </summary>
        public static SP_SystemMessage STR_STIGMA_RETURN(int num0sp) => new SP_SystemMessage(1300412, num0sp);

        /// <summary>
        /// You can no longer use the %0 skill acquired through the Stigma Stone.
        /// </summary>
        public static SP_SystemMessage STR_STIGMA_NOT_USABLE_SKILL(string value0) => new SP_SystemMessage(1300414, value0);

        /// <summary>
        /// You cannot have this item as you already have the limited possession item
        /// %0%.
        /// </summary>
        public static SP_SystemMessage STR_CAN_NOT_GET_LORE_ITEM(int nameId) => new SP_SystemMessage(1300422, new DescriptionId(nameId));

        /// <summary>
        /// You have used %0.
        /// </summary>
        public static SP_SystemMessage STR_USE_ITEM(int nameId) => new SP_SystemMessage(1300423, new DescriptionId(nameId));

        /// <summary>
        /// %0 has been destroyed.
        /// </summary>
        public static SP_SystemMessage STR_BREAK_ITEM(string value0) => new SP_SystemMessage(1300424, value0);

        /// <summary>
        /// %0 spaces have been added to your cube.
        /// </summary>
        public static SP_SystemMessage STR_EXTEND_INVENTORY_SIZE_EXTENDED(string value0) => new SP_SystemMessage(1300431, value0);

        /// <summary>
        /// %0 spaces have been added to your personal warehouse.
        /// </summary>
        public static SP_SystemMessage STR_EXTEND_CHAR_WAREHOUSE_SIZE_EXTENDED(string value0) => new SP_SystemMessage(1300433, value0);

        /// <summary>
        /// %0 spaces have been added to your account warehouse.
        /// </summary>
        public static SP_SystemMessage STR_EXTEND_ACCOUNT_WAREHOUSE_SIZE_EXTENDED(string value0) => new SP_SystemMessage(1300435, value0);

        /// <summary>
        /// %0 can only upgrade cubes of level %1 or higher.
        /// </summary>
        public static SP_SystemMessage STR_EXTEND_INVENTORY_CANT_EXTEND_DUE_TO_MINIMUM_EXTEND_LEVEL_BY_THIS_NPC(string value0, string value1) => new SP_SystemMessage(1300436, value0, value1);

        /// <summary>
        /// %0 can only upgrade cubes to level %1.
        /// </summary>
        public static SP_SystemMessage STR_EXTEND_INVENTORY_CANT_EXTEND_MORE_DUE_TO_MAXIMUM_EXTEND_LEVEL_BY_THIS_NPC(string value0, string value1) => new SP_SystemMessage(1300437, value0, value1);

        /// <summary>
        /// %0 can only upgrade private warehouses of level %1 or higher.
        /// </summary>
        public static SP_SystemMessage STR_EXTEND_CHAR_WAREHOUSE_CANT_EXTEND_DUE_TO_MINIMUM_EXTEND_LEVEL_BY_THIS_NPC(string value0, string value1) => new SP_SystemMessage(1300438, value0, value1);

        /// <summary>
        /// %0 can only upgrade warehouses to level %1.
        /// </summary>
        public static SP_SystemMessage STR_EXTEND_CHAR_WAREHOUSE_CANT_EXTEND_MORE_DUE_TO_MAXIMUM_EXTEND_LEVEL_BY_THIS_NPC(string value0, string value1) => new SP_SystemMessage(1300439, value0, value1);

        /// <summary>
        /// %0 can only upgrade warehouses of level %1 or higher.
        /// </summary>
        public static SP_SystemMessage STR_EXTEND_ACCOUNT_WAREHOUSE_CANT_EXTEND_DUE_TO_MINIMUM_EXTEND_LEVEL_BY_THIS_NPC(string value0, string value1) => new SP_SystemMessage(1300440, value0, value1);

        /// <summary>
        /// %0 can only upgrade warehouses to level %1.
        /// </summary>
        public static SP_SystemMessage STR_EXTEND_ACCOUNT_WAREHOUSE_CANT_EXTEND_MORE_DUE_TO_MAXIMUM_EXTEND_LEVEL_BY_THIS_NPC(string value0, string value1) => new SP_SystemMessage(1300441, value0, value1);

        /// <summary>
        /// %0 is not an extractable item.
        /// </summary>
        public static SP_SystemMessage STR_DECOMPOSE_ITEM_IT_CAN_NOT_BE_DECOMPOSED(string value0) => new SP_SystemMessage(1300446, value0);

        /// <summary>
        /// You have failed to extract from %0.
        /// </summary>
        public static SP_SystemMessage STR_DECOMPOSE_ITEM_FAILED(int value0) => new SP_SystemMessage(1300448, new DescriptionId(value0));

        /// <summary>
        /// You have successfully extracted from %0.
        /// </summary>
        public static SP_SystemMessage STR_DECOMPOSE_ITEM_SUCCEED(int value0) => new SP_SystemMessage(1300449, new DescriptionId(value0));

        /// <summary>
        /// You have cancelled the extraction from %0.
        /// </summary>
        public static SP_SystemMessage STR_DECOMPOSE_ITEM_CANCELED(int nameId) => new SP_SystemMessage(1300450, new DescriptionId(nameId));

        /// <summary>
        /// You cannot extract item in %0.
        /// </summary>
        public static SP_SystemMessage STR_DECOMPOSE_ITEM_INVALID_STANCE(int value0) => new SP_SystemMessage(1300451, new DescriptionId(value0));

        /// <summary>
        /// %0 cannot be enchanted.
        /// </summary>
        public static SP_SystemMessage STR_ENCHANT_ITEM_IT_CAN_NOT_BE_ENCHANTED(int value0) => new SP_SystemMessage(1300453, new DescriptionId(value0));

        /// <summary>
        /// %0 cannot be enchanted any more.
        /// </summary>
        public static SP_SystemMessage STR_ENCHANT_ITEM_IT_CAN_NOT_BE_ENCHANTED_MORE_TIME(int nameId) => new SP_SystemMessage(1300454, new DescriptionId(nameId));

        /// <summary>
        /// You have successfully enchanted %0.
        /// </summary>
        public static SP_SystemMessage STR_ENCHANT_ITEM_SUCCEED(int nameId) => new SP_SystemMessage(1300455, new DescriptionId(nameId));

        /// <summary>
        /// You have failed to enchant %0.
        /// </summary>
        public static SP_SystemMessage STR_ENCHANT_ITEM_FAILED(int nameId) => new SP_SystemMessage(1300456, new DescriptionId(nameId));

        /// <summary>
        /// You successfully enchanted %0 by +%num1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ENCHANT_ITEM_SUCCEED_NEW(int nameId, int value0) => new SP_SystemMessage(1401681, new DescriptionId(nameId), value0);

        /// <summary>
        /// You have cancelled the enchanting of %0.
        /// </summary>
        public static SP_SystemMessage STR_ENCHANT_ITEM_CANCELED(int nameId) => new SP_SystemMessage(1300457, new DescriptionId(nameId));

        /// <summary>
        /// You cannot enchant items in %0.
        /// </summary>
        public static SP_SystemMessage STR_ENCHANT_ITEM_INVALID_STANCE(string value0) => new SP_SystemMessage(1300458, value0);

        /// <summary>
        /// %0 cannot be socketed with manastones.
        /// </summary>
        public static SP_SystemMessage STR_GIVE_ITEM_OPTION_IT_CAN_NOT_BE_GIVEN_OPTION(string value0) => new SP_SystemMessage(1300460, value0);

        /// <summary>
        /// %0 cannot be socketed with Manastone.
        /// </summary>
        public static SP_SystemMessage STR_GIVE_ITEM_OPTION_IT_CAN_NOT_BE_GIVEN_OPTION_MORE_TIME(string value0) => new SP_SystemMessage(1300461, value0);

        /// <summary>
        /// You have succeeded in the manastone socketing of %0.
        /// </summary>
        public static SP_SystemMessage STR_GIVE_ITEM_OPTION_SUCCEED(int itemNameId) => new SP_SystemMessage(1300462, new DescriptionId(itemNameId));

        /// <summary>
        /// You have failed in the manastone socketing of %0.
        /// </summary>
        public static SP_SystemMessage STR_GIVE_ITEM_OPTION_FAILED(int itemNameId) => new SP_SystemMessage(1300463, new DescriptionId(itemNameId));

        /// <summary>
        /// You have cancelled the manastone socketing of %0.
        /// </summary>
        public static SP_SystemMessage STR_GIVE_ITEM_OPTION_CANCELED(int itemNameId) => new SP_SystemMessage(1300464, new DescriptionId(itemNameId));

        /// <summary>
        /// All manastones that were socketed in %0 have disappeared.
        /// </summary>
        public static SP_SystemMessage STR_GIVE_ITEM_OPTION_ALL_OPTION_REMOVED(string value0) => new SP_SystemMessage(1300465, value0);

        /// <summary>
        /// You cannot socket manastones while %0.
        /// </summary>
        public static SP_SystemMessage STR_GIVE_ITEM_OPTION_INVALID_STANCE(string value0) => new SP_SystemMessage(1300466, value0);

        /// <summary>
        /// Manastone socketing / removal is not possible for the item %0.
        /// </summary>
        public static SP_SystemMessage STR_REMOVE_ITEM_OPTION_IT_CAN_NOT_BE_GIVEN_OPTION(string value0) => new SP_SystemMessage(1300469, value0);

        /// <summary>
        /// %0 is not socketed with a manastone.
        /// </summary>
        public static SP_SystemMessage STR_REMOVE_ITEM_OPTION_NO_OPTION_TO_REMOVE(string value0) => new SP_SystemMessage(1300470, value0);

        /// <summary>
        /// The target slot on %0 is not socketed with a manastone.
        /// </summary>
        public static SP_SystemMessage STR_REMOVE_ITEM_OPTION_INVALID_OPTION_SLOT_NUMBER(string value0) => new SP_SystemMessage(1300471, value0);

        /// <summary>
        /// You do not have enough Kinah to remove the manastone from %0.
        /// </summary>
        public static SP_SystemMessage STR_REMOVE_ITEM_OPTION_NOT_ENOUGH_GOLD(long price) => new SP_SystemMessage(1300472, price);

        /// <summary>
        /// You have removed the manastone from %0.
        /// </summary>
        public static SP_SystemMessage STR_REMOVE_ITEM_OPTION_SUCCEED(int nameId) => new SP_SystemMessage(1300473, new DescriptionId(nameId));

        /// <summary>
        /// You cannot remove manastones from items in %0.
        /// </summary>
        public static SP_SystemMessage STR_REMOVE_ITEM_OPTION_INVALID_STANCE(string value0) => new SP_SystemMessage(1300474, value0);

        /// <summary>
        /// The appearance of %0 cannot be modified.
        /// </summary>
        public static SP_SystemMessage STR_CHANGE_ITEM_SKIN_NOT_SKIN_CHANGABLE_ITEM(string value0) => new SP_SystemMessage(1300478, value0);

        /// <summary>
        /// The appearance of %0 cannot be modified into %1 and vice versa as they
        /// are different types of item.
        /// </summary>
        public static SP_SystemMessage STR_CHANGE_ITEM_SKIN_NOT_SAME_EQUIP_SLOT(string value0, string value1) => new SP_SystemMessage(1300479, value0, value1);

        /// <summary>
        /// The appearance of %0 cannot be modified into %1 and vice versa as they
        /// are different type of items.
        /// </summary>
        public static SP_SystemMessage STR_CHANGE_ITEM_SKIN_NOT_COMPATIBLE(int nameId, int nameId2) => new SP_SystemMessage(1300480, new DescriptionId(nameId), new DescriptionId(nameId));

        /// <summary>
        /// You do not have enough Kinah to modify the appearance of %0.
        /// </summary>
        public static SP_SystemMessage STR_CHANGE_ITEM_SKIN_NOT_ENOUGH_GOLD(int nameId) => new SP_SystemMessage(1300481, new DescriptionId(nameId));

        /// <summary>
        /// You have failed to modify the appearance of the item as you could not
        /// remove the skin item %0.
        /// </summary>
        public static SP_SystemMessage STR_CHANGE_ITEM_SKIN_CAN_NOT_REMOVE_SKIN_ITEM(string value0) => new SP_SystemMessage(1300482, value0);

        /// <summary>
        /// You have modified the appearance of %0.
        /// </summary>
        public static SP_SystemMessage STR_CHANGE_ITEM_SKIN_SUCCEED(int nameId) => new SP_SystemMessage(1300483, new DescriptionId(nameId));

        /// <summary>
        /// You cannot modify the appearance of items in %0.
        /// </summary>
        public static SP_SystemMessage STR_CHANGE_ITEM_SKIN_INVALID_STANCE(string value0) => new SP_SystemMessage(1300484, value0);

        /// <summary>
        /// You have successfully soul-bound %0.
        /// </summary>
        public static SP_SystemMessage STR_SOUL_BOUND_ITEM_SUCCEED(int value0) => new SP_SystemMessage(1300485, new DescriptionId(value0));

        /// <summary>
        /// You have failed to soul-bind %0.
        /// </summary>
        public static SP_SystemMessage STR_SOUL_BOUND_ITEM_FAILED(string value0) => new SP_SystemMessage(1300486, value0);

        /// <summary>
        /// You cancelled the soul-binding of %0.
        /// </summary>
        public static SP_SystemMessage STR_SOUL_BOUND_ITEM_CANCELED(int value0) => new SP_SystemMessage(1300487, new DescriptionId(value0));

        /// <summary>
        /// You cannot soul-bind an item while %0.
        /// </summary>
        public static SP_SystemMessage STR_SOUL_BOUND_INVALID_STANCE(int value0) => new SP_SystemMessage(1300489, new DescriptionId(value0));

        /// <summary>
        /// %0 is not an item you can add ability to.
        /// </summary>
        public static SP_SystemMessage STR_GIVE_ITEM_PROC_NOT_PROC_GIVABLE_ITEM(string value0) => new SP_SystemMessage(1300504, value0);

        /// <summary>
        /// %0 is not an item you can add ability to.
        /// </summary>
        public static SP_SystemMessage STR_GIVE_ITEM_PROC_NOT_PROC_GIVE_ITEM(string value0) => new SP_SystemMessage(1300506, value0);

        /// <summary>
        /// You do not have enough Kinah to add ability to %0.
        /// </summary>
        public static SP_SystemMessage STR_GIVE_ITEM_PROC_NOT_ENOUGH_MONEY(int nameId) => new SP_SystemMessage(1300507, new DescriptionId(nameId));

        /// <summary>
        /// You have successfully added ability to %0.
        /// </summary>
        public static SP_SystemMessage STR_GIVE_ITEM_PROC_ENCHANTED_TARGET_ITEM(int nameId) => new SP_SystemMessage(1300508, new DescriptionId(nameId));

        /// <summary>
        /// You cannot socket godstones while %0.
        /// </summary>
        public static SP_SystemMessage STR_GIVE_ITEM_PROC_INVALID_STANCE(string value0) => new SP_SystemMessage(1300509, value0);

        /// <summary>
        /// You have removed the dye from %0.
        /// </summary>
        public static SP_SystemMessage STR_ITEM_COLOR_REMOVE_SUCCEED(string value0) => new SP_SystemMessage(1300510, value0);

        /// <summary>
        /// You have dyed %0 %1.
        /// </summary>
        public static SP_SystemMessage STR_ITEM_COLOR_CHANGE_SUCCEED(string value0, string value1) => new SP_SystemMessage(1300511, value0, value1);

        /// <summary>
        /// %0 cannot be dyed.
        /// </summary>
        public static SP_SystemMessage STR_ITEM_COLOR_CHANGE_ERROR_CANNOTDYE(string value0) => new SP_SystemMessage(1300512, value0);

        /// <summary>
        /// %0's Reputation has increased by %1 point(s).
        /// </summary>
        public static SP_SystemMessage STR_FACTION_POINTUP(string value0, string value1) => new SP_SystemMessage(1300517, value0, value1);

        /// <summary>
        /// %0's Reputation has fallen by %1 point(s).
        /// </summary>
        public static SP_SystemMessage STR_FACTION_POINTDOWN(string value0, string value1) => new SP_SystemMessage(1300518, value0, value1);

        /// <summary>
        /// %0's Reputation has become Hostile.
        /// </summary>
        public static SP_SystemMessage STR_FACTION_HOSTIL(string value0) => new SP_SystemMessage(1300519, value0);

        /// <summary>
        /// %0's Reputation has become Confrontational.
        /// </summary>
        public static SP_SystemMessage STR_FACTION_OPPOSITE(string value0) => new SP_SystemMessage(1300520, value0);

        /// <summary>
        /// %0's Reputation has become Neutral.
        /// </summary>
        public static SP_SystemMessage STR_FACTION_NEUTRAL(string value0) => new SP_SystemMessage(1300521, value0);

        /// <summary>
        /// %0's Reputation has become Friendly.
        /// </summary>
        public static SP_SystemMessage STR_FACTION_FREINDSHIP(string value0) => new SP_SystemMessage(1300522, value0);

        /// <summary>
        /// %0's Reputation has become Alliance mode.
        /// </summary>
        public static SP_SystemMessage STR_FACTION_ALLY(string value0) => new SP_SystemMessage(1300523, value0);

        /// <summary>
        /// Congratulations! You have joined %0.
        /// </summary>
        public static SP_SystemMessage STR_FACTION_JOIN(string value0) => new SP_SystemMessage(1300524, value0);

        /// <summary>
        /// You have left %0.
        /// </summary>
        public static SP_SystemMessage STR_FACTION_LEAVE(string value0) => new SP_SystemMessage(1300526, value0);

        /// <summary>
        /// The Support Petition has been received. The receipt number is %0.
        /// </summary>
        public static SP_SystemMessage STR_SUBMIT_PETITION_OK(string value0) => new SP_SystemMessage(1300539, value0);

        /// <summary>
        /// This is your %num0th petition. You may make %num1 more Support Petitions
        /// today.
        /// </summary>
        public static SP_SystemMessage STR_SUBMIT_PETITION_QUOTA_LEFT(int num0th, int num1) => new SP_SystemMessage(1300540, num0th, num1);

        /// <summary>
        /// There are %num0 users waiting in the queue to lodge Support Petitions.
        /// </summary>
        public static SP_SystemMessage STR_SUBMIT_PETITION_WAITING_COUNT(int num0) => new SP_SystemMessage(1300541, num0);

        /// <summary>
        /// %0 has received a request from the GM for consultation.
        /// </summary>
        public static SP_SystemMessage STR_SUBMIT_GM_PETITION_OK_TO_USER(string value0) => new SP_SystemMessage(1300542, value0);

        /// <summary>
        /// %0 has received a proxy petition generated by the GM. The petition number
        /// is %1.
        /// </summary>
        public static SP_SystemMessage STR_SUBMIT_GM_PETITION_OK_TO_GM(string value0, string value1) => new SP_SystemMessage(1300543, value0, value1);

        /// <summary>
        /// A proxy petition by the GM has been received, but the user is offline.
        /// The petition number is %0.
        /// </summary>
        public static SP_SystemMessage STR_SUBMIT_GM_PETITION_OK_TO_GM_USER_OFFLINE(string value0) => new SP_SystemMessage(1300544, value0);

        /// <summary>
        /// The Support service cannot be used in the hours between %0 and %1 o'
        /// clock. Please use the Return skill if you are locked in an impassable
        /// area.
        /// </summary>
        public static SP_SystemMessage STR_SUBMIT_PETITION_FAILED_NOT_SERVICE_TIME(string value0, string value1) => new SP_SystemMessage(1300545, value0, value1);

        /// <summary>
        /// You have used up your daily quota of %num0 Support Petitions. You cannot
        /// make any more inquiries with this account today.
        /// </summary>
        public static SP_SystemMessage STR_SUBMIT_PETITION_FAILED_OUT_OF_QUOTA(int num0) => new SP_SystemMessage(1300547, num0);

        /// <summary>
        /// Your proxy petition request has failed. %0 has already received the
        /// Support Petition.
        /// </summary>
        public static SP_SystemMessage STR_SUBMIT_GM_PETITION_FAILED_ALREADY_SUBMITTED(string value0) => new SP_SystemMessage(1300549, value0);

        /// <summary>
        /// Your proxy petition request for %0 has failed. The error code is %1.
        /// </summary>
        public static SP_SystemMessage STR_SUBMIT_GM_PETITION_FAILED(string value0, string value1) => new SP_SystemMessage(1300550, value0, value1);

        /// <summary>
        /// The request for a proxy petition has failed. (The user is currently
        /// offline.) The error code is %0.
        /// </summary>
        public static SP_SystemMessage STR_SUBMIT_GM_PETITION_FAILED_OFFLINE_USER(string value0) => new SP_SystemMessage(1300551, value0);

        /// <summary>
        /// Petition No. %0 has been cancelled.
        /// </summary>
        public static SP_SystemMessage STR_CANCEL_PETITION_OK1(string value0) => new SP_SystemMessage(1300552, value0);

        /// <summary>
        /// The petition has been cancelled. You have %num1 Support Petitions left
        /// for today.
        /// </summary>
        public static SP_SystemMessage STR_CANCEL_PETITION_OK2(int num1) => new SP_SystemMessage(1300553, num1);

        /// <summary>
        /// You cancelled the proxy petition request for %0.
        /// </summary>
        public static SP_SystemMessage STR_CANCEL_PETITION_OK_TO_GM(string value0) => new SP_SystemMessage(1300554, value0);

        /// <summary>
        /// Failed to cancel the request for a proxy petition to %0. The error code
        /// is %1.
        /// </summary>
        public static SP_SystemMessage STR_CANCEL_PETITION_FAIL_TO_GM(string value0, string value1) => new SP_SystemMessage(1300558, value0, value1);

        /// <summary>
        /// The User (%0) is not in the game server.
        /// </summary>
        public static SP_SystemMessage STR_PETITION_USER_NOT_FOUND(string value0) => new SP_SystemMessage(1300559, value0);

        /// <summary>
        /// Your consultation with the GM (%0) has started.
        /// </summary>
        public static SP_SystemMessage STR_PETITION_CHAT_STARTED_TO_USER(string value0) => new SP_SystemMessage(1300560, value0);

        /// <summary>
        /// The GM (%0)'s response is complete. Please evaluate the Support Petition
        /// service in a moment.
        /// </summary>
        public static SP_SystemMessage STR_PETITION_CHAT_ENDED_TO_USER(string value0) => new SP_SystemMessage(1300561, value0);

        /// <summary>
        /// %0 : %1
        /// </summary>
        public static SP_SystemMessage STR_PETITION_GM_CHAT_MSG(string value0, string value1) => new SP_SystemMessage(1300564, value0, value1);

        /// <summary>
        /// This is a message from the GM: %0
        /// </summary>
        public static SP_SystemMessage STR_PETITION_GM_LEAVE_MSG(string value0) => new SP_SystemMessage(1300565, value0);

        /// <summary>
        /// You can only receive this quest when your group has %0 or more members.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_PARTY_SIZE(string value0) => new SP_SystemMessage(1300567, value0);

        /// <summary>
        /// You can only receive this quest when the level of your Legion is %0 or
        /// above.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_GUILD_LEVEL(string value0) => new SP_SystemMessage(1300569, value0);

        /// <summary>
        /// You can only receive this quest when the Legion Point of your Legion is
        /// %num0 or above.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_GUILD_EXP(int num0) => new SP_SystemMessage(1300570, num0);

        /// <summary>
        /// You can only receive this quest when your level is %0 or above.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_MIN_LEVEL(string value0) => new SP_SystemMessage(1300571, value0);

        /// <summary>
        /// You can only receive this quest when your level is %0 or below.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_MAX_LEVEL(string value0) => new SP_SystemMessage(1300572, value0);

        /// <summary>
        /// You can only receive this quest when your rank is %0 or above.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_MIN_RANK(int value0) => new SP_SystemMessage(1300573, new DescriptionId(value0));

        /// <summary>
        /// You can only receive this quest when your production job rank is %0 or
        /// above.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_TS_RANK(string value0) => new SP_SystemMessage(1300574, value0);

        /// <summary>
        /// You must have the %0 voice to receive this quest.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_VOICE(string value0) => new SP_SystemMessage(1300581, value0);

        /// <summary>
        /// You can only receive this quest when you need %num0 or less XP to reach
        /// the next level.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_EXP_TO_NEXT_LEVEL(int num0) => new SP_SystemMessage(1300582, num0);

        /// <summary>
        /// You can only receive this quest when your Stigma Point is %num0 or above.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_STIGMA_PT(int num0) => new SP_SystemMessage(1300583, num0);

        /// <summary>
        /// You can only receive this quest when your PVP point is %num0 or more.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_PVP_PT(int num0) => new SP_SystemMessage(1300584, num0);

        /// <summary>
        /// You can only receive this quest when %0's favor toward you is %num1 or
        /// above.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_FAVOR(string value0, int num1) => new SP_SystemMessage(1300585, value0, num1);

        /// <summary>
        /// You can only receive this quest when your Faction with %0 is %num1 or
        /// higher.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_FACTION(string value0, int num1) => new SP_SystemMessage(1300586, value0, num1);

        /// <summary>
        /// You can only receive this quest when your National Contribute Point is
        /// %num0 or more.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_NATION_PT(int num0) => new SP_SystemMessage(1300587, num0);

        /// <summary>
        /// You can only receive this quest when you have the %0 title.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_TITLE(string value0) => new SP_SystemMessage(1300588, value0);

        /// <summary>
        /// You can only receive this quest when you have the %0 skill.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_SKILL(string value0) => new SP_SystemMessage(1300589, value0);

        /// <summary>
        /// You can only accept this quest when you have level %1 %0 skill.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_SKILL_LEVEL(string value1, string value0) => new SP_SystemMessage(1300590, value1, value0);

        /// <summary>
        /// You must have played for a total of at least %num0 hours to receive this
        /// quest.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_PLAY_TIME(int num0) => new SP_SystemMessage(1300592, num0);

        /// <summary>
        /// You can only receive this quest when you are equipped with %0.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_EQUIP_ITEM(int nameId) => new SP_SystemMessage(1300593, new DescriptionId(nameId));

        /// <summary>
        /// You can only receive this quest when you have %0 in your inventory.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_INVENTORY_ITEM(int nameId) => new SP_SystemMessage(1300594, new DescriptionId(nameId));

        /// <summary>
        /// You must be a member of the %0 NPC Legion to receive this quest.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_NPC_GUILD(string value0) => new SP_SystemMessage(1300595, value0);

        /// <summary>
        /// You can only receive this quest when you have completed the %0 quest.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_FINISHED_QUEST(string value0) => new SP_SystemMessage(1300596, value0);

        /// <summary>
        /// You can do the %0 quest only once.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_NONE_REPEATABLE(string value0) => new SP_SystemMessage(1300599, value0);

        /// <summary>
        /// You can do the %0 quest only %1 times.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_ACQUIRE_ERROR_MAX_REPEAT_COUNT(string value0, string value1) => new SP_SystemMessage(1300600, value0, value1);

        /// <summary>
        /// You cannot get the quest reward as you don't have %0 %0s.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_GET_REWARD_ERROR_NO_QUEST_ITEM_SINGLE(string value0, string value0s) => new SP_SystemMessage(1300602, value0, value0s);

        /// <summary>
        /// You cannot receive the quest reward as you do not have %1 %0.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_GET_REWARD_ERROR_NO_QUEST_ITEM_MULTIPLE(string value1, string value0) => new SP_SystemMessage(1300603, value1, value0);

        /// <summary>
        /// You cannot destroy %0 because it is used in the "%1" quest which cannot
        /// be abandoned once started.
        /// </summary>
        public static SP_SystemMessage STR_QUEST_GIVEUP_WHEN_DELETE_QUEST_ITEM_IMPOSSIBLE(string value0) => new SP_SystemMessage(1300604, value0);

        /// <summary>
        /// %1[acquire]%2 %0
        /// </summary>
        public static SP_SystemMessage STR_QUEST_QIMSG_ACQUIRE() => new SP_SystemMessage(1300609);

        /// <summary>
        /// %1[fail]%2 %0
        /// </summary>
        public static SP_SystemMessage STR_QUEST_QIMSG_GIVEUP() => new SP_SystemMessage(1300610);

        /// <summary>
        /// %1[update]%2 %0
        /// </summary>
        public static SP_SystemMessage STR_QUEST_QIMSG_UPDATE() => new SP_SystemMessage(1300611);

        /// <summary>
        /// %1[complete]%2 %0
        /// </summary>
        public static SP_SystemMessage STR_QUEST_QIMSG_COMPLETE() => new SP_SystemMessage(1300612);

        /// <summary>
        /// Quest acquired: %0
        /// </summary>
        public static SP_SystemMessage STR_QUEST_SYSTEMMSG_ACQUIRE_QUEST(string value0) => new SP_SystemMessage(1300613, value0);

        /// <summary>
        /// Quest failed: %0
        /// </summary>
        public static SP_SystemMessage STR_QUEST_SYSTEMMSG_GIVEUP_QUEST(string value0) => new SP_SystemMessage(1300614, value0);

        /// <summary>
        /// Quest updated: %0
        /// </summary>
        public static SP_SystemMessage STR_QUEST_SYSTEMMSG_UPDATE_QUEST(string value0) => new SP_SystemMessage(1300615, value0);

        /// <summary>
        /// Quest complete: %0
        /// </summary>
        public static SP_SystemMessage STR_QUEST_SYSTEMMSG_COMPLETE_QUEST(string value0) => new SP_SystemMessage(1300616, value0);

        /// <summary>
        /// Quest acquired: %0
        /// </summary>
        public static SP_SystemMessage STR_QUEST_SYSTEMMSG_ACQUIRE(string value0) => new SP_SystemMessage(1300617, value0);

        /// <summary>
        /// Quest failed: %0
        /// </summary>
        public static SP_SystemMessage STR_QUEST_SYSTEMMSG_GIVEUP(string value0) => new SP_SystemMessage(1300618, value0);

        /// <summary>
        /// Quest updated: %0
        /// </summary>
        public static SP_SystemMessage STR_QUEST_SYSTEMMSG_UPDATE(string value0) => new SP_SystemMessage(1300619, value0);

        /// <summary>
        /// Quest complete: %0
        /// </summary>
        public static SP_SystemMessage STR_QUEST_SYSTEMMSG_COMPLETE(string value0) => new SP_SystemMessage(1300620, value0);

        /// <summary>
        /// %0 has been banned.
        /// </summary>
        public static SP_SystemMessage STR_USER_BANNED(string value0) => new SP_SystemMessage(1300623, value0);

        /// <summary>
        /// %0 has been disconnected from the server.
        /// </summary>
        public static SP_SystemMessage STR_USER_KICKED(string value0) => new SP_SystemMessage(1300624, value0);

        /// <summary>
        /// There is no user named %0.
        /// </summary>
        public static SP_SystemMessage STR_NO_USER_NAMED(string value0) => new SP_SystemMessage(1300625, value0);

        /// <summary>
        /// %0 is not playing the game.
        /// </summary>
        public static SP_SystemMessage STR_NO_SUCH_USER(string value0) => new SP_SystemMessage(1300627, value0);

        /// <summary>
        /// %0 has blocked you.
        /// </summary>
        public static SP_SystemMessage STR_YOU_EXCLUDED(string value0) => new SP_SystemMessage(1300628, value0);

        /// <summary>
        /// %0 is currently not accepting any Whispers.
        /// </summary>
        public static SP_SystemMessage STR_WHISPER_REFUSE(string value0) => new SP_SystemMessage(1300629, value0);

        /// <summary>
        /// You have unblocked %0.
        /// </summary>
        public static SP_SystemMessage STR_ONE_INCLUDED(string value0) => new SP_SystemMessage(1300632, value0);

        /// <summary>
        /// You have blocked %0.
        /// </summary>
        public static SP_SystemMessage STR_ONE_EXCLUDED(string value0) => new SP_SystemMessage(1300633, value0);

        /// <summary>
        /// Blocked users: %num0 users
        /// </summary>
        public static SP_SystemMessage STR_CURRENT_EXCLUDES(int num0) => new SP_SystemMessage(1300634, num0);

        /// <summary>
        /// You have excluded %0.
        /// </summary>
        public static SP_SystemMessage STR_ONE_NO_LONGER_INCLUDED(string value0) => new SP_SystemMessage(1300636, value0);

        /// <summary>
        /// You have listed %0 as a friend.
        /// </summary>
        public static SP_SystemMessage STR_ONE_IS_INCLUDED(string value0) => new SP_SystemMessage(1300637, value0);

        /// <summary>
        /// Users listed as friends: %num0 users
        /// </summary>
        public static SP_SystemMessage STR_CURRENT_INCLUDES(int num0) => new SP_SystemMessage(1300639, num0);

        /// <summary>
        /// Current users: %0
        /// </summary>
        public static SP_SystemMessage STR_LIST_USER(string value0) => new SP_SystemMessage(1300641, value0);

        /// <summary>
        /// The server is due to shut down in %0 seconds. Please quit the game.
        /// </summary>
        public static SP_SystemMessage STR_SERVER_SHUTDOWN(string value0) => new SP_SystemMessage(1300642, value0);

        /// <summary>
        /// Please do not flood chat. Blocked for %0m.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_DISABLED_FOR(string value0m) => new SP_SystemMessage(1300643, value0m);

        /// <summary>
        /// %0 has already been sold.
        /// </summary>
        public static SP_SystemMessage STR_VENDOR_SOLD_OUT(int nameId) => new SP_SystemMessage(1300647, new DescriptionId(nameId));

        /// <summary>
        /// %0 has already been sold.
        /// </summary>
        public static SP_SystemMessage STR_PERSONAL_SHOP_SOLD_OUT(string value0) => new SP_SystemMessage(1300665, value0);

        /// <summary>
        /// You are now bound at [%subzone].
        /// </summary>
        public static SP_SystemMessage STR_DEATH_REGISTER_RESURRECT_POINT(string subzone) => new SP_SystemMessage(1300670, subzone);

        /// <summary>
        /// You are assisting the target %0 has selected.
        /// </summary>
        public static SP_SystemMessage STR_ASSISTKEY_ASSIST_FOR_SOMEONE(string value0) => new SP_SystemMessage(1300680, value0);

        /// <summary>
        /// Leaving Atreia.\n\n Please wait %0 seconds.
        /// </summary>
        public static SP_SystemMessage STR_WAIT_TO_QUIT(string value0) => new SP_SystemMessage(1300698, value0);

        /// <summary>
        /// The remaining playing time is %*0.
        /// </summary>
        public static SP_SystemMessage STR_REMAIN_PLAYTIME(string value0) => new SP_SystemMessage(1300719, value0);

        /// <summary>
        /// Pre-paid credit is being applied. The remaining playing time is %*0.
        /// </summary>
        public static SP_SystemMessage STR_CHANGE_REMAIN_PLAYTIME(string value0) => new SP_SystemMessage(1300720, value0);

        /// <summary>
        /// You need %0 to open the door.
        /// </summary>
        public static SP_SystemMessage STR_CANNOT_OPEN_DOOR_NEED_NAMED_KEY_ITEM(string value0) => new SP_SystemMessage(1300722, value0);

        /// <summary>
        /// You do not have enough items needed for repair. The fee is %0 (per %1).
        /// </summary>
        public static SP_SystemMessage STR_CANNOT_USE_DOOR_REPAIR_NOT_ENOUGH_FEE(string value0, string value1) => new SP_SystemMessage(1300728, value0, value1);

        /// <summary>
        /// %0 has used level %1 %2.
        /// </summary>
        public static SP_SystemMessage STR_MSG_MONSTER_SKILL(string value0, string value1, string value2) => new SP_SystemMessage(1300729, value0, value1, value2);

        /// <summary>
        /// %0 has defeated %1.
        /// </summary>
        public static SP_SystemMessage STR_KILLMSG(string value0, string value1) => new SP_SystemMessage(1300739, value0, value1);

        /// <summary>
        /// Resurrection wait time: %0 sec
        /// </summary>
        public static SP_SystemMessage STR_WATINGTIME(string value0) => new SP_SystemMessage(1300740, value0);

        /// <summary>
        /// It will be cancelled if you do not press it in %0 minutes.
        /// </summary>
        public static SP_SystemMessage STR_RESURRECTOTHER_DIALOG__5MIN(string value0) => new SP_SystemMessage(1300744, value0);

        /// <summary>
        /// It will be cancelled if you do not press it in %0 minutes.
        /// </summary>
        public static SP_SystemMessage STR_RESURRECT_DIALOG__5MIN(string value0) => new SP_SystemMessage(1300745, value0);

        /// <summary>
        /// You will be resurrected at the registered bind point if you do not press
        /// it in %0 minutes.
        /// </summary>
        public static SP_SystemMessage STR_RESURRECT_DIALOG__30MIN(string value0) => new SP_SystemMessage(1300746, value0);

        /// <summary>
        /// %0 is at the position indicated on the map.
        /// </summary>
        public static SP_SystemMessage STR_FIND_POS_SUBZONE_FOUND(string value0) => new SP_SystemMessage(1300748, value0);

        /// <summary>
        /// %0 is where it is indicated on the map, but the path leading to it cannot
        /// be found.
        /// </summary>
        public static SP_SystemMessage STR_FIND_POS_TOO_FAR_FROM_SUBZONE(string value0) => new SP_SystemMessage(1300749, value0);

        /// <summary>
        /// %0 is at the position indicated on the map.
        /// </summary>
        public static SP_SystemMessage STR_FIND_POS_NPC_FOUND(string value0) => new SP_SystemMessage(1300750, value0);

        /// <summary>
        /// %0 is where it is indicated on the map, but the path leading to it cannot
        /// be found.
        /// </summary>
        public static SP_SystemMessage STR_FIND_POS_TOO_FAR_FROM_NPC(string value0) => new SP_SystemMessage(1300751, value0);

        /// <summary>
        /// %0 is at a hard-to-find location.
        /// </summary>
        public static SP_SystemMessage STR_FIND_POS_NO_NPC_IN_THIS_WORLD(string value0) => new SP_SystemMessage(1300752, value0);

        /// <summary>
        /// %0 is in the %1 region.
        /// </summary>
        public static SP_SystemMessage STR_FIND_POS_NPC_FOUND_IN_OTHER_WORLD(string value0, string value1) => new SP_SystemMessage(1300754, value0, value1);

        /// <summary>
        /// You spent %num0 Kinah.
        /// </summary>
        public static SP_SystemMessage STR_MSG_USEMONEY(int num0) => new SP_SystemMessage(1300757, num0);

        /// <summary>
        /// You can list up to %num0 items.
        /// </summary>
        public static SP_SystemMessage STR_MSG_EXCEED_MAX_ITEM_COUNT(int num0) => new SP_SystemMessage(1300760, num0);

        /// <summary>
        /// %0 skill (Level %1)
        /// </summary>
        public static SP_SystemMessage STR_TITLE_BONUS_SKILL(string value0, string value1) => new SP_SystemMessage(1300775, value0, value1);

        /// <summary>
        /// Starting the duel with %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DUEL_START(string value0) => new SP_SystemMessage(1300777, value0);

        /// <summary>
        /// The current screenshot was saved in %0.
        /// </summary>
        public static SP_SystemMessage STR_PRINT_SCREEN(string value0) => new SP_SystemMessage(1300779, value0);

        /// <summary>
        /// %0 rolled the dice and got a %num1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DICE_ROLLED(string value0, int num1) => new SP_SystemMessage(1300781, value0, num1);

        /// <summary>
        /// %0 gave up rolling the dice.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DICE_PASSED(string value0) => new SP_SystemMessage(1300782, value0);

        /// <summary>
        /// %0 does not have the right to roll the dice.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DICE_UNAUTHORIZED(string value0) => new SP_SystemMessage(1300783, value0);

        /// <summary>
        /// You have purchased %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_BUY_ITEM(string value0) => new SP_SystemMessage(1300784, value0);

        /// <summary>
        /// You have purchased %1 %0s.
        /// </summary>
        public static SP_SystemMessage STR_MSG_BUY_ITEM_MULTI(string value1, string value0s) => new SP_SystemMessage(1300785, value1, value0s);

        /// <summary>
        /// You have sold %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_SELL_ITEM(string value0) => new SP_SystemMessage(1300786, value0);

        /// <summary>
        /// You have sold %1 %0s.
        /// </summary>
        public static SP_SystemMessage STR_MSG_SELL_ITEM_MULTI(string value1, string value0s) => new SP_SystemMessage(1300787, value1, value0s);

        /// <summary>
        /// You have crafted %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBINE_ITEM(string value0) => new SP_SystemMessage(1300788, value0);

        /// <summary>
        /// You have crafted %1 %0s.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBINE_ITEM_MULTI(string value1, string value0s) => new SP_SystemMessage(1300789, value1, value0s);

        /// <summary>
        /// %0 has been sold.
        /// </summary>
        public static SP_SystemMessage STR_MSG_SOLDOUT_ITEM(string value0) => new SP_SystemMessage(1300790, value0);

        /// <summary>
        /// %1 %0s have been sold.
        /// </summary>
        public static SP_SystemMessage STR_MSG_SOLDOUT_ITEM_MULTI(string value1, string value0s) => new SP_SystemMessage(1300791, value1, value0s);

        /// <summary>
        /// You have discarded %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DISCARD_ITEM(string value0) => new SP_SystemMessage(1300792, value0);

        /// <summary>
        /// You have discarded %1 %0s.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DISCARD_ITEM_MULTI(string value1, string value0s) => new SP_SystemMessage(1300793, value1, value0s);

        /// <summary>
        /// Currently, %0 cannot receive any friend requests.
        /// </summary>
        public static SP_SystemMessage STR_BUDDY_CANT_ADD_WHEN_HE_IS_ASKED_QUESTION(string value0) => new SP_SystemMessage(1300795, value0);

        /// <summary>
        /// You are not allowed to move for %0 minutes for the following reason(s).
        /// </summary>
        public static SP_SystemMessage STR_INGAME_BLOCK_ENABLE_NO_MOVE(string value0) => new SP_SystemMessage(1300807, value0);

        /// <summary>
        /// You are not allowed to chat for %0 minutes for the following reason(s).
        /// </summary>
        public static SP_SystemMessage STR_INGAME_BLOCK_ENABLE_NO_CHAT(string value0) => new SP_SystemMessage(1300808, value0);

        /// <summary>
        /// You are not allowed to open the private store for %0 minutes for the
        /// following reason(s).
        /// </summary>
        public static SP_SystemMessage STR_INGAME_BLOCK_ENABLE_NO_SHOP(string value0) => new SP_SystemMessage(1300809, value0);

        /// <summary>
        /// You are currently unable to move. There are %0 minute(s) left in your
        /// ban.
        /// </summary>
        public static SP_SystemMessage STR_INGAME_BLOCK_IN_NO_MOVE(string value0) => new SP_SystemMessage(1300813, value0);

        /// <summary>
        /// You are currently unable to chat. There are %0 minute(s) left in your
        /// ban.
        /// </summary>
        public static SP_SystemMessage STR_INGAME_BLOCK_IN_NO_CHAT(string value0) => new SP_SystemMessage(1300814, value0);

        /// <summary>
        /// You are currently unable to open a private store. There are %0 minute(s)
        /// left on your ban.
        /// </summary>
        public static SP_SystemMessage STR_INGAME_BLOCK_IN_NO_SHOP(string value0) => new SP_SystemMessage(1300815, value0);

        /// <summary>
        /// %0 cannot be socketed with Manastone.
        /// </summary>
        public static SP_SystemMessage STR_GIVE_ITEM_PROC_NOT_ADD_PROC(int nameId) => new SP_SystemMessage(1300833, new DescriptionId(nameId));

        /// <summary>
        /// You have joined the %0 Channel.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_CHANNEL_JOIN(string value0) => new SP_SystemMessage(1300842, value0);

        /// <summary>
        /// You have left the %0 Channel.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_CHANNEL_LEAVE(string value0) => new SP_SystemMessage(1300843, value0);

        /// <summary>
        /// You have created the %0 Channel.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_CHANNEL_CREATE(string value0) => new SP_SystemMessage(1300844, value0);

        /// <summary>
        /// Your private channel "%1"% is open as Channel No. %0.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_ROOM_CREATE_SUCCESS(string value0) => new SP_SystemMessage(1300845, value0);

        /// <summary>
        /// You have joined the private channel %1 at Channel %0. Confirm if you
        /// selected the channel in the chatting tab option.
        /// </summary>
        public static SP_SystemMessage STR_CAHT_ROOM_JOIN_SUCCESS(string value1, string value0) => new SP_SystemMessage(1300850, value1, value0);

        /// <summary>
        /// You need to enter a password to join the private channel %0. Please enter
        /// it accurately, in the format of '/JoinChannel [ChannelName] [password]'.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_ROOM_JOIN_FAIL_WRONG_PASSWORD(string value0) => new SP_SystemMessage(1300854, value0);

        /// <summary>
        /// You cannot enter the private channel (%0) as it is full.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_ROOM_JOIN_FAIL_ROOM_FULL(string value0) => new SP_SystemMessage(1300855, value0);

        /// <summary>
        /// %0 has entered the private channel.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_ROOM_JOIN_NOTIFY(string value0) => new SP_SystemMessage(1300856, value0);

        /// <summary>
        /// You have joined the private channel %1 at Channel %0. Confirm if you
        /// selected the channel in the chatting tab option.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_ROOM_JOIN_NOTIFY_SELF(string value1, string value0) => new SP_SystemMessage(1300857, value1, value0);

        /// <summary>
        /// You are not in the private channel %0.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_ROOM_LEAVE_FAIL_NOT_A_MEMBER(string value0) => new SP_SystemMessage(1300858, value0);

        /// <summary>
        /// %0 has left the private channel.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_ROOM_LEAVE_NOTIFY(string value0) => new SP_SystemMessage(1300859, value0);

        /// <summary>
        /// You have left the private channel %0.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_ROOM_LEAVE_SUCCESS(string value0) => new SP_SystemMessage(1300860, value0);

        /// <summary>
        /// %0 is the new channel leader.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_ROOM_NEW_ADMIN(string value0) => new SP_SystemMessage(1300861, value0);

        /// <summary>
        /// %0 has been kicked out of the private channel.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_ROOM_BAN_MEMBER_BANNED(string value0) => new SP_SystemMessage(1300864, value0);

        /// <summary>
        /// You have been kicked out of the private channel %0.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_ROOM_BAN_SELF_BANNED(string value0) => new SP_SystemMessage(1300865, value0);

        /// <summary>
        /// The password of the private channel has been changed to %0.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_ROOM_PASSWORD_CHANGED(string value0) => new SP_SystemMessage(1300866, value0);

        /// <summary>
        /// The maximum password length is %0 characters.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_PASSWORD_TOO_LONG(string value0) => new SP_SystemMessage(1300867, value0);

        /// <summary>
        /// %0 has been deleted from the Ban List.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_ROOM_UNBAN_SUCCESS(string value0) => new SP_SystemMessage(1300870, value0);

        /// <summary>
        /// Maximum number of users allowed is now set to %0.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_ROOM_PROPERTYCHANGE_MAXMEMBER(string value0) => new SP_SystemMessage(1300873, value0);

        /// <summary>
        /// You have added %0 to your Friends List.
        /// </summary>
        public static SP_SystemMessage STR_BUDDYLIST_ADD_BUDDY_ACCEPTED(string value0) => new SP_SystemMessage(1300885, value0);

        /// <summary>
        /// %0 declined your friend request.
        /// </summary>
        public static SP_SystemMessage STR_BUDDYLIST_ADD_BUDDY_REJECTED(string value0) => new SP_SystemMessage(1300886, value0);

        /// <summary>
        /// You have removed %0 from your Friends List.
        /// </summary>
        public static SP_SystemMessage STR_BUDDYLIST_REMOVE_CHARACTER(string value0) => new SP_SystemMessage(1300888, value0);

        /// <summary>
        /// Your friend %0 has logged in.
        /// </summary>
        public static SP_SystemMessage STR_BUDDYLIST_BUDDY_LOGON(string value0) => new SP_SystemMessage(1300890, value0);

        /// <summary>
        /// You rejected the friend request from %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_BUDDYLIST_REQUEST_REJECTED(string value0) => new SP_SystemMessage(1401517, value0);

        /// <summary>
        /// You have blocked %0.
        /// </summary>
        public static SP_SystemMessage STR_BLOCKLIST_ADD_BLOCKED(string value0) => new SP_SystemMessage(1300892, value0);

        /// <summary>
        /// You have unblocked %0.
        /// </summary>
        public static SP_SystemMessage STR_BLOCKLIST_REMOVE_FROM_LIST(string value0) => new SP_SystemMessage(1300896, value0);

        /// <summary>
        /// Channel information: %0, Name: %1, Password: %2, Users: %num3.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_ROOM_INFO_FORMAT(string value0, string value1, string value2, int num3) => new SP_SystemMessage(1300900, value0, value1, value2, num3);

        /// <summary>
        /// Channel information: %0, Name: %1, Users: %num2.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_ROOM_INFO_FORMAT_NOPASSWORD(string value0, string value1, int num2) => new SP_SystemMessage(1300901, value0, value1, num2);

        /// <summary>
        /// Requires the %0 Equip Skill.
        /// </summary>
        public static SP_SystemMessage STR_TOOLTIP_NEED_MASTERY_SKILL(string value0) => new SP_SystemMessage(1300910, value0);

        /// <summary>
        /// %0 has sent you a friend request.
        /// </summary>
        public static SP_SystemMessage STR_BUDDY_REQUEST_TO_ADD(string value0) => new SP_SystemMessage(1300911, value0);

        /// <summary>
        /// %0 has logged in.
        /// </summary>
        public static SP_SystemMessage STR_NOTIFY_LOGIN_BUDDY(string value0) => new SP_SystemMessage(1300915, value0);

        /// <summary>
        /// %0 has logged out.
        /// </summary>
        public static SP_SystemMessage STR_NOTIFY_LOGOFF_BUDDY(string value0) => new SP_SystemMessage(1300916, value0);

        /// <summary>
        /// %0 has deleted you from their Friends List.
        /// </summary>
        public static SP_SystemMessage STR_NOTIFY_DELETE_BUDDY(string value0) => new SP_SystemMessage(1300917, value0);

        /// <summary>
        /// Builder Command %0 requires %1 parameters.
        /// </summary>
        public static SP_SystemMessage STR_MSG_BC_NOT_ENOUGH_PARAMETER(string value0, string value1) => new SP_SystemMessage(1300919, value0, value1);

        /// <summary>
        /// %0: Level %1 (%2)
        /// </summary>
        public static SP_SystemMessage STR_MACRO_MSG_PROCESS(string value0, string value1, string value2) => new SP_SystemMessage(1300921, value0, value1, value2);

        /// <summary>
        /// Your petition has been received.\nThe receipt number is %0.\nThere are %1
        /// users on the waiting list, and the approximate waiting time is %2.\nYou
        /// have submitted %3 petitions today, and there are %4 more petitions left.
        /// Thank you!
        /// </summary>
        public static SP_SystemMessage STR_PETITION_SUBMIT_MESSAGE() => new SP_SystemMessage(1300923);

        /// <summary>
        /// Campaign quest acquired: %0
        /// </summary>
        public static SP_SystemMessage STR_MISSION_SYSTEMMSG_ACQUIRE(string value0) => new SP_SystemMessage(1300930, value0);

        /// <summary>
        /// Please do not flood chat. Blocked for %0m.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_CHANNEL_FLOODING_BLOCKED_1(string value0m) => new SP_SystemMessage(1300936, value0m);

        /// <summary>
        /// You can use the Channel: %0 only once every %1 seconds. Time Remaining:
        /// %2 seconds
        /// </summary>
        public static SP_SystemMessage STR_CHAT_CHANNEL_FLOODING_BLOCKED_2(string value0, string value1, string value2) => new SP_SystemMessage(1300937, value0, value1, value2);

        /// <summary>
        /// Both local and trade channels were moved to the %0 area.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_CHANNEL_LEVEL_CHANGED(string value0) => new SP_SystemMessage(1300938, value0);

        /// <summary>
        /// You received %0 item as reward for the survey.
        /// </summary>
        public static SP_SystemMessage STR_MSG_GET_POLL_REWARD_ITEM(string value0) => new SP_SystemMessage(1300945, value0);

        /// <summary>
        /// You received %num1 %0 items as reward for the survey.
        /// </summary>
        public static SP_SystemMessage STR_MSG_GET_POLL_REWARD_ITEM_MULTI(int num1, string value0) => new SP_SystemMessage(1300946, num1, value0);

        /// <summary>
        /// You received %num0 Kinah as reward for the survey.
        /// </summary>
        public static SP_SystemMessage STR_MSG_GET_POLL_REWARD_MONEY(int num0) => new SP_SystemMessage(1300947, num0);

        /// <summary>
        /// %0 starts the voice chatting.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_ROOM_VOICE_START_NOTIFY(string value0) => new SP_SystemMessage(1300953, value0);

        /// <summary>
        /// %0 ends the voice chatting.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_ROOM_VOICE_FINISH_NOTIFY(string value0) => new SP_SystemMessage(1300954, value0);

        /// <summary>
        /// Purchase Item\n%attachItemName you bought has arrived.
        /// </summary>
        public static SP_SystemMessage STR_MAIL_CASHITEM_BUY(int itemId) => new SP_SystemMessage(1300956, "[item:" + itemId + "]");

        /// <summary>
        /// Purchase Item\n%attachItemName you bought has arrived.
        /// </summary>
        public static SP_SystemMessage STR_MAIL_CASHITEM_GIFT(int itemId) => new SP_SystemMessage(1300957, "[item:" + itemId + "]");

        /// <summary>
        /// You used %num0 Abyss Points.
        /// </summary>
        public static SP_SystemMessage STR_MSG_USE_ABYSSPOINT(long num0) => new SP_SystemMessage(1300965, num0);

        /// <summary>
        /// You have invited %0 to join the alliance.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_INVITE_HIM(string value0) => new SP_SystemMessage(1300966, value0);

        /// <summary>
        /// You have received an alliance invitation from %0.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_INVITE_ME(string value0) => new SP_SystemMessage(1300967, value0);

        /// <summary>
        /// You have invited %0's group to the alliance. %0's group has a total of %1
        /// members.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_INVITE_PARTY(string value0, string value2, string value1) => new SP_SystemMessage(1300968, value0, value2, value1);

        /// <summary>
        /// The leader of %0's group is %1.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_INVITE_PARTY_HIM(string value0, string value1) => new SP_SystemMessage(1300969, value0, value1);

        /// <summary>
        /// Your group has received an alliance invitation from %0.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_INVITE_PARTY_ME(string value0) => new SP_SystemMessage(1300970, value0);

        /// <summary>
        /// You have declined %0's invitation to join the alliance.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_REJECT_ME(string value0) => new SP_SystemMessage(1300971, value0);

        /// <summary>
        /// %0 has declined your invitation to join the alliance.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_REJECT_HIM(string value0) => new SP_SystemMessage(1300972, value0);

        /// <summary>
        /// %0's group has declined your invitation to join the alliance.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_REJECT_PARTY(string value0) => new SP_SystemMessage(1300973, value0);

        /// <summary>
        /// %0 is already a member of another alliance.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_ALREADY_OTHER_FORCE(string value0) => new SP_SystemMessage(1300974, value0);

        /// <summary>
        /// %0 has left the alliance.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_LEAVE_HIM(string value0) => new SP_SystemMessage(1300978, value0);

        /// <summary>
        /// %0 has kicked you out of the alliance.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_BAN_ME(string value0) => new SP_SystemMessage(1300979, value0);

        /// <summary>
        /// %0 has kicked out %1 of the alliance.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_BAN_HIM(string value0, string value1) => new SP_SystemMessage(1300980, value0, value1);

        /// <summary>
        /// %0 has left the alliance due to a prolonged absence.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_LEAVE_TIMEOUT(string value0) => new SP_SystemMessage(1300981, value0);

        /// <summary>
        /// %0 is now Captain of the alliance.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_CHANGE_LEADER_TIMEOUT(string value0) => new SP_SystemMessage(1300982, value0);

        /// <summary>
        /// %0 is now vice Captain of the alliance.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_PROMOTE_MANAGER(string value0) => new SP_SystemMessage(1300984, value0);

        /// <summary>
        /// %0 has been demoted to member from vice Captain.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_DEMOTE_MANAGER(string value0) => new SP_SystemMessage(1300985, value0);

        /// <summary>
        /// %0 has promoted %1. From now on, %1 is the alliance captain.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_CHANGE_LEADER(string value0, string value1, string value2) => new SP_SystemMessage(1300986, value0, value1, value2);

        /// <summary>
        /// %0 has requested to check the combat readiness.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_CHECK_REQUEST(string value0) => new SP_SystemMessage(1300990, value0);

        /// <summary>
        /// %0 is now the alliance captain.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_HE_IS_NEW_LEADER(string value0) => new SP_SystemMessage(1300998, value0);

        /// <summary>
        /// %0 has declined your invitation to join the alliance.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_HE_REJECT_INVITATION(string value0) => new SP_SystemMessage(1301005, value0);

        /// <summary>
        /// %0 has left the alliance.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_HE_LEAVE_FORCE(string value0) => new SP_SystemMessage(1301012, value0);

        /// <summary>
        /// %0 is a member of another alliance.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_HE_IS_ALREADY_MEMBER_OF_OTHER_FORCE(string value0) => new SP_SystemMessage(1301013, value0);

        /// <summary>
        /// %0 is already a member of your alliance.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_HE_IS_ALREADY_MEMBER_OF_OUR_FORCE(string value0) => new SP_SystemMessage(1301014, value0);

        /// <summary>
        /// You have invited %0 to join the alliance.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_INVITED_HIM(string value0) => new SP_SystemMessage(1301017, value0);

        /// <summary>
        /// Currently, %0 cannot accept your invitation to join the alliance.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_CANT_INVITE_WHEN_HE_IS_ASKED_QUESTION(string value0) => new SP_SystemMessage(1301018, value0);

        /// <summary>
        /// %0 has been disconnected.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_HE_BECOME_OFFLINE(string value0) => new SP_SystemMessage(1301019, value0);

        /// <summary>
        /// %0 has been offline for too long and had been automatically kicked out of
        /// the alliance.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_HE_BECOME_OFFLINE_TIMEOUT(string value0) => new SP_SystemMessage(1301020, value0);

        /// <summary>
        /// %0 has been kicked out of the alliance.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_HE_IS_BANISHED(string value0) => new SP_SystemMessage(1301021, value0);

        /// <summary>
        /// %0 rolled the dice and got a %num1.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_ITEM_DICE(string value0, int num1) => new SP_SystemMessage(1301026, value0, num1);

        /// <summary>
        /// %0 has been kicked out of the arena.
        /// </summary>
        public static SP_SystemMessage STR_PvPZONE_OUT_MESSAGE(string value0) => new SP_SystemMessage(1301031, value0);

        /// <summary>
        /// The %0 %1 is activating the %2 Artifact.
        /// </summary>
        public static SP_SystemMessage STR_ARTIFACT_CASTING(int raceNameId, string value1, int nameId) => new SP_SystemMessage(1301033, new DescriptionId(raceNameId), value1, new DescriptionId(nameId));

        /// <summary>
        /// The %1 Artifact core in %0 possession has been deactivated.
        /// </summary>
        public static SP_SystemMessage STR_ARTIFACT_CORE_CASTING(int raceNameId, int nameId) => new SP_SystemMessage(1301034, new DescriptionId(raceNameId), new DescriptionId(nameId));

        /// <summary>
        /// The activation of the %1 Artifact in %0 possession has been cancelled.
        /// </summary>
        public static SP_SystemMessage STR_ARTIFACT_CANCELED(int raceNameId, int nameId) => new SP_SystemMessage(1301035, new DescriptionId(raceNameId), new DescriptionId(nameId));
        /// <summary>
        /// UI Zone messages
        /// </summary>

        /// <summary>
        /// The %0 %1 has succeeded in activating the %2 Artifact.
        /// </summary>
        public static SP_SystemMessage STR_ARTIFACT_FIRE(int raceNameId, string value1, int nameId) => new SP_SystemMessage(1301036, new DescriptionId(raceNameId), value1, new DescriptionId(nameId));

        /// <summary>
        /// %0 Legion lost %1.
        /// </summary>
        public static SP_SystemMessage STR_ABYSS_GUILD_CASTLE_TAKEN(string value0, string value1) => new SP_SystemMessage(1301037, value0, value1);

        /// <summary>
        /// %0 has conquered %1.
        /// </summary>
        public static SP_SystemMessage STR_ABYSS_GUILD_WIN_CASTLE(string value0, string value1) => new SP_SystemMessage(1301038, value0, value1);

        /// <summary>
        /// %0 succeeded in conquering %1.
        /// </summary>
        public static SP_SystemMessage STR_ABYSS_WIN_CASTLE(string value0, string value1) => new SP_SystemMessage(1301039, value0, value1);

        /// <summary>
        /// %0 is now vulnerable.
        /// </summary>
        public static SP_SystemMessage STR_ABYSS_PVP_ON(int nameId) => new SP_SystemMessage(1301040, new DescriptionId(nameId));

        /// <summary>
        /// %0 is no longer vulnerable.
        /// </summary>
        public static SP_SystemMessage STR_ABYSS_PVP_OFF(int nameId) => new SP_SystemMessage(1301041, new DescriptionId(nameId));

        /// <summary>
        /// %0 failed to defend %1.
        /// </summary>
        public static SP_SystemMessage STR_ABYSS_CASTLE_TAKEN(string value0, string value1) => new SP_SystemMessage(1301046, value0, value1);

        /// <summary>
        /// The %0 item has been sold by the broker.
        /// </summary>
        public static SP_SystemMessage STR_VENDOR_REGISTER_SOLD_OUT(int nameId) => new SP_SystemMessage(1301047, new DescriptionId(nameId));

        /// <summary>
        /// %1 of the %0 killed the Aetheric Field Generator.
        /// </summary>
        public static SP_SystemMessage STR_ABYSS_SHIELD_BROKEN(string value1, string value0) => new SP_SystemMessage(1301048, value1, value0);

        /// <summary>
        /// %1 of the %0 destroyed the Castle Gate.
        /// </summary>
        public static SP_SystemMessage STR_ABYSS_DOOR_BROKEN(string value1, string value0) => new SP_SystemMessage(1301049, value1, value0);

        /// <summary>
        /// %1 of the %0 destroyed the Gate Guardian Stone.
        /// </summary>
        public static SP_SystemMessage STR_ABYSS_REPAIR_BROKEN(string value1, string value0) => new SP_SystemMessage(1301054, value1, value0);

        /// <summary>
        /// You do not have enough mana to continue using %0.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_INSUFFICIENT_COST_FOR_TOGGLE_SKILLL(string value0) => new SP_SystemMessage(1301060, value0);

        /// <summary>
        /// %0 has been activated.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_PROC_EFFECT_OCCURRED(int value0) => new SP_SystemMessage(1301062, new DescriptionId(value0));

        /// <summary>
        /// You declined %0's challenge for a duel.
        /// </summary>
        public static SP_SystemMessage STR_DUEL_REJECT_DUEL(string value0) => new SP_SystemMessage(1301064, value0);

        /// <summary>
        /// %0 has challenged you to a duel.
        /// </summary>
        public static SP_SystemMessage STR_DUEL_REQUESTED(string value0) => new SP_SystemMessage(1301065, value0);

        /// <summary>
        /// Characters under level %0 cannot chat.
        /// </summary>
        public static SP_SystemMessage STR_CANT_CHAT_LEVEL(string value0) => new SP_SystemMessage(1310002, value0);

        /// <summary>
        /// Characters under level %0 cannot send whispers.
        /// </summary>
        public static SP_SystemMessage STR_CANT_WHISPER_LEVEL(string value0) => new SP_SystemMessage(1310004, value0);

        /// <summary>
        /// You disabled chatting for %0.
        /// </summary>
        public static SP_SystemMessage STR_DISABLED_OTHER_CHAT(string value0) => new SP_SystemMessage(1310009, value0);

        /// <summary>
        /// You cannot quit during a battle. Canceling in %0 seconds.
        /// </summary>
        public static SP_SystemMessage STR_CANNOT_QUIT_DURING_BATTLE(string value0) => new SP_SystemMessage(1310013, value0);

        /// <summary>
        /// You have gained %num0 Abyss Points.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_MY_ABYSS_POINT_GAIN(long num0) => new SP_SystemMessage(1320000, num0);

        /// <summary>
        /// %1 of %0 has captured the %2 Artifact.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_EVENT_WIN_ARTIFACT(string value1, string value0, string value2) => new SP_SystemMessage(1320002, value1, value0, value2);

        /// <summary>
        /// %0 has conquered %1.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_EVENT_WIN_FORT(string value0, string value1) => new SP_SystemMessage(1320003, value0, value1);

        /// <summary>
        /// The %0 Artifact has been lost to %1.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_EVENT_LOSE_ARTIFACT(string value0, string value1) => new SP_SystemMessage(1320004, value0, value1);

        /// <summary>
        /// %0 Legion lost %1.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_EVENT_LOSE_FORT(string value0, string value1) => new SP_SystemMessage(1320005, value0, value1);

        /// <summary>
        /// Your %0 skill level is not high enough.
        /// </summary>
        public static SP_SystemMessage STR_GATHER_OUT_OF_SKILL_POINT(int value0) => new SP_SystemMessage(1330001, value0);

        /// <summary>
        /// You have learned the %0 skill.
        /// </summary>
        public static SP_SystemMessage STR_GATHER_LEARNED_NEW_GATHER_SKILL(string value0) => new SP_SystemMessage(1330004, value0);

        /// <summary>
        /// Your %0 skill has been upgraded to %1 points.
        /// </summary>
        public static SP_SystemMessage STR_GATHER_SKILL_POINT_UP(string value0, string value1) => new SP_SystemMessage(1330005, value0, value1);

        /// <summary>
        /// You are gathering %0.
        /// </summary>
        public static SP_SystemMessage STR_GATHER_START_1_BASIC(string value0) => new SP_SystemMessage(1330011, value0);

        /// <summary>
        /// You are harvesting %0.
        /// </summary>
        public static SP_SystemMessage STR_GATHER_START_2_GATHER(string value0) => new SP_SystemMessage(1330012, value0);

        /// <summary>
        /// You are mining %0.
        /// </summary>
        public static SP_SystemMessage STR_GATHER_START_3_MINING(string value0) => new SP_SystemMessage(1330013, value0);

        /// <summary>
        /// You are fishing %0.
        /// </summary>
        public static SP_SystemMessage STR_GATHER_START_4_FISHING(string value0) => new SP_SystemMessage(1330014, value0);

        /// <summary>
        /// You are felling %0.
        /// </summary>
        public static SP_SystemMessage STR_GATHER_START_5_FORESTRY(string value0) => new SP_SystemMessage(1330015, value0);

        /// <summary>
        /// You have gathered %0.
        /// </summary>
        public static SP_SystemMessage STR_GATHER_SUCCESS_1_BASIC(string value0) => new SP_SystemMessage(1330016, value0);

        /// <summary>
        /// You have harvested %0.
        /// </summary>
        public static SP_SystemMessage STR_GATHER_SUCCESS_2_GATHER(string value0) => new SP_SystemMessage(1330017, value0);

        /// <summary>
        /// You have mined %0.
        /// </summary>
        public static SP_SystemMessage STR_GATHER_SUCCESS_3_MINING(string value0) => new SP_SystemMessage(1330018, value0);

        /// <summary>
        /// You have caught %0.
        /// </summary>
        public static SP_SystemMessage STR_GATHER_SUCCESS_4_FISHING(string value0) => new SP_SystemMessage(1330019, value0);

        /// <summary>
        /// You have acquired %0.
        /// </summary>
        public static SP_SystemMessage STR_GATHER_SUCCESS_5_FORESTRY(string value0) => new SP_SystemMessage(1330020, value0);

        /// <summary>
        /// You have failed to gather %0.
        /// </summary>
        public static SP_SystemMessage STR_GATHER_FAIL_1_BASIC(string value0) => new SP_SystemMessage(1330021, value0);

        /// <summary>
        /// You have failed to harvest %0.
        /// </summary>
        public static SP_SystemMessage STR_GATHER_FAIL_2_GATHER(string value0) => new SP_SystemMessage(1330022, value0);

        /// <summary>
        /// You have failed to mine %0.
        /// </summary>
        public static SP_SystemMessage STR_GATHER_FAIL_3_MINING(string value0) => new SP_SystemMessage(1330023, value0);

        /// <summary>
        /// You have failed to catch %0.
        /// </summary>
        public static SP_SystemMessage STR_GATHER_FAIL_4_FISHING(string value0) => new SP_SystemMessage(1330024, value0);

        /// <summary>
        /// You have failed to acquire %0.
        /// </summary>
        public static SP_SystemMessage STR_GATHER_FAIL_5_FORESTRY(string value0) => new SP_SystemMessage(1330025, value0);

        /// <summary>
        /// You are too far from %0 to craft.
        /// </summary>
        public static SP_SystemMessage STR_COMBINE_TOO_FAR_FROM_TOOL(string value0) => new SP_SystemMessage(1330040, value0);

        /// <summary>
        /// You cannot craft as you do not have %0.
        /// </summary>
        public static SP_SystemMessage STR_COMBINE_DO_NOT_HAVE_TOOL(string value0) => new SP_SystemMessage(1330041, value0);

        /// <summary>
        /// You cannot start crafting as you have not learned the %0 skill.
        /// </summary>
        public static SP_SystemMessage STR_COMBINE_CANT_USE(string value0) => new SP_SystemMessage(1330042, value0);

        /// <summary>
        /// Your %0 skill is not good enough yet.
        /// </summary>
        public static SP_SystemMessage STR_COMBINE_OUT_OF_SKILL_POINT(string value0) => new SP_SystemMessage(1330044, value0);

        /// <summary>
        /// You cannot craft as you do not have %0.
        /// </summary>
        public static SP_SystemMessage STR_COMBINE_NO_COMPONENT_ITEM_SINGLE(string value0) => new SP_SystemMessage(1330046, value0);

        /// <summary>
        /// You cannot craft as you do not have %num1 %0.
        /// </summary>
        public static SP_SystemMessage STR_COMBINE_NO_COMPONENT_ITEM_MULTIPLE(int num1, string value0) => new SP_SystemMessage(1330047, num1, value0);

        /// <summary>
        /// You are crafting %0.
        /// </summary>
        public static SP_SystemMessage STR_COMBINE_START(string value0) => new SP_SystemMessage(1330048, value0);

        /// <summary>
        /// You have crafted %0.
        /// </summary>
        public static SP_SystemMessage STR_COMBINE_SUCCESS(int nameId) => new SP_SystemMessage(1330049, new DescriptionId(nameId));

        /// <summary>
        /// You have failed to craft %0.
        /// </summary>
        public static SP_SystemMessage STR_COMBINE_FAIL(int nameId) => new SP_SystemMessage(1330050, new DescriptionId(nameId));

        /// <summary>
        /// You must have learned the %0 skill to use this tool.
        /// </summary>
        public static SP_SystemMessage STR_COMBINE_CANT_USE_TOOL(string value0) => new SP_SystemMessage(1330052, value0);

        /// <summary>
        /// Your %0 skill has been upgraded to %1 points.
        /// </summary>
        public static SP_SystemMessage STR_COMBINE_SKILL_POINT_UP(string value0, string value1) => new SP_SystemMessage(1330053, value0, value1);

        /// <summary>
        /// You must learn the %0 skill to start gathering.
        /// </summary>
        public static SP_SystemMessage STR_GATHER_LEARN_SKILL(int value0) => new SP_SystemMessage(1330054, value0);

        // House Bidding messages

        /// <summary>
        /// You have learned %0.
        /// </summary>
        public static SP_SystemMessage STR_CRAFT_RECIPE_LEARN(int value0, string name) => new SP_SystemMessage(1330061, "[recipe_ex:" + value0 + ";" + name + "]");

        /// <summary>
        /// You cannot learn the design because you have not learned the %0 skill.
        /// </summary>
        public static SP_SystemMessage STR_CRAFT_RECIPE_CANT_LEARN_SKILL(int nameId) => new SP_SystemMessage(1330062, new DescriptionId(nameId));

        /// <summary>
        /// Maximum skill level of %0 has been upgraded to Level %1.
        /// </summary>
        public static SP_SystemMessage STR_CRAFT_INFO_UPGRADE(string value0, string value1) => new SP_SystemMessage(1330064, value0, value1);

        /// <summary>
        /// Maximum skill level of %0 has been upgraded to Level %1.
        /// </summary>
        public static SP_SystemMessage STR_GATHERING_INFO_UPGRADE(string value0, string value1) => new SP_SystemMessage(1330067, value0, value1);

        /// <summary>
        /// Maximum skill level of %0 has been upgraded to Level %1.
        /// </summary>
        public static SP_SystemMessage STR_AERIALGATHERING_INFO_UPGRADE(string value0, string value1) => new SP_SystemMessage(1330068, value0, value1);

        /// <summary>
        /// You have started gathering %0.
        /// </summary>
        public static SP_SystemMessage STR_EXTRACT_GATHER_START_1_BASIC(string value0) => new SP_SystemMessage(1330077, value0);

        /// <summary>
        /// You have gathered %0.
        /// </summary>
        public static SP_SystemMessage STR_EXTRACT_GATHER_SUCCESS_1_BASIC(int nameId) => new SP_SystemMessage(1330078, new DescriptionId(nameId));

        /// <summary>
        /// You have failed to gather %0.
        /// </summary>
        public static SP_SystemMessage STR_EXTRACT_GATHER_FAIL_1_BASIC(string value0) => new SP_SystemMessage(1330079, value0);

        /// <summary>
        /// You were killed by %0's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PvPZONE_MY_DEATH_TO_B(string value0) => new SP_SystemMessage(1340001, value0);

        /// <summary>
        /// You were killed by %0's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_MY_DEATH_TO_B(string value0) => new SP_SystemMessage(1340002, value0);

        /// <summary>
        /// %0 has died.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_FRIENDLY_DEATH(string value0) => new SP_SystemMessage(1350000, value0);

        /// <summary>
        /// %0 was killed by %1's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_FRIENDLY_DEATH_TO_B(string value0, string value1) => new SP_SystemMessage(1350001, value0, value1);

        /// <summary>
        /// %0 has died.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_HOSTILE_DEATH(string value0) => new SP_SystemMessage(1360000, value0);

        /// <summary>
        /// You have defeated %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PvPZONE_HOSTILE_DEATH_TO_ME(string value0) => new SP_SystemMessage(1360001, value0);

        /// <summary>
        /// %0 has defeated %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PvPZONE_HOSTILE_DEATH_TO_B(string value0, string value1) => new SP_SystemMessage(1360002, value0, value1);

        /// <summary>
        /// You have defeated %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_HOSTILE_DEATH_TO_ME(string value0) => new SP_SystemMessage(1360003, value0);

        /// <summary>
        /// %0 has defeated %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_HOSTILE_DEATH_TO_B(string value0, string value1) => new SP_SystemMessage(1360004, value0, value1);

        /// <summary>
        /// You have gained %num1 XP from %0.
        /// </summary>
        public static SP_SystemMessage STR_GET_EXP(string value0, long num1) => new SP_SystemMessage(1370000, value0, num1);

        public static SP_SystemMessage STR_GET_EXP_DESC(int nameId, long num1) => new SP_SystemMessage(1370000, new DescriptionId(nameId), num1);

        /// <summary>
        /// You have earned %0 XP.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_MY_EXP_GAIN(string value0) => new SP_SystemMessage(1370001, value0);

        /// <summary>
        /// You have gained %num0 XP.
        /// </summary>
        public static SP_SystemMessage STR_GET_EXP2(long num0) => new SP_SystemMessage(1370002, num0);

        /// <summary>
        /// %0 has received %num1 XP.
        /// </summary>
        public static SP_SystemMessage STR_ENSLAVE_GIVE_EXP_TO_PET_GET_EXP(string value0, int num1) => new SP_SystemMessage(1370003, value0, num1);

        /// <summary>
        /// %0 has lost %num1 XP.
        /// </summary>
        public static SP_SystemMessage STR_ENSLAVE_PET_LOSS_EXP(string value0, int num1) => new SP_SystemMessage(1370004, value0, num1);

        /// <summary>
        /// You distributed %1 Kinah each to %0 members.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_DISTRIBUTE_GOLD(string value1, string value0) => new SP_SystemMessage(1380000, value1, value0);

        /// <summary>
        /// You have earned %num0 Kinah.
        /// </summary>
        public static SP_SystemMessage STR_MSG_GETMONEY(int num0) => new SP_SystemMessage(1380001, num0);

        /// <summary>
        /// You received a refund of %num0 Kinah.
        /// </summary>
        public static SP_SystemMessage STR_MSG_REFUND_MONEY_SYSTEM(int num0) => new SP_SystemMessage(1380002, num0);

        /// <summary>
        /// You have acquired %0.
        /// </summary>
        public static SP_SystemMessage STR_GET_ITEM1(string value0) => new SP_SystemMessage(1390000, value0);

        /// <summary>
        /// %0 has acquired %1.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ITEM_WIN(string value0, string value1) => new SP_SystemMessage(1390001, value0, value1);

        /// <summary>
        /// %0 has acquired %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_GET_ITEM_PARTYNOTICE(string value0, int nameId) => new SP_SystemMessage(1390002, value0, new DescriptionId(nameId));

        /// <summary>
        /// %0 has acquired %1.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_ITEM_WIN(string value0, string value1) => new SP_SystemMessage(1390003, value0, value1);

        /// <summary>
        /// You have acquired %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_GET_ITEM(string value0) => new SP_SystemMessage(1390004, value0);

        /// <summary>
        /// You have acquired %num1 %0(s).
        /// </summary>
        public static SP_SystemMessage STR_MSG_GET_ITEM_MULTI(int num1, string value0s) => new SP_SystemMessage(1390005, num1, value0s);

        /// <summary>
        /// You cannot send a mail to %0 because his/her mailbox is full.
        /// </summary>
        public static SP_SystemMessage STR_MAIL_MSG_RECIPIENT_MAILBOX_FULL(string value0) => new SP_SystemMessage(1390113, value0);

        /// <summary>
        /// %0 is currently refusing the View Detail access.
        /// </summary>
        public static SP_SystemMessage STR_MSG_REJECTED_WATCH(string value0) => new SP_SystemMessage(1390114, value0);

        /// <summary>
        /// %0 is currently rejecting trade requests.
        /// </summary>
        public static SP_SystemMessage STR_MSG_REJECTED_TRADE(string value0) => new SP_SystemMessage(1390115, value0);

        /// <summary>
        /// %0 is currently rejecting group invitations.
        /// </summary>
        public static SP_SystemMessage STR_MSG_REJECTED_INVITE_PARTY(string value0) => new SP_SystemMessage(1390116, value0);

        /// <summary>
        /// %0 is currently rejecting alliance invitations.
        /// </summary>
        public static SP_SystemMessage STR_MSG_REJECTED_INVITE_FORCE(string value0) => new SP_SystemMessage(1390117, value0);

        /// <summary>
        /// %0 is currently rejecting Legion invitations.
        /// </summary>
        public static SP_SystemMessage STR_MSG_REJECTED_INVITE_GUILD(string value0) => new SP_SystemMessage(1390118, value0);

        /// <summary>
        /// %0 is not currently accepting friend requests.
        /// </summary>
        public static SP_SystemMessage STR_MSG_REJECTED_FRIEND(string value0) => new SP_SystemMessage(1390119, value0);

        /// <summary>
        /// %0 is not currently accepting duel requests.
        /// </summary>
        public static SP_SystemMessage STR_MSG_REJECTED_DUEL(string value0) => new SP_SystemMessage(1390120, value0);

        /// <summary>
        /// You started using the %0 skill.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_TOGGLE_SKILL_TURNED_ON(string value0) => new SP_SystemMessage(1390121, value0);

        /// <summary>
        /// You have entered zone channel %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_TELEPORT_ZONECHANNEL(string value0) => new SP_SystemMessage(1390122, value0);

        /// <summary>
        /// Your Note: %0
        /// </summary>
        public static SP_SystemMessage STR_MSG_READ_TODAY_WORDS(string value0) => new SP_SystemMessage(1390124, value0);

        /// <summary>
        /// %0 resisted your attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_RESISTED_ME_TO_B(string value0) => new SP_SystemMessage(1390131, value0);

        /// <summary>
        /// You resisted %0's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_RESISTED_A_TO_ME(string value0) => new SP_SystemMessage(1390132, value0);

        /// <summary>
        /// %1 resisted %0's attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_RESISTED_A_TO_B(string value1, string value0) => new SP_SystemMessage(1390133, value1, value0);

        /// <summary>
        /// You changed the connection status to %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_CONNECTION_STATUS(string value0) => new SP_SystemMessage(1390134, value0);

        /// <summary>
        /// You changed the group to the %0 state.
        /// </summary>
        public static SP_SystemMessage STR_MSG_MY_PARTY_STATE(string value0) => new SP_SystemMessage(1390135, value0);

        /// <summary>
        /// Your accumulated play time is %0 hour(s) %1 minute(s). Your accumulated
        /// rest time is %2 hour(s) %3 minute(s).
        /// </summary>
        public static SP_SystemMessage STR_NORMAL_REMAIN_PLAYTIME(string value0, string value1, string value2, string value3) => new SP_SystemMessage(1390141, value0, value1, value2, value3);

        /// <summary>
        /// Your accumulated rest time is %0 hour(s) %1 minute(s).
        /// </summary>
        public static SP_SystemMessage STR_HEALTH_REMAIN_PLAYTIME(string value0, string value1) => new SP_SystemMessage(1390142, value0, value1);

        /// <summary>
        /// Real Time: %0 %1
        /// </summary>
        public static SP_SystemMessage STR_MSG_LOCAL_TIME(string value0, string value1) => new SP_SystemMessage(1390145, value0, value1);

        /// <summary>
        /// Game Time: %0 %1
        /// </summary>
        public static SP_SystemMessage STR_MSG_GAME_TIME(string value0, string value1) => new SP_SystemMessage(1390146, value0, value1);

        /// <summary>
        /// The name must be entered in the form of [%0 character name].
        /// </summary>
        public static SP_SystemMessage STR_MSG_CHAT_CMD_NEED_NAME_FIELD(string value0) => new SP_SystemMessage(1390153, value0);

        // new 4.8 stigma system start

        /// <summary>
        /// %1 of %0 uses %3 in %2.
        /// </summary>
        public static SP_SystemMessage STR_SKILL_ABYSS_SKILL_IS_FIRED(PlayerObject player, int skillNameId) => new SP_SystemMessage(1390155, new DescriptionId(player.Race.GetNameId()), player.Name, "%SubZone:" + player.WorldPosition.WorldId + " " + player.WorldPosition.X + " " + player.WorldPosition.Y + " " + player.WorldPosition.Z, new DescriptionId(skillNameId));

        /// <summary>
        /// You rolled the dice and got %0 (max. %num1).
        /// </summary>
        public static SP_SystemMessage STR_MSG_DICE_RESULT_ME(int value0, int num1) => new SP_SystemMessage(1390162, value0, num1);

        /// <summary>
        /// %0 rolled the dice and got %1 (max. %num2).
        /// </summary>
        public static SP_SystemMessage STR_MSG_DICE_RESULT_OTHER(string value0, int value1, int num2) => new SP_SystemMessage(1390163, value0, value1, num2);

        /// <summary>
        /// %0 gave up rolling the dice.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DICE_GIVEUP_OTHER(string value0) => new SP_SystemMessage(1390165, value0);

        /// <summary>
        /// You are now the owner of %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_LOOT_GET_ITEM_ME(int nameId) => new SP_SystemMessage(1390180, new DescriptionId(nameId));

        /// <summary>
        /// %0 is now the owner of %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_LOOT_GET_ITEM_OTHER(string value0, int nameId) => new SP_SystemMessage(1390181, value0, new DescriptionId(nameId));
        // new 4.8 stigma system end

        /// <summary>
        /// %0 settled the account instantly.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PAY_RESULT_OTHER(string value0) => new SP_SystemMessage(1390184, value0);

        /// <summary>
        /// Your bid was successful and %num0 Kinah has been deducted.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PAY_ACCOUNT_ME(long highestValue) => new SP_SystemMessage(1390185, highestValue);

        /// <summary>
        /// It was won by %0 for %num1 Kinah.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PAY_ACCOUNT_OTHER(string value0, long highestValue) => new SP_SystemMessage(1390186, value0, highestValue);

        /// <summary>
        /// %num0 Kinah is distributed %num2 Kinah each to %1 members.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PAY_DISTRIBUTE(long highestValue, int num2, long distributeKinah) => new SP_SystemMessage(1390187, highestValue, num2, distributeKinah);

        /// <summary>
        /// You pause %0 temporarily.
        /// </summary>
        public static SP_SystemMessage STR_MSG_LOOT_PAUSE_START_ME(string value0) => new SP_SystemMessage(1390188, value0);

        /// <summary>
        /// %0 pauses %1 temporarily.
        /// </summary>
        public static SP_SystemMessage STR_MSG_LOOT_PAUSE_START_OTHER(string value0, string value1) => new SP_SystemMessage(1390189, value0, value1);

        /// <summary>
        /// %0 ended the pause state of %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_LOOT_PAUSE_END_ME(string value0, string value1) => new SP_SystemMessage(1390190, value0, value1);

        /// <summary>
        /// %0 unpauses %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_LOOT_PAUSE_END_OTHER(string value0, string value1) => new SP_SystemMessage(1390191, value0, value1);

        /// <summary>
        /// You rolled the dice and got a %0 (1~%1).
        /// </summary>
        public static SP_SystemMessage STR_MSG_DICE_RESULT_EX_ME(string value0) => new SP_SystemMessage(1390193, value0);

        /// <summary>
        /// %0's rolled the dice and got a %1 (1~%2).
        /// </summary>
        public static SP_SystemMessage STR_MSG_DICE_RESULT_EX_OTHER(string value0, string value1) => new SP_SystemMessage(1390194, value0, value1);

        /// <summary>
        /// %1 of the %0 killed the Guardian General.
        /// </summary>
        public static SP_SystemMessage STR_ABYSS_BOSS_KILLED(string value1, string value0) => new SP_SystemMessage(1390195, value1, value0);

        /// <summary>
        /// %1 of the %0 has destroyed the Balaur Battleship Dredgion.
        /// </summary>
        public static SP_SystemMessage STR_ABYSS_CARRIER_KILLED(string value1, string value0) => new SP_SystemMessage(1390196, value1, value0);

        /// <summary>
        /// %0 seconds remain until you can cast it again.
        /// </summary>
        public static SP_SystemMessage STR_ARTIFACT_INITIAL_TIME(string value0) => new SP_SystemMessage(1390197, value0);

        /// <summary>
        /// %0 captured the %1 Artifact.
        /// </summary>
        public static SP_SystemMessage STR_EVENT_WIN_ARTIFACT(string value0, string value1) => new SP_SystemMessage(1390203, value0, value1);

        /// <summary>
        /// %0 lost the %1 Artifact.
        /// </summary>
        public static SP_SystemMessage STR_EVENT_LOSE_ARTIFACT(string value0, string value1) => new SP_SystemMessage(1390204, value0, value1);

        /// <summary>
        /// %1 of the %0 has destroyed the Balaur Battleship Dredgion.
        /// </summary>
        public static SP_SystemMessage STR_ABYSS_GUILD_CARRIER_KILLED(string value1, string value0) => new SP_SystemMessage(1390206, value1, value0);

        /// <summary>
        /// You have captured the %0 Artifact.
        /// </summary>
        public static SP_SystemMessage STR_ARTIFACT_WIN_FORT_TO_ME(string value0) => new SP_SystemMessage(1390207, value0);

        /// <summary>
        /// %1 of %0 has captured the %2 Artifact.
        /// </summary>
        public static SP_SystemMessage STR_ARTIFACT_WIN_FORT(string value1, string value0, string value2) => new SP_SystemMessage(1390208, value1, value0, value2);

        /// <summary>
        /// The %0 Artifact has been lost to %1.
        /// </summary>
        public static SP_SystemMessage STR_ARTIFACT_LOSE_FORT(string value0, string value1) => new SP_SystemMessage(1390209, value0, value1);

        /// <summary>
        /// Playing Time: %0
        /// </summary>
        public static SP_SystemMessage STR_MSG_PLAYING_TIME(string value0) => new SP_SystemMessage(1390213, value0);

        /// <summary>
        /// [Abyss Logon] 4.9
        /// </summary>

        /// <summary>
        /// You have played for %0 hour(s). Please take a break.
        /// </summary>
        public static SP_SystemMessage STR_MSG_NOTIFY_PLAYING_TIME(string value0) => new SP_SystemMessage(1390214, value0);

        /// <summary>
        /// You have joined the %0 Legion.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_INVITE_I_JOINED(string value0) => new SP_SystemMessage(1390215, value0);

        /// <summary>
        /// You recovered %num0 HP.
        /// </summary>
        public static SP_SystemMessage _STR_MSG_Heal_TO_ME(int num0) => new SP_SystemMessage(1390216, num0);

        /// <summary>
        /// Gp Delete Daily
        /// </summary>

        /// <summary>
        /// You can only buy one %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_CAN_BUY_ONLY_ONE(string value0) => new SP_SystemMessage(1390217, value0);

        /// <summary>
        /// Registering %0 on the quality item distribution list.
        /// </summary>
        public static SP_SystemMessage STR_MSG_LOOT_LISTING_ITEM(string value0) => new SP_SystemMessage(1390218, value0);

        /// <summary>
        /// %0 is one of the quality items waiting to be distributed.
        /// </summary>
        public static SP_SystemMessage STR_MSG_LOOT_ALREADY_DISTRIBUTING_ITEM(int nameId) => new SP_SystemMessage(1390219, new DescriptionId(nameId));

        /// <summary>
        /// The skill level for the %0 skill does not increase as the difficulty is
        /// too low.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DONT_GET_PRODUCTION_EXP(int nameId) => new SP_SystemMessage(1390221, new DescriptionId(nameId));

        /// <summary>
        /// You have sent a friend request to %0.
        /// </summary>
        public static SP_SystemMessage STR_BUDDY_REQUEST_ADD(string value0) => new SP_SystemMessage(1390224, value0);

        /// <summary>
        /// %0 gave up the Bidding.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PAY_GIVEUP_OTHER(string value0) => new SP_SystemMessage(1390229, value0);

        /// <summary>
        /// You cannot use this function in %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DISABLE(string value0) => new SP_SystemMessage(1390230, value0);

        /// <summary>
        /// The registered Kisk can resurrect %num0 times more.
        /// </summary>
        public static SP_SystemMessage STR_BINDSTONE_CAPACITY_LIMITTED_ALARM(int num0) => new SP_SystemMessage(1390231, num0);

        /// <summary>
        /// Your Abyss Rank has changed to %0.
        /// </summary>
        public static SP_SystemMessage STR_ABYSS_CHANGE_RANK(string value0) => new SP_SystemMessage(1390232, value0);

        /// <summary>
        /// Your Abyss Rank has been changed to %0. Check the changed ranking on the
        /// Abyss Ranking Window.
        /// </summary>
        public static SP_SystemMessage STR_ABYSS_CHANGE_RANK_THIS_WEEK(string value0) => new SP_SystemMessage(1390235, value0);

        /// <summary>
        /// You have learned the skill, %0 (Level - %1).
        /// </summary>
        public static SP_SystemMessage STR_SKILL_LEARNED_ABYSS_SKILL(string value0, string value1) => new SP_SystemMessage(1390236, value0, value1);

        /// <summary>
        /// You have acquired the %0 title.
        /// </summary>
        public static SP_SystemMessage STR_MSG_GET_CASH_TITLE(int value0) => new SP_SystemMessage(1390242, new DescriptionId(value0));

        /// <summary>
        /// You have acquired the %0 emote.
        /// </summary>
        public static SP_SystemMessage STR_MSG_GET_CASH_SOCIALACTION(string value0) => new SP_SystemMessage(1390243, value0);

        /// <summary>
        /// The usage time of %0 title has expired.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DELETE_CASH_TITLE_BY_TIMEOUT(string value0) => new SP_SystemMessage(1390244, value0);

        /// <summary>
        /// Usage time for the %0 emote has expired.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DELETE_CASH_SOCIALACTION_BY_TIMEOUT(string value0) => new SP_SystemMessage(1390245, value0);

        /// <summary>
        /// You distributed %num0 Kinah to %num1 people, giving each %num2 Kinah.
        /// </summary>
        public static SP_SystemMessage STR_MSG_SPLIT_ME_TO_B(int num0, int num1, int num2) => new SP_SystemMessage(1390247, num0, num1, num2);

        /// <summary>
        /// %0 distributed %num1 Kinah among %num2 people, giving %num3 Kinah each.
        /// </summary>
        public static SP_SystemMessage STR_MSG_SPLIT_B_TO_ME(string value0, int num1, int num2, int num3) => new SP_SystemMessage(1390248, value0, num1, num2, num3);

        /// <summary>
        /// The search found %num0 characters (max. 110).
        /// </summary>
        public static SP_SystemMessage STR_MSG_WHO_DIALOG_RESULT(int num0) => new SP_SystemMessage(1390249, num0);

        /// <summary>
        /// Group loot policy is now %0. %1 items will be distributed by %2.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PARTY_LOOTING_CHANGED_RULE(string value0, string value1, string value2) => new SP_SystemMessage(1390250, value0, value1, value2);

        /// <summary>
        /// Alliance loot policy is now %0. %1 items will be distributed by %2.
        /// </summary>
        public static SP_SystemMessage STR_MSG_FORCE_LOOTING_CHANGED_RULE(string value0, string value1, string value2) => new SP_SystemMessage(1390251, value0, value1, value2);

        /// <summary>
        /// A report for the character %0 has been received. You have %1 auto hunting
        /// reports remaining.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ACCUSE_SUBMIT(string value0, string value1) => new SP_SystemMessage(1390258, value0, value1);

        /// <summary>
        /// Only % minutes have passes since the last report.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ACCUSE_CANNOT_SUBMIT(string value) => new SP_SystemMessage(1390259, value);

        /// <summary>
        /// There is a charged item issued to the account. Do you want %0 to have the
        /// charged item?
        /// </summary>
        public static SP_SystemMessage STR_LOGIN_WARNING_GET_ITEM1(string value0) => new SP_SystemMessage(1390260, value0);

        /// <summary>
        /// Once the item is given, it cannot be used by other characters. Are you
        /// sure you want to keep it in %0?
        /// </summary>
        public static SP_SystemMessage STR_LOGIN_WARNING_GET_ITEM2(string value0) => new SP_SystemMessage(1390261, value0);

        /// <summary>
        /// %0 rolled the highest (%0 rolled %1, while you rolled %2).
        /// </summary>
        public static SP_SystemMessage STR_MSG_GET_ITEM_PARTYNOTICE_DICE(string value0, string value3, string value1, string value2) => new SP_SystemMessage(1390266, value0, value3, value1, value2);

        /// <summary>
        /// %0 rolled the highest (%0 rolled %1, while you passed).
        /// </summary>
        public static SP_SystemMessage STR_MSG_GET_ITEM_PARTYNOTICE_DICE_GIVEUP_ROLL(string value0, string value2, string value1) => new SP_SystemMessage(1390267, value0, value2, value1);

        /// <summary>
        /// A now-disconnected player rolled the highest (they winner rolled %1,
        /// while you rolled %1).
        /// </summary>
        public static SP_SystemMessage STR_MSG_GET_ITEM_PARTYNOTICE_DICE_OFFLINE_WINNER(string value1, string value2) => new SP_SystemMessage(1390270, value1, value2);

        /// <summary>
        /// A now-disconnected player rolled the highest (they winner rolled %1,
        /// while you passed).
        /// </summary>
        public static SP_SystemMessage STR_MSG_GET_ITEM_PARTYNOTICE_DICE_GIVEUP_ROLL_OFFLINE_WINNER(string value1) => new SP_SystemMessage(1390271, value1);

        /// <summary>
        /// %0 Shouts:
        /// </summary>
        public static SP_SystemMessage STR_CMD_SHOUT_OUTPUT(string value0) => new SP_SystemMessage(1400000, value0);

        /// <summary>
        /// %0 is asking for help from %1.
        /// </summary>
        public static SP_SystemMessage STR_CMD_SHOUT_OUTPUT1(string value0, string value1) => new SP_SystemMessage(1400001, value0, value1);

        /// <summary>
        /// %0 Shouts:
        /// </summary>
        public static SP_SystemMessage STR_CMD_SHOUT_OUTPUT_NPC(string value0) => new SP_SystemMessage(1400002, value0);

        /// <summary>
        /// %0 is asking for help from %1.
        /// </summary>
        public static SP_SystemMessage STR_CMD_SHOUT_OUTPUT1_NPC(string value0, string value1) => new SP_SystemMessage(1400003, value0, value1);

        /// <summary>
        /// %0 Whispers:
        /// </summary>
        public static SP_SystemMessage STR_CMD_WHISHPER_OUTPUT(string value0) => new SP_SystemMessage(1400006, value0);

        /// <summary>
        /// %0 Whispers:
        /// </summary>
        public static SP_SystemMessage STR_CMD_WHISHPER_OUTPUT_NPC(string value0) => new SP_SystemMessage(1400007, value0);

        /// <summary>
        /// You Whisper to %1: %0
        /// </summary>
        public static SP_SystemMessage STR_CMD_WHISHPER_INPUT(string value1, string value0) => new SP_SystemMessage(1400008, value1, value0);

        /// <summary>
        /// %0 has joined your group.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_HE_ENTERED_PARTY(string value0) => new SP_SystemMessage(1400009, value0);

        /// <summary>
        /// Your group has joined %0's alliance.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_ENTER_WITH_PARTY(string value0) => new SP_SystemMessage(1400010, value0);

        /// <summary>
        /// %0 has joined the alliance.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_ENTER_HIM(string value0) => new SP_SystemMessage(1400011, value0);

        /// <summary>
        /// %0's group has joined the alliance.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_ENTER_WITH_HIS_PARTY(string value0) => new SP_SystemMessage(1400012, value0);

        /// <summary>
        /// %0 has joined the alliance.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_HE_ENTERED_FORCE(string value0) => new SP_SystemMessage(1400013, value0);

        /// <summary>
        /// %0's group has joined the alliance.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_HIS_PARTY_ENTERED_ALLIANCE(string value0) => new SP_SystemMessage(1400014, value0);

        /// <summary>
        /// %0 has joined the alliance.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_HE_ENTERED_ALLIANCE(string value0) => new SP_SystemMessage(1400017, value0);

        /// <summary>
        /// You have joined %0's allliance.
        /// </summary>
        public static SP_SystemMessage STR_FORCE_ENTER_MEMBER(string value0) => new SP_SystemMessage(1400018, value0);

        /// <summary>
        /// Legion Message: %0 %DATETIME1
        /// </summary>
        public static SP_SystemMessage STR_GUILD_NOTICE(string value0, long i) => new SP_SystemMessage(1400019, value0, i, 2);

        /// <summary>
        /// %0 killed the Guardian General.
        /// </summary>
        public static SP_SystemMessage STR_ABYSS_NPC_BOSS_KILLED(string value0) => new SP_SystemMessage(1400021, value0);

        /// <summary>
        /// %0 %1 %2 has died in %3.
        /// </summary>
        public static SP_SystemMessage STR_ABYSS_ORDER_RANKER_DIE(PlayerObject victim, int rankDescId) => new SP_SystemMessage(1400023, new DescriptionId(rankDescId), rankDescId, victim.Name, "%SubZone:" + victim.WorldPosition.WorldId + " " + victim.WorldPosition.X + " " + victim.WorldPosition.Y + " " + victim.WorldPosition.Z);

        /// <summary>
        /// You cannot continue the battle as you have insufficient Abyss Points. You
        /// will be resurrected at %1 if nothing is entered within %0 minutes.
        /// </summary>
        public static SP_SystemMessage STR_CANNOT_RESURRECT_HERE_BY_ABYSS_POINT_ZERO(string value1, string value0) => new SP_SystemMessage(1400024, value1, value0);

        /// <summary>
        /// %0 has used the Gate Guardian Stone to repair the castle gate by %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_REPAIR_ABYSS_DOOR(string value0, string value1) => new SP_SystemMessage(1400025, value0, value1);

        /// <summary>
        /// You have obtained %0 from the Internet Cafe Event.
        /// </summary>
        public static SP_SystemMessage STR_MSG_GET_PCBANG_ITEM(string value0) => new SP_SystemMessage(1400026, value0);

        /// <summary>
        /// %WORLDNAME0% region restricts access. You cannot reenter the region for
        /// %1 hour(s) if all your group members left the region or if you left the
        /// current group.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_COOL_TIME_HOUR(string worldname0, string value1) => new SP_SystemMessage(1400027, worldname0, value1);

        /// <summary>
        /// %WORLDNAME0% region restricts access. You cannot reenter the region for
        /// %1 minute(s) if all your group members left the region or if you left the
        /// current group.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_COOL_TIME_MIN(string worldname0, string value1) => new SP_SystemMessage(1400028, worldname0, value1);

        /// <summary>
        /// You may enter %WORLDNAME0 again after %1 hour(s).
        /// </summary>
        public static SP_SystemMessage STR_MSG_CANNOT_ENTER_INSTANCE_COOL_TIME_HOUR(string worldname0, string value1) => new SP_SystemMessage(1400029, worldname0, value1);

        /// <summary>
        /// You may enter %WORLDNAME0 again after %1 minute(s).
        /// </summary>
        public static SP_SystemMessage STR_MSG_CANNOT_ENTER_INSTANCE_COOL_TIME_MIN(string worldname0, string value1) => new SP_SystemMessage(1400030, worldname0, value1);

        /// <summary>
        /// You can enter %0 area now.
        /// </summary>
        public static SP_SystemMessage STR_MSG_CAN_ENTER_INSTANCE(string value0) => new SP_SystemMessage(1400031, value0);

        /// <summary>
        /// %0: %1(%2)
        /// </summary>
        public static SP_SystemMessage STR_MSG_CHECK_INSTANCE_COOL_TIME() => new SP_SystemMessage(1400032);

        /// <summary>
        /// Usage time for %0 has expired.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DELETE_CASH_ITEM_BY_TIMEOUT(string value0) => new SP_SystemMessage(1400034, value0);

        /// <summary>
        /// Your trial has ended. %1, We hope you've enjoyed playing Aion! To
        /// continue to play, purchase Aion. Go to AionOnline.com to buy now!
        /// </summary>
        public static SP_SystemMessage STR_MSG_LEVEL_LIMIT_FREE_TIME(string value1) => new SP_SystemMessage(1400036, value1);

        /// <summary>
        /// You may enter %0 again after %1 hour(s).
        /// </summary>
        public static SP_SystemMessage STR_MSG_CANNOT_ENTER_INSTANCE_COOL_TIME_HOUR_CLIENT(string value0, string value1) => new SP_SystemMessage(1400037, value0, value1);

        /// <summary>
        /// You may enter %0 again after %1 minute(s).
        /// </summary>
        public static SP_SystemMessage STR_MSG_CANNOT_ENTER_INSTANCE_COOL_TIME_MIN_CLIENT(string value0, string value1) => new SP_SystemMessage(1400038, value0, value1);

        /// <summary>
        /// You have exited the Instanced Zone. This zone will be reset in %0
        /// minutes.
        /// </summary>
        public static SP_SystemMessage STR_MSG_LEAVE_INSTANCE(string value0) => new SP_SystemMessage(1400044, value0);

        /// <summary>
        /// You have exited the Instanced Zone. This zone will be reset in %0
        /// minutes.
        /// </summary>
        public static SP_SystemMessage STR_MSG_LEAVE_INSTANCE_PARTY(string value0) => new SP_SystemMessage(1400045, value0);

        /// <summary>
        /// You have exited the Instanced Zone. This zone will be reset in %0
        /// minutes.
        /// </summary>
        public static SP_SystemMessage STR_MSG_LEAVE_INSTANCE_FORCE(string value0) => new SP_SystemMessage(1400046, value0);

        /// <summary>
        /// The playing time remaining is %*0, and there are %1 items of pre-paid
        /// credits left.
        /// </summary>
        public static SP_SystemMessage STR_MSG_REMAIN_PLAYTIME_WITH_RESERVATION(string value0, string value1) => new SP_SystemMessage(1400048, value0, value1);

        /// <summary>
        /// The playing time will expire in %*0. If you wish to continue using the
        /// service, please make additional payments on the Billing Page of the
        /// Plaync website.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ALARM_REMAIN_PLAYTIME(string value0) => new SP_SystemMessage(1400049, value0);

        /// <summary>
        /// You have %*0 playing time remaining. Pre-paid credit will be applied
        /// afterward.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ALARM_REMAIN_PLAYTIME_WITH_RESERVATION(string value0) => new SP_SystemMessage(1400050, value0);

        /// <summary>
        /// The playing time has expired, and the game will end automatically in %*0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COUNT_REMAIN_PLAYTIME(string value0) => new SP_SystemMessage(1400051, value0);

        /// <summary>
        /// The playing time will expire in %*0. Pre-paid credit will be applied
        /// after it expires.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COUNT_REMAIN_PLAYTIME_WITH_RESERVATION(string value0) => new SP_SystemMessage(1400052, value0);

        /// <summary>
        /// You must wait %DURATIONTIME0 to use the channel change function. Time
        /// Remaining: %DURATIONTIME1
        /// </summary>
        public static SP_SystemMessage STR_MSG_REMAIN_CHANGE_CHANNEL_COOLTIME(string durationtime0, string durationtime1) => new SP_SystemMessage(1400068, durationtime0, durationtime1);

        /// <summary>
        /// You entered into the Phase %num0 Restriction state because the auto
        /// hunting reports have accumulated. You can check the Restriction Phase and
        /// the Release Time by typing the '/Restriction' command.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ACCUSE_UPGRADE_LEVEL(int num0) => new SP_SystemMessage(1400069, num0);

        /// <summary>
        /// Your restriction phase has been lowered to %num0 as you played fair for a
        /// certain period of time. Please continue to play the game in a proper
        /// manner.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ACCUSE_DEGRADE_LEVEL(int num0) => new SP_SystemMessage(1400070, num0);

        /// <summary>
        /// You are currently at Phase 1 Restriction State, and will be released in
        /// %0 minutes. While not affecting your game play in anyway, a continued
        /// accumulation of reports will however raise the Restriction Phase and will
        /// limit your gaining of XP and items.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ACCUSE_INFO_1_LEVEL(string value0) => new SP_SystemMessage(1400071, value0);

        /// <summary>
        /// You are currently in Phase 2 Restriction State, and will be downgraded to
        /// Phase 1 in %0 minutes. You now receive less XP, Kinah and Abyss Points,
        /// and the chance of successful gathering and extraction has been decreased.
        /// You will face greater restrictions if reports continue to accumulate.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ACCUSE_INFO_2_LEVEL(string value0) => new SP_SystemMessage(1400072, value0);

        /// <summary>
        /// You are currently in Phase 3 Restriction State and will be downgraded to
        /// Phase 2 in %0 minutes. You cannot acquire any loot, and you now receive
        /// less XP, Kinah and Abyss Points, and the chance of successful gathering
        /// and extraction has been significantly decreased. You are banned from
        /// joining a Group or Alliance. You will face greater restrictions if
        /// reports continue to accumulate.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ACCUSE_INFO_3_LEVEL(string value0) => new SP_SystemMessage(1400073, value0);

        /// <summary>
        /// You are currently at Phase 4 Restriction State and will be downgraded to
        /// Phase 3 in %0 minutes. You cannot acquire any loot, XP, Kinah, or Abyss
        /// Points, and are unable to gather or extract any items. You are also
        /// banned from joining a Group or Alliance.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ACCUSE_INFO_4_LEVEL(string value0) => new SP_SystemMessage(1400074, value0);

        /// <summary>
        /// %0 is not an appearance-modified item.
        /// </summary>
        public static SP_SystemMessage STR_MSG_NOT_SKIN_CHANGED_ITEM(string value0) => new SP_SystemMessage(1400084, value0);

        /// <summary>
        /// You cannot issue commands in %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_SUMMON_CANT_ORDER_BY_INVALID_STANCE(string value0) => new SP_SystemMessage(1400087, value0);

        /// <summary>
        /// You currently have %0 auto hunting reports left.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ACCUSE_COUNT_INFO(string value0) => new SP_SystemMessage(1400091, value0);

        /// <summary>
        /// %0 cannot be summoned right now.
        /// </summary>
        public static SP_SystemMessage STR_MSG_Recall_CANNOT_ACCEPT_EFFECT(string value0) => new SP_SystemMessage(1400097, value0);

        /// <summary>
        /// Summoning of %0 is cancelled as the confirmation stand-by time has been
        /// exceeded.
        /// </summary>
        public static SP_SystemMessage STR_MSG_Recall_DONOT_ACCEPT_EFFECT(string value0) => new SP_SystemMessage(1400098, value0);

        /// <summary>
        /// You declined %0's summoning.
        /// </summary>
        public static SP_SystemMessage STR_MSG_Recall_Reject_EFFECT(string value0) => new SP_SystemMessage(1400099, value0);

        /// <summary>
        /// %0 declined your summoning.
        /// </summary>
        public static SP_SystemMessage STR_MSG_Recall_Rejected_EFFECT(string value0) => new SP_SystemMessage(1400100, value0);

        /// <summary>
        /// Summoning of %0 is cancelled.
        /// </summary>
        public static SP_SystemMessage STR_MSG_Recall_CANCEL_EFFECT(string value0) => new SP_SystemMessage(1400101, value0);

        /// <summary>
        /// You cannot summon %0 as you are already under the same effect.
        /// </summary>
        public static SP_SystemMessage STR_MSG_Recall_DUPLICATE_EFFECT(string value0) => new SP_SystemMessage(1400102, value0);

        /// <summary>
        /// %0 is currently unable to join a group or a force.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ACCUSE_OTHER_IS_BANISHED(string value0) => new SP_SystemMessage(1400103, value0);

        /// <summary>
        /// You cannot register as you are not %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_BINDSTONE_CANNOT_FOR_INVALID_RIGHT(string value0) => new SP_SystemMessage(1400115, value0);

        /// <summary>
        /// You cannot send the letter to %0 because you have been blocked by the
        /// player.
        /// </summary>
        public static SP_SystemMessage STR_MSG_MAIL_CANT_FOR_YOU_EXCLUDED(string value0) => new SP_SystemMessage(1400117, value0);

        /// <summary>
        /// Network Status: %0 ms
        /// </summary>
        public static SP_SystemMessage STR_MSG_PING_RESULT(string value0) => new SP_SystemMessage(1400118, value0);

        /// <summary>
        /// You rolled the dice and got a %num0 (max. %num1).
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ITEM_DICE_CUSTOM_ME(int num0, int num1) => new SP_SystemMessage(1400125, num0, num1);

        /// <summary>
        /// You rolled the dice and got a %num0 (max. %num1).
        /// </summary>
        public static SP_SystemMessage STR_MSG_DICE_CUSTOM_ME(int num0, int num1) => new SP_SystemMessage(1400126, num0, num1);

        /// <summary>
        /// %0 rolled the dice and got a %num1 (max. %num2).
        /// </summary>
        public static SP_SystemMessage STR_MSG_DICE_CUSTOM_OTHER(string value0, int num1, int num2) => new SP_SystemMessage(1400127, value0, num1, num2);

        /// <summary>
        /// %0 has logged in.
        /// </summary>
        public static SP_SystemMessage STR_MSG_NOTIFY_LOGIN_GUILD(string value0) => new SP_SystemMessage(1400133, value0);

        /// <summary>
        /// You have sold %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PERSONAL_SHOP_SELL_ITEM(string value0) => new SP_SystemMessage(1400134, value0);

        /// <summary>
        /// You have sold %num1 %0s.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PERSONAL_SHOP_SELL_ITEM_MULTI(int num1, string value0s) => new SP_SystemMessage(1400135, num1, value0s);

        /// <summary>
        /// You are now under level %0 curse of the Empyrean Lords for killing too
        /// many lower level targets in the opposition territory.
        /// </summary>
        public static SP_SystemMessage STR_MSG_SLAYER_UPGRADE_LEVEL(string value0) => new SP_SystemMessage(1400137, value0);

        /// <summary>
        /// The curse of the Empyrean Lords has been reduced to %0 level because you
        /// haven't slaughtered the lower level targets for a certain time.
        /// </summary>
        public static SP_SystemMessage STR_MSG_SLAYER_DEGRADE_LEVEL(string value0) => new SP_SystemMessage(1400138, value0);

        /// <summary>
        /// Brave %0 has defeated notorious %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_SLAYER_DEATH_TO_B(string value0, string value1) => new SP_SystemMessage(1400140, value0, value1);

        /// <summary>
        /// Hero of Asmodian %0 killed the Divinely Punished Intruder %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_SLAYER_LIGHT_DEATH_TO_B(string value0, string value1) => new SP_SystemMessage(1400141, value0, value1);

        /// <summary>
        /// Hero of Elyos %0 killed the Divinely Punished Intruder %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_SLAYER_DARK_DEATH_TO_B(string value0, string value1) => new SP_SystemMessage(1400142, value0, value1);

        /// <summary>
        /// You are now in %0 state because you've killed too many lower level
        /// targets in the opposition territory.
        /// </summary>
        public static SP_SystemMessage STR_MSG_SLAYER_UP_LEVEL(string value0) => new SP_SystemMessage(1400143, value0);

        /// <summary>
        /// %0 has been lowered to %1 because you haven't killed the lower level
        /// targets for a certain time.
        /// </summary>
        public static SP_SystemMessage STR_MSG_SLAYER_DOWN_LEVEL(string value0, string value1) => new SP_SystemMessage(1400144, value0, value1);

        /// <summary>
        /// %0 is removed because you haven't killed the lower level targets for a
        /// certain time.
        /// </summary>
        public static SP_SystemMessage STR_MSG_SLAYER_DOWN_TO_NOMAL_LEVEL(string value0) => new SP_SystemMessage(1400145, value0);

        /// <summary>
        /// %0 is crafting %1.
        /// </summary>
        public static SP_SystemMessage STR_OTHER_combine_START(string value0, string value1) => new SP_SystemMessage(1400146, value0, value1);

        /// <summary>
        /// %0 successfully crafted %1.
        /// </summary>
        public static SP_SystemMessage STR_OTHER_combine_SUCCESS(string value0, string value1) => new SP_SystemMessage(1400147, value0, value1);

        /// <summary>
        /// %0 failed to craft %1.
        /// </summary>
        public static SP_SystemMessage STR_OTHER_combine_FAIL(string value0, string value1) => new SP_SystemMessage(1400148, value0, value1);

        /// <summary>
        /// You cannot use a Rift until the %0 is removed.
        /// </summary>
        public static SP_SystemMessage STR_CANNOT_USE_DIRECT_PORTAL_BY_SLAYER_GRADE(string value0) => new SP_SystemMessage(1400149, value0);

        /// <summary>
        /// The character name has been changed to %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_EDIT_CHAR_NAME_SUCCESS(string value0) => new SP_SystemMessage(1400157, value0);

        /// <summary>
        /// The Legion name has been changed to %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_EDIT_GUILD_NAME_SUCCESS(string value0) => new SP_SystemMessage(1400158, value0);

        /// <summary>
        /// Failed to change the name. Error code is %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_EDIT_NAME_ERROR_DEFAULT(string value0) => new SP_SystemMessage(1400159, value0);

        /// <summary>
        /// The remaining active time of the registered Kisk is %DURATIONTIME0.
        /// </summary>
        public static SP_SystemMessage STR_BINDSTONE_WARNING_REMAIN_TIME(string durationtime0) => new SP_SystemMessage(1400169, durationtime0);

        /// <summary>
        /// You can no longer use %0 as the number of allowed usage has been reached.
        /// </summary>
        public static SP_SystemMessage STR_MSG_CANT_USE_DUPLICATED_ITEM(string value0) => new SP_SystemMessage(1400177, value0);

        /// <summary>
        /// You may reenter %WORLDNAME1 after %DURATIONTIME0 has passed.
        /// </summary>
        public static SP_SystemMessage STR_MSG_CANT_INSTANCE_COOL_TIME_REMAIN(string worldname1, string durationtime0) => new SP_SystemMessage(1400178, worldname1, durationtime0);

        /// <summary>
        /// The %num0 player limit of %WORLDNAME1 has been exceeded.
        /// </summary>
        public static SP_SystemMessage STR_MSG_CANT_INSTANCE_TOO_MANY_MEMBERS(int num0, string worldname1) => new SP_SystemMessage(1400180, num0, worldname1);

        /// <summary>
        /// You have already applied to enter %WORLDNAME0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_CANT_INSTANCE_ALREADY_REGISTERED(string worldname0) => new SP_SystemMessage(1400181, worldname0);

        /// <summary>
        /// You aborted entering %0. You can apply again after 10 seconds.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_REGISTER_CANCELED(string value0) => new SP_SystemMessage(1400183, value0);

        /// <summary>
        /// You aborted entering %0. You can try again after 10 seconds.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_ENTER_GIVEUP(string value0) => new SP_SystemMessage(1400184, value0);

        /// <summary>
        /// %0 is not able to enter the Instanced Zone right now.
        /// </summary>
        public static SP_SystemMessage STR_MSG_CANT_INSTANCE_ENTER_MEMBER(string value0) => new SP_SystemMessage(1400187, value0);

        /// <summary>
        /// The number of your private channel may have been changed with the
        /// deletion of the %0 Channel.
        /// </summary>
        public static SP_SystemMessage STR_MSG_CHANGE_CHANNEL5(string value0) => new SP_SystemMessage(1400188, value0);

        /// <summary>
        /// You have applied to join %0's group.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PARTY_MATCH_JUST_SENT_APPLY(string value0) => new SP_SystemMessage(1400189, value0);

        /// <summary>
        /// You have invited %0 to join your group.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PARTY_MATCH_JUST_INVITE(string value0) => new SP_SystemMessage(1400190, value0);

        /// <summary>
        /// You have applied to join %0's alliance.
        /// </summary>
        public static SP_SystemMessage STR_MSG_FORCE_MATCH_JUST_SENT_APPLY(string value0) => new SP_SystemMessage(1400191, value0);

        /// <summary>
        /// You have invited %0 to join the alliance.
        /// </summary>
        public static SP_SystemMessage STR_MSG_FORCE_MATCH_JUST_INVITE(string value0) => new SP_SystemMessage(1400192, value0);

        /// <summary>
        /// The attack time remaining is %DURATIONTIME0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_REMAIN_TIME(string durationtime0) => new SP_SystemMessage(1400195, durationtime0);

        /// <summary>
        /// %0 is under attack.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_BOSS_ATTACKED(string value0) => new SP_SystemMessage(1400198, value0);

        /// <summary>
        /// %0 has destroyed %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_ROOM_DESTROYED(string value0, string value1) => new SP_SystemMessage(1400199, value0, value1);

        /// <summary>
        /// The %num0 player limit of %WORLDNAME1 has been exceeded.
        /// </summary>
        public static SP_SystemMessage STR_MSG_CANNOT_ENTER_INSTANCE_MAX_COUNT(int num0, string worldname1) => new SP_SystemMessage(1400201, num0, worldname1);

        /// <summary>
        /// The attack time remaining is %DURATIONTIME0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_REMAIN_TIME_60(string durationtime0) => new SP_SystemMessage(1400202, durationtime0);

        /// <summary>
        /// The attack time remaining is %DURATIONTIME0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_REMAIN_TIME_30(string durationtime0) => new SP_SystemMessage(1400203, durationtime0);

        /// <summary>
        /// The attack time remaining is %DURATIONTIME0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_REMAIN_TIME_10(string durationtime0) => new SP_SystemMessage(1400204, durationtime0);

        /// <summary>
        /// The attack time remaining is %DURATIONTIME0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_REMAIN_TIME_5(string durationtime0) => new SP_SystemMessage(1400205, durationtime0);

        /// <summary>
        /// %0 can't apply to join the selected group as he or she is already a
        /// member of an alliance.
        /// </summary>
        public static SP_SystemMessage STR_MSG_FORCE_MATCH_CANT_USE_PARTY_MATCH(string value0) => new SP_SystemMessage(1400207, value0);

        /// <summary>
        /// You must first learn the prerequisite skill to equip %0.
        /// </summary>
        public static SP_SystemMessage STR_STIGMA_TO_EQUIP_STONE_LEARN_PRESKILL(string value0) => new SP_SystemMessage(1400213, value0);

        /// <summary>
        /// You cannot deactivate %0 as it is a prerequisite skill of %1.
        /// </summary>
        public static SP_SystemMessage STR_STIGMA_CANT_UNEQUIP_STONE_FOR_AFTERSKILL(string value0, string value1) => new SP_SystemMessage(1400214, value0, value1);

        /// <summary>
        /// You already applied to join %0's group. You may apply for Recruit Group
        /// once every 15 seconds.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PARTY_MATCH_ALREADY_SENT_APPLY(string value0) => new SP_SystemMessage(1400215, value0);

        /// <summary>
        /// You already applied to join %0's force. You may apply for Recruit
        /// Alliance once every 15 seconds.
        /// </summary>
        public static SP_SystemMessage STR_MSG_FORCE_MATCH_ALREADY_SENT_APPLY(string value0) => new SP_SystemMessage(1400216, value0);

        /// <summary>
        /// %DURATIONTIME0 remaining.
        /// </summary>
        public static SP_SystemMessage STR_MSG_REMAIN_TIME(string durationtime0) => new SP_SystemMessage(1400220, durationtime0);

        /// <summary>
        /// %DURATIONTIME0 remaining.
        /// </summary>
        public static SP_SystemMessage STR_MSG_REMAIN_TIME_60(string durationtime0) => new SP_SystemMessage(1400221, durationtime0);

        /// <summary>
        /// %DURATIONTIME0 remaining.
        /// </summary>
        public static SP_SystemMessage STR_MSG_REMAIN_TIME_30(string durationtime0) => new SP_SystemMessage(1400222, durationtime0);

        /// <summary>
        /// %DURATIONTIME0 remaining.
        /// </summary>
        public static SP_SystemMessage STR_MSG_REMAIN_TIME_10(string durationtime0) => new SP_SystemMessage(1400223, durationtime0);

        /// <summary>
        /// %DURATIONTIME0 remaining.
        /// </summary>
        public static SP_SystemMessage STR_MSG_REMAIN_TIME_5(string durationtime0) => new SP_SystemMessage(1400224, durationtime0);

        /// <summary>
        /// Characters under level %0 cannot use Channel Chat.
        /// </summary>
        public static SP_SystemMessage STR_MSG_CANT_CHANNELCHAT_LEVEL(string value0) => new SP_SystemMessage(1400225, value0);

        /// <summary>
        /// %num1 %0(s) remaining.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_LEFT(int num1, string value0s) => new SP_SystemMessage(1400232, num1, value0s);

        /// <summary>
        /// You cannot enter %WORLDNAME0 as the entry time has expired.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_CANT_ENTER_FOR_TIMEOVER(string worldname0) => new SP_SystemMessage(1400235, worldname0);

        /// <summary>
        /// Exceeded %num0 points!
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_SCORE_ALARM(int num0) => new SP_SystemMessage(1400236, num0);

        /// <summary>
        /// You have gained %num1 points from %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_GET_SCORE(int num1, string value0) => new SP_SystemMessage(1400237, num1, value0);

        /// <summary>
        /// You have joined the %0 region channel.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_CHANNEL_JOIN_ZONE(string value0) => new SP_SystemMessage(1400239, value0);

        /// <summary>
        /// You have joined the %0 trade channel.
        /// </summary>
        public static SP_SystemMessage STR_CHAT_CHANNEL_JOIN_TRADE(string value0) => new SP_SystemMessage(1400240, value0);

        /// <summary>
        /// You have already sent an Unavailable message to %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PARTY_MATCH_ALREADY_SENT_DECLINE(string value0) => new SP_SystemMessage(1400241, value0);

        /// <summary>
        /// You have already sent a Reject Alliance message to %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_FORCE_MATCH_ALREADY_SENT_DECLINE(string value0) => new SP_SystemMessage(1400242, value0);

        /// <summary>
        /// %0 is open and you can now access %1.
        /// </summary>
        public static SP_SystemMessage STR_IDSHULACKSHIP_OPEN_DOOR(string value0, string value1) => new SP_SystemMessage(1400246, value0, value1);

        /// <summary>
        /// You may only battle %0 within the given time limit.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_BATTLE_TIME(string value0) => new SP_SystemMessage(1400254, value0);

        /// <summary>
        /// %0 has left the battle.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_BATTLE_END(string value0) => new SP_SystemMessage(1400255, value0);

        /// <summary>
        /// Connection will time out in %DURATIONTIME0. Please take a break.
        /// </summary>
        public static SP_SystemMessage STR_MSG_USER_KICKED_BY_TIMEOUT(string durationtime0) => new SP_SystemMessage(1400261, durationtime0);

        /// <summary>
        /// The opposition has withdrawn from the Dredgion infiltration mission. The
        /// mission will stop in %DURATIONTIME0% and you will leave the Dredgion.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ALARM_COLD_GAME_IDAB1_DREADGION(string durationtime0) => new SP_SystemMessage(1400264, durationtime0);

        /// <summary>
        /// Characters under level %0 cannot send Alliance invitations.
        /// </summary>
        public static SP_SystemMessage STR_PARTY_ALLIANCE_TOO_LOW_LEVEL_TO_INVITE(string value0) => new SP_SystemMessage(1400266, value0);

        /// <summary>
        /// Only those at or under level %0 can use %1.
        /// </summary>
        public static SP_SystemMessage STR_CANNOT_USE_ITEM_TOO_HIGH_LEVEL(int value0, int value1) => new SP_SystemMessage(1400267, value0, value1);

        /// <summary>
        /// You were poisoned during extraction and cannot extract for
        /// %DURATIONTIME0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_CAPTCHA_RESTRICTED(string durationtime0) => new SP_SystemMessage(1400268, durationtime0);

        /// <summary>
        /// Your incantation was incorrect; you failed to purify the poison. You have
        /// %0 attempts left.
        /// </summary>
        public static SP_SystemMessage STR_MSG_CAPTCHA_UNRESTRICT_FAILED_RETRY(string value0) => new SP_SystemMessage(1400271, value0);

        /// <summary>
        /// You are currently poisoned and unable to extract. (Time remaining:
        /// %DURATIONTIME0)
        /// </summary>
        public static SP_SystemMessage STR_MSG_CAPTCHA_REMAIN_RESTRICT_TIME(string durationtime0) => new SP_SystemMessage(1400273, durationtime0);

        /// <summary>
        /// You gained %num0 points.
        /// </summary>
        public static SP_SystemMessage STR_MSG_GET_SCORE_FOR_ENEMY(int num0) => new SP_SystemMessage(1400277, num0);

        /// <summary>
        /// The remaining playing time is %*0.
        /// </summary>
        public static SP_SystemMessage STR_REMAIN_PLAYTIME_CENTER_DISPLAY(string value0) => new SP_SystemMessage(1400280, value0);

        /// <summary>
        /// This modification cannot be completed as the gender or race requirements
        /// for %0 and %1 are different.
        /// </summary>
        public static SP_SystemMessage STR_CANT_CHANGE_OPPOSITE_ITEM_SKIN(string value0, string value1) => new SP_SystemMessage(1400282, value0, value1);

        /// <summary>
        /// %0 cannot be used for modification.
        /// </summary>
        public static SP_SystemMessage STR_CHANGE_ITEM_SKIN_NOT_SKIN_EXTRACTABLE_ITEM(string value0) => new SP_SystemMessage(1400283, value0);

        /// <summary>
        /// Crafting %0 has used up the recipe.
        /// </summary>
        public static SP_SystemMessage STR_COMBINE_USAGE_OVER(string value0) => new SP_SystemMessage(1400287, value0);

        /// <summary>
        /// %0 cannot be combined.
        /// </summary>
        public static SP_SystemMessage STR_COMPOUND_ERROR_NOT_AVAILABLE(int i) => new SP_SystemMessage(1400289, new DescriptionId(i));

        /// <summary>
        /// This modification cannot be completed as the equipment requirements for
        /// %0 and %1 are different.
        /// </summary>
        public static SP_SystemMessage STR_MSG_CANT_CHANGE_SKIN_OPPOSITE_REQUIREMENT(string value0, string value1) => new SP_SystemMessage(1400290, value0, value1);

        /// <summary>
        /// The appearance maintain time for %0 has expired and the appearance
        /// modification effect has been removed.
        /// </summary>
        public static SP_SystemMessage STR_MSG_SKIN_CHANGE_TIME_EXPIRED(string value0) => new SP_SystemMessage(1400291, value0);

        /// <summary>
        /// %0 is no longer vulnerable.
        /// </summary>
        public static SP_SystemMessage STR_FIELDABYSS_PVP_OFF(string value0) => new SP_SystemMessage(1400293, value0);

        /// <summary>
        /// %1 of the %0 killed the Guardian General.
        /// </summary>
        public static SP_SystemMessage STR_FIELDABYSS_BOSS_KILLED(string value1, string value0) => new SP_SystemMessage(1400295, value1, value0);

        /// <summary>
        /// %0 has conquered %1.
        /// </summary>
        public static SP_SystemMessage STR_FIELDABYSS_GUILD_WIN_CASTLE(string value0, string value1) => new SP_SystemMessage(1400297, value0, value1);

        /// <summary>
        /// %0 succeeded in conquering %1.
        /// </summary>
        public static SP_SystemMessage STR_FIELDABYSS_WIN_CASTLE(string value0, string value1) => new SP_SystemMessage(1400298, value0, value1);

        /// <summary>
        /// %0 Legion lost %1.
        /// </summary>
        public static SP_SystemMessage STR_FIELDABYSS_GUILD_CASTLE_TAKEN(string value0, string value1) => new SP_SystemMessage(1400299, value0, value1);

        /// <summary>
        /// %0 failed to defend %1.
        /// </summary>
        public static SP_SystemMessage STR_FIELDABYSS_CASTLE_TAKEN(string value0, string value1) => new SP_SystemMessage(1400300, value0, value1);

        /// <summary>
        /// %1 of %0 obtained the Artifact %2.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_EVENT_WIN_FIELDARTIFACT(string value1, string value0, string value2) => new SP_SystemMessage(1400301, value1, value0, value2);

        /// <summary>
        /// %1 lost the Artifact %0.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_EVENT_LOSE_FIELDARTIFACT(string value1, string value0) => new SP_SystemMessage(1400302, value1, value0);

        /// <summary>
        /// %1 of the %0 destroyed the Castle Gate.
        /// </summary>
        public static SP_SystemMessage STR_FIELDABYSS_DOOR_BROKEN(string value1, string value0) => new SP_SystemMessage(1400305, value1, value0);

        /// <summary>
        /// %1 of the %0 destroyed the Gate Guardian Stone.
        /// </summary>
        public static SP_SystemMessage STR_FIELDABYSS_REPAIR_BROKEN(string value1, string value0) => new SP_SystemMessage(1400308, value1, value0);

        /// <summary>
        /// %1 of %0 is activating the Artifact %2.
        /// </summary>
        public static SP_SystemMessage STR_FIELDARTIFACT_CASTING(string value1, string value0, string value2) => new SP_SystemMessage(1400313, value1, value0, value2);

        /// <summary>
        /// The Artifact %1 core of %0 has been ejected.
        /// </summary>
        public static SP_SystemMessage STR_FIELDARTIFACT_CORE_CASTING(string value1, string value0) => new SP_SystemMessage(1400314, value1, value0);

        /// <summary>
        /// The activation of the Artifact %1 of %0 was canceled.
        /// </summary>
        public static SP_SystemMessage STR_FIELDARTIFACT_CANCELED(string value1, string value0) => new SP_SystemMessage(1400315, value1, value0);

        /// <summary>
        /// %1 of %0 has activated the Artifact %2.
        /// </summary>
        public static SP_SystemMessage STR_FIELDARTIFACT_FIRE(string value1, string value0, string value2) => new SP_SystemMessage(1400316, value1, value0, value2);

        /// <summary>
        /// %1 of %0 has killed Marchutan's Agent Mastarius.
        /// </summary>
        public static SP_SystemMessage STR_FIELDABYSS_DARKBOSS_KILLED(string value1, string value0) => new SP_SystemMessage(1400323, value1, value0);

        /// <summary>
        /// %1 of %0 has killed Kaisinel's Agent Veille.
        /// </summary>
        public static SP_SystemMessage STR_FIELDABYSS_LIGHTBOSS_KILLED(string value1, string value0) => new SP_SystemMessage(1400324, value1, value0);

        /// <summary>
        /// %0 is under attack.
        /// </summary>
        public static SP_SystemMessage STR_FIELDABYSS_BARRIER_ATTACKED(string value0) => new SP_SystemMessage(1400325, value0);

        /// <summary>
        /// %0% is in danger!
        /// </summary>
        public static SP_SystemMessage STR_FIELDABYSS_BARRIER_ATSTAKE(string value0value) => new SP_SystemMessage(1400326, value0value);

        /// <summary>
        /// %1 of %0 has destroyed %SUBZONE2.
        /// </summary>
        public static SP_SystemMessage STR_FIELDABYSS_BARRIER_BROKEN(string value1, string value0, string subzone2) => new SP_SystemMessage(1400327, value1, value0, subzone2);

        /// <summary>
        /// You used %0.
        /// </summary>
        public static SP_SystemMessage STR_USE_CASH_TYPE_ITEM1(string value0) => new SP_SystemMessage(1400333, value0);

        /// <summary>
        /// You used %1 %0s.
        /// </summary>
        public static SP_SystemMessage STR_USE_CASH_TYPE_ITEM2(string value1, string value0s) => new SP_SystemMessage(1400334, value1, value0s);

        /// <summary>
        /// The ability combined with %0 has been removed.
        /// </summary>
        public static SP_SystemMessage STR_COMPOUNDED_ITEM_DECOMPOUND_SUCCESS(int i) => new SP_SystemMessage(1400335, new DescriptionId(i));

        /// <summary>
        /// %1 has been combined with %0.
        /// </summary>
        public static SP_SystemMessage STR_COMPOUND_SUCCESS(int i, int j) => new SP_SystemMessage(1400336, new DescriptionId(i), new DescriptionId(j));

        /// <summary>
        /// You do not have enough Kinah to combine %0 and %1.
        /// </summary>
        public static SP_SystemMessage STR_COMPOUND_ERROR_NOT_ENOUGH_MONEY(int i, int j) => new SP_SystemMessage(1400337, new DescriptionId(i), new DescriptionId(j));

        /// <summary>
        /// The target is immune to %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_WRONG_TARGET_CLASS(string value0) => new SP_SystemMessage(1400338, value0);

        /// <summary>
        /// The target is immune to %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_WRONG_TARGET_RACE(string value0) => new SP_SystemMessage(1400339, value0);

        /// <summary>
        /// Characters under level %0 cannot send letters.
        /// </summary>
        public static SP_SystemMessage STR_CANT_MAIL_LEVEL(string value0) => new SP_SystemMessage(1400340, value0);

        /// <summary>
        /// Characters under level %0 cannot use the search function.
        /// </summary>
        public static SP_SystemMessage STR_CANT_WHO_LEVEL(string value0) => new SP_SystemMessage(1400341, value0);

        /// <summary>
        /// You have gained %num1 XP from %0 (Energy of Repose %num2).
        /// </summary>
        public static SP_SystemMessage STR_GET_EXP_VITAL_BONUS(string value0, long num1, long num2) => new SP_SystemMessage(1400342, value0, num1, num2);

        public static SP_SystemMessage STR_GET_EXP_VITAL_BONUS_DESC(int nameId, long num1, long num2) => new SP_SystemMessage(1400342, new DescriptionId(nameId), num1, num2);

        /// <summary>
        /// You have gained %num1 XP from %0 (Energy of Salvation %num2).
        /// </summary>
        public static SP_SystemMessage STR_GET_EXP_MAKEUP_BONUS(string value0, long num1, long num2) => new SP_SystemMessage(1400343, value0, num1, num2);

        public static SP_SystemMessage STR_GET_EXP_MAKEUP_BONUS_DESC(int nameId, long num1, long num2) => new SP_SystemMessage(1400343, new DescriptionId(nameId), num1, num2);

        /// <summary>
        /// You have gained %num1 XP from %0 (Energy of Repose %num2, Energy of
        /// Salvation %num3).
        /// </summary>
        public static SP_SystemMessage STR_GET_EXP_VITAL_MAKEUP_BONUS(string value0, long num1, long num2, long num3) => new SP_SystemMessage(1400344, value0, num1, num2, num3);

        public static SP_SystemMessage STR_GET_EXP_VITAL_MAKEUP_BONUS_DESC(int nameId, long num1, long num2, long num3) => new SP_SystemMessage(1400344, new DescriptionId(nameId), num1, num2, num3);

        /// <summary>
        /// You have gained %0 (Energy of Repose %num1).
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_MY_EXP_GAIN_VITAL_BONUS(string value0, int num1) => new SP_SystemMessage(1400345, value0, num1);

        /// <summary>
        /// You have gained %0 (Energy of Salvation %num1).
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_MY_EXP_GAIN_MAKEUP_BONUS(string value0, int num1) => new SP_SystemMessage(1400346, value0, num1);

        /// <summary>
        /// You have gained %0 (Energy of Repose %num1, Energy of Salvation %num2).
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBAT_MY_EXP_GAIN_VITAL_MAKEUP_BONUS(string value0, int num1, int num2) => new SP_SystemMessage(1400347, value0, num1, num2);

        /// <summary>
        /// You have gained %num0 XP (Energy of Repose %num1).
        /// </summary>
        public static SP_SystemMessage STR_GET_EXP2_VITAL_BONUS(long num0, long num1) => new SP_SystemMessage(1400348, num0, num1);

        /// <summary>
        /// You have gained %num0 XP (Energy of Salvation %num1).
        /// </summary>
        public static SP_SystemMessage STR_GET_EXP2_MAKEUP_BONUS(long num0, long num1) => new SP_SystemMessage(1400349, num0, num1);

        /// <summary>
        /// You have gained %num0 XP (Energy of Repose %num1, Energy of Salvation
        /// %num2).
        /// </summary>
        public static SP_SystemMessage STR_GET_EXP2_VITAL_MAKEUP_BONUS(long num0, long num1, long num2) => new SP_SystemMessage(1400350, num0, num1, num2);

        /// <summary>
        /// %WORLDNAME1 (difficulty: %2) with a %num0 player limit has opened.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_DUNGEON_WITH_DIFFICULTY_OPENED(string worldname1, string value2, int num0) => new SP_SystemMessage(1400357, worldname1, value2, num0);

        /// <summary>
        /// %WORLDNAME1 with a %num0 player limit has opened.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_DUNGEON_OPENED(string worldname1, int num0) => new SP_SystemMessage(1400358, worldname1, num0);

        /// <summary>
        /// %WORLDNAME1 (difficulty: %2) with a %num0 player limit is currently open.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_DUNGEON_WITH_DIFFICULTY_OPENED_INFO(string worldname1, string value2, int num0) => new SP_SystemMessage(1400359, worldname1, value2, num0);

        /// <summary>
        /// %WORLDNAME1 with a %num0 player limit is currently open.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_DUNGEON_OPENED_INFO(string worldname1, int num0) => new SP_SystemMessage(1400360, worldname1, num0);

        /// <summary>
        /// %0 has blocked all Whispers from characters under level %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_REJECT_WHISPER_FROM_LOW_LEVEL(string value0, string value1) => new SP_SystemMessage(1400368, value0, value1);

        /// <summary>
        /// %0 has blocked all mail from characters under level %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_REJECT_MAIL_FROM_LOW_LEVEL(string value0, string value1) => new SP_SystemMessage(1400369, value0, value1);

        /// <summary>
        /// The appearance maintain time for %0 in the warehouse has expired and the
        /// appearance modification effect has been removed.
        /// </summary>
        public static SP_SystemMessage STR_MSG_SKIN_CHANGE_TIME_EXPIRED_IN_WAREHOUSE(string value0) => new SP_SystemMessage(1400370, value0);

        /// <summary>
        /// This modification cannot be completed as %0 and %1 have the same
        /// appearance.
        /// </summary>
        public static SP_SystemMessage STR_CANT_CHANGE_SAME_ITEM_SKIN(string value0, string value1) => new SP_SystemMessage(1400371, value0, value1);

        /// <summary>
        /// The appearance modification effect of %0 has been removed.
        /// </summary>
        public static SP_SystemMessage STR_UNCHANGE_ITEM_SKIN_SUCCEED(string value0) => new SP_SystemMessage(1400372, value0);

        /// <summary>
        /// %0 is not a combined item.
        /// </summary>
        public static SP_SystemMessage STR_DECOMPOUND_ERROR_NOT_AVAILABLE(int i) => new SP_SystemMessage(1400373, new DescriptionId(i));

        /// <summary>
        /// %0 is now selling rare items.
        /// </summary>
        public static SP_SystemMessage STR_MSG_LIMIT_SALE_TEST_DESC01(string value0) => new SP_SystemMessage(1400374, value0);

        /// <summary>
        /// You do not have enough %0 to gather.
        /// </summary>
        public static SP_SystemMessage STR_MSG_CANT_GATHERING_B_ITEM_CHECK(int id) => new SP_SystemMessage(1400376, new DescriptionId(id));

        /// <summary>
        /// Characters under level %0 cannot shout.
        /// </summary>
        public static SP_SystemMessage STR_CANT_SHOUT_LEVEL(string value0) => new SP_SystemMessage(1400377, value0);

        /// <summary>
        /// %0 is now selling rare items.
        /// </summary>
        public static SP_SystemMessage STR_MSG_LIMIT_SALE_TEST_DESC02(string value0) => new SP_SystemMessage(1400389, value0);

        /// <summary>
        /// This message is for testing %0's limited sale.
        /// </summary>
        public static SP_SystemMessage STR_MSG_LIMIT_SALE_TEST_DESC04(string value0) => new SP_SystemMessage(1400391, value0);

        /// <summary>
        /// Characters under level %0 who are using a free trial cannot use the
        /// Broker.
        /// </summary>
        public static SP_SystemMessage STR_FREE_EXPERIENCE_CHARACTER_CANT_USE_VENDOR(string value0) => new SP_SystemMessage(1400398, value0);

        /// <summary>
        /// Characters under level %0 who are using a free trial cannot open a
        /// private store.
        /// </summary>
        public static SP_SystemMessage STR_FREE_EXPERIENCE_CHARACTER_CANT_OPEN_PERSONAL_SHOP(string value0) => new SP_SystemMessage(1400399, value0);

        /// <summary>
        /// Characters under level %0 who are playing a free trial cannot trade.
        /// </summary>
        public static SP_SystemMessage STR_FREE_EXPERIENCE_CHARACTER_CANT_TRADE(string value0) => new SP_SystemMessage(1400400, value0);

        /// <summary>
        /// Characters under level %0 who are using a free trial cannot send mail
        /// containing items or money.
        /// </summary>
        public static SP_SystemMessage STR_FREE_EXPERIENCE_CHARACTER_CANT_SEND_ITEM(string value0) => new SP_SystemMessage(1400401, value0);

        /// <summary>
        /// Characters under level %0 who are using a free trial cannot use the
        /// private warehouse.
        /// </summary>
        public static SP_SystemMessage STR_FREE_EXPERIENCE_CHARACTER_CANT_USE_WAREHOUSE(string value0) => new SP_SystemMessage(1400402, value0);

        /// <summary>
        /// Characters under level %0 who are using a free trial cannot use the
        /// Legion warehouse.
        /// </summary>
        public static SP_SystemMessage STR_FREE_EXPERIENCE_CHARACTER_CANT_USE_GUILD_WAREHOUSE(string value0) => new SP_SystemMessage(1400403, value0);

        /// <summary>
        /// Characters under level %0 who are using a free trial cannot use the
        /// Account warehouse.
        /// </summary>
        public static SP_SystemMessage STR_FREE_EXPERIENCE_CHARACTER_CANT_USE_ACCOUNT_WAREHOUSE(string value0) => new SP_SystemMessage(1400404, value0);

        /// <summary>
        /// Usage time for %0 in the warehouse has expired.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DELETE_CASH_ITEM_BY_TIMEOUT_IN_WAREHOUSE(string value0) => new SP_SystemMessage(1400406, value0);

        /// <summary>
        /// %0 has succeeded in enchanting %1 to Level 15.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ENCHANT_ITEM_SUCCEEDED_15(string playerName, int nameId) => new SP_SystemMessage(1400435, playerName, new DescriptionId(nameId));

        /// <summary>
        /// %0 has succeeded in enchanting %1 to Level 20.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ENCHANT_ITEM_SUCCEEDED_20(string playerName, int nameId) => new SP_SystemMessage(1402285, playerName, new DescriptionId(nameId));

        /// <summary>
        /// %0 is selling items to extract vitality and Aether.
        /// </summary>
        public static SP_SystemMessage STR_MSG_LIMIT_SALE_GATHERING_DESC01(string value0) => new SP_SystemMessage(1400436, value0);

        /// <summary>
        /// You can only join when your level is %0 or above.
        /// </summary>
        public static SP_SystemMessage STR_FACTION_JOIN_ERROR_MIN_LEVEL(string value0) => new SP_SystemMessage(1400438, value0);

        /// <summary>
        /// %0 is selling materials to create the items of Crafting Masters.
        /// </summary>
        public static SP_SystemMessage STR_MSG_LIMIT_SALE_M_EPIC_SHOP_DESC01(string value0) => new SP_SystemMessage(1400439, value0);

        /// <summary>
        /// %0 is selling materials to create the items of Crafting Masters.
        /// </summary>
        public static SP_SystemMessage STR_MSG_LIMIT_SALE_M_EPIC_SHOP_DESC02(string value0) => new SP_SystemMessage(1400440, value0);

        /// <summary>
        /// %0 is selling special materials for Master Crafting.
        /// </summary>
        public static SP_SystemMessage STR_MSG_LIMIT_SALE_EPIC_SHOP_MATERIAL_DESC01(string value0) => new SP_SystemMessage(1400441, value0);

        /// <summary>
        /// You used %1 %0s.
        /// </summary>
        public static SP_SystemMessage STR_MSG_USE_ITEM_MULTI(string value1, string value0s) => new SP_SystemMessage(1400448, value1, value0s);

        /// <summary>
        /// You have opened the %0.
        /// </summary>
        public static SP_SystemMessage STR_UNCOMPRESS_COMPRESSED_ITEM_SUCCEEDED(int nameId) => new SP_SystemMessage(1400452, new DescriptionId(nameId));

        /// <summary>
        /// You have stopped opening the %0 bundle.
        /// </summary>
        public static SP_SystemMessage STR_UNCOMPRESS_COMPRESSED_ITEM_CANCELED(int nameId) => new SP_SystemMessage(1400453, new DescriptionId(nameId));

        /// <summary>
        /// %0 has given up following because the distance between you is too great.
        /// </summary>
        public static SP_SystemMessage STR_MERCENARY_FOLLOWING_CANCELED_BY_TOO_DISTANCE(string value0) => new SP_SystemMessage(1400458, value0);

        /// <summary>
        /// A Level %0 Fatigue Penalty has been applied because you have played too
        /// long. Monitor your fatigue level with the '/Fatigue' command.
        /// </summary>
        public static SP_SystemMessage STR_MSG_FATIGUE_UPGRADE_LEVEL(string value0) => new SP_SystemMessage(1400464, value0);

        /// <summary>
        /// %1 of %0 destroyed the castle gate.
        /// </summary>
        public static SP_SystemMessage STR_FIELDABYSS_SHIELD_BROKEN(string value1, string value0) => new SP_SystemMessage(1400473, value1, value0);

        /// <summary>
        /// %1 remains before the usage time for %0 expires.
        /// </summary>
        public static SP_SystemMessage STR_MSG_CASH_ITEM_TIME_LEFT(string value1, string value0) => new SP_SystemMessage(1400481, value1, value0);

        /// <summary>
        /// %1 remains on the appearance change time of %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_SKIN_CHANGE_TIME_LEFT(string value1, string value0) => new SP_SystemMessage(1400482, value1, value0);

        /// <summary>
        /// You are too far from %0 to issue an order.
        /// </summary>
        public static SP_SystemMessage STR_MERCENARY_CANT_ORDER_BY_TOO_DISTANCE(string value0) => new SP_SystemMessage(1400484, value0);

        /// <summary>
        /// %0's buddy list is full.
        /// </summary>
        public static SP_SystemMessage STR_BUDDYLIST_BUDDYS_LIST_FULL(string value0) => new SP_SystemMessage(1400543, value0);

        /// <summary>
        /// %0 is located at %1.
        /// </summary>
        public static SP_SystemMessage STR_FIND_POS_SUBZONE_FOUND_DEV(string value0, string value1) => new SP_SystemMessage(1400546, value0, value1);

        /// <summary>
        /// Cannot find the path to %0. %0 is located at %1.
        /// </summary>
        public static SP_SystemMessage STR_FIND_POS_TOO_FAR_FROM_SUBZONE_DEV(string value0, string value2, string value1) => new SP_SystemMessage(1400547, value0, value2, value1);

        /// <summary>
        /// %0 is located at %1.
        /// </summary>
        public static SP_SystemMessage STR_FIND_POS_NPC_FOUND_DEV(string value0, string value1) => new SP_SystemMessage(1400548, value0, value1);

        /// <summary>
        /// Cannot find the path to %0. %0 is located at %1.
        /// </summary>
        public static SP_SystemMessage STR_FIND_POS_TOO_FAR_FROM_NPC_DEV(string value0, string value2, string value1) => new SP_SystemMessage(1400549, value0, value2, value1);

        /// <summary>
        /// %0 is located at %2 in %1.
        /// </summary>
        public static SP_SystemMessage STR_FIND_POS_NPC_FOUND_IN_OTHER_WORLD_DEV(string value0, string value2, string value1) => new SP_SystemMessage(1400550, value0, value2, value1);

        /// <summary>
        /// There is 1 minute left to trade with %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ALARM_REMAIN_ONE_MINUTE(string value0) => new SP_SystemMessage(1400552, value0);

        /// <summary>
        /// %0's temporary trade time has expired. %0 can no longer be traded.
        /// </summary>
        public static SP_SystemMessage STR_MSG_END_OF_EXCHANGE_TIME(int nameId, int timeMin) => new SP_SystemMessage(1400553, new DescriptionId(nameId), timeMin);

        /// <summary>
        /// %0 is not a target you can trade %1 with.
        /// </summary>
        public static SP_SystemMessage STR_MSG_WRONG_EXCHANGE_TARGET(string value0, string value1) => new SP_SystemMessage(1400554, value0, value1);

        /// <summary>
        /// %0's temporary trade time has expired and can no longer be traded.
        /// </summary>
        public static SP_SystemMessage STR_MSG_EXCHANGE_TIME_OVER(int value0) => new SP_SystemMessage(1400555, new DescriptionId(value0));

        /// <summary>
        /// %0 has acquired %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMPLETE_EXCHANGE(string value0, string value1) => new SP_SystemMessage(1400556, value0, value1);

        /// <summary>
        /// You do not have enough %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_NOT_ENOUGH_TRADE_MONEY(string value0) => new SP_SystemMessage(1400557, value0);

        /// <summary>
        /// You have invited %0's alliance to the Alliance League. %0's alliance has
        /// a total of %1 members.
        /// </summary>
        public static SP_SystemMessage STR_UNION_INVITE_HIM(string value0, string value1) => new SP_SystemMessage(1400558, value0, value1);

        /// <summary>
        /// The alliance captain of the alliance %0 belongs to is %1.
        /// </summary>
        public static SP_SystemMessage STR_UNION_INVITE_HIS_LEADER(string value0, string value1) => new SP_SystemMessage(1400559, value0, value1);

        /// <summary>
        /// Your alliance has joined %0's Alliance League.
        /// </summary>
        public static SP_SystemMessage STR_UNION_ENTER_ME(string value0) => new SP_SystemMessage(1400560, value0);

        /// <summary>
        /// %0's alliance has joined the Alliance League.
        /// </summary>
        public static SP_SystemMessage STR_UNION_ENTER_HIM(string value0) => new SP_SystemMessage(1400561, value0);

        /// <summary>
        /// You have declined %0's invitation to join the Alliance League.
        /// </summary>
        public static SP_SystemMessage STR_UNION_REJECT_ME(string value0) => new SP_SystemMessage(1400562, value0);

        /// <summary>
        /// %0's alliance has declined your invitation to join the Alliance League.
        /// </summary>
        public static SP_SystemMessage STR_UNION_REJECT_HIM(string value0) => new SP_SystemMessage(1400563, value0);

        /// <summary>
        /// %0 is already a member of another Alliance League.
        /// </summary>
        public static SP_SystemMessage STR_UNION_ALREADY_OTHER_UNION(string value0) => new SP_SystemMessage(1400564, value0);

        /// <summary>
        /// Currently, %0 cannot accept your invitation to join the alliance.
        /// </summary>
        public static SP_SystemMessage STR_UNION_CANT_INVITE_WHEN_HE_IS_ASKED_QUESTION(string value0) => new SP_SystemMessage(1400567, value0);

        /// <summary>
        /// %0's alliance has left the Alliance League.
        /// </summary>
        public static SP_SystemMessage STR_UNION_LEAVE_HIM(string value0) => new SP_SystemMessage(1400572, value0);

        /// <summary>
        /// You have expelled %0's alliance from the Alliance League.
        /// </summary>
        public static SP_SystemMessage STR_UNION_BAN_HIM(string value0) => new SP_SystemMessage(1400574, value0);

        /// <summary>
        /// %0 has expelled %1's alliance from the Alliance League.
        /// </summary>
        public static SP_SystemMessage STR_UNION_BAN_HIS_LEADER(string value0, string value1) => new SP_SystemMessage(1400575, value0, value1);

        /// <summary>
        /// %0 has expelled your alliance from the Alliance League.
        /// </summary>
        public static SP_SystemMessage STR_UNION_BAN_ME(string value0) => new SP_SystemMessage(1400576, value0);

        /// <summary>
        /// You transferred the league leadership to %0. From now on, %0 is the
        /// league leader.
        /// </summary>
        public static SP_SystemMessage STR_UNION_CHANGE_LEADER(string value0, string value1) => new SP_SystemMessage(1400580, value0, value1);

        /// <summary>
        /// %0 entrusted %1 with the league leadership authority. From now on, %1 is
        /// the league leader.
        /// </summary>
        public static SP_SystemMessage STR_UNION_HE_IS_NEW_LEADER(string value0, string value1, string value2) => new SP_SystemMessage(1400581, value0, value1, value2);

        /// <summary>
        /// %0 was automatically entrusted with the league leader authority.
        /// </summary>
        public static SP_SystemMessage STR_UNION_CHANGE_LEADER_TIMEOUT(string value0) => new SP_SystemMessage(1400588, value0);

        /// <summary>
        /// The alliance number has been changed to %num0.
        /// </summary>
        public static SP_SystemMessage STR_UNION_CHANGE_FORCE_NUMBER_ME(int num0) => new SP_SystemMessage(1400589, num0);

        /// <summary>
        /// The alliance number of %0 has been changed to %num0.
        /// </summary>
        public static SP_SystemMessage STR_UNION_CHANGE_FORCE_NUMBER_HIM(string value0, int num0) => new SP_SystemMessage(1400590, value0, num0);

        /// <summary>
        /// Your must be at least level %0 to be promoted.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DONT_LEVELLOW_RANK_UP(string value0) => new SP_SystemMessage(1400594, value0);

        /// <summary>
        /// You can use Screen Capture once every %0 seconds. Time Remaining: %1
        /// seconds
        /// </summary>
        public static SP_SystemMessage STR_MSG_REMAIN_PRINT_SCREEN_COOLTIME(string value0, string value1) => new SP_SystemMessage(1400600, value0, value1);

        /// <summary>
        /// The selected target is already a member of another force league.
        /// </summary>
        public static SP_SystemMessage STR_UNION_ALREADY_MY_UNION(string value0) => new SP_SystemMessage(1400603, value0);

        /// <summary>
        /// %0 Pats its tummy and indicates that its full.
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOYPET_FEED_PET_FULL(string value0) => new SP_SystemMessage(1400615, value0);

        /// <summary>
        /// %0 eats %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOYPET_FEED_START_EATING(string value0, string value1) => new SP_SystemMessage(1400616, value0, value1);

        /// <summary>
        /// Stop feeding %1 to %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOYPET_FEED_STOP_EATING(string value1, string value0) => new SP_SystemMessage(1400617, value1, value0);

        /// <summary>
        /// %0 spits out %1 and makes a face.
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOYPET_FEED_FOOD_NOT_LOVEFLAVOR(string petName, int nameId) => new SP_SystemMessage(1400618, petName, new DescriptionId(nameId));

        /// <summary>
        /// %0 is grateful and gives you a %1 as a present (Times remaining: %2/%3).
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOYPET_FEED_CASH_REWARD(string value0, string value1, string value2, string value3) => new SP_SystemMessage(1400619, value0, value1, value2, value3);

        /// <summary>
        /// %0 has enjoyed eating %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOYPET_FEED_ATE_FOOD_1(string value0, string value1) => new SP_SystemMessage(1400620, value0, value1);

        /// <summary>
        /// %0 has enjoyed eating %1 and looks pleased.
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOYPET_FEED_ATE_FOOD_2(string value0, string value1) => new SP_SystemMessage(1400621, value0, value1);

        /// <summary>
        /// %0 has enjoyed eating %1 and looks happy.
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOYPET_FEED_ATE_FOOD_3(string value0, string value1) => new SP_SystemMessage(1400622, value0, value1);

        /// <summary>
        /// %0 has finished eating %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOYPET_FEED_ATE_ALL_FOOD(string value0, string value1) => new SP_SystemMessage(1400623, value0, value1);

        /// <summary>
        /// %0 is thankful and gives you %2.
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOYPET_FEED_COMMON_REWARD(string value0, string value2) => new SP_SystemMessage(1400624, value0, value2);

        /// <summary>
        /// The Alliance League's looting method has changed to %0, %1 %2.
        /// </summary>
        public static SP_SystemMessage STR_MSG_UNION_LOOTING_CHANGED_RULE(string value0, string value1, string value2) => new SP_SystemMessage(1400626, value0, value1, value2);

        /// <summary>
        /// The returned results have been applied to %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_REIDENTIFY_APPLY_YES(string value0) => new SP_SystemMessage(1401910, value0);

        /// <summary>
        /// The opposition has abandoned the Chantra Dredgion infiltration mission.
        /// You will leave the Chantra Dredgion when the mission ends in
        /// %DURATIONTIME0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ALARM_COLD_GAME_IDDREADGION_02(string durationtime0) => new SP_SystemMessage(1400629, durationtime0);

        /// <summary>
        /// You have entered %WORLDNAME0. Your allies are barred from joining you.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_DUNGEON_OPENED_FOR_SELF(string worldname0) => new SP_SystemMessage(1400640, worldname0);

        /// <summary>
        /// You abandoned %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PET_ABANDON_PET_COMPLETE(string value0) => new SP_SystemMessage(1400644, value0);

        /// <summary>
        /// You summoned %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PET_SUMMONED(string value0) => new SP_SystemMessage(1400645, value0);

        /// <summary>
        /// %0 has been dismissed.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PET_UNSUMMONED(string value0) => new SP_SystemMessage(1400646, value0);

        /// <summary>
        /// You may change a pet's name once every %DURATIONTIME1 (Time remaining:
        /// %DURATIONTIME0).
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOYPET_NAME_CHANGE_DELAY(string durationtime1, string durationtime0) => new SP_SystemMessage(1400692, durationtime1, durationtime0);

        /// <summary>
        /// %0 indicates that it is not hungry.
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOYPET_LIMIT_LOVE_COUNT(string value0) => new SP_SystemMessage(1400696, value0);

        /// <summary>
        /// You received %0: %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOYPET_PET_TAME_COMPLETE(string value0, string value1) => new SP_SystemMessage(1400697, value0, value1);

        /// <summary>
        /// You cannot feed your pet %0.
        /// </summary>
        public static SP_SystemMessage STR_MSGBOX_TOYPET_FEED_CANT_FEED(string value0) => new SP_SystemMessage(1400698, value0);

        /// <summary>
        /// %0 cannot eat any food.
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOYPET_PET_CANT_EAT(string value0) => new SP_SystemMessage(1400702, value0);

        /// <summary>
        /// Your pet's time is up. %0 has gone.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PET_ABANDON_EXPIRE_TIME_COMPLETE(string value0) => new SP_SystemMessage(1401194, value0);

        /// <summary>
        /// You have failed to reclaim %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOYPET_CANT_RETURN_ITEM(string value0) => new SP_SystemMessage(1400714, value0);

        /// <summary>
        /// You have failed to reclaim %num1 %0s.
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOYPET_CANT_RETURN_ITEM_MULTI(int num1, string value0s) => new SP_SystemMessage(1400715, num1, value0s);

        /// <summary>
        /// %0 is grateful and gives you a %1 as a present.
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOYPET_FEED_CASH_REWARD_CASH_UNLIMITED(string value0, string value1) => new SP_SystemMessage(1400716, value0, value1);

        /// <summary>
        /// You cannot summon a pet in %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOYPET_CANT_SUMMON_STATE(string value0) => new SP_SystemMessage(1400733, value0);

        /// <summary>
        /// You cannot dismiss a pet in %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOYPET_CANT_UNSUMMON_STATE(string value0) => new SP_SystemMessage(1400735, value0);

        /// <summary>
        /// You must be at least level %0 to perform extraction.
        /// </summary>
        public static SP_SystemMessage STR_MSG_CANT_GATHERING_B_LEVEL_CHECK(byte value0) => new SP_SystemMessage(1400737, value0);

        /// <summary>
        /// The %0 sealed by the heat of high summer has been accumulated.
        /// </summary>
        public static SP_SystemMessage STR_MSG_GET_HCOIN_01(string value0) => new SP_SystemMessage(1400761, value0);

        /// <summary>
        /// %0 is now a Mentor.
        /// </summary>
        public static SP_SystemMessage STR_MSG_MENTOR_START_PARTYMSG(string value0) => new SP_SystemMessage(1400763, value0);

        /// <summary>
        /// %0 is no longer a Mentor.
        /// </summary>
        public static SP_SystemMessage STR_MSG_MENTOR_END_PARTYMSG(string value0) => new SP_SystemMessage(1400765, value0);

        /// <summary>
        /// You cannot enter %WORLDNAME0 with a Mentor in your group.
        /// </summary>
        public static SP_SystemMessage STR_MSG_MENTOR_CANT_ENTER(string worldname0) => new SP_SystemMessage(1400766, worldname0);

        /// <summary>
        /// You were forced to leave %WORLDNAME0 because you stopped Mentoring.
        /// </summary>
        public static SP_SystemMessage STR_MSG_MENTOR_END_BANISH(string worldname0) => new SP_SystemMessage(1400767, worldname0);

        /// <summary>
        /// %0 was forced to leave %WORLDNAME1 because he or she stopped Mentoring.
        /// </summary>
        public static SP_SystemMessage STR_MSG_MENTOR_END_BANISH_PARTYMSG(string value0, string worldname1) => new SP_SystemMessage(1400768, value0, worldname1);

        /// <summary>
        /// You cannot become a Mentor in %WORLDNAME0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_CANT_BE_MENTOR(string worldname0) => new SP_SystemMessage(1400769, worldname0);

        /// <summary>
        /// You have left %0 because of the level limit.
        /// </summary>
        public static SP_SystemMessage STR_FACTION_LEAVE_BY_LEVEL_LIMIT(int value0) => new SP_SystemMessage(1400770, new DescriptionId(value0));

        /// <summary>
        /// None of your group members meet the level requirement for %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DONT_KILL_COUNT_BY_WRONG_LEVEL(string value0) => new SP_SystemMessage(1400771, value0);

        /// <summary>
        /// None of your group members meet the level requirement for %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DONT_DROP_ITEM_BY_WRONG_LEVEL(string value0) => new SP_SystemMessage(1400772, value0);

        /// <summary>
        /// You cannot use %1 while Mentoring.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DONT_USE_ITEM_BY_NOT_MENTOR(string value1) => new SP_SystemMessage(1400773, value1);

        /// <summary>
        /// You cannot use %1 while Mentoring.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DONT_USE_ITEM_BY_NOT_MENTEE(string value1) => new SP_SystemMessage(1400774, value1);

        /// <summary>
        /// %0 has been sealed.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_SEAL_START_DONE(string value0) => new SP_SystemMessage(1400797, value0);

        /// <summary>
        /// Canceled sealing %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_SEAL_START_CANCEL(string value0) => new SP_SystemMessage(1400798, value0);

        /// <summary>
        /// It takes %0 days to remove the seal completely.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_SEAL_STATUS_DURATION(string value0) => new SP_SystemMessage(1400804, value0);

        /// <summary>
        /// You can have only %0 items pending unsealing at a time.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_SEAL_STATUS_UNSEALMAX(string value0) => new SP_SystemMessage(1400805, value0);

        /// <summary>
        /// %0 is now pending unsealing. This will take 7 days.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_SEAL_STATUS_UNSEALWAIT_START(string value0) => new SP_SystemMessage(1400806, value0);

        /// <summary>
        /// %0 is now pending unsealing. This will take %DURATIONDAY1 days.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_SEAL_STATUS_UNSEALPROGRESS(string value0, string durationday1) => new SP_SystemMessage(1400807, value0, durationday1);

        /// <summary>
        /// %0 is unsealed.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_SEAL_STATUS_UNSEALDONE(string value0) => new SP_SystemMessage(1400808, value0);

        /// <summary>
        /// You cannot use %0 while you are waiting for more than 3 items to be
        /// unsealed.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_MAXWAIT(string value0) => new SP_SystemMessage(1400828, value0);

        /// <summary>
        /// Canceled unsealing %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_UNSEALCANCEL(string value0) => new SP_SystemMessage(1400829, value0);

        /// <summary>
        /// You cannot use %0 on an item that is pending unsealing.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_ALREADYUNSEAL(string value0) => new SP_SystemMessage(1400830, value0);

        /// <summary>
        /// %0 is not a sealed item.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_NOTSEALED(string value0) => new SP_SystemMessage(1400831, value0);

        /// <summary>
        /// %0 Premium Seal Breaking Scrolls have arrived. They will vanish in 60
        /// minutes or if you log out.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_SCROLLGET(string value0) => new SP_SystemMessage(1400833, value0);

        /// <summary>
        /// Promotion Item Test: You have acquired %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_GET_ALL_ITEM(string value0) => new SP_SystemMessage(1400836, value0);

        /// <summary>
        /// You cannot seal %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_SEAL_START_FAIL1(string value0) => new SP_SystemMessage(1400844, value0);

        /// <summary>
        /// You cannot seal %0 while it is equipped.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_SEAL_START_FAIL2(string value0) => new SP_SystemMessage(1400845, value0);

        /// <summary>
        /// %0 cannot break the combination.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_DICOMPOSITION(string value0) => new SP_SystemMessage(1400847, value0);

        /// <summary>
        /// You can receive the daily quest again at %0 in the morning.
        /// </summary>
        public static SP_SystemMessage STR_MSG_QUEST_LIMIT_START_DAILY(string value0) => new SP_SystemMessage(1400855, value0);

        /// <summary>
        /// You can receive the weekly quest again at %1 in the morning on %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_QUEST_LIMIT_START_WEEK(string value1, string value0) => new SP_SystemMessage(1400857, value1, value0);

        /// <summary>
        /// Ihr könnt diese Quest in %DURATIONDAY0 ein weiteres Mal annehmen.
        /// </summary>
        public static SP_SystemMessage STR_MSG_QUEST_COOLTIME_START_LIMITED_DURATION(string value0) => new SP_SystemMessage(1402676, value0);

        /// <summary>
        /// %0 cannot break the combination.
        /// </summary>
        public static SP_SystemMessage STR_DECOMPOUND_ERROR_NOT_DECOMPOUNDABLE_ITEM(string value0) => new SP_SystemMessage(1400859, value0);

        /// <summary>
        /// You cannot continue the quest with %0 equipped.
        /// </summary>
        public static SP_SystemMessage STR_MSG_QUEST_ERROR_UNEQUIP_QUEST_ITEM(string value0) => new SP_SystemMessage(1400860, value0);

        /// <summary>
        /// You check how %0 feels.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PET_CONDITION_CARE_01(string value0) => new SP_SystemMessage(1400865, value0);

        /// <summary>
        /// %0 feels a little better.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PET_CONDITION_UP_01(string value0) => new SP_SystemMessage(1400866, value0);

        /// <summary>
        /// %0 feels much better.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PET_CONDITION_UP_02(string value0) => new SP_SystemMessage(1400867, value0);

        /// <summary>
        /// %0 feels a lot better.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PET_CONDITION_UP_02_01(string value0) => new SP_SystemMessage(1400868, value0);

        /// <summary>
        /// You ask %0 to search the area.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PET_CONDITION_SEARCH_01(string value0) => new SP_SystemMessage(1400869, value0);

        /// <summary>
        /// %0 unearthed a buried %1 for you.
        /// </summary>
        public static SP_SystemMessage STR_PET_CONDITION_REWARD_GET(string value0, string value1) => new SP_SystemMessage(1400871, value0, value1);

        /// <summary>
        /// %0 has been conditioned to level %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_CHARGE_SUCCESS(int nameId, int level) => new SP_SystemMessage(1400887, new DescriptionId(nameId), level);

        public static SP_SystemMessage STR_MSG_ITEM_CHARGE2_SUCCESS(int nameId, int level) => new SP_SystemMessage(1401335, new DescriptionId(nameId), level);

        /// <summary>
        /// You cannot condition %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_CHARGE_FAIL_NOT_CHARGEABLE(string value0) => new SP_SystemMessage(1400888, value0);

        /// <summary>
        /// %0 has been conditioned as much as it can be. You cannot condition it to
        /// Level %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_CHARGE_FAIL_ALREADY_CHARGED(string value0, string value1) => new SP_SystemMessage(1400889, value0, value1);

        /// <summary>
        /// %0 has been conditioned to level %1, and the item's stats have changed.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_CHARGE_LEVEL_DOWN(string value0, string value1) => new SP_SystemMessage(1400893, value0, value1);

        /// <summary>
        /// All equipped items have been conditioned to their maximum level, and
        /// cannot be conditioned to level %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_CHARGE_ALL_FAIL_EQUIPED_ALREADY_CHARGED(string value0) => new SP_SystemMessage(1400894, value0);

        /// <summary>
        /// %0 has been sealed by a GM. You cannot remove this seal.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_SEAL_STATUS_GMSEAL_UNSEAL_IMPOSSIBLE(string value0) => new SP_SystemMessage(1400901, value0);

        /// <summary>
        /// %0 has become the Legion Deputy.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_CHANGE_MEMBER_RANK_DONE_GUILD_SUBMASTER(string value0) => new SP_SystemMessage(1400902, value0);

        /// <summary>
        /// %0 has become a Legion Member.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_CHANGE_MEMBER_RANK_DONE_GUILD_NEWBIE(string value0) => new SP_SystemMessage(1400903, value0);

        /// <summary>
        /// You cannot use %1 in %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_SKILL_ITEM_RESTRICTED_AREA(string value1, string value0) => new SP_SystemMessage(1400905, value1, value0);

        /// <summary>
        /// You cannot use %1 until you reach level %0.
        /// </summary>
        public static SP_SystemMessage STR_CANNOT_USE_ITEM_TOO_LOW_GUILD_LEVEL(string value1, string value0) => new SP_SystemMessage(1400906, value1, value0);

        /// <summary>
        /// %0 has been conditioned. You cannot condition it further.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_CHARGE_FAIL_ALREADY_FULLY_CHARGED(string value0) => new SP_SystemMessage(1400908, value0);

        /// <summary>
        /// The %0 motion has expired and can no longer be used.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DELETE_CASH_CUSTOMANIMATION_BY_TIMEOUT(string value0) => new SP_SystemMessage(1400917, value0);

        /// <summary>
        /// Round %0 begins!
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_START_ROUND_IDARENA(string value0) => new SP_SystemMessage(1400928, value0);

        /// <summary>
        /// You have eliminated all enemies in Round %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_COMPLETE_ROUND_IDARENA(string value0) => new SP_SystemMessage(1400929, value0);

        /// <summary>
        /// You have passed Stage %0!
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_COMPLETE_STAGE_IDARENA(string value0) => new SP_SystemMessage(1400930, value0);

        /// <summary>
        /// You join Stage %0 Round %1!
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_JOIN_ROUND_IDARENA(string value0, string value1) => new SP_SystemMessage(1400931, value0, value1);

        /// <summary>
        /// %0 failed the training and has been sent to the Ready Room.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_MOVE_BIRTHAREA_FRIENDLY_IDARENA(string value0) => new SP_SystemMessage(1400933, value0);

        /// <summary>
        /// You have acquired %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_GET_COIN_IDARENA(string value0) => new SP_SystemMessage(1400934, value0);

        /// <summary>
        /// You have acquired %num1 %0s.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_GET_COIN_MULTI_IDARENA(int num1, string value0s) => new SP_SystemMessage(1400937, num1, value0s);

        /// <summary>
        /// You have %0 kinah left in your daily sell limit, and this transaction
        /// would exceed that.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DAY_CANNOT_SELL_NPC(long value0) => new SP_SystemMessage(1400938, value0);

        /// <summary>
        /// The %0 has crystallized in your cube.
        /// </summary>
        public static SP_SystemMessage STR_MSG_GET_HCOIN_02(string value0) => new SP_SystemMessage(1400939, value0);

        /// <summary>
        /// You have reached the daily Private Store trading limit of %0 Kinah, so
        /// the trade cannot be completed.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DAY_CANNOT_OWN_SHOP(string value0) => new SP_SystemMessage(1400942, value0);

        /// <summary>
        /// You have reached the daily Trading limit of %0 Kinah, so the trade cannot
        /// be completed.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DAY_CANNOT_OWN_TRADE(string value0) => new SP_SystemMessage(1400944, value0);

        /// <summary>
        /// You have reached the daily Broker limit of %0 Kinah, so the item cannot
        /// be listed.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DAY_CANNOT_SELL_AUCTION(string value0) => new SP_SystemMessage(1400945, value0);

        /// <summary>
        /// You have reached the daily Mail attachment limit of %0 Kinah, so the
        /// kinah cannot be sent.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DAY_CANNOT_SEND_MAIL(string value0) => new SP_SystemMessage(1400946, value0);

        /// <summary>
        /// You have reached the daily Mail attachment limit of %0 Kinah, so you
        /// cannot receive this kinah.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DAY_CANNOT_RECEIVE_MAIL(string value0) => new SP_SystemMessage(1400947, value0);

        /// <summary>
        /// %0 has declined your invitation to the Mini Fortress Battle.
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOWER_DEFENCE_REJECT_INVITATION(string value0) => new SP_SystemMessage(1400948, value0);

        /// <summary>
        /// %0 has joined the Mini Fortress Battle.
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOWER_DEFENCE_ENTERED_PARTY(string value0) => new SP_SystemMessage(1400949, value0);

        /// <summary>
        /// You have invited %0 to join the Mini Game.
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOWER_DEFENCE_INVITED_HIM(string value0) => new SP_SystemMessage(1400952, value0);

        /// <summary>
        /// %0 cannot accept your Mini Game invitation right now.
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOWER_DEFENCE_CANT_INVITE_WHEN_HE_IS_ASKED_QUESTION(string value0) => new SP_SystemMessage(1400953, value0);

        /// <summary>
        /// %0 is participating in another Mini Fortress Battle.
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOWER_DEFENCE_ALREADY_MEMBER_OF_OTHER_GAME(string value0) => new SP_SystemMessage(1400954, value0);

        /// <summary>
        /// The power binding the soul of %0 has weakened, and %1 has vanished.
        /// </summary>
        public static SP_SystemMessage STR_MSG_DELETE_ITEM_CHANGE_TO_PUBLIC(string value0, string value1) => new SP_SystemMessage(1400955, value0, value1);

        /// <summary>
        /// The power binding the soul of %0 with %1 has weakened.
        /// </summary>
        public static SP_SystemMessage STR_MSG_WILL_DELETE_ITEM_CHANGE_TO_PUBLIC(string value0, string value1) => new SP_SystemMessage(1400956, value0, value1);

        /// <summary>
        /// %0 dropped out of training and left the Empyrean Crucible.
        /// </summary>
        public static SP_SystemMessage STR_MSG_FRIENDLY_LEAVE_IDARENA(string value0) => new SP_SystemMessage(1400962, value0);

        /// <summary>
        /// %0 has reentered the Illusion Stadium.
        /// </summary>
        public static SP_SystemMessage STR_MSG_FRIENDLY_MOVE_COMBATAREA_IDARENA(string value0) => new SP_SystemMessage(1400964, value0);

        /// <summary>
        /// All fatigue is gone. You have %0 Fatigue Recovery remaining.
        /// </summary>
        public static SP_SystemMessage STR_MSG_FATIGUE_STATE_RECOVERED(string value0) => new SP_SystemMessage(1400966, value0);

        /// <summary>
        /// You cannot extract items while %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_CHARGE_INVALID_STANCE(string value0) => new SP_SystemMessage(1400970, value0);

        /// <summary>
        /// %0 quit the Mini Fortress Battle, and %1 became the leader.
        /// </summary>
        public static SP_SystemMessage STR_MSG_TOWER_DEFENCE_HOST_MOVED(string value0, string value1) => new SP_SystemMessage(1400971, value0, value1);

        /// <summary>
        /// %0 succeeded in crafting %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_COMBINE_BROADCAST_COMBINE_SUCCESS(string value0, string value1) => new SP_SystemMessage(1400974, value0, value1);

        /// <summary>
        /// You must be under level %0 to join.
        /// </summary>
        public static SP_SystemMessage STR_FACTION_JOIN_ERROR_MAX_LEVEL(string value0) => new SP_SystemMessage(1400985, value0);

        /// <summary>
        /// You have acquired the %0 motion.
        /// </summary>
        public static SP_SystemMessage STR_MSG_GET_CASH_CUSTOMIZE_MOTION(string value0) => new SP_SystemMessage(1401029, value0);

        /// <summary>
        /// You have already requested entry into %WORLDNAME0 (Difficulty: %1).
        /// </summary>
        public static SP_SystemMessage STR_MSG_CANT_INSTANCE_ALREADY_REGISTERED_WITH_DIFFICULTY(string worldname0, string value1) => new SP_SystemMessage(1401053, worldname0, value1);

        /// <summary>
        /// You have aborted entering %0 (Difficulty: %1). You may apply again in 10
        /// seconds.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_REGISTER_CANCELED_WTH_DIFFICULTY(string value0, string value1) => new SP_SystemMessage(1401055, value0, value1);

        /// <summary>
        /// You have entered %WORLDNAME0. Your allies are barred from joining you.
        /// </summary>
        public static SP_SystemMessage STR_MSG_INSTANCE_DUNGEON_OPENED_FOR_SELF(int worldId) => new SP_SystemMessage(1400640, worldId);

        /// <summary>
        /// You do not have enough %0.
        /// </summary>
        public static SP_SystemMessage STR_INGAMESHOP_NOT_ENOUGH_CASH(string value0) => new SP_SystemMessage(901706, value0);

        /// <summary>
        /// Coordinates of current location: %WORLDNAME0 Region, X=%1 Y=%2 Z=%3
        /// </summary>
        public static SP_SystemMessage STR_CMD_LOCATION_DESC(int worldId, float x, float y, float z) => new SP_SystemMessage(230038, worldId, x, y, z);

        /// <summary>
        /// You don't have enough Kinah. It costs %num0 Kinah.
        /// </summary>
        public static SP_SystemMessage STR_MSG_NOT_ENOUGH_KINA(long num0) => new SP_SystemMessage(901285, num0);

        /// <summary>
        /// The Legion was leveled up to %0.
        /// </summary>
        public static SP_SystemMessage STR_GUILD_EVENT_LEVELUP(int newLevel) => new SP_SystemMessage(900700, newLevel);

        /// <summary>
        /// %0 disappears in 10 minutes because your Abyss Rank changed.
        /// </summary>
        public static SP_SystemMessage STR_MSG_UNEQUIP_RANKITEM_TIMER_10M(int value0) => new SP_SystemMessage(1401327, new DescriptionId(value0));

        /// <summary>
        /// %0 disappears in 1 minute because your Abyss Rank changed.
        /// </summary>
        public static SP_SystemMessage STR_MSG_UNEQUIP_RANKITEM_TIMER_1M(int value0) => new SP_SystemMessage(1401328, new DescriptionId(value0));

        /// <summary>
        /// %0 disappeared because your Abyss Rank changed.
        /// </summary>
        public static SP_SystemMessage STR_MSG_UNEQUIP_RANKITEM(int value0) => new SP_SystemMessage(1401329, new DescriptionId(value0));

        /// <summary>
        /// You must equip %0 to use it.
        /// </summary>
        public static SP_SystemMessage STR_MSG_CANT_USE_HOUSE_OBJECT_ITEM_EQUIP(int nameId) => new SP_SystemMessage(1401294, new DescriptionId(nameId));

        /// <summary>
        /// You cannot use it as you don't have enough %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_CANT_USE_HOUSE_OBJECT_ITEM_CHECK(int nameId) => new SP_SystemMessage(1401199, new DescriptionId(nameId));

        /// <summary>
        /// You already have the %0% and cannot reuse %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_CANNOT_USE_ALREADY_HAVE_REWARD_ITEM(int rewardNameId, int objectNameId) => new SP_SystemMessage(1401396, new DescriptionId(rewardNameId), CalculateNameId(objectNameId));

        /// <summary>
        /// Using %0%.
        /// </summary>
        public static SP_SystemMessage STR_MSG_HOUSING_OBJECT_USE(int objectNameId) => new SP_SystemMessage(1401257, CalculateNameId(objectNameId));

        /// <summary>
        /// %0 is worn out and useless.
        /// </summary>
        public static SP_SystemMessage STR_MSG_HOUSING_OBJECT_DELETE_EXPIRE_TIME(int nameId) => new SP_SystemMessage(1401261, CalculateNameId(nameId));

        /// <summary>
        /// %0 is is no longer available.
        /// </summary>
        public static SP_SystemMessage STR_MSG_HOUSING_OBJECT_DELETE_USE_COUNT(int nameId) => new SP_SystemMessage(1401262, CalculateNameId(nameId));

        /// <summary>
        /// You have acquired %1% from %0%.
        /// </summary>
        public static SP_SystemMessage STR_MSG_HOUSING_OBJECT_REWARD_ITEM(int objectNameId, int rewardItemNameId) => new SP_SystemMessage(1401263, CalculateNameId(objectNameId), new DescriptionId(rewardItemNameId));

        /// <summary>
        /// You have removed the paint from %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_PAINT_REMOVE_SUCCEED(int objectNameId) => new SP_SystemMessage(1401435, CalculateNameId(objectNameId));

        /// <summary>
        /// You have painted %0 with %1.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_PAINT_SUCCEED(int objectNameId, int colorItemNameId) => new SP_SystemMessage(1401436, CalculateNameId(objectNameId), new DescriptionId(colorItemNameId));

        /// <summary>
        /// You reached your %0 usage goal.
        /// </summary>
        public static SP_SystemMessage STR_MSG_HOUSING_FLOWERPOT_GOAL(int nameId) => new SP_SystemMessage(1401333, CalculateNameId(nameId));

        /// <summary>
        /// %0 is gone.
        /// </summary>
        public static SP_SystemMessage STR_MSG_HOUSING_OBJECT_DELETE_USE_COUNT_FINAL(int nameId) => new SP_SystemMessage(1401470, CalculateNameId(nameId));

        /// <summary>
        /// You made a bid for %addr0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_HOUSING_BID_SUCCESS(int address) => new SP_SystemMessage(1401265, address);

        /// <summary>
        /// %addr0 is sold to you.
        /// </summary>
        public static SP_SystemMessage STR_MSG_HOUSING_BID_WIN(int address) => new SP_SystemMessage(1401267, address);

        /// <summary>
        /// You listed %addr0 for auction.
        /// </summary>
        public static SP_SystemMessage STR_MSG_HOUSING_AUCTION_MY_HOUSE(int address) => new SP_SystemMessage(1401268, address);

        /// <summary>
        /// You successfully auctioned %addr0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_HOUSING_AUCTION_SUCCESS(int address) => new SP_SystemMessage(1401269, address);

        /// <summary>
        /// Listed %addr0 was not auctioned.
        /// </summary>
        public static SP_SystemMessage STR_MSG_HOUSING_AUCTION_FAIL(int address) => new SP_SystemMessage(1401270, address);

        /// <summary>
        /// You must complete %quest0 first.
        /// </summary>
        public static SP_SystemMessage STR_MSG_HOUSING_CANT_OWN_NOT_COMPLETE_QUEST(int questId) => new SP_SystemMessage(1401277, questId);

        /// <summary>
        /// The home you have made an offer for has a new high bid of %num0 Kinah.
        /// </summary>
        public static SP_SystemMessage STR_MSG_HOUSING_PRICE_CHANGE(long kinah) => new SP_SystemMessage(1401324, kinah);

        /// <summary>
        /// You must be Level %0 or higher to bid on the house.
        /// </summary>
        public static SP_SystemMessage STR_MSG_HOUSING_CANT_BID_LOW_LEVEL(int minLevel) => new SP_SystemMessage(1401225, minLevel);

        /// <summary>
        /// %0's Idian is fully charged.
        /// </summary>
        public static SP_SystemMessage STR_MSG_POLISH_SUCCEED(int nameId) => new SP_SystemMessage(1401650, new DescriptionId(nameId));

        public static SP_SystemMessage STR_MSG_ITEM_REIDENTIFY_CANNOT_REIDENTIFY(int nameId) => new SP_SystemMessage(1401636, new DescriptionId(nameId));

        /// <summary>
        /// You cannot socket %0 with Idian.
        /// </summary>
        public static SP_SystemMessage STR_MSG_CANNOT_POLISH_ITEM(int nameId) => new SP_SystemMessage(1401648, new DescriptionId(nameId));

        /// <summary>
        /// You have gained %num0 Glory Points.
        /// </summary>
        public static SP_SystemMessage STR_MSG_GLORY_POINT_GAIN(int num0) => new SP_SystemMessage(1402081, num0);

        /// <summary>
        /// You lost personal %num0 Glory Points.
        /// </summary>
        public static SP_SystemMessage STR_MSG_GLORY_POINT_LOSE_PERSONAL(int num0) => new SP_SystemMessage(1402209, num0);

        /// <summary>
        /// You loose %num0 Glory Points.
        /// </summary>
        public static SP_SystemMessage STR_MSG_GLORY_POINT_LOSE_COMMON(int num0) => new SP_SystemMessage(1402219, num0);

        /// <summary>
        /// Authorize System
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_AUTHORIZE_CANCEL(int nameId) => new SP_SystemMessage(1402147, new DescriptionId(nameId));

        public static SP_SystemMessage STR_MSG_ITEM_AUTHORIZE_SUCCEEDED(int nameId, int level) => new SP_SystemMessage(1402148, new DescriptionId(nameId), level);

        public static SP_SystemMessage STR_MSG_ITEM_AUTHORIZE_FAILED(int nameId) => new SP_SystemMessage(1402149, new DescriptionId(nameId));

        public static SP_SystemMessage STR_STR_MSG_ITEM_AUTHORIZE_FAILED_TSHIRT(int nameId) => new SP_SystemMessage(1402447, new DescriptionId(nameId));

        /// <summary>
        /// Purification System
        /// </summary>
        public static SP_SystemMessage STR_REGISTER_ITEM_MSG_UPGRADE_CANNOT(int nameId) => new SP_SystemMessage(1402397, new DescriptionId(nameId));

        public static SP_SystemMessage STR_ITEM_UPGRADE_MSG_UPGRADE_SUCCESS(int nameId, int nameId2) => new SP_SystemMessage(1402579, new DescriptionId(nameId), new DescriptionId(nameId2));

        /// <summary>
        /// You acquired %2 %0 skill (Level %1) through your Linked Stigma
        /// combination.
        /// </summary>
        public static SP_SystemMessage STR_MSG_STIGMA_GET_HIDDEN_SKILL(int nameId, int skilllvl) => new SP_SystemMessage(1402891, new DescriptionId(nameId), skilllvl);

        /// <summary>
        /// You can no longer use the %2 %0 skill (Level %1) because your Linked
        /// Stigma combination has changed.
        /// </summary>
        public static SP_SystemMessage STR_MSG_STIGMA_DELETE_HIDDEN_SKILL(int nameId, int skilllvl) => new SP_SystemMessage(1402895, new DescriptionId(nameId), skilllvl);

        /// <summary>
        /// You have successfully enchanted %0 and the Stigma's enchantment level has
        /// increased by 1 level
        /// </summary>
        public static SP_SystemMessage STR_MSG_STIGMA_ENCHANT_SUCCESS(int nameId) => new SP_SystemMessage(1402930, new DescriptionId(nameId));

        /// <summary>
        /// The enchantment of %0 was successful and the boost level increased by %1
        /// level(s).
        /// </summary>
        public static SP_SystemMessage STR_MSG_STIGMA_MATTER_ENCHANT_SUCCESS(int nameId, int level) => new SP_SystemMessage(1404544, new DescriptionId(nameId), level);

        /// <summary>
        /// You have failed to enchant %0 and the Stigma has been destroyed.
        /// </summary>
        public static SP_SystemMessage STR_MSG_STIGMA_ENCHANT_FAIL(int nameId) => new SP_SystemMessage(1402931, new DescriptionId(nameId));

        /// <summary>
        /// %0%'s hidden enchantment level has increased by 1 level
        /// </summary>
        public static SP_SystemMessage STR_MSG_STIGMA_ENCHANT_HIDDEN_SKILL(int nameId) => new SP_SystemMessage(1402944, new DescriptionId(nameId));

        /// <summary>
        /// Amplification System
        /// </summary>
        public static SP_SystemMessage STR_MSG_EXCEED_SUCCEED(int nameId) => new SP_SystemMessage(1402657, new DescriptionId(nameId));

        public static SP_SystemMessage STR_MSG_EXCEED_ENCHANT_CANNOT_01(int nameId) => new SP_SystemMessage(1402658, new DescriptionId(nameId));

        public static SP_SystemMessage STR_MSG_ENCHANT_ITEM_SUCCEEDED_EXCEED(int nameId) => new SP_SystemMessage(1402659, new DescriptionId(nameId));

        public static SP_SystemMessage STR_MSG_CAN_EXCEED_ENCHANT_LEVEL(int nameId) => new SP_SystemMessage(1402660, new DescriptionId(nameId));

        public static SP_SystemMessage STR_MSG_EXCEED_ENCHANT_CANNOT_02(int nameId) => new SP_SystemMessage(1402661, new DescriptionId(nameId));

        public static SP_SystemMessage STR_MSG_EXCEED_SKILL_ENCHANT(int nameId, int num1, int num2) => new SP_SystemMessage(1402662, new DescriptionId(nameId), num2);

        public static SP_SystemMessage STR_MSG_EXCEED_SKILL_DELETE(int nameId) => new SP_SystemMessage(1402663, new DescriptionId(nameId));

        /// <summary>
        /// %1 cannot be wrapped with %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_PACK_ITEM_WRONG_TARGET_ITEM_CATEGORY(int parentNameId, int targetNameId) => new SP_SystemMessage(1402018, new DescriptionId(parentNameId), new DescriptionId(targetNameId));

        public static SP_SystemMessage STR_MSG_GACHA_ITEM_REWARD(int itemId) => new SP_SystemMessage(1402582, "[item:" + itemId + "]");

        public static SP_SystemMessage STR_MSG_GACHA_ITEM_REWARD_MULTI(int itemId, int count) => new SP_SystemMessage(1402583, "[item:" + itemId + "]", count);

        public static SP_SystemMessage STR_MSG_GACHA_FEVER_ITEM_REWARD(int itemId) => new SP_SystemMessage(1403137, "[item:" + itemId + "]");

        public static SP_SystemMessage STR_MSG_GACHA_FEVER_ITEM_REWARD_MULTI(int itemId, int count) => new SP_SystemMessage(1403138, "[item:" + itemId + "]", count);

        /// <summary>
        /// Elyos Governor %0% has graced Atreia.
        /// </summary>
        public static SP_SystemMessage STR_RANK1_LIGHT_LOGON(string name) => new SP_SystemMessage(1403134, name);

        /// <summary>
        /// Asmodian Governor %0% has graced Atreia.
        /// </summary>
        public static SP_SystemMessage STR_RANK1_DARK_LOGON(string name) => new SP_SystemMessage(1403135, name);

        /// <summary>
        /// You can advance to level %0 only after you have completed the
        /// Transcendence quest.
        /// </summary>
        public static SP_SystemMessage STR_LEVEL_LIMIT_QUEST_NOT_FINISHED2(int level) => new SP_SystemMessage(1403187, level);

        public static SP_SystemMessage STR_MSG_GLORY_POINT_LOSE_PERSONAL(string name, int num0) => new SP_SystemMessage(1402209, name, num0);

        public static SP_SystemMessage STR_MSG_BUILDUP_POINT_QUEST_GAIN(int value0) => new SP_SystemMessage(1403172, value0);

        public static SP_SystemMessage STR_MSG_BUILDUP_NOTICE_CONTRIBUTE_USER_QUEST(string value0) => new SP_SystemMessage(1403173, value0);

        public static SP_SystemMessage STR_MSG_BUILDUP_NOTICE_CONTRIBUTE_USER_OCCUPY(int nameId, int value1) => new SP_SystemMessage(1403174, new DescriptionId(nameId), new DescriptionId(value1));

        public static SP_SystemMessage STR_MSG_BUILDUP_NOTICE_CONTRIBUTE_USER_KILL_NPC(int nameId, int value1) => new SP_SystemMessage(1403175, new DescriptionId(nameId), new DescriptionId(value1));

        public static SP_SystemMessage STR_MSG_BUILDUP_NOTICE_CONTRIBUTE_USER_DESTROY(int nameId, int value1) => new SP_SystemMessage(1403176, new DescriptionId(nameId), new DescriptionId(value1));

        public static SP_SystemMessage STR_MSG_BUILDUP_NOTICE_CONTRIBUTE_USER_OCCUPY_BASECAMP(int nameId, string value1) => new SP_SystemMessage(1403186, new DescriptionId(nameId), value1);

        public static SP_SystemMessage STR_MSG_STIGMA_CANT_ENCHANT(int nameId) => new SP_SystemMessage(1402896, new DescriptionId(nameId));

        public static SP_SystemMessage STR_MSG_REMOVE_SOULBIND_SUCCEED(int nameId) => new SP_SystemMessage(1403332, new DescriptionId(nameId));

        public static SP_SystemMessage STR_MSG_CHARGE_ABSOLUTEEXPPOINT(int num0) => new SP_SystemMessage(1403136, num0);

        public static SP_SystemMessage STR_MSG_CHARGE_ABSOLUTEEXPPOINT_50(int num0) => new SP_SystemMessage(1403336, num0);

        public static SP_SystemMessage STR_MSG_ABSOLUTEEXP_BONUS_50_BOOST_ON(int num0) => new SP_SystemMessage(1403399, num0);

        public static SP_SystemMessage STR_MSG_ABSOLUTEEXP_BONUS_50_BOOST_OFF(int num0) => new SP_SystemMessage(1403400, num0);

        public static SP_SystemMessage STR_MSG_CHARGE_ABSOLUTEAPPOINT(int num0) => new SP_SystemMessage(1404028, num0);

        public static SP_SystemMessage STR_MSG_ABSOLUTEAP_BONUS_BOOST_ON(int num0) => new SP_SystemMessage(1404029, num0);

        public static SP_SystemMessage STR_MSG_ABSOLUTEAP_BONUS_BOOST_OFF(int num0) => new SP_SystemMessage(1404030, num0);

        public static SP_SystemMessage STR_GET_EXP_ABSOLUTEEXP_BONUS(int nameId, long var1, long var2) => new SP_SystemMessage(1402617, new DescriptionId(nameId), var1, var2);

        public static SP_SystemMessage STR_GET_EXP_VITAL_ABSOLUTEEXP_BONUS(int nameId, long var1, long var2, long var3) => new SP_SystemMessage(1402617, new DescriptionId(nameId), var1, var2, var3);

        public static SP_SystemMessage STR_MSG_EQUIPLEVEL_ADJ_CANNOT(int nameId) => new SP_SystemMessage(1403591, new DescriptionId(nameId));

        public static SP_SystemMessage STR_MSG_EQUIPLEVEL_ADJ_WRONG_MAX(int nameId) => new SP_SystemMessage(1403592, new DescriptionId(nameId));

        public static SP_SystemMessage STR_MSG_EQUIPLEVEL_ADJ_SUCCEED(int nameId, int count) => new SP_SystemMessage(1403598, new DescriptionId(nameId), count);

        public static SP_SystemMessage STR_MSG_EQUIPLEVEL_ADJ_FAIL(int nameId) => new SP_SystemMessage(1403599, new DescriptionId(nameId));

        public static SP_SystemMessage STR_MSG_EQUIPLEVEL_ADJ_CANCEL(int nameId) => new SP_SystemMessage(1403600, new DescriptionId(nameId));

        public static SP_SystemMessage STR_MSG_EQUIPLEVEL_ADJ_SUCCEED_MAX(int nameId) => new SP_SystemMessage(1403603, new DescriptionId(nameId));

        /// <summary>
        /// %0 has been sealed.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_SEAL_START_DONE(int nameId) => new SP_SystemMessage(1400797, new DescriptionId(nameId));

        /// <summary>
        /// Canceled sealing %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_SEAL_START_CANCEL(int nameId) => new SP_SystemMessage(1400798, new DescriptionId(nameId));

        /// <summary>
        /// %0 is unsealed.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_SEAL_STATUS_UNSEALDONE(int nameId) => new SP_SystemMessage(1400808, new DescriptionId(nameId));

        /// <summary>
        /// Canceled unsealing %0.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_UNSEALCANCEL(int nameId) => new SP_SystemMessage(1400829, new DescriptionId(nameId));

        /// <summary>
        /// You cannot trade, enhance, destroy, sell, extract, or soulbind sealed
        /// items, and it takes %0 days to unseal them completely.
        /// </summary>
        public static SP_SystemMessage STR_MSG_ITEM_SEAL_WARNING_START(string value0) => new SP_SystemMessage(1400809, value0);

        /// <summary>
        /// F2P
        /// </summary>
        public static SP_SystemMessage STR_F2P_MSG_NOTICE_PACK_EXPIRE_TIME(string durationtime0, string value1) => new SP_SystemMessage(1700040, durationtime0, value1);

        public static SP_SystemMessage STR_F2P_MSG_WARNING_PACK_EXPIRE_TIME(string durationtime0, string value1) => new SP_SystemMessage(1700041, durationtime0, value1);

        /// <summary>
        /// Re roll
        /// </summary>
        //You performed another re-roll for %0 %1% AP.
        public static SP_SystemMessage STR_MSG_RETRY_SUCCEEDED_ITEM(int value0, int nameId) => new SP_SystemMessage(1403268, value0, new DescriptionId(nameId));

        /// <summary>
        /// HighDeva 5.0
        /// </summary>
        public static SP_SystemMessage STR_CANNOT_USE_ITEM_INVALID_HIGHDEVA(string value0) => new SP_SystemMessage(1300896, value0);

        public static SP_SystemMessage STR_MSG_ENCHANT_TYPE1_ENCHANT_FAIL(int nameId) => new SP_SystemMessage(1402674, new DescriptionId(nameId));

        public static SP_SystemMessage STR_MSG_GET_CP(int count) => new SP_SystemMessage(1403350, count);

        public static SP_SystemMessage STR_MSG_LUNA_REWARD_GOTCHA_ITEM_MULTI(long value1, int nameId) => new SP_SystemMessage(1403486, value1, new DescriptionId(nameId));

        public static SP_SystemMessage STR_MSG_LUNA_REWARD_GOTCHA_ITEM(int nameId) => new SP_SystemMessage(1403485, new DescriptionId(nameId));

        public static SP_SystemMessage STR_MSG_GETLUNA(string playerName, int count) => new SP_SystemMessage(1403973, playerName, count);

        /// <summary>
        /// MonsterBook
        /// </summary>
        public static SP_SystemMessage STR_MSG_MONSTER_ACHIEVEMENT_GET(int nameId) => new SP_SystemMessage(1404072, new DescriptionId(nameId));

        public static SP_SystemMessage STR_MSG_MONSTER_ACHIEVEMENT_COMPLETION(int level, int nameId) => new SP_SystemMessage(1404073, level, new DescriptionId(nameId));

        /// <summary>
        /// Through Aion's power you have received the following item: %0
        /// </summary>
        public static SP_SystemMessage STR_MSG_GET_HCOIN_07(int nameId) => new SP_SystemMessage(1401496, new DescriptionId(nameId));

        public static SP_SystemMessage STR_FAMILIAR_MSG_FFUNCTION_AUTOCONTINUE_NOTICE(int kinah) => new SP_SystemMessage(1404333, kinah);
    }
}
