using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using Excel = Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;
using System.Reflection;
using System.Net.Mail;
using System.Net;

using System.Text.RegularExpressions;
using garment_erp2.App_Code;

namespace garment_erp2
{
    public partial class Form3 : Form
    {
        //SqlConnection ConnectionString;

        string ConnectionString = "Data Source=DESKTOP-34L2I2C\\SQLEXPRESS;Initial Catalog=trouser;Persist Security Info=True;User ID=euro;Password=euro";
        string str;

        public Form3()
        {
            InitializeComponent();



        }

        private void Form3_Load(object sender, EventArgs e)
        {
            //DataTable dt = new DataTable();
            //SqlCommand cmd = new SqlCommand();

            //treeView1.Nodes.Add("Please select any table");

            //treeView1.Nodes.Clear();

            //SqlConnection con = new SqlConnection(ConnectionString);
            //con.Open();

            //cmd.CommandTimeout = 1000;
            //cmd.Connection = con;
            //str = "select (pono + '/ ' + productname + '/ ' + brandname) productname from generatepo as g,styleordernumber as s1 where g.pono='7920' and s1.styleorderid=g.bookno";
            //cmd.CommandText = str;
            //cmd = new SqlCommand(str, con);
            //SqlDataAdapter da = new SqlDataAdapter(cmd);

            //try
            //{
            //    da.Fill(dt);
            //    if (dt.Rows.Count > 0)
            //    {
            //        for (int j = 0; j < dt.Rows.Count; j++)
            //        {
            //            treeView1.Nodes.Add(dt.Rows[j]["productname"].ToString());


            //        }
            //    }

            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}
            //finally
            //{
            //    con.Close();
            //    cmd.Dispose();
            //}
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {


            //DataTable dt = new DataTable();
            //SqlCommand cmd = new SqlCommand();


            //SqlConnection con = new SqlConnection(ConnectionString);
            //con.Open();

            //cmd.CommandTimeout = 1000;
            //cmd.Connection = con;
            //str = "select trimscategoryname as categoryname from trimscategorydetails  where trimscategoryid!='4' ";
            //cmd.CommandText = str;
            //cmd = new SqlCommand(str, con);
            //SqlDataAdapter da = new SqlDataAdapter(cmd);
            //treeView1.SelectedNode.Nodes.Clear();

            //try
            //{
            //    da.Fill(dt);

            //    if (dt.Rows.Count > 0)
            //    {
            //        for (int j = 0; j < dt.Rows.Count; j++)
            //        {
            //            //treeView1.Nodes.Add(dt.Rows[j]["categoryname"].ToString());
            //            treeView1.SelectedNode.Nodes.Add(dt.Rows[j]["categoryname"].ToString());
            //            //treeView1.ExpandAll();
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}
            //finally
            //{
            //    con.Close();
            //    cmd.Dispose();
            //}

        }
        private void treeView1_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {

            //DataTable dt = new DataTable();
            //dataGridView1.DataSource = null;
            //SqlCommand cmd = new SqlCommand();
            //SqlConnection con = new SqlConnection(ConnectionString);
            //con.Open();

            //cmd.CommandTimeout = 1000;
            //cmd.Connection = con;

            //str = "select tm1.trimscategoryname as categoryname ,date,styleorderid as bookno,g.pono,tm.subcategoryname as itemname,itemreferencename,etfno,consuption,shadereference,color,reserveqty,unitinqty,status, lpono,vesselselingdate  from createbomdetails as c,trimssubcategorydetails as tm,generatepo as g ,trimscategorydetails as tm1  where c.trimssubcategoryid=tm.trimssubcategoryid and tm1.trimscategoryid=tm.trimscategoryid  and c.styleorderid='277' and g.bookno=c.styleorderid and g.pono='7920'";
            //cmd.CommandText = str;
            //cmd = new SqlCommand(str, con);
            //SqlDataAdapter da = new SqlDataAdapter(cmd);
            //try
            //{
            //    da.Fill(dt);
            //    if (dt.Rows.Count > 0)
            //    {
            //        dataGridView1.DataSource = dt;
            //    }
            //}
            //catch (Exception ex)
            //{
            //    throw ex;
            //}
            //finally
            //{
            //    con.Close();
            //    cmd.Dispose();
            //}

        }

