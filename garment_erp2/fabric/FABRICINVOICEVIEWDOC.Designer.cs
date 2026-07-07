namespace garment_erp2.fabric
{
    partial class FABRICINVOICEVIEWDOC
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
            this.gvInvList = new System.Windows.Forms.DataGridView();
            this.ddlInvNo = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.Select = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.trbZoomFactor = new System.Windows.Forms.TrackBar();
            ((System.ComponentModel.ISupportInitialize)(this.gvInvList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trbZoomFactor)).BeginInit();
            this.SuspendLayout();
            // 
            // gvInvList
            // 
            this.gvInvList.AllowUserToAddRows = false;
            this.gvInvList.AllowUserToOrderColumns = true;
            this.gvInvList.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.gvInvList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvInvList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Select});
            this.gvInvList.Location = new System.Drawing.Point(22, 39);
            this.gvInvList.Name = "gvInvList";
            this.gvInvList.Size = new System.Drawing.Size(630, 388);
            this.gvInvList.TabIndex = 151;
            this.gvInvList.CurrentCellDirtyStateChanged += new System.EventHandler(this.gvInvList_CurrentCellDirtyStateChanged);
            this.gvInvList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvInvList_CellContentClick);
            // 
            // ddlInvNo
            // 
            this.ddlInvNo.FormattingEnabled = true;
            this.ddlInvNo.Location = new System.Drawing.Point(107, 12);
            this.ddlInvNo.Name = "ddlInvNo";
            this.ddlInvNo.Size = new System.Drawing.Size(190, 21);
            this.ddlInvNo.TabIndex = 148;
            this.ddlInvNo.SelectedIndexChanged += new System.EventHandler(this.ddlInvNo_SelectedIndexChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(19, 12);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(82, 15);
            this.label12.TabIndex = 149;
            this.label12.Text = "Invoice No.:";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBox1.Location = new System.Drawing.Point(670, 39);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(441, 504);
            this.pictureBox1.TabIndex = 150;
            this.pictureBox1.TabStop = false;
          
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.HeaderText = "Select";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            // 
            // Select
            // 
            this.Select.HeaderText = "Select";
            this.Select.Name = "Select";
            // 
            // trbZoomFactor
            // 
            this.trbZoomFactor.LargeChange = 1;
            this.trbZoomFactor.Location = new System.Drawing.Point(553, 444);
            this.trbZoomFactor.Maximum = 6;
            this.trbZoomFactor.Minimum = 2;
            this.trbZoomFactor.Name = "trbZoomFactor";
            this.trbZoomFactor.Size = new System.Drawing.Size(99, 45);
            this.trbZoomFactor.TabIndex = 152;
            this.trbZoomFactor.Value = 3;
           
            // 
            // FABRICINVOICEVIEWDOC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1214, 555);
            this.Controls.Add(this.trbZoomFactor);
            this.Controls.Add(this.gvInvList);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.ddlInvNo);
            this.Controls.Add(this.label12);
            this.Name = "FABRICINVOICEVIEWDOC";
            this.Text = "FABRICINVOICEVIEWDOC";
            this.Load += new System.EventHandler(this.FABRICINVOICEVIEWDOC_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gvInvList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trbZoomFactor)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView gvInvList;
        private System.Windows.Forms.DataGridViewCheckBoxColumn Select;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ComboBox ddlInvNo;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.TrackBar trbZoomFactor;
    }
}