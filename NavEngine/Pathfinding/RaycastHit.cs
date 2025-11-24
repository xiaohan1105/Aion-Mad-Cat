// Copyright (c) 2016 Robert Rouhani <robert.rouhani@gmail.com> and other contributors (see CONTRIBUTORS file).
// Licensed under the MIT License - https://raw.github.com/Robmaister/SharpNav/master/LICENSE

using Common.Models.Maths.Core;
using System;
using System.Runtime.InteropServices;

namespace NavEngine.Pathfinding
{
	[Serializable]
	[StructLayout(LayoutKind.Sequential)]
	public struct RaycastHit
	{
		public float T;
		public Vector3F Normal;
		public int EdgeIndex;

		public bool IsHit => T != float.MaxValue;
	}
}
