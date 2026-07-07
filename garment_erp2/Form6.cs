using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Net;

namespace garment_erp2
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            SqlConnection conn;
            conn = new SqlConnection(@"Data Source=DESKTOP-34L2I2C\SQLEXPRESS;Initial Catalog=trouser;Persist Security Info=True;User ID=euro;Password=euro");


            SqlConnection conn1;
            conn1 = new SqlConnection(@"Data Source=.\SQLEXPRESS;Initial Catalog=thisnew;Integrated Security=True");

            if (conn.State == ConnectionState.Open)
            {
                conn.Close();
            }
            conn.Open();

            if (conn1.State == ConnectionState.Open)
            {
                conn1.Close();
            }
            conn1.Open();
            foreach (DataGridViewRow dr in dataGridView1.Rows)
            {
                Int32 _HITID = Convert.ToInt32(dr.Cells[0].Value.ToString());

                SqlCommand cmd1 = new SqlCommand("SELECT  POSTATUS FROM POPLANDETAILS WHERE HITID=" + _HITID + " ", conn1);
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd1);
                da.Fill(dt);
                if (dt.Rows.Count > 0)
                {
                    string _STATUS = dt.Rows[0]["postatus"].ToString();

                    SqlCommand cmd = new SqlCommand("update poplandetails set postatus='" + _STATUS + "' where hitid='" + _HITID + "'", conn);
                    DataTable dt1 = new DataTable();
                    SqlDataAdapter da1 = new SqlDataAdapter(cmd);
                    cmd.ExecuteNonQuery();
                }
            }


        }

        //private void button12_Click(object sender, EventArgs e)
        //{
        //    App_Code.erpdbDataContext context = new erpdbDataContext();

        //    BAL_booking bl = new BAL_booking();
        //    //DataTable dt = new DataTable();
        //    //decimal _actualqty = decimal.Zero;
        //    System.Data.DataTable dt1 = new System.Data.DataTable();
        //    System.Data.DataTable dt2 = new System.Data.DataTable();
        //    System.Data.DataTable dt3 = new System.Data.DataTable();
        //    dt1 = bl.getlpoitemidbylponoandetfnoandcolor_bomlist("getfreestocklistupdateintopurchaseorder");
        //    if (dt1.Rows.Count > 0)
        //    {
        //        for (int i = 0; i < dt1.Rows.Count; i++)
        //        {
        //            var chklist = (from x in context.fabricpurchaseitemorderlists
        //                           where x.lpono == Convert.ToInt32(dt1.Rows[i]["lpono"].ToString().ToUpper()) && x.etfno == Convert.ToString(dt1.Rows[i]["etfno"].ToString().ToUpper()) && x.color == dt1.Rows[i]["COLOR"].ToString().ToUpper()
        //                           select x).ToList();


        //            if (chklist.Count() == 0)
        //            {
        //                fabricpurchaseitemorderlist f = new fabricpurchaseitemorderlist()
        //                {

        //                    composition = dt1.Rows[i]["composition"].ToString().ToUpper(),
        //                    weight = dt1.Rows[i]["weight"].ToString().ToUpper(),
        //                    width = dt1.Rows[i]["width"].ToString().ToUpper(),
        //                    artno = dt1.Rows[i]["articaleno"].ToString().ToUpper(),
        //                    bookitemid = 0,
        //                    lpono = Convert.ToInt32(dt1.Rows[i]["lpono"].ToString().ToUpper()),
        //                    color = dt1.Rows[i]["COLOR"].ToString().ToUpper(),
        //                    currencyname = "USD",
        //                    inusedunitprice = Convert.ToDecimal(dt1.Rows[i]["unitprice"].ToString().ToUpper()),
        //                    moq = Convert.ToInt32(((dt1.Rows[i]["qty"].ToString().ToUpper()))),
        //                    etfno = dt1.Rows[i]["etfno"].ToString().ToUpper(),
        //                    type = dt1.Rows[i]["uniteqty"].ToString().ToUpper(),
        //                    fabstatus = "OLD STOCK",
        //                };
        //                context.fabricpurchaseitemorderlists.InsertOnSubmit(f);
        //                context.SubmitChanges();
        //                if (f.lpoitemid > 0)
        //                {
        //                    dt3 = bl.updatelpoitemid("updatelpoitemidbystockid", Convert.ToInt32(dt1.Rows[i]["lpono"].ToString()), dt1.Rows[i]["etfno"].ToString(), dt1.Rows[i]["color"].ToString(), Convert.ToInt32(f.lpoitemid));

        //                }
        //            }
        //        }
        //    }

        //}

        //private void button1_Click(object sender, EventArgs e)
        //{
        //    //App_Code.erpdbDataContext context = new erpdbDataContext();

        //    //BAL_booking bl = new BAL_booking();
        //    ////DataTable dt = new DataTable();
        //    ////decimal _actualqty = decimal.Zero;
        //    //System.Data.DataTable dt1 = new DataTable();
        //    //System.Data.DataTable dt2 = new DataTable();
        //    //DataTable dt3 = new DataTable();
        //    //dt1 = bl.getlpoitemidbylponoandetfnoandcolor_bomlist("getbookitemidbypurchaseorderlist");
        //    //if (dt1.Rows.Count > 0)
        //    //{
        //    //    for (int i = 0; i < dt1.Rows.Count; i++)
        //    //    {
        //    //        dt3 = bl.updatelpoitemidBYBOMITEMID("updatelpoitemidbybomitemid", Convert.ToInt32(dt1.Rows[i]["bookitemid"].ToString()), Convert.ToInt32(dt1.Rows[i]["lpoitemid"].ToString()));


        //    //    }
        //    //}

        //}

        //private void Form6_Load(object sender, EventArgs e)
        //{
        //    dataGridView1.Rows.Add(1);
        //}
        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = dataGridView1.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void PasteClipboardValue()
        {
            //Show Error if no cell is selected
            if (dataGridView1.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(dataGridView1);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= dataGridView1.Columns.Count - 1 && iRowIndex <= dataGridView1.Rows.Count - 1)
                    {
                        DataGridViewCell cell = dataGridView1[iColIndex, iRowIndex];
                        //Copy to selected cells if 'chkPasteToSelectedCells' is checked
                        //if ((chkPasteToSelectedCells.Checked && cell.Selected) ||
                        //    (!chkPasteToSelectedCells.Checked))
                        //    cell.Value = cbValue[rowKey][cellKey];


                        if ((cell.Selected))
                            cell.Value = cbValue[rowKey][cellKey];
                    }
                    iColIndex++;
                }
                iRowIndex++;
            }
        }
        private DataGridViewCell GetStartCell(DataGridView dgView)
        {
            //get the smallest row,column index
            if (dgView.SelectedCells.Count == 0)
                return null;

            int rowIndex = dgView.Rows.Count - 1;
            int colIndex = dgView.Columns.Count - 1;

            foreach (DataGridViewCell dgvCell in dgView.SelectedCells)
            {
                if (dgvCell.RowIndex < rowIndex)
                    rowIndex = dgvCell.RowIndex;
                if (dgvCell.ColumnIndex < colIndex)
                    colIndex = dgvCell.ColumnIndex;

            }

            return dgView[colIndex, rowIndex];
        }
        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CopyToClipboard();

            //Clear selected cells
            foreach (DataGridViewCell dgvCell in dataGridView1.SelectedCells)
                dgvCell.Value = string.Empty;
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
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();



            foreach (DataGridViewRow dr in dataGridView1.Rows)
            {
                //string _status = (dr.Cells[1].Value.ToString());
                Int32 _smpleid = Convert.ToInt32(dr.Cells[0].Value.ToString());
                Int32 _smpleid1 = Convert.ToInt32(dr.Cells[1].Value.ToString());
                var getall = (from x in context.styleorderitemdetails
                              where x.styleorderitemid == _smpleid
                              select x).ToList();
                if (getall.Count() > 0)
                {

                    foreach (App_Code.styleorderitemdetail sm in getall)
                    {
                        sm.orderqty = _smpleid1;
                        context.SubmitChanges();
                    }
                }
            }


        }
        private void deletedrowsselected()
        {
            if (this.dataGridView1.SelectedRows.Count > 0)
            {
                dataGridView1.Rows.RemoveAt(this.dataGridView1.SelectedRows[0].Index);
            }
        }
        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == System.Windows.Forms.Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case System.Windows.Forms.Keys.C:
                            CopyToClipboard();
                            break;

                        case System.Windows.Forms.Keys.D:
                            deletedrowsselected();
                            break;

                        case System.Windows.Forms.Keys.V:
                            PasteClipboardValue();
                            break;


                        case System.Windows.Forms.Keys.A:
                            dataGridView1.Rows.Add();
                            break;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            foreach (DataGridViewRow dr in dataGridView1.Rows)
            //string _status = (dr.Cells[1].Value.ToString());
            {
                Int32 _smpleid = Convert.ToInt32(dr.Cells[0].Value.ToString());

                var getall = (from x in context.sampleplanrequests
                              where x.sampleid == _smpleid
                              select x).ToList();
                if (getall.Count() > 0)
                {

                    foreach (App_Code.sampleplanrequest sm in getall)
                    {
                        sm.sampleid = _smpleid;
                        sm.status = "PATTERN";
                        sm.remark = "as per hervinder";
                        context.SubmitChanges();
                    }
                }
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click_1(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            MAINTAINCTNBYPOID(Convert.ToInt32(textBox1.Text.Trim()));
        }
        private void MAINTAINCTNBYPOID(Int32 POID)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.maintainctnbypoid("maintainctnbypoid", POID);
            if (dt.Rows.Count > 0)
            {
                for (Int32 i = 0; i < dt.Rows.Count; i++)
                {

                    DataTable dt1 = new DataTable();
                    dt1 = balacc.pckdgetdetailsbyid("pckdgetdetailsbyid", POID, Convert.ToInt32(dt.Rows[i]["TO1"].ToString()));

                    for (Int32 i1 = 0; i1 < dt1.Rows.Count; i1++)
                    {
                        if (i1 >= 1)
                        {
                            balacc.updatemaintainctnbypoid("updatemaintainctnbypoid", Convert.ToInt32(dt1.Rows[i1]["pkid"].ToString()));
                        }
                    }
                }
            }

        }


        private void button8_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

            //App_Code.erpdbDataContext context = new erpdbDataContext();


            //for (int k = 2871; k <= 2872; k++)
            //{
            //    var getallupdate = (from x in context.markercreateplannings
            //                        where x.markerid == k
            //                        select x).ToList();
            //    if (getallupdate.Count() > 0)
            //    {

            //        markercreateplanning1 m = new markercreateplanning1()
            //        {
            //            datetime = getallupdate[0].datetime,
            //            plantype = getallupdate[0].plantype,
            //            username = getallupdate[0].username,
            //            assumconsuption = decimal.Zero,
            //            ismarker = getallupdate[0].ismarker,

            //        };
            //        context.markercreateplanning1s.InsertOnSubmit(m);
            //        context.SubmitChanges();
            //    }

            //var getallupdate = (from x in context.markercreateplanning1s
            //                    where x.markerid == m.markerid
            //                    select x).ToList();
            //if (getallupdate.Count() > 0)
            //{
            //    foreach (App_Code.markercreateplanning1 pr in getallupdate)
            //    {
            //        pr.plantype = getallupdate[0].plantype;
            //        pr.datetime = getallupdate[0].datetime;
            //        pr.username = getallupdate[0].username;
            //        pr.remark = getallupdate[0].remark;
            //        pr.ismarker = 1;
            //        context.SubmitChanges();
            //    }
            //}
            //}
        }

        private void button12_Click(object sender, EventArgs e)
        {

        }

        private void button10_Click(object sender, EventArgs e)
        {
            //App_Code.erpdbDataContext CONTEXT = new erpdbDataContext();
            //var GETALL = (from X in CONTEXT.emtitemstockissueddetails
            //              select X).ToList();
            //if (GETALL.Count() > 0)
            //{
            //    for (int k = 0; k < GETALL.Count(); k++)
            //    {
            //        var al1 = (from x1 in CONTEXT.emtitemliststockdetails
            //                   where x1.emtitemlist == Convert.ToInt32(GETALL[k].emtitemlist)
            //                   select x1).ToList();
            //        if (al1.Count() > 0)
            //        {
            //            foreach (emtitemliststockdetail e1 in al1)
            //            {
            //                e1.sizeqty = e1.sizeqty + Convert.ToInt32(GETALL[k].issuedqty.ToString());
            //                CONTEXT.SubmitChanges();
            //            }
            //        }
            //    }
            //}
            App_Code.erpdbDataContext context = new erpdbDataContext();
            var getupdate = (from x in context.emtitemliststockdetails
                             select x).ToList();
            if (getupdate.Count() > 0)
            {
                for (int k = 0; k < getupdate.Count(); k++)
                {
                    //char[] delimiterChars = { 'S', 'R', 'l', '/' };

                    string _size = string.Empty;
                    _size = getupdate[k].size.Trim().ToString();

                    char lastdigit = _size[_size.Length - 1];

                    //char lastdigit = _size[_size.Substring(2, _size.Length)];
                    string[] waist = _size.ToString().Trim().Split(lastdigit);

                    char[] delimiters = { 'S', 'R', 'l', '/' };
                    string[] parts = _size.Split(delimiters, StringSplitOptions.None);


                    foreach (App_Code.emtitemliststockdetail bm in getupdate)
                    {
                        bm.waist = (Convert.ToString(waist[0].Trim().ToString()));
                        bm.inseam = (lastdigit.ToString()); //_I.ToString();
                        context.SubmitChanges();
                    }
                }
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {

            App_Code.erpdbDataContext context = new erpdbDataContext();


            //for (Int32 J = 0; J < 582; J++)
            //{
            //    App_Code.tmsinvoicegenerated TM = new tmsinvoicegenerated()
            //    {
            //         regid=84,
            //    };
            //    context.tmsinvoicegenerateds.InsertOnSubmit(TM);
            //    context.SubmitChanges();

            //}

            //var all = (from x in context.packingitemlistnumbers
            //           where x.poid == 350911
            //           select x).ToList();
            //if (all.Count() > 0)
            //{
            //    for (Int32 J = 0; J < all.Count(); J++)
            //    {
            //        var getpk = (from x in context.packingitemlists
            //                     where x.pkitemid == Convert.ToInt32(all[J].pkitemid)
            //                     select x).ToList();
            //        if (getpk.Count() > 0)
            //        {
            //            var all1 = (from x in context.packingitemlistnumbers
            //                        where x.pkitemid == getpk[0].pkitemid
            //                        select x).ToList();
            //            if (all.Count() > 0)
            //            {
            //                foreach (App_Code.packingitemlistnumber n in all1)
            //                {
            //                    n.poid = getpk[0].poid;
            //                    context.SubmitChanges();
            //                }
            //            }
            //        }

            //    }
            //}

            BAL_MASTERCHART balm = new BAL_MASTERCHART();
            DataTable dt = new DataTable();
            dt = balm.getalldata_sizeid("getalldata_sizeid");
            for (Int32 j = 0; j < dt.Rows.Count; j++)
            {
                DataTable dt1 = new DataTable();
                dt1 = balm.getsizeidbyponoandcolorandsize("getsizeidbyponoandcolorandsize", dt.Rows[j]["pono"].ToString(), dt.Rows[j]["color"].ToString(), dt.Rows[j]["size"].ToString());
                if (dt1.Rows.Count > 0)
                {
                    balm.updatemarkerplanningitemlistbyponoandcolorandsize("updatemarkerplanningitemlistbyponoandcolorandsize", dt1.Rows[0]["pono"].ToString(), dt1.Rows[0]["color"].ToString(), dt1.Rows[0]["size"].ToString(), Convert.ToInt32(dt1.Rows[0]["SIZEID"].ToString()));

                }
            }
            // end ////

            dt = balm.getalldata_sizeid("getpartycuttingidbypkitemid");
            for (Int32 j = 0; j < dt.Rows.Count; j++)
            {
                balm.updatepartycuttingidbypkitemid("updatepartycuttingidbypkitemid", Convert.ToInt32(dt.Rows[j]["pkitemid"].ToString()), Convert.ToInt32(dt.Rows[j]["partycuttingid"].ToString()));

            }

        }

        private void button13_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.accountinvoice_view("GETHITID");
            if (dt.Rows.Count > 0)
            {
                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    //updateqtybyhitid
                    DataTable dt1 = new DataTable();
                    dt1 = balacc.deletepackingitemlistnumberbypkid("GETQTYBYHITID1", Convert.ToInt32(dt.Rows[j]["hitid"].ToString()));
                    if (dt1.Rows[0][0].ToString() != "")
                    {
                        balacc.updateqtybyhitid("updateqtybyhitid", Convert.ToInt32(dt1.Rows[0][0].ToString()), Convert.ToInt32(dt.Rows[j]["hitid"].ToString()));
                    }
                    else
                    {
                        dt1 = balacc.deletepackingitemlistnumberbypkid("GETQTYBYHITID", Convert.ToInt32(dt.Rows[j]["hitid"].ToString()));
                        if (dt1.Rows[0][0].ToString() != "")
                        {
                            balacc.updateqtybyhitid("updateqtybyhitid", Convert.ToInt32(dt1.Rows[0][0].ToString()), Convert.ToInt32(dt.Rows[j]["hitid"].ToString()));
                        }
                    }
                }
            }

        }

        private void button14_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            App_Code.erpdbDataContext context = new erpdbDataContext();
            var getall = (from x in context.emtstockdetails
                          where x.isactive == false
                          select new
                          {
                              x.emtid
                          }).ToList();
            for (int i = 0; i <= getall.Count(); i++)
            {
                balacc.updatestyenamebyemtid("updatestyenamebyemtid", getall[i].emtid);
            }
        }

        private void button15_Click(object sender, EventArgs e)
        {
            try
            {
                System.Net.Mail.SmtpClient client = new SmtpClient("mailv.emirates.net.ae");


                client.Port = 25;
                client.EnableSsl = false;
                client.Timeout = 100000;
                client.DeliveryMethod = SmtpDeliveryMethod.Network;
                client.UseDefaultCredentials = false;
                client.Credentials = new NetworkCredential(
                  "erp@fashionsforever.ae", "sohel007");
                MailMessage msg = new MailMessage();

                string _gETFILENAME = string.Empty;
                //_gETFILENAME = "xyz" + extension;
                //System.Net.Mail.Attachment attachment;
                // Get all the files in the sourceDir
                //string _path = Application.StartupPath + "\\TicketEmployeeList\\" + lblvacationid.Text.ToString().Trim() + "\\" + _gETFILENAME;
                string _path = txtpath_applicant.Text.Trim().ToUpper();

                // Get the files that their extension are either pdf of xls. 
                Attachment attachment;
                //Load or add an attachment
                attachment = new Attachment(_path);
                //Save the attachment to a different path
                msg.Attachments.Add(attachment);
                //Now add the attachment to the message
                //Create an instance of the SmtpClient Class

                //_fromemailid
                msg.To.Add("erp@fashionsforever.ae");
                //msg.To.Add("custompro@fashionsforever.ae,hq@fashionsforever.ae,timekeep@fashionsforever.ae,mktg@eurotrs.ae,logistics@eurotrs.ae,pro@eurotrs.ae");
                msg.From = new MailAddress("erp@fashionsforever.ae");
                msg.Subject = " Applicant ID : " + 754 + "  NAME : " + "test" + "  TICKET CONFIRMATION";
                //msg.Body = "demo";
                msg.IsBodyHtml = true;
                msg.Body = "PLZ DO NEED FULL";


                client.Send(msg);
                //InsertPinNumber(_password);
                MessageBox.Show("Successfully Sent Message.");
            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

            //bal_add_accountinvoice BALACC = new bal_add_accountinvoice();
            //App_Code.erpdbDataContext context = new erpdbDataContext();
            //var get = (from x in context.styleorderitemdetails
            //           select x).ToList();
            //if (get.Count() > 0)
            //{
            //    for (int i = 0; i < get.Count(); i++)
            //    {
            //        DataTable dtqty = new DataTable();
            //        dtqty = BALACC.GETPOQTYBYBOOKITEMID("GETPOQTYBYBOOKITEMID", get[i].styleorderitemid);
            //        if (dtqty.Rows[0][0].ToString() != "")
            //        {
            //            BALACC.updateqtybyhitid1("updateqtybyhitid1", get[i].styleorderitemid, Convert.ToInt32(dtqty.Rows[0][0].ToString()));
            //        }

            //    }

            //}

            //App_Code.erpdbDataContext context = new erpdbDataContext();
            //var get = (from x in context.poplandetails
            //           where x.isactive == true
            //           select x).ToList();
            //if (get.Count() > 0)
            //{
            //    for (int i = 0; i < get.Count(); i++)
            //    {
            //        var get1 = (from x in context.generatepos
            //                    where x.hitid == get[i].hitid
            //                    select x).ToList();
            //        if (get1.Count() > 0)
            //        {
            //            var get11 = (from x in context.poplandetails
            //                         where x.hitid == get1[0].hitid
            //                         select x).ToList();
            //            if (get11.Count() > 0)
            //            {
            //                foreach (App_Code.poplandetail ps in get11)
            //                {
            //                    ps.garmentdeliverdate = get1[0].garmentdeleverdate;
            //                    ps.plandate = get1[0].plandate;
            //                    ps.intodate = get1[0].intodate;
            //                    context.SubmitChanges();
            //                }
            //            }
            //        }
            //    }

            //}
        }

        private void Form6_Load(object sender, EventArgs e)
        {

        }

        private void button16_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            for (int i = 4; i <= 1246; i++)
            {
                App_Code.HRemployeemaster emp = new HRemployeemaster();
                {
                    emp.IsActive = true;
                    context.HRemployeemasters.InsertOnSubmit(emp);
                    context.SubmitChanges();
                }
            }

            foreach (DataGridViewRow dr in dataGridView1.Rows)
            {
                Int32 _EMPID = Convert.ToInt32(dr.Cells[0].Value.ToString());
                string _empname = (dr.Cells[1].Value.ToString());

                bal_add_employee balemp = new bal_add_employee();
                balemp.updateGetEmployeeDetailsbyempid1("updateGetEmployeeDetailsbyempid1", _EMPID, _empname);

            }

        }



        private void button17_Click(object sender, EventArgs e)
        {
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = bal.getgarmentvaluedetails("getgarmentvaluedetails");
            for (Int32 i = 0; i < dt.Rows.Count; i++)
            {
                decimal _gmtvalue = decimal.Zero;
                Int32 _bookitemid = 0;
                _gmtvalue = Convert.ToDecimal(dt.Rows[i][1].ToString());
                _bookitemid = Convert.ToInt32(dt.Rows[i][0].ToString());
                bal.updategarmentvaluedetails("updategarmentvaluedetails", _gmtvalue, _bookitemid);
            }
        }
        private void balancestockmanage(Int32 _lpono, string _etfno, string _color)
        {
            BAL_Add_Febric balfb = new BAL_Add_Febric();
            DataTable dt2 = new DataTable();
            DataTable dt1 = new DataTable();
            dt2 = balfb.updatephysicalqtyupload111("updatephysicalqtyupload111");

            //dt2 = balfb.updatephysicalqtyupload11("updatephysicalqtyupload11", _etfno, _color, Convert.ToInt32(_lpono));

            if (dt2.Rows.Count > 0)
            {
                //get reserve qty per lpono,etfno,color
                for (int j = 0; j < dt2.Rows.Count; j++)
                {

                    dt1 = balfb.finalqtyupdatestock("finalqtyupdatestock", Convert.ToString(dt2.Rows[j]["etfno"].ToString()), Convert.ToString(dt2.Rows[j]["color"].ToString()), Convert.ToInt32(Convert.ToInt32(dt2.Rows[j]["lpono"].ToString())));
                    if (dt1.Rows[0][0].ToString() != "")
                    {
                        balfb.updatephysicalqtyupload1("updatephysicalqtyupload1", Convert.ToInt32(dt2.Rows[j][0].ToString()), Convert.ToDecimal(dt1.Rows[0][0].ToString()));
                    }
                }
            }

        }
        private void button18_Click(object sender, EventArgs e)
        {
            BAL_Add_Febric balfb = new BAL_Add_Febric();
            DataTable dt2 = new DataTable();
            DataTable dt1 = new DataTable();

            dt2 = balfb.updatephysicalqtyupload111("updatephysicalqtyupload111");

            //dt2 = balfb.updatephysicalqtyupload11("updatephysicalqtyupload11", _etfno, _color, Convert.ToInt32(_lpono));

            if (dt2.Rows.Count > 0)
            {
                //get reserve qty per lpono,etfno,color
                for (int j = 0; j < dt2.Rows.Count; j++)
                {

                    dt1 = balfb.finalqtyupdatestock("finalqtyupdatestock", Convert.ToString(dt2.Rows[j]["etfno"].ToString()), Convert.ToString(dt2.Rows[j]["color"].ToString()), Convert.ToInt32(Convert.ToInt32(dt2.Rows[j]["lpono"].ToString())));
                    if (dt1.Rows[0][0].ToString() != "")
                    {
                        balfb.updatephysicalqtyupload1("updatephysicalqtyupload1", Convert.ToInt32(dt2.Rows[j][0].ToString()), Convert.ToDecimal(dt1.Rows[0][0].ToString()));
                    }
                }
            }


        }

        private void button19_Click(object sender, EventArgs e)
        {

            //bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            //DataTable dt = new DataTable();

            //dt = balacc.gethitwiseorderqty("gethitwiseorderqty");



            //if (dt.Rows.Count > 0)
            //{
            //    for (int j = 0; j < dt.Rows.Count; j++)
            //    {
            //        Int32 _partycuttingid = 0;

            //        RS_N2W1 rs = new RS_N2W1();
            //        _partycuttingid = Convert.ToInt32(dt.Rows[j]["TMINVOICE"].ToString());

            //        decimal _ttlamt = decimal.Zero;

            //        _ttlamt = Convert.ToDecimal(dt.Rows[j]["TOTALAMT"].ToString());
            //        string _amtinword = string.Empty;
            //        _amtinword = rs.changeCurrencyToWords(Convert.ToDouble(_ttlamt)).ToUpper();


            //        balacc.UpdateOrderqtybyhitid("UpdateOrderqtybyhitid", _partycuttingid, _amtinword.ToUpper());

            //    }
            //}

            //MessageBox.Show("UPDATED");

            //erpdbDataContext context = new erpdbDataContext();

            //SqlConnection conn;
            //conn = new SqlConnection(@"Data Source=192.168.2.21\sqlexpress2;Initial Catalog=te;Persist Security Info=True;User ID=euro;Password=euro");


            //SqlConnection conn1;
            //conn1 = new SqlConnection(@"Data Source=192.168.2.21\sqlexpress;Initial Catalog=te;Persist Security Info=True;User ID=euro;Password=euro");

            //if (conn.State == ConnectionState.Open)
            //{
            //    conn.Close();
            //}
            //conn.Open();

            //if (conn1.State == ConnectionState.Open)
            //{
            //    conn1.Close();
            //}
            //conn1.Open();
            //bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            ////SqlCommand cmd1 = new SqlCommand("SELECT  POSTATUS FROM POPLANDETAILS WHERE HITID=" + _HITID + " ", conn1);
            //SqlCommand cmd1 = new SqlCommand("SELECT isrollissued,isactive,codex,FACTORYNAME,ETFNO,COLOR,(RECEIVEDQTY) FROM packinglistuploadeddetails WHERE ETFNO = '106515' AND COLOR = 'black'", conn);
            //dt = new DataTable();
            //SqlDataAdapter da = new SqlDataAdapter(cmd1);
            //da.Fill(dt);
            //if (dt.Rows.Count > 0)
            //{
            //    for (int j = 0; j < dt.Rows.Count; j++)
            //    {
            //        balacc.Rollback("Rollback", Convert.ToBoolean(dt.Rows[j]["isrollissued"].ToString()), Convert.ToBoolean(dt.Rows[j]["isactive"].ToString())
            //            , Convert.ToString(dt.Rows[j]["factoryname"].ToString()), Convert.ToDecimal(dt.Rows[j]["receivedqty"].ToString()), Convert.ToString(dt.Rows[j]["codex"].ToString()));

            //    }
            //}




            //foreach (DataGridViewRow dr in dataGridView1.Rows)
            //{
            //    string _etfno1 = Convert.ToString(dr.Cells[0].Value.ToString().Trim());
            //    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            //    DataTable dt = new DataTable();
            //    App_Code.erpdbDataContext context = new erpdbDataContext();

            //    var get = (from x in context.jobcuttinglists
            //               where x.jobid == Convert.ToInt32(dr.Cells[0].Value.ToString().Trim())
            //               select x).ToList();
            //    if(get.Count()> 0)
            //    {
            //        foreach(jobcuttinglist s in get)
            //        {
            //            s.status = "INHOUSE";
            //            context.SubmitChanges();
            //        }
            //    }

            //    //textBox1.Text = _etfno1.ToString();
            //    //dt = balacc.getlpobasebalancefabricbyetfno1("getlpobasebalancefabricbyetfno1", Convert.ToString(textBox1.Text.Trim()));

            //    //if (dt.Rows.Count > 0)
            //    //{
            //    //    for (int j = 0; j < dt.Rows.Count; j++)
            //    //    {
            //    //        string _etfno = string.Empty;
            //    //        string _color = string.Empty;

            //    //        _etfno = dt.Rows[j]["etfno"].ToString();
            //    //        _color = dt.Rows[j]["color"].ToString();
            //    //        string _fcyname = string.Empty;
            //    //        _fcyname = dt.Rows[j]["factoryname"].ToString();
            //    //        decimal _qty = decimal.Zero;
            //    //        Int32 _lpono = 0;
            //    //        _qty = Convert.ToDecimal(dt.Rows[j]["FREE STOCK"].ToString());

            //    //        _lpono = Convert.ToInt32(dt.Rows[j]["lpono"].ToString());

            //    //        balacc.AfterinitializeitemUpdateLPobaseqty("getinitializeitem", _etfno, _color, _qty, _lpono, _fcyname);
            //    //        balacc.AfterinitializeitemUpdateLPobaseqty("AfterinitializeitemUpdateLPobaseqty", _etfno, _color, _qty, _lpono, _fcyname);


            //    //    }
            //    //}

            //}

            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();

            dt = balacc.Gettotalpackqtybypoid("Gettotalpackqtybypoid", Convert.ToInt32(textBox1.Text.Trim()));

            if (dt.Rows.Count > 0)
            {
                for (int j = 0; j < dt.Rows.Count; j++)
                {
                    Int32 _partycuttingid = 0;

                    _partycuttingid = Convert.ToInt32(dt.Rows[j]["partycuttingid"].ToString());

                    Int32 _qty = 0;

                    _qty = Convert.ToInt32(dt.Rows[j]["qty"].ToString());


                    balacc.UpdatePackqtybypartycuttingid("UpdatePackqtybypartycuttingid", _partycuttingid, _qty);

                }
            }


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(textBox1.Text.Trim());
        }

        private void btnbrowser_applicant_Click(object sender, EventArgs e)
        {
            List<string> pdfFiles = new List<string>();
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.CheckFileExists = true;
            openFileDialog.AddExtension = true;
            openFileDialog.Multiselect = true;
            //openFileDialog.Filter = "PDF files (*.pdf)|*.pdf";
            openFileDialog.Filter = "Images (*.BMP;*.JPG;*.JPEG;)|*.BMP;*.JPG;*.JPEG;*.PNG;|PDF files (*.pdf)|*.pdf | All files (*.*)|*.*";

            if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                foreach (string fileName in openFileDialog.FileNames)
                {
                    pdfFiles.Add(fileName);
                    txtpath_applicant.Text = fileName.ToUpper();
                }
            }
        }

        //private void button2_Click(object sender, EventArgs e)
        //{
        //    App_Code.erpdbDataContext context = new erpdbDataContext();

        //    foreach (DataGridViewRow dr in dataGridView1.Rows)
        //    {
        //        //string _status = (dr.Cells[1].Value.ToString());
        //        //Int32 _LPONO = Convert.ToInt32(dr.Cells[0].Value.ToString());
        //        var getall = (from x in context.poplandetails
        //                      where x.hitid == Convert.ToInt32(dr.Cells[3].Value.ToString().Trim())
        //                      select x).ToList();
        //        if (getall.Count() > 0)
        //        {
        //            var getfcyname = (from x in context.generatepos
        //                              where x.hitid == Convert.ToInt32(dr.Cells[3].Value.ToString().Trim())
        //                              select x).ToList();

        //            //App_Code.oldpoplandetail old = new oldpoplandetail()
        //            //{
        //            //    datetime = DateTime.Now,
        //            //    factoryname = getfcyname[0].factoryname.ToUpper(),
        //            //    gmtdate = getall[0].garmentdeliverdate.Trim(),
        //            //    hitid = getall[0].hitid,
        //            //    poqty = Convert.ToInt32(getall[0].qty),
        //            //    username = Common.Username1,

        //            //};
        //            //context.oldpoplandetails.InsertOnSubmit(old);
        //            //context.SubmitChanges();

        //            foreach (poplandetail po in getall)
        //            {

        //                //po.qty = Convert.ToInt32(dr.Cells[1].Value);
        //                po.garmentdeliverdate = Convert.ToString(Convert.ToDateTime(dr.Cells[2].Value).ToString("dd/MMM/yyyy"));
        //                po.plandate = Convert.ToString(Convert.ToDateTime(dr.Cells[2].Value).AddDays(-15).ToString("dd/MMM/yyyy"));
        //                po.intodate = Convert.ToString(Convert.ToDateTime(dr.Cells[2].Value).AddMonths(1).ToString("dd/MMM/yyyy"));
        //                context.SubmitChanges();
        //            }

        //            foreach (generatepo gpo in getfcyname)
        //            {
        //                //gpo.factoryname = Convert.ToString(dr.Cells[0].Value.ToString());
        //                gpo.garmentdeleverdate = Convert.ToString(Convert.ToDateTime(dr.Cells[2].Value).ToString("dd/MMM/yyyy"));
        //                gpo.plandate = Convert.ToString(Convert.ToDateTime(dr.Cells[2].Value).AddDays(-15).ToString("dd/MMM/yyyy"));
        //                gpo.intodate = Convert.ToString(Convert.ToDateTime(dr.Cells[2].Value).AddMonths(1).ToString("dd/MMM/yyyy"));

        //                context.SubmitChanges();
        //            }

        //        }
        //    }


        //    //var getall = (from x in context.poplandetails
        //    //              where x.postatus != "SHIPPED"
        //    //              select x).ToList();
        //    //if (getall.Count() > 0)
        //    //{
        //    //    for (int i = 0; i < getall.Count(); i++)
        //    //    {
        //    //        var getfcyname = (from x in context.generatepos
        //    //                          where x.hitid == Convert.ToInt32(getall[i].hitid.ToString())
        //    //                          select x).ToList();



        //    //        foreach (generatepo gpo in getfcyname)
        //    //        {
        //    //            gpo.garmentdeleverdate = Convert.ToString(Convert.ToDateTime(getall[i].garmentdeliverdate).ToString("dd/MMM/yyyy"));
        //    //            gpo.plandate = Convert.ToString(Convert.ToDateTime(getall[i].garmentdeliverdate).AddDays(-15).ToString("dd/MMM/yyyy"));
        //    //            gpo.intodate = Convert.ToString(Convert.ToDateTime(getall[i].garmentdeliverdate).AddMonths(1).ToString("dd/MMM/yyyy"));

        //    //            context.SubmitChanges();
        //    //        }
        //    //    }


        //    //}
        //    MessageBox.Show("UPDATED");

        //}

        //private void button3_Click(object sender, EventArgs e)
        //{
        //    App_Code.erpdbDataContext CONTEXT = new erpdbDataContext();
        //    var ALL = (from x in CONTEXT.partywisecuttingdetails
        //               select x).ToList();
        //    if (ALL.Count() > 0)
        //    {
        //        foreach (App_Code.partywisecuttingdetail pr in ALL)
        //        {
        //            pr.inseamid = Common.GetInseamID(pr.inseam.Trim());
        //            pr.wid = Common.GetwaistID(pr.waist.Trim());
        //            CONTEXT.SubmitChanges();
        //        }
        //    }
        //}

        //private void button4_Click(object sender, EventArgs e)
        //{
        //    App_Code.erpdbDataContext CONTEXT = new erpdbDataContext();
        //    var ALL = (from x in CONTEXT.markerhitwiseplanninglists
        //               select x).ToList();
        //    if (ALL.Count() > 0)
        //    {
        //        for (Int32 j = 0; j < ALL.Count(); j++)
        //        {
        //            var ALL1 = (from x in CONTEXT.cuttinglayerqtydetails
        //                        where x.sizeid == Convert.ToInt32(ALL[j].markeritemid)
        //                        select x).ToList();

        //            if (ALL1.Count() > 0)
        //            {
        //                foreach (App_Code.cuttinglayerqtydetail pr in ALL1)
        //                {
        //                    pr.inseamid = Common.GetInseamID(ALL[j].inseam.Trim());
        //                    pr.wid = Common.GetwaistID(ALL[j].waist.Trim());
        //                    CONTEXT.SubmitChanges();
        //                }

        //            }
        //        }
        //    }
        //}

        //private void button5_Click_1(object sender, EventArgs e)
        //{
        //    BAL_booking bal = new BAL_booking();
        //    DataTable dt = new DataTable();
        //    dt = bal.GetCategorylistbypocontrolchartlist("getallmarkerlist");
        //    if (dt.Rows.Count > 0)
        //    {
        //        for (int i = 0; i < dt.Rows.Count; i++)
        //        {
        //            DataTable dtss = new DataTable();

        //            dtss = bal.Balanceqtybypocontrolchart("getallmarkerlistoNLYHITID", Convert.ToInt32(dt.Rows[i]["MARKERID"].ToString()));
        //            if (dtss.Rows.Count > 0)
        //            {

        //                for (int i1 = 0; i1 < dtss.Rows.Count; i1++)
        //                {
        //                    DataTable dts = new DataTable();
        //                    dts = bal.updatebuyerorderqtybyplanningcutting("getorderqtybuyerorderqtybyplanningcutting", dt.Rows[i]["pono"].ToString(), dt.Rows[i]["color"].ToString(), dt.Rows[i]["size"].ToString(), Convert.ToInt32(dt.Rows[i]["markerid"].ToString()), Convert.ToInt32(dtss.Rows[i1]["hitid"].ToString()));
        //                    if (dts.Rows.Count > 0)
        //                    {
        //                        bal.createbundleno("updatebuyerorderqtybyplanningcutting", Convert.ToInt32(dt.Rows[i]["markeritemid"].ToString()), Convert.ToInt32(dts.Rows[0]["orderqty"].ToString()));
        //                    }
        //                }
        //            }
        //        }
        //    }
        //}

        //private void button6_Click(object sender, EventArgs e)
        //{
        //    App_Code.erpdbDataContext context = new erpdbDataContext();
        //    var getall = (from x in context.poplandetails
        //                  where x.postatus == textBox1.Text.Trim()
        //                  select x).ToList();
        //    if (getall.Count() > 0)
        //    {
        //        for (int i = 0; i < getall.Count(); i++)
        //        {
        //            var getid = (from x in context.generatepos
        //                         where x.hitid == getall[i].hitid
        //                         select x).ToList();

        //            foreach (App_Code.generatepo gm in getid)
        //            {
        //                gm.isplanned = "NO";
        //                context.SubmitChanges();
        //            }

        //        }
        //    }
        //}

        //private void button7_Click(object sender, EventArgs e)
        //{
        //    BO_Add_Fabric objfb = new BO_Add_Fabric();
        //    BAL_Add_Febric balfb = new BAL_Add_Febric();
        //    DataTable dt = new DataTable();
        //    DataTable dt2 = new DataTable();
        //    DataTable dt1 = new DataTable();

        //    dt = balfb.physicalqtyupload("physicalqtyupload");
        //    if (dt.Rows.Count > 0)
        //    {
        //        for (int k = 0; k < dt.Rows.Count; k++)
        //        {

        //            balfb.updatephysicalqtyupload("updatephysicalqtyupload", dt.Rows[k]["invoicereferenceno"].ToString(), dt.Rows[k]["etfno"].ToString(), dt.Rows[k]["color"].ToString(), Convert.ToInt32(dt.Rows[k]["lpono"].ToString()), Convert.ToDecimal(dt.Rows[k]["qty"].ToString()));
        //            dt2 = balfb.updatephysicalqtyupload11("updatephysicalqtyupload11", dt.Rows[k]["etfno"].ToString(), dt.Rows[k]["color"].ToString(), Convert.ToInt32(dt.Rows[k]["lpono"].ToString()));
        //            if (dt2.Rows.Count > 0)
        //            {
        //                //get reserve qty per lpono,etfno,color
        //                dt1 = balfb.finalqtyupdatestock("finalqtyupdatestock", dt.Rows[k]["etfno"].ToString(), dt.Rows[k]["color"].ToString(), Convert.ToInt32(dt.Rows[k]["lpono"].ToString()));
        //                if (dt1.Rows[0][0].ToString() != "")
        //                {
        //                    balfb.updatephysicalqtyupload1("updatephysicalqtyupload1", Convert.ToInt32(dt2.Rows[0][0].ToString()), Convert.ToDecimal(dt1.Rows[0][0].ToString()));
        //                }
        //            }

        //        }
        //    }
        //}

        //private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        //{

        //}

        //private void button9_Click(object sender, EventArgs e)
        //{
        //    //Instantiate new workbook
        //    Workbook workbook = new Workbook();

        //    //Insert a value into the A1 cell in the first worksheet
        //    workbook.Worksheets[0].Cells[0, 0].PutValue("Testing PDF/A");

        //    //Define PdfSaveOptions
        //    PdfSaveOptions pdfSaveOptions = new PdfSaveOptions();

        //    //Set the compliance type
        //    pdfSaveOptions.Compliance = PdfCompliance.PdfA1b;

        //    //Save the file
        //    workbook.Save(myDir + "C:\\Users\\sohel\\Desktop\\PO- 4851.pdf", pdfSaveOptions);
        //}
    }
}
