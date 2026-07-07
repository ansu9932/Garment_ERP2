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
    public partial class GVDELEVERTPM : Form
    {
        bal_add_accountinvoice balacc = new bal_add_accountinvoice();
        public GVDELEVERTPM()
        {
            InitializeComponent();
        }

        private void goodsdelevertotpm_Load(object sender, EventArgs e)
        {
            GOODSDELEVERTOTM();
            bind_summary();


        }
        private void bind_summary()
        {
            //balacc = new bal_add_accountinvoice();
            //DataTable dt = new DataTable();
            //dt = balacc.GETVERIFIEDEMTGOODS("BALSTOCKREPORTSUMMARY");
            //if (dt.Rows.Count > 0)
            //{
            //    gvsummary.DataSource = dt;
            //    Common.gridcolor2(gvsummary);

            //}
        }

        private void GOODSDELEVERTOTM()
        {
            if (rbtmontherinvoice.Checked == true)
            {
                LBLNAME.Text = "MOTHER - > CHILED INVOICE RELATION SHIP SUMMARY ::";

                balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                //dt = balacc.GETVERIFIEDEMTGOODS("GOODSDELEVERTOTM");
                dt = balacc.GETVERIFIEDEMTGOODS("GOODSDELEVERTOTM_montherinvoice");
                DataTable dttotalinvoicesummary = balacc.GETVERIFIEDEMTGOODS("totalvaluebyinvoiceno");
                if (dt.Rows.Count > 0)
                {
                    GVDEL.DataSource = dt;
                    Common.gridcolor2(GVDEL);

                    DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();
                    GVDEL.Columns.Add(btn11);
                    btn11.HeaderText = "DETAILS";
                    btn11.Text = "VIEW";
                    btn11.Name = "BTNVIEW";
                    btn11.Width = 100;
                    btn11.UseColumnTextForButtonValue = true;

                    GVINVOICETOTAL.DataSource = dttotalinvoicesummary;
                    Common.gridcolor2(GVINVOICETOTAL);

                }

            }
            else if (rbtchildinvoice.Checked == true)
            {
                LBLNAME.Text = "CHILD INVOICE SUMMARY LIST ::";
                balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                //dt = balacc.GETVERIFIEDEMTGOODS("GOODSDELEVERTOTM");
                dt = balacc.GETVERIFIEDEMTGOODS("CHILDINVOICELIST");
                DataTable dttotalinvoicesummary = balacc.GETVERIFIEDEMTGOODS("CHILDINVOICELIST_SUMMARY");
                //DataTable dttotalinvoicesummary1 = balacc.GETVERIFIEDEMTGOODS("CHILDINVOICELIST_SUMMARY");
                if (dt.Rows.Count > 0)
                {
                    GVDEL.DataSource = dt;
                    Common.gridcolor2(GVDEL);

                    DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();
                    GVDEL.Columns.Add(btn11);
                    btn11.HeaderText = "DETAILS";
                    btn11.Text = "VIEW";
                    btn11.Name = "BTNVIEW";
                    btn11.Width = 100;
                    btn11.UseColumnTextForButtonValue = true;

                    GVINVOICETOTAL.DataSource = dttotalinvoicesummary;
                    Common.gridcolor2(GVINVOICETOTAL);

                    //GVINVOICESUMMARY.DataSource = dttotalinvoicesummary1;
                    //Common.gridcolor2(GVINVOICESUMMARY);
                }
            }
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            emtreportmenu E = new emtreportmenu();
            this.Close(); E.Show();
        }

        private void gvverfiedbyemt_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvsummary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVDEL_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (rbtmontherinvoice.Checked == true)
            {
                LBLNAME.Text = "[ MOTHER -- > CHILED ] INVOICE RELATION SHIP SUMMARY ::";


                if (e.ColumnIndex == GVDEL.Columns["BTNVIEW"].Index && e.RowIndex >= 0)
                {
                    string _STYLENAME = GVDEL["stylename", e.RowIndex].Value.ToString().Trim();
                    string _INVOICENO = GVDEL["INVOICENO", e.RowIndex].Value.ToString().Trim();
                    balacc = new bal_add_accountinvoice();
                    DataTable dt = new DataTable();
                    dt = balacc.searchGOODSDELEVERTOTM_montherinvoice("searchGOODSDELEVERTOTM_montherinvoice", _STYLENAME, _INVOICENO);
                    DataTable dtSUMMARY = new DataTable();
                    dtSUMMARY = balacc.searchGOODSDELEVERTOTM_montherinvoice("searchGOODSDELEVERTOTM_montherinvoice_SUMMARY", _STYLENAME, _INVOICENO);
                    if (dt.Rows.Count > 0)
                    {
                        dataGridView1.DataSource = dt;
                        Common.gridcolor2(dataGridView1);
                        GVMOTHERANDCHILDRELATIONSHIP.DataSource = dtSUMMARY;
                        Common.gridcolor2(GVMOTHERANDCHILDRELATIONSHIP);
                        PNLVIEW.Visible = true;
                    }
                }
            }
            else if (rbtchildinvoice.Checked == true)
            {
                LBLNAME.Text = " CHILD INVOICE SUMMARY LIST :: ";

                if (e.ColumnIndex == GVDEL.Columns["BTNVIEW"].Index && e.RowIndex >= 0)
                {

                    string _INVOICENO = GVDEL["INVOICENO", e.RowIndex].Value.ToString().Trim();
                    balacc = new bal_add_accountinvoice();
                    DataTable dt = new DataTable();
                    dt = balacc.searchGOODSDELEVERTOTM_CHILDinvoice("searchGOODSDELEVERTOTM_CHILDinvoice", _INVOICENO);
                    DataTable dtSUMMARY = new DataTable();
                    dtSUMMARY = balacc.searchGOODSDELEVERTOTM_CHILDinvoice("CHILDINVOICESUMMARYBYTMINVOICENO", _INVOICENO);
                    //dtSUMMARY = balacc.searchGOODSDELEVERTOTM_montherinvoice("searchGOODSDELEVERTOTM_montherinvoice_SUMMARY", _STYLENAME, _INVOICENO);

                    if (dt.Rows.Count > 0)
                    {
                        dataGridView1.DataSource = dt;
                        Common.gridcolor2(dataGridView1);
                        GVMOTHERANDCHILDRELATIONSHIP.DataSource = dtSUMMARY;
                        Common.gridcolor2(GVMOTHERANDCHILDRELATIONSHIP);
                        // PNLVIEW.Visible = true;

                    }

                }
            }
        }

        private void GVDEL_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        //private void GVDEL_DefaultValuesNeeded(object sender,
        //                                  DataGridViewRowEventArgs e)
        //{
        // This is not working as I explain below
        //  e.Row.Cells["TxtVAT"].Value = "0.0";
        //      }

        /*private void GVDEL_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                if (e.ColumnIndex == 1 && dataGridView1[1, e.RowIndex].Value.ToString() != "")
                    dataGridView1[2, e.RowIndex].ReadOnly = false;
                else
                    dataGridView1[2, e.RowIndex].ReadOnly = true;
            }
        }*/



        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < dataGridView1.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(dataGridView1.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            tlblPriceTotal.Text = "Sum: " + sumNumbers.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PNLVIEW.Visible = false;
        }

        private void txtinvoiceno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (rbtmontherinvoice.Checked == true)
                {
                    GVDEL.Columns.Clear();
                    balacc = new bal_add_accountinvoice();
                    DataTable dt = new DataTable();
                    //dt = balacc.GETVERIFIEDEMTGOODS("GOODSDELEVERTOTM");
                    dt = balacc.GOODSDELEVERTOTM_montherinvoice_SEARCH("GOODSDELEVERTOTM_montherinvoice_SEARCH", txtinvoiceno.Text.Trim());
                    //DataTable dtSUMMARY = new DataTable();
                    //dtSUMMARY = balacc.GOODSDELEVERTOTM_montherinvoice_SEARCH("GOODSDELEVERTOTM_montherinvoice_SEARCH_SUMMARY", txtinvoiceno.Text.Trim());
                    //gvpaymentreceiveddate
                    //dtSUMMARY = balacc.GOODSDELEVERTOTM_montherinvoice_SEARCH("GOODSDELEVERTOTM_montherinvoice_SEARCH_SUMMARY", txtinvoiceno.Text.Trim());

                    if (dt.Rows.Count > 0)
                    {
                        GVDEL.DataSource = dt;
                        Common.gridcolor2(GVDEL);

                        //GVINVOICESUMMARY.DataSource = dtSUMMARY;
                        //Common.gridcolor2(GVINVOICESUMMARY);

                        DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();
                        GVDEL.Columns.Add(btn11);
                        btn11.HeaderText = "DETAILS";
                        btn11.Text = "VIEW";
                        btn11.Name = "BTNVIEW";
                        btn11.Width = 100;
                        btn11.UseColumnTextForButtonValue = true;

                    }
                }
                else if (rbtchildinvoice.Checked == true)
                {
                    GVDEL.Columns.Clear();
                    balacc = new bal_add_accountinvoice();
                    DataTable dt = new DataTable();
                    //dt = balacc.GETVERIFIEDEMTGOODS("GOODSDELEVERTOTM");
                    dt = balacc.GOODSDELEVERTOTM_montherinvoice_SEARCH("SEARCHCHILDINVOICELISTBYCHILDINVOICE", txtinvoiceno.Text.Trim());
                    DataTable dtSUMMARY = new DataTable();
                    dtSUMMARY = balacc.GOODSDELEVERTOTM_montherinvoice_SEARCH("GOODSDELEVERTOTM_montherinvoice_SEARCH_SUMMARY", txtinvoiceno.Text.Trim());

                    DataTable dtpaymentdt = new DataTable();
                    dtpaymentdt = balacc.GOODSDELEVERTOTM_montherinvoice_SEARCH("getpaymentdetailsbyCHILDINVOICE", txtinvoiceno.Text.Trim());

                    if (dt.Rows.Count > 0)
                    {
                        GVDEL.DataSource = dt;
                        Common.gridcolor2(GVDEL);
                        GVINVOICESUMMARY.DataSource = dtSUMMARY;
                        Common.gridcolor2(GVINVOICESUMMARY);
                        txtVat.Text = dt.Rows[0]["VAT Details"].ToString();
                        gvpaymentreceiveddate.DataSource = dtpaymentdt;
                        Common.gridcolor2(gvpaymentreceiveddate);

                        DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();
                        GVDEL.Columns.Add(btn11);
                        btn11.HeaderText = "DETAILS";
                        btn11.Text = "VIEW";
                        btn11.Name = "BTNVIEW";
                        btn11.Width = 100;
                        btn11.UseColumnTextForButtonValue = true;

                    }
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            GVDEL.Columns.Clear();
            GOODSDELEVERTOTM();
            bind_summary();
            txtinvoiceno.Text = ""; txtlinecode.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void txtinvoiceno_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtlinecode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                GVDEL.Columns.Clear();
                balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                //dt = balacc.GETVERIFIEDEMTGOODS("GOODSDELEVERTOTM");
                dt = balacc.GOODSDELEVERTOTMBYSTYLENAME("GOODSDELEVERTOTM_LINECODE_SEARCH", txtlinecode.Text.Trim());
                DataTable dtSUMMARY = new DataTable();
                dtSUMMARY = balacc.GOODSDELEVERTOTMBYSTYLENAME("GOODSDELEVERTOTM_LINECODE_SEARCH_SUMMARY", txtlinecode.Text.Trim());

                if (dt.Rows.Count > 0)
                {
                    GVDEL.DataSource = dt;
                    Common.gridcolor2(GVDEL);
                    GVINVOICESUMMARY.DataSource = dtSUMMARY;
                    Common.gridcolor2(GVINVOICESUMMARY);

                    DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();
                    GVDEL.Columns.Add(btn11);
                    btn11.HeaderText = "DETAILS";
                    btn11.Text = "VIEW";
                    btn11.Name = "BTNVIEW";
                    btn11.Width = 100;
                    btn11.UseColumnTextForButtonValue = true;

                }

            }
        }

        private void rbtmontherinvoice_CheckedChanged(object sender, EventArgs e)
        {
            GVDEL.Columns.Clear();
            GVDEL.DataSource = null;
            GOODSDELEVERTOTM();
            bind_summary();
        }

        private void rbtchildinvoice_CheckedChanged(object sender, EventArgs e)
        {
            GVDEL.Columns.Clear();
            GVDEL.DataSource = null;
            GOODSDELEVERTOTM();
            bind_summary();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void chktally_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtchildinvoice.Checked == true)
            {
                if (chktally.Checked == true) { panel3.Enabled = true; }
                else if (chktally.Checked == false) { panel3.Enabled = false; }
                txttallyno.Focus();
            }
        }




        private void btnupdatetailly_Click(object sender, EventArgs e)
        {
            if (rbtchildinvoice.Checked == true)
            {
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                if (txttallyno.Text == "") { txttallyno.Text = "0"; }
                if (txttallyno.Text != "0")
                {
                    dt = balacc.taillyupdatebymontherinvoice1("taillyupdatebyCHILDINVOICE", Convert.ToDateTime(dtptaillydate.Text.Trim()).ToString("dd/MMM/yyyy"), txttallyno.Text.Trim(), Common.Username1, txtinvoiceno.Text.Trim());
                    chktally.Checked = false;
                }
                else
                {
                    MessageBox.Show("BLANK TALLY NO NOT ALLOWED...!"); txttallyno.Focus();
                }
            }
        }

        private void chkchildinvoice_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtchildinvoice.Checked == true)
            {
                if (chkchildinvoice.Checked == true)
                {
                    panel4.Enabled = true;
                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    DataTable dt = new DataTable();

                    dt = balacc.GOODSDELEVERTOTMBYSTYLENAME("gettotalfinalamtCHILDINVOICE", txtinvoiceno.Text.Trim());
                    if (dt.Rows.Count > 0)
                    {
                        txtbalanceduramt.Text = dt.Rows[0][0].ToString();
                        txttotaldueamt.Text = dt.Rows[0][0].ToString();
                    }

                }
                else if (chkchildinvoice.Checked == false) { panel4.Enabled = false; }
            }
        }

        private void txtpaymentreceivedamt_LostFocus(object sender, EventArgs e)
        {
            decimal _balamt = decimal.Zero;
            if (txtpaymentreceivedamt.Text.Trim() == "") { txtpaymentreceivedamt.Text = "0.00"; }

            if (Convert.ToDecimal(txtpaymentreceivedamt.Text.Trim()) <= Convert.ToDecimal(txttotaldueamt.Text.Trim()))
            {
                _balamt = Convert.ToDecimal(txttotaldueamt.Text.Trim()) - Convert.ToDecimal(txtpaymentreceivedamt.Text.Trim());
                txtbalanceduramt.Text = _balamt.ToString();
            }
            else { MessageBox.Show("NET DUE AMOUT EXEED...PLEASE CHECK DUE AMOUNT FIGURE.."); txtpaymentreceivedamt.Focus(); }


        }

        private void btnpayment_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
            objacc.Tminvoice = Convert.ToInt32(txtinvoiceno.Text);
            objacc.Paymentreceived = Convert.ToDecimal(txtpaymentreceivedamt.Text);
            objacc.Paymentremark = txtpaymentremark.Text.Trim().ToUpper();
            objacc.Paymentemtailprof = txtpaymentremark.Text.Trim().ToUpper();
            objacc.Paymentdate = Convert.ToDateTime(dtppaymentreceiveddt.Text.Trim()).ToString("dd/MMM/yyyy");
            objacc.Datetime = DateTime.Now;
            objacc.Towhom = Common.Username1;
            objacc.Paymentbywhom = Common.Username1;
            objacc.Paymenttallyno = txtpaymenttallyno.Text.Trim();
            objacc.Paymentttlreference = txtttlpaymentreferenceno.Text.Trim();

            try
            {
                balacc.insertpaymentdetailsonchildinvoice("insertpaymentdetailsonchildinvoice", objacc);
                balacc.updatedueamtbyCHILDINVOICE("updatedueamtbyCHILDINVOICE", Convert.ToInt32(txtinvoiceno.Text.Trim()), Convert.ToDecimal(txtbalanceduramt.Text.Trim()));
                MessageBox.Show("Data Enter Succssfully...!");
                txtpaymentreceivedamt.Text = "0"; txtpaymentremark.Text = "";
                chkchildinvoice.Checked = false;

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("You want to Print TM INVOICE?", "TOPMAN INVOICE?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            { 
                if (txtVat.Text.ToString() != "")
                {
                    btnupdatevat_Click(Convert.ToInt32(txtinvoiceno.Text.Trim()));
                }
            tmsinvoiceprint(Convert.ToInt32(txtinvoiceno.Text.Trim()));
        }
        }
        private void tmsinvoiceprint(Int32 _TMSINVOICENO)
        {
            
                // updateinvoicedetails();
                this.Text = this.Text + "     [Searching Please Wait...]    ";
                this.Enabled = false;
                System.Data.DataTable dtreport = new System.Data.DataTable();
                BAL_MASTERCHART BALM = new BAL_MASTERCHART();
                DataTable dt = new DataTable();
                dtreport = BALM.tmsinvoicelistbyinvoiceno("tmsinvoicelistbyinvoiceno", _TMSINVOICENO);
                if (dtreport.Rows.Count > 0)
                {
                    this.Text = "PLEASE WHILE ......";
                    this.Enabled = true;
                    rptViewer r = new rptViewer();
                    r.View_Report_PONO("emtinvoice - Copy", "", dtreport, "p");

                    r.Show();
                }
      
        }

        /*public void updateinvoicedetails()
        {
            foreach (DataGridViewRow dr in GVDEL.Rows)
            {

                dr.Cells[1].Value = true;

            }

        }*/

        private void btnupdatevat_Click(Int32 _TMSINVOICENO)
        {
            if (rbtchildinvoice.Checked == true)
            {
                /*bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                if (txttallyno.Text == "") { txttallyno.Text = "0"; }
                if (txttallyno.Text != "0")
                {
                    dt = balacc.taillyupdatebymontherinvoice1("taillyupdatebyCHILDINVOICE", Convert.ToDateTime(dtptaillydate.Text.Trim()).ToString("dd/MMM/yyyy"), txttallyno.Text.Trim(), Common.Username1, txtinvoiceno.Text.Trim());
                    chktally.Checked = false;
                }
                else
                {
                    MessageBox.Show("BLANK TALLY NO NOT ALLOWED...!"); txttallyno.Focus();
                }
            }*/
                balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                RS_N2W1 rs = new RS_N2W1();
                //dt = balacc.GETVERIFIEDEMTGOODS("GOODSDELEVERTOTM");
                dt = balacc.GOODSDELEVERTOTM_montherinvoice_SEARCH("SEARCHCHILDINVOICELISTBYCHILDINVOICE", txtinvoiceno.Text.Trim());
                double Totalamount= Convert.ToDouble(dt.Rows[0]["TOTAL AMT"].ToString());
                double finalamount = Totalamount +( (Totalamount * Convert.ToDouble(txtVat.Text)) / 100);
                string txtAmtinword = rs.changeCurrencyToWords(Convert.ToDouble(finalamount)).ToUpper();
                double vat = Convert.ToDouble(txtVat.Text);
                //dt.Rows[
                // DataTable dtSUMMARY = new DataTable();
                //dtSUMMARY = balacc.GOODSDELEVERTOTM_montherinvoice_SEARCH("GOODSDELEVERTOTM_montherinvoice_SEARCH_SUMMARY", txtinvoiceno.Text.Trim());


                balacc = new bal_add_accountinvoice();
                balacc.searchGOODSDELEVERTOTM_CHILDinvoice1("UpdateVatdetails", txtinvoiceno.Text.Trim(),Totalamount, finalamount, vat, txtAmtinword);//JE
                tmsinvoiceprint(Convert.ToInt32(txtinvoiceno.Text.Trim()));
            }

        }
        private void tmsinvoiceprint1(Int32 _TMSINVOICENO)
        {
            if (DialogResult.Yes == MessageBox.Show("You want to Print TM INVOICE?", "TOPMAN INVOICE?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                this.Text = this.Text + "     [Searching Please Wait...]    ";
                this.Enabled = false;
                System.Data.DataTable dtreport = new System.Data.DataTable();
                BAL_MASTERCHART BALM = new BAL_MASTERCHART();
                DataTable dt = new DataTable();
                dtreport = BALM.tmsinvoicelistbyinvoiceno("tmsinvoicelistbyinvoicenoWITHOUTVAT", _TMSINVOICENO);
                if (dtreport.Rows.Count > 0)
                {
                    this.Text = "PLEASE WHILE ......";
                    this.Enabled = true;
                    rptViewer r = new rptViewer();
                    r.View_Report_PONO("emtinvoice - Copy - Copy", "", dtreport, "p");

                    r.Show();
                }
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            tmsinvoiceprint1(Convert.ToInt32(txtinvoiceno.Text.Trim()));
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }

}
