using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace Common.Models.Colors
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public struct ColorRGBA : ICloneable, IEquatable<ColorRGBA>
    {
        #region Variables
        public byte R;
        public byte G;
        public byte B;
        public byte A;
        #endregion
        public ColorRGBA(ColorRGBA color)
        {
            R = color.R;
            G = color.G;
            B = color.B;
            A = color.A;
        }
        public ColorRGBA(byte r, byte g, byte b, byte a)
        {
            R = r;
            G = g;
            B = b;
            A = a;
        }
        public void Invert()
        {
            var r = R;
            R = B;
            B = r;
        }
        public static readonly ColorRGBA Zero = new ColorRGBA(0, 0, 0, 0);
        public static explicit operator ColorRGB(ColorRGBA color)
        {
            return new ColorRGB(color.R, color.G, color.B);
        }
        public static explicit operator int(ColorRGBA color)
        {
            return color.R << 16 | color.G << 8 | color.B | color.A << 24;//TODO color
        }
        public static explicit operator ColorRGBA(int color)
        {
            return new ColorRGBA((byte)((color >> 16) & 0xFF), (byte)((color >> 8) & 0xFF), (byte)(color & 0xFF), (byte)((color >> 24) & 0xFF));
        }
        public static explicit operator ColorRGBA(string color)
        {
            string[] splittedArr = color.Split(",");
            return new ColorRGBA(byte.Parse(splittedArr[0]), byte.Parse(splittedArr[1]), byte.Parse(splittedArr[2]), byte.Parse(splittedArr[3]));
        }
        public static explicit operator ColorRGBA(int? color)
        {
            if (color.HasValue)
                return (ColorRGBA)color.Value;
            else
                return Zero;
        }
        object ICloneable.Clone()
        {
            return new ColorRGBA(this);
        }
        /// <summary>
        /// Creates an exact copy of this <see cref="Vector3F"/> object.
        /// </summary>
        /// <returns>The <see cref="Vector3F"/> object this method creates.</returns>
        public ColorRGBA Clone()
        {
            return new ColorRGBA(this);
        }

        public bool Equals([AllowNull] ColorRGBA other)
        {
            return R == other.R && G == other.G && B == other.B && A == other.A;
        }
    }
}
