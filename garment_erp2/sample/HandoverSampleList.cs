using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.sample
{
    public partial class HandoverSampleList : Form
    {
        public HandoverSampleList()
        {
            InitializeComponent();
        }

        private void gvhandoverlistsample_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        public void BuyerList()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            //dt = bal.GetDataListOnly("GetBrandProfile");
            dt = bal.GetUserWiseBrandListbyregid("GetUserWiseBrandListbyregid", Common.UserID);
            if (dt.Rows.Count > 0)
            {
                ddlbrandname.DataSource = dt;
                ddlbrandname.DisplayMember = "brandname";
                ddlbrandname.ValueMember = "brandname";

            }
        }

        private void HandoverSampleList_Load(object sender, EventArgs e)
        {
            BuyerList(); GetHandOverListbyBuyerName();
            this.WindowState = new FormWindowState();
        }
        private void GetHandOverListbyBuyerName()
        {
            gvhandoverlistsample.DataSource = null;
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.GetHandOverListbyBuyerName("GetHandOverListbyBuyerName", Convert.ToString(ddlbrandname.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                gvhandoverlistsample.DataSource = dt;
                Common.gridcolor2(gvhandoverlistsample);
            }
        }
        private void ddlbrandname_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetHandOverListbyBuyerName();
        }

        private void gvhandoverlistsample_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvhandoverlistsample.IsCurrentCellDirty)
            {
                gvhandoverlistsample.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void rbtCourier_CheckedChanged(object sender, EventArgs e)
        {
            Event();
        }
        public void Event()
        {
            string _sendingtype = string.Empty;
            string _withdriver = string.Empty;
            string _awbno = string.Empty;
            if (rbtCourier.Checked == true)
            {
                lblsendingtype.Text = "AWB NO";
                lblsendingdate.Text = "Courier Date";
                _sendingtype = rbtCourier.Text.ToUpper();
                _awbno = txtemailid.Text.ToUpper();
                _withdriver = "-";
            }
            if (rbtEmail.Checked == true)
            {
                lblsendingtype.Text = "Driver Name";
                lblsendingdate.Text = "Sending Date";
                _sendingtype = rbtEmail.Text.ToUpper();
                _withdriver = txtemailid.Text.ToUpper();
                _awbno = "-";
            }
        }

        private void rbtEmail_CheckedChanged(object sender, EventArgs e)
        {
            Event();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Int32 _Dispatchid = 0;
            if (gvhandoverlistsample.Rows.Count > 0)
            {
                string _sendingtype = string.Empty;
                string _withdriver = string.Empty;
                string _awbno = string.Empty;
                if (rbtCourier.Checked == true)
                {
                    lblsendingtype.Text = "AWB NO";
                    lblsendingdate.Text = "Courier Date";
                    _sendingtype = rbtCourier.Text.ToUpper();
                    _awbno = txtemailid.Text.ToUpper();
                    _withdriver = "-";
                }
                if (rbtEmail.Checked == true)
                {
                    lblsendingtype.Text = "Driver Name";
                    lblsendingdate.Text = "Sending Date";
                    _sendingtype = rbtEmail.Text.ToUpper();
                    _withdriver = txtemailid.Text.ToUpper();
                    _awbno = "-";

                }

                BAL_Add_SampleLegthlibrary bal = new BAL_Add_SampleLegthlibrary();
                DataTable dt = new DataTable();
                dt = bal.Insert_DispatchSampleList("Insert_DispatchSampleList", DateTime.Now, lblsendingtype.Text.Trim().ToUpper(), _txtAttention.Text.Trim().ToUpper(), Convert.ToDateTime(dtpsendingdate.Text.Trim()).ToString("dd/MMM/yyyy"), _txtNarration.Text.Trim().ToUpper(), Common.UserID, txtemailid.Text.Trim());
                txtemailid.Text = ""; _txtAttention.Text = ""; _txtNarration.Text = "";
                _Dispatchid = Convert.ToInt32(dt.Rows[0][0].ToString());


            }
            else
            {
                MessageBox.Show("Please Select Row's From Grid ...", "DISPATCH SAMPLE TO BUYER", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            foreach (DataGridViewRow rw in gvhandoverlistsample.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {
                    Int32 _sampleid = Convert.ToInt32(rw.Cells["sampleid"].Value.ToString());
                    BAL_Add_SampleLegthlibrary bal = new BAL_Add_SampleLegthlibrary();
                    DataTable dt = new DataTable();
                    dt = null;


                    //dt = bal.UPDATESAMPLEDISPATCHSTATUS("UPDATESAMPLEDISPATCHSTATUS", _sampleid, _sendingtype, _awbno, _withdriver);
                    dt = bal.UPDATESAMPLEDISPATCHSTATUS("UPDATESAMPLEDISPATCHSTATUS", _sampleid, _Dispatchid);

                }

            }
            MessageBox.Show("SELECT ROW'S SAMPLE DISPATCH TO CUSTOMER UPDATE SUCCESSFULLY..", "DISPATCH SAMPLE TO BUYER # Dispatch ID :" + _Dispatchid, MessageBoxButtons.OK, MessageBoxIcon.Information);

            GetHandOverListbyBuyerName();
            SampleDispatchPrint(_Dispatchid);
        }

        private void SampleDispatchPrint(int _Dispatchid)
        {
            this.Text = this.Text + "     [Searching Please Wait...]";
            this.Enabled = false;
            this.Cursor = Cursors.WaitCursor;

            System.Data.DataTable dtreport = new System.Data.DataTable();

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();

            dtreport = bal.GetDispatchDetailsbyID("GetDispatchDetailsbyID", _Dispatchid);

            if (dtreport.Rows.Count > 0)
            {

                this.Text = "HANDOVER SAMPLE LIST.....";
                this.Enabled = true;
                rptViewer r = new rptViewer();
                r.View_Report_samplereport1("SAMPLEDISPATCHNOTE", "", dtreport, "L");
                r.Show();
                this.Cursor = Cursors.Default;

            }
        }

        private void dtpHandoverDate_CloseUp(object sender, EventArgs e)
        {
            string Handoverdate = string.Empty;
            Handoverdate = Convert.ToDateTime(dtpHandoverDate.Text.Trim()).ToString("dd/MMMM/yyyy");
            gvhandoverlistsample.DataSource = null;
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.GetHandOverListbyBuyerName1("GetHandOverListbyBuyerName1", Convert.ToString(ddlbrandname.Text.Trim()), Handoverdate);
            if (dt.Rows.Count > 0)
            {
                gvhandoverlistsample.DataSource = dt;
                Common.gridcolor2(gvhandoverlistsample);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvhandoverlistsample.Rows)
            {

                dr.Cells[0].Value = true;

            }

        }
    }
}
