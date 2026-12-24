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
		}

		public static byte[] StructureToByteArray(object obj)
		{
            return Raw.StructureToByteArray(obj);
		}
		
		public static byte[] DangerousStructureToByteArray(object obj)
		{
			return Marshal.StructureToByteArray(obj);
		}
	}
	public class Deserialize<T>
	{
		private class Raw
		{
			public static T ByteArrayToStructure(byte[] bytearray)
			{
				System.IO.MemoryStream ms = new System.IO.MemoryStream(bytearray);
				Clifton.Tools.Data.RawDeserializer d = new Clifton.Tools.Data.RawDeserializer(ms);
				return (T)d.Deserialize(typeof(T));
			}
		}

		private class CF
		{
			public static void ByteArrayToStructure(byte[] bytearray, ref object obj)
			{
				System.IO.MemoryStream ms = new System.IO.MemoryStream(bytearray);
				CompactFormatter.CompactFormatter d = new CompactFormatter.CompactFormatter(CompactFormatter.CFormatterMode.EXACTASSEMBLY);
				obj = d.Deserialize(ms);
			}
		}
		
		private class MarshalBytes
		{
			public static T ByteArrayToStructure(byte[] bytearray)
			{
				T t = System.Activator.CreateInstance<T>();
				int len = Marshal.SizeOf(t);
				IntPtr i = Marshal.AllocHGlobal(len);
				Marshal.Copy(bytearray, 0, i, len);
				t = (T)Marshal.PtrToStructure(i, typeof(T));
				Marshal.FreeHGlobal(i);
				return t;
			}

			public static T ByteArray2Structure(byte[] byteArray)
			{
				GCHandle gch = GCHandle.Alloc(byteArray, GCHandleType.Pinned);
				try
				{
					T obj = (T)Marshal.PtrToStructure(gch.AddrOfPinnedObject(), typeof(T));
					return obj;
				}
				finally
				{
					gch.Free();
				}
			}
		}

		public static T ByteArrayToStructure(byte[] byteArray)
		{
			return Raw.ByteArrayToStructure(byteArray);
		}

		public static T DangerousByteArrayToStructure(byte[] byteArray)
		{
			return MarshalBytes.ByteArrayToStructure(byteArray);
		}
	}
	
}
