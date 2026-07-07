namespace garment_erp2.ACCOUNT
{
    partial class EMTINVOICELISTBYUNPAID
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnadd = new System.Windows.Forms.Button();
            this.gvemtstoregeqty = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.ddlpendingpaymentlist = new System.Windows.Forms.ComboBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvemtstoregeqty)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.ddlpendingpaymentlist);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btnadd);
            this.panel1.Controls.Add(this.gvemtstoregeqty);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1241, 686);
            this.panel1.TabIndex = 4;
            // 
            // btnadd
            // 
            this.btnadd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.btnadd.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnadd.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnadd.ForeColor = System.Drawing.Color.Yellow;
            this.btnadd.Location = new System.Drawing.Point(955, 11);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(273, 74);
            this.btnadd.TabIndex = 301;
            this.btnadd.Text = "&PAYMENT PROCESS";
            this.btnadd.UseVisualStyleBackColor = false;
            this.btnadd.Click += new System.EventHandler(this.btnadd_Click);
            // 
            // gvemtstoregeqty
            // 
            this.gvemtstoregeqty.AllowUserToAddRows = false;
            this.gvemtstoregeqty.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvemtstoregeqty.DefaultCellStyle = dataGridViewCellStyle4;
            this.gvemtstoregeqty.Location = new System.Drawing.Point(11, 100);
            this.gvemtstoregeqty.Name = "gvemtstoregeqty";
            this.gvemtstoregeqty.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.gvemtstoregeqty.RowHeadersWidth = 70;
            this.gvemtstoregeqty.Size = new System.Drawing.Size(1217, 573);
            this.gvemtstoregeqty.TabIndex = 288;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(11, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(187, 27);
            this.label1.TabIndex = 306;
            this.label1.Text = "EMT INVOICENO";
            // 
            // ddlpendingpaymentlist
            // 
            this.ddlpendingpaymentlist.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlpendingpaymentlist.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlpendingpaymentlist.FormattingEnabled = true;
            this.ddlpendingpaymentlist.ItemHeight = 20;
            this.ddlpendingpaymentlist.Location = new System.Drawing.Point(216, 23);
            this.ddlpendingpaymentlist.Name = "ddlpendingpaymentlist";
            this.ddlpendingpaymentlist.Size = new System.Drawing.Size(397, 28);
            this.ddlpendingpaymentlist.TabIndex = 318;
            this.ddlpendingpaymentlist.SelectedIndexChanged += new System.EventHandler(this.ddlpendingpaymentlist_SelectedIndexChanged);
            // 
            // EMTINVOICELISTBYUNPAID
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1241, 686);
            this.Controls.Add(this.panel1);
            this.Name = "EMTINVOICELISTBYUNPAID";
            this.Text = "EMT PAYMENT REQUISION SHEET";
            this.Load += new System.EventHandler(this.EMTINVOICELISTBYUNPAID_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvemtstoregeqty)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnadd;
        private System.Windows.Forms.DataGridView gvemtstoregeqty;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox ddlpendingpaymentlist;
    }
}