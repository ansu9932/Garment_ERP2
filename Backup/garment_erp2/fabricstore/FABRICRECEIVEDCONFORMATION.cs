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
    public partial class FABRICRECEIVEDCONFORMATION : Form
    {
        Int32 _LPONO = 0;
        public FABRICRECEIVEDCONFORMATION()
        {
            InitializeComponent();
        }

        private void TXTPONO_RXC_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_sentrolllist();
            }
        }

        private void bind_sentrolllist()
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.getallrollpowise("getallrollpowise", TXTPONO_RXC.Text.Trim());
            gvrollsentlist.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                gvrollsentlist.DataSource = dt;
                Common.gridcolor2(gvrollsentlist);
            }
            DataTable DT1 = new DataTable();
            DT1 = null;
            DT1 = bal.getallrollpowise("GETHISTRYBYPONO", TXTPONO_RXC.Text.Trim());
            GVSUMMARY.DataSource = DT1;
            if (DT1.Rows.Count > 0)
            {
                GVSUMMARY.DataSource = DT1;
                Common.gridcolor2(GVSUMMARY);
            }

            //GETHISTRYBYPONO
        }

        private void gvrollsentlist_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvrollsentlist.IsCurrentCellDirty)
            {
                gvrollsentlist.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void btnmasterSearch_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvrollsentlist.Rows)
            {

                dr.Cells[0].Value = true;

            }

        }

        private void btnreceived_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvrollsentlist.Rows)
            {
                if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    _LPONO = Convert.ToInt32(dr.Cells["LPONO"].Value.ToString());
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    bal.getallrollpowise("updatereceivedstatus", dr.Cells["codex"].Value.ToString());
                }
            }
            INSERT_INWORDENTRY();
            bind_sentrolllist();
            MessageBox.Show("FABRIC RECEIVED SUCCESSFULLY");

        }

        private void INSERT_INWORDENTRY()
        {
            App_Code.erpdbDataContext CONTEXT = new garment_erp2.App_Code.erpdbDataContext();
                    
            foreach (DataGridViewRow dr in GVSUMMARY.Rows)
            {
                if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                {


                    App_Code.temp_fabricetfhistryreport fm = new garment_erp2.App_Code.temp_fabricetfhistryreport()
                    {

                        inhousedate = DateTime.Now.ToString("dd/MMM/yyyy"),
                        color = dr.Cells["color"].Value.ToString(),
                        etfno = dr.Cells["etfno"].Value.ToString(),
                        factoryname = Common.Factoryname,
                        issuedqty = "",
                        lpono = (dr.Cells["LPONO"].Value.ToString()),
                        pono = TXTPONO_RXC.Text,
                        regid = Common.UserID,
                        inhouseqty = (dr.Cells["ISSUEDQTY"].Value.ToString()),

                    };
                    CONTEXT.temp_fabricetfhistryreports.InsertOnSubmit(fm);
                    CONTEXT.SubmitChanges();
                }
            }
        }

        private void GVSUMMARY_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (GVSUMMARY.IsCurrentCellDirty)
            {
                GVSUMMARY.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvrollsentlist.Rows)
            {

                dr.Cells[0].Value = false;

            }

        }

        private void FABRICRECEIVEDCONFORMATION_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }
    }
}
