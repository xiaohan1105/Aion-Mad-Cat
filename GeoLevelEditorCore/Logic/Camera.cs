using System;
using GeoLevelEditorCore.Static;
using Microsoft.Xna.Framework;

namespace GeoLevelEditorCore.Logic
{
    public class Camera
    {
        private Matrix m_projection;
        private Matrix m_view;
        private Vector3 m_position;

        public float m_yaw;
        public float m_pitch;

        public float StepSpeed = 50f;

        public Camera(Vector3 position, float yawDeg, float pitchDeg)
        {
            m_position = position;
            m_yaw = MathHelper.ToRadians(yawDeg);
            m_pitch = MathHelper.ToRadians(pitchDeg);
            UpdateProjection();
        }

        public Vector3 Position => m_position;

        public Vector3 Target => Vector3.Transform(new Vector3(0, -1, -m_pitch), Matrix.CreateRotationZ(m_yaw)) + m_position;

        public Matrix View => m_view = Matrix.CreateLookAt(m_position, Target, Vector3.UnitZ);

        public Matrix ViewFix => m_view;

        public Matrix Projection => m_projection;

        public void Forward(float stepMultipler)
        {
            m_position += Vector3.Transform(new Vector3(0, StepSpeed * -stepMultipler, 0), Matrix.CreateRotationZ(m_yaw));
        }

        public void Backward(float stepMultipler)
        {
            m_position -= Vector3.Transform(new Vector3(0, StepSpeed * -stepMultipler, 0), Matrix.CreateRotationZ(m_yaw));
        }

        public void Left(float stepMultipler)
        {
            m_position += Vector3.Transform(new Vector3(0, StepSpeed * -stepMultipler, 0), Matrix.CreateRotationZ(m_yaw + MathHelper.ToRadians(90)));
        }

        public void Right(float stepMultipler)
        {
            m_position -= Vector3.Transform(new Vector3(0, StepSpeed * -stepMultipler, 0), Matrix.CreateRotationZ(m_yaw + MathHelper.ToRadians(90)));
        }

        public void Turn(float deg)
        {
            m_yaw -= MathHelper.ToRadians(deg);
            while (m_yaw < 0) m_yaw += 2 * MathF.PI;
            while (m_yaw > MathF.PI) m_yaw -= 2 * MathF.PI;
        }

        public void Pitch(float deg)
        {
            m_pitch -= MathHelper.ToRadians(deg);

            while (m_pitch < 0) m_pitch += 2 * MathF.PI;
            while (m_pitch > MathF.PI) m_pitch -= 2 * MathF.PI;
        }

        public void MoveUp(float stepMultipler)
        {
            m_position.Z += StepSpeed * stepMultipler;
        }

        public void MoveDown(float stepMultipler)
        {
            m_position.Z -= StepSpeed * stepMultipler;
        }

        public void UpdateProjection()
        {
            m_projection = Matrix.CreatePerspectiveFieldOfView(MathF.PI / 4, ViewerSettings.g_ScreenWidth / (float)ViewerSettings.g_ScreenHeight, 1, ViewerSettings.g_FarPlane);
        }

        public override string ToString()
        {
            return $"Camera: {m_position}";
        }
    }
}
