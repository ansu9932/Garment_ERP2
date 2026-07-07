using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Net.Mail;

namespace garment_erp2.TRIMS
{
    public partial class SearchTrimsReport : Form
    {
        DataTable sendingmail = new DataTable();
        DataTable dtmerge_exportexcell = new DataTable();
        public SearchTrimsReport()
        {
            InitializeComponent();
        }

        private void label26_Click(object sender, EventArgs e)
        {

        }

        private void SearchTrimsReport_Load(object sender, EventArgs e)
        {
            control_disable();
            Bind_Itemname();
            Bind_ItemReferecen();
            bind_merch();
            Bind_Suppliername();

        }

        private void control_disable()
        {
            txtitemname.Enabled = false;
            txtitemreferencename.Enabled = false;
            txtSupplierName.Enabled = false;
            dateTimePicker1.Enabled = false;
            dateTimePicker2.Enabled = false; ddlmerch.Enabled = false;
            dtpetadateonly.Enabled = false;

        }
        private void bind_merch()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.Getpodetails("bindallmerch");
            if (dt.Rows.Count > 0)
            {
                ddlmerch.DataSource = dt;
                ddlmerch.DisplayMember = "username";
                ddlmerch.ValueMember = "regid";
                //comboBox1.Items.Insert(0, "--select---");


            }

        }
        private void Bind_Itemname()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();


            var getitemname = (from x in context.createbomdetails
                               join x2 in context.trimssubcategorydetails
                               on x.trimssubcategoryid equals x2.trimssubcategoryid
                               where x2.subcategoryname != null
                               select new
                               {
                                   x2.subcategoryname,
                               }).ToList();

            if (getitemname.Count() > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < getitemname.Count(); i++)
                {

                    loc1.Insert(i, getitemname[i].subcategoryname.ToString());
                    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                }

