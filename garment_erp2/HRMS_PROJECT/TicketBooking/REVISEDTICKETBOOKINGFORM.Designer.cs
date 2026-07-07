namespace garment_erp2.HRMS_PROJECT.TicketBooking
{
    partial class REVISEDTICKETBOOKINGFORM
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
            this.GVSEARCHEMPNAME = new System.Windows.Forms.DataGridView();
            this.label29 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.TXTSEARCHEMPNAME = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVSEARCHEMPNAME)).BeginInit();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightBlue;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.GVSEARCHEMPNAME);
            this.panel1.Controls.Add(this.label29);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1248, 665);
            this.panel1.TabIndex = 1;
            // 
            // GVSEARCHEMPNAME
            // 
            this.GVSEARCHEMPNAME.AllowUserToAddRows = false;
            this.GVSEARCHEMPNAME.AllowUserToDeleteRows = false;
            this.GVSEARCHEMPNAME.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.GVSEARCHEMPNAME.Location = new System.Drawing.Point(23, 89);
            this.GVSEARCHEMPNAME.Name = "GVSEARCHEMPNAME";
            this.GVSEARCHEMPNAME.ReadOnly = true;
            this.GVSEARCHEMPNAME.Size = new System.Drawing.Size(1212, 563);
            this.GVSEARCHEMPNAME.TabIndex = 495;
            this.GVSEARCHEMPNAME.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.GVSEARCHEMPNAME_CellClick);
            // 
            // label29
            // 
            this.label29.AutoSize = true;
            this.label29.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label29.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label29.Location = new System.Drawing.Point(18, 3);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(152, 17);
            this.label29.TabIndex = 474;
            this.label29.Text = "Ticket Booking Req. List :: ";
            // 
            // panel3
            // 
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.TXTSEARCHEMPNAME);
            this.panel3.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel3.Location = new System.Drawing.Point(23, 27);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(756, 56);
            this.panel3.TabIndex = 473;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(9, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(255, 17);
            this.label1.TabIndex = 475;
            this.label1.Text = "SEARCH EMPLOYEE FOR REVISED TICKET ";
            // 
            // TXTSEARCHEMPNAME
            // 
            this.TXTSEARCHEMPNAME.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.TXTSEARCHEMPNAME.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.TXTSEARCHEMPNAME.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTSEARCHEMPNAME.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TXTSEARCHEMPNAME.Location = new System.Drawing.Point(270, 11);
            this.TXTSEARCHEMPNAME.Name = "TXTSEARCHEMPNAME";
            this.TXTSEARCHEMPNAME.Size = new System.Drawing.Size(470, 23);
            this.TXTSEARCHEMPNAME.TabIndex = 6;
            this.TXTSEARCHEMPNAME.TextChanged += new System.EventHandler(this.TXTSEARCHEMPNAME_TextChanged);
            // 
            // REVISEDTICKETBOOKINGFORM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1248, 665);
            this.Controls.Add(this.panel1);
            this.Name = "REVISEDTICKETBOOKINGFORM";
            this.Text = "REVISED TICKET";
            this.Load += new System.EventHandler(this.REVISEDTICKETBOOKINGFORM_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.GVSEARCHEMPNAME)).EndInit();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView GVSEARCHEMPNAME;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.TextBox TXTSEARCHEMPNAME;
        private System.Windows.Forms.Label label1;
    }
}