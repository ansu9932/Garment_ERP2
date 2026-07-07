using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.ACCOUNT
{
    public partial class customeiteminvoicelist : Form
    {
        public customeiteminvoicelist()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gvcreatecustomeitemlist_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvcreatecustomeitemlist.IsCurrentCellDirty)
            {
                gvcreatecustomeitemlist.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gvcustomeitemlist_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvcustomeitemlist.IsCurrentCellDirty)
            {
                gvcustomeitemlist.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void txtpono_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                gepodetails();

            }
        }

        public void gepodetails()
        {
            BO_ADD_CUSTOMEINVOICE objcus = new BO_ADD_CUSTOMEINVOICE();
            bal_add_customer balcus = new bal_add_customer();
            DataTable dt = new DataTable();
            dt = balcus.getpodetailsbypono("getpodetailsbypono", txtpono.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                gvcreatecustomeitemlist.DataSource = dt;
                Common.gridcolor2(gvcreatecustomeitemlist);
            }
        }

        private void ddlshipmode_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnadditemlist_Click(object sender, EventArgs e)
        {
            bal_add_customer bal = new bal_add_customer();
            BO_ADD_CUSTOMEINVOICE obj = new BO_ADD_CUSTOMEINVOICE();
            string _pcsbase = string.Empty;
            string __packtype = string.Empty;
            if (rbtcarton.Checked == true)
            {
                __packtype = rbtcarton.Text.ToUpper();
            }
            if (rbthanging.Checked == true)
            {
                __packtype = rbthanging.Text.ToUpper();
            }

            if(rbtordqty.Checked==true)
            {
                _pcsbase = rbtordqty.Text.ToUpper();
            }
            if (rbtcutqty.Checked == true)
            {
                _pcsbase = rbtcutqty.Text.ToUpper();
            }
            if (rbtpckqty.Checked == true)
            {
                _pcsbase = rbtpckqty.Text.ToUpper();
            }
            string _custometype = string.Empty;

            _custometype = "EXPORT CUSTOME";


            obj.Customeinvoiceno = 0;
            obj.Datetime = DateTime.Now;
            obj.Poid = Convert.ToInt32(LBLPOID.Text.Trim());
            obj.Styleorderitemid = Convert.ToInt32(LBLSTYLEORDERITEMID.Text.Trim());
            obj.Qty = Convert.ToInt32(txtcustomeqty.Text.Trim());
            obj.Percentage = Convert.ToDecimal(txtpercentage.Text.Trim());
            obj.Regid = Common.UserID;
            obj.Pcsbaseon = _pcsbase;
            obj.Isactive = true;
            obj.From1 = txtfrom.Text.Trim();
            obj.To1 = txtto.Text.Trim();
            obj.Ttlpack = Convert.ToInt32(txtttlpack.Text.Trim());
            obj.Gwpercrtn = Convert.ToDecimal(txttotalgw.Text.Trim());
            obj.Nwpercrtn= Convert.ToDecimal(txtttlnw.Text.Trim());
            obj.Packtype = __packtype.ToUpper();
            obj.Custometype = _custometype;
            

            try
            {
                bal.insert_customeitemlist("insert_customeitemlist", obj);
                GETCUSTOMEDETAILSBYZERO();
                txtpono.KeyDown+=txtpono_KeyDown;
                txtsellingprice.Text = "0";
                txtfrom.Text = ""; txtto.Text = "";
                txtpercentage.Text = "0";
                LBLPOID.Text = "0"; LBLSTYLEORDERITEMID.Text = "0";
                txtpcsperbox.Text = "0";
                txtttlpack.Text = "0";
                txtttlnw.Text = "0";
                txttotalgw.Text = "0";
                txtttlnw.Text = "0";
                txtttlpack.Text = "0";
                

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void GETCUSTOMEDETAILSBYZERO()
        {
            bal_add_customer bal = new bal_add_customer();
            BO_ADD_CUSTOMEINVOICE obj = new BO_ADD_CUSTOMEINVOICE();
            DataTable dt = new DataTable();
            dt = bal.GETCUSTOMEDETAILSBYZERO("GETCUSTOMEDETAILSBYZERO");
            gvcustomeitemlist.DataSource = dt;
            Common.gridcolor2(gvcustomeitemlist);
            
        }

        private void txtpcsperbox_TextChanged(object sender, EventArgs e)
        {
            Int32 _ctn = 0;
            _ctn = Convert.ToInt32(txtcustomeqty.Text) / Convert.ToInt32(txtpcsperbox.Text);
            txtfrom.Text = "1";
            txtto.Text = Convert.ToString(_ctn - 1);
            txtttlpack.Text = Convert.ToString(_ctn);

        }

        private void gvcreatecustomeitemlist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            Int32 _STYLEORDERITEMID = 0;
            _STYLEORDERITEMID = Convert.ToInt32(gvcreatecustomeitemlist["styleorderitemid", e.RowIndex].Value.ToString());
            LBLSTYLEORDERITEMID.Text = _STYLEORDERITEMID.ToString();

            Int32 _POID = 0;
            _POID = Convert.ToInt32(gvcreatecustomeitemlist["POID", e.RowIndex].Value.ToString());
            LBLPOID.Text = _POID.ToString();

            decimal _gw = decimal.Zero;
            _gw = Convert.ToDecimal(gvcreatecustomeitemlist["GW", e.RowIndex].Value.ToString());
            
            Int32 _pcs = 0;
            if (rbtordqty.Checked == true)
            {
                _pcs = Convert.ToInt32(gvcreatecustomeitemlist["ORDQTY", e.RowIndex].Value.ToString());
            }
            else if (rbtcutqty.Checked == true)
            {
                _pcs = Convert.ToInt32(gvcreatecustomeitemlist["CUTQTY", e.RowIndex].Value.ToString());
            }

            else if (rbtpckqty.Checked == true)
            {
                _pcs = Convert.ToInt32(gvcreatecustomeitemlist["SHIPQTY", e.RowIndex].Value.ToString());
            }
            txtcustomeqty.Text = _pcs.ToString();
            decimal _gmtvalue = decimal.Zero;
            _gmtvalue = Convert.ToDecimal(gvcreatecustomeitemlist["garmentvalue", e.RowIndex].Value.ToString());
            txtsellingprice.Text = _gmtvalue.ToString();

            lblsellingvalue.Text = _gmtvalue.ToString();
            txttotalgw.Text = _gw.ToString();
        }

        private void rbtordqty_CheckedChanged(object sender, EventArgs e)
        {
            //gvcreatecustomeitemlist_CellContentClick
            txtsellingprice.Text = "0"; 
            LBLSTYLEORDERITEMID.Text = "0";
            gepodetails();

        }

        private void rbtcutqty_CheckedChanged(object sender, EventArgs e)
        {
            txtsellingprice.Text = "0"; LBLSTYLEORDERITEMID.Text = "0"; gepodetails();
        }

        private void rbtpckqty_CheckedChanged(object sender, EventArgs e)
        {
            LBLSTYLEORDERITEMID.Text = "0";
            txtsellingprice.Text = "0";
            gepodetails();
        }

        private void txtpercentage_TextChanged(object sender, EventArgs e)
        {
            decimal _discount = decimal.Zero;
            decimal _finalamt = decimal.Zero;
            decimal sellvalue = decimal.Zero;
            sellvalue = Convert.ToDecimal(lblsellingvalue.Text.ToString());
            
            _discount = Convert.ToDecimal(100.00) - Convert.ToDecimal(txtpercentage.Text);
            _discount = _discount / 100;
            _finalamt = _discount * Convert.ToDecimal(sellvalue);
            _finalamt = decimal.Round(_finalamt, 2);
            txtsellingprice.Text = _finalamt.ToString();
            //txtAmtinword.Text = rs.changeCurrencyToWords(Convert.ToDouble(_finalamt)).ToUpper();

        }

        private void customeiteminvoicelist_Load(object sender, EventArgs e)
        {
            GETCUSTOMEDETAILSBYZERO();
            this.WindowState = FormWindowState.Maximized;
        }

        private void btnproceed_Click(object sender, EventArgs e)
        {
            ACCOUNT.customeinvoice c = new customeinvoice();
            this.Close();
            c.Show();
        }

        private void rbtexport_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
