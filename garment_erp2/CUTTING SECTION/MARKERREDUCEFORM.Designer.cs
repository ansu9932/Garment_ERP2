namespace garment_erp2.CUTTING_SECTION
{
    partial class MARKERREDUCEFORM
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
            this.gvposizesheet = new System.Windows.Forms.DataGridView();
            this.TXTREDUCESIZEFROM = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TXTREDUCEQTY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TXTREDUCESIZETO = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.label1 = new System.Windows.Forms.Label();
            this.TXTPONO_REDUCE = new System.Windows.Forms.TextBox();
            this.LBLLAYERNO = new System.Windows.Forms.Label();
            this.LBLRATIO = new System.Windows.Forms.Label();
            this.btnallocation = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gvposizesheet)).BeginInit();
            this.SuspendLayout();
            // 
            // gvposizesheet
            // 
            this.gvposizesheet.AllowUserToAddRows = false;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvposizesheet.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gvposizesheet.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gvposizesheet.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.TXTREDUCESIZEFROM,
            this.TXTREDUCEQTY,
            this.TXTREDUCESIZETO});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gvposizesheet.DefaultCellStyle = dataGridViewCellStyle2;
            this.gvposizesheet.Location = new System.Drawing.Point(27, 75);
            this.gvposizesheet.Name = "gvposizesheet";
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gvposizesheet.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.gvposizesheet.Size = new System.Drawing.Size(841, 214);
            this.gvposizesheet.TabIndex = 30;
            this.gvposizesheet.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gvposizesheet_CellContentClick);
            this.gvposizesheet.KeyDown += new System.Windows.Forms.KeyEventHandler(this.gvposizesheet_KeyDown);
            // 
            // TXTREDUCESIZEFROM
            // 
            this.TXTREDUCESIZEFROM.HeaderText = "SIZE FROM";
            this.TXTREDUCESIZEFROM.Name = "TXTREDUCESIZEFROM";
            // 
            // TXTREDUCEQTY
            // 
            this.TXTREDUCEQTY.HeaderText = "REDUCEQTY";
            this.TXTREDUCEQTY.Name = "TXTREDUCEQTY";
            // 
            // TXTREDUCESIZETO
            // 
            this.TXTREDUCESIZETO.HeaderText = "SIZE TO";
            this.TXTREDUCESIZETO.Name = "TXTREDUCESIZETO";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(28, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(47, 13);
            this.label1.TabIndex = 32;
            this.label1.Text = "PO NO :";
            // 
            // TXTPONO_REDUCE
            // 
            this.TXTPONO_REDUCE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TXTPONO_REDUCE.Location = new System.Drawing.Point(81, 36);
            this.TXTPONO_REDUCE.Name = "TXTPONO_REDUCE";
            this.TXTPONO_REDUCE.Size = new System.Drawing.Size(192, 20);
            this.TXTPONO_REDUCE.TabIndex = 31;
            // 
            // LBLLAYERNO
            // 
            this.LBLLAYERNO.AutoSize = true;
            this.LBLLAYERNO.Location = new System.Drawing.Point(363, 37);
            this.LBLLAYERNO.Name = "LBLLAYERNO";
            this.LBLLAYERNO.Size = new System.Drawing.Size(13, 13);
            this.LBLLAYERNO.TabIndex = 33;
            this.LBLLAYERNO.Text = "0";
            // 
            // LBLRATIO
            // 
            this.LBLRATIO.AutoSize = true;
            this.LBLRATIO.Location = new System.Drawing.Point(538, 38);
            this.LBLRATIO.Name = "LBLRATIO";
            this.LBLRATIO.Size = new System.Drawing.Size(13, 13);
            this.LBLRATIO.TabIndex = 34;
            this.LBLRATIO.Text = "0";
            // 
            // btnallocation
            // 
            this.btnallocation.BackColor = System.Drawing.Color.CornflowerBlue;
            this.btnallocation.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnallocation.ForeColor = System.Drawing.Color.White;
            this.btnallocation.Location = new System.Drawing.Point(27, 295);
            this.btnallocation.Name = "btnallocation";
            this.btnallocation.Size = new System.Drawing.Size(276, 39);
            this.btnallocation.TabIndex = 275;
            this.btnallocation.Text = "ADD";
            this.btnallocation.UseVisualStyleBackColor = false;
            this.btnallocation.Click += new System.EventHandler(this.btnallocation_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.SkyBlue;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(318, 321);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(460, 17);
            this.label2.TabIndex = 276;
            this.label2.Text = "PLEASE NOTE DOWN -  SIZE TERMINOLOGY SHOULD BE CORRECT";
            // 
            // MARKERREDUCEFORM
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(881, 346);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnallocation);
            this.Controls.Add(this.LBLRATIO);
            this.Controls.Add(this.LBLLAYERNO);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TXTPONO_REDUCE);
            this.Controls.Add(this.gvposizesheet);
            this.Name = "MARKERREDUCEFORM";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MARKER REDUCE FORM";
            this.Load += new System.EventHandler(this.MARKERREDUCEFORM_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MARKERREDUCEFORM_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.gvposizesheet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView gvposizesheet;
        private System.Windows.Forms.DataGridViewTextBoxColumn TXTREDUCESIZEFROM;
        private System.Windows.Forms.DataGridViewTextBoxColumn TXTREDUCEQTY;
        private System.Windows.Forms.DataGridViewTextBoxColumn TXTREDUCESIZETO;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TXTPONO_REDUCE;
        private System.Windows.Forms.Label LBLLAYERNO;
        private System.Windows.Forms.Label LBLRATIO;
        private System.Windows.Forms.Button btnallocation;
        private System.Windows.Forms.Label label2;
    }
}