namespace garment_erp2.fabricstore
{
    partial class uploadingfile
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
            this.lbltotalqty = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.gvstockdetails = new System.Windows.Forms.DataGridView();
            this.btnexporttostock = new System.Windows.Forms.Button();
            this.btnupload = new System.Windows.Forms.Button();
            this.btnbrowser = new System.Windows.Forms.Button();
            this.txtpath = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.lbltotalrolls = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.cutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.copyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.pasteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.gvstockdetails)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbltotalqty
            // 
            this.lbltotalqty.AutoSize = true;
            this.lbltotalqty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotalqty.ForeColor = System.Drawing.Color.Red;
            this.lbltotalqty.Location = new System.Drawing.Point(315, 86);
            this.lbltotalqty.Name = "lbltotalqty";
            this.lbltotalqty.Size = new System.Drawing.Size(15, 15);
            this.lbltotalqty.TabIndex = 162;
            this.lbltotalqty.Text = "0";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(220, 86);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 15);
            this.label5.TabIndex = 161;
            this.label5.Text = "Total Qty:";
            // 
            // gvstockdetails
            // 
            this.gvstockdetails.AllowUserToOrderColumns = true;
            this.gvstockdetails.BackgroundColor = System.Drawing.Color.SlateGray;
            this.gvstockdetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvstockdetails.Location = new System.Drawing.Point(24, 108);
            this.gvstockdetails.Name = "gvstockdetails";
            this.gvstockdetails.Size = new System.Drawing.Size(949, 246);
            this.gvstockdetails.TabIndex = 160;
            this.gvstockdetails.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvstockdetails_CellValueChanged);
            this.gvstockdetails.CellMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.gvstockdetails_CellMouseClick);
            this.gvstockdetails.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvstockdetails_CellEndEdit);
            this.gvstockdetails.EditingControlShowing += new System.Windows.Forms.DataGridViewEditingControlShowingEventHandler(this.gvstockdetails_EditingControlShowing);
            this.gvstockdetails.KeyDown += new System.Windows.Forms.KeyEventHandler(this.gvstockdetails_KeyDown);
            this.gvstockdetails.DataSourceChanged += new System.EventHandler(this.gvstockdetails_DataSourceChanged);
            this.gvstockdetails.SelectionChanged += new System.EventHandler(this.gvstockdetails_SelectionChanged);
            // 
            // btnexporttostock
            // 
            this.btnexporttostock.BackColor = System.Drawing.Color.White;
            this.btnexporttostock.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnexporttostock.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnexporttostock.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnexporttostock.Location = new System.Drawing.Point(827, 76);
            this.btnexporttostock.Name = "btnexporttostock";
            this.btnexporttostock.Size = new System.Drawing.Size(146, 25);
            this.btnexporttostock.TabIndex = 159;
            this.btnexporttostock.Text = "EXPORT TO STOCK ";
            this.btnexporttostock.UseVisualStyleBackColor = false;
            this.btnexporttostock.Click += new System.EventHandler(this.btnexporttostock_Click);
            // 
            // btnupload
            // 
            this.btnupload.BackColor = System.Drawing.Color.White;
            this.btnupload.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnupload.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnupload.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnupload.Location = new System.Drawing.Point(476, 29);
            this.btnupload.Name = "btnupload";
            this.btnupload.Size = new System.Drawing.Size(72, 26);
            this.btnupload.TabIndex = 158;
            this.btnupload.Text = "Upload";
            this.btnupload.UseVisualStyleBackColor = false;
            this.btnupload.Click += new System.EventHandler(this.btnupload_Click);
            // 
            // btnbrowser
            // 
            this.btnbrowser.BackColor = System.Drawing.Color.White;
            this.btnbrowser.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnbrowser.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnbrowser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnbrowser.Location = new System.Drawing.Point(390, 30);
            this.btnbrowser.Name = "btnbrowser";
            this.btnbrowser.Size = new System.Drawing.Size(70, 25);
            this.btnbrowser.TabIndex = 157;
            this.btnbrowser.Text = "Browse";
            this.btnbrowser.UseVisualStyleBackColor = false;
            this.btnbrowser.Click += new System.EventHandler(this.btnbrowser_Click);
            // 
            // txtpath
            // 
            this.txtpath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpath.Location = new System.Drawing.Point(24, 33);
            this.txtpath.Name = "txtpath";
            this.txtpath.Size = new System.Drawing.Size(360, 20);
            this.txtpath.TabIndex = 156;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(21, 15);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(100, 15);
            this.label19.TabIndex = 155;
            this.label19.Text = "Upload Stock :";
            // 
            // lbltotalrolls
            // 
            this.lbltotalrolls.AutoSize = true;
            this.lbltotalrolls.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotalrolls.ForeColor = System.Drawing.Color.Red;
            this.lbltotalrolls.Location = new System.Drawing.Point(510, 86);
            this.lbltotalrolls.Name = "lbltotalrolls";
            this.lbltotalrolls.Size = new System.Drawing.Size(15, 15);
            this.lbltotalrolls.TabIndex = 164;
            this.lbltotalrolls.Text = "0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(415, 86);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 15);
            this.label2.TabIndex = 163;
            this.label2.Text = "Total Rolls:";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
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
            this.cutToolStripMenuItem.Click += new System.EventHandler(this.cutToolStripMenuItem_Click);
            // 
            // copyToolStripMenuItem
            // 
            this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            this.copyToolStripMenuItem.Size = new System.Drawing.Size(102, 22);
            this.copyToolStripMenuItem.Text = "Copy";
            this.copyToolStripMenuItem.Click += new System.EventHandler(this.copyToolStripMenuItem_Click);
            // 
            // pasteToolStripMenuItem
            // 
            this.pasteToolStripMenuItem.Name = "pasteToolStripMenuItem";
            this.pasteToolStripMenuItem.Size = new System.Drawing.Size(102, 22);
            this.pasteToolStripMenuItem.Text = "Paste";
            this.pasteToolStripMenuItem.Click += new System.EventHandler(this.pasteToolStripMenuItem_Click);
            // 
            // uploadingfile
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(989, 368);
            this.Controls.Add(this.lbltotalrolls);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbltotalqty);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.gvstockdetails);
            this.Controls.Add(this.btnexporttostock);
            this.Controls.Add(this.btnupload);
            this.Controls.Add(this.btnbrowser);
            this.Controls.Add(this.txtpath);
            this.Controls.Add(this.label19);
            this.Name = "uploadingfile";
            this.Text = "PACKING LIST UPLOADING FORM";
            this.Load += new System.EventHandler(this.uploadingfile_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gvstockdetails)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbltotalqty;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView gvstockdetails;
        private System.Windows.Forms.Button btnexporttostock;
        private System.Windows.Forms.Button btnupload;
        private System.Windows.Forms.Button btnbrowser;
        private System.Windows.Forms.TextBox txtpath;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label lbltotalrolls;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem cutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem copyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem pasteToolStripMenuItem;
    }
}