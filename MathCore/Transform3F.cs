using System;
using System.Collections.Generic;
using System.Text;

namespace MathCore
{
    /// <summary>
    /// Represents a 3D transformation
    /// </summary>
    [Serializable]
    public class Transform3F : ICloneable
    {
        #region Enums
        public enum Axis
        {
            X
            , Y
            , Z
        }
        #endregion

        #region Constructors
        public Transform3F()
        {
        }
        public Transform3F(Matrix4F mat)
        {
            Matrix = mat.Clone();
        }
        public Transform3F(Transform3F transf)
        {
            Matrix = transf.Matrix.Clone();
        }
        #endregion

        #region Transform3F members
        public Vector3F Transform(Vector3F vec)
        {
            return Matrix * vec;
        }
        /// <summary>
        /// Transform vector using rotation part only of matrix
        /// </summary>
        /// <param name="vec">input vector</param>
        /// <returns></returns>
        public Vector3F TransformRot(Vector3F vec)
        {
            return MatrixRot * vec;
        }

        public Transform3F Inverse()
        {
            float m00 = Matrix.M11;//m[0][0];
            float m01 = Matrix.M12;//m[0][1];
            float m02 = Matrix.M13;//m[0][2];
            float m03 = Matrix.M14;//m[0][3];

            float m10 = Matrix.M21; //m[1][0];
            float m11 = Matrix.M22; //m[1][1];
            float m12 = Matrix.M23; //m[1][2];
            float m13 = Matrix.M24; //m[1][3];

            float m20 = Matrix.M31; //m[2][0];
            float m21 = Matrix.M32; //m[2][1];
            float m22 = Matrix.M33; //m[2][2];
            float m23 = Matrix.M34; //m[2][3];

            float t4 = m00 * m11;
            float t6 = m00 * m21;
            float t8 = m10 * m01;
            float t10 = m10 * m21;
            float t12 = m20 * m01;
            float t14 = m20 * m11;
            float d = t4 * m22 - t6 * m12 - t8 * m22 + t10 * m02 + t12 * m12 - t14 * m02;

            if (d == 0.0)
                throw new Exception("Matrix determinant is 0.0");
            float t17 = 1 / d;

            float t20 = m21 * m02;
            float t23 = m01 * m12;
            float t24 = m11 * m02;
            float t43 = m20 * m02;
            float t46 = m00 * m12;
            float t47 = m10 * m02;
            float t51 = m00 * m13;
            float t54 = m10 * m03;
            float t57 = m20 * m03;
            float inv00 = (m11 * m22 - m21 * m12) * t17;
            float inv01 = -(m01 * m22 - t20) * t17;
            float inv02 = (t23 - t24) * t17;
            float inv03 =
              -(t23 * m23 - m01 * m13 * m22 - t24 * m23 + m11 * m03 * m22 + t20 * m13 - m21 * m03 * m12) * t17;
            float inv10 = -(m10 * m22 - m20 * m12) * t17;
            float inv11 = (m00 * m22 - t43) * t17;
            float inv12 = -(t46 - t47) * t17;
            float inv13 = (t46 * m23 - t51 * m22 - t47 * m23 + t54 * m22 + t43 * m13 - t57 * m12) * t17;
            float inv20 = (t10 - t14) * t17;
            float inv21 = -(t6 - t12) * t17;
            float inv22 = (t4 - t8) * t17;
            float inv23 = -(t4 * m23 - t51 * m21 - t8 * m23 + t54 * m21 + t12 * m13 - t57 * m11) * t17;

            return new Transform3F(new Matrix4F(inv00, inv01, inv02, inv03,
                     inv10, inv11, inv12, inv13,
                     inv20, inv21, inv22, inv23,
                     0, 0, 0, 1));
        }
        #endregion

