using Common.Network.Packets.Aion;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures;

namespace GameWorldServer.Network.Aion.Server
{
    public class SP_QuestionDialog : ServerPacket
    {
        #region Dialogs
        public static readonly int STR_DUEL_DO_YOU_ACCEPT_REQUEST = 50028;
        public static readonly int STR_DUEL_DO_YOU_WITHDRAW_REQUEST = 50030;
        public static readonly int STR_PARTY_DO_YOU_ACCEPT_INVITATION = 60000;
        public static readonly int STR_PARTY_ALLIANCE_CHANGE_LOOT_TO_FREE_HE_ASKED = 70001;
        public static readonly int STR_PARTY_ALLIANCE_CHANGE_LOOT_TO_RANDOM_HE_ASKED = 70002;
        public static readonly int STR_PARTY_ALLIANCE_PICKUP_ITEM_HE_ASKED = 70003;
        public static readonly int STR_FORCE_DO_YOU_ACCEPT_INVITATION = 70004;
        public static readonly int STR_GUILD_CREATE_DO_YOU_ACCEPT_PAY = 80000;
        public static readonly int STR_GUILD_INVITE_I_JOINED_MSGBOX = 906024;
        public static readonly int STR_GUILD_TRANSFER_GUILDMASTER = 80005;
        public static readonly int STR_GUILD_DO_YOU_LEAVE = 80006;
        public static readonly int STR_GUILD_DO_YOU_BANISH = 80007;
        public static readonly int STR_GUILD_DISPERSE_STAYMODE = 80008;
        public static readonly int STR_GUILD_DISPERSE_STAYMODE_CANCEL = 80009;
        public static readonly int STR_GUILD_CHANGE_LEVEL_DO_YOU_ACCEPT_PAY = 80010;
        public static readonly int STR_GUILD_CHANGE_MASTER_DO_YOU_ACCEPT_OFFER = 80011;
        public static readonly int STR_BUY_SELL_CONFIRM_PURCHASE_EXCESSIVE_PRICE = 90000;
        public static readonly int STR_EXCHANGE_DO_YOU_ACCEPT_EXCHANGE = 90001;
        public static readonly int STR_QUEST_GIVEUP = 150000;
        public static readonly int STR_QUEST_GIVEUP_WHEN_DELETE_QUEST_ITEM = 150001;
        public static readonly int STR_ASK_RECOVER_EXPERIENCE = 160011;
        public static readonly int STR_ASK_RECOVER_EXPERIENCE2 = 1404454;
        public static readonly int STR_ASK_REGISTER_RESURRECT_POINT = 160012;
        public static readonly int STR_ASK_GROUP_GATE_DO_YOU_ACCEPT_MOVE = 160014;
        public static readonly int STR_ASK_USE_ARTIFACT = 160016;
        public static readonly int STR_ASK_PASS_BY_GATE = 160017;
        public static readonly int STR_ASK_REGISTER_BINDSTONE = 160018;
        public static readonly int STR_ASK_PASS_BY_DIRECT_PORTAL = 160019;
        public static readonly int STR_ASK_DOOR_REPAIR_DO_YOU_ACCEPT_REPAIR = 160021;
        public static readonly int STR_ASK_DOOR_REPAIR_POPUPDIALOG = 160027;
        public static readonly int STR_ASK_ARTIFACT_POPUPDIALOG = 160028;
        public static readonly int STR_ASK_JOIN_NEW_FACTION = 160033;
        public static readonly int STR_CONFIRM_LOOT = 900495;
        public static readonly int STR_WAREHOUSE_EXPAND_WARNING = 900686;
        public static readonly int STR_CRAFT_ADDSKILL_CONFIRM = 900852;
        public static readonly int STR_SUMMON_PARTY_DO_YOU_ACCEPT_REQUEST = 901721;
        public static readonly int STR_MSGBOX_UNION_INVITE_ME = 902249;
        public static readonly int STR_SOUL_BOUND_ITEM_DO_YOU_WANT_SOUL_BOUND = 95006;
        public static readonly int STR_ITEM_CHARGE_ALL_CONFIRM = 903026;
        public static readonly int STR_ITEM_CHARGE2_ALL_CONFIRM = 904039;
        public static readonly int STR_ITEM_CHARGE_CONFIRM_SOME_ALREADY_CHARGED = 903028;
        public static readonly int STR_ASSEMBLY_ITEM_POPUP_CONFIRM = 903441;
        public static readonly int STR_ASK_REMOVE_BINDSTONE = 904901;
        public static readonly int STR_INSTANCE_DUNGEON_WITH_DIFFICULTY_ENTER_CONFIRM = 902050;
        public static readonly int STR_INSTANCE_DUNGEON_DIFFICULTY_NORMAL = 902051;
        public static readonly int STR_INSTANCE_DUNGEON_DIFFICULTY_HARD = 902052;

