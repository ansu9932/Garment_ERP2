namespace garment_erp2
{
    partial class AWBTRACKING
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.webBrowser1 = new System.Windows.Forms.WebBrowser();
            this.txtawbno = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // webBrowser1
            // 
            this.webBrowser1.Location = new System.Drawing.Point(12, 38);
            this.webBrowser1.MinimumSize = new System.Drawing.Size(20, 20);
            this.webBrowser1.Name = "webBrowser1";
            this.webBrowser1.Size = new System.Drawing.Size(1247, 612);
            this.webBrowser1.TabIndex = 0;
            // 
            // txtawbno
            // 
            this.txtawbno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtawbno.Location = new System.Drawing.Point(82, 12);
            this.txtawbno.Name = "txtawbno";
            this.txtawbno.Size = new System.Drawing.Size(215, 20);
            this.txtawbno.TabIndex = 1;
            this.txtawbno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtawbno_KeyDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(12, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(64, 15);
            this.label1.TabIndex = 2;
            this.label1.Text = "AWB NO:";
            // 
            // AWBTRACKING
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MistyRose;
            this.ClientSize = new System.Drawing.Size(1260, 662);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtawbno);
            this.Controls.Add(this.webBrowser1);
            this.Name = "AWBTRACKING";
            this.Text = "AWBTRACKING";
            this.Load += new System.EventHandler(this.AWBTRACKING_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.WebBrowser webBrowser1;
        private System.Windows.Forms.TextBox txtawbno;
        private System.Windows.Forms.Label label1;
    }
}