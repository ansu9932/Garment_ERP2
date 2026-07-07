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
    public partial class VisaCancellationProcess : Form
    {
        public string _TYPE = string.Empty;
        public VisaCancellationProcess()
        {
            InitializeComponent();
        }
        private void GetCancellationListApprovedOnly()
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); gvVisaAppProcss.DataSource = dt;
            dt = balemp.GetCancellationbyREADYTOCANCELLATION("GetCancellationbyREADYTOCANCELLATION");
            gvVisaAppProcss.DataSource = dt;
            Common.gridcolor2(gvVisaAppProcss);
        }

        private void VisaCancellationProcess_Load(object sender, EventArgs e)
        {
            if (_TYPE == "VISARENEWAL")
            {
                rbtvisarenewal.Checked = true;
                rbtvisarenewal.Visible = true;
                rbtcancellation.Visible = false;
                lbltext.Text = "VISA RENEWAL PROCEDURE";
            }
            else if (_TYPE == "CANCELLATION")
            {
                rbtcancellation.Checked = true;
                rbtcancellation.Visible = true;
                rbtvisarenewal.Visible = false;
                lbltext.Text = "VISA CANCELLATION/Absconder PROCEDURE";
            }
            else if (_TYPE== "READY TO VISA STAMPING")
            {
                rbtcancellation.Checked = false;
                rbtcancellation.Visible = false;
                rbtvisarenewal.Visible = false;
                rbtVisaStamping.Checked = true;
                lbltext.Text = "VISA STAMPING  PROCEDURE";

            }
            GetCancellationListApprovedOnly(); bind_ddlApplicantMainCtg();
            bind_VisaAppType(); GetApplicantExpenceValuationlist();
            BIND_GRID();
            this.WindowState = FormWindowState.Maximized;
        }
        private void GetApplicantExpenceValuationlist()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            gvVisaAppExpences.DataSource = dt; dt = bal.getempRecurpmentDetails("GetApplicantExpenceValuationlist");

            gvVisaAppExpences.DataSource = dt; Common.gridcolor2(gvVisaAppExpences);

        }
        private void bind_VisaAppType()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.getempRecurpmentDetails("GetVisaApplicationType");
            if (dt.Rows.Count > 0)
            {
                ddlvisaType.DataSource = dt;
                ddlvisaType.DisplayMember = "VisaApplicationType";
                ddlvisaType.ValueMember = "VisaApplicationTypeID";
            }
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
        private void getVisaApplicatinDetails_ApprovedOnly()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.getempRecurpmentDetails("GetVisaApplicationApprovedOnly");
            gvVisaAppProcss.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                gvVisaAppProcss.DataSource = dt; Common.gridcolor2(gvVisaAppProcss);
                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvVisaAppProcss.Rows)
            {
                dr.Cells[0].Value = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvVisaAppProcss.Rows)
            {
                dr.Cells[0].Value = false;
            }
        }

        private void gvVisaAppProcss_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvVisaAppProcss.IsCurrentCellDirty)
            {
                gvVisaAppProcss.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gvVisaAppExpences_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvVisaAppExpences.IsCurrentCellDirty)
            {
                gvVisaAppExpences.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();


            HR_BO_ADD_EMPLOYEE objemp = new HR_BO_ADD_EMPLOYEE();
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();

            if (rbtVisaStamping.Checked == true)
            {


                foreach (DataGridViewRow dremp in gvVisaAppProcss.Rows)
                {
                    if (Convert.ToBoolean(dremp.Cells[0].Value) == true)
                    {
                        Int32 _EmpId = 0;
                        _EmpId = Convert.ToInt32(dremp.Cells["EmpID"].Value);

                        Int32 _vacationid = 0;
                        _vacationid = Convert.ToInt32(dremp.Cells["ID"].Value);


                        foreach (DataGridViewRow drexpen in gvVisaAppExpences.Rows)
                        {
                            if (Convert.ToBoolean(drexpen.Cells[0].Value) == true)
                            {

                                Int32 _AppExpId = 0;
                                _AppExpId = Convert.ToInt32(drexpen.Cells["AppExpId"].Value);
                                objemp.AppExpID = _AppExpId;
                                objemp.Empid = _EmpId;
                                objemp.Datetime = DateTime.Now;
                                objemp.IsActive = true;
                                objemp.Regid = Common.UserID;
                                //if (rbtCash.Checked == true) { objemp.PaymentMode = rbtCash.Text; }
                                //else if (rbtCheque.Checked == true) { objemp.PaymentMode = rbtCheque.Text; }

                                objemp.PaymentMode = drexpen.Cells["PAYMENTMODE"].Value.ToString();
                                objemp.Regid = Common.UserID;
                                objemp.Remark = "-";
                                objemp.IsPaid = "NO";
                                objemp.VacationID = _vacationid;
                                try
                                {
                                    balemp.Insert_VisaStamping("Insert_VisaStamping", objemp);
                                    balemp.UpdateVisaRenewalUnderProcess("UpdateVisaStampingPaymentUnderProcess", Convert.ToInt32(_EmpId));

                                }
                                catch (Exception exp)
                                {
                                    MessageBox.Show(exp.Message);
                                }

                            }
                        }
                        balemp.UpdateVisaRenewalUnderProcess("UpdateVisaStampingUnderProcess", Convert.ToInt32(dremp.Cells["ID"].Value));
                    }


                }
                
                GetCancellationListApprovedOnly();
                bind_VisaAppType(); GetApplicantExpenceValuationlist();
                MessageBox.Show("Selected Employee Visa Stamping Payment Process Successfully...!");
            }

            if (rbtvisarenewal.Checked == true)
            {


                foreach (DataGridViewRow dremp in gvVisaAppProcss.Rows)
                {
                    if (Convert.ToBoolean(dremp.Cells[0].Value) == true)
                    {
                        Int32 _EmpId = 0;
                        _EmpId = Convert.ToInt32(dremp.Cells["Emp ID"].Value);

                        Int32 _vacationid = 0;
                        _vacationid = Convert.ToInt32(dremp.Cells["ID"].Value);


                        foreach (DataGridViewRow drexpen in gvVisaAppExpences.Rows)
                        {
                            if (Convert.ToBoolean(drexpen.Cells[0].Value) == true)
                            {

                                Int32 _AppExpId = 0;
                                _AppExpId = Convert.ToInt32(drexpen.Cells["AppExpId"].Value);
                                objemp.AppExpID = _AppExpId;
                                objemp.Empid = _EmpId;
                                objemp.Datetime = DateTime.Now;
                                objemp.IsActive = true;
                                objemp.Regid = Common.UserID;
                                //if (rbtCash.Checked == true) { objemp.PaymentMode = rbtCash.Text; }
                                //else if (rbtCheque.Checked == true) { objemp.PaymentMode = rbtCheque.Text; }

                                objemp.PaymentMode = drexpen.Cells["PAYMENTMODE"].Value.ToString();
                                objemp.Regid = Common.UserID;
                                objemp.Remark = "-";
                                objemp.IsPaid = "NO";
                                objemp.VacationID = _vacationid;
                                try
                                {
                                    balemp.Insert_VisaStamping("Insert_VisaStamping", objemp);
                                    //if (Convert.ToInt32(Common.factoryid) == 1)
                                    //{
                                    //    string _Subcategoryname = string.Empty;
                                    //    _Subcategoryname = Convert.ToString(drexpen.Cells["SubCategoryName"].Value);
                                    //    obj = new HR_BO_ADD_MASTER();
                                    //    bal = new HR_BAL_ADD_MASTER();


                                    //    decimal _AMOUNT = decimal.Zero;
                                    //    _AMOUNT = Convert.ToDecimal(drexpen.Cells["Amount"].Value);

                                    //    Int32 _pettycashcategoryid = 0;
                                    //    Int32 _pettysubcashcategoryid = 0;
                                    //    DataTable dtc = new DataTable();
                                    //    dtc = bal.GETPETTYCASHCATEGORYID("GETPETTYCASHCATEGORYID", ddlMainCtg.Text.Trim().ToUpper());
                                    //    _pettycashcategoryid = Convert.ToInt32(dtc.Rows[0][0].ToString());

                                    //    DataTable dtsc = new DataTable();
                                    //    dtsc = bal.GETPETTYCASHsubCATEGORYID("GETPETTYCASHsubCATEGORYID", Convert.ToInt32(_pettycashcategoryid), _Subcategoryname);
                                    //    _pettysubcashcategoryid = Convert.ToInt32(dtsc.Rows[0][0].ToString());


                                    //    INSERT_PETTYCASH(obj.Payemnt, dremp.Cells["Empname"].Value.ToString(), dremp.Cells["Passportnumber"].Value.ToString(), _EmpId, _pettycashcategoryid, _pettysubcashcategoryid, _AMOUNT);

                                    //}

                                }
                                catch (Exception exp)
                                {
                                    MessageBox.Show(exp.Message);
                                }

                            }
                        }
                        balemp.UpdateVisaRenewalUnderProcess("UpdateVisaRenewalUnderProcess", Convert.ToInt32(dremp.Cells["ID"].Value));
                    }


                }
                MessageBox.Show("Selected Employee Visa Renewal");

                GetCancellationListApprovedOnly();
                bind_VisaAppType(); GetApplicantExpenceValuationlist();
                MessageBox.Show("Selected Employee Visa Renewal Payment Process Successfully...!");
            }
            if (rbtcancellation.Checked == true)
            {
                foreach (DataGridViewRow dremp1 in gvVisaAppProcss.Rows)
                {
                    if (Convert.ToBoolean(dremp1.Cells[0].Value) == true)
                    {
                        Int32 _EmpId = 0;
                        _EmpId = Convert.ToInt32(dremp1.Cells["Emp ID"].Value);

                        Int32 _vacationid = 0;
                        _vacationid = Convert.ToInt32(dremp1.Cells["ID"].Value);


                        foreach (DataGridViewRow drexpen1 in gvVisaAppExpences.Rows)
                        {
                            if (Convert.ToBoolean(drexpen1.Cells[0].Value) == true)
                            {

                                Int32 _AppExpId = 0;
                                _AppExpId = Convert.ToInt32(drexpen1.Cells["AppExpId"].Value);
                                objemp.AppExpID = _AppExpId;
                                objemp.Empid = _EmpId;
                                objemp.Datetime = DateTime.Now;
                                objemp.IsActive = true;
                                objemp.Regid = Common.UserID;
                                //if (rbtCash.Checked == true) { objemp.PaymentMode = rbtCash.Text; }
                                //else if (rbtCheque.Checked == true) { objemp.PaymentMode = rbtCheque.Text; }

                                objemp.PaymentMode = drexpen1.Cells["PAYMENTMODE"].Value.ToString();

                                objemp.Regid = Common.UserID;
                                objemp.Remark = "-";
                                objemp.IsPaid = "NO";

                                objemp.VacationID = _vacationid;
                                try
                                {
                                    balemp.Insert_VisaStamping("Insert_VisaStamping", objemp);

                                    //string _Subcategoryname = string.Empty;
                                    //_Subcategoryname = Convert.ToString(drexpen.Cells["SubCategoryName"].Value);
                                    //obj = new HR_BO_ADD_MASTER();
                                    //bal = new HR_BAL_ADD_MASTER();


                                    //decimal _AMOUNT = decimal.Zero;
                                    //_AMOUNT = Convert.ToDecimal(drexpen.Cells["Amount"].Value);

                                    //Int32 _pettycashcategoryid = 0;
                                    //Int32 _pettysubcashcategoryid = 0;
                                    //DataTable dtc = new DataTable();
                                    //dtc = bal.GETPETTYCASHCATEGORYID("GETPETTYCASHCATEGORYID", ddlMainCtg.Text.Trim().ToUpper());
                                    //_pettycashcategoryid = Convert.ToInt32(dtc.Rows[0][0].ToString());

                                    //DataTable dtsc = new DataTable();
                                    //dtsc = bal.GETPETTYCASHsubCATEGORYID("GETPETTYCASHsubCATEGORYID", Convert.ToInt32(_pettycashcategoryid), _Subcategoryname);
                                    //_pettysubcashcategoryid = Convert.ToInt32(dtsc.Rows[0][0].ToString());

                                    //INSERT_PETTYCASH(obj.Payemnt, dremp.Cells["Empname"].Value.ToString(), dremp.Cells["Passportnumber"].Value.ToString(), _EmpId, _pettycashcategoryid, _pettysubcashcategoryid, _AMOUNT);

                                }
                                catch (Exception exp)
                                {
                                    MessageBox.Show(exp.Message);
                                }

                            }
                        }
                        balemp.UpdateVisaCancellationUnderProcess("UpdateVisaCancellationUnderProcess", Convert.ToInt32(dremp1.Cells["ID"].Value));
                    }


                }
                MessageBox.Show("Selected Employee Visa Cancellation");


                GetCancellationListApprovedOnly();
                bind_VisaAppType(); GetApplicantExpenceValuationlist();
                MessageBox.Show("Selected Employee Visa Cancellation Payment Process Successfully...!");
            }



            BIND_GRID();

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

        private void GetApplicantExpenceValuationlistbyMainCtgID()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            gvVisaAppExpences.DataSource = dt; dt = bal.GetApplicantExpenceValuationlistbyMainCtgID("GetApplicantExpenceValuationlistbyMainCtgID", Convert.ToInt32(ddlMainCtg.SelectedValue.ToString()));

            gvVisaAppExpences.DataSource = dt; Common.gridcolor2(gvVisaAppExpences);
            gvVisaAppExpences.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

        }
        private void ddlMainCtg_SelectedValueChanged(object sender, EventArgs e)
        {
            if (ddlMainCtg.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                GetApplicantExpenceValuationlistbyMainCtgID();
            }
        }

        private void rbttermination_CheckedChanged(object sender, EventArgs e)
        {
            BIND_GRID();
        }

        private void BIND_GRID()
        {
            gvVisaAppProcss.DataSource = null;
            //READYTOVISARENEWALPROCESS
            if (rbtcancellation.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvVisaAppProcss.DataSource = dt;
                dt = bal.READYTOVISARENEWALPROCESS("READYTOCANCELLATIONPROCESS");
                gvVisaAppProcss.DataSource = dt; Common.gridcolor2(gvVisaAppProcss);
            }

            if (rbtvisarenewal.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvVisaAppProcss.DataSource = dt;
                dt = bal.READYTOVISARENEWALPROCESS("READYTOVISARENEWALPROCESS");
                gvVisaAppProcss.DataSource = dt; Common.gridcolor2(gvVisaAppProcss);


            }
            if (rbtVisaStamping.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
                DataTable dt = new DataTable(); gvVisaAppProcss.DataSource = dt;
                dt = bal.READYTOVISARENEWALPROCESS("READYTOVISAStampingPROCESS");
                gvVisaAppProcss.DataSource = dt; Common.gridcolor2(gvVisaAppProcss);


            }

        }

        private void rbtcancellation_CheckedChanged(object sender, EventArgs e)
        {
            BIND_GRID();
        }

        private void ddlMainCtg_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void gvVisaAppExpences_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
