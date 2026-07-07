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
    public partial class s : Form
    {
        public s()
        {
            InitializeComponent();
        }

        private void pnlsupplier_Paint(object sender, PaintEventArgs e)
        {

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

        private void bind_supplierdetails()
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();

            dt = balp.getpettrycashsupplier("getpettrycashsupplier");
            if (dt.Rows.Count > 0)
            {
                ddlsupplier.DataSource = dt;
                ddlsupplier.DisplayMember = "suppliername";
                ddlsupplier.ValueMember = "supplierid";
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
            }

        }

        private void CASHREQUESITIONSHEET_Load(object sender, EventArgs e)
        {
            bind_categoryname(); bind_supplierdetails();
            generatepettrycashcategorylistbycashior_BYUSER();
            dtpfrom.TabIndex = 0;
            dtpto.TabIndex = 1;
            txtidno.TabIndex = 2;
            txtbillno.TabIndex = 3;
            ddlsupplier.TabIndex = 4;
            txtinvoiceno.TabIndex = 5;
            ddlcategoryname.TabIndex = 6;
            txtrequestfor.TabIndex = 7;
            txtrequestamt.TabIndex = 8;
            txtpettycashdetails.TabIndex = 9;
            btnaddrequest.TabIndex = 10;
            dtpfrom.TabIndex = 11;

        }

        private void btnaddingsupplier_Click(object sender, EventArgs e)
        {
            pnlsupplier.Visible = true;
        }

        private void btncategory_Click(object sender, EventArgs e)
        {
            //pnlcategory.Visible = true;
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
            pnlsupplier.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //pnlcategory.Visible = false;
        }
        private bool Validation_PettyCashSheet()
        {
            bool flag = false;

            try
            {



                if (txtrequestfor.Text.ToString().Trim() == "" || txtrequestfor.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required REQUEST FOR!"); txtrequestfor.Focus();
                }
                else if (txtrequestamt.Text.ToString().Trim() == "" || txtrequestamt.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required REQUEST AMT!"); txtrequestamt.Focus();
                }
                else if (txtpettycashdetails.Text.ToString().Trim() == "" || txtpettycashdetails.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Details.", "Blank Details Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtpettycashdetails.Focus();

                }
                else
                {
                    flag = true;
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }

        private void btnaddrequest_Click(object sender, EventArgs e)
        {

            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            if (Validation_PettyCashSheet().Equals(true))
            {

                objp.Datetime = DateTime.Now;
                objp.Regid = Common.UserID;
                objp.Pettycastid = 0;
                objp.Requestedfor = txtrequestfor.Text.Trim().ToUpper();
                objp.Requestby = Common.UserID;
                objp.Petteycashcategroyid = Convert.ToInt32(ddlcategoryname.SelectedValue.ToString());
                objp.Idno = txtidno.Text.Trim();
                objp.Periodfrom = dtpfrom.Text.Trim();
                objp.Periodto = dtpto.Text.Trim();
                objp.Details = txtpettycashdetails.Text.Trim().ToUpper();
                objp.Invoiceno = txtinvoiceno.Text.Trim().ToUpper();
                objp.Supplierid = Convert.ToInt32(ddlsupplier.SelectedValue.ToString());
                objp.Billno = txtbillno.Text.Trim().ToUpper();
                objp.Requestamt = Convert.ToDecimal(txtrequestamt.Text.Trim());
                objp.Isactive = true;

                try
                {
                    balp.insert_request("insert_request", objp);
                    bind_categoryname(); bind_supplierdetails();
                    //generatepettrycashcategorylistbycashior();
                    clear();
                    MessageBox.Show("Data Enter Successfully...!");
                    generatepettrycashcategorylistbycashior_BYUSER();
                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
        }

        private void generatepettrycashcategorylistbycashior_BYUSER()
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();
            dt = balp.generatepettrycashcategorylistbycashiorBYUSER("generatepettrycashcategorylistbycashiorBYUSER", Common.UserID);
            if (dt.Rows.Count > 0)
            {
                gvpettycashrequisition.DataSource = dt;
                Common.gridcolor2(gvpettycashrequisition);
            }
        }
        private void generatepettrycashcategorylistbycashior()
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();
            dt = balp.generatepettrycashcategorylistbycashior("generatepettrycashcategorylistbycashior");
            if (dt.Rows.Count > 0)
            {
                gvpettycashrequisition.DataSource = dt;
                Common.gridcolor2(gvpettycashrequisition);
            }
        }

        private void clear()
        {
            txtinvoiceno.Text = "";
            txtbillno.Text = "";
            txtrequestamt.Text = "0";
            txtpettycashdetails.Text = "";
            txtidno.Text = "";
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void chkperiod_CheckedChanged(object sender, EventArgs e)
        {
            if (chkperiod.Checked == true)
            {
                groupBox1.Enabled = true;
                dtpfrom.Focus();
            }
            else if (chkperiod.Checked == false)
            {
                groupBox1.Enabled = false;

            }
        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            BAL_booking bal1 = new BAL_booking();
            DataTable dtmerge = new DataTable();
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();

            foreach (DataGridViewRow dr in gvpettycashrequisition.Rows)
            {

                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {
                    dt = balp.generatepettrycashcategorylistbycashiornumber("generatepettrycashcategorylistbycashiorBYPENDING_PRINT", Convert.ToInt32(dr.Cells["requestid"].Value.ToString()));
                    dtmerge.Merge(dt);
                }
            }
            rptViewer rpt = new rptViewer();
            rpt.View_Report_PETTYCASH("PETTYCASHREPORT", "", dtmerge, "L");
            rpt.Show();


        }

        private void gvpettycashrequisition_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvpettycashrequisition.IsCurrentCellDirty)
            {
                gvpettycashrequisition.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void label13_Click(object sender, EventArgs e)
        {

        }
    }
}
