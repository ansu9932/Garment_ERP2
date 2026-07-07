namespace garment_erp2.TRIMS
{
    partial class grvdetails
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
            this.txtgrvno = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnclear = new System.Windows.Forms.Button();
            this.btnsearchgrvno = new System.Windows.Forms.Button();
            this.gvreservestockdetails = new System.Windows.Forms.DataGridView();
            this.btnreserveprint = new System.Windows.Forms.Button();
            this.lbltotal = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.chkaddcharge = new System.Windows.Forms.CheckBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.TXTNARATIONAMT = new System.Windows.Forms.TextBox();
            this.TXTNARRATION = new System.Windows.Forms.TextBox();
            this.chkchargewithprint = new System.Windows.Forms.CheckBox();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.chkSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.gvreservestockdetails)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtgrvno
            // 
            this.txtgrvno.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtgrvno.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtgrvno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtgrvno.Location = new System.Drawing.Point(95, 29);
            this.txtgrvno.Name = "txtgrvno";
            this.txtgrvno.Size = new System.Drawing.Size(311, 20);
            this.txtgrvno.TabIndex = 235;
            this.txtgrvno.TextChanged += new System.EventHandler(this.TXTRESERVEID_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 29);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 15);
            this.label3.TabIndex = 234;
            this.label3.Text = "GRV NO";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // btnclear
            // 
            this.btnclear.BackColor = System.Drawing.Color.White;
            this.btnclear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnclear.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnclear.Location = new System.Drawing.Point(528, 22);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(72, 31);
            this.btnclear.TabIndex = 233;
            this.btnclear.Text = "&CLEAR";
            this.btnclear.UseVisualStyleBackColor = false;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // btnsearchgrvno
            // 
            this.btnsearchgrvno.BackColor = System.Drawing.Color.White;
            this.btnsearchgrvno.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsearchgrvno.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearchgrvno.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnsearchgrvno.Location = new System.Drawing.Point(423, 22);
            this.btnsearchgrvno.Name = "btnsearchgrvno";
            this.btnsearchgrvno.Size = new System.Drawing.Size(88, 31);
            this.btnsearchgrvno.TabIndex = 232;
            this.btnsearchgrvno.Text = "SEARCH ";
            this.btnsearchgrvno.UseVisualStyleBackColor = false;
            this.btnsearchgrvno.Click += new System.EventHandler(this.btnsearchgrvno_Click);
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
            this.chkSelect});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvreservestockdetails.DefaultCellStyle = dataGridViewCellStyle2;
            this.gvreservestockdetails.Location = new System.Drawing.Point(16, 119);
            this.gvreservestockdetails.Name = "gvreservestockdetails";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvreservestockdetails.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gvreservestockdetails.Size = new System.Drawing.Size(1214, 382);
            this.gvreservestockdetails.TabIndex = 147;
            // 
            // btnreserveprint
            // 
            this.btnreserveprint.BackColor = System.Drawing.Color.White;
            this.btnreserveprint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnreserveprint.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnreserveprint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnreserveprint.Location = new System.Drawing.Point(16, 83);
            this.btnreserveprint.Name = "btnreserveprint";
            this.btnreserveprint.Size = new System.Drawing.Size(85, 30);
            this.btnreserveprint.TabIndex = 250;
            this.btnreserveprint.Text = "Print";
            this.btnreserveprint.UseVisualStyleBackColor = false;
            this.btnreserveprint.Click += new System.EventHandler(this.btnreserveprint_Click);
            // 
            // lbltotal
            // 
            this.lbltotal.AutoSize = true;
            this.lbltotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotal.ForeColor = System.Drawing.Color.Red;
            this.lbltotal.Location = new System.Drawing.Point(525, 90);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(15, 15);
            this.lbltotal.TabIndex = 249;
            this.lbltotal.Text = "0";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(435, 90);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(67, 15);
            this.label15.TabIndex = 248;
            this.label15.Text = "Total Qty:";
            this.label15.Click += new System.EventHandler(this.label15_Click);
            // 
            // chkaddcharge
            // 
            this.chkaddcharge.AutoSize = true;
            this.chkaddcharge.Location = new System.Drawing.Point(16, 528);
            this.chkaddcharge.Name = "chkaddcharge";
            this.chkaddcharge.Size = new System.Drawing.Size(104, 17);
            this.chkaddcharge.TabIndex = 251;
            this.chkaddcharge.Text = "ADD CHARGES";
            this.chkaddcharge.UseVisualStyleBackColor = true;
            this.chkaddcharge.CheckedChanged += new System.EventHandler(this.chkaddcharge_CheckedChanged);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.TXTNARATIONAMT);
            this.panel1.Controls.Add(this.TXTNARRATION);
            this.panel1.Location = new System.Drawing.Point(126, 517);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1104, 158);
            this.panel1.TabIndex = 252;
            this.panel1.Visible = false;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(14, 108);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 32);
            this.button1.TabIndex = 2;
            this.button1.Text = "ADD";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // TXTNARATIONAMT
            // 
            this.TXTNARATIONAMT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTNARATIONAMT.Location = new System.Drawing.Point(14, 82);
            this.TXTNARATIONAMT.Name = "TXTNARATIONAMT";
            this.TXTNARATIONAMT.Size = new System.Drawing.Size(153, 20);
            this.TXTNARATIONAMT.TabIndex = 1;
            this.TXTNARATIONAMT.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // TXTNARRATION
            // 
            this.TXTNARRATION.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTNARRATION.Location = new System.Drawing.Point(14, 11);
            this.TXTNARRATION.Multiline = true;
            this.TXTNARRATION.Name = "TXTNARRATION";
            this.TXTNARRATION.Size = new System.Drawing.Size(1087, 51);
            this.TXTNARRATION.TabIndex = 0;
            // 
            // chkchargewithprint
            // 
            this.chkchargewithprint.AutoSize = true;
            this.chkchargewithprint.Location = new System.Drawing.Point(189, 90);
            this.chkchargewithprint.Name = "chkchargewithprint";
            this.chkchargewithprint.Size = new System.Drawing.Size(104, 17);
            this.chkchargewithprint.TabIndex = 253;
            this.chkchargewithprint.Text = "ADD CHARGES";
            this.chkchargewithprint.UseVisualStyleBackColor = true;
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.Frozen = true;
            this.dataGridViewCheckBoxColumn1.HeaderText = "Select";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            // 
            // chkSelect
            // 
            this.chkSelect.Frozen = true;
            this.chkSelect.HeaderText = "Select";
            this.chkSelect.Name = "chkSelect";
            // 
            // grvdetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1242, 746);
            this.Controls.Add(this.chkchargewithprint);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.chkaddcharge);
            this.Controls.Add(this.btnclear);
            this.Controls.Add(this.txtgrvno);
            this.Controls.Add(this.btnreserveprint);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lbltotal);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.btnsearchgrvno);
            this.Controls.Add(this.gvreservestockdetails);
            this.Name = "grvdetails";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "GOODS RECEIVED  LIST";
            this.Load += new System.EventHandler(this.grvdetails_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gvreservestockdetails)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtgrvno;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Button btnsearchgrvno;
        private System.Windows.Forms.DataGridView gvreservestockdetails;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkSelect;
        private System.Windows.Forms.Button btnreserveprint;
        private System.Windows.Forms.Label lbltotal;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.CheckBox chkaddcharge;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox TXTNARATIONAMT;
        private System.Windows.Forms.TextBox TXTNARRATION;
        private System.Windows.Forms.CheckBox chkchargewithprint;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
    }
}