using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.UGFPETTYCASH
{
    public partial class ugfpettycash : Form
    {
        public ugfpettycash()
        {
            InitializeComponent();
        }

        private void btncategoryname1_Click(object sender, EventArgs e)
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            objp.Categoryname = txtcategoryname1.Text.Trim().ToUpper();
            objp.Datetime = DateTime.Now;
            objp.Regid = Common.UserID;

            try
            {
                balp.petteycashcategory_insert("petteycashcategory_insert", objp);
                bind_categoryname();
                txtcategoryname1.Text = "";
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            objp.Subcategoryname = txtsubcategoryname.Text.Trim().ToUpper();
            objp.Categoryid = Convert.ToInt32(ddlcategoryname1.SelectedValue.ToString());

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

        private void btnsupplier1_Click(object sender, EventArgs e)
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            objp.Suppliername = txtsuppliername1.Text.Trim().ToUpper();
            objp.Datetime = DateTime.Now;
            objp.Regid = Common.UserID;

            try
            {
                balp.petteycashsupplier_insert("petteycashsupplier_insert", objp);
                bind_supplierdetails();
                txtsuppliername1.Text = "";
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
                ddlcategoryname1.DataSource = dt;
                ddlcategoryname1.DisplayMember = "categoryname";
                ddlcategoryname1.ValueMember = "petteycashcategroyid";

                ddlcategoryname.DataSource = dt;
                ddlcategoryname.DisplayMember = "categoryname";
                ddlcategoryname.ValueMember = "petteycashcategroyid";


            }
            getsubcategorylistbycategoryid();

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

                gvsupplierdetails.DataSource = dt;
                Common.gridcolor2(gvsupplierdetails);

                ddlsupplier.Text = txtsuppliername1.Text;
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
                ddlcategoryname1.DataSource = dt;
                ddlcategoryname1.DisplayMember = "categoryname";
                ddlcategoryname1.ValueMember = "petteycashcategroyid";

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
        private void getpettrycashsubcategorylist1()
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

        private void ugfpettycash_Load(object sender, EventArgs e)
        {
            bind_categoryname(); bind_supplierdetails();
            generatepettrycashcategorylistbycashior_BYUSER();
            getpettrycashsubcategorylist();
            bind_factoryname();
            Getdetailsbyugfpettycash1();
            factorypeetycashlistDetails();
            //dtpfrom.TabIndex = 0;
            //dtpto.TabIndex = 1;
            txtidno.TabIndex = 2;
            txtbillno.TabIndex = 3;
            ddlsupplier.TabIndex = 4;
            txtinvoiceno.TabIndex = 5;
            ddlcategoryname.TabIndex = 6;
            txtrequestfor.TabIndex = 7;
            txtrequestamt.TabIndex = 8;
            txtpettycashdetails.TabIndex = 9;
            btnaddrequest.TabIndex = 10;
            //dtpfrom.TabIndex = 11;
            this.CenterToScreen();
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
                else if (ddlcategoryname.Text.ToString().Trim() == "" || ddlcategoryname.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Category!"); ddlcategoryname.Focus();
                }
                else if (ddlsubcategoryid.Text.ToString().Trim() == "" || ddlsubcategoryid.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Subcategoryname!"); ddlsubcategoryid.Focus();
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
            //Insert_ugfitempettycash
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();

            if (Validation_PettyCashSheet().Equals(true))
            {
                DataTable dtcheck = new DataTable();
                dtcheck = balp.CheckBalanceAmount("CheckBalanceAmount");
                decimal _Balance = decimal.Zero;
                _Balance = Convert.ToDecimal(dtcheck.Rows[0][0].ToString());
                if (_Balance >= Convert.ToDecimal(txtrequestamt.Text.Trim()))
                {



                    objp.Empid = Convert.ToInt32(txtidno.Text.Trim());
                    objp.Datetime = DateTime.Now;
                    objp.Debitamount = Convert.ToDecimal(txtrequestamt.Text.Trim());
                    objp.Isactive = true;
                    objp.Regid = Common.UserID;
                    objp.Remark = txtpettycashdetails.Text.Trim().ToUpper();
                    objp.Supplierid = Convert.ToInt32(ddlsupplier.SelectedValue.ToString());
                    objp.Subcategoryid = Convert.ToInt32(ddlsubcategoryid.SelectedValue.ToString());
                    objp.Requestedfor = txtrequestfor.Text.Trim().ToUpper();
                    objp.Invoiceno = txtinvoiceno.Text.Trim();
                    if (rbtcash.Checked == true) { objp.Paymentmode = rbtcash.Text; }
                    if (rbtcheque.Checked == true) { objp.Paymentmode = rbtcheque.Text; }

                    try
                    {
                        balp.Insert_ugfitempettycash("Insert_ugfitempettycash", objp);
                        factorypeetycashlistDetails();
                    }
                    catch (Exception exp)
                    {
                        MessageBox.Show(exp.Message);
                    }
                    //Insert_ugfitempettycash
                }
                else
                {
                    MessageBox.Show("Not Allowed..!, Please Check Balance Amount And Petty Cash Amount");
                    txtrequestamt.Focus();
                }

            }
        }

        private void factorypeetycashlistDetails()
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable(); gvpettycashrequisition.DataSource = dt;
            dt = balp.factorypeetycashlistDetailsbyregid("factorypeetycashlistDetailsbyregid", Common.UserID);
            if (dt.Rows.Count > 0)
            {
                gvpettycashrequisition.DataSource = dt; Common.gridcolor2(gvpettycashrequisition);
            }
        }
        private bool Validation_DebitUGF()
        {
            bool flag = false;

            try
            {

                if (txtTellyVoucherNo.Text.ToString().Trim() == "" || txtTellyVoucherNo.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required PIN NUMBER!"); txtTellyVoucherNo.Focus();
                }
                else if (txtcreaditamount.Text.ToString().Trim() == "" || txtcreaditamount.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required DEBIT AMOUNT!"); txtcreaditamount.Focus();
                }
                else if (txtremark.Text.ToString().Trim() == "" || txtremark.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required REMARK !"); txtremark.Focus();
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
        private void btnCreaditUGF_Click(object sender, EventArgs e)
        {
            //insert_ugfpettycashinwordandoutword

            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();
            if (Validation_DebitUGF().Equals(true))
            {
                dt = balp.Getdetailsbyugfpettycash1("Getdetailsbyugfpettycash1");
                if (dt.Rows.Count > 0) { objp.Balanceamt = Convert.ToDecimal(dt.Rows[0]["balanceamount"].ToString()); }

                objp.Creaditamount = Convert.ToDecimal(txtcreaditamount.Text.Trim());
                objp.Remark = txtremark.Text.Trim().ToUpper();
                objp.Datetime = DateTime.Now;
                objp.Fcyid = Common.factoryid;
                objp.Debitamount = decimal.Zero;
                objp.Regid = Common.UserID;
                objp.Isactive = true;
                objp.Balanceamt = objp.Balanceamt + objp.Creaditamount;
                objp.TellyDate = Convert.ToString(Convert.ToDateTime(dtpTellyVoucherDate.Text).ToString("dd/MMM/yyyy"));
                objp.TellyVoucherNo = txtTellyVoucherNo.Text.Trim().ToUpper();
                objp.Chequeno = txtchequeno.Text.Trim().ToUpper();

                try
                {
                    balp.insert_ugfpettycashinwordandoutword("insert_ugfpettycashinwordandoutword", objp);
                    Getdetailsbyugfpettycash1();
                    MessageBox.Show("Data Enter Successfully..!");

                    txtcreaditamount.Text = "";
                    txtremark.Text = "";
                    txtTellyVoucherNo.Text = "";
                    txtchequeno.Text = "";



                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
        }

        private void Getdetailsbyugfpettycash1()
        {
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();
            dt = balp.Getdetailsbyugfpettycash("Getdetailsbyugfpettycash");
            if (dt.Rows.Count > 0)
            {
                gvCreaditUGF.DataSource = dt;
                Common.gridcolor2(gvCreaditUGF);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            bal_pettycash balp = new bal_pettycash();
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();

            DataTable dt = new DataTable();
            DataTable dtsum = new DataTable();
            dtsum = balp.sumfactorypeetycashlistDetailsbyregid("sumfactorypeetycashlistDetailsbyregid", Common.UserID);
            //InsertUgfVoucherRaise
            objp.Datetime = DateTime.Now;
            objp.Debitamount = Convert.ToDecimal(dtsum.Rows[0][0].ToString());
            objp.Regid = Common.UserID;
            objp.Fcyid = Common.factoryid;

            try
            {
                balp.InsertUgfVoucherRaise("InsertUgfVoucherRaise", objp.Datetime, objp.Debitamount, Common.UserID, Common.factoryid);
                dt = balp.sumfactorypeetycashlistDetailsbyregid("gETfactoryitempettycashlist", Common.UserID);
                balp.updatefactorypeetycashlistDetailsbyregid("updatefactorypeetycashlistDetailsbyregid", Convert.ToInt32(dt.Rows[0][0].ToString()), Common.UserID);
                INWORDENTRY(Convert.ToDecimal(dtsum.Rows[0][0].ToString()), Convert.ToInt32(dt.Rows[0][0].ToString()));
                factorypeetycashlistDetails();
                MessageBox.Show("Closed Petty Cash Entry Successfully...!");
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void INWORDENTRY(decimal _DEBITAMT, Int32 _UNITEITEMID)
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            DataTable dt = new DataTable();
            dt = balp.Getdetailsbyugfpettycash1("Getdetailsbyugfpettycash1");
            if (dt.Rows.Count > 0) { objp.Balanceamt = Convert.ToDecimal(dt.Rows[0]["balanceamount"].ToString()); }

            objp.Creaditamount = decimal.Zero;
            objp.Datetime = DateTime.Now;
            objp.Fcyid = Common.factoryid;
            objp.Debitamount = _DEBITAMT;
            objp.Regid = Common.UserID;
            objp.Isactive = true;
            objp.Balanceamt = objp.Balanceamt - _DEBITAMT;
            objp.Unititemid = _UNITEITEMID;

            try
            {
                balp.insert_ugfpettycashinwordandoutword("insert_ugfpettycashinwordandoutword", objp);

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void txtidno_TextChanged(object sender, EventArgs e)
        {

        }

        private void ddlcategoryname_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlcategoryname.SelectedValue.ToString() != "System.Data.DataRowView" && ddlcategoryname.SelectedValue.ToString() != null && ddlcategoryname.SelectedValue.ToString() != "null")
            {
                getsubcategorylistbycategoryid();
            }
        }

        private void txtpinnumber_Leave(object sender, EventArgs e)
        {
            //DataTable dt = new DataTable();
            //HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            //dt = bal.CHECKPinNumber_UGFPettyCash("CHECKPinNumber_UGFPettyCash", txtpinnumber.Text.Trim().ToUpper());
            //if (dt.Rows.Count == 0)
            //{
            //    MessageBox.Show("Invalid Pincode Number , PLEASE CHECK AUTHORIZED Person..?");
            //    txtpinnumber.Focus();
            //}

        }
    }
}
