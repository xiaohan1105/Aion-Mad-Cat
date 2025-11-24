using System;

namespace GameWorldServer.Model.AionObject
{
    public abstract class AAionObject
    {
        public uint ObjectId { get; private set; }
        public abstract string Name { get; }

        protected AAionObject(uint objectId)
        {
            ObjectId = objectId;
        }

        public override bool Equals(object obj)
        {
            return obj is AAionObject && ObjectId == ((AAionObject)obj).ObjectId;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ObjectId);
        }

        public override string ToString()
        {
            return $"ObjectId: {ObjectId} Name: {Name}";
        }
    }
}
