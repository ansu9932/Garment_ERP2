using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.fabricstore
{
    public partial class uploadingpackinglist : Form
    {
        public uploadingpackinglist()
        {
            InitializeComponent();
            PopulateDataGridView();
        }
        public void PopulateDataGridView()
        {

            gvpklist.ColumnCount = 16;

            gvpklist.Columns[1].HeaderText = "LPONO";
            gvpklist.Columns[2].HeaderText = "INVOICENO";
            gvpklist.Columns[3].HeaderText = "ETFNO";
            gvpklist.Columns[4].HeaderText = "COMPOSITION";
            gvpklist.Columns[5].HeaderText = "COLOR";
            gvpklist.Columns[6].HeaderText = "ROLLNO";
            gvpklist.Columns[7].HeaderText = "QTY";
            gvpklist.Columns[8].HeaderText = "QTYINUNIT";
            gvpklist.Columns[9].HeaderText = "NT(KGS)";
            gvpklist.Columns[10].HeaderText = "GW(KGS)";
            gvpklist.Columns[11].HeaderText = "LOCATION";
            gvpklist.Columns[12].HeaderText = "MARK";
            gvpklist.Columns[13].HeaderText = "UNITPRICE";
            gvpklist.Columns[14].HeaderText = "CURRENCY";
            gvpklist.Columns[15].HeaderText = "lpoitemid";


            //gvpklist.AutoResizeColumns();


        }

        private void gvpklist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = gvpklist.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void PasteClipboardValue()
        {
            //Show Error if no cell is selected
            if (gvpklist.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(gvpklist);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= gvpklist.Columns.Count - 1 && iRowIndex <= gvpklist.Rows.Count - 1)
                    {
                        DataGridViewCell cell = gvpklist[iColIndex, iRowIndex];
                        //Copy to selected cells if 'chkPasteToSelectedCells' is checked
                        //if ((chkPasteToSelectedCells.Checked && cell.Selected) ||
                        //    (!chkPasteToSelectedCells.Checked))
                        //    cell.Value = cbValue[rowKey][cellKey];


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
        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CopyToClipboard();

            //Clear selected cells
            foreach (DataGridViewCell dgvCell in gvpklist.SelectedCells)
                dgvCell.Value = string.Empty;
        }
        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CopyToClipboard();

        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PasteClipboardValue();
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

        private void gvpklist_KeyDown(object sender, KeyEventArgs e)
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
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void gvpklist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void gvpklist_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvpklist.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvpklist.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            tlblPriceTotal.Text = "Sum: " + sumNumbers.ToString();
            tlblSelectedCellsTotal.Text = "Total Selected: " + gvpklist.SelectedCells.Count.ToString();
        }

        private void gvpklist_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            //if (gvpklist.Rows[e.RowIndex].Cells[7].Value != null && !string.IsNullOrEmpty(gvpklist.Rows[e.RowIndex].Cells[7].Value.ToString()))
            //{
            //        gvpklist.Rows[e.RowIndex].DefaultCellStyle = new DataGridViewCellStyle {   SelectionForeColor = Color.Red };
            //}
            //else
            //{
            //    gvpklist.Rows[e.RowIndex].Cells[7].Style = gvpklist.DefaultCellStyle;
            //}
        }

        public DataTable gettable()
        {
            var dataTable = new DataTable();

            Array.ForEach(
                gvpklist.Columns.Cast<DataGridViewColumn>().ToArray(),
                arg => dataTable.Columns.Add(arg.HeaderText, arg.ValueType));
            Array.ForEach(
                gvpklist.Rows.Cast<DataGridViewRow>().ToArray(),
                arg => dataTable.Rows.Add(arg.Cells.Cast<DataGridViewCell>().Select(cell => cell.Value)));

            return dataTable;

        }
        //private bool Cheque_Unique()
        //{
        //    bool flag = false;

        //    try
        //    {
        //        DataTable dt = new DataTable();
        //        BAL_booking bal = new BAL_booking();
        //        dt = null;
        //        dt = bal.Getpklist("getinvoicedetails");

        //        if (dt == null || dt.Rows.Count <= 0)
        //        { flag = true; }
        //        else
        //        {
        //            if ((dt.Rows[0][0].ToString()) <= 0) { flag = true; }
        //            else { flag = false; }
        //        }
        //    }
        //    catch (Exception ex)
        //    { MessageBox.Show(ex.Message, "Error"); }

        //    return flag;
        //}

        private bool Validation_INVOICEPACKINGLIST()
        {
            bool flag = false;
            string invoicereferenceno = "";

            try
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                foreach (DataGridViewRow dr in gvpklist.Rows)
                {

                    if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                    {
                        invoicereferenceno = dr.Cells[2].Value.ToString();
                    }
                }

                var chkinvoice = (from x in context.packinglistuploadeddetails
                                  where x.invoicereferenceno == invoicereferenceno.Trim() && x.isactive == true
                                  select x).ToList();

                if (chkinvoice.Count() > 0)
                {
                    MessageBox.Show(invoicereferenceno + " INVOICE NO ALREADY UPLOADED BY " + chkinvoice[0].username.Trim() + " ON " + chkinvoice[0].datetime + ", PLEASE CHECK STOCK DETAILS ", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    flag = false;

                    if (DialogResult.Yes == MessageBox.Show("DO YOU WANT TO UPLOAD AGAIN PACKING LIST ?,?", "PACKING LIST", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                    {
                        pnlpartdelevery.Visible = true;

                        flag = true;
                    }
                    else
                    {
                        flag = false;
                    }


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
        private void btnuploadingpklist_Click(object sender, EventArgs e)
        {
            string _inv = "";
            //uploading packing list

            //DataTable dt = new DataTable();
            //dt = gettable();
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();


            if (DialogResult.Yes == MessageBox.Show("DO YOU WANT TO UPLOAD PACKING LIST ?,?", "PACKING LIST", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                if (Validation_INVOICEPACKINGLIST().Equals(true))
                {
                    try
                    {
                        foreach (DataGridViewRow dr in gvpklist.Rows)
                        {
                            if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                            {
                                decimal _conversionvalue = decimal.Zero;

                                _inv = dr.Cells[2].Value.ToString();
                                Int32 _supplierid = 0;
                                var getsupplierid = (from x in context.fabricpurchaseorderlists
                                                     where x.lpono == Convert.ToInt32(dr.Cells[1].Value.ToString().Trim())
                                                     select new
                                                     {
                                                         x.supplierid,
                                                     }).ToList();
                                if (getsupplierid.Count() > 0) { _supplierid = Convert.ToInt32(getsupplierid[0].supplierid); }

                                if (dr.Cells[14].Value.ToString().Trim() == "USD")
                                {
                                    _conversionvalue = Convert.ToDecimal(dr.Cells[13].Value.ToString().Trim());
                                }
                                else
                                {
                                    _conversionvalue = Common.Get_currencyconversion_fabric(dr.Cells[14].Value.ToString().Trim());
                                    _conversionvalue = _conversionvalue * Convert.ToDecimal(dr.Cells[13].Value.ToString().Trim());
                                }
                                BAL_Add_Febric balfb = new BAL_Add_Febric();

                                balfb.Insert_FabricPackinglist("Insert_FabricPackinglist", DateTime.Now.ToString("dd/MMM/yyyy")
                                     , Common.Factoryname, Convert.ToInt32(dr.Cells[1].Value.ToString().Trim()), dr.Cells[2].Value.ToString().Trim(),
                                     "", dr.Cells[3].Value.ToString().Trim(), dr.Cells[4].Value.ToString().Trim(), dr.Cells[5].Value.ToString().Trim()
                                     , Convert.ToDecimal(dr.Cells[7].Value.ToString().Trim()), dr.Cells[8].Value.ToString().Trim(), Convert.ToDecimal(_conversionvalue)
                                     , dr.Cells[9].Value.ToString().Trim(), "", dr.Cells[10].Value.ToString().Trim(), "", Common.UserID,
                                     false, "", false, false, "NO", Common.Username1, "", Convert.ToInt32(dr.Cells[6].Value.ToString().Trim())
                                     , "XX", "", (dr.Cells[11].Value.ToString().Trim()), false, true, dr.Cells[12].Value.ToString().Trim()
                                     , _supplierid, "USD", "NO", Convert.ToInt32(dr.Cells[15].Value.ToString().Trim())
                                     , Convert.ToDecimal(_conversionvalue), false, 0, false, "", Convert.ToDecimal(dr.Cells[7].Value.ToString().Trim()));

                                //App_Code.packinglistuploadeddetail p = new garment_erp2.App_Code.packinglistuploadeddetail()
                                //{


                                //    //isgrv = false,
                                //    location = (dr.Cells[11].Value.ToString().Trim()),
                                //    lpono = Convert.ToInt32(dr.Cells[1].Value.ToString().Trim()),
                                //    color = dr.Cells[5].Value.ToString().Trim(),
                                //    composition = dr.Cells[4].Value.ToString().Trim(),
                                //    rollno = Convert.ToInt32(dr.Cells[6].Value.ToString().Trim()),
                                //    datetime = DateTime.Now.ToString("dd/MMM/yyyy"),
                                //    etfno = dr.Cells[3].Value.ToString().Trim(),
                                //    invoicereferenceno = dr.Cells[2].Value.ToString().Trim(),
                                //    grossweightkgs = dr.Cells[10].Value.ToString().Trim(),
                                //    isactive = true,
                                //    regid = Common.UserID,
                                //    factoryname = Common.Factoryname,
                                //    isrollissued = false,
                                //    netweightkgs = dr.Cells[9].Value.ToString().Trim(),
                                //    username = Common.Username1,
                                //    receivedqty = Convert.ToDecimal(dr.Cells[7].Value.ToString().Trim()),
                                //    uniteqty = dr.Cells[8].Value.ToString().Trim(),
                                //    ischecked = false,
                                //    isdamage = false,
                                //    mark = dr.Cells[12].Value.ToString().Trim(),
                                //    isinspection = false,
                                //    codex = "xx",
                                //    supplierid = _supplierid,
                                //    unitprice = Convert.ToDecimal(_conversionvalue),
                                //    usdprice = Convert.ToDecimal(_conversionvalue),
                                //    currencyname = "USD",
                                //    lpoitemid = Convert.ToInt32(dr.Cells[15].Value.ToString().Trim()),
                                //    isgrv = false,
                                //    packingqty = Convert.ToDecimal(dr.Cells[7].Value.ToString().Trim()),

                                //};
                                //context.packinglistuploadeddetails.InsertOnSubmit(p);
                                //context.SubmitChanges();

                                //var barocdename = (from x in context.packinglistuploadeddetails
                                //                   where x.codex == "xx" && x.regid == Common.UserID && x.lpono == Convert.ToInt32(dr.Cells[1].Value.ToString().Trim())
                                //                   && x.etfno == dr.Cells[3].Value.ToString().Trim() && x.color == dr.Cells[5].Value.ToString().Trim()
                                //                   select x).ToList();
                                //foreach (App_Code.packinglistuploadeddetail s1 in barocdename)
                                //{
                                //    s1.codex = Convert.ToString(s1.pklistuploadid);
                                //    s1.codexprint = Convert.ToString(s1.pklistuploadid) + "/" + s1.rollno;
                                //    context.SubmitChanges();
                                //}

                            }
                        }
                        //BAL_Add_Febric balfb1 = new BAL_Add_Febric();
                        //balfb1.UpdateBarcodebylpono("UpdateBarcodebylpono", Convert.ToInt32(textBox1.Text.Trim()));

                        MessageBox.Show("PACKINGLIST UPLOADED SUCCESSFULLY!");
                        gvpklist.DataSource = null;
                        txtinputrow.Text = "0";
                        textBox1.Text = "";

                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }
        private void btnaddrow_Click(object sender, EventArgs e)
        {

        }
        private void txtinputrow_TextChanged(object sender, EventArgs e)
        {
            gvpklist.Rows.Clear();
            if (txtinputrow.Text != "")
            {
                if (txtinputrow.Text != "" || Convert.ToInt32(txtinputrow.Text) != 0)
                {
                    gvpklist.Rows.Add(Convert.ToInt32(txtinputrow.Text));
                }
            }
        }

        private void uploadingpackinglist_Load(object sender, EventArgs e)
        {
            btnuploadingpklist.Enabled = false;
            gvpklist.DataSource = null;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvpklist.Rows)
            {

                dr.Cells[0].Value = true;
                btnuploadingpklist.Enabled = true;

            }

        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.IU_cuttingdept1("getfabricpurhcasedetailsbylpono", Convert.ToInt32(textBox1.Text.Trim()));

                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt;

                    Common.gridcolor1(dataGridView1);

                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            gvpklist.Rows.Clear();
            int i = 0;
            Int32 _totalrow = 0;
            foreach (DataGridViewRow dr1 in dataGridView1.Rows)
            {
                if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                {
                    _totalrow = _totalrow + Convert.ToInt32(dr1.Cells[1].Value);

                }
            }
            gvpklist.Rows.Add(_totalrow);
            int x = 0;
            int m = 0;

            foreach (DataGridViewRow dr in dataGridView1.Rows)
            {
                if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                {
                    //_totalrow = x + Convert.ToInt32(dr1.Cells[1].Value);
                    m = m + Convert.ToInt32(dr.Cells[1].Value);

                    //gvpklist.Rows.Add(Convert.ToInt32(dr.Cells[1].Value));
                    for (int i1 = (x + 1); i1 <= Convert.ToInt32(Convert.ToInt32(m)); i1++)
                    {

                        gvpklist.Rows[i1 - 1].Cells[1].Value = dr.Cells["lpono"].Value.ToString();
                        gvpklist.Rows[i1 - 1].Cells[3].Value = dr.Cells["ETFNO"].Value.ToString();
                        gvpklist.Rows[i1 - 1].Cells[5].Value = dr.Cells["COLOR"].Value.ToString();
                        gvpklist.Rows[i1 - 1].Cells[4].Value = dr.Cells["COMPOSITION"].Value.ToString();
                        gvpklist.Rows[i1 - 1].Cells[13].Value = dr.Cells["inusedunitprice"].Value.ToString();
                        gvpklist.Rows[i1 - 1].Cells[14].Value = dr.Cells["currencyname"].Value.ToString();
                        gvpklist.Rows[i1 - 1].Cells[15].Value = dr.Cells["lpoitemid"].Value.ToString();

                        x = i1;
                    }
                }
            }

            gvpklist.EnableHeadersVisualStyles = false;
            Common.gridcolor1(gvpklist);
        }

        private void dataGridView1_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dataGridView1.IsCurrentCellDirty)
            {
                dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (txtpartialcomment.Text.Trim() != "")
            {
                pnlpartdelevery.Visible = false;
            }
            else
            {
                MessageBox.Show("BLANK COMMENT NOT ALLOWED", "WARNING", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtpartialcomment.Focus();
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            string _inv = "";
            //uploading packing list

            //DataTable dt = new DataTable();
            //dt = gettable();
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();


            if (DialogResult.Yes == MessageBox.Show("DO YOU WANT TO UPLOAD PACKING LIST ?,?", "PACKING LIST", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                if (Validation_INVOICEPACKINGLIST().Equals(true))
                {
                    try
                    {
                        foreach (DataGridViewRow dr in gvpklist.Rows)
                        {
                            if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                            {

                                Int32 _supplierid = 0;


                                App_Code.packinglistuploadeddetail p = new garment_erp2.App_Code.packinglistuploadeddetail()
                                {

                                    //isgrv = false,
                                    location = (dr.Cells[11].Value.ToString().Trim()),
                                    lpono = Convert.ToInt32(dr.Cells[1].Value.ToString().Trim()),
                                    color = dr.Cells[5].Value.ToString().Trim(),
                                    composition = dr.Cells[4].Value.ToString().Trim(),
                                    rollno = Convert.ToInt32(dr.Cells[6].Value.ToString().Trim()),
                                    datetime = DateTime.Now.ToString("dd/MMM/yyyy"),
                                    etfno = dr.Cells[3].Value.ToString().Trim(),
                                    invoicereferenceno = dr.Cells[2].Value.ToString().Trim(),
                                    grossweightkgs = dr.Cells[10].Value.ToString().Trim(),
                                    isactive = true,
                                    regid = Common.UserID,
                                    factoryname = Common.Factoryname,
                                    isrollissued = false,
                                    netweightkgs = dr.Cells[9].Value.ToString().Trim(),
                                    username = Common.Username1,
                                    receivedqty = Convert.ToDecimal(dr.Cells[7].Value.ToString().Trim()),
                                    uniteqty = dr.Cells[8].Value.ToString().Trim(),
                                    ischecked = false,
                                    isdamage = false,
                                    mark = dr.Cells[12].Value.ToString().Trim(),
                                    isinspection = false,
                                    codex = "xx",
                                    supplierid = _supplierid,
                                    unitprice = Convert.ToDecimal(dr.Cells[13].Value.ToString()),
                                    currencyname = "INR",
                                    usdprice = Convert.ToDecimal(dr.Cells[13].Value.ToString()),
                                    lpoitemid = 0,
                                    packingqty = Convert.ToDecimal(dr.Cells[7].Value.ToString().Trim()),

                                    //grvstatus = "NO",
                                };
                                context.packinglistuploadeddetails.InsertOnSubmit(p);
                                context.SubmitChanges();

                                var barocdename = (from x in context.packinglistuploadeddetails
                                                   where x.codex == "xx"
                                                   select x).ToList();
                                foreach (App_Code.packinglistuploadeddetail s1 in barocdename)
                                {
                                    s1.codex = Convert.ToString(s1.pklistuploadid);
                                    s1.codexprint = Convert.ToString(s1.pklistuploadid) + "/" + s1.rollno;
                                    context.SubmitChanges();
                                }
                            }
                        }

                        MessageBox.Show("PACKINGLIST UPLOADED SUCCESSFULLY!");
                        gvpklist.DataSource = null;
                        txtinputrow.Text = "0";
                        textBox1.Text = "";

                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show(ex.Message);
                    }
                }
            }
        }


    }
}
