namespace garment_erp2.fabricstore
{
    partial class pklistdetails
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
            this.components = new System.ComponentModel.Container();
            this.gvpklist = new System.Windows.Forms.DataGridView();
            this.chkSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtmark = new System.Windows.Forms.ComboBox();
            this.txtcolor = new System.Windows.Forms.ComboBox();
            this.txtlpono = new System.Windows.Forms.ComboBox();
            this.txtetfno = new System.Windows.Forms.ComboBox();
            this.ddlinvoiceno = new System.Windows.Forms.ComboBox();
            this.checkBox5 = new System.Windows.Forms.CheckBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.rbtall = new System.Windows.Forms.RadioButton();
            this.rbtyes = new System.Windows.Forms.RadioButton();
            this.rbtno = new System.Windows.Forms.RadioButton();
            this.TXTCOMPANYROLL = new System.Windows.Forms.TextBox();
            this.checkBox3 = new System.Windows.Forms.CheckBox();
            this.label7 = new System.Windows.Forms.Label();
            this.ddllocation = new System.Windows.Forms.ComboBox();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.label5 = new System.Windows.Forms.Label();
            this.CHKMARK = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.chkcolor = new System.Windows.Forms.CheckBox();
            this.label9 = new System.Windows.Forms.Label();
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
            this.btnprint = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.btnupdatepackinglist = new System.Windows.Forms.Button();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.copyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pasteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.button3 = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.button4 = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.GVLOCATION = new System.Windows.Forms.DataGridView();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.checkBox4 = new System.Windows.Forms.CheckBox();
            this.dataGridViewCheckBoxColumn2 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.label68 = new System.Windows.Forms.Label();
            this.TXTCOMPUTERNAME = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.gvpklist)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVLOCATION)).BeginInit();
            this.SuspendLayout();
            // 
            // gvpklist
            // 
            this.gvpklist.AllowUserToAddRows = false;
            this.gvpklist.AllowUserToOrderColumns = true;
            this.gvpklist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvpklist.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkSelect});
            this.gvpklist.Location = new System.Drawing.Point(3, 37);
            this.gvpklist.Name = "gvpklist";
            this.gvpklist.Size = new System.Drawing.Size(1249, 326);
            this.gvpklist.TabIndex = 252;
            this.gvpklist.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvfabricprint_CellContentClick);
            this.gvpklist.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvpklist_RowPostPaint);
            this.gvpklist.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.gvpklist_RowPrePaint);
            this.gvpklist.KeyDown += new System.Windows.Forms.KeyEventHandler(this.gvpklist_KeyDown);
            // 
            // chkSelect
            // 
            this.chkSelect.Frozen = true;
            this.chkSelect.HeaderText = "Select";
            this.chkSelect.Name = "chkSelect";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.txtmark);
            this.panel1.Controls.Add(this.txtcolor);
            this.panel1.Controls.Add(this.txtlpono);
            this.panel1.Controls.Add(this.txtetfno);
            this.panel1.Controls.Add(this.ddlinvoiceno);
            this.panel1.Controls.Add(this.checkBox5);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.TXTCOMPANYROLL);
            this.panel1.Controls.Add(this.checkBox3);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.ddllocation);
            this.panel1.Controls.Add(this.checkBox2);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.CHKMARK);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.btnDelete);
            this.panel1.Controls.Add(this.chkcolor);
            this.panel1.Controls.Add(this.label9);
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
            this.panel1.Location = new System.Drawing.Point(26, 4);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1264, 156);
            this.panel1.TabIndex = 253;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // txtmark
            // 
            this.txtmark.FormattingEnabled = true;
            this.txtmark.Location = new System.Drawing.Point(500, 62);
            this.txtmark.Name = "txtmark";
            this.txtmark.Size = new System.Drawing.Size(169, 21);
            this.txtmark.TabIndex = 269;
            // 
            // txtcolor
            // 
            this.txtcolor.FormattingEnabled = true;
            this.txtcolor.Location = new System.Drawing.Point(126, 126);
            this.txtcolor.Name = "txtcolor";
            this.txtcolor.Size = new System.Drawing.Size(194, 21);
            this.txtcolor.TabIndex = 268;
            // 
            // txtlpono
            // 
            this.txtlpono.FormattingEnabled = true;
            this.txtlpono.Location = new System.Drawing.Point(126, 64);
            this.txtlpono.Name = "txtlpono";
            this.txtlpono.Size = new System.Drawing.Size(194, 21);
            this.txtlpono.TabIndex = 267;
            // 
            // txtetfno
            // 
            this.txtetfno.FormattingEnabled = true;
            this.txtetfno.Location = new System.Drawing.Point(126, 96);
            this.txtetfno.Name = "txtetfno";
            this.txtetfno.Size = new System.Drawing.Size(194, 21);
            this.txtetfno.TabIndex = 266;
            // 
            // ddlinvoiceno
            // 
            this.ddlinvoiceno.FormattingEnabled = true;
            this.ddlinvoiceno.Location = new System.Drawing.Point(803, 80);
            this.ddlinvoiceno.Name = "ddlinvoiceno";
            this.ddlinvoiceno.Size = new System.Drawing.Size(169, 21);
            this.ddlinvoiceno.TabIndex = 265;
            // 
            // checkBox5
            // 
            this.checkBox5.AutoSize = true;
            this.checkBox5.Location = new System.Drawing.Point(689, 81);
            this.checkBox5.Name = "checkBox5";
            this.checkBox5.Size = new System.Drawing.Size(15, 14);
            this.checkBox5.TabIndex = 263;
            this.checkBox5.UseVisualStyleBackColor = true;
            this.checkBox5.CheckedChanged += new System.EventHandler(this.checkBox5_CheckedChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(707, 81);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(80, 15);
            this.label10.TabIndex = 264;
            this.label10.Text = "Invoice NO:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(692, 33);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(103, 15);
            this.label8.TabIndex = 262;
            this.label8.Text = "ROLL STATUS:";
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.rbtall);
            this.panel2.Controls.Add(this.rbtyes);
            this.panel2.Controls.Add(this.rbtno);
            this.panel2.Location = new System.Drawing.Point(803, 31);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(180, 31);
            this.panel2.TabIndex = 261;
            // 
            // rbtall
            // 
            this.rbtall.AutoSize = true;
            this.rbtall.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtall.Location = new System.Drawing.Point(123, 5);
            this.rbtall.Name = "rbtall";
            this.rbtall.Size = new System.Drawing.Size(52, 20);
            this.rbtall.TabIndex = 254;
            this.rbtall.TabStop = true;
            this.rbtall.Text = "ALL";
            this.rbtall.UseVisualStyleBackColor = true;
            // 
            // rbtyes
            // 
            this.rbtyes.AutoSize = true;
            this.rbtyes.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtyes.Location = new System.Drawing.Point(4, 5);
            this.rbtyes.Name = "rbtyes";
            this.rbtyes.Size = new System.Drawing.Size(56, 20);
            this.rbtyes.TabIndex = 253;
            this.rbtyes.TabStop = true;
            this.rbtyes.Text = "YES";
            this.rbtyes.UseVisualStyleBackColor = true;
            // 
            // rbtno
            // 
            this.rbtno.AutoSize = true;
            this.rbtno.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtno.Location = new System.Drawing.Point(69, 5);
            this.rbtno.Name = "rbtno";
            this.rbtno.Size = new System.Drawing.Size(48, 20);
            this.rbtno.TabIndex = 0;
            this.rbtno.TabStop = true;
            this.rbtno.Text = "NO";
            this.rbtno.UseVisualStyleBackColor = true;
            // 
            // TXTCOMPANYROLL
            // 
            this.TXTCOMPANYROLL.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TXTCOMPANYROLL.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.TXTCOMPANYROLL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTCOMPANYROLL.Location = new System.Drawing.Point(500, 131);
            this.TXTCOMPANYROLL.Name = "TXTCOMPANYROLL";
            this.TXTCOMPANYROLL.Size = new System.Drawing.Size(169, 20);
            this.TXTCOMPANYROLL.TabIndex = 260;
            this.TXTCOMPANYROLL.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TXTCOMPANYROLL_KeyDown);
            // 
            // checkBox3
            // 
            this.checkBox3.AutoSize = true;
            this.checkBox3.Location = new System.Drawing.Point(359, 133);
            this.checkBox3.Name = "checkBox3";
            this.checkBox3.Size = new System.Drawing.Size(15, 14);
            this.checkBox3.TabIndex = 241;
            this.checkBox3.UseVisualStyleBackColor = true;
            this.checkBox3.CheckedChanged += new System.EventHandler(this.checkBox3_CheckedChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(377, 133);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(117, 15);
            this.label7.TabIndex = 242;
            this.label7.Text = "COMPANY ROLL:";
            // 
            // ddllocation
            // 
            this.ddllocation.FormattingEnabled = true;
            this.ddllocation.Location = new System.Drawing.Point(500, 98);
            this.ddllocation.Name = "ddllocation";
            this.ddllocation.Size = new System.Drawing.Size(169, 21);
            this.ddllocation.TabIndex = 240;
            this.ddllocation.SelectedIndexChanged += new System.EventHandler(this.ddllocation_SelectedIndexChanged);
            this.ddllocation.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ddllocation_KeyDown);
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Location = new System.Drawing.Point(359, 101);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(15, 14);
            this.checkBox2.TabIndex = 238;
            this.checkBox2.UseVisualStyleBackColor = true;
            this.checkBox2.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(377, 101);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(66, 15);
            this.label5.TabIndex = 239;
            this.label5.Text = "Location:";
            // 
            // CHKMARK
            // 
            this.CHKMARK.AutoSize = true;
            this.CHKMARK.Location = new System.Drawing.Point(359, 67);
            this.CHKMARK.Name = "CHKMARK";
            this.CHKMARK.Size = new System.Drawing.Size(15, 14);
            this.CHKMARK.TabIndex = 234;
            this.CHKMARK.UseVisualStyleBackColor = true;
            this.CHKMARK.CheckedChanged += new System.EventHandler(this.CHKMARK_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(380, 67);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(50, 15);
            this.label3.TabIndex = 235;
            this.label3.Text = "MARK:";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button1.Location = new System.Drawing.Point(1005, 127);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(72, 24);
            this.button1.TabIndex = 233;
            this.button1.Text = "&CLEAR";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.BackColor = System.Drawing.Color.White;
            this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnDelete.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnDelete.Location = new System.Drawing.Point(927, 126);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(72, 25);
            this.btnDelete.TabIndex = 232;
            this.btnDelete.Text = "&SEARCH";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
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
            // chklpono
            // 
            this.chklpono.AutoSize = true;
            this.chklpono.Location = new System.Drawing.Point(15, 69);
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
            this.label6.Location = new System.Drawing.Point(47, 67);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(58, 15);
            this.label6.TabIndex = 215;
            this.label6.Text = "LPO NO";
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
            this.label2.Location = new System.Drawing.Point(385, 31);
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
            this.dptto.Location = new System.Drawing.Point(500, 32);
            this.dptto.Name = "dptto";
            this.dptto.Size = new System.Drawing.Size(169, 20);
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
            this.dptfrom.Size = new System.Drawing.Size(194, 20);
            this.dptfrom.TabIndex = 142;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(4, 5);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(258, 15);
            this.label4.TabIndex = 51;
            this.label4.Text = "SEARCH FABRIC PACKING LIST PANEL";
            // 
            // btnprint
            // 
            this.btnprint.BackColor = System.Drawing.Color.White;
            this.btnprint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnprint.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnprint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnprint.Location = new System.Drawing.Point(1181, 177);
            this.btnprint.Name = "btnprint";
            this.btnprint.Size = new System.Drawing.Size(87, 25);
            this.btnprint.TabIndex = 254;
            this.btnprint.Text = "&Print";
            this.btnprint.UseVisualStyleBackColor = false;
            this.btnprint.Click += new System.EventHandler(this.btnprint_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.White;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button2.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button2.Location = new System.Drawing.Point(902, 177);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(108, 25);
            this.button2.TabIndex = 255;
            this.button2.Text = "&Barcode Print";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnupdatepackinglist
            // 
            this.btnupdatepackinglist.BackColor = System.Drawing.Color.White;
            this.btnupdatepackinglist.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnupdatepackinglist.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnupdatepackinglist.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnupdatepackinglist.Location = new System.Drawing.Point(1025, 177);
            this.btnupdatepackinglist.Name = "btnupdatepackinglist";
            this.btnupdatepackinglist.Size = new System.Drawing.Size(146, 25);
            this.btnupdatepackinglist.TabIndex = 256;
            this.btnupdatepackinglist.Text = "&Update Packing List";
            this.btnupdatepackinglist.UseVisualStyleBackColor = false;
            this.btnupdatepackinglist.Click += new System.EventHandler(this.btnupdatepackinglist_Click);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cutToolStripMenuItem,
            this.copyToolStripMenuItem,
            this.pasteToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(102, 70);
            // 
            // cutToolStripMenuItem
            // 
            this.cutToolStripMenuItem.Name = "cutToolStripMenuItem";
            this.cutToolStripMenuItem.Size = new System.Drawing.Size(101, 22);
            this.cutToolStripMenuItem.Text = "Cut";
            // 
            // copyToolStripMenuItem
            // 
            this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            this.copyToolStripMenuItem.Size = new System.Drawing.Size(101, 22);
            this.copyToolStripMenuItem.Text = "Copy";
            // 
            // pasteToolStripMenuItem
            // 
            this.pasteToolStripMenuItem.Name = "pasteToolStripMenuItem";
            this.pasteToolStripMenuItem.Size = new System.Drawing.Size(101, 22);
            this.pasteToolStripMenuItem.Text = "Paste";
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.White;
            this.button3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button3.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button3.Location = new System.Drawing.Point(26, 177);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(108, 25);
            this.button3.TabIndex = 258;
            this.button3.Text = "Select &All";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tabControl1.Location = new System.Drawing.Point(26, 208);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1268, 401);
            this.tabControl1.TabIndex = 259;
            // 
            // tabPage1
            // 
            this.tabPage1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage1.Controls.Add(this.button4);
            this.tabPage1.Controls.Add(this.gvpklist);
            this.tabPage1.Location = new System.Drawing.Point(4, 24);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1260, 373);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "PACKING LIST DETAILS";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.White;
            this.button4.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button4.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button4.Location = new System.Drawing.Point(2, 6);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(129, 25);
            this.button4.TabIndex = 264;
            this.button4.Text = "&Export To Excel";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage2.Controls.Add(this.GVLOCATION);
            this.tabPage2.Location = new System.Drawing.Point(4, 24);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1260, 373);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "LOCATION WISE PACKING LIST";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // GVLOCATION
            // 
            this.GVLOCATION.AllowUserToAddRows = false;
            this.GVLOCATION.AllowUserToOrderColumns = true;
            this.GVLOCATION.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVLOCATION.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewCheckBoxColumn1});
            this.GVLOCATION.Location = new System.Drawing.Point(4, 6);
            this.GVLOCATION.Name = "GVLOCATION";
            this.GVLOCATION.Size = new System.Drawing.Size(1185, 326);
            this.GVLOCATION.TabIndex = 260;
            this.GVLOCATION.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GVLOCATION_RowPostPaint);
            this.GVLOCATION.KeyDown += new System.Windows.Forms.KeyEventHandler(this.GVLOCATION_KeyDown);
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.Frozen = true;
            this.dataGridViewCheckBoxColumn1.HeaderText = "Select";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            // 
            // checkBox4
            // 
            this.checkBox4.AutoSize = true;
            this.checkBox4.Location = new System.Drawing.Point(689, 177);
            this.checkBox4.Name = "checkBox4";
            this.checkBox4.Size = new System.Drawing.Size(202, 17);
            this.checkBox4.TabIndex = 263;
            this.checkBox4.Text = "LOCATION WISE BARCODE PRINT";
            this.checkBox4.UseVisualStyleBackColor = true;
            // 
            // dataGridViewCheckBoxColumn2
            // 
            this.dataGridViewCheckBoxColumn2.Frozen = true;
            this.dataGridViewCheckBoxColumn2.HeaderText = "Select";
            this.dataGridViewCheckBoxColumn2.Name = "dataGridViewCheckBoxColumn2";
            // 
            // label68
            // 
            this.label68.AutoSize = true;
            this.label68.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label68.ForeColor = System.Drawing.Color.DarkBlue;
            this.label68.Location = new System.Drawing.Point(435, 165);
            this.label68.Name = "label68";
            this.label68.Size = new System.Drawing.Size(111, 13);
            this.label68.TabIndex = 265;
            this.label68.Text = "COMPUTERNAME";
            // 
            // TXTCOMPUTERNAME
            // 
            this.TXTCOMPUTERNAME.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTCOMPUTERNAME.Location = new System.Drawing.Point(439, 181);
            this.TXTCOMPUTERNAME.Name = "TXTCOMPUTERNAME";
            this.TXTCOMPUTERNAME.Size = new System.Drawing.Size(222, 20);
            this.TXTCOMPUTERNAME.TabIndex = 264;
            this.TXTCOMPUTERNAME.Text = "@\"\\\\RK\\ZDesigner TLP 2844\"";
            // 
            // pklistdetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1298, 613);
            this.Controls.Add(this.label68);
            this.Controls.Add(this.TXTCOMPUTERNAME);
            this.Controls.Add(this.checkBox4);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnprint);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnupdatepackinglist);
            this.Name = "pklistdetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FABRIC PACKING LIST DETAILS ";
            this.Load += new System.EventHandler(this.pklistdetails_Load);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.pklistdetails_KeyUp);
            ((System.ComponentModel.ISupportInitialize)(this.gvpklist)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.contextMenuStrip1.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.GVLOCATION)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView gvpklist;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkSelect;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.CheckBox chkcolor;
        private System.Windows.Forms.Label label9;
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
        private System.Windows.Forms.Button btnprint;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.CheckBox CHKMARK;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnupdatepackinglist;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem cutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem copyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pasteToolStripMenuItem;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView GVLOCATION;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.ComboBox ddllocation;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox TXTCOMPANYROLL;
        private System.Windows.Forms.CheckBox checkBox3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton rbtyes;
        private System.Windows.Forms.RadioButton rbtno;
        private System.Windows.Forms.RadioButton rbtall;
        private System.Windows.Forms.CheckBox checkBox4;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn2;
        private System.Windows.Forms.ComboBox ddlinvoiceno;
        private System.Windows.Forms.CheckBox checkBox5;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox txtmark;
        private System.Windows.Forms.ComboBox txtcolor;
        private System.Windows.Forms.ComboBox txtlpono;
        private System.Windows.Forms.ComboBox txtetfno;
        private System.Windows.Forms.Label label68;
        private System.Windows.Forms.TextBox TXTCOMPUTERNAME;
    }
}