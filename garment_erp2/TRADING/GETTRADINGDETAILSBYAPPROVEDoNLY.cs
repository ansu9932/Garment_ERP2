using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.TRADING
{
    public partial class GETTRADINGDETAILSBYAPPROVEDoNLY : Form
    {
        public GETTRADINGDETAILSBYAPPROVEDoNLY()
        {
            InitializeComponent();
        }

        private void GETTRADINGDETAILSBYAPPROVEDoNLY_Load(object sender, EventArgs e)
        {
            GVITEMLIST.Columns.Clear();
            BO_ADD_TRADING objtrad = new BO_ADD_TRADING();
            BAL_ADD_TRADING baltrad = new BAL_ADD_TRADING();
            DataTable dt = new DataTable();

            dt = baltrad.BIND_BRANDNAME("GETTRADINGDETAILSBYAPPROVEDoNLY");
            GVITEMLIST.DataSource = dt;

            DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

            GVITEMLIST.Columns.Add(btn1);
            btn1.HeaderText = "VIEW";
            btn1.Text = "VIEW";
            btn1.Name = "btnshowdetails";
            btn1.UseColumnTextForButtonValue = true;
            Common.gridcolor2(GVITEMLIST);
        }

        private void GVITEMLIST_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
        public void GETTRADINGDETAILSBYAPPROVEDoNLY_mASTER()
        {
            BAL_ADD_TRADING baltrad = new BAL_ADD_TRADING();
            DataTable dt = new DataTable();

            dt = baltrad.BIND_BRANDNAME("GETTRADINGDETAILSBYAPPROVEDoNLY_mASTER");
            GVMASTER.DataSource = dt;
            Common.gridcolor2(GVMASTER);
            
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            //SP :InsertMastertradinglist
            BAL_ADD_TRADING baltrad = new BAL_ADD_TRADING();
            string _type = string.Empty;

            try
            {
                if (radioButton1.Checked == true) { _type = radioButton1.Text.Trim().ToUpper(); }
                if (radioButton2.Checked == true) { _type = radioButton2.Text.Trim().ToUpper(); }

                baltrad.InsertMastertradinglist("InsertMastertradinglist", Convert.ToInt32(lbltrandingitem.Text.Trim())
                    , _type, Convert.ToInt32(_txtdonumber.Text.Trim()), Common.UserID, DateTime.Now);
                MessageBox.Show("DATA ENTERED SUCCESSFULLY");
                _txtdonumber.Text = "";
                GETTRADINGDETAILSBYAPPROVEDoNLY_mASTER();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnClosed_Click(object sender, EventArgs e)
        {
            BO_ADD_TRADING objtrad = new BO_ADD_TRADING();
            BAL_ADD_TRADING baltrad = new BAL_ADD_TRADING();
            DataTable dt = new DataTable();
            Int32 _Masterid = 0;
            dt = baltrad.BIND_BRANDNAME("GETMasterID");
            if(dt.Rows.Count > 0)
            {
                _Masterid = Convert.ToInt32(dt.Rows[0][0].ToString());
            }
            else
            {
                _Masterid = 1;

            }
            LBLMASTERID.Text = _Masterid.ToString();
            baltrad.UpdateMasterID("UpdateMasterID", _Masterid);
            MessageBox.Show(_Masterid + " MASTER ID GENERATED !");
            GETTRADINGDETAILSBYAPPROVEDoNLY_mASTER();

        }

        private void GVMASTER_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVITEMLIST_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == GVITEMLIST.Columns["btnshowdetails"].Index && e.RowIndex >= 0)
            {
                Int32 _id = 0;
                _id = Convert.ToInt32(GVITEMLIST["tradingitemlist", e.RowIndex].Value.ToString());

                lbltrandingitem.Text = _id.ToString();

                panel1.Visible = true;
                GETTRADINGDETAILSBYAPPROVEDoNLY_mASTER();


            }
        }

        private void btnClosedPanel_Click(object sender, EventArgs e)
        {
            panel1.Visible = false;
        }

        private void _txttradingno_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode== Keys.Enter)
            {

            } 
        }
    }
}
