using MathCore.Geometry3D;

namespace GeoEngineCore.Models.Geometry
{
    public class DummyTerrain : Terrain
    {
        public DummyTerrain() : base(0, null)
        {
        }

        public override float TerraionCollision(float x, float y, Ray3F ray, out Triangle3F triangle)
        {
            triangle = default;
            return 0f;
        }
    }
}
