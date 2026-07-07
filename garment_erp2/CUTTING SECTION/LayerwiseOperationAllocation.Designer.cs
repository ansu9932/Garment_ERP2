namespace garment_erp2.CUTTING_SECTION
{
    partial class LayerwiseOperationAllocation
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
            this.button2 = new System.Windows.Forms.Button();
            this.chkSelectFcy = new System.Windows.Forms.CheckBox();
            this.ddlfactoryname = new System.Windows.Forms.ComboBox();
            this.button1 = new System.Windows.Forms.Button();
            this.btnsearch = new System.Windows.Forms.Button();
            this.gvLayerbaseTotalCutqty = new System.Windows.Forms.DataGridView();
            this.chkSelect1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.gvlayqtylist = new System.Windows.Forms.DataGridView();
            this.txtlayno = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.TXTMARKERID = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.TXTPONO = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btngeneratebarcode = new System.Windows.Forms.Button();
            this.gvoperationlist = new System.Windows.Forms.DataGridView();
            this.chkselect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.button3 = new System.Windows.Forms.Button();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.gvView = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvLayerbaseTotalCutqty)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvlayqtylist)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvoperationlist)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvView)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.SkyBlue;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.tabControl1);
            this.panel1.Controls.Add(this.button3);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.btnsearch);
            this.panel1.Controls.Add(this.gvLayerbaseTotalCutqty);
            this.panel1.Controls.Add(this.gvlayqtylist);
            this.panel1.Controls.Add(this.txtlayno);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.TXTMARKERID);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.TXTPONO);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1312, 704);
            this.panel1.TabIndex = 1;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.CadetBlue;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button2.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Location = new System.Drawing.Point(27, 32);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(81, 29);
            this.button2.TabIndex = 351;
            this.button2.Text = "&Select All";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // chkSelectFcy
            // 
            this.chkSelectFcy.AutoSize = true;
            this.chkSelectFcy.Location = new System.Drawing.Point(729, 14);
            this.chkSelectFcy.Name = "chkSelectFcy";
            this.chkSelectFcy.Size = new System.Drawing.Size(134, 17);
            this.chkSelectFcy.TabIndex = 350;
            this.chkSelectFcy.Text = "Select Factory To Plan";
            this.chkSelectFcy.UseVisualStyleBackColor = true;
            this.chkSelectFcy.CheckedChanged += new System.EventHandler(this.chkSelectFcy_CheckedChanged);
            // 
            // ddlfactoryname
            // 
            this.ddlfactoryname.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlfactoryname.FormattingEnabled = true;
            this.ddlfactoryname.Items.AddRange(new object[] {
            "EURO",
            "UGF",
            "INDIA"});
            this.ddlfactoryname.Location = new System.Drawing.Point(885, 18);
            this.ddlfactoryname.Name = "ddlfactoryname";
            this.ddlfactoryname.Size = new System.Drawing.Size(340, 21);
            this.ddlfactoryname.TabIndex = 349;
            this.ddlfactoryname.Visible = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.CadetBlue;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(6, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(200, 36);
            this.button1.TabIndex = 348;
            this.button1.Text = "&Refresh";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnsearch
            // 
            this.btnsearch.BackColor = System.Drawing.Color.CadetBlue;
            this.btnsearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnsearch.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearch.ForeColor = System.Drawing.Color.White;
            this.btnsearch.Location = new System.Drawing.Point(608, 2);
            this.btnsearch.Name = "btnsearch";
            this.btnsearch.Size = new System.Drawing.Size(200, 36);
            this.btnsearch.TabIndex = 347;
            this.btnsearch.Text = "&Show Laywise SzQty";
            this.btnsearch.UseVisualStyleBackColor = false;
            this.btnsearch.Click += new System.EventHandler(this.btnsearch_Click);
            // 
            // gvLayerbaseTotalCutqty
            // 
            this.gvLayerbaseTotalCutqty.AllowUserToAddRows = false;
            this.gvLayerbaseTotalCutqty.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvLayerbaseTotalCutqty.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkSelect1});
            this.gvLayerbaseTotalCutqty.Location = new System.Drawing.Point(30, 63);
            this.gvLayerbaseTotalCutqty.Name = "gvLayerbaseTotalCutqty";
            this.gvLayerbaseTotalCutqty.Size = new System.Drawing.Size(569, 275);
            this.gvLayerbaseTotalCutqty.TabIndex = 310;
            this.gvLayerbaseTotalCutqty.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvLayerbaseTotalCutqty_CellClick);
            this.gvLayerbaseTotalCutqty.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvLayerbaseTotalCutqty_CellContentClick);
            this.gvLayerbaseTotalCutqty.CurrentCellDirtyStateChanged += new System.EventHandler(this.gvLayerbaseTotalCutqty_CurrentCellDirtyStateChanged);
            this.gvLayerbaseTotalCutqty.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvLayerbaseTotalCutqty_RowPostPaint);
            // 
            // chkSelect1
            // 
            this.chkSelect1.HeaderText = "Select";
            this.chkSelect1.Name = "chkSelect1";
            // 
            // gvlayqtylist
            // 
            this.gvlayqtylist.AllowUserToAddRows = false;
            this.gvlayqtylist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvlayqtylist.Location = new System.Drawing.Point(608, 44);
            this.gvlayqtylist.Name = "gvlayqtylist";
            this.gvlayqtylist.Size = new System.Drawing.Size(694, 294);
            this.gvlayqtylist.TabIndex = 309;
            this.gvlayqtylist.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvlayqtylist_CellContentClick);
            this.gvlayqtylist.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvlayqtylist_RowPostPaint);
            this.gvlayqtylist.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.gvlayqtylist_RowPrePaint);
            // 
            // txtlayno
            // 
            this.txtlayno.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtlayno.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtlayno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtlayno.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtlayno.Location = new System.Drawing.Point(891, 8);
            this.txtlayno.Name = "txtlayno";
            this.txtlayno.Size = new System.Drawing.Size(158, 20);
            this.txtlayno.TabIndex = 308;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(834, 11);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 15);
            this.label3.TabIndex = 307;
            this.label3.Text = "LAY NO:";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // TXTMARKERID
            // 
            this.TXTMARKERID.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TXTMARKERID.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.TXTMARKERID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTMARKERID.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTMARKERID.Location = new System.Drawing.Point(396, 6);
            this.TXTMARKERID.Name = "TXTMARKERID";
            this.TXTMARKERID.Size = new System.Drawing.Size(171, 20);
            this.TXTMARKERID.TabIndex = 306;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(345, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(32, 15);
            this.label2.TabIndex = 305;
            this.label2.Text = "M-ID";
            // 
            // TXTPONO
            // 
            this.TXTPONO.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TXTPONO.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.TXTPONO.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTPONO.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTPONO.Location = new System.Drawing.Point(85, 6);
            this.TXTPONO.Name = "TXTPONO";
            this.TXTPONO.Size = new System.Drawing.Size(210, 20);
            this.TXTPONO.TabIndex = 263;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(30, 8);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 15);
            this.label1.TabIndex = 262;
            this.label1.Text = "PO NO :";
            // 
            // btngeneratebarcode
            // 
            this.btngeneratebarcode.BackColor = System.Drawing.Color.Gray;
            this.btngeneratebarcode.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btngeneratebarcode.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btngeneratebarcode.ForeColor = System.Drawing.Color.White;
            this.btngeneratebarcode.Location = new System.Drawing.Point(729, 65);
            this.btngeneratebarcode.Name = "btngeneratebarcode";
            this.btngeneratebarcode.Size = new System.Drawing.Size(496, 244);
            this.btngeneratebarcode.TabIndex = 304;
            this.btngeneratebarcode.Text = "&Allocation";
            this.btngeneratebarcode.UseVisualStyleBackColor = false;
            this.btngeneratebarcode.Click += new System.EventHandler(this.btngeneratebarcode_Click);
            // 
            // gvoperationlist
            // 
            this.gvoperationlist.AllowUserToAddRows = false;
            this.gvoperationlist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvoperationlist.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkselect});
            this.gvoperationlist.Location = new System.Drawing.Point(6, 45);
            this.gvoperationlist.Name = "gvoperationlist";
            this.gvoperationlist.Size = new System.Drawing.Size(705, 264);
            this.gvoperationlist.TabIndex = 0;
            this.gvoperationlist.CurrentCellDirtyStateChanged += new System.EventHandler(this.gvoperationlist_CurrentCellDirtyStateChanged);
            this.gvoperationlist.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvoperationlist_RowPostPaint);
            // 
            // chkselect
            // 
            this.chkselect.Frozen = true;
            this.chkselect.HeaderText = "select";
            this.chkselect.Name = "chkselect";
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.CadetBlue;
            this.button3.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button3.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Location = new System.Drawing.Point(134, 32);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(97, 29);
            this.button3.TabIndex = 352;
            this.button3.Text = "&UnSelect All";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Location = new System.Drawing.Point(27, 344);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1277, 355);
            this.tabControl1.TabIndex = 1;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.Honeydew;
            this.tabPage1.Controls.Add(this.gvoperationlist);
            this.tabPage1.Controls.Add(this.button1);
            this.tabPage1.Controls.Add(this.chkSelectFcy);
            this.tabPage1.Controls.Add(this.ddlfactoryname);
            this.tabPage1.Controls.Add(this.btngeneratebarcode);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1269, 329);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "OPERATION BASE LAYER ALLOCATION";
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.Tan;
            this.tabPage2.Controls.Add(this.gvView);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1269, 329);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "ALLOCATED VIEW";
            // 
            // gvView
            // 
            this.gvView.AllowUserToAddRows = false;
            this.gvView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvView.Location = new System.Drawing.Point(5, 7);
            this.gvView.Name = "gvView";
            this.gvView.Size = new System.Drawing.Size(1260, 317);
            this.gvView.TabIndex = 310;
            this.gvView.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvView_RowPostPaint);
            // 
            // LayerwiseOperationAllocation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1312, 704);
            this.Controls.Add(this.panel1);
            this.Name = "LayerwiseOperationAllocation";
            this.Text = "LayerwiseOperationAllocation";
            this.Load += new System.EventHandler(this.LayerwiseOperationAllocation_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvLayerbaseTotalCutqty)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvlayqtylist)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvoperationlist)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gvView)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtlayno;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox TXTMARKERID;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox TXTPONO;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btngeneratebarcode;
        private System.Windows.Forms.DataGridView gvoperationlist;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkselect;
        private System.Windows.Forms.DataGridView gvlayqtylist;
        private System.Windows.Forms.DataGridView gvLayerbaseTotalCutqty;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkSelect1;
        private System.Windows.Forms.Button btnsearch;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.ComboBox ddlfactoryname;
        private System.Windows.Forms.CheckBox chkSelectFcy;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.DataGridView gvView;
    }
}