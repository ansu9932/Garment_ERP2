namespace garment_erp2.IMPORT_DEPT
{
    partial class CDRACCOUNTCREADIT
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
            this.txtcreaditamt = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.ddlBillofentryCtgname = new System.Windows.Forms.ComboBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtcurrentbalanceamt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtbalamt = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txttallyno = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtcheckquno = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.gvCDRAccountDetails = new System.Windows.Forms.DataGridView();
            this.label7 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gvCDRAccountDetails)).BeginInit();
            this.SuspendLayout();
            // 
            // txtcreaditamt
            // 
            this.txtcreaditamt.BackColor = System.Drawing.Color.White;
            this.txtcreaditamt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcreaditamt.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcreaditamt.Location = new System.Drawing.Point(220, 90);
            this.txtcreaditamt.Name = "txtcreaditamt";
            this.txtcreaditamt.Size = new System.Drawing.Size(353, 24);
            this.txtcreaditamt.TabIndex = 412;
            this.txtcreaditamt.TextChanged += new System.EventHandler(this.txtcreaditamt_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.DarkBlue;
            this.label6.Location = new System.Drawing.Point(23, 90);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(115, 18);
            this.label6.TabIndex = 411;
            this.label6.Text = "CREADIT AMT :";
            // 
            // ddlBillofentryCtgname
            // 
            this.ddlBillofentryCtgname.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlBillofentryCtgname.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlBillofentryCtgname.FormattingEnabled = true;
            this.ddlBillofentryCtgname.Items.AddRange(new object[] {
            "FCL",
            "LCL"});
            this.ddlBillofentryCtgname.Location = new System.Drawing.Point(220, 53);
            this.ddlBillofentryCtgname.Name = "ddlBillofentryCtgname";
            this.ddlBillofentryCtgname.Size = new System.Drawing.Size(353, 26);
            this.ddlBillofentryCtgname.TabIndex = 410;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(220, 201);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(932, 56);
            this.btnSave.TabIndex = 407;
            this.btnSave.Text = "&Save ";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkBlue;
            this.label3.Location = new System.Drawing.Point(21, 53);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(154, 18);
            this.label3.TabIndex = 406;
            this.label3.Text = "CATEGORY NAME  : ";
            // 
            // txtcurrentbalanceamt
            // 
            this.txtcurrentbalanceamt.BackColor = System.Drawing.Color.White;
            this.txtcurrentbalanceamt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcurrentbalanceamt.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcurrentbalanceamt.Location = new System.Drawing.Point(220, 133);
            this.txtcurrentbalanceamt.Name = "txtcurrentbalanceamt";
            this.txtcurrentbalanceamt.ReadOnly = true;
            this.txtcurrentbalanceamt.Size = new System.Drawing.Size(353, 24);
            this.txtcurrentbalanceamt.TabIndex = 414;
            this.txtcurrentbalanceamt.TextChanged += new System.EventHandler(this.txtcurrentbalanceamt_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkBlue;
            this.label1.Location = new System.Drawing.Point(23, 133);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(148, 18);
            this.label1.TabIndex = 413;
            this.label1.Text = "CURRENT BAL AMT";
            // 
            // txtbalamt
            // 
            this.txtbalamt.BackColor = System.Drawing.Color.White;
            this.txtbalamt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtbalamt.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbalamt.Location = new System.Drawing.Point(799, 133);
            this.txtbalamt.Name = "txtbalamt";
            this.txtbalamt.ReadOnly = true;
            this.txtbalamt.Size = new System.Drawing.Size(353, 24);
            this.txtbalamt.TabIndex = 416;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkBlue;
            this.label2.Location = new System.Drawing.Point(602, 133);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(125, 18);
            this.label2.TabIndex = 415;
            this.label2.Text = "TOTAL BAL AMT.";
            // 
            // txttallyno
            // 
            this.txttallyno.BackColor = System.Drawing.Color.White;
            this.txttallyno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txttallyno.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txttallyno.Location = new System.Drawing.Point(799, 46);
            this.txttallyno.Name = "txttallyno";
            this.txttallyno.Size = new System.Drawing.Size(353, 24);
            this.txttallyno.TabIndex = 418;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DarkBlue;
            this.label4.Location = new System.Drawing.Point(602, 46);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(86, 18);
            this.label4.TabIndex = 417;
            this.label4.Text = "TALLY NO :";
            // 
            // txtcheckquno
            // 
            this.txtcheckquno.BackColor = System.Drawing.Color.White;
            this.txtcheckquno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcheckquno.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcheckquno.Location = new System.Drawing.Point(799, 90);
            this.txtcheckquno.Name = "txtcheckquno";
            this.txtcheckquno.Size = new System.Drawing.Size(353, 24);
            this.txtcheckquno.TabIndex = 420;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.DarkBlue;
            this.label5.Location = new System.Drawing.Point(602, 90);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(129, 18);
            this.label5.TabIndex = 419;
            this.label5.Text = "CHECKQUE NO :";
            // 
            // gvCDRAccountDetails
            // 
            this.gvCDRAccountDetails.AllowUserToAddRows = false;
            this.gvCDRAccountDetails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvCDRAccountDetails.DefaultCellStyle = dataGridViewCellStyle1;
            this.gvCDRAccountDetails.Location = new System.Drawing.Point(23, 291);
            this.gvCDRAccountDetails.Name = "gvCDRAccountDetails";
            this.gvCDRAccountDetails.ReadOnly = true;
            this.gvCDRAccountDetails.Size = new System.Drawing.Size(1129, 243);
            this.gvCDRAccountDetails.TabIndex = 421;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.DarkBlue;
            this.label7.Location = new System.Drawing.Point(23, 9);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(305, 29);
            this.label7.TabIndex = 422;
            this.label7.Text = "CREADIT CDR ACCOUNT ";
            // 
            // CDRACCOUNTCREADIT
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MintCream;
            this.ClientSize = new System.Drawing.Size(1164, 568);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.gvCDRAccountDetails);
            this.Controls.Add(this.txtcheckquno);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txttallyno);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtbalamt);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtcurrentbalanceamt);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtcreaditamt);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.ddlBillofentryCtgname);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.label3);
            this.Name = "CDRACCOUNTCREADIT";
            this.Text = "CDRACCOUNTCREADIT";
            this.Load += new System.EventHandler(this.CDRACCOUNTCREADIT_Load);
            ((System.ComponentModel.ISupportInitialize)(this.gvCDRAccountDetails)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtcreaditamt;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox ddlBillofentryCtgname;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtcurrentbalanceamt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtbalamt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txttallyno;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtcheckquno;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView gvCDRAccountDetails;
        private System.Windows.Forms.Label label7;
    }
}