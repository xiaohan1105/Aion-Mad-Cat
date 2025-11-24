using Common.Tasks;
using GameWorldServer.Model.AionObject.VisibleObjects.Controllers.Observer;
using GameWorldServer.Model.AionObject.VisibleObjects.Enums;
using GameWorldServer.Model.World.Services;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace GameWorldServer.Model.AionObject.VisibleObjects.Controllers
{
    public abstract class AVisibleObjectController
    {
        #region Variables
        protected VisibleObject m_owner;
        protected VisibleNearbyList m_nearbylist;
        protected VisibleObjectMoveController m_moveController;
        protected ObserverController m_observerController;
        protected ConcurrentDictionary<TaskId, HashSet<SimpleTask>> m_tasks;
        protected VisibleObject m_target;
        protected DespawnType m_despawnType;
        #endregion
        #region Properties
        public VisibleObject Owner => m_owner;
        public VisibleNearbyList NearbyList => m_nearbylist;
        public VisibleObjectMoveController MoveController => m_moveController;
        public ObserverController ObserverController => m_observerController;
        public VisibleObject Target => m_target;
        public DespawnType DespawnType => m_despawnType;
        #endregion
        protected AVisibleObjectController(VisibleNearbyList nearbyList, VisibleObjectMoveController moveController)
        {
            m_nearbylist = nearbyList;
            m_moveController = moveController;
            m_observerController = new ObserverController();
            m_tasks = new ConcurrentDictionary<TaskId, HashSet<SimpleTask>>();
            m_despawnType = DespawnType.HideSlow;
        }
        internal virtual void SetOwner([NotNull] VisibleObject visibleObject)
        {
            if (m_owner == null) m_owner = visibleObject;
            m_nearbylist.SetOwner(visibleObject);
            m_moveController.SetOwner(visibleObject);
        }
        #region Events
        public abstract void OnSeeObject(VisibleObject seeingObject);
        public abstract void OnLostSeeObject(VisibleObject lostedSeeingObject);
        public abstract void OnChangeTarget();
        public abstract void OnBeforeSpawn();
        public abstract void OnAfterSpawn();
        public virtual void OnDespawn()
        {
            m_owner.ObserverController.NotifyDespawnObservers();
        }
        public abstract void OnRespawn();
        public virtual void OnEnterLevel()
        {
            if (!m_owner.WorldPosition.Spawned)
                WorldService.Instance.Spawn(m_owner);
        }
        public virtual void Delete()
        {
            CancelAllTask();
            if (WorldService.Instance.IsInWorld(m_owner))
            {
                OnDespawn();

                WorldService.Instance.Despawn(m_owner);

                WorldService.Instance.RemoveObject(m_owner);
            }
        }
        #endregion
        #region Actions
        public virtual void ChangeTarget(VisibleObject newTarget)
        {
            if (m_target != newTarget)
            {
                m_target = newTarget;
                OnChangeTarget();
            }
        }
        public void AddTask(TaskId taskId, SimpleTask task)
        {
            HashSet<SimpleTask> tasks;
            SimpleTask existTask;
            if (m_tasks.TryRemove(taskId, out tasks) && tasks.TryGetValue(task, out existTask))
            {
                existTask.Deactivate();
            }
            if (!m_tasks.ContainsKey(taskId))
                m_tasks.TryAdd(taskId, new HashSet<SimpleTask>());

            m_tasks[taskId].Add(task);
        }
        public void CancelTask(TaskId taskId)
        {
            HashSet<SimpleTask> tasks;
            if (m_tasks.TryRemove(taskId, out tasks))
            {
                foreach (var task in tasks) task.Deactivate();
            }
        }
        public void CancelAllTask()
        {
            foreach (var task in m_tasks)
            {
                CancelTask(task.Key);
            }
        }
        public bool HasTask(TaskId taskId) => m_tasks.ContainsKey(taskId);
        #endregion
    }
}
