using System;
using System.Collections.Generic;
using System.Text;
using System.Runtime.InteropServices; 
  
namespace Multimine
{
	public class Serialize
	{
		private class Raw
		{
			public static byte[] StructureToByteArray(object obj)
			{
				System.IO.MemoryStream ms = new System.IO.MemoryStream(1);
				Clifton.Tools.Data.RawSerializer s = new Clifton.Tools.Data.RawSerializer(ms);
				s.Serialize(obj);
				byte[] output = new byte[ms.Length];
				ms.Position = 0;
				ms.Read(output, 0, (int)ms.Length);
				return output;
			}

			public static void ByteArrayToStructure(byte[] bytearray, ref object obj)
			{
				System.IO.MemoryStream ms = new System.IO.MemoryStream(bytearray);
				Clifton.Tools.Data.RawDeserializer d = new Clifton.Tools.Data.RawDeserializer(ms);
				obj = d.Deserialize(obj.GetType());
			}
		}

		private class CF
		{
			public static byte[] StructureToByteArray(object obj)
			{
				System.IO.MemoryStream ms = new System.IO.MemoryStream(1);
				CompactFormatter.CompactFormatter s = new CompactFormatter.CompactFormatter(CompactFormatter.CFormatterMode.EXACTASSEMBLY);
				s.Serialize(ms, obj);
				byte[] output = new byte[ms.Length];
				ms.Position = 0;
				ms.Read(output, 0, (int)ms.Length);
				return output;
			}

			public static void ByteArrayToStructure(byte[] bytearray, ref object obj)
			{
				System.IO.MemoryStream ms = new System.IO.MemoryStream(bytearray);
                CompactFormatter.CompactFormatter d = new CompactFormatter.CompactFormatter(CompactFormatter.CFormatterMode.EXACTASSEMBLY);
				obj = d.Deserialize(ms);
			}
		}

		private class Marshal
		{
			public static byte[] StructureToByteArray(object obj)
			{
				try
				{
					byte[] serializedObj = InnerSerialize.StructureToByteArray(obj);
					object deserializedObj = System.Activator.CreateInstance(obj.GetType());
					deserializedObj = InnerSerialize.ByteArray2Structure(serializedObj, obj.GetType());
					byte[] secondSerialization = InnerSerialize.StructureToByteArray(deserializedObj);
					for (int i = 0; i < serializedObj.Length; i++)
					{
						if (serializedObj[i] != secondSerialization[i])
							throw new Exception("Serialization failed");
					}
					return serializedObj;
				}
				catch (Exception ex)
				{
					string huh = ex.Message;
					throw;
				}
			}

			public static void ByteArrayToStructure(byte[] bytearray, ref object obj)
			{
				try
				{
					obj = InnerSerialize.ByteArray2Structure(bytearray, obj.GetType());
				}
				catch (Exception ex)
				{
					string dum = ex.Message;
					throw;
				}
			}
		}

		public static byte[] StructureToByteArray(object obj)
		{
            return Raw.StructureToByteArray(obj);
		}
		public static void ByteArrayToStructure(byte[] bytearray, ref object obj)
		{
            Raw.ByteArrayToStructure(bytearray, ref obj);
		}

		public static byte[] DangerousStructureToByteArray(object obj)
		{
			return Marshal.StructureToByteArray(obj);
		}
		public static void DangerousByteArrayToStructure(byte[] bytearray, ref object obj)
		{
			Marshal.ByteArrayToStructure(bytearray, ref obj);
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
