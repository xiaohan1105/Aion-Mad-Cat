namespace GameWorldServer.Model.Skills.Enums
{
    public enum DashState : byte
    {
        None = 0,
        RandomMoveLocation = 1,
        Dash = 2,
        BackDash = 3,
        MoveBehind = 4,
        RobotMoveLocation = 6
    }
}
