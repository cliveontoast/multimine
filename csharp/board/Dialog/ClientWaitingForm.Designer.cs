namespace Multimine.Dialog
{
	partial class ClientWaitingForm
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
			this.clientWaitingControl1 = new Multimine.Dialog.ClientWaitingControl();
			this.SuspendLayout();
			// 
			// clientWaitingControl1
			// 
			this.clientWaitingControl1.Location = new System.Drawing.Point(12, 12);
			this.clientWaitingControl1.Name = "clientWaitingControl1";
			this.clientWaitingControl1.Size = new System.Drawing.Size(244, 93);
			this.clientWaitingControl1.TabIndex = 0;
			// 
			// ClientWaitingForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(268, 112);
			this.Controls.Add(this.clientWaitingControl1);
			this.MinimumSize = new System.Drawing.Size(276, 139);
			this.Name = "ClientWaitingForm";
			this.Text = "ClientWaitingForm";
			this.ResumeLayout(false);

		}

		#endregion

		private ClientWaitingControl clientWaitingControl1;
	}
}