using MathCore.Bounding.Collison;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;

namespace MathCore.Geometry3D.Bounding
{
    /// <summary>
	/// A 3d axis-aligned bounding box.
	/// </summary>
    public struct BoundingBox3D : ICloneable, ICollidable, IEquatable<BoundingBox3D>
    {
        public Vector3D Min;
        public Vector3D Max;
        public Vector3D Extent => Max - Min;
        public Vector3D Center => (Min + Max) / 2f;

        /// <summary>
		/// Initializes a new instance of the <see cref="BoundingBox3D"/> struct.
		/// </summary>
		/// <param name="min">The minimum bounds.</param>
		/// <param name="max">The maximum bounds.</param>
        public BoundingBox3D(Vector3D min, Vector3D max)
        {
            Min = min;
            Max = max;
        }
        /// <summary>
		/// Initializes a new instance of the <see cref="BoundingBox3D"/> struct.
		/// </summary>
		/// <param name="minX">The minimum on the X axis.</param>
		/// <param name="minY">The minimum on the Y axis.</param>
		/// <param name="minZ">The minimum on the Z axis.</param>
		/// <param name="maxX">The maximum on the X axis.</param>
		/// <param name="maxY">The maximum on the Y axis.</param>
		/// <param name="maxZ">The maximum on the Z axis.</param>
		public BoundingBox3D(double minX, double minY, double minZ, double maxX, double maxY, double maxZ)
        {
            Min = new Vector3D();
            Min.X = minX;
            Min.Y = minY;
            Min.Z = minZ;

            Max = new Vector3D();
            Max.X = maxX;
            Max.Y = maxY;
            Max.Z = maxZ;
        }
        public BoundingBox3D(BoundingBox3D box) : this(box.Min, box.Max)
        {
        }
        /// <summary>
		/// Checks whether two boudning boxes are intersecting.
		/// </summary>
		/// <param name="a">The first bounding box.</param>
		/// <param name="b">The second bounding box.</param>
		/// <returns>A value indicating whether the two bounding boxes are overlapping.</returns>
		public static bool Overlapping(ref BoundingBox3D a, ref BoundingBox3D b)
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
		public static bool IsValid(ref BoundingBox3D b)
        {
            //None of the values can be NaN.
            if (double.IsNaN(b.Min.X) ||
                double.IsNaN(b.Min.Y) ||
                double.IsNaN(b.Min.Z) ||
                double.IsNaN(b.Max.X) ||
                double.IsNaN(b.Max.Y) ||
                double.IsNaN(b.Max.Z))
                return false;

            //The min must be less than the max on all axes.
            if (b.Min.X > b.Max.X ||
                b.Min.Y > b.Max.Y ||
                b.Min.Z > b.Max.Z)
                return false;

            return true;
        }
        public bool Inside(Vector3D point)
        {
            return Min.X <= point.X && Max.X >= point.X && Min.Y <= point.Y && Max.Y >= point.Y && Min.Z <= point.Z && Max.Z >= point.Z;
        }
        public bool Inside(Ray3D ray)
        {
            return Inside(ray.Origin) || Inside(ray.Direction);
        }
        public bool Intersects(BoundingBox3D box)
        {
            return Inside(box.Min) && Inside(box.Max);
        }
        public bool Intersects(Ray3D ray)
        {
            Vector3D point1, point2;
            return Intersects(ray, out point1, out point2);
        }
        public bool Intersects(Ray3D ray, out Vector3D point1, out Vector3D point2)
        {
            point1 = default; point2 = default;

            Vector3D rayDir = ray.Direction - ray.Origin;
            double tmp;

            /* X */
            double txMin = (Min.X - ray.Origin.X) / rayDir.X;
            double txMax = (Max.X - ray.Origin.X) / rayDir.X;
            if (txMax < txMin) { tmp = txMax; txMax = txMin; txMin = tmp; }

            /* Y */
            double tyMin = (Min.Y - ray.Origin.Y) / rayDir.Y;
            double tyMax = (Max.Y - ray.Origin.Y) / rayDir.Y;
            if (tyMax < tyMin) { tmp = tyMax; tyMax = tyMin; tyMin = tmp; }

            /* Z */
            double tzMin = (Min.Z - ray.Origin.Z) / rayDir.Z;
            double tzMax = (Max.Z - ray.Origin.Z) / rayDir.Z;
            if (tzMax < tzMin) { tmp = tzMax; tzMax = tzMin; tzMin = tmp; }

            double tMin = txMin > tyMin ? txMin : tyMin; //Get Greatest Min
            double tMax = txMax < tyMax ? txMax : tyMax; //Get Smallest Max

            if (txMin > tyMax || tyMin > txMax) return false;

            if (tMin > tzMax || tzMin > tMax) return false;

            if (tzMin > tMin) tMin = tzMin;
            if (tzMax < tMax) tMax = tzMax;

            bool result = false;

            point1 = rayDir * tMin + ray.Origin;
            point2 = rayDir * tMax + ray.Origin;

            var point1Dir = point1 - ray.Origin;
            var point2Dir = point2 - ray.Origin;

            if (rayDir.X < 0 == point1Dir.X < 0 && rayDir.Y < 0 == point1Dir.Y < 0 && rayDir.Z < 0 == point1Dir.Z < 0 && point1Dir.GetLength() <= ray.Limit)
            {
                result = true;
            }
            else
            {
                point1 = default;
            }
            if (rayDir.X < 0 == point2Dir.X < 0 && rayDir.Y < 0 == point2Dir.Y < 0 && rayDir.Z < 0 == point2Dir.Z < 0 && point2Dir.GetLength() <= ray.Limit)
            {
                result = true;
            }
            else
            {
                point2 = default;
            }

            return result;
            //Vector3D dir = ray.Direction - ray.Origin;
            //Vector3D dirInv = 1 / dir;
            //bool[] b = new bool[] { dirInv.X < 0, dirInv.Y < 0, dirInv.Z < 0 };//True max, False min
            //double tMin, tMax, min, max;

            ////X Axis ---------------------------
            //tMin = ((b[0] ? Max.X : Min.X) - ray.Origin.X) * dirInv.X;
            //tMax = ((b[0] ? Min.X : Max.X) - ray.Origin.X) * dirInv.X;

            ////Y Axis ---------------------------
            //min = ((b[1] ? Max.Y : Min.Y) - ray.Origin.Y) * dirInv.Y;
            //max = ((b[1] ? Min.Y : Max.Y) - ray.Origin.Y) * dirInv.Y;

            //if (max < tMin || min > tMax) return false; //if it criss crosses, its a miss
            //if (min > tMin) tMin = min; //Get the greatest min
            //if (max < tMax) tMax = max; //Get the smallest max

            ////Z Axis ---------------------------
            //min = (b[2] ? Max.Z : Min.Z - ray.Origin.Z) * dirInv.Z;
            //max = (b[2] ? Min.Z : Max.Z - ray.Origin.Z) * dirInv.Z;

            //if (max < tMin || min > tMax) return false; //if criss crosses, its a miss
            //if (min > tMin) tMin = min; //Get the greatest min
            //if (max < tMax) tMax = max; //Get the smallest max

            //point = Vector3D.Multiply(dir, tMin) + ray.Origin;
            //return true;
        }
        public bool Intersects(Vector3D v1, Vector3D v2, Vector3D v3)
        {
            Vector3D center = Center;
            Vector3D extent = Extent;

            // This is the fastest branch on Sun
            // move everything so that the boxcenter is in (0,0,0)
            Vector3D tmp0 = v1 - center, tmp1 = v2 - center, tmp2 = v3 - center;
            // compute triangle edges
            Vector3D e0 = tmp1 - tmp0, e1 = tmp2 - tmp1, e2 = tmp0 - tmp2;

            // Bullet 3:
            // test the 9 tests first (this was faster)
            double min, max;
            double p0, p1, p2, rad;
            double fex = Math.Abs(e0.X);
            double fey = Math.Abs(e0.Y);
            double fez = Math.Abs(e0.Z);

            // AXISTEST_X01(e0[Z], e0[Y], fez, fey);
            p0 = e0.Z * tmp0.Y - e0.Y * tmp0.Z;
            p2 = e0.Z * tmp2.Y - e0.Y * tmp2.Z;
            min = Math.Min(p0, p2);
            max = Math.Max(p0, p2);
            rad = fez * extent.Y + fey * extent.Z;
            if (min > rad || max < -rad)
            {
                return false;
            }

            // AXISTEST_Y02(e0[Z], e0[X], fez, fex);
            p0 = -e0.Z * tmp0.X + e0.X * tmp0.Z;
            p2 = -e0.Z * tmp2.X + e0.X * tmp2.Z;
            min = Math.Min(p0, p2);
            max = Math.Max(p0, p2);
            rad = fez * extent.X + fex * extent.Z;
            if (min > rad || max < -rad)
            {
                return false;
            }

            // AXISTEST_Z12(e0[Y], e0[X], fey, fex);
            p1 = e0.Y * tmp1.X - e0.X * tmp1.Y;
            p2 = e0.Y * tmp2.X - e0.X * tmp2.Y;
            min = Math.Min(p1, p2);
            max = Math.Max(p1, p2);
            rad = fey * extent.X + fex * extent.Y;
            if (min > rad || max < -rad)
            {
                return false;
            }

            fex = Math.Abs(e1.X);
            fey = Math.Abs(e1.Y);
            fez = Math.Abs(e1.Z);

            // AXISTEST_X01(e1[Z], e1[Y], fez, fey);
            p0 = e1.Z * tmp0.Y - e1.Y * tmp0.Z;
            p2 = e1.Z * tmp2.Y - e1.Y * tmp2.Z;
            min = Math.Min(p0, p2);
            max = Math.Max(p0, p2);
            rad = fez * extent.Y + fey * extent.Z;
            if (min > rad || max < -rad)
            {
                return false;
            }

            // AXISTEST_Y02(e1[Z], e1[X], fez, fex);
            p0 = -e1.Z * tmp0.X + e1.X * tmp0.Z;
            p2 = -e1.Z * tmp2.X + e1.X * tmp2.Z;
            min = Math.Min(p0, p2);
            max = Math.Max(p0, p2);
            rad = fez * extent.X + fex * extent.Z;
            if (min > rad || max < -rad)
            {
                return false;
            }

            // AXISTEST_Z0(e1[Y], e1[X], fey, fex);
            p0 = e1.Y * tmp0.X - e1.X * tmp0.Y;
            p1 = e1.Y * tmp1.X - e1.X * tmp1.Y;
            min = Math.Min(p0, p1);
            max = Math.Max(p0, p1);
            rad = fey * extent.X + fex * extent.Y;
            if (min > rad || max < -rad)
            {
                return false;
            }
            //
            fex = Math.Abs(e2.X);
            fey = Math.Abs(e2.Y);
            fez = Math.Abs(e2.Z);

            // AXISTEST_X2(e2[Z], e2[Y], fez, fey);
            p0 = e2.Z * tmp0.Y - e2.Y * tmp0.Z;
            p1 = e2.Z * tmp1.Y - e2.Y * tmp1.Z;
            min = Math.Min(p0, p1);
            max = Math.Max(p0, p1);
            rad = fez * extent.Y + fey * extent.Z;
            if (min > rad || max < -rad)
            {
                return false;
            }

            // AXISTEST_Y1(e2[Z], e2[X], fez, fex);
            p0 = -e2.Z * tmp0.X + e2.X * tmp0.Z;
            p1 = -e2.Z * tmp1.X + e2.X * tmp1.Z;
            min = Math.Min(p0, p1);
            max = Math.Max(p0, p1);
            rad = fez * extent.X + fex * extent.Y;
            if (min > rad || max < -rad)
            {
                return false;
            }

            // AXISTEST_Z12(e2[Y], e2[X], fey, fex);
            p1 = e2.Y * tmp1.X - e2.X * tmp1.Y;
            p2 = e2.Y * tmp2.X - e2.X * tmp2.Y;
            min = Math.Min(p1, p2);
            max = Math.Max(p1, p2);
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
            Vector3D minMax = new Vector3D();

            // test in X-direction
            minMax = new Vector3D(tmp0.X, tmp0.X, tmp0.X);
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
            minMax = new Vector3D(tmp0.Y, tmp0.Y, tmp0.Y);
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
            minMax = new Vector3D(tmp0.Z, tmp0.Z, tmp0.Z);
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
            Vector3D tmp = Vector3D.CrossProduct(v2 - v1, v3 - v1);
            tmp.Normalize();
            Plane p = new Plane();
            p.Normal = new Vector3((float)tmp.X, (float)tmp.Y, (float)tmp.Z);
            p.D = Vector3.Dot(p.Normal, new Vector3((float)v1.X, (float)v1.Y, (float)v1.Z));
            double radius = Math.Abs(extent.X * p.Normal.X) + Math.Abs(extent.Y * p.Normal.Y) + Math.Abs(extent.Z * p.Normal.Z);
            double distance = Vector3.Dot(p.Normal, new Vector3((float)center.X, (float)center.Y, (float)center.Z)) - p.D;
            if (distance < -radius)
            {
                return false;
            }
            return true;
        }

