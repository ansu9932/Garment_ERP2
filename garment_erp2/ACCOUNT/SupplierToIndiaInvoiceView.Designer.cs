namespace garment_erp2.ACCOUNT
{
    partial class SupplierToIndiaInvoiceView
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
            this.btnPrint = new System.Windows.Forms.Button();
            this.TXTSEARCHINVOICENO = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.GVSUPPLIERTOINV = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.btnEdit = new System.Windows.Forms.Button();
            this.PNLEDIT = new System.Windows.Forms.Panel();
            this.label32 = new System.Windows.Forms.Label();
            this.ddldeleveryterms = new System.Windows.Forms.ComboBox();
            this.txtblno = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.txtcontainersize = new System.Windows.Forms.TextBox();
            this.txtcontainerno = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.txtawbno = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.dtpinvoiceprintdate = new System.Windows.Forms.DateTimePicker();
            this.label13 = new System.Windows.Forms.Label();
            this.txtvoy = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.txtvessel = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.ddlshipmode = new System.Windows.Forms.ComboBox();
            this.dtpbyseaon = new System.Windows.Forms.DateTimePicker();
            this.ddlportofdestination = new System.Windows.Forms.ComboBox();
            this.ddlportofloading = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.LBLSHIPMODE = new System.Windows.Forms.Label();
            this.ddlhscode = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtremark = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnsave = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVSUPPLIERTOINV)).BeginInit();
            this.PNLEDIT.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.PNLEDIT);
            this.panel1.Controls.Add(this.btnEdit);
            this.panel1.Controls.Add(this.btnPrint);
            this.panel1.Controls.Add(this.TXTSEARCHINVOICENO);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.GVSUPPLIERTOINV);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1311, 618);
            this.panel1.TabIndex = 3;
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Location = new System.Drawing.Point(929, 24);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(185, 38);
            this.btnPrint.TabIndex = 413;
            this.btnPrint.Text = "&PRINT";
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // TXTSEARCHINVOICENO
            // 
            this.TXTSEARCHINVOICENO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTSEARCHINVOICENO.ForeColor = System.Drawing.Color.Blue;
            this.TXTSEARCHINVOICENO.Location = new System.Drawing.Point(14, 42);
            this.TXTSEARCHINVOICENO.Name = "TXTSEARCHINVOICENO";
            this.TXTSEARCHINVOICENO.Size = new System.Drawing.Size(201, 20);
            this.TXTSEARCHINVOICENO.TabIndex = 381;
            this.TXTSEARCHINVOICENO.TextChanged += new System.EventHandler(this.TXTSEARCHINVOICENO_TextChanged);
            this.TXTSEARCHINVOICENO.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TXTSEARCHINVOICENO_KeyDown);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(11, 24);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(89, 15);
            this.label8.TabIndex = 380;
            this.label8.Text = "INVOICE NO:";
            // 
            // GVSUPPLIERTOINV
            // 
            this.GVSUPPLIERTOINV.AllowUserToAddRows = false;
            this.GVSUPPLIERTOINV.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Cambria", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GVSUPPLIERTOINV.DefaultCellStyle = dataGridViewCellStyle3;
            this.GVSUPPLIERTOINV.Location = new System.Drawing.Point(11, 85);
            this.GVSUPPLIERTOINV.Name = "GVSUPPLIERTOINV";
            this.GVSUPPLIERTOINV.Size = new System.Drawing.Size(1328, 615);
            this.GVSUPPLIERTOINV.TabIndex = 101;
            this.GVSUPPLIERTOINV.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GVSUPPLIERTOINV_CellClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(335, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(582, 41);
            this.label1.TabIndex = 1;
            this.label1.Text = "SUPPLIER TO INDAI FCY  INV VIEW";
            // 
            // btnEdit
            // 
            this.btnEdit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdit.Location = new System.Drawing.Point(241, 21);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(88, 38);
            this.btnEdit.TabIndex = 414;
            this.btnEdit.Text = "&Edit";
            this.btnEdit.UseVisualStyleBackColor = false;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // PNLEDIT
            // 
            this.PNLEDIT.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.PNLEDIT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.PNLEDIT.Controls.Add(this.btnsave);
            this.PNLEDIT.Controls.Add(this.dtpinvoiceprintdate);
            this.PNLEDIT.Controls.Add(this.label37);
            this.PNLEDIT.Controls.Add(this.label32);
            this.PNLEDIT.Controls.Add(this.ddldeleveryterms);
            this.PNLEDIT.Controls.Add(this.txtblno);
            this.PNLEDIT.Controls.Add(this.label25);
            this.PNLEDIT.Controls.Add(this.txtcontainersize);
            this.PNLEDIT.Controls.Add(this.txtcontainerno);
            this.PNLEDIT.Controls.Add(this.label17);
            this.PNLEDIT.Controls.Add(this.label16);
            this.PNLEDIT.Controls.Add(this.txtawbno);
            this.PNLEDIT.Controls.Add(this.label22);
            this.PNLEDIT.Controls.Add(this.label13);
            this.PNLEDIT.Controls.Add(this.txtvoy);
            this.PNLEDIT.Controls.Add(this.label19);
            this.PNLEDIT.Controls.Add(this.txtvessel);
            this.PNLEDIT.Controls.Add(this.label18);
            this.PNLEDIT.Controls.Add(this.ddlshipmode);
            this.PNLEDIT.Controls.Add(this.dtpbyseaon);
            this.PNLEDIT.Controls.Add(this.ddlportofdestination);
            this.PNLEDIT.Controls.Add(this.ddlportofloading);
            this.PNLEDIT.Controls.Add(this.label14);
            this.PNLEDIT.Controls.Add(this.label11);
            this.PNLEDIT.Controls.Add(this.LBLSHIPMODE);
            this.PNLEDIT.Controls.Add(this.ddlhscode);
            this.PNLEDIT.Controls.Add(this.label9);
            this.PNLEDIT.Controls.Add(this.txtremark);
            this.PNLEDIT.Controls.Add(this.label7);
            this.PNLEDIT.Location = new System.Drawing.Point(241, 100);
            this.PNLEDIT.Name = "PNLEDIT";
            this.PNLEDIT.Size = new System.Drawing.Size(885, 496);
            this.PNLEDIT.TabIndex = 415;
            this.PNLEDIT.Visible = false;
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label32.Location = new System.Drawing.Point(400, 60);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(134, 15);
            this.label32.TabIndex = 449;
            this.label32.Text = "DELEVERY TERMS:";
            // 
            // ddldeleveryterms
            // 
            this.ddldeleveryterms.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddldeleveryterms.FormattingEnabled = true;
            this.ddldeleveryterms.Items.AddRange(new object[] {
            "FOB",
            "CNF",
            "DDP",
            "EXW",
            "CIF"});
            this.ddldeleveryterms.Location = new System.Drawing.Point(549, 59);
            this.ddldeleveryterms.Name = "ddldeleveryterms";
            this.ddldeleveryterms.Size = new System.Drawing.Size(294, 21);
            this.ddldeleveryterms.TabIndex = 450;
            // 
            // txtblno
            // 
            this.txtblno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtblno.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtblno.Location = new System.Drawing.Point(170, 375);
            this.txtblno.Name = "txtblno";
            this.txtblno.Size = new System.Drawing.Size(195, 21);
            this.txtblno.TabIndex = 448;
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.Location = new System.Drawing.Point(5, 380);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(56, 15);
            this.label25.TabIndex = 447;
            this.label25.Text = "BL NO :";
            // 
            // txtcontainersize
            // 
            this.txtcontainersize.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcontainersize.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcontainersize.Location = new System.Drawing.Point(170, 277);
            this.txtcontainersize.Name = "txtcontainersize";
            this.txtcontainersize.Size = new System.Drawing.Size(195, 21);
            this.txtcontainersize.TabIndex = 439;
            // 
            // txtcontainerno
            // 
            this.txtcontainerno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcontainerno.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtcontainerno.Location = new System.Drawing.Point(170, 248);
            this.txtcontainerno.Name = "txtcontainerno";
            this.txtcontainerno.Size = new System.Drawing.Size(195, 21);
            this.txtcontainerno.TabIndex = 438;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(5, 277);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(45, 15);
            this.label17.TabIndex = 433;
            this.label17.Text = "SIZE :";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(5, 248);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(117, 15);
            this.label16.TabIndex = 431;
            this.label16.Text = "CONTAINER NO :";
            // 
            // txtawbno
            // 
            this.txtawbno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtawbno.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtawbno.Location = new System.Drawing.Point(171, 184);
            this.txtawbno.Name = "txtawbno";
            this.txtawbno.Size = new System.Drawing.Size(194, 21);
            this.txtawbno.TabIndex = 443;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(4, 185);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(60, 15);
            this.label22.TabIndex = 442;
            this.label22.Text = "AWBNO:";
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label37.Location = new System.Drawing.Point(2, 19);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(94, 15);
            this.label37.TabIndex = 384;
            this.label37.Text = "Invoice Date::";
            // 
            // dtpinvoiceprintdate
            // 
            this.dtpinvoiceprintdate.Location = new System.Drawing.Point(169, 15);
            this.dtpinvoiceprintdate.Name = "dtpinvoiceprintdate";
            this.dtpinvoiceprintdate.Size = new System.Drawing.Size(183, 20);
            this.dtpinvoiceprintdate.TabIndex = 384;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(3, 157);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(92, 15);
            this.label13.TabIndex = 440;
            this.label13.Text = "SHIP MODE :";
            // 
            // txtvoy
            // 
            this.txtvoy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtvoy.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtvoy.Location = new System.Drawing.Point(170, 338);
            this.txtvoy.Name = "txtvoy";
            this.txtvoy.Size = new System.Drawing.Size(195, 21);
            this.txtvoy.TabIndex = 437;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(5, 343);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(41, 15);
            this.label19.TabIndex = 436;
            this.label19.Text = "VOY :";
            // 
            // txtvessel
            // 
            this.txtvessel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtvessel.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtvessel.Location = new System.Drawing.Point(170, 305);
            this.txtvessel.Name = "txtvessel";
            this.txtvessel.Size = new System.Drawing.Size(195, 21);
            this.txtvessel.TabIndex = 435;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(5, 310);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(67, 15);
            this.label18.TabIndex = 434;
            this.label18.Text = "VESSEL :";
            // 
            // ddlshipmode
            // 
            this.ddlshipmode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlshipmode.FormattingEnabled = true;
            this.ddlshipmode.Items.AddRange(new object[] {
            "AIR",
            "ROAD",
            "SEA"});
            this.ddlshipmode.Location = new System.Drawing.Point(170, 156);
            this.ddlshipmode.Name = "ddlshipmode";
            this.ddlshipmode.Size = new System.Drawing.Size(195, 21);
            this.ddlshipmode.TabIndex = 432;
            // 
            // dtpbyseaon
            // 
            this.dtpbyseaon.Location = new System.Drawing.Point(170, 60);
            this.dtpbyseaon.Name = "dtpbyseaon";
            this.dtpbyseaon.Size = new System.Drawing.Size(194, 20);
            this.dtpbyseaon.TabIndex = 430;
            // 
            // ddlportofdestination
            // 
            this.ddlportofdestination.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlportofdestination.FormattingEnabled = true;
            this.ddlportofdestination.Location = new System.Drawing.Point(170, 122);
            this.ddlportofdestination.Name = "ddlportofdestination";
            this.ddlportofdestination.Size = new System.Drawing.Size(195, 21);
            this.ddlportofdestination.TabIndex = 429;
            // 
            // ddlportofloading
            // 
            this.ddlportofloading.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlportofloading.FormattingEnabled = true;
            this.ddlportofloading.Location = new System.Drawing.Point(170, 89);
            this.ddlportofloading.Name = "ddlportofloading";
            this.ddlportofloading.Size = new System.Drawing.Size(195, 21);
            this.ddlportofloading.TabIndex = 428;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(3, 123);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(164, 15);
            this.label14.TabIndex = 426;
            this.label14.Text = "PORT OF DESTINATION:";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(3, 89);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(134, 15);
            this.label11.TabIndex = 425;
            this.label11.Text = "PORT OF LOADING:";
            // 
            // LBLSHIPMODE
            // 
            this.LBLSHIPMODE.AutoSize = true;
            this.LBLSHIPMODE.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LBLSHIPMODE.Location = new System.Drawing.Point(3, 64);
            this.LBLSHIPMODE.Name = "LBLSHIPMODE";
            this.LBLSHIPMODE.Size = new System.Drawing.Size(90, 15);
            this.LBLSHIPMODE.TabIndex = 424;
            this.LBLSHIPMODE.Text = "BY SEA ON  :";
            // 
            // ddlhscode
            // 
            this.ddlhscode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlhscode.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlhscode.FormattingEnabled = true;
            this.ddlhscode.Location = new System.Drawing.Point(169, 214);
            this.ddlhscode.Name = "ddlhscode";
            this.ddlhscode.Size = new System.Drawing.Size(357, 21);
            this.ddlhscode.TabIndex = 423;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(3, 214);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(76, 15);
            this.label9.TabIndex = 422;
            this.label9.Text = "HS CODE :";
            // 
            // txtremark
            // 
            this.txtremark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtremark.Location = new System.Drawing.Point(403, 112);
            this.txtremark.Multiline = true;
            this.txtremark.Name = "txtremark";
            this.txtremark.Size = new System.Drawing.Size(440, 93);
            this.txtremark.TabIndex = 417;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(400, 89);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(57, 15);
            this.label7.TabIndex = 420;
            this.label7.Text = "&Remark";
            // 
            // btnsave
            // 
            this.btnsave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnsave.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsave.ForeColor = System.Drawing.Color.Black;
            this.btnsave.Location = new System.Drawing.Point(169, 416);
            this.btnsave.Name = "btnsave";
            this.btnsave.Size = new System.Drawing.Size(674, 75);
            this.btnsave.TabIndex = 451;
            this.btnsave.Text = "&UPDATE";
            this.btnsave.UseVisualStyleBackColor = false;
            this.btnsave.Click += new System.EventHandler(this.btnsave_Click);
            // 
            // SupplierToIndiaInvoiceView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1311, 618);
            this.Controls.Add(this.panel1);
            this.Name = "SupplierToIndiaInvoiceView";
            this.Text = "SupplierToIndiaInvoiceView";
            this.Load += new System.EventHandler(this.SupplierToIndiaInvoiceView_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVSUPPLIERTOINV)).EndInit();
            this.PNLEDIT.ResumeLayout(false);
            this.PNLEDIT.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.TextBox TXTSEARCHINVOICENO;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.DataGridView GVSUPPLIERTOINV;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Panel PNLEDIT;
        private System.Windows.Forms.DateTimePicker dtpinvoiceprintdate;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.ComboBox ddldeleveryterms;
        private System.Windows.Forms.TextBox txtblno;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox txtcontainersize;
        private System.Windows.Forms.TextBox txtcontainerno;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtawbno;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtvoy;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtvessel;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.ComboBox ddlshipmode;
        private System.Windows.Forms.DateTimePicker dtpbyseaon;
        private System.Windows.Forms.ComboBox ddlportofdestination;
        private System.Windows.Forms.ComboBox ddlportofloading;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label LBLSHIPMODE;
        private System.Windows.Forms.ComboBox ddlhscode;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtremark;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button btnsave;
    }
}