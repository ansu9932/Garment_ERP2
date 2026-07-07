namespace garment_erp2.HRMS_PROJECT.Employee
{
    partial class EmployeeDisiplinaryList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EmployeeDisiplinaryList));
            this.pnlvsaAttHistry = new System.Windows.Forms.Panel();
            this.pbemp = new System.Windows.Forms.PictureBox();
            this.txtSubjectName = new System.Windows.Forms.ComboBox();
            this.ddlcurrency = new System.Windows.Forms.ComboBox();
            this.gvEmpList = new System.Windows.Forms.DataGridView();
            this.gvDisiplinaryAction = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.txtfineamt = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtStatement = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtempid = new System.Windows.Forms.TextBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.pnlvsaAttHistry.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbemp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvEmpList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDisiplinaryAction)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlvsaAttHistry
            // 
            this.pnlvsaAttHistry.BackgroundImage = global::garment_erp2.Properties.Resources.whatupp;
            this.pnlvsaAttHistry.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlvsaAttHistry.Controls.Add(this.pbemp);
            this.pnlvsaAttHistry.Controls.Add(this.txtSubjectName);
            this.pnlvsaAttHistry.Controls.Add(this.ddlcurrency);
            this.pnlvsaAttHistry.Controls.Add(this.gvEmpList);
            this.pnlvsaAttHistry.Controls.Add(this.gvDisiplinaryAction);
            this.pnlvsaAttHistry.Controls.Add(this.label5);
            this.pnlvsaAttHistry.Controls.Add(this.txtfineamt);
            this.pnlvsaAttHistry.Controls.Add(this.label6);
            this.pnlvsaAttHistry.Controls.Add(this.label3);
            this.pnlvsaAttHistry.Controls.Add(this.txtStatement);
            this.pnlvsaAttHistry.Controls.Add(this.label1);
            this.pnlvsaAttHistry.Controls.Add(this.label2);
            this.pnlvsaAttHistry.Controls.Add(this.txtempid);
            this.pnlvsaAttHistry.Controls.Add(this.btnClear);
            this.pnlvsaAttHistry.Controls.Add(this.btnSave);
            this.pnlvsaAttHistry.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlvsaAttHistry.Location = new System.Drawing.Point(0, 0);
            this.pnlvsaAttHistry.Name = "pnlvsaAttHistry";
            this.pnlvsaAttHistry.Size = new System.Drawing.Size(1310, 560);
            this.pnlvsaAttHistry.TabIndex = 420;
            // 
            // pbemp
            // 
            this.pbemp.BackColor = System.Drawing.Color.Transparent;
            this.pbemp.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.pbemp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbemp.Image = ((System.Drawing.Image)(resources.GetObject("pbemp.Image")));
            this.pbemp.Location = new System.Drawing.Point(1029, 33);
            this.pbemp.Name = "pbemp";
            this.pbemp.Size = new System.Drawing.Size(237, 187);
            this.pbemp.TabIndex = 450;
            this.pbemp.TabStop = false;
            // 
            // txtSubjectName
            // 
            this.txtSubjectName.FormattingEnabled = true;
            this.txtSubjectName.Location = new System.Drawing.Point(281, 83);
            this.txtSubjectName.Name = "txtSubjectName";
            this.txtSubjectName.Size = new System.Drawing.Size(239, 21);
            this.txtSubjectName.TabIndex = 428;
            this.txtSubjectName.SelectedIndexChanged += new System.EventHandler(this.txtSubjectName_SelectedIndexChanged);
            this.txtSubjectName.SelectedValueChanged += new System.EventHandler(this.txtSubjectName_SelectedValueChanged);
            // 
            // ddlcurrency
            // 
            this.ddlcurrency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlcurrency.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ddlcurrency.FormattingEnabled = true;
            this.ddlcurrency.Location = new System.Drawing.Point(540, 284);
            this.ddlcurrency.Name = "ddlcurrency";
            this.ddlcurrency.Size = new System.Drawing.Size(230, 24);
            this.ddlcurrency.TabIndex = 427;
            // 
            // gvEmpList
            // 
            this.gvEmpList.AllowUserToAddRows = false;
            this.gvEmpList.AllowUserToDeleteRows = false;
            this.gvEmpList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvEmpList.Location = new System.Drawing.Point(22, 465);
            this.gvEmpList.Name = "gvEmpList";
            this.gvEmpList.ReadOnly = true;
            this.gvEmpList.Size = new System.Drawing.Size(1244, 90);
            this.gvEmpList.TabIndex = 426;
            // 
            // gvDisiplinaryAction
            // 
            this.gvDisiplinaryAction.AllowUserToAddRows = false;
            this.gvDisiplinaryAction.AllowUserToDeleteRows = false;
            this.gvDisiplinaryAction.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvDisiplinaryAction.Location = new System.Drawing.Point(22, 364);
            this.gvDisiplinaryAction.Name = "gvDisiplinaryAction";
            this.gvDisiplinaryAction.ReadOnly = true;
            this.gvDisiplinaryAction.Size = new System.Drawing.Size(1244, 86);
            this.gvDisiplinaryAction.TabIndex = 425;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 20F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(540, 8);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(432, 33);
            this.label5.TabIndex = 411;
            this.label5.Text = "EMPLOYEE DISIPLINERY ACTION";
            // 
            // txtfineamt
            // 
            this.txtfineamt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtfineamt.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtfineamt.Location = new System.Drawing.Point(281, 284);
            this.txtfineamt.Name = "txtfineamt";
            this.txtfineamt.Size = new System.Drawing.Size(239, 23);
            this.txtfineamt.TabIndex = 422;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(22, 290);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(100, 17);
            this.label6.TabIndex = 420;
            this.label6.Text = "FINE Amount :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(22, 128);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 17);
            this.label3.TabIndex = 418;
            this.label3.Text = "STATEMENT ";
            // 
            // txtStatement
            // 
            this.txtStatement.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.txtStatement.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStatement.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStatement.Location = new System.Drawing.Point(281, 128);
            this.txtStatement.MaxLength = 50000;
            this.txtStatement.Multiline = true;
            this.txtStatement.Name = "txtStatement";
            this.txtStatement.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtStatement.Size = new System.Drawing.Size(714, 150);
            this.txtStatement.TabIndex = 417;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(22, 83);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(121, 17);
            this.label1.TabIndex = 416;
            this.label1.Text = "SUBJECT NAME :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(22, 43);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 17);
            this.label2.TabIndex = 414;
            this.label2.Text = "EMP ID :";
            // 
            // txtempid
            // 
            this.txtempid.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtempid.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtempid.Location = new System.Drawing.Point(281, 43);
            this.txtempid.Name = "txtempid";
            this.txtempid.Size = new System.Drawing.Size(239, 23);
            this.txtempid.TabIndex = 0;
            this.txtempid.TextChanged += new System.EventHandler(this.txtempid_TextChanged);
            this.txtempid.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtempid_KeyDown);
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnClear.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClear.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.ForeColor = System.Drawing.Color.Black;
            this.btnClear.Location = new System.Drawing.Point(416, 325);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(104, 30);
            this.btnClear.TabIndex = 8;
            this.btnClear.Text = "&Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSave.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnSave.Font = new System.Drawing.Font("Verdana", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.Black;
            this.btnSave.Location = new System.Drawing.Point(281, 325);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(116, 30);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // EmployeeDisiplinaryList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1310, 560);
            this.Controls.Add(this.pnlvsaAttHistry);
            this.Name = "EmployeeDisiplinaryList";
            this.Text = "EmployeeDisiplinaryList";
            this.Load += new System.EventHandler(this.EmployeeDisiplinaryList_Load);
            this.pnlvsaAttHistry.ResumeLayout(false);
            this.pnlvsaAttHistry.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbemp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvEmpList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvDisiplinaryAction)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlvsaAttHistry;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtfineamt;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtStatement;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtempid;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.DataGridView gvEmpList;
        private System.Windows.Forms.DataGridView gvDisiplinaryAction;
        private System.Windows.Forms.ComboBox ddlcurrency;
        private System.Windows.Forms.ComboBox txtSubjectName;
        private System.Windows.Forms.PictureBox pbemp;
    }
}