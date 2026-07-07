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
    public partial class ShipmentDeleveryNoteForm : Form
    {
        public string _dono = string.Empty;
        public string _consigner = string.Empty;
        public string _fcyid = string.Empty;
        public string _fcyid1 = string.Empty;
        public string _invoiceno = string.Empty;
        public string _Doraisebaseon = string.Empty;
        public string _consignee = string.Empty;
        public ShipmentDeleveryNoteForm()
        {
            InitializeComponent();
        }

        private void btnClosed_Click(object sender, EventArgs e)
        {
            BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            if (Validation_Deleverynote().Equals(true))
            {


                objacc.Dono = Convert.ToInt32(LBLDONO.Text.Trim());
                objacc.Datetime = DateTime.Now;
                objacc.Invoiceno = 0;
                if (_invoiceno != "")
                {
                    objacc.Invoiceno = Convert.ToInt32(_invoiceno.Trim());
                }
                if (rbtroadbom.Checked == true)
                {
                    objacc.Waytype = rbtroadbom.Text.Trim().ToUpper();
                }
                if (rbtbomcontainer.Checked == true)
                {
                    objacc.Waytype = rbtbomcontainer.Text.Trim().ToUpper();
                }
                objacc.Towhom = txtbomtowhomfacy.Text.Trim();
                objacc.Drivername = txtbomdrivername.Text.Trim();
                objacc.Remark = txtremark.Text.Trim().ToUpper();
                objacc.Vehicleno = txtvehicleno.Text.Trim().ToUpper();
                objacc.Username = Common.Username1;
                objacc.Datetime = DateTime.Now;
                objacc.Fcyid = Convert.ToInt32(lblfcyid.Text.Trim());
                objacc.Fromfactoryname = txtconsigner.Text.Trim().ToUpper();
                objacc.Regid = Common.UserID;
                objacc.Remark = txtremark.Text.Trim().ToUpper();
                objacc.Doraisebaseon = _Doraisebaseon.ToUpper();


                balacc.Insert_ShpDo("Insert_ShpDo", objacc);

                balacc.UpdateShipmentlistitemdono("UpdateShipmentlistitemdono", objacc);
                MessageBox.Show("DELEVERY NOTE RAISE SUCCESSFULLLY....!");
                txtbomdrivername.Text = "";
                txtbomtowhomfacy.Text = "";
                txtremark.Text = "";
                txtvehicleno.Text = "";
                GvShipmentItemList.DataSource = null;
            }
        }

        private void ShipmentDeleveryNoteForm_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            txtconsigner.Text = _consigner.Trim().ToString();
            LBLDONO.Text = _dono.Trim().ToString();
            lblfcyid.Text = _fcyid.Trim().ToString();
            txtconsignee.Text = _consignee.Trim().ToUpper();
            lblfcyid_consignee.Text = _fcyid1.Trim();
            txtbomtowhomfacy.Text = _consignee.Trim().ToUpper();
            GetShipmentDeleveryDoItemListbyzero();
        }
        public void GetShipmentDeleveryDoItemListbyzero()
        {
            BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable(); GvShipmentItemList.DataSource = dt;

            dt = balacc.GetShipmentDeleveryDoItemListbyzero("GetShipmentDeleveryDoItemListbyzero", Common.UserID);
            if (dt.Rows.Count > 0)
            {
                GvShipmentItemList.DataSource = dt;
                Common.gridcolor2(GvShipmentItemList);

            }

        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            ACCOUNT.CreateDelno c = new ACCOUNT.CreateDelno();
            this.Close();
            c.Show();
        }

        private void chkdebiteno_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdebiteno.Checked == true)
            {
                pnldebitenote.Visible = true;
                txtconsignee.Focus();

            }
            else if (chkdebiteno.Checked == false)
            {
                pnldebitenote.Visible = false;
            }
        }

        public bool Validation_Deleverynote()
        {
            bool flage = true;
            if (LBLDONO.Text.Trim() == "" || LBLDONO.Text.Trim() == "0")
            {
                flage = false; MessageBox.Show("REQUIRED DO NO ..!");
            }
            if (txtbomdrivername.Text.Trim() == "" || txtbomdrivername.Text.Trim() == null)
            {
                flage = false; txtbomdrivername.Focus(); MessageBox.Show("REQUIRED DRIVER NAME..!");
            }
            if (txtbomtowhomfacy.Text.Trim() == "" || txtbomtowhomfacy.Text.Trim() == null)
            {
                flage = false; txtbomtowhomfacy.Focus(); MessageBox.Show("REQUIRED TO WHOME NAME..!");
            }
            if (txtvehicleno.Text.Trim() == "" || txtvehicleno.Text.Trim() == null)
            {
                flage = false; txtvehicleno.Focus(); MessageBox.Show("REQUIRED VEHICLE NO ..!");
            }

            if (txtremark.Text.Trim() == "" || txtremark.Text.Trim() == null)
            {
                flage = false; txtremark.Focus(); MessageBox.Show("REQUIRED DELEVERY NOTE REMARK ..!");
            }


            return flage;
        }

        public bool Validation_debitenote()
        {
            bool flage = true;
            if (txtdebitenoterem.Text.Trim() == "" || txtdebitenoterem.Text.Trim() == null)
            {
                flage = false; txtdebitenoterem.Focus(); MessageBox.Show("BLANK DEBITE NOTE REMARK NOT ALLOWED...!");
            }
            if (txtconsignee.Text.Trim() == "" || txtconsignee.Text.Trim() == null)
            {
                flage = false; txtconsignee.Focus(); MessageBox.Show("BLANK CONSIGNEE NOT ALLOWED...!");
            }
            return flage;
        }
        private void btndebitenote_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            string _subectline = string.Empty;
            if (Validation_debitenote().Equals(true))
            {

                _subectline = txt1.Text.Trim().ToUpper() + " " + txtconsignee.Text.Trim() + " " + txt2.Text.Trim().ToUpper();
                balacc.Insert_DebitenoteRaise_Shipment("Insert_DebitenoteRaise_Shipment", Convert.ToInt32(lblfcyid.Text.Trim()), Convert.ToInt32(lblfcyid_consignee.Text.Trim()), Common.UserID, _subectline, txtdebitenoterem.Text.Trim().ToUpper(), DateTime.Now.Year.ToString());
                //GetDebiteNoteNumberbydono
                DataTable getdebitenote = new DataTable();
                getdebitenote = balacc.GetDebiteNoteNumberbydono("GetDebiteNoteNumberbydono");
                Int32 _debiteid = 0;
                _debiteid = Convert.ToInt32(getdebitenote.Rows[0][0].ToString());

                balacc.UpdateDebiteNoteNumberbydono("UpdateDebiteNoteNumberbydono", _debiteid, Convert.ToInt32(LBLDONO.Text.Trim()));

                MessageBox.Show(_debiteid + " DEBITE NOTE GENERATE SUCCESSFULLY....!");
                txtdebitenoterem.Text = "";
                this.Close();
                //Insert_DebitenoteRaise_Shipment
            }
        }
    }
}
