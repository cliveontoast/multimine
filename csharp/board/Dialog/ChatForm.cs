using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Multimine.Dialog
{
	public partial class ChatForm : Form
	{
		public IChat ChatControl
		{
			get { return chatControl1; }
		}

		public ChatForm()
		{
			InitializeComponent();
		}
	}
}