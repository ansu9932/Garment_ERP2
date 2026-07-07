namespace garment_erp2.ACCOUNT
{
    partial class INVOICEAMENDOPTION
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.txtinvoiceno = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.GVINOUT = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpdate = new System.Windows.Forms.DateTimePicker();
            this.txtdiscountname = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtdiscountvalue = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtgrossamt = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtnetamt = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtamtinword = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.TXTREMARK = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtdiscount = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.lblcurrency = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.GVINOUT)).BeginInit();
            this.SuspendLayout();
            // 
            // txtinvoiceno
            // 
            this.txtinvoiceno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtinvoiceno.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtinvoiceno.Location = new System.Drawing.Point(15, 28);
            this.txtinvoiceno.Name = "txtinvoiceno";
            this.txtinvoiceno.Size = new System.Drawing.Size(131, 24);
            this.txtinvoiceno.TabIndex = 102;
            this.txtinvoiceno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtinvoiceno_KeyDown);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkBlue;
            this.label2.Location = new System.Drawing.Point(12, 12);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 13);
            this.label2.TabIndex = 103;
            this.label2.Text = "INVOICE NO ";
            // 
            // GVINOUT
            // 
            this.GVINOUT.AllowUserToAddRows = false;
            this.GVINOUT.AllowUserToDeleteRows = false;
            this.GVINOUT.AllowUserToOrderColumns = true;
            this.GVINOUT.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.GVINOUT.DefaultCellStyle = dataGridViewCellStyle3;
            this.GVINOUT.Location = new System.Drawing.Point(12, 57);
            this.GVINOUT.Name = "GVINOUT";
            this.GVINOUT.ReadOnly = true;
            this.GVINOUT.Size = new System.Drawing.Size(694, 522);
            this.GVINOUT.TabIndex = 105;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkBlue;
            this.label1.Location = new System.Drawing.Point(747, 57);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 13);
            this.label1.TabIndex = 107;
            this.label1.Text = "INVOICE DATE :";
            // 
            // dtpdate
            // 
            this.dtpdate.Location = new System.Drawing.Point(885, 57);
            this.dtpdate.Name = "dtpdate";
            this.dtpdate.Size = new System.Drawing.Size(200, 20);
            this.dtpdate.TabIndex = 108;
            // 
            // txtdiscountname
            // 
            this.txtdiscountname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtdiscountname.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdiscountname.Location = new System.Drawing.Point(885, 135);
            this.txtdiscountname.Name = "txtdiscountname";
            this.txtdiscountname.Size = new System.Drawing.Size(200, 24);
            this.txtdiscountname.TabIndex = 109;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkBlue;
            this.label3.Location = new System.Drawing.Point(747, 135);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(114, 13);
            this.label3.TabIndex = 110;
            this.label3.Text = "DISCOUNT NAME:";
            // 
            // txtdiscountvalue
            // 
            this.txtdiscountvalue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtdiscountvalue.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdiscountvalue.Location = new System.Drawing.Point(885, 174);
            this.txtdiscountvalue.Name = "txtdiscountvalue";
            this.txtdiscountvalue.Size = new System.Drawing.Size(200, 24);
            this.txtdiscountvalue.TabIndex = 111;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DarkBlue;
            this.label4.Location = new System.Drawing.Point(747, 174);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(123, 13);
            this.label4.TabIndex = 112;
            this.label4.Text = "DISCOUNT VALUE :";
            // 
            // txtgrossamt
            // 
            this.txtgrossamt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtgrossamt.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtgrossamt.Location = new System.Drawing.Point(885, 221);
            this.txtgrossamt.Name = "txtgrossamt";
            this.txtgrossamt.Size = new System.Drawing.Size(200, 24);
            this.txtgrossamt.TabIndex = 113;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.DarkBlue;
            this.label5.Location = new System.Drawing.Point(747, 221);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(84, 13);
            this.label5.TabIndex = 114;
            this.label5.Text = "GROSS AMT:";
            // 
            // txtnetamt
            // 
            this.txtnetamt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtnetamt.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtnetamt.Location = new System.Drawing.Point(885, 267);
            this.txtnetamt.Name = "txtnetamt";
            this.txtnetamt.Size = new System.Drawing.Size(200, 24);
            this.txtnetamt.TabIndex = 115;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.DarkBlue;
            this.label6.Location = new System.Drawing.Point(747, 267);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(93, 13);
            this.label6.TabIndex = 116;
            this.label6.Text = "NET AMOUNT:";
            // 
            // txtamtinword
            // 
            this.txtamtinword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtamtinword.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtamtinword.Location = new System.Drawing.Point(751, 345);
            this.txtamtinword.Name = "txtamtinword";
            this.txtamtinword.Size = new System.Drawing.Size(515, 24);
            this.txtamtinword.TabIndex = 117;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.DarkBlue;
            this.label7.Location = new System.Drawing.Point(748, 319);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(93, 13);
            this.label7.TabIndex = 118;
            this.label7.Text = "AMT IN WORD";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(750, 521);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(177, 58);
            this.button1.TabIndex = 119;
            this.button1.Text = "&UPDATE";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(529, 12);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(177, 39);
            this.button2.TabIndex = 120;
            this.button2.Text = "&REVISED INVOICE ";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Visible = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // TXTREMARK
            // 
            this.TXTREMARK.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTREMARK.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTREMARK.Location = new System.Drawing.Point(750, 412);
            this.TXTREMARK.Multiline = true;
            this.TXTREMARK.Name = "TXTREMARK";
            this.TXTREMARK.Size = new System.Drawing.Size(515, 72);
            this.TXTREMARK.TabIndex = 121;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.DarkBlue;
            this.label8.Location = new System.Drawing.Point(747, 396);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(63, 13);
            this.label8.TabIndex = 122;
            this.label8.Text = "REMAR ::";
            // 
            // txtdiscount
            // 
            this.txtdiscount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtdiscount.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtdiscount.Location = new System.Drawing.Point(885, 91);
            this.txtdiscount.Name = "txtdiscount";
            this.txtdiscount.Size = new System.Drawing.Size(200, 24);
            this.txtdiscount.TabIndex = 123;
            this.txtdiscount.TextChanged += new System.EventHandler(this.txtdiscount_TextChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.DarkBlue;
            this.label9.Location = new System.Drawing.Point(748, 91);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(83, 13);
            this.label9.TabIndex = 124;
            this.label9.Text = "DISCOUNT ::";
            // 
            // lblcurrency
            // 
            this.lblcurrency.AutoSize = true;
            this.lblcurrency.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcurrency.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblcurrency.Location = new System.Drawing.Point(1091, 221);
            this.lblcurrency.Name = "lblcurrency";
            this.lblcurrency.Size = new System.Drawing.Size(14, 13);
            this.lblcurrency.TabIndex = 125;
            this.lblcurrency.Text = "0";
            // 
            // INVOICEAMENDOPTION
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.ClientSize = new System.Drawing.Size(1277, 628);
            this.Controls.Add(this.lblcurrency);
            this.Controls.Add(this.txtdiscount);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.TXTREMARK);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.txtamtinword);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.txtnetamt);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtgrossamt);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtdiscountvalue);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtdiscountname);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dtpdate);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.GVINOUT);
            this.Controls.Add(this.txtinvoiceno);
            this.Controls.Add(this.label2);
            this.Name = "INVOICEAMENDOPTION";
            this.Text = "INVOICE AMEND OPTION ::";
            this.Load += new System.EventHandler(this.INVOICEAMENDOPTION_Load);
            ((System.ComponentModel.ISupportInitialize)(this.GVINOUT)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtinvoiceno;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView GVINOUT;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpdate;
        private System.Windows.Forms.TextBox txtdiscountname;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtdiscountvalue;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtgrossamt;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtnetamt;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtamtinword;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox TXTREMARK;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtdiscount;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblcurrency;
    }
}