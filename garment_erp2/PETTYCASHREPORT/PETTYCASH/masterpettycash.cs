using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PETTYCASH
{
    public partial class masterpettycash : Form
    {
        public masterpettycash()
        {
            InitializeComponent();
        }
        private void bind_supplierdetails()
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();

            dt = balp.getpettrycashsupplier("getpettrycashsupplier");
            if (dt.Rows.Count > 0)
            {
                gvsupplierdetails.DataSource = dt;
                Common.gridcolor2(gvsupplierdetails);
            }

        }

        private void btnsupplier_Click(object sender, EventArgs e)
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            objp.Suppliername = txtsuppliername.Text.Trim().ToUpper();
            objp.Datetime = DateTime.Now;
            objp.Regid = Common.UserID;

            try
            {
                balp.petteycashsupplier_insert("petteycashsupplier_insert", objp);
                bind_supplierdetails();
                txtsuppliername.Text = "";
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }
        private void bind_categoryname()
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();

            dt = balp.getpettrycashcategorylist("getpettrycashcategorylist");
            if (dt.Rows.Count > 0)
            {
                ddlcategoryname.DataSource = dt;
                ddlcategoryname.DisplayMember = "categoryname";
                ddlcategoryname.ValueMember = "petteycashcategroyid";

                dataGridView1.DataSource = dt;
                Common.gridcolor2(dataGridView1);
            }

        }
        private void masterpettycash_Load(object sender, EventArgs e)
        {
            bind_supplierdetails(); bind_categoryname();
        }
        private void getpettrycashsubcategorylist()
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();

            dt = balp.getpettrycashcategorylist("getpettrycashsubcategorylist");
            if (dt.Rows.Count > 0)
            {
                gvsubcategoryname.DataSource = dt;
                Common.gridcolor2(gvsubcategoryname);

            }

        }
        private void bind_categoryname1()
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();

            dt = balp.getpettrycashcategorylist("getpettrycashcategorylist");
            if (dt.Rows.Count > 0)
            {
                ddlcategoryname.DataSource = dt;
                ddlcategoryname.DisplayMember = "categoryname";
                ddlcategoryname.ValueMember = "petteycashcategroyid";
                
            }

        }
        private void btncategoryname_Click(object sender, EventArgs e)
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            objp.Categoryname = txtcategoryname.Text.Trim().ToUpper();
            objp.Datetime = DateTime.Now;
            objp.Regid = Common.UserID;

            try
            {
                balp.petteycashcategory_insert("petteycashcategory_insert", objp);
                bind_categoryname();
                txtcategoryname.Text = "";
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            objp.Subcategoryname = txtsubcategoryname.Text.Trim().ToUpper();
            objp.Categoryid = Convert.ToInt32(ddlcategoryname.SelectedValue.ToString());

            objp.Datetime = DateTime.Now;
            objp.Regid = Common.UserID;

            try
            {
                balp.petteycashsubcategory_insert("petteycashsubcategory_insert", objp);
                getpettrycashsubcategorylist();
                txtsubcategoryname.Text = "";
                
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void gvsupplierdetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
