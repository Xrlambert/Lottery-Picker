using System.Windows.Forms;

namespace Lottery_Picker
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnGenerate;
        private Label lblNumbers;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnGenerate = new System.Windows.Forms.Button();
            this.lblNumbers = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnGenerate
            // 
            this.btnGenerate.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnGenerate.Location = new System.Drawing.Point(100, 50);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(200, 40);
            this.btnGenerate.TabIndex = 0;
            this.btnGenerate.Text = "Generate";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            // 
            // lblNumbers
            // 
            this.lblNumbers.Font = new System.Drawing.Font("Segoe UI", 14F);
            this.lblNumbers.Location = new System.Drawing.Point(50, 120);
            this.lblNumbers.Name = "lblNumbers";
            this.lblNumbers.Size = new System.Drawing.Size(300, 40);
            this.lblNumbers.TabIndex = 1;
            this.lblNumbers.Text = "Your numbers will appear here";
            this.lblNumbers.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(400, 200);
            this.Controls.Add(this.lblNumbers);
            this.Controls.Add(this.btnGenerate);
            this.Name = "Form1";
            this.Text = "Lottery Number Generator";
            this.ResumeLayout(false);
        }
    }
}
