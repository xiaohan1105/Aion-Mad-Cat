using MathCore.Bounding.Collison;
using MathCore.Geometry2D;
using MathCore.Geometry3D.Bounding;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace MathCore.Geometry3D
{
    /// <summary>
    /// Represents a trianlge in 3D space.
    /// </summary>
    /// <remarks>
    /// A <i>triangle</i> is determined by three noncollinear points P0, P1, P2.
    /// </remarks>
    [Serializable]
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    [TypeConverter(typeof(Triangle3FConverter))]
    public struct Triangle3F : ICloneable, ICollidable
    {
        public Vector3F Point0, Point1, Point2;

        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="Triangle3F"/> class.
        /// </summary>
        /// <param name="p0">A <see cref="Vector3F"/> instance.</param>
        /// <param name="p1">A <see cref="Vector3F"/> instance.</param>
        /// <param name="p2">A <see cref="Vector3F"/> instance.</param>
        public Triangle3F(Vector3F p0, Vector3F p1, Vector3F p2)
        {
            Point0 = p0;
            Point1 = p1;
            Point2 = p2;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Triangle3F"/> class using a given Triangle.
        /// </summary>
        /// <param name="triangle">A <see cref="Triangle3F"/> instance.</param>
        public Triangle3F(Triangle3F triangle)
        {
            Point0 = triangle.Point0;
            Point1 = triangle.Point1;
            Point2 = triangle.Point2;
        }
        #endregion

        #region ICloneable Members
        /// <summary>
        /// Creates an exact copy of this <see cref="Triangle3F"/> object.
        /// </summary>
        /// <returns>The <see cref="Triangle3F"/> object this method creates, cast as an object.</returns>
        object ICloneable.Clone()
        {
            return new Triangle3F(this);
        }
        /// <summary>
        /// Creates an exact copy of this <see cref="Triangle3F"/> object.
        /// </summary>
        /// <returns>The <see cref="Triangle3F"/> object this method creates.</returns>
        public Triangle3F Clone()
        {
            return new Triangle3F(this);
        }
        #endregion

        #region ICollidable Members
        public int CollideWith(ICollidable other, ref CollisionResults results)
        {
            return other.CollideWith(this, ref results);
        }
        #endregion

        #region Public Static Parse Methods
        /// <summary>
        /// Converts the specified string to its <see cref="Triangle3F"/> equivalent.
        /// </summary>
        /// <param name="value">A string representation of a <see cref="Triangle3F"/></param>
        /// <returns>A <see cref="Triangle3F"/> that represents the vector specified by the <paramref name="value"/> parameter.</returns>
        public static Triangle3F Parse(string value)
        {
            Regex r = new Regex(@"\((?<p1>\([^\)]*\)), (?<p2>\([^\)]*\)), (?<p3>\([^\)]*\))\)", RegexOptions.None);
            Match m = r.Match(value);
            if (m.Success)
            {
                return new Triangle3F(
                    Vector3F.Parse(m.Result("${p1}")),
                    Vector3F.Parse(m.Result("${p2}")),
                    Vector3F.Parse(m.Result("${p3}"))
                    );
            }
            else
            {
                throw new ParseException("Unsuccessful Match.");
            }
        }
        #endregion

        #region System.Object Overrides
        /// <summary>
        /// Returns the hashcode for this instance.
        /// </summary>
        /// <returns>A 32-bit signed integer hash code.</returns>
        public override int GetHashCode()
        {
            return Point0.GetHashCode() ^ Point1.GetHashCode() ^ Point2.GetHashCode();
        }
        /// <summary>
        /// Returns a value indicating whether this instance is equal to
        /// the specified object.
        /// </summary>
        /// <param name="obj">An object to compare to this instance.</param>
        /// <returns><see langword="true"/> if <paramref name="obj"/> is a <see cref="Triangle3F"/> and has the same values as this instance; otherwise, <see langword="false"/>.</returns>
        public override bool Equals(object obj)
        {
            if (obj is Triangle3F)
            {
                Triangle3F t = (Triangle3F)obj;
                return Point0 == t.Point0 && Point1 == t.Point1 && Point2 == t.Point2;
            }
            return false;
        }
        /// <summary>
        /// Returns a string representation of this object.
        /// </summary>
        /// <returns>A string representation of this object.</returns>
        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, "({0}, {1}, {2})", Point0, Point1, Point2);
        }
        #endregion
        
        /// <summary>
        /// Gets a value idicating the triangle's vertices ordering.
        /// </summary>
        public Ordering Ordering
        {
            get
            {
                Matrix3F m = new Matrix3F
                    (1, 1, 1,
                    Point0.X, Point1.X, Point2.X,
                    Point0.Y, Point1.Y, Point2.Y);

                float det = m.GetDeterminant();
                if (det > 0)
                    return Ordering.Counterclockwise;
                else if (det < 0)
                    return Ordering.Clockwise;
                else
                    return Ordering.None;
            }
        }

        #region Public Methods
        /// <summary>
        /// Calculates the signed area of the triangle.
        /// </summary>
        /// <returns>Returns the singed area of the triangle.</returns>
        /// <remarks>
        /// Given a trianlge represented by P0, P1, P2 where Pi = (xi, yi) the 
        /// signed area of the triangle is calculated using the following formula:
        ///							|1	1	1 |	
        /// Area(P0,P1,P2) = 0.5*det|x0	x1	x2| = 0.5 * ((x1-x0)(y2-y0) - (x2-x0)(y1-y0))
        ///							|y0	y1	y2|
        /// </remarks>
        public float GetArea()
        {
            return 0.5f * ((Point1.X - Point0.X) * (Point2.Y - Point0.Y)) - (Point2.X - Point0.X) * (Point1.Y - Point0.Y);
        }
        /// <summary>
		/// Calculates the bounding box of a triangle.
		/// </summary>
		/// <param name="tri">A triangle.</param>
		/// <returns>The triangle's bounding box.</returns>
		public static BoundingBox3F GetBoundingBox(Triangle3F tri)
        {
            BoundingBox3F b;
            GetBoundingBox(ref tri, out b);
            return b;
        }

        /// <summary>
        /// Calculates the bounding box of a triangle.
        /// </summary>
        /// <param name="tri">A triangle.</param>
        /// <param name="bbox">The triangle's bounding box.</param>
        public static void GetBoundingBox(ref Triangle3F tri, out BoundingBox3F bbox)
        {
            GetBoundingBox(ref tri.Point0, ref tri.Point1, ref tri.Point2, out bbox);
        }

        /// <summary>
        /// Calculates the bounding box of a triangle from its vertices.
        /// </summary>
        /// <param name="a">The first vertex.</param>
        /// <param name="b">The second vertex.</param>
        /// <param name="c">The third vertex.</param>
        /// <param name="bbox">The bounding box between the points.</param>
        public static void GetBoundingBox(ref Vector3F a, ref Vector3F b, ref Vector3F c, out BoundingBox3F bbox)
        {
            Vector3F min = a, max = a;

            if (b.X < min.X) min.X = b.X;
            if (b.Y < min.Y) min.Y = b.Y;
            if (b.Z < min.Z) min.Z = b.Z;
            if (c.X < min.X) min.X = c.X;
            if (c.Y < min.Y) min.Y = c.Y;
            if (c.Z < min.Z) min.Z = c.Z;

            if (b.X > max.X) max.X = b.X;
            if (b.Y > max.Y) max.Y = b.Y;
            if (b.Z > max.Z) max.Z = b.Z;
            if (c.X > max.X) max.X = c.X;
            if (c.Y > max.Y) max.Y = c.Y;
            if (c.Z > max.Z) max.Z = c.Z;

            bbox.Min = min;
            bbox.Max = max;
        }

        /// <summary>
        /// Gets the area of the triangle projected onto the XZ-plane.
        /// </summary>
        /// <param name="a">The first point.</param>
        /// <param name="b">The second point.</param>
        /// <param name="c">The third point.</param>
        /// <param name="area">The calculated area.</param>
        public static void Area2D(ref Vector3F a, ref Vector3F b, ref Vector3F c, out float area)
        {
            float abx = b.X - a.X;
            float abz = b.Z - a.Z;
            float acx = c.X - a.X;
            float acz = c.Z - a.Z;
            area = acx * abz - abx * acz;
        }

        /// <summary>
        /// Gets the area of the triangle projected onto the XZ-plane.
        /// </summary>
        /// <param name="a">The first point.</param>
        /// <param name="b">The second point.</param>
        /// <param name="c">The third point.</param>
        /// <returns>The calculated area.</returns>
        public static float Area2D(Vector3F a, Vector3F b, Vector3F c)
        {
            float result;
            Area2D(ref a, ref b, ref c, out result);
            return result;
        }
        public Vector3F[] ToArray()
        {
            return new Vector3F[] { Point0, Point1, Point2 };
        }
        #endregion

        #region Comparison Operators
        /// <summary>
        /// Tests whether two specified triangles are equal.
        /// </summary>
        /// <param name="left">A <see cref="Triangle3F"/> instance.</param>
        /// <param name="right">A <see cref="Triangle3F"/> instance.</param>
        /// <returns><see langword="true"/> if the two triangles are equal; otherwise, <see langword="false"/>.</returns>
        public static bool operator ==(Triangle3F left, Triangle3F right)
        {
            return Equals(left, right);
        }
        /// <summary>
        /// Tests whether two specified triangles are not equal.
        /// </summary>
        /// <param name="left">A <see cref="Triangle3F"/> instance.</param>
        /// <param name="right">A <see cref="Triangle3F"/> instance.</param>
        /// <returns><see langword="true"/> if the two triangles are not equal; otherwise, <see langword="false"/>.</returns>
        public static bool operator !=(Triangle3F left, Triangle3F right)
        {
            return !Equals(left, right);
        }
        #endregion

        #region Array Indexing Operator
        /// <summary>
        /// Indexer ( [P0, P1, P2] ).
        /// </summary>
        public Vector3F this[int index]
        {
            get
            {
                switch (index)
                {
                    case 0: return Point0;
                    case 1: return Point1;
                    case 2: return Point2;
                    default:
                        throw new IndexOutOfRangeException();
                }
            }
            set
            {
                switch (index)
                {
                    case 0: Point0 = value; break;
                    case 1: Point1 = value; break;
                    case 2: Point2 = value; break;
                    default:
                        throw new IndexOutOfRangeException();
                }
            }
        }
        #endregion
    }

    #region TriangleConverter class
    /// <summary>
    /// Converts a <see cref="Triangle3F"/> to and from string representation.
    /// </summary>
    public class Triangle3FConverter : ExpandableObjectConverter
    {
        /// <summary>
        /// Returns whether this converter can convert an object of the given type to the type of this converter, using the specified context.
        /// </summary>
        /// <param name="context">An <see cref="ITypeDescriptorContext"/> that provides a format context.</param>
        /// <param name="sourceType">A <see cref="Type"/> that represents the type you want to convert from.</param>
        /// <returns><b>true</b> if this converter can perform the conversion; otherwise, <b>false</b>.</returns>
        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
        {
            if (sourceType == typeof(string))
                return true;

            return base.CanConvertFrom(context, sourceType);
        }
        /// <summary>
        /// Returns whether this converter can convert the object to the specified type, using the specified context.
        /// </summary>
        /// <param name="context">An <see cref="ITypeDescriptorContext"/> that provides a format context.</param>
        /// <param name="destinationType">A <see cref="Type"/> that represents the type you want to convert to.</param>
        /// <returns><b>true</b> if this converter can perform the conversion; otherwise, <b>false</b>.</returns>
        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
        {
            if (destinationType == typeof(string))
                return true;

            return base.CanConvertTo(context, destinationType);
        }
        /// <summary>
        /// Converts the given value object to the specified type, using the specified context and culture information.
        /// </summary>
        /// <param name="context">An <see cref="ITypeDescriptorContext"/> that provides a format context.</param>
        /// <param name="culture">A <see cref="CultureInfo"/> object. If a null reference (Nothing in Visual Basic) is passed, the current culture is assumed.</param>
        /// <param name="value">The <see cref="object"/> to convert.</param>
        /// <param name="destinationType">The Type to convert the <paramref name="value"/> parameter to.</param>
        /// <returns>An <see cref="object"/> that represents the converted value.</returns>
        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType == typeof(string) && value is Triangle3F)
            {
                Triangle3F r = (Triangle3F)value;
                return r.ToString();
            }

            return base.ConvertTo(context, culture, value, destinationType);
        }
        /// <summary>
        /// Converts the given object to the type of this converter, using the specified context and culture information.
        /// </summary>
        /// <param name="context">An <see cref="ITypeDescriptorContext"/> that provides a format context.</param>
        /// <param name="culture">The <see cref="CultureInfo"/> to use as the current culture. </param>
        /// <param name="value">The <see cref="object"/> to convert.</param>
        /// <returns>An <see cref="object"/> that represents the converted value.</returns>
        /// <exception cref="ParseException">Failed parsing from string.</exception>
        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            if (value.GetType() == typeof(string))
            {
                return Triangle3F.Parse((string)value);
            }

            return base.ConvertFrom(context, culture, value);
        }
    }
    #endregion
}
