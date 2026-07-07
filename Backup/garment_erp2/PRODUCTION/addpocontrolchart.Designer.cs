namespace garment_erp2.PRODUCTION
{
    partial class addpocontrolchart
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.txtpono = new System.Windows.Forms.TextBox();
            this.btnsearchpono = new System.Windows.Forms.Button();
            this.gvpowiseqty = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvpowiseqty)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.txtpono);
            this.panel1.Controls.Add(this.btnsearchpono);
            this.panel1.Controls.Add(this.gvpowiseqty);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1276, 613);
            this.panel1.TabIndex = 0;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(20, 71);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(47, 13);
            this.label2.TabIndex = 280;
            this.label2.Text = "PO NO :";
            // 
            // txtpono
            // 
            this.txtpono.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtpono.Location = new System.Drawing.Point(21, 89);
            this.txtpono.Name = "txtpono";
            this.txtpono.Size = new System.Drawing.Size(210, 20);
            this.txtpono.TabIndex = 277;
            this.txtpono.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtpono_KeyDown);
            // 
            // btnsearchpono
            // 
            this.btnsearchpono.BackColor = System.Drawing.Color.Teal;
            this.btnsearchpono.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnsearchpono.ForeColor = System.Drawing.Color.White;
            this.btnsearchpono.Location = new System.Drawing.Point(237, 86);
            this.btnsearchpono.Name = "btnsearchpono";
            this.btnsearchpono.Size = new System.Drawing.Size(74, 26);
            this.btnsearchpono.TabIndex = 276;
            this.btnsearchpono.Text = "&Search";
            this.btnsearchpono.UseVisualStyleBackColor = false;
            this.btnsearchpono.Click += new System.EventHandler(this.btnsearchpono_Click);
            // 
            // gvpowiseqty
            // 
            this.gvpowiseqty.AllowUserToAddRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvpowiseqty.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gvpowiseqty.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.Yellow;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvpowiseqty.DefaultCellStyle = dataGridViewCellStyle2;
            this.gvpowiseqty.Location = new System.Drawing.Point(23, 128);
            this.gvpowiseqty.Name = "gvpowiseqty";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvpowiseqty.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gvpowiseqty.Size = new System.Drawing.Size(1240, 467);
            this.gvpowiseqty.TabIndex = 1;
            this.gvpowiseqty.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvpowiseqty_CellValueChanged);
            this.gvpowiseqty.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvpowiseqty_CellDoubleClick);
            this.gvpowiseqty.CellValidated += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvpowiseqty_CellValidated);
            this.gvpowiseqty.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.gvpowiseqty_RowPrePaint);
            this.gvpowiseqty.RowPostPaint += new System.Windows.Forms.DataGridViewRowPostPaintEventHandler(this.gvpowiseqty_RowPostPaint);
            this.gvpowiseqty.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvpowiseqty_CellEndEdit);
            // 
            // label1
            // 
            this.label1.AutoEllipsis = true;
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Teal;
            this.label1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.label1.Font = new System.Drawing.Font("Monotype Corsiva", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Lavender;
            this.label1.Location = new System.Drawing.Point(426, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(310, 41);
            this.label1.TabIndex = 0;
            this.label1.Text = "PO CONTROL CHART";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Teal;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.Location = new System.Drawing.Point(426, 86);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(112, 26);
            this.button1.TabIndex = 281;
            this.button1.Text = "&UPdate";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // addpocontrolchart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(245)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(1276, 613);
            this.Controls.Add(this.panel1);
            this.Name = "addpocontrolchart";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PO CONTROL CHART";
            this.Load += new System.EventHandler(this.addpocontrolchart_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gvpowiseqty)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView gvpowiseqty;
        private System.Windows.Forms.TextBox txtpono;
        private System.Windows.Forms.Button btnsearchpono;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button1;
    }
}