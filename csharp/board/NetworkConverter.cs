using System;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
	class NetworkConverter
	{
		public const int MaxByteInteger = 256;
		public const int MaxLength = 16;

		public char[] FromGuid(Guid inputGuid)
		{
			byte[] input = inputGuid.ToByteArray();
			char[] output = new char[input.Length / 2];
			for (int i = 0; i < output.Length; i++)
			{
				output[i] = Convert.ToChar(input[i * 2] * 256 + input[i * 2 + 1]);
			}
			return output;
		}

		public char[] FromGuid(Guid[] inputGuids)
		{
			char[] output = new char[inputGuids.Length * MaxLength / 2];
			for (int i = 0; i < inputGuids.Length; i++)
			{
				char[] guidOutput = FromGuid(inputGuids[i]);
				Array.Copy(guidOutput, 0, output, i * MaxLength / 2, guidOutput.Length);
			}
			return output;
		}


		public Guid ToGuid(char[] inputText)
		{
			if (inputText.Length > MaxLength)
			{
				throw new ArgumentException("The length of the char array's Length " + inputText.Length.ToString() + " is too long, greater than " + MaxLength.ToString() + " characters");
			}
			byte[] bytes = new byte[MaxLength];
			for (int i = 0; i < inputText.Length; i++)
			{
				bytes[i * 2] = Convert.ToByte(Convert.ToInt32(inputText[i]) / MaxByteInteger);
				bytes[i * 2 + 1] = Convert.ToByte(Convert.ToInt32(inputText[i]) % MaxByteInteger);
			}

			return new Guid(bytes);
		}

		public Guid[] ToGuids(char[] inputText)
		{
			Guid[] output = (inputText.Length % 16 == 0) ? new Guid[inputText.Length / MaxLength + 1] : new Guid[inputText.Length / MaxLength];
			for (int i = 0; i < inputText.Length / MaxLength+1; i++)
			{
				char[] text = new char[MaxLength];
				Array.Copy(inputText, i*MaxLength, text, 0, (i*MaxLength + MaxLength > inputText.Length ? inputText.Length - i*MaxLength : MaxLength));
				output[i] = ToGuid(text);
			}
			return output;
		}
	}
}
