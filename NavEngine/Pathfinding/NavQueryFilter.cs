using Common.Models.Maths.Core;
using System;
using System.Collections.Generic;
using System.Text;

namespace NavEngine.Pathfinding
{
	public class NavQueryFilter
	{
		private float[] areaCost;

		public NavQueryFilter()
		{
			areaCost = new float[Area.MaxValues];
			for (int i = 0; i < areaCost.Length; i++)
				areaCost[i] = 1;
		}

		public virtual bool PassFilter(NavPolyId polyId, NavTile tile, NavPoly poly)
		{
			return true;
		}

		public virtual float GetCost(Vector3F a, Vector3F b,
			NavPolyId prevRef, NavTile prevTile, NavPoly prevPoly,
			NavPolyId curRef, NavTile curTile, NavPoly curPoly,
			NavPolyId nextRef, NavTile nextTile, NavPoly nextPoly)
		{
			return (a - b).Length * areaCost[(int)curPoly.Area.Id];
		}

		public float GetAreaCost(Area area)
		{
			return areaCost[area.Id];
		}

		public void SetAreaCost(Area area, float value)
		{
			areaCost[area.Id] = value;
		}
	}
}
