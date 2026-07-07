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
    public partial class EMTISSUEDDETAILS : Form
    {
        public string _pono = string.Empty;
        public string _stylename = string.Empty;
        public EMTISSUEDDETAILS()
        {
            InitializeComponent();
        }

        private void EMTISSUEDDETAILS_Load(object sender, EventArgs e)
        {
            TXTBUYERSTYLENAME.Text = _stylename.Trim();
            EMTSTOCKLIST_issued();
            this.WindowState = FormWindowState.Maximized;


        }
        public void EMTSTOCKLIST_issued()
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            gvemtissuedlist.DataSource = dt;
            gvemtissuedlist.Columns.Clear();

            dt = balmaster.EMTSTOCKCHARTDETAILSsizewise_issuedqty("EMTSTOCKCHARTDETAILSsizewise_issuedqty", TXTBUYERSTYLENAME.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                gvemtissuedlist.DataSource = dt;
                //TXTPONO.Text = dt.Rows[0]["PONO"].ToString();
                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
                gvemtissuedlist.Columns.Add(btn1);
                btn1.HeaderText = "View";
                btn1.Text = "View";
                btn1.Name = "btnview";
                btn1.Width = 80;
                btn1.UseColumnTextForButtonValue = true;


                DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();
                gvemtissuedlist.Columns.Add(btn11);
                btn11.HeaderText = "Print";
                btn11.Text = "Print";
                btn11.Name = "btnprint";
                btn11.Width = 80;
                btn11.UseColumnTextForButtonValue = true;

                Common.gridcolor2(gvemtissuedlist);
                //gvemtissuedlist.Columns["EMTID"].Visible = false;
            }
        }

        private void gvemtissuedlist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            gvsizechartlist.DataSource = dt;

            if (e.ColumnIndex == gvemtissuedlist.Columns["btnview"].Index && e.RowIndex >= 0)
            {
                Int32 _EMTID = 0;
                //_EMTID = Convert.ToInt32(gvemtissuedlist["EMTID", e.RowIndex].Value.ToString());
                string _mdanumber = string.Empty;
                _mdanumber = (gvemtissuedlist["mdanumber", e.RowIndex].Value.ToString());

                dt = balmaster.EMTSTOCKCHARTDETAILSsizewise_issuedqtylistprint11("EMTSTOCKCHARTDETAILSsizewise_issuedqtylistprint1", _mdanumber);
                if (dt.Rows.Count > 0)
                {
                    gvsizechartlist.DataSource = dt;
                    Common.gridcolor2(gvsizechartlist);
                    gvsizechartlist.Columns[0].Width = 80;
                    gvsizechartlist.Columns[1].Width = 80;

                }

            }
            else if (e.ColumnIndex == gvemtissuedlist.Columns["btnprint"].Index && e.RowIndex >= 0)
            {
                BAL_booking bal1 = new BAL_booking();   
                System.Data.DataTable dtreport = new System.Data.DataTable();


                dtreport = balmaster.emtdispatchtodcprint("emtdispatchtodcprint", (gvemtissuedlist["mdanumber", e.RowIndex].Value.ToString()));
                if (dtreport.Rows.Count > 0)
                {
                    this.Enabled = false;
                    rptViewer rpt = new rptViewer();
                    rpt.View_Report_PONO("emtissuedprintoption", "", dtreport, "L");
                    rpt.Show();
                    this.Enabled = true;
                }

            }
        }

        private void gvemtissuedlist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvemtissuedlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvsizechartlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EMT_DEPT.emtstocklist e1 = new emtstocklist();
            this.Close();
            e1.Show();
        }
    }
}
