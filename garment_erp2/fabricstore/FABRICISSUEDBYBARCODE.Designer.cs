namespace garment_erp2.fabricstore
{
    partial class FABRICISSUEDBYBARCODE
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
            this.label44 = new System.Windows.Forms.Label();
            this.txtbarcode = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.gvsummary = new System.Windows.Forms.DataGridView();
            this.gvbarcodedetails = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsummary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvbarcodedetails)).BeginInit();
            this.SuspendLayout();
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.label44.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label44.ForeColor = System.Drawing.Color.DarkBlue;
            this.label44.Location = new System.Drawing.Point(11, 190);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(177, 23);
            this.label44.TabIndex = 18;
            this.label44.Text = "BARCODE .................";
            // 
            // txtbarcode
            // 
            this.txtbarcode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.txtbarcode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtbarcode.Location = new System.Drawing.Point(215, 190);
            this.txtbarcode.Multiline = true;
            this.txtbarcode.Name = "txtbarcode";
            this.txtbarcode.Size = new System.Drawing.Size(269, 23);
            this.txtbarcode.TabIndex = 17;
            this.txtbarcode.TextChanged += new System.EventHandler(this.txtbarcode_TextChanged);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.gvsummary);
            this.panel1.Controls.Add(this.gvbarcodedetails);
            this.panel1.Controls.Add(this.txtbarcode);
            this.panel1.Controls.Add(this.label44);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1280, 684);
            this.panel1.TabIndex = 20;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Black;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.ForeColor = System.Drawing.Color.Yellow;
            this.button1.Location = new System.Drawing.Point(1110, 190);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(140, 42);
            this.button1.TabIndex = 303;
            this.button1.Text = "&ISSUED SECTION";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // gvsummary
            // 
            this.gvsummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvsummary.Location = new System.Drawing.Point(11, 11);
            this.gvsummary.Name = "gvsummary";
            this.gvsummary.Size = new System.Drawing.Size(825, 158);
            this.gvsummary.TabIndex = 302;
            // 
            // gvbarcodedetails
            // 
            this.gvbarcodedetails.AllowUserToAddRows = false;
            this.gvbarcodedetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvbarcodedetails.Location = new System.Drawing.Point(11, 238);
            this.gvbarcodedetails.Name = "gvbarcodedetails";
            this.gvbarcodedetails.Size = new System.Drawing.Size(1239, 433);
            this.gvbarcodedetails.TabIndex = 301;
            // 
            // FABRICISSUEDBYBARCODE
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 684);
            this.Controls.Add(this.panel1);
            this.Name = "FABRICISSUEDBYBARCODE";
            this.Text = "FABRICISSUEDBYBARCODE";
            this.Load += new System.EventHandler(this.FABRICISSUEDBYBARCODE_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsummary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvbarcodedetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.TextBox txtbarcode;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView gvbarcodedetails;
        private System.Windows.Forms.DataGridView gvsummary;
        private System.Windows.Forms.Button button1;
    }
}