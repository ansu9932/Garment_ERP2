namespace garment_erp2.fabricstore
{
    partial class FABRICRECEIVEDCONFORMATION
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
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.button1 = new System.Windows.Forms.Button();
            this.GVSUMMARY = new System.Windows.Forms.DataGridView();
            this.btnreceived = new System.Windows.Forms.Button();
            this.btnmasterSearch = new System.Windows.Forms.Button();
            this.gvrollsentlist = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.TXTPONO_RXC = new System.Windows.Forms.TextBox();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.dataGridViewCheckBoxColumn2 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.chkselect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.panel1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVSUMMARY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvrollsentlist)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.tabControl1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.TXTPONO_RXC);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1320, 710);
            this.panel1.TabIndex = 0;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Location = new System.Drawing.Point(41, 46);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1266, 582);
            this.tabControl1.TabIndex = 266;
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.tabPage1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tabPage1.Controls.Add(this.button1);
            this.tabPage1.Controls.Add(this.GVSUMMARY);
            this.tabPage1.Controls.Add(this.btnreceived);
            this.tabPage1.Controls.Add(this.btnmasterSearch);
            this.tabPage1.Controls.Add(this.gvrollsentlist);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1258, 556);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "FABRIC RECEIVED VOUCHER";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Teal;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(115, 2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(80, 43);
            this.button1.TabIndex = 270;
            this.button1.Text = "&UN SELECT ALL";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // GVSUMMARY
            // 
            this.GVSUMMARY.AllowUserToAddRows = false;
            this.GVSUMMARY.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVSUMMARY.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewCheckBoxColumn1});
            this.GVSUMMARY.Location = new System.Drawing.Point(6, 382);
            this.GVSUMMARY.Name = "GVSUMMARY";
            this.GVSUMMARY.Size = new System.Drawing.Size(1234, 102);
            this.GVSUMMARY.TabIndex = 269;
            this.GVSUMMARY.CurrentCellDirtyStateChanged += new System.EventHandler(this.GVSUMMARY_CurrentCellDirtyStateChanged);
            // 
            // btnreceived
            // 
            this.btnreceived.BackColor = System.Drawing.Color.Teal;
            this.btnreceived.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnreceived.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnreceived.ForeColor = System.Drawing.Color.White;
            this.btnreceived.Location = new System.Drawing.Point(291, 6);
            this.btnreceived.Name = "btnreceived";
            this.btnreceived.Size = new System.Drawing.Size(95, 28);
            this.btnreceived.TabIndex = 268;
            this.btnreceived.Text = "&RECEIVED";
            this.btnreceived.UseVisualStyleBackColor = false;
            this.btnreceived.Click += new System.EventHandler(this.btnreceived_Click);
            // 
            // btnmasterSearch
            // 
            this.btnmasterSearch.BackColor = System.Drawing.Color.Teal;
            this.btnmasterSearch.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnmasterSearch.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnmasterSearch.ForeColor = System.Drawing.Color.White;
            this.btnmasterSearch.Location = new System.Drawing.Point(6, 2);
            this.btnmasterSearch.Name = "btnmasterSearch";
            this.btnmasterSearch.Size = new System.Drawing.Size(84, 43);
            this.btnmasterSearch.TabIndex = 267;
            this.btnmasterSearch.Text = "&SELECT ALL";
            this.btnmasterSearch.UseVisualStyleBackColor = false;
            this.btnmasterSearch.Click += new System.EventHandler(this.btnmasterSearch_Click);
            // 
            // gvrollsentlist
            // 
            this.gvrollsentlist.AllowUserToAddRows = false;
            this.gvrollsentlist.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvrollsentlist.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkselect});
            this.gvrollsentlist.Location = new System.Drawing.Point(6, 51);
            this.gvrollsentlist.Name = "gvrollsentlist";
            this.gvrollsentlist.Size = new System.Drawing.Size(1234, 314);
            this.gvrollsentlist.TabIndex = 0;
            this.gvrollsentlist.CurrentCellDirtyStateChanged += new System.EventHandler(this.gvrollsentlist_CurrentCellDirtyStateChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(38, 22);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 13);
            this.label2.TabIndex = 265;
            this.label2.Text = "PO NO :";
            // 
            // TXTPONO_RXC
            // 
            this.TXTPONO_RXC.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTPONO_RXC.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTPONO_RXC.Location = new System.Drawing.Point(105, 20);
            this.TXTPONO_RXC.Name = "TXTPONO_RXC";
            this.TXTPONO_RXC.Size = new System.Drawing.Size(240, 20);
            this.TXTPONO_RXC.TabIndex = 264;
            this.TXTPONO_RXC.KeyDown += new System.Windows.Forms.KeyEventHandler(this.TXTPONO_RXC_KeyDown);
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.HeaderText = "SELECT";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            // 
            // dataGridViewCheckBoxColumn2
            // 
            this.dataGridViewCheckBoxColumn2.HeaderText = "SELECT";
            this.dataGridViewCheckBoxColumn2.Name = "dataGridViewCheckBoxColumn2";
            // 
            // chkselect
            // 
            this.chkselect.HeaderText = "SELECT";
            this.chkselect.Name = "chkselect";
            // 
            // FABRICRECEIVEDCONFORMATION
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1320, 710);
            this.Controls.Add(this.panel1);
            this.Name = "FABRICRECEIVEDCONFORMATION";
            this.Text = "FABRIC RECEIVED CONFORMATION";
            this.Load += new System.EventHandler(this.FABRICRECEIVEDCONFORMATION_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.GVSUMMARY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvrollsentlist)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox TXTPONO_RXC;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.DataGridView gvrollsentlist;
        private System.Windows.Forms.Button btnreceived;
        private System.Windows.Forms.Button btnmasterSearch;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkselect;
        private System.Windows.Forms.DataGridView GVSUMMARY;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn2;
    }
}