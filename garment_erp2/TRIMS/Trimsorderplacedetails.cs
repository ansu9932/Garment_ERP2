using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Configuration;
using Microsoft.Office.Interop.Excel;
using garment_erp2.Trims;

using Microsoft.Office.Interop;
using System.Net.Mail;
using garment_erp2.App_Code;
using garment_erp2.App_Code.BO;
using garment_erp2.App_Code.BAL;


namespace garment_erp2.Trims
{
    public partial class Trimsorderplacedetails : Form
    {
        public Trimsorderplacedetails()
        {
            InitializeComponent();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label26_Click(object sender, EventArgs e)
        {

        }

        //private void ddlstatus_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    //if (ddlstatus.Text != "" && ddlstatus.Text != null && ddlstatus.Text != "System.Data.DataRowView" && ddlstatus.SelectedValue.ToString() != "System.Data.DataRowView")
        //    //{ bind_suppliername(); }

        //}

        public void getsupplierbystatus(string _status)
        {
            erpdbDataContext context = new erpdbDataContext();
            gvtrimsorder.DataSource = null;
            var getall = (from x in context.trimsorderdetails
                          join x2 in context.trimssupplierdetails
                          on x.supplierid equals x2.supplierid
                          join x3 in context.registrations
                          on x.regid equals x3.regid
                          where x2.suppliername == (_status)
                          orderby x.lpono descending
                          select new
                          {
                              x.supplierid,
                              x.date,
                              x.lpono,
                              x.portofdischarge,
                              x.priceoption,
                              x.shipmode,
                              x.stockstatus,
                              x.trimscuttofdate,
                              x2.suppliername,
                              x.itemimagepath,
                              x.bookno,
                              x.status,
                              x.pireferenceno,
                              x3.username,
                          }).ToList();
            if (getall.Count() > 0)
            {

                gvtrimsorder.DataSource = getall;
            }
        }
        public void clear_basic()
        {
            txtsuppliername.Text = "";
            txtpriceoption.Text = "";
            txtportofdischarge.Text = "";
            txtshipby.Text = "";
            txtstockstatus.Text = "";
            txtstatus.Text = "";
            txtamtinword.Text = "";
            txtcomment1.Text = "";
            txtgrandtotalamt.Text = "";
            txtotherexpenses.Text = "";
            txtpireference.Text = "";
            txtTAmount.Text = "";
            txtTOrderqty.Text = "";
            txtusername.Text = "";
            gvotherreference.DataSource = null;
            gvtrimsorder.DataSource = null;
        }
        //private void ddlselectsiup_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    clear_basic();
        //    getsupplierbystatus(ddlselectsiup.SelectedValue.ToString());
        //}

        private bool Validation_pireference()
        {
            bool flag = false;

            try
            {

                if (txtpireference.Text.ToString().Trim() == "" || txtpireference.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required PI REFERENCE!"); txtpireference.Focus();
                }
                else if (txtsearchlpono.Text.ToString().Trim() == "" || txtsearchlpono.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Purchase No!"); txtsearchlpono.Focus();
                }

                else
                {
                    flag = true;
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }

        private void btnupdatepireference_Click(object sender, EventArgs e)
        {
            //update pi reference no in lpono and bind grid with lpono
            erpdbDataContext context = new erpdbDataContext();
            if (Validation_pireference().Equals(true))
            {

                updatestatus_pi(Convert.ToInt32(txtsearchlpono.Text), txtpireference.Text.Trim().ToUpper());
                SearchTrimsPurchaesno();
            }
        }


        private void btnsearchlpono_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            RS_N2W1 r = new RS_N2W1();
            txtotherexpenses.Text = "0";
            gvtrimsorder.DataSource = null;
            gvotherreference.DataSource = null;
            if (txtsearchlpono.Text != "" && txtsearchlpono.Text != null)
            {
                System.Data.DataTable dt = new System.Data.DataTable();
                System.Data.DataTable dtsum = new System.Data.DataTable();
                System.Data.DataTable dtother = new System.Data.DataTable();
                System.Data.DataTable dtothersum = new System.Data.DataTable();
                dtsum = null;
                dtothersum = null;
                gvotherreference.DataSource = null;
                dt = bal.IU_fabricdetails3("purchaseorderbyid", Convert.ToInt32(txtsearchlpono.Text));
                dtsum = bal.GetPOSheet1("GETSUM", (txtsearchlpono.Text));
                dtother = bal.GetPOSheet1("getotherreferencepurchase", (txtsearchlpono.Text));
                dtothersum = bal.GetPOSheet1("getotherreferencepurchase_sum", (txtsearchlpono.Text));
                VIEWCOMMENTLIST(Convert.ToInt32(txtsearchlpono.Text));
                if (dt.Rows.Count > 0)
                {
                    //txtcomment1.Text = "";
                    txtcomment1.Text = "";

                    gvtrimsorder.DataSource = dt;
                    getsupplierdetails(dt.Rows[0]["suppliername"].ToString(), dt.Rows[0]["priceoption"].ToString(), dt.Rows[0]["portofdischarge"].ToString(), dt.Rows[0]["shipmode"].ToString(), dt.Rows[0]["stockstatus"].ToString(), dt.Rows[0]["status"].ToString(), dt.Rows[0]["username"].ToString(), dt.Rows[0]["comment"].ToString());
                    if (dtsum.Rows.Count > 0)
                    {
                        txtTOrderqty.Text = dtsum.Rows[0]["TOTALQTY"].ToString();
                        txtTAmount.Text = dtsum.Rows[0]["TOTALAMT"].ToString();

                        if (dtother.Rows.Count > 0)
                        {
                            gvotherreference.DataSource = dtother;
                            txtotherexpenses.Text = dtothersum.Rows[0]["totalsum"].ToString();
                        }
                    }
                    if (txtTAmount.Text == "") { txtTAmount.Text = "0"; }
                    if (txtotherexpenses.Text == "") { txtotherexpenses.Text = "0"; }
                    Calculation_TotalOrder(Convert.ToDecimal(txtTAmount.Text), Convert.ToDecimal(txtotherexpenses.Text));
                    txtamtinword.Text = r.changeNumericToWords(Convert.ToDouble(txtgrandtotalamt.Text)).ToUpper();

                    Common.gridcolor(gvtrimsorder);

                }
                else
                {

                    txtsearchlpono.Text = ""; txtsearchlpono.Focus();
                    gvtrimsorder.DataSource = null;
                    clear_basic();
                }
                //bind_trims(Convert.ToInt32(txtsearchlpono.Text));

                System.Data.DataTable dt1 = new System.Data.DataTable();
                dataGridView1.Columns.Clear();
                BAL_ADD_BOMLIST bal1 = new BAL_ADD_BOMLIST(); dataGridView1.DataSource = dt1;
                dt1 = bal1.getbookingnobylpono("getbookingnobylpono", txtsearchlpono.Text.Trim());
                dataGridView1.DataSource = dt1;
                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                dataGridView1.Columns.Add(btn);
                btn.HeaderText = "View";
                btn.Text = "View";
                btn.Name = "btnClick";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;

                dataGridView1.Columns[0].Width = 50;
                dataGridView1.Columns[1].Width = 50;

            }
            else
            {
                MessageBox.Show("Please Enter Lpo No", "PURCHASE NO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtsearchlpono.Text = ""; txtsearchlpono.Focus();

                gvtrimsorder.DataSource = null;
                clear_basic();

            }

        }

        private void VIEWCOMMENTLIST(int p)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = "";
            List<string> ls = new List<string>();
            txtcomment.Text = "";
            var getcomment = (from x in context.trimscommentdetails
                              where x.lpono == p
                              orderby x.trimsid descending
                              select x).ToList();
            if (getcomment.Count() > 0)
            {
                for (int j = 0; j < getcomment.Count(); j++)
                {

                    _commentlist = "**************************************\n";
                    _commentlist += getcomment[j].comment;
                    _commentlist += "\n*************************************";
                    ls.Add(_commentlist);
                }
            }
            for (int j1 = 0; j1 < ls.Count(); j1++)
            {
                txtcomment.Text += ls[j1].ToString();
            }
        }
        private void bind_trims(Int32 _lpono)
        {
            erpdbDataContext context = new erpdbDataContext();
            var getall = (from x in context.trimsorderdetails
                          join x2 in context.trimssupplierdetails
                          on x.supplierid equals x2.supplierid
                          join x3 in context.registrations
                          on x.regid equals x3.regid
                          where x.lpono == _lpono
                          select new
                          {
                              x.bookno,
                              x.date,
                              x.lpono,
                              x.portofdischarge,
                              x.priceoption,
                              x.shipmode,
                              x3.username,
                              x.stockstatus,
                              x.trimscuttofdate,
                              x2.suppliername,
                              x.pireferenceno,
                              x.itemimagepath,
                              x.status,

                          }).ToList();
            if (getall.Count() > 0)
            {
                gvtrimsorder.DataSource = getall;



            }
            else
            {
                gvtrimsorder.DataSource = null;
                clear_basic();
            }

        }
        public void getsupplierdetails(string _suppliername, string _printoption, string _portofdischarge, string _shipmode, string _stockstatus, string _status, string _username, string _comment)
        {
            txtsuppliername.Text = _suppliername.ToUpper();
            txtpriceoption.Text = _printoption.ToUpper();
            txtportofdischarge.Text = _portofdischarge.ToUpper();
            txtshipby.Text = _shipmode.ToUpper();
            txtstockstatus.Text = _stockstatus.ToUpper();
            txtstatus.Text = _status.ToUpper();
            txtusername.Text = _username.ToUpper();
            //txtcomment1.Text = _comment.ToUpper();
        }
        private void bind_trims()
        {
            erpdbDataContext context = new erpdbDataContext();
            var getall = (from x in context.trimsorderdetails
                          join x2 in context.trimssupplierdetails
                          on x.supplierid equals x2.supplierid
                          join x3 in context.registrations
                          on x.regid equals x3.regid
                          where x.status == "UNAPPROVED"
                          orderby x.date descending
                          select new
                          {
                              x.bookno,
                              x.date,
                              x.lpono,
                              x.portofdischarge,
                              x.priceoption,
                              x.shipmode,
                              x.stockstatus,
                              x.trimscuttofdate,
                              x2.suppliername,
                              x.itemimagepath,
                              x.status,
                              x.pireferenceno,
                              x3.username,
                          }).ToList();
            if (getall.Count() > 0)
            {
                gvtrimsorder.DataSource = getall;
                clear_basic();
            }

        }

        private void txtsearchlpono_LostFocus(object sender, EventArgs e)
        {

        }
        private void btnexporttooutlookex_Click(object sender, EventArgs e)
        {

        }
        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
        private void Trimsorderplacedetails_Load(object sender, EventArgs e)
        {
            Control_tabindex();
            //bind_stats();
            //bind_suppliername();
            gvotherreference.Enabled = false;
            //chkotherreference.Checked == false;
        }

        private void Control_tabindex()
        {
            txtsearchlpono.TabIndex = 0;
            gvtrimsorder.TabIndex = 1;

        }

        private void bind_suppliername()
        {
            //erpdbDataContext context = new erpdbDataContext();
            ////ddlstatus
            //if (ddlstatus.Text != "" && ddlstatus.Text != null && ddlstatus.Text != "System.Data.DataRowView" && ddlstatus.SelectedValue.ToString() != "System.Data.DataRowView")
            //{
            //    try
            //    {
            //        var getsuppliername = (from x in context.trimsorderdetails
            //                               join x2 in context.trimssupplierdetails
            //                               on x.supplierid equals x2.supplierid
            //                               where x.status != null && x.status == ddlstatus.Text.Trim().ToUpper()
            //                               select new
            //                               {
            //                                   x2.supplierid,
            //                                   x2.suppliername,
            //                               }).Distinct().ToList();
            //        if (getsuppliername.Count() > 0)
            //        {

            //            ddlselectsiup.DataSource = getsuppliername;
            //            ddlselectsiup.DisplayMember = "suppliername";
            //            ddlselectsiup.ValueMember = "suppliername";

            //            getsupplierbystatus(ddlselectsiup.Text.ToString().ToString());

            //        }

            //    }
            //    catch (Exception ex)
            //    { MessageBox.Show(ex.Message, "Error"); }
            //}
        }

        private void bind_stats()
        {
            //erpdbDataContext context = new erpdbDataContext();
            ////ddlstatus

            //try
            //{
            //    var getstatus = (from x in context.trimsorderdetails
            //                     where x.status != null
            //                     select new
            //                     {
            //                         x.status,
            //                     }).Distinct().ToList();
            //    if (getstatus.Count() > 0)
            //    {
            //        ddlstatus.DataSource = getstatus;
            //        ddlstatus.DisplayMember = "status";
            //        ddlstatus.ValueMember = "status";

            //        if (getstatus.Count() > 0)
            //        {
            //            if (ddlstatus.Text != "" && ddlstatus.Text != null && ddlstatus.Text != "System.Data.DataRowView" && ddlstatus.SelectedValue.ToString() != "System.Data.DataRowView")
            //            {
            //                //cbcountry.SelectedIndex = 0; Bind_State(); 
            //                ddlstatus.SelectedIndex = 0;
            //                bind_suppliername();
            //            }
            //        }
            //    }

            //}
            //catch (Exception ex)
            //{ MessageBox.Show(ex.Message, "Error"); }

        }

        private void btnexportexcel_Click(object sender, EventArgs e)
        {
            //export to excell sheet

            //erpdbDataContext context = new erpdbDataContext();

            ////DataTable newTable = Export.DefaultView.ToTable(false, "SAMPLEID", "DATE", "buyerreqdate", "buyerrequireddate", "plandate", "factoryname", "samplemakername", "Username", "intodate", "sendtodate", "BuyerName", "SAMPLETYPE", "SEARSON", "etno", "etfno", "status");
            //BAL_booking bal = new BAL_booking();
            ////Int32 _LPONO = Convert.ToInt32(gvtrimsorder.DataKeys[i].Value.ToString());
            //System.Data.DataTable dt = bal.GetTrimsDetails("ALLTRIMSDETAILS", Convert.ToInt32(ddlselectsiup.SelectedValue.ToString()), ddlstatus.Text);
            //System.Data.DataTable newTable = dt.DefaultView.ToTable(false, "LPONO", "DATE", "trimscuttofdate", "pino", "itemname", "itemreferenceno", "shadereferenceno", "moq", "unitinqty", "unitinprice", "currencyname", "totalamt", "username");

            //ExporttoExcel(newTable);
            //BAL_booking bal = new BAL_booking();
            //System.Data.DataTable dt = new System.Data.DataTable();
            //dt = bal.GetPOSheet("purchaseorderbyid", Convert.ToInt32(txtsearchlpono.Text));

            //ExporttoExcel(dt);

            // creating Excel Application 

            Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();





            // creating new WorkBook within Excel application 

            Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);





            // creating new Excelsheet in workbook 

            Microsoft.Office.Interop.Excel._Worksheet worksheet = null;



            // see the excel sheet behind the program 

            app.Visible = true;



            // get the reference of first sheet. By default its name is Sheet1. 

            // store its reference to worksheet 

            worksheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.Sheets["Sheet1"];
            worksheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.ActiveSheet;

            //worksheet = workbook.Sheets["Sheet1"];

            //worksheet = workbook.ActiveSheet;



            // changing the name of active sheet 

            worksheet.Name = "Exported from gridview";





            // storing header part in Excel 

            for (int i = 1; i < gvtrimsorder.Columns.Count + 1; i++)
            {

                worksheet.Cells[1, i] = gvtrimsorder.Columns[i - 1].HeaderText;

            }

            // storing Each row and column value to excel sheet 

            for (int i = 0; i < gvtrimsorder.Rows.Count - 1; i++)
            {

                for (int j = 0; j < gvtrimsorder.Columns.Count; j++)
                {

                    worksheet.Cells[i + 2, j + 1] = gvtrimsorder.Rows[i].Cells[j].Value.ToString();

                }

            }





            // save the application 

            workbook.SaveAs("c:\\output.xls", Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

            ///workbook.SaveAs("c:\\output.xls", Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing);



            // Exit from the application 

            app.Quit();


        }
        public static void ExportToExcel(System.Data.DataTable dt, Worksheet excelSheet)
        {
            // Copy the column names (cell-by-cell)
            for (int col = 0; col < dt.Columns.Count; col++)
            {
                excelSheet.Cells[1, col + 1] = dt.Columns[col].ColumnName;
            }

            ((Range)excelSheet.Rows[1, Type.Missing]).Font.Bold = true;


            // Copy the values (cell-by-cell)
            for (int col = 0; col < dt.Columns.Count; col++)
            {
                for (int row = 0; row < dt.Rows.Count; row++)
                {
                    excelSheet.Cells[row + 2, col + 1] = dt.Rows[row].ItemArray[col];
                }
            }


        }
        private void ExporttoExcel(System.Data.DataTable table)
        {
            // creating Excel Application
            Microsoft.Office.Interop.Excel._Application app = new Microsoft.Office.Interop.Excel.Application();


            // creating new WorkBook within Excel application
            Microsoft.Office.Interop.Excel._Workbook workbook = app.Workbooks.Add(Type.Missing);


            // creating new Excelsheet in workbook
            Microsoft.Office.Interop.Excel._Worksheet worksheet = null;

            // see the excel sheet behind the program
            app.Visible = true;

            // get the reference of first sheet. By default its name is Sheet1.
            // store its reference to worksheet
            //worksheet = workbook.Sheets["Sheet1"];
            //worksheet = workbook.ActiveSheet;

            // changing the name of active sheet
            worksheet.Name = "Exported from gridview";


            // storing header part in Excel
            for (int i = 1; i < gvtrimsorder.Columns.Count + 1; i++)
            {
                worksheet.Cells[1, i] = gvtrimsorder.Columns[i - 1].HeaderText;
            }



            // storing Each row and column value to excel sheet
            for (int i = 0; i < gvtrimsorder.Rows.Count - 1; i++)
            {
                for (int j = 0; j < gvtrimsorder.Columns.Count; j++)
                {
                    worksheet.Cells[i + 2, j + 1] = gvtrimsorder.Rows[i].Cells[j].Value.ToString();
                }
            }


            // save the applicati//on
            //workbook.SaveAs("c:\\output.xls", Type.Missing, Type.Missing, Type.Missing, Type.Missing, Type.Missing, Microsoft.Office.Interop.Excel.XlSaveAsAccessMode.xlExclusive, Type.Missing, Type.Missing, Type.Missing, Type.Missing);

            // Exit from the application
            app.Quit();
            ////Microsoft.Office.Interop.Excel.ApplicationClass ExcelApp = new Microsoft.Office.Interop.Excel.ApplicationClass();
            ////Microsoft.Office.Interop.Excel._Application ExcelApp = new Microsoft.Office.Interop.Excel._Application();
            //Microsoft.Office.Interop.Excel._Application ExcelApp  = new Microsoft.Office.Interop.Excel.Application();

            //ExcelApp.Application.Workbooks.Add(Type.Missing);
            //ExcelApp.Columns.ColumnWidth = 10;
            //for (int i = 1; i < gvtrimsorder.Columns.Count + 1; i++)
            //{
            //    ExcelApp.Cells[1, i] = gvtrimsorder.Columns[i - 1].HeaderText;
            //    ExcelApp.Cells.Font.Bold = true;
            //}
            //for (int i = 0; i < gvtrimsorder.Rows.Count - 1; i++)
            //{
            //    for (int j = 0; j < gvtrimsorder.Columns.Count; j++)
            //    {
            //        ExcelApp.Cells[i + 2, j + 1] = gvtrimsorder.Rows.Cells[j].Value.ToString();
            //    }
            //}
            //ExcelApp.ActiveWorkbook.SaveCopyAs("D:\\supplierdetails.xls");
            //ExcelApp.ActiveWorkbook.Saved = true;
            //ExcelApp.Quit();
            //MessageBox.Show("Excel file created,you can find the file D:\\reports.xls"); 
            //HttpContext.Current.Response.Clear();
            ////HttpContext.Current.Response.ClearContent();
            //HttpContext.Current.Response.ClearHeaders();
            //HttpContext.Current.Response.Buffer = true;
            //HttpContext.Current.Response.ContentType = "text/xls";
            ////HttpContext.Current.Response.Write(@"<!DOCTYPE HTML PUBLIC ""-//W3C//DTD HTML 4.0 Transitional//EN"">");
            ////HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=test.xls");
            ////HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=SampleDetails(" + DateTime.Now.ToString("dd/MM/yyyy") + ").xls");

            //HttpContext.Current.Response.AddHeader("content-disposition", "attachment;filename=TRIMSCHARTDETAILS(" + DateTime.Now.ToString("dd/MMM/yyyy") + ").xls");


            ////HttpContext.Current.Response.Charset = "utf-8";
            ////HttpContext.Current.Response.ContentEncoding = System.Text.Encoding.GetEncoding("windows-1250");
            ////sets font
            //HttpContext.Current.Response.Write("<font style='font-size:10.0pt; font-family:Calibri;'>");
            //HttpContext.Current.Response.Write("<BR><BR><BR>");
            ////sets the table border, cell spacing, border color, font of the text, background, foreground, font height
            //HttpContext.Current.Response.Write("<Table border='1' bgColor='#ffffff' " +
            //  "borderColor='#000000' cellSpacing='0' cellPadding='0' " +
            //  "style='font-size:10.0pt; font-family:Calibri; background:white;text-align:center'> <TR>");
            ////am getting my grid's column headers

            //int columnscount = GridView2.Columns.Count;
            //for (int j = 0; j < columnscount; j++)
            //{      //write in new column
            //    HttpContext.Current.Response.Write("<Td>");
            //    //Get column headers  and make it as bold in excel columns
            //    HttpContext.Current.Response.Write("<B>");

            //    HttpContext.Current.Response.Write(GridView2.Columns[j].HeaderText.ToString());
            //    HttpContext.Current.Response.Write("</B>");
            //    HttpContext.Current.Response.Write("</Td>");
            //}
            //HttpContext.Current.Response.Write("</TR>");
            //foreach (DataRow row in table.Rows)
            //{//write in new row
            //    HttpContext.Current.Response.Write("<TR>");
            //    for (int i = 0; i < table.Columns.Count; i++)
            //    {
            //        HttpContext.Current.Response.Write("<Td align=center>");
            //        HttpContext.Current.Response.Write(row[i].ToString());
            //        HttpContext.Current.Response.Write("</Td>");
            //    }

            //    HttpContext.Current.Response.Write("</TR>");
            //}



            ////YourExcelObject.ActiveWindow.FreezePanes = false;
            ////YourWorksheetObject.get_Range(yourRange).Select();
            ////YourExcelObject.ActiveWindow.FreezePanes = true;

            //HttpContext.Current.Response.Write("</Table>");
            //HttpContext.Current.Response.Write("</font>");

            //Response.Flush();
            //Response.End();


        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private void txtsuppliername_TextChanged(object sender, EventArgs e)
        {

        }

        private void btndeactive_Click(object sender, EventArgs e)
        {
            BAL_ADD_PAYMENTPROCESS bal = new App_Code.BAL.BAL_ADD_PAYMENTPROCESS();
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = bal.GetLpoDetailsIsPAYMENTREQUESTED("GetLpoDetailsIsPAYMENTREQUESTED", Convert.ToInt32(txtsearchlpono.Text.Trim()));
            if (dt.Rows.Count <= 0)
            {


                if (txtcomment1.Text != "")
                {
                    updatestatus1((txtsearchlpono.Text), txtcomment1.Text.Trim().ToUpper(), "DE-ACTIVE");
                    histryofcomments_DEACTIVE(Convert.ToInt32(txtsearchlpono.Text));
                    //SearchTrimsPurchaesno();
                    txtcomment1.Text = "";
                    btnsearchlpono.PerformClick();
                    notifyIcon1.ShowBalloonTip(100, "EURO", txtsearchlpono.Text + "  DE-ACTIVED ", ToolTipIcon.Info);
                }
                else
                {
                    //MessageBox.Show("Required Comment", "COMMENT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MessageBox.Show("Blank comment can not be entered.", "Blank Comment Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    txtcomment1.Text = ""; txtcomment1.Focus();
                }
            }
            else
            {
                MessageBox.Show("Advance Payment Already Requested,Please Check Details ");
            }
        }
        public void Calculation_TotalOrder(decimal _value, decimal _value2)
        {
            //_value2  = other expendses

            if (_value.ToString() == "") { _value = decimal.Zero; }
            if (_value2.ToString() == "") { _value2 = decimal.Zero; }
            if (txtotherexpenses.Text == "") { txtotherexpenses.Text = "0"; }
            if (txtgrandtotalamt.Text == "") { txtgrandtotalamt.Text = "0"; }

            txtTAmount.Text = Convert.ToString(_value);
            txtotherexpenses.Text = Convert.ToString(Convert.ToDecimal(_value2));

            //txtotherexpenses.Text = Convert.ToString(_value2);
            txtgrandtotalamt.Text = Convert.ToString(Convert.ToDecimal(txtTAmount.Text));


        }
        public void SearchTrimsPurchaesno()
        {
            RS_N2W1 r = new RS_N2W1();
            if (txtsearchlpono.Text != "" && txtsearchlpono.Text != null)
            {
                System.Data.DataTable dt = new System.Data.DataTable();
                System.Data.DataTable dtsum = new System.Data.DataTable();
                System.Data.DataTable dtother = new System.Data.DataTable();
                System.Data.DataTable dtothersum = new System.Data.DataTable();
                dtsum = null;
                dtothersum = null;
                gvotherreference.DataSource = null;
                BAL_booking bal = new BAL_booking();
                dt = bal.GetPOSheet("purchaseorderbyid", Convert.ToInt32(txtsearchlpono.Text));
                dtsum = bal.GetPOSheet("GETSUM", Convert.ToInt32(txtsearchlpono.Text));
                dtother = bal.GetPOSheet("getotherreferencepurchase", Convert.ToInt32(txtsearchlpono.Text));
                dtothersum = bal.GetPOSheet("getotherreferencepurchase_sum", Convert.ToInt32(txtsearchlpono.Text));
                if (dt.Rows.Count > 0)
                {
                    clear_basic();

                    gvtrimsorder.DataSource = dt;
                    getsupplierdetails(dt.Rows[0]["suppliername"].ToString(), dt.Rows[0]["priceoption"].ToString(), dt.Rows[0]["portofdischarge"].ToString(), dt.Rows[0]["shipmode"].ToString(), dt.Rows[0]["stockstatus"].ToString(), dt.Rows[0]["status"].ToString(), dt.Rows[0]["username"].ToString(), dt.Rows[0]["comment"].ToString());
                    if (dtsum.Rows.Count > 0)
                    {
                        txtTOrderqty.Text = dtsum.Rows[0]["TOTALQTY"].ToString();
                        txtTAmount.Text = dtsum.Rows[0]["TOTALAMT"].ToString();

                        if (dtother.Rows.Count > 0)
                        {
                            gvotherreference.DataSource = dtother;
                            txtotherexpenses.Text = dtothersum.Rows[0]["totalsum"].ToString();
                        }
                    }
                    if (txtTAmount.Text == "") { txtTAmount.Text = "0"; }
                    if (txtotherexpenses.Text == "") { txtotherexpenses.Text = "0"; }
                    Calculation_TotalOrder(Convert.ToDecimal(txtTAmount.Text), Convert.ToDecimal(txtotherexpenses.Text));
                    txtamtinword.Text = r.changeNumericToWords(Convert.ToDouble(txtgrandtotalamt.Text)).ToUpper();
                    txtcomment1.Text = dt.Rows[0]["comment"].ToString().ToUpper();
                }
                //bind_trims(Convert.ToInt32(txtsearchlpono.Text));

            }
            else
            {
                MessageBox.Show("Please Enter Lpo No", "PURCHASE NO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtsearchlpono.Text = ""; txtsearchlpono.Focus();
                gvtrimsorder.DataSource = null;
                clear_basic();
            }
        }
        private void txtsearchlpono_TextChanged(object sender, EventArgs e)
        {
            //RS_N2W1 r = new RS_N2W1();
            //if (txtsearchlpono.Text != "" && txtsearchlpono.Text != null)
            //{
            //    System.Data.DataTable dt = new System.Data.DataTable();
            //    System.Data.DataTable dtsum = new System.Data.DataTable();
            //    System.Data.DataTable dtother = new System.Data.DataTable();
            //    System.Data.DataTable dtothersum = new System.Data.DataTable();
            //    dtsum = null;
            //    dtothersum = null;
            //    gvotherreference.DataSource = null;
            //    gvtrimsorder.DataSource = null;
            //    System.Data.DataTable dtbasic = new System.Data.DataTable();
            //    BAL_booking bal = new BAL_booking();
            //    dt = bal.GetPOSheet1("purchaseorderbyid", (txtsearchlpono.Text));
            //    dtbasic = dt;
            //    dtsum = bal.GetPOSheet1("GETSUM", (txtsearchlpono.Text));
            //    dtother = bal.GetPOSheet1("getotherreferencepurchase", (txtsearchlpono.Text));
            //    dtothersum = bal.GetPOSheet1("getotherreferencepurchase_sum", (txtsearchlpono.Text));
            //    if (dt.Rows.Count > 0)
            //    {
            //        clear_basic();

            //        gvtrimsorder.DataSource = dt;
            //        gvtrimsorder.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            //        gvtrimsorder.Columns[0].Frozen = true; ;


            //        gvtrimsorder.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            //        gvtrimsorder.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            //        gvtrimsorder.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            //        gvtrimsorder.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            //        gvtrimsorder.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            //        gvtrimsorder.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            //        gvtrimsorder.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            //        this.gvtrimsorder.GridColor = Color.Black;
            //        this.gvtrimsorder.BorderStyle = BorderStyle.FixedSingle;
            //        this.gvtrimsorder.CellBorderStyle =
            //            DataGridViewCellBorderStyle.Single;
            //        this.gvtrimsorder.RowHeadersBorderStyle =
            //            DataGridViewHeaderBorderStyle.Single;
            //        this.gvtrimsorder.ColumnHeadersBorderStyle =
            //            DataGridViewHeaderBorderStyle.Single;


            //        getsupplierdetails(dtbasic.Rows[0]["suppliername"].ToString(), dtbasic.Rows[0]["priceoption"].ToString(), dtbasic.Rows[0]["portofdischarge"].ToString(), dtbasic.Rows[0]["shipmode"].ToString(), dtbasic.Rows[0]["stockstatus"].ToString(), dtbasic.Rows[0]["status"].ToString(), dtbasic.Rows[0]["username"].ToString(), dtbasic.Rows[0]["comment"].ToString());
            //        if (dtsum.Rows.Count > 0)
            //        {
            //            txtTOrderqty.Text = dtsum.Rows[0]["TOTALQTY"].ToString();
            //            txtTAmount.Text = dtsum.Rows[0]["TOTALAMT"].ToString();

            //            if (dtother.Rows.Count > 0)
            //            {
            //                gvotherreference.DataSource = dtother;
            //                txtotherexpenses.Text = dtothersum.Rows[0]["totalsum"].ToString();

            //            }
            //        }
            //        if (txtTAmount.Text == "") { txtTAmount.Text = "0"; }
            //        if (txtotherexpenses.Text == "") { txtotherexpenses.Text = "0"; }
            //        Calculation_TotalOrder(Convert.ToDecimal(txtTAmount.Text), Convert.ToDecimal(txtotherexpenses.Text));
            //        txtamtinword.Text = r.changeNumericToWords(Convert.ToDouble(txtgrandtotalamt.Text)).ToUpper();

            //        if (dt.Rows[0]["comment"].ToString().ToUpper() != "")
            //        {
            //            txtcomment1.Text = "COMMENT DETAILS :\n";
            //            txtcomment1.Text += "\n" + dt.Rows[0]["comment"].ToString().ToUpper();
            //            txtcomment1.Text += "\n==============================================\n\n";
            //        }

            //    }
            //    //bind_trims(Convert.ToInt32(txtsearchlpono.Text));

            //}
            //else
            //{
            //    MessageBox.Show("Please Enter Lpo No", "PURCHASE NO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    txtsearchlpono.Text = ""; txtsearchlpono.Focus();
            //    gvtrimsorder.DataSource = null;
            //    clear_basic();
            //}
        }

        private void button1_Click(object sender, EventArgs e)
        {
            txtsearchlpono.Text = ""; txtsearchlpono.Focus();
            gvtrimsorder.DataSource = null;
            clear_basic();

        }

        private void btnprintgoods_Click(object sender, EventArgs e)
        {
            //get print priview
            //print TRIMS PURCHASE ORDER List


            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to Print this record?", "Print Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {

                    //decimal ostk = 0;
                    if (txtsearchlpono.Text != "")
                    {

                        System.Data.DataTable dtreport = new System.Data.DataTable();
                        BAL_booking bal = new BAL_booking();
                        dtreport = bal.GetPOSheet1("purchaseorderbyid", (txtsearchlpono.Text));
                        if (dtreport.Rows.Count > 0)
                        {
                            rptViewer r = new rptViewer();
                            r.View_Report("trimsprint", "", dtreport, "P");
                            r.Show();
                        }
                        else
                        {
                            MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }
                    }

                }

            }
            catch (Exception ex)
            {
                //Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }
        }
        public void getotherreferen()
        {
            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dtother = new System.Data.DataTable();
            System.Data.DataTable dtothersum = new System.Data.DataTable();

            dtother = bal.GetPOSheet("getotherreferencepurchase", Convert.ToInt32(txtsearchlpono.Text));
            dtothersum = bal.GetPOSheet("getotherreferencepurchase_sum", Convert.ToInt32(txtsearchlpono.Text));
            if (dtother.Rows.Count > 0)
            {
                if (dtothersum.Rows.Count > 0)
                {

                    if (dtother.Rows.Count > 0)
                    {
                        gvotherreference.Enabled = true;
                        gvotherreference.DataSource = dtother;
                        txtotherexpenses.Text = dtothersum.Rows[0]["totalsum"].ToString();
                    }
                }
            }
        }
        private void chkotherreference_CheckedChanged(object sender, EventArgs e)
        {
            gvotherreference.DataSource = null;
            gvotherreference.Enabled = false;
            chkPaymentRequestDetails.Checked = false;
            if (chkotherreference.Checked == true)
            {

                getotherreferen();

            }
            else if (chkotherreference.Checked == false)
            {
                gvotherreference.DataSource = null;
                gvotherreference.Enabled = false;

            }
        }
        public void update_ETA(string _ETADATE)
        {
            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();

            //dt = bal.Updatestatus_pi("updatepino", Convert.ToInt32(txtsearchlpono.Text), _status, DateTime.Now.ToString("dd/MMM/yyyy"));
            MessageBox.Show("Data Updated Successfully", "UPDATE", MessageBoxButtons.OK, MessageBoxIcon.Information);

        }
        public void updatestatus_pi(Int32 _lpono, string _status)
        {
            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            if (txtpireference.Text != "")
            {
                dt = bal.Updatestatus_pi("updatepino", Convert.ToInt32(txtsearchlpono.Text), _status, DateTime.Now.ToString("dd/MMM/yyyy"));
                MessageBox.Show("Data Updated Successfully", "UPDATE", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }

        }
        public void updatestatus(Int32 _lpono, string _comment, string _status)
        {
            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = bal.Updatestatus1("updatestatusfortrims", (txtsearchlpono.Text), _status, _comment);
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("Data Updated Successfully", "UPDATE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //txtsearchlpono.Text = ""; txtsearchlpono.Focus();
            }
        }

        public void updatestatus1(string _lpono, string _comment, string _status)
        {
            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = bal.Updatestatus1("updatestatusfortrims", (txtsearchlpono.Text), _status, _comment);
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("Data Updated Successfully", "UPDATE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //txtsearchlpono.Text = ""; txtsearchlpono.Focus();
            }

        }


        public void sendEMailThroughOUTLOOK(Int32 _bookno, string senderemailid)
        {
            erpdbDataContext context = new erpdbDataContext();
            Common c = new Common();
            var query1 = (from x in context.trimsorderdetails
                          join x2 in context.registrations
                          on x.regid equals x2.regid

                          select new
                          {
                              x2.username,
                              x2.companyid,
                              x.lpono,
                              x.status
                          }).ToList();


            if (query1.Count() > 0)
            {
                List<string> ls = new List<string>();

                SmtpClient server = new SmtpClient();
                server.Port = 587;
                server.EnableSsl = true;
                server.Host = "smtp.fashions4ever.ae";
                server.Credentials = new System.Net.NetworkCredential("erp@fashions4ever.ae", "sohel007");
                //server.UseDefaultCredentials = false;
                //senderemailid
                MailMessage mail = new MailMessage();
                mail.From = new MailAddress("erp@fashions4ever.ae");

                mail.To.Add("erp@fashions4ever.ae" + "," + "erp@fashions4ever.ae");
                //mail.CC.Add("euro_trs@emirates.net.ae");

                mail.Subject = "DEAR " + query1[0].username.ToUpper() + "PURCHASE NO : " + query1[0].lpono + query1[0].status + "BY MR." + Common.Username1;
                mail.Body = "";
                mail.IsBodyHtml = true;

                try
                {
                    server.Send(mail);
                    MessageBox.Show("MAIL SENT SUCCESSFULLY");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("MAIL NOT SENT SUCCESSFULLY , DUE TO SOME REASO ", ex.Message);
                }
            }
        }

        
        private void btnapproved_Click(object sender, EventArgs e)
        {
            BAL_ADD_PAYMENTPROCESS bal = new App_Code.BAL.BAL_ADD_PAYMENTPROCESS();

            System.Data.DataTable dt = new System.Data.DataTable();
            System.Data.DataTable dtCheckEnquiry = new System.Data.DataTable();
            dtCheckEnquiry = bal.CheckEnquiryClosedOrNotbyLpono("CheckEnquiryClosedOrNotbyLpono", Convert.ToString(txtsearchlpono.Text.Trim()));
            if (dtCheckEnquiry.Rows.Count <= 0)
            {
                dt = bal.GetLpoDetailsIsPAYMENTREQUESTED("GetLpoDetailsIsPAYMENTREQUESTED", Convert.ToInt32(txtsearchlpono.Text.Trim()));
                if (dt.Rows.Count <= 0)
                {

                    if (txtsearchlpono.Text != "" && txtsearchlpono.Text != null)
                    {
                        if (txtcomment1.Text == "") { txtcomment1.Text = "NONE"; }
                        this.Cursor = Cursors.WaitCursor;
                        this.Enabled = false;
                        updatestatus1((txtsearchlpono.Text), txtcomment1.Text.ToUpper(), "APPROVED");
                        histryofcomments_APPROVED(Convert.ToInt32(txtsearchlpono.Text));
                        btnsearchlpono.PerformClick();
                        notifyIcon1.ShowBalloonTip(100, "EURO", txtsearchlpono.Text + "  APPROVED ", ToolTipIcon.Info);
                        this.Enabled = true;
                        this.Cursor = Cursors.Arrow;
                        txtcomment1.Text = "";
                    }
                    else
                    {
                        MessageBox.Show("Required Purchase No.", "Blank PURCHASE NO Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtcomment1.Text = ""; txtcomment1.Focus();
                    }
                    btnsearchlpono.PerformClick();
                }

                else
                {
                    MessageBox.Show("Advance Payment Already Requested,Please Check Details ");
                }
            }
            else
            {
                MessageBox.Show("Selected Lpono " + txtsearchlpono.Text.Trim() + " Under ,Please Closed  Enquiry NO, BOOKING NO By Authorized Person..! ");
                txtsearchlpono.Focus();
            }
        }
        private void histryofcomments_UNAPPROVED(int _lpono)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = txtcomment1.Text.Trim().ToUpper();

            string _header = "";
            string _status = "";
            string _placeby = "";
            _header = "DATE TIME :" + DateTime.Now + "\n";
            _status = "STATUS : UNAPPROVED";
            _placeby = "USERNAME : " + Common.Username1;

            _commentlist = _header + "\n" + _status + "\n" + _placeby + "\n" + txtcomment1.Text.Trim().ToUpper() + "\n\n";

            trimscommentdetail c = new trimscommentdetail()
            {
                comment = _commentlist.ToUpper(),
                lpono = Convert.ToInt32(txtsearchlpono.Text),
            };
            context.trimscommentdetails.InsertOnSubmit(c);
            context.SubmitChanges();
        }
        private void histryofcomments_DEACTIVE(int _lpono)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = txtcomment1.Text.Trim().ToUpper();

            string _header = "";
            string _status = "";
            string _placeby = "";
            _header = "DATE TIME :" + DateTime.Now + "\n";
            _status = "STATUS : DEACTIVE";
            _placeby = "USERNAME : " + Common.Username1;

            _commentlist = _header + "\n" + _status + "\n" + _placeby + "\n" + txtcomment1.Text.Trim().ToUpper() + "\n\n";

            trimscommentdetail c = new trimscommentdetail()
            {
                comment = _commentlist.ToUpper(),
                lpono = Convert.ToInt32(txtsearchlpono.Text),
            };
            context.trimscommentdetails.InsertOnSubmit(c);
            context.SubmitChanges();
        }
        private void histryofcomments_APPROVED(int _lpono)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = txtcomment1.Text.Trim().ToUpper();

            string _header = "";
            string _status = "";
            string _placeby = "";
            _header = "DATE TIME :" + DateTime.Now + "\n";
            _status = "STATUS : APPROVED";
            _placeby = "USERNAME : " + Common.Username1;

            _commentlist = _header + "\n" + _status + "\n" + _placeby + "\n" + txtcomment1.Text.Trim().ToUpper() + "\n\n";

            trimscommentdetail c = new trimscommentdetail()
            {
                comment = _commentlist.ToUpper(),
                lpono = Convert.ToInt32(txtsearchlpono.Text),
            };
            context.trimscommentdetails.InsertOnSubmit(c);
            context.SubmitChanges();

        }
        private void btnunapproved_Click(object sender, EventArgs e)
        {
            BAL_ADD_PAYMENTPROCESS bal = new App_Code.BAL.BAL_ADD_PAYMENTPROCESS();
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = bal.GetLpoDetailsIsPAYMENTREQUESTED("GetLpoDetailsIsPAYMENTREQUESTED", Convert.ToInt32(txtsearchlpono.Text.Trim()));
            if (dt.Rows.Count <= 0)
            {

                if (txtcomment1.Text != "")
                {
                    updatestatus1((txtsearchlpono.Text), txtcomment1.Text.Trim().ToUpper(), "UNAPPROVED");
                    histryofcomments_UNAPPROVED(Convert.ToInt32(txtsearchlpono.Text));
                    //SearchTrimsPurchaesno();
                    txtcomment1.Text = "";
                    btnsearchlpono.PerformClick();
                    notifyIcon1.ShowBalloonTip(100, "EURO", txtsearchlpono.Text + "  UNAPPROVED ", ToolTipIcon.Info);
                }
                else
                {
                    //MessageBox.Show("Required Comment", "COMMENT", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MessageBox.Show("Blank comment can not be entered.", "Blank Comment Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    txtcomment1.Text = ""; txtcomment1.Focus();
                }
                btnsearchlpono.PerformClick();
            }
            else
            {
                MessageBox.Show("Advance Payment Already Requested,Please Check Details ");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //CHK BOOKING DETAILS


        }

        private void txtportofdischarge_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtpriceoption_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtsearchlpono_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void gvtrimsorder_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {

            //if (!String.IsNullOrEmpty(e.Value.ToString()))
            //{
            //    Color bc = Color.White;
            //    Color fc = Color.Black;
            //    if (e.Value.ToString().ToUpper() == "ONE TO ONE")
            //    {
            //        bc = Color.Crimson;
            //        fc = Color.White;
            //    }
            //    else if (e.Value.ToString().ToUpper() == "PROGRAMME BOOKING")
            //    {
            //        bc = Color.Green;
            //        fc = Color.White;
            //    }
            //    if (bc != Color.White && fc != Color.Black)
            //    {
            //        for (int i = 0; i < gvtrimsorder.ColumnCount; i++)
            //        {
            //            gvtrimsorder.Rows[e.RowIndex].Cells[i].Style.BackColor = bc;
            //            gvtrimsorder.Rows[e.RowIndex].Cells[i].Style.ForeColor = fc;
            //        }
            //        e.CellStyle.SelectionBackColor = bc;
            //        e.CellStyle.SelectionForeColor = fc;
            //    }
            //}
        }


        private void gvtrimsorder_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.Control && e.KeyCode == Keys.S)
            //{
            //    showCustomerDetails();
            //}
            //else if (e.Control && e.KeyCode == Keys.F)
            //{
            //    Control_tabindex();
            //}
            //else if (e.KeyCode == Keys.F5)
            //{
            //    gvtrimsorder.SelectedRows[0].Cells[2].Value = string.Empty;
            //    gvtrimsorder.SelectedRows[0].Cells[4].Value = string.Empty;
            //    gvtrimsorder.SelectedRows[0].Cells[21].Value = string.Empty;
            //    gvtrimsorder.SelectedRows[0].Cells[27].Value = string.Empty;
            //    getCustomerStatus(datagridSearchData.SelectedRows[0].Cells);
            //}


        }

        private void txtsearchlpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearchlpono.PerformClick();
            }
        }

