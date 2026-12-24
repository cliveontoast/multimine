namespace Multimine.Dialog
{
	partial class ChatControl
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

		#region Component Designer generated code

		/// <summary> 
		/// Required method for Designer support - do not modify 
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.gameOptions = new System.Windows.Forms.GroupBox();
			this.splitContainer1 = new System.Windows.Forms.SplitContainer();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.btnStartServer = new System.Windows.Forms.Button();
			this.txtServerName = new System.Windows.Forms.TextBox();
			this.txtPort = new System.Windows.Forms.TextBox();
			this.txtMaximumPlayers = new System.Windows.Forms.TextBox();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.splitContainer2 = new System.Windows.Forms.SplitContainer();
			this.label10 = new System.Windows.Forms.Label();
			this.label9 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.btnStartStopGame = new System.Windows.Forms.Button();
			this.cboGameStyle = new System.Windows.Forms.ComboBox();
			this.cboMinefieldSize = new System.Windows.Forms.ComboBox();
			this.txtNumberOfMines = new System.Windows.Forms.TextBox();
			this.txtMinefieldWidth = new System.Windows.Forms.TextBox();
			this.txtMinefieldHeight = new System.Windows.Forms.TextBox();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.splitContainer3 = new System.Windows.Forms.SplitContainer();
			this.label14 = new System.Windows.Forms.Label();
			this.label12 = new System.Windows.Forms.Label();
			this.lblMultiplierOr3bv = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.label13 = new System.Windows.Forms.Label();
			this.txtScoreEndGameIncorrectFlagPenalty = new System.Windows.Forms.TextBox();
			this.txtScoreFlaggedCell = new System.Windows.Forms.TextBox();
			this.txtScoreCellMultiplier = new System.Windows.Forms.TextBox();
			this.txtScoreRevealMine = new System.Windows.Forms.TextBox();
			this.txtScorePreviousPlayerFlagPenalty = new System.Windows.Forms.TextBox();
			this.txtChatHistory = new System.Windows.Forms.TextBox();
			this.txtYourChatText = new System.Windows.Forms.TextBox();
			this.lstPlayers = new System.Windows.Forms.ListBox();
			this.groupBox3 = new System.Windows.Forms.GroupBox();
			this.gameOptions.SuspendLayout();
			this.splitContainer1.Panel1.SuspendLayout();
			this.splitContainer1.Panel2.SuspendLayout();
			this.splitContainer1.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.splitContainer2.Panel1.SuspendLayout();
			this.splitContainer2.Panel2.SuspendLayout();
			this.splitContainer2.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.splitContainer3.Panel1.SuspendLayout();
			this.splitContainer3.Panel2.SuspendLayout();
			this.splitContainer3.SuspendLayout();
			this.groupBox3.SuspendLayout();
			this.SuspendLayout();
			// 
			// gameOptions
			// 
			this.gameOptions.Controls.Add(this.splitContainer1);
			this.gameOptions.Location = new System.Drawing.Point(3, 3);
			this.gameOptions.MinimumSize = new System.Drawing.Size(212, 110);
			this.gameOptions.Name = "gameOptions";
			this.gameOptions.Size = new System.Drawing.Size(212, 110);
			this.gameOptions.TabIndex = 0;
			this.gameOptions.TabStop = false;
			this.gameOptions.Text = "Game Options";
			// 
			// splitContainer1
			// 
			this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer1.Location = new System.Drawing.Point(3, 16);
			this.splitContainer1.Name = "splitContainer1";
			// 
			// splitContainer1.Panel1
			// 
			this.splitContainer1.Panel1.Controls.Add(this.label3);
			this.splitContainer1.Panel1.Controls.Add(this.label4);
			this.splitContainer1.Panel1.Controls.Add(this.label2);
			this.splitContainer1.Panel1.Controls.Add(this.label1);
			// 
			// splitContainer1.Panel2
			// 
			this.splitContainer1.Panel2.Controls.Add(this.btnStartServer);
			this.splitContainer1.Panel2.Controls.Add(this.txtServerName);
			this.splitContainer1.Panel2.Controls.Add(this.txtPort);
			this.splitContainer1.Panel2.Controls.Add(this.txtMaximumPlayers);
			this.splitContainer1.Size = new System.Drawing.Size(206, 91);
			this.splitContainer1.SplitterDistance = 96;
			this.splitContainer1.TabIndex = 0;
			// 
			// label3
			// 
			this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.label3.AutoSize = true;
			this.label3.Location = new System.Drawing.Point(7, 42);
			this.label3.Name = "label3";
			this.label3.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.label3.Size = new System.Drawing.Size(69, 13);
			this.label3.TabIndex = 0;
			this.label3.Text = "Server Name";
			// 
			// label4
			// 
			this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.label4.AutoSize = true;
			this.label4.Location = new System.Drawing.Point(5, 19);
			this.label4.Name = "label4";
			this.label4.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.label4.Size = new System.Drawing.Size(87, 13);
			this.label4.TabIndex = 0;
			this.label4.Text = "IP Port (0-65536)";
			// 
			// label2
			// 
			this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.label2.AutoSize = true;
			this.label2.Location = new System.Drawing.Point(5, 19);
			this.label2.Name = "label2";
			this.label2.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.label2.Size = new System.Drawing.Size(87, 13);
			this.label2.TabIndex = 0;
			this.label2.Text = "IP Port (0-65536)";
			// 
			// label1
			// 
			this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(5, 0);
			this.label1.Name = "label1";
			this.label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.label1.Size = new System.Drawing.Size(88, 13);
			this.label1.TabIndex = 0;
			this.label1.Text = "Maximum Players";
			// 
			// btnStartServer
			// 
			this.btnStartServer.Location = new System.Drawing.Point(25, 61);
			this.btnStartServer.Name = "btnStartServer";
			this.btnStartServer.Size = new System.Drawing.Size(75, 23);
			this.btnStartServer.TabIndex = 3;
			this.btnStartServer.Text = "Start Server";
			this.btnStartServer.UseVisualStyleBackColor = true;
			this.btnStartServer.Click += new System.EventHandler(this.btnStartServer_Click);
			// 
			// txtServerName
			// 
			this.txtServerName.Location = new System.Drawing.Point(0, 35);
			this.txtServerName.Name = "txtServerName";
			this.txtServerName.Size = new System.Drawing.Size(100, 20);
			this.txtServerName.TabIndex = 1;
			// 
			// txtPort
			// 
			this.txtPort.Location = new System.Drawing.Point(0, 19);
			this.txtPort.Name = "txtPort";
			this.txtPort.Size = new System.Drawing.Size(100, 20);
			this.txtPort.TabIndex = 2;
			// 
			// txtMaximumPlayers
			// 
			this.txtMaximumPlayers.Location = new System.Drawing.Point(0, 0);
			this.txtMaximumPlayers.Name = "txtMaximumPlayers";
			this.txtMaximumPlayers.Size = new System.Drawing.Size(100, 20);
			this.txtMaximumPlayers.TabIndex = 0;
			// 
			// groupBox1
			// 
			this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
			                                                              | System.Windows.Forms.AnchorStyles.Left)));
			this.groupBox1.Controls.Add(this.splitContainer2);
			this.groupBox1.Location = new System.Drawing.Point(3, 119);
			this.groupBox1.MinimumSize = new System.Drawing.Size(212, 144);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(212, 145);
			this.groupBox1.TabIndex = 0;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Minefield Options";
			// 
			// splitContainer2
			// 
			this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
			this.splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer2.Location = new System.Drawing.Point(3, 16);
			this.splitContainer2.Name = "splitContainer2";
			// 
			// splitContainer2.Panel1
			// 
			this.splitContainer2.Panel1.Controls.Add(this.label10);
			this.splitContainer2.Panel1.Controls.Add(this.label9);
			this.splitContainer2.Panel1.Controls.Add(this.label5);
			this.splitContainer2.Panel1.Controls.Add(this.label6);
			this.splitContainer2.Panel1.Controls.Add(this.label8);
			// 
			// splitContainer2.Panel2
			// 
			this.splitContainer2.Panel2.Controls.Add(this.btnStartStopGame);
			this.splitContainer2.Panel2.Controls.Add(this.cboGameStyle);
			this.splitContainer2.Panel2.Controls.Add(this.cboMinefieldSize);
			this.splitContainer2.Panel2.Controls.Add(this.txtNumberOfMines);
			this.splitContainer2.Panel2.Controls.Add(this.txtMinefieldWidth);
			this.splitContainer2.Panel2.Controls.Add(this.txtMinefieldHeight);
			this.splitContainer2.Size = new System.Drawing.Size(206, 126);
			this.splitContainer2.SplitterDistance = 96;
			this.splitContainer2.TabIndex = 0;
			// 
			// label10
			// 
			this.label10.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.label10.AutoSize = true;
			this.label10.Location = new System.Drawing.Point(7, 83);
			this.label10.Name = "label10";
			this.label10.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.label10.Size = new System.Drawing.Size(35, 13);
			this.label10.TabIndex = 0;
			this.label10.Text = "Mines";
			// 
			// label9
			// 
			this.label9.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.label9.AutoSize = true;
			this.label9.Location = new System.Drawing.Point(7, 61);
			this.label9.Name = "label9";
			this.label9.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.label9.Size = new System.Drawing.Size(35, 13);
			this.label9.TabIndex = 0;
			this.label9.Text = "Width";
			// 
			// label5
			// 
			this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.label5.AutoSize = true;
			this.label5.Location = new System.Drawing.Point(7, 42);
			this.label5.Name = "label5";
			this.label5.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.label5.Size = new System.Drawing.Size(38, 13);
			this.label5.TabIndex = 0;
			this.label5.Text = "Height";
			// 
			// label6
			// 
			this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.label6.AutoSize = true;
			this.label6.Location = new System.Drawing.Point(5, 19);
			this.label6.Name = "label6";
			this.label6.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.label6.Size = new System.Drawing.Size(61, 13);
			this.label6.TabIndex = 0;
			this.label6.Text = "Game Style";
			// 
			// label8
			// 
			this.label8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.label8.AutoSize = true;
			this.label8.Location = new System.Drawing.Point(5, 0);
			this.label8.Name = "label8";
			this.label8.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.label8.Size = new System.Drawing.Size(60, 13);
			this.label8.TabIndex = 0;
			this.label8.Text = "Preset Size";
			// 
			// btnStartStopGame
			// 
			this.btnStartStopGame.Enabled = false;
			this.btnStartStopGame.Location = new System.Drawing.Point(25, 99);
			this.btnStartStopGame.Name = "btnStartStopGame";
			this.btnStartStopGame.Size = new System.Drawing.Size(75, 23);
			this.btnStartStopGame.TabIndex = 3;
			this.btnStartStopGame.Text = "Begin Game";
			this.btnStartStopGame.UseVisualStyleBackColor = true;
			this.btnStartStopGame.Click += new System.EventHandler(this.btnStartStopGame_Click);
			// 
			// cboGameStyle
			// 
			this.cboGameStyle.Enabled = false;
			this.cboGameStyle.FormattingEnabled = true;
			this.cboGameStyle.Location = new System.Drawing.Point(0, 19);
			this.cboGameStyle.Name = "cboGameStyle";
			this.cboGameStyle.Size = new System.Drawing.Size(100, 21);
			this.cboGameStyle.TabIndex = 2;
			// 
			// cboMinefieldSize
			// 
			this.cboMinefieldSize.Enabled = false;
			this.cboMinefieldSize.FormattingEnabled = true;
			this.cboMinefieldSize.Location = new System.Drawing.Point(0, 0);
			this.cboMinefieldSize.Name = "cboMinefieldSize";
			this.cboMinefieldSize.Size = new System.Drawing.Size(100, 21);
			this.cboMinefieldSize.TabIndex = 2;
			// 
			// txtNumberOfMines
			// 
			this.txtNumberOfMines.Enabled = false;
			this.txtNumberOfMines.Location = new System.Drawing.Point(0, 76);
			this.txtNumberOfMines.Name = "txtNumberOfMines";
			this.txtNumberOfMines.Size = new System.Drawing.Size(100, 20);
			this.txtNumberOfMines.TabIndex = 1;
			// 
			// txtMinefieldWidth
			// 
			this.txtMinefieldWidth.Enabled = false;
			this.txtMinefieldWidth.Location = new System.Drawing.Point(0, 58);
			this.txtMinefieldWidth.Name = "txtMinefieldWidth";
			this.txtMinefieldWidth.Size = new System.Drawing.Size(100, 20);
			this.txtMinefieldWidth.TabIndex = 1;
			// 
			// txtMinefieldHeight
			// 
			this.txtMinefieldHeight.Enabled = false;
			this.txtMinefieldHeight.Location = new System.Drawing.Point(0, 42);
			this.txtMinefieldHeight.Name = "txtMinefieldHeight";
			this.txtMinefieldHeight.Size = new System.Drawing.Size(100, 20);
			this.txtMinefieldHeight.TabIndex = 1;
			// 
			// groupBox2
			// 
			this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
			                                                              | System.Windows.Forms.AnchorStyles.Right)));
			this.groupBox2.Controls.Add(this.splitContainer3);
			this.groupBox2.Location = new System.Drawing.Point(221, 3);
			this.groupBox2.MinimumSize = new System.Drawing.Size(361, 110);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(361, 110);
			this.groupBox2.TabIndex = 0;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "Game Options";
			// 
			// splitContainer3
			// 
			this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
			this.splitContainer3.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
			this.splitContainer3.Location = new System.Drawing.Point(3, 16);
			this.splitContainer3.Name = "splitContainer3";
			// 
			// splitContainer3.Panel1
			// 
			this.splitContainer3.Panel1.Controls.Add(this.label14);
			this.splitContainer3.Panel1.Controls.Add(this.label12);
			this.splitContainer3.Panel1.Controls.Add(this.lblMultiplierOr3bv);
			this.splitContainer3.Panel1.Controls.Add(this.label7);
			this.splitContainer3.Panel1.Controls.Add(this.label13);
			// 
			// splitContainer3.Panel2
			// 
			this.splitContainer3.Panel2.Controls.Add(this.txtScoreEndGameIncorrectFlagPenalty);
			this.splitContainer3.Panel2.Controls.Add(this.txtScoreFlaggedCell);
			this.splitContainer3.Panel2.Controls.Add(this.txtScoreCellMultiplier);
			this.splitContainer3.Panel2.Controls.Add(this.txtScoreRevealMine);
			this.splitContainer3.Panel2.Controls.Add(this.txtScorePreviousPlayerFlagPenalty);
			this.splitContainer3.Size = new System.Drawing.Size(355, 91);
			this.splitContainer3.SplitterDistance = 247;
			this.splitContainer3.TabIndex = 0;
			// 
			// label14
			// 
			this.label14.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.label14.Location = new System.Drawing.Point(3, 69);
			this.label14.Name = "label14";
			this.label14.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.label14.Size = new System.Drawing.Size(241, 17);
			this.label14.TabIndex = 0;
			this.label14.Text = "Incorrectly Flagged Cell at End of Game";
			// 
			// label12
			// 
			this.label12.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.label12.Location = new System.Drawing.Point(3, 52);
			this.label12.Name = "label12";
			this.label12.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.label12.Size = new System.Drawing.Size(241, 17);
			this.label12.TabIndex = 0;
			this.label12.Text = "Flagged Cell";
			// 
			// lblMultiplierOr3bv
			// 
			this.lblMultiplierOr3bv.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.lblMultiplierOr3bv.Location = new System.Drawing.Point(3, 35);
			this.lblMultiplierOr3bv.Name = "lblMultiplierOr3bv";
			this.lblMultiplierOr3bv.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.lblMultiplierOr3bv.Size = new System.Drawing.Size(241, 17);
			this.lblMultiplierOr3bv.TabIndex = 0;
			this.lblMultiplierOr3bv.Text = "Multiplier For Neighbouring Mines";
			// 
			// label7
			// 
			this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.label7.Location = new System.Drawing.Point(3, 19);
			this.label7.Name = "label7";
			this.label7.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.label7.Size = new System.Drawing.Size(241, 17);
			this.label7.TabIndex = 0;
			this.label7.Text = "Revealed Mine Cell";
			// 
			// label13
			// 
			this.label13.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
			this.label13.Location = new System.Drawing.Point(3, 3);
			this.label13.Name = "label13";
			this.label13.RightToLeft = System.Windows.Forms.RightToLeft.No;
			this.label13.Size = new System.Drawing.Size(241, 17);
			this.label13.TabIndex = 0;
			this.label13.Text = "Previous Player Incorrectly Flagged Cell Penalty";
			// 
			// txtScoreEndGameIncorrectFlagPenalty
			// 
			this.txtScoreEndGameIncorrectFlagPenalty.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
			                                                                                        | System.Windows.Forms.AnchorStyles.Right)));
			this.txtScoreEndGameIncorrectFlagPenalty.Enabled = false;
			this.txtScoreEndGameIncorrectFlagPenalty.Location = new System.Drawing.Point(-1, 69);
			this.txtScoreEndGameIncorrectFlagPenalty.Name = "txtScoreEndGameIncorrectFlagPenalty";
			this.txtScoreEndGameIncorrectFlagPenalty.Size = new System.Drawing.Size(100, 20);
			this.txtScoreEndGameIncorrectFlagPenalty.TabIndex = 1;
			// 
			// txtScoreFlaggedCell
			// 
			this.txtScoreFlaggedCell.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
			                                                                        | System.Windows.Forms.AnchorStyles.Right)));
			this.txtScoreFlaggedCell.Enabled = false;
			this.txtScoreFlaggedCell.Location = new System.Drawing.Point(0, 52);
			this.txtScoreFlaggedCell.Name = "txtScoreFlaggedCell";
			this.txtScoreFlaggedCell.Size = new System.Drawing.Size(100, 20);
			this.txtScoreFlaggedCell.TabIndex = 1;
			// 
			// txtScoreCellMultiplier
			// 
			this.txtScoreCellMultiplier.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
			                                                                           | System.Windows.Forms.AnchorStyles.Right)));
			this.txtScoreCellMultiplier.Enabled = false;
			this.txtScoreCellMultiplier.Location = new System.Drawing.Point(0, 36);
			this.txtScoreCellMultiplier.Name = "txtScoreCellMultiplier";
			this.txtScoreCellMultiplier.Size = new System.Drawing.Size(100, 20);
			this.txtScoreCellMultiplier.TabIndex = 1;
			// 
			// txtScoreRevealMine
			// 
			this.txtScoreRevealMine.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
			                                                                       | System.Windows.Forms.AnchorStyles.Right)));
			this.txtScoreRevealMine.Enabled = false;
			this.txtScoreRevealMine.Location = new System.Drawing.Point(0, 19);
			this.txtScoreRevealMine.Name = "txtScoreRevealMine";
			this.txtScoreRevealMine.Size = new System.Drawing.Size(100, 20);
			this.txtScoreRevealMine.TabIndex = 2;
			// 
			// txtScorePreviousPlayerFlagPenalty
			// 
			this.txtScorePreviousPlayerFlagPenalty.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
			                                                                                      | System.Windows.Forms.AnchorStyles.Right)));
			this.txtScorePreviousPlayerFlagPenalty.Enabled = false;
			this.txtScorePreviousPlayerFlagPenalty.Location = new System.Drawing.Point(0, 0);
			this.txtScorePreviousPlayerFlagPenalty.Name = "txtScorePreviousPlayerFlagPenalty";
			this.txtScorePreviousPlayerFlagPenalty.Size = new System.Drawing.Size(100, 20);
			this.txtScorePreviousPlayerFlagPenalty.TabIndex = 0;
			// 
			// txtChatHistory
			// 
			this.txtChatHistory.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
			                                                                    | System.Windows.Forms.AnchorStyles.Left)
			                                                                   | System.Windows.Forms.AnchorStyles.Right)));
			this.txtChatHistory.Enabled = false;
			this.txtChatHistory.Location = new System.Drawing.Point(6, 16);
			this.txtChatHistory.Multiline = true;
			this.txtChatHistory.Name = "txtChatHistory";
			this.txtChatHistory.Size = new System.Drawing.Size(252, 83);
			this.txtChatHistory.TabIndex = 1;
			// 
			// txtYourChatText
			// 
			this.txtYourChatText.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
			                                                                    | System.Windows.Forms.AnchorStyles.Right)));
			this.txtYourChatText.Enabled = false;
			this.txtYourChatText.Location = new System.Drawing.Point(6, 100);
			this.txtYourChatText.Multiline = true;
			this.txtYourChatText.Name = "txtYourChatText";
			this.txtYourChatText.Size = new System.Drawing.Size(348, 39);
			this.txtYourChatText.TabIndex = 1;
			// 
			// lstPlayers
			// 
			this.lstPlayers.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
			                                                               | System.Windows.Forms.AnchorStyles.Right)));
			this.lstPlayers.Enabled = false;
			this.lstPlayers.FormattingEnabled = true;
			this.lstPlayers.Location = new System.Drawing.Point(264, 16);
			this.lstPlayers.Name = "lstPlayers";
			this.lstPlayers.Size = new System.Drawing.Size(90, 82);
			this.lstPlayers.TabIndex = 2;
			// 
			// groupBox3
			// 
			this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
			                                                               | System.Windows.Forms.AnchorStyles.Left)
			                                                              | System.Windows.Forms.AnchorStyles.Right)));
			this.groupBox3.Controls.Add(this.txtChatHistory);
			this.groupBox3.Controls.Add(this.txtYourChatText);
			this.groupBox3.Controls.Add(this.lstPlayers);
			this.groupBox3.Location = new System.Drawing.Point(221, 119);
			this.groupBox3.Name = "groupBox3";
			this.groupBox3.Size = new System.Drawing.Size(360, 145);
			this.groupBox3.TabIndex = 3;
			this.groupBox3.TabStop = false;
			this.groupBox3.Text = "Chat";
			// 
			// ChatControl
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.Controls.Add(this.groupBox3);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.groupBox2);
			this.Controls.Add(this.gameOptions);
			this.MinimumSize = new System.Drawing.Size(587, 267);
			this.Name = "ChatControl";
			this.Size = new System.Drawing.Size(587, 267);
			this.gameOptions.ResumeLayout(false);
			this.splitContainer1.Panel1.ResumeLayout(false);
			this.splitContainer1.Panel1.PerformLayout();
			this.splitContainer1.Panel2.ResumeLayout(false);
			this.splitContainer1.Panel2.PerformLayout();
			this.splitContainer1.ResumeLayout(false);
			this.groupBox1.ResumeLayout(false);
			this.splitContainer2.Panel1.ResumeLayout(false);
			this.splitContainer2.Panel1.PerformLayout();
			this.splitContainer2.Panel2.ResumeLayout(false);
			this.splitContainer2.Panel2.PerformLayout();
			this.splitContainer2.ResumeLayout(false);
			this.groupBox2.ResumeLayout(false);
			this.splitContainer3.Panel1.ResumeLayout(false);
			this.splitContainer3.Panel2.ResumeLayout(false);
			this.splitContainer3.Panel2.PerformLayout();
			this.splitContainer3.ResumeLayout(false);
			this.groupBox3.ResumeLayout(false);
			this.groupBox3.PerformLayout();
			this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.GroupBox gameOptions;
		private System.Windows.Forms.SplitContainer splitContainer1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txtPort;
		private System.Windows.Forms.TextBox txtServerName;
		private System.Windows.Forms.TextBox txtMaximumPlayers;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Button btnStartServer;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.SplitContainer splitContainer2;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Label label8;
		private System.Windows.Forms.TextBox txtMinefieldHeight;
		private System.Windows.Forms.Label label10;
		private System.Windows.Forms.Label label9;
		private System.Windows.Forms.ComboBox cboGameStyle;
		private System.Windows.Forms.ComboBox cboMinefieldSize;
		private System.Windows.Forms.TextBox txtNumberOfMines;
		private System.Windows.Forms.TextBox txtMinefieldWidth;
		private System.Windows.Forms.GroupBox groupBox2;
		private System.Windows.Forms.SplitContainer splitContainer3;
		private System.Windows.Forms.Label label14;
		private System.Windows.Forms.Label label12;
		private System.Windows.Forms.Label lblMultiplierOr3bv;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.Label label13;
		private System.Windows.Forms.TextBox txtScoreEndGameIncorrectFlagPenalty;
		private System.Windows.Forms.TextBox txtScoreFlaggedCell;
		private System.Windows.Forms.TextBox txtScoreCellMultiplier;
		private System.Windows.Forms.TextBox txtScoreRevealMine;
		private System.Windows.Forms.TextBox txtScorePreviousPlayerFlagPenalty;
		private System.Windows.Forms.Button btnStartStopGame;
		private System.Windows.Forms.TextBox txtChatHistory;
		private System.Windows.Forms.TextBox txtYourChatText;
		private System.Windows.Forms.ListBox lstPlayers;
		private System.Windows.Forms.GroupBox groupBox3;
	}
}