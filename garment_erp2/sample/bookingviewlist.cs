using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.sample
{
    public partial class bookingviewlist : Form
    {
        public Int32 booking = 0;
        public bookingviewlist()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtprepared_TextChanged(object sender, EventArgs e)
        {

        }

        private void bookingviewlist_Load(object sender, EventArgs e)
        {
            getbookingdetails(booking);
        }
        private void getbookingdetails(int booking)
        {
            
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_fabricdetails3("getcolorwiseqty1", booking);
            gvItem.DataSource = dt;

            DataTable dt1 = new DataTable();
            dt1 = bal.IU_fabricdetails3("getcolorwiseqty", booking);

            label24.Text = dt.Rows[0]["currencyname"].ToString();
            
            txtorderdate.Text = dt1.Rows[0]["date"].ToString();
            txtbrandname.Text = dt1.Rows[0]["brandname"].ToString();
            txtbuyeremref.Text = dt1.Rows[0]["buyeremref"].ToString();
            txtdeleveryterms.Text = dt1.Rows[0]["deleveryterms"].ToString();
            txtetno.Text = dt1.Rows[0]["etno"].ToString();
            txtfabricfinishingref.Text = dt1.Rows[0]["fabricfinishref"].ToString();
            txtfactoryname.Text = dt1.Rows[0]["factoryname"].ToString();
            txthandloomref.Text = dt1.Rows[0]["handloomref"].ToString();
            txtprepared.Text = dt1.Rows[0]["username"].ToString();
            txtproductname.Text = dt1.Rows[0]["productname"].ToString();
            txtremark.Text = dt1.Rows[0]["remark"].ToString();
            txtseason.Text = dt1.Rows[0]["season"].ToString();
            txtshipby.Text = dt1.Rows[0]["shipby"].ToString();
            DataTable dt11 = new DataTable();
            dt11 = bal.IU_fabricdetails3("getcolorwiseqty1_total", booking);
            txtoqty.Text = dt11.Rows[0][0].ToString(); 
            txtTamt.Text = dt11.Rows[0][1].ToString();
            txttotalamt.Text = dt11.Rows[0][2].ToString();
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            sample.bookinglist t = new bookinglist();
            t.Show();
            this.Close();
        }

        private void txtTamt_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
