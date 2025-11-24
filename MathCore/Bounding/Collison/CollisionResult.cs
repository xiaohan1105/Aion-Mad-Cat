using MathCore.Geometry3D;
using System;
using System.Diagnostics.CodeAnalysis;

namespace MathCore.Bounding.Collison
{
    public class CollisionResult : IComparable<CollisionResult>
    {
        public Vector3F ContactPoint { get; private set; }
        public Vector3F ContactNormalPoint { get; set; }
        public float Distance { get; private set; }
        public BBNode Node { get; private set; }
        public GeometryMesh GeometryMesh => Node?.GeometryMesh;
        public CollisionResult()
        {
        }
        public CollisionResult(Vector3F contactPoint, float distance) : this(contactPoint, distance, null)
        {

        }
        public CollisionResult(Vector3F contactPoint, float distance, BBNode node)
        {
            ContactPoint = contactPoint;
            Distance = distance;
            Node = node;
        }

        public int CompareTo([AllowNull] CollisionResult other)
        {
            return Distance.CompareTo(other.Distance);
        }
    }
}