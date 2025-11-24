using MathCore;
using System;

namespace Common.Helpers
{
    /// <summary>
	/// A class where all the small, miscellaneous math functions are stored.
	/// </summary>
    public static class MathHelper
    {
		/// <summary>
		/// Clamps an integer value to be within a specified range.
		/// </summary>
		/// <param name="val">The value to clamp.</param>
		/// <param name="min">The inclusive minimum of the range.</param>
		/// <param name="max">The inclusive maximum of the range.</param>
		/// <returns>The clamped value.</returns>
		public static int Clamp(int val, int min, int max)
		{
			return val < min ? min : (val > max ? max : val);
		}

		/// <summary>
		/// Clamps an integer value to be within a specified range.
		/// </summary>
		/// <param name="val">The value to clamp.</param>
		/// <param name="min">The inclusive minimum of the range.</param>
		/// <param name="max">The inclusive maximum of the range.</param>
		public static void Clamp(ref int val, int min, int max)
		{
			val = val < min ? min : (val > max ? max : val);
		}

		/// <summary>
		/// Clamps an integer value to be within a specified range.
		/// </summary>
		/// <param name="val">The value to clamp.</param>
		/// <param name="min">The inclusive minimum of the range.</param>
		/// <param name="max">The inclusive maximum of the range.</param>
		/// <returns>The clamped value.</returns>
		public static uint Clamp(uint val, uint min, uint max)
		{
			return val < min ? min : (val > max ? max : val);
		}

		/// <summary>
		/// Clamps an integer value to be within a specified range.
		/// </summary>
		/// <param name="val">The value to clamp.</param>
		/// <param name="min">The inclusive minimum of the range.</param>
		/// <param name="max">The inclusive maximum of the range.</param>
		public static void Clamp(ref uint val, uint min, uint max)
		{
			val = val < min ? min : (val > max ? max : val);
		}

		/// <summary>
		/// Clamps an integer value to be within a specified range.
		/// </summary>
		/// <param name="val">The value to clamp.</param>
		/// <param name="min">The inclusive minimum of the range.</param>
		/// <param name="max">The inclusive maximum of the range.</param>
		/// <returns>The clamped value.</returns>
		public static float Clamp(float val, float min, float max)
		{
			return val < min ? min : (val > max ? max : val);
		}

		/// <summary>
		/// Clamps an integer value to be within a specified range.
		/// </summary>
		/// <param name="val">The value to clamp.</param>
		/// <param name="min">The inclusive minimum of the range.</param>
		/// <param name="max">The inclusive maximum of the range.</param>
		public static void Clamp(ref float val, float min, float max)
		{
			val = val < min ? min : (val > max ? max : val);
		}

		/// <summary>
		/// Normalizes a value in a specified range to be between 0 and 1.
		/// </summary>
		/// <param name="t">The value</param>
		/// <param name="t0">The lower bound of the range.</param>
		/// <param name="t1">The upper bound of the range.</param>
		/// <returns>A normalized value.</returns>
		public static float Normalize(float t, float t0, float t1)
		{
			return Clamp((t - t0) / (t1 - t0), 0.0f, 1.0f);
		}

		/// <summary>
		/// Calculates the next highest power of two.
		/// </summary>
		/// <remarks>
		/// This is a minimal method meant to be fast. There is a known edge case where an input of 0 will output 0
		/// instead of the mathematically correct value of 1. It will not be fixed.
		/// </remarks>
		/// <param name="v">A value.</param>
		/// <returns>The next power of two after the value.</returns>
		public static int NextPowerOfTwo(int v)
		{
			v--;
			v |= v >> 1;
			v |= v >> 2;
			v |= v >> 4;
			v |= v >> 8;
			v |= v >> 16;
			v++;

			return v;
		}

