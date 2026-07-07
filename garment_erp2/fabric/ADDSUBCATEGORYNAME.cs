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
    public partial class ADDSUBCATEGORYNAME : Form
    {
        public ADDSUBCATEGORYNAME()
        {
            InitializeComponent();
        }

        private void ADDSUBCATEGORYNAME_Load(object sender, EventArgs e)
        {
            bind_Categoryname();
        }
        private void bind_Categoryname()
        {
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dt1 = null;
            dt = bal.IU_fabricdetails1("getcategoryname_showroom");
            dt1 = bal.Getpklist("getsubcategoryname_showroom");
            if (dt.Rows.Count > 0 && dt != null)
            {
                comboBox1.DataSource = dt;
                comboBox1.ValueMember = "categoryid";
                comboBox1.DisplayMember = "categoryname";
            }
            gvsubcategoryname.DataSource = dt1;
            gvsubcategoryname.Columns["categoryid"].Visible = false;
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if (comboBox1.SelectedValue != "System.Data.DataRowView")
            //{
            //    Bind_Subcategory(Convert.ToInt32(comboBox1.SelectedValue.ToString()));
            //}
        }
        public void Bind_Subcategory(int id)
        {
            DataTable dt = new DataTable();
            BO_Add_Categorys objc = new BO_Add_Categorys();
            BAL_categorys balcate = new BAL_categorys();
            objc.CategoryID = Convert.ToInt32(id);
            //dt = balcate.getcategorys("getcategorys", objc);
            dt = balcate.subcategorynamebyid("subcategorynamebyid", objc);

            gvsubcategoryname.DataSource = dt;

        }
        private bool Validation()
        {
            bool flag = false;

            try
            {
                if (txtsubcategoryname.Text.ToString().Trim() == "" || txtsubcategoryname.Text.ToString().Trim() == null)
                { MessageBox.Show("Required sub categoryname !"); txtsubcategoryname.Focus(); }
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

                dt = bal.IU_fabricdetails_subcategorynamebycategoryid("check_getsubcategoryname_showroom", txtsubcategoryname.Text.ToString().Trim().ToUpper(), Convert.ToInt32(comboBox1.SelectedValue.ToString()));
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
                    App_Code.suppliersubcategory s = new garment_erp2.App_Code.suppliersubcategory()
                    {
                        categoryid = Convert.ToInt32(comboBox1.SelectedValue.ToString()),
                        subcategoryname = txtsubcategoryname.Text.Trim().ToUpper(),
                    };

                    context.suppliersubcategories.InsertOnSubmit(s);
                    context.SubmitChanges();
                    MessageBox.Show("DATA ENTERED SUCCESSFULLY", "category");
                    txtsubcategoryname.Text = ""; txtsubcategoryname.Focus(); bind_Categoryname();
                }
                else { MessageBox.Show("Sub Categoryname already exist!", "Error"); txtsubcategoryname.Focus(); }
            }
        }

        private void gvsubcategoryname_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void comboBox1_SelectedValueChanged(object sender, EventArgs e)
        {
           
        }
    }
}
