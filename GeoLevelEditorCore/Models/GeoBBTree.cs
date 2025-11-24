using MathCore;
using MathCore.Bounding;
using MathCore.Bounding.Collison;
using MathCore.Geometry3D;
using MathCore.Geometry3D.Bounding;
using System;
using System.Linq;

namespace GeoLevelEditorCore.Models
{
    public class GeoBBTree : BBTree
    {
        public int IdGen { get; private set; } = 0;
        public GeoBBNode RootNode => (GeoBBNode)m_root;

        public GeoBBTree()
        {
            m_root = new GeoBBNode();
        }
        public override BoundingBox3F Insert(int mapObjectId, GeometryMesh geometryMesh, Matrix4F matrix, ushort eventType)
        {
            BoundingBox3F bbox = BoundingBox3F.CreateFromPoints(geometryMesh.Mesh.Vertexes.Select(v => v.Position), matrix);
            if (RootNode.GeoChildren.Count == 0)
            {
                m_root.BoundingBox = bbox;
            }
            else
            {
                m_root.BoundingBox = BoundingBox3F.CreateMerged(bbox, m_root.BoundingBox);
            }
            m_root.Intentions |= geometryMesh.CollisionFlags;
            RootNode.GeoChildren.Add(new GeoBBNode(++IdGen, mapObjectId, bbox, geometryMesh, matrix, eventType));
            return bbox;
        }
        public void TraverseMesh(Action<GeoBBNode> action)
        {
            TraverseMeshInternal(RootNode, action);
        }
        public void TraverseMesh(Func<GeoBBNode, bool> action)
        {
            TraverseMeshInternal(RootNode, action);
        }
        private void TraverseMeshInternal(GeoBBNode node, Action<GeoBBNode> action)
        {
            foreach (var child in node.GeoChildren)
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
        private void TraverseMeshInternal(GeoBBNode node, Func<GeoBBNode, bool> action)
        {
            foreach (var child in node.GeoChildren)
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
