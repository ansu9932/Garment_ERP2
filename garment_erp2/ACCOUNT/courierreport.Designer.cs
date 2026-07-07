namespace garment_erp2.ACCOUNT
{
    partial class courierreport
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.cmbsender = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.chksender = new System.Windows.Forms.CheckBox();
            this.cmbinvoiceno = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.chkinvoiceno = new System.Windows.Forms.CheckBox();
            this.lbltotal = new System.Windows.Forms.Label();
            this.ddlawbno = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.checkBox2 = new System.Windows.Forms.CheckBox();
            this.gvtrimsreport = new System.Windows.Forms.DataGridView();
            this.BTNLPONO = new System.Windows.Forms.Button();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.chkdate = new System.Windows.Forms.CheckBox();
            this.cmbreceiver = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.chkreciver = new System.Windows.Forms.CheckBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvtrimsreport)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.cmbreceiver);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.chkreciver);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.cmbsender);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.chksender);
            this.panel1.Controls.Add(this.cmbinvoiceno);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.chkinvoiceno);
            this.panel1.Controls.Add(this.lbltotal);
            this.panel1.Controls.Add(this.ddlawbno);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.checkBox2);
            this.panel1.Controls.Add(this.gvtrimsreport);
            this.panel1.Controls.Add(this.BTNLPONO);
            this.panel1.Controls.Add(this.dateTimePicker1);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.dateTimePicker2);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.chkdate);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1263, 618);
            this.panel1.TabIndex = 0;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Tan;
            this.button2.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.Firebrick;
            this.button2.Location = new System.Drawing.Point(463, 213);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(86, 26);
            this.button2.TabIndex = 325;
            this.button2.Text = "&PRINT";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // cmbsender
            // 
            this.cmbsender.FormattingEnabled = true;
            this.cmbsender.Items.AddRange(new object[] {
            "EXPORT",
            "IMPORT",
            "ALL"});
            this.cmbsender.Location = new System.Drawing.Point(226, 151);
            this.cmbsender.Name = "cmbsender";
            this.cmbsender.Size = new System.Drawing.Size(323, 21);
            this.cmbsender.TabIndex = 324;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(72, 151);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 15);
            this.label5.TabIndex = 323;
            this.label5.Text = "Sender";
            // 
            // chksender
            // 
            this.chksender.AutoSize = true;
            this.chksender.Location = new System.Drawing.Point(36, 153);
            this.chksender.Name = "chksender";
            this.chksender.Size = new System.Drawing.Size(15, 14);
            this.chksender.TabIndex = 322;
            this.chksender.UseVisualStyleBackColor = true;
            this.chksender.CheckedChanged += new System.EventHandler(this.chksender_CheckedChanged);
            // 
            // cmbinvoiceno
            // 
            this.cmbinvoiceno.FormattingEnabled = true;
            this.cmbinvoiceno.Items.AddRange(new object[] {
            "EXPORT",
            "IMPORT",
            "ALL"});
            this.cmbinvoiceno.Location = new System.Drawing.Point(226, 114);
            this.cmbinvoiceno.Name = "cmbinvoiceno";
            this.cmbinvoiceno.Size = new System.Drawing.Size(323, 21);
            this.cmbinvoiceno.TabIndex = 321;
            this.cmbinvoiceno.SelectedIndexChanged += new System.EventHandler(this.cmbinvoiceno_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(72, 114);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(78, 15);
            this.label1.TabIndex = 320;
            this.label1.Text = "Invoice No:";
            // 
            // chkinvoiceno
            // 
            this.chkinvoiceno.AutoSize = true;
            this.chkinvoiceno.Location = new System.Drawing.Point(36, 116);
            this.chkinvoiceno.Name = "chkinvoiceno";
            this.chkinvoiceno.Size = new System.Drawing.Size(15, 14);
            this.chkinvoiceno.TabIndex = 319;
            this.chkinvoiceno.UseVisualStyleBackColor = true;
            this.chkinvoiceno.CheckedChanged += new System.EventHandler(this.chkinvoiceno_CheckedChanged);
            // 
            // lbltotal
            // 
            this.lbltotal.AutoSize = true;
            this.lbltotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.lbltotal.Location = new System.Drawing.Point(786, 115);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(15, 15);
            this.lbltotal.TabIndex = 318;
            this.lbltotal.Text = "0";
            // 
            // ddlawbno
            // 
            this.ddlawbno.FormattingEnabled = true;
            this.ddlawbno.Items.AddRange(new object[] {
            "EXPORT",
            "IMPORT",
            "ALL"});
            this.ddlawbno.Location = new System.Drawing.Point(224, 78);
            this.ddlawbno.Name = "ddlawbno";
            this.ddlawbno.Size = new System.Drawing.Size(323, 21);
            this.ddlawbno.TabIndex = 316;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(70, 78);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(64, 15);
            this.label4.TabIndex = 315;
            this.label4.Text = "AWB NO:";
            // 
            // checkBox2
            // 
            this.checkBox2.AutoSize = true;
            this.checkBox2.Location = new System.Drawing.Point(34, 80);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(15, 14);
            this.checkBox2.TabIndex = 314;
            this.checkBox2.UseVisualStyleBackColor = true;
            this.checkBox2.CheckedChanged += new System.EventHandler(this.checkBox2_CheckedChanged);
            // 
            // gvtrimsreport
            // 
            this.gvtrimsreport.AllowUserToAddRows = false;
            this.gvtrimsreport.AllowUserToOrderColumns = true;
            this.gvtrimsreport.BackgroundColor = System.Drawing.Color.SlateGray;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvtrimsreport.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.gvtrimsreport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvtrimsreport.DefaultCellStyle = dataGridViewCellStyle10;
            this.gvtrimsreport.Location = new System.Drawing.Point(31, 245);
            this.gvtrimsreport.Name = "gvtrimsreport";
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvtrimsreport.RowHeadersDefaultCellStyle = dataGridViewCellStyle11;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.gvtrimsreport.RowsDefaultCellStyle = dataGridViewCellStyle12;
            this.gvtrimsreport.Size = new System.Drawing.Size(1219, 360);
            this.gvtrimsreport.TabIndex = 309;
            this.gvtrimsreport.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvtrimsreport_RowPostPaint);
            this.gvtrimsreport.SelectionChanged += new System.EventHandler(this.gvtrimsreport_SelectionChanged);
            // 
            // BTNLPONO
            // 
            this.BTNLPONO.BackColor = System.Drawing.Color.White;
            this.BTNLPONO.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.BTNLPONO.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BTNLPONO.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.BTNLPONO.Location = new System.Drawing.Point(226, 211);
            this.BTNLPONO.Name = "BTNLPONO";
            this.BTNLPONO.Size = new System.Drawing.Size(100, 28);
            this.BTNLPONO.TabIndex = 307;
            this.BTNLPONO.Text = "&View Report";
            this.BTNLPONO.UseVisualStyleBackColor = false;
            this.BTNLPONO.Click += new System.EventHandler(this.BTNLPONO_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker1.Location = new System.Drawing.Point(226, 31);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(144, 20);
            this.dateTimePicker1.TabIndex = 296;
            this.dateTimePicker1.Visible = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(73, 32);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(45, 15);
            this.label3.TabIndex = 297;
            this.label3.Text = "Date :";
            this.label3.Visible = false;
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker2.Location = new System.Drawing.Point(409, 31);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(140, 20);
            this.dateTimePicker2.TabIndex = 298;
            this.dateTimePicker2.Value = new System.DateTime(2013, 9, 10, 0, 0, 0, 0);
            this.dateTimePicker2.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(376, 31);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(27, 15);
            this.label2.TabIndex = 299;
            this.label2.Text = "To:";
            this.label2.Visible = false;
            // 
            // chkdate
            // 
            this.chkdate.AutoSize = true;
            this.chkdate.Location = new System.Drawing.Point(36, 35);
            this.chkdate.Name = "chkdate";
            this.chkdate.Size = new System.Drawing.Size(15, 14);
            this.chkdate.TabIndex = 300;
            this.chkdate.UseVisualStyleBackColor = true;
            this.chkdate.Visible = false;
            // 
            // cmbreceiver
            // 
            this.cmbreceiver.FormattingEnabled = true;
            this.cmbreceiver.Items.AddRange(new object[] {
            "EXPORT",
            "IMPORT",
            "ALL"});
            this.cmbreceiver.Location = new System.Drawing.Point(226, 184);
            this.cmbreceiver.Name = "cmbreceiver";
            this.cmbreceiver.Size = new System.Drawing.Size(323, 21);
            this.cmbreceiver.TabIndex = 328;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(72, 184);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(63, 15);
            this.label6.TabIndex = 327;
            this.label6.Text = "Receiver";
            // 
            // chkreciver
            // 
            this.chkreciver.AutoSize = true;
            this.chkreciver.Location = new System.Drawing.Point(36, 186);
            this.chkreciver.Name = "chkreciver";
            this.chkreciver.Size = new System.Drawing.Size(15, 14);
            this.chkreciver.TabIndex = 326;
            this.chkreciver.UseVisualStyleBackColor = true;
            this.chkreciver.CheckedChanged += new System.EventHandler(this.chkreciver_CheckedChanged);
            // 
            // courierreport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1263, 618);
            this.Controls.Add(this.panel1);
            this.Name = "courierreport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "COURIER REPORT ";
            this.Load += new System.EventHandler(this.courierreport_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvtrimsreport)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView gvtrimsreport;
        private System.Windows.Forms.Button BTNLPONO;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox chkdate;
        private System.Windows.Forms.Label lbltotal;
        private System.Windows.Forms.ComboBox ddlawbno;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox checkBox2;
        private System.Windows.Forms.ComboBox cmbsender;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox chksender;
        private System.Windows.Forms.ComboBox cmbinvoiceno;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox chkinvoiceno;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.ComboBox cmbreceiver;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckBox chkreciver;
    }
}