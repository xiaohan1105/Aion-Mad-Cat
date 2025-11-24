using Common.Collections;
using MathCore;
using MathCore.Geometry3D.Bounding;
using NavEngineCore.Detour;
using System;
using System.Collections.Generic;
using System.Text;

namespace NavEngineCore.NavMesh
{
    public class NavMeshInputBuilder
    {
        public Vector2I Coord;
        public BoundingBox3F BoundingBox;
        public NativeList<Vector3F> Vertices;
        public NativeList<int> Indices;
        public NativeList<byte> Areas;

        public unsafe NavMeshBuildInput ToBuildInput()
        {
            NavMeshBuildInput input = new NavMeshBuildInput();
            input.TileBounds = new NavMeshTileBounds(Coord, BoundingBox);

            input.Vertices = (Vector3F*)Vertices.GetUnsafePtr();
            input.VerticesLength = Vertices.Length;

            input.Indices = (int*)Indices.GetUnsafePtr();
            input.IndicesLength = Indices.Length;

            input.Areas = (byte*)Areas.GetUnsafePtr();
            input.AreasLength = Areas.Length;

            return input;
        }

        public NavMeshInputBuilder(NavMeshTileBounds tileBounds)
        {
            Coord = tileBounds.Coord;
            BoundingBox = tileBounds.Bounds;
            Vertices = new NativeList<Vector3F>(2);
            Indices = new NativeList<int>(2);
            Areas = new NativeList<byte>(2);
        }

        public void Dispose()
        {
            Vertices.Dispose();
            Indices.Dispose();
            Areas.Dispose();
        }

        public void Append(NavMeshInputBuilder other)
        {
            // Copy vertices
            int vbase = Vertices.Length;
            for (int i = 0; i < other.Vertices.Length; i++)
            {
                Vector3F point = other.Vertices[i];
                Vertices.Add(point);
                BoundingBox = BoundingBox3F.CreateMerged(BoundingBox, point);
            }

            // Copy indices with offset applied
            for (int i = 0; i < other.Indices.Length; i++)
            {
                Indices.Add(other.Indices[i] + vbase);
            }
        }

        public unsafe void Append(Vector3F* vertices, int verticesLength, int* indices, int indicesLength, byte area = DtArea.WALKABLE)
        {
            // Copy vertices
            int vbase = Vertices.Length;
            for (int i = 0; i < verticesLength; i++)
            {
                Vertices.Add(vertices[i]);
                BoundingBox = BoundingBox3F.CreateMerged(BoundingBox, vertices[i]);
            }

            // Copy indices with offset applied
            for (int i = 0; i < indicesLength; i++)
            {
                Indices.Add(indices[i] + vbase);
            }

            int triangleCount = indicesLength / 3;
            for (int i = 0; i < triangleCount; i++)
            {
                Areas.Add(area);
            }
        }

        public void Append(NativeList<Vector3F> vertices, NativeList<int> indices, byte area = DtArea.WALKABLE)
        {
            // Copy vertices
            int vbase = Vertices.Length;
            for (int i = 0; i < vertices.Length; i++)
            {
                Vertices.Add(vertices[i]);
                BoundingBox = BoundingBox3F.CreateMerged(BoundingBox, vertices[i]);
            }

            // Copy indices with offset applied
            for (int i = 0; i < indices.Length; i++)
            {
                Indices.Add(indices[i] + vbase);
            }

            int triangleCount = indices.Length / 3;
            for (int i = 0; i < triangleCount; i++)
            {
                Areas.Add(area);
            }
        }

        public void Append(Vector3F[] vertices, int[] indices, byte area = DtArea.WALKABLE)
        {
            // Copy vertices
            int vbase = Vertices.Length;
            for (int i = 0; i < vertices.Length; i++)
            {
                Vertices.Add(vertices[i]);
                BoundingBox = BoundingBox3F.CreateMerged(BoundingBox, vertices[i]);
            }

            // Copy indices with offset applied
            for (int i = 0; i < indices.Length; i++)
            {
                Indices.Add(indices[i] + vbase);
            }

            int triangleCount = indices.Length / 3;
            for (int i = 0; i < triangleCount; i++)
            {
                Areas.Add(area);
            }
        }

        public void Append(Vector3F[] vertices, int[] indices, byte[] areas)
        {
            // Copy vertices
            int vbase = Vertices.Length;
            for (int i = 0; i < vertices.Length; i++)
            {
                Vertices.Add(vertices[i]);
                BoundingBox = BoundingBox3F.CreateMerged(BoundingBox, vertices[i]);
            }

            // Copy indices with offset applied
            for (int i = 0; i < indices.Length; i++)
            {
                Indices.Add(indices[i] + vbase);
            }

            for (int i = 0; i < areas.Length; i++)
            {
                Areas.Add(areas[i]);
            }
        }


    }
}
