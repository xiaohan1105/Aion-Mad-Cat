using GameWorldServer.Data;
using GameWorldServer.Model.AionObject.Effects.Enums;
using GameWorldServer.Model.AionObject.Items.Enums;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Players;
using GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Templates;
using GameWorldServer.Network.Aion.Server;
using System.Diagnostics.CodeAnalysis;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Creatures.Controllers.Transform
{
    public class CreatureTransformController
    {
        #region Variables
        protected ACreatureObject m_owner;
        protected ICreatureTemplate m_transformModel;
        protected TransformType m_transformType;
        protected int m_panelId;
        protected bool m_nonMoveable;
        protected uint m_weaponItemId;
        protected uint m_clothItemId;
        protected ushort m_skillId;
        #endregion
        #region Protected
        public bool IsTransformed => m_owner.ModelId != TransformModelId;
        public int TransformModelId => m_transformModel?.ModelId ?? 0;
        public TransformType TransformType => m_transformType;
        public int PanelId => m_panelId;
        public bool NonMoveable => m_nonMoveable;
        public uint WeaponItemId => m_weaponItemId;
        public uint ClothItemId => m_clothItemId;
        public ushort SkillId => m_skillId;
        #endregion
        internal void SetOwner([NotNull] ACreatureObject creature)
        {
            if (m_owner == null) m_owner = creature;
            m_transformModel = null;
            m_transformType = m_owner is PlayerObject ? TransformType.Pc : TransformType.None;
        }
        #region Events
        public void OnTransform()
        {
            m_owner.SendPacketNearbyObjects(new SP_Transform(m_owner), true);
        }
        public void OnEnterLevel()
        {
            if (IsTransformed)
                OnTransform();
        }
        #endregion
        #region Actions
        public void Transform(string modelName, TransformType transformType = TransformType.None, ushort skillId = 0, int panelId = 0, bool nonMoveable = false, WeaponType weaponType = WeaponType.NoWeapon, OutfitTransform outfitTransform = OutfitTransform.None)
        {
            if (modelName != null && DataManager.Instance.NpcTemplates.Contains(modelName))
            {
                Transform(DataManager.Instance.NpcTemplates[modelName], transformType, skillId, panelId, nonMoveable, weaponType, outfitTransform);
            }
        }
        public void Transform(int modelId, TransformType transformType = TransformType.None, ushort skillId = 0, int panelId = 0, bool nonMoveable = false, WeaponType weaponType = WeaponType.NoWeapon, OutfitTransform outfitTransform = OutfitTransform.None)
        {
            if (DataManager.Instance.NpcTemplates.Contains(modelId))
            {
                Transform(DataManager.Instance.NpcTemplates[modelId], transformType, skillId, panelId, nonMoveable, weaponType, outfitTransform);
            }
        }
        protected void Transform(ICreatureTemplate template, TransformType transformType, ushort skillId, int panelId, bool nonMoveable, WeaponType weaponType, OutfitTransform outfitTransform)
        {
            m_transformModel = template;
            m_transformType = transformType;
            m_skillId = skillId;
            m_panelId = panelId;
            m_nonMoveable = nonMoveable;
            if (outfitTransform != OutfitTransform.None)
            {
                m_clothItemId = outfitTransform.GetOutfitId(m_owner);
                if (m_owner is PlayerObject)
                    m_weaponItemId = outfitTransform.GetWeaponId(m_owner as PlayerObject);
            }
            OnTransform();
        }
        public void Deform()
        {
            if (m_transformModel != null)
            {
                m_transformModel = null;
                m_transformType = m_owner is PlayerObject ? TransformType.Pc : TransformType.None;
                m_skillId = 0;
                m_panelId = 0;
                m_nonMoveable = false;
                OnTransform();
            }
        }
        #endregion
    }
}
