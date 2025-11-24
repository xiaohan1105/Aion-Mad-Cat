using MathCore.Bounding.Collison;
using MathCore.Geometry3D;
using MathCore.Geometry3D.Bounding;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MathCore.Bounding
{
    [Serializable]
    public class BBNode
    {
        #region Variables
        protected static readonly byte TargetLeafSize = 4;
        protected CollisionIntention m_intention = CollisionIntention.None;
        #endregion
        public int MapObjectId { get; private set; }
        public BoundingBox3F BoundingBox;
        public List<BBNode> Children { get; private set; }
        public GeometryMesh GeometryMesh;
        public Transform3F Transformer { get; private set; }
        public virtual CollisionIntention Intentions { get => m_intention; set => m_intention = value; }
        public ushort EventType = 0;

        public BBNode(int mapObjectId, BoundingBox3F boundingBox, GeometryMesh geometryMesh, Matrix4F matrix, ushort eventType) : this(geometryMesh.CollisionFlags)
        {
            MapObjectId = mapObjectId;
            BoundingBox = boundingBox;
            GeometryMesh = geometryMesh;
            Transformer = new Transform3F(matrix);
            EventType = eventType;
        }
        public BBNode(CollisionIntention intentions = CollisionIntention.None)
        {
            m_intention |= intentions;
            Children = new List<BBNode>();
        }
        public virtual void Split()
        {
            if (Children.Count >= TargetLeafSize)
            {
                var centers = Children.Select(o => new Tuple<BBNode, Vector3F>(o, o.BoundingBox.Center));
                var dimx = BoundingBox.Max.X - BoundingBox.Min.X;
                var dimy = BoundingBox.Max.Y - BoundingBox.Min.Y;
                var dimz = BoundingBox.Max.Z - BoundingBox.Min.Z;
                if (dimx >= dimy && dimx >= dimz)
                    centers = centers.OrderBy(o => o.Item2.X);
                else if (dimy >= dimz)
                    centers = centers.OrderBy(o => o.Item2.Y);
                else
                    centers = centers.OrderBy(o => o.Item2.Z);

                var left = new BBNode();
                var right = new BBNode();
                int i = 0;
                int mid = Children.Count / 2;
                foreach (var n in centers)
                {
                    if (i++ < mid)
                    {
                        left.Children.Add(n.Item1);
                    }
                    else
                    {
                        right.Children.Add(n.Item1);
                    }
                }
                left.UpdateBBox();
                right.UpdateBBox();
                Children.Clear();
                Children.Add(left);
                Children.Add(right);

                left.Split();
                right.Split();
            }
        }
        public virtual int IntersectWhere(Ray3F ray, ref CollisionResults results, bool singleSide, Func<BBNode, bool> validater = null)
        {
            foreach (var child in Children)
            {
                if (!child.BoundingBox.Intersects(ray) && !child.BoundingBox.Inside(ray)) continue;
                if (child.Children.Count > 0)
                {
                    child.IntersectWhere(ray, ref results, singleSide, validater);
                }
                else if ((child.Intentions & results.Intentions) != CollisionIntention.None && (!results.IgnoreEvent || child.EventType == results.EventType) && child.GeometryMesh != null)
                {
                    if (validater?.Invoke(child) ?? false) continue;
                    foreach (var face in child.GeometryMesh.Mesh.Faces)
                    {
                        Vector3F point;
                        var transformed = new Triangle3F(child.Transformer.Transform(child.GeometryMesh.Mesh.Vertexes[face.V0].Position), child.Transformer.Transform(child.GeometryMesh.Mesh.Vertexes[face.V1].Position), child.Transformer.Transform(child.GeometryMesh.Mesh.Vertexes[face.V2].Position));
                        if (IntersectMethods.Intersect(ray, transformed, out point, singleSide) && (ray.Origin - point).Length <= ray.Limit)
                        {
                            results.AddCollison(new CollisionResult(point, (ray.Origin - point).Length, child));
                        }
                    }
                }
            }
            return results.Count;
        }
        protected virtual void UpdateBBox()
        {
            if (Children.Count == 0) return;
            BoundingBox = Children[0].BoundingBox;
            for (int i = 1; i < Children.Count; i++)
            {
                BoundingBox = BoundingBox3F.CreateMerged(BoundingBox, Children[i].BoundingBox);
                Intentions |= Children[i].Intentions;
            }
        }
        public void Validate()
        {
            foreach (var node in Children)
            {
                if (node.BoundingBox.Min.X > node.BoundingBox.Max.X ||
                    node.BoundingBox.Min.Y > node.BoundingBox.Max.Y ||
                    node.BoundingBox.Min.Z > node.BoundingBox.Max.Z)
                    throw new InvalidOperationException();

                if (BoundingBox.Intersects(node.BoundingBox))
                    throw new InvalidOperationException("child bbox not contained!");

                if (node.Children != null)
                    node.Validate();
            }
        }
    }
}