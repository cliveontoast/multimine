using System;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
	class f<T> where T : IComparable<T>
	{
		public static T MAX(T x, T y) { return x.CompareTo(y) > 0 ? x : y; }
		public static T MIN(T x, T y) { return x.CompareTo(y) < 0 ? x : y; }
	}
}
