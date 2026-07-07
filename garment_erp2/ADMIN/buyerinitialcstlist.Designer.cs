namespace garment_erp2.ADMIN
{
    partial class buyerinitialcstlist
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle14 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle13 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.CHKETFNO = new System.Windows.Forms.CheckBox();
            this._txtetfno = new System.Windows.Forms.TextBox();
            this.TXTBRANDNAME = new System.Windows.Forms.ComboBox();
            this.CHKBRANDNAME = new System.Windows.Forms.CheckBox();
            this.CHKSEASON = new System.Windows.Forms.CheckBox();
            this.ddlSeason = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnExportToExcel = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.gvorderchart = new System.Windows.Forms.DataGridView();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvorderchart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.tabControl1);
            this.panel1.Controls.Add(this.btnSearch);
            this.panel1.Controls.Add(this.CHKSEASON);
            this.panel1.Controls.Add(this.ddlSeason);
            this.panel1.Controls.Add(this.CHKBRANDNAME);
            this.panel1.Controls.Add(this.TXTBRANDNAME);
            this.panel1.Controls.Add(this.CHKETFNO);
            this.panel1.Controls.Add(this._txtetfno);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1273, 573);
            this.panel1.TabIndex = 0;
            // 
            // CHKETFNO
            // 
            this.CHKETFNO.AutoSize = true;
            this.CHKETFNO.Location = new System.Drawing.Point(13, 10);
            this.CHKETFNO.Name = "CHKETFNO";
            this.CHKETFNO.Size = new System.Drawing.Size(68, 17);
            this.CHKETFNO.TabIndex = 474;
            this.CHKETFNO.Text = "ETF NO ";
            this.CHKETFNO.UseVisualStyleBackColor = true;
            this.CHKETFNO.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // _txtetfno
            // 
            this._txtetfno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtetfno.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtetfno.Location = new System.Drawing.Point(13, 33);
            this._txtetfno.Name = "_txtetfno";
            this._txtetfno.Size = new System.Drawing.Size(155, 23);
            this._txtetfno.TabIndex = 472;
            this._txtetfno.Text = "0";
            this._txtetfno.KeyDown += new System.Windows.Forms.KeyEventHandler(this._txtetfno_KeyDown);
            // 
            // TXTBRANDNAME
            // 
            this.TXTBRANDNAME.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.TXTBRANDNAME.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.TXTBRANDNAME.FormattingEnabled = true;
            this.TXTBRANDNAME.Items.AddRange(new object[] {
            "DEVELOPMENT",
            "FABRIC ENQUIRY",
            "BOOKING ENQUIRY",
            "QUERY COSTING"});
            this.TXTBRANDNAME.Location = new System.Drawing.Point(204, 35);
            this.TXTBRANDNAME.Name = "TXTBRANDNAME";
            this.TXTBRANDNAME.Size = new System.Drawing.Size(303, 21);
            this.TXTBRANDNAME.TabIndex = 549;
            // 
            // CHKBRANDNAME
            // 
            this.CHKBRANDNAME.AutoSize = true;
            this.CHKBRANDNAME.Location = new System.Drawing.Point(204, 9);
            this.CHKBRANDNAME.Name = "CHKBRANDNAME";
            this.CHKBRANDNAME.Size = new System.Drawing.Size(104, 17);
            this.CHKBRANDNAME.TabIndex = 550;
            this.CHKBRANDNAME.Text = "BRAND NAME :";
            this.CHKBRANDNAME.UseVisualStyleBackColor = true;
            this.CHKBRANDNAME.CheckedChanged += new System.EventHandler(this.CHKBRANDNAME_CheckedChanged);
            // 
            // CHKSEASON
            // 
            this.CHKSEASON.AutoSize = true;
            this.CHKSEASON.Location = new System.Drawing.Point(532, 10);
            this.CHKSEASON.Name = "CHKSEASON";
            this.CHKSEASON.Size = new System.Drawing.Size(73, 17);
            this.CHKSEASON.TabIndex = 552;
            this.CHKSEASON.Text = "SEASON ";
            this.CHKSEASON.UseVisualStyleBackColor = true;
            this.CHKSEASON.CheckedChanged += new System.EventHandler(this.CHKSEASON_CheckedChanged);
            // 
            // ddlSeason
            // 
            this.ddlSeason.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlSeason.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.ddlSeason.FormattingEnabled = true;
            this.ddlSeason.Items.AddRange(new object[] {
            "DEVELOPMENT",
            "FABRIC ENQUIRY",
            "BOOKING ENQUIRY",
            "QUERY COSTING"});
            this.ddlSeason.Location = new System.Drawing.Point(532, 36);
            this.ddlSeason.Name = "ddlSeason";
            this.ddlSeason.Size = new System.Drawing.Size(160, 21);
            this.ddlSeason.TabIndex = 551;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnSearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSearch.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnSearch.Location = new System.Drawing.Point(738, 28);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(233, 32);
            this.btnSearch.TabIndex = 553;
            this.btnSearch.Text = "&SEARCH ";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnExportToExcel
            // 
            this.btnExportToExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnExportToExcel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnExportToExcel.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnExportToExcel.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportToExcel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnExportToExcel.Location = new System.Drawing.Point(6, 3);
            this.btnExportToExcel.Name = "btnExportToExcel";
            this.btnExportToExcel.Size = new System.Drawing.Size(248, 32);
            this.btnExportToExcel.TabIndex = 554;
            this.btnExportToExcel.Text = "&EXPORT TO EXCEL";
            this.btnExportToExcel.UseVisualStyleBackColor = false;
            this.btnExportToExcel.Click += new System.EventHandler(this.btnExportToExcel_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(13, 62);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1259, 510);
            this.tabControl1.TabIndex = 555;
            // 
            // tabPage1
            // 
            this.tabPage1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage1.Controls.Add(this.gvorderchart);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1251, 484);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "INITIAL CST lIST";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage2.Controls.Add(this.dataGridView1);
            this.tabPage2.Controls.Add(this.btnExportToExcel);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1251, 484);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "CST LIST (EXPORT TO EXCEL)";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // gvorderchart
            // 
            this.gvorderchart.AllowUserToAddRows = false;
            this.gvorderchart.AllowUserToOrderColumns = true;
            this.gvorderchart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle14.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle14.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle14.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle14.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle14.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle14.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle14.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvorderchart.DefaultCellStyle = dataGridViewCellStyle14;
            this.gvorderchart.Location = new System.Drawing.Point(1, 3);
            this.gvorderchart.Name = "gvorderchart";
            this.gvorderchart.Size = new System.Drawing.Size(1249, 478);
            this.gvorderchart.TabIndex = 472;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle13.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle13.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle13.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle13.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle13.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle13.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle13.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle13;
            this.dataGridView1.Location = new System.Drawing.Point(6, 41);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1249, 421);
            this.dataGridView1.TabIndex = 555;
            // 
            // buyerinitialcstlist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1273, 573);
            this.Controls.Add(this.panel1);
            this.Name = "buyerinitialcstlist";
            this.Text = "INITIAL CST LIST";
            this.Load += new System.EventHandler(this.buyerinitialcstlist_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvorderchart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox _txtetfno;
        private System.Windows.Forms.CheckBox CHKETFNO;
        private System.Windows.Forms.CheckBox CHKBRANDNAME;
        private System.Windows.Forms.ComboBox TXTBRANDNAME;
        private System.Windows.Forms.CheckBox CHKSEASON;
        private System.Windows.Forms.ComboBox ddlSeason;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnExportToExcel;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.DataGridView gvorderchart;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}