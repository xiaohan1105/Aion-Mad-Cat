using System;
using System.Collections.Generic;
using System.Text;

namespace MathCore.Geometry2D.Bounding
{
    /// <summary>
	/// A 2d axis-aligned bounding box.
	/// </summary>
    public struct BoundingBox2F : ICloneable, IEquatable<BoundingBox2F>
    {
        public Vector2F Min;
        public Vector2F Max;
        public Vector2F Extent => Max - Min;
        public Vector2F Center => (Min + Max) / 2f;

        /// <summary>
		/// Initializes a new instance of the <see cref="BoundingBox2F"/> struct.
		/// </summary>
		/// <param name="min">The minimum bounds.</param>
		/// <param name="max">The maximum bounds.</param>
        public BoundingBox2F(Vector2F min, Vector2F max)
        {
            Min = min;
            Max = max;
        }
        /// <summary>
		/// Initializes a new instance of the <see cref="BoundingBox2F"/> struct.
		/// </summary>
		/// <param name="minX">The minimum on the X axis.</param>
		/// <param name="minY">The minimum on the Y axis.</param>
		/// <param name="minZ">The minimum on the Z axis.</param>
		/// <param name="maxX">The maximum on the X axis.</param>
		/// <param name="maxY">The maximum on the Y axis.</param>
		/// <param name="maxZ">The maximum on the Z axis.</param>
		public BoundingBox2F(float minX, float minY, float maxX, float maxY)
        {
            Min = new Vector2F();
            Min.X = minX;
            Min.Y = minY;

            Max = new Vector2F();
            Max.X = maxX;
            Max.Y = maxY;
        }
        public BoundingBox2F(BoundingBox2F box) : this(box.Min, box.Max)
        {
        }
        /// <summary>
		/// Checks whether two boudning boxes are intersecting.
		/// </summary>
		/// <param name="a">The first bounding box.</param>
		/// <param name="b">The second bounding box.</param>
		/// <returns>A value indicating whether the two bounding boxes are overlapping.</returns>
		public static bool Overlapping(ref BoundingBox2F a, ref BoundingBox2F b)
        {
            return !(a.Min.X > b.Max.X || a.Max.X < b.Min.X
                || a.Min.Y > b.Max.Y || a.Max.Y < b.Min.Y);
        }
        /// <summary>
		/// Determines whether a bounding box is valid. Validity consists of having no NaN values and the Min vector
		/// to be less than the Max vector on all axes.
		/// </summary>
		/// <param name="b">The bounding box to validate.</param>
		/// <returns>A value indicating whether the bounding box is valid.</returns>
		public static bool IsValid(ref BoundingBox2F b)
        {
            //None of the values can be NaN.
            if (float.IsNaN(b.Min.X) ||
                float.IsNaN(b.Min.Y) ||
                float.IsNaN(b.Max.X) ||
                float.IsNaN(b.Max.Y))
                return false;

            //The min must be less than the max on all axes.
            if (b.Min.X > b.Max.X ||
                b.Min.Y > b.Max.Y)
                return false;

            return true;
        }
        public bool Inside(Vector2F point)
        {
            return Min.X <= point.X && Max.X >= point.X && Min.Y <= point.Y && Max.Y >= point.Y;
        }
        public bool Intersects(BoundingBox2F box)
        {
            return Inside(box.Min) && Inside(box.Max);
        }
        public object Clone()
        {
            return new BoundingBox2F(Min, Max);
        }
        public static BoundingBox2F CreateMerged(BoundingBox2F original, BoundingBox2F addition)
        {
            Vector2F originalMin = original.Min;
            Vector2F originalMax = original.Max;
            Vector2F additionMin = addition.Min;
            Vector2F additionMax = addition.Max;

            if (originalMin.X > additionMin.X)
            {
                originalMin.X = additionMin.X;
            }
            if (originalMin.Y > additionMin.Y)
            {
                originalMin.Y = additionMin.Y;
            }

            if (originalMax.X < additionMax.X)
            {
                originalMax.X = additionMax.X;
            }
            if (originalMax.Y < additionMax.Y)
            {
                originalMax.Y = additionMax.Y;
            }

            return new BoundingBox2F(originalMin, originalMax);
        }

        /// <summary>
        /// Compares two bounding boxes for equality.
        /// </summary>
        /// <param name="left">The first bounding box.</param>
        /// <param name="right">The second bounding box.</param>
        /// <returns>A value indicating the equality of the two boxes.</returns>
        public static bool operator ==(BoundingBox2F left, BoundingBox2F right)
        {
            return left.Equals(right);
        }

        /// <summary>
        /// Compares two bounding boxes for inequality.
        /// </summary>
        /// <param name="left">The first bounding box.</param>
        /// <param name="right">The second bounding box.</param>
        /// <returns>A value indicating the inequality of the two boxes.</returns>
        public static bool operator !=(BoundingBox2F left, BoundingBox2F right)
        {
            return !(left == right);
        }

        /// <summary>
        /// Compares this instance with another bounding box for equality.
        /// </summary>
        /// <param name="other">Another bounding box.</param>
        /// <returns>A value indicating the equality of the two boxes.</returns>
        public bool Equals(BoundingBox2F other)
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
            if (obj is BoundingBox2F)
                return Equals((BoundingBox2F)obj);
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
