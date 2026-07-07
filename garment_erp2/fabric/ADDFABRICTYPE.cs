using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.fabric
{
    public partial class ADDFABRICTYPE : Form
    {
        public ADDFABRICTYPE()
        {
            InitializeComponent();
        }

        private void gvpklist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);
        }

        private bool Validation()
        {
            bool flag = false;

            try
            {
                if (txtetfno.Text.ToString().Trim() == "" || txtetfno.Text.ToString().Trim() == null)
                { MessageBox.Show("Required FABRIC PRODUCT TYPE !"); txtetfno.Focus(); }
                else { flag = true; }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private bool Cheque_Unique()
        {
            bool flag = false;

            try
            {
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();

                dt = bal.IU_fabricdetails("chkfabproductdetails", txtetfno.Text.ToString().Trim().ToUpper());
                if (dt == null || dt.Rows.Count <= 0)
                { flag = true; }
                else
                {
                    if (Convert.ToInt32(dt.Rows[0][0].ToString()) <= 0) { flag = true; }
                    else { flag = false; }
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private void btnsearch_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            if (Validation().Equals(true))
            {
                if (Cheque_Unique().Equals(true))
                {
                    App_Code.febricproductdetail f = new garment_erp2.App_Code.febricproductdetail()
                    {
                        febproudctname = txtetfno.Text.Trim().ToUpper(),
                    };

                    context.febricproductdetails.InsertOnSubmit(f);
                    context.SubmitChanges();
                    MessageBox.Show("DATA ENTERED SUCCESSFULLY", "category");
                    txtetfno.Text = ""; txtetfno.Focus();
                    bind_Categoryname();
                }
                else { MessageBox.Show("FABRIC PRODUCT TYPE  already exist!", "Error"); txtetfno.Focus(); }
            }
        }

        private void bind_Categoryname()
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.IU_fabricdetails1("getfabproductdetails");
            if (dt.Rows.Count > 0 && dt != null)
            {
             gvpklist.DataSource = dt;
            }

        }

        private void ADDFABRICTYPE_Load(object sender, EventArgs e)
        {
            bind_Categoryname();
        }
    }
}
