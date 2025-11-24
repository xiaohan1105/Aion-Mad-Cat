using System;

namespace GameWorldServer.Model
{
    public interface ICasteable
    {
        public uint ObjectId { get; }
        public DateTime EndCastTime { get; }
        public void CancelCast();
        public void EndCast();
    }
}
