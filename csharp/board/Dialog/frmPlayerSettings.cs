using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Multimine.Dialog
{
	public partial class frmPlayerSettings : Form
	{
		public frmPlayerSettings()
		{
			InitializeComponent();
		}

		public string PlayerName
		{
			get { return ucPlayerSettings1.PlayerName; }
			set { ucPlayerSettings1.PlayerName = value; }
		}

		public Color PlayerColour
		{
			get { return ucPlayerSettings1.PlayerColour; }
			set { ucPlayerSettings1.PlayerColour = value;  }
		}
	}
}
