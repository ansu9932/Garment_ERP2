namespace garment_erp2.PRODUCTION
{
    partial class PODETAILS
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lbltotalpoqty = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.btnsearch = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.gvpodetails = new System.Windows.Forms.DataGridView();
            this.ddlyear = new System.Windows.Forms.ComboBox();
            this.chkyear = new System.Windows.Forms.CheckBox();
            this.chkusername = new System.Windows.Forms.CheckBox();
            this.chketfno = new System.Windows.Forms.CheckBox();
            this.chketno = new System.Windows.Forms.CheckBox();
            this.chkdeleverywise = new System.Windows.Forms.CheckBox();
            this.chkbuyerorderno = new System.Windows.Forms.CheckBox();
            this.chkbrandname = new System.Windows.Forms.CheckBox();
            this.ddlbrandname = new System.Windows.Forms.ComboBox();
            this.TXTBUYERORDERNO = new System.Windows.Forms.TextBox();
            this.btnadditemname = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.txtsearchetfno = new System.Windows.Forms.TextBox();
            this.cmbdeleverywise = new System.Windows.Forms.ComboBox();
            this.txtsearchetno = new System.Windows.Forms.TextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label26 = new System.Windows.Forms.Label();
            this.txtitemname = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvpodetails)).BeginInit();
            this.SuspendLayout();
            // 
            // lbltotalpoqty
            // 
            this.lbltotalpoqty.AutoSize = true;
            this.lbltotalpoqty.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbltotalpoqty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotalpoqty.ForeColor = System.Drawing.Color.Blue;
            this.lbltotalpoqty.Location = new System.Drawing.Point(101, 105);
            this.lbltotalpoqty.Name = "lbltotalpoqty";
            this.lbltotalpoqty.Size = new System.Drawing.Size(17, 17);
            this.lbltotalpoqty.TabIndex = 241;
            this.lbltotalpoqty.Text = "0";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.DarkBlue;
            this.label6.Location = new System.Drawing.Point(6, 105);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(89, 17);
            this.label6.TabIndex = 240;
            this.label6.Text = "TOTAL QTY :";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.tabControl1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1362, 676);
            this.panel1.TabIndex = 2;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Location = new System.Drawing.Point(7, 1);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1346, 669);
            this.tabControl1.TabIndex = 242;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.tabPage1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage1.Controls.Add(this.btnsearch);
            this.tabPage1.Controls.Add(this.panel2);
            this.tabPage1.Controls.Add(this.gvpodetails);
            this.tabPage1.Controls.Add(this.ddlyear);
            this.tabPage1.Controls.Add(this.lbltotalpoqty);
            this.tabPage1.Controls.Add(this.chkyear);
            this.tabPage1.Controls.Add(this.chkusername);
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.chketfno);
            this.tabPage1.Controls.Add(this.chketno);
            this.tabPage1.Controls.Add(this.chkdeleverywise);
            this.tabPage1.Controls.Add(this.chkbuyerorderno);
            this.tabPage1.Controls.Add(this.chkbrandname);
            this.tabPage1.Controls.Add(this.ddlbrandname);
            this.tabPage1.Controls.Add(this.TXTBUYERORDERNO);
            this.tabPage1.Controls.Add(this.btnadditemname);
            this.tabPage1.Controls.Add(this.button1);
            this.tabPage1.Controls.Add(this.txtsearchetfno);
            this.tabPage1.Controls.Add(this.cmbdeleverywise);
            this.tabPage1.Controls.Add(this.txtsearchetno);
            this.tabPage1.Controls.Add(this.comboBox1);
            this.tabPage1.Controls.Add(this.label26);
            this.tabPage1.Controls.Add(this.txtitemname);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1338, 643);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "SEARCH DETAILS";
            // 
            // btnsearch
            // 
            this.btnsearch.BackColor = System.Drawing.Color.Tan;
            this.btnsearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsearch.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearch.ForeColor = System.Drawing.Color.Firebrick;
            this.btnsearch.Location = new System.Drawing.Point(1127, 53);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(189, 37);
            this.btnsearch.TabIndex = 266;
            this.btnsearch.Text = "&Search";
            this.btnsearch.UseVisualStyleBackColor = false;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Location = new System.Drawing.Point(-1, 96);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1338, 6);
            this.panel2.TabIndex = 265;
            // 
            // gvpodetails
            // 
            this.gvpodetails.AllowUserToAddRows = false;
            this.gvpodetails.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvpodetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gvpodetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Times New Roman", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvpodetails.DefaultCellStyle = dataGridViewCellStyle2;
            this.gvpodetails.Location = new System.Drawing.Point(6, 135);
            this.gvpodetails.Name = "gvpodetails";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvpodetails.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gvpodetails.Size = new System.Drawing.Size(1331, 496);
            this.gvpodetails.TabIndex = 243;
            this.gvpodetails.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvpodetails_CellDoubleClick);
            this.gvpodetails.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.gvpodetails_RowPrePaint);
            this.gvpodetails.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvpodetails_RowPostPaint);
            this.gvpodetails.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvpodetails_CellClick);
            this.gvpodetails.SelectionChanged += new System.EventHandler(this.gvpodetails_SelectionChanged);
            this.gvpodetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvpodetails_CellContentClick);
            // 
            // ddlyear
            // 
            this.ddlyear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlyear.FormattingEnabled = true;
            this.ddlyear.Items.AddRange(new object[] {
            "--SELECT--"});
            this.ddlyear.Location = new System.Drawing.Point(903, 50);
            this.ddlyear.Name = "ddlyear";
            this.ddlyear.Size = new System.Drawing.Size(169, 21);
            this.ddlyear.TabIndex = 264;
            // 
            // chkyear
            // 
            this.chkyear.AutoSize = true;
            this.chkyear.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkyear.ForeColor = System.Drawing.Color.DarkBlue;
            this.chkyear.Location = new System.Drawing.Point(761, 54);
            this.chkyear.Name = "chkyear";
            this.chkyear.Size = new System.Drawing.Size(63, 17);
            this.chkyear.TabIndex = 263;
            this.chkyear.Text = "YEAR:";
            this.chkyear.UseVisualStyleBackColor = false;
            this.chkyear.CheckedChanged += new System.EventHandler(this.chkyear_CheckedChanged);
            // 
            // chkusername
            // 
            this.chkusername.AutoSize = true;
            this.chkusername.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkusername.ForeColor = System.Drawing.Color.DarkBlue;
            this.chkusername.Location = new System.Drawing.Point(5, 57);
            this.chkusername.Name = "chkusername";
            this.chkusername.Size = new System.Drawing.Size(99, 17);
            this.chkusername.TabIndex = 262;
            this.chkusername.Text = "USERNAME:";
            this.chkusername.UseVisualStyleBackColor = false;
            this.chkusername.CheckedChanged += new System.EventHandler(this.chkusername_CheckedChanged);
            // 
            // chketfno
            // 
            this.chketfno.AutoSize = true;
            this.chketfno.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chketfno.ForeColor = System.Drawing.Color.DarkBlue;
            this.chketfno.Location = new System.Drawing.Point(259, 57);
            this.chketfno.Name = "chketfno";
            this.chketfno.Size = new System.Drawing.Size(79, 17);
            this.chketfno.TabIndex = 261;
            this.chketfno.Text = "ETF NO :";
            this.chketfno.UseVisualStyleBackColor = false;
            this.chketfno.CheckedChanged += new System.EventHandler(this.chketfno_CheckedChanged);
            // 
            // chketno
            // 
            this.chketno.AutoSize = true;
            this.chketno.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chketno.ForeColor = System.Drawing.Color.DarkBlue;
            this.chketno.Location = new System.Drawing.Point(261, 13);
            this.chketno.Name = "chketno";
            this.chketno.Size = new System.Drawing.Size(72, 17);
            this.chketno.TabIndex = 260;
            this.chketno.Text = "ET NO :";
            this.chketno.UseVisualStyleBackColor = false;
            this.chketno.CheckedChanged += new System.EventHandler(this.chketno_CheckedChanged);
            // 
            // chkdeleverywise
            // 
            this.chkdeleverywise.AutoSize = true;
            this.chkdeleverywise.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkdeleverywise.ForeColor = System.Drawing.Color.DarkBlue;
            this.chkdeleverywise.Location = new System.Drawing.Point(478, 15);
            this.chkdeleverywise.Name = "chkdeleverywise";
            this.chkdeleverywise.Size = new System.Drawing.Size(131, 17);
            this.chkdeleverywise.TabIndex = 259;
            this.chkdeleverywise.Text = "DELEVERY WISE:";
            this.chkdeleverywise.UseVisualStyleBackColor = false;
            this.chkdeleverywise.CheckedChanged += new System.EventHandler(this.chkdeleverywise_CheckedChanged);
            // 
            // chkbuyerorderno
            // 
            this.chkbuyerorderno.AutoSize = true;
            this.chkbuyerorderno.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkbuyerorderno.ForeColor = System.Drawing.Color.DarkBlue;
            this.chkbuyerorderno.Location = new System.Drawing.Point(478, 55);
            this.chkbuyerorderno.Name = "chkbuyerorderno";
            this.chkbuyerorderno.Size = new System.Drawing.Size(142, 17);
            this.chkbuyerorderno.TabIndex = 258;
            this.chkbuyerorderno.Text = "BUYER ORDER NO:";
            this.chkbuyerorderno.UseVisualStyleBackColor = false;
            this.chkbuyerorderno.CheckedChanged += new System.EventHandler(this.chkbuyerorderno_CheckedChanged);
            // 
            // chkbrandname
            // 
            this.chkbrandname.AutoSize = true;
            this.chkbrandname.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkbrandname.ForeColor = System.Drawing.Color.DarkBlue;
            this.chkbrandname.Location = new System.Drawing.Point(761, 13);
            this.chkbrandname.Name = "chkbrandname";
            this.chkbrandname.Size = new System.Drawing.Size(136, 17);
            this.chkbrandname.TabIndex = 242;
            this.chkbrandname.Text = "BRAND WISE LIST";
            this.chkbrandname.UseVisualStyleBackColor = false;
            this.chkbrandname.CheckedChanged += new System.EventHandler(this.chkbrandname_CheckedChanged);
            // 
            // ddlbrandname
            // 
            this.ddlbrandname.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlbrandname.FormattingEnabled = true;
            this.ddlbrandname.Items.AddRange(new object[] {
            "--SELECT--"});
            this.ddlbrandname.Location = new System.Drawing.Point(903, 12);
            this.ddlbrandname.Name = "ddlbrandname";
            this.ddlbrandname.Size = new System.Drawing.Size(169, 21);
            this.ddlbrandname.TabIndex = 257;
            // 
            // TXTBUYERORDERNO
            // 
            this.TXTBUYERORDERNO.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TXTBUYERORDERNO.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.TXTBUYERORDERNO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTBUYERORDERNO.Location = new System.Drawing.Point(626, 52);
            this.TXTBUYERORDERNO.Name = "TXTBUYERORDERNO";
            this.TXTBUYERORDERNO.Size = new System.Drawing.Size(129, 20);
            this.TXTBUYERORDERNO.TabIndex = 250;
            this.TXTBUYERORDERNO.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TXTBUYERORDERNO_KeyDown);
            // 
            // btnadditemname
            // 
            this.btnadditemname.BackColor = System.Drawing.Color.Tan;
            this.btnadditemname.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnadditemname.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnadditemname.ForeColor = System.Drawing.Color.Firebrick;
            this.btnadditemname.Location = new System.Drawing.Point(1127, 103);
            this.btnadditemname.Name = "btnadditemname";
            this.btnadditemname.Size = new System.Drawing.Size(189, 26);
            this.btnadditemname.TabIndex = 252;
            this.btnadditemname.Text = "&Refresh";
            this.btnadditemname.UseVisualStyleBackColor = false;
            this.btnadditemname.Click += new System.EventHandler(this.btnadditemname_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Tan;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Firebrick;
            this.button1.Location = new System.Drawing.Point(1127, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(191, 39);
            this.button1.TabIndex = 253;
            this.button1.Text = "EXPORT TO EXCEL";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtsearchetfno
            // 
            this.txtsearchetfno.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtsearchetfno.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtsearchetfno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsearchetfno.Location = new System.Drawing.Point(343, 56);
            this.txtsearchetfno.Name = "txtsearchetfno";
            this.txtsearchetfno.Size = new System.Drawing.Size(128, 20);
            this.txtsearchetfno.TabIndex = 244;
            this.txtsearchetfno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsearchetfno_KeyDown);
            // 
            // cmbdeleverywise
            // 
            this.cmbdeleverywise.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbdeleverywise.FormattingEnabled = true;
            this.cmbdeleverywise.Items.AddRange(new object[] {
            "--SELECT--"});
            this.cmbdeleverywise.Location = new System.Drawing.Point(626, 13);
            this.cmbdeleverywise.Name = "cmbdeleverywise";
            this.cmbdeleverywise.Size = new System.Drawing.Size(129, 21);
            this.cmbdeleverywise.TabIndex = 255;
            this.cmbdeleverywise.SelectedIndexChanged += new System.EventHandler(this.cmbdeleverywise_SelectedIndexChanged);
            // 
            // txtsearchetno
            // 
            this.txtsearchetno.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtsearchetno.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtsearchetno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsearchetno.Location = new System.Drawing.Point(345, 13);
            this.txtsearchetno.Name = "txtsearchetno";
            this.txtsearchetno.Size = new System.Drawing.Size(125, 20);
            this.txtsearchetno.TabIndex = 245;
            this.txtsearchetno.TextChanged += new System.EventHandler(this.txtsearchetno_TextChanged_1);
            this.txtsearchetno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsearchetno_KeyDown);
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "--SELECT--"});
            this.comboBox1.Location = new System.Drawing.Point(106, 55);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(141, 21);
            this.comboBox1.TabIndex = 249;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.ForeColor = System.Drawing.Color.DarkBlue;
            this.label26.Location = new System.Drawing.Point(6, 11);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(54, 15);
            this.label26.TabIndex = 243;
            this.label26.Text = "PO NO:";
            // 
            // txtitemname
            // 
            this.txtitemname.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtitemname.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtitemname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtitemname.Location = new System.Drawing.Point(107, 11);
            this.txtitemname.Name = "txtitemname";
            this.txtitemname.Size = new System.Drawing.Size(141, 20);
            this.txtitemname.TabIndex = 242;
            this.txtitemname.TextChanged += new System.EventHandler(this.txtitemname_TextChanged);
            this.txtitemname.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtitemname_KeyDown_1);
            // 
            // PODETAILS
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1362, 676);
            this.Controls.Add(this.panel1);
            this.Name = "PODETAILS";
            this.Text = "PO MASTER CHART ";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.PODETAILS_Load);
            this.panel1.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvpodetails)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbltotalpoqty;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TextBox TXTBUYERORDERNO;
        private System.Windows.Forms.Button btnadditemname;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtsearchetfno;
        private System.Windows.Forms.ComboBox cmbdeleverywise;
        private System.Windows.Forms.TextBox txtsearchetno;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.TextBox txtitemname;
        private System.Windows.Forms.ComboBox ddlbrandname;
        private System.Windows.Forms.CheckBox chkbrandname;
        private System.Windows.Forms.CheckBox chkyear;
        private System.Windows.Forms.CheckBox chkusername;
        private System.Windows.Forms.CheckBox chketfno;
        private System.Windows.Forms.CheckBox chketno;
        private System.Windows.Forms.CheckBox chkdeleverywise;
        private System.Windows.Forms.CheckBox chkbuyerorderno;
        private System.Windows.Forms.ComboBox ddlyear;
        private System.Windows.Forms.DataGridView gvpodetails;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnsearch;
    }
}