using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace GeoLevelEditorCore.Util
{
    public static class MathUtil
    {
        public static Vector3 CalculateNormal(Vector3 a, Vector3 b, Vector3 c)
        {
            return Vector3.Normalize(Vector3.Cross(a - c, a - b));
        }
		public static bool PointIsInPolygon(float X, float Y, Vector2[] polygon_points)
		{
			// Get the angle between the point and the
			// first and last vertices.
			int max_point = polygon_points.Length - 1;
			float total_angle = GetAngle(polygon_points[max_point].X, polygon_points[max_point].Y, X, Y, polygon_points[0].X, polygon_points[0].Y);

			// Add the angles from the point
			// to each other pair of vertices.
			for (int i = 0; i < max_point; i++)
			{
				total_angle += GetAngle(polygon_points[i].X, polygon_points[i].Y, X, Y, polygon_points[i + 1].X, polygon_points[i + 1].Y);
			}

			// The total angle should be 2 * PI or -2 * PI if
			// the point is in the polygon and close to zero
			// if the point is outside the polygon.
			return (Math.Abs(total_angle) > 0.000001);
		}
		public static float GetAngle(float Ax, float Ay, float Bx, float By, float Cx, float Cy)
		{
			// Get the dot product.
			float dot_product = DotProduct(Ax, Ay, Bx, By, Cx, Cy);

			// Get the cross product.
			float cross_product = CrossProductLength(Ax, Ay, Bx, By, Cx, Cy);

			// Calculate the angle.
			return MathF.Atan2(cross_product, dot_product);
		}
		static float CrossProductLength(float Ax, float Ay, float Bx, float By, float Cx, float Cy)
		{
			// Get the vectors' coordinates.
			float BAx = Ax - Bx;
			float BAy = Ay - By;
			float BCx = Cx - Bx;
			float BCy = Cy - By;
			// Calculate the Z coordinate of the cross product.
			return (BAx * BCy - BAy * BCx);
		}

		// Return the dot product AB · BC.
		// Note that AB · BC = |AB| * |BC| * Cos(theta).
		static float DotProduct(float Ax, float Ay, float Bx, float By, float Cx, float Cy)
		{
			// Get the vectors' coordinates.
			float BAx = Ax - Bx;
			float BAy = Ay - By;
			float BCx = Cx - Bx;
			float BCy = Cy - By;
			// Calculate the dot product.
			return (BAx * BCx + BAy * BCy);
		}
	}
}
