using MathCore;
using NavEngineCore.Detour;
using NavEngineCore.NavMesh;
using System;

namespace NavEngineCore
{
    // A query belongs to a navmesh and once the navmesh is disposed, it can no longer be used.  It will simply return invalid results once it's navmesh is disposed.
    //  Queries should only be allocated on the main thread, and should only be used in one thread at a time.  No parallel Unity jobs for example should use the same query.
    public struct AiNavQuery
    {
        private static int NextId = 1;

        public int NavMeshId;
        public int Id;

        public IntPtr DtQuery;

        public AiNavQuery(AiNavMesh navmesh, int maxNodes)
        {
            NavMeshId = navmesh.Id;

            Id = NextId;
            NextId++;

            DtQuery = Navigation.Query.Create(navmesh.DtNavMesh, maxNodes);
            if (DtQuery == IntPtr.Zero)
            {
                throw new ApplicationException("Unable to create query");
            }

            AiNavWorld.Instance.RegisterQuery(this);
        }

        public void Dispose()
        {
            AiNavWorld.Instance.UnregisterQuery(Id);
            if (DtQuery != IntPtr.Zero)
            {
                Navigation.Query.Destroy(DtQuery);
                DtQuery = IntPtr.Zero;
            }
        }

        public unsafe bool HasPath(NavQuerySettings querySettings, Vector3F start, Vector3F end)
        {
            if (DtQuery == IntPtr.Zero)
                return false;

            DtPathFindQuery query;
            query.Source = start;
            query.Target = end;
            query.MaxPathPoints = querySettings.MaxPathPoints;
            query.FindNearestPolyExtent = querySettings.FindNearestPolyExtent;

            int result = Navigation.Query.HasPath(DtQuery, ref query);
            return result == 1;
        }

        public unsafe bool TryFindPath(NavQuerySettings querySettings, Vector3F start, Vector3F end, Vector3F* path, out int pathLength)
        {
            pathLength = 0;
            if (DtQuery == IntPtr.Zero)
                return false;

            DtPathFindQuery query;
            query.Source = start;
            query.Target = end;
            query.MaxPathPoints = querySettings.MaxPathPoints;
            query.FindNearestPolyExtent = querySettings.FindNearestPolyExtent;
            DtPathFindResult queryResult;

            queryResult.PathPoints = new IntPtr(path);
            Navigation.Query.FindStraightPath(DtQuery, ref query, new IntPtr(&queryResult));
            if (!queryResult.PathFound)
                return false;

            pathLength = queryResult.NumPathPoints;
            return true;
        }

        // SamplePosition does not use the detail mesh, height will not match surface
        public bool SamplePosition(Vector3F point, float range, out Vector3F result)
        {
            Vector3F extent = new Vector3F(range, range, range);
            return Navigation.Query.SamplePosition(DtQuery, ref point, ref extent, out result) == 1;
        }

        public bool SamplePosition(Vector3F point, Vector3F extent, out Vector3F result)
        {
            return Navigation.Query.SamplePosition(DtQuery, ref point, ref extent, out result) == 1;
        }

        // GetLocation is the same as SamplePosition but it does use the detail mesh, returning the surface height
        public bool GetLocation(Vector3F point, Vector3F extent, out Vector3F result)
        {
            return Navigation.Query.GetLocation(DtQuery, ref point, ref extent, out result) == 1;
        }

        public bool GetRandomPosition(ref Vector3F result)
        {
            return Navigation.Query.GetRandomPosition(DtQuery, ref result) == 1;
        }

        public bool IsValid()
        {
            return Navigation.Query.IsValid(DtQuery) == 1;
        }

        public void Invalidate()
        {
            Navigation.Query.Invalidate(DtQuery);
        }

    }
}
