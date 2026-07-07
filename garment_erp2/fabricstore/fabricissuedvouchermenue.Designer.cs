namespace garment_erp2.fabricstore
{
    partial class fabricissuedvouchermenue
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnrollbackfromcuttingdept = new System.Windows.Forms.Button();
            this.btnpoissuedvoucher = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.AliceBlue;
            this.panel1.BackgroundImage = global::garment_erp2.Properties.Resources.whatupp;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnrollbackfromcuttingdept);
            this.panel1.Controls.Add(this.btnpoissuedvoucher);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(694, 276);
            this.panel1.TabIndex = 2;
            // 
            // btnrollbackfromcuttingdept
            // 
            this.btnrollbackfromcuttingdept.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnrollbackfromcuttingdept.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnrollbackfromcuttingdept.Font = new System.Drawing.Font("Calibri", 25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnrollbackfromcuttingdept.Location = new System.Drawing.Point(82, 135);
            this.btnrollbackfromcuttingdept.Margin = new System.Windows.Forms.Padding(4);
            this.btnrollbackfromcuttingdept.Name = "btnrollbackfromcuttingdept";
            this.btnrollbackfromcuttingdept.Size = new System.Drawing.Size(541, 55);
            this.btnrollbackfromcuttingdept.TabIndex = 7;
            this.btnrollbackfromcuttingdept.Text = "ROLL BACK FROM CUTTING DEPT.";
            this.btnrollbackfromcuttingdept.UseVisualStyleBackColor = false;
            this.btnrollbackfromcuttingdept.Click += new System.EventHandler(this.btnrollbackfromcuttingdept_Click);
            // 
            // btnpoissuedvoucher
            // 
            this.btnpoissuedvoucher.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnpoissuedvoucher.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnpoissuedvoucher.Font = new System.Drawing.Font("Calibri", 25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnpoissuedvoucher.Location = new System.Drawing.Point(82, 55);
            this.btnpoissuedvoucher.Margin = new System.Windows.Forms.Padding(4);
            this.btnpoissuedvoucher.Name = "btnpoissuedvoucher";
            this.btnpoissuedvoucher.Size = new System.Drawing.Size(541, 57);
            this.btnpoissuedvoucher.TabIndex = 1;
            this.btnpoissuedvoucher.Text = "PO ISSUED VOUCHER ";
            this.btnpoissuedvoucher.UseVisualStyleBackColor = false;
            this.btnpoissuedvoucher.Click += new System.EventHandler(this.btnpoissuedvoucher_Click);
            // 
            // fabricissuedvouchermenue
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(694, 276);
            this.Controls.Add(this.panel1);
            this.Name = "fabricissuedvouchermenue";
            this.Text = "FABRIC ISSUED VOUCHER MENU";
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnrollbackfromcuttingdept;
        private System.Windows.Forms.Button btnpoissuedvoucher;
    }
}