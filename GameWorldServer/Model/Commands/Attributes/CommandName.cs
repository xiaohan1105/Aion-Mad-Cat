using GameWorldServer.Model.Commands.Enums;
using System;

namespace GameWorldServer.Model.Commands.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public class CommandName : Attribute
    {
        public string[] Name { get; private set; }
        public CommandType Type { get; private set; }

        public CommandName(CommandType type, params string[] name)
        {
            Type = type;
            Name = name;
        }
    }
}
