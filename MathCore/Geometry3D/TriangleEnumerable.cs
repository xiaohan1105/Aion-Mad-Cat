using MathCore.Geometry3D.Bounding;
using System.Collections.Generic;

namespace MathCore.Geometry3D
{
    /// <summary>
    /// A static class that generates an <see cref="IEnumerable{T}"/> of <see cref="Triangle3F"/> using iterator blocks.
    /// </summary>
    public static class TriangleEnumerable
	{
		public static Vector3F GetTriNormal(this Triangle3F triangle)
        {
			Vector3F e0 = triangle.Point1 - triangle.Point0;
			Vector3F e1 = triangle.Point2 - triangle.Point0;
			Vector3F norm = Vector3F.CrossProduct(e0, e1);
			norm.Normalize();
			return norm;
		}
		/// <summary>
		/// Iterates over an array of <see cref="Triangle3F"/> with a specified offset and length.
		/// </summary>
		/// <param name="triangles">An array of triangles.</param>
		/// <param name="triOffset">The index of the first triangle to be enumerated.</param>
		/// <param name="triCount">The number of triangles to enumerate.</param>
		/// <returns>An enumerable collection of triangles.</returns>
		public static IEnumerable<Triangle3F> FromTriangle(Triangle3F[] triangles, int triOffset, int triCount)
		{
			for (int i = 0; i < triCount; i++)
				yield return triangles[triOffset + i];
		}

		/// <summary>
		/// Iterates over an array of <see cref="Vector3F"/> with a specified offset, stride, and length.
		/// </summary>
		/// <param name="vertices">An array of vertices.</param>
		/// <param name="vertOffset">The index of the first vertex to be enumerated.</param>
		/// <param name="vertStride">The distance between the start of two triangles. A value of 0 means the data is tightly packed.</param>
		/// <param name="triCount">The number of triangles to enumerate.</param>
		/// <returns>An enumerable collection of triangles.</returns>
		public static IEnumerable<Triangle3F> FromVector3(Vector3F[] vertices, int vertOffset, int vertStride, int triCount)
		{
			Triangle3F tri;

			if (vertStride == 0)
				vertStride = 3;

			for (int i = 0; i < triCount; i++)
			{
				tri.Point0 = vertices[i * vertStride + vertOffset];
				tri.Point1 = vertices[i * vertStride + vertOffset + 1];
				tri.Point2 = vertices[i * vertStride + vertOffset + 2];

				yield return tri;
			}
		}

		/// <summary>
		/// Iterates over an array of <see cref="float"/> with a specified offset, stride, and length.
		/// </summary>
		/// <param name="vertices">An array of vertices.</param>
		/// <param name="floatOffset">The index of the first float to be enumerated.</param>
		/// <param name="floatStride">The distance between the start of two vertices. A value of 0 means the data is tightly packed.</param>
		/// <param name="triCount">The number of triangles to enumerate.</param>
		/// <returns>An enumerable collection of triangles.</returns>
		public static IEnumerable<Triangle3F> FromFloat(float[] vertices, int floatOffset, int floatStride, int triCount)
		{
			Triangle3F tri;

			if (floatStride == 0)
				floatStride = 3;

			for (int i = 0; i < triCount; i++)
			{
				int indA = i * (floatStride * 3) + floatOffset;
				int indB = indA + floatStride;
				int indC = indB + floatStride;

				tri.Point0.X = vertices[indA];
				tri.Point0.Y = vertices[indA + 1];
				tri.Point0.Z = vertices[indA + 2];

				tri.Point1.X = vertices[indB];
				tri.Point1.Y = vertices[indB + 1];
				tri.Point1.Z = vertices[indB + 2];

				tri.Point2.X = vertices[indC];
				tri.Point2.Y = vertices[indC + 1];
				tri.Point2.Z = vertices[indC + 2];

				yield return tri;
			}
		}

		/// <summary>
		/// Iterates over an array of <see cref="Vector3F"/> indexed by an array of <see cref="int"/> with a specified offset, stride, and length.
		/// </summary>
		/// <param name="vertices">An array of vertices.</param>
		/// <param name="indices">An array of indices.</param>
		/// <param name="vertOffset">The index of the first vertex to be enumerated.</param>
		/// <param name="vertStride">The distance between the start of two triangles. A value of 0 means the data is tightly packed.</param>
		/// <param name="indexOffset">The index of the first index to be enumerated.</param>
		/// <param name="triCount">The number of triangles to enumerate.</param>
		/// <returns>An enumerable collection of triangles.</returns>
		public static IEnumerable<Triangle3F> FromIndexedVector3(Vector3F[] vertices, int[] indices, int vertOffset, int vertStride, int indexOffset, int triCount)
		{
			Triangle3F tri;

			for (int i = 0; i < triCount; i++)
			{
				int indA = vertOffset + indices[i * 3 + indexOffset] * vertStride;
				int indB = vertOffset + indices[i * 3 + indexOffset + 1] * vertStride;
				int indC = vertOffset + indices[i * 3 + indexOffset + 2] * vertStride;

				tri.Point0 = vertices[indA];
				tri.Point1 = vertices[indB];
				tri.Point2 = vertices[indC];

				yield return tri;
			}
		}

