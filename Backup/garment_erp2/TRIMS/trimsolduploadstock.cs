using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;


namespace garment_erp2.Trims
{
    public partial class trimsolduploadstock : Form
    {
        public trimsolduploadstock()
        {
            InitializeComponent(); PopulateDataGridView();
        }
        public void PopulateDataGridView()
        {

            gvstockdetails.ColumnCount = 20;

            gvstockdetails.Columns[0].HeaderText = "SUPPLIERNAME";
            gvstockdetails.Columns[1].HeaderText = "DATE";
            gvstockdetails.Columns[2].HeaderText = "LPONO";
            gvstockdetails.Columns[3].HeaderText = "GRVNO";
            gvstockdetails.Columns[4].HeaderText = "INVOICENO";
            gvstockdetails.Columns[5].HeaderText = "ITEMNAME";
            gvstockdetails.Columns[6].HeaderText = "ITEMREFERENCENAME";
            gvstockdetails.Columns[7].HeaderText = "SHADEREFERENCE";
            gvstockdetails.Columns[8].HeaderText = "COLOR";
            gvstockdetails.Columns[9].HeaderText = "SIZE";
            gvstockdetails.Columns[10].HeaderText = "COMPOSITION";
            gvstockdetails.Columns[11].HeaderText = "GENDER";
            gvstockdetails.Columns[12].HeaderText = "QUANTITY";
            gvstockdetails.Columns[13].HeaderText = "UNITINQTY";
            gvstockdetails.Columns[14].HeaderText = "UNITINPRICE";
            gvstockdetails.Columns[15].HeaderText = "CURRENCYNAME";
            gvstockdetails.Columns[16].HeaderText = "STOCKSTATUS";
            gvstockdetails.Columns[17].HeaderText = "OTHERREFERENCE";
            gvstockdetails.Columns[18].HeaderText = "MERCHANDISERNAME";
            gvstockdetails.Columns[19].HeaderText = "BUYERSTYLENO";

            gvstockdetails.AutoResizeColumns();

        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = gvstockdetails.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void PasteClipboardValue()
        {
            //Show Error if no cell is selected
            if (gvstockdetails.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(gvstockdetails);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= gvstockdetails.Columns.Count - 1 && iRowIndex <= gvstockdetails.Rows.Count - 1)
                    {
                        DataGridViewCell cell = gvstockdetails[iColIndex, iRowIndex];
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
            foreach (DataGridViewCell dgvCell in gvstockdetails.SelectedCells)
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

        public DataTable gettable()
        {
            var dataTable = new DataTable();

            Array.ForEach(
                gvstockdetails.Columns.Cast<DataGridViewColumn>().ToArray(),
                arg => dataTable.Columns.Add(arg.HeaderText, arg.ValueType));
            Array.ForEach(
                gvstockdetails.Rows.Cast<DataGridViewRow>().ToArray(),
                arg => dataTable.Rows.Add(arg.Cells.Cast<DataGridViewCell>().Select(cell => cell.Value)));

            return dataTable;

        }
        private void btnexporttostock_Click(object sender, EventArgs e)
        {
            //SEND DATAGRID DATA TO TRIMS STOCK DETAILS
            //export to stock trims section

            erpdbDataContext context = new erpdbDataContext();

            foreach (DataGridViewRow dr in gvstockdetails.Rows)
            {
                //if ((dr.Cells[0].Value) != null) //Cells[0] Because in cell 0th cell we have added checkbox
                //{
                //dr.Cells[0].Value.ToString();

                string _suppliername = (dr.Cells[0].Value.ToString().Trim());//SUPPLIERNAME
                string date = dr.Cells[1].Value.ToString().Trim();//date
                Int32 _lpono = Convert.ToInt32(dr.Cells[2].Value.ToString());//lpono
                Int32 _grvno = Convert.ToInt32(dr.Cells[3].Value.ToString());//grvno
                string _invoiceno = (dr.Cells[4].Value.ToString().Trim());//invoiceno
                string _itemname = (dr.Cells[5].Value.ToString().Trim());//itemname
                string _itemreference = (dr.Cells[6].Value.ToString().Trim());//itemreference
                string _shaderef = (dr.Cells[7].Value.ToString().Trim());//shade ref
                string _color = (dr.Cells[8].Value.ToString().Trim());//color
                string _size = (dr.Cells[9].Value.ToString().Trim());//size
                string _composition = (dr.Cells[10].Value.ToString().Trim());//composition
                string _gender = (dr.Cells[11].Value.ToString().Trim());//gender
                decimal _qty = Convert.ToDecimal(dr.Cells[12].Value.ToString());//quantity
                string _unitinqty = (dr.Cells[13].Value.ToString().Trim());//unitinqty
                decimal _unitinprice = Convert.ToDecimal(dr.Cells[14].Value.ToString());//unitinprice
                string _currencyname = (dr.Cells[15].Value.ToString());//currencyname
                string _stockstatus = (dr.Cells[16].Value.ToString());//stockstatus
                string _otherrefernece = (dr.Cells[17].Value.ToString().Trim());//otherreference
                string _merchname = (dr.Cells[18].Value.ToString().Trim());//merchnatname
                string _BUYERSTYLENO = (dr.Cells[19].Value.ToString().Trim());//buyerstyleno

                decimal _conversionvalue = decimal.Zero;
                if (_currencyname.Trim().ToUpper() == "AED")
                {
                    _conversionvalue = Convert.ToDecimal(3.675);
                }
                else
                {
                    _conversionvalue = Common.Get_currencyconversion(_currencyname.Trim().ToUpper());
                    _conversionvalue = _conversionvalue * Convert.ToDecimal(_unitinprice);
                }


                trimsgoodsreceiveditemdetail ts = new trimsgoodsreceiveditemdetail()
                {
                    color = _color.Trim(),
                    //composition = _composition,

                    gender = _gender.Trim(),
                    date = DateTime.Now.ToString("dd/MMM/yyyy"),
                    //generateddate = DateTime.Now,
                    //isactive = true,
                    supliername = _suppliername.Trim(),
                    grvno = _grvno,
                    invoiceno = _invoiceno.Trim(),
                    itemname = _itemname.Trim(),
                    itemreferencename = _itemreference.Trim(),
                    otherreference = _otherrefernece.Trim(),
                    lpono = _lpono,
                    purchasename = _merchname.Trim(),

                    receivedqty = Convert.ToInt32(_qty),
                    regid = Convert.ToInt32(Common.UserID),
                    shadereferencename = _shaderef.Trim(),
                    size = _size.Trim(),
                    stockstatus = _stockstatus.Trim(),
                    unitinqty = _unitinqty,
                    unitinprice = _unitinprice,
                    totalamt = Convert.ToDecimal(_qty) * Convert.ToDecimal(_unitinprice),
                    currencyname = _currencyname,
                    //grvstatus = _stockstatus,
                    shorageqty = 0,
                    lastupdatebywhome = Common.Username1,
                    lastupdatedate = DateTime.Now.ToString("dd/MMM/yyyy"),
                    totalaedamt = Convert.ToDecimal((Convert.ToDecimal(_qty) * Convert.ToDecimal(_conversionvalue))),
                    sizeqty = 0,
                    stylename = "",
                    suppliername = _suppliername.Trim(),
                    composition = _composition.Trim(),
                    grvstatus = _stockstatus.Trim(),
                    physicalstock = "YES",
                 
                };
                context.trimsgoodsreceiveditemdetails.InsertOnSubmit(ts);
                context.SubmitChanges();

            }
            MessageBox.Show("STOCK UPLOADED SUCCESSFULLY");
            gvstockdetails.DataSource = null;
            gvstockdetails.Rows.Clear();

            //}

            //jsCall("DATA UPLOAD SUCCESSFULLY");

        }

        private void btnupload_Click(object sender, EventArgs e)
        {

        }
        private void btnbrowser_Click(object sender, EventArgs e)
        {

        }

        private void txtinputrow_TextChanged(object sender, EventArgs e)
        {
            gvstockdetails.Rows.Clear();
            if (txtinputrow.Text != "")
            {
                if (txtinputrow.Text != "" || Convert.ToInt32(txtinputrow.Text) != 0)
                {
                    gvstockdetails.Rows.Add(Convert.ToInt32(txtinputrow.Text));
                }
            }
        }

        private void trimsolduploadstock_Load(object sender, EventArgs e)
        {

        }

        private void gvstockdetails_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == System.Windows.Forms.Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case System.Windows.Forms.Keys.A:
                            gvstockdetails.Rows.Add();
                            break;

                        case System.Windows.Forms.Keys.D:
                            gvstockdetails.Rows.RemoveAt(0);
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

        private void gvstockdetails_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvstockdetails.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvstockdetails.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            tlblPriceTotal.Text = "Sum: " + sumNumbers.ToString();
            tlblSelectedCellsTotal.Text = "Total Selected: " + gvstockdetails.SelectedCells.Count.ToString();
        }

        private void gvstockdetails_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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
    }
}
