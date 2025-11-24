using AuthenticationServer.Database;
using AuthenticationServer.Factories;
using AuthenticationServer.Services;
using Common.Config;
using Common.Database;
using Common.Models;
using Common.Startup;
using System;
using System.Data.Common;

namespace AuthenticationServer
{
    class Program
    {
        static void Main(string[] args)
        {
            StartupService.Instance.Initialize().Startup();

            Console.WriteLine("");
            string command;
            Console.Write("Auth > ");
            while ((command = Console.ReadLine()) != "exit")
            {
                string[] commandargs = command.ToLower().Split(' ');
                if (commandargs != null && commandargs.Length > 0)
                {
                    switch (commandargs[0])
                    {
                        case "generate_db":
                            AuthenticationDbCollection.GenerateDatabase();
                            break;
                        case "account":
                            if (commandargs[1] == "-reg")
                            {
                                var account = new Account(AuthenticationIdFactory.Instance.NextId(AuthenticationIdStorageType.Accounts),
                                    name: commandargs[2],
                                    password: commandargs[3],
                                    accessLevel: byte.Parse(commandargs[4]));

                                AccountService.Instance.AddAccount(account);
                            }
                            else if (commandargs[1] == "-search")
                            {

                            }
                            break;
                        case "print":
                            switch (commandargs[1])
                            {
                                case "gameservers":
                                    foreach (var item in NetworkService.Instance.GetGameServerConnections())
                                    {
                                        Console.WriteLine(item.ServerId);
                                    }
                                    break;
                            }
                            break;
                        default:
                            break;
                    }
                }
                Console.WriteLine("");
                Console.Write("Auth > ");
            }
        }
    }
}
