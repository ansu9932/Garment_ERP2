namespace garment_erp2.HRMS_PROJECT.Master
{
    partial class EmployeeDesignation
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle17 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle18 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tbcity = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.gvMainLocation = new System.Windows.Forms.DataGridView();
            this.btnSaveDept = new System.Windows.Forms.Button();
            this.label12 = new System.Windows.Forms.Label();
            this.txtDeptName = new System.Windows.Forms.TextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.gvDesignationList = new System.Windows.Forms.DataGridView();
            this.btnAddSave = new System.Windows.Forms.Button();
            this.txtDesignation = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.ddlMainLocation = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.ddldept = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnsaveexp = new System.Windows.Forms.Button();
            this.txtoperationname = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.ddldes = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.gvSection = new System.Windows.Forms.DataGridView();
            this.btnSection = new System.Windows.Forms.Button();
            this._TXTsECTION = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbcity.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvMainLocation)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvDesignationList)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvSection)).BeginInit();
            this.SuspendLayout();
            // 
            // tbcity
            // 
            this.tbcity.Controls.Add(this.tabPage1);
            this.tbcity.Controls.Add(this.tabPage2);
            this.tbcity.Controls.Add(this.tabPage3);
            this.tbcity.Controls.Add(this.tabPage4);
            this.tbcity.Location = new System.Drawing.Point(1, 12);
            this.tbcity.Name = "tbcity";
            this.tbcity.SelectedIndex = 0;
            this.tbcity.Size = new System.Drawing.Size(1242, 537);
            this.tbcity.TabIndex = 412;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.White;
            this.tabPage1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage1.Controls.Add(this.gvMainLocation);
            this.tabPage1.Controls.Add(this.btnSaveDept);
            this.tabPage1.Controls.Add(this.label12);
            this.tabPage1.Controls.Add(this.txtDeptName);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1234, 511);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "CREATE DEPARTMENT ";
            // 
            // gvMainLocation
            // 
            this.gvMainLocation.AllowUserToAddRows = false;
            this.gvMainLocation.AllowUserToDeleteRows = false;
            this.gvMainLocation.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle17.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle17.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle17.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle17.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle17.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle17.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle17.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvMainLocation.DefaultCellStyle = dataGridViewCellStyle17;
            this.gvMainLocation.Location = new System.Drawing.Point(186, 61);
            this.gvMainLocation.Name = "gvMainLocation";
            this.gvMainLocation.ReadOnly = true;
            this.gvMainLocation.Size = new System.Drawing.Size(1031, 429);
            this.gvMainLocation.TabIndex = 2;
            this.gvMainLocation.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvMainLocation_RowPostPaint);
            // 
            // btnSaveDept
            // 
            this.btnSaveDept.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSaveDept.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSaveDept.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSaveDept.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveDept.ForeColor = System.Drawing.Color.Black;
            this.btnSaveDept.Location = new System.Drawing.Point(592, 11);
            this.btnSaveDept.Name = "btnSaveDept";
            this.btnSaveDept.Size = new System.Drawing.Size(107, 23);
            this.btnSaveDept.TabIndex = 1;
            this.btnSaveDept.Text = "&Save ";
            this.btnSaveDept.UseVisualStyleBackColor = false;
            this.btnSaveDept.Click += new System.EventHandler(this.btnAddCountry_Click);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(27, 11);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(153, 17);
            this.label12.TabIndex = 385;
            this.label12.Text = "DEPARTMENT NAME :";
            // 
            // txtDeptName
            // 
            this.txtDeptName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDeptName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDeptName.Location = new System.Drawing.Point(186, 10);
            this.txtDeptName.Name = "txtDeptName";
            this.txtDeptName.Size = new System.Drawing.Size(376, 23);
            this.txtDeptName.TabIndex = 0;
            this.txtDeptName.TextChanged += new System.EventHandler(this.txtDeptName_TextChanged);
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.White;
            this.tabPage2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage2.Controls.Add(this.gvDesignationList);
            this.tabPage2.Controls.Add(this.btnAddSave);
            this.tabPage2.Controls.Add(this.txtDesignation);
            this.tabPage2.Controls.Add(this.label14);
            this.tabPage2.Controls.Add(this.ddlMainLocation);
            this.tabPage2.Controls.Add(this.label13);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1234, 511);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "CREATE DESIGNATION";
            // 
            // gvDesignationList
            // 
            this.gvDesignationList.AllowUserToAddRows = false;
            this.gvDesignationList.AllowUserToDeleteRows = false;
            this.gvDesignationList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle18.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle18.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle18.Font = new System.Drawing.Font("Verdana", 8.25F);
            dataGridViewCellStyle18.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle18.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle18.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle18.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvDesignationList.DefaultCellStyle = dataGridViewCellStyle18;
            this.gvDesignationList.Location = new System.Drawing.Point(27, 87);
            this.gvDesignationList.Name = "gvDesignationList";
            this.gvDesignationList.ReadOnly = true;
            this.gvDesignationList.Size = new System.Drawing.Size(1185, 409);
            this.gvDesignationList.TabIndex = 6;
            this.gvDesignationList.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvDesignationList_RowPostPaint);
            // 
            // btnAddSave
            // 
            this.btnAddSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnAddSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnAddSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAddSave.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddSave.ForeColor = System.Drawing.Color.Black;
            this.btnAddSave.Location = new System.Drawing.Point(840, 34);
            this.btnAddSave.Name = "btnAddSave";
            this.btnAddSave.Size = new System.Drawing.Size(372, 38);
            this.btnAddSave.TabIndex = 5;
            this.btnAddSave.Text = "&Save ";
            this.btnAddSave.UseVisualStyleBackColor = false;
            this.btnAddSave.Click += new System.EventHandler(this.btnAddSave_Click);
            // 
            // txtDesignation
            // 
            this.txtDesignation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDesignation.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDesignation.Location = new System.Drawing.Point(385, 48);
            this.txtDesignation.Name = "txtDesignation";
            this.txtDesignation.Size = new System.Drawing.Size(305, 23);
            this.txtDesignation.TabIndex = 3;
            this.txtDesignation.TextChanged += new System.EventHandler(this.txtDesignation_TextChanged);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(385, 14);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(132, 17);
            this.label14.TabIndex = 403;
            this.label14.Text = "Designation Name ";
            // 
            // ddlMainLocation
            // 
            this.ddlMainLocation.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlMainLocation.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlMainLocation.FormattingEnabled = true;
            this.ddlMainLocation.Location = new System.Drawing.Point(27, 48);
            this.ddlMainLocation.Name = "ddlMainLocation";
            this.ddlMainLocation.Size = new System.Drawing.Size(306, 24);
            this.ddlMainLocation.TabIndex = 2;
            this.ddlMainLocation.SelectedIndexChanged += new System.EventHandler(this.ddlMainLocation_SelectedIndexChanged);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(27, 14);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(128, 17);
            this.label13.TabIndex = 402;
            this.label13.Text = "Select Department";
            // 
            // tabPage3
            // 
            this.tabPage3.BackColor = System.Drawing.Color.White;
            this.tabPage3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage3.Controls.Add(this.ddldept);
            this.tabPage3.Controls.Add(this.label3);
            this.tabPage3.Controls.Add(this.dataGridView1);
            this.tabPage3.Controls.Add(this.btnsaveexp);
            this.tabPage3.Controls.Add(this.txtoperationname);
            this.tabPage3.Controls.Add(this.label2);
            this.tabPage3.Controls.Add(this.ddldes);
            this.tabPage3.Controls.Add(this.label1);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1234, 511);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "DesignationWiseExperience";
            // 
            // ddldept
            // 
            this.ddldept.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddldept.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddldept.FormattingEnabled = true;
            this.ddldept.Location = new System.Drawing.Point(260, 12);
            this.ddldept.Name = "ddldept";
            this.ddldept.Size = new System.Drawing.Size(306, 24);
            this.ddldept.TabIndex = 409;
            this.ddldept.SelectedIndexChanged += new System.EventHandler(this.ddldept_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(35, 15);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 17);
            this.label3.TabIndex = 410;
            this.label3.Text = "Department";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle19.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle19.Font = new System.Drawing.Font("Verdana", 8.25F);
            dataGridViewCellStyle19.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle19.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle19.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle19.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle19;
            this.dataGridView1.Location = new System.Drawing.Point(35, 193);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(1191, 286);
            this.dataGridView1.TabIndex = 408;
            this.dataGridView1.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dataGridView1_RowPostPaint);
            // 
            // btnsaveexp
            // 
            this.btnsaveexp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsaveexp.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsaveexp.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnsaveexp.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsaveexp.ForeColor = System.Drawing.Color.Black;
            this.btnsaveexp.Location = new System.Drawing.Point(260, 136);
            this.btnsaveexp.Name = "btnsaveexp";
            this.btnsaveexp.Size = new System.Drawing.Size(306, 38);
            this.btnsaveexp.TabIndex = 407;
            this.btnsaveexp.Text = "&Save ";
            this.btnsaveexp.UseVisualStyleBackColor = false;
            this.btnsaveexp.Click += new System.EventHandler(this.btnsaveexp_Click);
            // 
            // txtoperationname
            // 
            this.txtoperationname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtoperationname.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtoperationname.Location = new System.Drawing.Point(260, 83);
            this.txtoperationname.Name = "txtoperationname";
            this.txtoperationname.Size = new System.Drawing.Size(305, 23);
            this.txtoperationname.TabIndex = 405;
            this.txtoperationname.TextChanged += new System.EventHandler(this.txtoperationname_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(35, 83);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(118, 17);
            this.label2.TabIndex = 406;
            this.label2.Text = "Operation Name ";
            // 
            // ddldes
            // 
            this.ddldes.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddldes.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddldes.FormattingEnabled = true;
            this.ddldes.Location = new System.Drawing.Point(260, 46);
            this.ddldes.Name = "ddldes";
            this.ddldes.Size = new System.Drawing.Size(306, 24);
            this.ddldes.TabIndex = 403;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(35, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 17);
            this.label1.TabIndex = 404;
            this.label1.Text = "Designation";
            // 
            // tabPage4
            // 
            this.tabPage4.BackColor = System.Drawing.Color.White;
            this.tabPage4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage4.Controls.Add(this.gvSection);
            this.tabPage4.Controls.Add(this.btnSection);
            this.tabPage4.Controls.Add(this._TXTsECTION);
            this.tabPage4.Controls.Add(this.label4);
            this.tabPage4.Location = new System.Drawing.Point(4, 22);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage4.Size = new System.Drawing.Size(1234, 511);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "EMPLOYEE DESIGN SECTION ";
            // 
            // gvSection
            // 
            this.gvSection.AllowUserToAddRows = false;
            this.gvSection.AllowUserToDeleteRows = false;
            this.gvSection.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle20.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle20.Font = new System.Drawing.Font("Verdana", 8.25F);
            dataGridViewCellStyle20.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle20.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle20.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle20.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvSection.DefaultCellStyle = dataGridViewCellStyle20;
            this.gvSection.Location = new System.Drawing.Point(149, 136);
            this.gvSection.Name = "gvSection";
            this.gvSection.ReadOnly = true;
            this.gvSection.Size = new System.Drawing.Size(1068, 367);
            this.gvSection.TabIndex = 412;
            this.gvSection.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvSection_RowPostPaint);
            // 
            // btnSection
            // 
            this.btnSection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSection.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSection.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSection.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSection.ForeColor = System.Drawing.Color.Black;
            this.btnSection.Location = new System.Drawing.Point(149, 74);
            this.btnSection.Name = "btnSection";
            this.btnSection.Size = new System.Drawing.Size(306, 38);
            this.btnSection.TabIndex = 411;
            this.btnSection.Text = "&Save ";
            this.btnSection.UseVisualStyleBackColor = false;
            this.btnSection.Click += new System.EventHandler(this.btnSection_Click);
            // 
            // _TXTsECTION
            // 
            this._TXTsECTION.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._TXTsECTION.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._TXTsECTION.Location = new System.Drawing.Point(150, 17);
            this._TXTsECTION.Name = "_TXTsECTION";
            this._TXTsECTION.Size = new System.Drawing.Size(305, 23);
            this._TXTsECTION.TabIndex = 409;
            this._TXTsECTION.TextChanged += new System.EventHandler(this._TXTsECTION_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(28, 23);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 17);
            this.label4.TabIndex = 410;
            this.label4.Text = "Section ";
            // 
            // EmployeeDesignation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1255, 561);
            this.Controls.Add(this.tbcity);
            this.Name = "EmployeeDesignation";
            this.Text = "EmployeeDesignation";
            this.Load += new System.EventHandler(this.EmployeeDesignation_Load);
            this.tbcity.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvMainLocation)).EndInit();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvDesignationList)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.tabPage4.ResumeLayout(false);
            this.tabPage4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvSection)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tbcity;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.DataGridView gvMainLocation;
        private System.Windows.Forms.Button btnSaveDept;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtDeptName;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView gvDesignationList;
        private System.Windows.Forms.Button btnAddSave;
        private System.Windows.Forms.TextBox txtDesignation;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.ComboBox ddlMainLocation;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnsaveexp;
        private System.Windows.Forms.TextBox txtoperationname;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox ddldes;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox ddldept;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.DataGridView gvSection;
        private System.Windows.Forms.Button btnSection;
        private System.Windows.Forms.TextBox _TXTsECTION;
        private System.Windows.Forms.Label label4;
    }
}