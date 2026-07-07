using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code.BO;
using garment_erp2.App_Code.BAL;


namespace garment_erp2.IMPORT_DEPT
{
    public partial class AwaitingToGoodsLandding : Form
    {
        public AwaitingToGoodsLandding()
        {
            InitializeComponent();
        }

        private void AwaitingToGoodsLandding_Load(object sender, EventArgs e)
        {
            ListOfAwaitingToGoodsRxd();
            this.WindowState = FormWindowState.Maximized;
        }

        private void ListOfAwaitingToGoodsRxd()
        {
            gvfabricorder.Columns.Clear();
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            dt = bal.GetGoodsImportPlanning("ListOfAwaitingToGoodsRxd");
            if (dt.Rows.Count > 0)
            {
                gvfabricorder.DataSource = dt;
                Common.gridcolor2(gvfabricorder);
                gvfabricorder.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvfabricorder.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();


                gvfabricorder.Columns.Add(btn1);
                btn1.HeaderText = "VIEW";
                btn1.Text = "Click Me";
                btn1.Name = "BTNVIEW";
                btn1.UseColumnTextForButtonValue = true;


                DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();


                gvfabricorder.Columns.Add(btn11);
                btn11.HeaderText = "EDIT";
                btn11.Text = "Click Me";
                btn11.Name = "btnEdit";
                btn11.UseColumnTextForButtonValue = true;

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            garment_erp2.IMPORT_DEPT.IMPORT_DASHBOARD G = new IMPORT_DASHBOARD();
            G.Show(); this.Close();
        }

        private void gvfabricorder_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvfabricorder.Columns["BTNVIEW"].Index && e.RowIndex >= 0)
            {
                Int32 _JOBID = 0;
                _JOBID = Convert.ToInt32(gvfabricorder["JOBID", e.RowIndex].Value.ToString());
                if (_JOBID > 0)
                {
                    BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
                    DataTable dt = new DataTable();
                    dt = bal.GetImportCleardetailsbyJobID("CheckGoodsClearORnotbyJOBID", Convert.ToInt32(_JOBID));
                    if (dt.Rows.Count > 0)
                    {
                        string _Msg = string.Empty;
                        _Msg = "Job ID # " + _JOBID + " Goods Already  Clear From PORT BY " + dt.Rows[0]["TransportReceivedbywhome"].ToString() + " ON " + dt.Rows[0]["GoodsClearDate"].ToString() + "DATE...";
                        MessageBox.Show(_Msg);
                    }
                    else
                    {
                        GOODSLANDED G = new IMPORT_DEPT.GOODSLANDED();
                        G._JobID = _JOBID;
                        G.Show(); this.Close();
                    }
                }


            }

            else if (e.ColumnIndex == gvfabricorder.Columns["btnEdit"].Index && e.RowIndex >= 0)
            {
                Int32 _JOBID = 0;
                _JOBID = Convert.ToInt32(gvfabricorder["JOBID", e.RowIndex].Value.ToString());
                if (_JOBID > 0)
                {
                    pnlEdit.Visible = true;
                    lblJobID.Text = _JOBID.ToString();
                    DataTable dt = new DataTable();
                    BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();

                    dt = bal.GetImportCleardetailsbyJobID("getupdatedetailsbyjobid", Convert.ToInt32(lblJobID.Text));
                    if (dt.Rows.Count > 0)
                    {
                        _txtBLNo.Text = dt.Rows[0]["BLNO"].ToString();
                        dtpETAdate.Text = dt.Rows[0]["ETA"].ToString();
                        dtpETDDate.Text = dt.Rows[0]["ETD"].ToString();
                        ddlshipmode.Text = dt.Rows[0]["shipmode"].ToString();
                        _TXTEDITCHARGES.Text = dt.Rows[0]["charges"].ToString();

                    }
                }


            }
        }

        private void gvfabricorder_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvfabricorder_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            //UpdateDetailsbyJobID
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            try
            {
                bal.UpdateDetailsbyJobID("UpdateDetailsbyJobID", _txtBLNo.Text.Trim().ToUpper(), Convert.ToDateTime(dtpETAdate.Text), Convert.ToDateTime(dtpETDDate.Text), Convert.ToInt32(lblJobID.Text),ddlshipmode.Text.Trim(),Convert.ToDecimal(_TXTEDITCHARGES.Text.Trim()));
                pnlEdit.Visible = false;
                ListOfAwaitingToGoodsRxd();

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);

            }

        }
    }
}
