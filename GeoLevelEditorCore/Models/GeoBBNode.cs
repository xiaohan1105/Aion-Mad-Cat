using GeoLevelEditorCore.Models.Enums;
using MathCore;
using MathCore.Bounding;
using MathCore.Bounding.Collison;
using MathCore.Geometry3D;
using MathCore.Geometry3D.Bounding;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GeoLevelEditorCore.Models
{
    public class GeoBBNode : BBNode
    {
        public int Id { get; private set; }
        public List<GeoBBNode> GeoChildren;
        public NodeAction NodeAction = NodeAction.None;
        public bool HasModifyColl = false;
        public override CollisionIntention Intentions
        {
            set
            {
                base.Intentions = value;
                HasModifyColl = true;
            }
        }
        public bool IsPhysical
        {
            get => (Intentions & CollisionIntention.Physical) == CollisionIntention.Physical;
            set
            {
                if (value)
                    Intentions |= CollisionIntention.Physical;
                else
                    Intentions ^= CollisionIntention.Physical;
                HasModifyColl = true;
            }
        }
        public bool IsMaterial
        {
            get => (Intentions & CollisionIntention.Material) == CollisionIntention.Material;
            set
            {
                if (value)
                    Intentions |= CollisionIntention.Material;
                else
                    Intentions ^= CollisionIntention.Material;
                HasModifyColl = true;
            }
        }
        public bool IsSkill
        {
            get => (Intentions & CollisionIntention.Skill) == CollisionIntention.Skill;
            set
            {
                if (value)
                    Intentions |= CollisionIntention.Skill;
                else
                    Intentions ^= CollisionIntention.Skill;
                HasModifyColl = true;
            }
        }
        public bool IsWalkable
        {
            get => (Intentions & CollisionIntention.Walk) == CollisionIntention.Walk;
            set
            {
                if (value)
                    Intentions |= CollisionIntention.Walk;
                else
                    Intentions ^= CollisionIntention.Walk;
                HasModifyColl = true;
            }
        }
        public bool IsDoor
        {
            get => (Intentions & CollisionIntention.Door) == CollisionIntention.Door;
            set
            {
                if (value)
                    Intentions |= CollisionIntention.Door;
                else
                    Intentions ^= CollisionIntention.Door;
                HasModifyColl = true;
            }
        }
        public bool IsEvent
        {
            get => (Intentions & CollisionIntention.Event) == CollisionIntention.Event;
            set
            {
                if (value)
                    Intentions |= CollisionIntention.Event;
                else
                    Intentions ^= CollisionIntention.Event;
                HasModifyColl = true;
            }
        }
        public bool IsMoveable
        {
            get => (Intentions & CollisionIntention.Movable) == CollisionIntention.Movable;
            set
            {
                if (value)
                    Intentions |= CollisionIntention.Movable;
                else
                    Intentions ^= CollisionIntention.Movable;
                HasModifyColl = true;
            }
        }
        public GeoBBNode(CollisionIntention intentions = CollisionIntention.None) : base(intentions)
        {
            GeoChildren = new List<GeoBBNode>();
        }
        public GeoBBNode(int id, int mapObjectId, BoundingBox3F boundingBox, GeometryMesh geometryMesh, Matrix4F matrix, ushort eventType) : base(mapObjectId, boundingBox, geometryMesh, matrix, eventType)
        {
            Id = id;
            GeoChildren = new List<GeoBBNode>();
        }
        public override void Split()
        {
            if (GeoChildren.Count >= TargetLeafSize)
            {
                var centers = GeoChildren.Select(o => new Tuple<GeoBBNode, Vector3F>(o, o.BoundingBox.Center));
                var dimx = BoundingBox.Max.X - BoundingBox.Min.X;
                var dimy = BoundingBox.Max.Y - BoundingBox.Min.Y;
                var dimz = BoundingBox.Max.Z - BoundingBox.Min.Z;
                if (dimx >= dimy && dimx >= dimz)
                    centers = centers.OrderBy(o => o.Item2.X);
                else if (dimy >= dimz)
                    centers = centers.OrderBy(o => o.Item2.Y);
                else
                    centers = centers.OrderBy(o => o.Item2.Z);

                var left = new GeoBBNode();
                var right = new GeoBBNode();
                int i = 0;
                int mid = GeoChildren.Count / 2;
                foreach (var n in centers)
                {
                    if (i++ < mid)
                    {
                        left.GeoChildren.Add(n.Item1);
                    }
                    else
                    {
                        right.GeoChildren.Add(n.Item1);
                    }
                }
                left.UpdateBBox();
                right.UpdateBBox();
                GeoChildren.Clear();
                GeoChildren.Add(left);
                GeoChildren.Add(right);

                left.Split();
                right.Split();
            }
        }
        protected override void UpdateBBox()
        {
            if (GeoChildren.Count == 0) return;
            BoundingBox = GeoChildren[0].BoundingBox;
            for (int i = 1; i < GeoChildren.Count; i++)
            {
                BoundingBox = BoundingBox3F.CreateMerged(BoundingBox, GeoChildren[i].BoundingBox);
                Intentions |= GeoChildren[i].Intentions;
            }
        }
        public override int IntersectWhere(Ray3F ray, ref CollisionResults results, bool singleSide, Func<BBNode, bool> validater = null)
        {
            foreach (var child in GeoChildren)
            {
                if (child.BoundingBox.Intersects(ray) || child.BoundingBox.Inside(ray))
                {
                    if (child.GeoChildren.Count > 0)
                    {
                        child.IntersectWhere(ray, ref results, singleSide, validater);
                    }
                    else if ((child.Intentions & results.Intentions) != CollisionIntention.None && (!results.IgnoreEvent || child.EventType == results.EventType) && child.GeometryMesh != null)
                    {
                        if (results.IgnoreDeleted && (child.NodeAction.HasFlag(NodeAction.NodeDelete) || child.NodeAction.HasFlag(NodeAction.MeshDelete))) continue;
                        if (validater?.Invoke(child) ?? false) continue;
                        foreach (var face in child.GeometryMesh.Mesh.Faces)
                        {
                            Vector3F point;
                            var raw = new Triangle3F(child.GeometryMesh.Mesh.Vertexes[face.V0].Position, child.GeometryMesh.Mesh.Vertexes[face.V1].Position, child.GeometryMesh.Mesh.Vertexes[face.V2].Position);
                            var transformed = new Triangle3F(child.Transformer.Transform(child.GeometryMesh.Mesh.Vertexes[face.V0].Position), child.Transformer.Transform(child.GeometryMesh.Mesh.Vertexes[face.V1].Position), child.Transformer.Transform(child.GeometryMesh.Mesh.Vertexes[face.V2].Position));
                            if (IntersectMethods.Intersect(ray, transformed, out point))
                            {
                                results.AddCollison(new EditorCollisionResult(point, (ray.Origin - point).Length, child));
                            }
                        }
                    }
                }
            }
            return results.Count;
        }
        public override string ToString()
        {
            return $"ObjId: {MapObjectId} Id: {Id} Action: {NodeAction}";
        }
    }
}
