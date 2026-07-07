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
    public partial class SmpleRequestView : Form
    {
        public Int32 _RID = 0;
        public SmpleRequestView()
        {
            InitializeComponent();
        }

        private void SmpleRequestView_Load(object sender, EventArgs e)
        {
            txtrequestID.Text = _RID.ToString();
            GetSmpleRequestList(); GetRequestListbyIDSmpleOnly();
            pnlreceivedsmplelength.Enabled = false;
            pnlEnter.Visible = false;
            this.WindowState = FormWindowState.Maximized;
        }
        public void GetSmpleRequestList()
        {
            txtbrandname.Text = "";
            txtentrydate.Text = "";
            txtselectiondate.Text = "";
            lblSelection.Text = "";
            txtseason.Text = "";
            txtetfno.Text = "";
            txtcolor.Text = "";
            txtrequestedqty.Text = "";
            txtswatchdetails.Text = "";
            txtusername.Text = "";

            BAL_Add_SampleLegthlibrary balsmp = new BAL_Add_SampleLegthlibrary();
            DataTable dt = new DataTable();
            dt = balsmp.GetRequestListonlySmplebyid1("GetRequestListonlySmplebyid1", Convert.ToInt32(txtrequestID.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                txtbrandname.Text = dt.Rows[0]["brandname"].ToString();
                txtentrydate.Text = dt.Rows[0]["datetime"].ToString();
                txtselectiondate.Text = dt.Rows[0]["meetingdate"].ToString();
                lblSelection.Text = dt.Rows[0]["selectiontype"].ToString();
                txtseason.Text = dt.Rows[0]["season"].ToString();
                txtetfno.Text = dt.Rows[0]["etfno"].ToString();
                txtcolor.Text = dt.Rows[0]["color"].ToString();
                txtrequestedqty.Text = dt.Rows[0]["qty"].ToString();
                txtswatchdetails.Text = dt.Rows[0]["swatchdetails"].ToString();
                txtusername.Text = dt.Rows[0]["username"].ToString();


            }

        }

        public void GetRequestListbyIDSmpleOnly()
        {

            BAL_Add_SampleLegthlibrary balsmp = new BAL_Add_SampleLegthlibrary();
            DataTable dt = new DataTable();
            dt = balsmp.GetRequestListonlySmplebyid1("GetRequestListbyIDSmpleOnlyExecution", Convert.ToInt32(txtrequestID.Text.Trim()));
            gvView.DataSource = dt;
            Common.gridcolor2(gvView);

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            sample.SampleRequestIDMtgAndInhouseDevelopment d = new SampleRequestIDMtgAndInhouseDevelopment();
            this.Close();
            d.Show();

        }

        private void chkreceived_CheckedChanged(object sender, EventArgs e)
        {
            pnlreceivedsmplelength.Enabled = false;
            if (chkreceived.Checked == true)
            {
                pnlreceivedsmplelength.Enabled = true;
                dtpreceiveddate.Focus();
            }
            else if (chkreceived.Checked == false)
            {
                pnlreceivedsmplelength.Enabled = false;
            }
        }

        private void btnAction_Click(object sender, EventArgs e)
        {
            pnlEnter.Visible = true;
            dtprequesteddate.Focus();
        }

        private void btnSave_Action_Click(object sender, EventArgs e)
        {
            //INSERT_SampleRequestIDMtgandInhouseDevelopmentHistryList
            BAL_Add_SampleLegthlibrary balsmp = new BAL_Add_SampleLegthlibrary();
            BO_Add_Fabric obj = new BO_Add_Fabric();
            obj.Date = DateTime.Now;
            obj.REQDATE = Convert.ToDateTime(dtprequesteddate.Text.Trim()).ToString("dd/MMM/yyyy");
            obj.Comment = txtcomment_action.Text.Trim().ToUpper();
            obj.ETFNo1 = Convert.ToInt32(txtexpectedETFno_Action.Text.Trim());
            obj.OPTIONREF = txtoptionref_action.Text.Trim().ToUpper();
            obj.EXPECTEDDATE = Convert.ToDateTime(dtpexpecteddate.Text.Trim()).ToString("dd/MMM/yyyy");
            obj.Rid = Convert.ToInt32(txtrequestID.Text.Trim());
            obj.Qty1 = Convert.ToDecimal(txtqty_action.Text.Trim());
            obj.Unitqty = "MTR";
            obj.Username = Common.username;
            obj.Status = "PROCESS";
            if (chkreceived.Checked == true)
            {
                obj.RECEIVEDDATE = "-";

            }
            try
            {
                balsmp.INSERT_SampleRequestIDMtgandInhouseDevelopmentHistryList("INSERT_SampleRequestIDMtgandInhouseDevelopmentHistryList", obj);
                balsmp.UpdateStatusbySampleRequestIDMtgAndInhouseDevelopmentBYID("UpdateStatusbySampleRequestIDMtgAndInhouseDevelopmentBYID", obj.Rid);
                GetRequestListbyIDSmpleOnly();
                pnlEnter.Visible = false;
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void btnSaveAndClosed_Click(object sender, EventArgs e)
        {
            //INSERT_SampleRequestIDMtgandInhouseDevelopmentHistryList
            BAL_Add_SampleLegthlibrary balsmp = new BAL_Add_SampleLegthlibrary();
            BO_Add_Fabric obj = new BO_Add_Fabric();
            obj.Date = DateTime.Now;
            if (chkreceived.Checked == true)
            {
                obj.RECEIVEDDATE = Convert.ToDateTime(dtpreceiveddate.Text.Trim()).ToString("dd/MMM/yyyy");
                obj.Rid = Convert.ToInt32(txtrequestID.Text.Trim());
            }
            try
            {
                Int32 _hid = 0;
                DataTable dt = new DataTable();
                dt = balsmp.GetRequestListonlySmplebyid1("top1GetRequestListbyIDSmpleOnlyExecution", Convert.ToInt32(txtrequestID.Text.Trim()));
                if (dt.Rows.Count > 0)
                {
                    _hid = Convert.ToInt32(dt.Rows[0][0].ToString());
                }
                balsmp.UpdateRxddatebySampleRequestIDMtgAndInhouseDevelopmentBYHistryid("UpdateRxddatebySampleRequestIDMtgAndInhouseDevelopmentBYHistryid", _hid, obj.RECEIVEDDATE);

                balsmp.UpdateStatusbySampleRequestIDMtgAndInhouseDevelopmentBYID("UpdateStatusbySampleRequestIDMtgAndInhouseDevelopmentBYID_cLOSED", obj.Rid);

                GetRequestListbyIDSmpleOnly();
                pnlEnter.Visible = false;
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlEnter.Visible = false;   
        }
    }
}
