namespace garment_erp2.ACCOUNT
{
    partial class TrimsSalesList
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.PNLeuroindia = new System.Windows.Forms.Panel();
            this.GvSalesTrimsInvoice = new System.Windows.Forms.DataGridView();
            this.panel12 = new System.Windows.Forms.Panel();
            this._txtettinvoice = new System.Windows.Forms.TextBox();
            this.label44 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.rbtIGG = new System.Windows.Forms.RadioButton();
            this.rbtOtherBuyer = new System.Windows.Forms.RadioButton();
            this.panel1.SuspendLayout();
            this.PNLeuroindia.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GvSalesTrimsInvoice)).BeginInit();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightSkyBlue;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.PNLeuroindia);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1301, 592);
            this.panel1.TabIndex = 5;
            // 
            // PNLeuroindia
            // 
            this.PNLeuroindia.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.PNLeuroindia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PNLeuroindia.Controls.Add(this.panel2);
            this.PNLeuroindia.Controls.Add(this.GvSalesTrimsInvoice);
            this.PNLeuroindia.Controls.Add(this.panel12);
            this.PNLeuroindia.Controls.Add(this._txtettinvoice);
            this.PNLeuroindia.Controls.Add(this.label44);
            this.PNLeuroindia.Dock = System.Windows.Forms.DockStyle.Fill;
            this.PNLeuroindia.Location = new System.Drawing.Point(0, 0);
            this.PNLeuroindia.Name = "PNLeuroindia";
            this.PNLeuroindia.Size = new System.Drawing.Size(1299, 590);
            this.PNLeuroindia.TabIndex = 411;
            // 
            // GvSalesTrimsInvoice
            // 
            this.GvSalesTrimsInvoice.AllowUserToAddRows = false;
            this.GvSalesTrimsInvoice.AllowUserToDeleteRows = false;
            this.GvSalesTrimsInvoice.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.GvSalesTrimsInvoice.DefaultCellStyle = dataGridViewCellStyle1;
            this.GvSalesTrimsInvoice.Location = new System.Drawing.Point(12, 50);
            this.GvSalesTrimsInvoice.Name = "GvSalesTrimsInvoice";
            this.GvSalesTrimsInvoice.Size = new System.Drawing.Size(1275, 528);
            this.GvSalesTrimsInvoice.TabIndex = 421;
            this.GvSalesTrimsInvoice.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GvSalesTrimsInvoice_CellClick);
            this.GvSalesTrimsInvoice.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GvSalesTrimsInvoice_RowPostPaint);
            // 
            // panel12
            // 
            this.panel12.BackColor = System.Drawing.Color.Black;
            this.panel12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel12.Location = new System.Drawing.Point(2, 40);
            this.panel12.Name = "panel12";
            this.panel12.Size = new System.Drawing.Size(1296, 3);
            this.panel12.TabIndex = 408;
            // 
            // _txtettinvoice
            // 
            this._txtettinvoice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtettinvoice.Location = new System.Drawing.Point(183, 5);
            this._txtettinvoice.Name = "_txtettinvoice";
            this._txtettinvoice.Size = new System.Drawing.Size(195, 20);
            this._txtettinvoice.TabIndex = 402;
            // 
            // label44
            // 
            this.label44.AutoSize = true;
            this.label44.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label44.Location = new System.Drawing.Point(11, 5);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(122, 15);
            this.label44.TabIndex = 399;
            this.label44.Text = "ETT INVOICE NO#";
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.rbtOtherBuyer);
            this.panel2.Controls.Add(this.rbtIGG);
            this.panel2.Location = new System.Drawing.Point(478, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(280, 22);
            this.panel2.TabIndex = 422;
            // 
            // rbtIGG
            // 
            this.rbtIGG.AutoSize = true;
            this.rbtIGG.Checked = true;
            this.rbtIGG.Location = new System.Drawing.Point(3, 3);
            this.rbtIGG.Name = "rbtIGG";
            this.rbtIGG.Size = new System.Drawing.Size(80, 17);
            this.rbtIGG.TabIndex = 0;
            this.rbtIGG.TabStop = true;
            this.rbtIGG.Text = "IGG PRINT";
            this.rbtIGG.UseVisualStyleBackColor = true;
            // 
            // rbtOtherBuyer
            // 
            this.rbtOtherBuyer.AutoSize = true;
            this.rbtOtherBuyer.Location = new System.Drawing.Point(142, 1);
            this.rbtOtherBuyer.Name = "rbtOtherBuyer";
            this.rbtOtherBuyer.Size = new System.Drawing.Size(103, 17);
            this.rbtOtherBuyer.TabIndex = 1;
            this.rbtOtherBuyer.Text = "OTHER BUYER";
            this.rbtOtherBuyer.UseVisualStyleBackColor = true;
            // 
            // TrimsSalesList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1301, 592);
            this.Controls.Add(this.panel1);
            this.Name = "TrimsSalesList";
            this.Text = "TrimsSalesList";
            this.Load += new System.EventHandler(this.TrimsSalesList_Load);
            this.panel1.ResumeLayout(false);
            this.PNLeuroindia.ResumeLayout(false);
            this.PNLeuroindia.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GvSalesTrimsInvoice)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel PNLeuroindia;
        private System.Windows.Forms.DataGridView GvSalesTrimsInvoice;
        private System.Windows.Forms.Panel panel12;
        private System.Windows.Forms.TextBox _txtettinvoice;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton rbtOtherBuyer;
        private System.Windows.Forms.RadioButton rbtIGG;
    }
}