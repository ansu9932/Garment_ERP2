namespace garment_erp2.AccountPaymentProcess
{
    partial class SUPPLIERBASEREPORTOUTSTANDING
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.rbttrims = new System.Windows.Forms.RadioButton();
            this.rbtfabric = new System.Windows.Forms.RadioButton();
            this.lbltype = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.gvhistrylpono = new System.Windows.Forms.DataGridView();
            this.pnlAdd.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvhistrylpono)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlAdd
            // 
            this.pnlAdd.BackColor = System.Drawing.Color.Linen;
            this.pnlAdd.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlAdd.Controls.Add(this.panel1);
            this.pnlAdd.Controls.Add(this.lbltype);
            this.pnlAdd.Controls.Add(this.textBox1);
            this.pnlAdd.Controls.Add(this.dataGridView1);
            this.pnlAdd.Controls.Add(this.gvhistrylpono);
            this.pnlAdd.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlAdd.Location = new System.Drawing.Point(0, 0);
            this.pnlAdd.Name = "pnlAdd";
            this.pnlAdd.Size = new System.Drawing.Size(1300, 602);
            this.pnlAdd.TabIndex = 438;
            // 
            // panel1
            // 
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.rbttrims);
            this.panel1.Controls.Add(this.rbtfabric);
            this.panel1.Location = new System.Drawing.Point(654, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(270, 27);
            this.panel1.TabIndex = 451;
            // 
            // rbttrims
            // 
            this.rbttrims.AutoSize = true;
            this.rbttrims.Location = new System.Drawing.Point(130, 3);
            this.rbttrims.Name = "rbttrims";
            this.rbttrims.Size = new System.Drawing.Size(59, 17);
            this.rbttrims.TabIndex = 454;
            this.rbttrims.TabStop = true;
            this.rbttrims.Text = "TRIMS";
            this.rbttrims.UseVisualStyleBackColor = true;
            this.rbttrims.CheckedChanged += new System.EventHandler(this.rbttrims_CheckedChanged);
            // 
            // rbtfabric
            // 
            this.rbtfabric.AutoSize = true;
            this.rbtfabric.Location = new System.Drawing.Point(21, 3);
            this.rbtfabric.Name = "rbtfabric";
            this.rbtfabric.Size = new System.Drawing.Size(66, 17);
            this.rbtfabric.TabIndex = 453;
            this.rbtfabric.TabStop = true;
            this.rbtfabric.Text = "FABRIC ";
            this.rbtfabric.UseVisualStyleBackColor = true;
            this.rbtfabric.CheckedChanged += new System.EventHandler(this.rbtfabric_CheckedChanged);
            // 
            // lbltype
            // 
            this.lbltype.AutoSize = true;
            this.lbltype.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbltype.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltype.Location = new System.Drawing.Point(930, 26);
            this.lbltype.Name = "lbltype";
            this.lbltype.Size = new System.Drawing.Size(18, 16);
            this.lbltype.TabIndex = 450;
            this.lbltype.Text = "0";
            // 
            // textBox1
            // 
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.textBox1.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(930, 45);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(360, 23);
            this.textBox1.TabIndex = 449;
            this.textBox1.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AllowUserToOrderColumns = true;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Verdana", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.Location = new System.Drawing.Point(930, 74);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(369, 523);
            this.dataGridView1.TabIndex = 327;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellClick);
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // gvhistrylpono
            // 
            this.gvhistrylpono.AllowUserToAddRows = false;
            this.gvhistrylpono.AllowUserToDeleteRows = false;
            this.gvhistrylpono.AllowUserToOrderColumns = true;
            this.gvhistrylpono.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Verdana", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvhistrylpono.DefaultCellStyle = dataGridViewCellStyle2;
            this.gvhistrylpono.Location = new System.Drawing.Point(11, 33);
            this.gvhistrylpono.Name = "gvhistrylpono";
            this.gvhistrylpono.Size = new System.Drawing.Size(913, 562);
            this.gvhistrylpono.TabIndex = 326;
            this.gvhistrylpono.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvhistrylpono_CellContentClick);
            // 
            // SUPPLIERBASEREPORTOUTSTANDING
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1300, 602);
            this.Controls.Add(this.pnlAdd);
            this.Name = "SUPPLIERBASEREPORTOUTSTANDING";
            this.Text = "SUPPLIERBASEREPORTOUTSTANDING";
            this.Load += new System.EventHandler(this.SUPPLIERBASEREPORTOUTSTANDING_Load);
            this.pnlAdd.ResumeLayout(false);
            this.pnlAdd.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvhistrylpono)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlAdd;
        private System.Windows.Forms.DataGridView gvhistrylpono;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label lbltype;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton rbttrims;
        private System.Windows.Forms.RadioButton rbtfabric;
    }
}