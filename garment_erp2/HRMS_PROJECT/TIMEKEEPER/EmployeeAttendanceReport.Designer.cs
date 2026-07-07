namespace garment_erp2.HRMS_PROJECT.TIMEKEEPER
{
    partial class EmployeeAttendanceReport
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblcnt = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.button4 = new System.Windows.Forms.Button();
            this.btnSummary = new System.Windows.Forms.Button();
            this._txtSearchMinute = new System.Windows.Forms.TextBox();
            this.chkSearchMinute = new System.Windows.Forms.CheckBox();
            this.button3 = new System.Windows.Forms.Button();
            this.chkPrint = new System.Windows.Forms.CheckBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.chksearchempid = new System.Windows.Forms.CheckBox();
            this.pnlsearchempid = new System.Windows.Forms.Panel();
            this.txtsearchempid = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.RBTALLFCY = new System.Windows.Forms.RadioButton();
            this.RBTUGF = new System.Windows.Forms.RadioButton();
            this.RBTEURO = new System.Windows.Forms.RadioButton();
            this.btnReport = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.rbtall = new System.Windows.Forms.RadioButton();
            this.rbtabsent = new System.Windows.Forms.RadioButton();
            this.rbtpresent = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSearchEmployee = new System.Windows.Forms.Button();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.gvEmpList = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.pnlsearchempid.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvEmpList)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.lblcnt);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.gvEmpList);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1310, 592);
            this.panel1.TabIndex = 10;
            // 
            // panel4
            // 
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.Location = new System.Drawing.Point(426, 37);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(2, 176);
            this.panel4.TabIndex = 487;
            // 
            // lblcnt
            // 
            this.lblcnt.AutoSize = true;
            this.lblcnt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblcnt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcnt.Location = new System.Drawing.Point(426, 8);
            this.lblcnt.Name = "lblcnt";
            this.lblcnt.Size = new System.Drawing.Size(57, 17);
            this.lblcnt.TabIndex = 483;
            this.lblcnt.Text = "FROM :";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.button4);
            this.panel2.Controls.Add(this.btnSummary);
            this.panel2.Controls.Add(this._txtSearchMinute);
            this.panel2.Controls.Add(this.chkSearchMinute);
            this.panel2.Controls.Add(this.button3);
            this.panel2.Controls.Add(this.chkPrint);
            this.panel2.Controls.Add(this.button2);
            this.panel2.Controls.Add(this.button1);
            this.panel2.Controls.Add(this.chksearchempid);
            this.panel2.Controls.Add(this.pnlsearchempid);
            this.panel2.Controls.Add(this.panel6);
            this.panel2.Controls.Add(this.btnReport);
            this.panel2.Controls.Add(this.btnPrint);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.btnSearchEmployee);
            this.panel2.Controls.Add(this.dtpFrom);
            this.panel2.Controls.Add(this.dtpTo);
            this.panel2.Location = new System.Drawing.Point(17, 37);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1280, 176);
            this.panel2.TabIndex = 482;
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button4.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button4.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.Black;
            this.button4.Location = new System.Drawing.Point(787, 56);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(180, 46);
            this.button4.TabIndex = 507;
            this.button4.Text = "&Over Time";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // btnSummary
            // 
            this.btnSummary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSummary.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSummary.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSummary.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSummary.ForeColor = System.Drawing.Color.Black;
            this.btnSummary.Location = new System.Drawing.Point(1090, 47);
            this.btnSummary.Name = "btnSummary";
            this.btnSummary.Size = new System.Drawing.Size(185, 46);
            this.btnSummary.TabIndex = 506;
            this.btnSummary.Text = "&Summary Each Employee";
            this.btnSummary.UseVisualStyleBackColor = false;
            this.btnSummary.Click += new System.EventHandler(this.btnSummary_Click);
            // 
            // _txtSearchMinute
            // 
            this._txtSearchMinute.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtSearchMinute.Location = new System.Drawing.Point(1010, 8);
            this._txtSearchMinute.Name = "_txtSearchMinute";
            this._txtSearchMinute.Size = new System.Drawing.Size(70, 20);
            this._txtSearchMinute.TabIndex = 494;
            // 
            // chkSearchMinute
            // 
            this.chkSearchMinute.AutoSize = true;
            this.chkSearchMinute.Location = new System.Drawing.Point(918, 8);
            this.chkSearchMinute.Name = "chkSearchMinute";
            this.chkSearchMinute.Size = new System.Drawing.Size(86, 17);
            this.chkSearchMinute.TabIndex = 505;
            this.chkSearchMinute.Text = "Enter Minute";
            this.chkSearchMinute.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button3.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.Black;
            this.button3.Location = new System.Drawing.Point(1090, 2);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(185, 39);
            this.button3.TabIndex = 503;
            this.button3.Text = "&Late Report";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // chkPrint
            // 
            this.chkPrint.AutoSize = true;
            this.chkPrint.Location = new System.Drawing.Point(419, 119);
            this.chkPrint.Name = "chkPrint";
            this.chkPrint.Size = new System.Drawing.Size(159, 17);
            this.chkPrint.TabIndex = 502;
            this.chkPrint.Text = "Do You Want To Take Print";
            this.chkPrint.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button2.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.Black;
            this.button2.Location = new System.Drawing.Point(601, 110);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(180, 46);
            this.button2.TabIndex = 501;
            this.button2.Text = "&Monthly Report";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(601, 56);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(180, 46);
            this.button1.TabIndex = 500;
            this.button1.Text = "&CheckIn/OutReport";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // chksearchempid
            // 
            this.chksearchempid.AutoSize = true;
            this.chksearchempid.Location = new System.Drawing.Point(419, 24);
            this.chksearchempid.Name = "chksearchempid";
            this.chksearchempid.Size = new System.Drawing.Size(104, 17);
            this.chksearchempid.TabIndex = 499;
            this.chksearchempid.Text = "Search Emp ID :";
            this.chksearchempid.UseVisualStyleBackColor = true;
            this.chksearchempid.CheckedChanged += new System.EventHandler(this.chksearchempid_CheckedChanged);
            // 
            // pnlsearchempid
            // 
            this.pnlsearchempid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlsearchempid.Controls.Add(this.txtsearchempid);
            this.pnlsearchempid.Controls.Add(this.label9);
            this.pnlsearchempid.Enabled = false;
            this.pnlsearchempid.Location = new System.Drawing.Point(415, 55);
            this.pnlsearchempid.Name = "pnlsearchempid";
            this.pnlsearchempid.Size = new System.Drawing.Size(163, 46);
            this.pnlsearchempid.TabIndex = 498;
            // 
            // txtsearchempid
            // 
            this.txtsearchempid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsearchempid.Location = new System.Drawing.Point(88, 13);
            this.txtsearchempid.Name = "txtsearchempid";
            this.txtsearchempid.Size = new System.Drawing.Size(70, 20);
            this.txtsearchempid.TabIndex = 494;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(3, 13);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(65, 17);
            this.label9.TabIndex = 493;
            this.label9.Text = "EMP ID :";
            // 
            // panel6
            // 
            this.panel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel6.Controls.Add(this.RBTALLFCY);
            this.panel6.Controls.Add(this.RBTUGF);
            this.panel6.Controls.Add(this.RBTEURO);
            this.panel6.Location = new System.Drawing.Point(10, 140);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(234, 31);
            this.panel6.TabIndex = 497;
            // 
            // RBTALLFCY
            // 
            this.RBTALLFCY.AutoSize = true;
            this.RBTALLFCY.Location = new System.Drawing.Point(147, 5);
            this.RBTALLFCY.Name = "RBTALLFCY";
            this.RBTALLFCY.Size = new System.Drawing.Size(54, 17);
            this.RBTALLFCY.TabIndex = 488;
            this.RBTALLFCY.TabStop = true;
            this.RBTALLFCY.Text = "INDIA";
            this.RBTALLFCY.UseVisualStyleBackColor = true;
            // 
            // RBTUGF
            // 
            this.RBTUGF.AutoSize = true;
            this.RBTUGF.Location = new System.Drawing.Point(72, 5);
            this.RBTUGF.Name = "RBTUGF";
            this.RBTUGF.Size = new System.Drawing.Size(47, 17);
            this.RBTUGF.TabIndex = 487;
            this.RBTUGF.TabStop = true;
            this.RBTUGF.Text = "UGF";
            this.RBTUGF.UseVisualStyleBackColor = true;
            // 
            // RBTEURO
            // 
            this.RBTEURO.AutoSize = true;
            this.RBTEURO.Location = new System.Drawing.Point(3, 5);
            this.RBTEURO.Name = "RBTEURO";
            this.RBTEURO.Size = new System.Drawing.Size(56, 17);
            this.RBTEURO.TabIndex = 486;
            this.RBTEURO.TabStop = true;
            this.RBTEURO.Text = "EURO";
            this.RBTEURO.UseVisualStyleBackColor = true;
            // 
            // btnReport
            // 
            this.btnReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnReport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnReport.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnReport.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReport.ForeColor = System.Drawing.Color.Black;
            this.btnReport.Location = new System.Drawing.Point(601, 8);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(180, 42);
            this.btnReport.TabIndex = 487;
            this.btnReport.Text = "&Punching Report";
            this.btnReport.UseVisualStyleBackColor = false;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnPrint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPrint.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.ForeColor = System.Drawing.Color.Black;
            this.btnPrint.Location = new System.Drawing.Point(259, 24);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(142, 31);
            this.btnPrint.TabIndex = 486;
            this.btnPrint.Text = "&PRINT";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.rbtall);
            this.panel3.Controls.Add(this.rbtabsent);
            this.panel3.Controls.Add(this.rbtpresent);
            this.panel3.Location = new System.Drawing.Point(10, 105);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(234, 31);
            this.panel3.TabIndex = 485;
            // 
            // rbtall
            // 
            this.rbtall.AutoSize = true;
            this.rbtall.Location = new System.Drawing.Point(147, 5);
            this.rbtall.Name = "rbtall";
            this.rbtall.Size = new System.Drawing.Size(44, 17);
            this.rbtall.TabIndex = 488;
            this.rbtall.TabStop = true;
            this.rbtall.Text = "ALL";
            this.rbtall.UseVisualStyleBackColor = true;
            // 
            // rbtabsent
            // 
            this.rbtabsent.AutoSize = true;
            this.rbtabsent.Location = new System.Drawing.Point(72, 5);
            this.rbtabsent.Name = "rbtabsent";
            this.rbtabsent.Size = new System.Drawing.Size(58, 17);
            this.rbtabsent.TabIndex = 487;
            this.rbtabsent.TabStop = true;
            this.rbtabsent.Text = "Absent";
            this.rbtabsent.UseVisualStyleBackColor = true;
            // 
            // rbtpresent
            // 
            this.rbtpresent.AutoSize = true;
            this.rbtpresent.Location = new System.Drawing.Point(3, 5);
            this.rbtpresent.Name = "rbtpresent";
            this.rbtpresent.Size = new System.Drawing.Size(61, 17);
            this.rbtpresent.TabIndex = 486;
            this.rbtpresent.TabStop = true;
            this.rbtpresent.Text = "Present";
            this.rbtpresent.UseVisualStyleBackColor = true;
            this.rbtpresent.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(10, 53);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 17);
            this.label2.TabIndex = 482;
            this.label2.Text = "TO : ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(13, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 17);
            this.label1.TabIndex = 480;
            this.label1.Text = "FROM :";
            // 
            // btnSearchEmployee
            // 
            this.btnSearchEmployee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSearchEmployee.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSearchEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSearchEmployee.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchEmployee.ForeColor = System.Drawing.Color.Black;
            this.btnSearchEmployee.Location = new System.Drawing.Point(259, 105);
            this.btnSearchEmployee.Name = "btnSearchEmployee";
            this.btnSearchEmployee.Size = new System.Drawing.Size(142, 57);
            this.btnSearchEmployee.TabIndex = 450;
            this.btnSearchEmployee.Text = "&SEARCH REPORT";
            this.btnSearchEmployee.UseVisualStyleBackColor = false;
            this.btnSearchEmployee.Click += new System.EventHandler(this.btnSearchEmployee_Click);
            // 
            // dtpFrom
            // 
            this.dtpFrom.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFrom.Location = new System.Drawing.Point(10, 24);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(234, 26);
            this.dtpFrom.TabIndex = 481;
            // 
            // dtpTo
            // 
            this.dtpTo.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTo.Location = new System.Drawing.Point(10, 73);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(234, 26);
            this.dtpTo.TabIndex = 464;
            // 
            // gvEmpList
            // 
            this.gvEmpList.AllowUserToAddRows = false;
            this.gvEmpList.AllowUserToDeleteRows = false;
            this.gvEmpList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvEmpList.DefaultCellStyle = dataGridViewCellStyle2;
            this.gvEmpList.Location = new System.Drawing.Point(18, 218);
            this.gvEmpList.Name = "gvEmpList";
            this.gvEmpList.Size = new System.Drawing.Size(1279, 371);
            this.gvEmpList.TabIndex = 459;
            this.gvEmpList.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvEmpList_RowPostPaint);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(18, 8);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(327, 24);
            this.label5.TabIndex = 411;
            this.label5.Text = "EMPLOYEE ATTENDANCE REPORT";
            // 
            // EmployeeAttendanceReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1310, 592);
            this.Controls.Add(this.panel1);
            this.Name = "EmployeeAttendanceReport";
            this.Text = "EmployeeAttendanceReport";
            this.Load += new System.EventHandler(this.EmployeeAttendanceReport_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.pnlsearchempid.ResumeLayout(false);
            this.pnlsearchempid.PerformLayout();
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvEmpList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblcnt;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSearchEmployee;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.DataGridView gvEmpList;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.RadioButton rbtpresent;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.RadioButton rbtall;
        private System.Windows.Forms.RadioButton rbtabsent;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.RadioButton RBTALLFCY;
        private System.Windows.Forms.RadioButton RBTUGF;
        private System.Windows.Forms.RadioButton RBTEURO;
        private System.Windows.Forms.CheckBox chksearchempid;
        private System.Windows.Forms.Panel pnlsearchempid;
        private System.Windows.Forms.TextBox txtsearchempid;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.CheckBox chkPrint;
        private System.Windows.Forms.TextBox _txtSearchMinute;
        private System.Windows.Forms.CheckBox chkSearchMinute;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnSummary;
        private System.Windows.Forms.Button button4;
    }
}