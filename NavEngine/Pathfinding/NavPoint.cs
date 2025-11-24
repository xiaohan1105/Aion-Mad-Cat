using Common.Models.Maths.Core;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

namespace NavEngine.Pathfinding
{
	/// <summary>
	/// A point in a navigation mesh.
	/// </summary>
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct NavPoint
	{
		/// <summary>
		/// A null point that isn't associated with any polygon.
		/// </summary>
		public static readonly NavPoint Null = new NavPoint(NavPolyId.Null, Vector3F.Zero);

		/// <summary>
		/// A reference to the polygon this point is on.
		/// </summary>
		public NavPolyId Polygon;

		/// <summary>
		/// The 3d position of the point.
		/// </summary>
		public Vector3F Position;

		/// <summary>
		/// Initializes a new instance of the <see cref="NavPoint"/> struct.
		/// </summary>
		/// <param name="poly">The polygon that the point is on.</param>
		/// <param name="pos">The 3d position of the point.</param>
		public NavPoint(NavPolyId poly, Vector3F pos)
		{
			this.Polygon = poly;
			this.Position = pos;
		}
	}
}
