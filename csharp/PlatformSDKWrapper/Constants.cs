using System;

namespace Multimine
{
	public class PlatformConstants
	{
		public const int WM_PAINT = 0x000F;

		// Define an Enum with FlagsAttribute.
		[FlagsAttribute]
		public enum MouseButtonState : short
		{
			Nothing = 0,
			MK_MBUTTON = 1,
			MK_LBUTTON = 2,
			MK_RBUTTON = 4
		};
	}
}
