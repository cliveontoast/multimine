using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices;

namespace Multimine
{

	public interface INetworkMessage { }

	
	unsafe public class NetworkStructures
	{
		public static void CopyFixedChar(char[] source, char* destination)
		{
			for (int i = 0; i < source.Length; i++)
			{
				destination[i] = source[i];
			}
			
		}


	}
}