                txtitemname.AutoCompleteCustomSource = loc1;
            }
            else { txtitemname.AutoCompleteCustomSource.Clear(); }

        }
        private void Bind_Suppliername()
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_fabricdetails1("bindallsuppliername");
            if (dt.Rows.Count > 0)
            {
                txtSupplierName.DataSource = dt;
                txtSupplierName.DisplayMember = "suppliername";
                txtSupplierName.ValueMember = "suppliername";

            }
            //garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();


            //var getitemname = (from x in context.trimsorderdetails
            //                   join x2 in context.trimssupplierdetails
            //                   on x.supplierid equals x2.supplierid
            //                   select new
            //                   {
            //                       x2.suppliername
            //                   }).Distinct().ToList();

            //if (getitemname.Count() > 0)
            //{
            //    AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
            //    for (int i = 0; i < getitemname.Count(); i++)
            //    {

            //        loc1.Insert(i, getitemname[i].suppliername.ToString());
            //        txtSupplierName.AutoCompleteCustomSource = loc1;
            //    }


            //}
            //else { txtSupplierName.AutoCompleteCustomSource.Clear(); }

        }


        private void Bind_ItemReferecen()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();


            var getitemname = (from x in context.createbomdetails
                               where x.itemreferencename != null
                               select new
                               {
                                   x.itemreferencename,
                               }).ToList();

            if (getitemname.Count() > 0)
            {
                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < getitemname.Count(); i++)
                {

                    loc1.Insert(i, getitemname[i].itemreferencename.ToString());
                    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                }

                txtitemreferencename.AutoCompleteCustomSource = loc1;
            }
            else { txtitemreferencename.AutoCompleteCustomSource.Clear(); }
        }

        private void BTNLPONO_Click(object sender, EventArgs e)
        {
            string _stauts = "";
            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            gvtrimsreport.DataSource = null;
            if (radioButton1.Checked == true)
            {
                _stauts = radioButton1.Text;
            }
            if (radioButton2.Checked == true)
            {
                _stauts = radioButton2.Text;
            }
            if (radioButton3.Checked == true)
            {
                _stauts = radioButton3.Text;
            }
            this.Text = this.Text + "     [Searching Please Wait...]";
            this.Enabled = false;

            if (chkdate.Checked == true)
            {
                //search datewise
                dt = bal.SerchTrimsDatewisebystatus("searchdatewisetrimsreport", Convert.ToDateTime(dateTimePicker1.Text.Trim()).ToString("dd/MMM/yyyy"), Convert.ToDateTime(dateTimePicker2.Text.Trim()).ToString("dd/MMM/yyyy"), _stauts);
            }
            else
            {
                dt = bal.Getcatelogwisesum("purchaseorderbystatus", _stauts);
            }
            if (checkBox1.Checked == true)
            {
                if (txtSupplierName.Text != "")
                {
                    DataView dv11 = new DataView();
                    dv11 = dt.DefaultView;
                    dv11.RowFilter = "supliername= '" + txtSupplierName.Text.Trim().ToUpper() + "'";
                    dt = dv11.ToTable();

                }
            }
            if (chkitemname.Checked == true)
            {
                if (txtitemname.Text != "")
                {
                    DataView dv = new DataView();
                    dv = dt.DefaultView;
                    dv.RowFilter = "subcategoryname= '" + txtitemname.Text.Trim().ToUpper() + "'";
                    dt = dv.ToTable();

                }
            }
            if (chkitemref.Checked == true)
            {
                if (txtitemreferencename.Text != "")
                {
                    DataView dv12 = new DataView();
                    dv12 = dt.DefaultView;
                    dv12.RowFilter = "itemreferencename= '" + txtitemreferencename.Text.Trim().ToUpper() + "'";
                    dt = dv12.ToTable();
                }
            }
            if (chkmerch.Checked == true)
            {
                if (chkmerch.Checked == true)
                {

                    DataView dv141 = new DataView();
                    dv141 = dt.DefaultView;
                    dv141.RowFilter = "username= '" + ddlmerch.Text.Trim().ToUpper() + "'";
                    dt = dv141.ToTable();
                }
            }
            if (dt.Rows.Count > 0)
            {
                dtmerge_exportexcell = dt;

                gvtrimsreport.DataSource = dt;
                this.Text = "SEARCH TRIMS REPORT";
                this.Enabled = true;

                Common.gridcolor1(gvtrimsreport);

            }
            else
            {
                dtmerge_exportexcell = dt;
                gvtrimsreport.DataSource = dt;
                this.Text = "SEARCH TRIMS REPORT";
                this.Enabled = true;
                MessageBox.Show("MATCHE DATA NOT FOUND!", "Search Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                txtSupplierName.Enabled = true; txtSupplierName.Focus();
            }
            else if (checkBox1.Checked == false)
            {
                txtSupplierName.Enabled = false; txtSupplierName.Text = "";
            }
        }

        private void chkitemname_CheckedChanged(object sender, EventArgs e)
        {
            if (chkitemname.Checked == true)
            {

                txtitemname.Enabled = true; txtitemname.Focus();
            }
            else if (chkitemname.Checked == false)
            {
                txtitemname.Enabled = false; txtitemname.Text = "";
            }
        }

        private void chkitemref_CheckedChanged(object sender, EventArgs e)
        {
            if (chkitemref.Checked == true)
            {

                txtitemreferencename.Enabled = true; txtitemreferencename.Focus();
            }
            else if (chkitemref.Checked == false)
            {
                txtitemreferencename.Enabled = false; txtitemreferencename.Text = "";
            }
        }

        private void chkmerch_CheckedChanged(object sender, EventArgs e)
        {
            if (chkmerch.Checked == true)
            {

                ddlmerch.Enabled = true; ddlmerch.Focus();
            }
            else if (chkmerch.Checked == false)
            {

                ddlmerch.Enabled = false; ddlmerch.Text = "";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            control_disable();
        }

        private void chkdate_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdate.Checked == true)
            {
                dateTimePicker1.Enabled = true; dateTimePicker2.Enabled = true; dateTimePicker1.Focus();
            }
            else if (chkdate.Checked == false)
            {
                dateTimePicker1.Enabled = false; dateTimePicker2.Enabled = false;
            }
        }

        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(gvtrimsreport.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < gvtrimsreport.Rows.Count - 1; i++)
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

                ToCsV(gvtrimsreport, sfd.FileName);
            }
            MessageBox.Show("Data Exported");
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gvtrimsreport_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex + 1).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void gvtrimsreport_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == System.Windows.Forms.Keys.F8)
            {
                BINDFORCASTORDER();
            }

        }

        private void BINDFORCASTORDER()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            gvtrimsreport.DataSource = null;
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("forcasttrimslist");
            if (dt.Rows.Count > 0)
            {
                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    var chkstock = (from x in context.trimsgoodsreceiveditemdetails
                                    where x.lpono == Convert.ToInt32(dt.Rows[j]["lpono"].ToString())
                                    select x).ToList();

                    if (chkstock.Count() > 0)
                    {
                        var update = (from x in context.trimsorderitemdetails
                                      where x.lpono == Convert.ToInt32(chkstock[0].lpono)
                                      select x).ToList();
                        if (update.Count() > 0)
                        {
                            foreach (App_Code.trimsorderitemdetail tm in update)
                            {
                                tm.status = "IN HOUSE";
                                context.SubmitChanges();
                            }
                        }

                        var update1 = (from x in context.trimsorderdetails
                                       where x.lpono == Convert.ToInt32(chkstock[0].lpono)
                                       select x).ToList();
                        if (update1.Count() > 0)
                        {
                            foreach (App_Code.trimsorderdetail tm in update1)
                            {
                                tm.status = "IN HOUSE";
                                context.SubmitChanges();
                            }
                        }
                    }
                }
                gvtrimsreport.DataSource = dt;
                Common.gridcolor1(gvtrimsreport);
            }
        }

        private void chketadate_CheckedChanged(object sender, EventArgs e)
        {
            gvtrimsreport.DataSource = null;
            if (chketadate.Checked == true)
            {
                DataTable dt = new DataTable();
                BAL_booking bal = new BAL_booking();
                dt = bal.getalletadatewiselist("getalletadatewiselist");
                if (dt.Rows.Count > 0)
                {
                    gvtrimsreport.DataSource = dt;
                    sendingmail = dt;
                    Common.gridcolor1(gvtrimsreport);

                }
            }
            else if (chketadate.Checked == false)
            {
                gvtrimsreport.DataSource = null;
                control_disable();
                Bind_Itemname();
                Bind_ItemReferecen();
                bind_merch();
                Bind_Suppliername();
            }
        }

        private void chketdateonly_CheckedChanged(object sender, EventArgs e)
        {
            if (chketdateonly.Checked == true)
            {
                dtpetadateonly.Enabled = true;
                dtpetadateonlyto.Enabled = true;
            }
            else if (chketdateonly.Checked == false)
            {
                dtpetadateonly.Enabled = false;
                dtpetadateonlyto.Enabled = false;
            }
        }

        private void dtpetadateonly_CloseUp(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            gvtrimsreport.DataSource = null;
            dt = bal.getalletadatewiselistbyetadate("getalletadatewiselistbyetadate", Convert.ToDateTime(dtpetadateonly.Text).ToString("MM/dd/yyyy").ToString());
            if (dt.Rows.Count > 0)
            {
                gvtrimsreport.DataSource = dt;
                sendingmail = dt;
                Common.gridcolor1(gvtrimsreport);
                
            }
        }

        private void dtpetadateonly_ValueChanged(object sender, EventArgs e)
        {

        }
        private void sendingmailtomerchandiser(DataTable dt)
        {

            //string _fromemailid = getcompanyname(dt.Rows[0]["USERNAME"].ToString());
            StringBuilder stringBuilder = new StringBuilder();

            string tab = "\t";

            StringBuilder sb = new StringBuilder();

            sb.AppendLine("<html>");
            sb.AppendLine(tab + "<body>");
            sb.AppendLine(tab + tab + "<table border=1>");

            // headers.
            sb.Append(tab + tab + tab + "<tr>");

            foreach (DataColumn dc in dt.Columns)
            {
                sb.AppendFormat("<td>{0}</td>", dc.ColumnName);
            }

            sb.AppendLine("</tr>");

            // data rows
            foreach (DataRow dr in dt.Rows)
            {
                sb.Append(tab + tab + tab + "<tr>");

                foreach (DataColumn dc in dt.Columns)
                {
                    string cellValue = dr[dc] != null ? dr[dc].ToString() : "";
                    sb.AppendFormat("<td>{0}</td>", cellValue);
                }

                sb.AppendLine("</tr>");
            }

            sb.AppendLine(tab + tab + "</table>");
            sb.AppendLine(tab + "</body>");
            sb.AppendLine("</html>");
            string _companyid = Common.companyid;
            try
            {
                SmtpClient client = new SmtpClient("smtp.fashions4ever.ae");
                client.Port = 587;
                client.EnableSsl = false;
                client.Timeout = 100000;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = true;
                client.Credentials = new System.Net.NetworkCredential(
                  "erp@fashionsforever.ae", "sohel007");
                MailMessage msg = new MailMessage();
                //_fromemailid
                msg.To.Add("erp@fashionsforever.ae");
                msg.From = new MailAddress("erp@fashionsforever.ae");
                msg.Subject = "ETA DATE WISE REPORT - TRIMS SECTION";
                //msg.Body = "demo";
                msg.IsBodyHtml = true;
                msg.Body = tab + tab + sb.ToString();

                //msg.Body = stringBuilder.ToString();
                //mail.Body = "<html><body><p><font color=blue>ERP - DEMO</font></p><br>"
                //+ "<tr><td>USER NAME </td><TD>" + Common.username1 + "</TD></tr></ul></b></font></body></html>";
                //+"<tr><td colospan=2>THIS MAIL SENT(AUTO) FROM ERP SYSTEM</td></tr></ul></b></font></body></html>";

                client.Send(msg);
                MessageBox.Show("Successfully Sent Message.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        private void button3_Click(object sender, EventArgs e)
        {
            sendingmailtomerchandiser(sendingmail);
            
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            gvtrimsreport.DataSource = null;
            dt = bal.getalletadatewiselistbyetadate1("getalletadatewiselistbyetadate1", Convert.ToDateTime(dtpetadateonly.Text).ToString("MM/dd/yyyy").ToString(), Convert.ToDateTime(dtpetadateonlyto.Text).ToString("MM/dd/yyyy").ToString());
            if (dt.Rows.Count > 0)
            {
                gvtrimsreport.DataSource = dt;
                sendingmail = dt;
                Common.gridcolor1(gvtrimsreport);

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

        private void button5_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                string HtmlBody = ExportDatatableToHtml(dtmerge_exportexcell);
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
        private void ToCsV1(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(gvtrimsreport.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < gvtrimsreport.Rows.Count - 1; i++)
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

        private void dateTimePicker3_CloseUp(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            gvtrimsreport.DataSource = null;
            dt = bal.getdatewiselpolist1("getdatewiselpolist", Convert.ToDateTime(dateTimePicker3.Text).ToString("dd/MM/yyyy").ToString(), Convert.ToDateTime(dateTimePicker3.Text).ToString("dd/MM/yyyy").ToString());
            if (dt.Rows.Count > 0)
            {
                gvtrimsreport.DataSource = dt;
                Common.gridcolor2(gvtrimsreport);

            }
        }

        private void chkunapproved_CheckedChanged(object sender, EventArgs e)
        {
            if (chkunapproved.Checked == true)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                gvtrimsreport.DataSource = dt;
                dt = bal.lpolistbyunapproved("lpolistbyunapproved");
                if(dt.Rows.Count > 0)
                {
                    gvtrimsreport.DataSource = dt; dtmerge_exportexcell = dt;
                    Common.gridcolor1(gvtrimsreport);
                }

            }
            else if (chkunapproved.Checked==false)
            {
                gvtrimsreport.DataSource = null;
                
            }
        }

    }
}
