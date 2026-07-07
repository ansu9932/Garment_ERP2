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
    public partial class STOCKRECONCILATIONREPORT : Form
    {
        public STOCKRECONCILATIONREPORT()
        {
            InitializeComponent();
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            emtreportmenu E = new emtreportmenu();
            this.Close(); E.Show();

            this.WindowState = FormWindowState.Maximized;
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_CloseUp(object sender, EventArgs e)
        {
            gvstockverfication.Columns.Clear();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvstockverfication.DataSource = dt;
            dt = balacc.GetLineCodeListbyEmtDate("GetLineCodeListbyEmtDate", Convert.ToDateTime(dateTimePicker1.Text.Trim()).ToString("dd/MMM/yyyy"));
            if (dt.Rows.Count > 0)
            {
                gvstockverfication.DataSource = dt;
                Common.gridcolor2(gvstockverfication);

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                gvstockverfication.Columns.Add(btn1);
                btn1.HeaderText = "VIEW HISTRY";
                btn1.Text = "VIEW HISTRY";
                btn1.Name = "btnsizewiseqty";
                btn1.Width = 90;
                btn1.UseColumnTextForButtonValue = true;
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            gvstockverfication.Columns.Clear();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvstockverfication.DataSource = dt;
            dt = balacc.GetLineCodeListbyEmtDate("GetLineCodeListbyEmtDate", Convert.ToDateTime(dateTimePicker1.Text.Trim()).ToString("dd/MMM/yyyy"));
            if (dt.Rows.Count > 0)
            {
                gvstockverfication.DataSource = dt;
                Common.gridcolor2(gvstockverfication);

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                gvstockverfication.Columns.Add(btn1);
                btn1.HeaderText = "VIEW HISTRY";
                btn1.Text = "VIEW HISTRY";
                btn1.Name = "btnsizewiseqty";
                btn1.Width = 90;
                btn1.UseColumnTextForButtonValue = true;
            }
        }

        private void gvstockverfication_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.ColumnIndex == gvstockverfication.Columns["btnsizewiseqty"].Index && e.RowIndex >= 0)
            {
                pnlLineCodeList.Visible = true;
                pnlLineCodeList.BringToFront();
                pnlList.Visible = true;
                pnlList.SendToBack();
                lblSelectedEmtReconcilationDate.Text = (gvstockverfication["EMT DATE", e.RowIndex].Value.ToString()).ToUpper();

                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                GvLineCodeList.DataSource = dt;
                dt = balacc.GetLineCodeListbyEmtDate("GetLineCodeListbyEmtDate", Convert.ToDateTime(lblSelectedEmtReconcilationDate.Text.Trim()).ToString("dd/MMM/yyyy"));
                if (dt.Rows.Count > 0)
                {
                    GvLineCodeList.DataSource = dt;
                    Common.gridcolor2(GvLineCodeList);

                }

                //string _stylename = string.Empty;
                //_stylename = (gvstockverfication["LINECODE", e.RowIndex].Value.ToString());
                //LBLSTYLENAME.Text = _stylename.ToUpper();
                //pnlsize.Visible = true;

                ////pnlsummary.Visible = false;
                ////pnlsummary.SendToBack();
                //pnlsize.BringToFront();
                //pnlsize.Visible = true;


                //bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                //DataTable dt3 = new DataTable();
                ////GetsummaryMotherToChildInvoice

                //GVSUMMARYMOTHERTOCHILDINVOICE.DataSource = dt3;
                //dt3 = balacc.Getstyledetailslistbystylename("GetsummaryMotherToChildInvoice", LBLSTYLENAME.Text.Trim());
                //GVSUMMARYMOTHERTOCHILDINVOICE.DataSource = dt3;
                //Common.gridcolor2(GVSUMMARYMOTHERTOCHILDINVOICE);


                //DataTable dt2 = new DataTable();
                ////GetMothertoChildInvoiceList

                //GVCHILDINVOICELIST.DataSource = dt2;
                //dt2 = balacc.Getstyledetailslistbystylename("GetMothertoChildInvoiceList", LBLSTYLENAME.Text.Trim());
                //GVCHILDINVOICELIST.DataSource = dt2;
                //Common.gridcolor2(GVCHILDINVOICELIST);

                //DataTable dt1 = new DataTable();
                ////GetMotherInvoicelistbylinecode

                //GVMOTHERINVOICELIST.DataSource = dt1;
                //dt1 = balacc.Getstyledetailslistbystylename("GetMotherInvoicelistbylinecode", LBLSTYLENAME.Text.Trim());
                //GVMOTHERINVOICELIST.DataSource = dt1;
                //Common.gridcolor2(GVMOTHERINVOICELIST);


            }

        }


        private void STOCKRECONCILATIONREPORT_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            ListOfReconcilationDatewise();
        }

        private void ListOfReconcilationDatewise()
        {
            DataTable dt = new DataTable();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            gvstockverfication.DataSource = dt;
            gvstockverfication.Columns.Clear();
            dt = balacc.ListOfReconcilationDatewise("ListOfReconcilationDatewise");
            if (dt.Rows.Count > 0)
            {
                gvstockverfication.DataSource = dt;
                Common.gridcolor2(gvstockverfication);

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                gvstockverfication.Columns.Add(btn1);
                btn1.HeaderText = "VIEW HISTRY";
                btn1.Text = "VIEW HISTRY";
                btn1.Name = "btnsizewiseqty";
                btn1.Width = 90;
                btn1.UseColumnTextForButtonValue = true;
            }

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Comming Soon");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //pnlsummary.Visible = false;
        }

        private void BTNRECONLIST_Click(object sender, EventArgs e)
        {
            //bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            //DataTable dt = new DataTable();
            //dt = balacc.GetStyleListReconcilation("getLinecodelistsummary");
            //if (dt.Rows.Count > 0)
            //{
            //    //pnlsummary.Visible = true;
            //    //pnlsummary.BringToFront();
            //    //dataGridView1.DataSource = dt;
            //    Common.gridcolor2(dataGridView1);
            //    pnlsize.SendToBack();
            //    pnlsize.Visible = false;
            //}

        }

        private void gvstockverfication_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pnlLineCodeList.Visible = false;
            pnlLineCodeList.SendToBack();
            pnlList.Visible = true;
            pnlList.BringToFront();
            lblSelectedEmtReconcilationDate.Text = "";

        }

        private void btnPrintLinecode_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("You want to Print ?", "EMT RECONCILATION STOCK REPORT ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balacc.GetLineCodeListbyEmtDate("GetLineCodeListbyEmtDate", Convert.ToDateTime(lblSelectedEmtReconcilationDate.Text.Trim()).ToString("dd/MMM/yyyy"));

                //DataTable ds = new DataTable();
                //ds = balacc.GetLineCodeListbyEmtDate("GetcommnetReconbyemtdate", Convert.ToDateTime(lblSelectedEmtReconcilationDate.Text.Trim()).ToString("dd/MMM/yyyy"));


                if (dt.Rows.Count > 0)
                {
                    this.Text = "PLEASE WHILE ......";
                    this.Enabled = true;
                    rptViewer r = new rptViewer();

                    r.View_Report_EMTPRINT("EMTRECONREPORT", "", dt, "P");
                    r.Show();
                }
                else
                {
                    MessageBox.Show("Details Not Found...!");
                    this.Text = "PLEASE WHILE ......";
                    this.Enabled = true;

                }
            }
        }

        private void GvLineCodeList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void pnlLineCodeList_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("You want to Print ?", "EMT RECONCILATION STOCK REPORT ?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balacc.GetLineCodeListbyEmtDate("GetLineCodeListbyEmtDate_WithWaistInseam", Convert.ToDateTime(lblSelectedEmtReconcilationDate.Text.Trim()).ToString("dd/MMM/yyyy"));

                DataTable ds = new DataTable();
                ds = balacc.GetLineCodeListbyEmtDate("GetcommnetReconbyemtdate", Convert.ToDateTime(lblSelectedEmtReconcilationDate.Text.Trim()).ToString("dd/MMM/yyyy"));


                if (dt.Rows.Count > 0)
                {
                    this.Text = "PLEASE WHILE ......";
                    this.Enabled = true;
                    rptViewer r = new rptViewer();

                    r.View_Report_EMTPRINT_Subreport("EMTRECON", "", dt, "P",ds);
                    r.Show();
                }
                else
                {
                    MessageBox.Show("Details Not Found...!");
                    this.Text = "PLEASE WHILE ......";
                    this.Enabled = true;

                }
            }
        }
    }
}
