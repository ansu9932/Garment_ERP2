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

    public partial class BarocdePacking : Form
    {
        public string _Invoiceno = string.Empty;
        public BarocdePacking()
        {
            InitializeComponent();
        }

        private void BarocdePacking_Load(object sender, EventArgs e)
        {
            txtinvoiceno.Text = _Invoiceno.Trim().ToString();
            txtbarcodescanning.Text = ""; txtbarcodescanning.Focus();
            txtbarcodescanning.Focus();
            if (txtinvoiceno.Text == "")
            { txtinvoiceno.Text = "0"; }
            getinvoicelist(Convert.ToInt32(txtinvoiceno.Text));
            this.WindowState = FormWindowState.Maximized;
        }

        private void getinvoicelist(int _Invoiceno)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable(); dataGridView1.DataSource = dt;

            dt = bal.GetINVOICELISTBYINVOICENO("GetINVOICELISTBYINVOICENO1", Convert.ToInt32(_Invoiceno));

            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
                Common.gridcolor2(dataGridView1);
                dataGridView1.Columns["POID"].Width = 50;
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            }

        }
        public void getbarcodedata(string _barcode)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            if (txtinvoiceno.Text != "")
            {

                if (_barcode != "")
                {
                    if (_barcode.Length == 13)
                    {
                        dt = bal.GetBarcodeListBYINVOICENO1("GetBarcodeListBYINVOICENO1", Convert.ToString(_barcode.Trim()));

                        if (dt.Rows.Count > 0)
                        {

                            bal.UPDATELOADINGDATEBYINVOICEANDBARCODE1("UPDATELOADINGDATEBYINVOICEANDBARCODE1", Convert.ToString(_barcode.Trim()));
                            getinvoicelist(Convert.ToInt32(txtinvoiceno.Text.Trim()));
                            txtbarcodescanning.Text = ""; txtbarcodescanning.Focus();
                            GvLoginDate.DataSource = dt;
                            Common.gridcolor2(GvLoginDate);
                            GvLoginDate.Columns["size"].Width = 250;
                            GvLoginDate.Columns["BUYERSTYLENO"].Width = 200;
                            GvLoginDate.Columns["COLOR"].Width = 200;
                            GvLoginDate.Columns["CRTN/HANGING"].Width = 100;
                            GvLoginDate.Columns["BAROCDE"].Width = 100;

                            GvLoginDate.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                            GvLoginDate.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                        }
                    }
                }

            }
            else { MessageBox.Show("PLEASE MENTION INVOICE NO"); }


        }
        public void getbarcodedata_bUYERBARCODE(string _barcode)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            if (txtinvoiceno.Text != "")
            {

                if (_barcode != "")
                {
                    dt = bal.GetBarcodeListBYINVOICENO_Buyerbarcode("GetBarcodeListBYINVOICENO_Buyerbarcode", Convert.ToInt32(txtinvoiceno.Text.Trim()), Convert.ToString(_barcode.Trim()));

                    if (dt.Rows.Count > 0)
                    {

                        bal.UPDATELOADINGDATEBYINVOICEANDBARCODE_Buyerbarcode("UPDATELOADINGDATEBYINVOICEANDBARCODE_Buyerbarcode", Convert.ToInt32(txtinvoiceno.Text.Trim()), Convert.ToString(_barcode.Trim()));
                        getinvoicelist(Convert.ToInt32(txtinvoiceno.Text));
                        txtbarcodescanning.Text = ""; txtbarcodescanning.Focus();
                        GvLoginDate.DataSource = dt;
                        Common.gridcolor2(GvLoginDate);
                        GvLoginDate.Columns["size"].Width = 250;
                        GvLoginDate.Columns["BUYERSTYLENO"].Width = 200;
                        GvLoginDate.Columns["COLOR"].Width = 200;
                        GvLoginDate.Columns["CRTN/HANGING"].Width = 100;
                        GvLoginDate.Columns["BAROCDE"].Width = 100;

                    }
                }

            }
            else { MessageBox.Show("PLEASE MENTION INVOICE NO"); }


        }
        private void txtbarcodescanning_TextChanged(object sender, EventArgs e)
        {
            //if (chkBuyerBarcode.Checked == false)
            //{
            //    getbarcodedata(txtbarcodescanning.Text.Trim());
            //}
            //else if (chkBuyerBarcode.Checked == true)
            //{
            //    getbarcodedata_bUYERBARCODE(txtbarcodescanning.Text.Trim());
            //}
            if (txtbarcodescanning.Text.Length == 13)
            {
                getbarcodedata(txtbarcodescanning.Text.Trim());
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            PackingDept.readytoloading a = new readytoloading();
            a.Show();
            this.Close();
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GvLoginDate_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            getinvoicelist(Convert.ToInt32(txtinvoiceno.Text));

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            //loading print 
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();

            dt = bal.GetINVOICELISTBYINVOICENO("LoadingPrintGetINVOICELISTBYINVOICENO", Convert.ToInt32(txtinvoiceno.Text.Trim()));

            if (dt.Rows.Count > 0)
            {

                rptViewer rpt = new rptViewer();
                rpt.View_Report_PONO("LoadingPrint", "", dt, "L");
                rpt.Show();
            }
        }

        private void chkBuyerBarcode_CheckedChanged(object sender, EventArgs e)
        {
            if (chkBuyerBarcode.Checked == true)
            {
                lblbarocde.Text = "BUYER BARCODE.....";
            }
            else if (chkBuyerBarcode.Checked == false)
            {
                lblbarocde.Text = "BARCODE........";
            }
        }

        private void txtbarcodescanning_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (txtbarcodescanning.Text.Length == 13)
            {
                getbarcodedata(txtbarcodescanning.Text.Trim());
            }
        }

        private void txtbarcodescanning_KeyUp(object sender, KeyEventArgs e)
        {
            if (txtbarcodescanning.Text.Length == 13)
            {
                getbarcodedata(txtbarcodescanning.Text.Trim());
            }
        }

        private void btninvoicedonumber_Click(object sender, EventArgs e)
        {

            BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            objacc.Towhom = txtdrivername.Text.Trim().ToUpper();
            if (rbtroad.Checked == true)
            {
                objacc.Waytype = "ROAD";
            }
            if (rbtcontainer.Checked == true)
            {
                objacc.Waytype = "CONTAINER";
            }
            objacc.Remark = txtremark1.Text.Trim().ToUpper();
            objacc.BRANDNAME = "FARAH";
            objacc.Fcyid = Convert.ToInt32(Common.fcyid);
            objacc.Regid = Common.UserID;
            objacc.Datetime = DateTime.Now;
            objacc.Invoicepattern = txtinvoiceno.Text.Trim();
            DataTable dt = new DataTable();
            try
            {
                dt = balacc.insertinvoicedonumber("insertinvoicedonumber", objacc);
                foreach (DataGridViewRow dr in dataGridView1.Rows)
                {
                    balacc.updateinvoicenodono("updateinvoicenodono", Convert.ToInt32(dr.Cells["poid"].Value.ToString()), Convert.ToInt32(dt.Rows[0][0].ToString()));

                }
                txtremark1.Text = "";
                txtdrivername.Text = "";
                DataTable dtprint = new DataTable();
                dtprint = balacc.getinvoicedonumberprintbydono("getinvoicedonumberprintbydono", Convert.ToInt32(dt.Rows[0][0].ToString()));
                if (dtprint.Rows.Count > 0)
                {

                    //rptViewer r = new rptViewer();
                    //r.View_Report_PONO_ACCOUNT("invoicedeliveryreport - Copy", "", dtprint, "L");
                    //r.Show();
                    MessageBox.Show("DO RAISED SUCCESSFULLY - TO BE REQUIRED FOR AN APPROVAL FOR EXPORT DEPARTMENT ");
                    PNLDONUMBER.Visible = false;
                }

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void btnRaiseDono_Click(object sender, EventArgs e)
        {
            if (PNLDONUMBER.Visible == true)
            {
                PNLDONUMBER.Visible = false;
            }
            else if (PNLDONUMBER.Visible == false)
            {
                PNLDONUMBER.Visible = true;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //loading print 
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();

            dt = bal.GetINVOICELISTBYINVOICENO("LoadingPrintGetINVOICELISTBYINVOICENO", Convert.ToInt32(txtinvoiceno.Text.Trim()));

            if (dt.Rows.Count > 0)
            {

                rptViewer rpt = new rptViewer();
                rpt.View_Report_PONO("LoadingPrint1", "", dt, "L");
                rpt.Show();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
