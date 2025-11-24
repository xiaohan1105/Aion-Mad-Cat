namespace GameWorldServer.Model.AionObject.VisibleObjects.Templates
{
    public interface IVisibleObjectTemplate
    {
        public int ModelId { get; }
        public string Name { get; }
        public int NameId { get; }
    }
}
