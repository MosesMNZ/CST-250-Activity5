namespace WhackAMole
{
    partial class FrmStopwatch
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblTimeElapsed = new Label();
            btnStart = new Button();
            btnStop = new Button();
            btnReset = new Button();
            tmrStopwatch = new System.Windows.Forms.Timer(components);
            btnTarget = new Button();
            lblScore = new Label();
            lblLevel = new Label();
            lblDifficulty = new Label();
            btnDecoy = new Button();
            btnHighScores = new Button();
            lblScoreValue = new Label();
            lblLevelValue = new Label();
            SuspendLayout();
            // 
            // lblTimeElapsed
            // 
            lblTimeElapsed.AutoSize = true;
            lblTimeElapsed.Location = new Point(12, 9);
            lblTimeElapsed.Name = "lblTimeElapsed";
            lblTimeElapsed.Size = new Size(59, 25);
            lblTimeElapsed.TabIndex = 0;
            lblTimeElapsed.Text = "label1";
            // 
            // btnStart
            // 
            btnStart.Location = new Point(12, 329);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(112, 34);
            btnStart.TabIndex = 1;
            btnStart.Text = "Start";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += BtnStartClickEH;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(130, 329);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(112, 34);
            btnStop.TabIndex = 2;
            btnStop.Text = "Stop";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += BtnStopClickEH;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(248, 329);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(112, 34);
            btnReset.TabIndex = 3;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += BtnResetClickEH;
            // 
            // tmrStopwatch
            // 
            tmrStopwatch.Enabled = true;
            tmrStopwatch.Interval = 1000;
            tmrStopwatch.Tick += TmrStopwatchTickEH;
            // 
            // btnTarget
            // 
            btnTarget.BackColor = Color.Lime;
            btnTarget.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnTarget.Location = new Point(155, 156);
            btnTarget.Name = "btnTarget";
            btnTarget.Size = new Size(121, 46);
            btnTarget.TabIndex = 4;
            btnTarget.Text = "TARGET";
            btnTarget.UseVisualStyleBackColor = false;
            btnTarget.Click += BtnTargetClickEH;
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.Location = new Point(12, 37);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(60, 25);
            lblScore.TabIndex = 10;
            lblScore.Text = "Score:";
            // 
            // lblLevel
            // 
            lblLevel.AutoSize = true;
            lblLevel.Location = new Point(12, 60);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(55, 25);
            lblLevel.TabIndex = 12;
            lblLevel.Text = "Level:";
            // 
            // lblDifficulty
            // 
            lblDifficulty.AutoSize = true;
            lblDifficulty.Location = new Point(12, 83);
            lblDifficulty.Name = "lblDifficulty";
            lblDifficulty.Size = new Size(86, 25);
            lblDifficulty.TabIndex = 14;
            lblDifficulty.Text = "Difficulty:";
            // 
            // btnDecoy
            // 
            btnDecoy.BackColor = Color.Red;
            btnDecoy.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnDecoy.ForeColor = Color.White;
            btnDecoy.Location = new Point(300, 200);
            btnDecoy.Name = "btnDecoy";
            btnDecoy.Size = new Size(100, 49);
            btnDecoy.TabIndex = 15;
            btnDecoy.Text = "BOMB";
            btnDecoy.UseVisualStyleBackColor = false;
            btnDecoy.Click += BtnDecoyClickEH;
            // 
            // btnHighScores
            // 
            btnHighScores.Location = new Point(416, 329);
            btnHighScores.Name = "btnHighScores";
            btnHighScores.Size = new Size(135, 34);
            btnHighScores.TabIndex = 5;
            btnHighScores.Text = "High Scores";
            btnHighScores.UseVisualStyleBackColor = true;
            btnHighScores.Click += BtnHighScoresClickEH;
            // 
            // lblScoreValue
            // 
            lblScoreValue.AutoSize = true;
            lblScoreValue.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblScoreValue.Location = new Point(68, 37);
            lblScoreValue.Name = "lblScoreValue";
            lblScoreValue.Size = new Size(26, 30);
            lblScoreValue.TabIndex = 11;
            lblScoreValue.Text = "0";
            // 
            // lblLevelValue
            // 
            lblLevelValue.AutoSize = true;
            lblLevelValue.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblLevelValue.Location = new Point(68, 60);
            lblLevelValue.Name = "lblLevelValue";
            lblLevelValue.Size = new Size(26, 30);
            lblLevelValue.TabIndex = 13;
            lblLevelValue.Text = "1";
            // 
            // FrmStopwatch
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(574, 450);
            Controls.Add(btnDecoy);
            Controls.Add(lblDifficulty);
            Controls.Add(lblLevelValue);
            Controls.Add(lblLevel);
            Controls.Add(lblScoreValue);
            Controls.Add(lblScore);
            Controls.Add(btnHighScores);
            Controls.Add(btnTarget);
            Controls.Add(btnReset);
            Controls.Add(btnStop);
            Controls.Add(btnStart);
            Controls.Add(lblTimeElapsed);
            Name = "FrmStopwatch";
            Text = "Whack-A-Mole";
            MouseClick += FrmStopwatch_MouseClick;
            Resize += FrmStopwatch_Resize;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTimeElapsed;
        private Button btnStart;
        private Button btnStop;
        private Button btnReset;
        private System.Windows.Forms.Timer tmrStopwatch;
        private Button btnTarget;
        private Label lblScore;
        private Label lblLevel;
        private Label lblDifficulty;
        private Button btnDecoy;
        private Button btnHighScores;
        private Label lblScoreValue;
        private Label lblLevelValue;
    }
}
