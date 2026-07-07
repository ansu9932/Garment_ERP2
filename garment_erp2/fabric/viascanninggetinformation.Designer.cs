namespace garment_erp2.fabric
{
    partial class viascanninggetinformation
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
            this.txtbarcode = new System.Windows.Forms.TextBox();
            this.label44 = new System.Windows.Forms.Label();
            this.GVNCITEMADD = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.GVNCITEMADD)).BeginInit();
            this.SuspendLayout();
            // 
            // txtbarcode
            // 
            this.txtbarcode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.txtbarcode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtbarcode.Location = new System.Drawing.Point(230, 16);
            this.txtbarcode.Name = "txtbarcode";
            this.txtbarcode.Size = new System.Drawing.Size(301, 20);
            this.txtbarcode.TabIndex = 322;
            this.txtbarcode.TextChanged += new System.EventHandler(this.txtbarcode_TextChanged);
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.label44.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label44.ForeColor = System.Drawing.Color.DarkBlue;
            this.label44.Location = new System.Drawing.Point(35, 16);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(177, 23);
            this.label44.TabIndex = 323;
            this.label44.Text = "BARCODE .................";
            // 
            // GVNCITEMADD
            // 
            this.GVNCITEMADD.AllowUserToAddRows = false;
            this.GVNCITEMADD.BackgroundColor = System.Drawing.SystemColors.ActiveBorder;
            this.GVNCITEMADD.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVNCITEMADD.Location = new System.Drawing.Point(39, 52);
            this.GVNCITEMADD.Name = "GVNCITEMADD";
            this.GVNCITEMADD.ReadOnly = true;
            this.GVNCITEMADD.Size = new System.Drawing.Size(1195, 458);
            this.GVNCITEMADD.TabIndex = 321;
            // 
            // viascanninggetinformation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1262, 592);
            this.Controls.Add(this.txtbarcode);
            this.Controls.Add(this.label44);
            this.Controls.Add(this.GVNCITEMADD);
            this.Name = "viascanninggetinformation";
            this.Text = "viascanninggetinformation";
            ((System.ComponentModel.ISupportInitialize)(this.GVNCITEMADD)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtbarcode;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.DataGridView GVNCITEMADD;
    }
}