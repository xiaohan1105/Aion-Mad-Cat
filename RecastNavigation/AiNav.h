#pragma once
#include "Detour/Include/DetourNavMesh.h"
#include "NavigationBuilder.hpp"
#include "NavigationMesh.hpp"
#include "AiCrowd.hpp"
#include "AiQuery.hpp"

#ifdef RECASTNAVIGATION_EXPORTS
#define RECASTNAVIGATION_API __declspec(dllexport)
#else
#define RECASTNAVIGATION_API __declspec(dllimport)
#endif

extern "C" RECASTNAVIGATION_API int GetVersion();

extern "C" RECASTNAVIGATION_API NavigationBuilder * CreateBuilder();
extern "C" RECASTNAVIGATION_API void DestroyBuilder(NavigationBuilder * nav);
extern "C" RECASTNAVIGATION_API void SetSettings(NavigationBuilder * nav, DtBuildSettings * buildSettings);
extern "C" RECASTNAVIGATION_API DtGeneratedData * BuildNavmesh(NavigationBuilder * nav, float3 * vertices, int numVertices, int* indices, int numIndices, uint8_t* areas);
extern "C" RECASTNAVIGATION_API void* CreateNavmesh(float cellTileSize);
extern "C" RECASTNAVIGATION_API void DestroyNavmesh(NavigationMesh * navmesh);
extern "C" RECASTNAVIGATION_API int AddTile(NavigationMesh * navmesh, uint8_t * data, int dataLength);
extern "C" RECASTNAVIGATION_API int RemoveTile(NavigationMesh * navmesh, int2 tileCoordinate);


extern "C" RECASTNAVIGATION_API void* QueryCreate(NavigationMesh * navmesh, int maxNodes);
extern "C" RECASTNAVIGATION_API void QueryDestroy(AiQuery * aiQuery);
extern "C" RECASTNAVIGATION_API void QueryInvalidate(AiQuery * aiQuery);
extern "C" RECASTNAVIGATION_API int QueryIsValid(AiQuery * aiQuery);
extern "C" RECASTNAVIGATION_API void QueryFindStraightPath(AiQuery * aiQuery, NavMeshPathfindQuery query, NavMeshPathfindResult * result);
extern "C" RECASTNAVIGATION_API int QueryHasPath(AiQuery * aiQuery, NavMeshPathfindQuery query);
extern "C" RECASTNAVIGATION_API void QueryRaycast(AiQuery * aiQuery, NavMeshRaycastQuery query, NavMeshRaycastResult * result);
extern "C" RECASTNAVIGATION_API int QuerySamplePosition(AiQuery * aiQuery, float3 point, float3 extent, float3 * result);
extern "C" RECASTNAVIGATION_API int QueryGetRandomPosition(AiQuery * aiQuery, float3 * result);
extern "C" RECASTNAVIGATION_API int QueryGetLocation(AiQuery * aiQuery, float3 point, float3 extent, float3 * result);

extern "C" RECASTNAVIGATION_API void* CrowdCreate(NavigationMesh * navmesh, int maxAgents, float maxAgentRadius);
extern "C" RECASTNAVIGATION_API void CrowdDestroy(AiCrowd * crowd);
extern "C" RECASTNAVIGATION_API int CrowdAddAgent(AiCrowd * crowd, float3 position, DtAgentParams * params);
extern "C" RECASTNAVIGATION_API void CrowdRemoveAgent(AiCrowd * crowd, int idx);
extern "C" RECASTNAVIGATION_API int CrowdGetAgentCount(AiCrowd * crowd);
extern "C" RECASTNAVIGATION_API void CrowdSetAgentParams(AiCrowd * crowd, int idx, DtAgentParams * agentParams);
extern "C" RECASTNAVIGATION_API void CrowdGetAgentParams(AiCrowd * crowd, int idx, DtAgentParams * agentParams);
extern "C" RECASTNAVIGATION_API int CrowdRequestMoveAgent(AiCrowd * crowd, int idx, float3 position);
extern "C" RECASTNAVIGATION_API void CrowdUpdate(AiCrowd * crowd, const float dt);
extern "C" RECASTNAVIGATION_API void CrowdGetAgent(AiCrowd * crowd, int idx, DtCrowdAgent * result);
extern "C" RECASTNAVIGATION_API void CrowdGetAgents(AiCrowd * crowd, DtCrowdAgentsResult * result);
