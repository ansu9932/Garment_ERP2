namespace garment_erp2.EMT_DEPT
{
    partial class ChildInvoicePackingList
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.GVDC = new System.Windows.Forms.DataGridView();
            this.PNLDONUMBER = new System.Windows.Forms.Panel();
            this.btninvoicedonumber = new System.Windows.Forms.Button();
            this.txtremark1 = new System.Windows.Forms.TextBox();
            this.label61 = new System.Windows.Forms.Label();
            this.txtdrivername = new System.Windows.Forms.TextBox();
            this.label60 = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.rbtcontainer = new System.Windows.Forms.RadioButton();
            this.rbtroad = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.GVDC)).BeginInit();
            this.PNLDONUMBER.SuspendLayout();
            this.panel6.SuspendLayout();
            this.SuspendLayout();
            // 
            // GVDC
            // 
            this.GVDC.AllowUserToAddRows = false;
            this.GVDC.AllowUserToDeleteRows = false;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GVDC.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle3;
            this.GVDC.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.GVDC.DefaultCellStyle = dataGridViewCellStyle4;
            this.GVDC.Location = new System.Drawing.Point(0, 0);
            this.GVDC.Name = "GVDC";
            this.GVDC.ReadOnly = true;
            this.GVDC.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.GVDC.RowHeadersWidth = 70;
            this.GVDC.Size = new System.Drawing.Size(858, 533);
            this.GVDC.TabIndex = 289;
            this.GVDC.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GVDC_CellClick);
            // 
            // PNLDONUMBER
            // 
            this.PNLDONUMBER.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PNLDONUMBER.Controls.Add(this.btninvoicedonumber);
            this.PNLDONUMBER.Controls.Add(this.txtremark1);
            this.PNLDONUMBER.Controls.Add(this.label61);
            this.PNLDONUMBER.Controls.Add(this.txtdrivername);
            this.PNLDONUMBER.Controls.Add(this.label60);
            this.PNLDONUMBER.Controls.Add(this.panel6);
            this.PNLDONUMBER.Location = new System.Drawing.Point(864, 0);
            this.PNLDONUMBER.Name = "PNLDONUMBER";
            this.PNLDONUMBER.Size = new System.Drawing.Size(406, 533);
            this.PNLDONUMBER.TabIndex = 292;
            // 
            // btninvoicedonumber
            // 
            this.btninvoicedonumber.BackColor = System.Drawing.Color.Black;
            this.btninvoicedonumber.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btninvoicedonumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btninvoicedonumber.ForeColor = System.Drawing.Color.White;
            this.btninvoicedonumber.Location = new System.Drawing.Point(19, 344);
            this.btninvoicedonumber.Name = "btninvoicedonumber";
            this.btninvoicedonumber.Size = new System.Drawing.Size(358, 101);
            this.btninvoicedonumber.TabIndex = 380;
            this.btninvoicedonumber.Text = "&GENERATE DO NUMBER ";
            this.btninvoicedonumber.UseVisualStyleBackColor = false;
            this.btninvoicedonumber.Click += new System.EventHandler(this.btninvoicedonumber_Click);
            // 
            // txtremark1
            // 
            this.txtremark1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtremark1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtremark1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtremark1.Location = new System.Drawing.Point(19, 174);
            this.txtremark1.Multiline = true;
            this.txtremark1.Name = "txtremark1";
            this.txtremark1.Size = new System.Drawing.Size(358, 116);
            this.txtremark1.TabIndex = 385;
            // 
            // label61
            // 
            this.label61.AutoSize = true;
            this.label61.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label61.Location = new System.Drawing.Point(16, 156);
            this.label61.Name = "label61";
            this.label61.Size = new System.Drawing.Size(65, 15);
            this.label61.TabIndex = 384;
            this.label61.Text = "REMARK";
            // 
            // txtdrivername
            // 
            this.txtdrivername.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtdrivername.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtdrivername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtdrivername.Location = new System.Drawing.Point(19, 34);
            this.txtdrivername.Name = "txtdrivername";
            this.txtdrivername.Size = new System.Drawing.Size(358, 20);
            this.txtdrivername.TabIndex = 383;
            // 
            // label60
            // 
            this.label60.AutoSize = true;
            this.label60.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label60.Location = new System.Drawing.Point(16, 9);
            this.label60.Name = "label60";
            this.label60.Size = new System.Drawing.Size(105, 15);
            this.label60.TabIndex = 382;
            this.label60.Text = "DRIVER NAME ";
            // 
            // panel6
            // 
            this.panel6.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel6.Controls.Add(this.rbtcontainer);
            this.panel6.Controls.Add(this.rbtroad);
            this.panel6.Location = new System.Drawing.Point(19, 89);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(211, 27);
            this.panel6.TabIndex = 381;
            // 
            // rbtcontainer
            // 
            this.rbtcontainer.AutoSize = true;
            this.rbtcontainer.Checked = true;
            this.rbtcontainer.Font = new System.Drawing.Font("Verdana", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtcontainer.Location = new System.Drawing.Point(73, 5);
            this.rbtcontainer.Name = "rbtcontainer";
            this.rbtcontainer.Size = new System.Drawing.Size(99, 17);
            this.rbtcontainer.TabIndex = 8;
            this.rbtcontainer.TabStop = true;
            this.rbtcontainer.Text = "CONTAINER";
            this.rbtcontainer.UseVisualStyleBackColor = true;
            // 
            // rbtroad
            // 
            this.rbtroad.AutoSize = true;
            this.rbtroad.Font = new System.Drawing.Font("Verdana", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtroad.Location = new System.Drawing.Point(3, 5);
            this.rbtroad.Name = "rbtroad";
            this.rbtroad.Size = new System.Drawing.Size(64, 17);
            this.rbtroad.TabIndex = 7;
            this.rbtroad.Text = "ROAD ";
            this.rbtroad.UseVisualStyleBackColor = true;
            // 
            // ChildInvoicePackingList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1268, 533);
            this.Controls.Add(this.PNLDONUMBER);
            this.Controls.Add(this.GVDC);
            this.Name = "ChildInvoicePackingList";
            this.Text = "ChildInvoicePackingList";
            this.Load += new System.EventHandler(this.ChildInvoicePackingList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GVDC)).EndInit();
            this.PNLDONUMBER.ResumeLayout(false);
            this.PNLDONUMBER.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView GVDC;
        private System.Windows.Forms.Panel PNLDONUMBER;
        private System.Windows.Forms.Button btninvoicedonumber;
        private System.Windows.Forms.TextBox txtremark1;
        private System.Windows.Forms.Label label61;
        private System.Windows.Forms.TextBox txtdrivername;
        private System.Windows.Forms.Label label60;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.RadioButton rbtcontainer;
        private System.Windows.Forms.RadioButton rbtroad;
    }
}