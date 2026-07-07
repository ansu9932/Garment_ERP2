namespace garment_erp2.IMPORT_DEPT
{
    partial class ToBeArrivalGoods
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnlview = new System.Windows.Forms.Panel();
            this.ddlshipmode = new System.Windows.Forms.ComboBox();
            this.txtCharges = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.chkAddnew = new System.Windows.Forms.CheckBox();
            this.pnlagent = new System.Windows.Forms.Panel();
            this.btnAddAgent = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.txtagentname = new System.Windows.Forms.TextBox();
            this.txtcontainervolumns = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.ddlconntainertype = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.ddlAgentName = new System.Windows.Forms.ComboBox();
            this.dtpETAdate = new System.Windows.Forms.DateTimePicker();
            this.btnGenerateJOBID = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btnClosed = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtContainerNo = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.gvfabricorder = new System.Windows.Forms.DataGridView();
            this.CHKSELECT = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.button1 = new System.Windows.Forms.Button();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.button4 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.pnlview.SuspendLayout();
            this.pnlagent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvfabricorder)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.AliceBlue;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.button4);
            this.panel1.Controls.Add(this.pnlview);
            this.panel1.Controls.Add(this.button3);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.gvfabricorder);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1362, 624);
            this.panel1.TabIndex = 3;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // pnlview
            // 
            this.pnlview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.pnlview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlview.Controls.Add(this.ddlshipmode);
            this.pnlview.Controls.Add(this.txtCharges);
            this.pnlview.Controls.Add(this.label8);
            this.pnlview.Controls.Add(this.chkAddnew);
            this.pnlview.Controls.Add(this.pnlagent);
            this.pnlview.Controls.Add(this.txtcontainervolumns);
            this.pnlview.Controls.Add(this.label6);
            this.pnlview.Controls.Add(this.ddlconntainertype);
            this.pnlview.Controls.Add(this.label5);
            this.pnlview.Controls.Add(this.label1);
            this.pnlview.Controls.Add(this.ddlAgentName);
            this.pnlview.Controls.Add(this.dtpETAdate);
            this.pnlview.Controls.Add(this.btnGenerateJOBID);
            this.pnlview.Controls.Add(this.label2);
            this.pnlview.Controls.Add(this.btnClosed);
            this.pnlview.Controls.Add(this.label3);
            this.pnlview.Controls.Add(this.txtContainerNo);
            this.pnlview.Controls.Add(this.label4);
            this.pnlview.Location = new System.Drawing.Point(180, 141);
            this.pnlview.Name = "pnlview";
            this.pnlview.Size = new System.Drawing.Size(1060, 385);
            this.pnlview.TabIndex = 364;
            this.pnlview.Visible = false;
            this.pnlview.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlview_Paint);
            // 
            // ddlshipmode
            // 
            this.ddlshipmode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlshipmode.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlshipmode.FormattingEnabled = true;
            this.ddlshipmode.Items.AddRange(new object[] {
            "SEA",
            "AIR",
            "ROAD",
            "COURIER"});
            this.ddlshipmode.Location = new System.Drawing.Point(618, 237);
            this.ddlshipmode.Name = "ddlshipmode";
            this.ddlshipmode.Size = new System.Drawing.Size(380, 33);
            this.ddlshipmode.TabIndex = 383;
            // 
            // txtCharges
            // 
            this.txtCharges.BackColor = System.Drawing.Color.White;
            this.txtCharges.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCharges.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCharges.Location = new System.Drawing.Point(258, 274);
            this.txtCharges.Name = "txtCharges";
            this.txtCharges.Size = new System.Drawing.Size(353, 37);
            this.txtCharges.TabIndex = 382;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.DarkBlue;
            this.label8.Location = new System.Drawing.Point(15, 276);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(150, 29);
            this.label8.TabIndex = 381;
            this.label8.Text = "CHARGES :";
            // 
            // chkAddnew
            // 
            this.chkAddnew.AutoSize = true;
            this.chkAddnew.Location = new System.Drawing.Point(618, 26);
            this.chkAddnew.Name = "chkAddnew";
            this.chkAddnew.Size = new System.Drawing.Size(101, 17);
            this.chkAddnew.TabIndex = 380;
            this.chkAddnew.Text = "Add New Agent";
            this.chkAddnew.UseVisualStyleBackColor = true;
            this.chkAddnew.CheckedChanged += new System.EventHandler(this.chkAddnew_CheckedChanged);
            // 
            // pnlagent
            // 
            this.pnlagent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.pnlagent.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.pnlagent.Controls.Add(this.btnAddAgent);
            this.pnlagent.Controls.Add(this.label7);
            this.pnlagent.Controls.Add(this.txtagentname);
            this.pnlagent.Location = new System.Drawing.Point(618, 49);
            this.pnlagent.Name = "pnlagent";
            this.pnlagent.Size = new System.Drawing.Size(405, 172);
            this.pnlagent.TabIndex = 379;
            this.pnlagent.Visible = false;
            // 
            // btnAddAgent
            // 
            this.btnAddAgent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnAddAgent.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAddAgent.Font = new System.Drawing.Font("Calibri", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddAgent.Location = new System.Drawing.Point(46, 107);
            this.btnAddAgent.Margin = new System.Windows.Forms.Padding(4);
            this.btnAddAgent.Name = "btnAddAgent";
            this.btnAddAgent.Size = new System.Drawing.Size(332, 37);
            this.btnAddAgent.TabIndex = 366;
            this.btnAddAgent.Text = "Add &New Agent ";
            this.btnAddAgent.UseVisualStyleBackColor = false;
            this.btnAddAgent.Click += new System.EventHandler(this.btnAddAgent_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.DarkBlue;
            this.label7.Location = new System.Drawing.Point(41, 6);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(223, 29);
            this.label7.TabIndex = 351;
            this.label7.Text = "Add Agent Name :";
            // 
            // txtagentname
            // 
            this.txtagentname.BackColor = System.Drawing.Color.White;
            this.txtagentname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtagentname.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtagentname.Location = new System.Drawing.Point(46, 46);
            this.txtagentname.Name = "txtagentname";
            this.txtagentname.Size = new System.Drawing.Size(332, 37);
            this.txtagentname.TabIndex = 350;
            // 
            // txtcontainervolumns
            // 
            this.txtcontainervolumns.BackColor = System.Drawing.Color.White;
            this.txtcontainervolumns.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcontainervolumns.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcontainervolumns.Location = new System.Drawing.Point(258, 184);
            this.txtcontainervolumns.Name = "txtcontainervolumns";
            this.txtcontainervolumns.Size = new System.Drawing.Size(353, 37);
            this.txtcontainervolumns.TabIndex = 377;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.DarkBlue;
            this.label6.Location = new System.Drawing.Point(15, 186);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(227, 29);
            this.label6.TabIndex = 376;
            this.label6.Text = "Container Volumn:";
            // 
            // ddlconntainertype
            // 
            this.ddlconntainertype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlconntainertype.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlconntainertype.FormattingEnabled = true;
            this.ddlconntainertype.Items.AddRange(new object[] {
            "FCL",
            "LCL"});
            this.ddlconntainertype.Location = new System.Drawing.Point(258, 131);
            this.ddlconntainertype.Name = "ddlconntainertype";
            this.ddlconntainertype.Size = new System.Drawing.Size(353, 33);
            this.ddlconntainertype.TabIndex = 375;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.DarkBlue;
            this.label5.Location = new System.Drawing.Point(15, 131);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(192, 29);
            this.label5.TabIndex = 374;
            this.label5.Text = "ContainerType:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkBlue;
            this.label1.Location = new System.Drawing.Point(15, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(202, 29);
            this.label1.TabIndex = 372;
            this.label1.Text = "AGENT NAME ::";
            // 
            // ddlAgentName
            // 
            this.ddlAgentName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlAgentName.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlAgentName.FormattingEnabled = true;
            this.ddlAgentName.Location = new System.Drawing.Point(258, 23);
            this.ddlAgentName.Name = "ddlAgentName";
            this.ddlAgentName.Size = new System.Drawing.Size(353, 33);
            this.ddlAgentName.TabIndex = 371;
            // 
            // dtpETAdate
            // 
            this.dtpETAdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpETAdate.Location = new System.Drawing.Point(258, 237);
            this.dtpETAdate.Name = "dtpETAdate";
            this.dtpETAdate.Size = new System.Drawing.Size(353, 30);
            this.dtpETAdate.TabIndex = 370;
            // 
            // btnGenerateJOBID
            // 
            this.btnGenerateJOBID.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnGenerateJOBID.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnGenerateJOBID.Font = new System.Drawing.Font("Calibri", 25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerateJOBID.Location = new System.Drawing.Point(258, 320);
            this.btnGenerateJOBID.Margin = new System.Windows.Forms.Padding(4);
            this.btnGenerateJOBID.Name = "btnGenerateJOBID";
            this.btnGenerateJOBID.Size = new System.Drawing.Size(800, 64);
            this.btnGenerateJOBID.TabIndex = 363;
            this.btnGenerateJOBID.Text = "&Generate JOB ID";
            this.btnGenerateJOBID.UseVisualStyleBackColor = false;
            this.btnGenerateJOBID.Click += new System.EventHandler(this.btnGenerateJOBID_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkBlue;
            this.label2.Location = new System.Drawing.Point(15, 237);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(152, 29);
            this.label2.TabIndex = 369;
            this.label2.Text = "ETA DATE :";
            // 
            // btnClosed
            // 
            this.btnClosed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnClosed.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClosed.Font = new System.Drawing.Font("Calibri", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClosed.Location = new System.Drawing.Point(918, 0);
            this.btnClosed.Margin = new System.Windows.Forms.Padding(4);
            this.btnClosed.Name = "btnClosed";
            this.btnClosed.Size = new System.Drawing.Size(140, 37);
            this.btnClosed.TabIndex = 365;
            this.btnClosed.Text = "&CLOSED";
            this.btnClosed.UseVisualStyleBackColor = false;
            this.btnClosed.Click += new System.EventHandler(this.btnClosed_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.DarkBlue;
            this.label3.Location = new System.Drawing.Point(15, 76);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(179, 29);
            this.label3.TabIndex = 349;
            this.label3.Text = "Container NO:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // txtContainerNo
            // 
            this.txtContainerNo.BackColor = System.Drawing.Color.White;
            this.txtContainerNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtContainerNo.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtContainerNo.Location = new System.Drawing.Point(258, 75);
            this.txtContainerNo.Name = "txtContainerNo";
            this.txtContainerNo.Size = new System.Drawing.Size(353, 37);
            this.txtContainerNo.TabIndex = 348;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(17, 45);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(0, 13);
            this.label4.TabIndex = 2;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button3.Font = new System.Drawing.Font("Calibri", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(25, 75);
            this.button3.Margin = new System.Windows.Forms.Padding(4);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(222, 37);
            this.button3.TabIndex = 366;
            this.button3.Text = "Goods Shipping To India";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button2.Font = new System.Drawing.Font("Calibri", 25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(792, 6);
            this.button2.Margin = new System.Windows.Forms.Padding(4);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(564, 55);
            this.button2.TabIndex = 365;
            this.button2.Text = "&BACK";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // gvfabricorder
            // 
            this.gvfabricorder.AllowUserToAddRows = false;
            this.gvfabricorder.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvfabricorder.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.CHKSELECT});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvfabricorder.DefaultCellStyle = dataGridViewCellStyle3;
            this.gvfabricorder.Location = new System.Drawing.Point(25, 119);
            this.gvfabricorder.Name = "gvfabricorder";
            this.gvfabricorder.Size = new System.Drawing.Size(1332, 460);
            this.gvfabricorder.TabIndex = 349;
            this.gvfabricorder.CurrentCellDirtyStateChanged += new System.EventHandler(this.gvfabricorder_CurrentCellDirtyStateChanged);
            this.gvfabricorder.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvfabricorder_RowPostPaint);
            // 
            // CHKSELECT
            // 
            this.CHKSELECT.Frozen = true;
            this.CHKSELECT.HeaderText = "SELECT";
            this.CHKSELECT.Name = "CHKSELECT";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Calibri", 25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(25, 6);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(564, 55);
            this.button1.TabIndex = 362;
            this.button1.Text = "Ready To Generate JOBID";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.Frozen = true;
            this.dataGridViewCheckBoxColumn1.HeaderText = "SELECT";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button4.Font = new System.Drawing.Font("Calibri", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Location = new System.Drawing.Point(273, 75);
            this.button4.Margin = new System.Windows.Forms.Padding(4);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(289, 37);
            this.button4.TabIndex = 367;
            this.button4.Text = "Dispatch Through Courier";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // ToBeArrivalGoods
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1362, 624);
            this.Controls.Add(this.panel1);
            this.Name = "ToBeArrivalGoods";
            this.Text = "ToBeArrivalGoods";
            this.Load += new System.EventHandler(this.ToBeArrivalGoods_Load);
            this.panel1.ResumeLayout(false);
            this.pnlview.ResumeLayout(false);
            this.pnlview.PerformLayout();
            this.pnlagent.ResumeLayout(false);
            this.pnlagent.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvfabricorder)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView gvfabricorder;
        private System.Windows.Forms.Button btnGenerateJOBID;
        private System.Windows.Forms.Panel pnlview;
        private System.Windows.Forms.DateTimePicker dtpETAdate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnClosed;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtContainerNo;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox ddlAgentName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtcontainervolumns;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox ddlconntainertype;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridViewCheckBoxColumn CHKSELECT;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Panel pnlagent;
        private System.Windows.Forms.Button btnAddAgent;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtagentname;
        private System.Windows.Forms.CheckBox chkAddnew;
        private System.Windows.Forms.TextBox txtCharges;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox ddlshipmode;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
    }
}