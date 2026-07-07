using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.VISA_PROCESS
{
    public partial class VisaAttestationApplicant : Form
    {
        public VisaAttestationApplicant()
        {
            InitializeComponent();
        }

        private void chkIsPaidByCmp_CheckedChanged(object sender, EventArgs e)
        {
            bind_ddlApplicantMainCtg();
            pnlCharges.Visible = false;
            if (chkIsPaidByCmp.Checked == true)
            {
                pnlCharges.Visible = true;
                gvVisaAttesCharges.Enabled = true;
            }
            else if (chkIsPaidByCmp.Checked == false)
            {
                pnlCharges.Visible = false;
                gvVisaAttesCharges.Enabled = false;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void VisaAttestationApplicant_Load(object sender, EventArgs e)
        {
            GetVisaAttestationApplicationType();
            bind_ddlApplicantMainCtg();
            getVisaApplicatinDetails_VsaAttestOnly();
        }
        private void getVisaApplicatinDetails_VsaAttestOnly()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.getempRecurpmentDetails("getVisaApplicatinDetails_VsaAttestOnly");
            gvVsaAtt.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                gvVsaAtt.DataSource = dt; Common.gridcolor2(gvVsaAtt);
            }

        }
        private void GetVisaAttestationApplicationType()
        {
            //HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            //DataTable dt = new DataTable();
            //dt = bal.getempRecurpmentDetails("GetVisaAttestationApplicationType");
            //if (dt.Rows.Count > 0)
            //{
            //    ddlvisaType.DataSource = dt;
            //    ddlvisaType.DisplayMember = "VisaAttType";
            //    ddlvisaType.ValueMember = "VsaAttTypeID";
            //}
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

        private bool Validation_VisaAttestation()
        {
            bool flag = false;

            try
            {



                if (txtemailid.Text.ToString().Trim() == "" || txtemailid.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required EMAIL REF !"); txtemailid.Focus();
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Insert Each Recurpment Visa Attestation
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();

            if (Validation_VisaAttestation().Equals(true))
            {
                foreach (DataGridViewRow dremp in gvVsaAtt.Rows)
                {
                    if (Convert.ToBoolean(dremp.Cells[0].Value) == true)
                    //if (dremp.Cells[0].Value != null)
                    {
                        Int32 _tempEmpId = 0;
                        _tempEmpId = Convert.ToInt32(dremp.Cells["ID"].Value);
                        string _EMPNAME = string.Empty;
                        _EMPNAME = dremp.Cells["EMPNAME"].Value.ToString();
                        string _PASSPORTNO = string.Empty;
                        _PASSPORTNO = dremp.Cells["PASSPORTNUMBER"].Value.ToString();
                        if (chkIsPaidByCmp.Checked == true)
                        {
                            foreach (DataGridViewRow drexpen in gvVisaAttesCharges.Rows)
                            {
                                if (Convert.ToBoolean(drexpen.Cells[0].Value) == true)
                                {

                                    Int32 _AppExpId = 0;
                                    _AppExpId = Convert.ToInt32(drexpen.Cells["AppExpId"].Value);
                                    decimal _Amount = decimal.Zero;
                                    _Amount = Convert.ToDecimal(drexpen.Cells["Amount"].Value);

                                    obj.AppExpId = _AppExpId;
                                    obj.TempEmpid = _tempEmpId;
                                    obj.Datetime = DateTime.Now;
                                    obj.IsActive = true;
                                    obj.Regid = Common.UserID;
                                    //obj.VsaAttTypeID = Convert.ToInt32(ddlvisaType.SelectedValue.ToString());
                                    if (rbtCash.Checked == true) { obj.Payemnt = rbtCash.Text; }
                                    else if (rbtCheque.Checked == true) { obj.Payemnt = rbtCheque.Text; }

                                    obj.Payemnt = drexpen.Cells["Paymentmode"].Value.ToString();
                                    obj.Regid = Common.UserID;
                                    obj.Amount = Convert.ToDecimal(_Amount);
                                    if (rbtCourier.Checked == true) { obj.Sendingtype = rbtCourier.Text.ToUpper(); }
                                    if (rbtEmail.Checked == true) { obj.Sendingtype = rbtEmail.Text.ToUpper(); }

                                    obj.Sendingref = txtemailid.Text.Trim().ToUpper();
                                    obj.Sendingdate = Convert.ToDateTime(dtpsendingdate.Text.Trim()).ToString("dd/MMM/yyyy");

                                    string _Subcategoryname = string.Empty;
                                    _Subcategoryname = Convert.ToString(drexpen.Cells["SubCategoryName"].Value);

                                    decimal _AMOUNT = decimal.Zero;
                                    _AMOUNT = Convert.ToDecimal(drexpen.Cells["Amount"].Value);



                                    try
                                    {
                                        bal.Insert_VsaAttest1("Insert_VsaAttest", obj);
                                        if (chkIsPaidByCmp.Checked == true)
                                        {
                                            bal.Insert_AppplicantExpenceProcess("Insert_AppplicantExpenceProcess", obj);

                                        }
                                        //if (Convert.ToInt32(Common.factoryid) == 1)
                                        //{
                                        //    Int32 _pettycashcategoryid = 0;
                                        //    Int32 _pettysubcashcategoryid = 0;
                                        //    DataTable dtc = new DataTable();
                                        //    dtc = bal.GETPETTYCASHCATEGORYID("GETPETTYCASHCATEGORYID", ddlMainCtg.Text.Trim().ToUpper());
                                        //    _pettycashcategoryid = Convert.ToInt32(dtc.Rows[0][0].ToString());

                                        //    DataTable dtsc = new DataTable();
                                        //    dtsc = bal.GETPETTYCASHsubCATEGORYID("GETPETTYCASHsubCATEGORYID", Convert.ToInt32(_pettycashcategoryid), _Subcategoryname);
                                        //    _pettysubcashcategoryid = Convert.ToInt32(dtsc.Rows[0][0].ToString());

                                        //    INSERT_PETTYCASH(obj.Payemnt, _tempEmpId, _pettycashcategoryid, _pettysubcashcategoryid, _AMOUNT, _PASSPORTNO, _EMPNAME);

                                        //}
                                        //if (chkTicket.Checked == true)
                                        //{
                                        //    obj.TicketBookedbyWhome = Common.username1;
                                        //    obj.TicketBookingDate = Convert.ToDateTime(dtpArrivalDt.Text);

                                        //    obj.TicketNumber = txtticketnumber.Text.Trim().ToUpper();
                                        //    obj.FlightName = txtflightname.Text.Trim().ToUpper();

                                        //    bal.Insert_TicketProfil("Insert_TicketProfil", obj);

                                        //}

                                    }
                                    catch (Exception exp)
                                    {
                                        MessageBox.Show(exp.Message);
                                    }
                                }

                            }
                        }
                        if (chkIsPaidByCmp.Checked == true)
                        {
                            bal.UpdateVsaAttest("UpdateVsaAttest", _tempEmpId, "YES", Convert.ToInt32(0), DateTime.Now, txtemailid.Text.Trim().ToUpper());
                        }
                        else if (chkIsPaidByCmp.Checked == false)
                        {
                            bal.UpdateVsaAttest("UpdateVsaAttest", _tempEmpId, "NO", Convert.ToInt32(0), DateTime.Now, txtemailid.Text.Trim().ToUpper());
                        }
                        //if (chkTicket.Checked == true)
                        //{
                        //    bal.UpdateTicketDetailsbytempempid("UpdateTicketDetailsbytempempid", _tempEmpId,Convert.ToDateTime(dtpArrivalDt.Text.Trim()),Common.username1,"yes");

                        //}
                    }
                }
                GetVisaAttestationApplicationType();
                bind_ddlApplicantMainCtg();
                getVisaApplicatinDetails_VsaAttestOnly();
                txtemailid.Text = "";

                MessageBox.Show("Selected Employee Visa Attestation Successfully...!");


            }
        }
        public void INSERT_PETTYCASH(string _paymentmode, Int32 _APPLICANTID, Int32 _CategoryID, Int32 _SUBID, decimal _AMT, string _passportno, string _empname)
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
            objp.Details = "VISA ATTESTATION PROCESS CHARGES  APPLICANT NAME :" + _empname + "PASSPORT NUMBER : " + _passportno;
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
        private void chkTicket_CheckedChanged(object sender, EventArgs e)
        {
            //if (chkTicket.Checked == true)
            //{
            //    pnlTck.Visible = true;
            //}
            //else if (chkTicket.Checked == false)
            //{
            //    pnlTck.Visible = false;
            //}
        }

        private void ddlvisaType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rbtCourier_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtCourier.Checked == true) { lblsendingtype.Text = "AWB NO"; lblsendingdate.Text = "Courier Sending Date :"; }
            else if (rbtEmail.Checked == true) { lblsendingtype.Text = "Email Ref"; lblsendingdate.Text = "Email Sending Date :"; }

        }

        private void rbtEmail_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtCourier.Checked == true) { lblsendingtype.Text = "AWB NO"; lblsendingdate.Text = "Courier Sending Date :"; }
            else if (rbtEmail.Checked == true) { lblsendingtype.Text = "Email Ref"; lblsendingdate.Text = "Email Sending Date :"; }

        }
    }
}
