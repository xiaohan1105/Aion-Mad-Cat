using GameWorldServer.World.Level;
using MathCore;

namespace GameWorldServer.Model.World
{
    public class WorldPosition
    {
        #region Variables
        protected LevelInstance m_levelInstance;
        protected LevelRegion m_levelRegion;
        protected Vector3F m_position;
        protected byte m_heading;
        protected bool m_spawned;
        #endregion
        public int WorldId => m_levelInstance?.WorldMapParent.WorldId ?? 0;
        public Vector3F Position { get => m_position; set => m_position = value; }
        public byte Heading { get => m_heading; set => m_heading = value; }
        public bool Spawned { get => m_spawned; set => m_spawned = value; }
        public float X { get => m_position.X; set => m_position.X = value; }
        public float Y { get => m_position.Y; set => m_position.Y = value; }
        public float Z { get => m_position.Z; set => m_position.Z = value; }
        public uint InstanceId => m_levelInstance?.Id ?? 0;
        public bool IsInstance => m_levelInstance?.WorldMapParent.WorldIdTemplate.IsInstance ?? false;
        public LevelRegion LevelRegion => m_levelRegion;
        public LevelInstance LevelInstance => m_levelInstance;

        public WorldPosition(LevelInstance levelInstance, Vector3F position, byte heading)
        {
            m_levelInstance = levelInstance;
            UpdatePosition(position, heading);
        }
        public void UpdatePosition(Vector3F position, byte heading)
        {
            m_position = position;
            m_heading = heading;
            UpdateLevelRegion();
        }
        public void UpdateLevelRegion()
        {
            m_levelRegion = m_levelInstance?.GetRegion(m_position) ?? null;
        }

        //public IEnumerable<LevelRegion> PossibleNeighbornLevelRegions()
        //{
        //    List<LevelRegion> regions = new List<LevelRegion>();
        //    regions.Add(LevelRegion);
        //    int neighbornRegionId;
        //    bool leftX, rightX, topY, bottomY, aboveZ, belowZ;
        //    switch (LevelRegion.LevelType)
        //    {
        //        case LevelType.Dimension2:
        //            leftX = X - RegionHelper.Instance.GetXFrom2DRegionId(LevelRegion.RegionId) < VisibleObject.VisibilityDistance;
        //            rightX = RegionHelper.Instance.GetXTo2DRegionId(LevelRegion.RegionId) - X < VisibleObject.VisibilityDistance;
        //            bottomY = Y - RegionHelper.Instance.GetYFrom2DRegionId(LevelRegion.RegionId) < VisibleObject.VisibilityDistance;
        //            topY = RegionHelper.Instance.GetYTo2DRegionId(LevelRegion.RegionId) - Y < VisibleObject.VisibilityDistance;

        //            if (leftX || rightX)
        //            {
        //                neighbornRegionId = LevelRegion.RegionId + (leftX ? -RegionHelper.X2dOffset : RegionHelper.X2dOffset);
        //                if (LevelRegion.ContainsNeighbour(neighbornRegionId))
        //                {
        //                    regions.Add(LevelRegion.GetNeighbourRegion(neighbornRegionId));
        //                }
        //                if (topY || bottomY)
        //                {
        //                    neighbornRegionId += topY ? 1 : -1;
        //                    if (LevelRegion.ContainsNeighbour(neighbornRegionId))
        //                    {
        //                        regions.Add(LevelRegion.GetNeighbourRegion(neighbornRegionId));
        //                    }
        //                }
        //            }
        //            if (topY || bottomY)
        //            {
        //                neighbornRegionId = LevelRegion.RegionId + (topY ? 1 : -1);
        //                if (LevelRegion.ContainsNeighbour(neighbornRegionId))
        //                {
        //                    regions.Add(LevelRegion.GetNeighbourRegion(neighbornRegionId));
        //                }
        //            }
        //            break;
        //        case LevelType.Dimension3:
        //            leftX = X - RegionHelper.Instance.GetXFrom3DRegionId(LevelRegion.RegionId) < VisibleObject.VisibilityDistance;
        //            rightX = RegionHelper.Instance.GetXTo3DRegionId(LevelRegion.RegionId) - X < VisibleObject.VisibilityDistance;
        //            bottomY = Y - RegionHelper.Instance.GetYFrom3DRegionId(LevelRegion.RegionId) < VisibleObject.VisibilityDistance;
        //            topY = RegionHelper.Instance.GetYTo3DRegionId(LevelRegion.RegionId) - Y < VisibleObject.VisibilityDistance;
        //            belowZ = Z - RegionHelper.Instance.GetZFrom3DRegionId(LevelRegion.RegionId) < VisibleObject.MaxZvisibleDistance;
        //            aboveZ = RegionHelper.Instance.GetZTo3DRegionId(LevelRegion.RegionId) - Z < VisibleObject.MaxZvisibleDistance;

