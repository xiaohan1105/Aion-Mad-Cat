using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace QuestConverter.Patterns.UseItem.Events
{
    public class OnUseItemUI
    {
        [XmlElement("use_item")]
        public string UseItem;
    }
}
