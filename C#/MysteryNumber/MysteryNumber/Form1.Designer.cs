namespace MysteryNumber
{
    partial class Form1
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
            this.btnShowGameDJan = new System.Windows.Forms.Button();
            this.gbxSetupDjan = new System.Windows.Forms.GroupBox();
            this.btnStartDjan = new System.Windows.Forms.Button();
            this.cbxNumberOfAttemptsDjan = new System.Windows.Forms.ComboBox();
            this.txbStopDjan = new System.Windows.Forms.TextBox();
            this.txbStartDjan = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.gbxPlayDjan = new System.Windows.Forms.GroupBox();
            this.cbxMuteDjan = new System.Windows.Forms.CheckBox();
            this.prbWrongDjan = new System.Windows.Forms.ProgressBar();
            this.prbAttemptsDjan = new System.Windows.Forms.ProgressBar();
            this.trbTemperatureDjan = new System.Windows.Forms.TrackBar();
            this.lblResultDjan = new System.Windows.Forms.Label();
            this.btnGuessDjan = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.txbGuessDjan = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.lblWrongDjan = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.lblNumberLeftDjan = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.rtbLoggingDjan = new System.Windows.Forms.RichTextBox();
            this.btnClearDjan = new System.Windows.Forms.Button();
            this.btnCheatDjan = new System.Windows.Forms.Button();
            this.btnLocateDjan = new System.Windows.Forms.Button();
            this.btnAboutDjan = new System.Windows.Forms.Button();
            this.lblNameDjan = new System.Windows.Forms.Label();
            this.pbxBadDjan = new System.Windows.Forms.PictureBox();
            this.pbxGoodDjan = new System.Windows.Forms.PictureBox();
            this.pbxStartPictureDJan = new System.Windows.Forms.PictureBox();
            this.tbxNameDjan = new System.Windows.Forms.TextBox();
            this.cbxTestDjan = new System.Windows.Forms.CheckBox();
            this.lblGamesPlayedDjan = new System.Windows.Forms.Label();
            this.gbxSetupDjan.SuspendLayout();
            this.gbxPlayDjan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trbTemperatureDjan)).BeginInit();
            this.groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbxBadDjan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxGoodDjan)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxStartPictureDJan)).BeginInit();
            this.SuspendLayout();
            // 
            // btnShowGameDJan
            // 
            this.btnShowGameDJan.AutoSize = true;
            this.btnShowGameDJan.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowGameDJan.Location = new System.Drawing.Point(704, 638);
            this.btnShowGameDJan.Name = "btnShowGameDJan";
            this.btnShowGameDJan.Size = new System.Drawing.Size(201, 46);
            this.btnShowGameDJan.TabIndex = 1;
            this.btnShowGameDJan.Text = "Show the game!";
            this.btnShowGameDJan.UseVisualStyleBackColor = true;
            this.btnShowGameDJan.Click += new System.EventHandler(this.btnShowGameDJan_Click);
            // 
            // gbxSetupDjan
            // 
            this.gbxSetupDjan.Controls.Add(this.btnStartDjan);
            this.gbxSetupDjan.Controls.Add(this.cbxNumberOfAttemptsDjan);
            this.gbxSetupDjan.Controls.Add(this.txbStopDjan);
            this.gbxSetupDjan.Controls.Add(this.txbStartDjan);
            this.gbxSetupDjan.Controls.Add(this.label3);
            this.gbxSetupDjan.Controls.Add(this.label2);
            this.gbxSetupDjan.Controls.Add(this.label1);
            this.gbxSetupDjan.Location = new System.Drawing.Point(14, 12);
            this.gbxSetupDjan.Name = "gbxSetupDjan";
            this.gbxSetupDjan.Size = new System.Drawing.Size(482, 138);
            this.gbxSetupDjan.TabIndex = 2;
            this.gbxSetupDjan.TabStop = false;
            this.gbxSetupDjan.Text = "Set up";
            // 
            // btnStartDjan
            // 
            this.btnStartDjan.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStartDjan.Location = new System.Drawing.Point(354, 20);
            this.btnStartDjan.Name = "btnStartDjan";
            this.btnStartDjan.Size = new System.Drawing.Size(106, 102);
            this.btnStartDjan.TabIndex = 4;
            this.btnStartDjan.Text = "GO!";
            this.btnStartDjan.UseVisualStyleBackColor = true;
            this.btnStartDjan.Click += new System.EventHandler(this.btnStartDjan_Click);
            // 
            // cbxNumberOfAttemptsDjan
            // 
            this.cbxNumberOfAttemptsDjan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxNumberOfAttemptsDjan.FormattingEnabled = true;
            this.cbxNumberOfAttemptsDjan.Items.AddRange(new object[] {
            "5",
            "10",
            "20",
            "50",
            "100"});
            this.cbxNumberOfAttemptsDjan.Location = new System.Drawing.Point(210, 94);
            this.cbxNumberOfAttemptsDjan.Name = "cbxNumberOfAttemptsDjan";
            this.cbxNumberOfAttemptsDjan.Size = new System.Drawing.Size(121, 28);
            this.cbxNumberOfAttemptsDjan.TabIndex = 3;
            this.cbxNumberOfAttemptsDjan.SelectedIndexChanged += new System.EventHandler(this.cbxNumberOfAttemptsDjan_SelectedIndexChanged);
            // 
            // txbStopDjan
            // 
            this.txbStopDjan.Location = new System.Drawing.Point(210, 54);
            this.txbStopDjan.Name = "txbStopDjan";
            this.txbStopDjan.Size = new System.Drawing.Size(121, 26);
            this.txbStopDjan.TabIndex = 2;
            // 
            // txbStartDjan
            // 
            this.txbStartDjan.Location = new System.Drawing.Point(210, 20);
            this.txbStartDjan.Name = "txbStartDjan";
            this.txbStartDjan.Size = new System.Drawing.Size(121, 26);
            this.txbStartDjan.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 94);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(154, 20);
            this.label3.TabIndex = 1;
            this.label3.Text = "Number of attempts:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 57);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "Stop at:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(8, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 20);
            this.label1.TabIndex = 0;
            this.label1.Text = "Start at:";
            // 
            // gbxPlayDjan
            // 
            this.gbxPlayDjan.Controls.Add(this.lblGamesPlayedDjan);
            this.gbxPlayDjan.Controls.Add(this.cbxMuteDjan);
            this.gbxPlayDjan.Controls.Add(this.prbWrongDjan);
            this.gbxPlayDjan.Controls.Add(this.prbAttemptsDjan);
            this.gbxPlayDjan.Controls.Add(this.trbTemperatureDjan);
            this.gbxPlayDjan.Controls.Add(this.lblResultDjan);
            this.gbxPlayDjan.Controls.Add(this.btnGuessDjan);
            this.gbxPlayDjan.Controls.Add(this.label10);
            this.gbxPlayDjan.Controls.Add(this.txbGuessDjan);
            this.gbxPlayDjan.Controls.Add(this.label7);
            this.gbxPlayDjan.Controls.Add(this.lblWrongDjan);
            this.gbxPlayDjan.Controls.Add(this.label9);
            this.gbxPlayDjan.Controls.Add(this.lblNumberLeftDjan);
            this.gbxPlayDjan.Controls.Add(this.label8);
            this.gbxPlayDjan.Controls.Add(this.label6);
            this.gbxPlayDjan.Controls.Add(this.label5);
            this.gbxPlayDjan.Controls.Add(this.label4);
            this.gbxPlayDjan.Enabled = false;
            this.gbxPlayDjan.Location = new System.Drawing.Point(14, 158);
            this.gbxPlayDjan.Name = "gbxPlayDjan";
            this.gbxPlayDjan.Size = new System.Drawing.Size(482, 292);
            this.gbxPlayDjan.TabIndex = 2;
            this.gbxPlayDjan.TabStop = false;
            this.gbxPlayDjan.Text = "Play";
            // 
            // cbxMuteDjan
            // 
            this.cbxMuteDjan.AutoSize = true;
            this.cbxMuteDjan.Location = new System.Drawing.Point(22, 252);
            this.cbxMuteDjan.Name = "cbxMuteDjan";
            this.cbxMuteDjan.Size = new System.Drawing.Size(114, 24);
            this.cbxMuteDjan.TabIndex = 5;
            this.cbxMuteDjan.Text = "Mute audio";
            this.cbxMuteDjan.UseVisualStyleBackColor = true;
            // 
            // prbWrongDjan
            // 
            this.prbWrongDjan.Enabled = false;
            this.prbWrongDjan.ForeColor = System.Drawing.Color.GreenYellow;
            this.prbWrongDjan.Location = new System.Drawing.Point(118, 189);
            this.prbWrongDjan.Name = "prbWrongDjan";
            this.prbWrongDjan.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.prbWrongDjan.Size = new System.Drawing.Size(243, 23);
            this.prbWrongDjan.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prbWrongDjan.TabIndex = 7;
            // 
            // prbAttemptsDjan
            // 
            this.prbAttemptsDjan.Enabled = false;
            this.prbAttemptsDjan.ForeColor = System.Drawing.Color.GreenYellow;
            this.prbAttemptsDjan.Location = new System.Drawing.Point(118, 152);
            this.prbAttemptsDjan.Name = "prbAttemptsDjan";
            this.prbAttemptsDjan.Size = new System.Drawing.Size(243, 23);
            this.prbAttemptsDjan.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.prbAttemptsDjan.TabIndex = 7;
            // 
            // trbTemperatureDjan
            // 
            this.trbTemperatureDjan.AllowDrop = true;
            this.trbTemperatureDjan.Enabled = false;
            this.trbTemperatureDjan.Location = new System.Drawing.Point(398, 68);
            this.trbTemperatureDjan.Name = "trbTemperatureDjan";
            this.trbTemperatureDjan.Orientation = System.Windows.Forms.Orientation.Vertical;
            this.trbTemperatureDjan.Size = new System.Drawing.Size(69, 134);
            this.trbTemperatureDjan.TabIndex = 6;
            this.trbTemperatureDjan.TickStyle = System.Windows.Forms.TickStyle.None;
            // 
            // lblResultDjan
            // 
            this.lblResultDjan.AutoSize = true;
            this.lblResultDjan.Enabled = false;
            this.lblResultDjan.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultDjan.Location = new System.Drawing.Point(6, 92);
            this.lblResultDjan.Name = "lblResultDjan";
            this.lblResultDjan.Size = new System.Drawing.Size(139, 46);
            this.lblResultDjan.TabIndex = 5;
            this.lblResultDjan.Text = "Result";
            // 
            // btnGuessDjan
            // 
            this.btnGuessDjan.Enabled = false;
            this.btnGuessDjan.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGuessDjan.Location = new System.Drawing.Point(242, 80);
            this.btnGuessDjan.Name = "btnGuessDjan";
            this.btnGuessDjan.Size = new System.Drawing.Size(122, 48);
            this.btnGuessDjan.TabIndex = 4;
            this.btnGuessDjan.Text = "Guess";
            this.btnGuessDjan.UseVisualStyleBackColor = true;
            this.btnGuessDjan.Click += new System.EventHandler(this.btnGuessDjan_Click);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Enabled = false;
            this.label10.Location = new System.Drawing.Point(8, 189);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(60, 20);
            this.label10.TabIndex = 1;
            this.label10.Text = "Wrong:";
            // 
            // txbGuessDjan
            // 
            this.txbGuessDjan.Enabled = false;
            this.txbGuessDjan.Location = new System.Drawing.Point(242, 26);
            this.txbGuessDjan.Name = "txbGuessDjan";
            this.txbGuessDjan.Size = new System.Drawing.Size(121, 26);
            this.txbGuessDjan.TabIndex = 2;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Enabled = false;
            this.label7.Location = new System.Drawing.Point(8, 152);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(104, 20);
            this.label7.TabIndex = 1;
            this.label7.Text = "Attempts left:";
            // 
            // lblWrongDjan
            // 
            this.lblWrongDjan.AutoSize = true;
            this.lblWrongDjan.Enabled = false;
            this.lblWrongDjan.Location = new System.Drawing.Point(279, 225);
            this.lblWrongDjan.Name = "lblWrongDjan";
            this.lblWrongDjan.Size = new System.Drawing.Size(19, 20);
            this.lblWrongDjan.TabIndex = 0;
            this.lblWrongDjan.Text = "--";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Enabled = false;
            this.label9.Location = new System.Drawing.Point(214, 225);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(60, 20);
            this.label9.TabIndex = 0;
            this.label9.Text = "Wrong:";
            // 
            // lblNumberLeftDjan
            // 
            this.lblNumberLeftDjan.AutoSize = true;
            this.lblNumberLeftDjan.Enabled = false;
            this.lblNumberLeftDjan.Location = new System.Drawing.Point(62, 223);
            this.lblNumberLeftDjan.Name = "lblNumberLeftDjan";
            this.lblNumberLeftDjan.Size = new System.Drawing.Size(19, 20);
            this.lblNumberLeftDjan.TabIndex = 0;
            this.lblNumberLeftDjan.Text = "--";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Enabled = false;
            this.label8.Location = new System.Drawing.Point(15, 223);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(41, 20);
            this.label8.TabIndex = 0;
            this.label8.Text = "Left:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Enabled = false;
            this.label6.Location = new System.Drawing.Point(8, 26);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(80, 20);
            this.label6.TabIndex = 0;
            this.label6.Text = "My guess:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Enabled = false;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(378, 205);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(83, 29);
            this.label5.TabIndex = 0;
            this.label5.Text = "COLD";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Enabled = false;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(393, 35);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(68, 29);
            this.label4.TabIndex = 0;
            this.label4.Text = "HOT";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.rtbLoggingDjan);
            this.groupBox3.Controls.Add(this.btnClearDjan);
            this.groupBox3.Controls.Add(this.btnCheatDjan);
            this.groupBox3.Controls.Add(this.btnLocateDjan);
            this.groupBox3.Controls.Add(this.btnAboutDjan);
            this.groupBox3.Location = new System.Drawing.Point(12, 455);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(482, 225);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Information";
            // 
            // rtbLoggingDjan
            // 
            this.rtbLoggingDjan.Location = new System.Drawing.Point(8, 26);
            this.rtbLoggingDjan.Name = "rtbLoggingDjan";
            this.rtbLoggingDjan.Size = new System.Drawing.Size(462, 147);
            this.rtbLoggingDjan.TabIndex = 2;
            this.rtbLoggingDjan.Text = "";
            // 
            // btnClearDjan
            // 
            this.btnClearDjan.Location = new System.Drawing.Point(356, 178);
            this.btnClearDjan.Name = "btnClearDjan";
            this.btnClearDjan.Size = new System.Drawing.Size(102, 34);
            this.btnClearDjan.TabIndex = 1;
            this.btnClearDjan.Text = "Clear";
            this.btnClearDjan.UseVisualStyleBackColor = true;
            this.btnClearDjan.Click += new System.EventHandler(this.btnClearDjan_Click);
            // 
            // btnCheatDjan
            // 
            this.btnCheatDjan.Location = new System.Drawing.Point(244, 178);
            this.btnCheatDjan.Name = "btnCheatDjan";
            this.btnCheatDjan.Size = new System.Drawing.Size(106, 34);
            this.btnCheatDjan.TabIndex = 1;
            this.btnCheatDjan.Text = "Cheat";
            this.btnCheatDjan.UseVisualStyleBackColor = true;
            this.btnCheatDjan.Click += new System.EventHandler(this.btnCheatDjan_Click);
            // 
            // btnLocateDjan
            // 
            this.btnLocateDjan.Location = new System.Drawing.Point(130, 178);
            this.btnLocateDjan.Name = "btnLocateDjan";
            this.btnLocateDjan.Size = new System.Drawing.Size(108, 34);
            this.btnLocateDjan.TabIndex = 1;
            this.btnLocateDjan.Text = "Locate";
            this.btnLocateDjan.UseVisualStyleBackColor = true;
            this.btnLocateDjan.Click += new System.EventHandler(this.btnLocateDjan_Click);
            // 
            // btnAboutDjan
            // 
            this.btnAboutDjan.Location = new System.Drawing.Point(10, 178);
            this.btnAboutDjan.Name = "btnAboutDjan";
            this.btnAboutDjan.Size = new System.Drawing.Size(112, 34);
            this.btnAboutDjan.TabIndex = 1;
            this.btnAboutDjan.Text = "About";
            this.btnAboutDjan.UseVisualStyleBackColor = true;
            this.btnAboutDjan.Click += new System.EventHandler(this.btnAboutDjan_Click);
            // 
            // lblNameDjan
            // 
            this.lblNameDjan.AutoSize = true;
            this.lblNameDjan.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNameDjan.Location = new System.Drawing.Point(600, 352);
            this.lblNameDjan.Name = "lblNameDjan";
            this.lblNameDjan.Size = new System.Drawing.Size(395, 55);
            this.lblNameDjan.TabIndex = 4;
            this.lblNameDjan.Text = "Danny Janssens";
            // 
            // pbxBadDjan
            // 
            this.pbxBadDjan.Image = global::MysteryNumber.Properties.Resources.badAPPR;
            this.pbxBadDjan.Location = new System.Drawing.Point(2050, 12);
            this.pbxBadDjan.Name = "pbxBadDjan";
            this.pbxBadDjan.Size = new System.Drawing.Size(612, 538);
            this.pbxBadDjan.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbxBadDjan.TabIndex = 5;
            this.pbxBadDjan.TabStop = false;
            // 
            // pbxGoodDjan
            // 
            this.pbxGoodDjan.Image = global::MysteryNumber.Properties.Resources.goodAPPR;
            this.pbxGoodDjan.Location = new System.Drawing.Point(1143, 12);
            this.pbxGoodDjan.Name = "pbxGoodDjan";
            this.pbxGoodDjan.Size = new System.Drawing.Size(786, 515);
            this.pbxGoodDjan.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbxGoodDjan.TabIndex = 5;
            this.pbxGoodDjan.TabStop = false;
            // 
            // pbxStartPictureDJan
            // 
            this.pbxStartPictureDJan.Image = global::MysteryNumber.Properties.Resources.maxresdefault1;
            this.pbxStartPictureDJan.Location = new System.Drawing.Point(514, 12);
            this.pbxStartPictureDJan.Name = "pbxStartPictureDJan";
            this.pbxStartPictureDJan.Size = new System.Drawing.Size(531, 669);
            this.pbxStartPictureDJan.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbxStartPictureDJan.TabIndex = 0;
            this.pbxStartPictureDJan.TabStop = false;
            // 
            // tbxNameDjan
            // 
            this.tbxNameDjan.Location = new System.Drawing.Point(832, 442);
            this.tbxNameDjan.Name = "tbxNameDjan";
            this.tbxNameDjan.Size = new System.Drawing.Size(152, 26);
            this.tbxNameDjan.TabIndex = 2;
            this.tbxNameDjan.Text = "Enter your name...";
            this.tbxNameDjan.Enter += new System.EventHandler(this.tbxNameDjan_Enter);
            // 
            // cbxTestDjan
            // 
            this.cbxTestDjan.AutoSize = true;
            this.cbxTestDjan.Location = new System.Drawing.Point(842, 512);
            this.cbxTestDjan.Name = "cbxTestDjan";
            this.cbxTestDjan.Size = new System.Drawing.Size(66, 24);
            this.cbxTestDjan.TabIndex = 6;
            this.cbxTestDjan.Text = "Test";
            this.cbxTestDjan.UseVisualStyleBackColor = true;
            // 
            // lblGamesPlayedDjan
            // 
            this.lblGamesPlayedDjan.AutoSize = true;
            this.lblGamesPlayedDjan.Location = new System.Drawing.Point(10, 68);
            this.lblGamesPlayedDjan.Name = "lblGamesPlayedDjan";
            this.lblGamesPlayedDjan.Size = new System.Drawing.Size(60, 20);
            this.lblGamesPlayedDjan.TabIndex = 0;
            this.lblGamesPlayedDjan.Text = "label11";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(2564, 729);
            this.Controls.Add(this.cbxTestDjan);
            this.Controls.Add(this.pbxBadDjan);
            this.Controls.Add(this.pbxGoodDjan);
            this.Controls.Add(this.lblNameDjan);
            this.Controls.Add(this.tbxNameDjan);
            this.Controls.Add(this.btnShowGameDJan);
            this.Controls.Add(this.pbxStartPictureDJan);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.gbxSetupDjan);
            this.Controls.Add(this.gbxPlayDjan);
            this.Name = "Form1";
            this.Padding = new System.Windows.Forms.Padding(10);
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gbxSetupDjan.ResumeLayout(false);
            this.gbxSetupDjan.PerformLayout();
            this.gbxPlayDjan.ResumeLayout(false);
            this.gbxPlayDjan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trbTemperatureDjan)).EndInit();
            this.groupBox3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbxBadDjan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxGoodDjan)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbxStartPictureDJan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbxStartPictureDJan;
        private System.Windows.Forms.Button btnShowGameDJan;
        private System.Windows.Forms.GroupBox gbxSetupDjan;
        private System.Windows.Forms.TextBox txbStopDjan;
        private System.Windows.Forms.TextBox txbStartDjan;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbxNumberOfAttemptsDjan;
        private System.Windows.Forms.Button btnStartDjan;
        private System.Windows.Forms.GroupBox gbxPlayDjan;
        private System.Windows.Forms.Button btnGuessDjan;
        private System.Windows.Forms.TextBox txbGuessDjan;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TrackBar trbTemperatureDjan;
        private System.Windows.Forms.Label lblResultDjan;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ProgressBar prbAttemptsDjan;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblWrongDjan;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblNumberLeftDjan;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnClearDjan;
        private System.Windows.Forms.Button btnCheatDjan;
        private System.Windows.Forms.Button btnLocateDjan;
        private System.Windows.Forms.Button btnAboutDjan;
        private System.Windows.Forms.CheckBox cbxMuteDjan;
        private System.Windows.Forms.RichTextBox rtbLoggingDjan;
        private System.Windows.Forms.ProgressBar prbWrongDjan;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblNameDjan;
        private System.Windows.Forms.PictureBox pbxGoodDjan;
        private System.Windows.Forms.PictureBox pbxBadDjan;
        private System.Windows.Forms.TextBox tbxNameDjan;
        private System.Windows.Forms.CheckBox cbxTestDjan;
        private System.Windows.Forms.Label lblGamesPlayedDjan;
    }
}

