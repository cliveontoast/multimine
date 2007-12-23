using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace Multimine.Dialog
{
	public partial class ucPlayerSettings : UserControl
	{

		public string PlayerName
		{
			get { return textBox1.Text; }
			set { textBox1.Text = value; }
		}

		public Color PlayerColour
		{
			get { return colorDialog1.Color; }
			set
			{
				colorDialog1.Color = value;
				panel1.BackColor = value;
			}
		}

		public ucPlayerSettings()
		{
			InitializeComponent();

			textBox1.MaxLength = Network.NAME_MAX;
		}

		private void button1_Click_1(object sender, EventArgs e)
		{
			if (colorDialog1.ShowDialog() == DialogResult.OK)
				PlayerColour = colorDialog1.Color;
		}
	}
}
