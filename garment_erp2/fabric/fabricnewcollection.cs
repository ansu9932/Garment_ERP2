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
using System.Net;

namespace garment_erp2.fabric
{
    public partial class fabricnewcollection : Form
    {
        public fabricnewcollection()
        {
            InitializeComponent();
        }

        private void fabricnewcollection_Load(object sender, EventArgs e)
        {
            uniqubrandname(); bind_season();
            uniqubrandname1();
            txtbarcode.Focus();
            //BIND_NEWCOLLECTIONLIST();
        }
        private void bind_season()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            DataTable dt = new DataTable();
            dt = null;
            dt = balacc.checklist_pomislist1111("getseasonlist");
            if (dt.Rows.Count > 0)
            {
                txtseason.DataSource = dt;
                txtseason.DisplayMember = "season";
                txtseason.ValueMember = "season";

            }
        }

        public void grid_color_list()
        {
            gvnewcollectionlist.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gvnewcollectionlist.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gvnewcollectionlist.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gvnewcollectionlist.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            gvnewcollectionlist.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            gvnewcollectionlist.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            gvnewcollectionlist.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            this.gvnewcollectionlist.GridColor = Color.Black;
            this.gvnewcollectionlist.BorderStyle = BorderStyle.FixedSingle;
            this.gvnewcollectionlist.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvnewcollectionlist.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvnewcollectionlist.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

        }

        public void grid_colordataGridView1()
        {
            dataGridView1.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            dataGridView1.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            dataGridView1.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            dataGridView1.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            this.dataGridView1.GridColor = Color.Black;
            this.dataGridView1.BorderStyle = BorderStyle.FixedSingle;
            this.dataGridView1.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.dataGridView1.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.dataGridView1.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

        }

