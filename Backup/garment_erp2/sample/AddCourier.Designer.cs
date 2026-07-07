namespace garment_erp2.sample
{
    partial class AddCourier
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
            this.btnclear = new System.Windows.Forms.Button();
            this.btnsave = new System.Windows.Forms.Button();
            this.gvcourier = new System.Windows.Forms.DataGridView();
            this.txtremark = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.ddlcouriertype = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.ddlcourierstatus = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.rbtnondoc = new System.Windows.Forms.RadioButton();
            this.rbtdoc = new System.Windows.Forms.RadioButton();
            this.txtcourierservices = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtawbno = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtnoofpacks = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtweight = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.dptdispacheddate = new System.Windows.Forms.DateTimePicker();
            this.txtbuyername = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnsearch = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvcourier)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.btnclear);
            this.panel1.Controls.Add(this.btnsave);
            this.panel1.Controls.Add(this.gvcourier);
            this.panel1.Controls.Add(this.txtremark);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.ddlcouriertype);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.ddlcourierstatus);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.txtcourierservices);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.txtawbno);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.txtnoofpacks);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txtweight);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.dptdispacheddate);
            this.panel1.Controls.Add(this.txtbuyername);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(922, 535);
            this.panel1.TabIndex = 0;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btnclear
            // 
            this.btnclear.BackColor = System.Drawing.Color.White;
            this.btnclear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnclear.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnclear.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnclear.Location = new System.Drawing.Point(121, 339);
            this.btnclear.Name = "btnclear";
            this.btnclear.Size = new System.Drawing.Size(72, 25);
            this.btnclear.TabIndex = 250;
            this.btnclear.Text = "&CLEAR";
            this.btnclear.UseVisualStyleBackColor = false;
            this.btnclear.Click += new System.EventHandler(this.btnclear_Click);
            // 
            // btnsave
            // 
            this.btnsave.BackColor = System.Drawing.Color.White;
            this.btnsave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsave.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsave.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnsave.Location = new System.Drawing.Point(43, 339);
            this.btnsave.Name = "btnsave";
            this.btnsave.Size = new System.Drawing.Size(72, 25);
            this.btnsave.TabIndex = 249;
            this.btnsave.Text = "&Save";
            this.btnsave.UseVisualStyleBackColor = false;
            this.btnsave.Click += new System.EventHandler(this.btnsave_Click);
            // 
            // gvcourier
            // 
            this.gvcourier.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvcourier.Location = new System.Drawing.Point(50, 435);
            this.gvcourier.Name = "gvcourier";
            this.gvcourier.Size = new System.Drawing.Size(832, 80);
            this.gvcourier.TabIndex = 247;
            // 
            // txtremark
            // 
            this.txtremark.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtremark.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtremark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtremark.Location = new System.Drawing.Point(43, 243);
            this.txtremark.Multiline = true;
            this.txtremark.Name = "txtremark";
            this.txtremark.Size = new System.Drawing.Size(839, 90);
            this.txtremark.TabIndex = 246;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(40, 225);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(61, 15);
            this.label10.TabIndex = 245;
            this.label10.Text = "Remark:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(685, 157);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(92, 15);
            this.label9.TabIndex = 244;
            this.label9.Text = "Courier Type:";
            // 
            // ddlcouriertype
            // 
            this.ddlcouriertype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlcouriertype.FormattingEnabled = true;
            this.ddlcouriertype.Items.AddRange(new object[] {
            "IMPORT",
            "EXPORT"});
            this.ddlcouriertype.Location = new System.Drawing.Point(688, 176);
            this.ddlcouriertype.Name = "ddlcouriertype";
            this.ddlcouriertype.Size = new System.Drawing.Size(194, 21);
            this.ddlcouriertype.TabIndex = 243;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(373, 157);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(129, 15);
            this.label8.TabIndex = 242;
            this.label8.Text = "COURIER STATUS:";
            // 
            // ddlcourierstatus
            // 
            this.ddlcourierstatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlcourierstatus.FormattingEnabled = true;
            this.ddlcourierstatus.Items.AddRange(new object[] {
            "FREE",
            "CHARGES"});
            this.ddlcourierstatus.Location = new System.Drawing.Point(376, 176);
            this.ddlcourierstatus.Name = "ddlcourierstatus";
            this.ddlcourierstatus.Size = new System.Drawing.Size(194, 21);
            this.ddlcourierstatus.TabIndex = 241;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(40, 157);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(92, 15);
            this.label7.TabIndex = 240;
            this.label7.Text = "Courier Type:";
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.rbtnondoc);
            this.panel2.Controls.Add(this.rbtdoc);
            this.panel2.Location = new System.Drawing.Point(43, 175);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(194, 32);
            this.panel2.TabIndex = 239;
            // 
            // rbtnondoc
            // 
            this.rbtnondoc.AutoSize = true;
            this.rbtnondoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbtnondoc.Location = new System.Drawing.Point(114, 8);
            this.rbtnondoc.Name = "rbtnondoc";
            this.rbtnondoc.Size = new System.Drawing.Size(74, 17);
            this.rbtnondoc.TabIndex = 241;
            this.rbtnondoc.TabStop = true;
            this.rbtnondoc.Text = "NON DOC";
            this.rbtnondoc.UseVisualStyleBackColor = true;
            // 
            // rbtdoc
            // 
            this.rbtdoc.AutoSize = true;
            this.rbtdoc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rbtdoc.Location = new System.Drawing.Point(13, 8);
            this.rbtdoc.Name = "rbtdoc";
            this.rbtdoc.Size = new System.Drawing.Size(50, 17);
            this.rbtdoc.TabIndex = 240;
            this.rbtdoc.TabStop = true;
            this.rbtdoc.Text = "DOC ";
            this.rbtdoc.UseVisualStyleBackColor = true;
            // 
            // txtcourierservices
            // 
            this.txtcourierservices.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtcourierservices.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtcourierservices.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtcourierservices.Location = new System.Drawing.Point(688, 114);
            this.txtcourierservices.Name = "txtcourierservices";
            this.txtcourierservices.Size = new System.Drawing.Size(194, 20);
            this.txtcourierservices.TabIndex = 238;
            this.txtcourierservices.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(685, 96);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(144, 15);
            this.label6.TabIndex = 237;
            this.label6.Text = "COURIER SERVICES:";
            // 
            // txtawbno
            // 
            this.txtawbno.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtawbno.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtawbno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtawbno.Location = new System.Drawing.Point(376, 114);
            this.txtawbno.Name = "txtawbno";
            this.txtawbno.Size = new System.Drawing.Size(194, 20);
            this.txtawbno.TabIndex = 236;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(373, 96);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 15);
            this.label5.TabIndex = 235;
            this.label5.Text = "AWB NO:";
            // 
            // txtnoofpacks
            // 
            this.txtnoofpacks.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtnoofpacks.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtnoofpacks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtnoofpacks.Location = new System.Drawing.Point(43, 114);
            this.txtnoofpacks.Name = "txtnoofpacks";
            this.txtnoofpacks.Size = new System.Drawing.Size(194, 20);
            this.txtnoofpacks.TabIndex = 234;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(40, 96);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 15);
            this.label3.TabIndex = 233;
            this.label3.Text = "NoofPack:";
            // 
            // txtweight
            // 
            this.txtweight.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtweight.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtweight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtweight.Location = new System.Drawing.Point(688, 58);
            this.txtweight.Name = "txtweight";
            this.txtweight.Size = new System.Drawing.Size(194, 20);
            this.txtweight.TabIndex = 232;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(685, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 15);
            this.label1.TabIndex = 231;
            this.label1.Text = "Weight(kgs):";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(40, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 15);
            this.label2.TabIndex = 230;
            this.label2.Text = "Date:";
            // 
            // dptdispacheddate
            // 
            this.dptdispacheddate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dptdispacheddate.Location = new System.Drawing.Point(43, 54);
            this.dptdispacheddate.Name = "dptdispacheddate";
            this.dptdispacheddate.Size = new System.Drawing.Size(194, 20);
            this.dptdispacheddate.TabIndex = 229;
            this.dptdispacheddate.ValueChanged += new System.EventHandler(this.dptto_ValueChanged);
            // 
            // txtbuyername
            // 
            this.txtbuyername.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtbuyername.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtbuyername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtbuyername.Location = new System.Drawing.Point(376, 58);
            this.txtbuyername.Name = "txtbuyername";
            this.txtbuyername.Size = new System.Drawing.Size(194, 20);
            this.txtbuyername.TabIndex = 228;
            this.txtbuyername.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(373, 36);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(89, 15);
            this.label4.TabIndex = 227;
            this.label4.Text = "Buyer Name:";
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel3.Controls.Add(this.btnsearch);
            this.panel3.Location = new System.Drawing.Point(43, 402);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(850, 122);
            this.panel3.TabIndex = 248;
            // 
            // btnsearch
            // 
            this.btnsearch.BackColor = System.Drawing.Color.White;
            this.btnsearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsearch.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearch.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnsearch.Location = new System.Drawing.Point(766, 4);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(72, 25);
            this.btnsearch.TabIndex = 251;
            this.btnsearch.Text = "&Print";
            this.btnsearch.UseVisualStyleBackColor = false;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            // 
            // AddCourier
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(922, 535);
            this.Controls.Add(this.panel1);
            this.Name = "AddCourier";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "AddCourier";
            this.Load += new System.EventHandler(this.AddCourier_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvcourier)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtbuyername;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dptdispacheddate;
        private System.Windows.Forms.TextBox txtweight;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtnoofpacks;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtawbno;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtcourierservices;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton rbtnondoc;
        private System.Windows.Forms.RadioButton rbtdoc;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox ddlcourierstatus;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox ddlcouriertype;
        private System.Windows.Forms.TextBox txtremark;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.DataGridView gvcourier;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.Button btnclear;
        private System.Windows.Forms.Button btnsave;
    }
}