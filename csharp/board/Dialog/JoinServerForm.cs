using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Multimine.Dialog
{
	public partial class JoinServerForm : Form
	{
		public string ServerText
		{
			get { return joinServerControl1.ServerText; }
		}

		public JoinServerForm()
		{
			InitializeComponent();
		}
	}
}