using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Microsoft.Xna.Framework.Graphics;

namespace GeoLevelEditorCore.Util
{
    public static class VertexBufferUtil
    {
        // Splits vertices into multiple buffers to stay within the size limit.
        public static IEnumerable<VertexBuffer> CreateLargeVertexBuffer<T>(GraphicsDevice GraphicsDevice, IEnumerable<T> v) where T : struct
        {
            // VertexBuffer limit is 128MB:
            // https://docs.microsoft.com/en-us/windows/desktop/direct3d11/overviews-direct3d-11-resources-limits
            // Going over the limit causes the creation of the next VertexBuffer to fail with:
            // HRESULT: [0x887A0005], Module: [SharpDX.DXGI], ApiCode: [DXGI_ERROR_DEVICE_REMOVED/DeviceRemoved], Message: Unknown

            if (v == null || v.Count() == 0)
                return null;
            int maxBufferElements = (128 * 1024 * 1024) / Marshal.SizeOf(typeof(T));
            int maxTriangleVertices = maxBufferElements / 3 * 3;

            var array = v.ToArray();

            int vCount = v.Count();

            var result = new VertexBuffer[vCount / maxTriangleVertices + 1];

            for (int i = 0; i < vCount; i += maxTriangleVertices)
            {
                int curSize = Math.Min(vCount - i, maxTriangleVertices);

                var vb = new VertexBuffer(GraphicsDevice, typeof(T), curSize, BufferUsage.WriteOnly);
                vb.SetData(array, i, curSize);

                result[i / maxTriangleVertices] = vb;
            }
            return result;
        }
    }
}
