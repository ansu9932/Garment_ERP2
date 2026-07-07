namespace garment_erp2.EMT_DEPT
{
    partial class rollbackmdanumberqty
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
            this.txtmdanumber = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.GVSIZEWISESUMMARY = new System.Windows.Forms.DataGridView();
            this.btnrollback = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.GVSIZEWISESUMMARY)).BeginInit();
            this.SuspendLayout();
            // 
            // txtmdanumber
            // 
            this.txtmdanumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtmdanumber.ForeColor = System.Drawing.Color.Blue;
            this.txtmdanumber.Location = new System.Drawing.Point(21, 27);
            this.txtmdanumber.Name = "txtmdanumber";
            this.txtmdanumber.Size = new System.Drawing.Size(241, 20);
            this.txtmdanumber.TabIndex = 383;
            this.txtmdanumber.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtmdanumber_KeyDown);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(18, 9);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(101, 15);
            this.label8.TabIndex = 382;
            this.label8.Text = "MDA NUMBER";
            // 
            // GVSIZEWISESUMMARY
            // 
            this.GVSIZEWISESUMMARY.AllowUserToAddRows = false;
            this.GVSIZEWISESUMMARY.AllowUserToOrderColumns = true;
            this.GVSIZEWISESUMMARY.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVSIZEWISESUMMARY.Location = new System.Drawing.Point(21, 53);
            this.GVSIZEWISESUMMARY.Name = "GVSIZEWISESUMMARY";
            this.GVSIZEWISESUMMARY.ReadOnly = true;
            this.GVSIZEWISESUMMARY.Size = new System.Drawing.Size(1050, 560);
            this.GVSIZEWISESUMMARY.TabIndex = 414;
            // 
            // btnrollback
            // 
            this.btnrollback.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnrollback.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnrollback.Location = new System.Drawing.Point(383, 21);
            this.btnrollback.Name = "btnrollback";
            this.btnrollback.Size = new System.Drawing.Size(84, 26);
            this.btnrollback.TabIndex = 415;
            this.btnrollback.Text = "&SUBMIT";
            this.btnrollback.UseVisualStyleBackColor = false;
            this.btnrollback.Click += new System.EventHandler(this.btnrollback_Click);
            // 
            // rollbackmdanumberqty
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1099, 625);
            this.Controls.Add(this.btnrollback);
            this.Controls.Add(this.GVSIZEWISESUMMARY);
            this.Controls.Add(this.txtmdanumber);
            this.Controls.Add(this.label8);
            this.Name = "rollbackmdanumberqty";
            this.Text = "ROLL BACK QTY";
            this.Load += new System.EventHandler(this.rollbackmdanumberqty_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GVSIZEWISESUMMARY)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtmdanumber;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView GVSIZEWISESUMMARY;
        private System.Windows.Forms.Button btnrollback;
    }
}