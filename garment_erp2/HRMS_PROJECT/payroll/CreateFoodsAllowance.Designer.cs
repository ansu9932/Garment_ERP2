namespace garment_erp2.HRMS_PROJECT.payroll
{
    partial class CreateFoodsAllowance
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.LBLFOODALLOWANCE_cash = new System.Windows.Forms.Label();
            this.lblcashtype = new System.Windows.Forms.Label();
            this.btnClosedFd = new System.Windows.Forms.Button();
            this.GvEmpList = new System.Windows.Forms.DataGridView();
            this.lblmonthandyear = new System.Windows.Forms.Label();
            this.lblbanktransfer = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GvEmpList)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.lblbanktransfer);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.LBLFOODALLOWANCE_cash);
            this.panel1.Controls.Add(this.lblcashtype);
            this.panel1.Controls.Add(this.btnClosedFd);
            this.panel1.Controls.Add(this.GvEmpList);
            this.panel1.Controls.Add(this.lblmonthandyear);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1362, 648);
            this.panel1.TabIndex = 1;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // LBLFOODALLOWANCE_cash
            // 
            this.LBLFOODALLOWANCE_cash.AutoSize = true;
            this.LBLFOODALLOWANCE_cash.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LBLFOODALLOWANCE_cash.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLFOODALLOWANCE_cash.Location = new System.Drawing.Point(348, 594);
            this.LBLFOODALLOWANCE_cash.Name = "LBLFOODALLOWANCE_cash";
            this.LBLFOODALLOWANCE_cash.Size = new System.Drawing.Size(17, 17);
            this.LBLFOODALLOWANCE_cash.TabIndex = 492;
            this.LBLFOODALLOWANCE_cash.Text = "0";
            // 
            // lblcashtype
            // 
            this.lblcashtype.AutoSize = true;
            this.lblcashtype.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblcashtype.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcashtype.Location = new System.Drawing.Point(11, 590);
            this.lblcashtype.Name = "lblcashtype";
            this.lblcashtype.Size = new System.Drawing.Size(177, 17);
            this.lblcashtype.TabIndex = 491;
            this.lblcashtype.Text = "FOOD ALLOWANCE (cash)";
            // 
            // btnClosedFd
            // 
            this.btnClosedFd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnClosedFd.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnClosedFd.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClosedFd.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClosedFd.ForeColor = System.Drawing.Color.Black;
            this.btnClosedFd.Location = new System.Drawing.Point(841, 594);
            this.btnClosedFd.Name = "btnClosedFd";
            this.btnClosedFd.Size = new System.Drawing.Size(402, 36);
            this.btnClosedFd.TabIndex = 489;
            this.btnClosedFd.Text = "&Closed Foods Allowance";
            this.btnClosedFd.UseVisualStyleBackColor = false;
            this.btnClosedFd.Click += new System.EventHandler(this.btnClosedFd_Click);
            // 
            // GvEmpList
            // 
            this.GvEmpList.AllowUserToAddRows = false;
            this.GvEmpList.AllowUserToDeleteRows = false;
            this.GvEmpList.BackgroundColor = System.Drawing.SystemColors.ActiveBorder;
            this.GvEmpList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.GvEmpList.DefaultCellStyle = dataGridViewCellStyle1;
            this.GvEmpList.Location = new System.Drawing.Point(11, 47);
            this.GvEmpList.Name = "GvEmpList";
            this.GvEmpList.Size = new System.Drawing.Size(1338, 534);
            this.GvEmpList.TabIndex = 490;
            this.GvEmpList.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GvEmpList_RowPostPaint);
            // 
            // lblmonthandyear
            // 
            this.lblmonthandyear.AutoSize = true;
            this.lblmonthandyear.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblmonthandyear.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblmonthandyear.Location = new System.Drawing.Point(11, 17);
            this.lblmonthandyear.Name = "lblmonthandyear";
            this.lblmonthandyear.Size = new System.Drawing.Size(287, 17);
            this.lblmonthandyear.TabIndex = 413;
            this.lblmonthandyear.Text = "EXTERNAL ALLOWANCE  FOR THE MONTH";
            // 
            // lblbanktransfer
            // 
            this.lblbanktransfer.AutoSize = true;
            this.lblbanktransfer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblbanktransfer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblbanktransfer.Location = new System.Drawing.Point(348, 621);
            this.lblbanktransfer.Name = "lblbanktransfer";
            this.lblbanktransfer.Size = new System.Drawing.Size(17, 17);
            this.lblbanktransfer.TabIndex = 494;
            this.lblbanktransfer.Text = "0";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(11, 621);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(227, 17);
            this.label2.TabIndex = 493;
            this.label2.Text = "FOOD ALLOWANCE(bank transfer)";
            // 
            // CreateFoodsAllowance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1362, 648);
            this.Controls.Add(this.panel1);
            this.Name = "CreateFoodsAllowance";
            this.Text = "CreateFoodsAllowance";
            this.Load += new System.EventHandler(this.CreateFoodsAllowance_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GvEmpList)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnClosedFd;
        private System.Windows.Forms.DataGridView GvEmpList;
        private System.Windows.Forms.Label lblmonthandyear;
        private System.Windows.Forms.Label lblcashtype;
        private System.Windows.Forms.Label LBLFOODALLOWANCE_cash;
        private System.Windows.Forms.Label lblbanktransfer;
        private System.Windows.Forms.Label label2;
    }
}