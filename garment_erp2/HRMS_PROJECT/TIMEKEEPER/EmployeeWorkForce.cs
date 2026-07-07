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
    public partial class EmployeeWorkForce : Form
    {
        public EmployeeWorkForce()
        {
            InitializeComponent();
            gvAttendance.ColumnCount = 1;
            gvAttendance.Columns[0].HeaderText = "EMPID";

        }
        private void Bind_Grid_Country()
        {
            HR_BAL_ADD_MASTER balmaster = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = balmaster.GetDataListOnly("getcountrylist");
            if (dt.Rows.Count > 0)
            {
                ddlCountryList.DataSource = dt;
                ddlCountryList.DisplayMember = "countryname";
                ddlCountryList.ValueMember = "countryid";

            }


        }
        private void EmployeeWorkForce_Load(object sender, EventArgs e)
        {
            Bind_Grid_Country();
            bind_MainCategory(); bind_Designationbycid(); bind_Section();
        }
        private void bind_MainCategory()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetCategroyWiseDesignation("GetCategroyWiseDesignation");
            if (dt.Rows.Count > 0)
            {
                ddlMainLocation.DataSource = dt;
                ddlMainLocation.DisplayMember = "Categoryname";
                ddlMainLocation.ValueMember = "cid";

            }
        }
        private void GetDesignationwiseOperationlistbyid()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetCategroyWiseDesignation("GetDesignationwiseOperationlist");
            if (dt.Rows.Count > 0)
            {
                ddloperation.DataSource = dt;
                ddloperation.DisplayMember = "Operation Name";
                ddloperation.ValueMember = "opid";
                bind_Section();
            }
        }
        private void bind_Section()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetCategroyWiseDesignation("getsection");
            if (dt.Rows.Count > 0)
            {
                ddlsection.DataSource = dt;
                ddlsection.DisplayMember = "sectionname";
                ddlsection.ValueMember = "sectionid";
            }
           
            //HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            //DataTable dt = new DataTable();
            //dt = bal.GetDesignationListbycid("GetDesignationListbycid", Convert.ToInt32(ddlMainLocation.SelectedValue.ToString()));
            //if (dt.Rows.Count > 0)
            //{
            //    ddlsublocation.DataSource = dt;
            //    ddlsublocation.DisplayMember = "DesignationName";
            //    ddlsublocation.ValueMember = "desid";

            //}
        }
        private void bind_Designationbycid()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetDesignationListbycid("GetDesignationListbycid", Convert.ToInt32(ddlMainLocation.SelectedValue.ToString()));
            if (dt.Rows.Count > 0)
            {
                ddlsublocation.DataSource = dt;
                ddlsublocation.DisplayMember = "DesignationName";
                ddlsublocation.ValueMember = "desid";

            }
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

        private void ddlMainLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ddlMainLocation.SelectedValue.ToString() != "System.Data.DataRowView")
            {
                bind_Designationbycid();
            }
        }

        private void btnSublocation_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            foreach (DataGridViewRow dr in gvAttendance.Rows)
            {
                bal.UpdateDesignationwithopid("UpdateDesignationwithopid", (Convert.ToInt32(dr.Cells[0].Value.ToString())), Convert.ToInt32(ddlsublocation.SelectedValue.ToString()), Convert.ToInt32(ddloperation.SelectedValue.ToString()), Common.factoryid, Convert.ToInt32(ddlsection.SelectedValue.ToString()));
            }
            MessageBox.Show("Data Update Successfully...!");


        }

        private void ddlsublocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetDesignationwiseOperationlistbyid();
            //if (ddlsublocation.SelectedValue.ToString() != "System.Data.DataRowView")
            //{
            //    GetDesignationwiseOperationlistbyid();
            //}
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
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            foreach (DataGridViewRow dr in gvAttendance.Rows)
            {
                bal.UpdateCountrybyempid("UpdateCountrybyempid", (Convert.ToInt32(dr.Cells[0].Value.ToString())), Convert.ToInt32(ddlCountryList.SelectedValue.ToString()), Common.factoryid);
            }
            MessageBox.Show("Data Update Successfully...!");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            foreach (DataGridViewRow dr in gvAttendance.Rows)
            {
                bal.UpdategENDERbyempid("UpdategENDERbyempid", (Convert.ToInt32(dr.Cells[0].Value.ToString())), "MALE", Common.factoryid);
            }
            MessageBox.Show("Data Update Successfully...!");


        }

        private void button3_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            foreach (DataGridViewRow dr in gvAttendance.Rows)
            {
                bal.UpdategENDERbyempid("UpdategENDERbyempid", (Convert.ToInt32(dr.Cells[0].Value.ToString())), "FEMALE", Common.factoryid);
            }
            MessageBox.Show("Data Update Successfully...!");


        }

        private void button4_Click(object sender, EventArgs e)
        {
            HR_BAL_ADD_EMPLOYEE bal = new HR_BAL_ADD_EMPLOYEE();
            foreach (DataGridViewRow dr in gvAttendance.Rows)
            {
                bal.UpdateDesignationwithopid1ONLY("UpdateDesignationwithopid1ONLY", (Convert.ToInt32(dr.Cells[0].Value.ToString())),Convert.ToInt32(ddloperation.SelectedValue.ToString()),Convert.ToInt32(ddlsection.SelectedValue.ToString()));
            }
            MessageBox.Show("Data Update Successfully...!");

        }
    }
}
