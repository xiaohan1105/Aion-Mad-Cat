using System;
using System.Collections.Generic;

namespace MathCore.Geometry3D
{
    [Serializable]
    public class GeometryModel
    {
        public string Name;
        public GeometryMesh[] GeometryMeshs;
        public Vector3F Center { get; private set; }

        public GeometryModel(string name)
        {
            Name = name;
        }

        public void AddMeshs(GeometryMesh[] geoMeshs)
        {
            GeometryMeshs = geoMeshs;
        }
        public unsafe void UpdateBoundingBox()
        {
            foreach (var mesh in GeometryMeshs)
            {
                mesh.UpdateBoundingBox();
            }
        }
    }
}
