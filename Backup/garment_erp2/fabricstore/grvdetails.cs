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
    public partial class grvdetails : Form
    {
        DataTable dtmain = new DataTable();
        public grvdetails()
        {
            InitializeComponent();
        }

        private void grvdetails_Load(object sender, EventArgs e)
        {
            BIND_INVOICENO();
        }

        private void BIND_INVOICENO()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            dt = null;
            dt = bal.Getpklist("getpklistbyinvoiceonly");
            if (dt.Rows.Count > 0)
            {


                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    loc1.Insert(i, dt.Rows[i]["invoicereferenceno"].ToString());
                    txtgrvno.AutoCompleteCustomSource = loc1;

                }


            }
            else { txtgrvno.AutoCompleteCustomSource.Clear(); }

        }

        private void txtgrvno_TextChanged(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt1 = new DataTable();
            gvfabricprint.DataSource = null;
            if (txtgrvno.Text.Trim() != "")
            {
                //getfabricgrvdetails
                dt1 = bal.getcolorwiseqty1("getfabricgrvdetails", (txtgrvno.Text.Trim().ToUpper()));
                if (dt1.Rows.Count > 0)
                {
                    gvfabricprint.DataSource = dt1;
                    Common.gridcolor2(gvfabricprint);
                    dtmain = dt1;
                }
            }
            else { MessageBox.Show("Required INVOICE  No !", "INFORMATION", MessageBoxButtons.OK, MessageBoxIcon.Information); txtgrvno.Text = ""; txtgrvno.Focus(); }
        }

        private void btnprint_Click(object sender, EventArgs e)
        {
            ////get print priview
            ////print TRIMS PURCHASE ORDER List

            try
            {
                if (DialogResult.Yes == MessageBox.Show("DO You Want to Print Grv Record?", "Grv Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {

                    //decimal ostk = 0;

                    if (CHKGRVPRINT.Checked == false)
                    {
                        System.Data.DataTable dtreport = new System.Data.DataTable();
                        BAL_booking bal = new BAL_booking();
                        dtmain = bal.getcolorwiseqty1("grvdetails", txtgrvno.Text.Trim());
                        dtreport = dtmain;
                        if (dtreport.Rows.Count > 0)
                        {
                            rptViewer r = new rptViewer();
                            r.View_Report("grvdetails", "", dtreport, "P");
                            r.Show();
                        }
                        else
                        {
                            MessageBox.Show("Matched Data Not Found....!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1);
                        }
                    }
                    else if (CHKGRVPRINT.Checked == true)
                    {
                        System.Data.DataTable dtreport = new System.Data.DataTable();
                        BAL_booking bal = new BAL_booking();
                        dtmain = bal.GETPACKINGLIST("withoutpurchaseordergrvprint", txtgrvno.Text.Trim());
                        dtreport = dtmain;
                        if (dtreport.Rows.Count > 0)
                        {
                            rptViewer r = new rptViewer();
                            r.View_Report("Copy of grvdetails", "", dtreport, "P");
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

        private void btnsearch_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt1 = new DataTable();
            gvfabricprint.DataSource = null;
            if (txtgrvno.Text.Trim() != "")
            {
                dt1 = bal.getcolorwiseqty1("getfabricgrvdetails", (txtgrvno.Text.Trim().ToUpper()));
                if (dt1.Rows.Count > 0)
                {
                    gvfabricprint.DataSource = dt1;
                    Common.gridcolor2(gvfabricprint); 
                    dtmain = dt1;
                }
            }
            else { MessageBox.Show("Required Grv No !", "INFORMATION", MessageBoxButtons.OK, MessageBoxIcon.Information); txtgrvno.Text = ""; txtgrvno.Focus(); }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txtgrvno.Text = ""; txtgrvno.Focus();
        }

        private void gvfabricprint_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvfabricprint.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvfabricprint.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            //lbltotalaed.Text = "Total Selected: " + gvfabricprint.SelectedCells.Count.ToString();
            label15.Text = "Sum: " + sumNumbers.ToString();

        }

        private void gvfabricprint_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void BTNUPDATE_Click(object sender, EventArgs e)
        {
            //updateinvoiceqtybypkid
            BAL_MASTERCHART balm = new BAL_MASTERCHART();

            foreach (DataGridViewRow dr in gvfabricprint.Rows)
            {

                balm.updateinvoiceqtybypkid("updateinvoiceqtybypkid", Convert.ToDecimal(dr.Cells["receivedqty"].Value.ToString()), Convert.ToInt32(dr.Cells["pklistuploadid"].Value.ToString()));
            }
            MessageBox.Show("Data Update SuccessFully...!");
            BAL_booking bal = new BAL_booking();
            DataTable dt1 = new DataTable();
            gvfabricprint.DataSource = null;
            if (txtgrvno.Text.Trim() != "")
            {
                dt1 = bal.getcolorwiseqty1("getfabricgrvdetails", (txtgrvno.Text.Trim().ToUpper()));
                if (dt1.Rows.Count > 0)
                {
                    gvfabricprint.DataSource = dt1;
                    Common.gridcolor(gvfabricprint);
                    dtmain = dt1;
                }
            }
            else { MessageBox.Show("Required Grv No !", "INFORMATION", MessageBoxButtons.OK, MessageBoxIcon.Information); txtgrvno.Text = ""; txtgrvno.Focus(); }
        }
        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = gvfabricprint.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void PasteClipboardValue()
        {
            //Show Error if no cell is selected
            if (gvfabricprint.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(gvfabricprint);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= gvfabricprint.Columns.Count - 1 && iRowIndex <= gvfabricprint.Rows.Count - 1)
                    {
                        DataGridViewCell cell = gvfabricprint[iColIndex, iRowIndex];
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
        private void gvfabricprint_KeyDown(object sender, KeyEventArgs e)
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
    }
}