		/// <summary>
		/// Calculates the next highest power of two.
		/// </summary>
		/// <remarks>
		/// This is a minimal method meant to be fast. There is a known edge case where an input of 0 will output 0
		/// instead of the mathematically correct value of 1. It will not be fixed.
		/// </remarks>
		/// <param name="v">A value.</param>
		/// <returns>The next power of two after the value.</returns>
		public static uint NextPowerOfTwo(uint v)
		{
			v--;
			v |= v >> 1;
			v |= v >> 2;
			v |= v >> 4;
			v |= v >> 8;
			v |= v >> 16;
			v++;

			return v;
		}

		/// <summary>
		/// Calculates the binary logarithm of the input.
		/// </summary>
		/// <remarks>
		/// Inputs 0 and below have undefined output.
		/// </remarks>
		/// <param name="v">A value.</param>
		/// <returns>The binary logarithm of v.</returns>
		public static int Log2(int v)
		{
			int r;
			int shift;

			r = (v > 0xffff) ? 1 << 4 : 0 << 4;
			v >>= r;

			shift = (v > 0xff) ? 1 << 3 : 0 << 3;
			v >>= shift;
			r |= shift;

			shift = (v > 0xf) ? 1 << 2 : 0 << 2;
			v >>= shift;
			r |= shift;

			shift = (v > 0x3) ? 1 << 1 : 0 << 1;
			v >>= shift;
			r |= shift;

			r |= v >> 1;

			return r;
		}

		/// <summary>
		/// Calculates the binary logarithm of the input.
		/// </summary>
		/// <remarks>
		/// An input of 0 has an undefined output.
		/// </remarks>
		/// <param name="v">A value.</param>
		/// <returns>The binary logarithm of v.</returns>
		public static uint Log2(uint v)
		{
			uint r;
			int shift;

			r = (uint)((v > 0xffff) ? 1 << 4 : 0 << 4);
			v >>= (int)r;

			shift = (v > 0xff) ? 1 << 3 : 0 << 3;
			v >>= shift;
			r |= (uint)shift;

			shift = (v > 0xf) ? 1 << 2 : 0 << 2;
			v >>= shift;
			r |= (uint)shift;

			shift = (v > 0x3) ? 1 << 1 : 0 << 1;
			v >>= shift;
			r |= (uint)shift;

			r |= v >> 1;

			return r;
		}

		/// <summary>
		/// Clips a polygon to a plane using the Sutherland-Hodgman algorithm.
		/// </summary>
		/// <param name="inVertices">The input array of vertices.</param>
		/// <param name="outVertices">The output array of vertices.</param>
		/// <param name="numVerts">The number of vertices to read from the arrays.</param>
		/// <param name="planeX">The clip plane's X component.</param>
		/// <param name="planeZ">The clip plane's Z component.</param>
		/// <param name="planeD">The clip plane's D component.</param>
		/// <returns>The number of vertices stored in outVertices.</returns>
		public static int ClipPolygonToPlane(Vector3F[] inVertices, Vector3F[] outVertices, int numVerts, float planeX, float planeZ, float planeD)
		{
			float[] distances = new float[12];
			return ClipPolygonToPlane(inVertices, outVertices, distances, numVerts, planeX, planeZ, planeD);
		}

