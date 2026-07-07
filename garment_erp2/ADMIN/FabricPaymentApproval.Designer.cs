namespace garment_erp2.ADMIN
{
    partial class FabricPaymentApproval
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
            this.pnlAdd = new System.Windows.Forms.Panel();
            this.pnlAction = new System.Windows.Forms.Panel();
            this._txtUnitPrice = new System.Windows.Forms.TextBox();
            this._txtLessQty = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.btnPaymentFabricApproval = new System.Windows.Forms.Button();
            this._txtLessAmt = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this._txtValue = new System.Windows.Forms.TextBox();
            this.lbltypename = new System.Windows.Forms.Label();
            this._txtexcessAmt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblActionName = new System.Windows.Forms.Label();
            this.lbllpoitemid = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rbtNoAction = new System.Windows.Forms.RadioButton();
            this.rbtLessValue = new System.Windows.Forms.RadioButton();
            this.rbtdiscountwithPer = new System.Windows.Forms.RadioButton();
            this.txtcomment = new System.Windows.Forms.RichTextBox();
            this.txtcomment1 = new System.Windows.Forms.RichTextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gvFabricPurchaseOrder = new System.Windows.Forms.DataGridView();
            this.gvPaymentSummary = new System.Windows.Forms.DataGridView();
            this._TxtLpono = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblSupplierName = new System.Windows.Forms.Label();
            this.btnApproval = new System.Windows.Forms.Button();
            this.pnlAdd.SuspendLayout();
            this.pnlAction.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvFabricPurchaseOrder)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPaymentSummary)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlAdd
            // 
            this.pnlAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.pnlAdd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAdd.Controls.Add(this.pnlAction);
            this.pnlAdd.Controls.Add(this.panel1);
            this.pnlAdd.Controls.Add(this.txtcomment);
            this.pnlAdd.Controls.Add(this.txtcomment1);
            this.pnlAdd.Controls.Add(this.label18);
            this.pnlAdd.Controls.Add(this.label5);
            this.pnlAdd.Controls.Add(this.label2);
            this.pnlAdd.Controls.Add(this.gvFabricPurchaseOrder);
            this.pnlAdd.Controls.Add(this.gvPaymentSummary);
            this.pnlAdd.Controls.Add(this._TxtLpono);
            this.pnlAdd.Controls.Add(this.label3);
            this.pnlAdd.Controls.Add(this.lblSupplierName);
            this.pnlAdd.Controls.Add(this.btnApproval);
            this.pnlAdd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAdd.Location = new System.Drawing.Point(0, 0);
            this.pnlAdd.Name = "pnlAdd";
            this.pnlAdd.Size = new System.Drawing.Size(1310, 604);
            this.pnlAdd.TabIndex = 437;
            // 
            // pnlAction
            // 
            this.pnlAction.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.pnlAction.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAction.Controls.Add(this._txtUnitPrice);
            this.pnlAction.Controls.Add(this._txtLessQty);
            this.pnlAction.Controls.Add(this.label6);
            this.pnlAction.Controls.Add(this.button2);
            this.pnlAction.Controls.Add(this.btnPaymentFabricApproval);
            this.pnlAction.Controls.Add(this._txtLessAmt);
            this.pnlAction.Controls.Add(this.label4);
            this.pnlAction.Controls.Add(this._txtValue);
            this.pnlAction.Controls.Add(this.lbltypename);
            this.pnlAction.Controls.Add(this._txtexcessAmt);
            this.pnlAction.Controls.Add(this.label1);
            this.pnlAction.Controls.Add(this.lblActionName);
            this.pnlAction.Controls.Add(this.lbllpoitemid);
            this.pnlAction.Location = new System.Drawing.Point(243, 106);
            this.pnlAction.Name = "pnlAction";
            this.pnlAction.Size = new System.Drawing.Size(572, 311);
            this.pnlAction.TabIndex = 467;
            this.pnlAction.Visible = false;
            this.pnlAction.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlAction_Paint);
            // 
            // _txtUnitPrice
            // 
            this._txtUnitPrice.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtUnitPrice.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtUnitPrice.Location = new System.Drawing.Point(279, 129);
            this._txtUnitPrice.Name = "_txtUnitPrice";
            this._txtUnitPrice.ReadOnly = true;
            this._txtUnitPrice.Size = new System.Drawing.Size(72, 23);
            this._txtUnitPrice.TabIndex = 456;
            this._txtUnitPrice.Text = "0.00";
            // 
            // _txtLessQty
            // 
            this._txtLessQty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtLessQty.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtLessQty.Location = new System.Drawing.Point(156, 129);
            this._txtLessQty.Name = "_txtLessQty";
            this._txtLessQty.Size = new System.Drawing.Size(117, 23);
            this._txtLessQty.TabIndex = 454;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(25, 131);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(67, 16);
            this.label6.TabIndex = 455;
            this.label6.Text = "Less Qty";
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.LightGreen;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button2.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button2.Location = new System.Drawing.Point(471, -1);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(100, 38);
            this.button2.TabIndex = 453;
            this.button2.Text = "&Closed";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnPaymentFabricApproval
            // 
            this.btnPaymentFabricApproval.BackColor = System.Drawing.Color.LightGreen;
            this.btnPaymentFabricApproval.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnPaymentFabricApproval.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPaymentFabricApproval.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPaymentFabricApproval.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnPaymentFabricApproval.Location = new System.Drawing.Point(25, 222);
            this.btnPaymentFabricApproval.Name = "btnPaymentFabricApproval";
            this.btnPaymentFabricApproval.Size = new System.Drawing.Size(508, 70);
            this.btnPaymentFabricApproval.TabIndex = 452;
            this.btnPaymentFabricApproval.Text = "&Payment Fabric Approval";
            this.btnPaymentFabricApproval.UseVisualStyleBackColor = false;
            this.btnPaymentFabricApproval.Click += new System.EventHandler(this.button1_Click);
            // 
            // _txtLessAmt
            // 
            this._txtLessAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtLessAmt.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtLessAmt.Location = new System.Drawing.Point(156, 163);
            this._txtLessAmt.Name = "_txtLessAmt";
            this._txtLessAmt.Size = new System.Drawing.Size(195, 23);
            this._txtLessAmt.TabIndex = 448;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label4.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(25, 170);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 16);
            this.label4.TabIndex = 449;
            this.label4.Text = "Less Amount ";
            // 
            // _txtValue
            // 
            this._txtValue.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtValue.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtValue.Location = new System.Drawing.Point(156, 95);
            this._txtValue.MaxLength = 3;
            this._txtValue.Name = "_txtValue";
            this._txtValue.Size = new System.Drawing.Size(195, 23);
            this._txtValue.TabIndex = 446;
            this._txtValue.TextChanged += new System.EventHandler(this._txtValue_TextChanged);
            // 
            // lbltypename
            // 
            this.lbltypename.AutoSize = true;
            this.lbltypename.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltypename.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltypename.Location = new System.Drawing.Point(25, 97);
            this.lbltypename.Name = "lbltypename";
            this.lbltypename.Size = new System.Drawing.Size(50, 16);
            this.lbltypename.TabIndex = 447;
            this.lbltypename.Text = "Select";
            // 
            // _txtexcessAmt
            // 
            this._txtexcessAmt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtexcessAmt.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtexcessAmt.Location = new System.Drawing.Point(156, 53);
            this._txtexcessAmt.Name = "_txtexcessAmt";
            this._txtexcessAmt.ReadOnly = true;
            this._txtexcessAmt.Size = new System.Drawing.Size(195, 23);
            this._txtexcessAmt.TabIndex = 444;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(25, 55);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(75, 16);
            this.label1.TabIndex = 445;
            this.label1.Text = "Exess Qty";
            // 
            // lblActionName
            // 
            this.lblActionName.AutoSize = true;
            this.lblActionName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblActionName.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActionName.Location = new System.Drawing.Point(111, 12);
            this.lblActionName.Name = "lblActionName";
            this.lblActionName.Size = new System.Drawing.Size(72, 16);
            this.lblActionName.TabIndex = 443;
            this.lblActionName.Text = "No Action";
            // 
            // lbllpoitemid
            // 
            this.lbllpoitemid.AutoSize = true;
            this.lbllpoitemid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbllpoitemid.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbllpoitemid.Location = new System.Drawing.Point(13, 12);
            this.lbllpoitemid.Name = "lbllpoitemid";
            this.lbllpoitemid.Size = new System.Drawing.Size(18, 16);
            this.lbllpoitemid.TabIndex = 442;
            this.lbllpoitemid.Text = "0";
            this.lbllpoitemid.Visible = false;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.rbtNoAction);
            this.panel1.Controls.Add(this.rbtLessValue);
            this.panel1.Controls.Add(this.rbtdiscountwithPer);
            this.panel1.Location = new System.Drawing.Point(925, 212);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(369, 31);
            this.panel1.TabIndex = 466;
            // 
            // rbtNoAction
            // 
            this.rbtNoAction.AutoSize = true;
            this.rbtNoAction.Checked = true;
            this.rbtNoAction.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtNoAction.Location = new System.Drawing.Point(213, 4);
            this.rbtNoAction.Name = "rbtNoAction";
            this.rbtNoAction.Size = new System.Drawing.Size(81, 17);
            this.rbtNoAction.TabIndex = 2;
            this.rbtNoAction.TabStop = true;
            this.rbtNoAction.Text = "No Action";
            this.rbtNoAction.UseVisualStyleBackColor = true;
            // 
            // rbtLessValue
            // 
            this.rbtLessValue.AutoSize = true;
            this.rbtLessValue.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtLessValue.Location = new System.Drawing.Point(117, 4);
            this.rbtLessValue.Name = "rbtLessValue";
            this.rbtLessValue.Size = new System.Drawing.Size(87, 17);
            this.rbtLessValue.TabIndex = 1;
            this.rbtLessValue.Text = "Less Value";
            this.rbtLessValue.UseVisualStyleBackColor = true;
            // 
            // rbtdiscountwithPer
            // 
            this.rbtdiscountwithPer.AutoSize = true;
            this.rbtdiscountwithPer.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtdiscountwithPer.Location = new System.Drawing.Point(4, 4);
            this.rbtdiscountwithPer.Name = "rbtdiscountwithPer";
            this.rbtdiscountwithPer.Size = new System.Drawing.Size(92, 17);
            this.rbtdiscountwithPer.TabIndex = 0;
            this.rbtdiscountwithPer.Text = "Discount(%)";
            this.rbtdiscountwithPer.UseVisualStyleBackColor = true;
            this.rbtdiscountwithPer.CheckedChanged += new System.EventHandler(this.rbtdiscountwithPer_CheckedChanged);
            // 
            // txtcomment
            // 
            this.txtcomment.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.txtcomment.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcomment.Location = new System.Drawing.Point(11, 471);
            this.txtcomment.Name = "txtcomment";
            this.txtcomment.Size = new System.Drawing.Size(386, 120);
            this.txtcomment.TabIndex = 465;
            this.txtcomment.Text = "";
            // 
            // txtcomment1
            // 
            this.txtcomment1.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.txtcomment1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcomment1.Location = new System.Drawing.Point(420, 486);
            this.txtcomment1.Name = "txtcomment1";
            this.txtcomment1.Size = new System.Drawing.Size(357, 105);
            this.txtcomment1.TabIndex = 464;
            this.txtcomment1.Text = "";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(416, 468);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(143, 15);
            this.label18.TabIndex = 463;
            this.label18.Text = "COMMENT/REMARK:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.White;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.Blue;
            this.label5.Location = new System.Drawing.Point(11, 230);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(226, 19);
            this.label5.TabIndex = 462;
            this.label5.Text = "Fabric Purchase Order View";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Blue;
            this.label2.Location = new System.Drawing.Point(11, 43);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(177, 19);
            this.label2.TabIndex = 461;
            this.label2.Text = "Payment Request List";
            // 
            // gvFabricPurchaseOrder
            // 
            this.gvFabricPurchaseOrder.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.gvFabricPurchaseOrder.AllowUserToAddRows = false;
            this.gvFabricPurchaseOrder.AllowUserToDeleteRows = false;
            this.gvFabricPurchaseOrder.AllowUserToOrderColumns = true;
            this.gvFabricPurchaseOrder.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Verdana", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvFabricPurchaseOrder.DefaultCellStyle = dataGridViewCellStyle1;
            this.gvFabricPurchaseOrder.Location = new System.Drawing.Point(11, 252);
            this.gvFabricPurchaseOrder.Name = "gvFabricPurchaseOrder";
            this.gvFabricPurchaseOrder.Size = new System.Drawing.Size(1286, 211);
            this.gvFabricPurchaseOrder.TabIndex = 457;
            this.gvFabricPurchaseOrder.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvFabricPurchaseOrder_CellClick);
            this.gvFabricPurchaseOrder.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.gvFabricPurchaseOrder_RowPrePaint);
            // 
            // gvPaymentSummary
            // 
            this.gvPaymentSummary.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.gvPaymentSummary.AllowUserToAddRows = false;
            this.gvPaymentSummary.AllowUserToDeleteRows = false;
            this.gvPaymentSummary.AllowUserToOrderColumns = true;
            this.gvPaymentSummary.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Verdana", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvPaymentSummary.DefaultCellStyle = dataGridViewCellStyle2;
            this.gvPaymentSummary.Location = new System.Drawing.Point(11, 65);
            this.gvPaymentSummary.Name = "gvPaymentSummary";
            this.gvPaymentSummary.Size = new System.Drawing.Size(1286, 140);
            this.gvPaymentSummary.TabIndex = 456;
            this.gvPaymentSummary.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvPaymentSummary_RowPostPaint);
            // 
            // _TxtLpono
            // 
            this._TxtLpono.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._TxtLpono.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._TxtLpono.Location = new System.Drawing.Point(97, 12);
            this._TxtLpono.Name = "_TxtLpono";
            this._TxtLpono.Size = new System.Drawing.Size(195, 23);
            this._TxtLpono.TabIndex = 440;
            this._TxtLpono.KeyDown += new System.Windows.Forms.KeyEventHandler(this._TxtLpono_KeyDown);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(11, 14);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(62, 16);
            this.label3.TabIndex = 441;
            this.label3.Text = "LPO NO";
            // 
            // lblSupplierName
            // 
            this.lblSupplierName.AutoSize = true;
            this.lblSupplierName.BackColor = System.Drawing.Color.White;
            this.lblSupplierName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSupplierName.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSupplierName.ForeColor = System.Drawing.Color.Blue;
            this.lblSupplierName.Location = new System.Drawing.Point(866, 11);
            this.lblSupplierName.Name = "lblSupplierName";
            this.lblSupplierName.Size = new System.Drawing.Size(167, 19);
            this.lblSupplierName.TabIndex = 424;
            this.lblSupplierName.Text = "Select Suppliername";
            // 
            // btnApproval
            // 
            this.btnApproval.BackColor = System.Drawing.Color.LightGreen;
            this.btnApproval.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnApproval.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnApproval.Font = new System.Drawing.Font("Verdana", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnApproval.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnApproval.Location = new System.Drawing.Point(793, 486);
            this.btnApproval.Name = "btnApproval";
            this.btnApproval.Size = new System.Drawing.Size(504, 113);
            this.btnApproval.TabIndex = 322;
            this.btnApproval.Text = "&Payment Fabric Approval";
            this.btnApproval.UseVisualStyleBackColor = false;
            this.btnApproval.Click += new System.EventHandler(this.btnApproval_Click);
            // 
            // FabricPaymentApproval
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1310, 604);
            this.Controls.Add(this.pnlAdd);
            this.Name = "FabricPaymentApproval";
            this.Text = "FabricPaymentApproval";
            this.Load += new System.EventHandler(this.FabricPaymentApproval_Load);
            this.pnlAdd.ResumeLayout(false);
            this.pnlAdd.PerformLayout();
            this.pnlAction.ResumeLayout(false);
            this.pnlAction.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvFabricPurchaseOrder)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPaymentSummary)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlAdd;
        private System.Windows.Forms.DataGridView gvFabricPurchaseOrder;
        private System.Windows.Forms.DataGridView gvPaymentSummary;
        private System.Windows.Forms.TextBox _TxtLpono;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblSupplierName;
        private System.Windows.Forms.Button btnApproval;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RichTextBox txtcomment;
        private System.Windows.Forms.RichTextBox txtcomment1;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton rbtLessValue;
        private System.Windows.Forms.RadioButton rbtdiscountwithPer;
        private System.Windows.Forms.RadioButton rbtNoAction;
        private System.Windows.Forms.Panel pnlAction;
        private System.Windows.Forms.Label lbllpoitemid;
        private System.Windows.Forms.Label lblActionName;
        private System.Windows.Forms.Button btnPaymentFabricApproval;
        private System.Windows.Forms.TextBox _txtLessAmt;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox _txtValue;
        private System.Windows.Forms.Label lbltypename;
        private System.Windows.Forms.TextBox _txtexcessAmt;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox _txtLessQty;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox _txtUnitPrice;
    }
}