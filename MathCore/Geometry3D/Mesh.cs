using MathCore.Geometry3D.Bounding;
using System;
using System.Collections.Generic;
using System.Linq;

namespace MathCore.Geometry3D
{
    [Serializable]
    public class Mesh
    {
        public IEnumerable<Vector3F> Points => Vertexes.Select(v => v.Position);
        public IEnumerable<Vector3F> Normals => Vertexes.Select(v => v.Normal);
        public Vertex[] Vertexes;
        public Face[] Faces;
        public BoundingBox3F BoundingBox;

        public Mesh()
        {
        }

        public Mesh(Vertex[] vertexes, Face[] faces)
        {
            Vertexes = vertexes;
            Faces = faces;
        }

        public void UpdateBounding()
        {
            BoundingBox = BoundingBox3F.CreateFromPoints(Vertexes.Select(v => v.Position));
        }
    }
}