        // DIVERS
        public static readonly int STR_MSGBOX_BUY_RANKITEM_WITH_RANKDOWN_CONFIRM = 904006;
        public static readonly int STR_VIP_LOBBY_NOTICE_CASE12_POPUP_01 = 906080;
        public static readonly int STR_MSGBOX_AKS_ENTER_PK_SERVER = 902812;
        public static readonly int STR_MSGBOX_DISASSEMBLEBOX_NOTICE = 904307;
        public static readonly int STR_MSGBOX_FORCE_INVITE_PARTY = 901256;
        public static readonly int STR_ENCHANT_ITEM_DO_YOU_WANT_ENCHANT_ITEM = 95001;
        public static readonly int STR_GIVE_ITEM_OPTION_DO_YOU_WANT_GIVE_OPTION_WITH_WARNING = 95003;
        public static readonly int STR_MSGBOX_CANT_REOBTAIN_QUEST_OVER_MAX_LEVEL = 903065;

        // INSTANCES
        public static readonly int STR_INSTANT_DUNGEON_RESURRECT = 901874;
        public static readonly int STR_INSTANT_DUNGEON_IDLF1_RESURRECT = 901891;
        public static readonly int STR_IDARENA_RESURRECT = 903241;
        public static readonly int STR_IDARENA_PVP_RESURRECT = 903487;
        public static readonly int STR_INSTANT_DUNGEON_RESURRECT_RESURRECT_POINT = 904731;
        public static readonly int STR_INDUN_COOLTIME_RESET_CONFIRM_MONEY = 906115;
        public static readonly int STR_INDUN_COOLTIME_RESET_CONFIRM_MONEY_2 = 906151;
        public static readonly int STR_INDUN_COOLTIME_RESET_CONFIRM_ITEM = 906153;
        public static readonly int STR_INDUN_COOLTIME_RESET_CONFIRM_ITEM_2 = 906154;
        public static readonly int STR_INDUN_COOLTIME_RESET_CONFIRM_ITEM_3 = 906535;
        public static readonly int STR_INDUN_COOLTIME_RESET_SELECT_1 = 906171;
        public static readonly int STR_INDUN_COOLTIME_RESET_SELECT_2 = 906172;

        // HOUSING 3.0
        public static readonly int STR_HOUSING_TELEPORT_HOME_CONFIRM = 903533;
        public static readonly int STR_HOUSING_TELEPORT_BUDDY_CONFIRM = 903534;
        public static readonly int STR_HOUSING_TELEPORT_RANDOM_CONFIRM = 903535;
        public static readonly int STR_HOUSING_TELEPORT_GUILD_CONFIRM = 903536;
        public static readonly int STR_BUDDYLIST_ADD_BUDDY_REQUEST = 1300911;
        public static readonly int STR_EXCHANGE_HE_REJECTED_EXCHANGE = 1300354;

        // DIMENSIONAL RIFT 3.5
        public static readonly int STR_ASK_PASS_BY_INVADE_DIRECT_PORTAL = 904304;
        public static readonly int STR_CONFIRM_INVADE_DIRECT_PORTAL_OUT = 904305;
        public static readonly int STR_ASK_INVADE_DIRECT_PORTAL_DEFENSE_FORCE = 904306;
        public static readonly int STR_CONFIRM_INVADE_DIRECT_PORTAL_DEFENSE_FORCE_OUT = 904391;
        public static readonly int STR_ASK_INVADE_DIRECT_PORTAL_DEFENSE_FORCE_DARK = 904393;
        public static readonly int STR_INVADE_DIRECT_POTAL_RESURRECT = 904404;
        public static readonly int STR_ASK_PASS_BY_RVR_DIRECT_PORTAL = 906458;

