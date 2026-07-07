namespace garment_erp2.HRMS_PROJECT.UGFPETTYCASH
{
    partial class ugfcreaditpettycash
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
            this.PNLGENERATERANDMOVENUMBER = new System.Windows.Forms.Panel();
            this.btnRandomNumber = new System.Windows.Forms.Button();
            this.PNLGENERATERANDMOVENUMBER.SuspendLayout();
            this.SuspendLayout();
            // 
            // PNLGENERATERANDMOVENUMBER
            // 
            this.PNLGENERATERANDMOVENUMBER.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.PNLGENERATERANDMOVENUMBER.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PNLGENERATERANDMOVENUMBER.Controls.Add(this.btnRandomNumber);
            this.PNLGENERATERANDMOVENUMBER.Location = new System.Drawing.Point(61, 34);
            this.PNLGENERATERANDMOVENUMBER.Name = "PNLGENERATERANDMOVENUMBER";
            this.PNLGENERATERANDMOVENUMBER.Size = new System.Drawing.Size(681, 145);
            this.PNLGENERATERANDMOVENUMBER.TabIndex = 0;
            // 
            // btnRandomNumber
            // 
            this.btnRandomNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnRandomNumber.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnRandomNumber.Font = new System.Drawing.Font("Calibri", 25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRandomNumber.Location = new System.Drawing.Point(78, 39);
            this.btnRandomNumber.Margin = new System.Windows.Forms.Padding(4);
            this.btnRandomNumber.Name = "btnRandomNumber";
            this.btnRandomNumber.Size = new System.Drawing.Size(541, 55);
            this.btnRandomNumber.TabIndex = 8;
            this.btnRandomNumber.Text = "Generate PIN NUMBER";
            this.btnRandomNumber.UseVisualStyleBackColor = false;
            this.btnRandomNumber.Click += new System.EventHandler(this.btnRandomNumber_Click);
            // 
            // ugfcreaditpettycash
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::garment_erp2.Properties.Resources.whatupp;
            this.ClientSize = new System.Drawing.Size(801, 242);
            this.Controls.Add(this.PNLGENERATERANDMOVENUMBER);
            this.Name = "ugfcreaditpettycash";
            this.Text = "UPG PETTY CASH SHEET";
            this.PNLGENERATERANDMOVENUMBER.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel PNLGENERATERANDMOVENUMBER;
        private System.Windows.Forms.Button btnRandomNumber;
    }
}