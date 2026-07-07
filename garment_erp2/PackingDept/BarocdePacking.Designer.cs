namespace garment_erp2.PackingDept
{
    partial class BarocdePacking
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblbarocde = new System.Windows.Forms.Label();
            this.txtbarcodescanning = new System.Windows.Forms.TextBox();
            this.GvLoginDate = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.txtinvoiceno = new System.Windows.Forms.TextBox();
            this.btnBack = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.chkBuyerBarcode = new System.Windows.Forms.CheckBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnRaiseDono = new System.Windows.Forms.Button();
            this.PNLDONUMBER = new System.Windows.Forms.Panel();
            this.btninvoicedonumber = new System.Windows.Forms.Button();
            this.txtremark1 = new System.Windows.Forms.TextBox();
            this.label61 = new System.Windows.Forms.Label();
            this.txtdrivername = new System.Windows.Forms.TextBox();
            this.label60 = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.rbtcontainer = new System.Windows.Forms.RadioButton();
            this.rbtroad = new System.Windows.Forms.RadioButton();
            this.button2 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.GvLoginDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.PNLDONUMBER.SuspendLayout();
            this.panel6.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblbarocde
            // 
            this.lblbarocde.AutoSize = true;
            this.lblbarocde.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblbarocde.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblbarocde.Location = new System.Drawing.Point(12, 9);
            this.lblbarocde.Name = "lblbarocde";
            this.lblbarocde.Size = new System.Drawing.Size(143, 19);
            this.lblbarocde.TabIndex = 28;
            this.lblbarocde.Text = "BARCODE..............";
            // 
            // txtbarcodescanning
            // 
            this.txtbarcodescanning.AcceptsTab = true;
            this.txtbarcodescanning.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtbarcodescanning.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbarcodescanning.Location = new System.Drawing.Point(12, 31);
            this.txtbarcodescanning.Name = "txtbarcodescanning";
            this.txtbarcodescanning.Size = new System.Drawing.Size(198, 30);
            this.txtbarcodescanning.TabIndex = 27;
            this.txtbarcodescanning.TextChanged += new System.EventHandler(this.txtbarcodescanning_TextChanged);
            this.txtbarcodescanning.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtbarcodescanning_KeyPress);
            this.txtbarcodescanning.KeyUp += new System.Windows.Forms.KeyEventHandler(this.txtbarcodescanning_KeyUp);
            // 
            // GvLoginDate
            // 
            this.GvLoginDate.AllowUserToAddRows = false;
            this.GvLoginDate.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.GvLoginDate.DefaultCellStyle = dataGridViewCellStyle1;
            this.GvLoginDate.Location = new System.Drawing.Point(12, 69);
            this.GvLoginDate.Name = "GvLoginDate";
            this.GvLoginDate.RowTemplate.Height = 50;
            this.GvLoginDate.Size = new System.Drawing.Size(1344, 131);
            this.GvLoginDate.TabIndex = 29;
            this.GvLoginDate.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GvLoginDate_RowPostPaint);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(245, 6);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 19);
            this.label2.TabIndex = 32;
            this.label2.Text = "INVOICE NO ";
            // 
            // txtinvoiceno
            // 
            this.txtinvoiceno.AcceptsTab = true;
            this.txtinvoiceno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtinvoiceno.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtinvoiceno.Location = new System.Drawing.Point(245, 30);
            this.txtinvoiceno.Name = "txtinvoiceno";
            this.txtinvoiceno.Size = new System.Drawing.Size(107, 30);
            this.txtinvoiceno.TabIndex = 31;
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnBack.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnBack.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.Color.Black;
            this.btnBack.Location = new System.Drawing.Point(1217, 9);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(139, 52);
            this.btnBack.TabIndex = 286;
            this.btnBack.Text = "&BACK";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(659, 6);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(102, 52);
            this.button1.TabIndex = 287;
            this.button1.Text = "&Refresh";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnPrint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnPrint.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.ForeColor = System.Drawing.Color.Black;
            this.btnPrint.Location = new System.Drawing.Point(767, 6);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(72, 52);
            this.btnPrint.TabIndex = 288;
            this.btnPrint.Text = "&Print";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // chkBuyerBarcode
            // 
            this.chkBuyerBarcode.AutoSize = true;
            this.chkBuyerBarcode.Location = new System.Drawing.Point(406, 31);
            this.chkBuyerBarcode.Name = "chkBuyerBarcode";
            this.chkBuyerBarcode.Size = new System.Drawing.Size(237, 17);
            this.chkBuyerBarcode.TabIndex = 289;
            this.chkBuyerBarcode.Text = "Do You Want Scanne Using Buyer Barcode ";
            this.chkBuyerBarcode.UseVisualStyleBackColor = true;
            this.chkBuyerBarcode.CheckedChanged += new System.EventHandler(this.chkBuyerBarcode_CheckedChanged);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.Location = new System.Drawing.Point(12, 206);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 50;
            this.dataGridView1.Size = new System.Drawing.Size(1344, 413);
            this.dataGridView1.TabIndex = 30;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            this.dataGridView1.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dataGridView1_RowPostPaint);
            // 
            // btnRaiseDono
            // 
            this.btnRaiseDono.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnRaiseDono.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnRaiseDono.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRaiseDono.ForeColor = System.Drawing.Color.Black;
            this.btnRaiseDono.Location = new System.Drawing.Point(1054, 9);
            this.btnRaiseDono.Name = "btnRaiseDono";
            this.btnRaiseDono.Size = new System.Drawing.Size(139, 52);
            this.btnRaiseDono.TabIndex = 290;
            this.btnRaiseDono.Text = "&Do Number";
            this.btnRaiseDono.UseVisualStyleBackColor = false;
            this.btnRaiseDono.Click += new System.EventHandler(this.btnRaiseDono_Click);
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
            this.PNLDONUMBER.Location = new System.Drawing.Point(1054, 69);
            this.PNLDONUMBER.Name = "PNLDONUMBER";
            this.PNLDONUMBER.Size = new System.Drawing.Size(302, 362);
            this.PNLDONUMBER.TabIndex = 291;
            this.PNLDONUMBER.Visible = false;
            // 
            // btninvoicedonumber
            // 
            this.btninvoicedonumber.BackColor = System.Drawing.Color.Black;
            this.btninvoicedonumber.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btninvoicedonumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btninvoicedonumber.ForeColor = System.Drawing.Color.White;
            this.btninvoicedonumber.Location = new System.Drawing.Point(21, 244);
            this.btninvoicedonumber.Name = "btninvoicedonumber";
            this.btninvoicedonumber.Size = new System.Drawing.Size(214, 101);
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
            this.txtremark1.Location = new System.Drawing.Point(21, 118);
            this.txtremark1.Multiline = true;
            this.txtremark1.Name = "txtremark1";
            this.txtremark1.Size = new System.Drawing.Size(214, 116);
            this.txtremark1.TabIndex = 385;
            // 
            // label61
            // 
            this.label61.AutoSize = true;
            this.label61.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label61.Location = new System.Drawing.Point(18, 100);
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
            this.txtdrivername.Size = new System.Drawing.Size(211, 20);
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
            this.panel6.Location = new System.Drawing.Point(19, 66);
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
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button2.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.Black;
            this.button2.Location = new System.Drawing.Point(856, 6);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(72, 52);
            this.button2.TabIndex = 292;
            this.button2.Text = "&Print2";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // BarocdePacking
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightBlue;
            this.ClientSize = new System.Drawing.Size(1370, 636);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.PNLDONUMBER);
            this.Controls.Add(this.btnRaiseDono);
            this.Controls.Add(this.chkBuyerBarcode);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtinvoiceno);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.GvLoginDate);
            this.Controls.Add(this.lblbarocde);
            this.Controls.Add(this.txtbarcodescanning);
            this.Name = "BarocdePacking";
            this.Text = "BarocdePacking";
            this.Load += new System.EventHandler(this.BarocdePacking_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GvLoginDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.PNLDONUMBER.ResumeLayout(false);
            this.PNLDONUMBER.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblbarocde;
        private System.Windows.Forms.TextBox txtbarcodescanning;
        private System.Windows.Forms.DataGridView GvLoginDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtinvoiceno;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.CheckBox chkBuyerBarcode;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnRaiseDono;
        private System.Windows.Forms.Panel PNLDONUMBER;
        private System.Windows.Forms.Button btninvoicedonumber;
        private System.Windows.Forms.TextBox txtremark1;
        private System.Windows.Forms.Label label61;
        private System.Windows.Forms.TextBox txtdrivername;
        private System.Windows.Forms.Label label60;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.RadioButton rbtcontainer;
        private System.Windows.Forms.RadioButton rbtroad;
        private System.Windows.Forms.Button button2;
    }
}