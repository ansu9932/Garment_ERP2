namespace garment_erp2.ACCOUNT
{
    partial class InvoiceSalesReport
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.button1 = new System.Windows.Forms.Button();
            this.PNLVIEW = new System.Windows.Forms.Panel();
            this.gvPolist = new System.Windows.Forms.DataGridView();
            this.btnclosed = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.gvsummary = new System.Windows.Forms.DataGridView();
            this.gvSalesReport = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.ddlbrandname = new System.Windows.Forms.ComboBox();
            this.btnsearch = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.dtpto = new System.Windows.Forms.DateTimePicker();
            this.dtpfrom = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.PNLVIEW.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvPolist)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsummary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvSalesReport)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.PNLVIEW);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.gvSalesReport);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1272, 601);
            this.panel1.TabIndex = 3;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(1083, 15);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(149, 103);
            this.button1.TabIndex = 111;
            this.button1.Text = "&Export To Excel";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // PNLVIEW
            // 
            this.PNLVIEW.BackColor = System.Drawing.Color.White;
            this.PNLVIEW.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PNLVIEW.Controls.Add(this.gvPolist);
            this.PNLVIEW.Controls.Add(this.btnclosed);
            this.PNLVIEW.Location = new System.Drawing.Point(41, 219);
            this.PNLVIEW.Name = "PNLVIEW";
            this.PNLVIEW.Size = new System.Drawing.Size(1132, 321);
            this.PNLVIEW.TabIndex = 107;
            this.PNLVIEW.Visible = false;
            // 
            // gvPolist
            // 
            this.gvPolist.AllowUserToAddRows = false;
            this.gvPolist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvPolist.DefaultCellStyle = dataGridViewCellStyle1;
            this.gvPolist.Location = new System.Drawing.Point(9, 35);
            this.gvPolist.Name = "gvPolist";
            this.gvPolist.Size = new System.Drawing.Size(1075, 267);
            this.gvPolist.TabIndex = 107;
            this.gvPolist.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvPolist_RowPostPaint);
            // 
            // btnclosed
            // 
            this.btnclosed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnclosed.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnclosed.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnclosed.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclosed.ForeColor = System.Drawing.Color.Firebrick;
            this.btnclosed.Location = new System.Drawing.Point(1003, 3);
            this.btnclosed.Name = "btnclosed";
            this.btnclosed.Size = new System.Drawing.Size(81, 27);
            this.btnclosed.TabIndex = 106;
            this.btnclosed.Text = "CLOSED";
            this.btnclosed.UseVisualStyleBackColor = false;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.label3);
            this.panel3.Controls.Add(this.gvsummary);
            this.panel3.Location = new System.Drawing.Point(591, 15);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(486, 103);
            this.panel3.TabIndex = 103;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkBlue;
            this.label3.Location = new System.Drawing.Point(4, 3);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 13);
            this.label3.TabIndex = 100;
            this.label3.Text = "SUMMARY:";
            // 
            // gvsummary
            // 
            this.gvsummary.AllowUserToAddRows = false;
            this.gvsummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvsummary.DefaultCellStyle = dataGridViewCellStyle2;
            this.gvsummary.Location = new System.Drawing.Point(3, 19);
            this.gvsummary.Name = "gvsummary";
            this.gvsummary.Size = new System.Drawing.Size(464, 76);
            this.gvsummary.TabIndex = 0;
            this.gvsummary.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvsummary_RowPostPaint);
            // 
            // gvSalesReport
            // 
            this.gvSalesReport.AllowUserToAddRows = false;
            this.gvSalesReport.AllowUserToDeleteRows = false;
            this.gvSalesReport.AllowUserToOrderColumns = true;
            this.gvSalesReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvSalesReport.DefaultCellStyle = dataGridViewCellStyle3;
            this.gvSalesReport.Location = new System.Drawing.Point(11, 132);
            this.gvSalesReport.Name = "gvSalesReport";
            this.gvSalesReport.ReadOnly = true;
            this.gvSalesReport.Size = new System.Drawing.Size(1221, 467);
            this.gvSalesReport.TabIndex = 104;
            this.gvSalesReport.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvSalesReport_RowPostPaint);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.checkBox1);
            this.panel2.Controls.Add(this.ddlbrandname);
            this.panel2.Controls.Add(this.btnsearch);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.dtpto);
            this.panel2.Controls.Add(this.dtpfrom);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Location = new System.Drawing.Point(11, 11);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(574, 107);
            this.panel2.TabIndex = 102;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(63, 61);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(121, 17);
            this.checkBox1.TabIndex = 111;
            this.checkBox1.Text = "Select Brand Name ";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // ddlbrandname
            // 
            this.ddlbrandname.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlbrandname.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlbrandname.FormattingEnabled = true;
            this.ddlbrandname.Location = new System.Drawing.Point(235, 61);
            this.ddlbrandname.Name = "ddlbrandname";
            this.ddlbrandname.Size = new System.Drawing.Size(198, 24);
            this.ddlbrandname.TabIndex = 110;
            // 
            // btnsearch
            // 
            this.btnsearch.BackColor = System.Drawing.Color.Silver;
            this.btnsearch.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnsearch.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnsearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearch.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnsearch.Location = new System.Drawing.Point(455, 26);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(114, 56);
            this.btnsearch.TabIndex = 109;
            this.btnsearch.Text = "SEARCH";
            this.btnsearch.UseVisualStyleBackColor = false;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.DarkBlue;
            this.label5.Location = new System.Drawing.Point(197, 10);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(24, 13);
            this.label5.TabIndex = 105;
            this.label5.Text = "TO";
            // 
            // dtpto
            // 
            this.dtpto.Location = new System.Drawing.Point(235, 26);
            this.dtpto.Name = "dtpto";
            this.dtpto.Size = new System.Drawing.Size(198, 20);
            this.dtpto.TabIndex = 104;
            this.dtpto.ValueChanged += new System.EventHandler(this.dtpto_ValueChanged);
            // 
            // dtpfrom
            // 
            this.dtpfrom.Location = new System.Drawing.Point(6, 26);
            this.dtpfrom.Name = "dtpfrom";
            this.dtpfrom.Size = new System.Drawing.Size(178, 20);
            this.dtpfrom.TabIndex = 103;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DarkBlue;
            this.label4.Location = new System.Drawing.Point(3, 7);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 13);
            this.label4.TabIndex = 102;
            this.label4.Text = "Invoice Date";
            // 
            // InvoiceSalesReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1272, 601);
            this.Controls.Add(this.panel1);
            this.Name = "InvoiceSalesReport";
            this.Text = "InvoiceSalesReport";
            this.panel1.ResumeLayout(false);
            this.PNLVIEW.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvPolist)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsummary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvSalesReport)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Panel PNLVIEW;
        private System.Windows.Forms.DataGridView gvPolist;
        private System.Windows.Forms.Button btnclosed;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView gvsummary;
        private System.Windows.Forms.DataGridView gvSalesReport;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtpto;
        private System.Windows.Forms.DateTimePicker dtpfrom;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox ddlbrandname;
        private System.Windows.Forms.CheckBox checkBox1;
    }
}