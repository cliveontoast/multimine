using System;
using System.Collections.Generic;
using System.Text;

namespace board
{
	public struct DWORD
	{
		ulong Value;
	}
	public struct COLORREF 
    {
        UInt16 Red;
        UInt16 Green;
        UInt16 Blue;
    }
	public class HWND 
	{
		IntPtr Value;
	}
	public struct DRAWITEMSTRUCT { }
	public struct LPARAM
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
