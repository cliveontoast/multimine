using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices; 

namespace Multimine
{
	public class Serialize
	{
		public static byte[] StructureToByteArray(object obj)
		{
			byte[] serializedObj = InnerSerialize.StructureToByteArray(obj);
			object deserializedObj = System.Activator.CreateInstance(obj.GetType());
			InnerSerialize.ByteArrayToStructure(serializedObj, ref deserializedObj);
			byte[] secondSerialization = InnerSerialize.StructureToByteArray(deserializedObj);
			for(int i=0;i<serializedObj.Length;i++)
			{
				if (serializedObj[i] != secondSerialization[i])
					throw new Exception("Serialization failed");
			}
			return serializedObj;
				
		}

		public static void ByteArrayToStructure(byte[] bytearray, ref object obj)
		{
			InnerSerialize.ByteArrayToStructure(bytearray, ref obj);
		}
			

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

			public static void ByteArrayToStructure(byte[] bytearray, ref object obj)
			{
				int len = Marshal.SizeOf(obj);
				IntPtr i = Marshal.AllocHGlobal(len);
				Marshal.Copy(bytearray, 0, i, len);
				obj = Marshal.PtrToStructure(i, obj.GetType());
				Marshal.FreeHGlobal(i);
			}
		}
	}
	//public class Serialize<T>
	//{
	//    public static T ByteArrayToStructure(byte[] bytearray)
	//    {
	//        T t = System.Activator.CreateInstance<T>();
	//        int len = Marshal.SizeOf(t);
	//        IntPtr i = Marshal.AllocHGlobal(len);
	//        Marshal.Copy(bytearray, 0, i, len);
	//        t = (T)Marshal.PtrToStructure(i, typeof(T));
	//        Marshal.FreeHGlobal(i);
	//        return t;
	//    }
	//}

}
