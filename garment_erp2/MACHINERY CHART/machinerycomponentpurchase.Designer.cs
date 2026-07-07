namespace garment_erp2.MACHINERY_CHART
{
    partial class machinerycomponentpurchase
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
            this.btnpurchasegoods = new System.Windows.Forms.Button();
            this.ddlbrandtype_pur = new System.Windows.Forms.ComboBox();
            this.ddlbrand_pur = new System.Windows.Forms.ComboBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this.txtsize = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.btnmachinesize = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btnaddcm = new System.Windows.Forms.Button();
            this.txtcomponent = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.PNLADDCOMPONENT = new System.Windows.Forms.Panel();
            this.btnaddcomponent = new System.Windows.Forms.Button();
            this.txtref = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.ddlsize = new System.Windows.Forms.ComboBox();
            this.ddlref = new System.Windows.Forms.ComboBox();
            this.LBLmachineunitno = new System.Windows.Forms.Label();
            this.LBLmachinetypeid = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.gvpurchasecomponent = new System.Windows.Forms.DataGridView();
            this.btnpurchase = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.ddlcurrency = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.ddlcomponent = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.ddlsuppliername = new System.Windows.Forms.ComboBox();
            this.txtpurqty = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtunitprice = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            this.PNLADDCOMPONENT.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvpurchasecomponent)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.PowderBlue;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btnpurchasegoods);
            this.panel1.Controls.Add(this.ddlbrandtype_pur);
            this.panel1.Controls.Add(this.ddlbrand_pur);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.PNLADDCOMPONENT);
            this.panel1.Controls.Add(this.ddlsize);
            this.panel1.Controls.Add(this.ddlref);
            this.panel1.Controls.Add(this.LBLmachineunitno);
            this.panel1.Controls.Add(this.LBLmachinetypeid);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.gvpurchasecomponent);
            this.panel1.Controls.Add(this.btnpurchase);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.ddlcurrency);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.ddlcomponent);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.ddlsuppliername);
            this.panel1.Controls.Add(this.txtpurqty);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txtunitprice);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1304, 621);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btnpurchasegoods
            // 
            this.btnpurchasegoods.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnpurchasegoods.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnpurchasegoods.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnpurchasegoods.ForeColor = System.Drawing.Color.Black;
            this.btnpurchasegoods.Location = new System.Drawing.Point(680, 368);
            this.btnpurchasegoods.Name = "btnpurchasegoods";
            this.btnpurchasegoods.Size = new System.Drawing.Size(306, 84);
            this.btnpurchasegoods.TabIndex = 354;
            this.btnpurchasegoods.Text = "&Generate Purchase Order";
            this.btnpurchasegoods.UseVisualStyleBackColor = false;
            this.btnpurchasegoods.Click += new System.EventHandler(this.btnpurchasegoods_Click);
            // 
            // ddlbrandtype_pur
            // 
            this.ddlbrandtype_pur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlbrandtype_pur.Enabled = false;
            this.ddlbrandtype_pur.Font = new System.Drawing.Font("Verdana", 10F);
            this.ddlbrandtype_pur.FormattingEnabled = true;
            this.ddlbrandtype_pur.Location = new System.Drawing.Point(201, 137);
            this.ddlbrandtype_pur.Name = "ddlbrandtype_pur";
            this.ddlbrandtype_pur.Size = new System.Drawing.Size(390, 24);
            this.ddlbrandtype_pur.TabIndex = 353;
            this.ddlbrandtype_pur.SelectedIndexChanged += new System.EventHandler(this.ddlbrandtype_pur_SelectedIndexChanged);
            // 
            // ddlbrand_pur
            // 
            this.ddlbrand_pur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlbrand_pur.Enabled = false;
            this.ddlbrand_pur.Font = new System.Drawing.Font("Verdana", 10F);
            this.ddlbrand_pur.FormattingEnabled = true;
            this.ddlbrand_pur.Location = new System.Drawing.Point(201, 90);
            this.ddlbrand_pur.Name = "ddlbrand_pur";
            this.ddlbrand_pur.Size = new System.Drawing.Size(390, 24);
            this.ddlbrand_pur.TabIndex = 351;
            this.ddlbrand_pur.SelectedIndexChanged += new System.EventHandler(this.ddlbrand_pur_SelectedIndexChanged);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel3.Controls.Add(this.txtsize);
            this.panel3.Controls.Add(this.label13);
            this.panel3.Controls.Add(this.btnmachinesize);
            this.panel3.Location = new System.Drawing.Point(680, 229);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(611, 54);
            this.panel3.TabIndex = 349;
            // 
            // txtsize
            // 
            this.txtsize.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtsize.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtsize.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsize.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtsize.Location = new System.Drawing.Point(130, 14);
            this.txtsize.Name = "txtsize";
            this.txtsize.Size = new System.Drawing.Size(311, 22);
            this.txtsize.TabIndex = 350;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(15, 13);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(56, 22);
            this.label13.TabIndex = 349;
            this.label13.Text = "SIZE :";
            // 
            // btnmachinesize
            // 
            this.btnmachinesize.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnmachinesize.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnmachinesize.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnmachinesize.ForeColor = System.Drawing.Color.Black;
            this.btnmachinesize.Location = new System.Drawing.Point(447, 14);
            this.btnmachinesize.Name = "btnmachinesize";
            this.btnmachinesize.Size = new System.Drawing.Size(101, 33);
            this.btnmachinesize.TabIndex = 347;
            this.btnmachinesize.Text = "&Add";
            this.btnmachinesize.UseVisualStyleBackColor = false;
            this.btnmachinesize.Click += new System.EventHandler(this.btnmachinesize_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.btnaddcm);
            this.panel2.Controls.Add(this.txtcomponent);
            this.panel2.Controls.Add(this.label16);
            this.panel2.Location = new System.Drawing.Point(680, 90);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(611, 50);
            this.panel2.TabIndex = 342;
            // 
            // btnaddcm
            // 
            this.btnaddcm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnaddcm.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnaddcm.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnaddcm.ForeColor = System.Drawing.Color.Black;
            this.btnaddcm.Location = new System.Drawing.Point(445, 3);
            this.btnaddcm.Name = "btnaddcm";
            this.btnaddcm.Size = new System.Drawing.Size(107, 38);
            this.btnaddcm.TabIndex = 347;
            this.btnaddcm.Text = "&Add";
            this.btnaddcm.UseVisualStyleBackColor = false;
            this.btnaddcm.Click += new System.EventHandler(this.btnaddcm_Click);
            // 
            // txtcomponent
            // 
            this.txtcomponent.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtcomponent.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtcomponent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcomponent.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcomponent.Location = new System.Drawing.Point(132, 12);
            this.txtcomponent.Name = "txtcomponent";
            this.txtcomponent.Size = new System.Drawing.Size(309, 22);
            this.txtcomponent.TabIndex = 342;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(15, 12);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(111, 22);
            this.label16.TabIndex = 342;
            this.label16.Text = "COMPONENT";
            // 
            // PNLADDCOMPONENT
            // 
            this.PNLADDCOMPONENT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.PNLADDCOMPONENT.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.PNLADDCOMPONENT.Controls.Add(this.btnaddcomponent);
            this.PNLADDCOMPONENT.Controls.Add(this.txtref);
            this.PNLADDCOMPONENT.Controls.Add(this.label12);
            this.PNLADDCOMPONENT.Location = new System.Drawing.Point(680, 156);
            this.PNLADDCOMPONENT.Name = "PNLADDCOMPONENT";
            this.PNLADDCOMPONENT.Size = new System.Drawing.Size(611, 54);
            this.PNLADDCOMPONENT.TabIndex = 340;
            // 
            // btnaddcomponent
            // 
            this.btnaddcomponent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnaddcomponent.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnaddcomponent.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnaddcomponent.ForeColor = System.Drawing.Color.Black;
            this.btnaddcomponent.Location = new System.Drawing.Point(447, 14);
            this.btnaddcomponent.Name = "btnaddcomponent";
            this.btnaddcomponent.Size = new System.Drawing.Size(101, 33);
            this.btnaddcomponent.TabIndex = 347;
            this.btnaddcomponent.Text = "&Add";
            this.btnaddcomponent.UseVisualStyleBackColor = false;
            this.btnaddcomponent.Click += new System.EventHandler(this.btnaddcomponent_Click);
            // 
            // txtref
            // 
            this.txtref.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtref.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtref.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtref.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtref.Location = new System.Drawing.Point(130, 15);
            this.txtref.Name = "txtref";
            this.txtref.Size = new System.Drawing.Size(311, 22);
            this.txtref.TabIndex = 344;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(15, 15);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(52, 22);
            this.label12.TabIndex = 343;
            this.label12.Text = "REF :";
            // 
            // ddlsize
            // 
            this.ddlsize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlsize.Font = new System.Drawing.Font("Verdana", 10F);
            this.ddlsize.FormattingEnabled = true;
            this.ddlsize.Location = new System.Drawing.Point(446, 228);
            this.ddlsize.Name = "ddlsize";
            this.ddlsize.Size = new System.Drawing.Size(145, 24);
            this.ddlsize.TabIndex = 339;
            // 
            // ddlref
            // 
            this.ddlref.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlref.Font = new System.Drawing.Font("Verdana", 10F);
            this.ddlref.FormattingEnabled = true;
            this.ddlref.Location = new System.Drawing.Point(201, 227);
            this.ddlref.Name = "ddlref";
            this.ddlref.Size = new System.Drawing.Size(161, 24);
            this.ddlref.TabIndex = 338;
            // 
            // LBLmachineunitno
            // 
            this.LBLmachineunitno.AutoSize = true;
            this.LBLmachineunitno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LBLmachineunitno.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLmachineunitno.Location = new System.Drawing.Point(201, 8);
            this.LBLmachineunitno.Name = "LBLmachineunitno";
            this.LBLmachineunitno.Size = new System.Drawing.Size(20, 22);
            this.LBLmachineunitno.TabIndex = 337;
            this.LBLmachineunitno.Text = "0";
            this.LBLmachineunitno.Visible = false;
            // 
            // LBLmachinetypeid
            // 
            this.LBLmachinetypeid.AutoSize = true;
            this.LBLmachinetypeid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LBLmachinetypeid.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLmachinetypeid.Location = new System.Drawing.Point(25, 8);
            this.LBLmachinetypeid.Name = "LBLmachinetypeid";
            this.LBLmachinetypeid.Size = new System.Drawing.Size(20, 22);
            this.LBLmachinetypeid.TabIndex = 336;
            this.LBLmachinetypeid.Text = "0";
            this.LBLmachinetypeid.Visible = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(379, 230);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(56, 22);
            this.label10.TabIndex = 334;
            this.label10.Text = "SIZE :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label9.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(25, 231);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(59, 20);
            this.label9.TabIndex = 332;
            this.label9.Text = "REF : ";
            // 
            // gvpurchasecomponent
            // 
            this.gvpurchasecomponent.AllowUserToAddRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvpurchasecomponent.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gvpurchasecomponent.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvpurchasecomponent.DefaultCellStyle = dataGridViewCellStyle2;
            this.gvpurchasecomponent.Location = new System.Drawing.Point(201, 458);
            this.gvpurchasecomponent.Name = "gvpurchasecomponent";
            this.gvpurchasecomponent.ReadOnly = true;
            this.gvpurchasecomponent.Size = new System.Drawing.Size(1090, 150);
            this.gvpurchasecomponent.TabIndex = 331;
            // 
            // btnpurchase
            // 
            this.btnpurchase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnpurchase.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnpurchase.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnpurchase.ForeColor = System.Drawing.Color.Black;
            this.btnpurchase.Location = new System.Drawing.Point(201, 408);
            this.btnpurchase.Name = "btnpurchase";
            this.btnpurchase.Size = new System.Drawing.Size(139, 44);
            this.btnpurchase.TabIndex = 330;
            this.btnpurchase.Text = "&Submit";
            this.btnpurchase.UseVisualStyleBackColor = false;
            this.btnpurchase.Click += new System.EventHandler(this.btnpurchase_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label8.Font = new System.Drawing.Font("Calibri", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Blue;
            this.label8.Location = new System.Drawing.Point(446, 8);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(526, 35);
            this.label8.TabIndex = 329;
            this.label8.Text = "PURCHASE ORDER MACHINERY COMPONENT ";
            // 
            // ddlcurrency
            // 
            this.ddlcurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlcurrency.Font = new System.Drawing.Font("Verdana", 10F);
            this.ddlcurrency.FormattingEnabled = true;
            this.ddlcurrency.Location = new System.Drawing.Point(484, 368);
            this.ddlcurrency.Name = "ddlcurrency";
            this.ddlcurrency.Size = new System.Drawing.Size(107, 24);
            this.ddlcurrency.TabIndex = 326;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(368, 368);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(110, 22);
            this.label7.TabIndex = 325;
            this.label7.Text = "CURRENCY :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(25, 279);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(154, 20);
            this.label5.TabIndex = 324;
            this.label5.Text = "SUPPLIER NAME :";
            // 
            // ddlcomponent
            // 
            this.ddlcomponent.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlcomponent.Font = new System.Drawing.Font("Verdana", 10F);
            this.ddlcomponent.FormattingEnabled = true;
            this.ddlcomponent.Location = new System.Drawing.Point(201, 186);
            this.ddlcomponent.Name = "ddlcomponent";
            this.ddlcomponent.Size = new System.Drawing.Size(390, 24);
            this.ddlcomponent.TabIndex = 323;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(25, 186);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(127, 20);
            this.label4.TabIndex = 322;
            this.label4.Text = "COMPONENT :";
            // 
            // ddlsuppliername
            // 
            this.ddlsuppliername.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlsuppliername.Font = new System.Drawing.Font("Verdana", 10F);
            this.ddlsuppliername.FormattingEnabled = true;
            this.ddlsuppliername.Location = new System.Drawing.Point(201, 279);
            this.ddlsuppliername.Name = "ddlsuppliername";
            this.ddlsuppliername.Size = new System.Drawing.Size(390, 24);
            this.ddlsuppliername.TabIndex = 321;
            // 
            // txtpurqty
            // 
            this.txtpurqty.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtpurqty.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtpurqty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpurqty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtpurqty.Location = new System.Drawing.Point(201, 327);
            this.txtpurqty.Name = "txtpurqty";
            this.txtpurqty.Size = new System.Drawing.Size(139, 22);
            this.txtpurqty.TabIndex = 320;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(24, 327);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(47, 22);
            this.label3.TabIndex = 319;
            this.label3.Text = "QTY:";
            // 
            // txtunitprice
            // 
            this.txtunitprice.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtunitprice.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtunitprice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtunitprice.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtunitprice.Location = new System.Drawing.Point(201, 368);
            this.txtunitprice.Name = "txtunitprice";
            this.txtunitprice.Size = new System.Drawing.Size(139, 22);
            this.txtunitprice.TabIndex = 318;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(24, 368);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 20);
            this.label2.TabIndex = 317;
            this.label2.Text = "UNIT PRICE:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(25, 140);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(127, 20);
            this.label1.TabIndex = 316;
            this.label1.Text = "BRAND TYPE :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(25, 90);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(119, 20);
            this.label6.TabIndex = 315;
            this.label6.Text = "BRAND NAME";
            // 
            // machinerycomponentpurchase
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1304, 621);
            this.Controls.Add(this.panel1);
            this.Name = "machinerycomponentpurchase";
            this.Text = "PURCHASE MACHINERY COMPONENT ";
            this.Load += new System.EventHandler(this.machinerycomponentpurchase_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.PNLADDCOMPONENT.ResumeLayout(false);
            this.PNLADDCOMPONENT.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvpurchasecomponent)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtunitprice;
        private System.Windows.Forms.TextBox txtpurqty;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox ddlcomponent;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox ddlsuppliername;
        private System.Windows.Forms.ComboBox ddlcurrency;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnpurchase;
        private System.Windows.Forms.DataGridView gvpurchasecomponent;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label LBLmachineunitno;
        private System.Windows.Forms.Label LBLmachinetypeid;
        private System.Windows.Forms.ComboBox ddlsize;
        private System.Windows.Forms.ComboBox ddlref;
        private System.Windows.Forms.Panel PNLADDCOMPONENT;
        private System.Windows.Forms.Button btnaddcomponent;
        private System.Windows.Forms.TextBox txtref;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnaddcm;
        private System.Windows.Forms.TextBox txtcomponent;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TextBox txtsize;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button btnmachinesize;
        private System.Windows.Forms.ComboBox ddlbrandtype_pur;
        private System.Windows.Forms.ComboBox ddlbrand_pur;
        private System.Windows.Forms.Button btnpurchasegoods;
    }
}