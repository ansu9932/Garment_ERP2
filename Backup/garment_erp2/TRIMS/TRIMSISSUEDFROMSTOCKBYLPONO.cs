using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.Trims
{
    public partial class TRIMSISSUEDFROMSTOCKBYLPONO : Form
    {
        public TRIMSISSUEDFROMSTOCKBYLPONO()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void TRIMSISSUEDFROMSTOCKBYLPONO_Load(object sender, EventArgs e)
        {

        }
        public void searchlpo(Int32 lpono)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getall = (from x in context.trimsgoodsreceiveditemdetails
                          where x.lpono == lpono
                          select new
                          {
                              x.lpono,
                              x.grvno,
                              x.invoiceno,
                              x.itemname,
                              x.itemreferencename,
                              x.pono,
                              x.purchasename,
                              x.receivedqty,
                              x.unitinqty,
                              x.shadereferencename,
                              x.size,
                              x.stylename,
                              x.supliername,
                              x.bookno,
                              x.color,
                              x.composition,
                              x.gender,
                              

                          }).ToList();
            if (getall.Count() > 0)
            {
                gvissueing.DataSource = getall;

            }
        }
        private void txtlpono_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
