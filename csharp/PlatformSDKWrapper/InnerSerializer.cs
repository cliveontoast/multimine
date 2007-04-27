using System;
using System.Runtime.InteropServices; 

namespace Multimine
{
	public class InnerSerialize
	{
		public static byte[] StructureToByteArray(object obj)
		{
			int len = Marshal.SizeOf(obj);
			byte[] arr = new byte[len];
			IntPtr ptr = Marshal.AllocHGlobal(len);
			Marshal.StructureToPtr(obj, ptr, true);
			Marshal.Copy(ptr, arr, 0, len);
			Marshal.FreeHGlobal(ptr);
			return arr;
		}

		private static object ByteArrayToStructure(byte[] bytearray, Type objType)
		{
			int len = Marshal.SizeOf(objType);
			IntPtr i = Marshal.AllocHGlobal(len);
			Marshal.Copy(bytearray, 0, i, len);
			object obj = Marshal.PtrToStructure(i, objType);
			Marshal.FreeHGlobal(i);
			return obj;
		}

		public static object ByteArray2Structure(byte[] byteArray, Type objType)
		{
			GCHandle gch = GCHandle.Alloc(byteArray, GCHandleType.Pinned);
			object obj = Marshal.PtrToStructure(gch.AddrOfPinnedObject(), objType);
			gch.Free();
			return obj;
		}


		private static object RecurseByteArrayToStructure(object obj, IntPtr i, int failedCount, Exception lastException)
		{
			if (failedCount > 0)
			{
				throw new Exception("Tried " + failedCount + " times to create structure. Giving up", lastException);
			}
			try
			{
				obj = Marshal.PtrToStructure(i, obj.GetType());
			}
			catch (Exception ex)
			{
				obj = RecurseByteArrayToStructure(obj, i, ++failedCount, ex);
			}
			return obj;
		}
	}
}
