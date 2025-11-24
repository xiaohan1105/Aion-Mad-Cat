using ServerFilesGenerator.Models.Client.Npcs;
using ServerFilesGenerator.Models.Common;
using ServerFilesGenerator.Models.Server.Npcs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace ServerFilesGenerator.Generators
{
    public class TribeTemplateGenerator : ITemplateGenerator
    {
        ClientTribes _clientTribes;
        public void GeneralTemplateFiles(string outPath)
        {
            ReadFiles();
            WriteFiles(outPath);
        }
        void ReadFiles()
        {
            _clientTribes = DataManager.GetTemplate<ClientTribes>("npc_tribe_relation");
        }
        void WriteFiles(string outPath)
        {
            TextWriter writer = new StreamWriter(Path.Combine(outPath, Path.GetFileName(_clientTribes.Name))); ;
            XmlSerializer ser = new XmlSerializer(typeof(ServerTribes));

            ServerTribes serverTribes = new ServerTribes();


            TribeRelation tmpTribe;
            #region Basic tribes
            #region Guard
            tmpTribe = _clientTribes.TribeRelations.Find(t => t.TribeName.Equals(TribeRelationBases.Guard.ToString(), StringComparison.OrdinalIgnoreCase));
            serverTribes.TribeRelations.Add(new TribeRelation()
            {
                TribeName = TribeRelationBases.Guard.ToString().ToLowerInvariant(),
                AggressiveString = $"{TribeRelationBases.PC_Dark.ToString().ToLowerInvariant()},{TribeRelationBases.Guard_Dark.ToString().ToLowerInvariant()},{TribeRelationBases.General_Dark.ToString().ToLowerInvariant()},{TribeRelationBases.Guard_Dragon.ToString().ToLowerInvariant()}" + (tmpTribe != null ? (tmpTribe.AggressiveString != null ? $",{tmpTribe.AggressiveString.ToLowerInvariant()}" : "") : ""),
                FriendlyString = $"{TribeRelationBases.PC.ToString().ToLowerInvariant()}" + (tmpTribe != null ? (tmpTribe.FriendlyString != null ? $",{tmpTribe.FriendlyString.ToLowerInvariant()}" : "") : ""),
            });
            #endregion
            #region GuardDark
            tmpTribe = _clientTribes.TribeRelations.Find(t => t.TribeName.Equals(TribeRelationBases.Guard_Dark.ToString(), StringComparison.OrdinalIgnoreCase));
            serverTribes.TribeRelations.Add(new TribeRelation()
            {
                TribeName = TribeRelationBases.Guard_Dark.ToString().ToLowerInvariant(),
                AggressiveString = $"{TribeRelationBases.PC.ToString().ToLowerInvariant()},{TribeRelationBases.Guard.ToString().ToLowerInvariant()},{TribeRelationBases.General.ToString().ToLowerInvariant()},{TribeRelationBases.Guard_Dragon.ToString().ToLowerInvariant()}" + (tmpTribe != null ? (tmpTribe.AggressiveString != null ? $",{tmpTribe.AggressiveString.ToLowerInvariant()}" : "") : ""),
                FriendlyString = $"{TribeRelationBases.PC_Dark.ToString().ToLowerInvariant()}" + (tmpTribe != null ? (tmpTribe.FriendlyString != null ? $",{tmpTribe.FriendlyString.ToLowerInvariant()}" : "") : ""),
            });
            #endregion
            #region GuardDragon
            tmpTribe = _clientTribes.TribeRelations.Find(t => t.TribeName.Equals(TribeRelationBases.Guard_Dragon.ToString(), StringComparison.OrdinalIgnoreCase));
            serverTribes.TribeRelations.Add(new TribeRelation()
            {
                TribeName = TribeRelationBases.Guard_Dragon.ToString().ToLowerInvariant(),
                AggressiveString = $"{TribeRelationBases.PC_Dark.ToString().ToLowerInvariant()},{TribeRelationBases.Guard_Dark.ToString().ToLowerInvariant()},{TribeRelationBases.General_Dark.ToString().ToLowerInvariant()},{TribeRelationBases.PC.ToString().ToLowerInvariant()},{TribeRelationBases.Guard.ToString().ToLowerInvariant()},{TribeRelationBases.General.ToString().ToLowerInvariant()}" + (tmpTribe != null ? (tmpTribe.AggressiveString != null ? $",{tmpTribe.AggressiveString.ToLowerInvariant()}" : "") : ""),
            });
            #endregion
            #region UseAll
            tmpTribe = _clientTribes.TribeRelations.Find(t => t.TribeName.Equals(TribeRelationBases.UseAll.ToString(), StringComparison.OrdinalIgnoreCase));
            serverTribes.TribeRelations.Add(new TribeRelation()
            {
                TribeName = TribeRelationBases.UseAll.ToString().ToLowerInvariant(),
                FriendlyString = "all"
            });
            #endregion
            #region General
            tmpTribe = _clientTribes.TribeRelations.Find(t => t.TribeName.Equals(TribeRelationBases.General.ToString(), StringComparison.OrdinalIgnoreCase));
            serverTribes.TribeRelations.Add(new TribeRelation()
            {
                TribeName = TribeRelationBases.General.ToString().ToLowerInvariant(),
                FriendlyString = $"{TribeRelationBases.PC.ToString().ToLowerInvariant()},{TribeRelationBases.Guard.ToString().ToLowerInvariant()}" + (tmpTribe != null ? (tmpTribe.FriendlyString != null ? $",{tmpTribe.FriendlyString.ToLowerInvariant()}" : "") : ""),
                NoneString = $"{TribeRelationBases.PC_Dark.ToString().ToLowerInvariant()}" + (tmpTribe != null ? (tmpTribe.NoneString != null ? $",{tmpTribe.NoneString.ToLowerInvariant()}" : "") : "")
            });
            #endregion
            #region GeneralDark
            tmpTribe = _clientTribes.TribeRelations.Find(t => t.TribeName.Equals(TribeRelationBases.General_Dark.ToString(), StringComparison.OrdinalIgnoreCase));
            serverTribes.TribeRelations.Add(new TribeRelation()
            {
                TribeName = TribeRelationBases.General_Dark.ToString().ToLowerInvariant(),
                FriendlyString = $"{TribeRelationBases.PC_Dark.ToString().ToLowerInvariant()},{TribeRelationBases.Guard_Dark.ToString().ToLowerInvariant()}" + (tmpTribe != null ? (tmpTribe.FriendlyString != null ? $",{tmpTribe.FriendlyString.ToLowerInvariant()}" : "") : ""),
                NoneString = $"{TribeRelationBases.PC.ToString().ToLowerInvariant()}" + (tmpTribe != null ? (tmpTribe.NoneString != null ? $",{tmpTribe.NoneString.ToLowerInvariant()}" : "") : "")
            });
            #endregion
            #region GeneralDragon
            tmpTribe = _clientTribes.TribeRelations.Find(t => t.TribeName.Equals(TribeRelationBases.General_Dragon.ToString(), StringComparison.OrdinalIgnoreCase));
            serverTribes.TribeRelations.Add(new TribeRelation()
            {
                TribeName = TribeRelationBases.General_Dragon.ToString().ToLowerInvariant(),
                NoneString = "all"
            });
            #endregion
            #region Field_Object_Light
            tmpTribe = _clientTribes.TribeRelations.Find(t => t.TribeName.Equals(TribeRelationBases.Field_Object_Light.ToString(), StringComparison.OrdinalIgnoreCase));
            serverTribes.TribeRelations.Add(new TribeRelation()
            {
                TribeName = TribeRelationBases.Field_Object_Light.ToString().ToLowerInvariant(),
                FriendlyString = $"{TribeRelationBases.PC.ToString().ToLowerInvariant()}" + (tmpTribe != null ? (tmpTribe.FriendlyString != null ? $",{tmpTribe.FriendlyString.ToLowerInvariant()}" : "") : ""),
                NoneString = $"{TribeRelationBases.PC_Dark.ToString().ToLowerInvariant()}" + (tmpTribe != null ? (tmpTribe.NoneString != null ? $",{tmpTribe.NoneString.ToLowerInvariant()}" : "") : "")
            });
            #endregion
            #region Field_Object_Dark
            tmpTribe = _clientTribes.TribeRelations.Find(t => t.TribeName.Equals(TribeRelationBases.Field_Object_Dark.ToString(), StringComparison.OrdinalIgnoreCase));
            serverTribes.TribeRelations.Add(new TribeRelation()
            {
                TribeName = TribeRelationBases.Field_Object_Dark.ToString().ToLowerInvariant(),
                FriendlyString = $"{TribeRelationBases.PC_Dark.ToString().ToLowerInvariant()}" + (tmpTribe != null ? (tmpTribe.FriendlyString != null ? $",{tmpTribe.FriendlyString.ToLowerInvariant()}" : "") : ""),
                NoneString = $"{TribeRelationBases.PC_Dark.ToString().ToLowerInvariant()}" + (tmpTribe != null ? (tmpTribe.NoneString != null ? $",{tmpTribe.NoneString.ToLowerInvariant()}" : "") : "")
            });
            #endregion
            #region Monster
            tmpTribe = _clientTribes.TribeRelations.Find(t => t.TribeName.Equals(TribeRelationBases.Monster.ToString(), StringComparison.OrdinalIgnoreCase));
            serverTribes.TribeRelations.Add(new TribeRelation()
            {
                TribeName = TribeRelationBases.Monster.ToString().ToLowerInvariant(),
                HostileString = $"{TribeRelationBases.PC.ToString().ToLowerInvariant()},{TribeRelationBases.PC_Dark.ToString().ToLowerInvariant()}" + (tmpTribe != null ? (tmpTribe.HostileString != null ? $",{tmpTribe.HostileString.ToLowerInvariant()}" : "") : "")
            });
            #endregion
            #region None
            tmpTribe = _clientTribes.TribeRelations.Find(t => t.TribeName.Equals(TribeRelationBases.None.ToString(), StringComparison.OrdinalIgnoreCase));
            serverTribes.TribeRelations.Add(new TribeRelation()
            {
                TribeName = TribeRelationBases.None.ToString()
            });
            #endregion
            #region Npc
            tmpTribe = _clientTribes.TribeRelations.Find(t => t.TribeName.Equals(TribeRelationBases.Npc.ToString(), StringComparison.OrdinalIgnoreCase));
            serverTribes.TribeRelations.Add(new TribeRelation()
            {
                TribeName = TribeRelationBases.Npc.ToString()
            });
            #endregion
            #endregion

            foreach (var tribe in _clientTribes.TribeRelations)
            {
                if(!serverTribes.TribeRelations.Exists(t => t.TribeName.Equals(tribe.TribeName, StringComparison.OrdinalIgnoreCase)))
                {
                    serverTribes.TribeRelations.Add(new TribeRelation()
                    {
                        TribeName = tribe.TribeName.ToLowerInvariant(),
                        BaseTribeString = tribe.BaseTribeString != null ? tribe.BaseTribeString.ToLowerInvariant() : null,
                        AggressiveString = tribe.AggressiveString != null ? tribe.AggressiveString.ToLowerInvariant() : null,
                        FriendlyString = tribe.FriendlyString != null ? tribe.FriendlyString.ToLowerInvariant() : null,
                        HostileString = tribe.HostileString != null ? tribe.HostileString.ToLowerInvariant() : null,
                        NeutralString = tribe.NeutralString != null ? tribe.NeutralString.ToLowerInvariant() : null,
                        NoneString = tribe.NoneString != null ? tribe.NoneString.ToLowerInvariant() : null,
                        SupportString = tribe.SupportString != null ? tribe.SupportString.ToLowerInvariant() : null
                    });
                }
            }

            ser.Serialize(writer, serverTribes);
            writer.Close();
        }
    }
}
