namespace garment_erp2.EMT_DEPT
{
    partial class updatedeleveryconformation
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.gvsummary = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.txtissuedbox = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtissueddate = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtbookeddt = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtissuedqty = new System.Windows.Forms.TextBox();
            this.GVDC = new System.Windows.Forms.DataGridView();
            this.TXTMDANUMBER = new System.Windows.Forms.TextBox();
            this.btnupdate = new System.Windows.Forms.Button();
            this.TXTBOOKNO = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.TXTDANNO = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsummary)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.GVDC)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.gvsummary);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.txtissuedbox);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.txtissueddate);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.txtbookeddt);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.txtissuedqty);
            this.panel1.Controls.Add(this.GVDC);
            this.panel1.Controls.Add(this.TXTMDANUMBER);
            this.panel1.Controls.Add(this.btnupdate);
            this.panel1.Controls.Add(this.TXTBOOKNO);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.TXTDANNO);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1131, 606);
            this.panel1.TabIndex = 4;
            // 
            // gvsummary
            // 
            this.gvsummary.AllowUserToAddRows = false;
            this.gvsummary.AllowUserToDeleteRows = false;
            this.gvsummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvsummary.DefaultCellStyle = dataGridViewCellStyle1;
            this.gvsummary.Location = new System.Drawing.Point(1003, 57);
            this.gvsummary.Name = "gvsummary";
            this.gvsummary.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.gvsummary.RowHeadersWidth = 70;
            this.gvsummary.Size = new System.Drawing.Size(115, 509);
            this.gvsummary.TabIndex = 314;
            this.gvsummary.Visible = false;
            this.gvsummary.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvsummary_RowPostPaint);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Black;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(1003, 9);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(115, 42);
            this.button1.TabIndex = 313;
            this.button1.Text = "&BACK";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(276, 572);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(37, 18);
            this.label7.TabIndex = 312;
            this.label7.Text = "BOX";
            // 
            // txtissuedbox
            // 
            this.txtissuedbox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtissuedbox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtissuedbox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtissuedbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtissuedbox.Location = new System.Drawing.Point(329, 572);
            this.txtissuedbox.Name = "txtissuedbox";
            this.txtissuedbox.Size = new System.Drawing.Size(148, 22);
            this.txtissuedbox.TabIndex = 311;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(837, 572);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(69, 18);
            this.label6.TabIndex = 310;
            this.label6.Text = "DC DATE";
            this.label6.UseWaitCursor = true;
            // 
            // txtissueddate
            // 
            this.txtissueddate.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtissueddate.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtissueddate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtissueddate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtissueddate.Location = new System.Drawing.Point(929, 572);
            this.txtissueddate.Name = "txtissueddate";
            this.txtissueddate.Size = new System.Drawing.Size(189, 22);
            this.txtissueddate.TabIndex = 309;
            this.txtissueddate.UseWaitCursor = true;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(506, 572);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(88, 18);
            this.label5.TabIndex = 308;
            this.label5.Text = "BOOKED DT";
            this.label5.UseWaitCursor = true;
            // 
            // txtbookeddt
            // 
            this.txtbookeddt.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtbookeddt.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtbookeddt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtbookeddt.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtbookeddt.Location = new System.Drawing.Point(620, 572);
            this.txtbookeddt.Name = "txtbookeddt";
            this.txtbookeddt.Size = new System.Drawing.Size(189, 22);
            this.txtbookeddt.TabIndex = 307;
            this.txtbookeddt.UseWaitCursor = true;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(11, 572);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(91, 18);
            this.label4.TabIndex = 306;
            this.label4.Text = "ISSUED QTY";
            // 
            // txtissuedqty
            // 
            this.txtissuedqty.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtissuedqty.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtissuedqty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtissuedqty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtissuedqty.Location = new System.Drawing.Point(121, 572);
            this.txtissuedqty.Name = "txtissuedqty";
            this.txtissuedqty.Size = new System.Drawing.Size(114, 22);
            this.txtissuedqty.TabIndex = 305;
            // 
            // GVDC
            // 
            this.GVDC.AllowUserToAddRows = false;
            this.GVDC.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.GVDC.DefaultCellStyle = dataGridViewCellStyle2;
            this.GVDC.Location = new System.Drawing.Point(11, 57);
            this.GVDC.Name = "GVDC";
            this.GVDC.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.GVDC.RowHeadersWidth = 70;
            this.GVDC.Size = new System.Drawing.Size(960, 509);
            this.GVDC.TabIndex = 304;
            this.GVDC.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.GVDC_RowPostPaint);
            this.GVDC.SelectionChanged += new System.EventHandler(this.GVDC_SelectionChanged);
            // 
            // TXTMDANUMBER
            // 
            this.TXTMDANUMBER.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TXTMDANUMBER.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.TXTMDANUMBER.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTMDANUMBER.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTMDANUMBER.Location = new System.Drawing.Point(255, 13);
            this.TXTMDANUMBER.Name = "TXTMDANUMBER";
            this.TXTMDANUMBER.ReadOnly = true;
            this.TXTMDANUMBER.Size = new System.Drawing.Size(262, 38);
            this.TXTMDANUMBER.TabIndex = 297;
            this.TXTMDANUMBER.TextChanged += new System.EventHandler(this.TXTMDANUMBER_TextChanged);
            // 
            // btnupdate
            // 
            this.btnupdate.BackColor = System.Drawing.Color.Black;
            this.btnupdate.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnupdate.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnupdate.ForeColor = System.Drawing.Color.White;
            this.btnupdate.Location = new System.Drawing.Point(828, 9);
            this.btnupdate.Name = "btnupdate";
            this.btnupdate.Size = new System.Drawing.Size(143, 42);
            this.btnupdate.TabIndex = 294;
            this.btnupdate.Text = "&Issued";
            this.btnupdate.UseVisualStyleBackColor = false;
            this.btnupdate.Click += new System.EventHandler(this.btnupdate_Click);
            // 
            // TXTBOOKNO
            // 
            this.TXTBOOKNO.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TXTBOOKNO.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.TXTBOOKNO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTBOOKNO.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTBOOKNO.Location = new System.Drawing.Point(675, 31);
            this.TXTBOOKNO.Name = "TXTBOOKNO";
            this.TXTBOOKNO.Size = new System.Drawing.Size(123, 20);
            this.TXTBOOKNO.TabIndex = 303;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(11, 14);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(224, 35);
            this.label3.TabIndex = 296;
            this.label3.Text = "MDA NUMBER";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(675, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 15);
            this.label2.TabIndex = 302;
            this.label2.Text = "BOOK NO";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(532, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 15);
            this.label1.TabIndex = 300;
            this.label1.Text = "DAN NO :";
            // 
            // TXTDANNO
            // 
            this.TXTDANNO.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TXTDANNO.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.TXTDANNO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTDANNO.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTDANNO.Location = new System.Drawing.Point(532, 31);
            this.TXTDANNO.Name = "TXTDANNO";
            this.TXTDANNO.Size = new System.Drawing.Size(123, 20);
            this.TXTDANNO.TabIndex = 301;
            // 
            // updatedeleveryconformation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1131, 606);
            this.Controls.Add(this.panel1);
            this.Name = "updatedeleveryconformation";
            this.Text = "DELEVERY CONFORMATION ...";
            this.Load += new System.EventHandler(this.updatedeleveryconformation_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvsummary)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.GVDC)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox TXTMDANUMBER;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnupdate;
        private System.Windows.Forms.TextBox TXTBOOKNO;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox TXTDANNO;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView GVDC;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtissuedbox;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtissueddate;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtbookeddt;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtissuedqty;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView gvsummary;
    }
}