        private void treeView1_AfterCheck(object sender, TreeViewEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Excel.Application oXL;
            Excel._Workbook oWB;
            Excel._Worksheet oSheet;
            Excel.Range oRange;
            try
            {
                oXL = (Excel.Application)Marshal.GetActiveObject("Excel.Application");
            }
            catch (COMException ex)
            {
                oXL = new Excel.Application();
            }
            //Object missing = System.Reflection.Missing.Value;

            try
            {
                int z = 0;
                int ks = 59;
                oXL.Visible = false;

                oWB = (Excel._Workbook)(oXL.Workbooks.Add(Missing.Value));

                oSheet = (Excel._Worksheet)oWB.ActiveSheet;

                oSheet.Unprotect("");
                oRange = oSheet.get_Range("A1", "Z100");
                oSheet.get_Range("A1", "Z100").Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlLineStyleNone;

                oSheet.get_Range("A1", "A1").ColumnWidth = 3;
                oSheet.get_Range("H6", "H6").ColumnWidth = 0;
                //oSheet.get_Range("B2", "I" + Convert.ToString(ks - 1)).Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;

                BAL_booking bal = new BAL_booking();
                DataTable ds = new DataTable();
                ds = bal.IU_bomlist1("sizebreakdowninexcel");
                if (ds != null && ds.Rows.Count > 0)
                {
                    oSheet.get_Range("B2", "I" + Convert.ToString(ds.Rows.Count - 2)).Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;

                    oSheet.Cells[2, 2] = "SIZE";
                    oSheet.Cells[3, 2] = "ORDER QTY";
                    oSheet.Cells[4, 2] = "CUT QTY ";
                    oSheet.Cells[5, 2] = "TOTAL";
                    Int32 _cqty = 0;
                    Int32 _oqty = 0;
                    for (int k = 0; k < ds.Rows.Count; k++)
                    {

                        oSheet.Cells[2, 3 + (k)] = ds.Rows[k]["waist"].ToString();
                        oSheet.Cells[3, 3 + (k)] = ds.Rows[k]["orderqty"].ToString();
                        oSheet.Cells[4, 3 + (k)] = ds.Rows[k]["cutqty"].ToString();
                        _oqty += Convert.ToInt32(ds.Rows[k]["orderqty"].ToString());
                        _cqty += Convert.ToInt32(ds.Rows[k]["cutqty"].ToString());
                        //oSheet.get_Range("B2", "I" + Convert.ToString(z)).Borders.LineStyle = Microsoft.Office.Interop.Excel.XlLineStyle.xlContinuous;


                    }
                    oSheet.Cells[3, 3 + (ds.Rows.Count)] = _oqty.ToString();
                    oSheet.Cells[4, 3 + (ds.Rows.Count)] = _cqty.ToString();


                }

                oSheet.PageSetup.LeftMargin = 0.5;
                oSheet.PageSetup.RightMargin = 0.5;
                oSheet.PageSetup.BottomMargin = 0.5;
                oSheet.PageSetup.TopMargin = 1.8;
                oSheet.PageSetup.PaperSize = Microsoft.Office.Interop.Excel.XlPaperSize.xlPaperA4;
                oSheet.PageSetup.Orientation = Microsoft.Office.Interop.Excel.XlPageOrientation.xlPortrait;
                oXL.Visible = true;

            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            var get = (from x in context.generatepos
                       select new
                       {
                           x.garmentdeleverdate,
                           x.poid
                       }).ToList();

            for (int k = 0; k < get.Count(); k++)
            {
                var update = (from x in context.generatepos
                              where x.poid == Convert.ToInt32(get[k].poid)
                              select x).ToList();
                if (update.Count() > 0)
                {
                    string _gmtdate = Convert.ToDateTime(get[k].garmentdeleverdate).ToString("dd/MMMM/yyyy");

                    foreach (App_Code.generatepo up in update)
                    {
                        up.garmentdeleverdate = _gmtdate.ToString();
                        context.SubmitChanges();

                    }
                }
            }


        }

        private void button4_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_bomlist1("TEMP");
            for (int k = 0; k <= dt.Rows.Count; k++)
            {
                var update = (from x in context.createbomdetails
                              where x.bomitemid == Convert.ToInt32(dt.Rows[k]["bomitemid"].ToString())
                              select x).ToList();
                if (update.Count() > 0)
                {

                    foreach (App_Code.createbomdetail up in update)
                    {
                        up.grvno = dt.Rows[k]["grvno"].ToString();
                        up.grvdate = dt.Rows[k]["date"].ToString();
                        up.status = "IN HOUSE";
                        up.invoiceno = dt.Rows[k]["invoiceno"].ToString();
                        context.SubmitChanges();

                    }
                }
            }


        }




