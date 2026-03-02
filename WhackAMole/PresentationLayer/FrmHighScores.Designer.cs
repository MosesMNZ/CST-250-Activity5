/*
 * Moses Muamba-Nzambi
 * CST - 250
 * 03/01/2026
 * High Scores Display Form
 */

using System;
using System.Collections.Generic;
using System.Windows.Forms;
using WhackAMole.BusinessLayer;
using WhackAMole.Models;

namespace WhackAMole
{
    partial class FrmHighScores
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
            dgvScores = new DataGridView();
            btnClose = new Button();
            lblTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvScores).BeginInit();
            SuspendLayout();
            
            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblTitle.Location = new System.Drawing.Point(12, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(146, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "High Scores";
            
            // dgvScores
            dgvScores.AllowUserToAddRows = false;
            dgvScores.AllowUserToDeleteRows = false;
            dgvScores.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvScores.Location = new System.Drawing.Point(12, 44);
            dgvScores.Name = "dgvScores";
            dgvScores.ReadOnly = true;
            dgvScores.Size = new System.Drawing.Size(560, 350);
            dgvScores.TabIndex = 1;
            
            // btnClose
            btnClose.Location = new System.Drawing.Point(249, 400);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(75, 23);
            btnClose.TabIndex = 2;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += BtnCloseClickEH;
            
            // FrmHighScores
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(584, 435);
            Controls.Add(btnClose);
            Controls.Add(dgvScores);
            Controls.Add(lblTitle);
            Name = "FrmHighScores";
            Text = "High Scores Hall of Fame";
            ((System.ComponentModel.ISupportInitialize)dgvScores).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private DataGridView dgvScores;
        private Button btnClose;
        private Label lblTitle;
    }
}
