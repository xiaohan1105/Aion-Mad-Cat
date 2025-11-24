using System;

namespace MathCore.Bounding.Collison
{
    [Flags]
    public enum CollisionIntention : ushort
    {
        None = 0,
        /// <summary>
        /// Physical collision
        /// </summary>
        Physical = 1,
        /// <summary>
        /// Mesh materials with skills
        /// </summary>
        Material = 1 << 1,
        /// <summary>
        /// Skill obstacles
        /// </summary>
        Skill = 1 << 2,
        /// <summary>
        /// Walk/NoWalk obstacles
        /// </summary>
        Walk = 1 << 3,// Walk/NoWalk obstacles   mat_nowalk_obstacle%d = 0 | mat_walk_obstacle%d = 1
        /// <summary>
        /// Doors which have a state opened/closed
        /// </summary>
        Door = 1 << 4,
        /// <summary>
        /// Appear on event only
        /// </summary>
        Event = 1 << 5,
        /// <summary>
        /// Ships, shugo boxes, elevator
        /// </summary>
        Movable = 1 << 6,

        All = Physical | Material | Skill | Walk | Door | Event | Movable
    }
}
