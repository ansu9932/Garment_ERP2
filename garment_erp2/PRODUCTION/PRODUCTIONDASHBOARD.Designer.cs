namespace garment_erp2.PRODUCTION
{
    partial class PRODUCTIONDASHBOARD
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button2 = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.gvproductiondashboard = new System.Windows.Forms.DataGridView();
            this.CHECKDAILY = new System.Windows.Forms.CheckBox();
            this.lblqty = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.label39 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btngeneratebarcode = new System.Windows.Forms.Button();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.panel1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvproductiondashboard)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.tabControl1);
            this.panel1.Controls.Add(this.CHECKDAILY);
            this.panel1.Controls.Add(this.lblqty);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.label39);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.btngeneratebarcode);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1360, 586);
            this.panel1.TabIndex = 1;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.DodgerBlue;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button2.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(271, 3);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(86, 40);
            this.button2.TabIndex = 322;
            this.button2.Text = "&pono,color,mid";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Visible = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Location = new System.Drawing.Point(10, 49);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1336, 523);
            this.tabControl1.TabIndex = 321;
            // 
            // tabPage1
            // 
            this.tabPage1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage1.Controls.Add(this.gvproductiondashboard);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1328, 497);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "DASH BOARD";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // gvproductiondashboard
            // 
            this.gvproductiondashboard.AllowUserToAddRows = false;
            this.gvproductiondashboard.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Calibri", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.NullValue = null;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvproductiondashboard.DefaultCellStyle = dataGridViewCellStyle2;
            this.gvproductiondashboard.Location = new System.Drawing.Point(3, 6);
            this.gvproductiondashboard.Name = "gvproductiondashboard";
            this.gvproductiondashboard.Size = new System.Drawing.Size(1319, 485);
            this.gvproductiondashboard.TabIndex = 2;
            this.gvproductiondashboard.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvproductiondashboard_CellContentClick);
            this.gvproductiondashboard.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvproductiondashboard_RowPostPaint);
            this.gvproductiondashboard.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.gvproductiondashboard_RowPrePaint);
            this.gvproductiondashboard.SelectionChanged += new System.EventHandler(this.gvproductiondashboard_SelectionChanged);
            // 
            // CHECKDAILY
            // 
            this.CHECKDAILY.AutoSize = true;
            this.CHECKDAILY.Location = new System.Drawing.Point(1031, 14);
            this.CHECKDAILY.Name = "CHECKDAILY";
            this.CHECKDAILY.Size = new System.Drawing.Size(105, 17);
            this.CHECKDAILY.TabIndex = 320;
            this.CHECKDAILY.Text = "DAILY REPORT";
            this.CHECKDAILY.UseVisualStyleBackColor = true;
            this.CHECKDAILY.Visible = false;
            this.CHECKDAILY.CheckedChanged += new System.EventHandler(this.CHECKDAILY_CheckedChanged);
            // 
            // lblqty
            // 
            this.lblqty.AutoSize = true;
            this.lblqty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblqty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lblqty.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblqty.ForeColor = System.Drawing.Color.Maroon;
            this.lblqty.Location = new System.Drawing.Point(946, 14);
            this.lblqty.Name = "lblqty";
            this.lblqty.Size = new System.Drawing.Size(17, 19);
            this.lblqty.TabIndex = 319;
            this.lblqty.Text = "0";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.DodgerBlue;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(117, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(135, 40);
            this.button1.TabIndex = 307;
            this.button1.Text = "&Export To Excel";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label39
            // 
            this.label39.AutoSize = true;
            this.label39.Location = new System.Drawing.Point(865, 17);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(53, 13);
            this.label39.TabIndex = 318;
            this.label39.Text = "Total Qty:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Cambria", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(436, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(357, 34);
            this.label1.TabIndex = 306;
            this.label1.Text = "PRODUCTION DASH BOARD";
            // 
            // btngeneratebarcode
            // 
            this.btngeneratebarcode.BackColor = System.Drawing.Color.DodgerBlue;
            this.btngeneratebarcode.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btngeneratebarcode.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btngeneratebarcode.ForeColor = System.Drawing.Color.White;
            this.btngeneratebarcode.Location = new System.Drawing.Point(11, 3);
            this.btngeneratebarcode.Name = "btngeneratebarcode";
            this.btngeneratebarcode.Size = new System.Drawing.Size(86, 40);
            this.btngeneratebarcode.TabIndex = 305;
            this.btngeneratebarcode.Text = "&Refresh";
            this.btngeneratebarcode.UseVisualStyleBackColor = false;
            this.btngeneratebarcode.Click += new System.EventHandler(this.btngeneratebarcode_Click);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 100000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // PRODUCTIONDASHBOARD
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1360, 586);
            this.Controls.Add(this.panel1);
            this.Name = "PRODUCTIONDASHBOARD";
            this.Text = "PRODUCTION DASH BOARD";
            this.Load += new System.EventHandler(this.PRODUCTIONDASHBOARD_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvproductiondashboard)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView gvproductiondashboard;
        private System.Windows.Forms.Button btngeneratebarcode;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblqty;
        private System.Windows.Forms.Label label39;
        private System.Windows.Forms.CheckBox CHECKDAILY;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Button button2;
    }
}