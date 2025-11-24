namespace GameWorldServer.Model.AionObject.VisibleObjects.Static.Door.Enums
{
    public enum DoorState
    {
        Open = 1,
        Close = 1 << 1,
        Closeable = 1 << 2,
        Clickable = 1 << 3
    }
}
