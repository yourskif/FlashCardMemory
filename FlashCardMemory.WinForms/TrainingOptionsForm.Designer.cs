using System.Windows.Forms;

namespace FlashCardMemory.WinForms
{
    partial class TrainingOptionsForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblMode;
        private ComboBox cmbMode;
        private Label lblSpeed;
        private Label lblSpeedHint;
        private NumericUpDown nudIntervalFactor;
        private Button btnOk;
        private Button btnCancel;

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
            this.lblMode = new System.Windows.Forms.Label();
            this.cmbMode = new System.Windows.Forms.ComboBox();
            this.lblSpeed = new System.Windows.Forms.Label();
            this.lblSpeedHint = new System.Windows.Forms.Label();
            this.nudIntervalFactor = new System.Windows.Forms.NumericUpDown();
            this.btnOk = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudIntervalFactor)).BeginInit();
            this.SuspendLayout();
            // 
            // lblMode
            // 
            this.lblMode.AutoSize = true;
            this.lblMode.Location = new System.Drawing.Point(20, 20);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(189, 25);
            this.lblMode.TabIndex = 0;
            this.lblMode.Text = "Оберіть режим тренування:";
            // 
            // cmbMode
            // 
            this.cmbMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMode.FormattingEnabled = true;
            this.cmbMode.Location = new System.Drawing.Point(20, 55);
            this.cmbMode.Name = "cmbMode";
            this.cmbMode.Size = new System.Drawing.Size(320, 33);
            this.cmbMode.TabIndex = 1;
            // 
            // lblSpeed
            // 
            this.lblSpeed.AutoSize = true;
            this.lblSpeed.Location = new System.Drawing.Point(20, 100);
            this.lblSpeed.Name = "lblSpeed";
            this.lblSpeed.Size = new System.Drawing.Size(166, 25);
            this.lblSpeed.TabIndex = 2;
            this.lblSpeed.Text = "Швидкість тренування:";
            // 
            // lblSpeedHint
            // 
            this.lblSpeedHint.AutoSize = true;
            this.lblSpeedHint.Location = new System.Drawing.Point(20, 125);
            this.lblSpeedHint.Name = "lblSpeedHint";
            this.lblSpeedHint.Size = new System.Drawing.Size(249, 25);
            this.lblSpeedHint.TabIndex = 3;
            this.lblSpeedHint.Text = "1.00 = нормальна, менше = швидше";
            // 
            // nudIntervalFactor
            // 
            this.nudIntervalFactor.Location = new System.Drawing.Point(20, 155);
            this.nudIntervalFactor.Name = "nudIntervalFactor";
            this.nudIntervalFactor.Size = new System.Drawing.Size(120, 31);
            this.nudIntervalFactor.TabIndex = 4;
            this.nudIntervalFactor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // btnOk
            // 
            this.btnOk.Location = new System.Drawing.Point(80, 205);
            this.btnOk.Name = "btnOk";
            this.btnOk.Size = new System.Drawing.Size(94, 34);
            this.btnOk.TabIndex = 5;
            this.btnOk.Text = "OK";
            this.btnOk.UseVisualStyleBackColor = true;
            this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(200, 205);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(94, 34);
            this.btnCancel.TabIndex = 6;
            this.btnCancel.Text = "Скасувати";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // TrainingOptionsForm
            // 
            this.AcceptButton = this.btnOk;
            this.CancelButton = this.btnCancel;
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(364, 260);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnOk);
            this.Controls.Add(this.nudIntervalFactor);
            this.Controls.Add(this.lblSpeedHint);
            this.Controls.Add(this.lblSpeed);
            this.Controls.Add(this.cmbMode);
            this.Controls.Add(this.lblMode);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TrainingOptionsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Режим тренування";
            ((System.ComponentModel.ISupportInitialize)(this.nudIntervalFactor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}
