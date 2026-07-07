namespace garment_erp2.Production_DashBoard
{
    partial class ProductionExecution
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblselectwk = new System.Windows.Forms.Label();
            this.gvweekplnqty = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvweekplnqty)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.lblselectwk);
            this.panel1.Controls.Add(this.gvweekplnqty);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1266, 497);
            this.panel1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label1.Location = new System.Drawing.Point(38, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(225, 22);
            this.label1.TabIndex = 351;
            this.label1.Text = "WEEK WISE ORDER LIST";
            // 
            // lblselectwk
            // 
            this.lblselectwk.AutoSize = true;
            this.lblselectwk.BackColor = System.Drawing.Color.White;
            this.lblselectwk.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblselectwk.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblselectwk.ForeColor = System.Drawing.Color.Black;
            this.lblselectwk.Location = new System.Drawing.Point(438, 25);
            this.lblselectwk.Name = "lblselectwk";
            this.lblselectwk.Size = new System.Drawing.Size(264, 22);
            this.lblselectwk.TabIndex = 349;
            this.lblselectwk.Text = "PRODUCTION PLANNING LIST";
            // 
            // gvweekplnqty
            // 
            this.gvweekplnqty.AllowUserToAddRows = false;
            this.gvweekplnqty.AllowUserToDeleteRows = false;
            this.gvweekplnqty.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvweekplnqty.Location = new System.Drawing.Point(38, 50);
            this.gvweekplnqty.Name = "gvweekplnqty";
            this.gvweekplnqty.ReadOnly = true;
            this.gvweekplnqty.Size = new System.Drawing.Size(1215, 434);
            this.gvweekplnqty.TabIndex = 348;
            this.gvweekplnqty.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvweekplnqty_CellClick);
            this.gvweekplnqty.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvweekplnqty_CellContentClick);
            this.gvweekplnqty.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvweekplnqty_RowPostPaint);
            // 
            // ProductionExecution
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1266, 497);
            this.Controls.Add(this.panel1);
            this.Name = "ProductionExecution";
            this.Text = "ProductionExecution";
            this.Load += new System.EventHandler(this.ProductionExecution_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvweekplnqty)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblselectwk;
        private System.Windows.Forms.DataGridView gvweekplnqty;
    }
}