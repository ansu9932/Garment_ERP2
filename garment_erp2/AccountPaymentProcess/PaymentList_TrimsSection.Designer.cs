namespace garment_erp2.AccountPaymentProcess
{
    partial class PaymentList_TrimsSection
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlview = new System.Windows.Forms.Panel();
            this.gvsupplierlist = new System.Windows.Forms.DataGridView();
            this.txtSearchSupplier = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.gvList = new System.Windows.Forms.DataGridView();
            this.pnlview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsupplierlist)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvList)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlview
            // 
            this.pnlview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.pnlview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlview.Controls.Add(this.gvList);
            this.pnlview.Controls.Add(this.label3);
            this.pnlview.Controls.Add(this.txtSearchSupplier);
            this.pnlview.Controls.Add(this.gvsupplierlist);
            this.pnlview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlview.Location = new System.Drawing.Point(0, 0);
            this.pnlview.Name = "pnlview";
            this.pnlview.Size = new System.Drawing.Size(1367, 596);
            this.pnlview.TabIndex = 369;
            // 
            // gvsupplierlist
            // 
            this.gvsupplierlist.AllowUserToAddRows = false;
            this.gvsupplierlist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvsupplierlist.DefaultCellStyle = dataGridViewCellStyle3;
            this.gvsupplierlist.Location = new System.Drawing.Point(886, 44);
            this.gvsupplierlist.Name = "gvsupplierlist";
            this.gvsupplierlist.ReadOnly = true;
            this.gvsupplierlist.Size = new System.Drawing.Size(468, 539);
            this.gvsupplierlist.TabIndex = 375;
            this.gvsupplierlist.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvsupplierlist_CellContentClick);
            // 
            // txtSearchSupplier
            // 
            this.txtSearchSupplier.BackColor = System.Drawing.Color.White;
            this.txtSearchSupplier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSearchSupplier.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchSupplier.Location = new System.Drawing.Point(1004, 16);
            this.txtSearchSupplier.Name = "txtSearchSupplier";
            this.txtSearchSupplier.Size = new System.Drawing.Size(350, 22);
            this.txtSearchSupplier.TabIndex = 376;
            this.txtSearchSupplier.TextChanged += new System.EventHandler(this.txtChequeNo_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkBlue;
            this.label3.Location = new System.Drawing.Point(889, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 14);
            this.label3.TabIndex = 377;
            this.label3.Text = "SupplierName";
            // 
            // gvList
            // 
            this.gvList.AllowUserToAddRows = false;
            this.gvList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvList.DefaultCellStyle = dataGridViewCellStyle4;
            this.gvList.Location = new System.Drawing.Point(3, 44);
            this.gvList.Name = "gvList";
            this.gvList.ReadOnly = true;
            this.gvList.Size = new System.Drawing.Size(852, 539);
            this.gvList.TabIndex = 378;
            // 
            // PaymentList_TrimsSection
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1367, 596);
            this.Controls.Add(this.pnlview);
            this.Name = "PaymentList_TrimsSection";
            this.Text = "PaymentList_TrimsSection";
            this.Load += new System.EventHandler(this.PaymentList_TrimsSection_Load);
            this.pnlview.ResumeLayout(false);
            this.pnlview.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsupplierlist)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlview;
        private System.Windows.Forms.DataGridView gvList;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtSearchSupplier;
        private System.Windows.Forms.DataGridView gvsupplierlist;
    }
}