#region Sharp3D.Math, Copyright(C) 2004 Eran Kampf, Licensed under LGPL.
//	Sharp3D.Math math library
//	Copyright (C) 2003-2004  
//	Eran Kampf
//	eran@ekampf.com
//	http://www.ekampf.com
//
//	This library is free software; you can redistribute it and/or
//	modify it under the terms of the GNU Lesser General Public
//	License as published by the Free Software Foundation; either
//	version 2.1 of the License, or (at your option) any later version.
//
//	This library is distributed in the hope that it will be useful,
//	but WITHOUT ANY WARRANTY; without even the implied warranty of
//	MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the GNU
//	Lesser General Public License for more details.
//
//	You should have received a copy of the GNU Lesser General Public
//	License along with this library; if not, write to the Free Software
//	Foundation, Inc., 59 Temple Place, Suite 330, Boston, MA  02111-1307  USA
#endregion
#region Using directives

using MathCore.Bounding.Collison;
using MathCore.Geometry3D.Bounding;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Text.RegularExpressions;


#endregion

namespace MathCore.Geometry3D
{
    /// <summary>
    /// Source: https://github.com/treeDiM/Sharp3D.Math
    /// Represents a ray in 3D space.
    /// </summary>
    /// <remarks>
    /// A ray is R(t) = Origin + t * Direction where t>=0. The Direction isnt necessarily of unit length.
    /// </remarks>
    [Serializable]
    [TypeConverter(typeof(RayConverter))]
    public struct Ray3F : ICloneable, ICollidable
    {
        #region Private Fields
        private Vector3F _origin;
        private Vector3F _direction;
        private float _limit;
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="Ray3F"/> class using given origin and direction vectors.
        /// </summary>
        /// <param name="origin">Ray's origin point.</param>
        /// <param name="direction">Ray's direction vector.</param>
        public Ray3F(Vector3F origin, Vector3F direction, float limit = float.PositiveInfinity)
        {
            _origin = origin;
            _direction = direction;
            _limit = limit;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Ray3F"/> class using given ray.
        /// </summary>
        /// <param name="ray">A <see cref="Ray3F"/> instance to assign values from.</param>
        public Ray3F(Ray3F ray)
        {
            _origin = ray.Origin;
            _direction = ray.Direction;
            _limit = ray.Limit;
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets or sets the ray's origin.
        /// </summary>
        public Vector3F Origin
        {
            get { return _origin; }
            set { _origin = value; }
        }
        /// <summary>
        /// Gets or sets the ray's direction vector.
        /// </summary>
        public Vector3F Direction
        {
            get { return _direction; }
            set { _direction = value; }
        }
        public float Limit
        {
            get { return _limit; }
            set { _limit = value; }
        }
        #endregion

        #region ICloneable Members
        /// <summary>
        /// Creates an exact copy of this <see cref="Ray3F"/> object.
        /// </summary>
        /// <returns>The <see cref="Ray3F"/> object this method creates, cast as an object.</returns>
        object ICloneable.Clone()
        {
            return new Ray3F(this);
        }
        /// <summary>
        /// Creates an exact copy of this <see cref="Ray3F"/> object.
        /// </summary>
        /// <returns>The <see cref="Ray3F"/> object this method creates.</returns>
        public Ray3F Clone()
        {
            return new Ray3F(this);
        }
        #endregion

        #region ICollidable Members
        public int CollideWith(ICollidable other, ref CollisionResults results)
        {
            if (other is BoundingBox3F)
            {
                return ((BoundingBox3F)other).CollideWith(other, ref results);
            }
            else if (other is Triangle3F)
            {
                Vector3F point;
                if(IntersectMethods.Intersect(this, (Triangle3F)other, out point))
                {
                    results.AddCollison(new CollisionResult(point, (Origin - point).Length));
                    return 1;
                }
            }
            return 0;
        }
        #endregion

        #region Public Static Parse Methods
        /// <summary>
        /// Converts the specified string to its <see cref="Ray3F"/> equivalent.
        /// </summary>
        /// <param name="s">A string representation of a <see cref="Ray3F"/></param>
        /// <returns>A <see cref="Ray3F"/> that represents the vector specified by the <paramref name="s"/> parameter.</returns>
        public static Ray3F Parse(string s)
        {
            Regex r = new Regex(@"\((?<origin>\([^\)]*\)), (?<direction>\([^\)]*\))\), (?<limit>[^\)])", RegexOptions.None);
            Match m = r.Match(s);
            if (m.Success)
            {
                return new Ray3F(
                    Vector3F.Parse(m.Result("${origin}")),
                    Vector3F.Parse(m.Result("${direction}")),
                    float.Parse(m.Result("${limit}"))
                    );
            }
            else
            {
                throw new ParseException("Unsuccessful Match.");
            }
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Gets a point on the ray.
        /// </summary>
        /// <param name="t"></param>
        /// <returns></returns>
        public Vector3F GetPointOnRay(float t)
        {
            return Origin + Direction * t;
        }

        public BoundingBox3F GetBoundingBox()
        {
            var d = Vector3F.Normalize(Direction) * Limit + Origin;

            float x1 = Math.Min(Origin.X, d.X);
            float x2 = Math.Max(Origin.X, d.X);
            float y1 = Math.Min(Origin.Y, d.Y);
            float y2 = Math.Max(Origin.Y, d.Y);
            float z1 = Math.Min(Origin.Z, d.Z);
            float z2 = Math.Max(Origin.Z, d.Z);

            return new BoundingBox3F(new Vector3F(x1, y1, z1), new Vector3F(x2, y2, z2));
        }

        #endregion

        #region Overrides
        /// <summary>
        /// Get the hashcode for this instance.
        /// </summary>
        /// <returns>Returns the hash code for this vector instance.</returns>
        public override int GetHashCode()
        {
            return _origin.GetHashCode() ^ _direction.GetHashCode() ^ _limit.GetHashCode();
        }
        /// <summary>
        /// Returns a value indicating whether this instance is equal to
        /// the specified object.
        /// </summary>
        /// <param name="obj">An object to compare to this instance.</param>
        /// <returns><see langword="true"/> if <paramref name="obj"/> is a <see cref="Vector3F"/> and has the same values as this instance; otherwise, <see langword="false"/>.</returns>
        public override bool Equals(object obj)
        {
            if (obj is Ray3F)
            {
                Ray3F r = (Ray3F)obj;
                return _origin == r.Origin && _direction == r.Direction && _limit == r.Limit;
            }
            return false;
        }
        /// <summary>
        /// Returns a string representation of this object.
        /// </summary>
        /// <returns>A string representation of this object.</returns>
        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, "({0}, {1}, {2})", _origin, _direction, _limit);
        }
        #endregion

        #region Comparison Operators
        /// <summary>
        /// Tests whether two specified rays are equal.
        /// </summary>
        /// <param name="a">The first of two rays to compare.</param>
        /// <param name="b">The second of two rays to compare.</param>
        /// <returns><see langword="true"/> if the two rays are equal; otherwise, <see langword="false"/>.</returns>
        public static bool operator ==(Ray3F a, Ray3F b)
        {
            return Equals(a, b);
        }
        /// <summary>
        /// Tests whether two specified rays are not equal.
        /// </summary>
        /// <param name="a">The first of two rays to compare.</param>
        /// <param name="b">The second of two rays to compare.</param>
        /// <returns><see langword="true"/> if the two rays are not equal; otherwise, <see langword="false"/>.</returns>
        public static bool operator !=(Ray3F a, Ray3F b)
        {
            return !Equals(a, b);
        }

        #endregion
    }

    #region RayConverter class
    /// <summary>
    /// Converts a <see cref="Ray3F"/> to and from string representation.
    /// </summary>
    public class RayConverter : ExpandableObjectConverter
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
            if (destinationType == typeof(string) && value is Ray3F)
            {
                Ray3F r = (Ray3F)value;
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
                return Ray3F.Parse((string)value);
            }

            return base.ConvertFrom(context, culture, value);
        }
    }
    #endregion
}
