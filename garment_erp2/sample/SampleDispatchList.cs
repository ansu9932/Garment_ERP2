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
    public partial class SampleDispatchList : Form
    {
        public SampleDispatchList()
        {
            InitializeComponent();
        }

        private void SampleDispatchList_Load(object sender, EventArgs e)
        {
            SampleDispatchDetailsList();
            this.WindowState = FormWindowState.Maximized;
        }
        public void SampleDispatchDetailsList()
        {
            gvhandoverlistsample.Rows.Clear();
            gvhandoverlistsample.Columns.Clear();
            gvhandoverlistsample.DataSource = null;
            DataTable dt = new DataTable();
            dt = null; gvhandoverlistsample.DataSource = dt;
            BAL_booking bal = new BAL_booking();
            dt = bal.SampleDispatchDetailsList("SampleDispatchDetailsList",Common.UserID);
            if (dt.Rows.Count > 0)
            {
                gvhandoverlistsample.DataSource = dt;
                Common.gridcolor2(gvhandoverlistsample);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvhandoverlistsample.Columns.Add(btn);
                btn.HeaderText = "Print";
                btn.Text = "Print";
                btn.Name = "Print";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;
            }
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

                this.Text = "Dispatched SAMPLE LIST.....";
                this.Enabled = true;
                rptViewer r = new rptViewer();
                r.View_Report_samplereport1("SAMPLEDISPATCHNOTE", "", dtreport, "L");
                r.Show();
                this.Cursor = Cursors.Default;

            }
        }
        private void gvhandoverlistsample_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvhandoverlistsample.Columns["Print"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;

                Int32 _Id = 0;
                _Id = Convert.ToInt32(gvhandoverlistsample["smpldispatchid", e.RowIndex].Value.ToString());
                SampleDispatchPrint(_Id);
            }
        }

        private void gvhandoverlistsample_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
