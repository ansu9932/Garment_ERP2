namespace garment_erp2.AccountPaymentProcess.AccountInvoiceConfirmation
{
    partial class AccountInvoiceConfirmation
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.gvInvoiceList = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.gvTallypostedTallyvoucherList = new System.Windows.Forms.DataGridView();
            this.pnltallyposting = new System.Windows.Forms.Panel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.lblinvoicetype = new System.Windows.Forms.Label();
            this._txtinvoiceno = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this._txtnetamount = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this._tallyamount = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnupdatetailly = new System.Windows.Forms.Button();
            this.dtptaillydate = new System.Windows.Forms.DateTimePicker();
            this.label19 = new System.Windows.Forms.Label();
            this.txttallyno = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.label136 = new System.Windows.Forms.Label();
            this.gvsummary_master = new System.Windows.Forms.DataGridView();
            this.label4 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvInvoiceList)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvTallypostedTallyvoucherList)).BeginInit();
            this.pnltallyposting.SuspendLayout();
            this.panel6.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsummary_master)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.tabControl1);
            this.panel1.Controls.Add(this.pnltallyposting);
            this.panel1.Controls.Add(this.label136);
            this.panel1.Controls.Add(this.gvsummary_master);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1302, 618);
            this.panel1.TabIndex = 0;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(3, 279);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1294, 336);
            this.tabControl1.TabIndex = 316;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.gvInvoiceList);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1286, 310);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "PENDING INVOICE LIST (TALLY VOUCHER)";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // gvInvoiceList
            // 
            this.gvInvoiceList.AllowUserToAddRows = false;
            this.gvInvoiceList.AllowUserToDeleteRows = false;
            this.gvInvoiceList.AllowUserToOrderColumns = true;
            this.gvInvoiceList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvInvoiceList.DefaultCellStyle = dataGridViewCellStyle8;
            this.gvInvoiceList.Location = new System.Drawing.Point(0, -4);
            this.gvInvoiceList.Name = "gvInvoiceList";
            this.gvInvoiceList.ReadOnly = true;
            this.gvInvoiceList.Size = new System.Drawing.Size(1287, 312);
            this.gvInvoiceList.TabIndex = 314;
            this.gvInvoiceList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvInvoiceList_CellClick);
            this.gvInvoiceList.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvInvoiceList_RowPostPaint_1);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.gvTallypostedTallyvoucherList);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1286, 310);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "TALLY POSTED VOUCHER INVOICE LIST";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // gvTallypostedTallyvoucherList
            // 
            this.gvTallypostedTallyvoucherList.AllowUserToAddRows = false;
            this.gvTallypostedTallyvoucherList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvTallypostedTallyvoucherList.DefaultCellStyle = dataGridViewCellStyle9;
            this.gvTallypostedTallyvoucherList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gvTallypostedTallyvoucherList.Location = new System.Drawing.Point(3, 3);
            this.gvTallypostedTallyvoucherList.Name = "gvTallypostedTallyvoucherList";
            this.gvTallypostedTallyvoucherList.ReadOnly = true;
            this.gvTallypostedTallyvoucherList.Size = new System.Drawing.Size(1280, 304);
            this.gvTallypostedTallyvoucherList.TabIndex = 2;
            this.gvTallypostedTallyvoucherList.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvTallypostedTallyvoucherList_RowPostPaint);
            // 
            // pnltallyposting
            // 
            this.pnltallyposting.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.pnltallyposting.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnltallyposting.Controls.Add(this.panel6);
            this.pnltallyposting.Location = new System.Drawing.Point(862, 26);
            this.pnltallyposting.Name = "pnltallyposting";
            this.pnltallyposting.Size = new System.Drawing.Size(439, 251);
            this.pnltallyposting.TabIndex = 315;
            this.pnltallyposting.Visible = false;
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.panel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel6.Controls.Add(this.lblinvoicetype);
            this.panel6.Controls.Add(this._txtinvoiceno);
            this.panel6.Controls.Add(this.label3);
            this.panel6.Controls.Add(this._txtnetamount);
            this.panel6.Controls.Add(this.label2);
            this.panel6.Controls.Add(this._tallyamount);
            this.panel6.Controls.Add(this.label1);
            this.panel6.Controls.Add(this.btnupdatetailly);
            this.panel6.Controls.Add(this.dtptaillydate);
            this.panel6.Controls.Add(this.label19);
            this.panel6.Controls.Add(this.txttallyno);
            this.panel6.Controls.Add(this.label20);
            this.panel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel6.Location = new System.Drawing.Point(0, 0);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(437, 249);
            this.panel6.TabIndex = 323;
            this.panel6.Paint += new System.Windows.Forms.PaintEventHandler(this.panel6_Paint);
            // 
            // lblinvoicetype
            // 
            this.lblinvoicetype.AutoSize = true;
            this.lblinvoicetype.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblinvoicetype.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblinvoicetype.Location = new System.Drawing.Point(228, 68);
            this.lblinvoicetype.Name = "lblinvoicetype";
            this.lblinvoicetype.Size = new System.Drawing.Size(14, 13);
            this.lblinvoicetype.TabIndex = 117;
            this.lblinvoicetype.Text = "0";
            // 
            // _txtinvoiceno
            // 
            this._txtinvoiceno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtinvoiceno.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtinvoiceno.Location = new System.Drawing.Point(230, 23);
            this._txtinvoiceno.Name = "_txtinvoiceno";
            this._txtinvoiceno.ReadOnly = true;
            this._txtinvoiceno.Size = new System.Drawing.Size(195, 24);
            this._txtinvoiceno.TabIndex = 116;
            this._txtinvoiceno.Text = "0";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkBlue;
            this.label3.Location = new System.Drawing.Point(228, 5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(73, 13);
            this.label3.TabIndex = 115;
            this.label3.Text = "Invoice No:";
            // 
            // _txtnetamount
            // 
            this._txtnetamount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtnetamount.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtnetamount.Location = new System.Drawing.Point(231, 110);
            this._txtnetamount.Name = "_txtnetamount";
            this._txtnetamount.ReadOnly = true;
            this._txtnetamount.Size = new System.Drawing.Size(195, 24);
            this._txtnetamount.TabIndex = 113;
            this._txtnetamount.Text = "0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkBlue;
            this.label2.Location = new System.Drawing.Point(232, 94);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(73, 13);
            this.label2.TabIndex = 114;
            this.label2.Text = "Net Amount";
            // 
            // _tallyamount
            // 
            this._tallyamount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._tallyamount.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._tallyamount.Location = new System.Drawing.Point(11, 110);
            this._tallyamount.Name = "_tallyamount";
            this._tallyamount.Size = new System.Drawing.Size(195, 24);
            this._tallyamount.TabIndex = 111;
            this._tallyamount.Text = "0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkBlue;
            this.label1.Location = new System.Drawing.Point(12, 94);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 13);
            this.label1.TabIndex = 112;
            this.label1.Text = "Tally Amount:";
            // 
            // btnupdatetailly
            // 
            this.btnupdatetailly.BackColor = System.Drawing.Color.Azure;
            this.btnupdatetailly.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnupdatetailly.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnupdatetailly.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnupdatetailly.ForeColor = System.Drawing.Color.Firebrick;
            this.btnupdatetailly.Location = new System.Drawing.Point(11, 170);
            this.btnupdatetailly.Name = "btnupdatetailly";
            this.btnupdatetailly.Size = new System.Drawing.Size(415, 72);
            this.btnupdatetailly.TabIndex = 110;
            this.btnupdatetailly.Text = "&Tally Posted with OutStanding";
            this.btnupdatetailly.UseVisualStyleBackColor = false;
            this.btnupdatetailly.Click += new System.EventHandler(this.btnupdatetailly_Click);
            // 
            // dtptaillydate
            // 
            this.dtptaillydate.Location = new System.Drawing.Point(11, 68);
            this.dtptaillydate.Name = "dtptaillydate";
            this.dtptaillydate.Size = new System.Drawing.Size(195, 20);
            this.dtptaillydate.TabIndex = 105;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.ForeColor = System.Drawing.Color.DarkBlue;
            this.label19.Location = new System.Drawing.Point(12, 53);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(73, 13);
            this.label19.TabIndex = 104;
            this.label19.Text = "Taily Date :";
            // 
            // txttallyno
            // 
            this.txttallyno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txttallyno.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttallyno.Location = new System.Drawing.Point(11, 23);
            this.txttallyno.Name = "txttallyno";
            this.txttallyno.Size = new System.Drawing.Size(195, 24);
            this.txttallyno.TabIndex = 102;
            this.txttallyno.Text = "0";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.ForeColor = System.Drawing.Color.DarkBlue;
            this.label20.Location = new System.Drawing.Point(8, 5);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(58, 13);
            this.label20.TabIndex = 103;
            this.label20.Text = "Tally No:";
            // 
            // label136
            // 
            this.label136.AutoSize = true;
            this.label136.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label136.ForeColor = System.Drawing.Color.Black;
            this.label136.Location = new System.Drawing.Point(3, 8);
            this.label136.Name = "label136";
            this.label136.Size = new System.Drawing.Size(128, 15);
            this.label136.TabIndex = 314;
            this.label136.Text = "Invoice Summary ::";
            // 
            // gvsummary_master
            // 
            this.gvsummary_master.AllowUserToAddRows = false;
            this.gvsummary_master.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvsummary_master.DefaultCellStyle = dataGridViewCellStyle7;
            this.gvsummary_master.Location = new System.Drawing.Point(3, 26);
            this.gvsummary_master.Name = "gvsummary_master";
            this.gvsummary_master.ReadOnly = true;
            this.gvsummary_master.Size = new System.Drawing.Size(853, 251);
            this.gvsummary_master.TabIndex = 1;
            this.gvsummary_master.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvsummary_master_CellClick);
            this.gvsummary_master.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvsummary_master_RowPostPaint);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.label4.Location = new System.Drawing.Point(435, 6);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(233, 15);
            this.label4.TabIndex = 317;
            this.label4.Text = "Invoice Sales And Trading Posting.,";
            // 
            // AccountInvoiceConfirmation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1302, 618);
            this.Controls.Add(this.panel1);
            this.Name = "AccountInvoiceConfirmation";
            this.Text = "AccountInvoiceConfirmation";
            this.Load += new System.EventHandler(this.AccountInvoiceConfirmation_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvInvoiceList)).EndInit();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvTallypostedTallyvoucherList)).EndInit();
            this.pnltallyposting.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsummary_master)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView gvsummary_master;
        private System.Windows.Forms.Label label136;
        private System.Windows.Forms.Panel pnltallyposting;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Button btnupdatetailly;
        private System.Windows.Forms.DateTimePicker dtptaillydate;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txttallyno;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.DataGridView gvInvoiceList;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView gvTallypostedTallyvoucherList;
        private System.Windows.Forms.TextBox _tallyamount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox _txtnetamount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblinvoicetype;
        private System.Windows.Forms.TextBox _txtinvoiceno;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}