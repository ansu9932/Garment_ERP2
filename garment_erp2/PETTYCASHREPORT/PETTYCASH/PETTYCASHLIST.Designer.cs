namespace garment_erp2.PETTYCASH
{
    partial class PETTYCASHLIST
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
            this.CHKPENDING = new System.Windows.Forms.CheckBox();
            this.button1 = new System.Windows.Forms.Button();
            this.btnselectall = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.rbtpaid = new System.Windows.Forms.RadioButton();
            this.RBTUNPAID = new System.Windows.Forms.RadioButton();
            this.btnprint = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lbltotalamt = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gvpettycashrequisition = new System.Windows.Forms.DataGridView();
            this.chkselect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridViewCheckBoxColumn1 = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.label18 = new System.Windows.Forms.Label();
            this.txtsearchrequestid = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvpettycashrequisition)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.label18);
            this.panel1.Controls.Add(this.CHKPENDING);
            this.panel1.Controls.Add(this.txtsearchrequestid);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.btnselectall);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.btnprint);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.gvpettycashrequisition);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1277, 589);
            this.panel1.TabIndex = 4;
            // 
            // CHKPENDING
            // 
            this.CHKPENDING.AutoSize = true;
            this.CHKPENDING.Location = new System.Drawing.Point(318, 63);
            this.CHKPENDING.Name = "CHKPENDING";
            this.CHKPENDING.Size = new System.Drawing.Size(75, 17);
            this.CHKPENDING.TabIndex = 335;
            this.CHKPENDING.Text = "PENDING";
            this.CHKPENDING.UseVisualStyleBackColor = true;
            this.CHKPENDING.CheckedChanged += new System.EventHandler(this.CHKPENDING_CheckedChanged);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.White;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button1.Location = new System.Drawing.Point(143, 63);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(135, 34);
            this.button1.TabIndex = 334;
            this.button1.Text = "&unselect all";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnselectall
            // 
            this.btnselectall.BackColor = System.Drawing.Color.White;
            this.btnselectall.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnselectall.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnselectall.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnselectall.Location = new System.Drawing.Point(15, 63);
            this.btnselectall.Name = "btnselectall";
            this.btnselectall.Size = new System.Drawing.Size(108, 34);
            this.btnselectall.TabIndex = 333;
            this.btnselectall.Text = "&select all";
            this.btnselectall.UseVisualStyleBackColor = false;
            this.btnselectall.Click += new System.EventHandler(this.btnselectall_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.rbtpaid);
            this.panel3.Controls.Add(this.RBTUNPAID);
            this.panel3.Location = new System.Drawing.Point(143, 7);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(220, 34);
            this.panel3.TabIndex = 332;
            // 
            // rbtpaid
            // 
            this.rbtpaid.AutoSize = true;
            this.rbtpaid.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbtpaid.Location = new System.Drawing.Point(107, 3);
            this.rbtpaid.Name = "rbtpaid";
            this.rbtpaid.Size = new System.Drawing.Size(65, 24);
            this.rbtpaid.TabIndex = 1;
            this.rbtpaid.Text = "PAID";
            this.rbtpaid.UseVisualStyleBackColor = true;
            this.rbtpaid.CheckedChanged += new System.EventHandler(this.rbtpaid_CheckedChanged);
            // 
            // RBTUNPAID
            // 
            this.RBTUNPAID.AutoSize = true;
            this.RBTUNPAID.Checked = true;
            this.RBTUNPAID.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RBTUNPAID.Location = new System.Drawing.Point(3, 3);
            this.RBTUNPAID.Name = "RBTUNPAID";
            this.RBTUNPAID.Size = new System.Drawing.Size(88, 24);
            this.RBTUNPAID.TabIndex = 0;
            this.RBTUNPAID.TabStop = true;
            this.RBTUNPAID.Text = "UNPAID";
            this.RBTUNPAID.UseVisualStyleBackColor = true;
            this.RBTUNPAID.CheckedChanged += new System.EventHandler(this.RBTUNPAID_CheckedChanged);
            // 
            // btnprint
            // 
            this.btnprint.BackColor = System.Drawing.Color.White;
            this.btnprint.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnprint.Font = new System.Drawing.Font("Verdana", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnprint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.btnprint.Location = new System.Drawing.Point(15, 10);
            this.btnprint.Name = "btnprint";
            this.btnprint.Size = new System.Drawing.Size(108, 34);
            this.btnprint.TabIndex = 331;
            this.btnprint.Text = "&print";
            this.btnprint.UseVisualStyleBackColor = false;
            this.btnprint.Click += new System.EventHandler(this.btnprint_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.SkyBlue;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.lbltotalamt);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Location = new System.Drawing.Point(10, 607);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1313, 47);
            this.panel2.TabIndex = 329;
            // 
            // lbltotalamt
            // 
            this.lbltotalamt.AutoSize = true;
            this.lbltotalamt.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.lbltotalamt.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lbltotalamt.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotalamt.ForeColor = System.Drawing.Color.Black;
            this.lbltotalamt.Location = new System.Drawing.Point(320, 7);
            this.lbltotalamt.Name = "lbltotalamt";
            this.lbltotalamt.Size = new System.Drawing.Size(21, 22);
            this.lbltotalamt.TabIndex = 1;
            this.lbltotalamt.Text = "0";
            this.lbltotalamt.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(3, 4);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(195, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "TOTAL AMT(AED) :";
            this.label2.Visible = false;
            // 
            // gvpettycashrequisition
            // 
            this.gvpettycashrequisition.AllowUserToAddRows = false;
            this.gvpettycashrequisition.AllowUserToOrderColumns = true;
            this.gvpettycashrequisition.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvpettycashrequisition.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.chkselect});
            this.gvpettycashrequisition.Location = new System.Drawing.Point(12, 103);
            this.gvpettycashrequisition.Name = "gvpettycashrequisition";
            this.gvpettycashrequisition.Size = new System.Drawing.Size(1253, 472);
            this.gvpettycashrequisition.TabIndex = 328;
            this.gvpettycashrequisition.CurrentCellDirtyStateChanged += new System.EventHandler(this.gvpettycashrequisition_CurrentCellDirtyStateChanged);
            // 
            // chkselect
            // 
            this.chkselect.Frozen = true;
            this.chkselect.HeaderText = "SELECT";
            this.chkselect.Name = "chkselect";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(499, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(306, 41);
            this.label1.TabIndex = 0;
            this.label1.Text = "PETTY CASH LIST";
            // 
            // dataGridViewCheckBoxColumn1
            // 
            this.dataGridViewCheckBoxColumn1.Frozen = true;
            this.dataGridViewCheckBoxColumn1.HeaderText = "SELECT";
            this.dataGridViewCheckBoxColumn1.Name = "dataGridViewCheckBoxColumn1";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(884, 73);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(124, 15);
            this.label18.TabIndex = 297;
            this.label18.Text = "Enter Request ID :";
            // 
            // txtsearchrequestid
            // 
            this.txtsearchrequestid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsearchrequestid.Location = new System.Drawing.Point(1014, 73);
            this.txtsearchrequestid.Name = "txtsearchrequestid";
            this.txtsearchrequestid.Size = new System.Drawing.Size(249, 20);
            this.txtsearchrequestid.TabIndex = 296;
            this.txtsearchrequestid.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtsearchrequestid_KeyDown);
            // 
            // PETTYCASHLIST
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1277, 589);
            this.Controls.Add(this.panel1);
            this.Name = "PETTYCASHLIST";
            this.Text = "PETTYCASHLIST";
            this.Load += new System.EventHandler(this.PETTYCASHLIST_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvpettycashrequisition)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lbltotalamt;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView gvpettycashrequisition;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnprint;
        private System.Windows.Forms.DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn1;
        private System.Windows.Forms.DataGridViewCheckBoxColumn chkselect;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.RadioButton rbtpaid;
        private System.Windows.Forms.RadioButton RBTUNPAID;
        private System.Windows.Forms.Button btnselectall;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.CheckBox CHKPENDING;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox txtsearchrequestid;
    }
}