using System.Drawing;
using System.Windows.Forms;

namespace FlashCardMemory.WinForms
{
    partial class TrainingForm
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblWord;
        private Label lblDefinition;
        private Button btnShowAnswer;
        private Button btnKnow;
        private Button btnDontKnow;
        private Button btnClose;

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
            this.lblWord = new System.Windows.Forms.Label();
            this.lblDefinition = new System.Windows.Forms.Label();
            this.btnShowAnswer = new System.Windows.Forms.Button();
            this.btnKnow = new System.Windows.Forms.Button();
            this.btnDontKnow = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblWord
            // 
            this.lblWord.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblWord.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblWord.Location = new System.Drawing.Point(12, 20);
            this.lblWord.Name = "lblWord";
            this.lblWord.Size = new System.Drawing.Size(760, 80);
            this.lblWord.TabIndex = 0;
            this.lblWord.Text = "Слово";
            this.lblWord.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDefinition
            // 
            this.lblDefinition.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblDefinition.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.lblDefinition.Location = new System.Drawing.Point(12, 110);
            this.lblDefinition.Name = "lblDefinition";
            this.lblDefinition.Size = new System.Drawing.Size(760, 60);
            this.lblDefinition.TabIndex = 1;
            this.lblDefinition.Text = "???";
            this.lblDefinition.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnShowAnswer
            // 
            this.btnShowAnswer.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnShowAnswer.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnShowAnswer.Location = new System.Drawing.Point(320, 190);
            this.btnShowAnswer.Name = "btnShowAnswer";
            this.btnShowAnswer.Size = new System.Drawing.Size(150, 40);
            this.btnShowAnswer.TabIndex = 2;
            this.btnShowAnswer.Text = "Показати";
            this.btnShowAnswer.UseVisualStyleBackColor = true;
            this.btnShowAnswer.Click += new System.EventHandler(this.btnShowAnswer_Click);
            // 
            // btnKnow
            // 
            this.btnKnow.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnKnow.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnKnow.Location = new System.Drawing.Point(170, 250);
            this.btnKnow.Name = "btnKnow";
            this.btnKnow.Size = new System.Drawing.Size(160, 40);
            this.btnKnow.TabIndex = 3;
            this.btnKnow.Text = "Я запам'ятав";
            this.btnKnow.UseVisualStyleBackColor = true;
            this.btnKnow.Click += new System.EventHandler(this.btnKnow_Click);
            // 
            // btnDontKnow
            // 
            this.btnDontKnow.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnDontKnow.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnDontKnow.Location = new System.Drawing.Point(350, 250);
            this.btnDontKnow.Name = "btnDontKnow";
            this.btnDontKnow.Size = new System.Drawing.Size(180, 40);
            this.btnDontKnow.TabIndex = 4;
            this.btnDontKnow.Text = "Я не запам'ятав";
            this.btnDontKnow.UseVisualStyleBackColor = true;
            this.btnDontKnow.Click += new System.EventHandler(this.btnDontKnow_Click);
            // 
            // btnClose
            // 
            this.btnClose.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.btnClose.Location = new System.Drawing.Point(550, 250);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(120, 40);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Закрити";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // TrainingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 311);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnDontKnow);
            this.Controls.Add(this.btnKnow);
            this.Controls.Add(this.btnShowAnswer);
            this.Controls.Add(this.lblDefinition);
            this.Controls.Add(this.lblWord);
            this.Name = "TrainingForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Режим навчання";
            this.Load += new System.EventHandler(this.TrainingForm_Load);
            this.ResumeLayout(false);

        }

        #endregion
    }
}
