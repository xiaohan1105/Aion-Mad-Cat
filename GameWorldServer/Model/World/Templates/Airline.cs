using Common.Models;
using Common.Utilities;
using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using QuestCore.Enums;
using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace GameWorldServer.Model.World.Templates
{
    public class Airline : ITemplate
    {
        [XmlElement("id")]
        public int Id { get; set; }
        [XmlElement("name")]
        public string Name { get; set; }
        [XmlElement("type")]
        public string Type;
        [XmlElement("need_confirm")]
        public bool NeedConfirm = false;
        [XmlElement("airline_world")]
        public string AirlineWorld;
        [XmlElement("cur_airport_name")]
        public string CurAirportName;
        [XmlArray("airline_list")]
        [XmlArrayItem("data")]
        public AirlineTranspor[] AirlineList;
        public void PostDeserialize()
        {
            Name = Utility.Normalize(Name);
            Type = Utility.Normalize(Type);
            AirlineWorld = Utility.Normalize(AirlineWorld);
            CurAirportName = Utility.Normalize(CurAirportName);
            if(AirlineList != null)
            {
                foreach (var airline in AirlineList)
                {
                    airline.PostDeserialize();
                }
            }
        }

        public HashSet<AirlineTranspor> GetDisableAirline(PlayerObject player)
        {
            HashSet<AirlineTranspor> disabledAirlines = new HashSet<AirlineTranspor>();
            if (AirlineList != null)
            {
                foreach (var airline in AirlineList)
                {
                    if (airline.RequiredQuest != 0 && (!player.QuestList.Contains(airline.RequiredQuest) || player.QuestList[airline.RequiredQuest].State != QuestState.Succeed))
                        disabledAirlines.Add(airline);
                    if (airline.Fee > player.Inventory.Kinah)
                        disabledAirlines.Add(airline);
                }
            }
            return disabledAirlines;
        }
    }
    public class AirlineTranspor
    {
        [XmlElement("airport_name")]
        public string AirportName;
        [XmlIgnore]
        public Airport Airport;
        [XmlElement("fee")]
        public int Fee;
        [XmlElement("pvpon_fee")]//TODO
        public int PvponFee;
        [XmlElement("required_quest")]
        public ushort RequiredQuest = 0;
        [XmlElement("teleport_type")]
        public byte TeleportType;
        [XmlElement("flight_path_group_id")]
        public short FlightPathGroupId;

        public void PostDeserialize()
        {
            AirportName = Utility.Normalize(AirportName);
            if (DataManager.Instance.Airports.Contains(AirportName))
                Airport = DataManager.Instance.Airports[AirportName];
        }
        public override bool Equals(object obj)
        {
            return obj is AirlineTranspor elem && AirportName == elem.AirportName;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(AirportName);
        }
    }
}
