using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;


namespace garment_erp2.sample
{
    public partial class updatetrimsorder : Form
    {
        DataTable dtmain = new DataTable();
        decimal _totalqty = decimal.Zero;

        public updatetrimsorder()
        {
            InitializeComponent();
        }

        private void updatetrimsorder_Load(object sender, EventArgs e)
        {

        }

        private void bind_supplier()
        {
            erpdbDataContext context = new erpdbDataContext();
            var trimssupplier = (from x in context.trimssupplierdetails
                                 orderby x.suppliername ascending
                                 select new
                                 {
                                     x.suppliername,
                                     x.supplierid,
                                 }).ToList();
            if (trimssupplier.Count() > 0)
            {

                ddlsuppliername.DataSource = trimssupplier;
                ddlsuppliername.DisplayMember = "suppliername";
                ddlsuppliername.ValueMember = "supplierid";


            }

        }
        private void bind_priceoption()
        {
            erpdbDataContext context = new erpdbDataContext();
            var all = (from x in context.priceoptions
                       select new
                       {
                           x.priceoption1,

                       }).Distinct().ToList();
            ddlpriceoption.DataSource = all;
            ddlpriceoption.DisplayMember = "priceoption1";
            ddlpriceoption.ValueMember = "priceoption1";


        }
        private void BIND_PORTOFDISCHARGE()
        {
            erpdbDataContext context = new erpdbDataContext();
            var all = (from x in context.master_portofdischarges
                       select new
                       {
                           x.portofdischarge

                       }).Distinct().ToList();
            ddlportofdischarge.DataSource = all;
            ddlportofdischarge.DisplayMember = "portofdischarge";
            ddlportofdischarge.ValueMember = "portofdischarge";

        }
        private void btnsearch_Click(object sender, EventArgs e)
        {
            bind_trimspending();
        }
        private void bind_trimspending()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            dt = bal.IU_fabricdetails3("purchaseorderbyid1", Convert.ToInt32(txttrimspurchaseno.Text));
            gvtrims.DataSource = null;
            if (dt.Rows.Count > 0)
            {
                gvtrims.DataSource = dt;
                gvtrims.Columns["bomitemid"].Visible = false;
                dtmain = dt;

                bind_supplier();
                ddlsuppliername.Text = dt.Rows[0]["suppliername"].ToString();
                ddlshipby.Text = dt.Rows[0]["shipmode"].ToString();
                bind_priceoption();
                ddlpriceoption.Text = dt.Rows[0]["shipmode"].ToString();
                BIND_PORTOFDISCHARGE();
                ddlportofdischarge.Text = dt.Rows[0]["portofdischarge"].ToString();
                txtremark.Text = dt.Rows[0]["remark"].ToString();

                gvtrims.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;   // Turn off autosize
                gvtrims.AllowUserToResizeRows = true;                                 // Turn on letting user size columns
                gvtrims.AllowUserToOrderColumns = true;


                gvtrims.RowsDefaultCellStyle.BackColor = Color.LightYellow;
                gvtrims.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

                gvtrims.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                gvtrims.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
                gvtrims.RowHeadersDefaultCellStyle.BackColor = Color.Black;
                gvtrims.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
                gvtrims.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

                this.gvtrims.GridColor = Color.Black;
                this.gvtrims.BorderStyle = BorderStyle.FixedSingle;
                this.gvtrims.CellBorderStyle =
                    DataGridViewCellBorderStyle.Single;
                this.gvtrims.RowHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.Single;
                this.gvtrims.ColumnHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.Single;

            }
            else
            {
                MessageBox.Show("DEAR " + Common.Username1 + ", PURCHASE NO # " + txttrimspurchaseno.Text + " ALREADY APPROVED , You Can't Update Details, KINDLY CONTACT WITH MR. IRFAN ", "INFORMATION", MessageBoxButtons.OK, MessageBoxIcon.Information);
                gvtrims.DataSource = null;
                txttrimspurchaseno.Focus();
            }
        }
        private void txttrimspurchaseno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch.PerformClick();
            }
        }

        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = gvtrims.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void PasteClipboardValue()
        {
            //Show Error if no cell is selected
            if (gvtrims.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(gvtrims);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= gvtrims.Columns.Count - 1 && iRowIndex <= gvtrims.Rows.Count - 1)
                    {
                        DataGridViewCell cell = gvtrims[iColIndex, iRowIndex];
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
            foreach (DataGridViewCell dgvCell in gvtrims.SelectedCells)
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

        public void deleteselectedrow()
        {
            erpdbDataContext context = new erpdbDataContext();
            if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1 + ", Do you want DELETE SELECTED ROW'S RECORD FROM BOM LIST. ?", "DELETE RECORDS?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                if (gvtrims.SelectedRows.Count > 0)
                {
                    for (int k = 0; k < gvtrims.SelectedRows.Count; k++)
                    {
                        int selectedIndex = gvtrims.SelectedRows[k].Index;

                        //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                        int rowID = int.Parse(gvtrims.Rows[selectedIndex].Cells["bomitemid"].Value.ToString());
                        //string sql = "DELETE FROM Table1 WHERE RowID = @RowID";
                        BAL_booking bal = new BAL_booking();
                        DataTable dt = new DataTable();
                        dt = bal.IU_fabricdetails3("deletefrombomlistbybomitemid", rowID);

                    }
                    MessageBox.Show("selected row deleted from bom list");
                    btnsearch.PerformClick();
                }
            }
        }
        private void gvtrims_KeyDown(object sender, KeyEventArgs e)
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
                            deleteselectedrow();
                            break;
                        case System.Windows.Forms.Keys.S:
                            button1.PerformClick();
                            break;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void gvtrims_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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
        public Int64 Calculate_totalqty(decimal _consuption, decimal _excess)
        {
            Int64 _x = 0;
            return _x;
            //decimal _ttqty = decimal.Zero;
            //decimal totalexces = decimal.Zero;

            //totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

            //_ttqty = Convert.ToDecimal(txtttqty.Text) * _consuption;
            //_ttqty = _ttqty * totalexces;

            //txtmoq.Text = _ttqty.ToString();
            //txtpurqty.Text = _ttqty.ToString();

            //if (ddlunitinqty.Text.ToUpper() == "PCS")
            //{
            //    _ttqty = decimal.Round(_ttqty);

            //}
            //else if (ddlunitinqty.Text.ToUpper() == "YARD")
            //{
            //    _ttqty = decimal.Round(_ttqty);

            //}
            //else if (ddlunitinqty.Text.ToUpper() == "GRS")
            //{

            //    _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(144.00);
            //    _ttqty = decimal.Round(_ttqty);
            //}
            //else if (ddlunitinqty.Text.ToUpper() == "CONES")
            //{
            //    if (txtsize.Text.Trim() == "40/2")
            //    {
            //        _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(5000.00);
            //    }
            //    else if (txtsize.Text.Trim() == "20/2")
            //    {
            //        _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(3000.00);
            //    }
            //    else if (txtsize.Text.Trim() == "20/4")
            //    {
            //        _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(2000.00);
            //    }
            //    else if (txtsize.Text.Trim() == "TKT-120")
            //    {
            //        _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(3000.00);
            //    }
            //    else if (txtsize.Text.Trim() == "TEX18")
            //    {
            //        _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(5000.00);
            //    }

            //    _ttqty = decimal.Round(_ttqty);

            //}
            //else if (ddlunitinqty.Text.ToUpper() == "DOZEN")
            //{

            //    _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(12);
            //    _ttqty = decimal.Round(_ttqty);

            //}
            //else if (ddlunitinqty.Text.ToUpper() == "BOX")
            //{
            //    _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(6000);
            //    _ttqty = decimal.Round(_ttqty);


            //}
            //else if (ddlunitinqty.Text.ToUpper() == "COIL")
            //{
            //    _ttqty = Convert.ToDecimal(txtmoq.Text) / Convert.ToDecimal(35);
            //    _ttqty = decimal.Round(_ttqty);


            //}
            //else if (ddlunitinqty.Text.ToUpper() == "CRTN")
            //{
            //    decimal _totalqty = decimal.Zero;

            //    //_totalqty = Convert.ToInt32(txtttqty.Text);

            //    //totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;
            //    //ttqty = _totalqty / Convert.ToDecimal(_consuption);
            //    //_ttqty = Convert.ToDecimal(totalexces) * _totalqty;

            //    _totalqty = Convert.ToDecimal(txtttqty.Text);
            //    totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;
            //    _totalqty = _totalqty / Convert.ToDecimal(_consuption);
            //    _totalqty = Convert.ToDecimal(totalexces) * _totalqty;
            //    _ttqty = _totalqty;
            //    _ttqty = decimal.Round(_ttqty);
            //}

            //txtmoq.Text = _ttqty.ToString();
            //txtpurqty.Text = _ttqty.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //UPDATE 
            foreach (DataGridViewRow rw in gvtrims.Rows)
            {
                this.Text = "PLEASE WAIT... WHILE UPDATING.";
                this.Enabled = false;
                gvtrims.Enabled = false;


                Int32 _bomitemid = Convert.ToInt32(rw.Cells["bomitemid"].Value.ToString());
                var updatelpo = (from x in context.createbomdetails
                                 where x.bomitemid == _bomitemid
                                 select x).ToList();
                if (updatelpo.Count() > 0)
                {
                    //Calculate_totalqty(Convert.ToInt32(rw.Cells["orderqty"].Value), Convert.ToDecimal(rw.Cells["consuption"].Value), Convert.ToDecimal(rw.Cells["consuption"].Value));

                    decimal _convervalue1 = decimal.Zero;
                    decimal totalaed = decimal.Zero;



                    foreach (App_Code.createbomdetail c in updatelpo)
                    {
                        _convervalue1 = Common.Get_currencyconversion(rw.Cells["currencynam"].Value.ToString());
                        _convervalue1 = Convert.ToDecimal(rw.Cells["trimsunitprice"].Value.ToString()) * _convervalue1;

                        c.barcode = rw.Cells["barcode"].Value.ToString();
                        c.color = rw.Cells["color"].Value.ToString();
                        c.composition = rw.Cells["composition"].Value.ToString();
                        c.currencynam = rw.Cells["currencynam"].Value.ToString();
                        c.excess = rw.Cells["excess"].Value.ToString();
                        //c.extrasize = rw.Cells["extrasize"].Value.ToString();
                        c.gender = rw.Cells["gender"].Value.ToString();
                        c.excess = rw.Cells["excess"].Value.ToString();
                        c.sizeqty = Convert.ToInt32( rw.Cells["sizeqty"].Value.ToString());

                        c.itemreferencename = rw.Cells["itemreferencename"].Value.ToString();
                        c.shadereference = rw.Cells["shadereference"].Value.ToString();
                        c.consuption = rw.Cells["consuption"].Value.ToString();
                        c.size = rw.Cells["size"].Value.ToString();
                        c.totalqty = Convert.ToDecimal(rw.Cells["totalqty"].Value.ToString());
                        c.trimsunitprice = Convert.ToDecimal(rw.Cells["trimsunitprice"].Value.ToString());
                        c.unitinqty = rw.Cells["unitinqty"].Value.ToString();
                        c.totaltrimsamt = Convert.ToDecimal(rw.Cells["totalqty"].Value.ToString()) * Convert.ToDecimal(rw.Cells["trimsunitprice"].Value.ToString());
                        c.totalaed = (Convert.ToDecimal(_convervalue1) * Convert.ToDecimal(rw.Cells["totalqty"].Value.ToString()));

                        context.SubmitChanges();

                    }
                }

            }
            gvtrims.Enabled = true;
            this.Enabled = true;
            this.Text = "PURCHASE TRIMS UPDATE";
            MessageBox.Show("UPDATE DATA SUCCESSFULLY");


        }

        private void gvtrims_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            //color

            DataGridViewRow tblrow = gvtrims.Rows[e.RowIndex];
            tblrow.DefaultCellStyle.BackColor = Color.Red;
            tblrow.DefaultCellStyle.ForeColor = Color.Black;

        }

        private void updatetrimsorder_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.S)
            {
                button1.PerformClick();
            }
        }

        private void cutToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

        }
    }
}
