namespace garment_erp2.TRADING
{
    partial class GenerateMasterbydono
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
            this.pnladmin = new System.Windows.Forms.Panel();
            this.LBLMASTERID = new System.Windows.Forms.Label();
            this.btnClosed = new System.Windows.Forms.Button();
            this.GVMASTER = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this._txtdonumber = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.lbladminid = new System.Windows.Forms.Label();
            this.lbltrandingitem = new System.Windows.Forms.Label();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.GVITEMLIST = new System.Windows.Forms.DataGridView();
            this.chkselect1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.label2 = new System.Windows.Forms.Label();
            this._txttradingno = new System.Windows.Forms.TextBox();
            this.pnladmin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVMASTER)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVITEMLIST)).BeginInit();
            this.SuspendLayout();
            // 
            // pnladmin
            // 
            this.pnladmin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.pnladmin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnladmin.Controls.Add(this.label2);
            this.pnladmin.Controls.Add(this._txttradingno);
            this.pnladmin.Controls.Add(this.GVITEMLIST);
            this.pnladmin.Controls.Add(this.GVMASTER);
            this.pnladmin.Controls.Add(this.btnClosed);
            this.pnladmin.Controls.Add(this.LBLMASTERID);
            this.pnladmin.Controls.Add(this.lbladminid);
            this.pnladmin.Controls.Add(this._txtdonumber);
            this.pnladmin.Controls.Add(this.lbltrandingitem);
            this.pnladmin.Controls.Add(this.label1);
            this.pnladmin.Controls.Add(this.btnSave);
            this.pnladmin.Controls.Add(this.panel2);
            this.pnladmin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnladmin.Location = new System.Drawing.Point(0, 0);
            this.pnladmin.Name = "pnladmin";
            this.pnladmin.Size = new System.Drawing.Size(1297, 606);
            this.pnladmin.TabIndex = 431;
            // 
            // LBLMASTERID
            // 
            this.LBLMASTERID.AutoSize = true;
            this.LBLMASTERID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LBLMASTERID.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLMASTERID.Location = new System.Drawing.Point(1223, 26);
            this.LBLMASTERID.Name = "LBLMASTERID";
            this.LBLMASTERID.Size = new System.Drawing.Size(21, 22);
            this.LBLMASTERID.TabIndex = 410;
            this.LBLMASTERID.Text = "0";
            this.LBLMASTERID.Visible = false;
            // 
            // btnClosed
            // 
            this.btnClosed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnClosed.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnClosed.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClosed.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClosed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnClosed.Location = new System.Drawing.Point(1134, 495);
            this.btnClosed.Name = "btnClosed";
            this.btnClosed.Size = new System.Drawing.Size(144, 84);
            this.btnClosed.TabIndex = 409;
            this.btnClosed.Text = "&GENERATE MASTERID";
            this.btnClosed.UseVisualStyleBackColor = false;
            this.btnClosed.Click += new System.EventHandler(this.btnClosed_Click);
            // 
            // GVMASTER
            // 
            this.GVMASTER.AllowUserToAddRows = false;
            this.GVMASTER.AllowUserToDeleteRows = false;
            this.GVMASTER.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVMASTER.Location = new System.Drawing.Point(11, 310);
            this.GVMASTER.Name = "GVMASTER";
            this.GVMASTER.ReadOnly = true;
            this.GVMASTER.Size = new System.Drawing.Size(1109, 269);
            this.GVMASTER.TabIndex = 408;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Cambria", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(628, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 15);
            this.label1.TabIndex = 406;
            this.label1.Text = "TYPE :";
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.radioButton2);
            this.panel2.Controls.Add(this.radioButton1);
            this.panel2.Location = new System.Drawing.Point(690, 21);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(333, 31);
            this.panel2.TabIndex = 1;
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(182, 3);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(152, 17);
            this.radioButton2.TabIndex = 1;
            this.radioButton2.Text = "TRIMS_ROW_MATERIAL";
            this.radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Checked = true;
            this.radioButton1.Location = new System.Drawing.Point(3, 3);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(156, 17);
            this.radioButton1.TabIndex = 0;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "FABRIC_ROW_MATERIAL";
            this.radioButton1.UseVisualStyleBackColor = true;
            // 
            // _txtdonumber
            // 
            this._txtdonumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtdonumber.Font = new System.Drawing.Font("Cambria", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtdonumber.ForeColor = System.Drawing.Color.Blue;
            this._txtdonumber.Location = new System.Drawing.Point(414, 30);
            this._txtdonumber.Name = "_txtdonumber";
            this._txtdonumber.Size = new System.Drawing.Size(208, 23);
            this._txtdonumber.TabIndex = 0;
            this._txtdonumber.KeyDown += new System.Windows.Forms.KeyEventHandler(this._txtdonumber_KeyDown);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnSave.Location = new System.Drawing.Point(1029, 22);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(144, 31);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "&Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lbladminid
            // 
            this.lbladminid.AutoSize = true;
            this.lbladminid.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbladminid.Location = new System.Drawing.Point(410, 8);
            this.lbladminid.Name = "lbladminid";
            this.lbladminid.Size = new System.Drawing.Size(70, 20);
            this.lbladminid.TabIndex = 375;
            this.lbladminid.Text = "DO NO ";
            // 
            // lbltrandingitem
            // 
            this.lbltrandingitem.AutoSize = true;
            this.lbltrandingitem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltrandingitem.Location = new System.Drawing.Point(1198, 33);
            this.lbltrandingitem.Name = "lbltrandingitem";
            this.lbltrandingitem.Size = new System.Drawing.Size(19, 20);
            this.lbltrandingitem.TabIndex = 378;
            this.lbltrandingitem.Text = "0";
            this.lbltrandingitem.Visible = false;
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.Frozen = true;
            this.dataGridViewCheckBoxColumn1.HeaderText = "Select";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            this.dataGridViewCheckBoxColumn1.Visible = false;
            // 
            // GVITEMLIST
            // 
            this.GVITEMLIST.AllowUserToAddRows = false;
            this.GVITEMLIST.AllowUserToOrderColumns = true;
            this.GVITEMLIST.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVITEMLIST.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkselect1});
            this.GVITEMLIST.Location = new System.Drawing.Point(11, 75);
            this.GVITEMLIST.Name = "GVITEMLIST";
            this.GVITEMLIST.Size = new System.Drawing.Size(1233, 213);
            this.GVITEMLIST.TabIndex = 411;
            this.GVITEMLIST.CurrentCellDirtyStateChanged += new System.EventHandler(this.GVITEMLIST_CurrentCellDirtyStateChanged_1);
            this.GVITEMLIST.KeyDown += new System.Windows.Forms.KeyEventHandler(this.GVITEMLIST_KeyDown);
            // 
            // chkselect1
            // 
            this.chkselect1.Frozen = true;
            this.chkselect1.HeaderText = "SELECT";
            this.chkselect1.Name = "chkselect1";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(7, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(124, 20);
            this.label2.TabIndex = 413;
            this.label2.Text = "TRADING NO ";
            // 
            // _txttradingno
            // 
            this._txttradingno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txttradingno.Font = new System.Drawing.Font("Cambria", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txttradingno.ForeColor = System.Drawing.Color.Blue;
            this._txttradingno.Location = new System.Drawing.Point(11, 35);
            this._txttradingno.Name = "_txttradingno";
            this._txttradingno.Size = new System.Drawing.Size(208, 23);
            this._txttradingno.TabIndex = 412;
            this._txttradingno.KeyDown += new System.Windows.Forms.KeyEventHandler(this._txttradingno_KeyDown);
            // 
            // GenerateMasterbydono
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1297, 606);
            this.Controls.Add(this.pnladmin);
            this.Name = "GenerateMasterbydono";
            this.Text = "GenerateMasterbydono";
            this.Load += new System.EventHandler(this.GenerateMasterbydono_Load);
            this.pnladmin.ResumeLayout(false);
            this.pnladmin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVMASTER)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVITEMLIST)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnladmin;
        private System.Windows.Forms.Label LBLMASTERID;
        private System.Windows.Forms.Button btnClosed;
        private System.Windows.Forms.DataGridView GVMASTER;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.TextBox _txtdonumber;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label lbladminid;
        private System.Windows.Forms.Label lbltrandingitem;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.DataGridView GVITEMLIST;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkselect1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox _txttradingno;
    }
}