        //            if (leftX || rightX)
        //            {
        //                neighbornRegionId = LevelRegion.RegionId + (leftX ? -RegionHelper.X3dOffset : RegionHelper.X3dOffset);
        //                if (LevelRegion.ContainsNeighbour(neighbornRegionId))
        //                {
        //                    regions.Add(LevelRegion.GetNeighbourRegion(neighbornRegionId));
        //                }
        //                if (topY || bottomY)
        //                {
        //                    neighbornRegionId += topY ? RegionHelper.Y3dOffset : -RegionHelper.Y3dOffset;
        //                    if (LevelRegion.ContainsNeighbour(neighbornRegionId))
        //                    {
        //                        regions.Add(LevelRegion.GetNeighbourRegion(neighbornRegionId));
        //                    }
        //                    if (belowZ || aboveZ)
        //                    {
        //                        neighbornRegionId += belowZ ? -1 : 1;
        //                        if (LevelRegion.ContainsNeighbour(neighbornRegionId))
        //                        {
        //                            regions.Add(LevelRegion.GetNeighbourRegion(neighbornRegionId));
        //                        }
        //                    }
        //                }
        //                else if (belowZ || aboveZ)
        //                {
        //                    neighbornRegionId += belowZ ? -1 : 0;
        //                    if (LevelRegion.ContainsNeighbour(neighbornRegionId))
        //                    {
        //                        regions.Add(LevelRegion.GetNeighbourRegion(neighbornRegionId));
        //                    }
        //                }
        //            }
        //            if (topY || bottomY)
        //            {
        //                neighbornRegionId = LevelRegion.RegionId + (topY ? RegionHelper.Y3dOffset : -RegionHelper.Y3dOffset);
        //                if (LevelRegion.ContainsNeighbour(neighbornRegionId))
        //                {
        //                    regions.Add(LevelRegion.GetNeighbourRegion(neighbornRegionId));
        //                }
        //                if (belowZ || aboveZ)
        //                {
        //                    neighbornRegionId += belowZ ? -1 : 0;
        //                    if (LevelRegion.ContainsNeighbour(neighbornRegionId))
        //                    {
        //                        regions.Add(LevelRegion.GetNeighbourRegion(neighbornRegionId));
        //                    }
        //                }
        //            }
        //            if (belowZ || aboveZ)
        //            {
        //                neighbornRegionId = LevelRegion.RegionId + (belowZ ? -1 : 0);
        //                if (LevelRegion.ContainsNeighbour(neighbornRegionId))
        //                {
        //                    regions.Add(LevelRegion.GetNeighbourRegion(neighbornRegionId));
        //                }
        //            }
        //            break;
        //    }
        //    return regions;
        //}

        public override string ToString()
        {
            return $"{WorldId} {X} {Y} {Z} {Heading}> Spawned: {Spawned} RegionId: {LevelRegion.RegionId}";
        }
    }
}
