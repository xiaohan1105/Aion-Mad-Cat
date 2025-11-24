using Common.Config;
using Common.Database;
using Common.Startup;
using Common.Tasks;
using Common.Utilities;
using GameWorldServer.Database;
using GameWorldServer.Factories;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Ai.Services;
using GameWorldServer.Model.Borad.Services;
using GameWorldServer.Model.Time.Services;
using GameWorldServer.Network.Aion.Services;
using System;
using System.Text.RegularExpressions;

namespace GameWorldServer
{
    class Program
    {
        static void Main(string[] args)
        {
            Log.Initialize("Logs.log");
            //var match = Regex.Match("cash_ldice_dice_01", @"^\w+_ldice_(\w+)_(\d+)$", RegexOptions.IgnoreCase);

            //Dictionary<string, int> map = new Dictionary<string, int>();
            //map.Add("1221_reward_named_L", 1);
            //map.Add("AB1_Named_On", 4);
            //map.Add("link_weapon_a", 1);

            //var m_extcondition = new ParenthesesExVar("((1221_reward_named_L==1) &amp;&amp; (AB1_Named_On &gt;= 5) &amp;&amp; (link_weapon_a == 1))");
            //var result = m_extcondition.Valide(map);
            //EL_Stigma_Order_DestructImpact_G1
            //EL_Dark_Slave_StormServent_G2
            //EL_HellPain_G5
            //var gdfgsf = Regex.Match("EL_Dark_Slave_StormServent_G2", @"^(\w{1,2})_(equip)?_?(dark|light)?_?(.*)_G(\d+)$", RegexOptions.IgnoreCase);//EL_Dark_Slave_StormServent_G2

            //StartupService.Instance.Initialize();
            //Configuration.Instance.Initialize();
            //DbFactory.Instance.Initialize();
            //GameIdFactory.Instance.Initialize();
            //GameDbCollection.Instance.Initialize();
            //GameDbCollection.Instance.Boards.GenerateDatabaseCollection();
            //GameDbCollection.Instance.Familiars.GenerateDatabaseCollection();
            //var abyssRanks = GameDbCollection.Instance.AbyssRanks.GetObjects();

            //ThreadPoolManager.ScheduleCron("dsfsd", () => Console.WriteLine("Working: " + DateTime.Now), "31 * * * *");

             StartupService.Instance.Initialize().Startup();

            //GameDbCollection.Instance.Lunas.GenerateDatabaseCollection();
            //GameDbCollection.Instance.LunaCosts.GenerateDatabaseCollection();

            //DataManager.Instance.Initialize();
            //var cp = DataManager.Instance.PlayerExperienceSet.GetCpPoint(234158036138L, Model.AionObject.VisibleObjects.Creatures.Enums.Race.PcDark);

            //var items = ItemService.GetPlayerItems(1116326, 2);

            //var items = GameDbCollection.Instance.Items.Query.InnerJoin<uint, DBItemStone>(i => i.ObjectId).Where(i => i.PlayerId).Equal(1116326).Execute().GetObjects();

            GC.Collect();

            string command;
            Console.Write("World > ");
            while (true)
            {
                command = Console.ReadLine();
                try
                {
                    switch (command)
                    {
                        case "tasks":
                            var list = TaskManager.Instance.GetTaskNames();
                            foreach (var item in list)
                            {
                                Console.WriteLine(item);
                            }
                            Console.WriteLine();
                            break;
                        case "generate_db":
                            GameDbCollection.GenerateDatabase();
                            break;
                        case "generate_db_collection":
                            GameDbCollection.Instance.GenerateCollections();
                            break;
                        case "gametime":
                            Console.WriteLine($"Year: {GameTimeService.Instance.Year} Month:{GameTimeService.Instance.Month} Day:{GameTimeService.Instance.Day} Hour:{GameTimeService.Instance.Hour} Min:{GameTimeService.Instance.Minute}");
                            break;
                        case "exit":
                            NetworkService.Instance.Stop();
                            TaskManager.Instance.Stop();
                            return;
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine("ERROR!");
                    Console.WriteLine(e.Message);
                    Console.WriteLine(e.StackTrace);
                }
                Console.WriteLine("");
                Console.Write("World > ");
            }
        }
    }
}
