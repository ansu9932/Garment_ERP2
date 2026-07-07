using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.HRMS_PROJECT
{
    public partial class AutoTimerEmplist : Form
    {

        public AutoTimerEmplist()
        {
            InitializeComponent();
            gvsizebreakdown.ColumnCount = 2;
            gvsizebreakdown.Columns[0].HeaderText = "empid";
            gvsizebreakdown.Columns[1].HeaderText = "value";
        }
        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = gvsizebreakdown.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void PasteClipboardValue()
        {
            //Show Error if no cell is selected
            if (gvsizebreakdown.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(gvsizebreakdown);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= gvsizebreakdown.Columns.Count - 1 && iRowIndex <= gvsizebreakdown.Rows.Count - 1)
                    {
                        DataGridViewCell cell = gvsizebreakdown[iColIndex, iRowIndex];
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

        public TimeSpan gethoursspan(DateTime fromTime, DateTime toTime)
        {
            TimeSpan fromH = TimeSpan.FromHours(fromTime.Hour);
            TimeSpan toH = TimeSpan.FromHours(toTime.Hour);
            TimeSpan hourTotalSpan = toH.Subtract(fromH);
            return hourTotalSpan;
        }
        public TimeSpan getMinutsspan(DateTime fromTime, DateTime toTime)
        {
            TimeSpan fromH = TimeSpan.FromHours(fromTime.Minute);
            TimeSpan toH = TimeSpan.FromHours(toTime.Minute);
            TimeSpan hourTotalSpan = toH.Subtract(fromH);
            return hourTotalSpan;
        }

        private void AutoTimerEmplist_Load(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); // won't compile

            DataTable dtemployee = new DataTable();
            MessageBox.Show("Started event");
            while (true)
            {
                for (int r = 3; r <= 3; r++)
                {
                    dtemployee = balemp.GetDetailsbyempidbyfcyid1("GetDetailsbyempidbyfcyid", Convert.ToInt32(r));
                    if (dtemployee.Rows.Count > 0)
                    {
                        int k = 0;
                        for (k = 30; k >= 0; k--)
                        {

                            DateTime _SalaryDate = DateTime.Now.AddDays(-k);
                            string _From = string.Empty;
                            _From = _SalaryDate.ToString("dd MMM yyyy");
                            //dtemployee.Rows.Count
                            for (int i1 = 0; i1 < dtemployee.Rows.Count; i1++)
                            {
                                Common.factoryid = Convert.ToInt32(dtemployee.Rows[i1][1].ToString());

                                DataTable payrolltable = new DataTable();
                                //Convert.ToInt32(dtemployee.Rows[i1][0].ToString())
                                payrolltable = balemp.CheckemployeeexistornotInPayrollbyempid("CheckemployeeexistornotInPayrollbyempid", Convert.ToInt32(dtemployee.Rows[i1][0].ToString()), _From, Common.factoryid);
                                if (payrolltable.Rows.Count <= 0)
                                {
                                    balemp.InsertPayroll("InsertPayroll", Convert.ToInt32(dtemployee.Rows[i1][0].ToString()), Convert.ToDateTime(_From), Common.factoryid);

                                }

                                Int32 _TTlMinut = 0;
                                //_From = Convert.ToDateTime(_SalaryDate).ToString("dd/MMM/yyyy");
                                _From = _SalaryDate.ToString("dd MMM yyyy");

                                dt = balemp.GetEachEmployeeListByPunchingMachine1("GetEachEmployeeListByPunchingMachine", Convert.ToInt32(dtemployee.Rows[i1][0].ToString()), _From, Common.factoryid);
                                if (dt.Rows.Count > 0)
                                {
                                    for (int i = 1; i < dt.Rows.Count; i++)
                                    {
                                        DateTime _CheckInFirst = DateTime.Now;
                                        DateTime _CheckInLast = DateTime.Now;
                                        DataTable dtFirst = new DataTable();
                                        DataTable CheckListFirst = new DataTable();
                                        DataTable dtLast = new DataTable();

                                        dtFirst = balemp.GetEachEmployeeListByPunchingMachine1("GetEmployeePunchingTimeFirst", Convert.ToInt32(dtemployee.Rows[i1][0].ToString()), _From, Common.factoryid);
                                        dtLast = balemp.GetEachEmployeeListByPunchingMachine1("GetEmployeePunchingTimeLast", Convert.ToInt32(dtemployee.Rows[i1][0].ToString()), _From, Common.factoryid);

                                        CheckListFirst = balemp.CHEKCPUNCHINGTIMEANDSTARTINGTIME("CHEKCPUNCHINGTIMEANDSTARTINGTIME", Convert.ToInt32(dtemployee.Rows[i1][0].ToString()), _From, Common.factoryid);
                                        decimal _PunchingTime = decimal.Zero;
                                        decimal _StartingTime = decimal.Zero;
                                        decimal _StartingTime1 = decimal.Zero;
                                        string Shours = string.Empty;
                                        string SMinutes = string.Empty;
                                        string PHours = string.Empty;
                                        string PMinutes = string.Empty;
                                        string PMinutes1 = string.Empty;

                                        _PunchingTime = Convert.ToDecimal(CheckListFirst.Rows[0]["PunchingTime_Starting"].ToString());
                                        _StartingTime = Convert.ToDecimal(CheckListFirst.Rows[0]["Startingtime"].ToString());
                                        _StartingTime1 = Convert.ToDecimal(CheckListFirst.Rows[0]["Startingtime1"].ToString());
                                        Shours = Convert.ToString(CheckListFirst.Rows[0]["Shours"].ToString());
                                        SMinutes = Convert.ToString(CheckListFirst.Rows[0]["SMinuts"].ToString());
                                        PHours = Convert.ToString(CheckListFirst.Rows[0]["PHours"].ToString());
                                        PMinutes = Convert.ToString(CheckListFirst.Rows[0]["PMinutes"].ToString());



                                        TimeSpan timeSpanH = TimeSpan.FromHours(Convert.ToDouble(_PunchingTime));
                                        TimeSpan timeSpanM = TimeSpan.FromMinutes(Convert.ToDouble(_PunchingTime));

                                        DateTime _dtfirstime = DateTime.Now;
                                        DateTime _dtlasttime = DateTime.Now;

                                        if (_PunchingTime >= _StartingTime1)
                                        {
                                            //_dtfirstime = Convert.ToDateTime(dtFirst.Rows[0][0]);
                                            ///_dtfirstime = Convert.ToDateTime(_SalaryDate).AddDays(Convert.ToDouble(_StartingTime)).AddMinutes(Convert.ToDouble(_StartingTime));

                                            string _DateSalary = string.Empty;
                                            _DateSalary = _SalaryDate.ToString("dd/MMM/yyyy");
                                            _dtfirstime = Convert.ToDateTime(_DateSalary).AddHours(Convert.ToDouble(PHours)).AddMinutes(Convert.ToDouble(PMinutes));

                                        }
                                        else
                                        {
                                            string _DateSalary = string.Empty;
                                            _DateSalary = _SalaryDate.ToString("dd/MMM/yyyy");
                                            _dtfirstime = Convert.ToDateTime(_DateSalary).AddHours(Convert.ToDouble(Shours)).AddMinutes(Convert.ToDouble(SMinutes));


                                            //_dtfirstime = Convert.ToDateTime(_SalaryDate).AddDays(Convert.ToDouble(_PunchingTime)).AddMinutes(Convert.ToDouble(_PunchingTime));

                                        }
                                        decimal _WorkingHours = decimal.Zero;
                                        decimal _LateNight = decimal.Zero;
                                        _LateNight = balemp.GetLateNightOvertimeCalculation("GetLateNightOvertimeCalculation", Convert.ToInt32(dtemployee.Rows[i1][0].ToString()), Common.factoryid, _dtfirstime.ToString("dd MMM yyyy"));

                                        balemp.GetOverTimeLateNightUpdatetion("GetOverTimeLateNightUpdatetion", Convert.ToInt32(dtemployee.Rows[i1][0].ToString()), _dtfirstime.ToString("dd MMM yyyy"), Common.factoryid, _LateNight);

                                        //_WorkingHours = balemp.GetHoursMinutsSecondbyDatetime("GetHoursMinutsSecondbyDatetime", Convert.ToDateTime(_dtfirstime), Convert.ToDateTime(dtLast.Rows[0][0].ToString()));


                                        //decimal _TotalBreakMnt = decimal.Zero;
                                        //_TotalBreakMnt = balemp.GetTOTALMINFactorywiseTimeSchedulebyFACTORYNAME("GetTOTALMINFactorywiseTimeSchedulebyFACTORYNAME", Convert.ToString(Convert.ToDateTime(dtLast.Rows[0][0]).ToString("HH:MM")));

                                        //balemp.UpdateCheckTotalbreakTime("UpdateCheckTotalbreakTime", Convert.ToInt32(dtemployee.Rows[i1][0].ToString()), _From, Convert.ToDateTime(dtLast.Rows[0][0].ToString()), _TotalBreakMnt);

                                        balemp.UpdateCheckInTimeOutTime("UpdateCheckInTimeOutTime", 900, _From, Convert.ToDateTime(_dtfirstime), Convert.ToDateTime(dtLast.Rows[0][0].ToString()), Convert.ToDecimal(_WorkingHours), Common.factoryid);
                                        //sp:UpdateCheckInTimeFirst

                                        if (dt.Rows.Count > (i + 1))
                                        {
                                            string _Para1 = Convert.ToString(dt.Rows[i]["checkinouttime"].ToString());
                                            string _Para2 = Convert.ToString(dt.Rows[i + 1]["checkinouttime"].ToString());

                                            i = i + 1;

                                            DataTable dtminut = new DataTable();
                                            dtminut = balemp.GetMinutbetweenTwoParaMeter1("GetMinutbetweenTwoParaMeter", Convert.ToDateTime(_Para1), Convert.ToDateTime(_Para2));

                                            if (dtminut.Rows.Count > 0)
                                            {
                                                if (dtminut.Rows[0][0].ToString() != "")
                                                {
                                                    _TTlMinut = _TTlMinut + Convert.ToInt32(dtminut.Rows[0][0].ToString());
                                                }
                                            }
                                        }
                                    }
                                    balemp.UpdateTotalMinutbyEmpID1("UpdateTotalMinutbyEmpID", Convert.ToInt32(dtemployee.Rows[i1][0].ToString()), _TTlMinut, _SalaryDate.Month.ToString(), _SalaryDate.Year.ToString(), Common.UserID, _From, _SalaryDate.Day.ToString(), Common.factoryid);
                                }
                            }
                        }
                    }
                    
                }
            }
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE balemp = new HR_BAL_ADD_EMPLOYEE();
            DataTable dt = new DataTable(); // won't compile

            foreach (DataGridViewRow dr1 in gvsizebreakdown.Rows)
            {
                Common.factoryid = Convert.ToInt32(1);
                DateTime _SalaryDate = DateTime.Now;
                string _From = string.Empty;

                int day = 0;
                day = Convert.ToInt32(dr1.Cells[1].Value.ToString());
                for (int j = 01; j <= day; j++)
                {
                    string date = string.Empty;
                    date = "01" + '/' + "01" + '/' + "2016";
                    _SalaryDate = Convert.ToDateTime(Convert.ToDateTime(date));
                    balemp.InsertPayroll("InsertPayroll", Convert.ToInt32(dr1.Cells[0].Value.ToString()), Convert.ToDateTime(_SalaryDate), Common.factoryid);
                }
            }
        }
        private void deletedrowsselected()
        {
            if (this.gvsizebreakdown.SelectedRows.Count > 0)
            {
                gvsizebreakdown.Rows.RemoveAt(this.gvsizebreakdown.SelectedRows[0].Index);
            }
        }

        private void gvsizebreakdown_KeyDown(object sender, KeyEventArgs e)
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
                            gvsizebreakdown.Rows.Add();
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
