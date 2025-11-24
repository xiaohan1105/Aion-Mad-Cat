using System.Collections.Generic;

namespace MathCore.Bounding.Collison
{
    public class CollisionResults
    {
        public List<CollisionResult> Results { get; private set; }
        public CollisionIntention Intentions { get; private set; }
        public ushort EventType { get; private set; }
        public int Count => Results.Count;
        public CollisionResult ClosestCollision => Count > 0 ? Results[0] : null;
        public bool IgnoreDeleted;
        public bool IgnoreEvent;
        public CollisionResults(params CollisionIntention[] collisions) : this(0, true, false, collisions) { }
        public CollisionResults(bool ignoreDel, bool ignoreEvent, params CollisionIntention[] collisions) : this(0, ignoreDel, ignoreEvent, collisions) { }
        public CollisionResults(ushort eventType, params CollisionIntention[] collisions) : this(eventType, true, false, collisions) { }
        public CollisionResults(ushort eventType, bool ignoreDel, bool ignoreEvent, params CollisionIntention[] collisions)
        {
            EventType = eventType;
            IgnoreDeleted = ignoreDel;
            IgnoreEvent = ignoreEvent;
            Intentions = CollisionIntention.None;
            foreach (var collision in collisions)
            {
                Intentions |= collision;
            }
            Results = new List<CollisionResult>();
        }
        public void AddCollison(CollisionResult result)
        {
            if (float.IsNaN(result.Distance)) return;
            Results.Add(result);
            Results.Sort();
        }
    }
}