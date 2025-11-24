using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Xml.Serialization;

namespace MathCore.Geometry3D
{
    [Serializable]
    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class Polygon3D : ICloneable
    {
        #region Private fields
        private List<Vector3D> _points = new List<Vector3D>();
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="Polygon3D"/> class.
        /// </summary>
        public Polygon3D()
        {
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Polygon3D"/> class.
        /// </summary>
        /// <param name="points">An array of <see cref="Vector3D"/> instances.</param>
        public Polygon3D(Vector3D[] points)
        {
            _points.AddRange(points);
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Polygon3D"/> class.
        /// </summary>
        /// <param name="points">A list containing <see cref="Vector3D"/> instances.</param>
        public Polygon3D(List<Vector3D> points)
        {
            _points.AddRange(points);
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Polygon3D"/> classu sing coordinates from another instance.
        /// </summary>
        /// <param name="polygon">A <see cref="Polygon3D"/> instance.</param>
        public Polygon3D(Polygon3D polygon)
        {
            _points.AddRange(polygon._points);
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets the polygon's list of points.
        /// </summary>
        [XmlArrayItem(Type = typeof(Vector3D))]
        public List<Vector3D> Points
        {
            get { return _points; }
        }
        /// <summary>
        /// Gets the number of vertices in the polygon.
        /// </summary>
        public int Count
        {
            get
            {
                return _points.Count;
            }
        }
        #endregion

        #region ICloneable Members
        /// <summary>
        /// Creates an exact copy of this <see cref="Polygon3D"/> object.
        /// </summary>
        /// <returns>The <see cref="Polygon3D"/> object this method creates, cast as an object.</returns>
        object ICloneable.Clone()
        {
            return new Polygon3D(this);
        }
        /// <summary>
        /// Creates an exact copy of this <see cref="Polygon3D"/> object.
        /// </summary>
        /// <returns>The <see cref="Polygon3D"/> object this method creates.</returns>
        public Polygon3D Clone()
        {
            return new Polygon3D(this);
        }
        #endregion

        #region Public Methods
        /// <summary>
        /// Flips the polygon.
        /// </summary>
        public void Flip()
        {
            _points.Reverse();
        }
        public Vector3D GetCenterPoint()
        {
            Vector3D s = new Vector3D();
            double areaTotal = 0f;

            Vector3D p1 = Points[0];
            Vector3D p2 = Points[1];

            for (var i = 2; i < Count; i++)
            {
                Vector3D p3 = Points[i];
                Vector3D edge1 = p3 - p1;
                Vector3D edge2 = p3 - p2;

                Vector3D crossProduct = Vector3D.CrossProduct(edge1, edge2);
                double area = crossProduct.GetLength() / 2f;

                s.X += area * (p1.X + p2.X + p3.X) / 3f;
                s.Y += area * (p1.Y + p2.Y + p3.Y) / 3f;
                s.Z += area * (p1.Z + p2.Z + p3.Z) / 3f;

                areaTotal += area;
                p2 = p3;
            }


            return new Vector3D()
            {
                X = s.X / areaTotal,
                Y = s.Y / areaTotal,
                Z = s.Z / areaTotal
            };
        }
        #endregion
    }
}
