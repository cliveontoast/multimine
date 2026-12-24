using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace Multimine.Dialog
{
	public partial class JoinServerControl : UserControl
	{
		public JoinServerControl()
		{
			InitializeComponent();
		}

		public string ServerText
		{
			get { return cboServer.Text; }
		}
	}
}
