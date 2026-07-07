using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PackingDept
{
    public partial class BuyerBarcodeAllocation : Form
    {
        public BuyerBarcodeAllocation()
        {
            InitializeComponent();
        }

        private void GvShipmentItemList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = GVBarcodeList.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void PasteClipboardValue()
        {
            //Show Error if no cell is selected
            if (GVBarcodeList.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(GVBarcodeList);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= GVBarcodeList.Columns.Count - 1 && iRowIndex <= GVBarcodeList.Rows.Count - 1)
                    {
                        DataGridViewCell cell = GVBarcodeList[iColIndex, iRowIndex];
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
        private void BuyerBarcodeAllocation_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Bind_Grid();
        }

        private void Bind_Grid()
        {
            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            GVBarcodeList.DataSource = dt;
            dt = bal.LandmarchBuyerBarcodeReadingbyponoandinvoiceno("LandmarchBuyerBarcodeReadingbyponoandinvoiceno", txtpono.Text.Trim(), Convert.ToInt32(txtinvoiceno.Text.Trim()));
            GVBarcodeList.DataSource = dt;
            Common.gridcolor2(GVBarcodeList);
        }

        private void GVBarcodeList_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVBarcodeList_KeyDown(object sender, KeyEventArgs e)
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

        private void btnGenerateDONO_Click(object sender, EventArgs e)
        {
            //- BARCODE  NEED TO UPDATE 
            foreach (DataGridViewRow dr in GVBarcodeList.Rows)
            {
                string _barcode = string.Empty;
                _barcode = dr.Cells["BuyerBARCODE"].Value.ToString().Trim();
                
                Int32 _pkid = 0;
                _pkid = Convert.ToInt32(dr.Cells["pkid"].Value.ToString());

                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                bal.UpdateBuyerBarocdebypkid("UpdateBuyerBarocdebypkid", _pkid, _barcode);
                
            }
            GVBarcodeList.DataSource = null;
            MessageBox.Show("Updated Successfuly");

        }
    }
}
