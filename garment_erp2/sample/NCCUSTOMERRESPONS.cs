using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.sample
{
    public partial class NCCUSTOMERRESPONS : Form
    {
        public NCCUSTOMERRESPONS()
        {
            InitializeComponent();
        }

        private void NCCUSTOMERRESPONS_Load(object sender, EventArgs e)
        {
            BIND_GRIDLIST_customerresponse();
        }
        private void BIND_GRIDLIST_customerresponse()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            GVNEWCOLLECTIONLISTSENDTOCUSTOMER.Columns.Clear();

            dt = null; GVNEWCOLLECTIONLISTSENDTOCUSTOMER.DataSource = dt;
            dt = bal.getnclistsendtocustomer("getnclistAwaitingCustomerRespons");
            GVNEWCOLLECTIONLISTSENDTOCUSTOMER.DataSource = null;
            if (dt.Rows.Count > 0)
            {
                GVNEWCOLLECTIONLISTSENDTOCUSTOMER.DataSource = dt;
                Common.gridcolor2(GVNEWCOLLECTIONLISTSENDTOCUSTOMER);
            }

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            GVNEWCOLLECTIONLISTSENDTOCUSTOMER.Columns.Add(btn);
            btn.HeaderText = "Details";
            btn.Text = "Click Me";
            btn.Name = "btnshowdetails";
            btn.UseColumnTextForButtonValue = true;

            DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

            GVNEWCOLLECTIONLISTSENDTOCUSTOMER.Columns.Add(btn1);
            btn1.HeaderText = "EXPORT TO EXCEL SHEET";
            btn1.Text = "EXPORT";
            btn1.Name = "btnexporttoexcelsheet";
            btn1.UseColumnTextForButtonValue = true;

            DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();

            GVNEWCOLLECTIONLISTSENDTOCUSTOMER.Columns.Add(btn11);
            btn11.HeaderText = "Print";
            btn11.Text = "Print";
            btn11.Name = "btnPrint";
            btn11.UseColumnTextForButtonValue = true;


        }

        private void GVNEWCOLLECTIONLISTSENDTOCUSTOMER_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            BAL_booking bal = new BAL_booking();

            if (e.ColumnIndex == GVNEWCOLLECTIONLISTSENDTOCUSTOMER.Columns["btnshowdetails"].Index && e.RowIndex >= 0)
            {
                GVSENDTOCUSTLIST.Columns.Clear();
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _ncid = 0;
                _ncid = Convert.ToInt32(GVNEWCOLLECTIONLISTSENDTOCUSTOMER["ncid", e.RowIndex].Value.ToString());
                PNLNCSENDTOCUS.Visible = true;
                //GETNCLISTSENDTOCUSTOMERBYNCID
                LBLNCID.Text = _ncid.ToString();
                bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null; GVSENDTOCUSTLIST.DataSource = dt;
                dt = bal.GETNCLISTSENDTOCUSTOMERBYNCID("GETNCLISTcustomerresponsBYNCID", _ncid);
                GVNEWCOLLECTIONLISTSENDTOCUSTOMER.DataSource = null;
                if (dt.Rows.Count > 0)
                {
                    GVSENDTOCUSTLIST.DataSource = dt;
                    lblbrandname.Text = dt.Rows[0]["brandname"].ToString();
                    GVSENDTOCUSTLIST.Columns["brandname"].Visible = false;
                    GVSENDTOCUSTLIST.Columns["ncid"].Visible = false;
                    Common.gridcolor2(GVSENDTOCUSTLIST);


                    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                    GVSENDTOCUSTLIST.Columns.Add(btn);
                    btn.HeaderText = "Result";
                    btn.Text = "Pass";
                    btn.Name = "btnPass";
                    btn.UseColumnTextForButtonValue = true;

                    DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                    GVSENDTOCUSTLIST.Columns.Add(btn1);
                    btn1.HeaderText = "Resul";
                    btn1.Text = "Fail";
                    btn1.Name = "btnFail";
                    btn1.UseColumnTextForButtonValue = true;

                }



            }

            if (e.ColumnIndex == GVNEWCOLLECTIONLISTSENDTOCUSTOMER.Columns["btnexporttoexcelsheet"].Index && e.RowIndex >= 0)
            {
                //Export To Excell Sheet .,

                SaveFileDialog sfd = new SaveFileDialog();

                sfd.Filter = "Excel Documents (*.xls)|*.xls";

                sfd.FileName = "Export.xls"; // Default File Name

                if (sfd.ShowDialog() == DialogResult.OK)
                {

                    bal = new BAL_booking();
                    DataTable dt1 = new DataTable();
                    dt1 = bal.IU_bomlist("getallitemnewcolection11_ExportExcell", Convert.ToInt32(Convert.ToInt32(GVNEWCOLLECTIONLISTSENDTOCUSTOMER["ncid", e.RowIndex].Value.ToString())));


                    string HtmlBody = ExportDatatableToHtml(dt1);
                    Encoding utf16 = Encoding.GetEncoding(1254);
                    byte[] output = utf16.GetBytes(HtmlBody);

                    FileStream fs = new FileStream(sfd.FileName, FileMode.Create);
                    BinaryWriter bw = new BinaryWriter(fs);
                    bw.Write(output, 0, output.Length);
                    bw.Flush();
                    bw.Close();
                    fs.Close();
                    MessageBox.Show("Convert Export To Excell Sheet Successfully");
                }


            }


            if (e.ColumnIndex == GVNEWCOLLECTIONLISTSENDTOCUSTOMER.Columns["btnPrint"].Index && e.RowIndex >= 0)
            {
                //Export To Excell Sheet .,
                rptViewer r = new rptViewer();
                   

                bal = new BAL_booking();
                DataTable dt1 = new DataTable();
                dt1 = bal.IU_bomlist("getallitemnewcolection11_ExportExcell", Convert.ToInt32(Convert.ToInt32(GVNEWCOLLECTIONLISTSENDTOCUSTOMER["ncid", e.RowIndex].Value.ToString())));

                r = new rptViewer();

                r.View_Report("NewCollection", "", dt1, "l");
                r.Show();
                
            }
        }

        protected string ExportDatatableToHtml(DataTable dt)
        {
            StringBuilder strHTMLBuilder = new StringBuilder();

            strHTMLBuilder.Append("<html >");
            strHTMLBuilder.Append("<head>");
            strHTMLBuilder.Append("</head>");
            strHTMLBuilder.Append("<body>");

            strHTMLBuilder.Append("<table border='1px' cellpadding='1' cellspacing='1' bgcolor='lightyellow' style='font-   family:Garamond; font-size:Larger'>");
            strHTMLBuilder.Append("<tr >");
            foreach (DataColumn myColumn in dt.Columns)
            {
                strHTMLBuilder.Append("<td >");
                strHTMLBuilder.Append(myColumn.ColumnName);
                strHTMLBuilder.Append("</td>");
            }
            strHTMLBuilder.Append("</tr>");
            foreach (DataRow myRow in dt.Rows)
            {
                strHTMLBuilder.Append("<tr >");
                foreach (DataColumn myColumn in dt.Columns)
                {
                    strHTMLBuilder.Append("<td >");
                    strHTMLBuilder.Append(myRow[myColumn.ColumnName].ToString());
                    strHTMLBuilder.Append("</td>");
                }
                strHTMLBuilder.Append("</tr>");
            }
            //Close tags.  
            strHTMLBuilder.Append("</table>");
            strHTMLBuilder.Append("</body>");
            strHTMLBuilder.Append("</html>");
            string Htmltext = strHTMLBuilder.ToString();
            return Htmltext;
        }

        private void btnsendtocustomer_Click(object sender, EventArgs e)
        {
            //string _success = "";
            //if (radioButton4.Checked == true)
            //{
            //    _success = "PASS";
            //}
            //else if (radioButton3.Checked == true)
            //{
            //    _success = "FAIL";
            //}

            ////update purchase order
            //BAL_booking bal = new BAL_booking();
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            ////UPDATE 
            //foreach (DataGridViewRow rw in gvresponse.Rows)
            //{
            //    this.Text = "PLEASE WAIT... WHILE UPDATING.";
            //    this.Enabled = false;
            //    gvresponse.Enabled = false;


            //    Int32 _bomitemid = Convert.ToInt32(rw.Cells["ncitemid"].Value.ToString());
            //    var updatefabricitem = (from x in context.fabricnewcollectionitemdetails
            //                            where x.ncitemid == _bomitemid
            //                            select x).ToList();
            //    if (updatefabricitem.Count() > 0)
            //    {
            //        foreach (App_Code.fabricnewcollectionitemdetail c1 in updatefabricitem)
            //        {

            //            c1.customerremark = rw.Cells["customerremark"].Value.ToString();
            //            c1.customerdate = DateTime.Now;
            //            c1.success = _success;
            //            context.SubmitChanges();

            //        }

            //    }
            //}
            //MessageBox.Show("DATA UPDATE SUCCESSFULLY");


        }

        private void button3_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getall = (from x in context.fabricnewcollections
                          where x.ncid == Convert.ToInt32(LBLNCID.Text)
                          select x).ToList();
            if (getall.Count() > 0)
            {
                foreach (App_Code.fabricnewcollection f in getall)
                {
                    f.ncstatus = "CLOSED";
                    f.emailreference = txtbuyeremref.Text.Trim();
                    f.updatetime = DateTime.Now.ToString();
                    context.SubmitChanges();
                }

            }
            BAL_booking bal = new BAL_booking();
            DataTable dt = bal.GETNCLISTSENDTOCUSTOMERBYNCID("updateprocessstatusclosedbyncid", Convert.ToInt32(LBLNCID.Text));
        }

        private void GVSENDTOCUSTLIST_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (e.ColumnIndex == GVSENDTOCUSTLIST.Columns["btnpass"].Index && e.RowIndex >= 0)
            {
                Int32 _ncid = 0;
                _ncid = Convert.ToInt32(GVSENDTOCUSTLIST["ncitemid", e.RowIndex].Value.ToString());
                string _customerremark = GVSENDTOCUSTLIST["Customer Respons", e.RowIndex].Value.ToString();

                var updatefabricitem = (from x in context.fabricnewcollectionitemdetails
                                        where x.ncitemid == _ncid
                                        select x).ToList();
                if (updatefabricitem.Count() > 0)
                {
                    foreach (App_Code.fabricnewcollectionitemdetail c1 in updatefabricitem)
                    {

                        c1.customerremark = _customerremark.ToUpper();
                        c1.customerdate = DateTime.Now;
                        c1.success = "Pass";
                        context.SubmitChanges();

                    }

                }

                bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null; GVSENDTOCUSTLIST.DataSource = dt;
                dt = bal.GETNCLISTSENDTOCUSTOMERBYNCID("GETNCLISTcustomerresponsBYNCID", Convert.ToInt32(LBLNCID.Text));
                GVSENDTOCUSTLIST.DataSource = null;
                if (dt.Rows.Count > 0)
                {
                    GVSENDTOCUSTLIST.DataSource = dt;
                    lblbrandname.Text = dt.Rows[0]["brandname"].ToString();
                    GVSENDTOCUSTLIST.Columns["brandname"].Visible = false;
                    GVSENDTOCUSTLIST.Columns["ncid"].Visible = false;
                    Common.gridcolor2(GVSENDTOCUSTLIST);

                    GVSENDTOCUSTLIST.Columns.Clear();
                    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                    GVSENDTOCUSTLIST.Columns.Add(btn);
                    btn.HeaderText = "Result";
                    btn.Text = "Pass";
                    btn.Name = "btnPass";
                    btn.UseColumnTextForButtonValue = true;

                    DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                    GVSENDTOCUSTLIST.Columns.Add(btn1);
                    btn1.HeaderText = "Resul";
                    btn1.Text = "Fail";
                    btn1.Name = "btnFail";
                    btn1.UseColumnTextForButtonValue = true;


                }
            }
            if (e.ColumnIndex == GVSENDTOCUSTLIST.Columns["btnFail"].Index && e.RowIndex >= 0)
            {
                Int32 _ncid = 0;
                _ncid = Convert.ToInt32(GVSENDTOCUSTLIST["ncitemid", e.RowIndex].Value.ToString());
                string _customerremark = GVSENDTOCUSTLIST["Customer Respons", e.RowIndex].Value.ToString();

                var updatefabricitem = (from x in context.fabricnewcollectionitemdetails
                                        where x.ncitemid == _ncid
                                        select x).ToList();
                if (updatefabricitem.Count() > 0)
                {
                    foreach (App_Code.fabricnewcollectionitemdetail c1 in updatefabricitem)
                    {

                        c1.customerremark = _customerremark.ToUpper();
                        c1.customerdate = DateTime.Now;
                        c1.success = "Fail";
                        context.SubmitChanges();

                    }

                }
                GVSENDTOCUSTLIST.Columns.Clear();

                bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null; GVSENDTOCUSTLIST.DataSource = dt;
                dt = bal.GETNCLISTSENDTOCUSTOMERBYNCID("GETNCLISTcustomerresponsBYNCID", Convert.ToInt32(LBLNCID.Text));
                GVSENDTOCUSTLIST.DataSource = null;
                if (dt.Rows.Count > 0)
                {
                    GVSENDTOCUSTLIST.DataSource = dt;
                    lblbrandname.Text = dt.Rows[0]["brandname"].ToString();
                    GVSENDTOCUSTLIST.Columns["brandname"].Visible = false;
                    GVSENDTOCUSTLIST.Columns["ncid"].Visible = false;
                    Common.gridcolor2(GVSENDTOCUSTLIST);

                }
            }

        }
    }
}