		/// <summary>
		/// Iterates over an array of <see cref="float"/> indexed by an array of <see cref="int"/> with a specified offset, stride, and length.
		/// </summary>
		/// <param name="vertices">An array of vertices.</param>
		/// <param name="indices">An array of indices.</param>
		/// <param name="floatOffset">The index of the first float to be enumerated.</param>
		/// <param name="floatStride">The distance between the start of two vertices. A value of 0 means the data is tightly packed.</param>
		/// <param name="indexOffset">The index of the first index to be enumerated.</param>
		/// <param name="triCount">The number of triangles to enumerate.</param>
		/// <returns>An enumerable collection of triangles.</returns>
		public static IEnumerable<Triangle3F> FromIndexedFloat(float[] vertices, int[] indices, int floatOffset, int floatStride, int indexOffset, int triCount)
		{
			Triangle3F tri;

			for (int i = 0; i < triCount; i++)
			{
				int indA = floatOffset + indices[i * 3 + indexOffset] * floatStride;
				int indB = floatOffset + indices[i * 3 + indexOffset + 1] * floatStride;
				int indC = floatOffset + indices[i * 3 + indexOffset + 2] * floatStride;

				tri.Point0.X = vertices[indA];
				tri.Point0.Y = vertices[indA + 1];
				tri.Point0.Z = vertices[indA + 2];

				tri.Point1.X = vertices[indB];
				tri.Point1.Y = vertices[indB + 1];
				tri.Point1.Z = vertices[indB + 2];

				tri.Point2.X = vertices[indC];
				tri.Point2.Y = vertices[indC + 1];
				tri.Point2.Z = vertices[indC + 2];

				yield return tri;
			}
		}

		/// <summary>
		/// Generates a bounding box for a collection of triangles.
		/// </summary>
		/// <param name="tris">The triangles to create a bounding box from.</param>
		/// <returns>A bounding box containing every triangle.</returns>
		public static BoundingBox3F GetBoundingBox(this IEnumerable<Triangle3F> tris)
		{
			return GetBoundingBox(tris, float.Epsilon * 2f);
		}

		/// <summary>
		/// Generates a bounding box for a collection of triangles.
		/// </summary>
		/// <param name="tris">The triangles to create a bounding box from.</param>
		/// <param name="padding">Padding to the bounding box</param>
		/// <returns>A bounding box containing every triangle.</returns>
		public static BoundingBox3F GetBoundingBox(this IEnumerable<Triangle3F> tris, float padding)
		{
			BoundingBox3F bounds = new BoundingBox3F();
			Vector3F va, vb, vc;
			foreach (Triangle3F tri in tris)
			{
				va = tri.Point0;
				vb = tri.Point1;
				vc = tri.Point2;
				ApplyVertexToBounds(ref va, ref bounds);
				ApplyVertexToBounds(ref vb, ref bounds);
				ApplyVertexToBounds(ref vc, ref bounds);
			}

			//pad the bounding box a bit to make sure outer triangles are fully contained.
			ApplyPaddingToBounds(padding, ref bounds);

			return bounds;
		}

		/// <summary>
		/// Generates a bounding box for a collection of vectors.
		/// </summary>
		/// <param name="vecs">The vectors to create a bounding box from.</param>
		/// <returns>A bounding box containing every vector.</returns>
		public static BoundingBox3F GetBoundingBox(this IEnumerable<Vector3F> vecs)
		{
			BoundingBox3F bounds = new BoundingBox3F();
			Vector3F v;
			foreach (Vector3F vec in vecs)
			{
				v = vec;
				ApplyVertexToBounds(ref v, ref bounds);
			}

			ApplyPaddingToBounds(1.0f, ref bounds);

			return bounds;
		}

		/// <summary>
		/// Adjusts a bounding box to include a vertex.
		/// </summary>
		/// <param name="v">The vertex to include.</param>
		/// <param name="b">The bounding box to adjust.</param>
		private static void ApplyVertexToBounds(ref Vector3F v, ref BoundingBox3F b)
		{
			if (v.X < b.Min.X)
				b.Min.X = v.X;
			if (v.Y < b.Min.Y)
				b.Min.Y = v.Y;
			if (v.Z < b.Min.Z)
				b.Min.Z = v.Z;
			if (v.X > b.Max.X)
				b.Max.X = v.X;
			if (v.Y > b.Max.Y)
				b.Max.Y = v.Y;
			if (v.Z > b.Max.Z)
				b.Max.Z = v.Z;
		}

		/// <summary>
		/// Applies a padding to the bounding box.
		/// </summary>
		/// <param name="pad">The amount to pad the bounding box on all sides.</param>
		/// <param name="b">The bounding box to pad.</param>
		private static void ApplyPaddingToBounds(float pad, ref BoundingBox3F b)
		{
			b.Min.X -= pad;
			b.Min.Y -= pad;
			b.Min.Z -= pad;
			b.Max.X += pad;
			b.Max.Y += pad;
			b.Max.Z += pad;
		}
	}
}
