namespace garment_erp2.HRMS_PROJECT.Report_Section
{
    partial class GetPass_Report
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnPrint = new System.Windows.Forms.Button();
            this.chkFrom = new System.Windows.Forms.CheckBox();
            this.txtsearchempid = new System.Windows.Forms.TextBox();
            this.chksearchempid = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.gvsummary = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSearchDisiplinaryReport = new System.Windows.Forms.Button();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.gvEmpList = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsummary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvEmpList)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.BackgroundImage = global::garment_erp2.Properties.Resources.whatupp;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.gvEmpList);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1287, 619);
            this.panel1.TabIndex = 11;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.btnPrint);
            this.panel2.Controls.Add(this.chkFrom);
            this.panel2.Controls.Add(this.txtsearchempid);
            this.panel2.Controls.Add(this.chksearchempid);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.gvsummary);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.btnSearchDisiplinaryReport);
            this.panel2.Controls.Add(this.dtpFrom);
            this.panel2.Controls.Add(this.dtpTo);
            this.panel2.Location = new System.Drawing.Point(19, 35);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1255, 195);
            this.panel2.TabIndex = 482;
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnPrint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPrint.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.ForeColor = System.Drawing.Color.Black;
            this.btnPrint.Location = new System.Drawing.Point(564, 68);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(87, 70);
            this.btnPrint.TabIndex = 503;
            this.btnPrint.Text = "&Print";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // chkFrom
            // 
            this.chkFrom.AutoSize = true;
            this.chkFrom.Location = new System.Drawing.Point(10, 24);
            this.chkFrom.Name = "chkFrom";
            this.chkFrom.Size = new System.Drawing.Size(55, 17);
            this.chkFrom.TabIndex = 502;
            this.chkFrom.Text = "From :";
            this.chkFrom.UseVisualStyleBackColor = true;
            this.chkFrom.CheckedChanged += new System.EventHandler(this.chkFrom_CheckedChanged);
            // 
            // txtsearchempid
            // 
            this.txtsearchempid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsearchempid.Location = new System.Drawing.Point(116, 68);
            this.txtsearchempid.Name = "txtsearchempid";
            this.txtsearchempid.Size = new System.Drawing.Size(236, 20);
            this.txtsearchempid.TabIndex = 494;
            // 
            // chksearchempid
            // 
            this.chksearchempid.AutoSize = true;
            this.chksearchempid.Location = new System.Drawing.Point(10, 69);
            this.chksearchempid.Name = "chksearchempid";
            this.chksearchempid.Size = new System.Drawing.Size(104, 17);
            this.chksearchempid.TabIndex = 501;
            this.chksearchempid.Text = "Search Emp ID :";
            this.chksearchempid.UseVisualStyleBackColor = true;
            this.chksearchempid.CheckedChanged += new System.EventHandler(this.chksearchempid_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(681, 4);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(193, 17);
            this.label3.TabIndex = 485;
            this.label3.Text = "FACTORY WISE SUMMARY ::";
            // 
            // gvsummary
            // 
            this.gvsummary.AllowUserToAddRows = false;
            this.gvsummary.AllowUserToDeleteRows = false;
            this.gvsummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvsummary.Location = new System.Drawing.Point(681, 24);
            this.gvsummary.Name = "gvsummary";
            this.gvsummary.ReadOnly = true;
            this.gvsummary.Size = new System.Drawing.Size(558, 164);
            this.gvsummary.TabIndex = 484;
            this.gvsummary.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvsummary_RowPostPaint);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(370, 24);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 17);
            this.label2.TabIndex = 482;
            this.label2.Text = "TO : ";
            // 
            // btnSearchDisiplinaryReport
            // 
            this.btnSearchDisiplinaryReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSearchDisiplinaryReport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSearchDisiplinaryReport.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSearchDisiplinaryReport.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchDisiplinaryReport.ForeColor = System.Drawing.Color.Black;
            this.btnSearchDisiplinaryReport.Location = new System.Drawing.Point(415, 69);
            this.btnSearchDisiplinaryReport.Name = "btnSearchDisiplinaryReport";
            this.btnSearchDisiplinaryReport.Size = new System.Drawing.Size(143, 70);
            this.btnSearchDisiplinaryReport.TabIndex = 450;
            this.btnSearchDisiplinaryReport.Text = "&SEARCH REPORT";
            this.btnSearchDisiplinaryReport.UseVisualStyleBackColor = false;
            this.btnSearchDisiplinaryReport.Click += new System.EventHandler(this.btnSearchDisiplinaryReport_Click);
            // 
            // dtpFrom
            // 
            this.dtpFrom.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFrom.Location = new System.Drawing.Point(116, 24);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(236, 26);
            this.dtpFrom.TabIndex = 481;
            // 
            // dtpTo
            // 
            this.dtpTo.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTo.Location = new System.Drawing.Point(415, 24);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(236, 26);
            this.dtpTo.TabIndex = 464;
            // 
            // gvEmpList
            // 
            this.gvEmpList.AllowUserToAddRows = false;
            this.gvEmpList.AllowUserToDeleteRows = false;
            this.gvEmpList.BackgroundColor = System.Drawing.SystemColors.ControlDark;
            this.gvEmpList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvEmpList.Location = new System.Drawing.Point(18, 236);
            this.gvEmpList.Name = "gvEmpList";
            this.gvEmpList.Size = new System.Drawing.Size(1256, 368);
            this.gvEmpList.TabIndex = 459;
            this.gvEmpList.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvEmpList_RowPostPaint);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(486, 8);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(287, 24);
            this.label5.TabIndex = 411;
            this.label5.Text = "EMPLOYEE GET PASS REPORT";
            // 
            // GetPass_Report
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1287, 619);
            this.Controls.Add(this.panel1);
            this.Name = "GetPass_Report";
            this.Text = "GetPass_Report";
            this.Load += new System.EventHandler(this.GetPass_Report_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsummary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvEmpList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.CheckBox chkFrom;
        private System.Windows.Forms.TextBox txtsearchempid;
        private System.Windows.Forms.CheckBox chksearchempid;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView gvsummary;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSearchDisiplinaryReport;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.DataGridView gvEmpList;
        private System.Windows.Forms.Label label5;
    }
}