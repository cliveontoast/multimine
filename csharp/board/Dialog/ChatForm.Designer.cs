namespace Multimine.Dialog
{
	partial class ChatForm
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
			this.chatControl1 = new Multimine.ChatControl();
			this.SuspendLayout();
			// 
			// chatControl1
			// 
			this.chatControl1.ClientChatText = -1;
			this.chatControl1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.chatControl1.GameType = -1;
			this.chatControl1.Location = new System.Drawing.Point(0, 0);
			this.chatControl1.MaxPlayers = -1;
			this.chatControl1.MinefieldHeight = -1;
			this.chatControl1.MinefieldMines = -1;
			this.chatControl1.MinefieldWidth = -1;
			this.chatControl1.MinimumSize = new System.Drawing.Size(587, 267);
			this.chatControl1.MultiplierOr3BVLabel = -1;
			this.chatControl1.Name = "chatControl1";
			this.chatControl1.PresetSize = -1;
			this.chatControl1.ScoreCellMultiplier = -1;
			this.chatControl1.ScoreEndGameIncorrectFlagPenalty = -1;
			this.chatControl1.ScoreFlaggedCell = -1;
			this.chatControl1.ScorePreviousPlayerFlagPenalty = -1;
			this.chatControl1.ScoreRevealMine = -1;
			this.chatControl1.ServerPort = -1;
			this.chatControl1.Size = new System.Drawing.Size(588, 267);
			this.chatControl1.TabIndex = 0;
			// 
			// ChatForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(588, 266);
			this.Controls.Add(this.chatControl1);
			this.MinimumSize = new System.Drawing.Size(596, 293);
			this.Name = "ChatForm";
			this.Text = "ChatForm";
			this.ResumeLayout(false);

		}

		#endregion

		private ChatControl chatControl1;
	}
}