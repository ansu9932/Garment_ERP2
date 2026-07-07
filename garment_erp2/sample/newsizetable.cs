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
    public partial class newsizetable : Form
    {
        public newsizetable()
        {
            InitializeComponent();
        }

        private void btnallocationrowandcoloumns_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();

            gvsizechart.DataSource = null;
            gvsizechart.Rows.Clear();


            string[] waist = txtcolumns.Text.Split(',');
            string[] length = txtinputrow.Text.Split(',');

            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            dc1 = new DataColumn("SIZE", typeof(string));
            dt.Columns.Add(dc1);
            for (int j = 0; j < waist.Count(); j++)
            {
                dc2 = new DataColumn(waist[j].ToString().Trim(), typeof(string));
                dt.Columns.Add(dc2);
                gvsizechart.DataSource = dt;
            }
            dc3 = new DataColumn("TOTAL", typeof(string));
            dt.Columns.Add(dc3);

            for (int g = 0; g < length.Count(); g++)
            {
                DataRow dr = dt.NewRow();
                dr[0] = length[g].ToString();
                dt.Rows.Add(dr);

            }
            gvsizechart.DataSource = dt;
            Common.gridcolor1(gvsizechart);

        }

        private void gvsizechart_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {


        }
        private void newsizetable_Load(object sender, EventArgs e)
        {

        }

        private void btnallocation_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //DataTable DT=new DataTable ();
            //DT = GetContentAsDataTable(false);

            //DataTable dt = (DataTable)gvsizebreakdown.DataSource;
            string size = string.Empty;
            Int32 _oqty = 0;
            Int32 _fcqty = 0;
            decimal _cqty = decimal.Zero;
            decimal _excess = decimal.Zero;
            _excess = (100 + Convert.ToDecimal(txtexcess.Text)) / 100;
            _excess = decimal.Round(_excess, 2);
            string pono = string.Empty;
            Int32 hitid = 0;
            decimal _blqty = decimal.Zero;
            decimal _Oqty = decimal.Zero;
            decimal _Siqtyqty = decimal.Zero;

            foreach (DataGridViewRow dr1 in gvbookingdetails.Rows)
            {
                if (dr1.Cells[0].Value != null)
                {
                    pono = dr1.Cells["pono"].Value.ToString();
                    hitid = Convert.ToInt32(dr1.Cells["hitid"].Value.ToString());
                    _Oqty = Convert.ToDecimal(dr1.Cells["qty"].Value.ToString());

                }
            }
            foreach (DataGridViewCell dr2 in gvsizechart.SelectedCells)
            {

                    _Siqtyqty += Convert.ToDecimal( gvsizechart.Rows[dr2.RowIndex].Cells[dr2.ColumnIndex].Value.ToString());
                

            }
            if (_Siqtyqty == _Oqty)
            {
                var chkhitid = (from x in context.hitwisesizechartdetails
                                where x.hitid == hitid
                                select x).ToList();
                if (chkhitid.Count() > 0)
                {
                    MessageBox.Show("SIZE BREAK DOWN already updated selected item", "SIZE BREAK DOWN", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
                else
                {
                    if (checkBox1.Checked == true)
                    {
                        Int32 _W = 0;
                        Int32 _I = 0;
                        foreach (DataGridViewCell dr in gvsizechart.SelectedCells)
                        {
                            string _INSEAM = gvsizechart["SIZE", dr.RowIndex].Value.ToString();
                            string _WAIST = (gvsizechart.Columns[dr.ColumnIndex].HeaderText.Trim());
                            string CELL_VAL = gvsizechart.Rows[dr.RowIndex].Cells[dr.ColumnIndex].Value.ToString();

                            if (radioButton1.Checked == true)
                            {

                                //string[] waist = dr.Cells[0].Value.ToString().Trim().Split('/');
                                _W = Convert.ToInt32(_WAIST);
                                _I = Convert.ToInt32(_INSEAM);


                            }

                            //size = dr.Cells[0].Value.ToString();

                            //Int32 waist = Convert.ToInt32(waist[0].ToString().Trim());
                            //Int32 INSEAM = Convert.ToInt32(waist[1].ToString().Trim());


                            _oqty = Convert.ToInt32(CELL_VAL);
                            _cqty = Convert.ToDecimal(CELL_VAL) * Convert.ToDecimal(_excess);
                            _fcqty = Convert.ToInt32(decimal.Round(_cqty, 2));
                            //gvpowiseqty

                            App_Code.hitwisesizechartdetail h = new garment_erp2.App_Code.hitwisesizechartdetail()
                            {
                                username = Common.Username1,
                                barcode = null,
                                cutqty = _fcqty,
                                excess = Convert.ToInt32(txtexcess.Text),
                                isactive = true,
                                orderqty = _oqty,
                                hitid = hitid,
                                waist = _W.ToString(),
                                inseam = _I.ToString(),
                                pono = pono,
                                regid = Common.UserID,
                                size = _WAIST + _INSEAM,
                                balanceqty = _fcqty,
                                markerid = 0,
                                markerstatus = "PENDING",
                                size_inch = "0",

                            };
                            context.hitwisesizechartdetails.InsertOnSubmit(h);
                            context.SubmitChanges();

                            //MessageBox.Show("ORDER QTY:  " + _oqty.ToString() + "      CUT QTY: " + _fcqty.ToString());
                        }
                    }
                    else
                    {
                        Int32 _W = 0;
                        Int32 _I = 0;
                        foreach (DataGridViewCell dr in gvsizechart.SelectedCells)
                        {
                            string _INSEAM = gvsizechart["SIZE", dr.RowIndex].Value.ToString();
                            string _WAIST = (gvsizechart.Columns[dr.ColumnIndex].HeaderText.Trim());
                            string CELL_VAL = gvsizechart.Rows[dr.RowIndex].Cells[dr.ColumnIndex].Value.ToString();


                            //size = dr.Cells[0].Value.ToString();

                            //Int32 waist = Convert.ToInt32(waist[0].ToString().Trim());
                            //Int32 INSEAM = Convert.ToInt32(waist[1].ToString().Trim());


                            _oqty = Convert.ToInt32(CELL_VAL);
                            _cqty = Convert.ToDecimal(CELL_VAL) * Convert.ToDecimal(_excess);
                            _fcqty = Convert.ToInt32(decimal.Round(_cqty, 2));
                            //gvpowiseqty

                            App_Code.hitwisesizechartdetail h = new garment_erp2.App_Code.hitwisesizechartdetail()
                            {
                                username = Common.Username1,
                                barcode = null,
                                cutqty = _fcqty,
                                excess = Convert.ToInt32(txtexcess.Text),
                                isactive = true,
                                orderqty = _oqty,
                                hitid = hitid,
                                waist = Convert.ToString(_WAIST),
                                //inseam = Convert.ToInt32(_INSEAM),
                                pono = pono,
                                regid = Common.UserID,
                                size = _WAIST.Trim().ToUpper() + _INSEAM.Trim().ToUpper(),
                                balanceqty = _fcqty,
                                markerid = 0,
                                markerstatus = "PENDING",
                                size_inch = "0",

                            };
                            context.hitwisesizechartdetails.InsertOnSubmit(h);
                            context.SubmitChanges();

                            //MessageBox.Show("ORDER QTY:  " + _oqty.ToString() + "      CUT QTY: " + _fcqty.ToString());
                        }
                    }

                    gvpowiseqty.DataSource = null;

                    var getpono = (from x in context.hitwisesizechartdetails
                                   where x.pono == pono.ToUpper()
                                   select x).ToList();
                    gvpowiseqty.DataSource = getpono;
                    Common.gridcolor1(gvpowiseqty);
                    MessageBox.Show(pono + " PO NUMBER   SIZE BREAK DOWN ALLOCATED");
                    BAL_booking bal = new BAL_booking();
                    DataTable dt = new DataTable();
                    if (txtbookno.Text != "")
                    {
                        dt = bal.IU_fabricdetails_hit("GETPODETAILSBYBOOKNO", (txtbookno.Text), Common.UserID);
                        if (dt.Rows.Count > 0)
                        {
                            gvbookingdetails.DataSource = null;
                            gvbookingdetails.DataSource = dt;
                            //gvbookingdetails.Columns["orderqty"].ReadOnly = false;
                            Common.gridcolor1(gvbookingdetails);

                        }
                        else
                        {
                            MessageBox.Show("DETAILS NOT FOUND!");
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("orderqty and size break down qty are miss matched..");
            }
        }

        private void gvbookingdetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvbookingdetails.IsCurrentCellDirty)
            {
                gvbookingdetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void txtbookno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                if (txtbookno.Text != "")
                {
                    dt = bal.IU_fabricdetails_hit("GETPODETAILSBYBOOKNO", (txtbookno.Text), Common.UserID);
                    if (dt.Rows.Count > 0)
                    {
                        gvbookingdetails.DataSource = null;
                        gvbookingdetails.DataSource = dt;
                        //gvbookingdetails.Columns["orderqty"].ReadOnly = false;
                        Common.gridcolor1(gvbookingdetails);

                    }
                    else
                    {
                        MessageBox.Show("DETAILS NOT FOUND!");
                    }
                }
            }
        }

        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (e.KeyCode == Keys.Enter)
            {
                gvpowiseqty.DataSource = null;
                var getpono = (from x in context.hitwisesizechartdetails
                               where x.pono == txtposizebreakdown.Text.Trim().ToUpper()
                               select x).ToList();
                if (getpono.Count() > 0)
                {
                    gvpowiseqty.DataSource = getpono;
                    Common.gridcolor1(gvpowiseqty);
                }
                else
                {
                    MessageBox.Show(txtposizebreakdown.Text + " Size Break Down Not Found!");
                    txtposizebreakdown.Focus();
                }
            }
        }

        private void gvbookingdetails_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvpowiseqty_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = gvsizechart.GetClipboardContent();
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
            if (gvsizechart.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(gvsizechart);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= gvsizechart.Columns.Count - 1 && iRowIndex <= gvsizechart.Rows.Count - 1)
                    {
                        DataGridViewCell cell = gvsizechart[iColIndex, iRowIndex];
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
        private void gvsizechart_KeyDown(object sender, KeyEventArgs e)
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
