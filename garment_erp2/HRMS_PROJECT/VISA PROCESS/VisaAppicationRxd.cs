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
    public partial class VisaAppicationRxd : Form
    {
        public VisaAppicationRxd()
        {
            InitializeComponent();
        }

        private void VisaAppicationRxd_Load(object sender, EventArgs e)
        {
            getVisaApplicatinDetails_UnderProcessOnly();
        }
        private void getVisaApplicatinDetails_UnderProcessOnly()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.getempRecurpmentDetails("getVisaApplicatinDetails_UnderProcessOnly");
            gvVisaAppProcss.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                gvVisaAppProcss.DataSource = dt; Common.gridcolor2(gvVisaAppProcss);
            }
            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvVisaAppProcss.Columns.Add(btn);
            btn.HeaderText = "Click Me";
            btn.Text = "Click Me";
            btn.Name = "btnClickMe";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;


            //bal.UpdateVisaApplicationExpence("UpdateVisaApplicationExpence", _tempEmpId, DateTime.Now, Convert.ToInt32(ddlvisaType.SelectedValue.ToString()), Common.Username1);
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

        private void btnVisaReceived_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();

            foreach (DataGridViewRow dr in gvVisaAppProcss.Rows)
            {
                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {
                    string _visanumber = string.Empty;
                    _visanumber = dr.Cells[1].Value.ToString();
                    DateTime _visaexpiredate = Convert.ToDateTime(dr.Cells[2].Value.ToString().ToString());

                    Int32 _tempempid = 0;
                    _tempempid = Convert.ToInt32(dr.Cells[3].Value.ToString());

                    bal.UPDATEvisanumberApplicationstatusfroApplicand("UPDATEvisanumberApplicationstatusfroApplicand", _tempempid, _visanumber, _visaexpiredate);

                }
            }

            getVisaApplicatinDetails_UnderProcessOnly();
        }

        private bool Validation_VisaReceiving()
        {
            bool flag = false;

            try
            {




                if (txtSaifZoneID.Text.ToString().Trim() == "" || txtSaifZoneID.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required SaifZone ID!"); txtSaifZoneID.Focus();
                }
                else if (txtvisaExpiredateAuto.Text.ToString().Trim() == "" || txtvisaExpiredateAuto.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Visa Expire Date !"); txtvisaExpiredateAuto.Focus();
                }
                else if (txtVisaNumberMention.Text.ToString().Trim() == "" || txtVisaNumberMention.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Visa Number!"); txtVisaNumberMention.Focus();
                }

                else if (txtComment.Text.ToString().Trim() == "" || txtComment.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Comment !"); txtComment.Focus();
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
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            if (rbtvisacorrection.Checked == true)
            {
                foreach (DataGridViewRow dr in gvVisaAppProcss.Rows)
                {
                    if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                    {

                        Int32 _tempempid = 0;
                        _tempempid = Convert.ToInt32(txtApplicantID.Text.Trim());

                        bal.InsertVisaProcessHistry("InsertVisaProcessHistry", _tempempid, rbtvisacorrection.Text.ToUpper(), txtComment.Text.Trim().ToUpper(), Common.UserID);
                        GetVisaHitryProcessList();

                    }
                }
                pnlvsaAttHistry.Visible = false;
                txtvisaExpiredateAuto.Text = "";
                txtVisaNumberMention.Text = "";
                txtSaifZoneID.Text = "";
                txtComment.Text = "";
                txtApplicantID.Text = "";
                getVisaApplicatinDetails_UnderProcessOnly();
            }
            if (rbtvisaresubmit.Checked == true)
            {
                foreach (DataGridViewRow dr in gvVisaAppProcss.Rows)
                {
                    if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                    {

                        Int32 _tempempid = 0;
                        _tempempid = Convert.ToInt32(txtApplicantID.Text.Trim());

                        bal.InsertVisaProcessHistry("InsertVisaProcessHistry", _tempempid, rbtvisaresubmit.Text.ToUpper(), txtComment.Text.Trim().ToUpper(), Common.UserID);
                        GetVisaHitryProcessList();
                    }
                }
                pnlvsaAttHistry.Visible = false;
                txtvisaExpiredateAuto.Text = "";
                txtVisaNumberMention.Text = "";
                txtSaifZoneID.Text = "";
                txtComment.Text = "";
                txtApplicantID.Text = "";
                getVisaApplicatinDetails_UnderProcessOnly();
            }
            if (rbtvisacannotprocess.Checked == true)
            {
                foreach (DataGridViewRow dr in gvVisaAppProcss.Rows)
                {
                    if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                    {

                        Int32 _tempempid = 0;
                        _tempempid = Convert.ToInt32(txtApplicantID.Text.Trim());

                        bal.InsertVisaProcessHistry("InsertVisaProcessHistry", _tempempid, rbtvisacannotprocess.Text.ToUpper(), txtComment.Text.Trim().ToUpper(), Common.UserID);
                        GetVisaHitryProcessList();
                    }
                }
                pnlvsaAttHistry.Visible = false;
                txtvisaExpiredateAuto.Text = "";
                txtVisaNumberMention.Text = "";
                txtSaifZoneID.Text = "";
                txtComment.Text = "";
                txtApplicantID.Text = "";
                getVisaApplicatinDetails_UnderProcessOnly();
            }

            if (rbtvisareceivedfinal.Checked == true)
            {
                if (Validation_VisaReceiving().Equals(true))
                {

                    foreach (DataGridViewRow dr in gvVisaAppProcss.Rows)
                    {
                        if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                        {
                            string _visanumber = string.Empty;
                            _visanumber = txtVisaNumberMention.Text.Trim().ToUpper();
                            DateTime _visaexpiredate = Convert.ToDateTime(txtvisaExpiredateAuto.Text.Trim());

                            Int32 _tempempid = 0;
                            _tempempid = Convert.ToInt32(txtApplicantID.Text.Trim());

                            if (dr.Cells["IsImmigrationRequired"].Value.ToString() == "NO")
                            {
                                bal.UPDATEvisanumberApplicationstatusfroApplicand11("UPDATEvisanumberApplicationstatusfroApplicand11", _tempempid, _visanumber, _visaexpiredate, Convert.ToDateTime(dtpVisaIssuedDate.Text.Trim()), Convert.ToDateTime(dtpVisaReceivedDate.Text.Trim()), Common.Username1, txtComment.Text.Trim().ToUpper());
                            }
                            else
                            {
                                bal.UPDATEvisanumberApplicationstatusfroApplicand1("UPDATEvisanumberApplicationstatusfroApplicand", _tempempid, _visanumber, _visaexpiredate, Convert.ToDateTime(dtpVisaIssuedDate.Text.Trim()), Convert.ToDateTime(dtpVisaReceivedDate.Text.Trim()), Common.Username1, txtComment.Text.Trim().ToUpper());
                            }
                        }
                    }
                    pnlvsaAttHistry.Visible = false;
                    txtvisaExpiredateAuto.Text = "";
                    txtVisaNumberMention.Text = "";
                    txtSaifZoneID.Text = "";
                    txtComment.Text = "";
                    txtApplicantID.Text = "";
                    getVisaApplicatinDetails_UnderProcessOnly();
                }


            }
        }

        private void GetVisaHitryProcessList()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dtvisahistry = new DataTable();
            dtvisahistry = bal.GetVisaUnderProcessingHistry("GetVisaUnderProcessingHistry", Convert.ToInt32(txtApplicantID.Text.Trim()));
            gvvisahistry.DataSource = dtvisahistry; Common.gridcolor2(gvvisahistry);
        }

        private void gvVisaAppProcss_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvVisaAppProcss.Columns["btnClickMe"].Index && e.RowIndex >= 0)
            {
                txtApplicantID.Text = gvVisaAppProcss["id", e.RowIndex].Value.ToString();
                pnlvsaAttHistry.Visible = true;
                GetVisaHitryProcessList();
            }

        }

        private void dtpVisaIssuedDate_CloseUp(object sender, EventArgs e)
        {
            txtvisaExpiredateAuto.Text = Convert.ToString(Convert.ToDateTime(dtpVisaIssuedDate.Text.Trim()).AddDays(55).ToString("dd/MMM/yyyy"));
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            pnlvsaAttHistry.Visible = false;
            txtvisaExpiredateAuto.Text = "";
            txtVisaNumberMention.Text = "";
            txtSaifZoneID.Text = "";
            txtComment.Text = "";
            txtApplicantID.Text = "";
        }

        private void gvVisaAppProcss_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void rbtVisaRenewalUnderProcess_CheckedChanged(object sender, EventArgs e)
        {
            btnSave.Text = rbtvisaresubmit.Text.ToUpper();
        }

        private void rbtvisacorrection_CheckedChanged(object sender, EventArgs e)
        {
            btnSave.Text = rbtvisacorrection.Text.ToUpper();
        }

        private void rbtvisaresubmit_CheckedChanged(object sender, EventArgs e)
        {
            btnSave.Text = rbtvisaresubmit.Text.ToUpper();
        }

        private void rbtvisareceivedfinal_CheckedChanged(object sender, EventArgs e)
        {
            btnSave.Text = rbtvisareceivedfinal.Text.ToUpper();
        }

        private void rbtvisacannotprocess_CheckedChanged(object sender, EventArgs e)
        {
            btnSave.Text = rbtvisacannotprocess.Text.ToUpper();
        }
    }
}
