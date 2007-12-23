using System;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
	/// <summary>
	/// Probably to get around c++ pointers. have a value object inside a reference object
	/// </summary>
	/// <typeparam name="T"></typeparam>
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
