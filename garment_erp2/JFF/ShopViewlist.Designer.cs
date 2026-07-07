namespace garment_erp2.JFF
{
    partial class ShopViewlist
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
            this.pnlview = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.TXTBRANDNAME = new System.Windows.Forms.TextBox();
            this.GVSHOP = new System.Windows.Forms.DataGridView();
            this.btnClosed = new System.Windows.Forms.Button();
            this.GVSHOPITEMList = new System.Windows.Forms.DataGridView();
            this.btnPrint = new System.Windows.Forms.Button();
            this.LBLPONO = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.pnlview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVSHOP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.GVSHOPITEMList)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.panel1.BackgroundImage = global::garment_erp2.Properties.Resources.whatupp;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.pnlview);
            this.panel1.Controls.Add(this.GVSHOPITEMList);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1286, 632);
            this.panel1.TabIndex = 1;
            // 
            // pnlview
            // 
            this.pnlview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.pnlview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlview.Controls.Add(this.LBLPONO);
            this.pnlview.Controls.Add(this.btnPrint);
            this.pnlview.Controls.Add(this.label3);
            this.pnlview.Controls.Add(this.TXTBRANDNAME);
            this.pnlview.Controls.Add(this.GVSHOP);
            this.pnlview.Controls.Add(this.btnClosed);
            this.pnlview.Location = new System.Drawing.Point(75, 102);
            this.pnlview.Name = "pnlview";
            this.pnlview.Size = new System.Drawing.Size(1165, 472);
            this.pnlview.TabIndex = 420;
            this.pnlview.Visible = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkBlue;
            this.label3.Location = new System.Drawing.Point(44, 25);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 15);
            this.label3.TabIndex = 149;
            this.label3.Text = "BRAND NAME :";
            // 
            // TXTBRANDNAME
            // 
            this.TXTBRANDNAME.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTBRANDNAME.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTBRANDNAME.Location = new System.Drawing.Point(165, 19);
            this.TXTBRANDNAME.Name = "TXTBRANDNAME";
            this.TXTBRANDNAME.Size = new System.Drawing.Size(512, 24);
            this.TXTBRANDNAME.TabIndex = 148;
            // 
            // GVSHOP
            // 
            this.GVSHOP.AllowUserToAddRows = false;
            this.GVSHOP.AllowUserToDeleteRows = false;
            this.GVSHOP.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVSHOP.Location = new System.Drawing.Point(38, 55);
            this.GVSHOP.Name = "GVSHOP";
            this.GVSHOP.ReadOnly = true;
            this.GVSHOP.Size = new System.Drawing.Size(1109, 376);
            this.GVSHOP.TabIndex = 9;
            // 
            // btnClosed
            // 
            this.btnClosed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnClosed.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnClosed.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClosed.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClosed.ForeColor = System.Drawing.Color.Black;
            this.btnClosed.Location = new System.Drawing.Point(1043, 19);
            this.btnClosed.Name = "btnClosed";
            this.btnClosed.Size = new System.Drawing.Size(104, 30);
            this.btnClosed.TabIndex = 8;
            this.btnClosed.Text = "&CLOSED";
            this.btnClosed.UseVisualStyleBackColor = false;
            this.btnClosed.Click += new System.EventHandler(this.btnClosed_Click);
            // 
            // GVSHOPITEMList
            // 
            this.GVSHOPITEMList.AllowUserToAddRows = false;
            this.GVSHOPITEMList.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GVSHOPITEMList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.GVSHOPITEMList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.GVSHOPITEMList.DefaultCellStyle = dataGridViewCellStyle2;
            this.GVSHOPITEMList.Location = new System.Drawing.Point(32, 55);
            this.GVSHOPITEMList.Name = "GVSHOPITEMList";
            this.GVSHOPITEMList.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GVSHOPITEMList.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.GVSHOPITEMList.Size = new System.Drawing.Size(1241, 546);
            this.GVSHOPITEMList.TabIndex = 7;
            this.GVSHOPITEMList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GVSHOPITEMList_CellClick);
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnPrint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPrint.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.ForeColor = System.Drawing.Color.Black;
            this.btnPrint.Location = new System.Drawing.Point(715, 16);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(104, 30);
            this.btnPrint.TabIndex = 150;
            this.btnPrint.Text = "&PRINT";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // LBLPONO
            // 
            this.LBLPONO.AutoSize = true;
            this.LBLPONO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LBLPONO.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLPONO.ForeColor = System.Drawing.Color.DarkBlue;
            this.LBLPONO.Location = new System.Drawing.Point(900, 16);
            this.LBLPONO.Name = "LBLPONO";
            this.LBLPONO.Size = new System.Drawing.Size(13, 15);
            this.LBLPONO.TabIndex = 151;
            this.LBLPONO.Text = "-";
            this.LBLPONO.Visible = false;
            // 
            // ShopViewlist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1286, 632);
            this.Controls.Add(this.panel1);
            this.Name = "ShopViewlist";
            this.Text = "ShopViewlist";
            this.Load += new System.EventHandler(this.ShopViewlist_Load);
            this.panel1.ResumeLayout(false);
            this.pnlview.ResumeLayout(false);
            this.pnlview.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVSHOP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.GVSHOPITEMList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView GVSHOPITEMList;
        private System.Windows.Forms.Panel pnlview;
        private System.Windows.Forms.Button btnClosed;
        private System.Windows.Forms.DataGridView GVSHOP;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox TXTBRANDNAME;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Label LBLPONO;
    }
}