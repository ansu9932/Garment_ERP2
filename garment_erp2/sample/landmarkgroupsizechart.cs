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
    public partial class landmarkgroupsizechart : Form
    {
        public landmarkgroupsizechart()
        {
            InitializeComponent();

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
                            cell.Value = cbValue[rowKey][cellKey];
                    }
                    iColIndex++;
                }
                iRowIndex++;
            }

            foreach (DataGridViewRow dr in gvsizebreakdown.Rows)
            {
                Int32 val1 = 0;
                Int32 val2 = 0;
                Int32 val3 = 0;
                Int32 val4 = 0;
                Int32 val5 = 0;
                Int32 val6 = 0;

                if (dr.Cells[0].Value.ToString().Trim() != null)
                {
                    val1 = Convert.ToInt32(dr.Cells[0].Value.ToString().Trim());
                }
                else
                {
                    val1 = 0;
                }
                if (dr.Cells[1].Value.ToString().Trim() != null)
                {
                    val2 = Convert.ToInt32(dr.Cells[1].Value.ToString().Trim());
                }
                else
                {
                    val2 = 0;
                }
                if (dr.Cells[2].Value.ToString().Trim() != null)
                {
                    val3 = Convert.ToInt32(dr.Cells[2].Value.ToString().Trim());
                }
                else
                {
                    val3 = 0;
                }
                if (dr.Cells[3].Value.ToString().Trim() != null)
                {
                    val4 = Convert.ToInt32(dr.Cells[3].Value.ToString().Trim());
                }
                else
                {
                    val4 = 0;
                }

                if (dr.Cells[4].Value.ToString().Trim() != null)
                {
                    val5 = Convert.ToInt32(dr.Cells[4].Value.ToString().Trim());
                }
                else
                {
                    val5 = 0;
                }

                if (dr.Cells[5].Value.ToString().Trim() != "null")
                {
                    val6 = Convert.ToInt32(dr.Cells[5].Value.ToString().Trim());
                }
                else
                {
                    val6 = 0;
                }


                //if (val1 != 0 && val2 != 0 && val3 != 0 && val4 != 0 && val5 != 0 && val6 != 0)
                //{

                Int32 _SUMVAL = 0;
                Int32 _orderqty = 0;
                _SUMVAL = Convert.ToInt32(val1) + Convert.ToInt32(val2) + Convert.ToInt32(val3) + Convert.ToInt32(val4) + Convert.ToInt32(val5) + Convert.ToInt32(val6);
                _orderqty = Convert.ToInt32(dr.Cells["orderqty"].Value);

                if (_SUMVAL == _orderqty)
                {

                    //gvsizebreakdown.RowsDefaultCellStyle.BackColor = System.Drawing.Color.Green;
                    dr.DefaultCellStyle.BackColor = System.Drawing.Color.Green;
                }
                else
                {
                    dr.DefaultCellStyle.BackColor = System.Drawing.Color.Red;
                    //gvsizebreakdown.RowsDefaultCellStyle.BackColor = System.Drawing.Color.Red;
                }
                //}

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
            foreach (DataGridViewCell dgvCell in gvsizebreakdown.SelectedCells)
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

        private void txtposizebreakdown_KeyDown(object sender, KeyEventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (e.KeyCode == Keys.Enter)
            {
                gvsizebreakdown.DataSource = null;
                var getpono = (from x in context.hitwisesizechartdetails
                               where x.pono == txtposizebreakdown.Text.Trim().ToUpper()
                               select new
                               {
                                   x.sizeid,
                                   x.hitid,
                                   x.size,
                                   x.orderqty,
                                   x.cutqty,
                               }).ToList();
                if (getpono.Count() > 0)
                {

                    gvsizebreakdown.ColumnCount = 20;
                    gvsizebreakdown.DataSource = getpono;
                    gvsizebreakdown.Columns["sizeid"].Visible = false;
                    gvsizebreakdown.Columns["hitid"].Visible = true;

                    var getlocation = (from x in context.landmarklocationlists
                                       where x.type == "ICONIC"
                                       select x).ToList();
                    if (getlocation.Count() > 0)
                    {
                        for (int j = 0; j < getlocation.Count(); j++)
                        {
                            gvsizebreakdown.Columns[j].HeaderText = getlocation[j].locationname;
                            //gvsizebreakdown.Columns[j].HeaderText = "IKQA";
                            //gvsizebreakdown.Columns[j].HeaderText = "IKKW";
                            //gvsizebreakdown.Columns[j].HeaderText = "IKRY";
                            //gvsizebreakdown.Columns[j].HeaderText = "IKJE";
                            //gvsizebreakdown.Columns[j].HeaderText = "IKDM";
                        }
                    }
                }
                else
                {
                    MessageBox.Show(txtposizebreakdown.Text + "size break down not found!");
                    txtposizebreakdown.Focus();
                }
            }
        }

        private void gvsizebreakdown_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            int num1;
            int num2;

            object val1 = gvsizebreakdown.Rows[e.RowIndex].Cells[0].Value;
            object val2 = gvsizebreakdown.Rows[e.RowIndex].Cells[1].Value;
            object val3 = gvsizebreakdown.Rows[e.RowIndex].Cells[2].Value;
            object val4 = gvsizebreakdown.Rows[e.RowIndex].Cells[3].Value;
            object val5 = gvsizebreakdown.Rows[e.RowIndex].Cells[4].Value;
            object val6 = gvsizebreakdown.Rows[e.RowIndex].Cells[5].Value;

            object val11 = gvsizebreakdown.Rows[e.RowIndex].Cells[6].Value;
            object val21 = gvsizebreakdown.Rows[e.RowIndex].Cells[7].Value;
            object val31 = gvsizebreakdown.Rows[e.RowIndex].Cells[8].Value;
            object val41 = gvsizebreakdown.Rows[e.RowIndex].Cells[9].Value;
            object val51 = gvsizebreakdown.Rows[e.RowIndex].Cells[10].Value;
            object val61 = gvsizebreakdown.Rows[e.RowIndex].Cells[11].Value;

            object val111 = gvsizebreakdown.Rows[e.RowIndex].Cells[12].Value;
            object val211 = gvsizebreakdown.Rows[e.RowIndex].Cells[13].Value;
            object val311 = gvsizebreakdown.Rows[e.RowIndex].Cells[14].Value;
            object val411 = gvsizebreakdown.Rows[e.RowIndex].Cells[15].Value;
            object val511 = gvsizebreakdown.Rows[e.RowIndex].Cells[16].Value;
            object val611 = gvsizebreakdown.Rows[e.RowIndex].Cells[17].Value;

            object val515 = gvsizebreakdown.Rows[e.RowIndex].Cells[18].Value;
            object val616 = gvsizebreakdown.Rows[e.RowIndex].Cells[19].Value;

            if (val1 != null && val2 != null && val3 != null && val4 != null && val5 != null && val6 != null && val11 != null && val21 != null && val31 != null && val41 != null && val51 != null && val61 != null && val111 != null && val211 != null && val311 != null && val411 != null && val511 != null && val611 != null && val515 != null && val616 != null)
            {
                Int32 _SUMVAL = 0;
                Int32 _orderqty = 0;

                _SUMVAL = Convert.ToInt32(val1) + Convert.ToInt32(val2) + Convert.ToInt32(val3) + Convert.ToInt32(val4) + Convert.ToInt32(val5) + Convert.ToInt32(val6) + Convert.ToInt32(val11) + Convert.ToInt32(val21) + Convert.ToInt32(val31) + Convert.ToInt32(val41) + Convert.ToInt32(val51) + Convert.ToInt32(val61) + Convert.ToInt32(val111) + Convert.ToInt32(val211) + Convert.ToInt32(val311) + Convert.ToInt32(val411) + Convert.ToInt32(val511) + Convert.ToInt32(val611) + Convert.ToInt32(val515) + Convert.ToInt32(val616);
                _orderqty = Convert.ToInt32(gvsizebreakdown.Rows[e.RowIndex].Cells["orderqty"].Value);

                if (_SUMVAL == _orderqty)
                {

                    //gvsizebreakdown.RowsDefaultCellStyle.BackColor = System.Drawing.Color.Green;
                    gvsizebreakdown.Rows[e.RowIndex].DefaultCellStyle.BackColor = System.Drawing.Color.Green;
                }
                else
                {
                    gvsizebreakdown.Rows[e.RowIndex].DefaultCellStyle.BackColor = System.Drawing.Color.Red;
                    //gvsizebreakdown.RowsDefaultCellStyle.BackColor = System.Drawing.Color.Red;
                }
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

        private void deletedrowsselected()
        {
            if (this.gvsizebreakdown.SelectedRows.Count > 0)
            {
                gvsizebreakdown.Rows.RemoveAt(this.gvsizebreakdown.SelectedRows[0].Index);
            }
        }

        private void gvsizebreakdown_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void gvsizebreakdown_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void gvsizebreakdown_KeyPress(object sender, KeyPressEventArgs e)
        {
            gvsizebreakdown.CellEndEdit += new DataGridViewCellEventHandler(gvsizebreakdown_CellEndEdit);
        }

        private void gvsizebreakdown_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void gvsizebreakdown_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {

        }
        private void landmarkgroupsizechart_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //ICONIC UPDATE
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            Int32 _sizeid = 0;
            Int32 _hitid = 0;
            Int32 cnt = 0;

            //break;

            //cnt = gvsizebreakdown.Rows.Count;

            for (int m = 0; m < gvsizebreakdown.Rows.Count; m++)
            {
                _sizeid = Convert.ToInt32(gvsizebreakdown["sizeid", m].Value);
                //_sizeid = Convert.ToInt32(dr1.Cells["sizeid"].Value);
                _hitid = Convert.ToInt32(gvsizebreakdown["hitid", m].Value);

                var getlocation = (from x in context.landmarklocationlists
                                   where x.type == "ICONIC"
                                   select x).ToList();
                if (getlocation.Count() > 0)
                {
                    for (int j = 0; j < getlocation.Count(); j++)
                    {

                        string _location = getlocation[j].locationname.Trim().ToString();
                        Int32 _qty = Convert.ToInt32(gvsizebreakdown[j, m].Value);

                        App_Code.landmarksizebreakdownqty l = new garment_erp2.App_Code.landmarksizebreakdownqty()
                        {
                            hitid = Convert.ToInt32(_hitid),
                            locationid = getlocation[j].locationid,
                            qty = Convert.ToInt32(_qty),
                            sizeid = Convert.ToInt32(_sizeid),
                            pono = Convert.ToInt32(txtposizebreakdown.Text),

                        };
                        context.landmarksizebreakdownqties.InsertOnSubmit(l);
                        context.SubmitChanges();

                    }
                }
                //cnt--;


            }
            MessageBox.Show("SIZE SHEET UPDATED SUCCESSFULLY");
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

    }
}
