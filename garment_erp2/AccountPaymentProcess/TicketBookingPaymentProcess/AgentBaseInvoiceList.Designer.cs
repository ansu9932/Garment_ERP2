namespace garment_erp2.AccountPaymentProcess.TicketBookingPaymentProcess
{
    partial class AgentBaseInvoiceList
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.gvAwaitingInvoiceno = new System.Windows.Forms.DataGridView();
            this.button1 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.gvPendingInvoice = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvAwaitingInvoiceno)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPendingInvoice)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightBlue;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.gvAwaitingInvoiceno);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.gvPendingInvoice);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1295, 589);
            this.panel1.TabIndex = 4;
            // 
            // gvAwaitingInvoiceno
            // 
            this.gvAwaitingInvoiceno.AllowUserToAddRows = false;
            this.gvAwaitingInvoiceno.AllowUserToDeleteRows = false;
            this.gvAwaitingInvoiceno.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvAwaitingInvoiceno.DefaultCellStyle = dataGridViewCellStyle1;
            this.gvAwaitingInvoiceno.Location = new System.Drawing.Point(20, 325);
            this.gvAwaitingInvoiceno.Name = "gvAwaitingInvoiceno";
            this.gvAwaitingInvoiceno.ReadOnly = true;
            this.gvAwaitingInvoiceno.Size = new System.Drawing.Size(1022, 251);
            this.gvAwaitingInvoiceno.TabIndex = 427;
            this.gvAwaitingInvoiceno.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvAwaitingInvoiceno_CellClick);
            this.gvAwaitingInvoiceno.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.button1.Font = new System.Drawing.Font("Verdana", 25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button1.Location = new System.Drawing.Point(1048, 325);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(309, 251);
            this.button1.TabIndex = 426;
            this.button1.Text = "&Rdy To Make Payment";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label2.Font = new System.Drawing.Font("Verdana", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Blue;
            this.label2.Location = new System.Drawing.Point(20, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(261, 19);
            this.label2.TabIndex = 423;
            this.label2.Text = "Pending Invoice Agent Wise List";
            // 
            // gvPendingInvoice
            // 
            this.gvPendingInvoice.AllowUserToAddRows = false;
            this.gvPendingInvoice.AllowUserToDeleteRows = false;
            this.gvPendingInvoice.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Verdana", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvPendingInvoice.DefaultCellStyle = dataGridViewCellStyle2;
            this.gvPendingInvoice.Location = new System.Drawing.Point(20, 42);
            this.gvPendingInvoice.Name = "gvPendingInvoice";
            this.gvPendingInvoice.ReadOnly = true;
            this.gvPendingInvoice.Size = new System.Drawing.Size(1022, 257);
            this.gvPendingInvoice.TabIndex = 422;
            this.gvPendingInvoice.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvPendingInvoice_CellClick);
            // 
            // AgentBaseInvoiceList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1295, 589);
            this.Controls.Add(this.panel1);
            this.Name = "AgentBaseInvoiceList";
            this.Text = "AgentBaseInvoiceList";
            this.Load += new System.EventHandler(this.AgentBaseInvoiceList_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvAwaitingInvoiceno)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gvPendingInvoice)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView gvPendingInvoice;
        private System.Windows.Forms.DataGridView gvAwaitingInvoiceno;
    }
}