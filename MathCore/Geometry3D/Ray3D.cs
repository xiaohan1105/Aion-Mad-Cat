using MathCore.Bounding.Collison;
using MathCore.Geometry3D.Bounding;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace MathCore.Geometry3D
{
    [Serializable]
    public struct Ray3D : ICloneable, ICollidable
    {
        #region Private Fields
        private Vector3D _origin;
        private Vector3D _direction;
        private float _limit;
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="Ray3D"/> class using given origin and direction vectors.
        /// </summary>
        /// <param name="origin">Ray's origin point.</param>
        /// <param name="direction">Ray's direction vector.</param>
        public Ray3D(Vector3D origin, Vector3D direction, float limit = float.PositiveInfinity)
        {
            _origin = origin;
            _direction = direction;
            _limit = limit;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Ray3D"/> class using given ray.
        /// </summary>
        /// <param name="ray">A <see cref="Ray3D"/> instance to assign values from.</param>
        public Ray3D(Ray3D ray)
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
        public Vector3D Origin
        {
            get { return _origin; }
            set { _origin = value; }
        }
        /// <summary>
        /// Gets or sets the ray's direction vector.
        /// </summary>
        public Vector3D Direction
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
        /// Creates an exact copy of this <see cref="Ray3D"/> object.
        /// </summary>
        /// <returns>The <see cref="Ray3D"/> object this method creates, cast as an object.</returns>
        object ICloneable.Clone()
        {
            return new Ray3D(this);
        }
        /// <summary>
        /// Creates an exact copy of this <see cref="Ray3D"/> object.
        /// </summary>
        /// <returns>The <see cref="Ray3D"/> object this method creates.</returns>
        public Ray3D Clone()
        {
            return new Ray3D(this);
        }
        #endregion

        #region ICollidable Members
        public int CollideWith(ICollidable other, ref CollisionResults results)
        {
            if (other is BoundingBox3F)
            {
                return ((BoundingBox3F)other).CollideWith(other, ref results);
            }
            return 0;
        }
        #endregion

        #region Public Static Parse Methods
        /// <summary>
        /// Converts the specified string to its <see cref="Ray3D"/> equivalent.
        /// </summary>
        /// <param name="s">A string representation of a <see cref="Ray3D"/></param>
        /// <returns>A <see cref="Ray3D"/> that represents the vector specified by the <paramref name="s"/> parameter.</returns>
        public static Ray3D Parse(string s)
        {
            Regex r = new Regex(@"\((?<origin>\([^\)]*\)), (?<direction>\([^\)]*\))\), (?<limit>[^\)])", RegexOptions.None);
            Match m = r.Match(s);
            if (m.Success)
            {
                return new Ray3D(
                    Vector3D.Parse(m.Result("${origin}")),
                    Vector3D.Parse(m.Result("${direction}")),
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
        public Vector3D GetPointOnRay(float t)
        {
            return Origin + Direction * t;
        }

        public BoundingBox3D GetBoundingBox()
        {
            var d = Vector3D.Normalize(Direction) * Limit + Origin;

            double x1 = Math.Min(Origin.X, d.X);
            double x2 = Math.Max(Origin.X, d.X);
            double y1 = Math.Min(Origin.Y, d.Y);
            double y2 = Math.Max(Origin.Y, d.Y);
            double z1 = Math.Min(Origin.Z, d.Z);
            double z2 = Math.Max(Origin.Z, d.Z);

            return new BoundingBox3D(new Vector3D(x1, y1, z1), new Vector3D(x2, y2, z2));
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
        /// <returns><see langword="true"/> if <paramref name="obj"/> is a <see cref="Vector3D"/> and has the same values as this instance; otherwise, <see langword="false"/>.</returns>
        public override bool Equals(object obj)
        {
            if (obj is Ray3D)
            {
                Ray3D r = (Ray3D)obj;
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
        public static bool operator ==(Ray3D a, Ray3D b)
        {
            return Equals(a, b);
        }
        /// <summary>
        /// Tests whether two specified rays are not equal.
        /// </summary>
        /// <param name="a">The first of two rays to compare.</param>
        /// <param name="b">The second of two rays to compare.</param>
        /// <returns><see langword="true"/> if the two rays are not equal; otherwise, <see langword="false"/>.</returns>
        public static bool operator !=(Ray3D a, Ray3D b)
        {
            return !Equals(a, b);
        }

        #endregion
    }
}
