using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;


namespace garment_erp2.ACCOUNT
{
    public partial class addcourierchart : Form
    {
        DataTable dt = new DataTable();
        BO_Add_ImportExportMerch objcourier = new BO_Add_ImportExportMerch();
        BAL_ImportExportMerch balcourier = new BAL_ImportExportMerch();
        erpdbDataContext context = new erpdbDataContext();

        public addcourierchart()
        {
            InitializeComponent();
            gvinvoicesummary.ColumnCount = 8;
            gvinvoicesummary.Columns[0].HeaderText = "AWBNO";
            gvinvoicesummary.Columns[1].HeaderText = "CHARGES";
            gvinvoicesummary.Columns[2].HeaderText = "STATUS";
            gvinvoicesummary.Columns[3].HeaderText = "SENDER";
            gvinvoicesummary.Columns[4].HeaderText = "RECEIVER";
            gvinvoicesummary.Columns[5].HeaderText = "SENDER_DHL";
            gvinvoicesummary.Columns[6].HeaderText = "RECEIVER_DHL";
            gvinvoicesummary.Columns[7].HeaderText = "PICKEDUP_DATE";

        }

        private void addcourierchart_Load(object sender, EventArgs e)
        {
            //Bind_InvoiceDetailsPending();
        }

        private void Bind_InvoiceDetailsPending()
        {
            balcourier = new BAL_ImportExportMerch();
            objcourier = new BO_Add_ImportExportMerch();
            dt = new DataTable();
            dt = balcourier.Allinvoicedetailsbypending("selectallbypending", objcourier);
            dataGridView1.DataSource = dt;
            Common.gridcolor1(dataGridView1);
        }

