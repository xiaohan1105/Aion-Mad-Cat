namespace MathCore.Bounding.Collison
{
    public interface ICollidable
    {
        public int CollideWith(ICollidable other, ref CollisionResults results);
    }
}