        public bool Inside(Polygon3D polygon)
        {
            foreach (var point in polygon.Points)
            {
                if (Inside(point)) return true;
            }
            return false;
        }

        public int CollideWith(ICollidable other, ref CollisionResults results)
        {
            if (other is Ray3D)
            {
                return CollideWithRay((Ray3D)other, ref results);
            }
            else if (other is Triangle3D)
            {
                Triangle3D t = (Triangle3D)other;
                if (Intersects(t.Point0, t.Point1, t.Point2))
                {
                    CollisionResult r = new CollisionResult();
                    results.AddCollison(r);
                    return 1;
                }
            }
            return 0;
        }
        private int CollideWithRay(Ray3D ray, ref CollisionResults results)
        {
            Vector3D point1, point2;
            if (Intersects(ray, out point1, out point2))
            {
                results.AddCollison(new CollisionResult(new Vector3F((float)point1.X, (float)point1.Y, (float)point1.Z), (float)(point1 - ray.Origin).GetLength()));
                results.AddCollison(new CollisionResult(new Vector3F((float)point2.X, (float)point2.Y, (float)point2.Z), (float)(point2 - ray.Origin).GetLength()));
                return 2;
            }
            return 0;
        }
        public object Clone()
        {
            return new BoundingBox3D(Min, Max);
        }
        public static BoundingBox3D CreateFromPoints(IEnumerable<Vector3D> points)
        {
            Vector3D min = new Vector3D(points.Min(p => p.X), points.Min(p => p.Y), points.Min(p => p.Z));
            Vector3D max = new Vector3D(points.Max(p => p.X), points.Max(p => p.Y), points.Max(p => p.Z));
            return new BoundingBox3D(min, max);
        }
        public static BoundingBox3D CreateFromPoints(IEnumerable<Vector3D> points, Matrix4D matrix)
        {
            Vector3D min = new Vector3D(points.Min(p => (p * matrix).X), points.Min(p => (p * matrix).Y), points.Min(p => (p * matrix).Z));
            Vector3D max = new Vector3D(points.Max(p => (p * matrix).X), points.Max(p => (p * matrix).Y), points.Max(p => (p * matrix).Z));
            return new BoundingBox3D(min, max);
        }
        public static BoundingBox3D CreateMerged(BoundingBox3D original, BoundingBox3D addition)
        {
            Vector3D originalMin = original.Min;
            Vector3D originalMax = original.Max;
            Vector3D additionMin = addition.Min;
            Vector3D additionMax = addition.Max;

            Vector3D min = originalMin;
            Vector3D max = originalMax;

            if (min.X > additionMin.X)
            {
                min.X = additionMin.X;
            }
            if (min.Y > additionMin.Y)
            {
                min.Y = additionMin.Y;
            }
            if (min.Z > additionMin.Z)
            {
                min.Z = additionMin.Z;
            }

            if (max.X < additionMax.X)
            {
                max.X = additionMax.X;
            }
            if (max.Y < additionMax.Y)
            {
                max.Y = additionMax.Y;
            }
            if (max.Z < additionMax.Z)
            {
                max.Z = additionMax.Z;
            }

            return new BoundingBox3D(min, max);
        }

        /// <summary>
        /// Compares two bounding boxes for equality.
        /// </summary>
        /// <param name="left">The first bounding box.</param>
        /// <param name="right">The second bounding box.</param>
        /// <returns>A value indicating the equality of the two boxes.</returns>
        public static bool operator ==(BoundingBox3D left, BoundingBox3D right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Compares two bounding boxes for inequality.
        /// </summary>
        /// <param name="left">The first bounding box.</param>
        /// <param name="right">The second bounding box.</param>
        /// <returns>A value indicating the inequality of the two boxes.</returns>
        public static bool operator !=(BoundingBox3D left, BoundingBox3D right)
        {
            return !(left == right);
        }

        /// <summary>
        /// Compares this instance with another bounding box for equality.
        /// </summary>
        /// <param name="other">Another bounding box.</param>
        /// <returns>A value indicating the equality of the two boxes.</returns>
        public bool Equals(BoundingBox3D other)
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
            if (obj is BoundingBox3D)
                return Equals((BoundingBox3D)obj);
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
