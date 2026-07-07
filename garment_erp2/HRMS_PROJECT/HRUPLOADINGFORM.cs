using garment_erp2.App_Code;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT
{
    public partial class HRUPLOADINGFORM : Form
    {
        public HRUPLOADINGFORM()
        {
            InitializeComponent();
        }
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

        public DateTime ParseDate(string date)
        {
            DateTimeFormatInfo dateFormatProvider = new DateTimeFormatInfo();
            dateFormatProvider.ShortDatePattern = "dd/MM/yyyy";

            return DateTime.Parse(date, dateFormatProvider);
        }
        private void button16_Click(object sender, EventArgs e)
        {
            //App_Code.erpdbDataContext context = new erpdbDataContext();

            foreach (DataGridViewRow dr in dataGridView1.Rows)
            {
                Int32 _EMPID = Convert.ToInt32(dr.Cells[0].Value.ToString().Trim());
                string _empname = (dr.Cells[1].Value.ToString().Trim()).ToUpper();
                DateTime _doj = Convert.ToDateTime(Convert.ToDateTime(dr.Cells[2].Value.ToString().Trim()).ToString("dd/MMM/yyyy"));
                string _SAIFEZONEID = (dr.Cells[3].Value.ToString().Trim()).ToUpper();
                string _PASSPORTNO = (dr.Cells[4].Value.ToString().Trim()).ToUpper();
                DateTime _Dob = Convert.ToDateTime(Convert.ToDateTime(dr.Cells[5].Value.ToString().Trim()).ToString("dd/MMM/yyyy"));
                DateTime _ppExpDate = Convert.ToDateTime(Convert.ToDateTime(dr.Cells[6].Value.ToString().Trim()).ToString("dd/MMM/yyyy"));
                DateTime _VisaExpirDate = Convert.ToDateTime(Convert.ToDateTime(dr.Cells[7].Value.ToString().Trim()).ToString("dd/MMM/yyyy"));
                string _EmirateIDCard = (dr.Cells[8].Value.ToString().Trim()).ToUpper();
                DateTime _medicaldate = Convert.ToDateTime(Convert.ToDateTime(dr.Cells[9].Value.ToString().Trim()).ToString("dd/MMM/yyyy"));

                //DateTime _doj = DateTime.Now;// ParseDate(dr.Cells[2].Value.ToString().Trim());
                //string _SAIFEZONEID = (dr.Cells[3].Value.ToString().Trim()).ToUpper();
                //string _PASSPORTNO = (dr.Cells[4].Value.ToString().Trim()).ToUpper();
                //DateTime _Dob = DateTime.Now;// ParseDate(dr.Cells[5].Value.ToString().Trim());
                //DateTime _ppExpDate = DateTime.Now;// ParseDate(dr.Cells[6].Value.ToString().Trim());
                //DateTime _VisaExpirDate = DateTime.Now;//ParseDate(dr.Cells[7].Value.ToString().Trim());
                //string _EmirateIDCard = (dr.Cells[8].Value.ToString().Trim()).ToUpper();
                //DateTime _medicaldate = DateTime.Now;// ParseDate(dr.Cells[9].Value.ToString().Trim());

                bal_add_employee balemp = new bal_add_employee();
                //    //balemp.updateGetEmployeeDetailsbyempid11("updateGetEmployeeDetailsbyempid11", _EMPID, _empname, _doj, _SAIFEZONEID, _PASSPORTNO, _EmirateIDCard, _ppExpDate, _VisaExpirDate, _Dob, Common.factoryid);
                balemp.insert_ugf("insert_ugf", _EMPID, _empname, _doj, _SAIFEZONEID, _PASSPORTNO, _EmirateIDCard, Common.UserID, _Dob, _ppExpDate, _VisaExpirDate, _medicaldate);


            }
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
