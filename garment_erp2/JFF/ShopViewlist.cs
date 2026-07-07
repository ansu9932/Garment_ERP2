using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.JFF
{
    public partial class ShopViewlist : Form
    {
        public ShopViewlist()
        {
            InitializeComponent();
        }

        private void ShopViewlist_Load(object sender, EventArgs e)
        {
            ShopViewList();
        }

        public void ShopViewList()
        {
            GVSHOPITEMList.Columns.Clear();
            bal_add_customer bal = new bal_add_customer();
            DataTable dt = new DataTable(); GVSHOPITEMList.DataSource = dt;
            dt = bal.GETCUSTOMEDETAILSBYZERO("ShopViewList");
            if (dt.Rows.Count > 0)
            {
                GVSHOPITEMList.DataSource = dt; Common.gridcolor2(GVSHOPITEMList);

                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                GVSHOPITEMList.Columns.Add(btn);
                btn.HeaderText = "VIEW";
                btn.Text = "VIEW";
                btn.Name = "btnVIEW";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;


            }
        }

        private void GVSHOPITEMList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            bal_add_customer bal = new bal_add_customer();
            if (e.ColumnIndex == GVSHOPITEMList.Columns["btnVIEW"].Index && e.RowIndex >= 0)
            {

                DataTable dt = new DataTable();
                GVSHOP.DataSource = dt;

                dt = bal.GetshopinglistbyBOOKNO("GetshopinglistbyBOOKNO", Convert.ToInt32(GVSHOPITEMList["PO NO", e.RowIndex].Value.ToString()));
                if (dt.Rows.Count > 0)
                {
                    LBLPONO.Text = GVSHOPITEMList["PO NO", e.RowIndex].Value.ToString();
                    pnlview.Visible = true;
                    GVSHOP.DataSource = dt; Common.gridcolor2(GVSHOP);
                }
            
            }
        }

        private void btnClosed_Click(object sender, EventArgs e)
        {
            pnlview.Visible = false; GVSHOP.DataSource = null;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            //PRINT OPTION  FOR SHOP GOODS ETJ SERIES

            DataTable dtreport = new DataTable();
            bal_add_customer bal = new bal_add_customer();
            
            dtreport = bal.GetshopinglistbyBOOKNO("GetshopinglistbyBOOKNO", Convert.ToInt32(LBLPONO.Text.Trim()));
                //getsummarylistbyinvoicenoFARAHONY
            if (dtreport.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();

                r.View_Report_EMTACCOUNT("shopitemlistprint", "", dtreport, "P");
                //r.View_Report_PONO_ACCOUNT_ds("Copy of FINALPACKINGLIST", "", dtreport, dtreport1, "L");

                r.Show();
            }
        }
    }
}
