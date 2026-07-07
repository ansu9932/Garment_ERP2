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
    public partial class demo : Form
    {
        public demo()
        {
            InitializeComponent();
        }
        DataTable dtSource;
        private DataTable addrowsandcolumns(int nRow, int ncolumn)
        {
            //enum m ={"",""};

            dtSource = new DataTable();
            for (int i = 0; i < ncolumn; i++)
            {
                dtSource.Columns.Add(i.ToString());
            }

            for (int i = 0; i < nRow; i++)
            {
                for (int j = 0; j < ncolumn; j++)
                {
                    DataRow dr = dtSource.NewRow();
                    dr[j] = "in short";
                    dtSource.Rows.Add(dr);
                }
            }

            return dtSource;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //var getall = (from x in context.trimsgoodsreceiveditemdetails
            //              select x).ToList();
            //if (getall.Count() > 0)
            //{
            //    for (int j = 0; j < getall.Count(); j++)
            //    {
            //        foreach (App_Code.trimsgoodsreceiveditemdetail ts in getall)
            //        {
            //            ts.totalamt = (Convert.ToDecimal(getall[j].unitinprice) * Convert.ToDecimal(getall[j].receivedqty));
            //            ts.totalaedamt = Convert.ToDecimal(3.675) * ts.totalamt;
            //            context.SubmitChanges();
            //        }
            //    }
            //}


            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //var getall = (from x in context.trimsgoodsreceiveditemdetails
            //              select x).ToList();
            //if (getall.Count() > 0)
            //{
            //   for (int j = 0; j < getall.Count(); j++)
            //   {
            //       foreach (App_Code.trimsgoodsreceiveditemdetail ts in getall)
            //       {
            //           ts.totalamt = (Convert.ToDecimal(getall[j].unitinprice) * Convert.ToDecimal(getall[j].receivedqty));
            //           ts.totalaedamt = Convert.ToDecimal(3.675) * ts.totalamt;
            //           context.SubmitChanges();
            //       }
            //   }
            //}


        }

        private void demo_Load(object sender, EventArgs e)
        {

        }
    }
}
