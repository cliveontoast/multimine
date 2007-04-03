using System;
using System.Collections.Generic;
using System.Text;

namespace board
{
	public class DWORD
	{
		ulong Value;
	}
	public class COLORREF : DWORD { }
	unsafe public struct HWND
	{
		void* Value;
		fixed char hi[5];
	}
	public class DRAWITEMSTRUCT { }
	public class LPARAM
	{
		Int16 Value;
	}

	public struct POINTS { 
		short x; 
		short y; 
	}
	unsafe public struct HDC
	{
		void* Value;
	}
	unsafe public struct PAINTSTRUCT
	{ }
	unsafe public struct HBRUSH { }
	unsafe public struct sockaddr_in { }
	unsafe public struct size_t { }
}
