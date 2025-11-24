using GameWorldServer.Data;
using GameWorldServer.Factories;
using GameWorldServer.Model.AionObject.VisibleObjects.Sources.Templates;
using GameWorldServer.Model.World.Templates.Spawns;
using MathCore;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Sources.Factories
{
    public class SourceFactory
    {
        public static ASourceObject CreateSource(int templateId, Vector3F spawnPoint = default, ushort editorId = 0)
        {
            ASourceTemplate template = null;
            if (DataManager.Instance.GatherSrcs.Contains(templateId))
                template = DataManager.Instance.GatherSrcs[templateId];
            if (DataManager.Instance.HousingBuildSrcs.Contains(templateId))
                template = DataManager.Instance.HousingBuildSrcs[templateId];
            if (DataManager.Instance.HousingObjSrcs.Contains(templateId))
                template = DataManager.Instance.HousingObjSrcs[templateId];
            if (DataManager.Instance.ItemSrcs.Contains(templateId))
                template = DataManager.Instance.ItemSrcs[templateId];

            if (template == null) return null;

            var point = new LocationTemplate
            {
                Position = new SpawnPosition
                {
                    X = spawnPoint.X,
                    Y = spawnPoint.Y,
                    Z = spawnPoint.Z
                },
                EditorId = editorId,
                WayPointNames = new string[] { }
            };
            point.PostDeserialize();
            return CreateSource(template, point);
        }
        public static ASourceObject CreateSource(string templateName, Vector3F spawnPoint = default, ushort editorId = 0)
        {
            ASourceTemplate template = null;
            if (DataManager.Instance.GatherSrcs.Contains(templateName))
                template = DataManager.Instance.GatherSrcs[templateName];
            if (DataManager.Instance.HousingBuildSrcs.Contains(templateName))
                template = DataManager.Instance.HousingBuildSrcs[templateName];
            if (DataManager.Instance.HousingObjSrcs.Contains(templateName))
                template = DataManager.Instance.HousingObjSrcs[templateName];
            if (DataManager.Instance.ItemSrcs.Contains(templateName))
                template = DataManager.Instance.ItemSrcs[templateName];

            if (template == null) return null;

            var point = new LocationTemplate
            {
                Position = new SpawnPosition
                {
                    X = spawnPoint.X,
                    Y = spawnPoint.Y,
                    Z = spawnPoint.Z
                },
                EditorId = editorId,
                WayPointNames = new string[] { }
            };
            point.PostDeserialize();
            return CreateSource(template, point);
        }
        static ASourceObject CreateSource(ASourceTemplate template, LocationTemplate spawnPoint)
        {
            var objectId = (uint)GameIdFactory.Instance.NextId(GameIdStorageType.Players);

            ASourceObject newNpc = null;
            if (template is GatherSrcTemplate)
                newNpc = new GatherObject(objectId, template as GatherSrcTemplate, spawnPoint);

            newNpc?.Controller.SetOwner(newNpc);

            return newNpc;
        }
    }
}
