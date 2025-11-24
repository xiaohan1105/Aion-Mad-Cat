using MathCore.Bounding.Collison;
using MathCore.Geometry3D;
using MathCore.Geometry3D.Bounding;
using System;
using System.Linq;

namespace MathCore.Bounding
{
    /// <summary>
    /// Bounding Box Tree
    /// </summary>
    [Serializable]
    public class BBTree
    {
        #region Variables
        protected BBNode m_root;
        #endregion
        #region Properties
        public BBNode Root => m_root;
        #endregion
        public BBTree()
        {
            m_root = new BBNode();
        }
        public void BuildTree()
        {
            m_root.Split();
        }
        public void SetRootBox(BoundingBox3F bbox)
        {
            m_root.BoundingBox = bbox;
        }
        public virtual BoundingBox3F Insert(int mapObjectId, GeometryMesh geometryMesh, Matrix4F matrix, ushort eventType)
        {
            BoundingBox3F bbox = BoundingBox3F.CreateFromPoints(geometryMesh.Mesh.Vertexes.Select(v => v.Position), matrix);
            if (m_root.Children.Count == 0)
            {
                m_root.BoundingBox = bbox;
            }
            else
            {
                m_root.BoundingBox = BoundingBox3F.CreateMerged(bbox, m_root.BoundingBox);
            }
            m_root.Intentions |= geometryMesh.CollisionFlags;
            m_root.Children.Add(new BBNode(mapObjectId, bbox, geometryMesh, matrix, eventType));
            return bbox;
        }
        public int CollideWith(ICollidable other, ref CollisionResults results, bool singleSide, Func<BBNode, bool> validator = null)
        {
            if (other is Ray3F)
            {
                return CollideWithRay((Ray3F)other, ref results, singleSide, validator);
            }
            else if (other is BoundingBox3F && (Root.Intentions & results.Intentions) != 0)
            {
                m_root.BoundingBox.Intersects((BoundingBox3F)other);
                return 1;
            }
            return 0;
        }
        private int CollideWithRay(Ray3F ray, ref CollisionResults results, bool singleSide, Func<BBNode, bool> validator)
        {
            if ((m_root.Intentions & results.Intentions) != 0 && !m_root.BoundingBox.Inside(ray.Origin) && !m_root.BoundingBox.Intersects(ray)) return 0;
            return m_root.IntersectWhere(ray, ref results, singleSide, validator);
        }
        public void TraverseMesh(Action<BBNode> action)
        {
            TraverseMeshInternal(m_root, action);
        }
        public void TraverseMesh(Func<BBNode, bool> action)
        {
            TraverseMeshInternal(m_root, action);
        }
        private void TraverseMeshInternal(BBNode node, Action<BBNode> action)
        {
            foreach (var child in node.Children)
            {
                if (child.GeometryMesh != null)
                {
                    action(child);
                }
                else
                {
                    TraverseMeshInternal(child, action);
                }
            }
        }
        private void TraverseMeshInternal(BBNode node, Func<BBNode, bool> action)
        {
            foreach (var child in node.Children)
            {
                if (child.GeometryMesh != null)
                {
                    if (!action(child))
                    {
                        return;
                    }
                }
                else
                {
                    TraverseMeshInternal(child, action);
                }
            }
        }
    }
}
