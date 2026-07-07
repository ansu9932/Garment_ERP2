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
    public partial class SupplierToIndiaInvoiceView : Form
    {
        public SupplierToIndiaInvoiceView()
        {
            InitializeComponent();
        }

        private void SupplierToIndiaInvoiceView_Load(object sender, EventArgs e)
        {
            bind_grid();
        }

        private void bind_grid()
        {
            bal_add_accountinvoice baAcc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            //getinvoicesupplierlist
            dt = baAcc.bind_indialistbyzeron("getinvoicesupplierlist");
            GVSUPPLIERTOINV.DataSource = dt;
            Common.gridcolor2(GVSUPPLIERTOINV);

        }

        private void TXTSEARCHINVOICENO_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                GVSUPPLIERTOINV.Columns.Clear();
                bal_add_accountinvoice baAcc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                //getinvoicesupplierlist
                dt = baAcc.getsuppliertoindiainvoiceprintbyinvoiceid("getsuppliertoindiainvoiceprintbyinvoiceid", Convert.ToInt32(TXTSEARCHINVOICENO.Text));
                GVSUPPLIERTOINV.DataSource = dt;
                Common.gridcolor2(GVSUPPLIERTOINV);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                GVSUPPLIERTOINV.Columns.Add(btn);
                btn.HeaderText = "View";
                btn.Text = "Print";
                btn.Name = "btnview";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;

            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            DataTable dtreport = new DataTable();
            bal_add_accountinvoice bal = new bal_add_accountinvoice();

            dtreport = bal.getsuppliertoindiainvoiceprintbyinvoiceid("getsuppliertoindiainvoiceprintbyinvoiceid", Convert.ToInt32(TXTSEARCHINVOICENO.Text.Trim()));
            //getsummarylistbyinvoicenoFARAHONY
            if (dtreport.Rows.Count > 0)
            {
                string _DELEVERTERMS = string.Empty;
                _DELEVERTERMS = dtreport.Rows[0]["shipby"].ToString();
                if (_DELEVERTERMS.ToUpper() == "ROAD")
                {
                    rptViewer r = new rptViewer();
                    r.View_Report_EMTACCOUNT("SupplierIndiaInvoice_ROAD", "", dtreport, "P");
                    r.Show();
                }
                else
                {
                    rptViewer r = new rptViewer();
                    r.View_Report_EMTACCOUNT("SupplierIndiaInvoice", "", dtreport, "P");
                    r.Show();
                }
            }
        }

        private void GVSUPPLIERTOINV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == GVSUPPLIERTOINV.Columns["btnview"].Index && e.RowIndex >= 0)
            {
                DataTable dtreport = new DataTable();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();

                dtreport = bal.getsuppliertoindiainvoiceprintbyinvoiceid("getsuppliertoindiainvoiceprintbyinvoiceid", Convert.ToInt32((GVSUPPLIERTOINV["INVOICENO", e.RowIndex].Value.ToString())));
                //getsummarylistbyinvoicenoFARAHONY
                if (dtreport.Rows.Count > 0)
                {
                    rptViewer r = new rptViewer();

                    r.View_Report_EMTACCOUNT("SupplierIndiaInvoice", "", dtreport, "P");
                    //r.View_Report_PONO_ACCOUNT_ds("Copy of FINALPACKINGLIST", "", dtreport, dtreport1, "L");
                    r.Show();
                }
            }
        }

        private void TXTSEARCHINVOICENO_TextChanged(object sender, EventArgs e)
        {

        }
        private void bind_hscode()
        {
            BO_MASTERCHART obj = new BO_MASTERCHART();
            BAL_MASTERCHART bal = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = bal.getcontainerdetails("gethscodedetails");
            if (dt.Rows.Count > 0)
            {
                ddlhscode.DataSource = dt;
                ddlhscode.DisplayMember = "hscodenumber";
                ddlhscode.ValueMember = "hscodeid";
            }
        }
        private void bind_portofloading()
        {
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            dt = null;
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            dt = balacc.getcustomerdetails("getportofloading");
            if (dt.Rows.Count > 0)
            {
                ddlportofloading.DataSource = dt;
                ddlportofloading.DisplayMember = "portofloading";
                ddlportofloading.ValueMember = "PORTID";

            }

        }
        private void bind_portofdes()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            BO_ADD_ACCOUNTINVOICE objacc = new BO_ADD_ACCOUNTINVOICE();
            dt = balacc.getcustomerdetails("getportofdestination");
            ddlportofdestination.DataSource = dt;
            ddlportofdestination.DisplayMember = "portofdestination";
            ddlportofdestination.ValueMember = "portdesid";

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            PNLEDIT.Visible = true;

            LBLSHIPMODE.Text = "BY" + LBLSHIPMODE.Text + "ON";
            bind_portofloading();
            bind_portofdes();
            bind_hscode();
            ddldeleveryterms.Text = "CNF";

            bal_add_accountinvoice baAcc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            //getinvoicesupplierlist
            dt = baAcc.getsuppliertoindiainvoiceprintbyinvoiceid("getsuppliertoindiainvoiceprintbyinvoiceid", Convert.ToInt32(TXTSEARCHINVOICENO.Text));
            if (dt.Rows.Count > 0)
            {
                dtpinvoiceprintdate.Text = dt.Rows[0]["invoicedate"].ToString();
                dtpbyseaon.Text = dt.Rows[0]["shipbyon"].ToString();
                ddlportofloading.Text = dt.Rows[0]["portofloading"].ToString();
                ddlportofdestination.Text = dt.Rows[0]["portofdestination"].ToString();
                txtawbno.Text = dt.Rows[0]["awbno"].ToString();
                ddlhscode.SelectedValue = Convert.ToInt32(dt.Rows[0]["hscodeid"].ToString());
                txtcontainerno.Text = dt.Rows[0]["containerno"].ToString();
                txtcontainersize.Text = dt.Rows[0]["size"].ToString();
                ddldeleveryterms.Text = dt.Rows[0]["DELEVERYTERMS"].ToString();
                ddlshipmode.Text = dt.Rows[0]["shipby"].ToString();
                txtvessel.Text = dt.Rows[0]["vessel"].ToString();
                txtvoy.Text = dt.Rows[0]["voy"].ToString();
                txtblno.Text = dt.Rows[0]["blno"].ToString();
                txtremark.Text = dt.Rows[0]["remark"].ToString();

            }
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            //update
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            try
            {
                balacc.UpdateInvoiceIndiabyinvoiceno("UpdateInvoiceIndiabyinvoiceno",
                    Convert.ToInt32(ddlportofloading.SelectedValue.ToString()), Convert.ToDateTime(dtpinvoiceprintdate.Text)
                    , dtpbyseaon.Text.ToString(), txtawbno.Text.Trim(), txtcontainersize.Text.Trim(),
                    txtcontainerno.Text.Trim(), txtvoy.Text.Trim(), txtremark.Text.Trim().ToUpper(),
                    txtvessel.Text.Trim(), Convert.ToInt32(ddlhscode.SelectedValue.ToString()), ddlportofdestination.Text.Trim().ToUpper()
                    , ddldeleveryterms.Text.Trim(), Convert.ToInt32(TXTSEARCHINVOICENO.Text), txtblno.Text.Trim());
                PNLEDIT.Visible = false;

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }
        }
    }
}
