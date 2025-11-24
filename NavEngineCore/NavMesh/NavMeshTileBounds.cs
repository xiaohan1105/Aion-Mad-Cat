using MathCore;
using MathCore.Geometry3D.Bounding;

namespace NavEngineCore.NavMesh
{
    public struct NavMeshTileBounds
    {
        public Vector2I Coord;
        public BoundingBox3F Bounds;

        public NavMeshTileBounds(Vector2I coord, BoundingBox3F bounds)
        {
            Coord = coord;
            Bounds = bounds;
        }
    }
}