        #region ICloneable members
        /// <summary>
        /// Creates an exact copy of this <see cref="MatrixTransform3F"/> object.
        /// </summary>
        /// <returns>The <see cref="Transform3F"/> object this method creates, cast as an object.</returns>
        object ICloneable.Clone()
        {
            return new Transform3F(this);
        }
        /// <summary>
        /// Creates an exact copy of this <see cref="MatrixTransform3F"/> object.
        /// </summary>
        /// <returns>The <see cref="MatrixTransform3F"/> object this method creates.</returns>
        public Transform3F Clone()
        {
            return new Transform3F(this);
        }
        #endregion

        #region Public properties
        public Matrix4F Matrix = Matrix4F.Identity;
        public Matrix4F MatrixRot
        {
            get
            {
                return new Matrix4F(
                    Matrix.M11, Matrix.M12, Matrix.M13, 0.0f
                    , Matrix.M21, Matrix.M22, Matrix.M23, 0.0f
                    , Matrix.M31, Matrix.M32, Matrix.M33, 0.0f
                    , Matrix.M41, Matrix.M42, Matrix.M43, 1.0f);
            }
        }
        public Vector3F Rotations
        {
            get
            {
                return new Vector3F(
                    MathF.Atan2(Matrix.M32, Matrix.M33) * 180.0f / MathF.PI,
                    MathF.Asin(-Matrix.M31) * 180.0f / MathF.PI,
                    MathF.Atan2(Matrix.M21, Matrix.M11) * 180.0f / MathF.PI
                    );
            }
        }
        public Vector3F Position
        {
            get
            {
                return new Vector3F(Matrix.M14, Matrix.M24, Matrix.M34);
            }
        }
        #endregion

        #region Static methods
        /// <summary>
        /// Creates a translation transformation from a given <see cref="Vector3F"/>.
        /// </summary>
        /// <param name="vecTrans">A translation <see cref="Vector3F"/>.</param>
        /// <returns>A <see cref="Transform3F"/> object.</returns>
        public static Transform3F Translation(Vector3F vecTrans)
        {
            Matrix4F matrixTransf = Matrix4F.Identity;
            matrixTransf.M14 = vecTrans.X;
            matrixTransf.M24 = vecTrans.Y;
            matrixTransf.M34 = vecTrans.Z;
            return new Transform3F(matrixTransf);
        }
        /// <summary>
        /// Creates a rotation a rotation around X, Y or Z axis transformation 
        /// </summary>
        /// <param name="axis">Axis to rotate about</param>
        /// <param name="angle">A float angle value</param>
        /// <returns>A <see cref="Transform3F"/> object</returns>
        public static Transform3F Rotation(Axis axis, float angle)
        {
            float angleRad = angle * MathF.PI / 180.0f;
            float cosAngle = MathF.Cos(angleRad);
            float sinAngle = MathF.Sin(angleRad);

            Matrix4F matrix = Matrix4F.Identity;

            switch (axis)
            {
                case Axis.X:
                    matrix.M22 = matrix.M33 = cosAngle;
                    matrix.M32 = sinAngle;
                    matrix.M23 = -sinAngle;
                    break;
                case Axis.Y:
                    matrix.M11 = matrix.M33 = cosAngle;
                    matrix.M31 = sinAngle;
                    matrix.M13 = -sinAngle;
                    break;
                case Axis.Z:
                    matrix.M11 = matrix.M22 = cosAngle;
                    matrix.M21 = sinAngle;
                    matrix.M12 = -sinAngle;
                    break;
                default:
                    break;
            }
            return new Transform3F(matrix);
        }

        public static Transform3F RotationX(float angle)
        {
            float a = angle * MathF.PI / 180.0f;
            return new Transform3F(
                new Matrix4F(
                    1.0f, 0.0f, 0.0f, 0.0f,
                    0.0f, MathF.Cos(a), -MathF.Sin(a), 0.0f,
                    0.0f, MathF.Sin(a), MathF.Cos(a), 0.0f,
                    0.0f, 0.0f, 0.0f, 1.0f
                )
            );
        }

