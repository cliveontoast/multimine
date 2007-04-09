using System;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
	public class Container<T>
	{
		public T value;

		public Container(T value)
		{
			this.value = value;
		}
		public Container() { }
	}
}
