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
    public partial class dotrimslist : Form
    {
        public dotrimslist()
        {
            InitializeComponent();
        }

        private void label26_Click(object sender, EventArgs e)
        {

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            GVTRIMSDODETAILS.DataSource = dt;
            BAL_booking bal = new BAL_booking();
            dt = bal.Gettrimsstock1("getdolist");
            if (dt.Rows.Count > 0)
            {
                if (chkitemname.Checked == true)
                {
                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    dt = balacc.searchtrimsdolistbyitemname("searchtrimsdolistbyitemname", ddlitemname.Text.Trim());

                }
                if (chksender.Checked == true)
                {
                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    dt = balacc.searchtrimsdoitemlistbydatefromandto("searchtrimsdoitemlistbyfactoryfromandto", ddlsender.Text.Trim(), ddlreceiver.Text.Trim());


                }
                if (chkdate.Checked == true)
                {
                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    dt = balacc.searchtrimsdoitemlistbydatefromandto("searchtrimsdoitemlistbydatefromandto", Convert.ToString(Convert.ToDateTime(dateTimePicker1.Text).ToString("dd/MMM/yyyy")), Convert.ToString(Convert.ToDateTime(dateTimePicker2.Text).ToString("dd/MMM/yyyy")));

                    if (chksender.Checked == true)
                    {
                        dt = balacc.searchtrimsdoitemlistbydatefromandto("searchtrimsdoitemlistbyfactoryfromandto", ddlsender.Text.Trim(), ddlreceiver.Text.Trim());


                    }
                }
                if (chklpono.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "lpono= '" + txtlpono.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (chkpono.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "pono= '" + txtpono.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (chkdono.Checked == true)
                {
                    if (TXTDONO.Text != "")
                    {
                        DataView dv11 = new DataView();
                        dv11 = dt.DefaultView;
                        dv11.RowFilter = "trimsdono= '" + TXTDONO.Text.Trim().ToUpper() + "'";
                        dt = dv11.ToTable();
                    }
                }
                if (chkitemname.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "itemname= '" + ddlitemname.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                GVTRIMSDODETAILS.DataSource = dt;
                Common.gridcolor2(GVTRIMSDODETAILS);

            }
        }

        private void dotrimslist_Load(object sender, EventArgs e)
        {
            bind_dolist();
            bind_fromfactory();
            bind_tofactoryname();
            bind_itemname();
        }

        private void bind_itemname()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.getcustomerdetails("trimsdolistitemnamefill");
            if (dt.Rows.Count > 0)
            {
                ddlitemname.DataSource = dt;
                ddlitemname.DisplayMember = "itemname";
                ddlitemname.ValueMember = "itemname";
            }
        }

        private void bind_tofactoryname()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.getcustomerdetails("trimsdolisttofactoryname");
            if (dt.Rows.Count > 0)
            {
                ddlreceiver.DataSource = dt;
                ddlreceiver.DisplayMember = "RECEIVER";
                ddlreceiver.ValueMember = "RECEIVER";
            }
        }

        private void bind_fromfactory()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.getcustomerdetails("trimsdolistfromfactoryname");
            if (dt.Rows.Count > 0)
            {
                ddlsender.DataSource = dt;
                ddlsender.DisplayMember = "sender";
                ddlsender.ValueMember = "sender";
            }
        }

        private void bind_dolist()
        {
            GVTRIMSDODETAILS.DataSource = null;
            DataTable dt = new DataTable();
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            dt = bal.Gettrimsstock1("getdolist");
            if (dt.Rows.Count > 0)
            {
                GVTRIMSDODETAILS.DataSource = dt;
                Common.gridcolor2(GVTRIMSDODETAILS);
            }

        }

        private void chksuppliername_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void GVTRIMSDODETAILS_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dateTimePicker3_ValueChanged(object sender, EventArgs e)
        {
            //GVTRIMSDODETAILS.DataSource = null;
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //var get = (from x in context.trimsdonumbers
            //           join x2 in context.trimsdonumberitemdetails
            //           on x.trimsdono equals x2.trimsdono
            //           where x.date == Convert.ToString(Convert.ToDateTime(dateTimePicker3.Text).ToString("dd/MMM/yyyy"))
            //           select new
            //           {
            //               x.date,
            //               x.remark,
            //               x.senderfactoryname,
            //               x2.trimsdono,
            //               x2.waytype,
            //               x2.pono,
            //               x2.qty,
            //               x2.fromfactoryname,
            //               x2.drivername

            //           }).ToList();

            //if (get.Count() > 0)
            //{
            //    GVTRIMSDODETAILS.DataSource = get;
            //}
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            //print
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            try
            {

                //decimal ostk = 0;

                System.Data.DataTable dtreport = new System.Data.DataTable();
                System.Data.DataTable dtreport1 = new System.Data.DataTable();
                BAL_booking bal = new BAL_booking();
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                dtreport1 = balacc.finalpackinglist1("trimsdonumber", Convert.ToInt32(TXTDONO.Text));
                dtreport = bal.GetPOSheet("getdoprint", Convert.ToInt32(TXTDONO.Text));
                if (dtreport1.Rows.Count > 0)
                {
                    rptViewer r = new rptViewer();
                    r.View_Report("trimsdeliveryreport", "", dtreport1, "L");
                    r.Show();
                }
                else
                {
                    MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                }



            }
            catch (Exception ex)
            {
                //Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }
        }

        private void dateTimePicker3_CloseUp(object sender, EventArgs e)
        {
            //Convert.ToDateTime(dateTimePicker3.Text).ToString("dd/MMM/yyyy"))
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.searchtrimsdolistbyitemname("searchtrimsdoitemlistbydate", Convert.ToDateTime(dateTimePicker3.Text).ToString("dd/MMM/yyyy"));
            if (dt.Rows.Count > 0)
            {
                GVTRIMSDODETAILS.DataSource = dt;
                Common.gridcolor2(GVTRIMSDODETAILS);
            }
        }
    }
}