        private void gvtrimsorder_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void btnupdateetadate_Click(object sender, EventArgs e)
        {
            //update pi reference no in lpono and bind grid with lpono
            //updatestatus_pi(Convert.ToInt32(txtsearchlpono.Text), txtpireference.Text.Trim().ToUpper());
            //SearchTrimsPurchaesno();
        }

        private void rbtAdvance_CheckedChanged(object sender, EventArgs e)
        {

            PaymentTypeCondi();
            Discount();
        }

        private void rbtttpayment_CheckedChanged(object sender, EventArgs e)
        {
            PaymentTypeCondi(); Discount();
        }
        public void PaymentTypeCondi()
        {
            //txtPaymentType2.Visible = true;
            //txtpaymentpercentage1.Visible = true;

            //if (rbtInvoiceBase.Checked == true)
            //{
            //    txtpaymentpercentage.Text = "100";
            //    txtPaymentType1.Text = txtDay.Text + " DAYS OF CREADIT";

            //    txtPaymentType2.Visible = false;
            //    txtpaymentpercentage1.Visible = false;

            //}
            //if (rbtPI.Checked == true)
            //{
            //    txtDay.Text = "3";
            //    txtpaymentpercentage.Text = "100";
            //    txtPaymentType1.Text = txtDay.Text + " DAYS OF CREADIT";

            //    txtPaymentType2.Visible = false;
            //    txtpaymentpercentage1.Visible = false;

            //}
            //if (rbtPIHalf.Checked == true)
            //{
            //    txtpaymentpercentage.Text = "30";
            //    txtPaymentType1.Text = "ADVANCE TT PAYMENT";

            //    txtPaymentType2.Text = txtDay.Text + " DAYS OF CREADIT";
            //    txtpaymentpercentage1.Text = Convert.ToString(Convert.ToDecimal(100.00) - Convert.ToDecimal(txtpaymentpercentage.Text));


            //}
        }
        private void button2_Click_1(object sender, EventArgs e)
        {
            if (txtsearchlpono.Text != "")
            {
                BAL_ADD_PAYMENTPROCESS bal = new App_Code.BAL.BAL_ADD_PAYMENTPROCESS();
                System.Data.DataTable dt = new System.Data.DataTable();
                dt = bal.GetLpoDetailsIsPAYMENTREQUESTED("GetLpoDetailsIsPAYMENTREQUESTED", Convert.ToInt32(txtsearchlpono.Text.Trim()));
                if (dt.Rows.Count <= 0)
                {

                    pnlPaymentRequest.Visible = true;
                    txtpaymentpercentage.Text = "25";
                    txtpaymentpercentage1.Text = Convert.ToString(Convert.ToDecimal(100.00) - Convert.ToDecimal(txtpaymentpercentage.Text));
                    txtDueAmt.Text = txtTAmount.Text;


                    decimal _discount = decimal.Zero;
                    decimal _finalamt = decimal.Zero;
                    RS_N2W1 rs = new RS_N2W1();
                    if (txtpaymentpercentage.Text != "")
                    {
                        _discount = Convert.ToDecimal(100.00) - Convert.ToDecimal(txtpaymentpercentage.Text);
                        _discount = _discount / 100;
                        _finalamt = _discount * Convert.ToDecimal(txtDueAmt.Text);
                        _finalamt = decimal.Round(_finalamt, 2);
                        //txtrequestToAmt.Text = _finalamt.ToString();
                    }
                }
                else
                {
                    MessageBox.Show("Advance Payment Already Requested,Please Check Details ");
                }
            }
            else
            {
                MessageBox.Show("PLEASE MENTION lpoNO ...");
                txtsearchlpono.Focus();
            }
        }

