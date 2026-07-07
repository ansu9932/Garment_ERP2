using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code.BAL;
using garment_erp2.App_Code.BO;

namespace garment_erp2.IMPORT_DEPT
{
    public partial class GOODSLANDED : Form
    {
        public Int32 _JobID = 0;
        public GOODSLANDED()
        {
            InitializeComponent();
        }

        private void pnlview_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnbackjoblist_Click(object sender, EventArgs e)
        {
            garment_erp2.IMPORT_DEPT.AwaitingToGoodsLandding a = new IMPORT_DEPT.AwaitingToGoodsLandding();
            a.WindowState = FormWindowState.Maximized;
            a.Show();
            this.Close();
        }

        private void GOODSLANDED_Load(object sender, EventArgs e)
        {
            LBLJOBID1.Text = _JobID.ToString();
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            dt = bal.GetImportCleardetailsbyJobID("GetImportCleardetailsbyJobID", Convert.ToInt32(LBLJOBID1.Text.Trim()));
            LBLJOBID.Text = "";
            LBLJOBID.Text ="JOB ID # " + _JobID + "Row Material Details...";
            if(dt.Rows.Count > 0)
            {
                lblcontainerno.Text = dt.Rows[0]["containerno"].ToString().ToUpper();
                lblcontainertype.Text = dt.Rows[0]["containertype"].ToString().ToUpper();
                lbletadate.Text = dt.Rows[0]["ETA"].ToString().ToUpper();
                lbljobdate.Text = dt.Rows[0]["Entry Datetime"].ToString().ToUpper();
                DataTable dt1 = new DataTable();
                dt1 = bal.GetImportCleardetailsbyJobID("GetDetailsbyJOBID", Convert.ToInt32(LBLJOBID1.Text.Trim()));
                gvjobdetails.DataSource = dt1;
                Common.gridcolor2(gvjobdetails);
            }
            this.WindowState = FormWindowState.Maximized;
        }

        private void chkdo_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdo.Checked == true) { PNLDORXD.Enabled = true; }
            else if (chkdo.Checked == false) { PNLDORXD.Enabled = false; }
        }

        private void btnGoodsReceived_Click(object sender, EventArgs e)
        {
            BAL_ADD_IMPORTCLEAR bal = new BAL_ADD_IMPORTCLEAR();
            //UpdateImportJOBID_GoodsLanded
            bal.UpdateImportJOBID_GoodsLanded("UpdateImportJOBID_GoodsLanded", Convert.ToInt32(LBLJOBID1.Text.Trim()), ddltransportbywhom.Text.Trim().ToUpper(), dtpgoodspickupdate.Text.Trim().ToUpper(), Convert.ToDateTime(dtpgoodscleardate.Text.Trim()));
            if (chkdo.Checked == true)
            {
                bal.UpdateImportJOBID_GoodDOCollected("UpdateImportJOBID_GoodDOCollected", Convert.ToInt32(LBLJOBID1.Text.Trim()), Convert.ToDateTime(dtpdorxddate.Text),Convert.ToDateTime(dtpbillofentrypassdate.Text.Trim()));

            }
            if (chkOriginalDoc.Checked == true)
            {
                bal.UpdateImportJOBID_GoodOrignalDoc("UpdateImportJOBID_GoodOrignalDoc", Convert.ToInt32(LBLJOBID1.Text.Trim()), Convert.ToDateTime(dtpOriginalDateRxD.Text).ToString("dd/MMM/yyyy"));

            }
            AwaitingToGoodsLandding a = new IMPORT_DEPT.AwaitingToGoodsLandding();
            a.Show();
            this.Close();
            //UpdateImportJOBID_GoodDOCollected
        }

        private void gvjobdetails_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender,e);
        }
    }
}
