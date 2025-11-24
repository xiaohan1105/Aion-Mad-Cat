using MathCore;
using MathCore.Geometry3D.Bounding;
using System;
using System.Collections.Generic;

namespace NavEngineCore.NavMesh
{
    public class NavMeshBuildUtils
    {
        /// <summary>
        /// Check which tiles overlap a given bounding box
        /// </summary>
        /// <param name="settings"></param>
        /// <param name="boundingBox"></param>
        /// <returns></returns>
        public static List<Vector2I> GetOverlappingTiles(NavMeshBuildSettings settings, BoundingBox3F boundingBox)
        {
            List<Vector2I> ret = new List<Vector2I>();
            float tcs = settings.TileSize * settings.CellSize;
            Vector2F start = new Vector2F(boundingBox.Min.X, boundingBox.Min.Z) / tcs;
            Vector2F end = new Vector2F(boundingBox.Max.X, boundingBox.Max.Z) / tcs;

            Vector2I startTile = new Vector2I(
                (int)Math.Floor(start.X),
                (int)Math.Floor(start.Y));
            Vector2I endTile = new Vector2I(
                (int)Math.Ceiling(end.X),
                (int)Math.Ceiling(end.Y));

            for (int y = startTile.Y; y < endTile.Y; y++)
            {
                for (int x = startTile.X; x < endTile.X; x++)
                {
                    ret.Add(new Vector2I(x, y));
                }
            }
            return ret;
        }

        /// <summary>
        /// Snaps a <see cref="BoundingBox3F"/>'s height according to the given <see cref="NavMeshBuildSettings"/>
        /// </summary>
        /// <param name="settings">The build settings</param>
        /// <param name="boundingBox">Reference to the bounding box to snap</param>
        public static void SnapBoundingBoxToCellHeight(NavMeshBuildSettings settings, ref BoundingBox3F boundingBox)
        {
            // Snap Y to tile height to avoid height differences between tiles
            boundingBox.Min.Y = (float)Math.Floor(boundingBox.Min.Y / settings.CellHeight) * settings.CellHeight;
            boundingBox.Max.Y = (float)Math.Ceiling(boundingBox.Max.Y / settings.CellHeight) * settings.CellHeight;
        }

        /// <summary>
        /// Calculates X-Z span for a navigation mesh tile. The Y-axis will span from <see cref="float.MinValue"/> to <see cref="float.MaxValue"/>
        /// </summary>
        public static BoundingBox3F CalculateTileBoundingBox(NavMeshBuildSettings settings, Vector2I tileCoord)
        {
            float tcs = settings.TileSize * settings.CellSize;
            Vector2F tileMin = new Vector2F(tileCoord.X * tcs, tileCoord.Y * tcs);
            Vector2F tileMax = tileMin + new Vector2F(tcs, tcs);

            BoundingBox3F boundingBox = default;
            boundingBox.Min.X = tileMin.X;
            boundingBox.Min.Z = tileMin.Y;
            boundingBox.Max.X = tileMax.X;
            boundingBox.Max.Z = tileMax.Y;
            boundingBox.Min.Y = float.MinValue;
            boundingBox.Max.Y = float.MaxValue;

            return boundingBox;
        }

    }
}
