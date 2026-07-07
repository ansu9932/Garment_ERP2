namespace garment_erp2.PackingDept
{
    partial class BuyerBarcodeAllocation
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.GVBarcodeList = new System.Windows.Forms.DataGridView();
            this.btnGenerateDONO = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtpono = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtinvoiceno = new System.Windows.Forms.TextBox();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.GVBarcodeList)).BeginInit();
            this.SuspendLayout();
            // 
            // GVBarcodeList
            // 
            this.GVBarcodeList.AllowUserToAddRows = false;
            this.GVBarcodeList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Times New Roman", 9.25F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.GVBarcodeList.DefaultCellStyle = dataGridViewCellStyle2;
            this.GVBarcodeList.Location = new System.Drawing.Point(22, 80);
            this.GVBarcodeList.Name = "GVBarcodeList";
            this.GVBarcodeList.RowTemplate.Height = 50;
            this.GVBarcodeList.Size = new System.Drawing.Size(1333, 583);
            this.GVBarcodeList.TabIndex = 391;
            this.GVBarcodeList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GvShipmentItemList_CellContentClick);
            this.GVBarcodeList.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GVBarcodeList_RowPostPaint);
            this.GVBarcodeList.KeyDown += new System.Windows.Forms.KeyEventHandler(this.GVBarcodeList_KeyDown);
            // 
            // btnGenerateDONO
            // 
            this.btnGenerateDONO.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnGenerateDONO.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnGenerateDONO.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerateDONO.ForeColor = System.Drawing.Color.Black;
            this.btnGenerateDONO.Location = new System.Drawing.Point(1046, 23);
            this.btnGenerateDONO.Name = "btnGenerateDONO";
            this.btnGenerateDONO.Size = new System.Drawing.Size(309, 51);
            this.btnGenerateDONO.TabIndex = 401;
            this.btnGenerateDONO.Text = "Update Barcode";
            this.btnGenerateDONO.UseVisualStyleBackColor = false;
            this.btnGenerateDONO.Click += new System.EventHandler(this.btnGenerateDONO_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(292, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(117, 19);
            this.label1.TabIndex = 393;
            this.label1.Text = "INVOICE NO ::";
            // 
            // txtpono
            // 
            this.txtpono.AcceptsTab = true;
            this.txtpono.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpono.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtpono.Location = new System.Drawing.Point(22, 48);
            this.txtpono.Name = "txtpono";
            this.txtpono.Size = new System.Drawing.Size(177, 26);
            this.txtpono.TabIndex = 392;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(22, 23);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 19);
            this.label2.TabIndex = 389;
            this.label2.Text = "PO NO ::";
            // 
            // txtinvoiceno
            // 
            this.txtinvoiceno.AcceptsTab = true;
            this.txtinvoiceno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtinvoiceno.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtinvoiceno.Location = new System.Drawing.Point(292, 48);
            this.txtinvoiceno.Name = "txtinvoiceno";
            this.txtinvoiceno.Size = new System.Drawing.Size(177, 26);
            this.txtinvoiceno.TabIndex = 388;
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnNext.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnNext.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNext.ForeColor = System.Drawing.Color.Black;
            this.btnNext.Location = new System.Drawing.Point(1163, 568);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(96, 40);
            this.btnNext.TabIndex = 390;
            this.btnNext.Text = "&NEXT";
            this.btnNext.UseVisualStyleBackColor = false;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.btnSearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSearch.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.Black;
            this.btnSearch.Location = new System.Drawing.Point(488, 23);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(152, 51);
            this.btnSearch.TabIndex = 402;
            this.btnSearch.Text = "&Search ";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.button1_Click);
            // 
            // BuyerBarcodeAllocation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.LightSkyBlue;
            this.ClientSize = new System.Drawing.Size(1367, 670);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.GVBarcodeList);
            this.Controls.Add(this.btnGenerateDONO);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtpono);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtinvoiceno);
            this.Controls.Add(this.btnNext);
            this.Name = "BuyerBarcodeAllocation";
            this.Text = "BuyerBarcodeAllocation";
            this.Load += new System.EventHandler(this.BuyerBarcodeAllocation_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GVBarcodeList)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView GVBarcodeList;
        private System.Windows.Forms.Button btnGenerateDONO;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtpono;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtinvoiceno;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnSearch;
    }
}