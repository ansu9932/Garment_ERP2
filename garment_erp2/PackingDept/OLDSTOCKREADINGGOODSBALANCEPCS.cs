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
    public partial class OLDSTOCKREADINGGOODSBALANCEPCS : Form
    {
        public OLDSTOCKREADINGGOODSBALANCEPCS()
        {
            InitializeComponent();

            gvsizebreakdown.ColumnCount = 2;
            gvsizebreakdown.Columns[0].HeaderText = "SIZE";
            gvsizebreakdown.Columns[1].HeaderText = "PCS";

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void OLDSTOCKREADINGGOODSBALANCEPCS_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal;
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            gvsizebreakdown.Rows.Clear();
            gvsizebreakdown.ColumnCount = 2;
            gvsizebreakdown.Columns[0].HeaderText = "SIZE";
            gvsizebreakdown.Columns[1].HeaderText = "PCS";

            gvsizebreakdown.Rows.Add(Convert.ToInt32(textBox5.Text.Trim()));
        }
        public void Bind_Grid()
        {
            lblpomsg.Text = "";
            dataGridView1.DataSource = null;
            App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            var getdetails = (from x in context.PACKEDGOODSBALANCEPCS_OLDSTOCKs
                              where x.cartonno == Convert.ToString(txtctnno.Text.Trim())
                              select new
                              {
                                  x.cartonno,
                                  x.size,
                                  x.qty,
                                  x.etfno,
                                  x.color,
                                  x.pono
                              });
            if (getdetails.Count() > 0)
            {
                dataGridView1.DataSource = getdetails;
                Common.gridcolor2(dataGridView1);
                lblpomsg.Text = "CTN NO :" + txtctnno.Text + " Details ::";
            }

        }
        public void GetETFNOAndColorbypono()
        {
            App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
            var getdetails = (from x in context.generatepos
                              join x2 in context.poplandetails
                              on x.hitid equals x2.hitid
                              join x3 in context.styleorderitemdetails
                              on x2.bookitemid equals x3.styleorderitemid
                              where x.pono == txtpono.Text.Trim()
                              select new
                              {
                                  x.pono,
                                  x3.etfno,
                                  x3.color,
                                  x3.garmentvalue,
                                  x3.buyerstyleno
                              });
            if (getdetails.Count() > 0)
            {
                lblgmtvalue.Text = "0";
                txtetfno.Text = getdetails.Single().etfno.ToUpper();
                txtcolor.Text = getdetails.Single().color.ToUpper();
                lblgmtvalue.Text = getdetails.Single().garmentvalue.Value.ToString();
                TXTSTYLENO.Text =  getdetails.Single().buyerstyleno.ToString();
                gvpowiseetfnoandcolor.DataSource = getdetails;
                Common.gridcolor2(gvpowiseetfnoandcolor);
            }

        }
        public bool Validation_Oldstock()
        {
            bool _flage = true;
            if (txtstkrate.Text == "")
            {
                txtstkrate.Text = "0";
                MessageBox.Show("REQUIRED STK RATE...");
                txtstkrate.Focus();
                _flage = false;

            }
            if (txtctnno.Text == "")
            {
                MessageBox.Show("REQUIRED CARTON NO...");
                txtctnno.Focus();
                _flage = false;

            }
            if (txtcolor.Text == "")
            {
                MessageBox.Show("REQUIRED COLOR...");
                txtcolor.Focus();
                _flage = false;

            }
            return _flage;
        }
        private void btnReadyToShipQty_Click(object sender, EventArgs e)
        {
            string _size = string.Empty;
            decimal _qty = decimal.Zero;
            if (Validation_Oldstock().Equals(true))
            {

                foreach (DataGridViewRow dr in gvsizebreakdown.Rows)
                {
                    _size = dr.Cells[0].Value.ToString();
                    _qty = Convert.ToDecimal(dr.Cells[1].Value.ToString());

                    App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
                    App_Code.PACKEDGOODSBALANCEPCS_OLDSTOCK a = new App_Code.PACKEDGOODSBALANCEPCS_OLDSTOCK()
                    {
                        cartonno = txtctnno.Text.Trim(),
                        color = txtcolor.Text.Trim(),
                        datetime = DateTime.Now,
                        etfno = txtetfno.Text.Trim(),
                        isactive = true,
                        lotremark = ddllotremark.Text.Trim(),
                        pono = txtpono.Text.Trim(),
                        regid = Common.UserID,
                        stkrate = Convert.ToDecimal(txtstkrate.Text.Trim()),
                        qty = Convert.ToInt32(_qty),
                        size = _size.ToUpper(),
                        pocontrolchartid = 0,
                        rdygoodsdate = Convert.ToDateTime(dtprdygoodsdate.Text.Trim()),
                    };
                    context.PACKEDGOODSBALANCEPCS_OLDSTOCKs.InsertOnSubmit(a);
                    context.SubmitChanges();
                }
                Bind_Grid();
                txtetfno.Text = "";
                txtcolor.Text = "";
                TXTSTYLENO.Text = "";
                txtstkrate.Text = "";
                txtpono.Text = "";
            }


        }

        private void gvpowiseetfnoandcolor_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            txtetfno.Text = Convert.ToString(gvpowiseetfnoandcolor["ETFNO", e.RowIndex].Value.ToString());
            txtcolor.Text = Convert.ToString(gvpowiseetfnoandcolor["COLOR", e.RowIndex].Value.ToString());
            TXTSTYLENO.Text = Convert.ToString(gvpowiseetfnoandcolor["buyerstyleno", e.RowIndex].Value.ToString());
        }

        private void gvpowiseetfnoandcolor_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtetfno.Text = Convert.ToString(gvpowiseetfnoandcolor["ETFNO", e.RowIndex].Value.ToString());
            txtcolor.Text = Convert.ToString(gvpowiseetfnoandcolor["COLOR", e.RowIndex].Value.ToString());
            TXTSTYLENO.Text = Convert.ToString(gvpowiseetfnoandcolor["buyerstyleno", e.RowIndex].Value.ToString());
        }

        private void txtctnno_LostFocus(object sender, EventArgs e)
        {


        }

        private void txtpono_Leave(object sender, EventArgs e)
        {
            GetETFNOAndColorbypono();
        }

        private void txtctnno_Leave(object sender, EventArgs e)
        {
            Bind_Grid();
        }
    }
}
