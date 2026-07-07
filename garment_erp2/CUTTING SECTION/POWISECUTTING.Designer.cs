namespace garment_erp2.CUTTING_SECTION
{
    partial class POWISECUTTING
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.chkmergepo = new System.Windows.Forms.CheckBox();
            this.button2 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.button1 = new System.Windows.Forms.Button();
            this.chkoperationwiselayqty = new System.Windows.Forms.CheckBox();
            this.CHKDAILYREPORT = new System.Windows.Forms.CheckBox();
            this.btnsearch = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label59 = new System.Windows.Forms.Label();
            this.txtpono = new System.Windows.Forms.TextBox();
            this.pnlView = new System.Windows.Forms.Panel();
            this.gvView = new System.Windows.Forms.DataGridView();
            this.btnClosed = new System.Windows.Forms.Button();
            this.gvlayerwiseqty = new System.Windows.Forms.DataGridView();
            this.dataGridViewCheckBoxColumn3 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.button5 = new System.Windows.Forms.Button();
            this.tlblPriceTotal = new System.Windows.Forms.Label();
            this.tlblSelectedCellsTotal = new System.Windows.Forms.Label();
            this.button6 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.pnlView.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvView)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvlayerwiseqty)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.pnlView);
            this.panel1.Controls.Add(this.button4);
            this.panel1.Controls.Add(this.button3);
            this.panel1.Controls.Add(this.chkmergepo);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.dateTimePicker2);
            this.panel1.Controls.Add(this.dateTimePicker1);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.chkoperationwiselayqty);
            this.panel1.Controls.Add(this.CHKDAILYREPORT);
            this.panel1.Controls.Add(this.btnsearch);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.label59);
            this.panel1.Controls.Add(this.txtpono);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1309, 591);
            this.panel1.TabIndex = 0;
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.CadetBlue;
            this.button4.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button4.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.White;
            this.button4.Location = new System.Drawing.Point(1099, 85);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(200, 36);
            this.button4.TabIndex = 357;
            this.button4.Text = "&LAYERWISE_OUTPUT";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.CadetBlue;
            this.button3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button3.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Location = new System.Drawing.Point(1099, 43);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(200, 36);
            this.button3.TabIndex = 356;
            this.button3.Text = "&Layerwise Cut Qty";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // chkmergepo
            // 
            this.chkmergepo.AutoSize = true;
            this.chkmergepo.Location = new System.Drawing.Point(724, 66);
            this.chkmergepo.Name = "chkmergepo";
            this.chkmergepo.Size = new System.Drawing.Size(92, 17);
            this.chkmergepo.TabIndex = 355;
            this.chkmergepo.Text = "MERGE PO\'S";
            this.chkmergepo.UseVisualStyleBackColor = true;
            this.chkmergepo.CheckedChanged += new System.EventHandler(this.chkmergepo_CheckedChanged);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.button2.Location = new System.Drawing.Point(608, 66);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(102, 29);
            this.button2.TabIndex = 354;
            this.button2.Text = "SEARCH";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkBlue;
            this.label1.Location = new System.Drawing.Point(45, 66);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 29);
            this.label1.TabIndex = 353;
            this.label1.Text = "FROM:";
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Location = new System.Drawing.Point(380, 66);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(200, 20);
            this.dateTimePicker2.TabIndex = 352;
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(154, 66);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 20);
            this.dateTimePicker1.TabIndex = 351;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.CadetBlue;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(1099, 5);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(200, 36);
            this.button1.TabIndex = 349;
            this.button1.Text = "&CUTTING REPORT";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // chkoperationwiselayqty
            // 
            this.chkoperationwiselayqty.AutoSize = true;
            this.chkoperationwiselayqty.Location = new System.Drawing.Point(724, 12);
            this.chkoperationwiselayqty.Name = "chkoperationwiselayqty";
            this.chkoperationwiselayqty.Size = new System.Drawing.Size(228, 17);
            this.chkoperationwiselayqty.TabIndex = 348;
            this.chkoperationwiselayqty.Text = "LAYER WISE OPERATION ALLOCATION";
            this.chkoperationwiselayqty.UseVisualStyleBackColor = true;
            this.chkoperationwiselayqty.CheckedChanged += new System.EventHandler(this.chkoperationwiselayqty_CheckedChanged);
            // 
            // CHKDAILYREPORT
            // 
            this.CHKDAILYREPORT.AutoSize = true;
            this.CHKDAILYREPORT.Location = new System.Drawing.Point(608, 11);
            this.CHKDAILYREPORT.Name = "CHKDAILYREPORT";
            this.CHKDAILYREPORT.Size = new System.Drawing.Size(105, 17);
            this.CHKDAILYREPORT.TabIndex = 347;
            this.CHKDAILYREPORT.Text = "DAILY REPORT";
            this.CHKDAILYREPORT.UseVisualStyleBackColor = true;
            this.CHKDAILYREPORT.CheckedChanged += new System.EventHandler(this.CHKDAILYREPORT_CheckedChanged);
            // 
            // btnsearch
            // 
            this.btnsearch.BackColor = System.Drawing.Color.CadetBlue;
            this.btnsearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsearch.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearch.ForeColor = System.Drawing.Color.White;
            this.btnsearch.Location = new System.Drawing.Point(380, 11);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(200, 36);
            this.btnsearch.TabIndex = 346;
            this.btnsearch.Text = "&Print";
            this.btnsearch.UseVisualStyleBackColor = false;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.Location = new System.Drawing.Point(50, 129);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1248, 405);
            this.dataGridView1.TabIndex = 345;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick_1);
            this.dataGridView1.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.dataGridView1_RowPostPaint);
            this.dataGridView1.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.dataGridView1_RowPrePaint);
            // 
            // label59
            // 
            this.label59.AutoSize = true;
            this.label59.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label59.ForeColor = System.Drawing.Color.DarkBlue;
            this.label59.Location = new System.Drawing.Point(45, 11);
            this.label59.Name = "label59";
            this.label59.Size = new System.Drawing.Size(103, 29);
            this.label59.TabIndex = 344;
            this.label59.Text = "PO NO:";
            // 
            // txtpono
            // 
            this.txtpono.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.txtpono.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpono.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtpono.Location = new System.Drawing.Point(154, 11);
            this.txtpono.Name = "txtpono";
            this.txtpono.Size = new System.Drawing.Size(200, 37);
            this.txtpono.TabIndex = 343;
            this.txtpono.TextChanged += new System.EventHandler(this.txtpono_TextChanged);
            this.txtpono.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtpono_KeyDown);
            // 
            // pnlView
            // 
            this.pnlView.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.pnlView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlView.Controls.Add(this.button6);
            this.pnlView.Controls.Add(this.tlblPriceTotal);
            this.pnlView.Controls.Add(this.tlblSelectedCellsTotal);
            this.pnlView.Controls.Add(this.button5);
            this.pnlView.Controls.Add(this.gvlayerwiseqty);
            this.pnlView.Controls.Add(this.btnClosed);
            this.pnlView.Controls.Add(this.gvView);
            this.pnlView.Location = new System.Drawing.Point(36, 148);
            this.pnlView.Name = "pnlView";
            this.pnlView.Size = new System.Drawing.Size(1263, 438);
            this.pnlView.TabIndex = 358;
            this.pnlView.Visible = false;
            // 
            // gvView
            // 
            this.gvView.AllowUserToAddRows = false;
            this.gvView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvView.DefaultCellStyle = dataGridViewCellStyle1;
            this.gvView.Location = new System.Drawing.Point(6, 35);
            this.gvView.Name = "gvView";
            this.gvView.Size = new System.Drawing.Size(1005, 393);
            this.gvView.TabIndex = 346;
            this.gvView.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvView_RowPostPaint);
            this.gvView.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.gvView_RowPrePaint);
            this.gvView.SelectionChanged += new System.EventHandler(this.gvView_SelectionChanged);
            // 
            // btnClosed
            // 
            this.btnClosed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.btnClosed.Location = new System.Drawing.Point(910, 4);
            this.btnClosed.Name = "btnClosed";
            this.btnClosed.Size = new System.Drawing.Size(102, 29);
            this.btnClosed.TabIndex = 355;
            this.btnClosed.Text = "&Closed";
            this.btnClosed.UseVisualStyleBackColor = false;
            this.btnClosed.Click += new System.EventHandler(this.btnClosed_Click);
            // 
            // gvlayerwiseqty
            // 
            this.gvlayerwiseqty.AllowUserToAddRows = false;
            this.gvlayerwiseqty.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvlayerwiseqty.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewCheckBoxColumn3});
            this.gvlayerwiseqty.Location = new System.Drawing.Point(1015, 35);
            this.gvlayerwiseqty.Name = "gvlayerwiseqty";
            this.gvlayerwiseqty.Size = new System.Drawing.Size(243, 370);
            this.gvlayerwiseqty.TabIndex = 356;
            this.gvlayerwiseqty.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvlayerwiseqty_RowPostPaint);
            this.gvlayerwiseqty.SelectionChanged += new System.EventHandler(this.gvlayerwiseqty_SelectionChanged);
            // 
            // dataGridViewCheckBoxColumn3
            // 
            this.dataGridViewCheckBoxColumn3.HeaderText = "SELECT";
            this.dataGridViewCheckBoxColumn3.Name = "dataGridViewCheckBoxColumn3";
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.button5.Location = new System.Drawing.Point(1015, 405);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(243, 29);
            this.button5.TabIndex = 357;
            this.button5.Text = "&Filter Layers";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // tlblPriceTotal
            // 
            this.tlblPriceTotal.AutoSize = true;
            this.tlblPriceTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tlblPriceTotal.ForeColor = System.Drawing.Color.Red;
            this.tlblPriceTotal.Location = new System.Drawing.Point(204, 12);
            this.tlblPriceTotal.Name = "tlblPriceTotal";
            this.tlblPriceTotal.Size = new System.Drawing.Size(41, 13);
            this.tlblPriceTotal.TabIndex = 358;
            this.tlblPriceTotal.Text = "label1";
            // 
            // tlblSelectedCellsTotal
            // 
            this.tlblSelectedCellsTotal.AutoSize = true;
            this.tlblSelectedCellsTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tlblSelectedCellsTotal.ForeColor = System.Drawing.Color.Red;
            this.tlblSelectedCellsTotal.Location = new System.Drawing.Point(425, 12);
            this.tlblSelectedCellsTotal.Name = "tlblSelectedCellsTotal";
            this.tlblSelectedCellsTotal.Size = new System.Drawing.Size(41, 13);
            this.tlblSelectedCellsTotal.TabIndex = 359;
            this.tlblSelectedCellsTotal.Text = "label1";
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.Color.CadetBlue;
            this.button6.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button6.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button6.ForeColor = System.Drawing.Color.White;
            this.button6.Location = new System.Drawing.Point(1018, 0);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(200, 36);
            this.button6.TabIndex = 360;
            this.button6.Text = "&Layerwise Cut Qty";
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // POWISECUTTING
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1309, 591);
            this.Controls.Add(this.panel1);
            this.Name = "POWISECUTTING";
            this.Text = "POWISECUTTING";
            this.Load += new System.EventHandler(this.POWISECUTTING_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.pnlView.ResumeLayout(false);
            this.pnlView.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvView)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvlayerwiseqty)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label59;
        private System.Windows.Forms.TextBox txtpono;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.CheckBox CHKDAILYREPORT;
        private System.Windows.Forms.CheckBox chkoperationwiselayqty;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.CheckBox chkmergepo;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Panel pnlView;
        private System.Windows.Forms.DataGridView gvView;
        private System.Windows.Forms.Button btnClosed;
        private System.Windows.Forms.DataGridView gvlayerwiseqty;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn3;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Label tlblPriceTotal;
        private System.Windows.Forms.Label tlblSelectedCellsTotal;
        private System.Windows.Forms.Button button6;
    }
}