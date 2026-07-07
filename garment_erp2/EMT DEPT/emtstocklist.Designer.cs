namespace garment_erp2.EMT_DEPT
{
    partial class emtstocklist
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
            this.btnInvoiceBase = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblbox = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblpcs = new System.Windows.Forms.Label();
            this.lblstgvalue = new System.Windows.Forms.Label();
            this.lbltotalpcs = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.TXTLINENUMBER = new System.Windows.Forms.TextBox();
            this.btnweekclosing = new System.Windows.Forms.Button();
            this.gvemtstocklist = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvemtstocklist)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnInvoiceBase);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.button3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.TXTLINENUMBER);
            this.panel1.Controls.Add(this.btnweekclosing);
            this.panel1.Controls.Add(this.gvemtstocklist);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1362, 702);
            this.panel1.TabIndex = 3;
            // 
            // btnInvoiceBase
            // 
            this.btnInvoiceBase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnInvoiceBase.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInvoiceBase.Location = new System.Drawing.Point(814, 3);
            this.btnInvoiceBase.Name = "btnInvoiceBase";
            this.btnInvoiceBase.Size = new System.Drawing.Size(150, 26);
            this.btnInvoiceBase.TabIndex = 302;
            this.btnInvoiceBase.Text = "PO WISE PRINT";
            this.btnInvoiceBase.UseVisualStyleBackColor = false;
            this.btnInvoiceBase.Click += new System.EventHandler(this.btnInvoiceBase_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(621, 5);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(141, 26);
            this.button2.TabIndex = 301;
            this.button2.Text = "PRINT FOMATE";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.DarkBlue;
            this.label6.Location = new System.Drawing.Point(408, 6);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(149, 27);
            this.label6.TabIndex = 300;
            this.label6.Text = "EMT STOCK ";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Silver;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.lblbox);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.lblpcs);
            this.panel2.Controls.Add(this.lblstgvalue);
            this.panel2.Controls.Add(this.lbltotalpcs);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Location = new System.Drawing.Point(25, 618);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1171, 77);
            this.panel2.TabIndex = 299;
            // 
            // lblbox
            // 
            this.lblbox.AutoSize = true;
            this.lblbox.BackColor = System.Drawing.Color.White;
            this.lblbox.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblbox.ForeColor = System.Drawing.Color.Black;
            this.lblbox.Location = new System.Drawing.Point(215, 41);
            this.lblbox.Name = "lblbox";
            this.lblbox.Size = new System.Drawing.Size(21, 22);
            this.lblbox.TabIndex = 299;
            this.lblbox.Text = "0";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.White;
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label8.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(1, 38);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(138, 25);
            this.label8.TabIndex = 298;
            this.label8.Text = "TOTAL BOX :";
            // 
            // lblpcs
            // 
            this.lblpcs.AutoSize = true;
            this.lblpcs.BackColor = System.Drawing.Color.White;
            this.lblpcs.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblpcs.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblpcs.ForeColor = System.Drawing.Color.Black;
            this.lblpcs.Location = new System.Drawing.Point(315, 4);
            this.lblpcs.Name = "lblpcs";
            this.lblpcs.Size = new System.Drawing.Size(92, 25);
            this.lblpcs.TabIndex = 2;
            this.lblpcs.Text = "TTL PCS";
            // 
            // lblstgvalue
            // 
            this.lblstgvalue.AutoSize = true;
            this.lblstgvalue.BackColor = System.Drawing.Color.White;
            this.lblstgvalue.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblstgvalue.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblstgvalue.ForeColor = System.Drawing.Color.Black;
            this.lblstgvalue.Location = new System.Drawing.Point(432, 6);
            this.lblstgvalue.Name = "lblstgvalue";
            this.lblstgvalue.Size = new System.Drawing.Size(21, 22);
            this.lblstgvalue.TabIndex = 3;
            this.lblstgvalue.Text = "0";
            // 
            // lbltotalpcs
            // 
            this.lbltotalpcs.AutoSize = true;
            this.lbltotalpcs.BackColor = System.Drawing.Color.White;
            this.lbltotalpcs.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbltotalpcs.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotalpcs.ForeColor = System.Drawing.Color.Black;
            this.lbltotalpcs.Location = new System.Drawing.Point(215, 3);
            this.lbltotalpcs.Name = "lbltotalpcs";
            this.lbltotalpcs.Size = new System.Drawing.Size(21, 22);
            this.lbltotalpcs.TabIndex = 1;
            this.lbltotalpcs.Text = "0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(1, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(180, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "TOTAL BOX PCS :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.DarkBlue;
            this.label4.Location = new System.Drawing.Point(1168, 3);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(185, 27);
            this.label4.TabIndex = 298;
            this.label4.Text = "AMOUNT IN GBP";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(1062, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(100, 26);
            this.button1.TabIndex = 295;
            this.button1.Text = "&ExportToExcel";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(984, 3);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(72, 26);
            this.button3.TabIndex = 35;
            this.button3.Text = "&PRINT";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkBlue;
            this.label2.Location = new System.Drawing.Point(22, 6);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(61, 13);
            this.label2.TabIndex = 99;
            this.label2.Text = "LINE NO:";
            // 
            // TXTLINENUMBER
            // 
            this.TXTLINENUMBER.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTLINENUMBER.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTLINENUMBER.Location = new System.Drawing.Point(89, 6);
            this.TXTLINENUMBER.Name = "TXTLINENUMBER";
            this.TXTLINENUMBER.Size = new System.Drawing.Size(269, 24);
            this.TXTLINENUMBER.TabIndex = 98;
            this.TXTLINENUMBER.TextChanged += new System.EventHandler(this.TXTLINENUMBER_TextChanged);
            this.TXTLINENUMBER.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TXTLINENUMBER_KeyDown);
            this.TXTLINENUMBER.ImeModeChanged += new System.EventHandler(this.TXTLINENUMBER_ImeModeChanged);
            // 
            // btnweekclosing
            // 
            this.btnweekclosing.BackColor = System.Drawing.Color.Olive;
            this.btnweekclosing.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnweekclosing.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnweekclosing.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnweekclosing.Location = new System.Drawing.Point(1202, 656);
            this.btnweekclosing.Name = "btnweekclosing";
            this.btnweekclosing.Size = new System.Drawing.Size(149, 27);
            this.btnweekclosing.TabIndex = 294;
            this.btnweekclosing.Text = "WEEK CLOSING";
            this.btnweekclosing.UseVisualStyleBackColor = false;
            this.btnweekclosing.Visible = false;
            this.btnweekclosing.Click += new System.EventHandler(this.btnweekclosing_Click);
            // 
            // gvemtstocklist
            // 
            this.gvemtstocklist.AllowUserToAddRows = false;
            this.gvemtstocklist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Cambria", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvemtstocklist.DefaultCellStyle = dataGridViewCellStyle1;
            this.gvemtstocklist.Location = new System.Drawing.Point(25, 36);
            this.gvemtstocklist.Name = "gvemtstocklist";
            this.gvemtstocklist.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            this.gvemtstocklist.RowHeadersWidth = 70;
            this.gvemtstocklist.Size = new System.Drawing.Size(1326, 576);
            this.gvemtstocklist.TabIndex = 288;
            this.gvemtstocklist.CellBorderStyleChanged += new System.EventHandler(this.gvemtstocklist_CellBorderStyleChanged);
            this.gvemtstocklist.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvemtstocklist_CellClick);
            this.gvemtstocklist.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvemtstocklist_CellContentClick);
            this.gvemtstocklist.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvemtstocklist_RowPostPaint);
            // 
            // emtstocklist
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1362, 702);
            this.Controls.Add(this.panel1);
            this.Name = "emtstocklist";
            this.Text = "EMT STOCK LIST";
            this.Load += new System.EventHandler(this.emtstocklist_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvemtstocklist)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView gvemtstocklist;
        private System.Windows.Forms.Label lblstgvalue;
        private System.Windows.Forms.Label lblpcs;
        private System.Windows.Forms.Label lbltotalpcs;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox TXTLINENUMBER;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblbox;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnweekclosing;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btnInvoiceBase;
    }
}