        private void btncourierupdate_Click(object sender, EventArgs e)
        {
            if (chkupdateawbintoinvoice.Checked == true)
            {
                if (txtinvoiceno.Text != "")
                {

                    foreach (DataGridViewRow dr in gvinvoicesummary.SelectedRows)
                    {

                        string _AWBNO = (dr.Cells[0].Value.ToString());
                        dr.Cells[5].Value = ""; dr.Cells[6].Value = "";

                        App_Code.invoicedetail inv = new invoicedetail()
                        {
                            charges = Convert.ToDecimal(dr.Cells[1].Value.ToString()),
                            status = "ACCEPT",
                            sender = dr.Cells[5].Value.ToString(),
                            receiver = dr.Cells[6].Value.ToString(),
                            invoiceno = txtinvoiceno.Text.Trim(),
                            pickedupdate = dr.Cells[7].Value.ToString(),
                            awbno = _AWBNO,

                        };
                        
                        context.invoicedetails.InsertOnSubmit(inv);
                        context.SubmitChanges();

                    }
                    MessageBox.Show("selected rows's updated");
                }
                else { MessageBox.Show("Required Invoice Number"); txtinvoiceno.Focus(); }
            }

            if (txtinvoiceno.Text != "")
            {
                foreach (DataGridViewRow dr in gvinvoicesummary.Rows)
                {
                    //string _status = (dr.Cells[1].Value.ToString());
                    string _AWBNO = (dr.Cells[0].Value.ToString());
                    string _remark = string.Empty;

                    var getall = (from x in context.invoicedetails
                                  where x.awbno == _AWBNO.Trim()
                                  select x).ToList();
                    if (getall.Count() > 0)
                    {
                        dr.Cells[3].Value = ""; dr.Cells[4].Value = "";

                        var getfab = (from x in context.impandexportcourierfabricdepts
                                      join x2 in context.registrations
                                      on x.regid equals x2.regid
                                      where x.awbno == _AWBNO.Trim()
                                      select new
                                      {
                                          x2.username,
                                          x.suppliername,
                                          x.remark,
                                      }).ToList();

                        if (getfab.Count() > 0)
                        {
                            dr.Cells[3].Value = getfab[0].username.Trim(); dr.Cells[4].Value = getfab[0].suppliername.Trim();
                            if (getfab[0].remark != null)
                            {
                                _remark = getfab[0].remark.ToUpper();
                            }
                        }
                        else
                        {
                            var getfab1 = (from x in context.impandexportcouriermerchdepts
                                           join x2 in context.registrations
                                           on x.regid equals x2.regid
                                           where x.awbno == _AWBNO.Trim()
                                           select new
                                           {
                                               x2.username,
                                               x.buyername,
                                               x.remark,
                                           }).ToList();

                            if (getfab1.Count() > 0)
                            {
                                dr.Cells[3].Value = getfab1[0].username.Trim(); dr.Cells[4].Value = getfab1[0].buyername.Trim();
                                if (getfab1[0].remark != null)
                                {
                                    _remark = getfab1[0].remark.ToUpper();
                                }
                            }
                        }
                        dr.Cells[2].Value = "YES";
                        foreach (App_Code.invoicedetail sm in getall)
                        {
                            sm.charges = Convert.ToDecimal(dr.Cells[1].Value.ToString());
                            sm.status = "ACCEPT";
                            sm.sender = dr.Cells[3].Value.ToString();
                            sm.receiver = dr.Cells[4].Value.ToString();
                            sm.invoiceno = txtinvoiceno.Text.Trim();
                            sm.pickedupdate = dr.Cells[7].Value.ToString();
                            sm.remark = _remark.ToUpper();
                            context.SubmitChanges();
                        }
                    }
                    else
                    {
                        dr.Cells[2].Value = "NO";
                    }

                }
                MessageBox.Show("SELECTED AWBNO CHARGES UPDATED SUCCESSFULLY");
            }
            else { MessageBox.Show("Required Invoice Number"); txtinvoiceno.Focus(); }
        }
        private void deletedrowsselected()
        {
            if (this.gvinvoicesummary.SelectedRows.Count > 0)
            {
                gvinvoicesummary.Rows.RemoveAt(this.gvinvoicesummary.SelectedRows[0].Index);
            }
        }

        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = gvinvoicesummary.GetClipboardContent();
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
        private void PasteClipboardValue()
        {
            //Show Error if no cell is selected
            if (gvinvoicesummary.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(gvinvoicesummary);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= gvinvoicesummary.Columns.Count - 1 && iRowIndex <= gvinvoicesummary.Rows.Count - 1)
                    {
                        DataGridViewCell cell = gvinvoicesummary[iColIndex, iRowIndex];
                        if ((cell.Selected))
                            cell.Value = cbValue[rowKey][cellKey].Trim();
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
        private void gvinvoicesummary_KeyDown(object sender, KeyEventArgs e)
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

                        case System.Windows.Forms.Keys.V:
                            PasteClipboardValue();
                            break;

                        case System.Windows.Forms.Keys.D:
                            deletedrowsselected();
                            break;

                        case System.Windows.Forms.Keys.A:
                            gvinvoicesummary.Rows.Add();
                            break;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txtawbno_KeyDown(object sender, KeyEventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            if (e.KeyCode == Keys.Enter)
            {
                var chkawb = (from x in context.invoicedetails
                              where x.awbno == txtawbno.Text.Trim() && x.status == "PENDING"
                              select x).ToList();
                if (chkawb.Count() > 0)
                {
                    dataGridView1.DataSource = chkawb;
                }
                else
                {
                    var chkawb1 = (from x in context.invoicedetails
                                   where x.awbno == txtawbno.Text.Trim() && x.status == "ACCEPT"
                                   select x).ToList();
                    if (chkawb1.Count() > 0)
                    {
                        MessageBox.Show(txtawbno.Text + " Already Update Charges " + chkawb1[0].charges); txtawbno.Focus();
                    }

                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();

            var chkawb = (from x in context.invoicedetails
                          where x.awbno == txtawbno.Text.Trim() && x.status == "PENDING"
                          select x).ToList();
            if (chkawb.Count() > 0)
            {
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = chkawb;
            }
            else
            {
                var chkawb1 = (from x in context.invoicedetails
                               where x.awbno == txtawbno.Text.Trim() && x.status == "ACCEPT"
                               select x).ToList();
                if (chkawb1.Count() > 0)
                {
                    dataGridView1.DataSource = chkawb1;
                    MessageBox.Show(txtawbno.Text + " Already Update Charges " + chkawb1[0].charges); txtawbno.Focus();
                }
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //BOM-PRINT OPTION 

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.GETPACKINGLIST("COURIERPRINT", (txtinvoiceno.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                if (dt.Rows.Count > 0)
                {
                    rptViewer r = new rptViewer();
                    r.View_Report("accountcourierreport", "", dt, "L");
                    r.Show();
                }
            }
        }

        private void gvinvoicesummary_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            gvinvoicesummary.Rows.Add(Convert.ToInt32(textBox1.Text));
        }
    }
}
