namespace garment_erp2.JOB_WORK
{
    partial class JOBWORKSTOCKLIST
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.txtgrvno = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.ddlusername = new System.Windows.Forms.ComboBox();
            this.label17 = new System.Windows.Forms.Label();
            this.chkusername = new System.Windows.Forms.CheckBox();
            this.txtjobid = new System.Windows.Forms.ComboBox();
            this.txtsize = new System.Windows.Forms.ComboBox();
            this.txtitemname = new System.Windows.Forms.ComboBox();
            this.btnclear = new System.Windows.Forms.Button();
            this.btnsearch = new System.Windows.Forms.Button();
            this.chklpono = new System.Windows.Forms.CheckBox();
            this.label11 = new System.Windows.Forms.Label();
            this.chksize = new System.Windows.Forms.CheckBox();
            this.label10 = new System.Windows.Forms.Label();
            this.chkitemname = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.gvjobworkstocklist = new System.Windows.Forms.DataGridView();
            this.cmdetfno = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.PNLVIEW = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.GVINWORDLIST = new System.Windows.Forms.DataGridView();
            this.GVOUTWORDLIST = new System.Windows.Forms.DataGridView();
            this.LBLGRVITEMID = new System.Windows.Forms.Label();
            this.LBLITEMDESCRIPTION = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvjobworkstocklist)).BeginInit();
            this.PNLVIEW.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVINWORDLIST)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.GVOUTWORDLIST)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.PNLVIEW);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.gvjobworkstocklist);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1271, 695);
            this.panel1.TabIndex = 125;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.cmdetfno);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.button1);
            this.panel2.Controls.Add(this.txtgrvno);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.ddlusername);
            this.panel2.Controls.Add(this.label17);
            this.panel2.Controls.Add(this.chkusername);
            this.panel2.Controls.Add(this.txtjobid);
            this.panel2.Controls.Add(this.txtsize);
            this.panel2.Controls.Add(this.txtitemname);
            this.panel2.Controls.Add(this.btnclear);
            this.panel2.Controls.Add(this.btnsearch);
            this.panel2.Controls.Add(this.chklpono);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.chksize);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.chkitemname);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Location = new System.Drawing.Point(22, 11);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1325, 211);
            this.panel2.TabIndex = 144;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.CadetBlue;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(959, 52);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(72, 27);
            this.button1.TabIndex = 271;
            this.button1.Text = "&Print";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtgrvno
            // 
            this.txtgrvno.FormattingEnabled = true;
            this.txtgrvno.Location = new System.Drawing.Point(641, 56);
            this.txtgrvno.Name = "txtgrvno";
            this.txtgrvno.Size = new System.Drawing.Size(284, 21);
            this.txtgrvno.TabIndex = 270;
            this.txtgrvno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtgrvno_KeyDown);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(555, 54);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 15);
            this.label1.TabIndex = 269;
            this.label1.Text = "grvno";
            // 
            // ddlusername
            // 
            this.ddlusername.FormattingEnabled = true;
            this.ddlusername.Location = new System.Drawing.Point(184, 166);
            this.ddlusername.Name = "ddlusername";
            this.ddlusername.Size = new System.Drawing.Size(311, 21);
            this.ddlusername.TabIndex = 267;
            this.ddlusername.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ddlusername_KeyDown);
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(49, 164);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(77, 15);
            this.label17.TabIndex = 266;
            this.label17.Text = "Username:";
            // 
            // chkusername
            // 
            this.chkusername.AutoSize = true;
            this.chkusername.Location = new System.Drawing.Point(17, 166);
            this.chkusername.Name = "chkusername";
            this.chkusername.Size = new System.Drawing.Size(15, 14);
            this.chkusername.TabIndex = 265;
            this.chkusername.UseVisualStyleBackColor = true;
            // 
            // txtjobid
            // 
            this.txtjobid.FormattingEnabled = true;
            this.txtjobid.Location = new System.Drawing.Point(184, 130);
            this.txtjobid.Name = "txtjobid";
            this.txtjobid.Size = new System.Drawing.Size(311, 21);
            this.txtjobid.TabIndex = 239;
            this.txtjobid.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtjobid_KeyDown);
            // 
            // txtsize
            // 
            this.txtsize.FormattingEnabled = true;
            this.txtsize.Location = new System.Drawing.Point(184, 89);
            this.txtsize.Name = "txtsize";
            this.txtsize.Size = new System.Drawing.Size(311, 21);
            this.txtsize.TabIndex = 237;
            this.txtsize.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsize_KeyDown);
            // 
            // txtitemname
            // 
            this.txtitemname.FormattingEnabled = true;
            this.txtitemname.Location = new System.Drawing.Point(184, 53);
            this.txtitemname.Name = "txtitemname";
            this.txtitemname.Size = new System.Drawing.Size(311, 21);
            this.txtitemname.TabIndex = 234;
            this.txtitemname.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtitemname_KeyDown);
            // 
            // btnclear
            // 
            this.btnclear.BackColor = System.Drawing.Color.CadetBlue;
            this.btnclear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnclear.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclear.ForeColor = System.Drawing.Color.White;
            this.btnclear.Location = new System.Drawing.Point(735, 166);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(72, 27);
            this.btnclear.TabIndex = 233;
            this.btnclear.Text = "&CLEAR";
            this.btnclear.UseVisualStyleBackColor = false;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // btnsearch
            // 
            this.btnsearch.BackColor = System.Drawing.Color.CadetBlue;
            this.btnsearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsearch.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearch.ForeColor = System.Drawing.Color.White;
            this.btnsearch.Location = new System.Drawing.Point(641, 166);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(72, 28);
            this.btnsearch.TabIndex = 232;
            this.btnsearch.Text = "&SEARCH";
            this.btnsearch.UseVisualStyleBackColor = false;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            // 
            // chklpono
            // 
            this.chklpono.AutoSize = true;
            this.chklpono.Location = new System.Drawing.Point(17, 128);
            this.chklpono.Name = "chklpono";
            this.chklpono.Size = new System.Drawing.Size(15, 14);
            this.chklpono.TabIndex = 226;
            this.chklpono.UseVisualStyleBackColor = true;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(49, 130);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(55, 15);
            this.label11.TabIndex = 227;
            this.label11.Text = "JOB ID:";
            // 
            // chksize
            // 
            this.chksize.AutoSize = true;
            this.chksize.Location = new System.Drawing.Point(17, 89);
            this.chksize.Name = "chksize";
            this.chksize.Size = new System.Drawing.Size(15, 14);
            this.chksize.TabIndex = 213;
            this.chksize.UseVisualStyleBackColor = true;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(49, 87);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(45, 15);
            this.label10.TabIndex = 214;
            this.label10.Text = "SIZE :";
            // 
            // chkitemname
            // 
            this.chkitemname.AutoSize = true;
            this.chkitemname.Location = new System.Drawing.Point(17, 56);
            this.chkitemname.Name = "chkitemname";
            this.chkitemname.Size = new System.Drawing.Size(15, 14);
            this.chkitemname.TabIndex = 214;
            this.chkitemname.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(49, 54);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(91, 15);
            this.label6.TabIndex = 215;
            this.label6.Text = "ITEM NAME :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(4, 5);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(167, 15);
            this.label4.TabIndex = 51;
            this.label4.Text = "SEARCH JOBWORD LIST";
            // 
            // gvjobworkstocklist
            // 
            this.gvjobworkstocklist.AllowUserToAddRows = false;
            this.gvjobworkstocklist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvjobworkstocklist.DefaultCellStyle = dataGridViewCellStyle2;
            this.gvjobworkstocklist.Location = new System.Drawing.Point(22, 228);
            this.gvjobworkstocklist.Name = "gvjobworkstocklist";
            this.gvjobworkstocklist.Size = new System.Drawing.Size(1236, 454);
            this.gvjobworkstocklist.TabIndex = 0;
            this.gvjobworkstocklist.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvjobworkstocklist_CellClick);
            // 
            // cmdetfno
            // 
            this.cmdetfno.FormattingEnabled = true;
            this.cmdetfno.Location = new System.Drawing.Point(641, 104);
            this.cmdetfno.Name = "cmdetfno";
            this.cmdetfno.Size = new System.Drawing.Size(284, 21);
            this.cmdetfno.TabIndex = 273;
            this.cmdetfno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cmdetfno_KeyDown);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(555, 104);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(64, 15);
            this.label2.TabIndex = 272;
            this.label2.Text = "ETF NO :";
            // 
            // PNLVIEW
            // 
            this.PNLVIEW.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.PNLVIEW.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PNLVIEW.Controls.Add(this.LBLITEMDESCRIPTION);
            this.PNLVIEW.Controls.Add(this.LBLGRVITEMID);
            this.PNLVIEW.Controls.Add(this.GVOUTWORDLIST);
            this.PNLVIEW.Controls.Add(this.GVINWORDLIST);
            this.PNLVIEW.Controls.Add(this.button2);
            this.PNLVIEW.Location = new System.Drawing.Point(40, 243);
            this.PNLVIEW.Name = "PNLVIEW";
            this.PNLVIEW.Size = new System.Drawing.Size(1198, 415);
            this.PNLVIEW.TabIndex = 145;
            this.PNLVIEW.Visible = false;
            this.PNLVIEW.Paint += new System.Windows.Forms.PaintEventHandler(this.PNLVIEW_Paint);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.CadetBlue;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button2.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(1112, 3);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(72, 28);
            this.button2.TabIndex = 233;
            this.button2.Text = "&CLOSED";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // GVINWORDLIST
            // 
            this.GVINWORDLIST.AllowUserToAddRows = false;
            this.GVINWORDLIST.AllowUserToDeleteRows = false;
            this.GVINWORDLIST.AllowUserToOrderColumns = true;
            this.GVINWORDLIST.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVINWORDLIST.Location = new System.Drawing.Point(17, 37);
            this.GVINWORDLIST.Name = "GVINWORDLIST";
            this.GVINWORDLIST.ReadOnly = true;
            this.GVINWORDLIST.Size = new System.Drawing.Size(1167, 132);
            this.GVINWORDLIST.TabIndex = 234;
            // 
            // GVOUTWORDLIST
            // 
            this.GVOUTWORDLIST.AllowUserToAddRows = false;
            this.GVOUTWORDLIST.AllowUserToDeleteRows = false;
            this.GVOUTWORDLIST.AllowUserToOrderColumns = true;
            this.GVOUTWORDLIST.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVOUTWORDLIST.Location = new System.Drawing.Point(17, 186);
            this.GVOUTWORDLIST.Name = "GVOUTWORDLIST";
            this.GVOUTWORDLIST.ReadOnly = true;
            this.GVOUTWORDLIST.Size = new System.Drawing.Size(1167, 206);
            this.GVOUTWORDLIST.TabIndex = 235;
            // 
            // LBLGRVITEMID
            // 
            this.LBLGRVITEMID.AutoSize = true;
            this.LBLGRVITEMID.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLGRVITEMID.Location = new System.Drawing.Point(14, 9);
            this.LBLGRVITEMID.Name = "LBLGRVITEMID";
            this.LBLGRVITEMID.Size = new System.Drawing.Size(15, 15);
            this.LBLGRVITEMID.TabIndex = 270;
            this.LBLGRVITEMID.Text = "0";
            this.LBLGRVITEMID.Visible = false;
            // 
            // LBLITEMDESCRIPTION
            // 
            this.LBLITEMDESCRIPTION.AutoSize = true;
            this.LBLITEMDESCRIPTION.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLITEMDESCRIPTION.Location = new System.Drawing.Point(163, 9);
            this.LBLITEMDESCRIPTION.Name = "LBLITEMDESCRIPTION";
            this.LBLITEMDESCRIPTION.Size = new System.Drawing.Size(15, 15);
            this.LBLITEMDESCRIPTION.TabIndex = 273;
            this.LBLITEMDESCRIPTION.Text = "0";
            // 
            // JOBWORKSTOCKLIST
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1271, 695);
            this.Controls.Add(this.panel1);
            this.Name = "JOBWORKSTOCKLIST";
            this.Text = "JOB WORK STOCK LIST";
            this.Load += new System.EventHandler(this.JOBWORKSTOCKLIST_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvjobworkstocklist)).EndInit();
            this.PNLVIEW.ResumeLayout(false);
            this.PNLVIEW.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVINWORDLIST)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.GVOUTWORDLIST)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView gvjobworkstocklist;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ComboBox ddlusername;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.CheckBox chkusername;
        private System.Windows.Forms.ComboBox txtjobid;
        private System.Windows.Forms.ComboBox txtsize;
        private System.Windows.Forms.ComboBox txtitemname;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.CheckBox chklpono;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.CheckBox chksize;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.CheckBox chkitemname;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox txtgrvno;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox cmdetfno;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel PNLVIEW;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridView GVOUTWORDLIST;
        private System.Windows.Forms.DataGridView GVINWORDLIST;
        private System.Windows.Forms.Label LBLGRVITEMID;
        private System.Windows.Forms.Label LBLITEMDESCRIPTION;
    }
}