		/// <summary>
		/// Clips a polygon to a plane using the Sutherland-Hodgman algorithm.
		/// </summary>
		/// <param name="inVertices">The input array of vertices.</param>
		/// <param name="outVertices">The output array of vertices.</param>
		/// <param name="distances">A buffer that stores intermediate data</param>
		/// <param name="numVerts">The number of vertices to read from the arrays.</param>
		/// <param name="planeX">The clip plane's X component.</param>
		/// <param name="planeZ">The clip plane's Z component.</param>
		/// <param name="planeD">The clip plane's D component.</param>
		/// <returns>The number of vertices stored in outVertices.</returns>
		public static int ClipPolygonToPlane(Vector3F[] inVertices, Vector3F[] outVertices, float[] distances, int numVerts, float planeX, float planeZ, float planeD)
		{
			for (int i = 0; i < numVerts; i++)
				distances[i] = planeX * inVertices[i].X + planeZ * inVertices[i].Z + planeD;

			int m = 0;
			Vector3F temp;
			for (int i = 0, j = numVerts - 1; i < numVerts; j = i, i++)
			{
				bool inj = distances[j] >= 0;
				bool ini = distances[i] >= 0;

				if (inj != ini)
				{
					float s = distances[j] / (distances[j] - distances[i]);

					Vector3F.Subtract(ref inVertices[i], ref inVertices[j], out temp);
					Vector3F.Multiply(ref temp, s, out temp);
					Vector3F.Add(ref inVertices[j], ref temp, out outVertices[m]);
					m++;
				}

				if (ini)
				{
					outVertices[m] = inVertices[i];
					m++;
				}
			}

			return m;
		}
		/// <summary>
		/// Find the 3D distance between a point (x, y, z) and a segment PQ
		/// </summary>
		/// <param name="pt">The coordinate of the point.</param>
		/// <param name="p">The coordinate of point P in the segment PQ.</param>
		/// <param name="q">The coordinate of point Q in the segment PQ.</param>
		/// <returns>The distance between the point and the segment.</returns>
		public static float PointToSegmentSquared(ref Vector3F pt, ref Vector3F p, ref Vector3F q)
		{
			//distance from P to Q
			Vector3F pq = q - p;

			//disance from P to the lone point
			float dx = pt.X - p.X;
			float dy = pt.Y - p.Y;
			float dz = pt.Z - p.Z;

			float segmentMagnitudeSquared = pq.LengthSquared;
			float t = pq.X * dx + pq.Y * dy + pq.Z * dz;

			if (segmentMagnitudeSquared > 0)
				t /= segmentMagnitudeSquared;

			//keep t between 0 and 1
			if (t < 0)
				t = 0;
			else if (t > 1)
				t = 1;

			dx = p.X + t * pq.X - pt.X;
			dy = p.Y + t * pq.Y - pt.Y;
			dz = p.Z + t * pq.Z - pt.Z;

			return dx * dx + dy * dy + dz * dz;
		}

		/// <summary>
		/// Find the 2d distance between a point (x, z) and a segment PQ, where P is (px, pz) and Q is (qx, qz).
		/// </summary>
		/// <param name="x">The X coordinate of the point.</param>
		/// <param name="z">The Z coordinate of the point.</param>
		/// <param name="px">The X coordinate of point P in the segment PQ.</param>
		/// <param name="pz">The Z coordinate of point P in the segment PQ.</param>
		/// <param name="qx">The X coordinate of point Q in the segment PQ.</param>
		/// <param name="qz">The Z coordinate of point Q in the segment PQ.</param>
		/// <returns>The distance between the point and the segment.</returns>
		public static float PointToSegment2DSquared(int x, int z, int px, int pz, int qx, int qz)
		{
			float segmentDeltaX = qx - px;
			float segmentDeltaZ = qz - pz;
			float dx = x - px;
			float dz = z - pz;
			float segmentMagnitudeSquared = segmentDeltaX * segmentDeltaX + segmentDeltaZ * segmentDeltaZ;
			float t = segmentDeltaX * dx + segmentDeltaZ * dz;

			//normalize?
			if (segmentMagnitudeSquared > 0)
				t /= segmentMagnitudeSquared;

			//0 < t < 1
			if (t < 0)
				t = 0;
			else if (t > 1)
				t = 1;

			dx = px + t * segmentDeltaX - x;
			dz = pz + t * segmentDeltaZ - z;

			return dx * dx + dz * dz;
		}

		/// <summary>
		/// Find the 2d distance between a point and a segment PQ
		/// </summary>
		/// <param name="pt">The coordinate of the point.</param>
		/// <param name="p">The coordinate of point P in the segment PQ.</param>
		/// <param name="q">The coordinate of point Q in the segment PQ.</param>
		/// <returns>The distance between the point and the segment.</returns>
		public static float PointToSegment2DSquared(ref Vector3F pt, ref Vector3F p, ref Vector3F q)
		{
			float t = 0;
			return PointToSegment2DSquared(ref pt, ref p, ref q, out t);
		}

