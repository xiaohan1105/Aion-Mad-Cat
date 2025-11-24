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

using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;
using System.ComponentModel;

#endregion

namespace MathCore.Geometry3D
{
    /// <summary>
    /// Source: https://github.com/treeDiM/Sharp3D.Math
    /// Represents a polygon in 3D space.
    /// </summary>
    [Serializable]
    [TypeConverter(typeof(ExpandableObjectConverter))]
    public class Polygon3F : ICloneable
    {
        #region Private fields
        private List<Vector3F> _points = new List<Vector3F>();
        #endregion

        #region Constructors
        /// <summary>
        /// Initializes a new instance of the <see cref="Polygon3F"/> class.
        /// </summary>
        public Polygon3F()
        {
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Polygon3F"/> class.
        /// </summary>
        /// <param name="points">An array of <see cref="Vector3F"/> instances.</param>
        public Polygon3F(Vector3F[] points)
        {
            _points.AddRange(points);
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Polygon3F"/> class.
        /// </summary>
        /// <param name="points">A list containing <see cref="Vector3F"/> instances.</param>
        public Polygon3F(List<Vector3F> points)
        {
            _points.AddRange(points);
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Polygon3F"/> classu sing coordinates from another instance.
        /// </summary>
        /// <param name="polygon">A <see cref="Polygon3F"/> instance.</param>
        public Polygon3F(Polygon3F polygon)
        {
            _points.AddRange(polygon._points);
        }
        #endregion

        #region Public Properties
        /// <summary>
        /// Gets the polygon's list of points.
        /// </summary>
        [XmlArrayItem(Type = typeof(Vector3F))]
        public List<Vector3F> Points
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
        /// Creates an exact copy of this <see cref="Polygon3F"/> object.
        /// </summary>
        /// <returns>The <see cref="Polygon3F"/> object this method creates, cast as an object.</returns>
        object ICloneable.Clone()
        {
            return new Polygon3F(this);
        }
        /// <summary>
        /// Creates an exact copy of this <see cref="Polygon3F"/> object.
        /// </summary>
        /// <returns>The <see cref="Polygon3F"/> object this method creates.</returns>
        public Polygon3F Clone()
        {
            return new Polygon3F(this);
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
        public void Transform(Matrix4F matrix)
        {
            for (int i = 0; i < _points.Count; i++)
            {
                _points[i] = _points[i] * matrix;
            }
        }
        public Vector3F GetCenterPoint()
        {
            Vector3F s = new Vector3F();
            float areaTotal = 0f;

            Vector3F p1 = Points[0];
            Vector3F p2 = Points[1];

            for (var i = 2; i < Count; i++)
            {
                Vector3F p3 = Points[i];
                Vector3F edge1 = p3 - p1;
                Vector3F edge2 = p3 - p2;

                Vector3F crossProduct = Vector3F.CrossProduct(edge1, edge2);
                float area = crossProduct.Length / 2f;

                s.X += area * (p1.X + p2.X + p3.X) / 3f;
                s.Y += area * (p1.Y + p2.Y + p3.Y) / 3f;
                s.Z += area * (p1.Z + p2.Z + p3.Z) / 3f;

                areaTotal += area;
                p2 = p3;
            }


            return new Vector3F()
            {
                X = s.X / areaTotal,
                Y = s.Y / areaTotal,
                Z = s.Z / areaTotal
            };
        }
        #endregion
    }
}
