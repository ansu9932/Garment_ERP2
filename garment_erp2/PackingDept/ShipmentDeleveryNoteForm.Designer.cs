namespace garment_erp2.PackingDept
{
    partial class ShipmentDeleveryNoteForm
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
            this.pnlGenerateDONO = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.rbtroadbom = new System.Windows.Forms.RadioButton();
            this.rbtbomcontainer = new System.Windows.Forms.RadioButton();
            this.txtremark = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btnClosed = new System.Windows.Forms.Button();
            this.label37 = new System.Windows.Forms.Label();
            this.txtvehicleno = new System.Windows.Forms.TextBox();
            this.label38 = new System.Windows.Forms.Label();
            this.txtbomdrivername = new System.Windows.Forms.TextBox();
            this.label39 = new System.Windows.Forms.Label();
            this.txtbomtowhomfacy = new System.Windows.Forms.TextBox();
            this.GvShipmentItemList = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtconsigner = new System.Windows.Forms.TextBox();
            this.chkdebiteno = new System.Windows.Forms.CheckBox();
            this.pnldebitenote = new System.Windows.Forms.Panel();
            this.txt1 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt2 = new System.Windows.Forms.TextBox();
            this.txtdebitenoterem = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btndebitenote = new System.Windows.Forms.Button();
            this.txtconsignee = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.LBLDONO = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblfcyid = new System.Windows.Forms.Label();
            this.lblfcyid_consignee = new System.Windows.Forms.Label();
            this.pnlGenerateDONO.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GvShipmentItemList)).BeginInit();
            this.pnldebitenote.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlGenerateDONO
            // 
            this.pnlGenerateDONO.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.pnlGenerateDONO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlGenerateDONO.Controls.Add(this.lblfcyid_consignee);
            this.pnlGenerateDONO.Controls.Add(this.lblfcyid);
            this.pnlGenerateDONO.Controls.Add(this.btnBack);
            this.pnlGenerateDONO.Controls.Add(this.LBLDONO);
            this.pnlGenerateDONO.Controls.Add(this.label7);
            this.pnlGenerateDONO.Controls.Add(this.pnldebitenote);
            this.pnlGenerateDONO.Controls.Add(this.chkdebiteno);
            this.pnlGenerateDONO.Controls.Add(this.txtconsigner);
            this.pnlGenerateDONO.Controls.Add(this.label2);
            this.pnlGenerateDONO.Controls.Add(this.label1);
            this.pnlGenerateDONO.Controls.Add(this.GvShipmentItemList);
            this.pnlGenerateDONO.Controls.Add(this.panel2);
            this.pnlGenerateDONO.Controls.Add(this.txtremark);
            this.pnlGenerateDONO.Controls.Add(this.label5);
            this.pnlGenerateDONO.Controls.Add(this.btnClosed);
            this.pnlGenerateDONO.Controls.Add(this.label37);
            this.pnlGenerateDONO.Controls.Add(this.txtvehicleno);
            this.pnlGenerateDONO.Controls.Add(this.label38);
            this.pnlGenerateDONO.Controls.Add(this.txtbomdrivername);
            this.pnlGenerateDONO.Controls.Add(this.label39);
            this.pnlGenerateDONO.Controls.Add(this.txtbomtowhomfacy);
            this.pnlGenerateDONO.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGenerateDONO.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlGenerateDONO.Location = new System.Drawing.Point(0, 0);
            this.pnlGenerateDONO.Name = "pnlGenerateDONO";
            this.pnlGenerateDONO.Size = new System.Drawing.Size(1304, 615);
            this.pnlGenerateDONO.TabIndex = 389;
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.rbtroadbom);
            this.panel2.Controls.Add(this.rbtbomcontainer);
            this.panel2.Location = new System.Drawing.Point(261, 77);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(297, 32);
            this.panel2.TabIndex = 0;
            // 
            // rbtroadbom
            // 
            this.rbtroadbom.AutoSize = true;
            this.rbtroadbom.Checked = true;
            this.rbtroadbom.Location = new System.Drawing.Point(2, 3);
            this.rbtroadbom.Name = "rbtroadbom";
            this.rbtroadbom.Size = new System.Drawing.Size(63, 19);
            this.rbtroadbom.TabIndex = 28;
            this.rbtroadbom.TabStop = true;
            this.rbtroadbom.Text = "ROAD";
            this.rbtroadbom.UseVisualStyleBackColor = true;
            // 
            // rbtbomcontainer
            // 
            this.rbtbomcontainer.AutoSize = true;
            this.rbtbomcontainer.Location = new System.Drawing.Point(97, 3);
            this.rbtbomcontainer.Name = "rbtbomcontainer";
            this.rbtbomcontainer.Size = new System.Drawing.Size(103, 19);
            this.rbtbomcontainer.TabIndex = 29;
            this.rbtbomcontainer.TabStop = true;
            this.rbtbomcontainer.Text = "CONTAINER";
            this.rbtbomcontainer.UseVisualStyleBackColor = true;
            // 
            // txtremark
            // 
            this.txtremark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtremark.Location = new System.Drawing.Point(262, 241);
            this.txtremark.Multiline = true;
            this.txtremark.Name = "txtremark";
            this.txtremark.Size = new System.Drawing.Size(299, 61);
            this.txtremark.TabIndex = 4;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(6, 241);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(69, 15);
            this.label5.TabIndex = 290;
            this.label5.Text = "Remark ::";
            // 
            // btnClosed
            // 
            this.btnClosed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnClosed.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClosed.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClosed.ForeColor = System.Drawing.Color.Firebrick;
            this.btnClosed.Location = new System.Drawing.Point(261, 308);
            this.btnClosed.Name = "btnClosed";
            this.btnClosed.Size = new System.Drawing.Size(300, 56);
            this.btnClosed.TabIndex = 5;
            this.btnClosed.Text = "&Generate Do No";
            this.btnClosed.UseVisualStyleBackColor = false;
            this.btnClosed.Click += new System.EventHandler(this.btnClosed_Click);
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Location = new System.Drawing.Point(5, 162);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(243, 15);
            this.label37.TabIndex = 35;
            this.label37.Text = "TO WHOM(Factoryname/BuyerName)";
            // 
            // txtvehicleno
            // 
            this.txtvehicleno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtvehicleno.Location = new System.Drawing.Point(261, 203);
            this.txtvehicleno.Name = "txtvehicleno";
            this.txtvehicleno.Size = new System.Drawing.Size(299, 21);
            this.txtvehicleno.TabIndex = 3;
            // 
            // label38
            // 
            this.label38.AutoSize = true;
            this.label38.Location = new System.Drawing.Point(6, 128);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(105, 15);
            this.label38.TabIndex = 33;
            this.label38.Text = "DRIVER NAME:";
            // 
            // txtbomdrivername
            // 
            this.txtbomdrivername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtbomdrivername.Location = new System.Drawing.Point(261, 126);
            this.txtbomdrivername.Name = "txtbomdrivername";
            this.txtbomdrivername.Size = new System.Drawing.Size(299, 21);
            this.txtbomdrivername.TabIndex = 1;
            // 
            // label39
            // 
            this.label39.AutoSize = true;
            this.label39.Location = new System.Drawing.Point(5, 203);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(70, 15);
            this.label39.TabIndex = 31;
            this.label39.Text = "Vehicleno";
            // 
            // txtbomtowhomfacy
            // 
            this.txtbomtowhomfacy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtbomtowhomfacy.Location = new System.Drawing.Point(262, 162);
            this.txtbomtowhomfacy.Name = "txtbomtowhomfacy";
            this.txtbomtowhomfacy.Size = new System.Drawing.Size(299, 21);
            this.txtbomtowhomfacy.TabIndex = 2;
            // 
            // GvShipmentItemList
            // 
            this.GvShipmentItemList.AllowUserToAddRows = false;
            this.GvShipmentItemList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GvShipmentItemList.Location = new System.Drawing.Point(11, 376);
            this.GvShipmentItemList.Name = "GvShipmentItemList";
            this.GvShipmentItemList.RowTemplate.Height = 50;
            this.GvShipmentItemList.Size = new System.Drawing.Size(1261, 226);
            this.GvShipmentItemList.TabIndex = 295;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 77);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(45, 15);
            this.label1.TabIndex = 296;
            this.label1.Text = "Way ::";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(6, 35);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(84, 15);
            this.label2.TabIndex = 297;
            this.label2.Text = "Consigner ::";
            // 
            // txtconsigner
            // 
            this.txtconsigner.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtconsigner.Location = new System.Drawing.Point(262, 35);
            this.txtconsigner.Name = "txtconsigner";
            this.txtconsigner.Size = new System.Drawing.Size(299, 21);
            this.txtconsigner.TabIndex = 298;
            // 
            // chkdebiteno
            // 
            this.chkdebiteno.AutoSize = true;
            this.chkdebiteno.Location = new System.Drawing.Point(607, 36);
            this.chkdebiteno.Name = "chkdebiteno";
            this.chkdebiteno.Size = new System.Drawing.Size(320, 19);
            this.chkdebiteno.TabIndex = 299;
            this.chkdebiteno.Text = "DO YOU WANT TO GENERATE DEBITE NO ...?";
            this.chkdebiteno.UseVisualStyleBackColor = true;
            this.chkdebiteno.CheckedChanged += new System.EventHandler(this.chkdebiteno_CheckedChanged);
            // 
            // pnldebitenote
            // 
            this.pnldebitenote.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.pnldebitenote.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnldebitenote.Controls.Add(this.label6);
            this.pnldebitenote.Controls.Add(this.txtconsignee);
            this.pnldebitenote.Controls.Add(this.btndebitenote);
            this.pnldebitenote.Controls.Add(this.label4);
            this.pnldebitenote.Controls.Add(this.txtdebitenoterem);
            this.pnldebitenote.Controls.Add(this.txt2);
            this.pnldebitenote.Controls.Add(this.txt1);
            this.pnldebitenote.Controls.Add(this.label3);
            this.pnldebitenote.Location = new System.Drawing.Point(607, 75);
            this.pnldebitenote.Name = "pnldebitenote";
            this.pnldebitenote.Size = new System.Drawing.Size(665, 289);
            this.pnldebitenote.TabIndex = 300;
            this.pnldebitenote.Visible = false;
            // 
            // txt1
            // 
            this.txt1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt1.Location = new System.Drawing.Point(17, 27);
            this.txt1.Name = "txt1";
            this.txt1.Size = new System.Drawing.Size(172, 21);
            this.txt1.TabIndex = 300;
            this.txt1.Text = "BEING DEBITED ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(17, 5);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(111, 15);
            this.label3.TabIndex = 299;
            this.label3.Text = "SUBJECT LINE :";
            // 
            // txt2
            // 
            this.txt2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txt2.Location = new System.Drawing.Point(17, 54);
            this.txt2.Name = "txt2";
            this.txt2.Size = new System.Drawing.Size(630, 21);
            this.txt2.TabIndex = 301;
            this.txt2.Text = "TOWARD CM CHARGES AGAINST ";
            // 
            // txtdebitenoterem
            // 
            this.txtdebitenoterem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtdebitenoterem.Location = new System.Drawing.Point(17, 125);
            this.txtdebitenoterem.Multiline = true;
            this.txtdebitenoterem.Name = "txtdebitenoterem";
            this.txtdebitenoterem.Size = new System.Drawing.Size(475, 74);
            this.txtdebitenoterem.TabIndex = 303;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(17, 90);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(163, 15);
            this.label4.TabIndex = 304;
            this.label4.Text = "DEBITE NOTE REMARK:";
            // 
            // btndebitenote
            // 
            this.btndebitenote.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btndebitenote.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btndebitenote.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btndebitenote.ForeColor = System.Drawing.Color.Firebrick;
            this.btndebitenote.Location = new System.Drawing.Point(17, 217);
            this.btndebitenote.Name = "btndebitenote";
            this.btndebitenote.Size = new System.Drawing.Size(475, 58);
            this.btndebitenote.TabIndex = 305;
            this.btndebitenote.Text = "&DEBITE NOTE GENERATE";
            this.btndebitenote.UseVisualStyleBackColor = false;
            this.btndebitenote.Click += new System.EventHandler(this.btndebitenote_Click);
            // 
            // txtconsignee
            // 
            this.txtconsignee.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtconsignee.Location = new System.Drawing.Point(205, 27);
            this.txtconsignee.Name = "txtconsignee";
            this.txtconsignee.Size = new System.Drawing.Size(442, 21);
            this.txtconsignee.TabIndex = 306;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(205, 7);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(82, 15);
            this.label6.TabIndex = 307;
            this.label6.Text = "TO WHOME";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(5, 8);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(131, 15);
            this.label7.TabIndex = 301;
            this.label7.Text = "DELEVERY NOTE ::";
            // 
            // LBLDONO
            // 
            this.LBLDONO.AutoSize = true;
            this.LBLDONO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.LBLDONO.Location = new System.Drawing.Point(261, 8);
            this.LBLDONO.Name = "LBLDONO";
            this.LBLDONO.Size = new System.Drawing.Size(17, 17);
            this.LBLDONO.TabIndex = 305;
            this.LBLDONO.Text = "0";
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBack.ForeColor = System.Drawing.Color.Firebrick;
            this.btnBack.Location = new System.Drawing.Point(1111, 8);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(161, 58);
            this.btnBack.TabIndex = 306;
            this.btnBack.Text = "&BACK";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // lblfcyid
            // 
            this.lblfcyid.AutoSize = true;
            this.lblfcyid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblfcyid.Location = new System.Drawing.Point(11, 295);
            this.lblfcyid.Name = "lblfcyid";
            this.lblfcyid.Size = new System.Drawing.Size(17, 17);
            this.lblfcyid.TabIndex = 307;
            this.lblfcyid.Text = "0";
            this.lblfcyid.Visible = false;
            // 
            // lblfcyid_consignee
            // 
            this.lblfcyid_consignee.AutoSize = true;
            this.lblfcyid_consignee.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblfcyid_consignee.Location = new System.Drawing.Point(11, 328);
            this.lblfcyid_consignee.Name = "lblfcyid_consignee";
            this.lblfcyid_consignee.Size = new System.Drawing.Size(17, 17);
            this.lblfcyid_consignee.TabIndex = 308;
            this.lblfcyid_consignee.Text = "0";
            this.lblfcyid_consignee.Visible = false;
            // 
            // ShipmentDeleveryNoteForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1304, 615);
            this.Controls.Add(this.pnlGenerateDONO);
            this.Name = "ShipmentDeleveryNoteForm";
            this.Text = "Shipment Delevery NOTE  FORM";
            this.Load += new System.EventHandler(this.ShipmentDeleveryNoteForm_Load);
            this.pnlGenerateDONO.ResumeLayout(false);
            this.pnlGenerateDONO.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GvShipmentItemList)).EndInit();
            this.pnldebitenote.ResumeLayout(false);
            this.pnldebitenote.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlGenerateDONO;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton rbtroadbom;
        private System.Windows.Forms.RadioButton rbtbomcontainer;
        private System.Windows.Forms.TextBox txtremark;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnClosed;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.TextBox txtvehicleno;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.TextBox txtbomdrivername;
        private System.Windows.Forms.Label label39;
        private System.Windows.Forms.TextBox txtbomtowhomfacy;
        private System.Windows.Forms.DataGridView GvShipmentItemList;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtconsigner;
        private System.Windows.Forms.CheckBox chkdebiteno;
        private System.Windows.Forms.Panel pnldebitenote;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.TextBox txt2;
        private System.Windows.Forms.TextBox txt1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btndebitenote;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtconsignee;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label LBLDONO;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblfcyid;
        private System.Windows.Forms.Label lblfcyid_consignee;
        private System.Windows.Forms.TextBox txtdebitenoterem;

    }
}