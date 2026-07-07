namespace garment_erp2.fabricstore
{
    partial class poissueddetails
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
            this.gvfabricprint = new System.Windows.Forms.DataGridView();
            this.btnclear = new System.Windows.Forms.Button();
            this.TXTETFNO = new System.Windows.Forms.TextBox();
            this.btnsearch = new System.Windows.Forms.Button();
            this.btnprint = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.TXTFBDONO = new System.Windows.Forms.TextBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtcompanyrollno = new System.Windows.Forms.TextBox();
            this.chkcmproll = new System.Windows.Forms.CheckBox();
            this.txtlpono = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.chklpono1 = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtcolor = new System.Windows.Forms.TextBox();
            this.chkcolor = new System.Windows.Forms.CheckBox();
            this.label9 = new System.Windows.Forms.Label();
            this.TXTPONO = new System.Windows.Forms.TextBox();
            this.chklpono = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.chkdate = new System.Windows.Forms.CheckBox();
            this.chketfno = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.dptto = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.dptfrom = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.GVROLLS = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.gvfabricprint)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVROLLS)).BeginInit();
            this.SuspendLayout();
            // 
            // gvfabricprint
            // 
            this.gvfabricprint.AllowUserToAddRows = false;
            this.gvfabricprint.AllowUserToOrderColumns = true;
            this.gvfabricprint.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvfabricprint.Location = new System.Drawing.Point(5, 3);
            this.gvfabricprint.Name = "gvfabricprint";
            this.gvfabricprint.Size = new System.Drawing.Size(1192, 367);
            this.gvfabricprint.TabIndex = 252;
            this.gvfabricprint.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvfabricprint_CellContentClick);
            this.gvfabricprint.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvfabricprint_RowPostPaint);
            // 
            // btnclear
            // 
            this.btnclear.BackColor = System.Drawing.Color.White;
            this.btnclear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnclear.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnclear.Location = new System.Drawing.Point(503, 151);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(71, 27);
            this.btnclear.TabIndex = 257;
            this.btnclear.Text = "&CLEAR";
            this.btnclear.UseVisualStyleBackColor = false;
            // 
            // TXTETFNO
            // 
            this.TXTETFNO.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TXTETFNO.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.TXTETFNO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTETFNO.Location = new System.Drawing.Point(126, 96);
            this.TXTETFNO.Name = "TXTETFNO";
            this.TXTETFNO.Size = new System.Drawing.Size(207, 20);
            this.TXTETFNO.TabIndex = 259;
            this.TXTETFNO.TextChanged += new System.EventHandler(this.txtgrvno_TextChanged);
            this.TXTETFNO.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TXTETFNO_KeyDown);
            // 
            // btnsearch
            // 
            this.btnsearch.BackColor = System.Drawing.Color.White;
            this.btnsearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsearch.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnsearch.Location = new System.Drawing.Point(421, 151);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(76, 27);
            this.btnsearch.TabIndex = 256;
            this.btnsearch.Text = "&SEARCH ";
            this.btnsearch.UseVisualStyleBackColor = false;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            // 
            // btnprint
            // 
            this.btnprint.BackColor = System.Drawing.Color.White;
            this.btnprint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnprint.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnprint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnprint.Location = new System.Drawing.Point(1050, 127);
            this.btnprint.Name = "btnprint";
            this.btnprint.Size = new System.Drawing.Size(130, 48);
            this.btnprint.TabIndex = 260;
            this.btnprint.Text = "&Print (ROLL WISE)";
            this.btnprint.UseVisualStyleBackColor = false;
            this.btnprint.Click += new System.EventHandler(this.btnprint_Click);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.TXTFBDONO);
            this.panel1.Controls.Add(this.checkBox1);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.txtcompanyrollno);
            this.panel1.Controls.Add(this.chkcmproll);
            this.panel1.Controls.Add(this.txtlpono);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.chklpono1);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.btnprint);
            this.panel1.Controls.Add(this.txtcolor);
            this.panel1.Controls.Add(this.TXTETFNO);
            this.panel1.Controls.Add(this.btnclear);
            this.panel1.Controls.Add(this.chkcolor);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.btnsearch);
            this.panel1.Controls.Add(this.TXTPONO);
            this.panel1.Controls.Add(this.chklpono);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.chkdate);
            this.panel1.Controls.Add(this.chketfno);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label26);
            this.panel1.Controls.Add(this.dptto);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.dptfrom);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Location = new System.Drawing.Point(21, 8);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1204, 186);
            this.panel1.TabIndex = 261;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // TXTFBDONO
            // 
            this.TXTFBDONO.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TXTFBDONO.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.TXTFBDONO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTFBDONO.Location = new System.Drawing.Point(554, 98);
            this.TXTFBDONO.Name = "TXTFBDONO";
            this.TXTFBDONO.Size = new System.Drawing.Size(198, 20);
            this.TXTFBDONO.TabIndex = 269;
            this.TXTFBDONO.TextChanged += new System.EventHandler(this.TXTFBDONO_TextChanged);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(400, 98);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(15, 14);
            this.checkBox1.TabIndex = 267;
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(432, 97);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(118, 15);
            this.label7.TabIndex = 268;
            this.label7.Text = "FB VOUCHER NO";
            // 
            // txtcompanyrollno
            // 
            this.txtcompanyrollno.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtcompanyrollno.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtcompanyrollno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcompanyrollno.Location = new System.Drawing.Point(555, 65);
            this.txtcompanyrollno.Name = "txtcompanyrollno";
            this.txtcompanyrollno.Size = new System.Drawing.Size(198, 20);
            this.txtcompanyrollno.TabIndex = 266;
            this.txtcompanyrollno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtcompanyrollno_KeyDown);
            // 
            // chkcmproll
            // 
            this.chkcmproll.AutoSize = true;
            this.chkcmproll.Location = new System.Drawing.Point(400, 65);
            this.chkcmproll.Name = "chkcmproll";
            this.chkcmproll.Size = new System.Drawing.Size(15, 14);
            this.chkcmproll.TabIndex = 264;
            this.chkcmproll.UseVisualStyleBackColor = true;
            this.chkcmproll.CheckedChanged += new System.EventHandler(this.chkcmproll_CheckedChanged);
            // 
            // txtlpono
            // 
            this.txtlpono.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtlpono.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtlpono.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtlpono.Location = new System.Drawing.Point(126, 155);
            this.txtlpono.Name = "txtlpono";
            this.txtlpono.Size = new System.Drawing.Size(207, 20);
            this.txtlpono.TabIndex = 263;
            this.txtlpono.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtlpono_KeyDown);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(432, 64);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(117, 15);
            this.label5.TabIndex = 265;
            this.label5.Text = "COMPANY ROLL:";
            // 
            // chklpono1
            // 
            this.chklpono1.AutoSize = true;
            this.chklpono1.Location = new System.Drawing.Point(15, 159);
            this.chklpono1.Name = "chklpono1";
            this.chklpono1.Size = new System.Drawing.Size(15, 14);
            this.chklpono1.TabIndex = 261;
            this.chklpono1.UseVisualStyleBackColor = true;
            this.chklpono1.CheckedChanged += new System.EventHandler(this.chklpono1_CheckedChanged_1);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(47, 157);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(66, 15);
            this.label3.TabIndex = 262;
            this.label3.Text = "LPO NO :";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // txtcolor
            // 
            this.txtcolor.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtcolor.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtcolor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcolor.Location = new System.Drawing.Point(126, 127);
            this.txtcolor.Name = "txtcolor";
            this.txtcolor.Size = new System.Drawing.Size(207, 20);
            this.txtcolor.TabIndex = 225;
            this.txtcolor.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtcolor_KeyDown);
            // 
            // chkcolor
            // 
            this.chkcolor.AutoSize = true;
            this.chkcolor.Location = new System.Drawing.Point(15, 129);
            this.chkcolor.Name = "chkcolor";
            this.chkcolor.Size = new System.Drawing.Size(15, 14);
            this.chkcolor.TabIndex = 223;
            this.chkcolor.UseVisualStyleBackColor = true;
            this.chkcolor.CheckedChanged += new System.EventHandler(this.chkcolor_CheckedChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(47, 127);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(54, 15);
            this.label9.TabIndex = 224;
            this.label9.Text = "COLOR";
            // 
            // TXTPONO
            // 
            this.TXTPONO.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TXTPONO.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.TXTPONO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTPONO.Location = new System.Drawing.Point(126, 65);
            this.TXTPONO.Name = "TXTPONO";
            this.TXTPONO.Size = new System.Drawing.Size(207, 20);
            this.TXTPONO.TabIndex = 216;
            this.TXTPONO.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TXTPONO_KeyDown);
            // 
            // chklpono
            // 
            this.chklpono.AutoSize = true;
            this.chklpono.Location = new System.Drawing.Point(15, 67);
            this.chklpono.Name = "chklpono";
            this.chklpono.Size = new System.Drawing.Size(15, 14);
            this.chklpono.TabIndex = 214;
            this.chklpono.UseVisualStyleBackColor = true;
            this.chklpono.CheckedChanged += new System.EventHandler(this.chklpono_CheckedChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(47, 65);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(54, 15);
            this.label6.TabIndex = 215;
            this.label6.Text = "PO NO ";
            // 
            // chkdate
            // 
            this.chkdate.AutoSize = true;
            this.chkdate.Location = new System.Drawing.Point(15, 38);
            this.chkdate.Name = "chkdate";
            this.chkdate.Size = new System.Drawing.Size(15, 14);
            this.chkdate.TabIndex = 213;
            this.chkdate.UseVisualStyleBackColor = true;
            this.chkdate.CheckedChanged += new System.EventHandler(this.chkdate_CheckedChanged);
            // 
            // chketfno
            // 
            this.chketfno.AutoSize = true;
            this.chketfno.Location = new System.Drawing.Point(15, 98);
            this.chketfno.Name = "chketfno";
            this.chketfno.Size = new System.Drawing.Size(15, 14);
            this.chketfno.TabIndex = 210;
            this.chketfno.UseVisualStyleBackColor = true;
            this.chketfno.CheckedChanged += new System.EventHandler(this.chketfno_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(432, 32);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(27, 15);
            this.label2.TabIndex = 145;
            this.label2.Text = "To:";
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.Location = new System.Drawing.Point(47, 96);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(56, 15);
            this.label26.TabIndex = 211;
            this.label26.Text = "ETF NO";
            // 
            // dptto
            // 
            this.dptto.Location = new System.Drawing.Point(553, 32);
            this.dptto.Name = "dptto";
            this.dptto.Size = new System.Drawing.Size(199, 20);
            this.dptto.TabIndex = 144;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(47, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(45, 15);
            this.label1.TabIndex = 143;
            this.label1.Text = "Date :";
            // 
            // dptfrom
            // 
            this.dptfrom.Location = new System.Drawing.Point(126, 32);
            this.dptfrom.Name = "dptfrom";
            this.dptfrom.Size = new System.Drawing.Size(207, 20);
            this.dptfrom.TabIndex = 142;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(4, 5);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(237, 15);
            this.label4.TabIndex = 51;
            this.label4.Text = "SEARCH  FABRIC ISSUED DETAILS ";
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.tabControl1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1237, 623);
            this.panel2.TabIndex = 262;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(11, 199);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1213, 411);
            this.tabControl1.TabIndex = 261;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.tabPage1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.tabPage1.Controls.Add(this.gvfabricprint);
            this.tabPage1.ForeColor = System.Drawing.Color.Black;
            this.tabPage1.Location = new System.Drawing.Point(4, 27);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1205, 380);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "PO ISSUED VOUCHER ";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage2.Controls.Add(this.GVROLLS);
            this.tabPage2.Location = new System.Drawing.Point(4, 27);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1205, 380);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "ISSUED ROLL\'S LIST";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // GVROLLS
            // 
            this.GVROLLS.AllowUserToAddRows = false;
            this.GVROLLS.AllowUserToOrderColumns = true;
            this.GVROLLS.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVROLLS.Location = new System.Drawing.Point(13, 6);
            this.GVROLLS.Name = "GVROLLS";
            this.GVROLLS.Size = new System.Drawing.Size(1184, 366);
            this.GVROLLS.TabIndex = 260;
            this.GVROLLS.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GVROLLS_RowPostPaint);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button1.Location = new System.Drawing.Point(799, 127);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(225, 48);
            this.button1.TabIndex = 270;
            this.button1.Text = "&DO PRINT SUMMARY";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // poissueddetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1237, 623);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Name = "poissueddetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FABRIC ISSUED DETAILS";
            this.Load += new System.EventHandler(this.poissueddetails_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gvfabricprint)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.GVROLLS)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView gvfabricprint;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.TextBox TXTETFNO;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.Button btnprint;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtcolor;
        private System.Windows.Forms.CheckBox chkcolor;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox TXTPONO;
        private System.Windows.Forms.CheckBox chklpono;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckBox chkdate;
        private System.Windows.Forms.CheckBox chketfno;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.DateTimePicker dptto;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dptfrom;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView GVROLLS;
        private System.Windows.Forms.TextBox txtlpono;
        private System.Windows.Forms.CheckBox chklpono1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtcompanyrollno;
        private System.Windows.Forms.CheckBox chkcmproll;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox TXTFBDONO;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button1;
    }
}