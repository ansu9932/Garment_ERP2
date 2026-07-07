namespace garment_erp2.ADMIN
{
    partial class FabricReport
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.gvfbreport = new System.Windows.Forms.DataGridView();
            this.panel7 = new System.Windows.Forms.Panel();
            this.btnClosingStockPrint = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpClosingStockAsOn = new System.Windows.Forms.DateTimePicker();
            this.chkAge = new System.Windows.Forms.CheckBox();
            this.txtAge = new System.Windows.Forms.TextBox();
            this.chkdate = new System.Windows.Forms.CheckBox();
            this.chklpono = new System.Windows.Forms.CheckBox();
            this.txtsearchlpono = new System.Windows.Forms.TextBox();
            this.chketfno = new System.Windows.Forms.CheckBox();
            this.txtsearchetfno = new System.Windows.Forms.TextBox();
            this.btnPrint = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpto = new System.Windows.Forms.DateTimePicker();
            this.dtpfrom = new System.Windows.Forms.DateTimePicker();
            this.button7 = new System.Windows.Forms.Button();
            this.panel10 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvfbreport)).BeginInit();
            this.panel7.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.tabControl1);
            this.panel1.Controls.Add(this.panel7);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1361, 686);
            this.panel1.TabIndex = 0;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Location = new System.Drawing.Point(3, 143);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1353, 535);
            this.tabControl1.TabIndex = 246;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.tabPage1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage1.Controls.Add(this.gvfbreport);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1345, 509);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "ITEM WISE STOCK VALUE";
            // 
            // gvfbreport
            // 
            this.gvfbreport.AllowUserToAddRows = false;
            this.gvfbreport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvfbreport.Location = new System.Drawing.Point(3, 6);
            this.gvfbreport.Name = "gvfbreport";
            this.gvfbreport.ReadOnly = true;
            this.gvfbreport.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gvfbreport.Size = new System.Drawing.Size(1324, 482);
            this.gvfbreport.TabIndex = 4;
            this.gvfbreport.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvfbreport_CellContentClick);
            this.gvfbreport.RowHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.gvfbreport_RowHeaderMouseClick);
            this.gvfbreport.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvfbreport_RowPostPaint);
            // 
            // panel7
            // 
            this.panel7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.panel7.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel7.Controls.Add(this.btnClosingStockPrint);
            this.panel7.Controls.Add(this.label2);
            this.panel7.Controls.Add(this.dtpClosingStockAsOn);
            this.panel7.Controls.Add(this.chkAge);
            this.panel7.Controls.Add(this.txtAge);
            this.panel7.Controls.Add(this.chkdate);
            this.panel7.Controls.Add(this.chklpono);
            this.panel7.Controls.Add(this.txtsearchlpono);
            this.panel7.Controls.Add(this.chketfno);
            this.panel7.Controls.Add(this.txtsearchetfno);
            this.panel7.Controls.Add(this.btnPrint);
            this.panel7.Controls.Add(this.label1);
            this.panel7.Controls.Add(this.dtpto);
            this.panel7.Controls.Add(this.dtpfrom);
            this.panel7.Controls.Add(this.button7);
            this.panel7.Controls.Add(this.panel10);
            this.panel7.Location = new System.Drawing.Point(3, 3);
            this.panel7.Name = "panel7";
            this.panel7.Size = new System.Drawing.Size(1353, 139);
            this.panel7.TabIndex = 3;
            // 
            // btnClosingStockPrint
            // 
            this.btnClosingStockPrint.BackColor = System.Drawing.Color.Teal;
            this.btnClosingStockPrint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnClosingStockPrint.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClosingStockPrint.ForeColor = System.Drawing.Color.White;
            this.btnClosingStockPrint.Location = new System.Drawing.Point(961, 33);
            this.btnClosingStockPrint.Name = "btnClosingStockPrint";
            this.btnClosingStockPrint.Size = new System.Drawing.Size(114, 67);
            this.btnClosingStockPrint.TabIndex = 337;
            this.btnClosingStockPrint.Text = "&Print";
            this.btnClosingStockPrint.UseVisualStyleBackColor = false;
            this.btnClosingStockPrint.Click += new System.EventHandler(this.btnClosingStockPrint_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(692, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(147, 15);
            this.label2.TabIndex = 336;
            this.label2.Text = "Closing Stock As On ::";
            // 
            // dtpClosingStockAsOn
            // 
            this.dtpClosingStockAsOn.Location = new System.Drawing.Point(695, 43);
            this.dtpClosingStockAsOn.Name = "dtpClosingStockAsOn";
            this.dtpClosingStockAsOn.Size = new System.Drawing.Size(225, 20);
            this.dtpClosingStockAsOn.TabIndex = 335;
            this.dtpClosingStockAsOn.CloseUp += new System.EventHandler(this.dtpClosingStockAsOn_CloseUp);
            // 
            // chkAge
            // 
            this.chkAge.AutoSize = true;
            this.chkAge.Location = new System.Drawing.Point(6, 108);
            this.chkAge.Name = "chkAge";
            this.chkAge.Size = new System.Drawing.Size(45, 17);
            this.chkAge.TabIndex = 334;
            this.chkAge.Text = "Age";
            this.chkAge.UseVisualStyleBackColor = true;
            this.chkAge.CheckedChanged += new System.EventHandler(this.chkAge_CheckedChanged);
            // 
            // txtAge
            // 
            this.txtAge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAge.Enabled = false;
            this.txtAge.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAge.Location = new System.Drawing.Point(91, 108);
            this.txtAge.Name = "txtAge";
            this.txtAge.Size = new System.Drawing.Size(215, 24);
            this.txtAge.TabIndex = 333;
            this.txtAge.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAge_KeyDown);
            // 
            // chkdate
            // 
            this.chkdate.AutoSize = true;
            this.chkdate.Location = new System.Drawing.Point(3, 8);
            this.chkdate.Name = "chkdate";
            this.chkdate.Size = new System.Drawing.Size(63, 17);
            this.chkdate.TabIndex = 332;
            this.chkdate.Text = "FROM :";
            this.chkdate.UseVisualStyleBackColor = true;
            this.chkdate.CheckedChanged += new System.EventHandler(this.chkdate_CheckedChanged);
            // 
            // chklpono
            // 
            this.chklpono.AutoSize = true;
            this.chklpono.Location = new System.Drawing.Point(6, 76);
            this.chklpono.Name = "chklpono";
            this.chklpono.Size = new System.Drawing.Size(69, 17);
            this.chklpono.TabIndex = 331;
            this.chklpono.Text = "LPO NO ";
            this.chklpono.UseVisualStyleBackColor = true;
            this.chklpono.CheckedChanged += new System.EventHandler(this.chklpono_CheckedChanged);
            // 
            // txtsearchlpono
            // 
            this.txtsearchlpono.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsearchlpono.Enabled = false;
            this.txtsearchlpono.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsearchlpono.Location = new System.Drawing.Point(91, 76);
            this.txtsearchlpono.Name = "txtsearchlpono";
            this.txtsearchlpono.Size = new System.Drawing.Size(215, 24);
            this.txtsearchlpono.TabIndex = 330;
            this.txtsearchlpono.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsearchlpono_KeyDown);
            // 
            // chketfno
            // 
            this.chketfno.AutoSize = true;
            this.chketfno.Location = new System.Drawing.Point(6, 39);
            this.chketfno.Name = "chketfno";
            this.chketfno.Size = new System.Drawing.Size(68, 17);
            this.chketfno.TabIndex = 329;
            this.chketfno.Text = "ETF NO ";
            this.chketfno.UseVisualStyleBackColor = true;
            this.chketfno.CheckedChanged += new System.EventHandler(this.chketfno_CheckedChanged);
            // 
            // txtsearchetfno
            // 
            this.txtsearchetfno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsearchetfno.Enabled = false;
            this.txtsearchetfno.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsearchetfno.Location = new System.Drawing.Point(91, 39);
            this.txtsearchetfno.Name = "txtsearchetfno";
            this.txtsearchetfno.Size = new System.Drawing.Size(215, 24);
            this.txtsearchetfno.TabIndex = 328;
            this.txtsearchetfno.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsearchetfno_KeyDown);
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.Teal;
            this.btnPrint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnPrint.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Location = new System.Drawing.Point(512, 43);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(95, 67);
            this.btnPrint.TabIndex = 314;
            this.btnPrint.Text = "&Print";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(326, 3);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 15);
            this.label1.TabIndex = 327;
            this.label1.Text = "DATE :";
            // 
            // dtpto
            // 
            this.dtpto.Enabled = false;
            this.dtpto.Location = new System.Drawing.Point(382, 3);
            this.dtpto.Name = "dtpto";
            this.dtpto.Size = new System.Drawing.Size(225, 20);
            this.dtpto.TabIndex = 326;
            // 
            // dtpfrom
            // 
            this.dtpfrom.Enabled = false;
            this.dtpfrom.Location = new System.Drawing.Point(91, 3);
            this.dtpfrom.Name = "dtpfrom";
            this.dtpfrom.Size = new System.Drawing.Size(215, 20);
            this.dtpfrom.TabIndex = 324;
            // 
            // button7
            // 
            this.button7.BackColor = System.Drawing.Color.Teal;
            this.button7.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button7.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button7.ForeColor = System.Drawing.Color.White;
            this.button7.Location = new System.Drawing.Point(382, 43);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(124, 67);
            this.button7.TabIndex = 313;
            this.button7.Text = "&SEARCH";
            this.button7.UseVisualStyleBackColor = false;
            this.button7.Click += new System.EventHandler(this.button7_Click);
            // 
            // panel10
            // 
            this.panel10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel10.ForeColor = System.Drawing.Color.Yellow;
            this.panel10.Location = new System.Drawing.Point(631, 0);
            this.panel10.Name = "panel10";
            this.panel10.Size = new System.Drawing.Size(2, 135);
            this.panel10.TabIndex = 2;
            // 
            // FabricReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1361, 686);
            this.Controls.Add(this.panel1);
            this.Name = "FabricReport";
            this.Text = "FABRIC REPORT ";
            this.Load += new System.EventHandler(this.FabricReport_Load);
            this.panel1.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvfbreport)).EndInit();
            this.panel7.ResumeLayout(false);
            this.panel7.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.DataGridView gvfbreport;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Panel panel10;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpto;
        private System.Windows.Forms.DateTimePicker dtpfrom;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.TextBox txtsearchetfno;
        private System.Windows.Forms.CheckBox chklpono;
        private System.Windows.Forms.TextBox txtsearchlpono;
        private System.Windows.Forms.CheckBox chketfno;
        private System.Windows.Forms.CheckBox chkdate;
        private System.Windows.Forms.CheckBox chkAge;
        private System.Windows.Forms.TextBox txtAge;
        private System.Windows.Forms.Button btnClosingStockPrint;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpClosingStockAsOn;
    }
}