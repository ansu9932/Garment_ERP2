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
    public partial class GenerateMasterbydono : Form
    {
        public GenerateMasterbydono()
        {
            InitializeComponent();
        }

        private void GVITEMLIST_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (GVITEMLIST.IsCurrentCellDirty)
            {
                GVITEMLIST.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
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


            foreach (DataGridViewRow dr1 in GVITEMLIST.Rows)
            {
                if ((Convert.ToBoolean(dr1.Cells[0].Value)) == true)
                {
                    Int32 _id = 0;

                    _id = Convert.ToInt32(dr1.Cells["tradingitemlist"].Value);
                    lbltrandingitem.Text = _id.ToString();

                    BAL_ADD_TRADING baltrad = new BAL_ADD_TRADING();
                    string _type = string.Empty;

                    try
                    {
                        if (radioButton1.Checked == true) { _type = radioButton1.Text.Trim().ToUpper(); }
                        if (radioButton2.Checked == true) { _type = radioButton2.Text.Trim().ToUpper(); }

                        baltrad.InsertMastertradinglist("InsertMastertradinglist", Convert.ToInt32(lbltrandingitem.Text.Trim())
                            , _type, Convert.ToInt32(_txtdonumber.Text.Trim()), Common.UserID, DateTime.Now);
                      
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
            MessageBox.Show("DATA ENTERED SUCCESSFULLY");
            _txtdonumber.Text = "";
            GETTRADINGDETAILSBYAPPROVEDoNLY_mASTER();

        }

        private void btnClosed_Click(object sender, EventArgs e)
        {
            BO_ADD_TRADING objtrad = new BO_ADD_TRADING();
            BAL_ADD_TRADING baltrad = new BAL_ADD_TRADING();
            DataTable dt = new DataTable();
            Int32 _Masterid = 0;
            dt = baltrad.BIND_BRANDNAME("GETMasterID");
            if (dt.Rows.Count > 0)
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

        private void _txtdonumber_KeyDown(object sender, KeyEventArgs e)
        {
        }

        private void GenerateMasterbydono_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            _txtdonumber.Focus();
        }

        private void GVITEMLIST_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void _txttradingno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_ADD_TRADING baltrad = new BAL_ADD_TRADING();
                DataTable dt = new DataTable();

                dt = baltrad.GETTRADINGDETAILSBYUNAPPROVEDBYID("GETTRADINGDETAILSBYAPPROVEDoNLYbytrandingid", Convert.ToInt32(_txttradingno.Text.Trim()));
                GVITEMLIST.DataSource = dt;
                Common.gridcolor2(GVITEMLIST);

            }

        }

        private void GVITEMLIST_CurrentCellDirtyStateChanged_1(object sender, EventArgs e)
        {
            if (GVITEMLIST.IsCurrentCellDirty)
            {
                GVITEMLIST.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }

        }
    }

}
