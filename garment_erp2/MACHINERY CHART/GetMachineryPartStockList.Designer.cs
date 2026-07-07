namespace garment_erp2.MACHINERY_CHART
{
    partial class GetMachineryPartStockList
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.GvStockLst = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.ddlbrandtype_pur = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.ddlbrand_pur = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GvStockLst)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightBlue;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.ddlbrandtype_pur);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.ddlbrand_pur);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.GvStockLst);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1300, 606);
            this.panel1.TabIndex = 0;
            // 
            // GvStockLst
            // 
            this.GvStockLst.AllowUserToAddRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GvStockLst.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.GvStockLst.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Verdana", 8F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.GvStockLst.DefaultCellStyle = dataGridViewCellStyle2;
            this.GvStockLst.Location = new System.Drawing.Point(11, 86);
            this.GvStockLst.Name = "GvStockLst";
            this.GvStockLst.Size = new System.Drawing.Size(1276, 507);
            this.GvStockLst.TabIndex = 1;
            this.GvStockLst.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GvStockLst_RowPostPaint);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(11, 11);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 22);
            this.label2.TabIndex = 323;
            this.label2.Text = "Stock List";
            // 
            // ddlbrandtype_pur
            // 
            this.ddlbrandtype_pur.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ddlbrandtype_pur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlbrandtype_pur.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlbrandtype_pur.FormattingEnabled = true;
            this.ddlbrandtype_pur.Location = new System.Drawing.Point(638, 33);
            this.ddlbrandtype_pur.Name = "ddlbrandtype_pur";
            this.ddlbrandtype_pur.Size = new System.Drawing.Size(341, 28);
            this.ddlbrandtype_pur.TabIndex = 327;
            this.ddlbrandtype_pur.SelectedIndexChanged += new System.EventHandler(this.ddlbrandtype_pur_SelectedIndexChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(638, 8);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(121, 22);
            this.label7.TabIndex = 326;
            this.label7.Text = "BRAND TYPE :";
            // 
            // ddlbrand_pur
            // 
            this.ddlbrand_pur.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.ddlbrand_pur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlbrand_pur.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlbrand_pur.FormattingEnabled = true;
            this.ddlbrand_pur.Location = new System.Drawing.Point(145, 33);
            this.ddlbrand_pur.Name = "ddlbrand_pur";
            this.ddlbrand_pur.Size = new System.Drawing.Size(341, 28);
            this.ddlbrand_pur.TabIndex = 325;
            this.ddlbrand_pur.SelectedIndexChanged += new System.EventHandler(this.ddlbrand_pur_SelectedIndexChanged);
            this.ddlbrand_pur.SelectedValueChanged += new System.EventHandler(this.ddlbrand_pur_SelectedValueChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(145, 8);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(118, 22);
            this.label6.TabIndex = 324;
            this.label6.Text = "BRAND NAME";
            // 
            // GetMachineryPartStockList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1300, 606);
            this.Controls.Add(this.panel1);
            this.Name = "GetMachineryPartStockList";
            this.Text = "Get Machinery Part Stock List";
            this.Load += new System.EventHandler(this.GetMachineryPartStockList_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GvStockLst)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView GvStockLst;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox ddlbrandtype_pur;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox ddlbrand_pur;
        private System.Windows.Forms.Label label6;
    }
}