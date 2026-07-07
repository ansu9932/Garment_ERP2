namespace garment_erp2.ACCOUNT
{
    partial class GenerateFashionwordInvoice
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.GVFW = new System.Windows.Forms.DataGridView();
            this.btnItem = new System.Windows.Forms.Button();
            this._TXTDONO = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpdodate = new System.Windows.Forms.DateTimePicker();
            this._txtqty = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this._txtrate = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this._TXTFWINVOICENO = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.ddlcurrencyname = new System.Windows.Forms.ComboBox();
            this.cmbbranddelevername = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this._txtitemdescription = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.ddluom = new System.Windows.Forms.ComboBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVFW)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.ddluom);
            this.panel1.Controls.Add(this._txtitemdescription);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.cmbbranddelevername);
            this.panel1.Controls.Add(this.ddlcurrencyname);
            this.panel1.Controls.Add(this._TXTFWINVOICENO);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this._txtrate);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this._txtqty);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.dtpdodate);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this._TXTDONO);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.btnItem);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.GVFW);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1301, 605);
            this.panel1.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoEllipsis = true;
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 35F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(679, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(609, 55);
            this.label1.TabIndex = 1;
            this.label1.Text = "FASHION WORLD INVOICE";
            // 
            // GVFW
            // 
            this.GVFW.AllowUserToAddRows = false;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GVFW.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.GVFW.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GVFW.DefaultCellStyle = dataGridViewCellStyle8;
            this.GVFW.Location = new System.Drawing.Point(11, 314);
            this.GVFW.Name = "GVFW";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.GVFW.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.GVFW.Size = new System.Drawing.Size(1277, 278);
            this.GVFW.TabIndex = 277;
            // 
            // btnItem
            // 
            this.btnItem.BackColor = System.Drawing.Color.Azure;
            this.btnItem.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnItem.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnItem.ForeColor = System.Drawing.Color.Firebrick;
            this.btnItem.Location = new System.Drawing.Point(398, 217);
            this.btnItem.Name = "btnItem";
            this.btnItem.Size = new System.Drawing.Size(248, 59);
            this.btnItem.TabIndex = 7;
            this.btnItem.Text = "&ADD ITEM";
            this.btnItem.UseVisualStyleBackColor = false;
            this.btnItem.Click += new System.EventHandler(this.btnItem_Click);
            // 
            // _TXTDONO
            // 
            this._TXTDONO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._TXTDONO.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._TXTDONO.Location = new System.Drawing.Point(145, 85);
            this._TXTDONO.Name = "_TXTDONO";
            this._TXTDONO.Size = new System.Drawing.Size(200, 23);
            this._TXTDONO.TabIndex = 0;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.White;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(21, 86);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(91, 15);
            this.label6.TabIndex = 457;
            this.label6.Text = "DO NUMBER";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(21, 127);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(70, 15);
            this.label2.TabIndex = 459;
            this.label2.Text = "DO DATE ";
            // 
            // dtpdodate
            // 
            this.dtpdodate.Location = new System.Drawing.Point(145, 127);
            this.dtpdodate.Name = "dtpdodate";
            this.dtpdodate.Size = new System.Drawing.Size(200, 20);
            this.dtpdodate.TabIndex = 1;
            // 
            // _txtqty
            // 
            this._txtqty.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtqty.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtqty.Location = new System.Drawing.Point(145, 213);
            this._txtqty.Name = "_txtqty";
            this._txtqty.Size = new System.Drawing.Size(80, 23);
            this._txtqty.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.White;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(21, 210);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(41, 15);
            this.label3.TabIndex = 461;
            this.label3.Text = "QTY :";
            // 
            // _txtrate
            // 
            this._txtrate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtrate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtrate.Location = new System.Drawing.Point(145, 253);
            this._txtrate.Name = "_txtrate";
            this._txtrate.Size = new System.Drawing.Size(80, 23);
            this._txtrate.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(21, 254);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(50, 15);
            this.label4.TabIndex = 463;
            this.label4.Text = "RATE :";
            // 
            // _TXTFWINVOICENO
            // 
            this._TXTFWINVOICENO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._TXTFWINVOICENO.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._TXTFWINVOICENO.Location = new System.Drawing.Point(145, 40);
            this._TXTFWINVOICENO.Name = "_TXTFWINVOICENO";
            this._TXTFWINVOICENO.ReadOnly = true;
            this._TXTFWINVOICENO.Size = new System.Drawing.Size(200, 23);
            this._TXTFWINVOICENO.TabIndex = 466;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.White;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(21, 41);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(109, 15);
            this.label5.TabIndex = 465;
            this.label5.Text = "FW INVOICE NO";
            // 
            // ddlcurrencyname
            // 
            this.ddlcurrencyname.FormattingEnabled = true;
            this.ddlcurrencyname.Items.AddRange(new object[] {
            "AED",
            "INR",
            "USD",
            "EURO",
            "GBP"});
            this.ddlcurrencyname.Location = new System.Drawing.Point(231, 253);
            this.ddlcurrencyname.Name = "ddlcurrencyname";
            this.ddlcurrencyname.Size = new System.Drawing.Size(121, 21);
            this.ddlcurrencyname.TabIndex = 6;
            // 
            // cmbbranddelevername
            // 
            this.cmbbranddelevername.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbbranddelevername.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbbranddelevername.FormattingEnabled = true;
            this.cmbbranddelevername.Items.AddRange(new object[] {
            "AED",
            "INR",
            "USD",
            "EURO",
            "GBP"});
            this.cmbbranddelevername.Location = new System.Drawing.Point(387, 86);
            this.cmbbranddelevername.Name = "cmbbranddelevername";
            this.cmbbranddelevername.Size = new System.Drawing.Size(275, 24);
            this.cmbbranddelevername.TabIndex = 468;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.White;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(384, 48);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(89, 15);
            this.label7.TabIndex = 469;
            this.label7.Text = "Select Brand";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Azure;
            this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Firebrick;
            this.button1.Location = new System.Drawing.Point(1001, 210);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(275, 59);
            this.button1.TabIndex = 470;
            this.button1.Text = "&Closed";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // _txtitemdescription
            // 
            this._txtitemdescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this._txtitemdescription.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this._txtitemdescription.Location = new System.Drawing.Point(145, 170);
            this._txtitemdescription.Name = "_txtitemdescription";
            this._txtitemdescription.Size = new System.Drawing.Size(501, 23);
            this._txtitemdescription.TabIndex = 2;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.White;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(21, 167);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(112, 15);
            this.label8.TabIndex = 472;
            this.label8.Text = "Item Description";
            // 
            // ddluom
            // 
            this.ddluom.FormattingEnabled = true;
            this.ddluom.Items.AddRange(new object[] {
            "PCS",
            "CONES",
            "DOZEN",
            "ROLL",
            "CTN",
            "ROLLS",
            "GRS"});
            this.ddluom.Location = new System.Drawing.Point(231, 213);
            this.ddluom.Name = "ddluom";
            this.ddluom.Size = new System.Drawing.Size(121, 21);
            this.ddluom.TabIndex = 4;
            // 
            // GenerateFashionwordInvoice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1301, 605);
            this.Controls.Add(this.panel1);
            this.Name = "GenerateFashionwordInvoice";
            this.Text = "GenerateFashionwordInvoice";
            this.Load += new System.EventHandler(this.GenerateFashionwordInvoice_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVFW)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView GVFW;
        private System.Windows.Forms.Button btnItem;
        private System.Windows.Forms.DateTimePicker dtpdodate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox _TXTDONO;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox _txtrate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox _txtqty;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox _TXTFWINVOICENO;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox ddlcurrencyname;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmbbranddelevername;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox _txtitemdescription;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox ddluom;
    }
}