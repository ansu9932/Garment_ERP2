namespace garment_erp2.fabricstore
{
    partial class newfbprocess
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
            this.gvfabbom = new System.Windows.Forms.DataGridView();
            this.chkselect1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.label4 = new System.Windows.Forms.Label();
            this.TXTPONO = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvfabbom)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.gvfabbom);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.TXTPONO);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1253, 529);
            this.panel1.TabIndex = 0;
            // 
            // gvfabbom
            // 
            this.gvfabbom.AllowUserToAddRows = false;
            this.gvfabbom.AllowUserToOrderColumns = true;
            this.gvfabbom.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvfabbom.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkselect1});
            this.gvfabbom.Location = new System.Drawing.Point(15, 80);
            this.gvfabbom.Name = "gvfabbom";
            this.gvfabbom.Size = new System.Drawing.Size(1225, 436);
            this.gvfabbom.TabIndex = 7;
            // 
            // chkselect1
            // 
            this.chkselect1.Frozen = true;
            this.chkselect1.HeaderText = "SELECT";
            this.chkselect1.Name = "chkselect1";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DarkBlue;
            this.label4.Location = new System.Drawing.Point(11, 8);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(62, 20);
            this.label4.TabIndex = 6;
            this.label4.Text = "PO NO:";
            // 
            // TXTPONO
            // 
            this.TXTPONO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTPONO.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTPONO.Location = new System.Drawing.Point(15, 31);
            this.TXTPONO.Name = "TXTPONO";
            this.TXTPONO.Size = new System.Drawing.Size(364, 26);
            this.TXTPONO.TabIndex = 4;
            // 
            // newfbprocess
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1253, 529);
            this.Controls.Add(this.panel1);
            this.Name = "newfbprocess";
            this.Text = "FABRIC ISSUED VOUCHER";
            this.Load += new System.EventHandler(this.newfbprocess_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvfabbom)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView gvfabbom;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkselect1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox TXTPONO;
    }
}