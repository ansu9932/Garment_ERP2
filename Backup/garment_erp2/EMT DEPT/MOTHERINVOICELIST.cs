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
    public partial class MOTHERINVOICELIST : Form
    {
        public MOTHERINVOICELIST()
        {
            InitializeComponent();
        }

        private void MOTHERINVOICELIST_Load(object sender, EventArgs e)
        {
            BIND_MOTHERINVOICELIST();
            this.WindowState = FormWindowState.Maximized;
        }

        private void BIND_MOTHERINVOICELIST()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            //dt = balacc.GETVERIFIEDEMTGOODS("GOODSDELEVERTOTM");
            dt = balacc.GETVERIFIEDEMTGOODS("GOODSDELEVERTOTM_montherinvoice");
            dt1 = balacc.GETVERIFIEDEMTGOODS("GOODSDELEVERTOTM_montherinvoice1");
            DataTable dttotalinvoicesummary = balacc.GETVERIFIEDEMTGOODS("totalvaluebyinvoicenoCNT");
            if (dt.Rows.Count > 0)
            {
                dataGridView2.DataSource = dt1;
                Common.gridcolor2(dataGridView2);
                GVDEL.DataSource = dt;
                Common.gridcolor2(GVDEL);

                //DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();
                //GVDEL.Columns.Add(btn11);
                //btn11.HeaderText = "DETAILS";
                //btn11.Text = "VIEW";
                //btn11.Name = "BTNVIEW";
                //btn11.Width = 100;
                //btn11.UseColumnTextForButtonValue = true;

                GVINVOICETOTAL.DataSource = dttotalinvoicesummary;
                Common.gridcolor2(GVINVOICETOTAL);

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            BIND_MOTHERINVOICELIST();
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            emtreportmenu E = new emtreportmenu();
            this.Close(); E.Show();
        }

        private void txtinvoiceno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                GVDEL.Columns.Clear();
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                //dt = balacc.GETVERIFIEDEMTGOODS("GOODSDELEVERTOTM");
                dt = balacc.GOODSDELEVERTOTMBYSTYLENAME("getmontherinvoicelistbyinvoiceno", txtinvoiceno.Text.Trim());
                DataTable dtSUMMARY = new DataTable();
                dtSUMMARY = balacc.GOODSDELEVERTOTMBYSTYLENAME("getmontherinvoicelistbyinvoiceno_summary", txtinvoiceno.Text.Trim());

                DataTable dt1 = new DataTable();
                dt1 = balacc.GOODSDELEVERTOTMBYSTYLENAME("getmontherinvoicelistbyinvoiceno1", txtinvoiceno.Text.Trim());

                if (dt.Rows.Count > 0)
                {
                    GVDEL.DataSource = dt;
                    Common.gridcolor2(GVDEL);
                    GVINVOICETOTAL.DataSource = dtSUMMARY;
                    Common.gridcolor2(GVINVOICETOTAL);

                    dataGridView2.DataSource = dt1;
                    Common.gridcolor2(dataGridView2);

                    //DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();
                    //GVDEL.Columns.Add(btn11);
                    //btn11.HeaderText = "DETAILS";
                    //btn11.Text = "VIEW";
                    //btn11.Name = "BTNVIEW";
                    //btn11.Width = 100;
                    //btn11.UseColumnTextForButtonValue = true;

                }

            }
        }

        private void txtlinecode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                GVDEL.Columns.Clear();
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                //dt = balacc.GETVERIFIEDEMTGOODS("GOODSDELEVERTOTM");
                dt = balacc.GOODSDELEVERTOTMBYSTYLENAME("getmontherinvoicelistbystylename", txtlinecode.Text.Trim());
                DataTable dtSUMMARY = new DataTable();
                dtSUMMARY = balacc.GOODSDELEVERTOTMBYSTYLENAME("getmontherinvoicelistbystylename_summary", txtlinecode.Text.Trim());

                if (dt.Rows.Count > 0)
                {
                    GVDEL.DataSource = dt;
                    Common.gridcolor2(GVDEL);
                    GVINVOICETOTAL.DataSource = dtSUMMARY;
                    Common.gridcolor2(GVINVOICETOTAL);

                    //DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();
                    //GVDEL.Columns.Add(btn11);
                    //btn11.HeaderText = "DETAILS";
                    //btn11.Text = "VIEW";
                    //btn11.Name = "BTNVIEW";
                    //btn11.Width = 100;
                    //btn11.UseColumnTextForButtonValue = true;

                }

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            GVDEL.Columns.Clear();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            DataTable dtsumm = new DataTable();
            GVDEL.DataSource = dt;
            string _FROM = Convert.ToDateTime(dtpfrom.Text.Trim()).ToString("dd/MMM/yyyy");
            string _To = Convert.ToDateTime(dtpto.Text.Trim()).ToString("dd/MMM/yyyy");
            dt = balacc.emtonthewaylistBYfromandto("getmontherinvoicelistbyfromandtolist", _FROM, _To);
            GVDEL.DataSource = dt;
            DataTable dtsummarychart = new DataTable();
            dtsummarychart = balacc.emtonthewaylistBYfromandto("getmontherinvoicelistbyfromandto_summary", _FROM, _To);
            if (dtsummarychart.Rows.Count > 0)
            {
                GVINVOICETOTAL.DataSource = dtsummarychart;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GVDEL.Columns.Clear(); BIND_MOTHERINVOICELIST();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void chktally_CheckedChanged(object sender, EventArgs e)
        {
            if (chktally.Checked == true)
            {
                panel3.Visible = true;
                panel3.Enabled = true;
                txttallyno.TabIndex = 1;
                dtptaillydate.TabIndex = 2; btnupdatetailly.TabIndex = 3;

            }
            else if (chktally.Checked == false)
            {
                panel3.Visible = false;
                panel3.Enabled = false;
            }
        }

        private void btnupdatetailly_Click(object sender, EventArgs e)
        {

            GVDEL.Columns.Clear();

            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            if (txttallyno.Text == "") { txttallyno.Text = "0"; }
            if (txttallyno.Text != "0")
            {
                dt = balacc.taillyupdatebymontherinvoice("taillyupdatebymontherinvoice", Convert.ToDateTime(dtptaillydate.Text.Trim()).ToString("dd/MMM/yyyy"), txttallyno.Text.Trim(), Common.Username1, txtinvoiceno.Text.Trim(), txttallyamtgbp.Text.Trim());
                decimal _ttlamt = decimal.Zero;
                Int32 _ttlpcs = 0;
                foreach (DataGridViewRow dr in GVINVOICETOTAL.Rows)
                {
                    _ttlpcs = Convert.ToInt32(dr.Cells[0].Value.ToString());
                    _ttlamt = Convert.ToDecimal(dr.Cells[1].Value.ToString());
                }

                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                var checkinvoiceno = (from x in context.accountinvoicegenerateds
                                      where x.invoiceno == Convert.ToInt32(txtinvoiceno.Text.Trim())
                                      select x).ToList();
                if (checkinvoiceno.Count() == 0)
                {
                    App_Code.accountinvoicegenerated acc = new garment_erp2.App_Code.accountinvoicegenerated()
                    {
                        datetime = DateTime.Now,
                        finaltotalamt = _ttlamt,
                        totalamt = _ttlamt,
                        totalpcs = _ttlpcs,
                        invoiceno = Convert.ToInt32(txtinvoiceno.Text.Trim()),

                    };
                    context.accountinvoicegenerateds.InsertOnSubmit(acc);
                    context.SubmitChanges();
                }
                BIND_MOTHERINVOICELIST();
                chktally.Checked = false;
            }
            else
            {
                MessageBox.Show("BLANK TALLY NO NOT ALLOWED...!"); txttallyno.Focus();
            }
        }

        private void chktally_KeyDown(object sender, KeyEventArgs e)
        {

        }
    }
}