        private void txtpaymentpercentage_TextChanged(object sender, EventArgs e)
        {
            Discount();


        }
        public void Discount()
        {
            decimal _discount = decimal.Zero;
            decimal _finalamt = decimal.Zero;
            RS_N2W1 rs = new RS_N2W1();
            if (txtpaymentpercentage.Text != "")
            {
                _discount = Convert.ToDecimal(100.00) - Convert.ToDecimal(txtpaymentpercentage.Text);
                _discount = _discount / 100;
                _finalamt = _discount * Convert.ToDecimal(txtDueAmt.Text);
                _finalamt = decimal.Round(_finalamt, 2);
                //txtrequestToAmt.Text = _finalamt.ToString();
                //txtrequestToAmt.Text = Convert.ToString(Convert.ToDecimal(txtDueAmt.Text) - Convert.ToDecimal(txtrequestToAmt.Text));
            }
            txtpaymentpercentage1.Text = Convert.ToString(Convert.ToDecimal(100.00) - Convert.ToDecimal(txtpaymentpercentage.Text));
        }
        private void btnPaymentRequest_Click(object sender, EventArgs e)
        {
            //sp: InsertPaymentRequest_Advance

            BAL_ADD_PAYMENTPROCESS bal = new App_Code.BAL.BAL_ADD_PAYMENTPROCESS();
            BO_ADD_PAYMENTPROCESS obj = new App_Code.BO.BO_ADD_PAYMENTPROCESS();
            System.Data.DataTable dtreport = new System.Data.DataTable();
            bal_add_accountinvoice bal1 = new bal_add_accountinvoice();
            dtreport = bal1.cstsheetpurchaseorderlistbylpono("GetTrismLpoDetailsbyLponoNumber", Convert.ToInt32(txtsearchlpono.Text.Trim()));
            if (dtreport.Rows.Count > 0)
            {
                for (int i = 0; i < dtreport.Rows.Count; i++)
                {
                    obj.Datetime = DateTime.Now;
                    obj.Buyercode = Common.InsertBuyerCode("TRIMS_ROW_MATERIAL");
                    obj.Rowmaterialtype = "TRIMS_ROW_MATERIAL";
                    obj.Lpono = Convert.ToInt32(txtsearchlpono.Text.Trim());
                    obj.TotalDueAmt = Convert.ToDecimal(txtDueAmt.Text.Trim());
                    obj.TotalAmt = Convert.ToDecimal(txtDueAmt.Text.Trim());
                    obj.Regid = Common.UserID;
                    obj.Trimssubcategoryid = Convert.ToInt32(dtreport.Rows[i]["trimssubcategoryid"].ToString());
                    obj.Lpono = Convert.ToInt32(txtsearchlpono.Text.Trim());
                    obj.FCYID = Convert.ToInt32(Common.factoryid);
                    obj.ITEMID = Convert.ToInt32(Convert.ToInt32(dtreport.Rows[i]["itemid"].ToString()));

                    try
                    {
                        bal.InsertPaymentProcedure_Trims("InsertPaymentProcedure_Trims", obj);
                        bal = new App_Code.BAL.BAL_ADD_PAYMENTPROCESS();

                        bal.UpdateAdvancePaymentRequestbyLpoNO1("UpdateAdvancePaymentRequestbyLpoNO1", Convert.ToInt32(txtsearchlpono.Text.Trim()), txtPaymentType1.Text.Trim(), txtPaymentType2.Text.Trim(), Convert.ToInt32(txtDay.Text.Trim()), Convert.ToInt32(txtpaymentpercentage.Text), Convert.ToInt32(txtpaymentpercentage1.Text), DateTime.Now);
                        pnlPaymentRequest.Visible = false;


                    }
                    catch (Exception EXP)
                    {
                        MessageBox.Show(EXP.Message);
                    }
                }
            }
        }

