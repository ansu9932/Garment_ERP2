using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;


namespace garment_erp2.TRIMS
{
    public partial class updategrvdetails : Form
    {
        public updategrvdetails()
        {
            InitializeComponent();
        }

        private void txtsearchlpono_TextChanged(object sender, EventArgs e)
        {
            if (txtsearchlpono.Text != "")
            {
                txtlocation.Text = ""; txtdeleverynote.Text = "";
                bind_grvlistbyinvoice((txtsearchlpono.Text));

            }
            else
            {
                MessageBox.Show("INVOICE DETAIL NOT FOUND!", "INFORMATION", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtsearchlpono.Text = ""; txtsearchlpono.Focus();
            }
        }



        private void bind_grvlistbyinvoice(string _invoiceno)
        {
            DataTable dt1 = new DataTable();
            BAL_booking bal = new BAL_booking();
            gvtrimsgrvdetails.DataSource = null;
            dt1 = bal.getpodetailsbydeleverywise1("getgrvdetailsbyinvoiceno", (_invoiceno));
            if (dt1.Rows.Count > 0)
            {
                gvtrimsgrvdetails.DataSource = dt1;
                txtdeleverynote.Text = dt1.Rows[0]["deleverynotedate"].ToString();
                txtlocation.Text = dt1.Rows[0]["location"].ToString();
            }
            //dtmain = dt1;
        }


        private void btnsearchlpono_Click(object sender, EventArgs e)
        {
            if (txtsearchlpono.Text != "")
            {
                txtlocation.Text = ""; txtdeleverynote.Text = "";
                bind_grvlistbyinvoice((txtsearchlpono.Text));

            }
            else
            {
                MessageBox.Show("INVOICE DETAIL NOT FOUND!", "INFORMATION", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtsearchlpono.Text = ""; txtsearchlpono.Focus();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtsearchlpono.Text = ""; gvtrimsgrvdetails.DataSource = null;
            txtdeleverynote.Text = ""; txtlocation.Text = "";
        }

        private void btnupdategrn_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            //UPDATE grv
            decimal _receivedqty = decimal.Zero;
            string _invoiceno = string.Empty;
            string _deleveryno = string.Empty;
            string _location = string.Empty;
            Int32 _grvitemid = 0;
            decimal _unitprice = decimal.Zero;
            decimal _totaltrimsamt = decimal.Zero;
            string _currencyname = string.Empty;
            Int32 _sizeqty = 0;
            string _unitinqty = string.Empty;

            if (DialogResult.Yes == MessageBox.Show(" DO YOU WANT TO UPDATE GRV NO ?,?", "UPDATE GRV", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                foreach (DataGridViewRow dr in gvtrimsgrvdetails.Rows)
                {
                    if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                    {

                        _grvitemid = Convert.ToInt32(dr.Cells["grvitemid"].Value.ToString());

                        if (_grvitemid > 0)
                        {
                            _grvitemid = Convert.ToInt32(dr.Cells["grvitemid"].Value.ToString());
                             
                            _receivedqty = Convert.ToDecimal(dr.Cells["receivedqty"].Value.ToString());
                            _invoiceno = (dr.Cells["invoiceno"].Value.ToString());
                            _location = (dr.Cells["location"].Value.ToString());
                            _deleveryno = (dr.Cells["deleverynotedate"].Value.ToString());
                            _unitprice = Convert.ToDecimal(dr.Cells["unitinprice"].Value.ToString());
                            _totaltrimsamt = Convert.ToDecimal(dr.Cells["totalamt"].Value.ToString());
                            _currencyname = (dr.Cells["currencyname"].Value.ToString());
                            //_sizeqty = Convert.ToInt32(dr.Cells["sizeqty"].Value.ToString());
                            _unitinqty = (dr.Cells["unitinqty"].Value.ToString());


                            var getdetailbyid = (from x in context.trimsgoodsreceiveditemdetails
                                                 where x.grvitemid == _grvitemid
                                                 select x).ToList();
                            if (getdetailbyid.Count() > 0)
                            {
                                foreach (trimsgoodsreceiveditemdetail bitem in getdetailbyid)
                                {
                                    bitem.receivedqty = _receivedqty;
                                    bitem.invoiceno = _invoiceno.ToUpper();
                                    //bitem.sizeqty = _sizeqty;
                                    bitem.unitinprice = _unitprice;
                                    bitem.totalamt = Convert.ToDecimal(_unitprice) * Convert.ToDecimal(_receivedqty);
                                    bitem.unitinqty = _unitinqty;
                                    bitem.acutalreceivedqty = _receivedqty;
                                    context.SubmitChanges();

                                }
                                try
                                {
                                    context.SubmitChanges();


                                }
                                catch (Exception e1)
                                {
                                    Console.WriteLine(e1);
                                }
                            }

                            var getdetailbyid1 = (from x in context.trimsgoodreceiveddetails
                                                  where x.invoiceno == txtsearchlpono.Text.Trim().ToString()
                                                  select x).ToList();

                            foreach (trimsgoodreceiveddetail b in getdetailbyid1)
                            {
                                b.invoiceno = txtsearchlpono.Text.Trim().ToString();
                                b.deleverynotedate = txtdeleverynote.Text.Trim().ToString().ToUpper();
                                b.location = txtlocation.Text.Trim().ToUpper();
                                context.SubmitChanges();


                            }
                            try
                            {
                                context.SubmitChanges();


                            }
                            catch (Exception e1)
                            {
                                Console.WriteLine(e1);
                            }



                        }
                    }
                }
                MessageBox.Show("UPDATE DATA SUCCESSFULY", "update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                bind_grvlistbyinvoice(txtsearchlpono.Text);
                Clear_Grid_Check();
            }
        }

        private bool CheckRow(DataGridViewRow row)
        {
            foreach (DataGridViewCell cell in row.Cells)
            {
                if (cell.Value == null || cell.Value.ToString() == string.Empty)
                {
                    return false;
                }
            }
            return true;
        }
        private void Clear_Grid_Check()
        {
            foreach (DataGridViewRow dr in gvtrimsgrvdetails.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    dr.Cells[0].Value = null;
                }
            }
        }
        private void updategrvdetails_Load(object sender, EventArgs e)
        {
            txtsearchlpono.Focus();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvtrimsgrvdetails.Rows)
            {

                dr.Cells[0].Value = true;

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvtrimsgrvdetails.Rows)
            {

                dr.Cells[0].Value = false;

            }
        }
    }
}
