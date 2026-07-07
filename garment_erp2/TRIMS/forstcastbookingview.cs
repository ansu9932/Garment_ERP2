using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.TRIMS
{
    public partial class forstcastbookingview : Form
    {
        public Int32 PurchaseID;
        public string suppliername;
        public string remark;
        public forstcastbookingview()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            TRIMS.TRIMSFORCASTORDERLIST T = new TRIMSFORCASTORDERLIST();
            T.Show();
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void forstcastbookingview_Load(object sender, EventArgs e)
        {
            decimal _ttqty = decimal.Zero;
            decimal _ttamt = decimal.Zero;

            DataTable dt = new DataTable();
            dt = null;
            gvItem.DataSource = dt;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_fabricdetails3("trimsforcastlistbyid", PurchaseID);
            if (dt.Rows.Count > 0 && dt != null && PurchaseID > 0)
            {
                gvItem.DataSource = dt;
                txtprepared.Text = dt.Rows[0]["username"].ToString();
                txtpurchasedate.Text = dt.Rows[0]["date"].ToString();
                txtsuppliername.Text = suppliername.ToString();
                txtremark.Text = remark.ToUpper();

                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    _ttqty += Convert.ToDecimal(dt.Rows[j]["moq"].ToString());
                    _ttamt += Convert.ToDecimal(dt.Rows[j]["totalaedamt"].ToString());
                    
                }
                txtoqty.Text = _ttqty.ToString();
                txtTamt.Text = _ttamt.ToString();
            }
        }
    }
}
