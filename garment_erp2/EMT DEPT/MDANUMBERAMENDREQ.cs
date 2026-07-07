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
    public partial class MDANUMBERAMENDREQ : Form
    {
        public MDANUMBERAMENDREQ()
        {
            InitializeComponent();
        }
        private void EMTBookinglIST()
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            gvsummary.DataSource = dt;
            dt = balmaster.EMTBookinglISTbymdanumber11("EMTBookinglISTbymdanumber11", Convert.ToString(TXTMDANUMBER.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                gvsummary.DataSource = dt; Common.gridcolor2(gvsummary);
                gvsummary.Columns["emtitemlist"].Visible = false;
                gvsummary.Columns["STOCKID"].Visible = false;
                
            }

        }

        private void TXTMDANUMBER_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                EMTBookinglIST();
            }
        }

        private void MDANUMBERAMENDREQ_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            TXTMDANUMBER.Text = "";
            TXTMDANUMBER.Focus();
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();

            balmaster.uPDATEBLANKMDANUBER("uPDATEBLANKMDANUBER",Convert.ToString(TXTMDANUMBER.Text.Trim()));
                
            foreach (DataGridViewRow dr in gvsummary.Rows)
            {
                //Getpkidbyemtitemid
               
                Int32 _Addpcs = 0;
                _Addpcs = Convert.ToInt32(dr.Cells["AddPcs"].Value.ToString());
                balmaster.UpdateCRTNBYPKID1("UpdateCRTNBYPKID1n", (Convert.ToInt32(dr.Cells["STOCKID"].Value.ToString())), Convert.ToInt32(_Addpcs), Convert.ToInt32(TXTMDANUMBER.Text.Trim()), dr.Cells["Reason"].Value.ToString(), Common.Username1);
                

            }

            Int32 _invoiceno = 0;
            _invoiceno = balmaster.GetInvoicenobymdanumber("GetInvoicenobymdanumber", Convert.ToString(TXTMDANUMBER.Text.Trim()));
            if (_invoiceno > 0)
            {


                DataTable dtSUMMARY = new DataTable();
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();

                dtSUMMARY = balacc.searchGOODSDELEVERTOTM_CHILDinvoice("CHILDINVOICESUMMARYBYTMINVOICENO", _invoiceno.ToString());
                decimal _ttlamt = decimal.Zero;
                _ttlamt = Convert.ToDecimal(dtSUMMARY.Rows[0]["TOTAL AMT"].ToString());

                decimal _discount = decimal.Zero;
                decimal _finalamt = decimal.Zero;
                decimal _netamt = decimal.Zero;
                string _amtinword = string.Empty;

                RS_N2W1 rs = new RS_N2W1();
                _discount = Convert.ToDecimal(100.00) - Convert.ToDecimal(16.25);
                _discount = _discount / 100;
                _finalamt = _discount * Convert.ToDecimal(_ttlamt);
                _finalamt = decimal.Round(_finalamt, 2);
                _netamt = _finalamt;
                _amtinword = rs.changeCurrencyToWords_pound(Convert.ToDouble(_finalamt)).ToUpper();

                //UpdateInvoiceAmtbyTminvoiceno
                balmaster.UpdateInvoiceAmtbyTminvoiceno("UpdateInvoiceAmtbyTminvoiceno", _ttlamt, _netamt, _amtinword, _invoiceno);
            }
            MessageBox.Show("Updated Mdanumber Successfully...!");
            this.Close();
        }

        private void gvsummary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
