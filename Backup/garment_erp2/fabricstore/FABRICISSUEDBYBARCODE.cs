using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.fabricstore
{
    public partial class FABRICISSUEDBYBARCODE : Form
    {
        DataTable dtmain = new DataTable();

        public FABRICISSUEDBYBARCODE()
        {
            InitializeComponent();
        }

        private void txtbarcode_TextChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            BO_Add_Fabric objfb = new BO_Add_Fabric();
            BAL_Add_Febric balobj = new BAL_Add_Febric();

            dt = null;
            dt = bal.getbarcodeqtyfrompackinglist("getbarcodeqtyfrompackinglist", txtbarcode.Text.Trim());
            if (dt != null && dt.Rows.Count > 0)
            {
                objfb.Pono = 0;
                objfb.Issueddate = DateTime.Now.ToString("dd/MMM/yyyy");
                objfb.Issuedrolldatetime = DateTime.Now;
                objfb.Fcyname = Common.Factoryname;
                objfb.Issuedqty = Convert.ToDecimal(dt.Rows[0]["qty"].ToString());
                objfb.Regid = Common.UserID;
                objfb.Codex = dt.Rows[0]["codex"].ToString();
                objfb.Istransfer = "SENT";
                objfb.Isclosed = "NO";

                try
                {
                    balobj.ISSUEDFABRICTOPRODUCTION("ISSUEDFABRICTOPRODUCTION", objfb);

                    //dtmain.Merge(dt);
                    //gvbarcodedetails.DataSource = dtmain;
                    //Common.gridcolor1(gvbarcodedetails);

                    txtbarcode.Text = ""; txtbarcode.Focus();

                }
                catch (Exception ex1)
                {
                    MessageBox.Show(ex1.Message);
                }
            }
            bind_summaryroll();
            bind_summaryrolllist();
        }

        private void bind_summaryrolllist()
        {

            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            BO_Add_Fabric objfb = new BO_Add_Fabric();
            BAL_Add_Febric balobj = new BAL_Add_Febric();

            dt = balobj.issuedsummaryqtylist("issuedsummaryqtylistrollwise", Common.UserID);
            gvbarcodedetails.DataSource = dt;
            Common.gridcolor2(gvbarcodedetails);
        }

        private void bind_summaryroll()
        {

            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            BO_Add_Fabric objfb = new BO_Add_Fabric();
            BAL_Add_Febric balobj = new BAL_Add_Febric();

            dt = balobj.issuedsummaryqtylist("issuedsummaryqtylist", Common.UserID);
            gvsummary.DataSource = dt;
            Common.gridcolor2(gvsummary);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //BAL_Add_Febric balfb = new BAL_Add_Febric();
            //foreach (DataGridViewRow dr1 in gvbarcodedetails.Rows)
            //{
            //    balfb.updaterollno_true("UPDATEISCLOSED", dr1.Cells["codex"].Value.ToString());
            //}
            //MessageBox.Show("ROLL ISSUED SUCCESSFULLY");
            //gvbarcodedetails.DataSource = null;
        }


        private void FABRICISSUEDBYBARCODE_Load(object sender, EventArgs e)
        {
            bind_summaryroll();
            bind_summaryrolllist();
        }
    }
}
