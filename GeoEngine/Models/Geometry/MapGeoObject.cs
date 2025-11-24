using MathCore;
using System;
using System.Runtime.InteropServices;

namespace GeoEngineCore.Models.Geometry
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public class MapGeoObject
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public Matrix4F Matrix { get; private set; }
        public ushort EventType { get; private set; }

        public MapGeoObject(int id, string name, Matrix4F matrix, ushort eventType)
        {
            Id = id;
            Name = name;
            Matrix = matrix;
            EventType = eventType;
        }

        public override string ToString()
        {
            return $"{Id} {Name} EventMask: {EventType}";
        }
    }
}