		/// <summary>
		/// Find the 2d distance between a point and a segment PQ
		/// </summary>
		/// <param name="pt">The coordinate of the point.</param>
		/// <param name="p">The coordinate of point P in the segment PQ.</param>
		/// <param name="q">The coordinate of point Q in the segment PQ.</param>
		/// <param name="t">Parameterization ratio t</param>
		/// <returns>The distance between the point and the segment.</returns>
		public static float PointToSegment2DSquared(ref Vector3F pt, ref Vector3F p, ref Vector3F q, out float t)
		{
			//distance from P to Q in the xz plane
			float segmentDeltaX = q.X - p.X;
			float segmentDeltaZ = q.Z - p.Z;

			//distance from P to lone point in xz plane
			float dx = pt.X - p.X;
			float dz = pt.Z - p.Z;

			float segmentMagnitudeSquared = segmentDeltaX * segmentDeltaX + segmentDeltaZ * segmentDeltaZ;
			t = segmentDeltaX * dx + segmentDeltaZ * dz;

			if (segmentMagnitudeSquared > 0)
				t /= segmentMagnitudeSquared;

			//keep t between 0 and 1
			if (t < 0)
				t = 0;
			else if (t > 1)
				t = 1;

			dx = p.X + t * segmentDeltaX - pt.X;
			dz = p.Z + t * segmentDeltaZ - pt.Z;

			return dx * dx + dz * dz;
		}

		public static float PointToPolygonSquared(Vector3F point, Vector3F[] verts, int vertCount)
		{
			float dmin = float.MaxValue;
			bool c = false;

			for (int i = 0, j = vertCount - 1; i < vertCount; j = i++)
			{
				Vector3F vi = verts[i];
				Vector3F vj = verts[j];

				if (vi.Z > point.Z != vj.Z > point.Z && point.X < (vj.X - vi.X) * (point.Z - vi.Z) / (vj.Z - vi.Z) + vi.X)
					c = !c;

				dmin = MathF.Min(dmin, PointToSegment2DSquared(ref point, ref vj, ref vi));
			}

			return c ? -dmin : dmin;
		}

		//TOOD where did these come from?

		/// <summary>
		/// Finds the squared distance between a point and the nearest edge of a polygon.
		/// </summary>
		/// <param name="pt">A point.</param>
		/// <param name="verts">A set of vertices that define a polygon.</param>
		/// <param name="nverts">The number of vertices to use from <c>verts</c>.</param>
		/// <returns>The squared distance between a point and the nearest edge of a polygon.</returns>
		public static float PointToPolygonEdgeSquared(Vector3F pt, Vector3F[] verts, int nverts)
		{
			float dmin = float.MaxValue;
			for (int i = 0, j = nverts - 1; i < nverts; j = i++)
				dmin = Math.Min(dmin, PointToSegment2DSquared(ref pt, ref verts[j], ref verts[i]));

			return PointInPoly(pt, verts, nverts) ? -dmin : dmin;
		}

		/// <summary>
		/// Finds the distance between a point and the nearest edge of a polygon.
		/// </summary>
		/// <param name="pt">A point.</param>
		/// <param name="verts">A set of vertices that define a polygon.</param>
		/// <param name="nverts">The number of vertices to use from <c>verts</c>.</param>
		/// <param name="edgeDist">A buffer for edge distances to be stored in.</param>
		/// <param name="edgeT">A buffer for parametrization ratios to be stored in.</param>
		/// <returns>A value indicating whether the point is contained in the polygon.</returns>
		public static bool PointToPolygonEdgeSquared(Vector3F pt, Vector3F[] verts, int nverts, float[] edgeDist, float[] edgeT)
		{
			for (int i = 0, j = nverts - 1; i < nverts; j = i++)
				edgeDist[j] = PointToSegment2DSquared(ref pt, ref verts[j], ref verts[i], out edgeT[j]);

			return PointInPoly(pt, verts, nverts);
		}

