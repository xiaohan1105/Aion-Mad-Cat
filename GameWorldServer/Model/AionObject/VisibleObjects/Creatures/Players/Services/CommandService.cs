using GameWorldServer.Model.Commands.Attributes;
using System;
using System.Linq;
using System.Reflection;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players.Services
{
    public sealed class CommandService
    {
        static string RunCommandName = "RunCommand";
        public static bool HandleChatCommand(PlayerObject player, string message, bool adminPanel = false)
        {
            if (adminPanel || message.StartsWith("//"))
            {
                string name;
                var targetType = GetCommand(adminPanel ? message : message.Substring(2), out name);
                if (targetType != null && targetType != default)
                {
                    targetType.InvokeMember(RunCommandName, BindingFlags.Static | BindingFlags.Public | BindingFlags.InvokeMethod, null, null, new object[] { player, message.Contains(" ") ? message.Substring(name.Length + 1 + (adminPanel ? 0 : 2)).Split(" ") : new string[0] });
                    return true;
                }
            }
            return false;
        }
        static Type GetCommand(string text, out string name)
        {
            name = null;
            string command = text.Split(" ")[0].ToLower().Replace("_", "");
            var targetType = (from type in Assembly.GetExecutingAssembly().GetTypes()
                              where !type.IsAbstract
                              where type.IsClass
                              where type.IsSealed
                              where !type.IsGenericType
                              where type.GetCustomAttribute<CommandName>()?.Name.Contains(command) ?? false
                              where type.GetMethod(RunCommandName) != null
                              select type).FirstOrDefault();
            if (targetType != null && targetType != default)
            {
                name = command;
                return targetType;
            }
            return null;
        }
    }
}
