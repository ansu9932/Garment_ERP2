using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.fabric
{
    public partial class fabricinvoiceqtylist : Form
    {
        public Int32 _lpono = 0;
        public fabricinvoiceqtylist()
        {
            InitializeComponent();
        }

        private void fabricinvoiceqtylist_Load(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT_commonstock("SHIPPINGGOODSLIST", Convert.ToInt32(_lpono));
            if (dt.Rows.Count > 0)
            {
                gvinvoiceqty.DataSource = dt;
                Common.gridcolor1(gvinvoiceqty);
            }
            else
            {
                MessageBox.Show("Invoice Qty Not Updated");
                this.Close();
            }
        }
    }
}
