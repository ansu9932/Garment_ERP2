namespace garment_erp2.EMT_DEPT
{
    partial class EMTBOOKINGLIST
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
            this.GVDC = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.GVDC)).BeginInit();
            this.SuspendLayout();
            // 
            // GVDC
            // 
            this.GVDC.AllowUserToAddRows = false;
            this.GVDC.AllowUserToDeleteRows = false;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GVDC.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.GVDC.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.GVDC.DefaultCellStyle = dataGridViewCellStyle2;
            this.GVDC.Dock = System.Windows.Forms.DockStyle.Fill;
            this.GVDC.Location = new System.Drawing.Point(0, 0);
            this.GVDC.Name = "GVDC";
            this.GVDC.ReadOnly = true;
            this.GVDC.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.GVDC.RowHeadersWidth = 70;
            this.GVDC.Size = new System.Drawing.Size(1075, 572);
            this.GVDC.TabIndex = 288;
            this.GVDC.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GVDC_CellClick);
            this.GVDC.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GVDC_RowPostPaint);
            // 
            // EMTBOOKINGLIST
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1075, 572);
            this.Controls.Add(this.GVDC);
            this.Name = "EMTBOOKINGLIST";
            this.Text = "EMTBOOKINGLIST";
            this.Load += new System.EventHandler(this.EMTBOOKINGLIST_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GVDC)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView GVDC;

    }
}