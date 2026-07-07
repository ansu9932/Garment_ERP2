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
    public partial class ADDCOSTINGSTYLE : Form
    {
        public ADDCOSTINGSTYLE()
        {
            InitializeComponent();
        }

        private void GVCOSTING_KeyDown(object sender, KeyEventArgs e)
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
                            GVCOSTING.Rows.Add();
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
            DataObject dataObj = GVCOSTING.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void PasteClipboardValue()
        {
            //Show Error if no cell is selected
            if (GVCOSTING.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(GVCOSTING);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= GVCOSTING.Columns.Count - 1 && iRowIndex <= GVCOSTING.Rows.Count - 1)
                    {
                        DataGridViewCell cell = GVCOSTING[iColIndex, iRowIndex];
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
        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CopyToClipboard();

            //Clear selected cells
            foreach (DataGridViewCell dgvCell in GVCOSTING.SelectedCells)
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
        private void deletedrowsselected()
        {
            if (this.GVCOSTING.SelectedRows.Count > 0)
            {
                GVCOSTING.Rows.RemoveAt(this.GVCOSTING.SelectedRows[0].Index);
            }
        }

        private void GVCOSTING_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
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
        public DataTable gettable()
        {
            var dataTable = new DataTable();

            Array.ForEach(
                GVCOSTING.Columns.Cast<DataGridViewColumn>().ToArray(),
                arg => dataTable.Columns.Add(arg.HeaderText, arg.ValueType));
            Array.ForEach(
                GVCOSTING.Rows.Cast<DataGridViewRow>().ToArray(),
                arg => dataTable.Rows.Add(arg.Cells.Cast<DataGridViewCell>().Select(cell => cell.Value)));

            return dataTable;

        }

        private void GVCOSTING_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < GVCOSTING.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(GVCOSTING.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;

                }
                catch (Exception)
                {
                    //throw;
                }


            }

        }

        private void GVCOSTING_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            object val1 = GVCOSTING.Rows[e.RowIndex].Cells[1].Value;
            object val2 = GVCOSTING.Rows[e.RowIndex].Cells[2].Value;

            if (val1 != null && val2 != null)
            {
                GVCOSTING.Rows[e.RowIndex].Cells[3].Value = (object)(Convert.ToDecimal(val1) * Convert.ToDecimal(val2));
            }
            else
            {
                GVCOSTING.Rows[e.RowIndex].Cells[3].Value = "Invalid Numbers";
            }

        }

        private void GVCOSTING_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {

        }

        private void GVCOSTING_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {


        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            gvitemstyledetails.DataSource = null;
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            App_Code.stylecostinggenerate c = new garment_erp2.App_Code.stylecostinggenerate()
            {
                brandname = txtbrandname.Text.Trim().ToUpper(),
                buyerstylename = txtstylename.Text.Trim().ToUpper(),
                createbyusername = Common.Username1,
                currencyname = "USD",
                datetime = DateTime.Now,
                season = txtseason.Text.Trim().ToUpper(),
                status = "OPEN",

            };
            context.stylecostinggenerates.InsertOnSubmit(c);
            context.SubmitChanges();
            MessageBox.Show("COST ID + " + c.costid + "NUMBER GENERATED");
            if (c.costid > 0)
            {

                var finaldetails = (from x in context.masterfinancecostingdetaisls
                                    select x).ToList();


                if (finaldetails.Count() > 0)
                {
                    for (int k = 0; k < finaldetails.Count(); k++)
                    {

                        App_Code.stylecostingdetail c1 = new garment_erp2.App_Code.stylecostingdetail()
                         {
                             datetime = DateTime.Now,
                             consuption = decimal.Zero,
                             costdept = 8,
                             totalamt = decimal.Zero,
                             username = Common.Username1,
                             costid = c.costid,
                             financeid = finaldetails[k].financeid,
                             unitprice = finaldetails[k].value,
                             itemname = finaldetails[k].itemname,

                         };
                        context.stylecostingdetails.InsertOnSubmit(c1);
                        context.SubmitChanges();

                    }
                }
            }
            var GETALL = (from x in context.stylecostinggenerates
                          where x.costid == c.costid
                          select new
                          {
                              x.costid,
                              x.datetime,
                              x.brandname,
                              x.buyerstylename,
                              x.season,
                              x.createbyusername,
                              x.currencyname,
                              x.status,

                          }).ToList();
            if (GETALL.Count() > 0)
            {
                gvorderlist.DataSource = GETALL;
            }
        }

        private void txtcostidsearch1_KeyDown(object sender, KeyEventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            gvcostingbriefdetails.DataSource = null;
            if (e.KeyCode == Keys.Enter)
            {
                var GETALL = (from x in context.stylecostinggenerates
                              where x.costid == Convert.ToInt32(txtcostidsearch1.Text)
                              select new
                              {
                                  x.costid,
                                  x.datetime,
                                  x.brandname,
                                  x.buyerstylename,
                                  x.season,
                                  x.createbyusername,
                                  x.currencyname,
                                  x.status,

                              }).ToList();
                if (GETALL.Count() > 0)
                {
                    groupBox1.Text = GETALL[0].brandname;
                    gvcostingbriefdetails.DataSource = GETALL;
                    //GVCOSTING

                    this.GVCOSTING.GridColor = Color.Black;
                    this.GVCOSTING.BorderStyle = BorderStyle.FixedSingle;
                    this.GVCOSTING.CellBorderStyle =
                        DataGridViewCellBorderStyle.Single;
                    this.GVCOSTING.RowHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.Single;
                    this.GVCOSTING.ColumnHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.Single;

                    GVCOSTING.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                    GVCOSTING.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
                    GVCOSTING.AllowUserToOrderColumns = true;


                    GVCOSTING.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                    GVCOSTING.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                    GVCOSTING.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    GVCOSTING.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                    GVCOSTING.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                    GVCOSTING.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                    GVCOSTING.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                    this.GVCOSTING.GridColor = Color.Black;
                    this.GVCOSTING.BorderStyle = BorderStyle.FixedSingle;
                    this.GVCOSTING.CellBorderStyle =
                        DataGridViewCellBorderStyle.Single;
                    this.GVCOSTING.RowHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.Single;
                    this.GVCOSTING.ColumnHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.Single;


                    this.gvcostingbriefdetails.GridColor = Color.Black;
                    this.gvcostingbriefdetails.BorderStyle = BorderStyle.FixedSingle;
                    this.gvcostingbriefdetails.CellBorderStyle =
                        DataGridViewCellBorderStyle.Single;
                    this.gvcostingbriefdetails.RowHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.Single;
                    this.gvcostingbriefdetails.ColumnHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.Single;

                    gvcostingbriefdetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                    gvcostingbriefdetails.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
                    gvcostingbriefdetails.AllowUserToOrderColumns = true;


                    gvcostingbriefdetails.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                    gvcostingbriefdetails.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                    gvcostingbriefdetails.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    gvcostingbriefdetails.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                    gvcostingbriefdetails.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                    gvcostingbriefdetails.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                    gvcostingbriefdetails.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                    this.gvcostingbriefdetails.GridColor = Color.Black;
                    this.gvcostingbriefdetails.BorderStyle = BorderStyle.FixedSingle;
                    this.gvcostingbriefdetails.CellBorderStyle =
                        DataGridViewCellBorderStyle.Single;
                    this.gvcostingbriefdetails.RowHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.Single;
                    this.gvcostingbriefdetails.ColumnHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.Single;

                }
            }
        }

        private void ADDCOSTINGSTYLE_Load(object sender, EventArgs e)
        {
            bind_dept();
            bind_financemain();
        }

        private void bind_financemain()
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("masterfinancedept");
            gvfinancemain.DataSource = dt;

            gvfinancemain.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
            gvfinancemain.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
            gvfinancemain.AllowUserToOrderColumns = true;


            gvfinancemain.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            gvfinancemain.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            gvfinancemain.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            gvfinancemain.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            gvfinancemain.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            gvfinancemain.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            gvfinancemain.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

            this.gvfinancemain.GridColor = Color.Black;
            this.gvfinancemain.BorderStyle = BorderStyle.FixedSingle;
            this.gvfinancemain.CellBorderStyle =
                DataGridViewCellBorderStyle.Single;
            this.gvfinancemain.RowHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;
            this.gvfinancemain.ColumnHeadersBorderStyle =
                DataGridViewHeaderBorderStyle.Single;

        }

        private void bind_dept()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.IU_bomlist1("binddeptnameforcosting");
            if (dt.Rows.Count > 0)
            {
                ddldept.DataSource = dt;
                ddldept.DisplayMember = "deptname";
                ddldept.ValueMember = "costdept";
            }
        }

        private void btnsubmit_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();

            foreach (DataGridViewRow dr in GVCOSTING.Rows)
            {
                App_Code.stylecostingdetail c = new garment_erp2.App_Code.stylecostingdetail()
                {
                    consuption = Convert.ToDecimal(dr.Cells[2].Value.ToString()),
                    costdept = Convert.ToInt32(ddldept.SelectedValue.ToString()),
                    datetime = DateTime.Now,
                    costid = Convert.ToInt32(txtcostidsearch1.Text),
                    itemname = dr.Cells[0].Value.ToString(),
                    unitprice = Convert.ToDecimal(dr.Cells[1].Value.ToString()),
                    totalamt = Convert.ToDecimal(dr.Cells[3].Value.ToString()),
                    username = Common.Username1,
                };
                context.stylecostingdetails.InsertOnSubmit(c);
                context.SubmitChanges();

                var getmaster = (from x in context.masterfinancecostingdetaisls
                                 select x).ToList();
                if (getmaster.Count() > 0)
                {
                    for (int m = 0; m < getmaster.Count(); m++)
                    {
                        var updatefinalvalue = (from x in context.stylecostingdetails
                                                where x.costid == Convert.ToInt32(txtcostidsearch1.Text) && x.financeid == getmaster[m].financeid
                                                select x).ToList();
                        if (updatefinalvalue.Count() > 0)
                        {
                            DataTable dt21 = new DataTable();
                            dt21 = null;
                            //getdeptwiseitemtotalvalueBYID
                            dt21 = bal.IU_bomlist("finalcostbyid", Convert.ToInt32(txtcostidsearch1.Text));
                            decimal _finalcecost = decimal.Zero;
                            decimal totalvalue = decimal.Zero;
                            decimal finalvale = decimal.Zero;

                            if (dt21 != null)
                            {
                                _finalcecost = Convert.ToDecimal(dt21.Rows[0][0].ToString());
                                totalvalue = _finalcecost * Convert.ToDecimal(updatefinalvalue[0].unitprice);
                                finalvale = totalvalue / 100;
                            }

                            foreach (App_Code.stylecostingdetail sm in updatefinalvalue)
                            {
                                sm.totalamt = finalvale;
                                context.SubmitChanges();
                            }
                        }
                    }
                }
            }
            MessageBox.Show("DATA ENTERED SUCCESSFULLY");
            GVCOSTING.DataSource = null;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var get = (from x in context.stylecostinggenerates
                       where x.costid == Convert.ToInt32(txtcostidsearch1.Text)
                       select x).ToList();
            if (get.Count() > 0)
            {
                foreach (App_Code.stylecostinggenerate s in get)
                {
                    s.status = "CLOSED";
                    context.SubmitChanges();
                }
            }
        }

        private void txtcostidsearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                DataTable dt1 = new DataTable();
                dt1 = null;
                //getdeptwiseitemtotalvalueBYID
                dt1 = bal.IU_bomlist("getdeptwiseitemtotalvalueBYID", Convert.ToInt32(txtcostidsearch.Text));

                DataTable dt2 = new DataTable();
                dt2 = null;
                //getdeptwiseitemtotalvalueBYID
                dt2 = bal.IU_bomlist("finalcostbyid", Convert.ToInt32(txtcostidsearch.Text));

                dt = bal.IU_bomlist("getitemwisebycostid", Convert.ToInt32(txtcostidsearch.Text));

                if (dt.Rows.Count > 0)
                {
                    gvitemstyledetails.DataSource = dt;
                    gvcostingsummary.DataSource = dt1;
                    LBLFINALCOST.Text = "";
                    LBLFINALCOST.Text = "FINAL COST :-  " + dt2.Rows[0][0].ToString();

                    gvitemstyledetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                    gvitemstyledetails.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
                    gvitemstyledetails.AllowUserToOrderColumns = true;


                    gvitemstyledetails.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                    gvitemstyledetails.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                    gvitemstyledetails.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    gvitemstyledetails.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                    gvitemstyledetails.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                    gvitemstyledetails.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                    gvitemstyledetails.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                    this.gvcostingsummary.GridColor = Color.Black;
                    this.gvcostingsummary.BorderStyle = BorderStyle.FixedSingle;
                    this.gvcostingsummary.CellBorderStyle =
                        DataGridViewCellBorderStyle.Single;
                    this.gvcostingsummary.RowHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.Single;
                    this.gvcostingsummary.ColumnHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.Single;

                    gvcostingsummary.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                    gvcostingsummary.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
                    gvcostingsummary.AllowUserToOrderColumns = true;


                    gvcostingsummary.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                    gvcostingsummary.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                    gvcostingsummary.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    gvcostingsummary.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                    gvcostingsummary.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                    gvcostingsummary.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                    gvcostingsummary.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                    this.gvcostingsummary.GridColor = Color.Black;
                    this.gvcostingsummary.BorderStyle = BorderStyle.FixedSingle;
                    this.gvcostingsummary.CellBorderStyle =
                        DataGridViewCellBorderStyle.Single;
                    this.gvcostingsummary.RowHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.Single;
                    this.gvcostingsummary.ColumnHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.Single;


                }
            }

        }

        private void TXTFOBVALUE_TextChanged(object sender, EventArgs e)
        {

        }

        private void TXTFOBVALUE_Leave(object sender, EventArgs e)
        {
            //if (txtcostidsearch.Text != "")
            //{
            //    BAL_booking bal = new BAL_booking();
            //    DataTable dt2 = new DataTable();
            //    dt2 = null;
            //    //getdeptwiseitemtotalvalueBYID
            //    dt2 = bal.IU_bomlist("finalcostbyid", Convert.ToInt32(txtcostidsearch.Text));
            //    decimal _finalcost = decimal.Zero;
            //    _finalcost = Convert.ToDecimal(dt2.Rows[0][0].ToString());
            //    _finalcost = _finalcost * Convert.ToDecimal(TXTFOBVALUE.Text);
            //    LBLFINALCOST.Text = "FINAL COST : " + _finalcost.ToString();
            //}
        }

        private void gvadditionalcharge_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == System.Windows.Forms.Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case System.Windows.Forms.Keys.A:
                            gvadditionalcharge.Rows.Add();
                            break;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "INFORMATION");
            }

        }

        private void gvadditionalcharge_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            decimal _balvalue = decimal.Zero;
            DataTable dt = new DataTable();
            DataTable dt2 = new DataTable();
            dt2 = null;
            BAL_booking bal = new BAL_booking();
            //getdeptwiseitemtotalvalueBYID
            dt2 = bal.IU_bomlist("finalcostbyid", Convert.ToInt32(txtcostidsearch.Text));
            decimal _finalcost = decimal.Zero;
            _finalcost = Convert.ToDecimal(dt2.Rows[0][0].ToString());
            //LBLFINALCOST.Text = "";
            //LBLFINALCOST.Text = "FINAL COST :-  " + dt2.Rows[0][0].ToString();

            foreach (DataGridViewRow dr in gvadditionalcharge.Rows)
            {

                object val1 = dr.Cells[1].Value; //GVCOSTING.Rows[e.RowIndex].Cells[1].Value;
                if (val1 != null)
                {

                    _finalcost = (Convert.ToDecimal(_finalcost) * Convert.ToDecimal(val1));
                    //_balvalue += Convert.ToDecimal(val1);
                }
            }
            LBLFINALCOST.Text = "FINAL COST : " + decimal.Round(_finalcost, 2).ToString();
        }
    }
}
