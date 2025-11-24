using System;

namespace MathCore
{
	/// <summary>
	/// A 2d vector represented by integers.
	/// </summary>
	[Serializable]
	public struct Vector2I : IEquatable<Vector2I>
	{
		/// <summary>
		/// A vector where both X and Y are <see cref="int.MinValue"/>.
		/// </summary>
		public static readonly Vector2I Min = new Vector2I(int.MinValue, int.MinValue);

		/// <summary>
		/// A vector where both X and Y are <see cref="int.MaxValue"/>.
		/// </summary>
		public static readonly Vector2I Max = new Vector2I(int.MaxValue, int.MaxValue);

		/// <summary>
		/// A vector where both X and Y are 0.
		/// </summary>
		public static readonly Vector2I Zero = new Vector2I(0, 0);

		/// <summary>
		/// The X coordinate.
		/// </summary>
		public int X;

		/// <summary>
		/// The Y coordinate.
		/// </summary>
		public int Y;

		/// <summary>
		/// Initializes a new instance of the <see cref="Vector2I"/> struct with a specified coordinate.
		/// </summary>
		/// <param name="x">The X coordinate.</param>
		/// <param name="y">The Y coordinate.</param>
		public Vector2I(int x, int y)
		{
			X = x;
			Y = y;
		}

		/// <summary>
		/// Compares two instances of <see cref="Vector2I"/> for equality.
		/// </summary>
		/// <param name="left">An instance of <see cref="Vector2I"/>.</param>
		/// <param name="right">Another instance of <see cref="Vector2I"/>.</param>
		/// <returns>A value indicating whether the two instances are equal.</returns>
		public static bool operator ==(Vector2I left, Vector2I right)
		{
			return left.Equals(right);
		}

		/// <summary>
		/// Compares two instances of <see cref="Vector2I"/> for inequality.
		/// </summary>
		/// <param name="left">An instance of <see cref="Vector2I"/>.</param>
		/// <param name="right">Another instance of <see cref="Vector2I"/>.</param>
		/// <returns>A value indicating whether the two instances are unequal.</returns>
		public static bool operator !=(Vector2I left, Vector2I right)
		{
			return !(left == right);
		}

		/// <summary>
		/// Gets a unique hash code for this instance.
		/// </summary>
		/// <returns>A hash code.</returns>
		public override int GetHashCode()
		{
			//TODO generate a good hashcode.
			return base.GetHashCode();
		}

		/// <summary>
		/// Turns the instance into a human-readable string.
		/// </summary>
		/// <returns>A string representing the instance.</returns>
		public override string ToString()
		{
			return "{ X: " + X.ToString() + ", Y: " + Y.ToString() + " }";
		}

		/// <summary>
		/// Checks for equality between this instance and a specified object.
		/// </summary>
		/// <param name="obj">An object.</param>
		/// <returns>A value indicating whether this instance and the object are equal.</returns>
		public override bool Equals(object obj)
		{
			Vector2I? objV = obj as Vector2I?;
			if (objV != null)
				return this.Equals(objV);

			return false;
		}

		/// <summary>
		/// Checks for equality between this instance and a specified instance of <see cref="Vector2I"/>.
		/// </summary>
		/// <param name="other">An instance of <see cref="Vector2I"/>.</param>
		/// <returns>A value indicating whether this instance and the other instance are equal.</returns>
		public bool Equals(Vector2I other)
		{
			return X == other.X && Y == other.Y;
		}
	}
}