        public void uniqubrandname1()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.IU_bomlist1("newcollectionmerch1");
            if (dt.Rows.Count > 0)
            {

                ddlbrand.DataSource = dt;
                ddlbrand.DisplayMember = "brandname";
                ddlbrand.ValueMember = "brandname";

            }
        }
        public void uniqubrandname()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.IU_bomlist1("newcollectionmerch");
            if (dt.Rows.Count > 0)
            {
                ddlbrandname.DataSource = dt;
                ddlbrandname.DisplayMember = "brandname";
                ddlbrandname.ValueMember = "brandname";

                ddlbrand.DataSource = dt;
                ddlbrand.DisplayMember = "brandname";
                ddlbrand.ValueMember = "brandname";

            }
        }



        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = GVNCITEMADD.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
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
        private void PasteClipboardValue()
        {
            //Show Error if no cell is selected
            if (GVNCITEMADD.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(GVNCITEMADD);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= GVNCITEMADD.Columns.Count - 1 && iRowIndex <= GVNCITEMADD.Rows.Count - 1)
                    {
                        DataGridViewCell cell = GVNCITEMADD[iColIndex, iRowIndex];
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


        private void GVNCITEMADD_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == System.Windows.Forms.Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case System.Windows.Forms.Keys.D:
                            deletedrowsselected();
                            break;

                        case System.Windows.Forms.Keys.A:
                            GVNCITEMADD.Rows.Add();
                            break;

                        case System.Windows.Forms.Keys.C:
                            CopyToClipboard();
                            break;

                        case System.Windows.Forms.Keys.V:
                            PasteClipboardValue();
                            break;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }
        private void deletedrowsselected()
        {
            if (this.GVNCITEMADD.SelectedRows.Count > 0)
            {
                GVNCITEMADD.Rows.RemoveAt(this.GVNCITEMADD.SelectedRows[0].Index);
            }
        }

        private void btnAddItem1_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            App_Code.fabricnewcollection n = new garment_erp2.App_Code.fabricnewcollection()
            {
                brandname = ddlbrandname.Text.Trim().ToUpper(),
                datetime = DateTime.Now,
                regid = Common.UserID,
                ncstatus = "OPEN",
                isactive = true,
                season = txtseason.Text.Trim().ToUpper() + txtseasonyear.Text.Trim().ToUpper(),
                processstatus = "sendtocust",

            };
            context.fabricnewcollections.InsertOnSubmit(n);
            context.SubmitChanges();

            if (n.ncid > 0)
            {
                foreach (DataGridViewRow dr in GVNCITEMADD.Rows)
                {
                    string _etfno = dr.Cells[0].Value.ToString().ToUpper();
                    string _color = dr.Cells[1].Value.ToString().ToUpper();
                    string _opref = dr.Cells[2].Value.ToString().ToUpper();

                    App_Code.fabricnewcollectionitemdetail item = new garment_erp2.App_Code.fabricnewcollectionitemdetail()
                    {
                        color = _color,
                        datetime = DateTime.Now,
                        etfno = _etfno,
                        optionref = _opref,
                        ncid = n.ncid,
                        awbno = null,
                        charges = decimal.Zero,
                        merchandisername = null,
                        customerremark = null,
                        //brandname = ddlbrandname.Text.Trim().ToUpper(),
                        remark = TXTREMARK.Text.Trim().ToUpper()

                    };
                    context.fabricnewcollectionitemdetails.InsertOnSubmit(item);
                    context.SubmitChanges();
                }
            }
            //sendingmail(n.ncid);
            //GETDETAILSBYNCIDZERO_TRUNCATE
            BAL_booking BAL = new BAL_booking();
            BAL.pocontrolchart("GETDETAILSBYNCIDZERO_TRUNCATE");
            MessageBox.Show("NEW COLLECTION " + n.ncid + "NUMBER GENERATED");

            GVNCITEMADD.Rows.Clear();
            TXTREMARK.Text = "";
            BIND_NEWCOLLECTIONLIST();
            grid_color_list();

        }

        private void sendingmail_closed(int p, string _success)
        {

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
                msg.Subject = "NEW COLLECTION " + p + " CLOSED and Result : " + _success + "";
                //msg.Body = "demo";
                msg.IsBodyHtml = true;
                //msg.Body = sb.ToString();


                client.Send(msg);
                MessageBox.Show("Successfully Sent Message.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }
        private void sendingmail(int p)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();

            dt = bal.IU_bomlist("getallitemnewcolectionbyid", p);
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


                client.Send(msg);
                MessageBox.Show("Successfully Sent Message.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        private void BIND_NEWCOLLECTIONLIST()
        {
            //gvnewcollectionlist
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.IU_bomlist1("getallitemnewcolection");
            gvnewcollectionlist.DataSource = null;
            if (dt.Rows.Count > 0)
            {
                gvnewcollectionlist.DataSource = dt;
            }
            grid_color_list();
        }

        private void txtsearchnewcollection_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                dt = bal.IU_bomlist("getallitemnewcolection1", Convert.ToInt32(txtsearchnewcollection.Text));
                gvnewcollectionlist.DataSource = null;
                if (dt.Rows.Count > 0)
                {
                    gvnewcollectionlist.DataSource = dt;
                    Common.gridcolor2(gvnewcollectionlist);
                }
            }
            grid_color_list();
        }

        private void gvnewcollectionlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void GVNCITEMADD_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void gvnewcollectionlistviaawbno_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void CHKAWBNO_CheckedChanged(object sender, EventArgs e)
        {
            if (CHKAWBNO.Checked == true)
            {
                groupBox1.Text = "via awbno";
                groupBox1.Enabled = true;
            }
            else
            {
                groupBox1.Text = "groupBox1";
                groupBox1.Enabled = false;
            }
        }

        private void btnaccept_Click(object sender, EventArgs e)
        {
            //send cutting to buyer international

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            App_Code.impandexportcouriermerchdept i = new garment_erp2.App_Code.impandexportcouriermerchdept()
            {
                awbno = txtawbno.Text.Trim().ToUpper(),
                //brandname = txtbuyername.Text.Trim().ToUpper(),
                //buyername = txtbuyername.Text.Trim().ToUpper(),
                couriercharge = ddlcourierstatus.Text.Trim().ToUpper(),
                couriercompany = txtcouriercompany.Text.Trim().ToUpper(),
                date = DateTime.Now,
                merchantname = Common.Username1,
                regid = Common.UserID,
                doctype = ddldoctype.Text,
                noofpkg = txtnoofpack.Text,
                weigth = txtweight.Text,
                couriertype = txtcouriercompany.Text.Trim().ToUpper(),
            };
            context.impandexportcouriermerchdepts.InsertOnSubmit(i);
            context.SubmitChanges();
            if (i.merchcourierid > 0)
            {
                App_Code.invoicedetail iv = new garment_erp2.App_Code.invoicedetail()
                {
                    awbno = txtawbno.Text.Trim().ToUpper(),
                    charges = decimal.Zero,
                    courierservices = txtcouriercompany.Text.Trim().ToUpper(),
                    couriertype = txtcouriercompany.Text.Trim().ToUpper(),
                    doctype = ddldoctype.Text,
                    noofpaking = txtnoofpack.Text,
                    receiver = Common.Username1,
                    //sender = txtbuyername.Text.Trim().ToUpper(),
                    status = "PENDING",
                    weigth = txtweight.Text,
                    shipmentdate = Convert.ToDateTime(DateTime.Now).ToString("dd/MMM/yyyy"),
                    paymentduedate = null,
                    paymentstatus = "UNPAID",
                    invoiceno = null,

                };
                context.invoicedetails.InsertOnSubmit(iv);
                context.SubmitChanges();
            }

            if (gvnewcollectionlistviaawbno.SelectedRows.Count > 0)
            {
                for (int k = 0; k < gvnewcollectionlistviaawbno.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvnewcollectionlistviaawbno.SelectedRows[k].Index;

                    //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                    int rowID = int.Parse(gvnewcollectionlistviaawbno.Rows[selectedIndex].Cells["ncitemid"].Value.ToString());


                    var updateawbo = (from x in context.fabricnewcollectionitemdetails
                                      where x.ncid == Convert.ToInt32(txtsearchnewcollectionsendingtocustomerviaawbno.Text)
                                      select x).ToList();
                    if (updateawbo.Count() > 0)
                    {
                        foreach (App_Code.fabricnewcollectionitemdetail item in updateawbo)
                        {
                            item.awbno = txtawbno.Text;
                            item.buyeremref = txtbuyeremref.Text.Trim();
                            item.cuttingstatus = "SEND TO CUSTOMER VIA AWBNO";
                            item.sendingdatetime = DateTime.Now;
                            context.SubmitChanges();

                        }

                    }
                }
                MessageBox.Show("DATA UPDATE SUCCESSFULLY, AWBNO UPDATED");
            }
        }

        private void txtsearchnewcollectionsendingtocustomerviaawbno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                DataTable dt1 = new DataTable();
                dt = null;
                dt = bal.IU_bomlist("getallitemnewcolection1", Convert.ToInt32(txtsearchnewcollectionsendingtocustomerviaawbno.Text));
                dt1 = bal.IU_bomlist("getallitemnewcolection11", Convert.ToInt32(txtsearchnewcollectionsendingtocustomerviaawbno.Text));
                gvnewcollectionlistviaawbno.DataSource = null;
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt1;
                    gvnewcollectionlistviaawbno.DataSource = dt;
                    Common.gridcolor2(gvnewcollectionlistviaawbno);
                    Common.gridcolor2(dataGridView1);
                    
                }
            }
            //grid_colordataGridView1();
        }

        private void ddlbrand_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnupdatecustomer_Click(object sender, EventArgs e)
        {

            ////update purchase order
            //BAL_booking bal = new BAL_booking();
            //App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            ////UPDATE 
            //foreach (DataGridViewRow rw in gvnewcollectionlist.Rows)
            //{
            //    this.Text = "PLEASE WAIT... WHILE UPDATING.";
            //    this.Enabled = false;
            //    gvnewcollectionlist.Enabled = false;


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
            //this.Enabled = true;
            //gvnewcollectionlist.Enabled = true;


            //DataTable dt2 = new DataTable();
            //dt2 = null;
            //dt2 = bal.IU_bomlist("getallitemnewcolection1", Convert.ToInt32(txtsearchnewcollection.Text));
            //gvnewcollectionlist.DataSource = null;
            //if (dt2.Rows.Count > 0)
            //{
            //    gvnewcollectionlist.DataSource = dt2;
            //}

        }

        private void btnsendtocustomer_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //SEND TO CUSTOMER UPDATE DATETIME AND BUYER EM REF

            //send cutting to buyer international
            if (CHKAWBNO.Checked == true)
            {
                App_Code.impandexportcouriermerchdept i = new garment_erp2.App_Code.impandexportcouriermerchdept()
                {
                    awbno = txtawbno.Text.Trim().ToUpper(),
                    //brandname = txtbuyername.Text.Trim().ToUpper(),
                    //buyername = txtbuyername.Text.Trim().ToUpper(),
                    couriercharge = ddlcourierstatus.Text.Trim().ToUpper(),
                    couriercompany = txtcouriercompany.Text.Trim().ToUpper(),
                    date = DateTime.Now,
                    merchantname = Common.Username1,
                    regid = Common.UserID,
                    doctype = ddldoctype.Text,
                    noofpkg = txtnoofpack.Text,
                    weigth = txtweight.Text,
                    couriertype = txtcouriercompany.Text.Trim().ToUpper(),
                };
                context.impandexportcouriermerchdepts.InsertOnSubmit(i);
                context.SubmitChanges();
                if (i.merchcourierid > 0)
                {
                    App_Code.invoicedetail iv = new garment_erp2.App_Code.invoicedetail()
                    {
                        awbno = txtawbno.Text.Trim().ToUpper(),
                        charges = decimal.Zero,
                        courierservices = txtcouriercompany.Text.Trim().ToUpper(),
                        couriertype = txtcouriercompany.Text.Trim().ToUpper(),
                        doctype = ddldoctype.Text,
                        noofpaking = txtnoofpack.Text,
                        receiver = Common.Username1,
                        //sender = txtbuyername.Text.Trim().ToUpper(),
                        status = "PENDING",
                        weigth = txtweight.Text,
                        shipmentdate = Convert.ToDateTime(DateTime.Now).ToString("dd/MMM/yyyy"),
                        paymentduedate = null,
                        paymentstatus = "UNPAID",
                        invoiceno = null,

                    };
                    context.invoicedetails.InsertOnSubmit(iv);
                    context.SubmitChanges();
                }


                if (gvnewcollectionlistviaawbno.SelectedRows.Count > 0)
                {
                    for (int k = 0; k < gvnewcollectionlistviaawbno.SelectedRows.Count; k++)
                    {
                        int selectedIndex = gvnewcollectionlistviaawbno.SelectedRows[k].Index;

                        //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                        int rowID = int.Parse(gvnewcollectionlistviaawbno.Rows[selectedIndex].Cells["ncitemid"].Value.ToString());


                        var updateawbo = (from x in context.fabricnewcollectionitemdetails
                                          where x.ncid == Convert.ToInt32(txtsearchnewcollectionsendingtocustomerviaawbno.Text)
                                          select x).ToList();
                        if (updateawbo.Count() > 0)
                        {
                            foreach (App_Code.fabricnewcollectionitemdetail item in updateawbo)
                            {
                                item.buyeremref = txtbuyeremref.Text.Trim();
                                item.cuttingstatus = "SEND TO CUSTOMER";
                                item.sendingdatetime = DateTime.Now;
                                item.awbno = txtawbno.Text.Trim();
                                context.SubmitChanges();
                            }

                        }
                    }
                    MessageBox.Show("DATA UPDATE SUCCESSFULLY");
                    BAL_booking bal1 = new BAL_booking();
                    DataTable dt1 = new DataTable();
                    dt1 = null;
                    dt1 = bal1.IU_bomlist("getallitemnewcolection1", Convert.ToInt32(txtsearchnewcollectionsendingtocustomerviaawbno.Text));
                    gvnewcollectionlistviaawbno.DataSource = null;
                    if (dt1.Rows.Count > 0)
                    {
                        gvnewcollectionlistviaawbno.DataSource = dt1;
                    }
                }
            }
            else if (CHKAWBNO.Checked == false)
            {
                if (gvnewcollectionlistviaawbno.SelectedRows.Count > 0)
                {
                    for (int k = 0; k < gvnewcollectionlistviaawbno.SelectedRows.Count; k++)
                    {
                        int selectedIndex = gvnewcollectionlistviaawbno.SelectedRows[k].Index;

                        //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                        int rowID = int.Parse(gvnewcollectionlistviaawbno.Rows[selectedIndex].Cells["ncitemid"].Value.ToString());


                        var updateawbo = (from x in context.fabricnewcollectionitemdetails
                                          where x.ncid == Convert.ToInt32(txtsearchnewcollectionsendingtocustomerviaawbno.Text)
                                          select x).ToList();
                        if (updateawbo.Count() > 0)
                        {
                            foreach (App_Code.fabricnewcollectionitemdetail item in updateawbo)
                            {
                                item.buyeremref = txtbuyeremref.Text.Trim();
                                item.cuttingstatus = "SEND TO CUSTOMER";
                                item.sendingdatetime = DateTime.Now;
                                item.awbno = txtawbno.Text.Trim();
                                context.SubmitChanges();
                            }

                        }
                    }
                    MessageBox.Show("DATA UPDATE SUCCESSFULLY");
                    BAL_booking bal1 = new BAL_booking();
                    DataTable dt1 = new DataTable();
                    dt1 = null;
                    dt1 = bal1.IU_bomlist("getallitemnewcolection1", Convert.ToInt32(txtsearchnewcollectionsendingtocustomerviaawbno.Text));
                    gvnewcollectionlistviaawbno.DataSource = null;
                    if (dt1.Rows.Count > 0)
                    {
                        gvnewcollectionlistviaawbno.DataSource = dt1;
                    }
                }
            }
        }
        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(dataGridView1.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < dataGridView1.Rows.Count; i++)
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

        private void button1_Click(object sender, EventArgs e)
        {
            ////getdateonoutlookexpress();
            ////getexcell();
            //SaveFileDialog sfd = new SaveFileDialog();

            //sfd.Filter = "Excel Documents (*.xls)|*.xls";

            //sfd.FileName = "export.xls"; // Default File Name

            //if (sfd.ShowDialog() == DialogResult.OK)
            //{

            //    ToCsV(dataGridView1, sfd.FileName);
            //}
            //MessageBox.Show("Data Exported");

            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "masterchart.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                BAL_booking bal = new BAL_booking();
                DataTable dt1 = new DataTable();
                dt1 = bal.IU_bomlist("getallitemnewcolection11", Convert.ToInt32(txtsearchnewcollectionsendingtocustomerviaawbno.Text));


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

        private void button2_Click(object sender, EventArgs e)
        {
            string _success = "";
            if (radioButton4.Checked == true)
            {
                _success = "PASS";
            }
            else if (radioButton3.Checked == true)
            {
                _success = "FAIL";
            }

            //update purchase order
            BAL_booking bal = new BAL_booking();
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //UPDATE 
            foreach (DataGridViewRow rw in gvresponse.Rows)
            {
                this.Text = "PLEASE WAIT... WHILE UPDATING.";
                this.Enabled = false;
                gvresponse.Enabled = false;


                Int32 _bomitemid = Convert.ToInt32(rw.Cells["ncitemid"].Value.ToString());
                var updatefabricitem = (from x in context.fabricnewcollectionitemdetails
                                        where x.ncitemid == _bomitemid
                                        select x).ToList();
                if (updatefabricitem.Count() > 0)
                {
                    foreach (App_Code.fabricnewcollectionitemdetail c1 in updatefabricitem)
                    {

                        c1.customerremark = rw.Cells["customerremark"].Value.ToString();
                        c1.customerdate = DateTime.Now;
                        c1.success = _success;
                        context.SubmitChanges();

                    }

                }
            }
            MessageBox.Show("DATA UPDATE SUCCESSFULLY");
            this.Enabled = true;
            gvresponse.Enabled = true;


            DataTable dt2 = new DataTable();
            dt2 = null;
            dt2 = bal.IU_bomlist("getallitemnewcolection1", Convert.ToInt32(txtfinalncid.Text));
            gvresponse.DataSource = null;
            if (dt2.Rows.Count > 0)
            {
                gvresponse.DataSource = dt2;
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            string _success = "";
            if (radioButton4.Checked == true)
            {
                _success = "PASS";
            }
            else if (radioButton3.Checked == true)
            {
                _success = "FAIL";
            }

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var getall = (from x in context.fabricnewcollections
                          where x.ncid == Convert.ToInt32(txtfinalncid.Text)
                          select x).ToList();
            if (getall.Count() > 0)
            {
                foreach (App_Code.fabricnewcollection f in getall)
                {
                    f.ncstatus = "CLOSED";
                    f.emailreference = txtfinalemref.Text.Trim();
                    f.updatetime = DateTime.Now.ToString();
                    f.result = _success.ToUpper();
                    context.SubmitChanges();
                }
                sendingmail_closed(Convert.ToInt32(txtfinalncid.Text), _success);
                MessageBox.Show("DATA UPDATE SUCCESSFULLY");
                txtfinalemref.Text = "";
                DataTable dt2 = new DataTable();
                dt2 = null;
                dt2 = bal.IU_bomlist("getallitemnewcolection1", Convert.ToInt32(txtfinalncid.Text));
                gvresponse.DataSource = null;
                if (dt2.Rows.Count > 0)
                {
                    gvresponse.DataSource = dt2;
                }
            }
        }

        private void txtfinalncid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                gvresponse.DataSource = null;
                dt = bal.IU_bomlist("getallitemnewcolection1", Convert.ToInt32(txtfinalncid.Text));
                gvresponse.DataSource = null;
                if (dt.Rows.Count > 0)
                {
                    gvresponse.DataSource = dt;
                }
            }

        }

        private void ddlbrand_SelectedValueChanged(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            DataTable dt2 = new DataTable();
            dt2 = null;
            dt = bal.IU_bomlist2("getallitemnewcolection1brndname", (ddlbrand.Text.Trim()));
            dt2 = bal.IU_bomlist2("summaryNEWCOLLECTIONchart", (ddlbrand.Text.Trim()));

            gvnewcollectionlist.DataSource = null;

            if (dt.Rows.Count > 0)
            {
                gvnewcollectionlist.DataSource = dt;


            }
            if (dt2.Rows.Count > 0)
            {
                LBLTOTALCLOSED.Text = dt2.Rows[0][2].ToString();
                LBLTOTALENQUIRY.Text = dt2.Rows[0][0].ToString();
                LBLTOTALFAIL.Text = dt2.Rows[0][4].ToString();
                LBLTOTALOPEN.Text = dt2.Rows[0][1].ToString();
                LBLTOTALPASS.Text = dt2.Rows[0][3].ToString();

            }
            //grid_color_list();
        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            System.Data.DataTable dtreport = new System.Data.DataTable();
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dtreport = null;
            dtreport = bal.IU_bomlist("getallitemnewcolection1", Convert.ToInt32(txtsearchnewcollection.Text));

            if (dtreport.Rows.Count > 0)
            {
                rptViewer r = new rptViewer();
                r.View_Report("NEWCOLLECTIONPRINTOPTION", "", dtreport, "p");
                r.Show();
            }
            else
            {
                MessageBox.Show(" Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
            }
        }

        public bool CheckExitsOrNotBarcodeNewCollectionList(Int32 _supplieretfid)
        {
            bool flag = false;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.CheckExitsOrNotBarcodeNewCollectionList("CheckExitsOrNotBarcodeNewCollectionList", _supplieretfid);
            if (dt.Rows.Count > 0)
            {
                flag = false;

            }
            else { flag = true; }
            return flag;
        }

        private void txtbarcode_TextChanged(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.getsupplieretflistbyid("getsupplieretflistbyid", Convert.ToString(txtbarcode.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                if (CheckExitsOrNotBarcodeNewCollectionList(Convert.ToInt32(dt.Rows[0][0].ToString())).Equals(true))
                {


                    App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();
                    App_Code.fabricnewcollectionbyscnner f = new App_Code.fabricnewcollectionbyscnner()
                    {
                        ncid = 0,
                        supplieretfid = Convert.ToInt32(dt.Rows[0][0].ToString()),
                        username = Common.Username1,
                        //brandname = ddlbrandname.Text.Trim().ToUpper(),
                    };
                    context.fabricnewcollectionbyscnners.InsertOnSubmit(f);
                    context.SubmitChanges();
                    txtbarcode.Text = ""; txtbarcode.Focus();
                    //GETDETAILSBYNCIDZERO

                    DataTable dt1 = new DataTable();
                    dt1 = bal.pocontrolchart("GETDETAILSBYNCIDZERO");
                    GVNCITEMADD.DataSource = dt1;
                }
                else
                {
                    MessageBox.Show("Selected Barcode Already Exist..!, Please Check Grid Panel ...");
                    txtbarcode.Text = ""; txtbarcode.Focus();
                }
            }
        }

        private void GVNCITEMADD_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            //Export To Excell Sheet .,
            BAL_booking bal = new BAL_booking();

            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "Export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                bal = new BAL_booking();
                DataTable dt1 = new DataTable();
                dt1 = bal.IU_bomlist("getallitemnewcolection11_ExportExcell", Convert.ToInt32(txtsearchnewcollection.Text.Trim()));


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
    }
}
