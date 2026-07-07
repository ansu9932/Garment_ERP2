namespace garment_erp2.HRMS
{
    partial class SalaryReport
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle67 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle68 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle69 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle70 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle71 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle72 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle64 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle65 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle66 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmbSection = new System.Windows.Forms.ComboBox();
            this.CHKSECTION = new System.Windows.Forms.CheckBox();
            this.chkopno = new System.Windows.Forms.CheckBox();
            this.txtopno = new System.Windows.Forms.TextBox();
            this.CHKMONTHLYREPORT = new System.Windows.Forms.CheckBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.gvposummary = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.gvdatewisesummary = new System.Windows.Forms.DataGridView();
            this.chkpono = new System.Windows.Forms.CheckBox();
            this.txtpono = new System.Windows.Forms.TextBox();
            this.chkempid = new System.Windows.Forms.CheckBox();
            this.chkfrom = new System.Windows.Forms.CheckBox();
            this.chkdate = new System.Windows.Forms.CheckBox();
            this.btnprint = new System.Windows.Forms.Button();
            this.dtpdate = new System.Windows.Forms.DateTimePicker();
            this.gvsalaryreport = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.dtpto = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpfrom = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.btnviewreport = new System.Windows.Forms.Button();
            this.txtempid = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvposummary)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvdatewisesummary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvsalaryreport)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.cmbSection);
            this.panel1.Controls.Add(this.CHKSECTION);
            this.panel1.Controls.Add(this.chkopno);
            this.panel1.Controls.Add(this.txtopno);
            this.panel1.Controls.Add(this.CHKMONTHLYREPORT);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.chkpono);
            this.panel1.Controls.Add(this.txtpono);
            this.panel1.Controls.Add(this.chkempid);
            this.panel1.Controls.Add(this.chkfrom);
            this.panel1.Controls.Add(this.chkdate);
            this.panel1.Controls.Add(this.btnprint);
            this.panel1.Controls.Add(this.dtpdate);
            this.panel1.Controls.Add(this.gvsalaryreport);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.dtpto);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.dtpfrom);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btnviewreport);
            this.panel1.Controls.Add(this.txtempid);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1362, 681);
            this.panel1.TabIndex = 0;
            // 
            // cmbSection
            // 
            this.cmbSection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSection.FormattingEnabled = true;
            this.cmbSection.Location = new System.Drawing.Point(520, 136);
            this.cmbSection.Name = "cmbSection";
            this.cmbSection.Size = new System.Drawing.Size(189, 21);
            this.cmbSection.TabIndex = 416;
            this.cmbSection.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmbSection_KeyDown);
            // 
            // CHKSECTION
            // 
            this.CHKSECTION.AutoSize = true;
            this.CHKSECTION.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CHKSECTION.Location = new System.Drawing.Point(520, 109);
            this.CHKSECTION.Name = "CHKSECTION";
            this.CHKSECTION.Size = new System.Drawing.Size(87, 21);
            this.CHKSECTION.TabIndex = 415;
            this.CHKSECTION.Text = "SECTION";
            this.CHKSECTION.UseVisualStyleBackColor = true;
            this.CHKSECTION.CheckedChanged += new System.EventHandler(this.CHKSECTION_CheckedChanged);
            // 
            // chkopno
            // 
            this.chkopno.AutoSize = true;
            this.chkopno.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkopno.Location = new System.Drawing.Point(522, 72);
            this.chkopno.Name = "chkopno";
            this.chkopno.Size = new System.Drawing.Size(91, 21);
            this.chkopno.TabIndex = 414;
            this.chkopno.Text = "OPO NO :";
            this.chkopno.UseVisualStyleBackColor = true;
            this.chkopno.CheckedChanged += new System.EventHandler(this.chkopno_CheckedChanged);
            // 
            // txtopno
            // 
            this.txtopno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtopno.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtopno.ForeColor = System.Drawing.Color.Blue;
            this.txtopno.Location = new System.Drawing.Point(619, 73);
            this.txtopno.Name = "txtopno";
            this.txtopno.Size = new System.Drawing.Size(90, 26);
            this.txtopno.TabIndex = 413;
            this.txtopno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtopno_KeyDown);
            this.txtopno.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtopno_KeyPress);
            // 
            // CHKMONTHLYREPORT
            // 
            this.CHKMONTHLYREPORT.AutoSize = true;
            this.CHKMONTHLYREPORT.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CHKMONTHLYREPORT.Location = new System.Drawing.Point(336, 144);
            this.CHKMONTHLYREPORT.Name = "CHKMONTHLYREPORT";
            this.CHKMONTHLYREPORT.Size = new System.Drawing.Size(178, 21);
            this.CHKMONTHLYREPORT.TabIndex = 412;
            this.CHKMONTHLYREPORT.Text = "EMPLOYEE WISE VIEW";
            this.CHKMONTHLYREPORT.UseVisualStyleBackColor = true;
            this.CHKMONTHLYREPORT.CheckedChanged += new System.EventHandler(this.CHKMONTHLYREPORT_CheckedChanged);
            this.CHKMONTHLYREPORT.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CHKMONTHLYREPORT_KeyDown);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.Honeydew;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.groupBox3);
            this.panel3.Controls.Add(this.groupBox2);
            this.panel3.Controls.Add(this.groupBox1);
            this.panel3.Location = new System.Drawing.Point(926, 58);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(437, 614);
            this.panel3.TabIndex = 411;
            // 
            // groupBox3
            // 
            this.groupBox3.Location = new System.Drawing.Point(6, 497);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(426, 109);
            this.groupBox3.TabIndex = 414;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "GRAND TOTAL ::";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.gvposummary);
            this.groupBox2.Location = new System.Drawing.Point(3, 206);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(426, 285);
            this.groupBox2.TabIndex = 413;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "PO WISE SUMMARY ::";
            // 
            // gvposummary
            // 
            this.gvposummary.AllowUserToAddRows = false;
            dataGridViewCellStyle67.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle67.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle67.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle67.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle67.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle67.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle67.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvposummary.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle67;
            this.gvposummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle68.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle68.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle68.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle68.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle68.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle68.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle68.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvposummary.DefaultCellStyle = dataGridViewCellStyle68;
            this.gvposummary.Location = new System.Drawing.Point(6, 19);
            this.gvposummary.Name = "gvposummary";
            this.gvposummary.ReadOnly = true;
            dataGridViewCellStyle69.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle69.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle69.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle69.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle69.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle69.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle69.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvposummary.RowHeadersDefaultCellStyle = dataGridViewCellStyle69;
            this.gvposummary.Size = new System.Drawing.Size(414, 260);
            this.gvposummary.TabIndex = 404;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.gvdatewisesummary);
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(426, 197);
            this.groupBox1.TabIndex = 412;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "DATE WISE SUMMARY ::";
            // 
            // gvdatewisesummary
            // 
            this.gvdatewisesummary.AllowUserToAddRows = false;
            dataGridViewCellStyle70.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle70.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle70.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle70.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle70.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle70.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle70.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvdatewisesummary.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle70;
            this.gvdatewisesummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle71.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle71.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle71.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle71.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle71.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle71.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle71.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvdatewisesummary.DefaultCellStyle = dataGridViewCellStyle71;
            this.gvdatewisesummary.Location = new System.Drawing.Point(6, 19);
            this.gvdatewisesummary.Name = "gvdatewisesummary";
            this.gvdatewisesummary.ReadOnly = true;
            dataGridViewCellStyle72.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle72.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle72.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle72.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle72.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle72.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle72.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvdatewisesummary.RowHeadersDefaultCellStyle = dataGridViewCellStyle72;
            this.gvdatewisesummary.Size = new System.Drawing.Size(414, 172);
            this.gvdatewisesummary.TabIndex = 403;
            // 
            // chkpono
            // 
            this.chkpono.AutoSize = true;
            this.chkpono.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkpono.Location = new System.Drawing.Point(336, 73);
            this.chkpono.Name = "chkpono";
            this.chkpono.Size = new System.Drawing.Size(80, 21);
            this.chkpono.TabIndex = 410;
            this.chkpono.Text = "PO NO :";
            this.chkpono.UseVisualStyleBackColor = true;
            this.chkpono.CheckedChanged += new System.EventHandler(this.chkpono_CheckedChanged);
            // 
            // txtpono
            // 
            this.txtpono.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpono.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtpono.ForeColor = System.Drawing.Color.Blue;
            this.txtpono.Location = new System.Drawing.Point(424, 70);
            this.txtpono.Name = "txtpono";
            this.txtpono.Size = new System.Drawing.Size(90, 26);
            this.txtpono.TabIndex = 409;
            this.txtpono.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtpono_KeyDown);
            // 
            // chkempid
            // 
            this.chkempid.AutoSize = true;
            this.chkempid.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkempid.Location = new System.Drawing.Point(336, 109);
            this.chkempid.Name = "chkempid";
            this.chkempid.Size = new System.Drawing.Size(81, 21);
            this.chkempid.TabIndex = 408;
            this.chkempid.Text = "EMP ID :";
            this.chkempid.UseVisualStyleBackColor = true;
            this.chkempid.CheckedChanged += new System.EventHandler(this.chkempid_CheckedChanged);
            // 
            // chkfrom
            // 
            this.chkfrom.AutoSize = true;
            this.chkfrom.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkfrom.Location = new System.Drawing.Point(17, 112);
            this.chkfrom.Name = "chkfrom";
            this.chkfrom.Size = new System.Drawing.Size(75, 21);
            this.chkfrom.TabIndex = 407;
            this.chkfrom.Text = "FROM :";
            this.chkfrom.UseVisualStyleBackColor = true;
            this.chkfrom.CheckedChanged += new System.EventHandler(this.chkfrom_CheckedChanged);
            // 
            // chkdate
            // 
            this.chkdate.AutoSize = true;
            this.chkdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkdate.Location = new System.Drawing.Point(17, 70);
            this.chkdate.Name = "chkdate";
            this.chkdate.Size = new System.Drawing.Size(65, 21);
            this.chkdate.TabIndex = 406;
            this.chkdate.Text = "Date :";
            this.chkdate.UseVisualStyleBackColor = true;
            this.chkdate.CheckedChanged += new System.EventHandler(this.chkdate_CheckedChanged);
            // 
            // btnprint
            // 
            this.btnprint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnprint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnprint.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnprint.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnprint.ForeColor = System.Drawing.Color.Maroon;
            this.btnprint.Location = new System.Drawing.Point(725, 66);
            this.btnprint.Name = "btnprint";
            this.btnprint.Size = new System.Drawing.Size(195, 45);
            this.btnprint.TabIndex = 405;
            this.btnprint.Text = "&Print";
            this.btnprint.UseVisualStyleBackColor = false;
            this.btnprint.Click += new System.EventHandler(this.btnprint_Click);
            // 
            // dtpdate
            // 
            this.dtpdate.CalendarFont = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpdate.Checked = false;
            this.dtpdate.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpdate.Location = new System.Drawing.Point(95, 70);
            this.dtpdate.Name = "dtpdate";
            this.dtpdate.Size = new System.Drawing.Size(225, 26);
            this.dtpdate.TabIndex = 404;
            this.dtpdate.CloseUp += new System.EventHandler(this.dtpdate_CloseUp);
            this.dtpdate.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtpdate_KeyDown);
            // 
            // gvsalaryreport
            // 
            this.gvsalaryreport.AllowUserToAddRows = false;
            dataGridViewCellStyle64.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle64.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle64.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle64.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle64.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle64.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle64.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvsalaryreport.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle64;
            this.gvsalaryreport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle65.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle65.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle65.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle65.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle65.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle65.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle65.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvsalaryreport.DefaultCellStyle = dataGridViewCellStyle65;
            this.gvsalaryreport.Location = new System.Drawing.Point(17, 181);
            this.gvsalaryreport.Name = "gvsalaryreport";
            this.gvsalaryreport.ReadOnly = true;
            dataGridViewCellStyle66.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle66.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle66.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle66.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle66.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle66.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle66.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvsalaryreport.RowHeadersDefaultCellStyle = dataGridViewCellStyle66;
            this.gvsalaryreport.Size = new System.Drawing.Size(907, 487);
            this.gvsalaryreport.TabIndex = 402;
            this.gvsalaryreport.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvsalaryreport_RowPostPaint);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Location = new System.Drawing.Point(-2, 55);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(931, 5);
            this.panel2.TabIndex = 401;
            // 
            // dtpto
            // 
            this.dtpto.CalendarFont = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpto.Checked = false;
            this.dtpto.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpto.Location = new System.Drawing.Point(95, 142);
            this.dtpto.Name = "dtpto";
            this.dtpto.Size = new System.Drawing.Size(225, 26);
            this.dtpto.TabIndex = 399;
            this.dtpto.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtpto_KeyDown);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(34, 142);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(32, 18);
            this.label3.TabIndex = 400;
            this.label3.Text = "TO :";
            // 
            // dtpfrom
            // 
            this.dtpfrom.CalendarFont = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpfrom.Checked = false;
            this.dtpfrom.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpfrom.Location = new System.Drawing.Point(95, 106);
            this.dtpfrom.Name = "dtpfrom";
            this.dtpfrom.Size = new System.Drawing.Size(225, 26);
            this.dtpfrom.TabIndex = 397;
            this.dtpfrom.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dtpfrom_KeyDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.label1.Font = new System.Drawing.Font("Calibri", 25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label1.Location = new System.Drawing.Point(402, 5);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(249, 43);
            this.label1.TabIndex = 396;
            this.label1.Text = "SALARY REPORT";
            // 
            // btnviewreport
            // 
            this.btnviewreport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnviewreport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnviewreport.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnviewreport.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnviewreport.ForeColor = System.Drawing.Color.Maroon;
            this.btnviewreport.Location = new System.Drawing.Point(725, 117);
            this.btnviewreport.Name = "btnviewreport";
            this.btnviewreport.Size = new System.Drawing.Size(195, 58);
            this.btnviewreport.TabIndex = 395;
            this.btnviewreport.Text = "&VIEW REPORT";
            this.btnviewreport.UseVisualStyleBackColor = false;
            this.btnviewreport.Click += new System.EventHandler(this.btnviewreport_Click);
            // 
            // txtempid
            // 
            this.txtempid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtempid.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtempid.ForeColor = System.Drawing.Color.Blue;
            this.txtempid.Location = new System.Drawing.Point(424, 107);
            this.txtempid.Name = "txtempid";
            this.txtempid.Size = new System.Drawing.Size(90, 26);
            this.txtempid.TabIndex = 393;
            this.txtempid.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtempid_KeyDown);
            // 
            // SalaryReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1362, 681);
            this.Controls.Add(this.panel1);
            this.Name = "SalaryReport";
            this.Text = "SALARY REPORT ";
            this.Load += new System.EventHandler(this.SalaryReport_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvposummary)).EndInit();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvdatewisesummary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvsalaryreport)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtempid;
        private System.Windows.Forms.Button btnviewreport;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpto;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpfrom;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView gvsalaryreport;
        private System.Windows.Forms.DateTimePicker dtpdate;
        private System.Windows.Forms.Button btnprint;
        private System.Windows.Forms.CheckBox chkfrom;
        private System.Windows.Forms.CheckBox chkdate;
        private System.Windows.Forms.CheckBox chkempid;
        private System.Windows.Forms.CheckBox chkpono;
        private System.Windows.Forms.TextBox txtpono;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.DataGridView gvposummary;
        private System.Windows.Forms.DataGridView gvdatewisesummary;
        private System.Windows.Forms.CheckBox CHKMONTHLYREPORT;
        private System.Windows.Forms.CheckBox chkopno;
        private System.Windows.Forms.TextBox txtopno;
        private System.Windows.Forms.CheckBox CHKSECTION;
        private System.Windows.Forms.ComboBox cmbSection;
    }
}