		/// <summary>
		/// Finds the distance between a point and triangle ABC.
		/// </summary>
		/// <param name="p">A point.</param>
		/// <param name="a">The first vertex of the triangle.</param>
		/// <param name="b">The second vertex of the triangle.</param>
		/// <param name="c">The third vertex of the triangle.</param>
		/// <returns>The distnace between the point and the triangle.</returns>
		public static float PointToTriangle(Vector3F p, Vector3F a, Vector3F b, Vector3F c)
		{
			//If the point lies inside the triangle, return the interpolated y-coordinate
			float h;
			if (PointToTriangle(p, a, b, c, out h))
			{
				return Math.Abs(h - p.Y);
			}

			return float.MaxValue;
		}

		/// <summary>
		/// Finds the distance between a point and triangle ABC.
		/// </summary>
		/// <param name="p">A point.</param>
		/// <param name="a">The first vertex of the triangle.</param>
		/// <param name="b">The second vertex of the triangle.</param>
		/// <param name="c">The third vertex of the triangle.</param>
		/// <param name="height">The height between the point and the triangle.</param>
		/// <returns>A value indicating whether the point is contained within the triangle.</returns>
		public static bool PointToTriangle(Vector3F p, Vector3F a, Vector3F b, Vector3F c, out float height)
		{
			Vector3F v0 = c - a;
			Vector3F v1 = b - a;
			Vector3F v2 = p - a;

			float dot00, dot01, dot02, dot11, dot12;

			Vector3Extensions.Dot2D(ref v0, ref v0, out dot00);
			Vector3Extensions.Dot2D(ref v0, ref v1, out dot01);
			Vector3Extensions.Dot2D(ref v0, ref v2, out dot02);
			Vector3Extensions.Dot2D(ref v1, ref v1, out dot11);
			Vector3Extensions.Dot2D(ref v1, ref v2, out dot12);

			//compute barycentric coordinates
			float invDenom = 1.0f / (dot00 * dot11 - dot01 * dot01);
			float u = (dot11 * dot02 - dot01 * dot12) * invDenom;
			float v = (dot00 * dot12 - dot01 * dot02) * invDenom;

			const float EPS = 1E-4f;

			//if point lies inside triangle, return interpolated y-coordinate
			if (u >= -EPS && v >= -EPS && u + v <= 1 + EPS)
			{
				height = a.Y + v0.Y * u + v1.Y * v;
				return true;
			}

			height = float.MaxValue;
			return false;
		}
		public static float GetDistance(Vector3F pos, Vector3F toPos)
		{
			return GetDistance(pos.X, pos.Y, pos.Z, toPos.X, toPos.Y, toPos.Z);
		}
		public static float GetDistance(Vector2F pos, Vector2F toPos)
		{
			return GetDistance(pos.X, pos.Y, toPos.X, toPos.Y);
		}
		public static float GetDistance(float x1, float y1, float x2, float y2)
		{
			float dx = x2 - x1;
			float dy = y2 - y1;
			return MathF.Sqrt((dx * dx) + (dy * dy));
		}

		public static float GetDistance(float x1, float y1, float z1, float x2, float y2, float z2)
		{
			float dx = x1 - x2;
			float dy = y1 - y2;
			float dz = z1 - z2;
			return MathF.Sqrt((dx * dx) + (dy * dy) + (dz * dz));
		}
		public static float CalculateAngleFrom(float obj1X, float obj1Y, float obj2X, float obj2Y)
		{
			float angleTarget = RadianToDegree(MathF.Atan2(obj2Y - obj1Y, obj2X - obj1X));
			if (angleTarget < 0)
			{
				angleTarget = 360 + angleTarget;
			}
			return angleTarget;
		}
		public static float RadianToDegree(float angle)
		{
			return angle * 180.0f / MathF.PI;
		}

