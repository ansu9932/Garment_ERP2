namespace garment_erp2.fabric
{
    partial class fabricreservedfromstockbymerch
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
            this.btnreserveprint = new System.Windows.Forms.Button();
            this.lbltotal = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.TXTLPONO = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.chkitemname = new System.Windows.Forms.CheckBox();
            this.chkmerch = new System.Windows.Forms.CheckBox();
            this.chkcolor = new System.Windows.Forms.CheckBox();
            this.ddlmerch = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.btnclear = new System.Windows.Forms.Button();
            this.btnsearchreservestock = new System.Windows.Forms.Button();
            this.TXTCOLOR = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.TXTETFNO = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.chkdate = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.gvreservestockdetails = new System.Windows.Forms.DataGridView();
            this.CHKSELECT = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.button1 = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvreservestockdetails)).BeginInit();
            this.SuspendLayout();
            // 
            // btnreserveprint
            // 
            this.btnreserveprint.BackColor = System.Drawing.Color.White;
            this.btnreserveprint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnreserveprint.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnreserveprint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnreserveprint.Location = new System.Drawing.Point(1068, 280);
            this.btnreserveprint.Name = "btnreserveprint";
            this.btnreserveprint.Size = new System.Drawing.Size(66, 26);
            this.btnreserveprint.TabIndex = 257;
            this.btnreserveprint.Text = "Print";
            this.btnreserveprint.UseVisualStyleBackColor = false;
            this.btnreserveprint.Click += new System.EventHandler(this.btnreserveprint_Click);
            // 
            // lbltotal
            // 
            this.lbltotal.AutoSize = true;
            this.lbltotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotal.ForeColor = System.Drawing.Color.Red;
            this.lbltotal.Location = new System.Drawing.Point(177, 238);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(15, 15);
            this.lbltotal.TabIndex = 256;
            this.lbltotal.Text = "0";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(48, 238);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(123, 15);
            this.label15.TabIndex = 255;
            this.label15.Text = "Total Reserve Qty:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.Red;
            this.label11.Location = new System.Drawing.Point(830, -25);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(115, 15);
            this.label11.TabIndex = 252;
            this.label11.Text = "* Required fields";
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.checkBox1);
            this.panel1.Controls.Add(this.TXTLPONO);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.chkitemname);
            this.panel1.Controls.Add(this.chkmerch);
            this.panel1.Controls.Add(this.chkcolor);
            this.panel1.Controls.Add(this.ddlmerch);
            this.panel1.Controls.Add(this.label13);
            this.panel1.Controls.Add(this.btnclear);
            this.panel1.Controls.Add(this.btnsearchreservestock);
            this.panel1.Controls.Add(this.TXTCOLOR);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.TXTETFNO);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.chkdate);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.dateTimePicker2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.dateTimePicker1);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Location = new System.Drawing.Point(51, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1087, 221);
            this.panel1.TabIndex = 249;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(11, 75);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(15, 14);
            this.checkBox1.TabIndex = 244;
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // TXTLPONO
            // 
            this.TXTLPONO.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TXTLPONO.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.TXTLPONO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTLPONO.Location = new System.Drawing.Point(178, 73);
            this.TXTLPONO.Name = "TXTLPONO";
            this.TXTLPONO.Size = new System.Drawing.Size(311, 20);
            this.TXTLPONO.TabIndex = 243;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(43, 73);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 15);
            this.label3.TabIndex = 242;
            this.label3.Text = "LPO NO:";
            // 
            // chkitemname
            // 
            this.chkitemname.AutoSize = true;
            this.chkitemname.Location = new System.Drawing.Point(11, 111);
            this.chkitemname.Name = "chkitemname";
            this.chkitemname.Size = new System.Drawing.Size(15, 14);
            this.chkitemname.TabIndex = 241;
            this.chkitemname.UseVisualStyleBackColor = true;
            this.chkitemname.CheckedChanged += new System.EventHandler(this.chkitemname_CheckedChanged);
            // 
            // chkmerch
            // 
            this.chkmerch.AutoSize = true;
            this.chkmerch.Location = new System.Drawing.Point(11, 176);
            this.chkmerch.Name = "chkmerch";
            this.chkmerch.Size = new System.Drawing.Size(15, 14);
            this.chkmerch.TabIndex = 240;
            this.chkmerch.UseVisualStyleBackColor = true;
            this.chkmerch.CheckedChanged += new System.EventHandler(this.chkmerch_CheckedChanged);
            // 
            // chkcolor
            // 
            this.chkcolor.AutoSize = true;
            this.chkcolor.Location = new System.Drawing.Point(11, 144);
            this.chkcolor.Name = "chkcolor";
            this.chkcolor.Size = new System.Drawing.Size(15, 14);
            this.chkcolor.TabIndex = 239;
            this.chkcolor.UseVisualStyleBackColor = true;
            this.chkcolor.CheckedChanged += new System.EventHandler(this.chkcolor_CheckedChanged);
            // 
            // ddlmerch
            // 
            this.ddlmerch.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlmerch.FormattingEnabled = true;
            this.ddlmerch.Items.AddRange(new object[] {
            "--SELECT--"});
            this.ddlmerch.Location = new System.Drawing.Point(178, 176);
            this.ddlmerch.Name = "ddlmerch";
            this.ddlmerch.Size = new System.Drawing.Size(311, 21);
            this.ddlmerch.TabIndex = 237;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(43, 176);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(121, 15);
            this.label13.TabIndex = 236;
            this.label13.Text = "MERCHANDISER ";
            // 
            // btnclear
            // 
            this.btnclear.BackColor = System.Drawing.Color.White;
            this.btnclear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnclear.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnclear.Location = new System.Drawing.Point(1010, 187);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(72, 29);
            this.btnclear.TabIndex = 233;
            this.btnclear.Text = "&CLEAR";
            this.btnclear.UseVisualStyleBackColor = false;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // btnsearchreservestock
            // 
            this.btnsearchreservestock.BackColor = System.Drawing.Color.White;
            this.btnsearchreservestock.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsearchreservestock.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearchreservestock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnsearchreservestock.Location = new System.Drawing.Point(811, 187);
            this.btnsearchreservestock.Name = "btnsearchreservestock";
            this.btnsearchreservestock.Size = new System.Drawing.Size(193, 29);
            this.btnsearchreservestock.TabIndex = 232;
            this.btnsearchreservestock.Text = "SEARCH &RESERVE FABRIC";
            this.btnsearchreservestock.UseVisualStyleBackColor = false;
            this.btnsearchreservestock.Click += new System.EventHandler(this.btnsearchreservestock_Click);
            // 
            // TXTCOLOR
            // 
            this.TXTCOLOR.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TXTCOLOR.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.TXTCOLOR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTCOLOR.Location = new System.Drawing.Point(178, 144);
            this.TXTCOLOR.Name = "TXTCOLOR";
            this.TXTCOLOR.Size = new System.Drawing.Size(311, 20);
            this.TXTCOLOR.TabIndex = 225;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(43, 144);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(54, 15);
            this.label9.TabIndex = 224;
            this.label9.Text = "COLOR";
            // 
            // TXTETFNO
            // 
            this.TXTETFNO.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TXTETFNO.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.TXTETFNO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTETFNO.Location = new System.Drawing.Point(178, 109);
            this.TXTETFNO.Name = "TXTETFNO";
            this.TXTETFNO.Size = new System.Drawing.Size(311, 20);
            this.TXTETFNO.TabIndex = 216;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(43, 109);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 15);
            this.label6.TabIndex = 215;
            this.label6.Text = "ETF NO:";
            // 
            // chkdate
            // 
            this.chkdate.AutoSize = true;
            this.chkdate.Location = new System.Drawing.Point(11, 48);
            this.chkdate.Name = "chkdate";
            this.chkdate.Size = new System.Drawing.Size(15, 14);
            this.chkdate.TabIndex = 213;
            this.chkdate.UseVisualStyleBackColor = true;
            this.chkdate.CheckedChanged += new System.EventHandler(this.chkdate_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(328, 42);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(27, 15);
            this.label2.TabIndex = 145;
            this.label2.Text = "To:";
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.CustomFormat = "dd/MMM/yyyy";
            this.dateTimePicker2.Location = new System.Drawing.Point(361, 42);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(128, 20);
            this.dateTimePicker2.TabIndex = 144;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(43, 46);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(45, 15);
            this.label1.TabIndex = 143;
            this.label1.Text = "Date :";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(178, 42);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(128, 20);
            this.dateTimePicker1.TabIndex = 142;
            this.dateTimePicker1.Value = new System.DateTime(2013, 8, 12, 9, 1, 2, 0);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(4, 5);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(414, 15);
            this.label4.TabIndex = 51;
            this.label4.Text = "SEARCH RESERVE FABRIC FROM STOCK BY MERCHANDISER ";
            // 
            // gvreservestockdetails
            // 
            this.gvreservestockdetails.AllowUserToAddRows = false;
            this.gvreservestockdetails.AllowUserToOrderColumns = true;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvreservestockdetails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gvreservestockdetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvreservestockdetails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CHKSELECT});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvreservestockdetails.DefaultCellStyle = dataGridViewCellStyle2;
            this.gvreservestockdetails.Location = new System.Drawing.Point(47, 314);
            this.gvreservestockdetails.Name = "gvreservestockdetails";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvreservestockdetails.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gvreservestockdetails.Size = new System.Drawing.Size(1087, 249);
            this.gvreservestockdetails.TabIndex = 248;
            this.gvreservestockdetails.SelectionChanged += new System.EventHandler(this.gvreservestockdetails_SelectionChanged);
            // 
            // CHKSELECT
            // 
            this.CHKSELECT.Frozen = true;
            this.CHKSELECT.HeaderText = "select";
            this.CHKSELECT.Name = "CHKSELECT";
            this.CHKSELECT.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.CHKSELECT.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button1.Location = new System.Drawing.Point(47, 279);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(97, 29);
            this.button1.TabIndex = 258;
            this.button1.Text = "&ISSUED";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(257, 238);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(61, 15);
            this.label5.TabIndex = 245;
            this.label5.Text = "&Remark:";
            // 
            // textBox1
            // 
            this.textBox1.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.textBox1.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox1.Location = new System.Drawing.Point(260, 258);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(788, 46);
            this.textBox1.TabIndex = 245;
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1150, 577);
            this.panel2.TabIndex = 259;
            // 
            // fabricreservedfromstockbymerch
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1150, 577);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnreserveprint);
            this.Controls.Add(this.lbltotal);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.gvreservestockdetails);
            this.Controls.Add(this.panel2);
            this.Name = "fabricreservedfromstockbymerch";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FABRIC RESERVE FROM STOCK ";
            this.Load += new System.EventHandler(this.fabricreservedfromstockbymerch_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvreservestockdetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnreserveprint;
        private System.Windows.Forms.Label lbltotal;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox chkitemname;
        private System.Windows.Forms.CheckBox chkmerch;
        private System.Windows.Forms.CheckBox chkcolor;
        private System.Windows.Forms.ComboBox ddlmerch;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Button btnsearchreservestock;
        private System.Windows.Forms.TextBox TXTCOLOR;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox TXTETFNO;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckBox chkdate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView gvreservestockdetails;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.TextBox TXTLPONO;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridViewCheckBoxColumn CHKSELECT;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Panel panel2;
    }
}