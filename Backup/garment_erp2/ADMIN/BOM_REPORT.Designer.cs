namespace garment_erp2.ADMIN
{
    partial class BOM_REPORT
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle22 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle23 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle24 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel2 = new System.Windows.Forms.Panel();
            this.chkyear = new System.Windows.Forms.CheckBox();
            this.ddlyear = new System.Windows.Forms.ComboBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.gvsummaryreport = new System.Windows.Forms.DataGridView();
            this.ddlbookno = new System.Windows.Forms.ComboBox();
            this.chkwk = new System.Windows.Forms.CheckBox();
            this.ddlselectmonth = new System.Windows.Forms.ComboBox();
            this.chkmonth = new System.Windows.Forms.CheckBox();
            this.ddlseason = new System.Windows.Forms.ComboBox();
            this.chksn = new System.Windows.Forms.CheckBox();
            this.btnsearch1 = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label11 = new System.Windows.Forms.Label();
            this.chkpln = new System.Windows.Forms.CheckBox();
            this.dptto = new System.Windows.Forms.DateTimePicker();
            this.dptfrom = new System.Windows.Forms.DateTimePicker();
            this.chkbrnd = new System.Windows.Forms.CheckBox();
            this.ddlbrandname = new System.Windows.Forms.ComboBox();
            this.chkmer = new System.Windows.Forms.CheckBox();
            this.ddlmerch = new System.Windows.Forms.ComboBox();
            this.gvpomasterchart = new System.Windows.Forms.DataGridView();
            this.PNLSECTION = new System.Windows.Forms.Panel();
            this.LBLHEADER = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.GVSECTION = new System.Windows.Forms.DataGridView();
            this.panel2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsummaryreport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvpomasterchart)).BeginInit();
            this.PNLSECTION.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVSECTION)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.chkyear);
            this.panel2.Controls.Add(this.ddlyear);
            this.panel2.Controls.Add(this.groupBox2);
            this.panel2.Controls.Add(this.ddlbookno);
            this.panel2.Controls.Add(this.chkwk);
            this.panel2.Controls.Add(this.ddlselectmonth);
            this.panel2.Controls.Add(this.chkmonth);
            this.panel2.Controls.Add(this.ddlseason);
            this.panel2.Controls.Add(this.chksn);
            this.panel2.Controls.Add(this.btnsearch1);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.chkpln);
            this.panel2.Controls.Add(this.dptto);
            this.panel2.Controls.Add(this.dptfrom);
            this.panel2.Controls.Add(this.chkbrnd);
            this.panel2.Controls.Add(this.ddlbrandname);
            this.panel2.Controls.Add(this.chkmer);
            this.panel2.Controls.Add(this.ddlmerch);
            this.panel2.Location = new System.Drawing.Point(2, 5);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1352, 218);
            this.panel2.TabIndex = 2;
            // 
            // chkyear
            // 
            this.chkyear.AutoSize = true;
            this.chkyear.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkyear.Location = new System.Drawing.Point(6, 4);
            this.chkyear.Name = "chkyear";
            this.chkyear.Size = new System.Drawing.Size(62, 19);
            this.chkyear.TabIndex = 273;
            this.chkyear.Text = "YEAR:";
            this.chkyear.UseVisualStyleBackColor = true;
            this.chkyear.CheckedChanged += new System.EventHandler(this.chkyear_CheckedChanged);
            // 
            // ddlyear
            // 
            this.ddlyear.FormattingEnabled = true;
            this.ddlyear.Location = new System.Drawing.Point(140, 5);
            this.ddlyear.Name = "ddlyear";
            this.ddlyear.Size = new System.Drawing.Size(248, 21);
            this.ddlyear.TabIndex = 272;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.gvsummaryreport);
            this.groupBox2.Location = new System.Drawing.Point(509, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(703, 214);
            this.groupBox2.TabIndex = 271;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "BRAND WISE QTY";
            // 
            // gvsummaryreport
            // 
            this.gvsummaryreport.AllowUserToAddRows = false;
            this.gvsummaryreport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle22.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle22.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle22.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle22.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle22.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle22.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle22.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvsummaryreport.DefaultCellStyle = dataGridViewCellStyle22;
            this.gvsummaryreport.Location = new System.Drawing.Point(6, 17);
            this.gvsummaryreport.Name = "gvsummaryreport";
            this.gvsummaryreport.Size = new System.Drawing.Size(691, 188);
            this.gvsummaryreport.TabIndex = 2;
            this.gvsummaryreport.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvsummaryreport_RowPostPaint);
            // 
            // ddlbookno
            // 
            this.ddlbookno.FormattingEnabled = true;
            this.ddlbookno.Location = new System.Drawing.Point(140, 150);
            this.ddlbookno.Name = "ddlbookno";
            this.ddlbookno.Size = new System.Drawing.Size(248, 21);
            this.ddlbookno.TabIndex = 270;
            // 
            // chkwk
            // 
            this.chkwk.AutoSize = true;
            this.chkwk.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkwk.Location = new System.Drawing.Point(6, 148);
            this.chkwk.Name = "chkwk";
            this.chkwk.Size = new System.Drawing.Size(82, 19);
            this.chkwk.TabIndex = 269;
            this.chkwk.Text = "BOOKNO:";
            this.chkwk.UseVisualStyleBackColor = true;
            this.chkwk.CheckedChanged += new System.EventHandler(this.chkwk_CheckedChanged);
            // 
            // ddlselectmonth
            // 
            this.ddlselectmonth.FormattingEnabled = true;
            this.ddlselectmonth.Location = new System.Drawing.Point(140, 118);
            this.ddlselectmonth.Name = "ddlselectmonth";
            this.ddlselectmonth.Size = new System.Drawing.Size(248, 21);
            this.ddlselectmonth.TabIndex = 268;
            // 
            // chkmonth
            // 
            this.chkmonth.AutoSize = true;
            this.chkmonth.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkmonth.Location = new System.Drawing.Point(6, 116);
            this.chkmonth.Name = "chkmonth";
            this.chkmonth.Size = new System.Drawing.Size(120, 19);
            this.chkmonth.TabIndex = 267;
            this.chkmonth.Text = "SELECT MONTH";
            this.chkmonth.UseVisualStyleBackColor = true;
            // 
            // ddlseason
            // 
            this.ddlseason.FormattingEnabled = true;
            this.ddlseason.Location = new System.Drawing.Point(140, 89);
            this.ddlseason.Name = "ddlseason";
            this.ddlseason.Size = new System.Drawing.Size(248, 21);
            this.ddlseason.TabIndex = 245;
            // 
            // chksn
            // 
            this.chksn.AutoSize = true;
            this.chksn.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chksn.Location = new System.Drawing.Point(6, 89);
            this.chksn.Name = "chksn";
            this.chksn.Size = new System.Drawing.Size(78, 19);
            this.chksn.TabIndex = 246;
            this.chksn.Text = "SEASON:";
            this.chksn.UseVisualStyleBackColor = true;
            // 
            // btnsearch1
            // 
            this.btnsearch1.BackColor = System.Drawing.Color.Teal;
            this.btnsearch1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsearch1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearch1.ForeColor = System.Drawing.Color.White;
            this.btnsearch1.Location = new System.Drawing.Point(398, 177);
            this.btnsearch1.Name = "btnsearch1";
            this.btnsearch1.Size = new System.Drawing.Size(68, 28);
            this.btnsearch1.TabIndex = 266;
            this.btnsearch1.Text = "&Search";
            this.btnsearch1.UseVisualStyleBackColor = false;
            this.btnsearch1.Click += new System.EventHandler(this.btnsearch1_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.ForeColor = System.Drawing.Color.Yellow;
            this.panel3.Location = new System.Drawing.Point(494, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(9, 216);
            this.panel3.TabIndex = 1;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(248, 179);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(29, 15);
            this.label11.TabIndex = 255;
            this.label11.Text = "TO:";
            // 
            // chkpln
            // 
            this.chkpln.AutoSize = true;
            this.chkpln.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkpln.Location = new System.Drawing.Point(6, 179);
            this.chkpln.Name = "chkpln";
            this.chkpln.Size = new System.Drawing.Size(128, 19);
            this.chkpln.TabIndex = 247;
            this.chkpln.Text = "PLANNING DATE:";
            this.chkpln.UseVisualStyleBackColor = true;
            this.chkpln.CheckedChanged += new System.EventHandler(this.chkpln_CheckedChanged_1);
            // 
            // dptto
            // 
            this.dptto.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dptto.Location = new System.Drawing.Point(292, 179);
            this.dptto.Name = "dptto";
            this.dptto.Size = new System.Drawing.Size(91, 20);
            this.dptto.TabIndex = 248;
            // 
            // dptfrom
            // 
            this.dptfrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dptfrom.Location = new System.Drawing.Point(140, 179);
            this.dptfrom.Name = "dptfrom";
            this.dptfrom.Size = new System.Drawing.Size(102, 20);
            this.dptfrom.TabIndex = 247;
            // 
            // chkbrnd
            // 
            this.chkbrnd.AutoSize = true;
            this.chkbrnd.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkbrnd.Location = new System.Drawing.Point(6, 59);
            this.chkbrnd.Name = "chkbrnd";
            this.chkbrnd.Size = new System.Drawing.Size(117, 19);
            this.chkbrnd.TabIndex = 246;
            this.chkbrnd.Text = "BRAND NAME :";
            this.chkbrnd.UseVisualStyleBackColor = true;
            this.chkbrnd.CheckedChanged += new System.EventHandler(this.chkbrnd_CheckedChanged);
            // 
            // ddlbrandname
            // 
            this.ddlbrandname.FormattingEnabled = true;
            this.ddlbrandname.Location = new System.Drawing.Point(140, 59);
            this.ddlbrandname.Name = "ddlbrandname";
            this.ddlbrandname.Size = new System.Drawing.Size(248, 21);
            this.ddlbrandname.TabIndex = 245;
            // 
            // chkmer
            // 
            this.chkmer.AutoSize = true;
            this.chkmer.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkmer.Location = new System.Drawing.Point(6, 28);
            this.chkmer.Name = "chkmer";
            this.chkmer.Size = new System.Drawing.Size(73, 19);
            this.chkmer.TabIndex = 244;
            this.chkmer.Text = "MERCH.";
            this.chkmer.UseVisualStyleBackColor = true;
            this.chkmer.CheckedChanged += new System.EventHandler(this.chkmer_CheckedChanged);
            // 
            // ddlmerch
            // 
            this.ddlmerch.FormattingEnabled = true;
            this.ddlmerch.Location = new System.Drawing.Point(140, 29);
            this.ddlmerch.Name = "ddlmerch";
            this.ddlmerch.Size = new System.Drawing.Size(248, 21);
            this.ddlmerch.TabIndex = 243;
            this.ddlmerch.SelectedIndexChanged += new System.EventHandler(this.ddlmerch_SelectedIndexChanged);
            // 
            // gvpomasterchart
            // 
            this.gvpomasterchart.AllowUserToAddRows = false;
            dataGridViewCellStyle23.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle23.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle23.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle23.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle23.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle23.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle23.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvpomasterchart.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle23;
            this.gvpomasterchart.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle24.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle24.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle24.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle24.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle24.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle24.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle24.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvpomasterchart.DefaultCellStyle = dataGridViewCellStyle24;
            this.gvpomasterchart.Location = new System.Drawing.Point(2, 229);
            this.gvpomasterchart.Name = "gvpomasterchart";
            this.gvpomasterchart.RowTemplate.DefaultCellStyle.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gvpomasterchart.Size = new System.Drawing.Size(1352, 459);
            this.gvpomasterchart.TabIndex = 3;
            this.gvpomasterchart.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.gvpomasterchart_RowPrePaint);
            this.gvpomasterchart.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvpomasterchart_RowPostPaint);
            this.gvpomasterchart.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvpomasterchart_CellClick);
            // 
            // PNLSECTION
            // 
            this.PNLSECTION.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.PNLSECTION.Controls.Add(this.GVSECTION);
            this.PNLSECTION.Controls.Add(this.button1);
            this.PNLSECTION.Controls.Add(this.LBLHEADER);
            this.PNLSECTION.Location = new System.Drawing.Point(43, 241);
            this.PNLSECTION.Name = "PNLSECTION";
            this.PNLSECTION.Size = new System.Drawing.Size(1283, 439);
            this.PNLSECTION.TabIndex = 4;
            this.PNLSECTION.Visible = false;
            // 
            // LBLHEADER
            // 
            this.LBLHEADER.AutoSize = true;
            this.LBLHEADER.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.LBLHEADER.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLHEADER.ForeColor = System.Drawing.Color.White;
            this.LBLHEADER.Location = new System.Drawing.Point(410, 13);
            this.LBLHEADER.Name = "LBLHEADER";
            this.LBLHEADER.Size = new System.Drawing.Size(29, 15);
            this.LBLHEADER.TabIndex = 274;
            this.LBLHEADER.Text = "TO:";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Teal;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(1191, 13);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(68, 28);
            this.button1.TabIndex = 274;
            this.button1.Text = "&CLOSE";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // GVSECTION
            // 
            this.GVSECTION.AllowUserToAddRows = false;
            this.GVSECTION.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVSECTION.Location = new System.Drawing.Point(8, 44);
            this.GVSECTION.Name = "GVSECTION";
            this.GVSECTION.Size = new System.Drawing.Size(1251, 350);
            this.GVSECTION.TabIndex = 275;
            this.GVSECTION.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.GVSECTION_RowPrePaint);
            this.GVSECTION.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GVSECTION_RowPostPaint);
            // 
            // BOM_REPORT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1366, 692);
            this.Controls.Add(this.PNLSECTION);
            this.Controls.Add(this.gvpomasterchart);
            this.Controls.Add(this.panel2);
            this.Name = "BOM_REPORT";
            this.Text = "BOM_REPORT";
            this.Load += new System.EventHandler(this.BOM_REPORT_Load);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvsummaryreport)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvpomasterchart)).EndInit();
            this.PNLSECTION.ResumeLayout(false);
            this.PNLSECTION.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVSECTION)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView gvsummaryreport;
        private System.Windows.Forms.ComboBox ddlbookno;
        private System.Windows.Forms.CheckBox chkwk;
        private System.Windows.Forms.ComboBox ddlselectmonth;
        private System.Windows.Forms.CheckBox chkmonth;
        private System.Windows.Forms.ComboBox ddlseason;
        private System.Windows.Forms.CheckBox chksn;
        private System.Windows.Forms.Button btnsearch1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.CheckBox chkpln;
        private System.Windows.Forms.DateTimePicker dptto;
        private System.Windows.Forms.DateTimePicker dptfrom;
        private System.Windows.Forms.CheckBox chkbrnd;
        private System.Windows.Forms.ComboBox ddlbrandname;
        private System.Windows.Forms.CheckBox chkmer;
        private System.Windows.Forms.ComboBox ddlmerch;
        private System.Windows.Forms.DataGridView gvpomasterchart;
        private System.Windows.Forms.CheckBox chkyear;
        private System.Windows.Forms.ComboBox ddlyear;
        private System.Windows.Forms.Panel PNLSECTION;
        private System.Windows.Forms.DataGridView GVSECTION;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label LBLHEADER;
    }
}