		public static float DegreeToRadian(float angle)
		{
			return angle / 180.0f * MathF.PI;
		}
		/// <summary>
		/// Determines whether a point is inside a polygon.
		/// </summary>
		/// <param name="pt">A point.</param>
		/// <param name="verts">A set of vertices that define a polygon.</param>
		/// <param name="nverts">The number of vertices to use from <c>verts</c>.</param>
		/// <returns>A value indicating whether the point is contained within the polygon.</returns>
		public static bool PointInPoly(Vector3F pt, Vector3F[] verts, int nverts)
		{
			bool c = false;

			for (int i = 0, j = nverts - 1; i < nverts; j = i++)
			{
				Vector3F vi = verts[i];
				Vector3F vj = verts[j];
				if (((vi.Z > pt.Z) != (vj.Z > pt.Z)) &&
					(pt.X < (vj.X - vi.X) * (pt.Z - vi.Z) / (vj.Z - vi.Z) + vi.X))
				{
					c = !c;
				}
			}

			return c;
		}
		public static bool PointIsInPolygon(float X, float Y, Vector2F[] polygon_points)
		{
			// Get the angle between the point and the
			// first and last vertices.
			int max_point = polygon_points.Length - 1;
			float total_angle = GetAngle(polygon_points[max_point].X, polygon_points[max_point].Y, X, Y, polygon_points[0].X, polygon_points[0].Y);

			// Add the angles from the point
			// to each other pair of vertices.
			for (int i = 0; i < max_point; i++)
			{
				total_angle += GetAngle(polygon_points[i].X, polygon_points[i].Y, X, Y, polygon_points[i + 1].X, polygon_points[i + 1].Y);
			}

			// The total angle should be 2 * PI or -2 * PI if
			// the point is in the polygon and close to zero
			// if the point is outside the polygon.
			return (Math.Abs(total_angle) > 0.000001);
		}
		public static bool PointIsInPolygon(float X, float Y, Vector3F[] polygon_points)
		{
			// Get the angle between the point and the
			// first and last vertices.
			int max_point = polygon_points.Length - 1;
			float total_angle = GetAngle(polygon_points[max_point].X, polygon_points[max_point].Y, X, Y, polygon_points[0].X, polygon_points[0].Y);

			// Add the angles from the point
			// to each other pair of vertices.
			for (int i = 0; i < max_point; i++)
			{
				total_angle += GetAngle(polygon_points[i].X, polygon_points[i].Y, X, Y, polygon_points[i + 1].X, polygon_points[i + 1].Y);
			}

			// The total angle should be 2 * PI or -2 * PI if
			// the point is in the polygon and close to zero
			// if the point is outside the polygon.
			return (Math.Abs(total_angle) > 0.000001);
		}
		public static float GetAngle(float Ax, float Ay, float Bx, float By, float Cx, float Cy)
		{
			// Get the dot product.
			float dot_product = DotProduct(Ax, Ay, Bx, By, Cx, Cy);

			// Get the cross product.
			float cross_product = CrossProductLength(Ax, Ay, Bx, By, Cx, Cy);

			// Calculate the angle.
			return (float)Math.Atan2(cross_product, dot_product);
		}
		static float CrossProductLength(float Ax, float Ay, float Bx, float By, float Cx, float Cy)
		{
			// Get the vectors' coordinates.
			float BAx = Ax - Bx;
			float BAy = Ay - By;
			float BCx = Cx - Bx;
			float BCy = Cy - By;

			// Calculate the Z coordinate of the cross product.
			return (BAx * BCy - BAy * BCx);
		}

		// Return the dot product AB · BC.
		// Note that AB · BC = |AB| * |BC| * Cos(theta).
		static float DotProduct(float Ax, float Ay, float Bx, float By, float Cx, float Cy)
		{
			// Get the vectors' coordinates.
			float BAx = Ax - Bx;
			float BAy = Ay - By;
			float BCx = Cx - Bx;
			float BCy = Cy - By;

			// Calculate the dot product.
			return (BAx * BCx + BAy * BCy);
		}
	}
}
