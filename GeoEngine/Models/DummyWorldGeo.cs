using GeoEngineCore.Models.Geometry;
using MathCore.Bounding;
using MathCore.Bounding.Collison;
using System;

namespace GeoEngineCore.Models
{
    public class DummyWorldGeo : WorldGeo
    {
        public DummyWorldGeo() : base(null)
        {
            Terrain = new DummyTerrain();
        }

        public override int CollideWith(ICollidable other, ref CollisionResults results,  bool singleSide = true, Func<BBNode, bool> validation = null)
        {
            return 0;
        }

        public override CollisionResults Collisions(float x1, float y1, float z1, float x2, float y2, float z2, float limit, bool changeDirection, bool fly, uint instanceId, params CollisionIntention[] collisions)
        {
            return new CollisionResults(collisions);
        }

        public override float GetZ(float x, float y, float z = -1, float surfaceZ = -1, uint instanceId = 1)
        {
            return z;
        }

        public override WorldGeo LoadGeoMap(string filePath)
        {
            return this;
        }
    }
}
