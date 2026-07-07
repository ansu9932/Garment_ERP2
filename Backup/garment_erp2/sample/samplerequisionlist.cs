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
    public partial class samplerequisionlist : Form
    {
        public samplerequisionlist()
        {
            InitializeComponent();
        }

        private void samplerequisionlist_Load(object sender, EventArgs e)
        {
            BIND_DATA();
        }

        private void BIND_DATA()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            gvsmplerequision.DataSource = null;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            if (Common.department == "merchandiser manager")
            {
                dt = bal.SUMMARYREPORT_commonstock1("allrequisionsheetlist1");
                if (dt.Rows.Count > 0)
                {
                    gvsmplerequision.DataSource = dt;
                    Common.gridcolor(gvsmplerequision);

                }
            }
            else
            {
                dt = bal.SUMMARYREPORT_commonstock("allrequisionsheetlist", Convert.ToInt32(Common.UserID));
                if (dt.Rows.Count > 0)
                {
                    gvsmplerequision.DataSource = dt;
                    Common.gridcolor(gvsmplerequision);

                }
            }
        }

        private void txtetfno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                gvsmplerequision.DataSource = null;
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.SUMMARYREPORT_commonstock("allrequisionsheetlist", Convert.ToInt32(Common.UserID));
                if (dt.Rows.Count > 0)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "ETFNO= '" + txtetfno.Text.Trim() + "'";
                    dt = dv11.ToTable();

                    gvsmplerequision.DataSource = dt;
                    Common.gridcolor(gvsmplerequision);
                }
            }
        }

        private void TXTETNO_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                gvsmplerequision.DataSource = null;
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.SUMMARYREPORT_commonstock("allrequisionsheetlist", Convert.ToInt32(Common.UserID));
                if (dt.Rows.Count > 0)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "ETNO= '" + TXTETNO.Text.Trim() + "'";
                    dt = dv11.ToTable();

                    gvsmplerequision.DataSource = dt;
                    Common.gridcolor(gvsmplerequision);
                }
            }
        }

        private void txtsmpleid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                gvsmplerequision.DataSource = null;
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.SUMMARYREPORT_commonstock("allrequisionsheetlist", Convert.ToInt32(Common.UserID));
                if (dt.Rows.Count > 0)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "SAMPLEID= '" + txtsmpleid.Text.Trim() + "'";
                    dt = dv11.ToTable();

                    gvsmplerequision.DataSource = dt;
                    Common.gridcolor(gvsmplerequision);
                }
            }
        }

        private void samplerequisionsheetprint(Int32 _id)
        {
            this.Text = this.Text + "     [Searching Please Wait...]";
            this.Enabled = false;
            this.Cursor = Cursors.WaitCursor;

            System.Data.DataTable dtreport = new System.Data.DataTable();

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();

            dtreport = bal.IU_fabricdetails3("getrequestionsheetforsampleid", _id);

            if (dtreport.Rows.Count > 0)
            {

                this.Text = "SAMPLE REQUISION SHEET.....";
                this.Enabled = true;
                rptViewer r = new rptViewer();
                r.View_Report("samplerequestion", "", dtreport, "P");
                r.Show();
                this.Cursor = Cursors.Arrow;

            }
        }
        private void btnclear_Click(object sender, EventArgs e)
        {
            //sample requision sheet print 
            //samplerequestion.rpt

            Int32 _requisitionid = 0;
            int i = 0;
            foreach (DataGridViewRow dr in gvsmplerequision.Rows)
            {
                if (dr.Cells[0].Value != null)
                {
                    i = i + 1;
                    _requisitionid = Convert.ToInt32(dr.Cells["requisitionid"].Value.ToString());
                }

            }
            if (i > 1)
            {
                if (DialogResult.OK == MessageBox.Show("Select only one REQUISION ,to Print", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1))
                    foreach (DataGridViewRow dr in gvsmplerequision.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            dr.Cells[0].Value = null;
                        }
                    }

            }
            else
            {

                samplerequisionsheetprint(_requisitionid);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BIND_DATA();
        }
    }
}
