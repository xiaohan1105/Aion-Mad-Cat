// Copyright (c) 2014 Robert Rouhani <robert.rouhani@gmail.com> and other contributors (see CONTRIBUTORS file).
// Licensed under the MIT License - https://raw.github.com/Robmaister/SharpNav/master/LICENSE

using Common.Models.Maths.Bounding;
using Common.Models.Maths.Core;
using Common.Models.Maths.Geometry3D;
using NavEngine.Compact;
using NavEngine.Pathfinding;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NavEngine.NavMeshs
{
	//TODO right now this is basically an alias for TiledNavMesh. Fix this in the future.

	/// <summary>
	/// A TiledNavMesh generated from a collection of triangles and some settings
	/// </summary>
	public class NavMesh : TiledNavMesh
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="NavMesh" /> class.
		/// </summary>
		/// <param name="builder">The NavMeshBuilder data</param>
		public NavMesh(NavMeshBuilder builder)
			: base(builder)
		{
		}

		/// <summary>
		/// Generates a <see cref="NavMesh"/> given a collection of triangles and some settings.
		/// </summary>
		/// <param name="triangles">The triangles that form the level.</param>
		/// <param name="settings">The settings to generate with.</param>
		/// <returns>A <see cref="NavMesh"/>.</returns>
		public static NavMesh Generate(IEnumerable<Triangle3F> triangles, NavMeshGenerationSettings settings)
		{
			BoundingBox3F bounds = triangles.GetBoundingBox();
			var hf = new Heightfield(bounds, settings);
			Console.WriteLine($"		RasterizeTriangles...");
			hf.RasterizeTriangles(triangles, Area.Default);
			hf.FilterLedgeSpans(settings.VoxelAgentHeight, settings.VoxelMaxClimb);
			hf.FilterLowHangingWalkableObstacles(settings.VoxelMaxClimb);
			hf.FilterWalkableLowHeightSpans(settings.VoxelAgentHeight);

			Console.WriteLine($"		CompactHeightfield...");
			var chf = new CompactHeightfield(hf, settings);

			chf.Erode(settings.VoxelAgentRadius);
			chf.BuildDistanceField();
			chf.BuildRegions(2, settings.MinRegionSize, settings.MergedRegionSize);

			var cont = chf.BuildContourSet(settings);

			Console.WriteLine($"		PolyMesh...");
			var polyMesh = new PolyMesh(cont, settings);

			Console.WriteLine($"		PolyMeshDetail...");
			var polyMeshDetail = new PolyMeshDetail(polyMesh, chf, settings);

			Console.WriteLine($"		NavMeshBuild...");
			var buildData = new NavMeshBuilder(polyMesh, polyMeshDetail, new Pathfinding.OffMeshConnection[0], settings);

			return new NavMesh(buildData);
		}

		public void Generate2(IEnumerable<Triangle3F> triangles, NavMeshGenerationSettings settings)
        {
			BoundingBox3F bounds = triangles.GetBoundingBox();
            #region NavMesh
            var hf = new Heightfield(bounds, settings);
			Console.WriteLine($"		RasterizeTriangles...");
			hf.RasterizeTriangles(triangles, Area.Default);
			hf.FilterLedgeSpans(settings.VoxelAgentHeight, settings.VoxelMaxClimb);
			hf.FilterLowHangingWalkableObstacles(settings.VoxelMaxClimb);
			hf.FilterWalkableLowHeightSpans(settings.VoxelAgentHeight);

			Console.WriteLine($"		CompactHeightfield...");
			var chf = new CompactHeightfield(hf, settings);

			chf.Erode(settings.VoxelAgentRadius);
			chf.BuildDistanceField();
			chf.BuildRegions(2, settings.MinRegionSize, settings.MergedRegionSize);

			var cont = chf.BuildContourSet(settings);

			Console.WriteLine($"		PolyMesh...");
			var polyMesh = new PolyMesh(cont, settings);

			Console.WriteLine($"		PolyMeshDetail...");
			var polyMeshDetail = new PolyMeshDetail(polyMesh, chf, settings);

			Console.WriteLine($"		NavMeshBuild...");
			var buildData = new NavMeshBuilder(polyMesh, polyMeshDetail, new Pathfinding.OffMeshConnection[0], settings);
			#endregion
			var tiledMesh = new TiledNavMesh(buildData);

            int gw = (int)((bounds.Max.X - bounds.Min.X) / settings.CellSize + 0.5f);
			int gh = (int)((bounds.Max.Z - bounds.Min.Z) / settings.CellSize + 0.5f);
			int ts = settings.TileSize;
			int tw = (gw + ts - 1) / ts;
			int th = (gh + ts - 1) / ts;
			float tcs = settings.TileSize * settings.CellSize;

			BoundingBox3F lastBounds = new BoundingBox3F();

			for (int z = 0; z < th; z++)
			{
				for (int x = 0; x < tw; x++)
				{
					lastBounds.Min.X = bounds.Min.X + x * tcs;
					lastBounds.Min.Y = bounds.Min.Y;
					lastBounds.Min.Z = bounds.Min.Z + z * tcs;

					lastBounds.Max.X = bounds.Min.X + (x + 1) * tcs;
					lastBounds.Max.Y = bounds.Max.Y;
					lastBounds.Max.Z = bounds.Min.Z + (z + 1) * tcs;


				}
			}
		}
	}
}
