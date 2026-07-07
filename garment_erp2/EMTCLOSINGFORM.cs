using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2
{
    public partial class EMTCLOSINGFORM : Form
    {
        public EMTCLOSINGFORM()
        {
            InitializeComponent();
        }

        private void EMTCLOSINGFORM_Load(object sender, EventArgs e)
        {

            bal_add_accountinvoice baacc = new bal_add_accountinvoice();
            DataTable dt1 = new DataTable();
            DataTable dtcheck = new DataTable();
            dtcheck = baacc.CheckClosingStockemtentrybydate("CheckClosingStockemtentrybydate", DateTime.Now.ToString("dd MMM yyyy"));
            if (dtcheck.Rows.Count <= 0)
            {
                dt1 = baacc.BALANCEPAYMENTDETAILS("InsertStoregeChgEntry");
                this.Close();
                Application.Exit();
                System.Windows.Application.Current.ShutdownMode = System.Windows.ShutdownMode.OnExplicitShutdown;
                System.Windows.Application.Current.Shutdown();
            }

            //    App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //    BAL_booking bal = new BAL_booking();
            //    DataTable dt = new DataTable();
            //    BAL_MASTERCHART balmaster = new BAL_MASTERCHART();

            //    bal_add_accountinvoice baacc = new bal_add_accountinvoice();
            //    DataTable dt1 = new DataTable();
            //    dt1 = baacc.BALANCEPAYMENTDETAILS("getemtidbyactive");
            //    for (int i = 0; i < dt1.Rows.Count; i++)
            //    {

            //        DataTable dt111 = new DataTable();
            //        dt111 = baacc.BALANCEPAYMENTDETAILSbytminvoiceno("gettotalbalqtyandpackbyemtid", Convert.ToInt32(dt1.Rows[i]["emtid"].ToString()));

            //        App_Code.emtclosingstock stock = new garment_erp2.App_Code.emtclosingstock()
            //        {
            //            closingbal = Convert.ToInt32(dt111.Rows[0][0].ToString()),
            //            closingdate = Convert.ToDateTime(DateTime.Now),
            //            datetime = DateTime.Now,
            //            isactive = true,
            //            noofpackqty = Convert.ToInt32(dt111.Rows[0][1].ToString()),
            //            perpackqty = Convert.ToInt32(dt111.Rows[0][2].ToString()),
            //            regid = Common.UserID,

            //        };
            //        context.emtclosingstocks.InsertOnSubmit(stock);
            //        context.SubmitChanges();
            //        if (stock.emtclosedid > 0)
            //        {

            //            DataTable dt11 = new DataTable();
            //            dt11 = baacc.BALANCEPAYMENTDETAILSbytminvoiceno("selectemtitemlistbyemtid", Convert.ToInt32(dt1.Rows[i]["emtid"].ToString()));

            //            for (int i1 = 0; i1 < dt11.Rows.Count; i1++)
            //            {




            //                App_Code.emtweekclosingitemlist c = new garment_erp2.App_Code.emtweekclosingitemlist()
            //                {
            //                    balanceqty = Convert.ToInt32(dt11.Rows[i1]["balsizeqty"].ToString()),
            //                    closingdate = Convert.ToDateTime(DateTime.Now),
            //                    datetime = DateTime.Now,
            //                    emtclosedid = stock.emtclosedid,
            //                    //emtitemlist = Convert.ToInt32(gvemtstoregeqty["emtitemlist", selectedIndex].Value.ToString()),
            //                    emtid = Convert.ToInt32(dt1.Rows[i]["emtid"].ToString()),
            //                    regid = Common.UserID,
            //                    size = dt11.Rows[i1]["size"].ToString(),
            //                    isactive = true,
            //                    stylename = dt11.Rows[i1]["stylename"].ToString(),
            //                    pono = dt11.Rows[i1]["pono"].ToString(),
            //                    invoiceno = dt11.Rows[i1]["invoiceno1"].ToString(),

            //                };
            //                context.emtweekclosingitemlists.InsertOnSubmit(c);
            //                context.SubmitChanges();

            //            }
            //        }
            //    }
            //    Application.Exit();
            //    //System.Windows.Application.Current.ShutdownMode = System.Windows.ShutdownMode.OnExplicitShutdown;
            //    //System.Windows.Application.Current.Shutdown();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice baacc = new bal_add_accountinvoice();
            DataTable dt1 = new DataTable();
            dt1 = baacc.BALANCEPAYMENTDETAILS("GetIssuedDetailsby2016");
            if (dt1.Rows.Count > 0)
            {
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    baacc.UpdateBalanceQtyby2016("UpdateBalanceQtyby2016", Convert.ToInt32(dt1.Rows[i]["emtitemlist"].ToString()), Convert.ToInt32(dt1.Rows[i]["issuedqty"].ToString()));
                }
            }

        }
    }
}
