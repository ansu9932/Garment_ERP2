namespace garment_erp2.HRMS_PROJECT.SALARY_INDIA
{
    partial class FoodAllowance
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
            this.btnSublocation = new System.Windows.Forms.Button();
            this.GvEmpList = new System.Windows.Forms.DataGridView();
            this.label7 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this._txtMonth = new System.Windows.Forms.TextBox();
            this._txtAddMonth = new System.Windows.Forms.TextBox();
            this.ddlYear = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GvEmpList)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.ddlYear);
            this.panel1.Controls.Add(this._txtAddMonth);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this._txtMonth);
            this.panel1.Controls.Add(this.btnSublocation);
            this.panel1.Controls.Add(this.GvEmpList);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1303, 626);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btnSublocation
            // 
            this.btnSublocation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSublocation.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSublocation.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSublocation.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSublocation.ForeColor = System.Drawing.Color.Black;
            this.btnSublocation.Location = new System.Drawing.Point(819, 17);
            this.btnSublocation.Name = "btnSublocation";
            this.btnSublocation.Size = new System.Drawing.Size(402, 36);
            this.btnSublocation.TabIndex = 489;
            this.btnSublocation.Text = "&PROCEED FOR FOOD ALLOWANCE";
            this.btnSublocation.UseVisualStyleBackColor = false;
            this.btnSublocation.Click += new System.EventHandler(this.btnSublocation_Click);
            // 
            // GvEmpList
            // 
            this.GvEmpList.AllowUserToAddRows = false;
            this.GvEmpList.AllowUserToDeleteRows = false;
            this.GvEmpList.BackgroundColor = System.Drawing.SystemColors.ActiveBorder;
            this.GvEmpList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GvEmpList.Location = new System.Drawing.Point(11, 59);
            this.GvEmpList.Name = "GvEmpList";
            this.GvEmpList.Size = new System.Drawing.Size(1279, 532);
            this.GvEmpList.TabIndex = 490;
            this.GvEmpList.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GvEmpList_RowPostPaint);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(11, 5);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(252, 17);
            this.label7.TabIndex = 413;
            this.label7.Text = "Food  ALLOWANCE  FOR THE MONTH";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkBlue;
            this.label3.Location = new System.Drawing.Point(231, 29);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(82, 13);
            this.label3.TabIndex = 492;
            this.label3.Text = "Select Month";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // _txtMonth
            // 
            this._txtMonth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtMonth.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtMonth.Location = new System.Drawing.Point(319, 29);
            this._txtMonth.Name = "_txtMonth";
            this._txtMonth.ReadOnly = true;
            this._txtMonth.Size = new System.Drawing.Size(81, 24);
            this._txtMonth.TabIndex = 491;
            // 
            // _txtAddMonth
            // 
            this._txtAddMonth.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtAddMonth.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtAddMonth.Location = new System.Drawing.Point(406, 29);
            this._txtAddMonth.Name = "_txtAddMonth";
            this._txtAddMonth.Size = new System.Drawing.Size(23, 24);
            this._txtAddMonth.TabIndex = 493;
            this._txtAddMonth.Text = "0";
            this._txtAddMonth.TextChanged += new System.EventHandler(this._txtAddMonth_TextChanged);
            // 
            // ddlYear
            // 
            this.ddlYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlYear.FormattingEnabled = true;
            this.ddlYear.Items.AddRange(new object[] {
            "EURO",
            "UGF",
            "INDIA"});
            this.ddlYear.Location = new System.Drawing.Point(548, 32);
            this.ddlYear.Name = "ddlYear";
            this.ddlYear.Size = new System.Drawing.Size(126, 21);
            this.ddlYear.TabIndex = 494;
            this.ddlYear.SelectedIndexChanged += new System.EventHandler(this.ddlfactoryname_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkBlue;
            this.label1.Location = new System.Drawing.Point(460, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 13);
            this.label1.TabIndex = 493;
            this.label1.Text = "Select Year";
            // 
            // FoodAllowance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1303, 626);
            this.Controls.Add(this.panel1);
            this.Name = "FoodAllowance";
            this.Text = "FoodAllowance";
            this.Load += new System.EventHandler(this.FoodAllowance_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GvEmpList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.DataGridView GvEmpList;
        private System.Windows.Forms.Button btnSublocation;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox _txtMonth;
        private System.Windows.Forms.TextBox _txtAddMonth;
        private System.Windows.Forms.ComboBox ddlYear;
        private System.Windows.Forms.Label label1;
    }
}