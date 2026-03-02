/*
 * Moses Muamba-Nzambi
 * CST - 250
 * 03/01/2026
 * Player Name Input Form
 */

using System;
using System.Windows.Forms;

namespace WhackAMole
{
    partial class FrmPlayerName
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblPlayerName = new Label();
            txtPlayerName = new TextBox();
            btnOK = new Button();
            btnCancel = new Button();
            SuspendLayout();
            
            // lblPlayerName
            lblPlayerName.AutoSize = true;
            lblPlayerName.Location = new System.Drawing.Point(12, 9);
            lblPlayerName.Name = "lblPlayerName";
            lblPlayerName.Size = new System.Drawing.Size(100, 20);
            lblPlayerName.TabIndex = 0;
            lblPlayerName.Text = "Player Name:";
            
            // txtPlayerName
            txtPlayerName.Location = new System.Drawing.Point(12, 32);
            txtPlayerName.Name = "txtPlayerName";
            txtPlayerName.Size = new System.Drawing.Size(260, 27);
            txtPlayerName.TabIndex = 1;
            
            // btnOK
            btnOK.DialogResult = DialogResult.OK;
            btnOK.Location = new System.Drawing.Point(70, 65);
            btnOK.Name = "btnOK";
            btnOK.Size = new System.Drawing.Size(75, 23);
            btnOK.TabIndex = 2;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            
            // btnCancel
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new System.Drawing.Point(150, 65);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(75, 23);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            
            // FrmPlayerName
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(284, 100);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(txtPlayerName);
            Controls.Add(lblPlayerName);
            Name = "FrmPlayerName";
            Text = "Enter Player Name";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblPlayerName;
        private TextBox txtPlayerName;
        private Button btnOK;
        private Button btnCancel;
    }
}
