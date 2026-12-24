using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
	class DrawBitmap
	{
		public static void DrawIcon(Graphics g, Bitmap icon, Point xy, params Color[] colorsToMap)
		{
			if (colorsToMap.Length % 2 != 0)
			{
				throw new ArgumentException("The coloursToMap parameters must be even.");
			}
			ImageAttributes att = new ImageAttributes();
			ColorMap[] maps = new ColorMap[colorsToMap.Length/2];

			for(int i=0;i<colorsToMap.Length/2;i++)
			{
				ColorMap map = new ColorMap();
				map.OldColor = colorsToMap[i * 2];
				map.NewColor = colorsToMap[i * 2 + 1];
				maps[i] = map;
			}
			att.SetRemapTable(maps);
				
			g.DrawImage(icon, new Rectangle(xy.X,xy.Y,icon.Width,icon.Height),
				0,0,icon.Width,icon.Height,GraphicsUnit.Pixel,att);
					
			att.Dispose();			
		}
	}
}
