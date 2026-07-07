using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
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
                        dt = balacc.searchtrimsdoitemlistbyfactoryfromandto_NEW
                            ("searchtrimsdoitemlistbyfactoryfromandto_NEW", ddlsender.Text.Trim(), ddlreceiver.Text.Trim()
                            , Convert.ToString(Convert.ToDateTime(dateTimePicker1.Text).ToString("dd/MMM/yyyy")), Convert.ToString(Convert.ToDateTime(dateTimePicker2.Text).ToString("dd/MMM/yyyy")));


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
                if (CHKITEMREF.Checked == true)
                {
                    DataView dv111 = new DataView();
                    dv111 = dt.DefaultView;
                    dv111.RowFilter = "itemreferencename= '" + ddlitemref.Text.Trim().ToUpper() + "'";
                    dt = dv111.ToTable();
                }
                if (CHKSHAD.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "shadereferencename= '" + ddlshad.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (CHKSIZE.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "size= '" + ddlsize.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (chkcolor.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "color= '" + ddlcolor.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();
                }
                if (chkpono.Checked == true)
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "pono= '" + txtpono.Text.Trim().ToUpper() + "'";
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
            bind_itemname(); trimsdolistColorfill();
        }

        private void trimsdolistColorfill()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.trimsdolistColorfill("trimsdolistColorfill");
            if (dt.Rows.Count > 0)
            {
                ddlcolor.DataSource = dt;
                ddlcolor.DisplayMember = "color";
                ddlcolor.ValueMember = "color";
            }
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
            if (chkExportToOtherFactory.Checked == false)
            {


                try
                {

                    //decimal ostk = 0;

                    System.Data.DataTable dtreport1 = new System.Data.DataTable();
                    BAL_booking bal = new BAL_booking();
                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    dtreport1 = balacc.finalpackinglist1("trimsdonumber", Convert.ToInt32(TXTDONO.Text));
                    //trimsdeliveryreport - Copy
                    if (dtreport1.Rows.Count > 0)
                    {
                        rptViewer r = new rptViewer();
                        //r.View_Report("trimsrowmaterialissuedvoucher", "", dtreport1, "p");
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
            else
            {
                try
                {

                    //decimal ostk = 0;

                    System.Data.DataSet dtreport = new System.Data.DataSet();
                    System.Data.DataTable dtreport1 = new System.Data.DataTable();
                    BAL_booking bal = new BAL_booking();
                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    dtreport1 = balacc.finalpackinglist1("trimsdonumber_ExportToOtherFactory", Convert.ToInt32(TXTDONO.Text));
                    dtreport = balacc.ExportToFactorySummary("ExportToFactorySummary", Convert.ToInt32(TXTDONO.Text));

                    if (dtreport1.Rows.Count > 0)
                    {
                        rptViewer r = new rptViewer();
                        //r.View_Report("trimsrowmaterialissuedvoucher", "", dtreport1, "p");
                        r.View_Report_ExportToOtherFactory("EUROINDIAINVOICE", "", dtreport1, "L", dtreport);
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

        private void chkshad_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkitemname_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void chkExportToOtherFactory_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnclear_Click(object sender, EventArgs e)
        {

        }

        private void chklpono_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void ddlitemname_SelectedIndexChanged(object sender, EventArgs e)
        {
            BIND_ref(ddlitemname.Text.Trim());
        }
        private void BIND_ref(string _itemname)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT_waist("binditemrefbycategoryname1", _itemname.Trim().ToUpper());
            if (dt.Rows.Count > 0)
            {
                ddlitemref.DataSource = dt;
                ddlitemref.DisplayMember = "ITEMREFERENCENAME";
                ddlitemref.ValueMember = "ITEMREFERENCENAME";
            }

        }
        private void BIND_shad(string _itemname, string _ref)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT("bindSHADrefbycategoryname1", _itemname.Trim().ToUpper(), _ref.Trim().ToUpper());
            if (dt.Rows.Count > 0)
            {

                ddlshad.DataSource = dt;
                ddlshad.DisplayMember = "SHADEREFERENCENAME";
                ddlshad.ValueMember = "SHADEREFERENCENAME";
            }
        }
        private void BIND_size(string _itemname, string _ref, string _shad)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.SUMMARYREPORT_1("bindSIZErefbycategoryname1", _itemname.Trim().ToUpper(), _ref.Trim().ToUpper(), _shad.Trim());
            if (dt.Rows.Count > 0)
            {

                ddlsize.DataSource = dt;
                ddlsize.DisplayMember = "size";
                ddlsize.ValueMember = "size";

            }
        }

        private void ddlitemref_SelectedIndexChanged(object sender, EventArgs e)
        {
            BIND_shad(ddlitemname.Text.Trim(), ddlitemref.Text.Trim().ToUpper());
        }

        private void ddlshad_SelectedIndexChanged(object sender, EventArgs e)
        {
            BIND_size(ddlitemname.Text.Trim(), ddlitemref.Text.Trim().ToUpper(), ddlshad.Text.Trim().ToUpper());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {

                //decimal ostk = 0;

                System.Data.DataTable dtreport1 = new System.Data.DataTable();
                BAL_booking bal = new BAL_booking();
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                dtreport1 = balacc.finalpackinglist1("trimsdonumber", Convert.ToInt32(TXTDONO.Text));
                //
                if (dtreport1.Rows.Count > 0)
                {
                    rptViewer r = new rptViewer();
                    //r.View_Report("trimsrowmaterialissuedvoucher", "", dtreport1, "p");
                    r.View_Report("trimsdeliveryreport - Copy", "", dtreport1, "L");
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
        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(GVTRIMSDODETAILS.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < GVTRIMSDODETAILS.Rows.Count; i++)
            {
                string stLine = "";
                for (int j = 0; j < data.Rows[i].Cells.Count; j++)
                    stLine = stLine.ToString() + Convert.ToString(data.Rows[i].Cells[j].Value) + "\t";
                stOutput += stLine + "\r\n";
            }
            Encoding utf16 = Encoding.GetEncoding(1254);
            byte[] output = utf16.GetBytes(stOutput);
            FileStream fs = new FileStream(file, FileMode.Create);
            BinaryWriter bw = new BinaryWriter(fs);
            bw.Write(output, 0, output.Length);
            bw.Flush();
            bw.Close();
            fs.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //getdateonoutlookexpress();
            //getexcell();
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                ToCsV(GVTRIMSDODETAILS, sfd.FileName);
                MessageBox.Show("Data Exported");
            }
        }
    }
}
