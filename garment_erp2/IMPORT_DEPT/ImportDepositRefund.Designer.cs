namespace garment_erp2.IMPORT_DEPT
{
    partial class ImportDepositRefund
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.GVLIST = new System.Windows.Forms.DataGridView();
            this.PNLVIEW = new System.Windows.Forms.Panel();
            this.txtcurrentbal = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.lblcreaditmsg = new System.Windows.Forms.Label();
            this.TXTBALANCEAMT = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.TXTDEPOSITEAMT = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.TXTJOBID = new System.Windows.Forms.TextBox();
            this.TXTREFUNDAMT = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.TXTCLAIMNO = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dtprefundsubmissiondate = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVLIST)).BeginInit();
            this.PNLVIEW.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.AliceBlue;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.PNLVIEW);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.GVLIST);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1301, 607);
            this.panel1.TabIndex = 7;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.DarkBlue;
            this.label8.Location = new System.Drawing.Point(20, 12);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(364, 29);
            this.label8.TabIndex = 373;
            this.label8.Text = "SUBMISSTION FOR REFUND\r\n";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button2.Font = new System.Drawing.Font("Calibri", 25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(793, 12);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(564, 55);
            this.button2.TabIndex = 365;
            this.button2.Text = "&BACK TO MAIN MENU";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // GVLIST
            // 
            this.GVLIST.AllowUserToAddRows = false;
            this.GVLIST.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GVLIST.DefaultCellStyle = dataGridViewCellStyle2;
            this.GVLIST.Location = new System.Drawing.Point(25, 87);
            this.GVLIST.Name = "GVLIST";
            this.GVLIST.ReadOnly = true;
            this.GVLIST.Size = new System.Drawing.Size(1332, 492);
            this.GVLIST.TabIndex = 349;
            this.GVLIST.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GVLIST_CellClick);
            // 
            // PNLVIEW
            // 
            this.PNLVIEW.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PNLVIEW.Controls.Add(this.label3);
            this.PNLVIEW.Controls.Add(this.dtprefundsubmissiondate);
            this.PNLVIEW.Controls.Add(this.label2);
            this.PNLVIEW.Controls.Add(this.TXTCLAIMNO);
            this.PNLVIEW.Controls.Add(this.TXTREFUNDAMT);
            this.PNLVIEW.Controls.Add(this.label1);
            this.PNLVIEW.Controls.Add(this.TXTJOBID);
            this.PNLVIEW.Controls.Add(this.txtcurrentbal);
            this.PNLVIEW.Controls.Add(this.label9);
            this.PNLVIEW.Controls.Add(this.lblcreaditmsg);
            this.PNLVIEW.Controls.Add(this.TXTBALANCEAMT);
            this.PNLVIEW.Controls.Add(this.label7);
            this.PNLVIEW.Controls.Add(this.TXTDEPOSITEAMT);
            this.PNLVIEW.Controls.Add(this.label6);
            this.PNLVIEW.Controls.Add(this.btnSave);
            this.PNLVIEW.Location = new System.Drawing.Point(156, 122);
            this.PNLVIEW.Name = "PNLVIEW";
            this.PNLVIEW.Size = new System.Drawing.Size(765, 333);
            this.PNLVIEW.TabIndex = 374;
            this.PNLVIEW.Visible = false;
            // 
            // txtcurrentbal
            // 
            this.txtcurrentbal.BackColor = System.Drawing.Color.White;
            this.txtcurrentbal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcurrentbal.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcurrentbal.Location = new System.Drawing.Point(229, 172);
            this.txtcurrentbal.Name = "txtcurrentbal";
            this.txtcurrentbal.ReadOnly = true;
            this.txtcurrentbal.Size = new System.Drawing.Size(154, 24);
            this.txtcurrentbal.TabIndex = 421;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.Color.DarkBlue;
            this.label9.Location = new System.Drawing.Point(32, 172);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(114, 18);
            this.label9.TabIndex = 420;
            this.label9.Text = "Current Balance";
            // 
            // lblcreaditmsg
            // 
            this.lblcreaditmsg.AutoSize = true;
            this.lblcreaditmsg.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcreaditmsg.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblcreaditmsg.Location = new System.Drawing.Point(32, 21);
            this.lblcreaditmsg.Name = "lblcreaditmsg";
            this.lblcreaditmsg.Size = new System.Drawing.Size(51, 13);
            this.lblcreaditmsg.TabIndex = 419;
            this.lblcreaditmsg.Text = "JOB ID ";
            // 
            // TXTBALANCEAMT
            // 
            this.TXTBALANCEAMT.BackColor = System.Drawing.Color.White;
            this.TXTBALANCEAMT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTBALANCEAMT.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTBALANCEAMT.Location = new System.Drawing.Point(229, 214);
            this.TXTBALANCEAMT.Name = "TXTBALANCEAMT";
            this.TXTBALANCEAMT.ReadOnly = true;
            this.TXTBALANCEAMT.Size = new System.Drawing.Size(154, 24);
            this.TXTBALANCEAMT.TabIndex = 418;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.DarkBlue;
            this.label7.Location = new System.Drawing.Point(32, 216);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(87, 18);
            this.label7.TabIndex = 417;
            this.label7.Text = "BalanceAmt";
            // 
            // TXTDEPOSITEAMT
            // 
            this.TXTDEPOSITEAMT.BackColor = System.Drawing.Color.White;
            this.TXTDEPOSITEAMT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTDEPOSITEAMT.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTDEPOSITEAMT.Location = new System.Drawing.Point(229, 87);
            this.TXTDEPOSITEAMT.Name = "TXTDEPOSITEAMT";
            this.TXTDEPOSITEAMT.ReadOnly = true;
            this.TXTDEPOSITEAMT.Size = new System.Drawing.Size(154, 24);
            this.TXTDEPOSITEAMT.TabIndex = 414;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.DarkBlue;
            this.label6.Location = new System.Drawing.Point(32, 87);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(93, 18);
            this.label6.TabIndex = 413;
            this.label6.Text = "DepositeAmt";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(229, 256);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(353, 53);
            this.btnSave.TabIndex = 412;
            this.btnSave.Text = "&Save ";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // TXTJOBID
            // 
            this.TXTJOBID.BackColor = System.Drawing.Color.White;
            this.TXTJOBID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTJOBID.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTJOBID.Location = new System.Drawing.Point(229, 15);
            this.TXTJOBID.Name = "TXTJOBID";
            this.TXTJOBID.ReadOnly = true;
            this.TXTJOBID.Size = new System.Drawing.Size(154, 24);
            this.TXTJOBID.TabIndex = 422;
            // 
            // TXTREFUNDAMT
            // 
            this.TXTREFUNDAMT.BackColor = System.Drawing.Color.White;
            this.TXTREFUNDAMT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTREFUNDAMT.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTREFUNDAMT.Location = new System.Drawing.Point(229, 127);
            this.TXTREFUNDAMT.Name = "TXTREFUNDAMT";
            this.TXTREFUNDAMT.ReadOnly = true;
            this.TXTREFUNDAMT.Size = new System.Drawing.Size(154, 24);
            this.TXTREFUNDAMT.TabIndex = 424;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkBlue;
            this.label1.Location = new System.Drawing.Point(32, 127);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(118, 18);
            this.label1.TabIndex = 423;
            this.label1.Text = "REFUND AMT : ";
            // 
            // TXTCLAIMNO
            // 
            this.TXTCLAIMNO.BackColor = System.Drawing.Color.White;
            this.TXTCLAIMNO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTCLAIMNO.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTCLAIMNO.Location = new System.Drawing.Point(229, 47);
            this.TXTCLAIMNO.Name = "TXTCLAIMNO";
            this.TXTCLAIMNO.Size = new System.Drawing.Size(154, 24);
            this.TXTCLAIMNO.TabIndex = 425;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkBlue;
            this.label2.Location = new System.Drawing.Point(32, 56);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 13);
            this.label2.TabIndex = 426;
            this.label2.Text = "CLAIM NO : ";
            // 
            // dtprefundsubmissiondate
            // 
            this.dtprefundsubmissiondate.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtprefundsubmissiondate.Location = new System.Drawing.Point(410, 47);
            this.dtprefundsubmissiondate.Name = "dtprefundsubmissiondate";
            this.dtprefundsubmissiondate.Size = new System.Drawing.Size(244, 24);
            this.dtprefundsubmissiondate.TabIndex = 427;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkBlue;
            this.label3.Location = new System.Drawing.Point(417, 21);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(179, 13);
            this.label3.TabIndex = 428;
            this.label3.Text = "Refund Amt Submission Date :";
            // 
            // ImportDepositRefund
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1301, 607);
            this.Controls.Add(this.panel1);
            this.Name = "ImportDepositRefund";
            this.Text = "ImportDepositRefund";
            this.Load += new System.EventHandler(this.ImportDepositRefund_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVLIST)).EndInit();
            this.PNLVIEW.ResumeLayout(false);
            this.PNLVIEW.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.DataGridView GVLIST;
        private System.Windows.Forms.Panel PNLVIEW;
        private System.Windows.Forms.TextBox txtcurrentbal;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lblcreaditmsg;
        private System.Windows.Forms.TextBox TXTBALANCEAMT;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox TXTDEPOSITEAMT;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox TXTCLAIMNO;
        private System.Windows.Forms.TextBox TXTREFUNDAMT;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TXTJOBID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtprefundsubmissiondate;
    }
}