/*
 * Moses Muamba-Nzambi
 * CST - 250
 * 03/01/2026
 * Whack-A-Mole
 */

using System;
using System.Windows.Forms;

namespace WhackAMole
{
    public partial class FrmPlayerName : Form
    {
        public string PlayerName { get; set; } = string.Empty;

        public FrmPlayerName()
        {
            InitializeComponent();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (this.DialogResult == DialogResult.OK)
            {
                if (string.IsNullOrWhiteSpace(txtPlayerName.Text))
                {
                    MessageBox.Show("Enter a name");
                    e.Cancel = true;
                    return;
                }
                PlayerName = txtPlayerName.Text;
            }
            base.OnFormClosing(e);
        }
    }
}
