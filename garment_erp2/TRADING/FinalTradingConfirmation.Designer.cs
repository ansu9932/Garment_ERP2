namespace garment_erp2.TRADING
{
    partial class FinalTradingConfirmation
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FinalTradingConfirmation));
            this.GVITEMLIST = new System.Windows.Forms.DataGridView();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this._txtgeneralInstruction = new System.Windows.Forms.TextBox();
            this.tabPage6 = new System.Windows.Forms.TabPage();
            this._txtPackingInstruction = new System.Windows.Forms.TextBox();
            this.tabPage7 = new System.Windows.Forms.TabPage();
            this._txtSpecialInstruction = new System.Windows.Forms.TextBox();
            this.lbladminid = new System.Windows.Forms.Label();
            this._txtSupplierDeleveryDate = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this._txtSupplerIntodate = new System.Windows.Forms.TextBox();
            this.button12 = new System.Windows.Forms.Button();
            this.ddlcurrency_selling = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpsupplierdeleverdate = new System.Windows.Forms.DateTimePicker();
            this.dtpSupplierIntodate = new System.Windows.Forms.DateTimePicker();
            this.chksupplierdeleverydate = new System.Windows.Forms.CheckBox();
            this.chksupplierintodate = new System.Windows.Forms.CheckBox();
            this.btnPrint = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.GVITEMLIST)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage5.SuspendLayout();
            this.tabPage6.SuspendLayout();
            this.tabPage7.SuspendLayout();
            this.SuspendLayout();
            // 
            // GVITEMLIST
            // 
            this.GVITEMLIST.AllowUserToAddRows = false;
            this.GVITEMLIST.AllowUserToDeleteRows = false;
            this.GVITEMLIST.AllowUserToOrderColumns = true;
            this.GVITEMLIST.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GVITEMLIST.DefaultCellStyle = dataGridViewCellStyle2;
            this.GVITEMLIST.Location = new System.Drawing.Point(12, 320);
            this.GVITEMLIST.Name = "GVITEMLIST";
            this.GVITEMLIST.Size = new System.Drawing.Size(1202, 227);
            this.GVITEMLIST.TabIndex = 377;
            this.GVITEMLIST.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GVITEMLIST_RowPostPaint);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage5);
            this.tabControl1.Controls.Add(this.tabPage6);
            this.tabControl1.Controls.Add(this.tabPage7);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(639, 305);
            this.tabControl1.TabIndex = 446;
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this._txtgeneralInstruction);
            this.tabPage5.Location = new System.Drawing.Point(4, 22);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage5.Size = new System.Drawing.Size(631, 279);
            this.tabPage5.TabIndex = 0;
            this.tabPage5.Text = "General Instruction";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // _txtgeneralInstruction
            // 
            this._txtgeneralInstruction.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtgeneralInstruction.Font = new System.Drawing.Font("Cambria", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtgeneralInstruction.ForeColor = System.Drawing.Color.Blue;
            this._txtgeneralInstruction.Location = new System.Drawing.Point(6, 12);
            this._txtgeneralInstruction.Multiline = true;
            this._txtgeneralInstruction.Name = "_txtgeneralInstruction";
            this._txtgeneralInstruction.Size = new System.Drawing.Size(619, 258);
            this._txtgeneralInstruction.TabIndex = 5;
            this._txtgeneralInstruction.Text = resources.GetString("_txtgeneralInstruction.Text");
            // 
            // tabPage6
            // 
            this.tabPage6.Controls.Add(this._txtPackingInstruction);
            this.tabPage6.Location = new System.Drawing.Point(4, 22);
            this.tabPage6.Name = "tabPage6";
            this.tabPage6.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage6.Size = new System.Drawing.Size(631, 279);
            this.tabPage6.TabIndex = 1;
            this.tabPage6.Text = "Packing Instruction";
            this.tabPage6.UseVisualStyleBackColor = true;
            // 
            // _txtPackingInstruction
            // 
            this._txtPackingInstruction.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtPackingInstruction.Font = new System.Drawing.Font("Cambria", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtPackingInstruction.ForeColor = System.Drawing.Color.Blue;
            this._txtPackingInstruction.Location = new System.Drawing.Point(6, 9);
            this._txtPackingInstruction.Multiline = true;
            this._txtPackingInstruction.Name = "_txtPackingInstruction";
            this._txtPackingInstruction.Size = new System.Drawing.Size(619, 250);
            this._txtPackingInstruction.TabIndex = 6;
            this._txtPackingInstruction.Text = resources.GetString("_txtPackingInstruction.Text");
            // 
            // tabPage7
            // 
            this.tabPage7.Controls.Add(this._txtSpecialInstruction);
            this.tabPage7.Location = new System.Drawing.Point(4, 22);
            this.tabPage7.Name = "tabPage7";
            this.tabPage7.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage7.Size = new System.Drawing.Size(631, 279);
            this.tabPage7.TabIndex = 2;
            this.tabPage7.Text = "Special Instruction";
            this.tabPage7.UseVisualStyleBackColor = true;
            // 
            // _txtSpecialInstruction
            // 
            this._txtSpecialInstruction.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtSpecialInstruction.Font = new System.Drawing.Font("Cambria", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtSpecialInstruction.ForeColor = System.Drawing.Color.Blue;
            this._txtSpecialInstruction.Location = new System.Drawing.Point(6, 9);
            this._txtSpecialInstruction.Multiline = true;
            this._txtSpecialInstruction.Name = "_txtSpecialInstruction";
            this._txtSpecialInstruction.Size = new System.Drawing.Size(619, 264);
            this._txtSpecialInstruction.TabIndex = 7;
            this._txtSpecialInstruction.Text = resources.GetString("_txtSpecialInstruction.Text");
            // 
            // lbladminid
            // 
            this.lbladminid.AutoSize = true;
            this.lbladminid.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbladminid.Location = new System.Drawing.Point(678, 9);
            this.lbladminid.Name = "lbladminid";
            this.lbladminid.Size = new System.Drawing.Size(15, 15);
            this.lbladminid.TabIndex = 447;
            this.lbladminid.Text = "0";
            this.lbladminid.Visible = false;
            // 
            // _txtSupplierDeleveryDate
            // 
            this._txtSupplierDeleveryDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtSupplierDeleveryDate.Font = new System.Drawing.Font("Cambria", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtSupplierDeleveryDate.ForeColor = System.Drawing.Color.Blue;
            this._txtSupplierDeleveryDate.Location = new System.Drawing.Point(846, 44);
            this._txtSupplierDeleveryDate.Name = "_txtSupplierDeleveryDate";
            this._txtSupplierDeleveryDate.ReadOnly = true;
            this._txtSupplierDeleveryDate.Size = new System.Drawing.Size(295, 23);
            this._txtSupplierDeleveryDate.TabIndex = 448;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(681, 48);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(149, 19);
            this.label1.TabIndex = 449;
            this.label1.Text = "Supplier Delevery Date:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(681, 108);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(118, 19);
            this.label2.TabIndex = 451;
            this.label2.Text = "Supplier Into Date";
            // 
            // _txtSupplerIntodate
            // 
            this._txtSupplerIntodate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtSupplerIntodate.Font = new System.Drawing.Font("Cambria", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtSupplerIntodate.ForeColor = System.Drawing.Color.Blue;
            this._txtSupplerIntodate.Location = new System.Drawing.Point(846, 104);
            this._txtSupplerIntodate.Name = "_txtSupplerIntodate";
            this._txtSupplerIntodate.ReadOnly = true;
            this._txtSupplerIntodate.Size = new System.Drawing.Size(295, 23);
            this._txtSupplerIntodate.TabIndex = 450;
            // 
            // button12
            // 
            this.button12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.button12.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button12.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button12.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button12.Location = new System.Drawing.Point(681, 266);
            this.button12.Name = "button12";
            this.button12.Size = new System.Drawing.Size(153, 47);
            this.button12.TabIndex = 452;
            this.button12.Text = "&Final Confirmation";
            this.button12.UseVisualStyleBackColor = false;
            this.button12.Click += new System.EventHandler(this.button12_Click);
            // 
            // ddlcurrency_selling
            // 
            this.ddlcurrency_selling.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlcurrency_selling.Font = new System.Drawing.Font("Cambria", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlcurrency_selling.FormattingEnabled = true;
            this.ddlcurrency_selling.Location = new System.Drawing.Point(681, 224);
            this.ddlcurrency_selling.Name = "ddlcurrency_selling";
            this.ddlcurrency_selling.Size = new System.Drawing.Size(342, 23);
            this.ddlcurrency_selling.TabIndex = 453;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(681, 202);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 19);
            this.label3.TabIndex = 454;
            this.label3.Text = "Selling Currency";
            // 
            // dtpsupplierdeleverdate
            // 
            this.dtpsupplierdeleverdate.Location = new System.Drawing.Point(846, 73);
            this.dtpsupplierdeleverdate.Name = "dtpsupplierdeleverdate";
            this.dtpsupplierdeleverdate.Size = new System.Drawing.Size(200, 20);
            this.dtpsupplierdeleverdate.TabIndex = 455;
            this.dtpsupplierdeleverdate.Visible = false;
            this.dtpsupplierdeleverdate.CloseUp += new System.EventHandler(this.dtpsupplierdeleverdate_CloseUp);
            this.dtpsupplierdeleverdate.ValueChanged += new System.EventHandler(this.dtpsupplierdeleverdate_ValueChanged);
            // 
            // dtpSupplierIntodate
            // 
            this.dtpSupplierIntodate.Location = new System.Drawing.Point(846, 143);
            this.dtpSupplierIntodate.Name = "dtpSupplierIntodate";
            this.dtpSupplierIntodate.Size = new System.Drawing.Size(200, 20);
            this.dtpSupplierIntodate.TabIndex = 456;
            this.dtpSupplierIntodate.Visible = false;
            this.dtpSupplierIntodate.CloseUp += new System.EventHandler(this.dtpSupplierIntodate_CloseUp);
            this.dtpSupplierIntodate.ValueChanged += new System.EventHandler(this.dtpSupplierIntodate_ValueChanged);
            // 
            // chksupplierdeleverydate
            // 
            this.chksupplierdeleverydate.AutoSize = true;
            this.chksupplierdeleverydate.Location = new System.Drawing.Point(681, 75);
            this.chksupplierdeleverydate.Name = "chksupplierdeleverydate";
            this.chksupplierdeleverydate.Size = new System.Drawing.Size(143, 17);
            this.chksupplierdeleverydate.TabIndex = 457;
            this.chksupplierdeleverydate.Text = "Do You Want To Edit ..?";
            this.chksupplierdeleverydate.UseVisualStyleBackColor = true;
            this.chksupplierdeleverydate.CheckedChanged += new System.EventHandler(this.chksupplierdeleverydate_CheckedChanged);
            // 
            // chksupplierintodate
            // 
            this.chksupplierintodate.AutoSize = true;
            this.chksupplierintodate.Location = new System.Drawing.Point(681, 148);
            this.chksupplierintodate.Name = "chksupplierintodate";
            this.chksupplierintodate.Size = new System.Drawing.Size(143, 17);
            this.chksupplierintodate.TabIndex = 458;
            this.chksupplierintodate.Text = "Do You Want To Edit ..?";
            this.chksupplierintodate.UseVisualStyleBackColor = true;
            this.chksupplierintodate.CheckedChanged += new System.EventHandler(this.chksupplierintodate_CheckedChanged);
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnPrint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPrint.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnPrint.Location = new System.Drawing.Point(1061, 270);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(153, 47);
            this.btnPrint.TabIndex = 459;
            this.btnPrint.Text = "&Print";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // FinalTradingConfirmation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1226, 552);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.chksupplierintodate);
            this.Controls.Add(this.chksupplierdeleverydate);
            this.Controls.Add(this.dtpSupplierIntodate);
            this.Controls.Add(this.dtpsupplierdeleverdate);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.ddlcurrency_selling);
            this.Controls.Add(this.button12);
            this.Controls.Add(this.label2);
            this.Controls.Add(this._txtSupplerIntodate);
            this.Controls.Add(this.label1);
            this.Controls.Add(this._txtSupplierDeleveryDate);
            this.Controls.Add(this.lbladminid);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.GVITEMLIST);
            this.Name = "FinalTradingConfirmation";
            this.Text = "FinalTradingConfirmation";
            this.Load += new System.EventHandler(this.FinalTradingConfirmation_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GVITEMLIST)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage5.ResumeLayout(false);
            this.tabPage5.PerformLayout();
            this.tabPage6.ResumeLayout(false);
            this.tabPage6.PerformLayout();
            this.tabPage7.ResumeLayout(false);
            this.tabPage7.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView GVITEMLIST;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.TextBox _txtgeneralInstruction;
        private System.Windows.Forms.TabPage tabPage6;
        private System.Windows.Forms.TextBox _txtPackingInstruction;
        private System.Windows.Forms.TabPage tabPage7;
        private System.Windows.Forms.TextBox _txtSpecialInstruction;
        private System.Windows.Forms.Label lbladminid;
        private System.Windows.Forms.TextBox _txtSupplierDeleveryDate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox _txtSupplerIntodate;
        private System.Windows.Forms.Button button12;
        private System.Windows.Forms.ComboBox ddlcurrency_selling;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpsupplierdeleverdate;
        private System.Windows.Forms.DateTimePicker dtpSupplierIntodate;
        private System.Windows.Forms.CheckBox chksupplierdeleverydate;
        private System.Windows.Forms.CheckBox chksupplierintodate;
        private System.Windows.Forms.Button btnPrint;
    }
}