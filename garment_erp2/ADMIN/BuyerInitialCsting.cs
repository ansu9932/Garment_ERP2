using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.ADMIN
{
    public partial class BuyerInitialCsting : Form
    {
        public Int32 _InitailCSTID = 0;
        public string _ETFNO = string.Empty;
        public string _Productname = string.Empty;
        public string _Description = string.Empty;
        public BuyerInitialCsting()
        {
            InitializeComponent();
        }

        private void gvorderchart_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox30_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void label24_Click(object sender, EventArgs e)
        {

        }

        private void textBox24_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void label25_Click(object sender, EventArgs e)
        {

        }

        private void textBox25_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void label26_Click(object sender, EventArgs e)
        {

        }

        private void textBox26_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void label27_Click(object sender, EventArgs e)
        {

        }

        private void textBox27_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void label28_Click(object sender, EventArgs e)
        {

        }

        private void textBox28_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void label29_Click(object sender, EventArgs e)
        {

        }

        private void textBox29_TextChanged(object sender, EventArgs e)
        {

        }

        private void label30_Click(object sender, EventArgs e)
        {

        }

        private void textBox23_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void label31_Click(object sender, EventArgs e)
        {

        }

        private void BuyerInitialCsting_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            if (_InitailCSTID > 0)
            {

                _txtGSM.Text = "0";
                _txtWidth.Text = "0";
                _txtFabPerKG.Text = "0";
                _txtFabPerMTR.Text = "0";
                _txtFrt_Clear.Text = "0";
                _txtFab_CST.Text = "0";
                _txtUsage.Text = "0";
                _txtGmtFab.Text = "0";
                _txtCMVale.Text = "0";
                _txtSamplingChg.Text = "0";
                _txtTesting.Text = "0";
                _txtTtlTrimsValue.Text = "0";
                _txtAddingVale.Text = "0";
                _txtHandlingChg.Text = "0";
                _TXTFOB_CST.Text = "0";
                _TXTQUOTE.Text = "0";
                _TXTMOQ_COLOR.Text = "0";
                _TXTMOQ_ORDQTY.Text = "0";
                _TXTDDP_FRIEGHT.Text = "0";
                _TXTCNF_VALUE.Text = "0";
                _TXTDUTY_VALUE.Text = "0";
                _TXTFINAL_QUOTE.Text = "0";
                _TXTEXCHNG_VALUE.Text = "0";
                _TXTEMT_VALUE.Text = "0";
                _TXTNCR_VALUE.Text = "0";
                _TTL_VALUE.Text = "0";
                _DISCOUNTVALUE.Text = "0";
                _TXTDDPVALUE.Text = "0";
                _TXTFINALCFM_VALUE.Text = "0";

                _TXTPRODUCTNAME.Text = "";
                _TXTDESCRIPTION.Text = "";
                _txtTtlTrimsValue.Text = lbltotaltrimscst.Text.Trim();

                lblinitialid.Text = _InitailCSTID.ToString();

                _txtetfno.Text = _ETFNO;
                BAL_booking bal = new global::BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.GetTrimsCstListbyid("getbuerInitialCst", Convert.ToInt32(lblinitialid.Text.Trim()));
                gvorderchart.DataSource = dt;
                Common.gridcolor2(gvorderchart);
                gvorderchart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvorderchart.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                _TXTPRODUCTNAME.Text = _Productname.ToUpper();
                _TXTDESCRIPTION.Text = _Description.ToUpper();


                
            }
        }
        public void Calculatation_Initialcst()
        {
            if (_txtGSM.Text == "") { _txtGSM.Text = "0"; }
            if (_txtWidth.Text == "") { _txtWidth.Text = "0"; }
            if (_txtFabPerKG.Text == "") { _txtFabPerKG.Text = "0"; }
            if (_txtFabPerMTR.Text == "") { _txtFabPerMTR.Text = "0"; }

            if (_txtFrt_Clear.Text == "") { _txtFrt_Clear.Text = "0"; }
            if (_txtFab_CST.Text == "") { _txtFab_CST.Text = "0"; }
            if (_txtUsage.Text == "") { _txtUsage.Text = "0"; }

            if (_txtGmtFab.Text == "") { _txtGmtFab.Text = "0"; }
            if (_txtCMVale.Text == "") { _txtCMVale.Text = "0"; }
            if (_txtSamplingChg.Text == "") { _txtSamplingChg.Text = "0"; }

            if (_txtTesting.Text == "") { _txtTesting.Text = "0"; }
            if (_txtTtlTrimsValue.Text == "") { _txtTtlTrimsValue.Text = "0"; }

            if (_txtAddingVale.Text == "") { _txtAddingVale.Text = "0"; }
            if (_txtHandlingChg.Text == "") { _txtHandlingChg.Text = "0"; }

            if (_TXTFOB_CST.Text == "") { _TXTFOB_CST.Text = "0"; }
            if (_TXTQUOTE.Text == "") { _TXTQUOTE.Text = "0"; }

            if (_TXTMOQ_COLOR.Text == "") { _TXTMOQ_COLOR.Text = "0"; }
            if (_TXTMOQ_ORDQTY.Text == "") { _TXTMOQ_ORDQTY.Text = "0"; }

            if (_TXTDDP_FRIEGHT.Text == "") { _TXTDDP_FRIEGHT.Text = "0"; }
            if (_TXTCNF_VALUE.Text == "") { _TXTCNF_VALUE.Text = "0"; }
            if (_TXTDUTY_VALUE.Text == "") { _TXTDUTY_VALUE.Text = "0"; }

            if (_TXTFINAL_QUOTE.Text == "") { _TXTFINAL_QUOTE.Text = "0"; }

            if (_TXTEXCHNG_VALUE.Text == "") { _TXTEXCHNG_VALUE.Text = "0"; }


            if (_TXTEMT_VALUE.Text == "") { _TXTEMT_VALUE.Text = "0"; }

            if (_TXTNCR_VALUE.Text == "") { _TXTNCR_VALUE.Text = "0"; }

            if (_TTL_VALUE.Text == "") { _TTL_VALUE.Text = "0"; }

            if (_DISCOUNTVALUE.Text == "") { _DISCOUNTVALUE.Text = "0"; }

            if (_TXTDDPVALUE.Text == "") { _TXTDDPVALUE.Text = "0"; }

            if (_TXTFINALCFM_VALUE.Text == "") { _TXTFINALCFM_VALUE.Text = "0"; }


            _txtFabPerMTR.Text = Convert.ToString(Convert.ToDecimal(_txtGSM.Text.Trim()) * Convert.ToDecimal(_txtWidth.Text.Trim()) * Convert.ToDecimal(_txtFabPerKG.Text.Trim()));
            _txtFab_CST.Text = Convert.ToString(Convert.ToDecimal(_txtFabPerMTR.Text.Trim()) + Convert.ToDecimal(_txtFrt_Clear.Text.Trim()));
            _txtGmtFab.Text = Convert.ToString(Convert.ToDecimal(_txtFab_CST.Text.Trim()) * Convert.ToDecimal(_txtUsage.Text.Trim()));

            _txtTtlTrimsValue.Text = Convert.ToString(Convert.ToDecimal(_txtGmtFab.Text.Trim()) + Convert.ToDecimal(_txtSamplingChg.Text.Trim()) + Convert.ToDecimal(_txtCMVale.Text.Trim()) + Convert.ToDecimal(_txtTesting.Text.Trim()) + Convert.ToDecimal(lbltotaltrimscst.Text.Trim()));


            _TXTFOB_CST.Text = Convert.ToString(Convert.ToDecimal(_txtTtlTrimsValue.Text.Trim()) * Convert.ToDecimal(_txtHandlingChg.Text.Trim()));

            _TXTQUOTE.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(_TXTFOB_CST.Text), 2));

            _TXTCNF_VALUE.Text = Convert.ToString(Convert.ToDecimal(_TXTDDP_FRIEGHT.Text.Trim()) + Convert.ToDecimal(_TXTQUOTE.Text.Trim()));

            _TXTFINAL_QUOTE.Text = Convert.ToString(Convert.ToDecimal(_TXTDUTY_VALUE.Text.Trim()) * Convert.ToDecimal(_TXTCNF_VALUE.Text.Trim()));
            _TTL_VALUE.Text = _TXTFINAL_QUOTE.Text;
            _TXTDDPVALUE.Text = _TXTFINAL_QUOTE.Text;
            _TXTFINALCFM_VALUE.Text = _TXTFINAL_QUOTE.Text;

            if (Convert.ToDecimal(_TXTEXCHNG_VALUE.Text) > 0)
            {
                if (rbtdivid.Checked == true)
                {
                    _TTL_VALUE.Text = Convert.ToString(Convert.ToDecimal(_TXTFINAL_QUOTE.Text.Trim()) / Convert.ToDecimal(_TXTEXCHNG_VALUE.Text.Trim()));
                }
                if (rbtmultiply.Checked == true)
                {
                    _TTL_VALUE.Text = Convert.ToString(Convert.ToDecimal(_TXTFINAL_QUOTE.Text.Trim()) * Convert.ToDecimal(_TXTEXCHNG_VALUE.Text.Trim()));
                }

            }

            _TTL_VALUE.Text = Convert.ToString(Convert.ToDecimal(_TXTEMT_VALUE.Text.Trim()) + Convert.ToDecimal(_TXTNCR_VALUE.Text.Trim()) + Convert.ToDecimal(_TTL_VALUE.Text.Trim()));

            _TXTDDPVALUE.Text = Convert.ToString(Convert.ToDecimal(_TTL_VALUE.Text.Trim()) * Convert.ToDecimal(_DISCOUNTVALUE.Text.Trim()));
            _TXTDDPVALUE.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(_TXTDDPVALUE.Text.Trim()), 2));
            _TXTFINALCFM_VALUE.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(_TXTDDPVALUE.Text)));

        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PNLTRISM.Visible = true;
            gvTrimsCst.Columns.Clear();
            lbltotaltrimscst.Text = "0";
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvTrimsCst.DataSource = dt;
            dt = bal.GetTrimsCstListbyid("GetTrimsCstListbyid", Convert.ToInt32(lblinitialid.Text.Trim()));
            gvTrimsCst.DataSource = dt;
            Common.gridcolor2(gvTrimsCst);
            gvTrimsCst.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            DataGridViewButtonColumn btnconvert = new DataGridViewButtonColumn();

            gvTrimsCst.Columns.Add(btnconvert);
            btnconvert.HeaderText = "Delete";
            btnconvert.Text = "Delete";
            btnconvert.Name = "btnshowdetails111";
            btnconvert.UseColumnTextForButtonValue = true;


            DataTable dt1 = new DataTable();
            dt1 = bal.GetSumTrimsCstListbyid("GetSumTrimsCstListbyid", Convert.ToInt32(lblinitialid.Text.Trim()));
            if (dt1.Rows.Count > 0)
            {
                lbltotaltrimscst.Text = dt1.Rows[0][0].ToString();
            }
            _txtAddingVale.Focus();

        }

        private void PNLTRISM_Paint(object sender, PaintEventArgs e)
        {

        }

        private void _txtWidth_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void _txtFabPerKG_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void _txtFrt_Clear_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void _txtUsage_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void _txtCMVale_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void _txtSamplingChg_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void _txtTesting_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void _txtHandlingChg_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void _TXTFOB_CST_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void _TXTQUOTE_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void _TXTMOQ_COLOR_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void _TXTMOQ_ORDQTY_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void _TXTDDP_FRIEGHT_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void _TXTCNF_VALUE_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void _TXTDUTY_VALUE_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void _TXTFINAL_QUOTE_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void btnAdd_Trims_Click(object sender, EventArgs e)
        {
            gvTrimsCst.Columns.Clear();
            //Adding All Trims Item: 
            lbltotaltrimscst.Text = "0";
            BAL_booking bal = new BAL_booking();
            bal.Insert_AddingTrims("Insert_AddingTrims", Convert.ToDecimal(_txtAddingVale.Text.Trim()), _TXTTRIMSDESCRIPTION.Text.Trim().ToUpper(), Convert.ToInt32(lblinitialid.Text), DateTime.Now, Common.UserID);
            _txtAddingVale.Text = "0"; _TXTTRIMSDESCRIPTION.Text = "";
            DataTable dt = new DataTable();
            gvTrimsCst.DataSource = dt;
            dt = bal.GetTrimsCstListbyid("GetTrimsCstListbyid", Convert.ToInt32(lblinitialid.Text.Trim()));
            gvTrimsCst.DataSource = dt;
            Common.gridcolor2(gvTrimsCst);
            gvTrimsCst.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;


            DataGridViewButtonColumn btnconvert = new DataGridViewButtonColumn();

            gvTrimsCst.Columns.Add(btnconvert);
            btnconvert.HeaderText = "Delete";
            btnconvert.Text = "Delete";
            btnconvert.Name = "btnshowdetails1111";
            btnconvert.UseColumnTextForButtonValue = true;



            DataTable dt1 = new DataTable();
            dt1 = bal.GetSumTrimsCstListbyid("GetSumTrimsCstListbyid", Convert.ToInt32(lblinitialid.Text.Trim()));
            if (dt1.Rows.Count > 0)
            {
                lbltotaltrimscst.Text = dt1.Rows[0][0].ToString();
            }
            _txtTtlTrimsValue.Text = lbltotaltrimscst.Text.Trim();
            _txtAddingVale.Focus();
        }

        private void btnCls_Click(object sender, EventArgs e)
        {
            PNLTRISM.Visible = false;

            _txtTtlTrimsValue.Text = lbltotaltrimscst.Text.Trim();
            Calculatation_Initialcst();
        }

        private void btnAddInitialCst_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            string _operator = string.Empty;
            if (rbtdivid.Checked == true) { _operator = rbtdivid.Text.ToUpper(); }
            if (rbtmultiply.Checked == true) { _operator = rbtmultiply.Text.ToUpper(); }

            try
            {
                bal.Insert_InitialCstList("Insert_InitialCstList", _txtetfno.Text.Trim(),
                    Convert.ToDecimal(_txtGSM.Text.Trim()), Convert.ToDecimal(_txtWidth.Text.Trim()), Convert.ToDecimal(_txtFabPerKG.Text.Trim()),
                    Convert.ToDecimal(_txtFabPerMTR.Text.Trim()), Convert.ToDecimal(_txtFrt_Clear.Text.Trim())
                    , Convert.ToDecimal(_txtFab_CST.Text.Trim()), Convert.ToDecimal(_txtUsage.Text.Trim())
                    , Convert.ToDecimal(_txtGmtFab.Text.Trim()), Convert.ToDecimal(_txtCMVale.Text.Trim())
                    , Convert.ToDecimal(_txtSamplingChg.Text.Trim()), Convert.ToDecimal(_txtTesting.Text.Trim())
                    , Convert.ToDecimal(_txtTtlTrimsValue.Text.Trim()), Convert.ToDecimal(_txtHandlingChg.Text.Trim())
                    , Convert.ToDecimal(_TXTFOB_CST.Text.Trim()), Convert.ToDecimal(_TXTQUOTE.Text.Trim())
                    , Convert.ToInt32(_TXTMOQ_COLOR.Text.Trim()), Convert.ToInt32(_TXTMOQ_ORDQTY.Text.Trim())
                    , Convert.ToDecimal(_TXTDDP_FRIEGHT.Text.Trim()), Convert.ToDecimal(_TXTCNF_VALUE.Text.Trim())
                    , Convert.ToDecimal(_TXTDUTY_VALUE.Text.Trim()), Convert.ToDecimal(_TXTFINAL_QUOTE.Text.Trim())
                    , Convert.ToDecimal(_TXTEXCHNG_VALUE.Text.Trim()), Convert.ToString(ddlcurren_admin.Text.Trim())
                    , Convert.ToDecimal(_TXTEMT_VALUE.Text.Trim()), Convert.ToDecimal(_TXTNCR_VALUE.Text.Trim())
                    , Convert.ToDecimal(_TTL_VALUE.Text.Trim()), Convert.ToDecimal(_DISCOUNTVALUE.Text.Trim())
                    , Convert.ToDecimal(_TXTDDPVALUE.Text.Trim()), Convert.ToDecimal(_TXTFINALCFM_VALUE.Text.Trim()), Convert.ToInt32(lblinitialid.Text.Trim()), DateTime.Now, Common.UserID, _operator,
                    "","","","","",false,"",0,0,0,"");

                bal = new global::BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.GetTrimsCstListbyid("getbuerInitialCst", Convert.ToInt32(lblinitialid.Text.Trim()));
                gvorderchart.DataSource = dt;
                Common.gridcolor2(gvorderchart);
                gvorderchart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvorderchart.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                bal.UpdateClosedCostingBYID("UpdateClosedCostingBYID", Convert.ToInt32(lblinitialid.Text.Trim()));


                _txtGSM.Text = "0";
                _txtWidth.Text = "0";
                _txtFabPerKG.Text = "0";
                _txtFabPerMTR.Text = "0";
                _txtFrt_Clear.Text = "0";
                _txtFab_CST.Text = "0";
                _txtUsage.Text = "0";
                _txtGmtFab.Text = "0";
                _txtCMVale.Text = "0";
                _txtSamplingChg.Text = "0";
                _txtTesting.Text = "0";
                _txtTtlTrimsValue.Text = "0";
                _txtAddingVale.Text = "0";
                _txtHandlingChg.Text = "0";
                _TXTFOB_CST.Text = "0";
                _TXTQUOTE.Text = "0";
                _TXTMOQ_COLOR.Text = "0";
                _TXTMOQ_ORDQTY.Text = "0";
                _TXTDDP_FRIEGHT.Text = "0";
                _TXTCNF_VALUE.Text = "0";
                _TXTDUTY_VALUE.Text = "0";
                _TXTFINAL_QUOTE.Text = "0";
                _TXTEXCHNG_VALUE.Text = "0";
                _TXTEMT_VALUE.Text = "0";
                _TXTNCR_VALUE.Text = "0";
                _TTL_VALUE.Text = "0";
                _DISCOUNTVALUE.Text = "0";
                _TXTDDPVALUE.Text = "0";
                _TXTFINALCFM_VALUE.Text = "0";


            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        public void GETDATA()
        {
            if (gvorderchart.SelectedRows.Count > 0)
            {
                for (int k = 0; k < gvorderchart.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvorderchart.SelectedRows[k].Index;

                    //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                    Int32 rowID = Convert.ToInt32(gvorderchart.Rows[selectedIndex].Cells["id"].Value.ToString());
                    DataTable dt = new DataTable(); BAL_booking bal = new BAL_booking();
                    dt = bal.GetTrimsCstListbyid("getbuerInitialCstbyid", Convert.ToInt32(rowID));
                    if (dt.Rows.Count > 0)
                    {
                        _txtGSM.Text = dt.Rows[0]["gsm"].ToString();
                        _txtWidth.Text = dt.Rows[0]["width"].ToString();
                        _txtFabPerKG.Text = dt.Rows[0]["fabperkg"].ToString();
                        _txtFabPerMTR.Text = dt.Rows[0]["fabpermtr"].ToString();
                        _txtFrt_Clear.Text = dt.Rows[0]["frtclear"].ToString();
                        _txtFab_CST.Text = dt.Rows[0]["fabcst"].ToString();
                        _txtUsage.Text = dt.Rows[0]["usage"].ToString();
                        _txtGmtFab.Text = dt.Rows[0]["gmtfab"].ToString();
                        _txtCMVale.Text = dt.Rows[0]["cm"].ToString();
                        _txtSamplingChg.Text = dt.Rows[0]["sampling"].ToString();
                        _txtTesting.Text = dt.Rows[0]["testing"].ToString();
                        _txtTtlTrimsValue.Text = dt.Rows[0]["ttltrimsvalue"].ToString();
                        _txtHandlingChg.Text = dt.Rows[0]["handlingchg"].ToString();
                        _TXTFOB_CST.Text = dt.Rows[0]["fobcst"].ToString();
                        _TXTQUOTE.Text = dt.Rows[0]["quote"].ToString();
                        _TXTMOQ_COLOR.Text = dt.Rows[0]["moqpercolor"].ToString();
                        _TXTMOQ_ORDQTY.Text = dt.Rows[0]["moqperorder"].ToString();
                        _TXTDDP_FRIEGHT.Text = dt.Rows[0]["ddpfreight"].ToString();
                        _TXTCNF_VALUE.Text = dt.Rows[0]["cnfvalue"].ToString();
                        _TXTDUTY_VALUE.Text = dt.Rows[0]["dutyvalue"].ToString();
                        _TXTFINAL_QUOTE.Text = dt.Rows[0]["finalquote"].ToString();
                        _TXTEXCHNG_VALUE.Text = dt.Rows[0]["exchangevalue"].ToString();
                        _TXTEMT_VALUE.Text = dt.Rows[0]["emtvalue"].ToString();
                        _TXTNCR_VALUE.Text = dt.Rows[0]["ncrvalue"].ToString();
                        _TTL_VALUE.Text = dt.Rows[0]["ttlvalue"].ToString();
                        _DISCOUNTVALUE.Text = dt.Rows[0]["discountvalue"].ToString();
                        _TXTDDPVALUE.Text = dt.Rows[0]["ttlddpvalue"].ToString();
                        _TXTFINALCFM_VALUE.Text = dt.Rows[0]["finalcfm"].ToString();
                        ddlcurren_admin.Text = dt.Rows[0]["currencyname"].ToString();
                        //DIVISION//MULTIPLY
                        if (dt.Rows[0]["currencyname"].ToString().ToUpper() == "DIVISION")
                        {
                            rbtdivid.Checked = true;
                        }
                        if (dt.Rows[0]["currencyname"].ToString().ToUpper() == "MULTIPLY")
                        {
                            rbtmultiply.Checked = true;
                        }

                    }

                }
            }
        }
        private void gvorderchart_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Modifiers == System.Windows.Forms.Keys.Control)
            {
                switch (e.KeyCode)
                {
                    case System.Windows.Forms.Keys.E:
                        GETDATA();
                        break;

                        //case System.Windows.Forms.Keys.E:
                        //    EDITROWS();
                        //    break;

                }
            }
        }

        private void _txtTtlTrimsValue_TextChanged(object sender, EventArgs e)
        {

        }

        private void _txtGmtFab_TextChanged(object sender, EventArgs e)
        {

        }

        private void _txtAddingVale_TextChanged(object sender, EventArgs e)
        {

        }

        private void rbtdivid_CheckedChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void rbtmultiply_CheckedChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void gvTrimsCst_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.ColumnIndex == gvTrimsCst.Columns["btnshowdetails1111"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(gvTrimsCst["id", e.RowIndex].Value.ToString());

                BAL_booking bal = new BAL_booking();
                bal.GetTrimsCstListbyid("DeleteTrimsCstListbyid", Convert.ToInt32(_id));

                lbltotaltrimscst.Text = "0";
                DataTable dt = new DataTable();
                gvTrimsCst.DataSource = dt;
                dt = bal.GetTrimsCstListbyid("GetTrimsCstListbyid", Convert.ToInt32(lblinitialid.Text.Trim()));
                gvTrimsCst.DataSource = dt;
                Common.gridcolor2(gvTrimsCst);
                gvTrimsCst.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;


                DataTable dt1 = new DataTable();
                dt1 = bal.GetSumTrimsCstListbyid("GetSumTrimsCstListbyid", Convert.ToInt32(lblinitialid.Text.Trim()));
                if (dt1.Rows.Count > 0)
                {
                    lbltotaltrimscst.Text = dt1.Rows[0][0].ToString();
                    _txtTtlTrimsValue.Text = lbltotaltrimscst.Text.Trim();
                }
                _txtAddingVale.Focus();
                Calculatation_Initialcst();

            }

        }

        private void gvTrimsCst_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvorderchart_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ADMIN.BuyerInitialCostingDetails a = new ADMIN.BuyerInitialCostingDetails();
            a.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ADMIN.buyerinitialcstlist a = new ADMIN.buyerinitialcstlist();
            a.Show();
            this.Close();
        }

        private void _txtetfno_TextChanged(object sender, EventArgs e)
        {

        }

        private void gvTrimsCst_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
