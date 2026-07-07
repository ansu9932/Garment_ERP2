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
    public partial class ADDFABRICCATEGORY : Form
    {
        public ADDFABRICCATEGORY()
        {
            InitializeComponent();
        }

        private void ADDFABRICCATEGORY_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            bind_Categoryname();
        }

        private void bind_Categoryname()
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.Getpklist("getcategoryname_showroom");
            if (dt.Rows.Count > 0 && dt != null)
            {
                gvcategoryname.DataSource = dt;
            }

        }

        private bool Validation()
        {
            bool flag = false;

            try
            {
                if (txtcategoryname.Text.ToString().Trim() == "" || txtcategoryname.Text.ToString().Trim() == null)
                { MessageBox.Show("Required categoryname !"); txtcategoryname.Focus(); }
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

                dt = bal.IU_fabricdetails("check_getcategoryname_showroom1", txtcategoryname.Text.ToString().Trim().ToUpper());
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
        private void btnadd_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            if (Validation().Equals(true))
            {
                if (Cheque_Unique().Equals(true))
                {
                    App_Code.suppliercategory s = new garment_erp2.App_Code.suppliercategory()
                    {
                        categoryname = txtcategoryname.Text.Trim().ToUpper(),
                    };

                    context.suppliercategories.InsertOnSubmit(s);
                    context.SubmitChanges();
                    MessageBox.Show("DATA ENTERED SUCCESSFULLY", "category");
                    txtcategoryname.Text = ""; txtcategoryname.Focus();
                    bind_Categoryname();
                }
                else { MessageBox.Show("Categoryname already exist!", "Error"); txtcategoryname.Focus(); }
            }
        }

        private void gvcategoryname_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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
    }
}
