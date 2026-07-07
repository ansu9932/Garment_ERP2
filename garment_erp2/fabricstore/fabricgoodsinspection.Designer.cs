namespace garment_erp2.fabricstore
{
    partial class fabricgoodsinspection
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.GVPKLIST = new System.Windows.Forms.DataGridView();
            this.chkgrid1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.btnsearch = new System.Windows.Forms.Button();
            this.txtcolor = new System.Windows.Forms.TextBox();
            this.chkcolor = new System.Windows.Forms.CheckBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtlpono = new System.Windows.Forms.TextBox();
            this.chklpono = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.chkdate = new System.Windows.Forms.CheckBox();
            this.txtetfno = new System.Windows.Forms.TextBox();
            this.chketfno = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.dptto = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.dptfrom = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.txtreceivedqty = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtactualqty = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtshorateqty = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtremark = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.btnsave = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.lblid = new System.Windows.Forms.Label();
            this.chkisdebit = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.GVPKLIST)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // GVPKLIST
            // 
            this.GVPKLIST.AllowUserToAddRows = false;
            this.GVPKLIST.AllowUserToOrderColumns = true;
            this.GVPKLIST.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GVPKLIST.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.GVPKLIST.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVPKLIST.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkgrid1});
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.GVPKLIST.DefaultCellStyle = dataGridViewCellStyle5;
            this.GVPKLIST.Location = new System.Drawing.Point(12, 196);
            this.GVPKLIST.Name = "GVPKLIST";
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GVPKLIST.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.GVPKLIST.Size = new System.Drawing.Size(647, 346);
            this.GVPKLIST.TabIndex = 123;
            this.GVPKLIST.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.GVPKLIST_CellValueChanged);
            this.GVPKLIST.RowEnter += new System.Windows.Forms.DataGridViewCellEventHandler(this.GVPKLIST_RowEnter);
            this.GVPKLIST.RowLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.GVPKLIST_RowLeave);
            this.GVPKLIST.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.GVPKLIST_CellEndEdit);
            this.GVPKLIST.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GVPKLIST_CellContentClick);
            // 
            // chkgrid1
            // 
            this.chkgrid1.HeaderText = "Select";
            this.chkgrid1.Name = "chkgrid1";
            this.chkgrid1.Width = 50;
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.White;
            this.btnUpdate.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnUpdate.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnUpdate.Location = new System.Drawing.Point(58, 306);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(107, 25);
            this.btnUpdate.TabIndex = 116;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Visible = false;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.btnsearch);
            this.panel1.Controls.Add(this.txtcolor);
            this.panel1.Controls.Add(this.chkcolor);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.txtlpono);
            this.panel1.Controls.Add(this.chklpono);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.chkdate);
            this.panel1.Controls.Add(this.txtetfno);
            this.panel1.Controls.Add(this.chketfno);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label26);
            this.panel1.Controls.Add(this.dptto);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.dptfrom);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Location = new System.Drawing.Point(12, 17);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(926, 156);
            this.panel1.TabIndex = 254;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button1.Location = new System.Drawing.Point(518, 122);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(72, 25);
            this.button1.TabIndex = 233;
            this.button1.Text = "&CLEAR";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnsearch
            // 
            this.btnsearch.BackColor = System.Drawing.Color.White;
            this.btnsearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsearch.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnsearch.Location = new System.Drawing.Point(440, 122);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(72, 25);
            this.btnsearch.TabIndex = 232;
            this.btnsearch.Text = "&SEARCH";
            this.btnsearch.UseVisualStyleBackColor = false;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            // 
            // txtcolor
            // 
            this.txtcolor.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtcolor.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtcolor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcolor.Location = new System.Drawing.Point(126, 127);
            this.txtcolor.Name = "txtcolor";
            this.txtcolor.Size = new System.Drawing.Size(194, 20);
            this.txtcolor.TabIndex = 225;
            // 
            // chkcolor
            // 
            this.chkcolor.AutoSize = true;
            this.chkcolor.Location = new System.Drawing.Point(15, 129);
            this.chkcolor.Name = "chkcolor";
            this.chkcolor.Size = new System.Drawing.Size(15, 14);
            this.chkcolor.TabIndex = 223;
            this.chkcolor.UseVisualStyleBackColor = true;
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
            // txtlpono
            // 
            this.txtlpono.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtlpono.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtlpono.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtlpono.Location = new System.Drawing.Point(126, 67);
            this.txtlpono.Name = "txtlpono";
            this.txtlpono.Size = new System.Drawing.Size(194, 20);
            this.txtlpono.TabIndex = 216;
            // 
            // chklpono
            // 
            this.chklpono.AutoSize = true;
            this.chklpono.Location = new System.Drawing.Point(15, 69);
            this.chklpono.Name = "chklpono";
            this.chklpono.Size = new System.Drawing.Size(15, 14);
            this.chklpono.TabIndex = 214;
            this.chklpono.UseVisualStyleBackColor = true;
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
            // 
            // txtetfno
            // 
            this.txtetfno.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtetfno.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtetfno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtetfno.Location = new System.Drawing.Point(126, 96);
            this.txtetfno.Name = "txtetfno";
            this.txtetfno.Size = new System.Drawing.Size(194, 20);
            this.txtetfno.TabIndex = 212;
            // 
            // chketfno
            // 
            this.chketfno.AutoSize = true;
            this.chketfno.Location = new System.Drawing.Point(15, 98);
            this.chketfno.Name = "chketfno";
            this.chketfno.Size = new System.Drawing.Size(15, 14);
            this.chketfno.TabIndex = 210;
            this.chketfno.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(362, 31);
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
            this.dptto.Location = new System.Drawing.Point(421, 32);
            this.dptto.Name = "dptto";
            this.dptto.Size = new System.Drawing.Size(196, 20);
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
            // txtreceivedqty
            // 
            this.txtreceivedqty.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtreceivedqty.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtreceivedqty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtreceivedqty.Location = new System.Drawing.Point(777, 196);
            this.txtreceivedqty.Name = "txtreceivedqty";
            this.txtreceivedqty.Size = new System.Drawing.Size(161, 20);
            this.txtreceivedqty.TabIndex = 235;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(665, 196);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(88, 15);
            this.label3.TabIndex = 234;
            this.label3.Text = "Receivedqty:";
            // 
            // txtactualqty
            // 
            this.txtactualqty.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtactualqty.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtactualqty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtactualqty.Location = new System.Drawing.Point(777, 231);
            this.txtactualqty.Name = "txtactualqty";
            this.txtactualqty.Size = new System.Drawing.Size(161, 20);
            this.txtactualqty.TabIndex = 256;
            this.txtactualqty.LostFocus += new System.EventHandler(this.txtactualqty_LostFocus);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(665, 270);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(81, 15);
            this.label5.TabIndex = 255;
            this.label5.Text = "ShorateQty:";
            // 
            // txtshorateqty
            // 
            this.txtshorateqty.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtshorateqty.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtshorateqty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtshorateqty.Enabled = false;
            this.txtshorateqty.Location = new System.Drawing.Point(777, 270);
            this.txtshorateqty.Name = "txtshorateqty";
            this.txtshorateqty.Size = new System.Drawing.Size(161, 20);
            this.txtshorateqty.TabIndex = 258;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(665, 231);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(68, 15);
            this.label7.TabIndex = 257;
            this.label7.Text = "Actualqty:";
            // 
            // txtremark
            // 
            this.txtremark.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtremark.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtremark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtremark.Location = new System.Drawing.Point(668, 325);
            this.txtremark.Multiline = true;
            this.txtremark.Name = "txtremark";
            this.txtremark.Size = new System.Drawing.Size(270, 186);
            this.txtremark.TabIndex = 260;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(665, 306);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(61, 15);
            this.label8.TabIndex = 259;
            this.label8.Text = "Remark:";
            // 
            // btnsave
            // 
            this.btnsave.BackColor = System.Drawing.Color.White;
            this.btnsave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsave.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnsave.Location = new System.Drawing.Point(665, 517);
            this.btnsave.Name = "btnsave";
            this.btnsave.Size = new System.Drawing.Size(72, 25);
            this.btnsave.TabIndex = 234;
            this.btnsave.Text = "&Save";
            this.btnsave.UseVisualStyleBackColor = false;
            this.btnsave.Click += new System.EventHandler(this.btnsave_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.White;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button2.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button2.Location = new System.Drawing.Point(743, 517);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(72, 25);
            this.button2.TabIndex = 261;
            this.button2.Text = "C&lear";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // lblid
            // 
            this.lblid.AutoSize = true;
            this.lblid.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblid.Location = new System.Drawing.Point(944, 196);
            this.lblid.Name = "lblid";
            this.lblid.Size = new System.Drawing.Size(15, 15);
            this.lblid.TabIndex = 234;
            this.lblid.Text = "0";
            this.lblid.Visible = false;
            // 
            // chkisdebit
            // 
            this.chkisdebit.AutoSize = true;
            this.chkisdebit.ForeColor = System.Drawing.Color.Blue;
            this.chkisdebit.Location = new System.Drawing.Point(842, 521);
            this.chkisdebit.Name = "chkisdebit";
            this.chkisdebit.Size = new System.Drawing.Size(91, 17);
            this.chkisdebit.TabIndex = 234;
            this.chkisdebit.Text = "DEBIT NOTE";
            this.chkisdebit.UseVisualStyleBackColor = true;
            // 
            // fabricgoodsinspection
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(977, 564);
            this.Controls.Add(this.chkisdebit);
            this.Controls.Add(this.lblid);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btnsave);
            this.Controls.Add(this.txtremark);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtshorateqty);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtactualqty);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtreceivedqty);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.GVPKLIST);
            this.Controls.Add(this.btnUpdate);
            this.Name = "fabricgoodsinspection";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GOODS INSPECTION :";
            this.Load += new System.EventHandler(this.fabricgoodsinspection_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GVPKLIST)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView GVPKLIST;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkgrid1;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.TextBox txtcolor;
        private System.Windows.Forms.CheckBox chkcolor;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtlpono;
        private System.Windows.Forms.CheckBox chklpono;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckBox chkdate;
        private System.Windows.Forms.TextBox txtetfno;
        private System.Windows.Forms.CheckBox chketfno;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.DateTimePicker dptto;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dptfrom;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtreceivedqty;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtactualqty;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtshorateqty;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtremark;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnsave;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label lblid;
        private System.Windows.Forms.CheckBox chkisdebit;
    }
}