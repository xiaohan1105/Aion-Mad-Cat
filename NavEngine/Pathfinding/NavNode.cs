using Common.Models.Maths.Core;
using NavEngine.Collections.Generic;
using System;
using System.Collections.Generic;
using System.Text;

namespace NavEngine.Pathfinding
{
    /// <summary>
    /// Every polygon becomes a Node, which contains a position and cost.
    /// </summary>
    public class NavNode : IValueWithCost
	{
		public const int NullIndex = ~0;

		public Vector3F Position;

		/// <summary>
		/// Cost from previous node/poly to current.
		/// </summary>
		public float PolyCost;

		/// <summary>
		/// Total cost up to this node
		/// </summary>
		public float TotalCost;
		public int ParentIndex; //index to parent node
		public byte State;
		public NodeFlags Flags = 0; //node flags 0/open/closed
		public NavPolyId Id; //polygon ref the node corresponds to

		//TODO should make more generic or move to Pathfinding namespace

		public float Cost => TotalCost;
	}
}
