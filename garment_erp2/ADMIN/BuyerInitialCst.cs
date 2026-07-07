using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.ADMIN
{
    public partial class BuyerInitialCst : Form
    {
        DataTable dtmerge_exportexcell = new DataTable();
        bool _updatemode = false;
        public BuyerInitialCst()
        {
            InitializeComponent();
        }

        private void _TXTFOB_CST_TextChanged(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void btnAddInitialCst_Click(object sender, EventArgs e)
        {
            _updatemode = false;
            BAL_booking bal = new BAL_booking();
            string _operator = string.Empty;
            if (rbtdivid.Checked == true) { _operator = rbtdivid.Text.ToUpper(); }
            if (rbtmultiply.Checked == true) { _operator = rbtmultiply.Text.ToUpper(); }

            bool _ismtr = false;
            if (chkFabMTR.Checked == true) { _ismtr = true; }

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
                    , Convert.ToDecimal(_TXTDDPVALUE.Text.Trim()), Convert.ToDecimal(_TXTFINALCFM_VALUE.Text.Trim()), Convert.ToInt32(lblinitialid.Text.Trim()), DateTime.Now, Common.UserID, _operator
                    , _TXTDESCRIPTION.Text.Trim().ToUpper(), _TXTPRODUCTNAME.Text.Trim().ToUpper(), (TXTSEASON.Text.Trim() + '/' + txtseasonyear.Text.Trim()), TXTBRANDNAME.Text.Trim().ToUpper(), comboBox1.Text.Trim(), _ismtr
                    , _TXTPHASE.Text.Trim().ToUpper(), Convert.ToInt32(_TXTSAMPLEID.Text.Trim()), Convert.ToInt32(_TXTETNO.Text.Trim()), Convert.ToDecimal(lbltotaltrimscst.Text.Trim())
                    , _txtArticleNo.Text.Trim().ToUpper());

                bal = new global::BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.GetTrimsCstListbyid("getbuerInitialCst", Convert.ToInt32(lblinitialid.Text.Trim()));
                dtmerge_exportexcell = dt;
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
                lbltotaltrimscst.Text = "0";
                LBLTMS.Text = "0";
                _txtetfno.Text = "";
                _TXTETNO.Text = "";
                _TXTPHASE.Text = "";
                _TXTSAMPLEID.Text = "0";
                _TXTDESCRIPTION.Text = "";
                _TXTPRODUCTNAME.Text = "";
                TXTBRANDNAME.Text = "";
                _txtArticleNo.Text = "";
                chkFabMTR.Checked = false;
                pnlcst.Visible = false;
                btnAddInitialCst.Enabled = false;
                button4.Enabled = true;
                btnUpdate.Enabled = false;
                getbrandbaseandseasonbaserecord();

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PNLTRISM.Visible = true;
            gvTrimsCst.Columns.Clear();
            lbltotaltrimscst.Text = "0";
            LBLTMS.Text = "0";
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvTrimsCst.DataSource = dt;
            dt = bal.GetTrimsCstListbyid("GetTrimsCstListbyid", Convert.ToInt32(lblinitialid.Text.Trim()));
            gvTrimsCst.DataSource = dt;
            Common.gridcolor2(gvTrimsCst);
            gvTrimsCst.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            PNLTRISM.BringToFront();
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
                LBLTMS.Text = dt1.Rows[0][0].ToString();
            }
            _txtAddingVale.Focus();

        }

        public void Calculatation_Initialcst()
        {
            if (_updatemode == false)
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


                if (chkFabMTR.Checked == false)
                {
                    _txtFabPerMTR.Text = Convert.ToString(Convert.ToDecimal(_txtGSM.Text.Trim()) * Convert.ToDecimal(_txtWidth.Text.Trim()) * Convert.ToDecimal(_txtFabPerKG.Text.Trim()));
                }

                _txtFab_CST.Text = Convert.ToString(Convert.ToDecimal(_txtFabPerMTR.Text.Trim()) + Convert.ToDecimal(_txtFrt_Clear.Text.Trim()));
                _txtGmtFab.Text = Convert.ToString(Convert.ToDecimal(_txtFab_CST.Text.Trim()) * Convert.ToDecimal(_txtUsage.Text.Trim()));

                _txtTtlTrimsValue.Text = Convert.ToString(Convert.ToDecimal(_txtGmtFab.Text.Trim()) + Convert.ToDecimal(_txtSamplingChg.Text.Trim()) + Convert.ToDecimal(_txtCMVale.Text.Trim()) + Convert.ToDecimal(_txtTesting.Text.Trim()) + Convert.ToDecimal(lbltotaltrimscst.Text.Trim()));


                _TXTFOB_CST.Text = Convert.ToString(Convert.ToDecimal(_txtTtlTrimsValue.Text.Trim()) * Convert.ToDecimal(_txtHandlingChg.Text.Trim()));


                _TXTQUOTE.Text = Convert.ToString(decimal.Round(Convert.ToDecimal(_TXTFOB_CST.Text), 2));

                _TXTFINAL_QUOTE.Text = _TXTQUOTE.Text;

                _TXTCNF_VALUE.Text = Convert.ToString(Convert.ToDecimal(_TXTDDP_FRIEGHT.Text.Trim()) + Convert.ToDecimal(_TXTQUOTE.Text.Trim()));

                _TXTFINAL_QUOTE.Text = _TXTCNF_VALUE.Text;
                if (Convert.ToDecimal(_TXTDUTY_VALUE.Text.Trim()) > 0)
                {
                    _TXTFINAL_QUOTE.Text = Convert.ToString(Convert.ToDecimal(_TXTDUTY_VALUE.Text.Trim()) * Convert.ToDecimal(_TXTCNF_VALUE.Text.Trim()));
                }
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
        }
        private void _txtHandlingChg_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void rbtdivid_CheckedChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void rbtmultiply_CheckedChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void _txtGSM_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void _txtWidth_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void _txtFabPerKG_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void _txtFabPerMTR_TextChanged(object sender, EventArgs e)
        {
            //Calculatation_Initialcst();
        }

        private void _txtFrt_Clear_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void _txtFab_CST_TextChanged(object sender, EventArgs e)
        {

        }

        private void _txtUsage_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void _txtGmtFab_TextChanged(object sender, EventArgs e)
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

        private void _TXTDDP_FRIEGHT_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void _TXTCNF_VALUE_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void _TXTDUTY_VALUE_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void _TXTEXCHNG_VALUE_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void ddlcurren_admin_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void _TXTEMT_VALUE_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void _TXTNCR_VALUE_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void _DISCOUNTVALUE_TextChanged(object sender, EventArgs e)
        {
            Calculatation_Initialcst();
        }

        private void btnCls_Click(object sender, EventArgs e)
        {
            PNLTRISM.Visible = false;

            _txtTtlTrimsValue.Text = lbltotaltrimscst.Text.Trim();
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
            btnconvert.Name = "btnshowdetails111";
            btnconvert.UseColumnTextForButtonValue = true;



            DataTable dt1 = new DataTable();
            dt1 = bal.GetSumTrimsCstListbyid("GetSumTrimsCstListbyid", Convert.ToInt32(lblinitialid.Text.Trim()));
            if (dt1.Rows.Count > 0)
            {
                lbltotaltrimscst.Text = dt1.Rows[0][0].ToString();
                LBLTMS.Text = dt1.Rows[0][0].ToString();
            }
            _txtTtlTrimsValue.Text = lbltotaltrimscst.Text.Trim();
            _txtAddingVale.Focus();
            Calculatation_Initialcst();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            _updatemode = false;
            //GENERATING INITIALCOSTING
            gvorderchart.Columns.Clear();

            BAL_booking bal = new BAL_booking();
            try
            {
                bal.Insert_BuyerInitialCst("Insert_BuyerInitialCst", "", "", "", "", DateTime.Now, Common.UserID, "", "");
                DataTable dt = new DataTable(); dt = bal.GetBuyerCostingBriefDetails("GetBuyerCostingBriefDetails");
                if (dt.Rows.Count > 0)
                {
                    lblinitialid.Text = dt.Rows[0][0].ToString();
                    pnlcst.Visible = true;
                }

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

            btnAddInitialCst.Enabled = true;
            button4.Enabled = false;
            btnUpdate.Enabled = false;


        }

        private void BuyerInitialCst_Load(object sender, EventArgs e)
        {
            pnlcst.Visible = false;
            txtseasonyear.Text = DateTime.Now.Year.ToString();
            BIND_BRANDNAME(); bind_season(); bind_merchname();

            BAL_booking bal = new global::BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.GetTrimsCstListbyid("getbuerInitialCst", Convert.ToInt32(lblinitialid.Text.Trim()));
            dtmerge_exportexcell = dt; gvorderchart.DataSource = dt;
            Common.gridcolor2(gvorderchart);
            gvorderchart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            gvorderchart.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            this.WindowState = FormWindowState.Maximized;

            btnAddInitialCst.Enabled = false;
            button4.Enabled = true;
            btnUpdate.Enabled = false;


        }
        private void bind_merchname()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.BINDDDL2_username("getmerchlistbyenquiryid");
            if (dt.Rows.Count > 0)
            {

                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "USERNAME";
                comboBox1.ValueMember = "USERNAME";


            }

        }

        private void BIND_BRANDNAME()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetUserWiseBrandListbyregid("GetUserWiseBrandListbyregid", Common.UserID);
            if (dt.Rows.Count > 0)
            {
                TXTBRANDNAME.DataSource = dt;
                TXTBRANDNAME.DisplayMember = "brandname";
                TXTBRANDNAME.ValueMember = "brandname";

            }

        }
        private void bind_season()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            DataTable dt = new DataTable();
            dt = null;
            dt = balacc.checklist_pomislist1111("getseasonlist");
            if (dt.Rows.Count > 0)
            {
                TXTSEASON.DataSource = dt;
                TXTSEASON.DisplayMember = "season";
                TXTSEASON.ValueMember = "season";

            }
        }

        public void GETDATA()
        {
            _updatemode = true;
            if (gvorderchart.SelectedRows.Count > 0)
            {
                for (int k = 0; k < gvorderchart.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvorderchart.SelectedRows[k].Index;

                    //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                    Int32 rowID = Convert.ToInt32(gvorderchart.Rows[selectedIndex].Cells["id"].Value.ToString());
                    lblinitialid.Text = Convert.ToString(gvorderchart.Rows[selectedIndex].Cells["intialcstid"].Value.ToString());
                    DataTable dt = new DataTable(); BAL_booking bal = new BAL_booking();
                    dt = bal.GetTrimsCstListbyid("getbuerInitialCstbyid", Convert.ToInt32(rowID));
                    lblid.Text = rowID.ToString();
                    if (dt.Rows.Count > 0)
                    {
                        pnlcst.Visible = true;
                        _TXTDESCRIPTION.Text = dt.Rows[0]["DESCRIPTION"].ToString();
                        _TXTPRODUCTNAME.Text = dt.Rows[0]["PRODUCTNAME"].ToString();
                        BIND_BRANDNAME();
                        TXTBRANDNAME.Text = dt.Rows[0]["Brandname"].ToString();
                        comboBox1.Text = dt.Rows[0]["merchandiser"].ToString();
                        _TXTPHASE.Text = dt.Rows[0]["phase"].ToString();
                        _TXTETNO.Text = dt.Rows[0]["etno"].ToString();
                        _txtetfno.Text = dt.Rows[0]["etfno"].ToString();
                        _TXTSAMPLEID.Text = dt.Rows[0]["sampleid"].ToString();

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
                        lbltotaltrimscst.Text = dt.Rows[0]["trimscstval"].ToString();
                        LBLTMS.Text = dt.Rows[0]["trimscstval"].ToString();
                        _txtHandlingChg.Text = dt.Rows[0]["handlingchg"].ToString();
                        _TXTFOB_CST.Text = dt.Rows[0]["fobcst"].ToString();
                        _TXTQUOTE.Text = dt.Rows[0]["quote"].ToString();
                        _TXTMOQ_COLOR.Text = dt.Rows[0]["moqpercolor"].ToString();
                        _TXTMOQ_ORDQTY.Text = dt.Rows[0]["moqperorder"].ToString();
                        _TXTDDP_FRIEGHT.Text = dt.Rows[0]["ddpfreight"].ToString();
                        _TXTCNF_VALUE.Text = dt.Rows[0]["cnfvalue"].ToString();
                        _TXTDUTY_VALUE.Text = dt.Rows[0]["dutyvalue"].ToString();
                        _TXTFINAL_QUOTE.Text = dt.Rows[0]["finalquote"].ToString();
                        _TXTEMT_VALUE.Text = dt.Rows[0]["emtvalue"].ToString();
                        _TXTNCR_VALUE.Text = dt.Rows[0]["ncrvalue"].ToString();
                        _TTL_VALUE.Text = dt.Rows[0]["ttlvalue"].ToString();
                        _DISCOUNTVALUE.Text = dt.Rows[0]["discountvalue"].ToString();
                        _TXTDDPVALUE.Text = dt.Rows[0]["ttlddpvalue"].ToString();
                        _TXTFINALCFM_VALUE.Text = dt.Rows[0]["finalcfm"].ToString();
                        ddlcurren_admin.Text = dt.Rows[0]["currencyname"].ToString();
                        _TXTEXCHNG_VALUE.Text = dt.Rows[0]["exchangevalue"].ToString();
                        _txtArticleNo.Text = dt.Rows[0]["articalno"].ToString();
                        //DIVISION//MULTIPLY
                        if (dt.Rows[0]["operator"].ToString().ToUpper() == "DIVISION")
                        {
                            rbtdivid.Checked = true;
                        }
                        if (dt.Rows[0]["operator"].ToString().ToUpper() == "MULTIPLY")
                        {
                            rbtmultiply.Checked = true;

                        }

                        if (dt.Rows[0]["ismtr"].ToString().ToUpper() == "TRUE") { chkFabMTR.Checked = true; _txtFabPerMTR.Text = dt.Rows[0]["fabpermtr"].ToString(); }
                        else { chkFabMTR.Checked = false; }


                        bal = new BAL_booking();
                        dt = new DataTable();
                        gvTrimsCst.DataSource = dt;
                        dt = bal.GetTrimsCstListbyid("GetTrimsCstListbyid", Convert.ToInt32(lblinitialid.Text.Trim()));
                        gvTrimsCst.DataSource = dt;
                        Common.gridcolor2(gvTrimsCst);
                        gvTrimsCst.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                        PNLTRISM.BringToFront();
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
                            LBLTMS.Text = dt1.Rows[0][0].ToString();
                        }
                        //Calculatation_Initialcst();

                        btnAddInitialCst.Enabled = true;
                        button4.Enabled = false;
                        btnUpdate.Enabled = true;
                    }

                }
            }
            _updatemode = false;
        }
        protected string ExportDatatableToHtml(DataTable dt)
        {
            StringBuilder strHTMLBuilder = new StringBuilder();

            strHTMLBuilder.Append("<html >");
            strHTMLBuilder.Append("<head>");
            strHTMLBuilder.Append("</head>");
            strHTMLBuilder.Append("<body>");

            strHTMLBuilder.Append("<table border='1px' cellpadding='1' cellspacing='1' bgcolor='lightyellow' style='font-   family:Garamond; font-size:Larger'>");
            strHTMLBuilder.Append("<tr >");
            foreach (DataColumn myColumn in dt.Columns)
            {
                strHTMLBuilder.Append("<td >");
                strHTMLBuilder.Append(myColumn.ColumnName);
                strHTMLBuilder.Append("</td>");
            }
            strHTMLBuilder.Append("</tr>");
            foreach (DataRow myRow in dt.Rows)
            {
                strHTMLBuilder.Append("<tr >");
                foreach (DataColumn myColumn in dt.Columns)
                {
                    strHTMLBuilder.Append("<td >");
                    strHTMLBuilder.Append(myRow[myColumn.ColumnName].ToString());
                    strHTMLBuilder.Append("</td>");
                }
                strHTMLBuilder.Append("</tr>");
            }
            //Close tags.  
            strHTMLBuilder.Append("</table>");
            strHTMLBuilder.Append("</body>");
            strHTMLBuilder.Append("</html>");
            string Htmltext = strHTMLBuilder.ToString();
            return Htmltext;
        }
        public void ExportToExcel()
        {

            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "masterchart.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                string HtmlBody = ExportDatatableToHtml(dtmerge_exportexcell);
                Encoding utf16 = Encoding.GetEncoding(1254);
                byte[] output = utf16.GetBytes(HtmlBody);

                FileStream fs = new FileStream(sfd.FileName, FileMode.Create);
                BinaryWriter bw = new BinaryWriter(fs);
                bw.Write(output, 0, output.Length);
                bw.Flush();
                bw.Close();
                fs.Close();
                MessageBox.Show("Convert Export To Excell Sheet Successfully");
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

                    case System.Windows.Forms.Keys.F1:
                        ExportToExcel();
                        break;

                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void PNLTRISM_Paint(object sender, PaintEventArgs e)
        {

        }

        private void _txtetfno_TextChanged(object sender, EventArgs e)
        {

        }

        private void _txtGmtFab_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void _txtTtlTrimsValue_TextChanged(object sender, EventArgs e)
        {

        }

        private void _TXTQUOTE_TextChanged(object sender, EventArgs e)
        {

        }

        private void _TXTFINAL_QUOTE_TextChanged(object sender, EventArgs e)
        {

        }

        private void _TXTMOQ_COLOR_TextChanged(object sender, EventArgs e)
        {

        }

        private void _TTL_VALUE_TextChanged(object sender, EventArgs e)
        {

        }

        private void _TXTFINALCFM_VALUE_TextChanged(object sender, EventArgs e)
        {

        }

        private void chkFabMTR_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void gvTrimsCst_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.ColumnIndex == gvTrimsCst.Columns["btnshowdetails111"].Index && e.RowIndex >= 0)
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

        private void gvorderchart_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        public void getbrandbaseandseasonbaserecord()
        {
            BAL_booking bal = new global::BAL_booking();
            DataTable dt = new DataTable();
            gvorderchart.DataSource = dt;
            dt = bal.getbuerInitialCstBYBRANDNAMEANDETFNO("getbuerInitialCstBYBRANDNAMEANDETFNO", TXTBRANDNAME.Text.Trim(), (TXTSEASON.Text.Trim() + '/' + txtseasonyear.Text.Trim()));
            dtmerge_exportexcell = dt;
            gvorderchart.DataSource = dt;
            Common.gridcolor2(gvorderchart);
        }
        public void getbrandbaseandseasonbaserecord_ETFNO()
        {
            BAL_booking bal = new global::BAL_booking();
            DataTable dt = new DataTable();
            gvorderchart.DataSource = dt;
            dt = bal.getbuerInitialCstBYBRANDNAMEANDETFNO1("getbuerInitialCstBYBRANDNAMEANDETFNO1", TXTBRANDNAME.Text.Trim(), (TXTSEASON.Text.Trim() + '/' + txtseasonyear.Text.Trim()), _txtsearchetfno.Text.Trim());
            dtmerge_exportexcell = dt;
            gvorderchart.DataSource = dt;
            Common.gridcolor2(gvorderchart);
        }
        public void getbuerInitialCstBYBRANDNAMEANDETNO1()
        {
            BAL_booking bal = new global::BAL_booking();
            DataTable dt = new DataTable();
            gvorderchart.DataSource = dt;
            dt = bal.getbuerInitialCstBYBRANDNAMEANDETNO1("getbuerInitialCstBYBRANDNAMEANDETNO1", TXTBRANDNAME.Text.Trim(), (TXTSEASON.Text.Trim() + '/' + txtseasonyear.Text.Trim()), Convert.ToInt32(_txtsearchetno.Text.Trim()));
            dtmerge_exportexcell = dt;
            gvorderchart.DataSource = dt;
            Common.gridcolor2(gvorderchart);
        }

        public void getbuerInitialCstBYBRANDNAMEANDSampleid()
        {
            BAL_booking bal = new global::BAL_booking();
            DataTable dt = new DataTable();
            gvorderchart.DataSource = dt;
            dt = bal.getbuerInitialCstBYBRANDNAMEANDETNO1("getbuerInitialCstBYBRANDNAMEANDSampleid", TXTBRANDNAME.Text.Trim(), (TXTSEASON.Text.Trim() + '/' + txtseasonyear.Text.Trim()), Convert.ToInt32(_txtsearchsampleid.Text.Trim()));
            dtmerge_exportexcell = dt;
            gvorderchart.DataSource = dt;
            Common.gridcolor2(gvorderchart);
        }

        private void _txtetfno_Leave(object sender, EventArgs e)
        {

        }

        private void gvTrimsCst_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void TXTBRANDNAME_SelectedValueChanged(object sender, EventArgs e)
        {

        }

        private void TXTBRANDNAME_SelectedIndexChanged(object sender, EventArgs e)
        {
            getbrandbaseandseasonbaserecord();
        }

        private void TXTSEASON_SelectedIndexChanged(object sender, EventArgs e)
        {
            getbrandbaseandseasonbaserecord();
        }

        private void txtseasonyear_Leave(object sender, EventArgs e)
        {
            getbrandbaseandseasonbaserecord();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            _updatemode = false;
            BAL_booking bal = new BAL_booking();
            string _operator = string.Empty;
            if (rbtdivid.Checked == true) { _operator = rbtdivid.Text.ToUpper(); }
            if (rbtmultiply.Checked == true) { _operator = rbtmultiply.Text.ToUpper(); }

            bool _ismtr = false;
            if (chkFabMTR.Checked == true) { _ismtr = true; }

            try
            {
                bal.UpdateBuyerInitialCstbyInitialCstID("UpdateBuyerInitialCstbyInitialCstID", _txtetfno.Text.Trim(),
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
                    , Convert.ToDecimal(_TXTDDPVALUE.Text.Trim()), Convert.ToDecimal(_TXTFINALCFM_VALUE.Text.Trim()), Convert.ToInt32(lblinitialid.Text.Trim()), Common.UserID, _operator
                    , _TXTDESCRIPTION.Text.Trim().ToUpper(), _TXTPRODUCTNAME.Text.Trim().ToUpper(), (TXTSEASON.Text.Trim() + '/' + txtseasonyear.Text.Trim()), TXTBRANDNAME.Text.Trim().ToUpper(), comboBox1.Text.Trim(), _ismtr
                    , _TXTPHASE.Text.Trim().ToUpper(), Convert.ToInt32(_TXTSAMPLEID.Text.Trim()), Convert.ToInt32(_TXTETNO.Text.Trim()), Convert.ToDecimal(lbltotaltrimscst.Text.Trim())
                    , Convert.ToInt32(lblid.Text.Trim()), _txtArticleNo.Text.Trim().ToUpper());

                bal = new global::BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.GetTrimsCstListbyid("getbuerInitialCst", Convert.ToInt32(lblinitialid.Text.Trim()));
                dtmerge_exportexcell = dt;
                gvorderchart.DataSource = dt;
                Common.gridcolor2(gvorderchart);
                gvorderchart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                gvorderchart.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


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
                lbltotaltrimscst.Text = "0";
                LBLTMS.Text = "0";
                _txtetfno.Text = "";
                _TXTETNO.Text = "";
                _TXTPHASE.Text = "";
                _TXTSAMPLEID.Text = "0";
                _TXTDESCRIPTION.Text = "";
                _TXTPRODUCTNAME.Text = "";
                TXTBRANDNAME.Text = "";
                _txtArticleNo.Text = "";

                chkFabMTR.Checked = false;
                pnlcst.Visible = false;

                btnAddInitialCst.Enabled = false;
                button4.Enabled = true;
                btnUpdate.Enabled = false;
                getbrandbaseandseasonbaserecord();
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }


        }

        private void _txtsearchetfno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                getbrandbaseandseasonbaserecord_ETFNO();
            }
        }

        private void _txtsearchetno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                getbuerInitialCstBYBRANDNAMEANDETNO1();
            }
        }

        private void _txtsearchsampleid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                getbuerInitialCstBYBRANDNAMEANDSampleid();
            }
        }
    }
}