        // EMERGENCY_ESCAPE 3.7
        public static readonly int STR_CMD_EMERGENCY_ESCAPE = 904653;
        public static readonly int STR_POPUP_EMERGENCY_ESCAPE = 904643;

        // LIVE PARTY CONCERT ALL 4.3
        public static readonly int STR_ASK_PASS_BY_EVENT_DIRECT_PORTAL = 904837;

        // PANESTERRA 4.7
        public static readonly int STR_ASK_PASS_BY_SVS_DIRECT_PORTAL = 905067;
        public static readonly int STR_CONFIRM_SVS_DIRECT_PORTAL_OUT = 905068;
        public static readonly int STR_MSG_SVS_DIRECT_PORTAL_OPEN_NOTICE = 1402418;

        // UPGRADE ARCADE 4.7
        public static readonly int STR_POPUP_GACHA_FEVER_TIME_CHECK = 905394;
        public static readonly int STR_POPUP_GACHA_USER_WEB_SHOP_GO = 906302;

        // VOLATILE/CHAOS RIFT 4.8
        public static readonly int STR_ASK_PASS_BY_CHAOS_DIRECT_PORTAL = 905959;
        public static readonly int STR_ASK_PASS_BY_LEGION_DIRECT_PORTAL = 905960;

        // CUBE 4.9
        public static readonly int STR_ASK_EXTEND_INVENTORY_CONFIRM_2 = 906178;
        public static readonly int STR_ASK_EXTEND_INVENTORY_CONFIRM_3 = 906179;

        /**
         * You have silenced %0. Abusing this function can lead to penalties.
         */
        public static readonly int STR_MSG_REPORT_CHAT_CONFIRM = 905083;

        /**
         * You cannot silence characters of the opposing faction.
         */
        public static readonly int STR_MSG_REPORT_CHAT_CANT_OTHER_RACE = 905084;

        /**
         * You cannot silence the same person more than once.
         */
        public static readonly int STR_MSG_REPORT_CHAT_CANT_NO_USER = 905085;

        /**
         * This character is currently not logged in or does not exist.
         */
        public static readonly int STR_MSG_REPORT_CHAT_CANT_NO_ENTER = 905086;

        /**
         * You must be Level 10 or above to use the Silence function.
         */
        public static readonly int STR_MSG_REPORT_CHAT_CANT_LOW_LEVEL = 905087;

        /**
         * You cannot send mail as you are under probation for spamming.
         */
        public static readonly int STR_MSG_CANT_SEND_CHATRESTRICT_MAILS = 905088;

        /**
         * You cannot open a private store as you are under probation for spamming.
         */
        public static readonly int STR_PERSONAL_SHOP_DISABLED_CHATRESTRICT_MODE = 905089;

        public static readonly int STR_ASK_ROUND_RETURN_ITEM_DO_YOU_ACCEPT_MOVE = 907535;

        public static readonly int STR_ASK_ROUND_RETURN_ITEM_ACCEPT_MOVE_DONT_RETURN = 907536;

        public static readonly int STR_HOTSPOT_CONFIRM_NO_COST = 905097;

        public static readonly int STR_INFINITY_INDUN_RESURRECT = 913809;
        #endregion
        #region Variables
        int m_messageId;
        ACreatureObject m_sender;
        int m_range;
        object[] m_params;
        #endregion
        public SP_QuestionDialog(int messageId, ACreatureObject sender, int range, params object[] @params)
        {
            m_messageId = messageId;
            m_sender = sender;
            m_range = range;
            m_params = @params;
        }
        public override void WritePacket()
        {
            WriteInt(m_messageId);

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

            WriteLong(0);
            WriteShort(0);
            WriteBool(m_range > 0);
            WriteUInt(m_sender?.ObjectId ?? 0);
            WriteInt(m_range);
        }
    }
}
