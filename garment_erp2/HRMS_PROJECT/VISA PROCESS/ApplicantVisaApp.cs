using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.VISA_PROCESS
{
    public partial class ApplicantVisaApp : Form
    {
        public ApplicantVisaApp()
        {
            InitializeComponent();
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
        private void ApplicantVisaApp_Load(object sender, EventArgs e)
        {
            getVisaApplicatinDetails_ApprovedOnly(); bind_ddlApplicantMainCtg();
            bind_VisaAppType(); GetApplicantExpenceValuationlist();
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

                gvVisaAppProcss.Columns.Add(btn);
                btn.HeaderText = "Detais";
                btn.Text = "Detais";
                btn.Name = "btnDetail";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;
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

        private void gvVisaAppExpences_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvVisaAppProcss_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvVisaAppProcss.IsCurrentCellDirty)
            {
                gvVisaAppProcss.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gvVisaAppExpences_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvVisaAppExpences_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvVisaAppExpences.IsCurrentCellDirty)
            {
                gvVisaAppExpences.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        public void INSERT_PETTYCASH(string _paymentmode, Int32 _APPLICANTID, Int32 _CategoryID, Int32 _SUBID, decimal _AMT)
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
            objp.Details = "NEW VISA ARRIVAL PROCESS ";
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
        private void btnSave_Click(object sender, EventArgs e)
        {
            //Insert Each Recurpment Expencess
            HR_BO_ADD_MASTER obj = new HR_BO_ADD_MASTER();
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();


            foreach (DataGridViewRow dremp in gvVisaAppProcss.Rows)
            {
                if (dremp.Cells[0].Value != null)
                {
                    Int32 _tempEmpId = 0;
                    _tempEmpId = Convert.ToInt32(dremp.Cells["ID"].Value);

                    foreach (DataGridViewRow drexpen in gvVisaAppExpences.Rows)
                    {
                        if (Convert.ToBoolean(drexpen.Cells[0].Value) == true)
                        {

                            Int32 _AppExpId = 0;
                            _AppExpId = Convert.ToInt32(drexpen.Cells["AppExpId"].Value);

                            obj.AppExpId = _AppExpId;
                            obj.TempEmpid = _tempEmpId;
                            obj.Datetime = DateTime.Now;
                            obj.IsActive = true;
                            obj.Regid = Common.UserID;


                            if (rbtCash.Checked == true) { obj.Payemnt = rbtCash.Text; }
                            else if (rbtCheque.Checked == true) { obj.Payemnt = rbtCheque.Text; }

                            string _Subcategoryname = string.Empty;
                            _Subcategoryname = Convert.ToString(drexpen.Cells["SubCategoryName"].Value);

                            decimal _AMOUNT = decimal.Zero;
                            _AMOUNT = Convert.ToDecimal(drexpen.Cells["Amount"].Value);


                            try
                            {
                                bal.Insert_AppplicantExpenceProcess("Insert_AppplicantExpenceProcess", obj);
                                //GETPETTYCASHCATEGORYID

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

                                //    INSERT_PETTYCASH(obj.Payemnt, _tempEmpId, _pettycashcategoryid, _pettysubcashcategoryid, _AMOUNT);
                                //}
                            }
                            catch (Exception exp)
                            {
                                MessageBox.Show(exp.Message);
                            }
                        }


                    }
                    bal.UpdateVisaApplicationExpence("UpdateVisaApplicationExpence", _tempEmpId, DateTime.Now, Convert.ToInt32(ddlvisaType.SelectedValue.ToString()), Common.Username1);
                }
            }
            getVisaApplicatinDetails_ApprovedOnly();
            bind_VisaAppType(); GetApplicantExpenceValuationlist();
            MessageBox.Show("Selected Employee Visa Process Successfully...!");

        }

        private void ddlMainCtg_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void GetApplicantExpenceValuationlistbyMainCtgID()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            gvVisaAppExpences.DataSource = dt; dt = bal.GetApplicantExpenceValuationlistbyMainCtgID("GetApplicantExpenceValuationlistbyMainCtgID", Convert.ToInt32(ddlMainCtg.SelectedValue.ToString()));

            gvVisaAppExpences.DataSource = dt; Common.gridcolor2(gvVisaAppExpences);
            //gvVisaAppExpences.Columns["SUBID"].Visible = false;
            gvVisaAppExpences.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

        }
        private void ddlMainCtg_SelectedValueChanged(object sender, EventArgs e)
        {
            if (ddlMainCtg.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                GetApplicantExpenceValuationlistbyMainCtgID();
            }
        }
        private void getemployeebasicdetails(Int32 _ApplicantID)
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.getApplicatinDetails_InhousebyApplicantID("GetEmployeeBasicDetailsbyEmpId", Convert.ToInt32(_ApplicantID));
            if (dt.Rows.Count > 0)
            {
                txtfamilyname.Text = dt.Rows[0]["familyname"].ToString();
                txtfullname.Text = dt.Rows[0]["fullname"].ToString();
                txtfathername.Text = dt.Rows[0]["fathersname"].ToString();
                txtmothername.Text = dt.Rows[0]["monthername"].ToString();
                txtreligion.Text = dt.Rows[0]["religion"].ToString();
                txtplaceofbirth.Text = dt.Rows[0]["placeofbirth"].ToString();
                txtfname.Text = dt.Rows[0]["firstname"].ToString();
                txtlastname.Text = dt.Rows[0]["lastname"].ToString();

                txtmiddlename.Text = dt.Rows[0]["middlename"].ToString();
                ddlmartialstatus.Text = dt.Rows[0]["martialstatus"].ToString();
                txtcountryofbirth.Text = dt.Rows[0]["countryofbirth"].ToString();
                txtpassportplaceofissue.Text = dt.Rows[0]["passportplaceofissue"].ToString();

                txtpassportdateofissue.Text = dt.Rows[0]["passportdateofissue"].ToString();
                txtmobileno.Text = dt.Rows[0]["mobile"].ToString();
                txtemailid.Text = dt.Rows[0]["emailid"].ToString();
                txthomecountrytel.Text = dt.Rows[0]["homecountrytel"].ToString();
                txtvisasalary.Text = dt.Rows[0]["visasalary"].ToString();

            }

        }
        private void gvVisaAppProcss_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            pnlbasicdetails.Visible = false;
            txtfamilyname.Text = "";
            txtfullname.Text = "";
            txtfathername.Text = "";
            txtmothername.Text = "";
            txtreligion.Text = "";
            txtplaceofbirth.Text = "";
            txtfname.Text = "";
            txtlastname.Text = "";

            txtmiddlename.Text = "";
            ddlmartialstatus.Text = "";
            txtcountryofbirth.Text = "";
            txtpassportplaceofissue.Text = "";

            txtpassportdateofissue.Text = "";
            txtmobileno.Text = "";
            txtemailid.Text = "";
            txthomecountrytel.Text = "";
            txtvisasalary.Text = "";
            pbemp.Image = null;
            if (e.ColumnIndex == gvVisaAppProcss.Columns["btnDetail"].Index && e.RowIndex >= 0)
            {
                Int32 _ApplicantID = Convert.ToInt32(gvVisaAppProcss["id", e.RowIndex].Value.ToString());
                getemployeebasicdetails(_ApplicantID);
                pnlbasicdetails.Visible = true;
                pnlbasicdetails.BringToFront();
                MemoryStream stream = new MemoryStream();
                stream = Common.GetEmployeeImage1(Convert.ToInt32(_ApplicantID));
                if (Convert.ToInt64(stream.Length.ToString()) > 0)
                {
                    pbemp.Image = Image.FromStream(stream);
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            pnlbasicdetails.Visible = false;

            txtfamilyname.Text = "";
            txtfullname.Text = "";
            txtfathername.Text = "";
            txtmothername.Text = "";
            txtreligion.Text = "";
            txtplaceofbirth.Text = "";
            txtfname.Text = "";
            txtlastname.Text = "";

            txtmiddlename.Text = "";
            ddlmartialstatus.Text = "";
            txtcountryofbirth.Text = "";
            txtpassportplaceofissue.Text = "";

            txtpassportdateofissue.Text = "";
            txtmobileno.Text = "";
            txtemailid.Text = "";
            txthomecountrytel.Text = "";
            txtvisasalary.Text = "";

        }
    }
}
