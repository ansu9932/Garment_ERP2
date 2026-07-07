using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.EMT_DEPT
{
    public partial class ChildInvoicePackingList : Form
    {
        public ChildInvoicePackingList()
        {
            InitializeComponent();
        }

        private void ChildInvoicePackingList_Load(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            GVDC.DataSource = dt;
            GVDC.Columns.Clear();
            dt = balmaster.EMTBookinglIST("Readytomakedonumber_AwaitingChildInvoiceNo");
            if (dt.Rows.Count > 0)
            {
                GVDC.DataSource = dt;
                Common.gridcolor2(GVDC);

            }
            this.Text = "Readytomakedonumber_AwaitingChildInvoiceNo";
        }

        private void GVDC_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.ColumnIndex == GVDC.Columns["btnrdygoods"].Index && e.RowIndex >= 0)
            //{
            //    EMT_DEPT.rdytopackchildinvoice LIST = new EMT_DEPT.rdytopackchildinvoice();
            //    LIST._mdanumber = GVDC["mdanumber", e.RowIndex].Value.ToString().Trim();
            //    LIST.Show();
            //    this.Close();

            //}
        }

        private void btninvoicedonumber_Click(object sender, EventArgs e)
        {

            BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            objacc.Towhom = txtdrivername.Text.Trim().ToUpper();
            if (rbtroad.Checked == true)
            {
                objacc.Waytype = "ROAD";
            }
            if (rbtcontainer.Checked == true)
            {
                objacc.Waytype = "CONTAINER";
            }
            objacc.Remark = txtremark1.Text.Trim().ToUpper();
            objacc.BRANDNAME = "FARAH";
            objacc.Fcyid = Convert.ToInt32(Common.fcyid);
            objacc.Regid = Common.UserID;
            objacc.Datetime = DateTime.Now; 
            DataTable dt = new DataTable();
            try
            {
                dt = balacc.insertChildinvoicedonumber("insertChildinvoicedonumber", objacc);
                foreach (DataGridViewRow dr in GVDC.Rows)
                {
                    balacc.updateChildinvoicenodono("updateChildinvoicenodono", Convert.ToString(dr.Cells["mdanumber"].Value.ToString()), Convert.ToInt32(dt.Rows[0][0].ToString()));

                }
                txtremark1.Text = "";
                txtdrivername.Text = "";
                
                if (DialogResult.Yes == MessageBox.Show("You want to Print DO NUMBER ?", "DO PRINT ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    this.Text = this.Text + "     [Searching Please Wait...]    ";
                    this.Enabled = false;
                    System.Data.DataTable dtreport = new System.Data.DataTable();
                    BAL_MASTERCHART BALM = new BAL_MASTERCHART();
                    dtreport = BALM.tmsinvoicelistbyinvoiceno("tmsinvoicelistbyinvoiceno", Convert.ToInt32(dt.Rows[0][0].ToString()));
                    if (dtreport.Rows.Count > 0)
                    {
                        this.Text = "PLEASE WHILE ......";
                        this.Enabled = true;
                        rptViewer r = new rptViewer();
                        r.View_Report_PONO("emtinvoice - Copy", "", dtreport, "p");

                        r.Show();
                    }
                }

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }
    }
}
