using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;

namespace Common.Models.Colors
{
    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public struct ColorRGB : ICloneable, IEquatable<ColorRGB>
    {
        #region Variables
        public byte R;
        public byte G;
        public byte B;
        #endregion
        public ColorRGB(ColorRGB color)
        {
            R = color.R;
            G = color.G;
            B = color.B;
        }
        public ColorRGB(byte r, byte g, byte b)
        {
            R = r;
            G = g;
            B = b;
        }
        public void Invert()
        {
            var r = R;
            R = B;
            B = r;
        }
        public static readonly ColorRGB Zero = new ColorRGB(0, 0, 0);
        public static explicit operator int(ColorRGB color)
        {
            return color.R << 16 | color.G << 8 | color.B;//TODO color
        }
        public static explicit operator ColorRGBA(ColorRGB color)
        {
            return new ColorRGBA(color.R, color.G, color.B, 0);
        }
        public static explicit operator ColorRGB(int color)
        {
            return new ColorRGB((byte)((color >> 16) & 0xFF), (byte)((color >> 8) & 0xFF), (byte)(color & 0xFF));
        }
        public static explicit operator ColorRGB(string color)
        {
            string[] splittedArr = color.Split(",");
            return new ColorRGB(byte.Parse(splittedArr[0]), byte.Parse(splittedArr[1]), byte.Parse(splittedArr[2]));
        }
        public static explicit operator ColorRGB(int? color)
        {
            if (color.HasValue)
                return (ColorRGB)color.Value;
            else
                return Zero;
        }
        object ICloneable.Clone()
        {
            return new ColorRGB(this);
        }
        /// <summary>
        /// Creates an exact copy of this <see cref="Vector3F"/> object.
        /// </summary>
        /// <returns>The <see cref="Vector3F"/> object this method creates.</returns>
        public ColorRGB Clone()
        {
            return new ColorRGB(this);
        }

        public bool Equals([AllowNull] ColorRGB other)
        {
            return R == other.R && G == other.G && B == other.B;
        }
    }
}
