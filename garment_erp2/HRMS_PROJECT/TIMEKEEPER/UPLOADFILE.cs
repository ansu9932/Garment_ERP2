using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT.TIMEKEEPER
{
    public partial class UPLOADFILE : Form
    {
        public UPLOADFILE()
        {
            InitializeComponent();
            gvAttendance.ColumnCount = 2;
            gvAttendance.Columns[0].HeaderText = "EMPID";
            gvAttendance.Columns[1].HeaderText = "TIME";


        }

        private void UPLOADFILE_Load(object sender, EventArgs e)
        {

        }

        private void txtaddrow_TextChanged(object sender, EventArgs e)
        {
            gvAttendance.Rows.Clear();
            if (txtaddrow.Text != "")
            {
                if (txtaddrow.Text != "" || Convert.ToInt32(txtaddrow.Text) != 0)
                {
                    gvAttendance.Rows.Add(Convert.ToInt32(txtaddrow.Text));
                }
            }

        }
        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = gvAttendance.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void PasteClipboardValue()
        {
            //Show Error if no cell is selected
            if (gvAttendance.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(gvAttendance);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= gvAttendance.Columns.Count - 1 && iRowIndex <= gvAttendance.Rows.Count - 1)
                    {
                        DataGridViewCell cell = gvAttendance[iColIndex, iRowIndex];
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
        private void gvAttendance_KeyDown(object sender, KeyEventArgs e)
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

                        case System.Windows.Forms.Keys.A:
                            gvAttendance.Rows.Add();
                            break;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();

            //foreach (DataGridViewRow dr in gvAttendance.Rows)
            //{


            //    balemp.Insert_Emp("Insert_Emp", (Convert.ToInt32(dr.Cells[0].Value.ToString())), Common.UserID, (Convert.ToDateTime(dr.Cells[1].Value.ToString())), "", (Convert.ToDateTime(dr.Cells[1].Value.ToString())).ToString("dd/MMM/yyyy"));
            
            //}
            

            
            //---starting---

            //CHECK_GetEmpidListBYSALARYDATE
            bool _IsInsert = true;
            DateTime _SalaryDate = DateTime.Now;
            string _From = string.Empty;
            string _To = string.Empty;

            _From = Convert.ToDateTime(_SalaryDate).ToString("dd/MMM/yyyy");
            int chkrow = 0;
            foreach (DataGridViewRow dr in gvAttendance.Rows)
            {
                _SalaryDate = (Convert.ToDateTime(dr.Cells[1].Value.ToString()));

                _From = Convert.ToDateTime(_SalaryDate).ToString("dd/MMM/yyyy");
                _To = Convert.ToDateTime(_SalaryDate).ToString("dd/MMM/yyyy");

                balemp.DeleteCheckAttendanceSheetbySalaryDate1("DeleteCheckAttendanceSheetbySalaryDate", (_From), _To, Common.UserID);
            
            }
            foreach (DataGridViewRow dr1 in gvAttendance.Rows)
            {
                _SalaryDate = (Convert.ToDateTime(dr1.Cells[1].Value.ToString()));

                _From = Convert.ToDateTime(_SalaryDate).ToString("dd/MMM/yyyy");
                _To = Convert.ToDateTime(_SalaryDate).ToString("dd/MMM/yyyy");

                balemp.Insert_SalarySheetExcelFormate("Insert_SalarySheetExcelFormate", Convert.ToDateTime(dr1.Cells[1].Value.ToString()), Convert.ToInt32(dr1.Cells[0].Value.ToString()), Common.UserID, DateTime.Now, Convert.ToDateTime(dr1.Cells[1].Value.ToString()).Month.ToString(), Convert.ToDateTime(dr1.Cells[1].Value.ToString()).Year.ToString(), (Convert.ToDateTime(dr1.Cells[1].Value.ToString())).ToString("dd/MMM/yyyy"));
                //chkrow++;
            }

            //DataTable dtcheckexistsalary = new DataTable();
            //dtcheckexistsalary = balemp.CHECK_GetEmpidListBYSALARYDATE("CHECK_GetEmpidListBYSALARYDATE", (_From), _To, Common.UserID);
            //if (dtcheckexistsalary.Rows.Count > 0)
            //    //{
            //        _IsInsert = false;
            //        balemp.DeleteCheckAttendanceSheetbySalaryDate1("DeleteCheckAttendanceSheetbySalaryDate", (_From), _To, Common.UserID);
            //    }

            //    if (chkrow < Convert.ToInt32(txtaddrow.Text.Trim()))
            //    {
            //        balemp.Insert_SalarySheetExcelFormate("Insert_SalarySheetExcelFormate", Convert.ToDateTime(dr.Cells[1].Value.ToString()), Convert.ToInt32(dr.Cells[0].Value.ToString()), Common.UserID, DateTime.Now, Convert.ToDateTime(dr.Cells[1].Value.ToString()).Month.ToString(), Convert.ToDateTime(dr.Cells[1].Value.ToString()).Year.ToString(), (Convert.ToDateTime(dr.Cells[1].Value.ToString())).ToString("dd/MMM/yyyy"));
            //        chkrow++;
            //    }
            //}




            balemp.iNSERT_GetEmpidList_fcyid("iNSERT_GetEmpidList_fcyid", Common.UserID, _From,Common.factoryid);
            //if (_IsInsert == true)
            //{
            //    balemp.iNSERT_GetEmpidList("iNSERT_GetEmpidList", Common.UserID, _From);
            //}

            balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); // won't compile

            DataTable dtemployee = new DataTable();
            dtemployee = balemp.GetDetailsbyempidbyfcyid("GetDetailsbyempidbyfcyid", Convert.ToInt32(Common.factoryid));
            if (dtemployee.Rows.Count > 0)
            {
                for (int i1 = 0; i1 < dtemployee.Rows.Count; i1++)
                {

                    Int32 _TTlMinut = 0;

                    dt = balemp.GetEachEmployeeListByPunchingMachine("GetEachEmployeeListByPunchingMachine", Convert.ToInt32(dtemployee.Rows[i1][0].ToString()), _From, Common.UserID);
                    if (dt.Rows.Count > 0)
                    {
                        //for (int i = 1; i < dt.Rows.Count; i++)
                        //{
                        //    if (dt.Rows.Count > (i + 1))
                        //    {
                        //        string _Para1 = Convert.ToString(dt.Rows[i]["workingtime"].ToString());
                        //        string _Para2 = Convert.ToString(dt.Rows[i + 1]["workingtime"].ToString());

                        //        i = i + 1;

                        //        DataTable dtminut = new DataTable();
                        //        dtminut = balemp.GetMinutbetweenTwoParaMeter("GetMinutbetweenTwoParaMeter", Convert.ToDateTime(_Para1), Convert.ToDateTime(_Para2));
                        //        if (dtminut.Rows[0][0].ToString() != "")
                        //        {
                        //            _TTlMinut = _TTlMinut + Convert.ToInt32(dtminut.Rows[0][0].ToString());

                        //            //UpdateTotalMinutbyEmpID

                        //        }
                        //    }
                        //}
                        balemp.UpdateTotalMinutbyEmpID("UpdateTotalMinutbyEmpID", Convert.ToInt32(dtemployee.Rows[i1][0].ToString()), _TTlMinut, _SalaryDate.Month.ToString(), _SalaryDate.Year.ToString(), Common.UserID, _From, _SalaryDate.Day.ToString());
                    }
                }
            }

            
            MessageBox.Show("Data Updated successfully...!");
            checkBox1.Checked = false; btnSave.Visible = false;
            gvAttendance.Rows.Clear();
        }

        private void gvAttendance_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();

                string CheckTodayDate = DateTime.Now.ToString("dd/MMM/yyyy");

                DataTable dt = new DataTable();
                dt = balemp.CheckAttendanceSheetbySalaryDate("CheckAttendanceSheetbySalaryDate", CheckTodayDate, Common.UserID);
                if (dt.Rows.Count > 0)
                {
                    balemp.DeleteCheckAttendanceSheetbySalaryDate("DeleteCheckAttendanceSheetbySalaryDate", CheckTodayDate, Common.UserID);
                }
                btnSave.Visible = true;


            }
            else if (checkBox1.Checked == false)
            {
                btnSave.Visible = false;
            }
        }

    }
}
