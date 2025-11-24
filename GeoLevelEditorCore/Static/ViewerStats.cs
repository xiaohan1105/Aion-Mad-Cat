using GeoEngineCore;
using GeoEngineCore.Models;
using GeoLevelEditorCore.Component;
using GeoLevelEditorCore.Models;
using MathCore.Bounding;
using NavEngineCore;
using NavEngineCore.NavMesh;

namespace GeoLevelEditorCore.Static
{
    public class ViewerStats
    {
        public static string Version = "Version 0.8";
        public static EditorWorldGeo GeoMap = null;
        public static GeoMeshs GeoMeshs = null;
        public static LevelViewer LevelViewer = null;
        public static GeoBBNode SelectedNode => SelectedMeshComponent?.Node;
        public static DrawMeshComponent SelectedMeshComponent = null;
        public static ClientZones MapZones = null;
        public static AiNavMesh NavMesh = null;
        public static NavMeshLoader NavMeshLoader = null;

        private static NavMeshBuildSettings _buildSettings = null;
        private static readonly object buildPadlock = new object();
        public static NavMeshBuildSettings BuildSettings
        {
            get
            {
                lock (buildPadlock)
                {
                    if (_buildSettings == null)
                    {
                        _buildSettings = NavMeshBuildSettings.Default();
                    }
                    return _buildSettings;
                }
            }
        }
        private static NavAgentSettings _agentSettings = null;
        private static readonly object agentPadlock = new object();
        public static NavAgentSettings AgentSettings
        {
            get
            {
                lock (agentPadlock)
                {
                    if (_agentSettings == null)
                    {
                        _agentSettings = NavAgentSettings.Default();
                    }
                    return _agentSettings;
                }
            }
        }
    }
}
