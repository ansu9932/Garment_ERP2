using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.NewBuilding
{
    public partial class NewBuildingList : Form
    {
        public NewBuildingList()
        {
            InitializeComponent();
        }

        private void gvbalancepcslist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void NewBuildingList_Load(object sender, EventArgs e)
        {
            gvbalancepcslist.Columns.Clear();
            this.WindowState = FormWindowState.Maximized;
            BAL_Add_machinery bal = new BAL_Add_machinery();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            dt = bal.GetNewBuldingProcedureList("GetNewBuldingProcedureList");
            dt1 = bal.GetNewBuldingProcedureList("GetNewBuldingProcedureList_sUMMARY");
            if (dt.Rows.Count > 0)
            {
                gvbalancepcslist.DataSource = dt;
                Common.gridcolor2(gvbalancepcslist);
                gvbalancepcslist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
                gvbalancepcslist.Columns.Add(btn1);
                btn1.HeaderText = "SELECT";
                btn1.Text = "Click Me..";
                btn1.Name = "PaymentRequest";
                btn1.UseColumnTextForButtonValue = true;

                GVSUMMARY.DataSource = dt1;
                Common.gridcolor2(GVSUMMARY);
                GVSUMMARY.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;


            }
        }

        private void gvbalancepcslist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvbalancepcslist.Columns["PaymentRequest"].Index && e.RowIndex >= 0)
            {
                Int32 _id1 = 0;
                string _paymentstatus = string.Empty;
                _id1 = Convert.ToInt32(gvbalancepcslist["id", e.RowIndex].Value.ToString());
                _paymentstatus = Convert.ToString(gvbalancepcslist["PAYMENTSTATUS", e.RowIndex].Value.ToString());

                NewBuilding.NewBuildingPaymentRequest a = new NewBuildingPaymentRequest();
                a._id = _id1;
                a.Show();
                this.Close();

            }

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DataTable dtprint = new DataTable();
            BAL_Add_machinery bal = new BAL_Add_machinery();
            dtprint = bal.GetNewBuldingProcedureList("flowdebiteandcreaditnewbuilding");

            rptViewer rpt = new rptViewer();
            rpt.View_Report_Paymentmode("flowdebiteandcreaditnewbuilding", "", dtprint, "L");
            rpt.Show();
        }
    }
}
