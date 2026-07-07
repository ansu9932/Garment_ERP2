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
    public partial class sizebreakdownallocationtostyle : Form
    {
        decimal sumNumbers1 = 0;

        public sizebreakdownallocationtostyle()
        {
            //gvpklist.ColumnCount = 13;

            InitializeComponent();
            gvsizebreakdown.ColumnCount = 2;
            gvsizebreakdown.Columns[0].HeaderText = "SIZE";
            gvsizebreakdown.Columns[1].HeaderText = "ORDERQTY";
        }

        private void sizebreakdownallocationtostyle_Load(object sender, EventArgs e)
        {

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

        private void gvsizebreakdown_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void AddColumnsProgrammatically(Int32 ColumnCount)
        {
            // I created these columns at function scope but if you want to access 
            // easily from other parts of your class, just move them to class scope.
            // E.g. Declare them outside of the function...
            DataGridViewTextBoxCell cell = new DataGridViewTextBoxCell();
            for (int i = 0; i < ColumnCount; i++)
            {
                gvsizebreakdown.Columns.Add(new DataGridViewColumn() { CellTemplate = cell, FillWeight = 1 });
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            //gvsizebreakdown.Rows.Clear();
            //gvsizebreakdown.Columns.Clear();
            //AddColumnsProgrammatically(Convert.ToInt32(txtcolumns.Text));
            //gvsizebreakdown.Rows.Add(Convert.ToInt32(txtinputrow.Text));
            //string[] a = Invno.Split('/');
            gvsizebreakdown.DataSource = null;
            gvsizebreakdown.Rows.Clear();

            if (txtinputrow.Text != "")
            {
                string[] waist = txtcolumns.Text.Split(',');
                string[] lenglenth = txtinputrow.Text.Split(',');
                for (int i = 0; i < lenglenth.Count(); i++)
                {
                    for (int j = 0; j < waist.Count(); j++)
                    {
                        string size = "";
                        if (rbtbackspace.Checked == true)
                        {


                            size = waist[j] + "/" + lenglenth[i].ToUpper();
                        }
                        else if (rbtspace.Checked == true)
                        {
                            size = waist[j] + "" + lenglenth[i].ToUpper();
                        }
                        //gvsizebreakdown.Columns.Add("size");
                        //gvsizebreakdown.Columns.Add("qty");
                        //gvsizebreakdown.Columns.Add("cutqty");
                        //gvsizebreakdown.Rows.Add(size);
                        gvsizebreakdown.Rows.Add(size);


                    }
                }
            }
            else
            {

                string[] waist = txtcolumns.Text.Split(',');
                //string[] lenglenth = txtinputrow.Text.Split(',');
                //for (int i = 0; i < lenglenth.Count(); i++)
                //{
                for (int j = 0; j < waist.Count(); j++)
                {
                    string size = "";
                    size = waist[j].ToUpper();
                    //gvsizebreakdown.Columns.Add("size");
                    //gvsizebreakdown.Columns.Add("qty");
                    //gvsizebreakdown.Columns.Add("cutqty");
                    //gvsizebreakdown.Rows.Add(size);
                    gvsizebreakdown.Rows.Add(size);


                }
                //}
            }
        }
        private void gvsizebreakdown_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            var grid = sender as DataGridView;
            var rowIdx = (e.RowIndex).ToString();

            var centerFormat = new StringFormat()
            {
                // right alignment might actually make more sense for numbers
                Alignment = StringAlignment.Center,
                LineAlignment = StringAlignment.Center
            };

            var headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height);
            e.Graphics.DrawString(rowIdx, this.Font, SystemBrushes.ControlText, headerBounds, centerFormat);
        }

        private void txtbookno_TextChanged(object sender, EventArgs e)
        {

        }

        private void gvsizebreakdown_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvsizebreakdown.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvsizebreakdown.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            lbltotalcal.Text = "Sum: " + sumNumbers.ToString();
            sumNumbers1 = sumNumbers;

        }
        static DataTable ConvertListToDataTable(List<string[]> list)
        {
            // New table.
            DataTable table = new DataTable();

            // Get max columns.
            int columns = 0;
            foreach (var array in list)
            {
                if (array.Length > columns)
                {
                    columns = array.Length;
                }
            }

            // Add columns.
            for (int i = 0; i < columns; i++)
            {
                table.Columns.Add();
            }

            // Add rows.
            foreach (var array in list)
            {
                table.Rows.Add(array);
            }

            return table;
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
            foreach (DataGridViewRow dr2 in gvsizebreakdown.Rows)
            {
                if (dr2.Cells[0].Value != null)
                {
                    if (checkBox1.Checked == true)
                    {
                        _Siqtyqty += Convert.ToDecimal(dr2.Cells[2].Value.ToString());
                    }
                    else
                    {
                        _Siqtyqty += Convert.ToDecimal(dr2.Cells[1].Value.ToString());
                    }
                }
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
                        string _W = string.Empty;
                        string _I = string.Empty;
                        foreach (DataGridViewRow dr in gvsizebreakdown.Rows)
                        {

                            if (rbtbackspace.Checked == true)
                            {

                                string[] waist = dr.Cells[0].Value.ToString().Trim().Split('/');
                                _W = Convert.ToString(waist[0].Trim().ToString());
                                _I = Convert.ToString(waist[1].Trim().ToString());


                            }

                            else if (rbtspace.Checked == true)
                            {

                                //string[] waist = dr.Cells[0].Value.ToString().Trim().Split('"');
                                //_W = Convert.ToString(waist[0].Trim().ToString());
                                //_I = Convert.ToString(waist[1].Trim().ToString());

                                char lastdigit = dr.Cells[0].Value.ToString().Trim()[dr.Cells[0].Value.ToString().Trim().Length - 1];
                                if (dr.Cells[0].Value.ToString().Length.ToString() == "3")
                                {
                                    lastdigit = dr.Cells[0].Value.ToString().Trim()[dr.Cells[0].Value.ToString().Trim().Length - 1];
                                }
                                else if (dr.Cells[0].Value.ToString().Trim().Length.ToString() == "4")
                                {
                                    lastdigit = dr.Cells[0].Value.ToString().Trim()[dr.Cells[0].Value.ToString().Trim().Length - 2];
                                }

                                else if (dr.Cells[0].Value.ToString().Trim().Length.ToString() == "5")
                                {
                                    lastdigit = dr.Cells[0].Value.ToString().Trim()[dr.Cells[0].Value.ToString().Trim().Length - 3];
                                }

                                else if (dr.Cells[0].Value.ToString().Trim().Length.ToString() == "6")
                                {
                                    lastdigit = dr.Cells[0].Value.ToString().Trim()[dr.Cells[0].Value.ToString().Trim().Length - 4];
                                }
                                //char lastdigit = _size[_size.Substring(2, _size.Length)];
                                string[] waist = dr.Cells[0].Value.ToString().Trim().ToString().Trim().Split(lastdigit);

                                _W = Convert.ToString(waist[0].Trim().ToString());
                                _I = Convert.ToString(waist[1].Trim().ToString());


                            }

                            else if (RBTLANDMARK.Checked == true)
                            {

                                string[] waist = dr.Cells[0].Value.ToString().Trim().Split('"');
                                _W = Convert.ToString(waist[0].Trim().ToString());
                                _I = string.Empty;


                            }
                            size = dr.Cells[0].Value.ToString();

                            //Int32 waist = Convert.ToInt32(waist[0].ToString().Trim());
                            //Int32 INSEAM = Convert.ToInt32(waist[1].ToString().Trim());


                            _oqty = Convert.ToInt32(dr.Cells[2].Value.ToString());
                            _cqty = Convert.ToDecimal(dr.Cells[2].Value.ToString()) * Convert.ToDecimal(_excess);
                            _fcqty = Convert.ToInt32(decimal.Round(_cqty, 2));
                            //gvpowiseqty

                            App_Code.hitwisesizechartdetail h = new garment_erp2.App_Code.hitwisesizechartdetail()
                            {
                                username = Common.Username1,
                                barcode = "-",
                                cutqty = _fcqty,
                                excess = Convert.ToInt32(txtexcess.Text),
                                isactive = true,
                                orderqty = _oqty,
                                hitid = hitid,
                                waist = _W,
                                inseam = _I.ToString(),
                                pono = pono,
                                regid = Common.UserID,
                                size = dr.Cells[0].Value.ToString().ToUpper(),
                                balanceqty = _fcqty,
                                markerid = 0,
                                markerstatus = "PENDING",
                                size_inch = dr.Cells[1].Value.ToString(),
                                datetime = DateTime.Now,


                            };
                            context.hitwisesizechartdetails.InsertOnSubmit(h);
                            context.SubmitChanges();

                            //MessageBox.Show("ORDER QTY:  " + _oqty.ToString() + "      CUT QTY: " + _fcqty.ToString());
                        }
                    }

                    else if (chkbarcode.Checked == true)
                    {
                        string _W = string.Empty;
                        string _I = string.Empty;
                        foreach (DataGridViewRow dr in gvsizebreakdown.Rows)
                        {

                            if (rbtbackspace.Checked == true)
                            {

                                string[] waist = dr.Cells[0].Value.ToString().Trim().Split('/');
                                _W = Convert.ToString(waist[0].Trim().ToString());
                                _I = Convert.ToString(waist[1].Trim().ToString());


                            }

                            else if (rbtspace.Checked == true)
                            {

                                //string[] waist = dr.Cells[0].Value.ToString().Trim().Split('"');
                                //_W = Convert.ToString(waist[0].Trim().ToString());
                                //_I = string.Empty;


                                //string[] waist = dr.Cells[0].Value.ToString().Trim().Split('"');
                                //_W = Convert.ToString(waist[0].Trim().ToString());
                                //_I = Convert.ToString(waist[1].Trim().ToString());

                                char lastdigit = dr.Cells[0].Value.ToString().Trim()[dr.Cells[0].Value.ToString().Trim().Length - 1];
                                if (dr.Cells[0].Value.ToString().Length.ToString() == "3")
                                {
                                    lastdigit = dr.Cells[0].Value.ToString().Trim()[dr.Cells[0].Value.ToString().Trim().Length - 1];
                                }
                                else if (dr.Cells[0].Value.ToString().Trim().Length.ToString() == "4")
                                {
                                    lastdigit = dr.Cells[0].Value.ToString().Trim()[dr.Cells[0].Value.ToString().Trim().Length - 2];
                                }
                                //char lastdigit = _size[_size.Substring(2, _size.Length)];
                                string[] waist = dr.Cells[0].Value.ToString().Trim().ToString().Trim().Split(lastdigit);
                                
                                _W = Convert.ToString(waist[0].Trim().ToString());
                                _I = Convert.ToString(lastdigit.ToString());


                            }

                            else if (RBTLANDMARK.Checked == true)
                            {

                                string[] waist = dr.Cells[0].Value.ToString().Trim().Split('"');
                                _W = Convert.ToString(waist[0].Trim().ToString());
                                _I = string.Empty;


                            }
                            size = dr.Cells[0].Value.ToString();

                            //Int32 waist = Convert.ToInt32(waist[0].ToString().Trim());
                            //Int32 INSEAM = Convert.ToInt32(waist[1].ToString().Trim());


                            _oqty = Convert.ToInt32(dr.Cells[1].Value.ToString());
                            _cqty = Convert.ToDecimal(dr.Cells[1].Value.ToString()) * Convert.ToDecimal(_excess);
                            _fcqty = Convert.ToInt32(decimal.Round(_cqty, 2));
                            //gvpowiseqty

                            App_Code.hitwisesizechartdetail h = new garment_erp2.App_Code.hitwisesizechartdetail()
                            {
                                username = Common.Username1,
                                barcode = Convert.ToString(dr.Cells[2].Value.ToString().Trim()),
                                cutqty = _fcqty,
                                excess = Convert.ToInt32(txtexcess.Text),
                                isactive = true,
                                orderqty = _oqty,
                                hitid = hitid,
                                waist = _W,
                                inseam = _I.ToString(),
                                pono = pono,
                                regid = Common.UserID,
                                size = dr.Cells[0].Value.ToString().ToUpper(),
                                balanceqty = _fcqty,
                                markerid = 0,
                                markerstatus = "PENDING",
                                size_inch = "-",
                                datetime = DateTime.Now,


                            };
                            context.hitwisesizechartdetails.InsertOnSubmit(h);
                            context.SubmitChanges();

                            //MessageBox.Show("ORDER QTY:  " + _oqty.ToString() + "      CUT QTY: " + _fcqty.ToString());
                        }
                    }
                    else
                    {
                        string _W = string.Empty;
                        string _I = string.Empty;
                        foreach (DataGridViewRow dr in gvsizebreakdown.Rows)
                        {

                            if (rbtbackspace.Checked == true)
                            {

                                string[] waist = dr.Cells[0].Value.ToString().Trim().Split('/');
                                _W = Convert.ToString(waist[0].Trim().ToString());
                                _I = Convert.ToString(waist[1].Trim().ToString());


                            }
                            else if (rbtspace.Checked == true)
                            {

                                //string[] waist = dr.Cells[0].Value.ToString().Trim().Split('"');
                                //_W = Convert.ToString(waist[0].Trim().ToString());
                                //_I = string.Empty;

                                //string[] waist = dr.Cells[0].Value.ToString().Trim().Split('"');
                                //_W = Convert.ToString(waist[0].Trim().ToString());
                                //_I = Convert.ToString(waist[1].Trim().ToString());

                                char lastdigit = dr.Cells[0].Value.ToString().Trim()[dr.Cells[0].Value.ToString().Trim().Length - 1];
                                if (dr.Cells[0].Value.ToString().Length.ToString() == "3")
                                {
                                    lastdigit = dr.Cells[0].Value.ToString().Trim()[dr.Cells[0].Value.ToString().Trim().Length - 1];
                                }
                                else if (dr.Cells[0].Value.ToString().Trim().Length.ToString() == "4")
                                {
                                    lastdigit = dr.Cells[0].Value.ToString().Trim()[dr.Cells[0].Value.ToString().Trim().Length - 2];
                                }
                                //char lastdigit = _size[_size.Substring(2, _size.Length)];
                                string[] waist = dr.Cells[0].Value.ToString().Trim().ToString().Trim().Split(lastdigit);

                                _W = Convert.ToString(waist[0].Trim().ToString());
                                _I = Convert.ToString(waist[1].Trim().ToString());


                            }
                            else if (RBTLANDMARK.Checked == true)
                            {

                                string[] waist = dr.Cells[0].Value.ToString().Trim().Split('"');
                                _W = Convert.ToString(waist[0].Trim().ToString());
                                _I = string.Empty;


                            }

                            size = dr.Cells[0].Value.ToString();

                            //Int32 waist = Convert.ToInt32(waist[0].ToString().Trim());
                            //Int32 INSEAM = Convert.ToInt32(waist[1].ToString().Trim());


                            _oqty = Convert.ToInt32(dr.Cells[1].Value.ToString());
                            _cqty = Convert.ToDecimal(dr.Cells[1].Value.ToString()) * Convert.ToDecimal(_excess);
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
                                waist = _W,
                                inseam = _I.ToString(),
                                pono = pono,
                                regid = Common.UserID,
                                size = size.ToUpper(),
                                balanceqty = _fcqty,
                                markerid = 0,
                                markerstatus = "PENDING",
                                datetime = DateTime.Now,
                            };
                            context.hitwisesizechartdetails.InsertOnSubmit(h);
                            context.SubmitChanges();

                            //MessageBox.Show("ORDER QTY:  " + _oqty.ToString() + "      CUT QTY: " + _fcqty.ToString());
                        }
                    }

                    gvpowiseqty.DataSource = null;

                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    DataTable dtpolist = new DataTable();
                    gvpowiseqty.DataSource = dtpolist;
                    dtpolist = balacc.checklist_pomislist("getsizewiseqtypodetails", pono.Trim());
                    if (dtpolist.Rows.Count > 0)
                    {
                        gvpowiseqty.DataSource = dtpolist;
                        Common.gridcolor1(gvpowiseqty);
                    }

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
                        gvbookingdetails.AutoResizeColumns();
                    }
                    else
                    {
                        MessageBox.Show("DETAILS NOT FOUND!.. PLEASE CHECK UNDER THIS BOOKING PO NUMBER RAISE OR NOT...");
                    }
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

        private void addrow()
        {


        }

        private void deletedrowsselected()
        {
            if (this.gvsizebreakdown.SelectedRows.Count > 0)
            {
                gvsizebreakdown.Rows.RemoveAt(this.gvsizebreakdown.SelectedRows[0].Index);
            }
        }

        public DataTable gettable()
        {
            var dataTable = new DataTable();

            Array.ForEach(
                gvsizebreakdown.Columns.Cast<DataGridViewColumn>().ToArray(),
                arg => dataTable.Columns.Add(arg.HeaderText, arg.ValueType));
            Array.ForEach(
                gvsizebreakdown.Rows.Cast<DataGridViewRow>().ToArray(),
                arg => dataTable.Rows.Add(arg.Cells.Cast<DataGridViewCell>().Select(cell => cell.Value)));

            return dataTable;

        }

        private void gvbookingdetails_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void gvpowiseqty_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void txtposizebreakdown_KeyDown(object sender, KeyEventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (e.KeyCode == Keys.Enter)
            {
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                gvpowiseqty.DataSource = dt;
                dt = balacc.checklist_pomislist("getsizewiseqtypodetails", txtposizebreakdown.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    gvpowiseqty.DataSource = dt;
                    Common.gridcolor2(gvpowiseqty);
                }
                else
                {
                    MessageBox.Show(txtposizebreakdown.Text + " Size Break Down Not Found!");
                    txtposizebreakdown.Focus();
                }
            }
        }

        private void txtposizebreakdown_TextChanged(object sender, EventArgs e)
        {

        }

        private void gvbookingdetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }


        private void gvbookingdetails_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvbookingdetails.IsCurrentCellDirty)
            {
                gvbookingdetails.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void rbtsizeinch_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == false)
            {
                gvsizebreakdown.ColumnCount = 2;
                gvsizebreakdown.Columns[0].HeaderText = "SIZE";
                gvsizebreakdown.Columns[1].HeaderText = "ORDERQTY";
            }
            else if (checkBox1.Checked == true)
            {
                gvsizebreakdown.ColumnCount = 3;
                gvsizebreakdown.Columns[0].HeaderText = "SIZE(CM)";
                gvsizebreakdown.Columns[1].HeaderText = "SIZE(INCH)";
                gvsizebreakdown.Columns[2].HeaderText = "ORDERQTY";

            }
            else if (chkbarcode.Checked == true)
            {
                gvsizebreakdown.ColumnCount = 3;
                gvsizebreakdown.Columns[0].HeaderText = "SIZE(CM)";
                gvsizebreakdown.Columns[1].HeaderText = "BARCODE";
                gvsizebreakdown.Columns[2].HeaderText = "ORDERQTY";


            }
        }

        private void chkbarcode_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == false)
            {
                gvsizebreakdown.ColumnCount = 2;
                gvsizebreakdown.Columns[0].HeaderText = "SIZE";
                gvsizebreakdown.Columns[1].HeaderText = "ORDERQTY";
            }
            if (checkBox1.Checked == true)
            {
                gvsizebreakdown.ColumnCount = 3;
                gvsizebreakdown.Columns[0].HeaderText = "SIZE(CM)";
                gvsizebreakdown.Columns[1].HeaderText = "SIZE(INCH)";
                gvsizebreakdown.Columns[2].HeaderText = "ORDERQTY";

            }
            if (chkbarcode.Checked == true)
            {
                gvsizebreakdown.ColumnCount = 3;
                gvsizebreakdown.Columns[0].HeaderText = "SIZE";
                gvsizebreakdown.Columns[1].HeaderText = "ORDERQTY";
                gvsizebreakdown.Columns[2].HeaderText = "BARCODE";
                checkBox1.Checked = false;
                rbtspace.Checked = true;

            }
        }
    }
}