        public static Transform3F RotationY(float angle)
        {
            float a = angle * MathF.PI / 180.0f;
            return new Transform3F(
                new Matrix4F(
                     MathF.Cos(a), 0.0f, MathF.Sin(a), 0.0f,
                     0.0f, 1.0f, 0.0f, 0.0f,
                     -MathF.Sin(a), 0.0f, MathF.Cos(a), 0.0f,
                     0.0f, 0.0f, 0.0f, 1.0f
                )
            );
        }

        public static Transform3F RotationZ(float angle)
        {
            float a = angle * MathF.PI / 180.0f;
            return new Transform3F(
                new Matrix4F(
                     MathF.Cos(a), -MathF.Sin(a), 0.0f, 0.0f,
                     MathF.Sin(a), MathF.Cos(a), 0.0f, 0.0f,
                     0.0f, 0.0f, 1.0f, 0.0f,
                     0.0f, 0.0f, 0.0f, 1.0f
                )
            );
        }
        /// <summary>
        /// Creates a rotation around a given axis
        /// </summary>
        /// <param name="u">A <see cref="Vector3F"/> that defines the rotation axis direction</param>
        /// <param name="angle">A float angle value in degree</param>
        /// <returns>A <see cref="Transform3F"/> object</returns>
        public static Transform3F Rotation(Vector3F u, float angle)
        {
            u.Normalize();
            float angleRad = angle * MathF.PI;
            float c = MathF.Cos(angleRad);
            float s = MathF.Sin(angleRad);

            Matrix4F m = Matrix4F.Identity;

            m.M11 = u.X * u.X + (1.0f - u.X * u.X) * c;
            m.M12 = u.X * u.Y * (1.0f - c) - u.Z * s;
            m.M13 = u.X * u.Z * (1.0f - c) + u.Y * s;

            m.M21 = u.Y * u.X * (1.0f - c) + u.Z * s;
            m.M22 = u.Y * u.Y * (1.0f - u.Y * u.Y) * c;
            m.M21 = u.Y * u.Z * (1.0f - c) - u.X * s;

            m.M31 = u.Z * u.X * (1.0f - c) + u.Y * s;
            m.M32 = u.Z * u.Y * (1.0f - c) + u.X * s;
            m.M33 = u.Z * u.Z * (1.0f - u.Z * u.Z) * c;

            return new Transform3F(m);
        }
        /// <summary>
        /// Perspective
        /// </summary>
        /// <param name="d"></param>
        /// <returns></returns>
        public static Transform3F Perspective(float d)
        {
            Matrix4F m = Matrix4F.Identity;
            m.M43 = 1.0f / d;
            return new Transform3F(m);
        }
        #endregion

        #region Projections
        public static Transform3F OrthographicProjection(Vector3F viewportMin, Vector3F viewportMax, float[] sizeMin, float[] sizeMax)
        {
            Matrix4F m = Matrix4F.Identity;
            m.M11 = (sizeMax[0] - sizeMin[0]) / (viewportMax.X - viewportMin.X);
            m.M22 = (sizeMax[1] - sizeMin[1]) / (viewportMax.Y - viewportMin.Y);
            m.M33 = (sizeMax[2] - sizeMin[2]) / (viewportMax.Z - viewportMin.Z);
            m.M14 = (sizeMin[0] * viewportMax.X - sizeMax[0] * viewportMin.X) / (viewportMax.X - viewportMin.X);
            m.M24 = (sizeMin[1] * viewportMax.Y - sizeMax[1] * viewportMin.Y) / (viewportMax.Y - viewportMin.Y);
            m.M34 = (sizeMin[2] * viewportMax.Z - sizeMax[2] * viewportMin.Z) / (viewportMax.Z - viewportMin.Z);

            return new Transform3F(m);
        }
        #endregion

        #region Binary operators
        public static Transform3F operator *(Transform3F transf1, Transform3F transf2)
        {
            return new Transform3F(transf1.Matrix * transf2.Matrix);
        }
        #endregion

        #region Constants
        public static readonly Transform3F Identity = new Transform3F(Matrix4F.Identity);

        #endregion
    }
}