        private Dictionary<int, Dictionary<int, string>> ClipBoardValues(string clipboardValue)
        {
            Dictionary<int, Dictionary<int, string>> copyValues = new Dictionary<int, Dictionary<int, string>>();

            String[] lines = clipboardValue.Split('\n');

            for (int i = 0; i <= lines.Length - 1; i++)
            {
                copyValues[i] = new Dictionary<int, string>();
                String[] lineContent = lines[i].Split('\t');

                //if an empty cell value copied, then set the dictionay with an empty string
                //else Set value to dictionary
                if (lineContent.Length == 0)
                    copyValues[i][0] = string.Empty;
                else
                {
                    for (int j = 0; j <= lineContent.Length - 1; j++)
                        copyValues[i][j] = lineContent[j];
                }
            }
            return copyValues;
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);
        }
        private void button6_Click(object sender, EventArgs e)
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.IU_bomlist1("getallitemnewcolection1111");
            StringBuilder stringBuilder = new StringBuilder();

            string tab = "\t";

            StringBuilder sb = new StringBuilder();

            sb.AppendLine("<html>");
            sb.AppendLine(tab + "<body>");
            sb.AppendLine(tab + tab + "<table border=2>");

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

            try
            {
                SmtpClient client = new SmtpClient("smtp.fashions4ever.ae");
                client.Port = 587;
                client.EnableSsl = false;
                client.Timeout = 100000;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = true;
                client.Credentials = new NetworkCredential(
                  "erp@fashions4ever.ae", "sohel007");
                MailMessage msg = new MailMessage();
                msg.To.Add("erp@fashions4ever.ae");
                msg.From = new MailAddress("erp@fashions4ever.ae");
                msg.Subject = "ERP DEMO AUTO";
                //msg.Body = "demo";
                msg.IsBodyHtml = true;
                msg.Body = sb.ToString();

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

            //SmtpClient server = new SmtpClient();
            //server.Port = 587;
            //server.EnableSsl = true;
            //server.Host = "smtp.fashions4ever.ae";
            //server.Credentials = new System.Net.NetworkCredential("erp@fashions4ever.ae", "sohel007");
            ////server.UseDefaultCredentials = false;
            ////senderemailid
            //MailMessage mail = new MailMessage();
            //mail.From = new MailAddress("erp@fashions4ever.ae");

            //mail.To.Add("smpl@eurotrs.ae");
            ////mail.CC.Add("euro_trs@emirates.net.ae");

            //mail.Subject = "ERP - DEMO ERP";
            //mail.Body = "<html><body><p><font color=blue>ERP - DEMO</font></p><br>"
            //  + "<tr><td colospan=2>THIS MAIL SENT(AUTO) FROM ERP SYSTEM</td></tr></ul></b></font></body></html>";


            //mail.IsBodyHtml = true;

            //try
            //{
            //    server.Send(mail);
            //    MessageBox.Show("SENT");
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}

        }

        private void button7_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //var getalletfstock = (from x in context.fabricstoredetails
            //                      select new
            //                      {
            //                          x.etfno
            //                      }).ToList();
            //if (getalletfstock.Count() > 0)
            //{
            //    for (int i = 0; i < getalletfstock.Count(); i++)
            //    {
            //        var getsuppliername = (from x in context.supplierdetails
            //                               join x2 in context.supplieretfdetails
            //                               on x.supplierid equals x2.supplierid
            //                               where x2.newetfno1 == getalletfstock[i].etfno
            //                               select new
            //                               {
            //                                   x.suppliername,
            //                               }).ToList();
            //        if (getsuppliername.Count() > 0)
            //        {
            //            var getalletfstock1 = (from x in context.fabricstoredetails
            //                                   where x.etfno == getalletfstock[i].etfno
            //                                   select x).ToList();
            //            if (getalletfstock1.Count() > 0)
            //            {
            //                foreach (App_Code.fabricstoredetail f in getalletfstock1)
            //                {
            //                    f.suppliername = getsuppliername[0].suppliername.ToUpper();
            //                    context.SubmitChanges();
            //                }
            //            }
            //        }


            //    }
            //}

            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.Getpklist("getallshowroom");
            for (int k = 0; k < dt.Rows.Count; k++)
            {
                var getallbyetfno = (from x in context.fabricstoredetails
                                     where x.etfno == dt.Rows[k]["etfno"].ToString()
                                     select x).ToList();
                if (getallbyetfno.Count() > 0)
                {
                    foreach (App_Code.fabricstoredetail s in getallbyetfno)
                    {
                        s.categoryname = dt.Rows[k]["categoryname"].ToString();
                        s.subcategoryname = dt.Rows[k]["subcategoryname"].ToString();
                        s.weight = dt.Rows[k]["weight"].ToString();
                        s.productname = dt.Rows[k]["fabricproductname"].ToString();
                        context.SubmitChanges();
                    }
                }
            }

        }

        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void button9_Click(object sender, EventArgs e)
        {
            //FABRIC INWORD
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_bomlist1("FABRICINWORD");
            decimal _balqty = decimal.Zero;
            DataTable chkdtetfhis = new DataTable();

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                chkdtetfhis = bal.getbomdetailsbybookandpowise("CHKgetetfhistrydetails_new", dt.Rows[i]["ETFNO"].ToString(), dt.Rows[i]["COLOR"].ToString());

                //chkdtetfhis = bal.getbomdetailsbybookandpowise("CHKgetetfhistrydetails_new", dtetfhis.Rows[k]["ETFNO"].ToString(), dtetfhis.Rows[k]["COLOR"].ToString());
                if (chkdtetfhis.Rows.Count > 0)
                {
                    _balqty = Convert.ToDecimal(dt.Rows[i]["inword"].ToString()) + Convert.ToDecimal(chkdtetfhis.Rows[0]["balanceqty"].ToString());

                    //}
                    App_Code.fabricetfhistryreport h = new garment_erp2.App_Code.fabricetfhistryreport()
                    {
                        inhousedate = dt.Rows[i]["datetime"].ToString(),
                        issueddate = null,
                        pono = null,
                        inhouseqty = Convert.ToDecimal(dt.Rows[i]["inword"].ToString()),
                        balanceqty = Convert.ToDecimal(_balqty),
                        color = dt.Rows[i]["color"].ToString(),
                        etfno = dt.Rows[i]["etfno"].ToString(),
                        factoryname = "EURO",
                        issuedqty = decimal.Zero,
                        lpono = Convert.ToInt32(dt.Rows[i]["LPONO"].ToString()),
                        totalrolls = Convert.ToInt32(chkdtetfhis.Rows[0]["totalrolls"].ToString()) + Convert.ToInt32(dt.Rows[i]["totalroll"].ToString()),
                    };
                    context.fabricetfhistryreports.InsertOnSubmit(h);
                    context.SubmitChanges();

                }
                else
                {
                    //}
                    App_Code.fabricetfhistryreport h = new garment_erp2.App_Code.fabricetfhistryreport()
                    {
                        inhousedate = dt.Rows[i]["datetime"].ToString(),
                        issueddate = null,
                        pono = null,
                        inhouseqty = Convert.ToDecimal(dt.Rows[i]["inword"].ToString()),
                        balanceqty = Convert.ToDecimal(dt.Rows[i]["inword"].ToString()),
                        color = dt.Rows[i]["color"].ToString(),
                        etfno = dt.Rows[i]["etfno"].ToString(),
                        factoryname = "EURO",
                        issuedqty = decimal.Zero,
                        lpono = Convert.ToInt32(dt.Rows[i]["LPONO"].ToString()),
                        totalrolls = Convert.ToInt32(dt.Rows[i]["totalroll"].ToString()),

                    };
                    context.fabricetfhistryreports.InsertOnSubmit(h);
                    context.SubmitChanges();
                }
            }
            MessageBox.Show("inword updated");

        }
        public void Manage_HistryReport(string etfno, string color, decimal _issuedqty, string _pono, string _FCYNAME)
        {
            BAL_booking bal = new BAL_booking();
            App_Code.erpdbDataContext context = new erpdbDataContext();
            DataTable chkdtetfhis = new DataTable();
            chkdtetfhis = bal.getbomdetailsbybookandpowise("CHKgetetfhistrydetails_new", etfno.Trim(), color.Trim());
            if (chkdtetfhis.Rows.Count > 0)
            {
                try
                {
                    App_Code.fabricetfhistryreport fm = new fabricetfhistryreport()
                    {

                        issueddate = DateTime.Now.ToString("dd/MMM/yyyy"),
                        color = color,
                        etfno = etfno,
                        factoryname = _FCYNAME,
                        issuedqty = Convert.ToDecimal(_issuedqty),
                        pono = _pono.Trim(),
                        regid = Common.UserID,
                        balanceqty = Convert.ToDecimal(chkdtetfhis.Rows[0]["balanceqty"].ToString()) - Convert.ToDecimal(_issuedqty),
                        totalrolls = Convert.ToInt32(chkdtetfhis.Rows[0]["totalrolls"].ToString()) - Convert.ToInt32(1),

                    };
                    context.fabricetfhistryreports.InsertOnSubmit(fm);
                    context.SubmitChanges();
                }
                catch (Exception e1)
                {
                    MessageBox.Show(e1.Message);
                }
            }
        }
        private void button10_Click(object sender, EventArgs e)
        {
            //FABRIC outWORD
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt1 = new DataTable();
            dt1 = null;
            decimal balq = new decimal();

            //dt1 = bal.OUTWORDENTRY("FABRICISSUED", dt.Rows[i]["etfno"].ToString(), dt.Rows[i]["color"].ToString(), Convert.ToInt32(dt.Rows[i]["lpono"].ToString()));
            dt1 = bal.IU_bomlist1("FABRICISSUED");
            if (dt1.Rows.Count > 0)
            {
                for (int j = 0; j < dt1.Rows.Count; j++)
                {
                    Manage_HistryReport(dt1.Rows[j]["ETFNO"].ToString(), dt1.Rows[j]["color"].ToString(), Convert.ToDecimal(dt1.Rows[j]["outword"].ToString()), dt1.Rows[j]["pono"].ToString(), dt1.Rows[j]["FACTORYNAME"].ToString());

                }
            }

            MessageBox.Show("inword updated");

        }

        private void button11_Click(object sender, EventArgs e)
        {
            //FABRIC INWORD
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_bomlist1("TRIMSINWORD");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                App_Code.trimshistryreport h = new garment_erp2.App_Code.trimshistryreport()
                {

                    date = dt.Rows[i]["date"].ToString(),

                    pono = null,
                    inword = Convert.ToDecimal(dt.Rows[i]["inword"].ToString()),
                    balanceqty = Convert.ToDecimal(dt.Rows[i]["inword"].ToString()),
                    color = dt.Rows[i]["color"].ToString(),
                    itemname = dt.Rows[i]["itemname"].ToString(),
                    itemreferencename = dt.Rows[i]["itemreferencename"].ToString(),
                    shadreferencename = dt.Rows[i]["shadereferencename"].ToString(),
                    unitinqty = dt.Rows[i]["unitinqty"].ToString(),
                    size = dt.Rows[i]["size"].ToString(),
                    outword = decimal.Zero,
                    username = Common.Username1,
                    factoryname = "EURO",
                    lpono = Convert.ToInt32(dt.Rows[i]["LPONO"].ToString()),

                };
                context.trimshistryreports.InsertOnSubmit(h);
                context.SubmitChanges();
            }
            MessageBox.Show("inword updated");

        }

        private void button12_Click(object sender, EventArgs e)
        {
            //FABRIC outWORD
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            DataTable dt1 = new DataTable();
            dt1 = null;
            decimal balq = new decimal();

            dt = bal.IU_bomlist1("TRIMSINWORD");

            for (int i = 0; i < dt.Rows.Count; i++)
            {
                dt1 = bal.OUTWORDENTRY("FABRICISSUED", dt.Rows[i]["etfno"].ToString(), dt.Rows[i]["color"].ToString(), Convert.ToInt32(dt.Rows[i]["lpono"].ToString()));
                if (dt1.Rows.Count > 0)
                {
                    for (int j = 0; j < dt1.Rows.Count; j++)
                    {
                        if (j == 0)
                        {
                            balq = Convert.ToDecimal(dt.Rows[i]["inword"].ToString()) - Convert.ToDecimal(dt1.Rows[j]["outword"].ToString());
                        }
                        else
                        {
                            balq = balq - Convert.ToDecimal(dt1.Rows[j]["outword"].ToString());
                        }

                        App_Code.fabricetfhistryreport h = new garment_erp2.App_Code.fabricetfhistryreport()
                        {
                            inhousedate = dt1.Rows[j][0].ToString(),
                            issueddate = dt1.Rows[j][0].ToString(),
                            pono = dt1.Rows[j]["PONO"].ToString(),
                            balanceqty = balq,
                            color = dt1.Rows[j]["color"].ToString(),
                            etfno = dt1.Rows[j]["etfno"].ToString(),
                            factoryname = dt1.Rows[j]["FACTORYNAME"].ToString(),
                            issuedqty = Convert.ToDecimal(dt1.Rows[j]["outword"].ToString()),
                            lpono = Convert.ToInt32(dt1.Rows[j]["LPONO"].ToString()),

                        };
                        context.fabricetfhistryreports.InsertOnSubmit(h);
                        context.SubmitChanges();
                    }
                }

            }
            MessageBox.Show("inword updated");

        }

        private void button13_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            DataTable dt1 = new DataTable();
            dt1 = null;
            decimal balq = new decimal();

            dt = bal.IU_bomlist1("FABRICINWORD");
            for (int i = 0; i < dt.Rows.Count; i++)
            {
                dt1 = bal.OUTWORDENTRY("FABRICISSUED", dt.Rows[i]["etfno"].ToString(), dt.Rows[i]["color"].ToString(), Convert.ToInt32(dt.Rows[i]["lpono"].ToString()));
                if (dt1.Rows.Count > 0)
                {
                    for (int j = 0; j < dt1.Rows.Count; j++)
                    {

                        //if (j == 0)
                        //{

                        //    balq = Convert.ToDecimal(dt.Rows[i]["inword"].ToString()) - Convert.ToDecimal(dt1.Rows[j]["outword"].ToString());

                        //}
                        //else
                        //{
                        //    balq = balq - Convert.ToDecimal(dt1.Rows[j]["outword"].ToString());
                        //}

                        App_Code.fabricetfhistryreport h = new garment_erp2.App_Code.fabricetfhistryreport()
                        {
                            inhousedate = dt1.Rows[j][0].ToString(),
                            issueddate = dt1.Rows[j][0].ToString(),
                            pono = dt1.Rows[j]["PONO"].ToString(),
                            balanceqty = balq,
                            color = dt1.Rows[j]["color"].ToString(),
                            etfno = dt1.Rows[j]["etfno"].ToString(),
                            factoryname = dt1.Rows[j]["FACTORYNAME"].ToString(),
                            issuedqty = Convert.ToDecimal(dt1.Rows[j]["outword"].ToString()),
                            lpono = Convert.ToInt32(dt1.Rows[j]["LPONO"].ToString()),

                        };
                        context.fabricetfhistryreports.InsertOnSubmit(h);
                        context.SubmitChanges();
                    }
                }

            }
            MessageBox.Show("inword updated");

        }

        private void button14_Click(object sender, EventArgs e)
        {


        }
        private void button15_Click(object sender, EventArgs e)
        {


        }

        private void button16_Click(object sender, EventArgs e)
        {

        }

        private void btnupatesize_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            var getall = (from x in context.breakdownsheets
                          where x.pono == Convert.ToInt32(textBox1.Text.Trim())
                          select x).ToList();

            if (getall.Count() > 0)
            {
                Int32 _W = 0;
                Int32 _I = 0;

                for (int k = 0; k < getall.Count(); k++)
                {
                    string _size = string.Empty;
                    _size = getall[k].size.Trim().ToString();

                    var getupdate = (from x in context.breakdownsheets
                                     where x.ID == Convert.ToInt32(getall[k].ID)
                                     select x).ToList();
                    if (getupdate.Count() > 0)
                    {
                        //string[] waist = _size.ToString().Trim().Split('/');
                        //string[] waist = Regex.Split(_size, "s");

                        //char[] delimiterChars = { 'S', 'R', 'l', '/' };

                        char lastdigit = _size[_size.Length - 1];
                        if (checkBox1.Checked == true)
                        {
                            if (_size.Length.ToString() == "3")
                            {
                                lastdigit = _size[_size.Length - 1];
                            }
                            else if (_size.Length.ToString() == "4")
                            {
                                lastdigit = _size[_size.Length - 2];
                            }
                            //char lastdigit = _size[_size.Substring(2, _size.Length)];
                            string[] waist = _size.ToString().Trim().Split(lastdigit);

                            //char[] delimiters = { 'S', 'R', 'l', '/' };
                            //string[] parts = _size.Split(delimiters,StringSplitOptions.None);

                            _W = Convert.ToInt32(waist[0].Trim().ToString());
                            //_I = Convert.ToInt32(waist[1].Trim().ToString());
                            //_I = Convert.ToInt32(lastdigit.ToString());

                            foreach (App_Code.breakdownsheet bm in getupdate)
                            {
                                bm.waist = (_W.ToString());
                                bm.inseam = (lastdigit.ToString()); //_I.ToString();
                                bm.balanceqty = getupdate[0].totalcutqty;
                                context.SubmitChanges();
                            }
                        }
                        else if (checkBox3.Checked == true)
                        {
                            string _i11 = "";
                            string[] waist = _size.ToString().Trim().Split('/');

                            //int start = Convert.ToInt32(_size.ToString().Substring(0, 1));

                            string wa = string.Empty;
                            wa = Convert.ToString(waist[0].Trim().ToString());

                            _i11 = (waist[1].Trim().ToString());

                            foreach (App_Code.breakdownsheet bm in getupdate)
                            {
                                bm.waist = (wa.ToString());
                                bm.inseam = (_i11.ToString());
                                bm.balanceqty = getupdate[0].totalcutqty;
                                context.SubmitChanges();
                            }
                        }
                        else if (checkBox2.Checked == true)
                        {
                            string _I1 = "";


                            string[] waist = _size.ToString().Trim().Split(' ');

                            int start = Convert.ToInt32(_size.ToString().Substring(0, 2));

                            //int ending = Convert.ToInt32(_size.ToString().Substring(2));

                            _W = Convert.ToInt32(start);

                            //_I1 = (waist[1].Trim().ToString());

                            foreach (App_Code.breakdownsheet bm in getupdate)
                            {
                                bm.waist = (start.ToString().Trim());
                                bm.inseam = (_I1.ToString());
                                bm.balanceqty = getupdate[0].totalcutqty;
                                context.SubmitChanges();
                            }
                        }
                    }
                }
                MessageBox.Show("SIZE BREAK UP UPDATED");
            }


            var getall1 = (from x in context.partywisecuttingdetails
                           where x.pono == Convert.ToString(textBox1.Text.Trim())
                           select x).ToList();

            if (getall1.Count() > 0)
            {
                Int32 _W = 0;
                Int32 _I = 0;

                for (int k = 0; k < getall1.Count(); k++)
                {
                    string _size = string.Empty;
                    _size = getall1[k].size.Trim().ToString();

                    var getupdate = (from x in context.partywisecuttingdetails
                                     where x.partycuttingid == Convert.ToInt32(getall1[k].partycuttingid)
                                     select x).ToList();
                    if (getupdate.Count() > 0)
                    {
                        //string[] waist = _size.ToString().Trim().Split('/');
                        //string[] waist = Regex.Split(_size, "s");

                        //char[] delimiterChars = { 'S', 'R', 'l', '/' };

                        if (checkBox1.Checked == true)
                        {
                            char lastdigit = _size[_size.Length - 1];
                            if (_size.Length.ToString() == "3")
                            {
                                lastdigit = _size[_size.Length - 1];
                            }
                            else if (_size.Length.ToString() == "4")
                            {
                                lastdigit = _size[_size.Length - 2];
                            }

                            //char lastdigit = _size[_size.Substring(2, _size.Length)];
                            string[] waist = _size.ToString().Trim().Split(lastdigit);

                            //char[] delimiters = { 'S', 'R', 'l', '/' };
                            //string[] parts = _size.Split(delimiters,StringSplitOptions.None);

                            _W = Convert.ToInt32(waist[0].Trim().ToString());
                            //_I = Convert.ToInt32(waist[1].Trim().ToString());
                            //_I = Convert.ToInt32(lastdigit.ToString());

                            foreach (App_Code.partywisecuttingdetail bm in getupdate)
                            {
                                bm.waist = (_W.ToString());
                                bm.inseam = (lastdigit.ToString()); //_I.ToString();
                                context.SubmitChanges();
                            }
                        }
                        else if (checkBox3.Checked == true)
                        {
                            string _i11 = "";
                            string[] waist = _size.ToString().Trim().Split('/');

                            //int start = Convert.ToInt32(_size.ToString().Substring(0, 1));

                            _W = Convert.ToInt32(waist[0].Trim().ToString());

                            _i11 = (waist[1].Trim().ToString());

                            foreach (App_Code.partywisecuttingdetail bm in getupdate)
                            {
                                bm.waist = (_W.ToString());
                                bm.inseam = (_i11.ToString());
                                context.SubmitChanges();
                            }
                        }
                        else if (checkBox2.Checked == true)
                        {
                            string _I1 = "";


                            string[] waist = _size.ToString().Trim().Split(' ');

                            int start = Convert.ToInt32(_size.ToString().Substring(0, 2));

                            //int ending = Convert.ToInt32(_size.ToString().Substring(2));

                            _W = Convert.ToInt32(start);

                            //_I1 = (waist[1].Trim().ToString());

                            foreach (App_Code.partywisecuttingdetail bm in getupdate)
                            {
                                bm.waist = (start.ToString().Trim());
                                bm.inseam = (_I1.ToString());
                                context.SubmitChanges();
                            }
                        }
                    }
                }
                MessageBox.Show("SIZE BREAK UP UPDATED");
            }

            var getall11 = (from x in context.packingitemlists
                            where x.pono == Convert.ToInt32(textBox1.Text.Trim())
                            select x).ToList();

            if (getall11.Count() > 0)
            {
                Int32 _W = 0;
                Int32 _I = 0;

                for (int k = 0; k < getall11.Count(); k++)
                {
                    string _size = string.Empty;
                    _size = getall11[k].size.Trim().ToString();

                    var getupdate = (from x in context.packingitemlists
                                     where x.pkitemid == Convert.ToInt32(getall11[k].pkitemid)
                                     select x).ToList();
                    if (getupdate.Count() > 0)
                    {
                        //string[] waist = _size.ToString().Trim().Split('/');
                        //string[] waist = Regex.Split(_size, "s");

                        //char[] delimiterChars = { 'S', 'R', 'l', '/' };

                        if (checkBox1.Checked == true)
                        {
                            //char lastdigit = _size[_size.Length - 1];

                            char lastdigit = _size[_size.Length - 1];
                            if (_size.Length.ToString() == "3")
                            {
                                lastdigit = _size[_size.Length - 1];
                            }
                            else if (_size.Length.ToString() == "4")
                            {
                                lastdigit = _size[_size.Length - 2];
                            }


                            //char lastdigit = _size[_size.Substring(2, _size.Length)];
                            string[] waist = _size.ToString().Trim().Split(lastdigit);

                            //char[] delimiters = { 'S', 'R', 'l', '/' };
                            //string[] parts = _size.Split(delimiters,StringSplitOptions.None);

                            _W = Convert.ToInt32(waist[0].Trim().ToString());
                            //_I = Convert.ToInt32(waist[1].Trim().ToString());
                            //_I = Convert.ToInt32(lastdigit.ToString());

                            foreach (App_Code.packingitemlist bm in getupdate)
                            {
                                bm.waist = (_W.ToString());
                                bm.inseam = (lastdigit.ToString()); //_I.ToString();
                                context.SubmitChanges();
                            }
                        }
                        else if (checkBox3.Checked == true)
                        {
                            string _i11 = "";
                            string[] waist = _size.ToString().Trim().Split('/');

                            //int start = Convert.ToInt32(_size.ToString().Substring(0, 1));

                            _W = Convert.ToInt32(waist[0].Trim().ToString());

                            _i11 = (waist[1].Trim().ToString());

                            foreach (App_Code.packingitemlist bm in getupdate)
                            {
                                bm.waist = (_W.ToString());
                                bm.inseam = (_i11.ToString());
                                context.SubmitChanges();
                            }
                        }
                        else if (checkBox2.Checked == true)
                        {
                            string _I1 = "";


                            string[] waist = _size.ToString().Trim().Split(' ');

                            int start = Convert.ToInt32(_size.ToString().Substring(0, 2));

                            //int ending = Convert.ToInt32(_size.ToString().Substring(2));

                            _W = Convert.ToInt32(start);

                            //_I1 = (waist[1].Trim().ToString());

                            foreach (App_Code.packingitemlist bm in getupdate)
                            {
                                bm.waist = (start.ToString().Trim());
                                bm.inseam = (_I1.ToString());
                                context.SubmitChanges();
                            }
                        }
                    }
                }
                MessageBox.Show("SIZE BREAK UP UPDATED");
            }

            var getall111 = (from x in context.hitwisesizechartdetails
                             where x.pono == Convert.ToString(textBox1.Text.Trim())
                             select x).ToList();

            if (getall111.Count() > 0)
            {
                string _W = string.Empty;
                Int32 _I = 0;

                for (int k = 0; k < getall111.Count(); k++)
                {
                    string _size = string.Empty;
                    _size = getall111[k].size.Trim().ToString();

                    var getupdate = (from x in context.hitwisesizechartdetails
                                     where x.sizeid == Convert.ToInt32(getall111[k].sizeid)
                                     select x).ToList();
                    if (getupdate.Count() > 0)
                    {
                        //string[] waist = _size.ToString().Trim().Split('/');
                        //string[] waist = Regex.Split(_size, "s");

                        //char[] delimiterChars = { 'S', 'R', 'l', '/' };

                        if (checkBox1.Checked == true)
                        {
                            //char lastdigit = _size[_size.Length - 1];
                            char lastdigit = _size[_size.Length - 1];
                            if (_size.Length.ToString() == "3")
                            {
                                lastdigit = _size[_size.Length - 1];
                            }
                            else if (_size.Length.ToString() == "4")
                            {
                                lastdigit = _size[_size.Length - 2];
                            }

                            //char lastdigit = _size[_size.Substring(2, _size.Length)];
                            string[] waist = _size.ToString().Trim().Split(lastdigit);

                            //char[] delimiters = { 'S', 'R', 'l', '/' };
                            //string[] parts = _size.Split(delimiters,StringSplitOptions.None);

                            _W = Convert.ToString(waist[0].Trim().ToString());
                            //_I = Convert.ToInt32(waist[1].Trim().ToString());
                            //_I = Convert.ToInt32(lastdigit.ToString());

                            foreach (App_Code.hitwisesizechartdetail bm in getupdate)
                            {
                                bm.waist = Convert.ToString(_W.ToString());
                                bm.inseam = (lastdigit.ToString()); //_I.ToString();
                                context.SubmitChanges();
                            }
                        }
                        else if (checkBox3.Checked == true)
                        {
                            string _i11 = "";
                            string[] waist = _size.ToString().Trim().Split('/');

                            //int start = Convert.ToInt32(_size.ToString().Substring(0, 1));

                            _W = Convert.ToString(waist[0].Trim().ToString());

                            _i11 = (waist[1].Trim().ToString());

                            foreach (App_Code.hitwisesizechartdetail bm in getupdate)
                            {
                                bm.waist = (_W.ToString());
                                bm.inseam = (_i11.ToString());
                                context.SubmitChanges();
                            }
                        }
                        else if (checkBox2.Checked == true)
                        {
                            string _I1 = "";


                            string[] waist = _size.ToString().Trim().Split(' ');

                            int start = Convert.ToInt32(_size.ToString().Substring(0, 2));

                            //int ending = Convert.ToInt32(_size.ToString().Substring(2));

                            _W = Convert.ToString(start);

                            //_I1 = (waist[1].Trim().ToString());

                            foreach (App_Code.hitwisesizechartdetail bm in getupdate)
                            {
                                bm.waist = Convert.ToString(start.ToString().Trim());
                                bm.inseam = (_I1.ToString());
                                context.SubmitChanges();
                            }
                        }
                    }
                }
                MessageBox.Show("SIZE BREAK UP UPDATED");
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {


        }

        private void button18_Click(object sender, EventArgs e)
        {
        }

        private void button19_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();

            App_Code.erpdbDataContext CONTEXT = new erpdbDataContext();
            var all = (from x in CONTEXT.generatepos
                       where x.isactive == true
                       select x).ToList();
            for (int j = 0; j < all.Count(); j++)
            {

                DataTable dtcnt11 = new DataTable();
                dtcnt11 = bal.GETPACKINGLISTbyhitid("roundqtyfabricitem", Convert.ToInt32(all[j].bookno.Trim()));
                if (dtcnt11.Rows.Count > 0)
                {

                    DataTable dtup11 = new DataTable();
                    dtup11 = bal.updatesectionqty("updatefabricitemcnt", Convert.ToInt32(all[j].bookno.Trim()), dtcnt11.Rows[0][0].ToString());
                }
                DataTable dtcnt111 = new DataTable();
                dtcnt111 = bal.GETPACKINGLISTbyhitid("roundqtyINTERNALitem", Convert.ToInt32(all[j].bookno.Trim()));
                if (dtcnt111.Rows.Count > 0)
                {

                    DataTable dtup111 = new DataTable();
                    dtup111 = bal.updatesectionqty("updateINTERNALitemcnt", Convert.ToInt32(all[j].bookno.Trim()), dtcnt111.Rows[0][0].ToString());
                }

                DataTable dtcnt = new DataTable();
                dtcnt = bal.GETPACKINGLISTbyhitid("roundqtysewingitem", Convert.ToInt32(all[j].bookno.Trim()));
                if (dtcnt.Rows.Count > 0)
                {
                    DataTable dtup = new DataTable();
                    dtup = bal.updatesectionqty("updateSEWINGitemcnt", Convert.ToInt32(all[j].bookno.Trim()), dtcnt.Rows[0][0].ToString());
                }
                DataTable dtcnt1 = new DataTable();
                dtcnt1 = bal.GETPACKINGLISTbyhitid("roundqtyPACKINGITEM", Convert.ToInt32(all[j].bookno.Trim()));
                if (dtcnt1.Rows.Count > 0)
                {
                    DataTable dtup1 = new DataTable();
                    dtup1 = bal.updatesectionqty("updatePACKINGitemcnt", Convert.ToInt32(all[j].bookno.Trim()), dtcnt1.Rows[0][0].ToString());
                }

            }

            //DataTable dt = new DataTable();
            //dt = null;
            //BAL_booking bal = new BAL_booking();
            //App_Code.erpdbDataContext context = new erpdbDataContext();
            //dt = bal.SUMMARYREPORT("getetadate_bomlist");
            //if (dt.Rows.Count > 0)
            //{
            //    for (int j = 0; j < dt.Rows.Count; j++)
            //    {
            //        var getupdateeta = (from x in context.createbomdetails
            //                            where x.bomitemid == Convert.ToInt32(dt.Rows[j]["bomitemid"].ToString())
            //                            select x).ToList();
            //        if (getupdateeta.Count() > 0)
            //        {
            //            if (dt.Rows[j]["ETA"].ToString() != "")
            //            {
            //                foreach (App_Code.createbomdetail cm in getupdateeta)
            //                {
            //                    cm.ETAdate = Convert.ToDateTime(dt.Rows[j]["ETA"].ToString());
            //                    context.SubmitChanges();
            //                }
            //            }
            //        }
            //    }
            //}
        }

        private void button20_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            var chkbr = (from x in context.breakdownsheets
                         where x.pono == Convert.ToInt32(textBox1.Text.Trim())
                         select x).ToList();
            if (chkbr.Count() == 0)
            {
                var all = (from x in context.hitwisesizechartdetails
                           where x.pono == textBox1.Text.Trim()
                           select x).ToList();
                if (all.Count() > 0)
                {
                    for (int j = 0; j < all.Count(); j++)
                    {


                        App_Code.breakdownsheet b = new garment_erp2.App_Code.breakdownsheet()
                        {
                            datetime = DateTime.Now,
                            EANBARCODE = "",
                            hitid = Convert.ToInt32(all[j].hitid),
                            pono = Convert.ToInt32(all[j].pono),
                            totalorderqty = Convert.ToInt32(all[j].orderqty),
                            totalcutqty = Convert.ToInt32(all[j].cutqty),
                            size = all[j].size.Trim(),
                            waist = all[j].size.Trim(),
                            balanceqty = Convert.ToInt32(all[j].cutqty),

                            //ratio = Convert.ToInt32(dr.Cells["TXTPACKRATIONTOPMAN"].Value),
                            packratio = "",
                            unitsinpacks = "",
                            unitsinpackssingle = "",
                            username = Common.Username1,
                            sizebreakdowncomment = "",
                        };
                        context.breakdownsheets.InsertOnSubmit(b);
                        context.SubmitChanges();
                    }
                }
                MessageBox.Show("SIZE BREAK DOWN SHEET UPDATE SUCCESSFULLY");
            }
            else { MessageBox.Show("ALREADY UPDATED THIS PONO,CHECK MARKERID OR UPDATE MARKERID"); }
        }

        private void button21_Click(object sender, EventArgs e)
        {

        }

        private void button22_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            var getupdat = (from x in context.fabricstoredetails
                            select x).ToList();
            if (getupdat.Count() > 0)
            {
                for (int k = 0; k < getupdat.Count(); k++)
                {
                    var updateprice = (from x in context.packinglistuploadeddetails
                                       where x.lpono == Convert.ToInt32(getupdat[k].lpono) && x.etfno == (getupdat[k].etfno) && x.color == (getupdat[k].color)
                                       select x).ToList();
                    foreach (App_Code.packinglistuploadeddetail smm in updateprice)
                    {
                        smm.unitprice = Convert.ToDecimal(getupdat[k].unitpriceusd);
                        context.SubmitChanges();
                    }
                }

            }
            MessageBox.Show("UPDATED SELECTED SAMPLE LIST PLANDATE");


        }

        private void button23_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            //DataTable dt = new DataTable();
            //DataTable dt1 = new DataTable();

            //bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            //dt = new DataTable();


            //Int32 _MONTHNUMBER = Convert.ToInt32(textBox1.Text.Trim());
            //Int32 _Year = 2016;


            //dt = balacc.getfirstandlastdatebymonth("getfirstandlastdatebymonth", _MONTHNUMBER, _Year);
            //DataTable dtcnt = new DataTable();
            //dtcnt = balacc.BALANCEPAYMENTDETAILS("GETCOUNTER");

            //for (int j1 = 0; j1 < dt.Rows.Count; j1++)
            //{
            //    string _from = Convert.ToDateTime(dt.Rows[j1][0].ToString()).ToString("dd/MMM/yyyy");
            //    string _to = Convert.ToDateTime(dt.Rows[j1][1].ToString()).ToString("dd/MMM/yyyy");

            //    string _xyz = "[ " + _from + "TO" + _to + " ]";
            //    dt1 = balacc.BALSTOCKREPORTbyemtdate("INANDOUTCHARGESBYFROMANDTO", _from, _to);


            //    for (int j = 0; j < dt1.Rows.Count; j++)
            //    {
            //        Int32 _emtid = Convert.ToInt32(dt1.Rows[j]["emtid"].ToString());
            //        balacc.updatewknobyemtid("updatewknobyemtid", _emtid, _xyz, Convert.ToInt32(dtcnt.Rows[0][0].ToString()));
            //    }
            //}



            bal_add_accountinvoice baacc = new bal_add_accountinvoice();
            DataTable dt1 = new DataTable();
            erpdbDataContext context = new erpdbDataContext();
            dt1 = baacc.BALANCEPAYMENTDETAILS("getemtstockllistby7jan2017");
            if (dt1.Rows.Count > 0)
            {
                for (int i = 0; i < dt1.Rows.Count; i++)
                {
                    emtitemliststockdetails_closingstock emt = new App_Code.emtitemliststockdetails_closingstock()
                    {
                        emtid = Convert.ToInt32(dt1.Rows[i]["emtid"].ToString()),
                        partywisecuttingid = Convert.ToInt32(dt1.Rows[i]["partywisecuttingid"].ToString()),
                        wid = 0,
                        iid = 0,
                        size = Convert.ToString(dt1.Rows[i]["size"].ToString()),
                        waist = Convert.ToString(dt1.Rows[i]["waist"].ToString()),
                        inseam = Convert.ToString(dt1.Rows[i]["inseam"].ToString()),
                        invoiceqty = Convert.ToInt32(dt1.Rows[i]["invoiceqty"].ToString()),
                        sizeqty = Convert.ToInt32(dt1.Rows[i]["sizeqty"].ToString()),
                        balsizeqty = Convert.ToInt32(dt1.Rows[i]["balsizeqty"].ToString()),
                        isactive = Convert.ToBoolean(dt1.Rows[i]["isactive"].ToString()),
                        datetime = Convert.ToDateTime(dt1.Rows[i]["datetime"].ToString()),
                        regid = 84,
                        pono = Convert.ToString(dt1.Rows[i]["pono"].ToString()),
                        color = Convert.ToString(dt1.Rows[i]["color"].ToString()),
                        invoiceno = Convert.ToString(dt1.Rows[i]["invoiceno"].ToString()),
                        ratioqty = Convert.ToInt32(dt1.Rows[i]["ratioqty"].ToString()),
                        noofpackqty = Convert.ToInt32(dt1.Rows[i]["noofpackqty"].ToString()),
                        perpackqty = Convert.ToInt32(dt1.Rows[i]["perpackqty"].ToString()),
                        serviceproviderid = 1,
                        accountverification = Convert.ToString(dt1.Rows[i]["accountverification"].ToString()),
                        INVOICENO1 = Convert.ToInt32(dt1.Rows[i]["INVOICENO1"].ToString()),
                        isemt = Convert.ToBoolean(dt1.Rows[i]["isemt"].ToString()),
                        styleorderitemid = Convert.ToInt32(dt1.Rows[i]["styleorderitemid"].ToString()),
                        stylename = Convert.ToString(dt1.Rows[i]["stylename"].ToString()),
                        isPaymentProcess = false,
                        paymentid = 0,
                        emtclosingdate = Convert.ToDateTime(dt1.Rows[i]["emtclosingdate"].ToString()),
                        isBox = Convert.ToString(dt1.Rows[i]["isBox"].ToString()),
                        totalctn = Convert.ToInt32(dt1.Rows[i]["totalctn"].ToString()),
                        poid = Convert.ToInt32(dt1.Rows[i]["poid"].ToString()),

                    };
                    context.emtitemliststockdetails_closingstocks.InsertOnSubmit(emt);
                    context.SubmitChanges();
                }
                MessageBox.Show("Updated");
            }

        }
    }
}
