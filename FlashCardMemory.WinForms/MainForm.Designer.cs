using System.Drawing;
using System.Windows.Forms;

namespace FlashCardMemory.WinForms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private Label lblHello;
        private Button btnAdminMode;
        private Button btnTrainingMode;
        private Button btnUsersAdmin;
        private Button btnClose;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">
        /// true if managed resources should be disposed; otherwise, false.
        /// </param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblHello = new System.Windows.Forms.Label();
            this.btnAdminMode = new System.Windows.Forms.Button();
            this.btnTrainingMode = new System.Windows.Forms.Button();
            this.btnUsersAdmin = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblHello
            // 
            this.lblHello.AutoSize = true;
            this.lblHello.Font = new System.Drawing.Font(
                "Segoe UI",
                11F,
                System.Drawing.FontStyle.Regular,
                System.Drawing.GraphicsUnit.Point,
                ((byte)(204)));
            this.lblHello.Location = new System.Drawing.Point(40, 40);
            this.lblHello.Name = "lblHello";
            this.lblHello.Size = new System.Drawing.Size(95, 30);
            this.lblHello.TabIndex = 0;
            this.lblHello.Text = "Вітаємо!";
            // 
            // btnAdminMode
            // 
            this.btnAdminMode.Font = new System.Drawing.Font(
                "Segoe UI",
                10F,
                System.Drawing.FontStyle.Regular,
                System.Drawing.GraphicsUnit.Point,
                ((byte)(204)));
            this.btnAdminMode.Location = new System.Drawing.Point(40, 100);
            this.btnAdminMode.Name = "btnAdminMode";
            this.btnAdminMode.Size = new System.Drawing.Size(181, 34);
            this.btnAdminMode.TabIndex = 1;
            this.btnAdminMode.Text = "Адмін-режим";
            this.btnAdminMode.UseVisualStyleBackColor = true;
            this.btnAdminMode.Click += new System.EventHandler(this.btnAdminMode_Click);
            // 
            // btnTrainingMode
            // 
            this.btnTrainingMode.Font = new System.Drawing.Font(
                "Segoe UI",
                10F,
                System.Drawing.FontStyle.Regular,
                System.Drawing.GraphicsUnit.Point,
                ((byte)(204)));
            this.btnTrainingMode.Location = new System.Drawing.Point(240, 100);
            this.btnTrainingMode.Name = "btnTrainingMode";
            this.btnTrainingMode.Size = new System.Drawing.Size(181, 34);
            this.btnTrainingMode.TabIndex = 2;
            this.btnTrainingMode.Text = "Навчання";
            this.btnTrainingMode.UseVisualStyleBackColor = true;
            this.btnTrainingMode.Click += new System.EventHandler(this.btnTrainingMode_Click);
            // 
            // btnUsersAdmin
            // 
            this.btnUsersAdmin.Font = new System.Drawing.Font(
                "Segoe UI",
                10F,
                System.Drawing.FontStyle.Regular,
                System.Drawing.GraphicsUnit.Point,
                ((byte)(204)));
            this.btnUsersAdmin.Location = new System.Drawing.Point(440, 100);
            this.btnUsersAdmin.Name = "btnUsersAdmin";
            this.btnUsersAdmin.Size = new System.Drawing.Size(220, 34);
            this.btnUsersAdmin.TabIndex = 3;
            this.btnUsersAdmin.Text = "Користувачі…";
            this.btnUsersAdmin.UseVisualStyleBackColor = true;
            this.btnUsersAdmin.Click += new System.EventHandler(this.btnUsersAdmin_Click);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font(
                "Segoe UI",
                10F,
                System.Drawing.FontStyle.Regular,
                System.Drawing.GraphicsUnit.Point,
                ((byte)(204)));
            this.btnClose.Location = new System.Drawing.Point(40, 150);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(120, 34);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "Закрити";
            this.btnClose.UseVisualStyleBackColor = true;
            // ВАЖЛИВО: тут прив’язка до обробника
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 220);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnUsersAdmin);
            this.Controls.Add(this.btnTrainingMode);
            this.Controls.Add(this.btnAdminMode);
            this.Controls.Add(this.lblHello);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FlashCardMemory";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
