using System;

namespace GameWorldServer.Model.Ai.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public class AiName : Attribute
    {
        public string Name { get; private set; }

        public AiName(string name = null)
        {
            Name = name;
        }
    }
}
