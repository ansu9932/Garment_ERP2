using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.Production_DashBoard
{
    public partial class ProductionOperationTargetQtyConfirmation : Form
    {
        public ProductionOperationTargetQtyConfirmation()
        {
            InitializeComponent();
        }
        public bool CHECKPOOPERATIONCREATEORNO()
        {
            bool flage = false;
            bal_add_employee balemp = new bal_add_employee();
            BO_ADD_pcsrate objrate = new BO_ADD_pcsrate();
            DataTable dt = new DataTable();
            dt = balemp.checkpooperationcreateorno("checkpooperationcreateorno111", Convert.ToInt32(txtpono.Text.Trim()));
            if (dt.Rows.Count <= 0) { flage = true; }
            return flage;
        }
        public void BIND_SELECTEDPOOPERATIONLIST(Int32 _PONO)
        {
            bal_add_employee balemp = new bal_add_employee();
            BO_ADD_pcsrate objrate = new BO_ADD_pcsrate();
            DataTable dtlist = new DataTable();
            gvoperationwiserate.DataSource = dtlist;
            dtlist = balemp.Getoperationlistbypono("Getoperationlistbypono111", _PONO);
            if (dtlist.Rows.Count > 0)
            {
                gvoperationwiserate.DataSource = dtlist;
                Common.gridcolor2(gvoperationwiserate);
                gvoperationwiserate.Columns[0].Visible = false;
            }


        }
        private void btncreate_Click(object sender, EventArgs e)
        {
            if (CHECKPOOPERATIONCREATEORNO().Equals(true))
            {
                for (Int32 i = 1; i <= Convert.ToInt32(txtoperation.Text.Trim()); i++)
                {
                    bal_add_employee balemp = new bal_add_employee();
                    BO_ADD_pcsrate objrate = new BO_ADD_pcsrate();
                    objrate.Opno = i;
                    objrate.Pono = Convert.ToInt32(txtpono.Text.Trim().ToUpper());
                    objrate.Isactive = true;
                    objrate.Regid = Common.UserID;
                    objrate.Datetime = DateTime.Now;
                    objrate.Lastupdatedate = DateTime.Now;
                    objrate.Operationname = "-";
                    objrate.Factoryid = Common.factoryid;
                    objrate.Targetqty = 0;

                    try
                    {
                        balemp.InsertOperationwiseTargetQty("InsertOperationwiseTargetQty", objrate);


                    }
                    catch (Exception exp) { MessageBox.Show(exp.Message); }

                }
                BIND_SELECTEDPOOPERATIONLIST(Convert.ToInt32(txtpono.Text.Trim()));
                MessageBox.Show(txtpono.Text.Trim() + " PO NO OPERATION CREATED...!");

            }
            else
            {
                MessageBox.Show(txtpono.Text + "    Already Operation Allocated...!");
            }
        }

        private void btnupdaterate_Click(object sender, EventArgs e)
        {
            //update rate 

            DataTable dt = new DataTable();
            //if (CheckValidation_price().Equals(true))
            //{
            if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1 + ", Are You  Sure  Rate Is Correct Mention.... ?", "RATE RECORDS?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {


                foreach (DataGridViewRow dr in gvoperationwiserate.Rows)
                {
                    bal_add_employee balemp = new bal_add_employee();

                    DataTable CheckPoint = new DataTable();

                    decimal _RATE = decimal.Zero;

                    Int32 _productionid = Convert.ToInt32(dr.Cells["id"].Value.ToString());

                    CheckPoint = balemp.checkREQUIREDAUTHORIZATION1("checkREQUIREDAUTHORIZATION11111", Convert.ToInt32(_productionid));
                    if (CheckPoint.Rows.Count > 0)
                    {

                        _RATE = Convert.ToDecimal(dr.Cells["targetqty"].Value.ToString());
                        string _operationname = string.Empty;
                        _operationname = Convert.ToString(dr.Cells["operationname"].Value.ToString()).ToUpper();

                        balemp.Updateoperationlistbypono("Updateoperationlistbypono111", _RATE, _productionid, _operationname);

                        balemp.REQUIREDAUTHORIZATION("REQUIREDAUTHORIZATION1111", _productionid);

                        // balemp.REQUIREDAUTHORIZATIONNYAPPROVED("REQUIREDAUTHORIZATIONNYAPPROVED", Common.username1, _productionid);
                    }
                }
                BIND_SELECTEDPOOPERATIONLIST(Convert.ToInt32(txtpono.Text.Trim()));
                //}
                MessageBox.Show("Data Update Successfully");
                //}
                //else { MessageBox.Show(txtpono.Text + " RATE ALREADY CONFIRMED ...! "); txtpono.Focus(); }
            }
        }

        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            txtcutqty.Text = "0";
            if (e.KeyCode == Keys.Enter)
            {
                bal_add_employee balemp = new bal_add_employee();
                DataTable dt = new DataTable();
                dt = balemp.gettotalcutqtybypono("gettotalcutqtybypono", Convert.ToInt32(txtpono.Text.Trim()));
                if (dt.Rows.Count > 0)
                {
                    txtcutqty.Text = dt.Rows[0][0].ToString();

                    DataTable dt1 = new DataTable();
                    dt1 = balemp.gettotalcutqtybypono("getetnoandbrandnamebypono", Convert.ToInt32(txtpono.Text.Trim()));
                    if (dt1.Rows.Count > 0)
                    {
                        TXTETNO.Text = dt1.Rows[0][0].ToString();
                        LBLBRANDNAME.Text = dt1.Rows[0][1].ToString();
                    }
                    txtoperation.Focus();
                    BIND_SELECTEDPOOPERATIONLIST(Convert.ToInt32(txtpono.Text.Trim()));
                }
            }
        }

        private void txtpono_TextChanged(object sender, EventArgs e)
        {

        }

        private void ProductionOperationTargetQtyConfirmation_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }
        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = gvoperationwiserate.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void PasteClipboardValue()
        {
            //Show Error if no cell is selected
            if (gvoperationwiserate.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(gvoperationwiserate);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= gvoperationwiserate.Columns.Count - 1 && iRowIndex <= gvoperationwiserate.Rows.Count - 1)
                    {
                        DataGridViewCell cell = gvoperationwiserate[iColIndex, iRowIndex];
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
        private void gvoperationwiserate_KeyDown(object sender, KeyEventArgs e)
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
