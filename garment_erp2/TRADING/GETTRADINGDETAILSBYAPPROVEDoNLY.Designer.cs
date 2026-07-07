namespace garment_erp2.TRADING
{
    partial class GETTRADINGDETAILSBYAPPROVEDoNLY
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
            this.pnladmin = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.LBLMASTERID = new System.Windows.Forms.Label();
            this.btnClosed = new System.Windows.Forms.Button();
            this.GVMASTER = new System.Windows.Forms.DataGridView();
            this.btnClosedPanel = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this._txtdonumber = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.lbltrandingitem = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.GVITEMLIST = new System.Windows.Forms.DataGridView();
            this.lbladminid = new System.Windows.Forms.Label();
            this.pnladmin.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVMASTER)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVITEMLIST)).BeginInit();
            this.SuspendLayout();
            // 
            // pnladmin
            // 
            this.pnladmin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.pnladmin.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnladmin.Controls.Add(this.panel1);
            this.pnladmin.Controls.Add(this.GVITEMLIST);
            this.pnladmin.Controls.Add(this.lbladminid);
            this.pnladmin.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnladmin.Location = new System.Drawing.Point(0, 0);
            this.pnladmin.Name = "pnladmin";
            this.pnladmin.Size = new System.Drawing.Size(1291, 562);
            this.pnladmin.TabIndex = 430;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.LBLMASTERID);
            this.panel1.Controls.Add(this.btnClosed);
            this.panel1.Controls.Add(this.GVMASTER);
            this.panel1.Controls.Add(this.btnClosedPanel);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this._txtdonumber);
            this.panel1.Controls.Add(this.label16);
            this.panel1.Controls.Add(this.lbltrandingitem);
            this.panel1.Controls.Add(this.btnSave);
            this.panel1.Location = new System.Drawing.Point(79, 69);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1067, 420);
            this.panel1.TabIndex = 378;
            this.panel1.Visible = false;
            // 
            // LBLMASTERID
            // 
            this.LBLMASTERID.AutoSize = true;
            this.LBLMASTERID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LBLMASTERID.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLMASTERID.Location = new System.Drawing.Point(904, 171);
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
            this.btnClosed.Location = new System.Drawing.Point(904, 321);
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
            this.GVMASTER.Location = new System.Drawing.Point(129, 103);
            this.GVMASTER.Name = "GVMASTER";
            this.GVMASTER.ReadOnly = true;
            this.GVMASTER.Size = new System.Drawing.Size(756, 302);
            this.GVMASTER.TabIndex = 408;
            this.GVMASTER.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GVMASTER_RowPostPaint);
            // 
            // btnClosedPanel
            // 
            this.btnClosedPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnClosedPanel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnClosedPanel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClosedPanel.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClosedPanel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnClosedPanel.Location = new System.Drawing.Point(904, 7);
            this.btnClosedPanel.Name = "btnClosedPanel";
            this.btnClosedPanel.Size = new System.Drawing.Size(144, 31);
            this.btnClosedPanel.TabIndex = 407;
            this.btnClosedPanel.Text = "&CLOSED PANEL";
            this.btnClosedPanel.UseVisualStyleBackColor = false;
            this.btnClosedPanel.Click += new System.EventHandler(this.btnClosedPanel_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Cambria", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(488, 62);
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
            this.panel2.Location = new System.Drawing.Point(550, 62);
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
            this._txtdonumber.Location = new System.Drawing.Point(129, 62);
            this._txtdonumber.Name = "_txtdonumber";
            this._txtdonumber.Size = new System.Drawing.Size(333, 23);
            this._txtdonumber.TabIndex = 0;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Cambria", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(19, 64);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(85, 15);
            this.label16.TabIndex = 404;
            this.label16.Text = "DO NUMBER :";
            // 
            // lbltrandingitem
            // 
            this.lbltrandingitem.AutoSize = true;
            this.lbltrandingitem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltrandingitem.Location = new System.Drawing.Point(3, 11);
            this.lbltrandingitem.Name = "lbltrandingitem";
            this.lbltrandingitem.Size = new System.Drawing.Size(19, 20);
            this.lbltrandingitem.TabIndex = 378;
            this.lbltrandingitem.Text = "0";
            this.lbltrandingitem.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnSave.Location = new System.Drawing.Point(904, 62);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(144, 31);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "&Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // GVITEMLIST
            // 
            this.GVITEMLIST.AllowUserToAddRows = false;
            this.GVITEMLIST.AllowUserToDeleteRows = false;
            this.GVITEMLIST.AllowUserToOrderColumns = true;
            this.GVITEMLIST.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GVITEMLIST.DefaultCellStyle = dataGridViewCellStyle3;
            this.GVITEMLIST.Location = new System.Drawing.Point(11, 59);
            this.GVITEMLIST.Name = "GVITEMLIST";
            this.GVITEMLIST.Size = new System.Drawing.Size(1267, 476);
            this.GVITEMLIST.TabIndex = 376;
            this.GVITEMLIST.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GVITEMLIST_CellClick);
            this.GVITEMLIST.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GVITEMLIST_RowPostPaint);
            // 
            // lbladminid
            // 
            this.lbladminid.AutoSize = true;
            this.lbladminid.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbladminid.Location = new System.Drawing.Point(11, 4);
            this.lbladminid.Name = "lbladminid";
            this.lbladminid.Size = new System.Drawing.Size(234, 20);
            this.lbladminid.TabIndex = 375;
            this.lbladminid.Text = "APPROVED TRADING LIST";
            // 
            // GETTRADINGDETAILSBYAPPROVEDoNLY
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1291, 562);
            this.Controls.Add(this.pnladmin);
            this.Name = "GETTRADINGDETAILSBYAPPROVEDoNLY";
            this.Text = "GETTRADINGDETAILSBYAPPROVEDoNLY";
            this.Load += new System.EventHandler(this.GETTRADINGDETAILSBYAPPROVEDoNLY_Load);
            this.pnladmin.ResumeLayout(false);
            this.pnladmin.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVMASTER)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVITEMLIST)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnladmin;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.DataGridView GVITEMLIST;
        private System.Windows.Forms.Label lbladminid;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lbltrandingitem;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.TextBox _txtdonumber;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView GVMASTER;
        private System.Windows.Forms.Button btnClosedPanel;
        private System.Windows.Forms.Button btnClosed;
        private System.Windows.Forms.Label LBLMASTERID;
    }
}