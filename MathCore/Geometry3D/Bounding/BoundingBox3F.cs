using MathCore.Bounding.Collison;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace MathCore.Geometry3D.Bounding
{
    /// <summary>
	/// A 3d axis-aligned bounding box.
	/// </summary>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public struct BoundingBox3F : ICloneable, ICollidable, IEquatable<BoundingBox3F>
    {
        public Vector3F Min;
        public Vector3F Max;
        public Vector3F Extent => Max - Min;
        public Vector3F Center => (Min + Max) / 2f;

        /// <summary>
		/// Initializes a new instance of the <see cref="BoundingBox3F"/> struct.
		/// </summary>
		/// <param name="min">The minimum bounds.</param>
		/// <param name="max">The maximum bounds.</param>
        public BoundingBox3F(Vector3F min, Vector3F max)
        {
            Min = min;
            Max = max;
        }
        /// <summary>
		/// Initializes a new instance of the <see cref="BoundingBox3F"/> struct.
		/// </summary>
		/// <param name="minX">The minimum on the X axis.</param>
		/// <param name="minY">The minimum on the Y axis.</param>
		/// <param name="minZ">The minimum on the Z axis.</param>
		/// <param name="maxX">The maximum on the X axis.</param>
		/// <param name="maxY">The maximum on the Y axis.</param>
		/// <param name="maxZ">The maximum on the Z axis.</param>
		public BoundingBox3F(float minX, float minY, float minZ, float maxX, float maxY, float maxZ)
        {
            Min = new Vector3F();
            Min.X = minX;
            Min.Y = minY;
            Min.Z = minZ;

            Max = new Vector3F();
            Max.X = maxX;
            Max.Y = maxY;
            Max.Z = maxZ;
        }
        public BoundingBox3F(BoundingBox3F box) : this(box.Min, box.Max)
        {
        }
        /// <summary>
		/// Checks whether two boudning boxes are intersecting.
		/// </summary>
		/// <param name="a">The first bounding box.</param>
		/// <param name="b">The second bounding box.</param>
		/// <returns>A value indicating whether the two bounding boxes are overlapping.</returns>
		public static bool Overlapping(ref BoundingBox3F a, ref BoundingBox3F b)
        {
            return !(a.Min.X > b.Max.X || a.Max.X < b.Min.X
                || a.Min.Y > b.Max.Y || a.Max.Y < b.Min.Y
                || a.Min.Z > b.Max.Z || a.Max.Z < b.Min.Z);
        }
        /// <summary>
		/// Determines whether a bounding box is valid. Validity consists of having no NaN values and the Min vector
		/// to be less than the Max vector on all axes.
		/// </summary>
		/// <param name="b">The bounding box to validate.</param>
		/// <returns>A value indicating whether the bounding box is valid.</returns>
		public static bool IsValid(ref BoundingBox3F b)
        {
            //None of the values can be NaN.
            if (float.IsNaN(b.Min.X) ||
                float.IsNaN(b.Min.Y) ||
                float.IsNaN(b.Min.Z) ||
                float.IsNaN(b.Max.X) ||
                float.IsNaN(b.Max.Y) ||
                float.IsNaN(b.Max.Z))
                return false;

            //The min must be less than the max on all axes.
            if (b.Min.X > b.Max.X ||
                b.Min.Y > b.Max.Y ||
                b.Min.Z > b.Max.Z)
                return false;

            return true;
        }
        public bool Inside(Vector3F point)
        {
            return Min.X <= point.X && Max.X >= point.X && Min.Y <= point.Y && Max.Y >= point.Y && Min.Z <= point.Z && Max.Z >= point.Z;
        }
        public bool Inside(Ray3F ray)
        {
            return Inside(ray.Origin) || Inside(ray.Direction);
        }
        public bool Intersects(BoundingBox3F box)
        {
            return Inside(box.Min) || Inside(box.Max);
        }
        public bool Intersects(Ray3F ray)
        {
            Vector3F point1, point2;
            return Intersects(ray, out point1, out point2);
        }
        public bool Intersects(Ray3F ray, out Vector3F point1, out Vector3F point2)
        {
            point1 = default; point2 = default;

            //float rhs;
            //Vector3F vect2 = new Vector3F();
            //var diff = ray.Origin - vect2;

            //float[] fWdU = new float[3];
            //float[] fAWdU = new float[3];
            //float[] fDdU = new float[3];
            //float[] fADdU = new float[3];
            //float[] fAWxDdU = new float[3];

            //fWdU[0] = Vector3F.DotProduct(ray.Direction, Vector3F.XAxis);
            //fAWdU[0] = MathF.Abs(fWdU[0]);
            //fDdU[0] = Vector3F.DotProduct(diff, Vector3F.XAxis);
            //fADdU[0] = MathF.Abs(fDdU[0]);

            //if (fADdU[0] > Extent.X && fDdU[0] * fWdU[0] >= 0f)
            //{
            //    return false;
            //}

            //fWdU[1] = Vector3F.DotProduct(ray.Direction, Vector3F.YAxis);
            //fAWdU[1] = MathF.Abs(fWdU[1]);
            //fDdU[1] = Vector3F.DotProduct(diff, Vector3F.YAxis);
            //fADdU[1] = MathF.Abs(fDdU[1]);

            //if (fADdU[1] > Extent.Y && fDdU[1] * fWdU[1] >= 0f)
            //{
            //    return false;
            //}

            //fWdU[2] = Vector3F.DotProduct(ray.Direction, Vector3F.ZAxis);
            //fAWdU[2] = MathF.Abs(fWdU[2]);
            //fDdU[2] = Vector3F.DotProduct(diff, Vector3F.ZAxis);
            //fADdU[2] = MathF.Abs(fDdU[2]);

            //if (fADdU[2] > Extent.X && fDdU[2] * fWdU[2] >= 0f)
            //{
            //    return false;
            //}

            //var wCrossD = Vector3F.CrossProduct(ray.Direction, diff);

            //fAWxDdU[0] = MathF.Abs(Vector3F.DotProduct(wCrossD, Vector3F.XAxis));

            //rhs = Extent.Y * fAWdU[2] + Extent.Z * fAWdU[1];

            //if (fAWxDdU[0] > rhs) return false;

            //fAWxDdU[1] = MathF.Abs(Vector3F.DotProduct(wCrossD, Vector3F.YAxis));

            //rhs = Extent.X * fAWdU[2] + Extent.Z * fAWdU[0];

            //if (fAWxDdU[1] > rhs) return false;

            //fAWxDdU[2] = MathF.Abs(Vector3F.DotProduct(wCrossD, Vector3F.ZAxis));

            //rhs = Extent.X * fAWdU[1] + Extent.Y * fAWdU[0];

            //if (fAWxDdU[2] > rhs) return false;

            //return true;

            Vector3F rayDir = ray.Direction - ray.Origin;
            float tmp;

            /* X */
            float txMin = (Min.X - ray.Origin.X) / rayDir.X;
            float txMax = (Max.X - ray.Origin.X) / rayDir.X;
            if (txMax < txMin) { tmp = txMax; txMax = txMin; txMin = tmp; }

            /* Y */
            float tyMin = (Min.Y - ray.Origin.Y) / rayDir.Y;
            float tyMax = (Max.Y - ray.Origin.Y) / rayDir.Y;
            if (tyMax < tyMin) { tmp = tyMax; tyMax = tyMin; tyMin = tmp; }

            /* Z */
            float tzMin = (Min.Z - ray.Origin.Z) / rayDir.Z;
            float tzMax = (Max.Z - ray.Origin.Z) / rayDir.Z;
            if (tzMax < tzMin) { tmp = tzMax; tzMax = tzMin; tzMin = tmp; }

            float tMin = txMin > tyMin ? txMin : tyMin; //Get Greatest Min
            float tMax = txMax < tyMax ? txMax : tyMax; //Get Smallest Max

            if (txMin > tyMax || tyMin > txMax) return false;

            if (tMin > tzMax || tzMin > tMax) return false;

            if (tzMin > tMin) tMin = tzMin;
            if (tzMax < tMax) tMax = tzMax;

            bool result = false;

            point1 = rayDir * tMin + ray.Origin;
            point2 = rayDir * tMax + ray.Origin;

            var point1Dir = point1 - ray.Origin;
            var point2Dir = point2 - ray.Origin;

            if (rayDir.X < 0 == point1Dir.X < 0 && rayDir.Y < 0 == point1Dir.Y < 0 && rayDir.Z < 0 == point1Dir.Z < 0 && point1Dir.Length <= ray.Limit)
            {
                result = true;
            }
            else
            {
                point1 = default;
            }
            if (rayDir.X < 0 == point2Dir.X < 0 && rayDir.Y < 0 == point2Dir.Y < 0 && rayDir.Z < 0 == point2Dir.Z < 0 && point2Dir.Length <= ray.Limit)
            {
                result = true;
            }
            else
            {
                point2 = default;
            }

            return result;
        }
        public bool Intersects(Vector3F v1, Vector3F v2, Vector3F v3)
        {
            Vector3F center = Center;
            Vector3F extent = Extent;

            // This is the fastest branch on Sun
            // move everything so that the boxcenter is in (0,0,0)
            Vector3F tmp0 = v1 - center, tmp1 = v2 - center, tmp2 = v3 - center;
            // compute triangle edges
            Vector3F e0 = tmp1 - tmp0, e1 = tmp2 - tmp1, e2 = tmp0 - tmp2;

            // Bullet 3:
            // test the 9 tests first (this was faster)
            float min, max;
            float p0, p1, p2, rad;
            float fex = MathF.Abs(e0.X);
            float fey = MathF.Abs(e0.Y);
            float fez = MathF.Abs(e0.Z);

            // AXISTEST_X01(e0[Z], e0[Y], fez, fey);
            p0 = e0.Z * tmp0.Y - e0.Y * tmp0.Z;
            p2 = e0.Z * tmp2.Y - e0.Y * tmp2.Z;
            min = MathF.Min(p0, p2);
            max = MathF.Max(p0, p2);
            rad = fez * extent.Y + fey * extent.Z;
            if (min > rad || max < -rad)
            {
                return false;
            }

            // AXISTEST_Y02(e0[Z], e0[X], fez, fex);
            p0 = -e0.Z * tmp0.X + e0.X * tmp0.Z;
            p2 = -e0.Z * tmp2.X + e0.X * tmp2.Z;
            min = MathF.Min(p0, p2);
            max = MathF.Max(p0, p2);
            rad = fez * extent.X + fex * extent.Z;
            if (min > rad || max < -rad)
            {
                return false;
            }

            // AXISTEST_Z12(e0[Y], e0[X], fey, fex);
            p1 = e0.Y * tmp1.X - e0.X * tmp1.Y;
            p2 = e0.Y * tmp2.X - e0.X * tmp2.Y;
            min = MathF.Min(p1, p2);
            max = MathF.Max(p1, p2);
            rad = fey * extent.X + fex * extent.Y;
            if (min > rad || max < -rad)
            {
                return false;
            }

            fex = MathF.Abs(e1.X);
            fey = MathF.Abs(e1.Y);
            fez = MathF.Abs(e1.Z);

            // AXISTEST_X01(e1[Z], e1[Y], fez, fey);
            p0 = e1.Z * tmp0.Y - e1.Y * tmp0.Z;
            p2 = e1.Z * tmp2.Y - e1.Y * tmp2.Z;
            min = MathF.Min(p0, p2);
            max = MathF.Max(p0, p2);
            rad = fez * extent.Y + fey * extent.Z;
            if (min > rad || max < -rad)
            {
                return false;
            }

            // AXISTEST_Y02(e1[Z], e1[X], fez, fex);
            p0 = -e1.Z * tmp0.X + e1.X * tmp0.Z;
            p2 = -e1.Z * tmp2.X + e1.X * tmp2.Z;
            min = MathF.Min(p0, p2);
            max = MathF.Max(p0, p2);
            rad = fez * extent.X + fex * extent.Z;
            if (min > rad || max < -rad)
            {
                return false;
            }

            // AXISTEST_Z0(e1[Y], e1[X], fey, fex);
            p0 = e1.Y * tmp0.X - e1.X * tmp0.Y;
            p1 = e1.Y * tmp1.X - e1.X * tmp1.Y;
            min = MathF.Min(p0, p1);
            max = MathF.Max(p0, p1);
            rad = fey * extent.X + fex * extent.Y;
            if (min > rad || max < -rad)
            {
                return false;
            }
            //
            fex = MathF.Abs(e2.X);
            fey = MathF.Abs(e2.Y);
            fez = MathF.Abs(e2.Z);

            // AXISTEST_X2(e2[Z], e2[Y], fez, fey);
            p0 = e2.Z * tmp0.Y - e2.Y * tmp0.Z;
            p1 = e2.Z * tmp1.Y - e2.Y * tmp1.Z;
            min = MathF.Min(p0, p1);
            max = MathF.Max(p0, p1);
            rad = fez * extent.Y + fey * extent.Z;
            if (min > rad || max < -rad)
            {
                return false;
            }

            // AXISTEST_Y1(e2[Z], e2[X], fez, fex);
            p0 = -e2.Z * tmp0.X + e2.X * tmp0.Z;
            p1 = -e2.Z * tmp1.X + e2.X * tmp1.Z;
            min = MathF.Min(p0, p1);
            max = MathF.Max(p0, p1);
            rad = fez * extent.X + fex * extent.Y;
            if (min > rad || max < -rad)
            {
                return false;
            }

            // AXISTEST_Z12(e2[Y], e2[X], fey, fex);
            p1 = e2.Y * tmp1.X - e2.X * tmp1.Y;
            p2 = e2.Y * tmp2.X - e2.X * tmp2.Y;
            min = MathF.Min(p1, p2);
            max = MathF.Max(p1, p2);
            rad = fey * extent.X + fex * extent.Y;
            if (min > rad || max < -rad)
            {
                return false;
            }

            // Bullet 1:
            // first test overlap in the {x,y,z}-directions
            // find min, max of the triangle each direction, and test for overlap in
            // that direction -- this is equivalent to testing a minimal AABB around
            // the triangle against the AABB
            Vector3F minMax = new Vector3F();

            // test in X-direction
            minMax = new Vector3F(tmp0.X, tmp0.X, tmp0.X);
            if (tmp1.X < minMax.X)
            {
                minMax.X = tmp1.X;
            }
            if (tmp1.X > minMax.Y)
            {
                minMax.Y = tmp1.X;
            }
            if (tmp2.X < minMax.X)
            {
                minMax.X = tmp2.X;
            }
            if (tmp2.X > minMax.Y)
            {
                minMax.Y = tmp2.X;
            }
            if (minMax.X > extent.X || minMax.Y < -extent.X)
            {
                return false;
            }

            // test in Y-direction
            minMax = new Vector3F(tmp0.Y, tmp0.Y, tmp0.Y);
            if (tmp1.Y < minMax.X)
            {
                minMax.X = tmp1.Y;
            }
            if (tmp1.Y > minMax.Y)
            {
                minMax.Y = tmp1.Y;
            }
            if (tmp2.Y < minMax.X)
            {
                minMax.X = tmp2.Y;
            }
            if (tmp2.Y > minMax.Y)
            {
                minMax.Y = tmp2.Y;
            }
            if (minMax.X > extent.Y || minMax.Y < -extent.Y)
            {
                return false;
            }

            // test in Z-direction
            minMax = new Vector3F(tmp0.Z, tmp0.Z, tmp0.Z);
            if (tmp1.Z < minMax.X)
            {
                minMax.X = tmp1.Z;
            }
            if (tmp1.Z > minMax.Y)
            {
                minMax.Y = tmp1.Z;
            }
            if (tmp2.Z < minMax.X)
            {
                minMax.X = tmp2.Z;
            }
            if (tmp2.Z > minMax.Y)
            {
                minMax.Y = tmp2.Z;
            }
            if (minMax.X > extent.Z || minMax.Y < -extent.Z)
            {
                return false;
            }

            // // Bullet 2:
            // // test if the box intersects the plane of the triangle
            // // compute plane equation of triangle: normal * x + d = 0
            Vector3F tmp = Vector3F.CrossProduct(v2 - v1, v3 - v1);
            tmp.Normalize();
            Plane p = new Plane();
            p.Normal = new Vector3(tmp.X, tmp.Y, tmp.Z);
            p.D = Vector3.Dot(p.Normal, new Vector3(v1.X, v1.Y, v1.Z));
            float radius = MathF.Abs(extent.X * p.Normal.X) + MathF.Abs(extent.Y * p.Normal.Y) + MathF.Abs(extent.Z * p.Normal.Z);
            float distance = Vector3.Dot(p.Normal, new Vector3(center.X, center.Y, center.Z)) - p.D;
            if (distance < -radius)
            {
                return false;
            }
            return true;
        }

        public bool Inside(Polygon3F polygon)
        {
            foreach (var point in polygon.Points)
            {
                if (Inside(point)) return true;
            }
            return false;
        }

        public int CollideWith(ICollidable other, ref CollisionResults results)
        {
            if (other is Ray3F)
            {
                return CollideWithRay((Ray3F)other, ref results);
            }
            else if (other is Triangle3F)
            {
                Triangle3F t = (Triangle3F)other;
                if (Intersects(t.Point0, t.Point1, t.Point2))
                {
                    CollisionResult r = new CollisionResult();
                    results.AddCollison(r);
                    return 1;
                }
            }
            return 0;
        }
        private int CollideWithRay(Ray3F ray, ref CollisionResults results)
        {
            Vector3F point1, point2;
            if (Intersects(ray, out point1, out point2))
            {
                results.AddCollison(new CollisionResult(point1, (point1 - ray.Origin).Length));
                results.AddCollison(new CollisionResult(point2, (point2 - ray.Origin).Length));
                return 2;
            }
            return 0;
        }
        public object Clone()
        {
            return new BoundingBox3F(Min, Max);
        }
        public static BoundingBox3F CreateFromPoints(IEnumerable<Vector3F> points)
        {
            Vector3F min = new Vector3F(points.Min(p => p.X), points.Min(p => p.Y), points.Min(p => p.Z));
            Vector3F max = new Vector3F(points.Max(p => p.X), points.Max(p => p.Y), points.Max(p => p.Z));
            return new BoundingBox3F(min, max);
        }
        public static BoundingBox3F CreateFromPoints(IEnumerable<Vector3F> points, Matrix4F matrix)
        {
            Vector3F min = new Vector3F(points.Min(p => (p * matrix).X), points.Min(p => (p * matrix).Y), points.Min(p => (p * matrix).Z));
            Vector3F max = new Vector3F(points.Max(p => (p * matrix).X), points.Max(p => (p * matrix).Y), points.Max(p => (p * matrix).Z));
            return new BoundingBox3F(min, max);
        }
        public static BoundingBox3F CreateMerged(BoundingBox3F original, BoundingBox3F addition)
        {
            Vector3F originalMin = original.Min;
            Vector3F originalMax = original.Max;
            Vector3F additionMin = addition.Min;
            Vector3F additionMax = addition.Max;

            if (originalMin.X > additionMin.X)
            {
                originalMin.X = additionMin.X;
            }
            if (originalMin.Y > additionMin.Y)
            {
                originalMin.Y = additionMin.Y;
            }
            if (originalMin.Z > additionMin.Z)
            {
                originalMin.Z = additionMin.Z;
            }

            if (originalMax.X < additionMax.X)
            {
                originalMax.X = additionMax.X;
            }
            if (originalMax.Y < additionMax.Y)
            {
                originalMax.Y = additionMax.Y;
            }
            if (originalMax.Z < additionMax.Z)
            {
                originalMax.Z = additionMax.Z;
            }

            return new BoundingBox3F(originalMin, originalMax);
        }
        public static BoundingBox3F CreateMerged(BoundingBox3F original, Vector3F addition)
        {
            Vector3F originalMin = original.Min;
            Vector3F originalMax = original.Max;

            if (originalMin.X > addition.X)
            {
                originalMin.X = addition.X;
            }
            if (originalMin.Y > addition.Y)
            {
                originalMin.Y = addition.Y;
            }
            if (originalMin.Z > addition.Z)
            {
                originalMin.Z = addition.Z;
            }

            if (originalMax.X < addition.X)
            {
                originalMax.X = addition.X;
            }
            if (originalMax.Y < addition.Y)
            {
                originalMax.Y = addition.Y;
            }
            if (originalMax.Z < addition.Z)
            {
                originalMax.Z = addition.Z;
            }

            return new BoundingBox3F(originalMin, originalMax);
        }

        /// <summary>
        /// Compares two bounding boxes for equality.
        /// </summary>
        /// <param name="left">The first bounding box.</param>
        /// <param name="right">The second bounding box.</param>
        /// <returns>A value indicating the equality of the two boxes.</returns>
        public static bool operator ==(BoundingBox3F left, BoundingBox3F right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Compares two bounding boxes for inequality.
        /// </summary>
        /// <param name="left">The first bounding box.</param>
        /// <param name="right">The second bounding box.</param>
        /// <returns>A value indicating the inequality of the two boxes.</returns>
        public static bool operator !=(BoundingBox3F left, BoundingBox3F right)
        {
            return !(left == right);
        }

        /// <summary>
        /// Compares this instance with another bounding box for equality.
        /// </summary>
        /// <param name="other">Another bounding box.</param>
        /// <returns>A value indicating the equality of the two boxes.</returns>
        public bool Equals(BoundingBox3F other)
        {
            return Min == other.Min && Max == other.Max;
        }

        /// <summary>
        /// Compares this instance with another object for equality.
        /// </summary>
        /// <param name="obj">An object.</param>
        /// <returns>A value indicating equality between the two objects.</returns>
        public override bool Equals(object obj)
        {
            if (obj is BoundingBox3F)
                return Equals((BoundingBox3F)obj);
            else
                return false;
        }

        /// <summary>
        /// Generates a unique hashcode for this bouding box instance.
        /// </summary>
        /// <returns>A hash code.</returns>
        public override int GetHashCode()
        {
            //TODO write a better hash code
            return Min.GetHashCode() ^ Max.GetHashCode();
        }

        /// <summary>
        /// Returns a string containing the important information for this instance of <see cref="BBox3"/>.
        /// </summary>
        /// <returns>A human-readable string representation of this instance.</returns>
        public override string ToString()
        {
            return "{ Min: " + Min.ToString() + ", Max: " + Max.ToString() + " }";
        }
    }
}
