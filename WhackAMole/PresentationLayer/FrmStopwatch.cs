/*
 * Moses Muamba-Nzambi
 * CST - 250
 * 03/01/2026
 * Whack-A-Mole
 */

using System;
using System.Drawing;
using System.Windows.Forms;
using WhackAMole.BusinessLayer;

namespace WhackAMole
{
    public partial class FrmStopwatch : Form
    {
        TimeSpan timeElapsed = new TimeSpan();
        Random random = new Random();
        GameManager gameManager = new GameManager();
        bool gameRunning = false;
        int targetCounter = 0;
        int decoyCounter = 0;

        public FrmStopwatch()
        {
            InitializeComponent();
        }

        private void BtnStartClickEH(object sender, EventArgs e)
        {
            tmrStopwatch.Start();
            gameRunning = true;
            btnStart.Enabled = false;
        }

        private void BtnStopClickEH(object sender, EventArgs e)
        {
            tmrStopwatch.Stop();
            gameRunning = false;
            btnStart.Enabled = true;
        }

        private void BtnResetClickEH(object sender, EventArgs e)
        {
            tmrStopwatch.Stop();
            gameRunning = false;
            timeElapsed = new TimeSpan();
            gameManager.Reset();
            
            lblTimeElapsed.Text = timeElapsed.ToString();
            lblScoreValue.Text = "0";
            lblLevelValue.Text = "1";
            lblDifficulty.Text = "Easy";
            btnTarget.Visible = false;
            btnDecoy.Visible = false;
            btnStart.Enabled = true;
        }

        private void BtnTargetClickEH(object sender, EventArgs e)
        {
            gameManager.AddScore(10);
            UpdateDisplay();
            
            if (gameManager.GameOver())
                EndGame();
            
            btnTarget.Visible = false;
        }

        private void BtnDecoyClickEH(object sender, EventArgs e)
        {
            gameManager.SubtractScore(5);
            UpdateDisplay();
            btnDecoy.Visible = false;
        }

        private void FrmStopwatch_MouseClick(object sender, MouseEventArgs e)
        {
            Control? ctrl = GetChildAtPoint(e.Location);
            if (ctrl == null || ctrl == this)
                if (gameRunning)
                {
                    gameManager.SubtractScore(5);
                    UpdateDisplay();
                }
        }

        private void BtnHighScoresClickEH(object sender, EventArgs e)
        {
            FrmHighScores frm = new FrmHighScores();
            frm.ShowDialog();
        }

        private void TmrStopwatchTickEH(object sender, EventArgs e)
        {
            timeElapsed = timeElapsed.Add(TimeSpan.FromSeconds(1));
            lblTimeElapsed.Text = timeElapsed.ToString();

            targetCounter++;
            if (targetCounter >= 3)
            {
                MoveTarget();
                targetCounter = 0;
            }

            decoyCounter++;
            if (decoyCounter >= 2)
            {
                MoveDecoy();
                decoyCounter = 0;
            }
        }

        private void MoveTarget()
        {
            btnTarget.Top = random.Next(50, this.Height - 100);
            btnTarget.Left = random.Next(0, this.Width - btnTarget.Width);
            btnTarget.BackColor = Color.FromArgb(
                random.Next(100, 256), 
                random.Next(100, 256), 
                random.Next(100, 256));
            btnTarget.Visible = true;
        }

        private void MoveDecoy()
        {
            btnDecoy.Top = random.Next(50, this.Height - 100);
            btnDecoy.Left = random.Next(0, this.Width - btnDecoy.Width);
            btnDecoy.Visible = true;
        }

        private void UpdateDisplay()
        {
            lblScoreValue.Text = gameManager.Score.ToString();
            lblLevelValue.Text = gameManager.Level.ToString();
            
            string difficulty = gameManager.Level switch
            {
                1 => "Easy",
                2 => "Normal",
                3 => "Hard",
                _ => "Very Hard"
            };
            lblDifficulty.Text = difficulty;

            int size = Math.Max(40, 112 - (gameManager.Level * 8));
            btnTarget.Size = new Size(size, size);
            btnDecoy.Size = new Size(size, size);
        }

        private void EndGame()
        {
            tmrStopwatch.Stop();
            gameRunning = false;
            btnStart.Enabled = true;
            
            FrmPlayerName frm = new FrmPlayerName();
            if (frm.ShowDialog() == DialogResult.OK)
            {
                gameManager.SaveScore(frm.PlayerName, timeElapsed);
                MessageBox.Show("Final Score: " + gameManager.Score);
            }
        }

        private void FrmStopwatch_Resize(object sender, EventArgs e)
        {
            int maxTop = this.Height - 100;
            if (btnTarget.Top > maxTop)
                btnTarget.Top = maxTop;
            if (btnTarget.Left + btnTarget.Width > this.Width)
                btnTarget.Left = this.Width - btnTarget.Width - 20;

            if (btnDecoy.Top > maxTop)
                btnDecoy.Top = maxTop;
            if (btnDecoy.Left + btnDecoy.Width > this.Width)
                btnDecoy.Left = this.Width - btnDecoy.Width - 20;
        }
    }
}
