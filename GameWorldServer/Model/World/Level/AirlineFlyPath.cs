namespace GameWorldServer.Model.World.Level
{
    public class AirlineFlyPath
    {
        #region Variables
        protected int m_flightPathGroupId;
        protected int m_distance;
        #endregion
        #region Properties
        public int FlightPathGroupId => m_flightPathGroupId;
        public int Distance { get => m_distance; set => m_distance = value; }
        #endregion
        public AirlineFlyPath(int flightPathGroupId)
        {
            m_flightPathGroupId = flightPathGroupId * 1000 + 1;
        }
    }
}