        private void chkPaymentRequestDetails_CheckedChanged(object sender, EventArgs e)
        {
            chkotherreference.Checked = false;
            gvotherreference.DataSource = null;
            gvotherreference.Enabled = true;
            if (chkPaymentRequestDetails.Checked == true)
            {
                BAL_ADD_PAYMENTPROCESS bal = new App_Code.BAL.BAL_ADD_PAYMENTPROCESS();
                System.Data.DataTable dt = new System.Data.DataTable();
                dt = bal.GetLpoDetailsIsPAYMENTREQUESTED("GetLpoDetailsbyAdvanceOnly", Convert.ToInt32(txtsearchlpono.Text.Trim()));
                gvotherreference.DataSource = dt;
                Common.gridcolor2(gvotherreference);
            }
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void rbtPIHalf_CheckedChanged(object sender, EventArgs e)
        {
            PaymentTypeCondi(); Discount();
        }

        private void txtDay_TextChanged(object sender, EventArgs e)
        {
            PaymentTypeCondi(); Discount();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            pnlPaymentRequest.Visible = false;
        }

        private void chkBOOK_CheckedChanged(object sender, EventArgs e)
        {
            

        }

        private void gvotherreference_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void gvotherreference_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dataGridView1.Columns["btnClick"].Index && e.RowIndex >= 0)
            {
                string _bookno = string.Empty;
                _bookno = dataGridView1["bookno", e.RowIndex].Value.ToString();
                sample.newbomlist B = new garment_erp2.sample.newbomlist();
                B._bookno = Convert.ToInt32(_bookno);
                B.Show();

            }
        }
    }
}
