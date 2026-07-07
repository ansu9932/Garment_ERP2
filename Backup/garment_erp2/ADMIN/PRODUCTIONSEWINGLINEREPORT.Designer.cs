namespace garment_erp2.ADMIN
{
    partial class PRODUCTIONSEWINGLINEREPORT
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.gvproductreport = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.GVSEWINGLINE = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.panel7 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpdate = new System.Windows.Forms.DateTimePicker();
            this.gvsummary_production = new System.Windows.Forms.DataGridView();
            this.chkfrom = new System.Windows.Forms.CheckBox();
            this.button7 = new System.Windows.Forms.Button();
            this.panel10 = new System.Windows.Forms.Panel();
            this.btnmasterSearch = new System.Windows.Forms.Button();
            this.label16 = new System.Windows.Forms.Label();
            this.dtpmasterto = new System.Windows.Forms.DateTimePicker();
            this.dtpmasterfrom = new System.Windows.Forms.DateTimePicker();
            this.panel1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvproductreport)).BeginInit();
            this.tabPage2.SuspendLayout();
            this.panel7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsummary_production)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.tabControl1);
            this.panel1.Controls.Add(this.panel7);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1362, 679);
            this.panel1.TabIndex = 2;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(11, 140);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1342, 528);
            this.tabControl1.TabIndex = 289;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.tabPage1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage1.Controls.Add(this.gvproductreport);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1334, 502);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "SEWING LINE DETAILS";
            // 
            // gvproductreport
            // 
            this.gvproductreport.AllowUserToAddRows = false;
            this.gvproductreport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvproductreport.DefaultCellStyle = dataGridViewCellStyle1;
            this.gvproductreport.Location = new System.Drawing.Point(6, 3);
            this.gvproductreport.Name = "gvproductreport";
            this.gvproductreport.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.gvproductreport.RowHeadersWidth = 70;
            this.gvproductreport.Size = new System.Drawing.Size(1332, 415);
            this.gvproductreport.TabIndex = 287;
            this.gvproductreport.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvproductreport_RowPostPaint);
            // 
            // tabPage2
            // 
            this.tabPage2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage2.Controls.Add(this.GVSEWINGLINE);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1334, 502);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "SEWING LINE GRAPH";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // GVSEWINGLINE
            // 
            this.GVSEWINGLINE.ActiveViewIndex = -1;
            this.GVSEWINGLINE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.GVSEWINGLINE.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GVSEWINGLINE.Location = new System.Drawing.Point(3, 3);
            this.GVSEWINGLINE.Name = "GVSEWINGLINE";
            this.GVSEWINGLINE.SelectionFormula = "";
            this.GVSEWINGLINE.Size = new System.Drawing.Size(1326, 494);
            this.GVSEWINGLINE.TabIndex = 17;
            this.GVSEWINGLINE.ViewTimeSelectionFormula = "";
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.panel7.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel7.Controls.Add(this.label1);
            this.panel7.Controls.Add(this.dtpdate);
            this.panel7.Controls.Add(this.gvsummary_production);
            this.panel7.Controls.Add(this.chkfrom);
            this.panel7.Controls.Add(this.button7);
            this.panel7.Controls.Add(this.panel10);
            this.panel7.Controls.Add(this.btnmasterSearch);
            this.panel7.Controls.Add(this.label16);
            this.panel7.Controls.Add(this.dtpmasterto);
            this.panel7.Controls.Add(this.dtpmasterfrom);
            this.panel7.Location = new System.Drawing.Point(12, 3);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(1353, 136);
            this.panel7.TabIndex = 288;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 15);
            this.label1.TabIndex = 325;
            this.label1.Text = "DATE :";
            // 
            // dtpdate
            // 
            this.dtpdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpdate.Location = new System.Drawing.Point(59, 7);
            this.dtpdate.Name = "dtpdate";
            this.dtpdate.Size = new System.Drawing.Size(123, 20);
            this.dtpdate.TabIndex = 324;
            this.dtpdate.CloseUp += new System.EventHandler(this.dtpdate_CloseUp);
            // 
            // gvsummary_production
            // 
            this.gvsummary_production.AllowUserToAddRows = false;
            this.gvsummary_production.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvsummary_production.Location = new System.Drawing.Point(406, 3);
            this.gvsummary_production.Name = "gvsummary_production";
            this.gvsummary_production.ReadOnly = true;
            this.gvsummary_production.Size = new System.Drawing.Size(940, 126);
            this.gvsummary_production.TabIndex = 323;
            this.gvsummary_production.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvsummary_production_RowPostPaint);
            // 
            // chkfrom
            // 
            this.chkfrom.AutoSize = true;
            this.chkfrom.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkfrom.Location = new System.Drawing.Point(1, 46);
            this.chkfrom.Name = "chkfrom";
            this.chkfrom.Size = new System.Drawing.Size(65, 19);
            this.chkfrom.TabIndex = 315;
            this.chkfrom.Text = "FROM:";
            this.chkfrom.UseVisualStyleBackColor = true;
            // 
            // button7
            // 
            this.button7.BackColor = System.Drawing.Color.Teal;
            this.button7.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button7.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button7.ForeColor = System.Drawing.Color.White;
            this.button7.Location = new System.Drawing.Point(247, 3);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(137, 32);
            this.button7.TabIndex = 313;
            this.button7.Text = "&Export To Excel";
            this.button7.UseVisualStyleBackColor = false;
            // 
            // panel10
            // 
            this.panel10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel10.ForeColor = System.Drawing.Color.Yellow;
            this.panel10.Location = new System.Drawing.Point(391, -2);
            this.panel10.Name = "panel10";
            this.panel10.Size = new System.Drawing.Size(8, 136);
            this.panel10.TabIndex = 2;
            // 
            // btnmasterSearch
            // 
            this.btnmasterSearch.BackColor = System.Drawing.Color.Teal;
            this.btnmasterSearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnmasterSearch.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnmasterSearch.ForeColor = System.Drawing.Color.White;
            this.btnmasterSearch.Location = new System.Drawing.Point(247, 46);
            this.btnmasterSearch.Name = "btnmasterSearch";
            this.btnmasterSearch.Size = new System.Drawing.Size(137, 28);
            this.btnmasterSearch.TabIndex = 266;
            this.btnmasterSearch.Text = "&Search";
            this.btnmasterSearch.UseVisualStyleBackColor = false;
            this.btnmasterSearch.Click += new System.EventHandler(this.btnmasterSearch_Click);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(24, 78);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(29, 15);
            this.label16.TabIndex = 255;
            this.label16.Text = "TO:";
            // 
            // dtpmasterto
            // 
            this.dtpmasterto.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpmasterto.Location = new System.Drawing.Point(72, 78);
            this.dtpmasterto.Name = "dtpmasterto";
            this.dtpmasterto.Size = new System.Drawing.Size(96, 20);
            this.dtpmasterto.TabIndex = 248;
            // 
            // dtpmasterfrom
            // 
            this.dtpmasterfrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpmasterfrom.Location = new System.Drawing.Point(72, 46);
            this.dtpmasterfrom.Name = "dtpmasterfrom";
            this.dtpmasterfrom.Size = new System.Drawing.Size(102, 20);
            this.dtpmasterfrom.TabIndex = 247;
            // 
            // PRODUCTIONSEWINGLINEREPORT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1362, 679);
            this.Controls.Add(this.panel1);
            this.Name = "PRODUCTIONSEWINGLINEREPORT";
            this.Text = "PRODUCTIONSEWINGLINEREPORT";
            this.Load += new System.EventHandler(this.PRODUCTIONSEWINGLINEREPORT_Load);
            this.panel1.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvproductreport)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsummary_production)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpdate;
        private System.Windows.Forms.DataGridView gvsummary_production;
        private System.Windows.Forms.CheckBox chkfrom;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Panel panel10;
        private System.Windows.Forms.Button btnmasterSearch;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.DateTimePicker dtpmasterto;
        private System.Windows.Forms.DateTimePicker dtpmasterfrom;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.DataGridView gvproductreport;
        private System.Windows.Forms.TabPage tabPage2;
        private CrystalDecisions.Windows.Forms.CrystalReportViewer GVSEWINGLINE;
    }
}