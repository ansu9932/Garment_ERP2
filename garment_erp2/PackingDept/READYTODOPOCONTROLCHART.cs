using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PackingDept
{
    public partial class READYTODOPOCONTROLCHART : Form
    {
        

        public Int32 _POID = 0;
        public Int32 _Mid = 0;
        public string _BuyerStyelno = string.Empty;
        public string _BuyerOrdno = string.Empty;
        public string _PONO = string.Empty;
        public string _Color = string.Empty;

        public READYTODOPOCONTROLCHART()
        {
            InitializeComponent();
        }

        private void READYTODOPOCONTROLCHART_Load(object sender, EventArgs e)
        {
            txtpo_marker.Text = _PONO.Trim();
            lblpoid.Text = _POID.ToString();
            TXTBUYERORDERNO.Text = _BuyerOrdno.ToString();
            TXTBUYERSTYLENO.Text = _BuyerStyelno.ToString();
            TXTCOLOR.Text = _Color.ToString();
            lblmarkerid.Text = _Mid.ToString();
            bind_balancepcslist();
            BIND_POCONTROCHARTCATEGORYNAMELIST();
            
        }
        private void bind_balancepcslist()
        {
            //getpocontrolchartlist_update
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvbalancepcslist.Columns.Clear();
            gvbalancepcslist.DataSource = dt;


            //dtinseamwiseqty = bal.polistbrifdetails_COLORWISE("polistbrifdetails_COLORWISE", txtpo_marker.Text.Trim(), LBLCOLOR.Text.Trim());

            dt = bal.polistbrifdetails_COLORWISE("getpocontrolchartlist_update", txtpo_marker.Text.Trim(), TXTCOLOR.Text.Trim());

            gvbalancepcslist.DataSource = dt;
            Common.gridcolor2(gvbalancepcslist);

            DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
            gvbalancepcslist.Columns.Add(btn1);
            btn1.HeaderText = "SELECT";
            btn1.Text = "Click Me..";
            btn1.Name = "BTNBALQTY";
            btn1.UseColumnTextForButtonValue = true;


        }

        private void getpocontrolchart()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvpocontrolchartlist.Columns.Clear();

            gvpocontrolchartlist.DataSource = dt;
            dt = bal.DISPLYPOCONTROLCHART("DISPLYPOCONTROLCHART", Convert.ToInt32(lblmarkerid.Text), txtpo_marker.Text.Trim(), TXTCOLOR.Text.Trim().ToUpper());
            if (dt.Rows.Count > 0)
            {
                gvpocontrolchartlist.DataSource = dt;
                gvpocontrolchartlist.Columns[0].Visible = false;
                gvpocontrolchartlist.Columns[1].Visible = false;
                gvpocontrolchartlist.Columns[2].Visible = false;
                gvpocontrolchartlist.Columns["SIZE"].Width = 50;
                gvpocontrolchartlist.Columns["qty"].Width = 50;
                gvpocontrolchartlist.Columns["TYPE"].Width = 85;
                Common.gridcolor2(gvpocontrolchartlist);


                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
                gvpocontrolchartlist.Columns.Add(btn1);
                btn1.HeaderText = "DELETE";
                btn1.Text = "btndelete";
                btn1.Name = "Delete";
                btn1.UseColumnTextForButtonValue = true;

            }



        }

        private void gvbalancepcslist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvbalancepcslist.Columns["BTNBALQTY"].Index && e.RowIndex >= 0)
            {
                Int32 _partycuttingid = 0;
                _partycuttingid = Convert.ToInt32(gvbalancepcslist["partycuttingid", e.RowIndex].Value.ToString());

                //Int32 _pkitemid = 0;
                //_pkitemid = Convert.ToInt32(gvbalancepcslist["pkitemid", e.RowIndex].Value.ToString());
                pnlview.Visible = true;
                Int32 _BALQTY = 0;
                _BALQTY = Convert.ToInt32(gvbalancepcslist["BALQTY", e.RowIndex].Value.ToString());
                LBLBALPOCONTROLQTY.Text = _BALQTY.ToString();
                LBLPOCONTROLID.Text = _partycuttingid.ToString();
               // getpocontrolchart();
            }
        }
        private void BIND_POCONTROCHARTCATEGORYNAMELIST()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            gvpocontrolchartlist.DataSource = dt;
            dt = bal.GetCategorylistbypocontrolchartlist("GetCategorylistbypocontrolchartlist");
            if (dt.Rows.Count > 0)
            {
                gvpocontrolchartlist.DataSource = dt;
                Common.gridcolor2(gvpocontrolchartlist);
            }
        }
        private void btnbalancepcs_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _val = 0;
            for (int i1 = 0; i1 < gvpocontrolchartlist.SelectedRows.Count; i1++)
            {
                _val = _val + Convert.ToInt32(gvpocontrolchartlist.SelectedRows[i1].Cells[2].Value.ToString());
            }

            if (_val <= Convert.ToInt32(LBLBALPOCONTROLQTY.Text))
            {
                for (int i = 0; i < gvpocontrolchartlist.SelectedRows.Count; i++)
                {
                    App_Code.productionbalancepcschartlist bal1 = new garment_erp2.App_Code.productionbalancepcschartlist()
                    {
                        datetime = DateTime.Now,
                        isactive = true,
                        partycuttingid = Convert.ToInt32(LBLPOCONTROLID.Text),
                        regid = Common.UserID,
                        pocontrolchartid = Convert.ToInt32(gvpocontrolchartlist.SelectedRows[i].Cells[0].Value.ToString()),
                        balqty = Convert.ToInt32(gvpocontrolchartlist.SelectedRows[i].Cells["Qty"].Value.ToString()),
                        poid = Convert.ToInt32(lblpoid.Text),

                    };
                    context.productionbalancepcschartlists.InsertOnSubmit(bal1);
                    context.SubmitChanges();
                }
                bal.updatepocontrolchart("updatepocontrolchart", Convert.ToInt32(LBLPKITEMID_UPDATEBALQTY.Text.Trim()));
                bal.updatepocontrolchart("updatepocontrolchartBYCLOSED", Convert.ToInt32(LBLPOCONTROLID.Text.Trim()));

                BIND_POCONTROCHARTCATEGORYNAMELIST();
                bind_balancepcslist();
                LBLPOCONTROLID.Text = "0";
                LBLBALPOCONTROLQTY.Text = "0";
            }
            else { MessageBox.Show("NOT ALLOWED ! PLEASE CHECK BALANCE QTY", "PO CONTROL CHART", MessageBoxButtons.OK, MessageBoxIcon.Warning); }

            //LBLPKITEMID_UPDATEBALQTY

        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlview.Visible = false;
        }
    }
}
