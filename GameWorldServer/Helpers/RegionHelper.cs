namespace GameWorldServer.Helpers
{
    public class RegionHelper
    {
        public static readonly int X3dOffset = 1000000;
        public static readonly short Y3dOffset = 1000;
        public static readonly short X2dOffset = 1000;

        static RegionHelper instance = null;
        static readonly object padlock = new object();
        public int RegionSize { get; set; }
        RegionHelper()
        {
            RegionSize = 256;
        }
        public static RegionHelper Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new RegionHelper();
                    }
                    return instance;
                }
            }
        }

        public int Get2DRegionId(int regionSize, float x, float y)
        {
            return (int)x / regionSize * X2dOffset + (int)y / regionSize;
        }
        public int Get2DRegionId(float x, float y)
        {
            return Get2DRegionId(RegionSize, x, y);
        }
        public int GetXFrom2DRegionId(int regionId)
        {
            return regionId / X2dOffset * RegionSize;
        }
        public int GetXTo2DRegionId(int regionId)
        {
            return GetXFrom2DRegionId(regionId) + RegionSize;
        }
        public int GetYFrom2DRegionId(int regionId)
        {
            return regionId % X2dOffset * RegionSize;
        }
        public int GetYTo2DRegionId(int regionId)
        {
            return GetYFrom2DRegionId(regionId) + RegionSize;
        }

        public int GetXFrom3DRegionId(int regionId)
        {
            return regionId / X3dOffset * RegionSize;
        }
        public int GetXTo3DRegionId(int regionId)
        {
            return GetXFrom3DRegionId(regionId) + RegionSize;
        }
        public int GetYFrom3DRegionId(int regionId)
        {
            return regionId % X3dOffset * RegionSize;
        }
        public int GetYTo3DRegionId(int regionId)
        {
            return GetYFrom3DRegionId(regionId) + RegionSize;
        }
        public int GetZFrom3DRegionId(int regionId)
        {
            return regionId % X3dOffset % Y3dOffset * RegionSize;
        }
        public int GetZTo3DRegionId(int regionId)
        {
            return GetZFrom3DRegionId(regionId) + RegionSize;
        }
        public int Get3DRegionId(float x, float y, float z)
        {
            return Get3DRegionId(RegionSize, x, y, z);
        }
        public int Get3DRegionId(int regionSize, float x, float y, float z)
        {
            return (int)x / regionSize * X3dOffset + (int)y / regionSize * Y3dOffset + (int)z / regionSize;
        }
    }
}
