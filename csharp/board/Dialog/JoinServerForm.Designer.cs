namespace Multimine.Dialog
{
	partial class JoinServerForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.joinServerControl1 = new Multimine.Dialog.JoinServerControl();
			this.SuspendLayout();
			// 
			// joinServerControl1
			// 
			this.joinServerControl1.Location = new System.Drawing.Point(-1, 2);
			this.joinServerControl1.MinimumSize = new System.Drawing.Size(281, 101);
			this.joinServerControl1.Name = "joinServerControl1";
			this.joinServerControl1.Size = new System.Drawing.Size(281, 101);
			this.joinServerControl1.TabIndex = 0;
			// 
			// JoinServerForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(282, 105);
			this.Controls.Add(this.joinServerControl1);
			this.MinimumSize = new System.Drawing.Size(290, 132);
			this.Name = "JoinServerForm";
			this.Text = "JoinServerForm";
			this.ResumeLayout(false);

		}

		#endregion

		private JoinServerControl joinServerControl1;
	}
}