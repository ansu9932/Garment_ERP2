namespace garment_erp2.sample
{
    partial class HandoverSampleList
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.gvhandoverlistsample = new System.Windows.Forms.DataGridView();
            this.select = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.panel7 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this._txtAttention = new System.Windows.Forms.TextBox();
            this.label53 = new System.Windows.Forms.Label();
            this._txtNarration = new System.Windows.Forms.TextBox();
            this.lblsendingdate = new System.Windows.Forms.Label();
            this.dtpsendingdate = new System.Windows.Forms.DateTimePicker();
            this.label52 = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.rbtEmail = new System.Windows.Forms.RadioButton();
            this.rbtCourier = new System.Windows.Forms.RadioButton();
            this.lblsendingtype = new System.Windows.Forms.Label();
            this.txtemailid = new System.Windows.Forms.TextBox();
            this.button6 = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.ddlbrandname = new System.Windows.Forms.ComboBox();
            this.dtpHandoverDate = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvhandoverlistsample)).BeginInit();
            this.panel7.SuspendLayout();
            this.panel5.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.dtpHandoverDate);
            this.panel1.Controls.Add(this.gvhandoverlistsample);
            this.panel1.Controls.Add(this.panel7);
            this.panel1.Controls.Add(this.button6);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.ddlbrandname);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1300, 606);
            this.panel1.TabIndex = 1;
            // 
            // gvhandoverlistsample
            // 
            this.gvhandoverlistsample.AllowUserToAddRows = false;
            this.gvhandoverlistsample.AllowUserToOrderColumns = true;
            this.gvhandoverlistsample.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvhandoverlistsample.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.select});
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvhandoverlistsample.DefaultCellStyle = dataGridViewCellStyle4;
            this.gvhandoverlistsample.Location = new System.Drawing.Point(18, 87);
            this.gvhandoverlistsample.Name = "gvhandoverlistsample";
            this.gvhandoverlistsample.Size = new System.Drawing.Size(1259, 368);
            this.gvhandoverlistsample.TabIndex = 456;
            this.gvhandoverlistsample.CurrentCellDirtyStateChanged += new System.EventHandler(this.gvhandoverlistsample_CurrentCellDirtyStateChanged);
            // 
            // select
            // 
            this.select.Frozen = true;
            this.select.HeaderText = "select";
            this.select.Name = "select";
            // 
            // panel7
            // 
            this.panel7.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel7.Controls.Add(this.label1);
            this.panel7.Controls.Add(this._txtAttention);
            this.panel7.Controls.Add(this.label53);
            this.panel7.Controls.Add(this._txtNarration);
            this.panel7.Controls.Add(this.lblsendingdate);
            this.panel7.Controls.Add(this.dtpsendingdate);
            this.panel7.Controls.Add(this.label52);
            this.panel7.Controls.Add(this.panel5);
            this.panel7.Controls.Add(this.lblsendingtype);
            this.panel7.Controls.Add(this.txtemailid);
            this.panel7.Location = new System.Drawing.Point(18, 469);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(1123, 116);
            this.panel7.TabIndex = 311;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(388, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 15);
            this.label1.TabIndex = 455;
            this.label1.Text = "Attention :";
            // 
            // _txtAttention
            // 
            this._txtAttention.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this._txtAttention.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this._txtAttention.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtAttention.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtAttention.Location = new System.Drawing.Point(465, 6);
            this._txtAttention.Name = "_txtAttention";
            this._txtAttention.Size = new System.Drawing.Size(321, 23);
            this._txtAttention.TabIndex = 454;
            // 
            // label53
            // 
            this.label53.AutoSize = true;
            this.label53.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label53.Location = new System.Drawing.Point(390, 50);
            this.label53.Name = "label53";
            this.label53.Size = new System.Drawing.Size(69, 15);
            this.label53.TabIndex = 453;
            this.label53.Text = "Remark ::";
            // 
            // _txtNarration
            // 
            this._txtNarration.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this._txtNarration.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this._txtNarration.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtNarration.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtNarration.Location = new System.Drawing.Point(465, 49);
            this._txtNarration.Multiline = true;
            this._txtNarration.Name = "_txtNarration";
            this._txtNarration.Size = new System.Drawing.Size(632, 56);
            this._txtNarration.TabIndex = 452;
            // 
            // lblsendingdate
            // 
            this.lblsendingdate.AutoSize = true;
            this.lblsendingdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblsendingdate.Location = new System.Drawing.Point(14, 86);
            this.lblsendingdate.Name = "lblsendingdate";
            this.lblsendingdate.Size = new System.Drawing.Size(82, 15);
            this.lblsendingdate.TabIndex = 451;
            this.lblsendingdate.Text = "Email Ref ::";
            // 
            // dtpsendingdate
            // 
            this.dtpsendingdate.Location = new System.Drawing.Point(113, 85);
            this.dtpsendingdate.Name = "dtpsendingdate";
            this.dtpsendingdate.Size = new System.Drawing.Size(240, 20);
            this.dtpsendingdate.TabIndex = 450;
            // 
            // label52
            // 
            this.label52.AutoSize = true;
            this.label52.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label52.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label52.Location = new System.Drawing.Point(3, 0);
            this.label52.Name = "label52";
            this.label52.Size = new System.Drawing.Size(104, 17);
            this.label52.TabIndex = 449;
            this.label52.Text = "Sending Way ::";
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel5.Controls.Add(this.rbtEmail);
            this.panel5.Controls.Add(this.rbtCourier);
            this.panel5.Location = new System.Drawing.Point(113, 6);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(240, 31);
            this.panel5.TabIndex = 448;
            // 
            // rbtEmail
            // 
            this.rbtEmail.AutoSize = true;
            this.rbtEmail.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtEmail.Location = new System.Drawing.Point(119, 2);
            this.rbtEmail.Name = "rbtEmail";
            this.rbtEmail.Size = new System.Drawing.Size(93, 21);
            this.rbtEmail.TabIndex = 432;
            this.rbtEmail.Text = "By Driver";
            this.rbtEmail.UseVisualStyleBackColor = true;
            this.rbtEmail.CheckedChanged += new System.EventHandler(this.rbtEmail_CheckedChanged);
            // 
            // rbtCourier
            // 
            this.rbtCourier.AutoSize = true;
            this.rbtCourier.Checked = true;
            this.rbtCourier.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtCourier.Location = new System.Drawing.Point(13, 2);
            this.rbtCourier.Name = "rbtCourier";
            this.rbtCourier.Size = new System.Drawing.Size(100, 21);
            this.rbtCourier.TabIndex = 431;
            this.rbtCourier.TabStop = true;
            this.rbtCourier.Text = "COURIER ";
            this.rbtCourier.UseVisualStyleBackColor = true;
            this.rbtCourier.CheckedChanged += new System.EventHandler(this.rbtCourier_CheckedChanged);
            // 
            // lblsendingtype
            // 
            this.lblsendingtype.AutoSize = true;
            this.lblsendingtype.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblsendingtype.Location = new System.Drawing.Point(14, 55);
            this.lblsendingtype.Name = "lblsendingtype";
            this.lblsendingtype.Size = new System.Drawing.Size(82, 15);
            this.lblsendingtype.TabIndex = 447;
            this.lblsendingtype.Text = "Email Ref ::";
            // 
            // txtemailid
            // 
            this.txtemailid.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtemailid.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtemailid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtemailid.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtemailid.Location = new System.Drawing.Point(113, 49);
            this.txtemailid.Name = "txtemailid";
            this.txtemailid.Size = new System.Drawing.Size(240, 23);
            this.txtemailid.TabIndex = 446;
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.button6.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button6.ForeColor = System.Drawing.Color.Black;
            this.button6.Location = new System.Drawing.Point(1147, 469);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(130, 116);
            this.button6.TabIndex = 310;
            this.button6.Text = "&Dispatch Sample To Customer";
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(13, 6);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(205, 29);
            this.label8.TabIndex = 257;
            this.label8.Text = "BRAND NAME:";
            // 
            // ddlbrandname
            // 
            this.ddlbrandname.BackColor = System.Drawing.Color.Yellow;
            this.ddlbrandname.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlbrandname.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlbrandname.ForeColor = System.Drawing.Color.Black;
            this.ddlbrandname.FormattingEnabled = true;
            this.ddlbrandname.Location = new System.Drawing.Point(223, 7);
            this.ddlbrandname.Name = "ddlbrandname";
            this.ddlbrandname.Size = new System.Drawing.Size(318, 28);
            this.ddlbrandname.TabIndex = 0;
            this.ddlbrandname.SelectedIndexChanged += new System.EventHandler(this.ddlbrandname_SelectedIndexChanged);
            // 
            // dtpHandoverDate
            // 
            this.dtpHandoverDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpHandoverDate.Location = new System.Drawing.Point(967, 14);
            this.dtpHandoverDate.Name = "dtpHandoverDate";
            this.dtpHandoverDate.Size = new System.Drawing.Size(258, 26);
            this.dtpHandoverDate.TabIndex = 457;
            this.dtpHandoverDate.CloseUp += new System.EventHandler(this.dtpHandoverDate_CloseUp);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Verdana", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(691, 11);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(270, 31);
            this.label2.TabIndex = 458;
            this.label2.Text = "Select HandOverDt";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.button1.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(18, 43);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(146, 38);
            this.button1.TabIndex = 459;
            this.button1.Text = "&Select All";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // HandoverSampleList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1300, 606);
            this.Controls.Add(this.panel1);
            this.Name = "HandoverSampleList";
            this.Text = "HandoverSampleList";
            this.Load += new System.EventHandler(this.HandoverSampleList_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvhandoverlistsample)).EndInit();
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox ddlbrandname;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox _txtAttention;
        private System.Windows.Forms.Label label53;
        private System.Windows.Forms.TextBox _txtNarration;
        private System.Windows.Forms.Label lblsendingdate;
        private System.Windows.Forms.DateTimePicker dtpsendingdate;
        private System.Windows.Forms.Label label52;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.RadioButton rbtEmail;
        private System.Windows.Forms.RadioButton rbtCourier;
        private System.Windows.Forms.Label lblsendingtype;
        private System.Windows.Forms.TextBox txtemailid;
        private System.Windows.Forms.DataGridView gvhandoverlistsample;
        private System.Windows.Forms.DataGridViewCheckBoxColumn select;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpHandoverDate;
        private System.Windows.Forms.Button button1;
    }
}