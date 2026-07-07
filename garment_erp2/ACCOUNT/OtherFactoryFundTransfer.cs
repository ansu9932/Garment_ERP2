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
    public partial class OtherFactoryFundTransfer : Form
    {
        public OtherFactoryFundTransfer()
        {
            InitializeComponent();
        }

        private void OtherFactoryFundTransfer_Load(object sender, EventArgs e)
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            DataTable dtmerge = new DataTable();
            DataTable dtsummary = new DataTable();
            dtmerge = bal.BindListOfSupplier("OtherFactoryFundTransfer_Trims");
            dtsummary = bal.BindListOfSupplier("OtherFactoryFundTransfer_Trims_Summery");
            if (dtmerge.Rows.Count > 0)
            {


                GVSummary.DataSource = dtmerge;
                Common.gridcolor2(GVSummary);
                GVSummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                GVSummary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                lblttlamt.Text = dtsummary.Rows[0][0].ToString() + "    FUND REQUESTED";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice bal = new global::bal_add_accountinvoice();
            DataTable dtmerge = new DataTable();
            dtmerge = bal.BindListOfSupplier("OtherFactoryFundTransfer_Trims_Print");
            rptViewer r = new rptViewer();
            r.ResetText();
            r.View_Report_PONO_ACCOUNT_INDIA("OtherFactoryPaymentList", "", dtmerge, "P");
            r.Show();
        }
    }
}
