namespace garment_erp2.HRMS_PROJECT.Employee
{
    partial class EmployeeVacationAuthentication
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
            this.label6 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.rbtvisarenewa = new System.Windows.Forms.RadioButton();
            this.rbttermination = new System.Windows.Forms.RadioButton();
            this.rbtcancallation = new System.Windows.Forms.RadioButton();
            this.rbtvacation = new System.Windows.Forms.RadioButton();
            this.pnlvsaAttHistry = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.gvDesignationList = new System.Windows.Forms.DataGridView();
            this.LBLEMPNAME = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.LBLLEAVETYPE = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblvacationid = new System.Windows.Forms.Label();
            this.dtpfrom = new System.Windows.Forms.DateTimePicker();
            this.lblfrom = new System.Windows.Forms.Label();
            this.dtpto = new System.Windows.Forms.DateTimePicker();
            this.lblto = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtempid = new System.Windows.Forms.TextBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtComment = new System.Windows.Forms.RichTextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.rbthold = new System.Windows.Forms.RadioButton();
            this.rbtReject = new System.Windows.Forms.RadioButton();
            this.rbtApproved = new System.Windows.Forms.RadioButton();
            this.gvVacationRequestList = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.LBLFCYNAME = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.pnlvsaAttHistry.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvDesignationList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvVacationRequestList)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.BackgroundImage = global::garment_erp2.Properties.Resources.whatupp;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.pnlvsaAttHistry);
            this.panel1.Controls.Add(this.gvVacationRequestList);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1309, 620);
            this.panel1.TabIndex = 7;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(21, 49);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(85, 17);
            this.label6.TabIndex = 472;
            this.label6.Text = "LEAVE TYPE :";
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.rbtvisarenewa);
            this.panel3.Controls.Add(this.rbttermination);
            this.panel3.Controls.Add(this.rbtcancallation);
            this.panel3.Controls.Add(this.rbtvacation);
            this.panel3.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel3.Location = new System.Drawing.Point(161, 51);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(527, 31);
            this.panel3.TabIndex = 471;
            // 
            // rbtvisarenewa
            // 
            this.rbtvisarenewa.AutoSize = true;
            this.rbtvisarenewa.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.rbtvisarenewa.Location = new System.Drawing.Point(351, 3);
            this.rbtvisarenewa.Name = "rbtvisarenewa";
            this.rbtvisarenewa.Size = new System.Drawing.Size(122, 20);
            this.rbtvisarenewa.TabIndex = 474;
            this.rbtvisarenewa.TabStop = true;
            this.rbtvisarenewa.Text = "VISA RENEWAL";
            this.rbtvisarenewa.UseVisualStyleBackColor = true;
            this.rbtvisarenewa.CheckedChanged += new System.EventHandler(this.rbtvisarenewa_CheckedChanged);
            // 
            // rbttermination
            // 
            this.rbttermination.AutoSize = true;
            this.rbttermination.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.rbttermination.Location = new System.Drawing.Point(223, 3);
            this.rbttermination.Name = "rbttermination";
            this.rbttermination.Size = new System.Drawing.Size(127, 20);
            this.rbttermination.TabIndex = 472;
            this.rbttermination.Text = "OFFICIAL LEAVE";
            this.rbttermination.UseVisualStyleBackColor = true;
            this.rbttermination.CheckedChanged += new System.EventHandler(this.rbttermination_CheckedChanged);
            // 
            // rbtcancallation
            // 
            this.rbtcancallation.AutoSize = true;
            this.rbtcancallation.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.rbtcancallation.Location = new System.Drawing.Point(102, 3);
            this.rbtcancallation.Name = "rbtcancallation";
            this.rbtcancallation.Size = new System.Drawing.Size(122, 20);
            this.rbtcancallation.TabIndex = 471;
            this.rbtcancallation.Text = "CANCALATION";
            this.rbtcancallation.UseVisualStyleBackColor = true;
            this.rbtcancallation.CheckedChanged += new System.EventHandler(this.rbtcancallation_CheckedChanged);
            // 
            // rbtvacation
            // 
            this.rbtvacation.AutoSize = true;
            this.rbtvacation.Checked = true;
            this.rbtvacation.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.rbtvacation.Location = new System.Drawing.Point(3, 3);
            this.rbtvacation.Name = "rbtvacation";
            this.rbtvacation.Size = new System.Drawing.Size(94, 20);
            this.rbtvacation.TabIndex = 470;
            this.rbtvacation.TabStop = true;
            this.rbtvacation.Text = "VACATION";
            this.rbtvacation.UseVisualStyleBackColor = true;
            this.rbtvacation.CheckedChanged += new System.EventHandler(this.rbtvacation_CheckedChanged);
            // 
            // pnlvsaAttHistry
            // 
            this.pnlvsaAttHistry.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.pnlvsaAttHistry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlvsaAttHistry.Controls.Add(this.LBLFCYNAME);
            this.pnlvsaAttHistry.Controls.Add(this.label9);
            this.pnlvsaAttHistry.Controls.Add(this.label7);
            this.pnlvsaAttHistry.Controls.Add(this.gvDesignationList);
            this.pnlvsaAttHistry.Controls.Add(this.LBLEMPNAME);
            this.pnlvsaAttHistry.Controls.Add(this.pictureBox1);
            this.pnlvsaAttHistry.Controls.Add(this.LBLLEAVETYPE);
            this.pnlvsaAttHistry.Controls.Add(this.label4);
            this.pnlvsaAttHistry.Controls.Add(this.lblvacationid);
            this.pnlvsaAttHistry.Controls.Add(this.dtpfrom);
            this.pnlvsaAttHistry.Controls.Add(this.lblfrom);
            this.pnlvsaAttHistry.Controls.Add(this.dtpto);
            this.pnlvsaAttHistry.Controls.Add(this.lblto);
            this.pnlvsaAttHistry.Controls.Add(this.label3);
            this.pnlvsaAttHistry.Controls.Add(this.label2);
            this.pnlvsaAttHistry.Controls.Add(this.txtempid);
            this.pnlvsaAttHistry.Controls.Add(this.btnClear);
            this.pnlvsaAttHistry.Controls.Add(this.btnSave);
            this.pnlvsaAttHistry.Controls.Add(this.txtComment);
            this.pnlvsaAttHistry.Controls.Add(this.label1);
            this.pnlvsaAttHistry.Controls.Add(this.panel2);
            this.pnlvsaAttHistry.Location = new System.Drawing.Point(156, 106);
            this.pnlvsaAttHistry.Name = "pnlvsaAttHistry";
            this.pnlvsaAttHistry.Size = new System.Drawing.Size(1064, 454);
            this.pnlvsaAttHistry.TabIndex = 419;
            this.pnlvsaAttHistry.Visible = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(226, 419);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(250, 17);
            this.label7.TabIndex = 541;
            this.label7.Text = "DESIGNATION WISE EMPLOYEE LIST";
            // 
            // gvDesignationList
            // 
            this.gvDesignationList.AllowUserToAddRows = false;
            this.gvDesignationList.AllowUserToDeleteRows = false;
            this.gvDesignationList.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.gvDesignationList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvDesignationList.Location = new System.Drawing.Point(482, 270);
            this.gvDesignationList.Name = "gvDesignationList";
            this.gvDesignationList.Size = new System.Drawing.Size(535, 166);
            this.gvDesignationList.TabIndex = 540;
            // 
            // LBLEMPNAME
            // 
            this.LBLEMPNAME.AutoSize = true;
            this.LBLEMPNAME.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LBLEMPNAME.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLEMPNAME.Location = new System.Drawing.Point(559, 237);
            this.LBLEMPNAME.Name = "LBLEMPNAME";
            this.LBLEMPNAME.Size = new System.Drawing.Size(86, 17);
            this.LBLEMPNAME.TabIndex = 539;
            this.LBLEMPNAME.Text = "EMP NAME ";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Image = global::garment_erp2.Properties.Resources.employee;
            this.pictureBox1.Location = new System.Drawing.Point(482, 17);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(218, 217);
            this.pictureBox1.TabIndex = 538;
            this.pictureBox1.TabStop = false;
            // 
            // LBLLEAVETYPE
            // 
            this.LBLLEAVETYPE.AutoSize = true;
            this.LBLLEAVETYPE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LBLLEAVETYPE.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLLEAVETYPE.Location = new System.Drawing.Point(858, 16);
            this.LBLLEAVETYPE.Name = "LBLLEAVETYPE";
            this.LBLLEAVETYPE.Size = new System.Drawing.Size(17, 21);
            this.LBLLEAVETYPE.TabIndex = 477;
            this.LBLLEAVETYPE.Text = "-";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(706, 15);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 21);
            this.label4.TabIndex = 476;
            this.label4.Text = "LEAVE TYPE :";
            // 
            // lblvacationid
            // 
            this.lblvacationid.AutoSize = true;
            this.lblvacationid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblvacationid.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblvacationid.Location = new System.Drawing.Point(24, 389);
            this.lblvacationid.Name = "lblvacationid";
            this.lblvacationid.Size = new System.Drawing.Size(17, 21);
            this.lblvacationid.TabIndex = 475;
            this.lblvacationid.Text = "-";
            this.lblvacationid.Visible = false;
            // 
            // dtpfrom
            // 
            this.dtpfrom.Location = new System.Drawing.Point(143, 117);
            this.dtpfrom.Name = "dtpfrom";
            this.dtpfrom.Size = new System.Drawing.Size(186, 20);
            this.dtpfrom.TabIndex = 474;
            // 
            // lblfrom
            // 
            this.lblfrom.AutoSize = true;
            this.lblfrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblfrom.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblfrom.Location = new System.Drawing.Point(46, 116);
            this.lblfrom.Name = "lblfrom";
            this.lblfrom.Size = new System.Drawing.Size(63, 21);
            this.lblfrom.TabIndex = 473;
            this.lblfrom.Text = "FROM :";
            // 
            // dtpto
            // 
            this.dtpto.Location = new System.Drawing.Point(143, 149);
            this.dtpto.Name = "dtpto";
            this.dtpto.Size = new System.Drawing.Size(187, 20);
            this.dtpto.TabIndex = 472;
            // 
            // lblto
            // 
            this.lblto.AutoSize = true;
            this.lblto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblto.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblto.Location = new System.Drawing.Point(70, 148);
            this.lblto.Name = "lblto";
            this.lblto.Size = new System.Drawing.Size(39, 21);
            this.lblto.TabIndex = 471;
            this.lblto.Text = "TO :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(40, 57);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 17);
            this.label3.TabIndex = 415;
            this.label3.Text = "STATUS :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(44, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 17);
            this.label2.TabIndex = 414;
            this.label2.Text = "EMP ID :";
            // 
            // txtempid
            // 
            this.txtempid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtempid.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtempid.Location = new System.Drawing.Point(143, 17);
            this.txtempid.Name = "txtempid";
            this.txtempid.Size = new System.Drawing.Size(134, 23);
            this.txtempid.TabIndex = 0;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClear.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.Black;
            this.btnClear.Location = new System.Drawing.Point(270, 260);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(104, 30);
            this.btnClear.TabIndex = 8;
            this.btnClear.Text = "&Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.Black;
            this.btnSave.Location = new System.Drawing.Point(143, 260);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(116, 30);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtComment
            // 
            this.txtComment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtComment.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComment.Location = new System.Drawing.Point(143, 187);
            this.txtComment.Name = "txtComment";
            this.txtComment.Size = new System.Drawing.Size(321, 67);
            this.txtComment.TabIndex = 6;
            this.txtComment.Text = "";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(18, 187);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 17);
            this.label1.TabIndex = 409;
            this.label1.Text = "COMMENT ::";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.rbthold);
            this.panel2.Controls.Add(this.rbtReject);
            this.panel2.Controls.Add(this.rbtApproved);
            this.panel2.Location = new System.Drawing.Point(143, 57);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(321, 45);
            this.panel2.TabIndex = 1;
            // 
            // rbthold
            // 
            this.rbthold.AutoSize = true;
            this.rbthold.Location = new System.Drawing.Point(175, 13);
            this.rbthold.Name = "rbthold";
            this.rbthold.Size = new System.Drawing.Size(55, 17);
            this.rbthold.TabIndex = 4;
            this.rbthold.TabStop = true;
            this.rbthold.Text = "HOLD";
            this.rbthold.UseVisualStyleBackColor = true;
            // 
            // rbtReject
            // 
            this.rbtReject.AutoSize = true;
            this.rbtReject.Location = new System.Drawing.Point(93, 13);
            this.rbtReject.Name = "rbtReject";
            this.rbtReject.Size = new System.Drawing.Size(66, 17);
            this.rbtReject.TabIndex = 3;
            this.rbtReject.TabStop = true;
            this.rbtReject.Text = "REJECT";
            this.rbtReject.UseVisualStyleBackColor = true;
            // 
            // rbtApproved
            // 
            this.rbtApproved.AutoSize = true;
            this.rbtApproved.Location = new System.Drawing.Point(3, 13);
            this.rbtApproved.Name = "rbtApproved";
            this.rbtApproved.Size = new System.Drawing.Size(84, 17);
            this.rbtApproved.TabIndex = 2;
            this.rbtApproved.TabStop = true;
            this.rbtApproved.Text = "APPROVED";
            this.rbtApproved.UseVisualStyleBackColor = true;
            // 
            // gvVacationRequestList
            // 
            this.gvVacationRequestList.AllowUserToAddRows = false;
            this.gvVacationRequestList.AllowUserToDeleteRows = false;
            this.gvVacationRequestList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvVacationRequestList.Location = new System.Drawing.Point(21, 86);
            this.gvVacationRequestList.Name = "gvVacationRequestList";
            this.gvVacationRequestList.ReadOnly = true;
            this.gvVacationRequestList.Size = new System.Drawing.Size(1244, 500);
            this.gvVacationRequestList.TabIndex = 418;
            this.gvVacationRequestList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvVacationRequestList_CellClick);
            this.gvVacationRequestList.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvVacationRequestList_RowPostPaint);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(261, 8);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(836, 33);
            this.label5.TabIndex = 411;
            this.label5.Text = "PENDING APPROVAL EMPLOYEE VACATION/CANCALLATION LIST";
            // 
            // LBLFCYNAME
            // 
            this.LBLFCYNAME.AutoSize = true;
            this.LBLFCYNAME.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LBLFCYNAME.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLFCYNAME.Location = new System.Drawing.Point(858, 68);
            this.LBLFCYNAME.Name = "LBLFCYNAME";
            this.LBLFCYNAME.Size = new System.Drawing.Size(17, 21);
            this.LBLFCYNAME.TabIndex = 543;
            this.LBLFCYNAME.Text = "-";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label9.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(706, 67);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(138, 21);
            this.label9.TabIndex = 542;
            this.label9.Text = "FACTORY NAME :";
            // 
            // EmployeeVacationAuthentication
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1309, 620);
            this.Controls.Add(this.panel1);
            this.Name = "EmployeeVacationAuthentication";
            this.Text = "EmployeeVacation/CancellationAuthentication";
            this.Load += new System.EventHandler(this.EmployeeVacationAuthentication_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.pnlvsaAttHistry.ResumeLayout(false);
            this.pnlvsaAttHistry.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvDesignationList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvVacationRequestList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnlvsaAttHistry;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtempid;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.RichTextBox txtComment;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton rbtReject;
        private System.Windows.Forms.RadioButton rbtApproved;
        private System.Windows.Forms.DataGridView gvVacationRequestList;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RadioButton rbthold;
        private System.Windows.Forms.DateTimePicker dtpfrom;
        private System.Windows.Forms.Label lblfrom;
        private System.Windows.Forms.DateTimePicker dtpto;
        private System.Windows.Forms.Label lblto;
        private System.Windows.Forms.Label lblvacationid;
        private System.Windows.Forms.Label LBLLEAVETYPE;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.RadioButton rbttermination;
        private System.Windows.Forms.RadioButton rbtcancallation;
        private System.Windows.Forms.RadioButton rbtvacation;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.RadioButton rbtvisarenewa;
        private System.Windows.Forms.Label LBLEMPNAME;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridView gvDesignationList;
        private System.Windows.Forms.Label LBLFCYNAME;
        private System.Windows.Forms.Label label9;
    }
}