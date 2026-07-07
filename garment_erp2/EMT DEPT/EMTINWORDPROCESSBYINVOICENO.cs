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
    public partial class EMTINWORDPROCESSBYINVOICENO : Form
    {
        public EMTINWORDPROCESSBYINVOICENO()
        {
            InitializeComponent();
        }

        private void btnviewdetails_Click(object sender, EventArgs e)
        {
            if (CHKTEMP.Checked == true)
            {
                EMT_DEPT.emtinword V = new emtinword();
                V._INVOICENO = Convert.ToInt32(TXTINVOICENO.Text.Trim());
                this.Close();
                V.Show();

            }
            else
            {
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                dt = balacc.getdetailsbyinvoiceno1("getdetailsbyinvoiceno1", Convert.ToInt32(TXTINVOICENO.Text.Trim()));
                if (dt.Rows.Count > 0)
                {
                    EMT_DEPT.accountverficationform V = new accountverficationform();
                    V._INVOICENO = Convert.ToInt32(TXTINVOICENO.Text.Trim());
                    this.Close();
                    V.Show();
                }
                else
                {
                    EMT_DEPT.emtinword V = new emtinword();
                    V._INVOICENO = Convert.ToInt32(TXTINVOICENO.Text.Trim());
                    this.Close();
                    V.Show();
                }
            }
        }
    }
}
