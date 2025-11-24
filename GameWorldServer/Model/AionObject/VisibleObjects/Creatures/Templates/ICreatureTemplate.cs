using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Templates;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Templates
{
    public interface ICreatureTemplate : IVisibleObjectTemplate
    {
        public byte Level { get; }
        public Race Race { get; }
        public string TribeName { get; }
        public BoundRadius BoundRadius { get; }
    }
}
