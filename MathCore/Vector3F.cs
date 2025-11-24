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
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

#endregion

namespace MathCore
{
    /// <summary>
    /// Source: https://github.com/treeDiM/Sharp3D.Math
    /// Represents 3-Dimentional vector of single-precision floating point numbers.
    /// </summary>
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    [TypeConverter(typeof(Vector3FConverter))]
    public struct Vector3F : ICloneable, IEquatable<Vector3F>
    {
        public float X;
        public float Y;
        public float Z;

        #region Constructors
        /// <summary>
		/// Constructs a new instance.
		/// </summary>
		/// <param name="value">The value that will initialize this instance.</param>
		public Vector3F(float value)
        {
            X = value;
            Y = value;
            Z = value;
        }
        public Vector3F(Vector2F value, float z)
        {
            X = value.X;
            Y = value.Y;
            Z = z;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Vector3F"/> class with the specified coordinates.
        /// </summary>
        /// <param name="x">The vector's X coordinate.</param>
        /// <param name="y">The vector's Y coordinate.</param>
        /// <param name="z">The vector's Z coordinate.</param>
        public Vector3F(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Vector3F"/> class with the specified coordinates.
        /// </summary>
        /// <param name="coordinates">An array containing the coordinate parameters.</param>
        public Vector3F(float[] coordinates)
        {
            Debug.Assert(coordinates != null);
            Debug.Assert(coordinates.Length >= 3);

            X = coordinates[0];
            Y = coordinates[1];
            Z = coordinates[2];
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Vector3F"/> class with the specified coordinates.
        /// </summary>
        /// <param name="coordinates">An array containing the coordinate parameters.</param>
        public Vector3F(List<float> coordinates)
        {
            Debug.Assert(coordinates != null);
            Debug.Assert(coordinates.Count >= 3);

            X = coordinates[0];
            Y = coordinates[1];
            Z = coordinates[2];
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="Vector3F"/> class using coordinates from a given <see cref="Vector3F"/> instance.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> to get the coordinates from.</param>
        public Vector3F(Vector3F vector)
        {
            X = vector.X;
            Y = vector.Y;
            Z = vector.Z;
        }
        #endregion

        #region Constants
        /// <summary>
        /// 4-Dimentional single-precision floating point zero vector.
        /// </summary>
        public static readonly Vector3F Zero = new Vector3F(0.0f, 0.0f, 0.0f);
        public static readonly Vector3F One = new Vector3F(1.0f, 1.0f, 1.0f);
        public static readonly Vector3F NegaltOne = new Vector3F(-1.0f, -1.0f, -1.0f);
        /// <summary>
        /// 4-Dimentional single-precision floating point X-Axis vector.
        /// </summary>
        public static readonly Vector3F XAxis = new Vector3F(1.0f, 0.0f, 0.0f);
        /// <summary>
        /// 4-Dimentional single-precision floating point Y-Axis vector.
        /// </summary>
        public static readonly Vector3F YAxis = new Vector3F(0.0f, 1.0f, 0.0f);
        /// <summary>
        /// 4-Dimentional single-precision floating point Y-Axis vector.
        /// </summary>
        public static readonly Vector3F ZAxis = new Vector3F(0.0f, 0.0f, 1.0f);
        #endregion

        #region Public properties
        /// <summary>
        /// Calculates the length of the vector.
        /// </summary>
        /// <returns>Returns the length of the vector. (Sqrt(X*X + Y*Y))</returns>
        public float Length => MathF.Sqrt(X * X + Y * Y + Z * Z);
        /// <summary>
        /// Calculates the squared length of the vector.
        /// </summary>
        /// <returns>Returns the squared length of the vector. (X*X + Y*Y)</returns>
        public float LengthSquared => X * X + Y * Y + Z * Z;

        public bool IsNaN => float.IsNaN(X) || float.IsNaN(Y) || float.IsNaN(Z);
        #endregion

        #region ICloneable Members
        /// <summary>
        /// Creates an exact copy of this <see cref="Vector3F"/> object.
        /// </summary>
        /// <returns>The <see cref="Vector3F"/> object this method creates, cast as an object.</returns>
        object ICloneable.Clone()
        {
            return new Vector3F(this);
        }
        /// <summary>
        /// Creates an exact copy of this <see cref="Vector3F"/> object.
        /// </summary>
        /// <returns>The <see cref="Vector3F"/> object this method creates.</returns>
        public Vector3F Clone()
        {
            return new Vector3F(this);
        }
        #endregion

        #region Public Static Parse Methods
        /// <summary>
        /// Converts the specified string to its <see cref="Vector3F"/> equivalent.
        /// </summary>
        /// <param name="value">A string representation of a <see cref="Vector3F"/>.</param>
        /// <returns>A <see cref="Vector3F"/> that represents the vector specified by the <paramref name="value"/> parameter.</returns>
        public static Vector3F Parse(string value)
        {
            Regex r = new Regex(@"(?<x>.*),(?<y>.*),(?<z>.*)", RegexOptions.Singleline);
            Match m = r.Match(value);
            if (m.Success)
            {
                return new Vector3F(
                    float.Parse(m.Result("${x}").Replace('.', ',')),
                    float.Parse(m.Result("${y}").Replace('.', ',')),
                    float.Parse(m.Result("${z}").Replace('.', ','))
                    );
            }
            else
            {
                throw new ParseException("Unsuccessful Match.");
            }
        }
        /// <summary>
        /// Converts the specified string to its <see cref="Vector3F"/> equivalent.
        /// A return value indicates whether the conversion succeeded or failed.
        /// </summary>
        /// <param name="value">A string representation of a <see cref="Vector3F"/>.</param>
        /// <param name="result">
        /// When this method returns, if the conversion succeeded,
        /// contains a <see cref="Vector3F"/> representing the vector specified by <paramref name="value"/>.
        /// </param>
        /// <returns><see langword="true"/> if value was converted successfully; otherwise, <see langword="false"/>.</returns>
        public static bool TryParse(string value, out Vector3F result)
        {
            Regex r = new Regex(@"\((?<x>.*),(?<y>.*),(?<z>.*)\)", RegexOptions.Singleline);
            Match m = r.Match(value);
            if (m.Success)
            {
                result = new Vector3F(
                    float.Parse(m.Result("${x}")),
                    float.Parse(m.Result("${y}")),
                    float.Parse(m.Result("${z}"))
                    );

                return true;
            }

            result = Zero;
            return false;
        }
        public static Vector3F Read(BinaryReader b)
        {
            return new Vector3F
            {
                X = b.ReadSingle(),
                Y = b.ReadSingle(),
                Z = b.ReadSingle()
            };
        }
        #endregion

        #region Public Static Vector Arithmetics
        /// <summary>
        /// Adds two vectors.
        /// </summary>
        /// <param name="left">A <see cref="Vector3F"/> instance.</param>
        /// <param name="right">A <see cref="Vector3F"/> instance.</param>
        /// <returns>A new <see cref="Vector3F"/> instance containing the sum.</returns>
        public static Vector3F Add(Vector3F left, Vector3F right)
        {
            return new Vector3F(left.X + right.X, left.Y + right.Y, left.Z + right.Z);
        }
        /// <summary>
		/// Adds two vectors.
		/// </summary>
		/// <param name="a">Left operand.</param>
		/// <param name="b">Right operand.</param>
		/// <param name="result">Result of operation.</param>
		public static void Add(ref Vector3F a, ref Vector3F b, out Vector3F result)
        {
            result = new Vector3F(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }
        /// <summary>
        /// Adds a vector and a scalar.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <param name="scalar">A single-precision floating-point number.</param>
        /// <returns>A new <see cref="Vector3F"/> instance containing the sum.</returns>
        public static Vector3F Add(Vector3F vector, float scalar)
        {
            return new Vector3F(vector.X + scalar, vector.Y + scalar, vector.Z + scalar);
        }
        /// <summary>
        /// Adds two vectors and put the result in the third vector.
        /// </summary>
        /// <param name="left">A <see cref="Vector3F"/> instance.</param>
        /// <param name="right">A <see cref="Vector3F"/> instance</param>
        /// <param name="result">A <see cref="Vector3F"/> instance to hold the result.</param>
        public static void Add(Vector3F left, Vector3F right, ref Vector3F result)
        {
            result.X = left.X + right.X;
            result.Y = left.Y + right.Y;
            result.Z = left.Z + right.Z;
        }
        /// <summary>
        /// Adds a vector and a scalar and put the result into another vector.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <param name="scalar">A single-precision floating-point number.</param>
        /// <param name="result">A <see cref="Vector3F"/> instance to hold the result.</param>
        public static void Add(Vector3F vector, float scalar, ref Vector3F result)
        {
            result.X = vector.X + scalar;
            result.Y = vector.Y + scalar;
            result.Z = vector.Z + scalar;
        }
        /// <summary>
        /// Subtracts a vector from a vector.
        /// </summary>
        /// <param name="left">A <see cref="Vector3F"/> instance.</param>
        /// <param name="right">A <see cref="Vector3F"/> instance.</param>
        /// <returns>A new <see cref="Vector3F"/> instance containing the difference.</returns>
        /// <remarks>
        ///	result[i] = left[i] - right[i].
        /// </remarks>
        public static Vector3F Subtract(Vector3F left, Vector3F right)
        {
            return new Vector3F(left.X - right.X, left.Y - right.Y, left.Z - right.Z);
        }
        /// <summary>
		/// Subtract one Vector from another
		/// </summary>
		/// <param name="a">First operand</param>
		/// <param name="b">Second operand</param>
		/// <param name="result">Result of subtraction</param>
        public static void Subtract(ref Vector3F a, ref Vector3F b, out Vector3F result)
        {
            result = new Vector3F(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        }
        /// <summary>
        /// Subtracts a scalar from a vector.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <param name="scalar">A single-precision floating-point number.</param>
        /// <returns>A new <see cref="Vector3F"/> instance containing the difference.</returns>
        /// <remarks>
        /// result[i] = vector[i] - scalar
        /// </remarks>
        public static Vector3F Subtract(Vector3F vector, float scalar)
        {
            return new Vector3F(vector.X - scalar, vector.Y - scalar, vector.Z - scalar);
        }
        /// <summary>
        /// Subtracts a vector from a scalar.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <param name="scalar">A single-precision floating-point number.</param>
        /// <returns>A new <see cref="Vector3F"/> instance containing the difference.</returns>
        /// <remarks>
        /// result[i] = scalar - vector[i]
        /// </remarks>
        public static Vector3F Subtract(float scalar, Vector3F vector)
        {
            return new Vector3F(scalar - vector.X, scalar - vector.Y, scalar - vector.Z);
        }
        /// <summary>
        /// Subtracts a vector from a second vector and puts the result into a third vector.
        /// </summary>
        /// <param name="left">A <see cref="Vector3F"/> instance.</param>
        /// <param name="right">A <see cref="Vector3F"/> instance</param>
        /// <param name="result">A <see cref="Vector3F"/> instance to hold the result.</param>
        /// <remarks>
        ///	result[i] = left[i] - right[i].
        /// </remarks>
        public static void Subtract(Vector3F left, Vector3F right, ref Vector3F result)
        {
            result.X = left.X - right.X;
            result.Y = left.Y - right.Y;
            result.Z = left.Z - right.Z;
        }
        /// <summary>
        /// Subtracts a vector from a scalar and put the result into another vector.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <param name="scalar">A single-precision floating-point number.</param>
        /// <param name="result">A <see cref="Vector3F"/> instance to hold the result.</param>
        /// <remarks>
        /// result[i] = vector[i] - scalar
        /// </remarks>
        public static void Subtract(Vector3F vector, float scalar, ref Vector3F result)
        {
            result.X = vector.X - scalar;
            result.Y = vector.Y - scalar;
            result.Z = vector.Z - scalar;
        }
        /// <summary>
        /// Subtracts a scalar from a vector and put the result into another vector.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <param name="scalar">A single-precision floating-point number.</param>
        /// <param name="result">A <see cref="Vector3F"/> instance to hold the result.</param>
        /// <remarks>
        /// result[i] = scalar - vector[i]
        /// </remarks>
        public static void Subtract(float scalar, Vector3F vector, ref Vector3F result)
        {
            result.X = scalar - vector.X;
            result.Y = scalar - vector.Y;
            result.Z = scalar - vector.Z;
        }
        /// <summary>
        /// Divides a vector by another vector.
        /// </summary>
        /// <param name="left">A <see cref="Vector3F"/> instance.</param>
        /// <param name="right">A <see cref="Vector3F"/> instance.</param>
        /// <returns>A new <see cref="Vector3F"/> containing the quotient.</returns>
        /// <remarks>
        ///	result[i] = left[i] / right[i].
        /// </remarks>
        public static Vector3F Divide(Vector3F left, Vector3F right)
        {
            return new Vector3F(left.X / right.X, left.Y / right.Y, left.Z / right.Z);
        }
        /// <summary>
        /// Divides a vector by a scalar.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <param name="scalar">A scalar</param>
        /// <returns>A new <see cref="Vector3F"/> containing the quotient.</returns>
        /// <remarks>
        /// result[i] = vector[i] / scalar;
        /// </remarks>
        public static Vector3F Divide(Vector3F vector, float scalar)
        {
            return new Vector3F(vector.X / scalar, vector.Y / scalar, vector.Z / scalar);
        }
        /// <summary>
        /// Divides a scalar by a vector.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <param name="scalar">A scalar</param>
        /// <returns>A new <see cref="Vector3F"/> containing the quotient.</returns>
        /// <remarks>
        /// result[i] = scalar / vector[i]
        /// </remarks>
        public static Vector3F Divide(float scalar, Vector3F vector)
        {
            return new Vector3F(scalar / vector.X, scalar / vector.Y, scalar / vector.Z);
        }
        /// <summary>
        /// Divides a vector by another vector.
        /// </summary>
        /// <param name="left">A <see cref="Vector3F"/> instance.</param>
        /// <param name="right">A <see cref="Vector3F"/> instance.</param>
        /// <param name="result">A <see cref="Vector3F"/> instance to hold the result.</param>
        /// <remarks>
        /// result[i] = left[i] / right[i]
        /// </remarks>
        public static void Divide(Vector3F left, Vector3F right, ref Vector3F result)
        {
            result.X = left.X / right.X;
            result.Y = left.Y / right.Y;
            result.Z = left.Z / right.Z;
        }
        /// <summary>
        /// Divides a vector by a scalar.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <param name="scalar">A scalar</param>
        /// <param name="result">A <see cref="Vector3F"/> instance to hold the result.</param>
        /// <remarks>
        /// result[i] = vector[i] / scalar
        /// </remarks>
        public static void Divide(Vector3F vector, float scalar, ref Vector3F result)
        {
            result.X = vector.X / scalar;
            result.Y = vector.Y / scalar;
            result.Z = vector.Z / scalar;
        }
        /// <summary>
        /// Divides a scalar by a vector.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <param name="scalar">A scalar</param>
        /// <param name="result">A <see cref="Vector3F"/> instance to hold the result.</param>
        /// <remarks>
        /// result[i] = scalar / vector[i]
        /// </remarks>
        public static void Divide(float scalar, Vector3F vector, ref Vector3F result)
        {
            result.X = scalar / vector.X;
            result.Y = scalar / vector.Y;
            result.Z = scalar / vector.Z;
        }
        /// <summary>
        /// Multiplies a vector by a scalar.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <param name="scalar">A single-precision floating-point number.</param>
        /// <returns>A new <see cref="Vector3F"/> containing the result.</returns>
        public static Vector3F Multiply(Vector3F vector, float scalar)
        {
            return new Vector3F(vector.X * scalar, vector.Y * scalar, vector.Z * scalar);
        }
        public static Vector3F Multiply(Vector3F vector, Vector3F scale)
        {
            return new Vector3F(vector.X * scale.X, vector.Y * scale.Y, vector.Z * scale.Z);
        }
        /// <summary>
		/// Multiplies a vector by a scalar.
		/// </summary>
		/// <param name="vector">Left operand.</param>
		/// <param name="scale">Right operand.</param>
		/// <param name="result">Result of the operation.</param>
        public static void Multiply(ref Vector3F vector, float scale, out Vector3F result)
        {
            result = new Vector3F(vector.X * scale, vector.Y * scale, vector.Z * scale);
        }
        /// <summary>
        /// Multiplies a vector by a scalar and put the result in another vector.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <param name="scalar">A single-precision floating-point number.</param>
        /// <param name="result">A <see cref="Vector3F"/> instance to hold the result.</param>
        public static void Multiply(Vector3F vector, float scalar, ref Vector3F result)
        {
            result.X = vector.X * scalar;
            result.Y = vector.Y * scalar;
            result.Z = vector.Z * scalar;
        }
        /// <summary>
        /// Calculates the dot product of two vectors.
        /// </summary>
        /// <param name="left">A <see cref="Vector3F"/> instance.</param>
        /// <param name="right">A <see cref="Vector3F"/> instance.</param>
        /// <returns>The dot product value.</returns>
        public static float DotProduct(Vector3F left, Vector3F right)
        {
            return left.X * right.X + left.Y * right.Y + left.Z * right.Z;
        }
        /// <summary>
		/// Calculate the dot (scalar) product of two vectors
		/// </summary>
		/// <param name="left">First operand</param>
		/// <param name="right">Second operand</param>
		/// <param name="result">The dot product of the two inputs</param>
		public static void DotProduct(ref Vector3F left, ref Vector3F right, out float result)
        {
            result = left.X * right.X + left.Y * right.Y + left.Z * right.Z;
        }
        /// <summary>
        /// Calculates the cross product of two vectors.
        /// </summary>
        /// <param name="left">A <see cref="Vector3F"/> instance.</param>
        /// <param name="right">A <see cref="Vector3F"/> instance.</param>
        /// <returns>A new <see cref="Vector3F"/> containing the cross product result.</returns>
        public static Vector3F CrossProduct(Vector3F left, Vector3F right)
        {
            return new Vector3F(
                left.Y * right.Z - left.Z * right.Y,
                left.Z * right.X - left.X * right.Z,
                left.X * right.Y - left.Y * right.X);
        }
        /// <summary>
        /// Calculates the cross product of two vectors.
        /// </summary>
        /// <param name="left">A <see cref="Vector3F"/> instance.</param>
        /// <param name="right">A <see cref="Vector3F"/> instance.</param>
        /// <param name="result">A <see cref="Vector3F"/> instance to hold the cross product result.</param>
        public static void CrossProduct(Vector3F left, Vector3F right, ref Vector3F result)
        {
            result.X = left.Y * right.Z - left.Z * right.Y;
            result.Y = left.Z * right.X - left.X * right.Z;
            result.Z = left.X * right.Y - left.Y * right.X;
        }
        public static Vector3F Normalize(Vector3F vector)
        {
            float length = vector.Length;
            if (length == 0)
            {
                return vector;
            }
            return new Vector3F(vector.X / length, vector.Y / length, vector.Z / length);
        }
        public static void Normalize(Vector3F vector, out Vector3F normalized)
        {
            float length = vector.Length;
            if (length == 0)
            {
                throw new DivideByZeroException("Trying to normalize a vector with length of zero.");
            }
            normalized = new Vector3F(vector.X / length, vector.Y / length, vector.Z / length);
        }
        /// <summary>
        /// Negates a vector.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <returns>A new <see cref="Vector3F"/> instance containing the negated values.</returns>
        public static Vector3F Negate(Vector3F vector)
        {
            return new Vector3F(-vector.X, -vector.Y, -vector.Z);
        }
        /// <summary>
        /// Tests whether two vectors are approximately equal using default tolerance value.
        /// </summary>
        /// <param name="left">A <see cref="Vector3F"/> instance.</param>
        /// <param name="right">A <see cref="Vector3F"/> instance.</param>
        /// <returns><see langword="true"/> if the two vectors are approximately equal; otherwise, <see langword="false"/>.</returns>
        public static bool ApproxEqual(Vector3F left, Vector3F right)
        {
            return ApproxEqual(left, right, MathFunctions.EpsilonF);
        }
        /// <summary>
        /// Tests whether two vectors are approximately equal given a tolerance value.
        /// </summary>
        /// <param name="left">A <see cref="Vector3F"/> instance.</param>
        /// <param name="right">A <see cref="Vector3F"/> instance.</param>
        /// <param name="tolerance">The tolerance value used to test approximate equality.</param>
        /// <returns><see langword="true"/> if the two vectors are approximately equal; otherwise, <see langword="false"/>.</returns>
        public static bool ApproxEqual(Vector3F left, Vector3F right, float tolerance)
        {
            return

                Math.Abs(left.X - right.X) <= tolerance &&
                Math.Abs(left.Y - right.Y) <= tolerance &&
                Math.Abs(left.Z - right.Z) <= tolerance
                ;
        }
        public static Vector3F Abs(Vector3F vector)
        {
            return new Vector3F(MathF.Abs(vector.X), MathF.Abs(vector.Y), MathF.Abs(vector.Z));
        }
        #region ComponentMin

        /// <summary>
        /// Calculate the component-wise minimum of two vectors
        /// </summary>
        /// <param name="a">First operand</param>
        /// <param name="b">Second operand</param>
        /// <returns>The component-wise minimum</returns>
        public static Vector3F ComponentMin(Vector3F a, Vector3F b)
        {
            a.X = a.X < b.X ? a.X : b.X;
            a.Y = a.Y < b.Y ? a.Y : b.Y;
            a.Z = a.Z < b.Z ? a.Z : b.Z;
            return a;
        }

        /// <summary>
        /// Calculate the component-wise minimum of two vectors
        /// </summary>
        /// <param name="a">First operand</param>
        /// <param name="b">Second operand</param>
        /// <param name="result">The component-wise minimum</param>
        public static void ComponentMin(ref Vector3F a, ref Vector3F b, out Vector3F result)
        {
            result = new Vector3F();
            result.X = a.X < b.X ? a.X : b.X;
            result.Y = a.Y < b.Y ? a.Y : b.Y;
            result.Z = a.Z < b.Z ? a.Z : b.Z;
        }

        #endregion

        #region ComponentMax

        /// <summary>
        /// Calculate the component-wise maximum of two vectors
        /// </summary>
        /// <param name="a">First operand</param>
        /// <param name="b">Second operand</param>
        /// <returns>The component-wise maximum</returns>
        public static Vector3F ComponentMax(Vector3F a, Vector3F b)
        {
            a.X = a.X > b.X ? a.X : b.X;
            a.Y = a.Y > b.Y ? a.Y : b.Y;
            a.Z = a.Z > b.Z ? a.Z : b.Z;
            return a;
        }

        /// <summary>
        /// Calculate the component-wise maximum of two vectors
        /// </summary>
        /// <param name="a">First operand</param>
        /// <param name="b">Second operand</param>
        /// <param name="result">The component-wise maximum</param>
        public static void ComponentMax(ref Vector3F a, ref Vector3F b, out Vector3F result)
        {
            result = new Vector3F();
            result.X = a.X > b.X ? a.X : b.X;
            result.Y = a.Y > b.Y ? a.Y : b.Y;
            result.Z = a.Z > b.Z ? a.Z : b.Z;
        }
        /// <summary>
		/// Returns a new Vector that is the linear blend of the 2 given Vectors
		/// </summary>
		/// <param name="a">First input vector</param>
		/// <param name="b">Second input vector</param>
		/// <param name="blend">The blend factor. a when blend=0, b when blend=1.</param>
		/// <returns>a when blend=0, b when blend=1, and a linear combination otherwise</returns>
		public static Vector3F Lerp(Vector3F a, Vector3F b, float blend)
        {
            a.X = blend * (b.X - a.X) + a.X;
            a.Y = blend * (b.Y - a.Y) + a.Y;
            a.Z = blend * (b.Z - a.Z) + a.Z;
            return a;
        }

        /// <summary>
        /// Returns a new Vector that is the linear blend of the 2 given Vectors
        /// </summary>
        /// <param name="a">First input vector</param>
        /// <param name="b">Second input vector</param>
        /// <param name="blend">The blend factor. a when blend=0, b when blend=1.</param>
        /// <param name="result">a when blend=0, b when blend=1, and a linear combination otherwise</param>
        public static void Lerp(ref Vector3F a, ref Vector3F b, float blend, out Vector3F result)
        {
            result = new Vector3F();
            result.X = blend * (b.X - a.X) + a.X;
            result.Y = blend * (b.Y - a.Y) + a.Y;
            result.Z = blend * (b.Z - a.Z) + a.Z;
        }
        #endregion

        #region Min

        /// <summary>
        /// Returns the Vector3 with the minimum magnitude
        /// </summary>
        /// <param name="left">Left operand</param>
        /// <param name="right">Right operand</param>
        /// <returns>The minimum Vector3</returns>
        public static Vector3F Min(Vector3F left, Vector3F right)
        {
            return left.LengthSquared < right.LengthSquared ? left : right;
        }

        #endregion

        #region Max

        /// <summary>
        /// Returns the Vector3 with the minimum magnitude
        /// </summary>
        /// <param name="left">Left operand</param>
        /// <param name="right">Right operand</param>
        /// <returns>The minimum Vector3</returns>
        public static Vector3F Max(Vector3F left, Vector3F right)
        {
            return left.LengthSquared >= right.LengthSquared ? left : right;
        }

        #endregion

        #region Clamp

        /// <summary>
        /// Clamp a vector to the given minimum and maximum vectors
        /// </summary>
        /// <param name="vec">Input vector</param>
        /// <param name="min">Minimum vector</param>
        /// <param name="max">Maximum vector</param>
        /// <returns>The clamped vector</returns>
        public static Vector3F Clamp(Vector3F vec, Vector3F min, Vector3F max)
        {
            vec.X = vec.X < min.X ? min.X : vec.X > max.X ? max.X : vec.X;
            vec.Y = vec.Y < min.Y ? min.Y : vec.Y > max.Y ? max.Y : vec.Y;
            vec.Z = vec.Z < min.Z ? min.Z : vec.Z > max.Z ? max.Z : vec.Z;
            return vec;
        }

        /// <summary>
        /// Clamp a vector to the given minimum and maximum vectors
        /// </summary>
        /// <param name="vec">Input vector</param>
        /// <param name="min">Minimum vector</param>
        /// <param name="max">Maximum vector</param>
        /// <param name="result">The clamped vector</param>
        public static void Clamp(ref Vector3F vec, ref Vector3F min, ref Vector3F max, out Vector3F result)
        {
            result = new Vector3F();
            result.X = vec.X < min.X ? min.X : vec.X > max.X ? max.X : vec.X;
            result.Y = vec.Y < min.Y ? min.Y : vec.Y > max.Y ? max.Y : vec.Y;
            result.Z = vec.Z < min.Z ? min.Z : vec.Z > max.Z ? max.Z : vec.Z;
        }

        #endregion
        #endregion

        #region Public Methods
        /// <summary>
        /// Scale the vector so that its length is 1.
        /// </summary>
        public Vector3F Normalize()
        {
            if (Length == 0) return this;

            float length = 1f / Length;

            X *= length;
            Y *= length;
            Z *= length;

            return this;
        }
        /// <summary>
        /// Clamps vector values to zero using a given tolerance value.
        /// </summary>
        /// <param name="tolerance">The tolerance to use.</param>
        /// <remarks>
        /// The vector values that are close to zero within the given tolerance are set to zero.
        /// </remarks>
        public void ClampZero(float tolerance)
        {
            X = MathFunctions.Clamp(X, 0, tolerance);
            Y = MathFunctions.Clamp(Y, 0, tolerance);
            Z = MathFunctions.Clamp(Z, 0, tolerance);
        }
        /// <summary>
        /// Clamps vector values to zero using the default tolerance value.
        /// </summary>
        /// <remarks>
        /// The vector values that are close to zero within the given tolerance are set to zero.
        /// The tolerance value used is <see cref="MathFunctions.EpsilonD"/>
        /// </remarks>
        public void ClampZero()
        {
            X = MathFunctions.Clamp(X, 0);
            Y = MathFunctions.Clamp(Y, 0);
            Z = MathFunctions.Clamp(Z, 0);
        }
        public float Dot(Vector3F vector) => DotProduct(this, vector);
        public Vector3F Cross(Vector3F vector) => CrossProduct(this, vector);
        #endregion

        #region System.Object Overrides
        /// <summary>
        /// Returns the hashcode for this instance.
        /// </summary>
        /// <returns>A 32-bit signed integer hash code.</returns>
        public override int GetHashCode()
        {
            return X.GetHashCode() ^ Y.GetHashCode() ^ Z.GetHashCode();
        }
        /// <summary>
        /// Returns a value indicating whether this instance is equal to
        /// the specified object.
        /// </summary>
        /// <param name="obj">An object to compare to this instance.</param>
        /// <returns><see langword="true"/> if <paramref name="obj"/> is a <see cref="Vector3F"/> and has the same values as this instance; otherwise, <see langword="false"/>.</returns>
        public override bool Equals(object obj)
        {
            if (obj is Vector3F)
            {
                Vector3F v = (Vector3F)obj;
                return X == v.X && Y == v.Y && Z == v.Z;
            }
            return false;
        }
        /// <summary>
        /// Returns a string representation of this object.
        /// </summary>
        /// <returns>A string representation of this object.</returns>
        public override string ToString()
        {
            return string.Format("{0}, {1}, {2}", X, Y, Z);
        }
        #endregion

        #region Comparison Operators
        /// <summary>
        /// Tests whether two specified vectors are equal.
        /// </summary>
        /// <param name="left">A <see cref="Vector3F"/> instance.</param>
        /// <param name="right">A <see cref="Vector3F"/> instance.</param>
        /// <returns><see langword="true"/> if the two vectors are equal; otherwise, <see langword="false"/>.</returns>
        public static bool operator ==(Vector3F left, Vector3F right)
        {
            return Equals(left, right);
        }
        /// <summary>
        /// Tests whether two specified vectors are not equal.
        /// </summary>
        /// <param name="left">A <see cref="Vector3F"/> instance.</param>
        /// <param name="right">A <see cref="Vector3F"/> instance.</param>
        /// <returns><see langword="true"/> if the two vectors are not equal; otherwise, <see langword="false"/>.</returns>
        public static bool operator !=(Vector3F left, Vector3F right)
        {
            return !Equals(left, right);
        }

        /// <summary>
        /// Tests if a vector's components are greater than another vector's components.
        /// </summary>
        /// <param name="left">A <see cref="Vector3F"/> instance.</param>
        /// <param name="right">A <see cref="Vector3F"/> instance.</param>
        /// <returns><see langword="true"/> if the left-hand vector's components are greater than the right-hand vector's component; otherwise, <see langword="false"/>.</returns>
        public static bool operator >(Vector3F left, Vector3F right)
        {
            return
                left.X > right.X &&
                left.Y > right.Y &&
                left.Z > right.Z;
        }
        /// <summary>
        /// Tests if a vector's components are smaller than another vector's components.
        /// </summary>
        /// <param name="left">A <see cref="Vector3F"/> instance.</param>
        /// <param name="right">A <see cref="Vector3F"/> instance.</param>
        /// <returns><see langword="true"/> if the left-hand vector's components are smaller than the right-hand vector's component; otherwise, <see langword="false"/>.</returns>
        public static bool operator <(Vector3F left, Vector3F right)
        {
            return
                left.X < right.X &&
                left.Y < right.Y &&
                left.Z < right.Z;
        }
        /// <summary>
        /// Tests if a vector's components are greater or equal than another vector's components.
        /// </summary>
        /// <param name="left">A <see cref="Vector3F"/> instance.</param>
        /// <param name="right">A <see cref="Vector3F"/> instance.</param>
        /// <returns><see langword="true"/> if the left-hand vector's components are greater or equal than the right-hand vector's component; otherwise, <see langword="false"/>.</returns>
        public static bool operator >=(Vector3F left, Vector3F right)
        {
            return
                left.X >= right.X &&
                left.Y >= right.Y &&
                left.Z >= right.Z;
        }
        /// <summary>
        /// Tests if a vector's components are smaller or equal than another vector's components.
        /// </summary>
        /// <param name="left">A <see cref="Vector3F"/> instance.</param>
        /// <param name="right">A <see cref="Vector3F"/> instance.</param>
        /// <returns><see langword="true"/> if the left-hand vector's components are smaller or equal than the right-hand vector's component; otherwise, <see langword="false"/>.</returns>
        public static bool operator <=(Vector3F left, Vector3F right)
        {
            return
                left.X <= right.X &&
                left.Y <= right.Y &&
                left.Z <= right.Z;
        }
        #endregion

        #region Unary Operators
        /// <summary>
        /// Negates the values of the given vector.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <returns>A new <see cref="Vector3F"/> instance containing the negated values.</returns>
        public static Vector3F operator -(Vector3F vector)
        {
            return Negate(vector);
        }
        #endregion

        #region Binary Operators
        /// <summary>
        /// Adds two vectors.
        /// </summary>
        /// <param name="left">A <see cref="Vector3F"/> instance.</param>
        /// <param name="right">A <see cref="Vector3F"/> instance.</param>
        /// <returns>A new <see cref="Vector3F"/> instance containing the sum.</returns>
        public static Vector3F operator +(Vector3F left, Vector3F right)
        {
            return Add(left, right);
        }
        /// <summary>
        /// Adds a vector and a scalar.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <param name="scalar">A single-precision floating-point number.</param>
        /// <returns>A new <see cref="Vector3F"/> instance containing the sum.</returns>
        public static Vector3F operator +(Vector3F vector, float scalar)
        {
            return Add(vector, scalar);
        }
        /// <summary>
        /// Adds a vector and a scalar.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <param name="scalar">A single-precision floating-point number.</param>
        /// <returns>A new <see cref="Vector3F"/> instance containing the sum.</returns>
        public static Vector3F operator +(float scalar, Vector3F vector)
        {
            return Add(vector, scalar);
        }
        /// <summary>
        /// Subtracts a vector from a vector.
        /// </summary>
        /// <param name="left">A <see cref="Vector3F"/> instance.</param>
        /// <param name="right">A <see cref="Vector3F"/> instance.</param>
        /// <returns>A new <see cref="Vector3F"/> instance containing the difference.</returns>
        /// <remarks>
        ///	result[i] = left[i] - right[i].
        /// </remarks>
        public static Vector3F operator -(Vector3F left, Vector3F right)
        {
            return Subtract(left, right);
        }
        /// <summary>
        /// Subtracts a scalar from a vector.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <param name="scalar">A single-precision floating-point number.</param>
        /// <returns>A new <see cref="Vector3F"/> instance containing the difference.</returns>
        /// <remarks>
        /// result[i] = vector[i] - scalar
        /// </remarks>
        public static Vector3F operator -(Vector3F vector, float scalar)
        {
            return Subtract(vector, scalar);
        }
        /// <summary>
        /// Subtracts a vector from a scalar.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <param name="scalar">A single-precision floating-point number.</param>
        /// <returns>A new <see cref="Vector3F"/> instance containing the difference.</returns>
        /// <remarks>
        /// result[i] = scalar - vector[i]
        /// </remarks>
        public static Vector3F operator -(float scalar, Vector3F vector)
        {
            return Subtract(scalar, vector);
        }
        /// <summary>
        /// Multiplies a vector by a scalar.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <param name="scalar">A single-precision floating-point number.</param>
        /// <returns>A new <see cref="Vector3F"/> containing the result.</returns>
        public static Vector3F operator *(Vector3F vector, float scalar)
        {
            return Multiply(vector, scalar);
        }
        /// <summary>
        /// Multiplies a vector by a scalar.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <param name="scalar">A single-precision floating-point number.</param>
        /// <returns>A new <see cref="Vector3F"/> containing the result.</returns>
        public static Vector3F operator *(float scalar, Vector3F vector)
        {
            return Multiply(vector, scalar);
        }
        public static Vector3F operator *(Vector3F left, Vector3F right)
        {
            return Multiply(left, right);
        }
        /// <summary>
        /// Divides a vector by a scalar.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <param name="scalar">A scalar</param>
        /// <returns>A new <see cref="Vector3F"/> containing the quotient.</returns>
        /// <remarks>
        /// result[i] = vector[i] / scalar;
        /// </remarks>
        public static Vector3F operator /(Vector3F vector, float scalar)
        {
            return Divide(vector, scalar);
        }
        /// <summary>
        /// Divides a scalar by a vector.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <param name="scalar">A scalar</param>
        /// <returns>A new <see cref="Vector3F"/> containing the quotient.</returns>
        /// <remarks>
        /// result[i] = scalar / vector[i]
        /// </remarks>
        public static Vector3F operator /(float scalar, Vector3F vector)
        {
            return Divide(scalar, vector);
        }
        #endregion

        #region Array Indexing Operator
        /// <summary>
        /// Indexer ( [x, y, z] ).
        /// </summary>
        public float this[int index]
        {
            get
            {
                switch (index)
                {
                    case 0:
                        return X;
                    case 1:
                        return Y;
                    case 2:
                        return Z;
                    default:
                        throw new IndexOutOfRangeException();
                }
            }
            set
            {
                switch (index)
                {
                    case 0:
                        X = value;
                        break;
                    case 1:
                        Y = value;
                        break;
                    case 2:
                        Z = value;
                        break;
                    default:
                        throw new IndexOutOfRangeException();
                }
            }

        }
        #endregion

        #region Conversion Operators
        /// <summary>
        /// Converts the vector to an array of single-precision floating point values.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <returns>An array of single-precision floating point values.</returns>
        public static explicit operator float[](Vector3F vector)
        {
            float[] array = new float[3];
            array[0] = vector.X;
            array[1] = vector.Y;
            array[2] = vector.Z;
            return array;
        }
        /// <summary>
        /// Converts the vector to a <see cref="System.Collections.Generic.List"/> of single-precision floating point values.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <returns>A <see cref="System.Collections.Generic.List"/> of single-precision floating point values.</returns>
        public static explicit operator List<float>(Vector3F vector)
        {
            List<float> list = new List<float>(3);
            list.Add(vector.X);
            list.Add(vector.Y);
            list.Add(vector.Z);

            return list;
        }
        /// <summary>
        /// Converts the vector to a <see cref="System.Collections.Generic.LinkedList"/> of single-precision floating point values.
        /// </summary>
        /// <param name="vector">A <see cref="Vector3F"/> instance.</param>
        /// <returns>A <see cref="System.Collections.Generic.LinkedList"/> of single-precision floating point values.</returns>
        public static explicit operator LinkedList<float>(Vector3F vector)
        {
            LinkedList<float> list = new LinkedList<float>();
            list.AddLast(vector.X);
            list.AddLast(vector.Y);
            list.AddLast(vector.Z);

            return list;
        }
        public static implicit operator Vector3D(Vector3F vector) => new Vector3D(vector.X, vector.Y, vector.Z);
        public static implicit operator Vector3F(Vector3D vector) => new Vector3F((float)vector.X, (float)vector.Y, (float)vector.Z);
        #endregion
        /// <summary>Indicates whether the current vector is equal to another vector.</summary>
        /// <param name="other">A vector to compare with this vector.</param>
        /// <returns>true if the current vector is equal to the vector parameter; otherwise, false.</returns>
        public bool Equals(Vector3F other)
        {
            return
                X == other.X &&
                Y == other.Y &&
                Z == other.Z;
        }
    }

    #region Vector3Extensions

    /// <summary>
    /// A class that provides extension methods to fix discrepancies between Vector3 implementations.
    /// </summary>
    public static class Vector3Extensions
    {
        /// <summary>
        /// Calculates the component-wise minimum of two vectors.
        /// </summary>
        /// <param name="left">A vector.</param>
        /// <param name="right">Another vector.</param>
        /// <param name="result">The component-wise minimum of the two vectors.</param>
        public static void ComponentMin(ref Vector3F left, ref Vector3F right, out Vector3F result)
        {
            Vector3F.ComponentMin(ref left, ref right, out result);
        }
        /// <summary>
        /// Calculates the component-wise maximum of two vectors.
        /// </summary>
        /// <param name="left">A vector.</param>
        /// <param name="right">Another vector.</param>
        /// <param name="result">The component-wise maximum of the two vectors.</param>
        public static void ComponentMax(ref Vector3F left, ref Vector3F right, out Vector3F result)
        {
            Vector3F.ComponentMax(ref left, ref right, out result);
        }

        /// <summary>
        /// Calculates the distance between two points on the XZ plane.
        /// </summary>
        /// <param name="a">A point.</param>
        /// <param name="b">Another point.</param>
        /// <returns>The distance between the two points.</returns>
        public static float Distance2D(Vector3F a, Vector3F b)
        {
            float result;
            Distance2D(ref a, ref b, out result);
            return result;
        }

        /// <summary>
        /// Calculates the distance between two points on the XZ plane.
        /// </summary>
        /// <param name="a">A point.</param>
        /// <param name="b">Another point.</param>
        /// <param name="dist">The distance between the two points.</param>
        public static void Distance2D(ref Vector3F a, ref Vector3F b, out float dist)
        {
            float dx = b.X - a.X;
            float dz = b.Z - a.Z;
            dist = (float)Math.Sqrt(dx * dx + dz * dz);
        }

        /// <summary>
        /// Calculates the dot product of two vectors projected onto the XZ plane.
        /// </summary>
        /// <param name="left">A vector.</param>
        /// <param name="right">Another vector</param>
        /// <param name="result">The dot product of the two vectors.</param>
        public static void Dot2D(ref Vector3F left, ref Vector3F right, out float result)
        {
            result = left.X * right.X + left.Z * right.Z;
        }

        /// <summary>
        /// Calculates the dot product of two vectors projected onto the XZ plane.
        /// </summary>
        /// <param name="left">A vector.</param>
        /// <param name="right">Another vector</param>
        /// <returns>The dot product</returns>
        public static float Dot2D(ref Vector3F left, ref Vector3F right)
        {
            return left.X * right.X + left.Z * right.Z;
        }

        /// <summary>
        /// Calculates the cross product of two vectors (formed from three points)
        /// </summary>
        /// <param name="p1">The first point</param>
        /// <param name="p2">The second point</param>
        /// <param name="p3">The third point</param>
        /// <returns>The 2d cross product</returns>
        public static float Cross2D(Vector3F p1, Vector3F p2, Vector3F p3)
        {
            float result;
            Cross2D(ref p1, ref p2, ref p3, out result);
            return result;
        }

        /// <summary>
        /// Calculates the cross product of two vectors (formed from three points)
        /// </summary>
        /// <param name="p1">The first point</param>
        /// <param name="p2">The second point</param>
        /// <param name="p3">The third point</param>
        /// <param name="result">The 2d cross product</param>
        public static void Cross2D(ref Vector3F p1, ref Vector3F p2, ref Vector3F p3, out float result)
        {
            float u1 = p2.X - p1.X;
            float v1 = p2.Z - p1.Z;
            float u2 = p3.X - p1.X;
            float v2 = p3.Z - p1.Z;

            result = u1 * v2 - v1 * u2;
        }

        /// <summary>
        /// Calculates the perpendicular dot product of two vectors projected onto the XZ plane.
        /// </summary>
        /// <param name="a">A vector.</param>
        /// <param name="b">Another vector.</param>
        /// <param name="result">The perpendicular dot product on the XZ plane.</param>
        public static void PerpDotXZ(ref Vector3F a, ref Vector3F b, out float result)
        {
            result = a.X * b.Z - a.Z * b.X;
        }

        public static void CalculateSlopeAngle(ref Vector3F vec, out float angle)
        {
            Vector3F up = Vector3F.YAxis;
            float dot;
            Vector3F.DotProduct(ref vec, ref up, out dot);
            angle = (float)Math.Acos(dot);
        }

        public static bool AlmostEqual(ref Vector3F a, ref Vector3F b)
        {
            float threshold = (1.0f / 16384.0f);
            return AlmostEqual(ref a, ref b, threshold);
        }

        public static bool AlmostEqual(ref Vector3F a, ref Vector3F b, float threshold)
        {
            float threshSq = threshold * threshold;
            float distSq = (b - a).LengthSquared;

            return distSq < threshold;
        }
    }
    #endregion

    #region Vector3FConverter class
    /// <summary>
    /// Converts a <see cref="Vector3F"/> to and from string representation.
    /// </summary>
    public class Vector3FConverter : ExpandableObjectConverter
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
        /// <param name="culture">A <see cref="System.Globalization.CultureInfo"/> object. If a null reference (Nothing in Visual Basic) is passed, the current culture is assumed.</param>
        /// <param name="value">The <see cref="object"/> to convert.</param>
        /// <param name="destinationType">The Type to convert the <paramref name="value"/> parameter to.</param>
        /// <returns>An <see cref="object"/> that represents the converted value.</returns>
        public override object ConvertTo(ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, Type destinationType)
        {
            if (destinationType == typeof(string) && value is Vector3F)
            {
                Vector3F v = (Vector3F)value;
                return v.ToString();
            }

            return base.ConvertTo(context, culture, value, destinationType);
        }
        /// <summary>
        /// Converts the given object to the type of this converter, using the specified context and culture information.
        /// </summary>
        /// <param name="context">An <see cref="ITypeDescriptorContext"/> that provides a format context.</param>
        /// <param name="culture">The <see cref="System.Globalization.CultureInfo"/> to use as the current culture. </param>
        /// <param name="value">The <see cref="object"/> to convert.</param>
        /// <returns>An <see cref="object"/> that represents the converted value.</returns>
        /// <exception cref="ParseException">Failed parsing from string.</exception>
        public override object ConvertFrom(ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value)
        {
            if (value.GetType() == typeof(string))
            {
                return Vector3F.Parse((string)value);
            }

            return base.ConvertFrom(context, culture, value);
        }

        /// <summary>
        /// Returns whether this object supports a standard set of values that can be picked from a list.
        /// </summary>
        /// <param name="context">An <see cref="ITypeDescriptorContext"/> that provides a format context.</param>
        /// <returns><b>true</b> if <see cref="GetStandardValues"/> should be called to find a common set of values the object supports; otherwise, <b>false</b>.</returns>
        public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
        {
            return true;
        }

        /// <summary>
        /// Returns a collection of standard values for the data type this type converter is designed for when provided with a format context.
        /// </summary>
        /// <param name="context">An <see cref="ITypeDescriptorContext"/> that provides a format context that can be used to extract additional information about the environment from which this converter is invoked. This parameter or properties of this parameter can be a null reference.</param>
        /// <returns>A <see cref="TypeConverter.StandardValuesCollection"/> that holds a standard set of valid values, or a null reference (Nothing in Visual Basic) if the data type does not support a standard set of values.</returns>
        public override StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
        {
            StandardValuesCollection svc =
                new StandardValuesCollection(new object[4] { Vector3F.Zero, Vector3F.XAxis, Vector3F.YAxis, Vector3F.ZAxis });

            return svc;
        }
    }
    #endregion
}
