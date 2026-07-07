namespace garment_erp2.sample
{
    partial class bookinglist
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
            this.ddlbrandname1 = new System.Windows.Forms.ComboBox();
            this.txtstylename = new System.Windows.Forms.ComboBox();
            this.ddlbooking = new System.Windows.Forms.ComboBox();
            this.chkbooking = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.chkitemname = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.dtppdate1 = new System.Windows.Forms.DateTimePicker();
            this.chkbrandname = new System.Windows.Forms.CheckBox();
            this.chkdate = new System.Windows.Forms.CheckBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dtppdate = new System.Windows.Forms.DateTimePicker();
            this.label26 = new System.Windows.Forms.Label();
            this.btnPrint = new System.Windows.Forms.Button();
            this.lbltotal = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gvbookinglist = new System.Windows.Forms.DataGridView();
            this.chkgrid1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.btnviewdetails = new System.Windows.Forms.Button();
            this.btnsearch = new System.Windows.Forms.Button();
            this.btnclear = new System.Windows.Forms.Button();
            this.btnedit = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvbookinglist)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnclear);
            this.panel1.Controls.Add(this.btnsearch);
            this.panel1.Controls.Add(this.ddlbrandname1);
            this.panel1.Controls.Add(this.txtstylename);
            this.panel1.Controls.Add(this.ddlbooking);
            this.panel1.Controls.Add(this.chkbooking);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.chkitemname);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label24);
            this.panel1.Controls.Add(this.dtppdate1);
            this.panel1.Controls.Add(this.chkbrandname);
            this.panel1.Controls.Add(this.chkdate);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.dtppdate);
            this.panel1.Controls.Add(this.label26);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1119, 151);
            this.panel1.TabIndex = 76;
            // 
            // ddlbrandname1
            // 
            this.ddlbrandname1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlbrandname1.FormattingEnabled = true;
            this.ddlbrandname1.Location = new System.Drawing.Point(199, 42);
            this.ddlbrandname1.Name = "ddlbrandname1";
            this.ddlbrandname1.Size = new System.Drawing.Size(217, 21);
            this.ddlbrandname1.TabIndex = 342;
            this.ddlbrandname1.SelectedIndexChanged += new System.EventHandler(this.ddlbrandname1_SelectedIndexChanged);
            this.ddlbrandname1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ddlbrandname1_KeyDown);
            // 
            // txtstylename
            // 
            this.txtstylename.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.txtstylename.FormattingEnabled = true;
            this.txtstylename.Location = new System.Drawing.Point(199, 75);
            this.txtstylename.Name = "txtstylename";
            this.txtstylename.Size = new System.Drawing.Size(217, 21);
            this.txtstylename.TabIndex = 341;
            this.txtstylename.SelectedIndexChanged += new System.EventHandler(this.txtstylename_SelectedIndexChanged);
            this.txtstylename.SelectedValueChanged += new System.EventHandler(this.txtstylename_SelectedValueChanged);
            // 
            // ddlbooking
            // 
            this.ddlbooking.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlbooking.FormattingEnabled = true;
            this.ddlbooking.Location = new System.Drawing.Point(199, 108);
            this.ddlbooking.Name = "ddlbooking";
            this.ddlbooking.Size = new System.Drawing.Size(217, 21);
            this.ddlbooking.TabIndex = 340;
            this.ddlbooking.SelectedIndexChanged += new System.EventHandler(this.ddlbooking_SelectedIndexChanged);
            // 
            // chkbooking
            // 
            this.chkbooking.AutoSize = true;
            this.chkbooking.Location = new System.Drawing.Point(33, 111);
            this.chkbooking.Name = "chkbooking";
            this.chkbooking.Size = new System.Drawing.Size(15, 14);
            this.chkbooking.TabIndex = 211;
            this.chkbooking.UseVisualStyleBackColor = true;
            this.chkbooking.CheckedChanged += new System.EventHandler(this.chkbooking_CheckedChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(65, 110);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(63, 15);
            this.label4.TabIndex = 212;
            this.label4.Text = "Booking:";
            // 
            // chkitemname
            // 
            this.chkitemname.AutoSize = true;
            this.chkitemname.Location = new System.Drawing.Point(33, 76);
            this.chkitemname.Name = "chkitemname";
            this.chkitemname.Size = new System.Drawing.Size(15, 14);
            this.chkitemname.TabIndex = 85;
            this.chkitemname.UseVisualStyleBackColor = true;
            this.chkitemname.CheckedChanged += new System.EventHandler(this.chkitemname_CheckedChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(65, 75);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(78, 15);
            this.label6.TabIndex = 87;
            this.label6.Text = "Stylename:";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(297, 12);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(21, 15);
            this.label24.TabIndex = 78;
            this.label24.Text = "To";
            // 
            // dtppdate1
            // 
            this.dtppdate1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtppdate1.Location = new System.Drawing.Point(324, 10);
            this.dtppdate1.Name = "dtppdate1";
            this.dtppdate1.Size = new System.Drawing.Size(92, 20);
            this.dtppdate1.TabIndex = 52;
            // 
            // chkbrandname
            // 
            this.chkbrandname.AutoSize = true;
            this.chkbrandname.Location = new System.Drawing.Point(32, 45);
            this.chkbrandname.Name = "chkbrandname";
            this.chkbrandname.Size = new System.Drawing.Size(15, 14);
            this.chkbrandname.TabIndex = 2;
            this.chkbrandname.UseVisualStyleBackColor = true;
            this.chkbrandname.CheckedChanged += new System.EventHandler(this.chkbrandname_CheckedChanged);
            // 
            // chkdate
            // 
            this.chkdate.AutoSize = true;
            this.chkdate.Location = new System.Drawing.Point(32, 14);
            this.chkdate.Name = "chkdate";
            this.chkdate.Size = new System.Drawing.Size(15, 14);
            this.chkdate.TabIndex = 1;
            this.chkdate.UseVisualStyleBackColor = true;
            this.chkdate.CheckedChanged += new System.EventHandler(this.chkdate_CheckedChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(64, 11);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 15);
            this.label3.TabIndex = 50;
            this.label3.Text = "Order Date:";
            // 
            // dtppdate
            // 
            this.dtppdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtppdate.Location = new System.Drawing.Point(199, 10);
            this.dtppdate.Name = "dtppdate";
            this.dtppdate.Size = new System.Drawing.Size(92, 20);
            this.dtppdate.TabIndex = 4;
            // 
            // label26
            // 
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label26.Location = new System.Drawing.Point(64, 43);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(95, 15);
            this.label26.TabIndex = 49;
            this.label26.Text = "Brand Name :";
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.White;
            this.btnPrint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnPrint.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnPrint.Location = new System.Drawing.Point(1059, 182);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(72, 25);
            this.btnPrint.TabIndex = 86;
            this.btnPrint.Text = "Print";
            this.btnPrint.UseVisualStyleBackColor = false;
            // 
            // lbltotal
            // 
            this.lbltotal.AutoSize = true;
            this.lbltotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotal.ForeColor = System.Drawing.Color.Red;
            this.lbltotal.Location = new System.Drawing.Point(632, 189);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(15, 15);
            this.lbltotal.TabIndex = 83;
            this.lbltotal.Text = "0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(482, 188);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(107, 15);
            this.label2.TabIndex = 82;
            this.label2.Text = "Total Order Qty:";
            // 
            // gvbookinglist
            // 
            this.gvbookinglist.AllowUserToAddRows = false;
            this.gvbookinglist.AllowUserToOrderColumns = true;
            this.gvbookinglist.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.gvbookinglist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvbookinglist.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkgrid1});
            this.gvbookinglist.Location = new System.Drawing.Point(12, 211);
            this.gvbookinglist.Name = "gvbookinglist";
            this.gvbookinglist.Size = new System.Drawing.Size(1119, 317);
            this.gvbookinglist.TabIndex = 80;
            // 
            // chkgrid1
            // 
            this.chkgrid1.HeaderText = "Select";
            this.chkgrid1.Name = "chkgrid1";
            this.chkgrid1.Width = 50;
            // 
            // btnviewdetails
            // 
            this.btnviewdetails.BackColor = System.Drawing.Color.White;
            this.btnviewdetails.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnviewdetails.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnviewdetails.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnviewdetails.Location = new System.Drawing.Point(12, 178);
            this.btnviewdetails.Name = "btnviewdetails";
            this.btnviewdetails.Size = new System.Drawing.Size(129, 29);
            this.btnviewdetails.TabIndex = 81;
            this.btnviewdetails.Text = "&View Details";
            this.btnviewdetails.UseVisualStyleBackColor = false;
            this.btnviewdetails.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnsearch
            // 
            this.btnsearch.BackColor = System.Drawing.Color.White;
            this.btnsearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsearch.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnsearch.Location = new System.Drawing.Point(486, 104);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(72, 25);
            this.btnsearch.TabIndex = 87;
            this.btnsearch.Text = "&Search";
            this.btnsearch.UseVisualStyleBackColor = false;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            // 
            // btnclear
            // 
            this.btnclear.BackColor = System.Drawing.Color.White;
            this.btnclear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnclear.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnclear.Location = new System.Drawing.Point(582, 104);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(72, 25);
            this.btnclear.TabIndex = 343;
            this.btnclear.Text = "&Clear";
            this.btnclear.UseVisualStyleBackColor = false;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // btnedit
            // 
            this.btnedit.BackColor = System.Drawing.Color.White;
            this.btnedit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnedit.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnedit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnedit.Location = new System.Drawing.Point(147, 180);
            this.btnedit.Name = "btnedit";
            this.btnedit.Size = new System.Drawing.Size(78, 27);
            this.btnedit.TabIndex = 87;
            this.btnedit.Text = "&Edit";
            this.btnedit.UseVisualStyleBackColor = false;
            this.btnedit.Click += new System.EventHandler(this.btnedit_Click_1);
            // 
            // bookinglist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1163, 539);
            this.Controls.Add(this.btnedit);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnviewdetails);
            this.Controls.Add(this.lbltotal);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.gvbookinglist);
            this.Controls.Add(this.panel1);
            this.Name = "bookinglist";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Buyer Order List";
            this.Load += new System.EventHandler(this.bookinglist_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvbookinglist)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox chkitemname;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.DateTimePicker dtppdate1;
        private System.Windows.Forms.CheckBox chkbrandname;
        private System.Windows.Forms.CheckBox chkdate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtppdate;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Label lbltotal;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView gvbookinglist;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkgrid1;
        private System.Windows.Forms.CheckBox chkbooking;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox ddlbooking;
        private System.Windows.Forms.ComboBox txtstylename;
        private System.Windows.Forms.ComboBox ddlbrandname1;
        private System.Windows.Forms.Button btnviewdetails;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.Button btnedit;
    }
}