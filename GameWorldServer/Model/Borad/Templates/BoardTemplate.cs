using Common.Models;
using Common.Utilities;
using System.Collections.Generic;
using System.Xml;
using System.Xml.Serialization;

namespace GameWorldServer.Model.Borad.Templates
{
    public class BoardTemplate : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }

        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("active")]
        public bool Active;
        [XmlElement("type")]
        public bool Type;
        #region Rewards
        [XmlElement("reward_item_01")]
        public string RewardItem_01;
        [XmlElement("reward_item_num_01")]
        public int RewardItemNum_01;
        [XmlElement("reward_item_02")]
        public string RewardItem_02;
        [XmlElement("reward_item_num_02")]
        public int RewardItemNum_02;
        [XmlElement("reward_item_03")]
        public string RewardItem_03;
        [XmlElement("reward_item_num_03")]
        public int RewardItemNum_03;
        [XmlElement("reward_item_04")]
        public string RewardItem_04;
        [XmlElement("reward_item_num_04")]
        public int RewardItemNum_04;
        [XmlElement("reward_item_05")]
        public string RewardItem_05;
        [XmlElement("reward_item_num_05")]
        public int RewardItemNum_05;
        [XmlElement("reward_item_06")]
        public string RewardItem_06;
        [XmlElement("reward_item_num_06")]
        public int RewardItemNum_06;
        [XmlElement("reward_item_07")]
        public string RewardItem_07;
        [XmlElement("reward_item_num_07")]
        public int RewardItemNum_07;
        [XmlElement("reward_item_08")]
        public string RewardItem_08;
        [XmlElement("reward_item_num_08")]
        public int RewardItemNum_08;
        [XmlElement("reward_item_09")]
        public string RewardItem_09;
        [XmlElement("reward_item_num_09")]
        public int RewardItemNum_09;
        [XmlElement("reward_item_10")]
        public string RewardItem_10;
        [XmlElement("reward_item_num_10")]
        public int RewardItemNum_10;
        [XmlElement("reward_item_11")]
        public string RewardItem_11;
        [XmlElement("reward_item_num_11")]
        public int RewardItemNum_11;
        [XmlElement("reward_item_12")]
        public string RewardItem_12;
        [XmlElement("reward_item_num_12")]
        public int RewardItemNum_12;
        [XmlElement("reward_item_13")]
        public string RewardItem_13;
        [XmlElement("reward_item_num_13")]
        public int RewardItemNum_13;
        [XmlElement("reward_item_14")]
        public string RewardItem_14;
        [XmlElement("reward_item_num_14")]
        public int RewardItemNum_14;
        [XmlElement("reward_item_15")]
        public string RewardItem_15;
        [XmlElement("reward_item_num_15")]
        public int RewardItemNum_15;
        [XmlElement("reward_item_16")]
        public string RewardItem_16;
        [XmlElement("reward_item_num_16")]
        public int RewardItemNum_16;
        [XmlElement("reward_item_17")]
        public string RewardItem_17;
        [XmlElement("reward_item_num_17")]
        public int RewardItemNum_17;
        [XmlElement("reward_item_18")]
        public string RewardItem_18;
        [XmlElement("reward_item_num_18")]
        public int RewardItemNum_18;
        [XmlElement("reward_item_19")]
        public string RewardItem_19;
        [XmlElement("reward_item_num_19")]
        public int RewardItemNum_19;
        [XmlElement("reward_item_20")]
        public string RewardItem_20;
        [XmlElement("reward_item_num_20")]
        public int RewardItemNum_20;
        [XmlElement("reward_item_21")]
        public string RewardItem_21;
        [XmlElement("reward_item_num_21")]
        public int RewardItemNum_21;
        [XmlElement("reward_item_22")]
        public string RewardItem_22;
        [XmlElement("reward_item_num_22")]
        public int RewardItemNum_22;
        [XmlElement("reward_item_23")]
        public string RewardItem_23;
        [XmlElement("reward_item_num_23")]
        public int RewardItemNum_23;
        [XmlElement("reward_item_24")]
        public string RewardItem_24;
        [XmlElement("reward_item_num_24")]
        public int RewardItemNum_24;
        [XmlElement("reward_item_25")]
        public string RewardItem_25;
        [XmlElement("reward_item_num_25")]
        public int RewardItemNum_25;
        [XmlElement("reward_item_26")]
        public string RewardItem_26;
        [XmlElement("reward_item_num_26")]
        public int RewardItemNum_26;
        [XmlElement("reward_item_27")]
        public string RewardItem_27;
        [XmlElement("reward_item_num_27")]
        public int RewardItemNum_27;
        [XmlElement("reward_item_28")]
        public string RewardItem_28;
        [XmlElement("reward_item_num_28")]
        public int RewardItemNum_28;
        [XmlElement("reward_item_29")]
        public string RewardItem_29;
        [XmlElement("reward_item_num_29")]
        public int RewardItemNum_29;
        [XmlElement("reward_item_30")]
        public string RewardItem_30;
        [XmlElement("reward_item_num_30")]
        public int RewardItemNum_30;
        #endregion
        [XmlIgnore]
        public Dictionary<int, string> RewardItems = new Dictionary<int, string>();
        [XmlIgnore]
        public Dictionary<int, int> RewardItemNums = new Dictionary<int, int>();
        public void PostDeserialize()
        {
            foreach (var field in GetType().GetFields())
            {
                if (field.FieldType == typeof(string))
                {
                    field.SetValue(this, Utility.Normalize((string)field.GetValue(this)));
                }
                if (field.Name.Contains("RewardItemNum_"))
                {
                    RewardItemNums.Add(int.Parse(field.Name.Substring("RewardItemNum_".Length)), (int)field.GetValue(this));
                }
                else if (field.Name.Contains("RewardItem_"))
                {
                    RewardItems.Add(int.Parse(field.Name.Substring("RewardItem_".Length)), (string)field.GetValue(this));
                }
            }
        }
    }
}
