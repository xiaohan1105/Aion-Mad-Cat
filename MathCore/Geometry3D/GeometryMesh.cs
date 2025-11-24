using MathCore.Bounding.Collison;
using MathCore.Geometry3D.Bounding;
using System;

namespace MathCore.Geometry3D
{
    [Serializable]
    public class GeometryMesh
    {
        public GeometryModel ParentModel { get; private set; }
        public BoundingBox3F BoundingBox { get; private set; }
        public Mesh Mesh { get; private set; }
        public CollisionIntention CollisionFlags { get; set; }

        public GeometryMesh(GeometryModel parent, Mesh mesh, CollisionIntention collisionFlags = CollisionIntention.All)
        {
            ParentModel = parent;
            Mesh = mesh;
            CollisionFlags = collisionFlags;
            BoundingBox = new BoundingBox3F();
        }

        public void UpdateBoundingBox()
        {
            Mesh.UpdateBounding();
            BoundingBox = Mesh.BoundingBox;
        }
    }
}
