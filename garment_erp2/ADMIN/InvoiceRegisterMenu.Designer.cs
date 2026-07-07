namespace garment_erp2.ADMIN
{
    partial class InvoiceRegisterMenu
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
            this.panel3 = new System.Windows.Forms.Panel();
            this.lblSearchbyList = new System.Windows.Forms.Label();
            this.gvInvoiceList = new System.Windows.Forms.DataGridView();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lblSearchBy = new System.Windows.Forms.Label();
            this.label136 = new System.Windows.Forms.Label();
            this.gvInvoiceSummary = new System.Windows.Forms.DataGridView();
            this.panel17 = new System.Windows.Forms.Panel();
            this.rbtinvoicesummarywithbrandandyear = new System.Windows.Forms.RadioButton();
            this.rbtinvoicewisebrand = new System.Windows.Forms.RadioButton();
            this.rbtyearlyinvoicesummary = new System.Windows.Forms.RadioButton();
            this.gvsummary_master = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvInvoiceList)).BeginInit();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvInvoiceSummary)).BeginInit();
            this.panel17.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsummary_master)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightSkyBlue;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1309, 618);
            this.panel1.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.LightBlue;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.lblSearchbyList);
            this.panel3.Controls.Add(this.gvInvoiceList);
            this.panel3.Location = new System.Drawing.Point(-1, 246);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1307, 448);
            this.panel3.TabIndex = 312;
            // 
            // lblSearchbyList
            // 
            this.lblSearchbyList.AutoSize = true;
            this.lblSearchbyList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchbyList.ForeColor = System.Drawing.Color.Blue;
            this.lblSearchbyList.Location = new System.Drawing.Point(10, 1);
            this.lblSearchbyList.Name = "lblSearchbyList";
            this.lblSearchbyList.Size = new System.Drawing.Size(12, 15);
            this.lblSearchbyList.TabIndex = 314;
            this.lblSearchbyList.Text = "-";
            // 
            // gvInvoiceList
            // 
            this.gvInvoiceList.AllowUserToAddRows = false;
            this.gvInvoiceList.AllowUserToDeleteRows = false;
            this.gvInvoiceList.AllowUserToOrderColumns = true;
            this.gvInvoiceList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvInvoiceList.Location = new System.Drawing.Point(10, 21);
            this.gvInvoiceList.Name = "gvInvoiceList";
            this.gvInvoiceList.ReadOnly = true;
            this.gvInvoiceList.Size = new System.Drawing.Size(1287, 425);
            this.gvInvoiceList.TabIndex = 312;
            this.gvInvoiceList.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvInvoiceList_RowPostPaint);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.LightBlue;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.lblSearchBy);
            this.panel2.Controls.Add(this.label136);
            this.panel2.Controls.Add(this.gvInvoiceSummary);
            this.panel2.Controls.Add(this.panel17);
            this.panel2.Controls.Add(this.gvsummary_master);
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1306, 246);
            this.panel2.TabIndex = 311;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(998, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 15);
            this.label1.TabIndex = 314;
            this.label1.Text = "Search By ";
            // 
            // lblSearchBy
            // 
            this.lblSearchBy.AutoSize = true;
            this.lblSearchBy.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSearchBy.ForeColor = System.Drawing.Color.Blue;
            this.lblSearchBy.Location = new System.Drawing.Point(372, 3);
            this.lblSearchBy.Name = "lblSearchBy";
            this.lblSearchBy.Size = new System.Drawing.Size(12, 15);
            this.lblSearchBy.TabIndex = 313;
            this.lblSearchBy.Text = "-";
            // 
            // label136
            // 
            this.label136.AutoSize = true;
            this.label136.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label136.ForeColor = System.Drawing.Color.Blue;
            this.label136.Location = new System.Drawing.Point(10, 3);
            this.label136.Name = "label136";
            this.label136.Size = new System.Drawing.Size(128, 15);
            this.label136.TabIndex = 312;
            this.label136.Text = "Invoice Summary ::";
            // 
            // gvInvoiceSummary
            // 
            this.gvInvoiceSummary.AllowUserToAddRows = false;
            this.gvInvoiceSummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvInvoiceSummary.Location = new System.Drawing.Point(10, 21);
            this.gvInvoiceSummary.Name = "gvInvoiceSummary";
            this.gvInvoiceSummary.ReadOnly = true;
            this.gvInvoiceSummary.Size = new System.Drawing.Size(359, 219);
            this.gvInvoiceSummary.TabIndex = 311;
            this.gvInvoiceSummary.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvInvoiceSummary_CellContentClick);
            this.gvInvoiceSummary.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvInvoiceSummary_RowPostPaint);
            // 
            // panel17
            // 
            this.panel17.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.panel17.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel17.Controls.Add(this.rbtinvoicesummarywithbrandandyear);
            this.panel17.Controls.Add(this.rbtinvoicewisebrand);
            this.panel17.Controls.Add(this.rbtyearlyinvoicesummary);
            this.panel17.Location = new System.Drawing.Point(1001, 21);
            this.panel17.Name = "panel17";
            this.panel17.Size = new System.Drawing.Size(300, 90);
            this.panel17.TabIndex = 310;
            // 
            // rbtinvoicesummarywithbrandandyear
            // 
            this.rbtinvoicesummarywithbrandandyear.AutoSize = true;
            this.rbtinvoicesummarywithbrandandyear.Font = new System.Drawing.Font("Times New Roman", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtinvoicesummarywithbrandandyear.Location = new System.Drawing.Point(3, 54);
            this.rbtinvoicesummarywithbrandandyear.Name = "rbtinvoicesummarywithbrandandyear";
            this.rbtinvoicesummarywithbrandandyear.Size = new System.Drawing.Size(292, 18);
            this.rbtinvoicesummarywithbrandandyear.TabIndex = 316;
            this.rbtinvoicesummarywithbrandandyear.TabStop = true;
            this.rbtinvoicesummarywithbrandandyear.Text = "INVOICE SUMMARY WITH BRAND AND YEAR WISE";
            this.rbtinvoicesummarywithbrandandyear.UseVisualStyleBackColor = true;
            this.rbtinvoicesummarywithbrandandyear.CheckedChanged += new System.EventHandler(this.rbtinvoicesummarywithbrandandyear_CheckedChanged);
            // 
            // rbtinvoicewisebrand
            // 
            this.rbtinvoicewisebrand.AutoSize = true;
            this.rbtinvoicewisebrand.Font = new System.Drawing.Font("Times New Roman", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtinvoicewisebrand.Location = new System.Drawing.Point(3, 30);
            this.rbtinvoicewisebrand.Name = "rbtinvoicewisebrand";
            this.rbtinvoicewisebrand.Size = new System.Drawing.Size(233, 18);
            this.rbtinvoicewisebrand.TabIndex = 311;
            this.rbtinvoicewisebrand.TabStop = true;
            this.rbtinvoicewisebrand.Text = "INVOICE SUMMARY WITH BRAND WISE";
            this.rbtinvoicewisebrand.UseVisualStyleBackColor = true;
            this.rbtinvoicewisebrand.CheckedChanged += new System.EventHandler(this.rbtinvoicewisebrand_CheckedChanged);
            // 
            // rbtyearlyinvoicesummary
            // 
            this.rbtyearlyinvoicesummary.AutoSize = true;
            this.rbtyearlyinvoicesummary.Font = new System.Drawing.Font("Times New Roman", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtyearlyinvoicesummary.Location = new System.Drawing.Point(3, 6);
            this.rbtyearlyinvoicesummary.Name = "rbtyearlyinvoicesummary";
            this.rbtyearlyinvoicesummary.Size = new System.Drawing.Size(221, 18);
            this.rbtyearlyinvoicesummary.TabIndex = 310;
            this.rbtyearlyinvoicesummary.TabStop = true;
            this.rbtyearlyinvoicesummary.Text = "INVOICE SUMMARY WITH YEARWISE";
            this.rbtyearlyinvoicesummary.UseVisualStyleBackColor = true;
            this.rbtyearlyinvoicesummary.CheckedChanged += new System.EventHandler(this.rbtyearlyinvoicesummary_CheckedChanged);
            // 
            // gvsummary_master
            // 
            this.gvsummary_master.AllowUserToAddRows = false;
            this.gvsummary_master.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvsummary_master.Location = new System.Drawing.Point(375, 21);
            this.gvsummary_master.Name = "gvsummary_master";
            this.gvsummary_master.ReadOnly = true;
            this.gvsummary_master.Size = new System.Drawing.Size(620, 220);
            this.gvsummary_master.TabIndex = 0;
            this.gvsummary_master.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvsummary_master_CellClick);
            this.gvsummary_master.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvsummary_master_RowPostPaint);
            // 
            // InvoiceRegisterMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1309, 618);
            this.Controls.Add(this.panel1);
            this.Name = "InvoiceRegisterMenu";
            this.Text = "InvoiceRegisterMenu";
            this.Load += new System.EventHandler(this.InvoiceRegisterMenu_Load);
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvInvoiceList)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvInvoiceSummary)).EndInit();
            this.panel17.ResumeLayout(false);
            this.panel17.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsummary_master)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblSearchbyList;
        private System.Windows.Forms.DataGridView gvInvoiceList;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblSearchBy;
        private System.Windows.Forms.Label label136;
        private System.Windows.Forms.DataGridView gvInvoiceSummary;
        private System.Windows.Forms.Panel panel17;
        private System.Windows.Forms.RadioButton rbtinvoicesummarywithbrandandyear;
        private System.Windows.Forms.RadioButton rbtinvoicewisebrand;
        private System.Windows.Forms.RadioButton rbtyearlyinvoicesummary;
        private System.Windows.Forms.DataGridView gvsummary_master;

    }
}