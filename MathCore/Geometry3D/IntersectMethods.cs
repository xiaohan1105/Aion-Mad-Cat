using System;

namespace MathCore.Geometry3D
{
    public class IntersectMethods
    {
		public static bool IntersectNew(Ray3F ray, Triangle3F triangle, out Vector3F position, bool isSingleSided = true)
        {
			position = default;

			//find sides of triangle
			var v0v1 = triangle.Point1 - triangle.Point0;
			var v0v2 = triangle.Point2 - triangle.Point0;

			var norm = Vector3F.Normalize(v0v1.Cross(v0v2));
			var dirNorm = Vector3F.Normalize(ray.Direction);

			var aa = ray.Origin - triangle.Point0;
			var vn = dirNorm.Dot(norm);

			var xpn = aa.Dot(norm);
			var distance = -xpn / vn;

			if (distance < 0) return false;// behind ray origin. fail

			if (dirNorm.Dot(norm) > 0)
			{
				return false;
			}

			position = ray.Origin + dirNorm * distance;

			var hit00 = position - triangle.Point0;
			var hit01 = triangle.Point1 - triangle.Point0;
			var cross0 = hit00.Cross(hit01);
			if (cross0.Dot(norm) > 0.000000001f) return false;// not in tri. fail

			var hit10 = position - triangle.Point1;
			var hit11 = triangle.Point2 - triangle.Point1;
			var cross1 = hit10.Cross(hit11);
			if (cross1.Dot(norm) > 0.000000001f) return false;// not in tri. fail

			var hit20 = position - triangle.Point2;
			var hit21 = triangle.Point0 - triangle.Point2;
			var cross2 = hit20.Cross(hit21);
			if (cross2.Dot(norm) > 0.000000001f) return false;// not in tri. fail

			return true;

		}

		public static bool Intersect(Ray3F ray, Triangle3F triangle, out Vector3F position, bool isSingleSided = true)
        {
			position = default;
			var cross = Vector3F.CrossProduct(triangle.Point1 - triangle.Point0, triangle.Point2 - triangle.Point0);
			var normBase = cross.Normalize();
			var normDir = Vector3F.Normalize(ray.Direction);

			var rayDelta = ray.Direction - ray.Origin;
			var rayToPlaneDelta = triangle.Point0 - ray.Origin;

			var vp = Vector3F.DotProduct(rayDelta, normBase);
			var wp = Vector3F.DotProduct(rayToPlaneDelta, normBase);

			var aa = ray.Origin - triangle.Point0;
			var vn = normDir.Dot(normBase);

			var xpn = aa.Dot(normBase);
			var distance = -xpn / vn;

            //if (distance < 0) return false;// behind ray origin. fail

            position = (rayDelta * (wp / vp)) + ray.Origin;

			if (position.IsNaN) return false;

			if ((ray.Origin - position).Length > ray.Limit) return false;

			if (Vector3F.Normalize(rayDelta).Dot(ray.Origin - position) > 0) return false;

			if (isSingleSided && normDir.Dot(normBase) > 0) return false;

			Vector3F edge;
			Vector3F ilen;
			Vector3F cp;

			for (int i = 0; i < 3; i++)
			{
				edge = triangle[(i + 1) % 3] - triangle[i];
				ilen = position - triangle[i];
				cp = Vector3F.CrossProduct(edge, ilen);
				if (Vector3F.DotProduct(normBase, cp) < 0)
				{
					return false;
				}
			}

			return true;
		}
		public static bool IntersectWithNormal(Ray3F ray, Triangle3F triangle, out Vector3F position)
		{
			position = default;

			Vector3F normBase = Vector3F.CrossProduct(triangle.Point1 - triangle.Point0, triangle.Point2 - triangle.Point0).Normalize();

			Vector3F rayDelta = ray.Direction - ray.Origin;
			Vector3F rayToPlaneDelta = triangle.Point0 - ray.Origin;

			if (Vector3F.Normalize(ray.Direction).Dot(normBase) > 0)
            {
				return false;
            }

			float vp = Vector3F.DotProduct(rayDelta, normBase);
			float wp = Vector3F.DotProduct(rayToPlaneDelta, normBase);

			position = (rayDelta * (wp / vp)) + ray.Origin;

			Vector3F edge;
			Vector3F ilen;
			Vector3F cp;

			for (int i = 0; i < 3; i++)
			{
				edge = triangle[(i + 1) % 3] - triangle[i];
				ilen = position - triangle[i];
				cp = Vector3F.CrossProduct(edge, ilen);
				if (Vector3F.DotProduct(normBase, cp) < 0)
				{
					return false;
				}
			}

			return true;
		}
		
