namespace garment_erp2.TRIMS
{
    partial class RESERVEDSTOCKISSUED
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.gvissuedfromstock = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.txtreserveid = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvissuedfromstock)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.gvissuedfromstock);
            this.groupBox1.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(18, 51);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1257, 573);
            this.groupBox1.TabIndex = 151;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "RESERVED TRIMS ISSUED DETAILS";
            // 
            // gvissuedfromstock
            // 
            this.gvissuedfromstock.AllowUserToAddRows = false;
            this.gvissuedfromstock.AllowUserToOrderColumns = true;
            this.gvissuedfromstock.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvissuedfromstock.Location = new System.Drawing.Point(6, 22);
            this.gvissuedfromstock.Name = "gvissuedfromstock";
            this.gvissuedfromstock.Size = new System.Drawing.Size(1245, 545);
            this.gvissuedfromstock.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkBlue;
            this.label1.Location = new System.Drawing.Point(21, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 13);
            this.label1.TabIndex = 153;
            this.label1.Text = "RESERVE ID:";
            // 
            // txtreserveid
            // 
            this.txtreserveid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtreserveid.Location = new System.Drawing.Point(135, 10);
            this.txtreserveid.Name = "txtreserveid";
            this.txtreserveid.Size = new System.Drawing.Size(192, 20);
            this.txtreserveid.TabIndex = 152;
            this.txtreserveid.TextChanged += new System.EventHandler(this.txtreserveid_TextChanged);
            this.txtreserveid.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtreserveid_KeyDown);
            // 
            // RESERVEDSTOCKISSUED
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MistyRose;
            this.ClientSize = new System.Drawing.Size(1287, 636);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtreserveid);
            this.Controls.Add(this.groupBox1);
            this.Name = "RESERVEDSTOCKISSUED";
            this.Text = "RESERVEDSTOCKISSUED";
            this.Load += new System.EventHandler(this.RESERVEDSTOCKISSUED_Load);
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvissuedfromstock)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView gvissuedfromstock;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtreserveid;
    }
}