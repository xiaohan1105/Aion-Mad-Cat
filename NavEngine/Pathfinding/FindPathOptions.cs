using System;
using System.Collections.Generic;
using System.Text;

namespace NavEngine.Pathfinding
{
	[Flags]
	public enum FindPathOptions
	{
		None = 0x00,
		AnyAngle = 0x01
	}
}
