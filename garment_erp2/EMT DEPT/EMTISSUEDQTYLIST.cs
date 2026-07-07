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
    public partial class EMTISSUEDQTYLIST : Form
    {
        public Int32 _Poid = 0;
        public Int32 _EMTID = 0;
        public string _stylename = string.Empty;

        public EMTISSUEDQTYLIST()
        {
            InitializeComponent();
        }
        public void EMTSTOCKLIST_ISSUEDQTY()
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            GVDC.DataSource = dt;
            DataTable dtsum = new DataTable();
            DataTable dtsum_ratio = new DataTable();
            LBLDCPCS.Text = "0";
            //AND E.STYLENAME='88D35KSTN'
            //dt = balmaster.EMTSTOCKCHARTDETAILSsizewise("getEMTSTOCKCHARTDETAILSsizewiseall1", Convert.ToInt32(TXTEMTID.Text.Trim()));
            dt = balmaster.EMTSTOCKCHARTDETAILSsizewise_stylename("getEMTSTOCKCHARTDETAILSsizewiseall1_NEW", Convert.ToString(TXTBUYERSTYLENAME.Text.Trim()));
            dtsum = balmaster.EMTSTOCKCHARTDETAILSsizewise_stylename("getEMTSTOCKCHARTDETAILSsizewiseall1_sum", Convert.ToString(TXTBUYERSTYLENAME.Text.Trim()));
            dtsum_ratio = balmaster.EMTSTOCKCHARTDETAILSsizewise_stylename("getEMTSTOCKCHARTDETAILSsizewiseall1_sum_ratio", Convert.ToString(TXTBUYERSTYLENAME.Text.Trim()));

            if (dt.Rows.Count > 0)
            {
                GVDC.DataSource = dt;
                LBLDCPCS.Text = dtsum.Rows[0][0].ToString();
                TXTISSUEDRATIOPACK.Text = dtsum_ratio.Rows[0][0].ToString();
                Common.gridcolor2(GVDC);
            }
        }
        public void EMTSTOCKLIST()
        {
            if (CHKBOXWISESTYLENAME.Checked == false)
            {


                DataTable dt = new DataTable();
                BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                gvemtstoregeqty.DataSource = dt;
                DataTable dtsum = new DataTable();
                DataTable dtsum_ratio = new DataTable();
                LBLEMTPCS.Text = "0";
                //dt = balmaster.EMTSTOCKCHARTDETAILSsizewise("EMTSTOCKCHARTDETAILSsizewise", Convert.ToInt32(TXTEMTID.Text.Trim()));
                dt = balmaster.EMTSTOCKCHARTDETAILSsizewise_stylename("EMTSTOCKCHARTDETAILSsizewise_NEW", Convert.ToString(TXTBUYERSTYLENAME.Text.Trim()));
                //dtsum = balmaster.EMTSTOCKCHARTDETAILSsizewise("EMTSTOCKCHARTDETAILSsizewise_SUM", Convert.ToInt32(TXTEMTID.Text.Trim()));
                dtsum = balmaster.EMTSTOCKCHARTDETAILSsizewise_stylename("EMTSTOCKCHARTDETAILSsizewise_SUM_NEW", Convert.ToString(TXTBUYERSTYLENAME.Text.Trim()));

                //dtsum_ratio = balmaster.EMTSTOCKCHARTDETAILSsizewise("EMTSTOCKCHARTDETAILSsizewise_SUM_ratiopack", Convert.ToInt32(TXTEMTID.Text.Trim()));
                dtsum_ratio = balmaster.EMTSTOCKCHARTDETAILSsizewise_stylename("EMTSTOCKCHARTDETAILSsizewise_SUM_ratiopack_NEW", Convert.ToString(TXTBUYERSTYLENAME.Text.Trim()));

                if (dt.Rows.Count > 0)
                {
                    gvemtstoregeqty.DataSource = dt;
                    TXTPONO.Text = dt.Rows[0]["PONO"].ToString();
                    LBLEMTPCS.Text = dtsum.Rows[0][0].ToString();
                    LBLTOTAPACKQTY.Text = dtsum_ratio.Rows[0]["totalpackqty"].ToString();
                    TXTUNITPERPACK.Text = dtsum_ratio.Rows[0]["unitpackqty"].ToString();

                    Common.gridcolor2(gvemtstoregeqty);
                }
            }
            else
            {


                DataTable dt = new DataTable();
                BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                gvemtstoregeqty.DataSource = dt;
                DataTable dtsum = new DataTable();
                DataTable dtsum_ratio = new DataTable();
                LBLEMTPCS.Text = "0";
                //dt = balmaster.EMTSTOCKCHARTDETAILSsizewise("EMTSTOCKCHARTDETAILSsizewise", Convert.ToInt32(TXTEMTID.Text.Trim()));
                dt = balmaster.DisplayBoxWisePcsbyStyleNo("DisplayBoxWisePcsbyStyleNo", Convert.ToString(TXTBUYERSTYLENAME.Text.Trim()), Convert.ToInt32(lblpoid.Text.Trim()));
                //dtsum = balmaster.EMTSTOCKCHARTDETAILSsizewise("EMTSTOCKCHARTDETAILSsizewise_SUM", Convert.ToInt32(TXTEMTID.Text.Trim()));
                dtsum = balmaster.EMTSTOCKCHARTDETAILSsizewise_stylename("EMTSTOCKCHARTDETAILSsizewise_SUM_NEW", Convert.ToString(TXTBUYERSTYLENAME.Text.Trim()));

                //dtsum_ratio = balmaster.EMTSTOCKCHARTDETAILSsizewise("EMTSTOCKCHARTDETAILSsizewise_SUM_ratiopack", Convert.ToInt32(TXTEMTID.Text.Trim()));
                dtsum_ratio = balmaster.EMTSTOCKCHARTDETAILSsizewise_stylename("EMTSTOCKCHARTDETAILSsizewise_SUM_ratiopack_NEW", Convert.ToString(TXTBUYERSTYLENAME.Text.Trim()));

                if (dt.Rows.Count > 0)
                {
                    gvemtstoregeqty.DataSource = dt;
                    TXTPONO.Text = dt.Rows[0]["PONO"].ToString();
                    LBLEMTPCS.Text = dtsum.Rows[0][0].ToString();
                    LBLTOTAPACKQTY.Text = dtsum_ratio.Rows[0]["totalpackqty"].ToString();
                    TXTUNITPERPACK.Text = dtsum_ratio.Rows[0]["unitpackqty"].ToString();
                    gvemtstoregeqty.Columns["poid"].Visible = false;
                    gvemtstoregeqty.Columns["pkid"].Visible = false;
                    gvemtstoregeqty.Columns["partycuttingid"].Visible = false;
                    gvemtstoregeqty.Columns["pono"].Visible = false;
                    Common.gridcolor2(gvemtstoregeqty);
                }
            }
        }
        private void EMTISSUEDQTYLIST_Load(object sender, EventArgs e)
        {
            TXTBUYERSTYLENAME.Text = _stylename.Trim();
            lblpoid.Text = _Poid.ToString();
            TXTEMTID.Text = _EMTID.ToString();
            EMTSTOCKLIST(); EMTSTOCKLIST_ISSUEDQTY();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            txtmdanumber.Text = Common.InsertBuyerCode("DHL_STOREGE_CHARGE");
            var getalllocation = (from x in context.DHLLocations
                                  where x.isactive == true
                                  orderby  x.LocationName ascending
                                  select x).ToList();
            if (getalllocation.Count() > 0)
            {
                ddllocation.DataSource = getalllocation;
                ddllocation.DisplayMember = "LocationName";
                ddllocation.ValueMember = "dhlLocationId";
            }
            this.WindowState = FormWindowState.Maximized;
        }

        private bool Validation_IssuedqtyChecking()
        {
            bool flag = false;

            try
            {

                if (gvemtstoregeqty.SelectedRows.Count > 0)
                {
                    for (int k = 0; k < gvemtstoregeqty.SelectedRows.Count; k++)
                    {
                        int selectedIndex = gvemtstoregeqty.SelectedRows[k].Index;

                        //Int32 _EMTITEMID = 0;
                        //_EMTITEMID = Convert.ToInt32(gvemtstoregeqty["ID", selectedIndex].Value.ToString());

                        Int32 _qty = 0;
                        _qty = Convert.ToInt32(gvemtstoregeqty["ISSUEDQTY", selectedIndex].Value.ToString());

                        Int32 _physicalqty = 0;
                        _physicalqty = Convert.ToInt32(gvemtstoregeqty["SIZEQTY", selectedIndex].Value.ToString());

                        if (_qty > _physicalqty)
                        {
                            gvemtstoregeqty.CurrentRow.Selected = true;
                            gvemtstoregeqty.CurrentRow.DefaultCellStyle.BackColor = Color.Red;
                            MessageBox.Show("NOT ALLOWED STOCK NON NEGATIVE...! ISSUED QTY MORE THAN PHYSICAL QTY");

                            flag = false;
                        }
                        else
                        {
                            flag = true;
                        }

                    }
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }


        private bool Validation()
        {
            bool flag = true;

            try
            {
                if (txtmdanumber.Text.ToString().Trim() == "" || txtmdanumber.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required MDANUMBER!"); txtmdanumber.Focus(); flag = false;
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }



        private void btnadd_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();

            if (TXTRATIOPACKQTY.Text == "") { TXTRATIOPACKQTY.Text = "0"; }
            if (Validation().Equals(true))
            {


                if (CHKBOXWISESTYLENAME.Checked == false)
                {
                    if (gvemtstoregeqty.SelectedRows.Count > 0)
                    {
                        if (Validation_IssuedqtyChecking().Equals(true))
                        {
                            Int32 _masterqty = 0;
                            for (int k = 0; k < gvemtstoregeqty.SelectedRows.Count; k++)
                            {

                                int selectedIndex = gvemtstoregeqty.SelectedRows[k].Index;

                                //Int32 _EMTITEMID = 0;
                                //_EMTITEMID = Convert.ToInt32(gvemtstoregeqty["ID", selectedIndex].Value.ToString());

                                string _size = string.Empty;
                                _size = Convert.ToString(gvemtstoregeqty["size", selectedIndex].Value.ToString());

                                //_EMTITEMID = Convert.ToInt32(gvemtstoregeqty["ID", selectedIndex].Value.ToString());

                                Int32 _qty = 0;
                                _qty = Convert.ToInt32(gvemtstoregeqty["ISSUEDQTY", selectedIndex].Value.ToString());
                                _masterqty = _qty;

                                DataTable dtcheck = new DataTable();
                                dtcheck = balmaster.getsizewisebalsizeqtylist("getsizewisebalsizeqtylist", _size.Trim(), TXTBUYERSTYLENAME.Text.Trim());
                                bool _ISCRTN = false;
                                if (CHKBOXWISESTYLENAME.Checked == true) { _ISCRTN = true; }

                                Int32 _balcheckpoint = 0;
                                for (Int32 sz = 0; sz < dtcheck.Rows.Count; sz++)
                                {
                                    Int32 _getqty = 0;
                                    Int32 _emtitemidnew = 0;
                                    Int32 _issuedqtry = 0;

                                    _issuedqtry = _masterqty;

                                    if (_masterqty > 0)
                                    {
                                        _getqty = Convert.ToInt32(dtcheck.Rows[sz]["balsizeqty"].ToString());
                                        _emtitemidnew = Convert.ToInt32(dtcheck.Rows[sz]["emtitemlist"].ToString());

                                        if (_issuedqtry == _getqty) // 100 ==100
                                        {
                                            _qty = _issuedqtry;
                                            _emtitemidnew = Convert.ToInt32(dtcheck.Rows[sz]["emtitemlist"].ToString());
                                            _masterqty = 0;

                                        }
                                        else if (_issuedqtry > _getqty) // 100 > 98
                                        {
                                            _qty = _getqty;
                                            _emtitemidnew = Convert.ToInt32(dtcheck.Rows[sz]["emtitemlist"].ToString());
                                            _masterqty = _issuedqtry - _getqty;

                                        }
                                        else if (_issuedqtry < _getqty) // 100 < 101
                                        {
                                            _qty = _issuedqtry;
                                            _emtitemidnew = Convert.ToInt32(dtcheck.Rows[sz]["emtitemlist"].ToString());
                                            _masterqty = 0;
                                        }

                                        context = new garment_erp2.App_Code.erpdbDataContext();
                                        App_Code.emtitemstockissueddetail ITEM = new garment_erp2.App_Code.emtitemstockissueddetail()
                                        {
                                            datetime = DateTime.Now,
                                            bookeddate = Convert.ToDateTime(dtpbookeddate.Text.Trim()),
                                            emtitemlist = _emtitemidnew,
                                            isactive = true,
                                            issuedqty = _qty,
                                            mdanumber = txtmdanumber.Text.Trim(),
                                            regid = Common.UserID,
                                            status = "OPEN",
                                            tminvoice = 0,
                                            actualdcdate = Convert.ToDateTime(dtpcollectiondate.Text.Trim()),
                                            issuedpackqty = Convert.ToInt32(TXTRATIOPACKQTY.Text),
                                            pkid = 0,
                                            Addpcs = 0,
                                            remarkpcs = "-",
                                            danno = 0,
                                            emtbookno = 0,
                                            istminvoicegenerated = false,
                                            isctn = _ISCRTN,
                                            paymentstatus = "UNPAID",
                                            remark = "-",
                                            locationid = Convert.ToInt32(ddllocation.SelectedValue.ToString().Trim()),
                                            taskid = 2,
                                               
                                        };
                                        context.emtitemstockissueddetails.InsertOnSubmit(ITEM);
                                        context.SubmitChanges();
                                    }
                                }
                            }
                            MessageBox.Show("DATA UPDATE SUCCESSFULLY");
                        }
                    }
                }
                else
                {
                    if (gvemtstoregeqty.SelectedRows.Count > 0)
                    {
                        if (Validation_IssuedqtyChecking().Equals(true))
                        {
                            Int32 _masterqty = 0;
                            for (int k = 0; k < gvemtstoregeqty.SelectedRows.Count; k++)
                            {

                                int selectedIndex = gvemtstoregeqty.SelectedRows[k].Index;

                                //Int32 _EMTITEMID = 0;
                                //_EMTITEMID = Convert.ToInt32(gvemtstoregeqty["ID", selectedIndex].Value.ToString());

                                string _size = string.Empty;
                                _size = Convert.ToString(gvemtstoregeqty["size", selectedIndex].Value.ToString());

                                //_EMTITEMID = Convert.ToInt32(gvemtstoregeqty["ID", selectedIndex].Value.ToString());

                                Int32 _qty = 0;
                                _qty = Convert.ToInt32(gvemtstoregeqty["ISSUEDQTY", selectedIndex].Value.ToString());
                                _masterqty = _qty;

                                Int32 _emtitemidnew = 0;

                                _emtitemidnew = Convert.ToInt32(gvemtstoregeqty["emtitemlist", selectedIndex].Value.ToString());

                                Int32 _pkid = 0;

                                _pkid = Convert.ToInt32(gvemtstoregeqty["pkid", selectedIndex].Value.ToString());

                                bool _ISCRTN = false;
                                if (CHKBOXWISESTYLENAME.Checked == true) { _ISCRTN = true; }
                                context = new garment_erp2.App_Code.erpdbDataContext();
                                App_Code.emtitemstockissueddetail ITEM = new garment_erp2.App_Code.emtitemstockissueddetail()
                                {
                                    datetime = DateTime.Now,
                                    bookeddate = Convert.ToDateTime(dtpbookeddate.Text.Trim()),
                                    emtitemlist = _emtitemidnew,
                                    isactive = true,
                                    issuedqty = _qty,
                                    mdanumber = txtmdanumber.Text.Trim(),
                                    regid = Common.UserID,
                                    status = "OPEN",
                                    tminvoice = 0,
                                    actualdcdate = Convert.ToDateTime(dtpcollectiondate.Text.Trim()),
                                    issuedpackqty = Convert.ToInt32(TXTRATIOPACKQTY.Text),
                                    pkid = _pkid,
                                    Addpcs = 0,
                                    danno = 0,
                                    emtbookno = 0,
                                    istminvoicegenerated = false,
                                    isctn = _ISCRTN,
                                    paymentstatus = "UNPAID",
                                    remark = "-",
                                    remarkpcs = "-",
                                    locationid = Convert.ToInt32(ddllocation.SelectedValue.ToString().Trim()),
                                    taskid = 2,


                                };
                                context.emtitemstockissueddetails.InsertOnSubmit(ITEM);
                                context.SubmitChanges();


                            }
                            MessageBox.Show("DATA UPDATE SUCCESSFULLY");

                        }

                    }
                }


                EMTSTOCKLIST(); EMTSTOCKLIST_ISSUEDQTY();
            }

        }

        private void btnclosedstock_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();


            if (GVDC.SelectedRows.Count > 0)
            {
                for (int k = 0; k < GVDC.SelectedRows.Count; k++)
                {
                    int selectedIndex = GVDC.SelectedRows[k].Index;

                    Int32 emtitemlist = 0;
                    emtitemlist = Convert.ToInt32(GVDC["emtitemlist", selectedIndex].Value.ToString());

                    Int32 _pkid = 0;
                    _pkid = Convert.ToInt32(GVDC["pkid", selectedIndex].Value.ToString());

                    dt1 = balmaster.EMTSTOCKCHARTDETAILSsizewise("getEMTSTOCKCHARTDETAILSsizewiseall", Convert.ToInt32(emtitemlist));
                    if (dt1.Rows.Count > 0)
                    {
                        for (int j = 0; j < dt1.Rows.Count; j++)
                        {
                            dt2 = balmaster.EMTSTOCKCHARTDETAILSsizewise_ISSUED("EMTSTOCKCHARTDETAILSsizewise_ISSUED", Convert.ToInt32(emtitemlist), Convert.ToInt32(dt1.Rows[j]["issuedqty"].ToString()));
                            balmaster.EMTSTOCKCHARTDETAILSsizewise_ISSUED("EMTSTOCKCHARTDETAILSsizewise_ISSUED", Convert.ToInt32(TXTEMTID.Text), Convert.ToInt32(dt1.Rows[j]["issuedqty"].ToString()));
                            balmaster.EMTSTOCKCHARTDETAILSsizewise_ISSUED_dcdate("EMTSTOCKCHARTDETAILSsizewise_ISSUED", Convert.ToInt32(emtitemlist), Convert.ToDateTime(dtpcollectiondate.Text.Trim()));

                            if (CHKBOXWISESTYLENAME.Checked == true)
                            {
                                balmaster.UpdateCRTNBYPKID("UpdateCRTNBYPKID", Convert.ToInt32(_pkid));
                            }
                        }
                        //Convert.ToDateTime(dtpbookeddate.Text.Trim())
                    }

                }
                if (TXTISSUEDRATIOPACK.Text != "")
                {
                    bal_add_accountinvoice balcc = new bal_add_accountinvoice();
                    DataTable dtallratioqty = new DataTable();
                    dtallratioqty = balcc.getratiopackqtylist("getratiopackqtylist", TXTBUYERSTYLENAME.Text.Trim());
                    Int32 _packqty = 0; Int32 _ratioqty = 0;
                    _packqty = Convert.ToInt32(TXTISSUEDRATIOPACK.Text.Trim());

                    Int32 __masterqty = 0;
                    __masterqty = Convert.ToInt32(TXTISSUEDRATIOPACK.Text.Trim());
                    Int32 _balcheckpoint = 0;
                    for (Int32 sz = 0; sz < dtallratioqty.Rows.Count; sz++)
                    {
                        Int32 _getqty = 0;
                        Int32 _emtitemidnew = 0;
                        Int32 _issuedqtry = 0;
                        _getqty = Convert.ToInt32(dtallratioqty.Rows[sz]["totalpackqty"].ToString());

                        _issuedqtry = __masterqty;


                        if (__masterqty > 0)
                        {
                            //    _emtitemidnew = Convert.ToInt32(dtcheck.Rows[sz]["emtitemlist"].ToString());

                            if (_issuedqtry == _getqty) // 100 ==100
                            {
                                _packqty = 0;
                                __masterqty = 0;
                            }
                            else if (_issuedqtry > _getqty) // 100 > 98
                            {
                                _packqty = 0;
                                __masterqty = _issuedqtry - _getqty;

                            }
                            else if (_issuedqtry < _getqty) // 100 < 101
                            {
                                _packqty = _getqty - _issuedqtry;
                                __masterqty = 0;
                            }
                            //_packqty = Convert.ToInt32(dtallratioqty.Rows[0]["totalpackqty"].ToString()) - _packqty;
                            _ratioqty = Convert.ToInt32(dtallratioqty.Rows[sz]["RATIOQTY"].ToString()) * 3;

                            balmaster.EMTSTOCKCHARTDETAILSsizewise_ISSUED_ratiopack1("EMTSTOCKCHARTDETAILSsizewise_ISSUED_ratiopack", Convert.ToInt32(_packqty), Convert.ToInt32(dtallratioqty.Rows[sz]["emtid"].ToString()), _ratioqty);
                        }


                    }

                }
                BAL_MASTERCHART balm = new BAL_MASTERCHART();

                balm.UPDATEGOODSCONFORMATIONBYMDANUMBER11("UPDATEGOODSCONFORMATIONBYMDANUMBER1", txtmdanumber.Text.Trim(), Convert.ToInt32(TXTDANNO.Text.Trim()), Convert.ToInt32(TXTBOOKNO.Text.Trim()), Convert.ToInt32(ddllocation.SelectedValue.ToString().Trim()));


                EMTSTOCKLIST(); EMTSTOCKLIST_ISSUEDQTY();
                TXTISSUEDRATIOPACK.Text = "";

            }
            else { MessageBox.Show("Please Select Row List"); GVDC.Focus(); }

        }

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void CHKRATIOPACK_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            EMT_DEPT.emtstocklist e1 = new emtstocklist();
            this.Close();
            e1.Show();
        }

        private void txtmdanumber_LostFocus(object sender, EventArgs e)
        {
            BAL_MASTERCHART balm = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = balm.CHECKMDANUMBER("CHECKMDANUMBER", txtmdanumber.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show(txtmdanumber.Text.Trim() + " MDA NUMBER ALREADY USED ON  " + dt.Rows[0]["tminvoice"].ToString());
                txtmdanumber.Focus(); txtmdanumber.SelectAll();

            }
        }

        private void txtrequiredissuedqty_TextChanged(object sender, EventArgs e)
        {
            if (txtrequiredissuedqty.Text == "") { txtrequiredissuedqty.Text = "0"; }
            //if (checkBox1.Checked = false)
            {
                if (Convert.ToInt32(LBLEMTPCS.Text.Trim()) < Convert.ToInt32(txtrequiredissuedqty.Text.Trim()))
                {
                    MessageBox.Show("NOT ALLOWED MORE THEN PHYSICAL QTY");
                    txtrequiredissuedqty.SelectAll();
                }
                else
                {

                    double _getpercentage = 0.00;
                    Int32 _requiredqty = 0;
                    Int32 _totalqty = 0;
                    _requiredqty = Convert.ToInt32(txtrequiredissuedqty.Text.Trim());
                    _totalqty = Convert.ToInt32(LBLEMTPCS.Text.Trim());

                    _getpercentage = ((_requiredqty * 100) / _totalqty);
                    txtpercetange_cacl.Text = _getpercentage.ToString();

                    foreach (DataGridViewRow dr in gvemtstoregeqty.Rows)
                    {
                        double _getpercentage1 = 0.00;
                        Int32 _requiredqty1 = 0;
                        Int32 _totalqty1 = 0;

                        Int32 _qty = 0;
                        Int32 _szqty = 0;
                        //_qty = Convert.ToInt32(gvemtstoregeqty["ISSUEDQTY", selectedIndex].Value.ToString());
                        if (CHKBOXWISESTYLENAME.Checked == true)
                        {
                            _szqty = Convert.ToInt32(dr.Cells["sizeqty"].Value.ToString());

                        }
                        else
                        {
                            _szqty = Convert.ToInt32(dr.Cells["sizeqty"].Value.ToString());
                        }
                        if (_szqty > 0)
                        {
                            _requiredqty1 = Convert.ToInt32(_getpercentage);
                            _totalqty1 = Convert.ToInt32(_szqty);

                            _getpercentage1 = Convert.ToDouble((Convert.ToDecimal(_requiredqty1) / 100) * _totalqty1);
                            decimal _getqty = decimal.Zero;
                            _getqty = decimal.Round(Convert.ToDecimal(_getpercentage1), 2);
                            gvemtstoregeqty["issuedqty", dr.Index].Value = decimal.Round(_getqty).ToString();
                        }
                    }

                }
            }
        }

        private void txtmdanumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void gvemtstoregeqty_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvemtstoregeqty.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvemtstoregeqty.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }

            LBLTOBEISSUED.Text = sumNumbers.ToString();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();

            if (TXTRATIOPACKQTY.Text == "") { TXTRATIOPACKQTY.Text = "0"; }
            App_Code.emtclosingstock stock = new garment_erp2.App_Code.emtclosingstock()
            {
                closingbal = Convert.ToInt32(txtrequiredissuedqty.Text),
                closingdate = Convert.ToDateTime(dtpbookeddate.Text),
                datetime = DateTime.Now,
                isactive = true,
                noofpackqty = Convert.ToInt32(TXTRATIOPACKQTY.Text),
                perpackqty = Convert.ToInt32(TXTUNITPERPACK.Text),
                regid = Common.UserID,
            };
            context.emtclosingstocks.InsertOnSubmit(stock);
            context.SubmitChanges();
            if (stock.emtclosedid > 0)
            {
                if (gvemtstoregeqty.SelectedRows.Count > 0)
                {
                    Int32 _masterqty = 0;
                    for (int k = 0; k < gvemtstoregeqty.SelectedRows.Count; k++)
                    {

                        int selectedIndex = gvemtstoregeqty.SelectedRows[k].Index;

                        //Int32 _EMTITEMID = 0;
                        //_EMTITEMID = Convert.ToInt32(gvemtstoregeqty["ID", selectedIndex].Value.ToString());

                        string _size = string.Empty;
                        _size = Convert.ToString(gvemtstoregeqty["size", selectedIndex].Value.ToString());

                        //_EMTITEMID = Convert.ToInt32(gvemtstoregeqty["ID", selectedIndex].Value.ToString());

                        Int32 _qty = 0;
                        _qty = Convert.ToInt32(gvemtstoregeqty["ISSUEDQTY", selectedIndex].Value.ToString());

                        App_Code.emtweekclosingitemlist c = new garment_erp2.App_Code.emtweekclosingitemlist()
                        {
                            balanceqty = _qty,
                            closingdate = Convert.ToDateTime(dtpbookeddate.Text),
                            datetime = DateTime.Now,
                            emtclosedid = stock.emtclosedid,
                            //emtitemlist = Convert.ToInt32(gvemtstoregeqty["emtitemlist", selectedIndex].Value.ToString()),
                            emtid = Convert.ToInt32(TXTEMTID.Text),
                            regid = Common.UserID,
                            size = _size,
                            isactive = true,
                            stylename = _stylename,

                        };
                        context.emtweekclosingitemlists.InsertOnSubmit(c);
                        context.SubmitChanges();
                    }
                    MessageBox.Show("DATA UPDATE SUCCESSFULLY");

                }
                else { MessageBox.Show("Please Select Row List"); gvemtstoregeqty.Focus(); }

            }
        }

        private void gvemtstoregeqty_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVDC_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void CHKBOXWISESTYLENAME_CheckedChanged(object sender, EventArgs e)
        {
            EMTSTOCKLIST();
        }

        private void btnLocation_Click(object sender, EventArgs e)
        {
            pnllocation.Visible = true;
            _txtlocation.Focus();
        }

        private void btnaddnewlocation_Click(object sender, EventArgs e)
        {
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            App_Code.DHLLocation a = new App_Code.DHLLocation()
            {

                datetime = DateTime.Now,
                isactive = true,
                LocationName = _txtlocation.Text.Trim().ToUpper(),
                regid = Common.UserID,
            };
            context.DHLLocations.InsertOnSubmit(a);
            context.SubmitChanges();
            var getalllocation = (from x in context.DHLLocations
                                  where x.isactive == true
                                  select x).ToList();
            if (getalllocation.Count() > 0)
            {
                ddllocation.DataSource = getalllocation;
                ddllocation.DisplayMember = "LocationName";
                ddllocation.ValueMember = "dhlLocationId";
            }
            pnllocation.Visible = false;
        }

        private void _txtlocation_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