        public static float Intersect(Ray3F ray, Triangle3F triangle)
        {
            Vector3F edge1 = triangle.Point1 - triangle.Point0;
            Vector3F edge2 = triangle.Point2 - triangle.Point0;

            Vector3F norm = Vector3F.CrossProduct(edge1, edge2);

            float dirDotNorm = ray.Direction.X * norm.X + ray.Direction.Y * norm.Y + ray.Direction.Z * norm.Z;

            Vector3F diff = ray.Origin - triangle.Point0;

            float sign;
            if (dirDotNorm > float.Epsilon)
            {
                sign = 1;
            }
            else if (dirDotNorm < -float.Epsilon)
            {
                sign = -1f;
                dirDotNorm = -dirDotNorm;
            }
            else
            {
                // ray and triangle/quad are parallel
                return float.PositiveInfinity;
            }

            Vector3F diffEdge2 = Vector3F.CrossProduct(diff, edge2);

            float dirDotDiffxEdge2 = sign * (ray.Direction.X * diffEdge2.X + ray.Direction.Y * diffEdge2.Y + ray.Direction.Z * diffEdge2.Z);

            if (dirDotDiffxEdge2 >= 0.0f)
            {
                diffEdge2 = Vector3F.CrossProduct(edge1, diff);

                float dirDotEdge1xDiff = sign * (ray.Direction.X * diffEdge2.X + ray.Direction.Y * diffEdge2.Y + ray.Direction.Z * diffEdge2.Z);

                if (dirDotEdge1xDiff >= 0.0f)
                {
                    if (dirDotDiffxEdge2 + dirDotEdge1xDiff <= dirDotNorm)
                    {
                        float diffDotNorm = -sign * (diff.X * norm.X + diff.Y * norm.Y + diff.Z * norm.Z);
                        if (diffDotNorm >= 0.0f)
                        {
                            // ray intersects triangle
                            // fill in.
                            float inv = 1f / dirDotNorm;
                            float t = diffDotNorm * inv;
                            return t;
                        }
                    }
                }
            }

            return float.PositiveInfinity;
        }
		/// <summary>
		/// Determine whether a ray (origin, dir) is intersecting a segment AB.
		/// </summary>
		/// <param name="origin">The origin of the ray.</param>
		/// <param name="dir">The direction of the ray.</param>
		/// <param name="a">The endpoint A of segment AB.</param>
		/// <param name="b">The endpoint B of segment AB.</param>
		/// <param name="t">The parameter t</param>
		/// <returns>A value indicating whether the ray is intersecting with the segment.</returns>
		public static bool RaySegment(Vector3F origin, Vector3F dir, Vector3F a, Vector3F b, out float t)
		{
			//default if not intersectng
			t = 0;

			Vector3F v = b - a;
			Vector3F w = origin - a;

			float d;

			Vector3Extensions.PerpDotXZ(ref dir, ref v, out d);
			d *= -1;
			if (Math.Abs(d) < 1e-6f)
				return false;

			d = 1.0f / d;
			Vector3Extensions.PerpDotXZ(ref v, ref w, out t);
			t *= -d;
			if (t < 0 || t > 1)
				return false;

			float s;
			Vector3Extensions.PerpDotXZ(ref dir, ref w, out s);
			s *= -d;
			if (s < 0 || s > 1)
				return false;

			return true;
		}

		/// <summary>
		/// Determines whether two 2D segments AB and CD are intersecting.
		/// </summary>
		/// <param name="a">The endpoint A of segment AB.</param>
		/// <param name="b">The endpoint B of segment AB.</param>
		/// <param name="c">The endpoint C of segment CD.</param>
		/// <param name="d">The endpoint D of segment CD.</param>
		/// <returns>A value indicating whether the two segments are intersecting.</returns>
		public static bool SegmentSegment2D(ref Vector3F a, ref Vector3F b, ref Vector3F c, ref Vector3F d)
		{
			float a1, a2, a3;

			Vector3Extensions.Cross2D(ref a, ref b, ref d, out a1);
			Vector3Extensions.Cross2D(ref a, ref b, ref c, out a2);

			if (a1 * a2 < 0.0f)
			{
				Vector3Extensions.Cross2D(ref c, ref d, ref a, out a3);
				float a4 = a3 + a2 - a1;

				if (a3 * a4 < 0.0f)
					return true;
			}

			return false;
		}

		/// <summary>
		/// Determines whether two 2D segments AB and CD are intersecting.
		/// </summary>
		/// <param name="a">The endpoint A of segment AB.</param>
		/// <param name="b">The endpoint B of segment AB.</param>
		/// <param name="c">The endpoint C of segment CD.</param>
		/// <param name="d">The endpoint D of segment CD.</param>
		/// <param name="s">The normalized dot product between CD and AC on the XZ plane.</param>
		/// <param name="t">The normalized dot product between AB and AC on the XZ plane.</param>
		/// <returns>A value indicating whether the two segments are intersecting.</returns>
		public static bool SegmentSegment2D(ref Vector3F a, ref Vector3F b, ref Vector3F c, ref Vector3F d, out float s, out float t)
		{
			Vector3F u = b - a;
			Vector3F v = d - c;
			Vector3F w = a - c;

			float magnitude;
			Vector3Extensions.PerpDotXZ(ref u, ref v, out magnitude);

			if (Math.Abs(magnitude) < 1e-6f)
			{
				//TODO is NaN the best value to set here?
				s = float.NaN;
				t = float.NaN;
				return false;
			}

			Vector3Extensions.PerpDotXZ(ref v, ref w, out s);
			Vector3Extensions.PerpDotXZ(ref u, ref w, out t);
			s /= magnitude;
			t /= magnitude;

			return true;
		}

