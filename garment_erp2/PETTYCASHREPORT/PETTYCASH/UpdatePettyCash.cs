using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PETTYCASHREPORT.PETTYCASH
{
    public partial class UpdatePettyCash : Form
    {
        public Int32 _RequestID = 0;
        public UpdatePettyCash()
        {
            InitializeComponent();
        }

        private void txtsearchrequestid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal1 = new BAL_booking();
                DataTable dtmerge = new DataTable();
                BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
                bal_pettycash balp = new bal_pettycash();
                DataTable dt = new DataTable();


                dt = balp.generatepettrycashcategorylistbycashiornumber("GetPettycashlistbyRequestID", Convert.ToInt32(txtsearchrequestid.Text.Trim()));

                if (dt.Rows.Count > 0)
                {
                    bind_categoryname(); bind_factoryname(); bind_supplierdetails();
                    txtrequestfor.Text = dt.Rows[0]["requestedfor"].ToString();
                    ddlcategoryname.SelectedValue = dt.Rows[0]["petteycashcategroyid"].ToString();
                    txtidno.Text = dt.Rows[0]["idno"].ToString();

                    txtpettycashdetails.Text = dt.Rows[0]["details"].ToString();
                    txtinvoiceno.Text = dt.Rows[0]["invoiceno"].ToString();
                    ddlsupplier.SelectedValue = dt.Rows[0]["requestfor"].ToString();
                    txtbillno.Text = dt.Rows[0]["billno"].ToString();
                    txtrequestamt.Text = dt.Rows[0]["requestamt"].ToString();
                    ddlsubcategoryid.SelectedValue = dt.Rows[0]["petteycashsubcategroyid"].ToString();
                    ddlfactoryname.SelectedValue = dt.Rows[0]["fcyid"].ToString();

                    if (dt.Rows[0]["type"].ToString() == "CASH") { rbtcash.Checked = true; }
                    if (dt.Rows[0]["type"].ToString() == "CHEQUE") { rbtcheque.Checked = true; }



                }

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

            dt = balp.getpettrycashcategorylist("getpettrycashcategorylist1");
            if (dt.Rows.Count > 0)
            {

                ddlcategoryname.DataSource = dt;
                ddlcategoryname.DisplayMember = "categoryname";
                ddlcategoryname.ValueMember = "petteycashcategroyid";


            }
            getsubcategorylistbycategoryid();

        }
        public void getsubcategorylistbycategoryid()
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();
            dt = balp.getpettrycashsubcategorylistbycategoryid("getpettrycashsubcategorylistbycategoryid", Convert.ToInt32(ddlcategoryname.SelectedValue.ToString()));
            ddlsubcategoryid.DataSource = dt;

            if (dt.Rows.Count > 0)
            {
                ddlsubcategoryid.DataSource = dt;
                ddlsubcategoryid.DisplayMember = "subcategoryname";
                ddlsubcategoryid.ValueMember = "pettycashsubcategoryid";
            }
        }
        private void getpettrycashsubcategorylist()
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();

            dt = balp.getpettrycashcategorylist("getpettrycashsubcategorylist");
            if (dt.Rows.Count > 0)
            {
                ddlsubcategoryid.DataSource = dt;
                ddlsubcategoryid.DisplayMember = "subcategoryname";
                ddlsubcategoryid.ValueMember = "pettycashsubcategoryid";


            }

        }
        public void bind_factoryname()
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();
            dt = balp.generatepettrycashcategorylistbycashior("getfacotrylist");
            if (dt.Rows.Count > 0)
            {
                ddlfactoryname.DataSource = dt;
                ddlfactoryname.DisplayMember = "factoryname";
                ddlfactoryname.ValueMember = "fcyid";
            }

        }

        private void UpdatePettyCash_Load(object sender, EventArgs e)
        {
            bind_categoryname(); bind_supplierdetails();
            getpettrycashsubcategorylist();
            bind_factoryname();
            if (_RequestID > 0)
            {
                txtsearchrequestid.Text = _RequestID.ToString();

                BAL_booking bal1 = new BAL_booking();
                DataTable dtmerge = new DataTable();
                BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
                bal_pettycash balp = new bal_pettycash();
                DataTable dt = new DataTable();


                dt = balp.generatepettrycashcategorylistbycashiornumber("GetPettycashlistbyRequestID", Convert.ToInt32(txtsearchrequestid.Text.Trim()));

                if (dt.Rows.Count > 0)
                {
                    bind_categoryname(); bind_factoryname(); bind_supplierdetails();
                    txtrequestfor.Text = dt.Rows[0]["requestedfor"].ToString();
                    ddlcategoryname.SelectedValue = dt.Rows[0]["petteycashcategroyid"].ToString();
                    txtidno.Text = dt.Rows[0]["idno"].ToString();

                    txtpettycashdetails.Text = dt.Rows[0]["details"].ToString();
                    txtinvoiceno.Text = dt.Rows[0]["invoiceno"].ToString();
                    ddlsupplier.SelectedValue = dt.Rows[0]["supplierid"].ToString();
                    txtbillno.Text = dt.Rows[0]["billno"].ToString();
                    txtrequestamt.Text = dt.Rows[0]["requestamt"].ToString();
                    getpettrycashsubcategorylist();
                    ddlsubcategoryid.SelectedValue = dt.Rows[0]["petteycashsubcategroyid"].ToString();
                    ddlfactoryname.SelectedValue = dt.Rows[0]["fcyid"].ToString();

                    if (dt.Rows[0]["type"].ToString() == "CASH") { rbtcash.Checked = true; }
                    if (dt.Rows[0]["type"].ToString() == "CHEQUE") { rbtcheque.Checked = true; }



                }



            }
        }

        private void btnaddrequest_Click(object sender, EventArgs e)
        {
            //UPDATE PETTY CASH REQUEST


            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            string _cashtype = string.Empty;
            if (rbtcash.Checked == true)
            {
                _cashtype = rbtcash.Text.Trim().ToUpper();

            }
            else if (rbtcheque.Checked == true)
            {
                _cashtype = rbtcheque.Text.Trim().ToUpper();
            }

            objp.Requestedfor = txtrequestfor.Text.Trim().ToUpper();
            objp.Requestby = Common.UserID;
            objp.Petteycashcategroyid = Convert.ToInt32(ddlcategoryname.SelectedValue.ToString());
            objp.Idno = txtidno.Text.Trim();
            //objp.Periodfrom = dtpfrom.Text.Trim();
            //objp.Periodto = dtpto.Text.Trim();
            objp.Details = txtpettycashdetails.Text.Trim().ToUpper();
            objp.Invoiceno = txtinvoiceno.Text.Trim().ToUpper();
            objp.Supplierid = Convert.ToInt32(ddlsupplier.SelectedValue.ToString());
            objp.Billno = txtbillno.Text.Trim().ToUpper();
            objp.Requestamt = Convert.ToDecimal(txtrequestamt.Text.Trim());
            objp.Isactive = true;
            objp.Subcategoryid = Convert.ToInt32(ddlsubcategoryid.SelectedValue.ToString());
            objp.Fcyid = Convert.ToInt32(ddlfactoryname.SelectedValue.ToString());
            objp.Cashtype = _cashtype;
            objp.Requestid = Convert.ToInt32(txtsearchrequestid.Text.Trim());
            objp.Paymentmode = _cashtype.ToUpper();
            try
            {
                balp.UpdatePattyCashbyID("UpdatePattyCashbyID", objp);
                MessageBox.Show("Data UPDATE Enter Successfully...!");
                this.Close();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

    }
}
