using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.sample
{
    public partial class ADDCUTTINGREPORT : Form
    {
        public ADDCUTTINGREPORT()
        {
            InitializeComponent();
        }

        private void GVTOPMANDROP_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            DataTable merg = new DataTable();
            int i = 0;

            //dt = bal.IU_bomlist("mainsizebreakdownsheet", Convert.ToInt32(txttopmansizepono.Text.Trim().ToUpper()));

            Int32 _hitd = 0;

            foreach (DataGridViewRow rw1 in GVTOPMANDROP.Rows)
            {
                if (Convert.ToBoolean(rw1.Cells[0].Value) == true)
                {

                    i = i + 1;
                    _hitd = Convert.ToInt32(rw1.Cells["hitid"].Value.ToString());

                    var chkcuttingupdate = (from x in context.partywisecuttingdetails
                                            where x.hitid == _hitd
                                            select x).ToList();
                    if (chkcuttingupdate.Count() > 0)
                    {
                        MessageBox.Show("CUTTING REPORT ALREADY UPDATED");
                        _hitd = 0;
                        break;
                    }
                }
            }
            if (i == 1)
            {
                foreach (DataGridViewRow rw in GVTOPMANDROP.Rows)
                {
                    if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                    {
                        dt = bal.IU_cuttingdept("GETCUTTINGMAKER1", Convert.ToInt32(_hitd));
                        //merg.Merge(dt);
                        if (dt.Rows.Count == 0)
                        {
                            dt = bal.IU_cuttingdept("GETCUTTINGMAKER2", Convert.ToInt32(_hitd));
                        }

                        dataGridView1.DataSource = dt;


                    }

                }
            }
            else
            {
                MessageBox.Show("please select any one item");

            }
        }

        private void btnsearchtopmanpo_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            GVTOPMANDROP.DataSource = null;
            dt = null;
            GVTOPMANDROP.DataSource = null;
            GVTOPMANDROP.DataSource = null;
            dt = bal.IU_bomlist("powisehitqty", Convert.ToInt32(txtcuttingpo.Text.Trim().ToUpper()));


            if (dt.Rows.Count > 0)
            {
                GVTOPMANDROP.DataSource = dt;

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
        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = dataGridView1.GetClipboardContent();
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

        private void btnupdate_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            foreach (DataGridViewRow rw in dataGridView1.Rows)
            {
                App_Code.partywisecuttingdetail p = new garment_erp2.App_Code.partywisecuttingdetail()
                {
                    pono = txtcuttingpo.Text.Trim(),
                    color = rw.Cells["color"].Value.ToString(),
                    hitid = Convert.ToInt32(rw.Cells["hitid"].Value),
                    sizeid = Convert.ToInt32(rw.Cells["id"].Value),
                    totalcutqty = Convert.ToInt32(rw.Cells["Total Cut_qty"].Value),
                    totalbalanceqty = Convert.ToInt32(rw.Cells["Total Cut_qty"].Value),
                    datetime = DateTime.Now,
                    size = (rw.Cells["size"].Value.ToString().Trim()),
                    username = Common.Username1,
                };
                context.partywisecuttingdetails.InsertOnSubmit(p);
                context.SubmitChanges();
            }
            MessageBox.Show("CUTTING UPDATED");
            //foreach (DataGridViewRow dr in gvsizebreakdown.Rows)
            //{

            //    if (radioButton1.Checked == true)
            //    {

            //        string[] waist = dr.Cells[0].Value.ToString().Trim().Split('/');
            //        _W = Convert.ToInt32(waist[0].Trim().ToString());
            //        _I = Convert.ToInt32(waist[1].Trim().ToString());


            //    }

            //    size = dr.Cells[0].Value.ToString();

            //    //Int32 waist = Convert.ToInt32(waist[0].ToString().Trim());
            //    //Int32 INSEAM = Convert.ToInt32(waist[1].ToString().Trim());


            //    _oqty = Convert.ToInt32(dr.Cells[1].Value.ToString());
            //    _cqty = Convert.ToDecimal(dr.Cells[1].Value.ToString()) * Convert.ToDecimal(_excess);
            //    _fcqty = Convert.ToInt32(decimal.Round(_cqty, 2));
            //    //gvpowiseqty


            //}
        }

        private void GVTOPMANDROP_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (GVTOPMANDROP.IsCurrentCellDirty)
            {
                GVTOPMANDROP.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void txtcuttingpo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearchtopmanpo.PerformClick();

            }
        }
    }
}
