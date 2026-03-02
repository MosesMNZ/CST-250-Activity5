/*
 * Moses Muamba-Nzambi
 * CST - 250
 * 03/01/2026
 * Whack-A-Mole
 */

using System;
using System.Windows.Forms;
using WhackAMole.BusinessLayer;

namespace WhackAMole
{
    public partial class FrmHighScores : Form
    {
        GameManager gameManager = new GameManager();

        public FrmHighScores()
        {
            InitializeComponent();
            LoadScores();
        }

        private void LoadScores()
        {
            try
            {
                dgvScores.DataSource = gameManager.GetHighScores();
                dgvScores.AutoResizeColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void BtnCloseClickEH(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
