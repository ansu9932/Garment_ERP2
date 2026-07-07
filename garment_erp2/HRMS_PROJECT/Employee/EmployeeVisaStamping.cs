using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.Employee
{
    public partial class EmployeeVisaStamping : Form
    {
        public EmployeeVisaStamping()
        {
            InitializeComponent();
        }

        private void EmployeeVisaStamping_Load(object sender, EventArgs e)
        {
            getempRecurpmentDetails(); bind_ddlApplicantMainCtg();
            this.WindowState = FormWindowState.Maximized;
        }

        private void bind_ddlApplicantMainCtg()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetMainCtgList("GetMainCtgList");
            if (dt.Rows.Count > 0)
            {
                ddlMainCtg.DataSource = dt;
                ddlMainCtg.DisplayMember = "MainCategoryName";
                ddlMainCtg.ValueMember = "ApplicantmainCtgID";
            }

        }

        private void getempRecurpmentDetails()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetEmployeeStatusOkToStampingOnly("GetEmployeeStatusOkToStampingOnly");
            if (dt.Rows.Count > 0)
            {
                gvEmployeeVisaStamping.DataSource = dt; Common.gridcolor2(gvEmployeeVisaStamping);
            }



        }

        private void ddlMainCtg_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void GetApplicantExpenceValuationlistbyMainCtgID()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            gvVisaAttesCharges.DataSource = dt; dt = bal.GetApplicantExpenceValuationlistbyMainCtgID("GetApplicantExpenceValuationlistbyMainCtgID", Convert.ToInt32(ddlMainCtg.SelectedValue.ToString()));

            gvVisaAttesCharges.DataSource = dt; Common.gridcolor2(gvVisaAttesCharges);

        }

        private void ddlMainCtg_SelectedValueChanged(object sender, EventArgs e)
        {
            if (ddlMainCtg.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                GetApplicantExpenceValuationlistbyMainCtgID();
            }
        }

        private void btnRequestToCashier_Click(object sender, EventArgs e)
        {
            HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            foreach (DataGridViewRow dremp in gvEmployeeVisaStamping.Rows)
            {
                if (dremp.Cells[0].Value != null)
                {
                    Int32 _EmpId = 0;
                    _EmpId = Convert.ToInt32(dremp.Cells["EmpID"].Value);

                    foreach (DataGridViewRow drexpen in gvVisaAttesCharges.Rows)
                    {
                        if (Convert.ToBoolean(drexpen.Cells[0].Value) == true)
                        {

                            string _EMPNAME = string.Empty;
                            _EMPNAME = dremp.Cells["EMPNAME"].Value.ToString();
                            string _PASSPORTNO = string.Empty;
                            _PASSPORTNO = dremp.Cells["PASSPORTNUMBER"].Value.ToString();

                            Int32 _AppExpId = 0;
                            _AppExpId = Convert.ToInt32(_EmpId);
                            objemp.AppExpID = _AppExpId;
                            objemp.Empid = _EmpId;
                            objemp.Datetime = DateTime.Now;
                            objemp.IsActive = true;
                            objemp.Regid = Common.UserID;
                            if (rbtCash.Checked == true) { objemp.PaymentMode = rbtCash.Text; }
                            else if (rbtCheque.Checked == true) { objemp.PaymentMode = rbtCheque.Text; }
                            objemp.Regid = Common.UserID;
                            objemp.Remark = txtRemark.Text.Trim().ToUpper();
                            objemp.IsPaid = "NO";

                            try
                            {
                                balemp.Insert_VisaStamping("Insert_VisaStamping", objemp);

                                if (Convert.ToInt32(Common.factoryid) == 1)
                                {
                                    string _Subcategoryname = string.Empty;
                                    _Subcategoryname = Convert.ToString(drexpen.Cells["SubCategoryName"].Value);
                                    HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
                                    HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();


                                    decimal _AMOUNT = decimal.Zero;
                                    _AMOUNT = Convert.ToDecimal(drexpen.Cells["Amount"].Value);

                                    Int32 _pettycashcategoryid = 0;
                                    Int32 _pettysubcashcategoryid = 0;
                                    DataTable dtc = new DataTable();
                                    dtc = bal.GETPETTYCASHCATEGORYID("GETPETTYCASHCATEGORYID", ddlMainCtg.Text.Trim().ToUpper());
                                    _pettycashcategoryid = Convert.ToInt32(dtc.Rows[0][0].ToString());

                                    DataTable dtsc = new DataTable();
                                    dtsc = bal.GETPETTYCASHsubCATEGORYID("GETPETTYCASHsubCATEGORYID", Convert.ToInt32(_pettycashcategoryid), _Subcategoryname);
                                    _pettysubcashcategoryid = Convert.ToInt32(dtsc.Rows[0][0].ToString());

                                    INSERT_PETTYCASH(obj.Payemnt, _EMPNAME, _PASSPORTNO, _EmpId, _pettycashcategoryid, _pettysubcashcategoryid, _AMOUNT);

                                }
                            }
                            catch (Exception exp)
                            {
                                MessageBox.Show(exp.Message);
                            }

                        }
                    }
                    balemp.UpdateEmployeeVisaStampingCharges("UpdateEmployeeVisaStampingCharges", Convert.ToInt32(_EmpId));
                }


            }
            MessageBox.Show("Selected Employee Visa Stamping Request Send To Cashier");
            getempRecurpmentDetails(); bind_ddlApplicantMainCtg();
        }
        public void INSERT_PETTYCASH(string _paymentmode, string _EMPNAME, string _PPNO, Int32 _APPLICANTID, Int32 _CategoryID, Int32 _SUBID, decimal _AMT)
        {
            BO_ADD_PETTYCASH objp = new BO_ADD_PETTYCASH();
            bal_pettycash balp = new bal_pettycash();
            string _cashtype = string.Empty;

            _cashtype = _paymentmode.ToUpper(); ;


            objp.Datetime = DateTime.Now;
            objp.Regid = Common.UserID;
            objp.Pettycastid = 0;
            objp.Requestedfor = Common.Username1;
            objp.Requestby = Common.UserID;
            objp.Petteycashcategroyid = Convert.ToInt32(_CategoryID);
            objp.Idno = _APPLICANTID.ToString();
            //objp.Periodfrom = dtpfrom.Text.Trim();
            //objp.Periodto = dtpto.Text.Trim();
            objp.Details = "VISA STAMPING " + "EMPNAME : " + _EMPNAME + " PASSPORT NO : " + _PPNO;
            objp.Invoiceno = "-";
            objp.Supplierid = Convert.ToInt32(0);
            objp.Billno = "-";
            objp.Requestamt = Convert.ToDecimal(_AMT);
            objp.Isactive = true;
            objp.Subcategoryid = Convert.ToInt32(_SUBID);
            objp.Fcyid = Convert.ToInt32(Common.factoryid);
            objp.Cashtype = _cashtype;

            try
            {
                balp.insert_request("insert_request", objp);
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }


        }
        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvEmployeeVisaStamping.Rows)
            {
                dr.Cells[0].Value = true;
            }
        }

        private void btnUnSelectAll_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvEmployeeVisaStamping.Rows)
            {
                dr.Cells[0].Value = false;
            }
        }

    }
}
