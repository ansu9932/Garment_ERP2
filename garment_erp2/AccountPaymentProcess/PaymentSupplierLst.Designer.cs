namespace garment_erp2.AccountPaymentProcess
{
    partial class PaymentSupplierLst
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
            this.GvAdd = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.GvAdd)).BeginInit();
            this.SuspendLayout();
            // 
            // GvAdd
            // 
            this.GvAdd.AllowUserToAddRows = false;
            this.GvAdd.AllowUserToDeleteRows = false;
            this.GvAdd.AllowUserToOrderColumns = true;
            this.GvAdd.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Times New Roman", 24.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GvAdd.DefaultCellStyle = dataGridViewCellStyle1;
            this.GvAdd.Location = new System.Drawing.Point(25, 12);
            this.GvAdd.Name = "GvAdd";
            this.GvAdd.Size = new System.Drawing.Size(879, 459);
            this.GvAdd.TabIndex = 324;
            this.GvAdd.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GvAdd_CellClick);
            this.GvAdd.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GvAdd_CellContentClick);
            this.GvAdd.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GvAdd_RowPostPaint);
            // 
            // PaymentSupplierLst
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(917, 496);
            this.Controls.Add(this.GvAdd);
            this.Name = "PaymentSupplierLst";
            this.Text = "PaymentSupplierLst";
            this.Load += new System.EventHandler(this.PaymentSupplierLst_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GvAdd)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView GvAdd;
    }
}