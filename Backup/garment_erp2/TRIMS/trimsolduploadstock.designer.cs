namespace garment_erp2.Trims
{
    partial class trimsolduploadstock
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
            this.components = new System.ComponentModel.Container();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.btnexporttostock = new System.Windows.Forms.Button();
            this.gvstockdetails = new System.Windows.Forms.DataGridView();
            this.lbltotal = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtinputrow = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.tlblSelectedCellsTotal = new System.Windows.Forms.Label();
            this.tlblPriceTotal = new System.Windows.Forms.Label();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.copyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pasteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.gvstockdetails)).BeginInit();
            this.panel1.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // btnexporttostock
            // 
            this.btnexporttostock.BackColor = System.Drawing.Color.White;
            this.btnexporttostock.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnexporttostock.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnexporttostock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnexporttostock.Location = new System.Drawing.Point(42, 13);
            this.btnexporttostock.Name = "btnexporttostock";
            this.btnexporttostock.Size = new System.Drawing.Size(169, 30);
            this.btnexporttostock.TabIndex = 151;
            this.btnexporttostock.Text = "UPLOAD OLD STOCK ";
            this.btnexporttostock.UseVisualStyleBackColor = false;
            this.btnexporttostock.Click += new System.EventHandler(this.btnexporttostock_Click);
            // 
            // gvstockdetails
            // 
            this.gvstockdetails.AllowUserToAddRows = false;
            this.gvstockdetails.AllowUserToOrderColumns = true;
            this.gvstockdetails.BackgroundColor = System.Drawing.Color.SlateGray;
            this.gvstockdetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvstockdetails.Location = new System.Drawing.Point(42, 47);
            this.gvstockdetails.Name = "gvstockdetails";
            this.gvstockdetails.Size = new System.Drawing.Size(1175, 433);
            this.gvstockdetails.TabIndex = 152;
            this.gvstockdetails.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvstockdetails_RowPostPaint);
            this.gvstockdetails.KeyDown += new System.Windows.Forms.KeyEventHandler(this.gvstockdetails_KeyDown);
            this.gvstockdetails.SelectionChanged += new System.EventHandler(this.gvstockdetails_SelectionChanged);
            this.gvstockdetails.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // lbltotal
            // 
            this.lbltotal.AutoSize = true;
            this.lbltotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotal.ForeColor = System.Drawing.Color.Red;
            this.lbltotal.Location = new System.Drawing.Point(1091, 26);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(15, 15);
            this.lbltotal.TabIndex = 154;
            this.lbltotal.Text = "0";
            this.lbltotal.Visible = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(993, 26);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 15);
            this.label5.TabIndex = 153;
            this.label5.Text = "Total Qty:";
            this.label5.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(434, 22);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 13);
            this.label1.TabIndex = 261;
            this.label1.Text = "ADD ROW:";
            // 
            // txtinputrow
            // 
            this.txtinputrow.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtinputrow.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtinputrow.Location = new System.Drawing.Point(522, 20);
            this.txtinputrow.Name = "txtinputrow";
            this.txtinputrow.Size = new System.Drawing.Size(84, 20);
            this.txtinputrow.TabIndex = 260;
            this.txtinputrow.TextChanged += new System.EventHandler(this.txtinputrow_TextChanged);
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.tlblSelectedCellsTotal);
            this.panel1.Controls.Add(this.tlblPriceTotal);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1229, 502);
            this.panel1.TabIndex = 262;
            // 
            // tlblSelectedCellsTotal
            // 
            this.tlblSelectedCellsTotal.AutoSize = true;
            this.tlblSelectedCellsTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tlblSelectedCellsTotal.ForeColor = System.Drawing.Color.Red;
            this.tlblSelectedCellsTotal.Location = new System.Drawing.Point(866, 24);
            this.tlblSelectedCellsTotal.Name = "tlblSelectedCellsTotal";
            this.tlblSelectedCellsTotal.Size = new System.Drawing.Size(41, 13);
            this.tlblSelectedCellsTotal.TabIndex = 264;
            this.tlblSelectedCellsTotal.Text = "label1";
            // 
            // tlblPriceTotal
            // 
            this.tlblPriceTotal.AutoSize = true;
            this.tlblPriceTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tlblPriceTotal.ForeColor = System.Drawing.Color.Red;
            this.tlblPriceTotal.Location = new System.Drawing.Point(688, 21);
            this.tlblPriceTotal.Name = "tlblPriceTotal";
            this.tlblPriceTotal.Size = new System.Drawing.Size(41, 13);
            this.tlblPriceTotal.TabIndex = 263;
            this.tlblPriceTotal.Text = "label1";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cutToolStripMenuItem,
            this.copyToolStripMenuItem,
            this.pasteToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(103, 70);
            // 
            // cutToolStripMenuItem
            // 
            this.cutToolStripMenuItem.Name = "cutToolStripMenuItem";
            this.cutToolStripMenuItem.Size = new System.Drawing.Size(102, 22);
            this.cutToolStripMenuItem.Text = "Cut";
            // 
            // copyToolStripMenuItem
            // 
            this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            this.copyToolStripMenuItem.Size = new System.Drawing.Size(102, 22);
            this.copyToolStripMenuItem.Text = "Copy";
            // 
            // pasteToolStripMenuItem
            // 
            this.pasteToolStripMenuItem.Name = "pasteToolStripMenuItem";
            this.pasteToolStripMenuItem.Size = new System.Drawing.Size(102, 22);
            this.pasteToolStripMenuItem.Text = "Paste";
            // 
            // trimsolduploadstock
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1229, 502);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtinputrow);
            this.Controls.Add(this.lbltotal);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.gvstockdetails);
            this.Controls.Add(this.btnexporttostock);
            this.Controls.Add(this.panel1);
            this.Name = "trimsolduploadstock";
            this.Text = "Trims Old Upload Stock";
            this.Load += new System.EventHandler(this.trimsolduploadstock_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gvstockdetails)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button btnexporttostock;
        private System.Windows.Forms.DataGridView gvstockdetails;
        private System.Windows.Forms.Label lbltotal;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtinputrow;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem cutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem copyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pasteToolStripMenuItem;
        private System.Windows.Forms.Label tlblSelectedCellsTotal;
        private System.Windows.Forms.Label tlblPriceTotal;

    }
}