		/// <summary>
		/// Determines whether two polygons A and B are intersecting
		/// </summary>
		/// <param name="polya">Polygon A's vertices</param>
		/// <param name="npolya">Number of vertices for polygon A</param>
		/// <param name="polyb">Polygon B's vertices</param>
		/// <param name="npolyb">Number of vertices for polygon B</param>
		/// <returns>True if intersecting, false if not</returns>
		public static bool PolyPoly2D(Vector3F[] polya, int npolya, Vector3F[] polyb, int npolyb)
		{
			const float EPS = 1E-4f;

			for (int i = 0, j = npolya - 1; i < npolya; j = i++)
			{
				Vector3F va = polya[j];
				Vector3F vb = polya[i];
				Vector3F n = new Vector3F(va.X - vb.X, 0.0f, va.Z - vb.Z);
				float amin, amax, bmin, bmax;
				ProjectPoly(n, polya, npolya, out amin, out amax);
				ProjectPoly(n, polyb, npolyb, out bmin, out bmax);
				if (!OverlapRange(amin, amax, bmin, bmax, EPS))
				{
					//found separating axis
					return false;
				}
			}

			for (int i = 0, j = npolyb - 1; i < npolyb; j = i++)
			{
				Vector3F va = polyb[j];
				Vector3F vb = polyb[i];
				Vector3F n = new Vector3F(va.X - vb.X, 0.0f, va.Z - vb.Z);
				float amin, amax, bmin, bmax;
				ProjectPoly(n, polya, npolya, out amin, out amax);
				ProjectPoly(n, polyb, npolyb, out bmin, out bmax);
				if (!OverlapRange(amin, amax, bmin, bmax, EPS))
				{
					//found separating axis
					return false;
				}
			}

			return true;
		}

		/// <summary>
		/// Determines whether the segment interesects with the polygon.
		/// </summary>
		/// <param name="p0">Segment's first endpoint</param>
		/// <param name="p1">Segment's second endpoint</param>
		/// <param name="verts">Polygon's vertices</param>
		/// <param name="nverts">The number of vertices in the polygon</param>
		/// <param name="tmin">Parameter t minimum</param>
		/// <param name="tmax">Parameter t maximum</param>
		/// <param name="segMin">Minimum vertex index</param>
		/// <param name="segMax">Maximum vertex index</param>
		/// <returns>True if intersect, false if not</returns>
		public static bool SegmentPoly2D(Vector3F p0, Vector3F p1, Vector3F[] verts, int nverts, out float tmin, out float tmax, out int segMin, out int segMax)
		{
			const float Epsilon = 0.00000001f;

			tmin = 0;
			tmax = 1;
			segMin = -1;
			segMax = -1;

			Vector3F dir = p1 - p0;

			for (int i = 0, j = nverts - 1; i < nverts; j = i++)
			{
				Vector3F edge = verts[i] - verts[j];
				Vector3F diff = p0 - verts[j];
				float n = edge.Z * diff.X - edge.X * diff.Z;
				float d = dir.Z * edge.X - dir.X * edge.Z;
				if (Math.Abs(d) < Epsilon)
				{
					//S is nearly parallel to this edge
					if (n < 0)
						return false;
					else
						continue;
				}

				float t = n / d;
				if (d < 0)
				{
					//segment S is entering across this edge
					if (t > tmin)
					{
						tmin = t;
						segMin = j;

						//S enters after leaving the polygon
						if (tmin > tmax)
							return false;
					}
				}
				else
				{
					//segment S is leaving across this edge
					if (t < tmax)
					{
						tmax = t;
						segMax = j;

						//S leaves before entering the polygon
						if (tmax < tmin)
							return false;
					}
				}
			}

			return true;
		}

		public static void ProjectPoly(Vector3F axis, Vector3F[] poly, int npoly, out float rmin, out float rmax)
		{
			Vector3Extensions.Dot2D(ref axis, ref poly[0], out rmin);
			Vector3Extensions.Dot2D(ref axis, ref poly[0], out rmax);
			for (int i = 1; i < npoly; i++)
			{
				float d;
				Vector3Extensions.Dot2D(ref axis, ref poly[i], out d);
				rmin = Math.Min(rmin, d);
				rmax = Math.Max(rmax, d);
			}
		}

		public static bool OverlapRange(float amin, float amax, float bmin, float bmax, float eps)
		{
			return ((amin + eps) > bmax || (amax - eps) < bmin) ? false : true;
		}
	}
}
