using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;


namespace garment_erp2.fabricstore
{
    public partial class updatestock : Form
    {
        DataTable dtmerg = new DataTable();
        public updatestock()
        {
            InitializeComponent();
        }

        private void btnupdatestock_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            //UPDATE grv
            decimal _receivedqty = decimal.Zero;
            string _invoiceno = string.Empty;
            string _location = string.Empty;
            string _color = string.Empty;
            string _etfno = string.Empty;
            Int32 _lpono = 0;

            Int32 _grvitemid = 0;
            decimal _unitprice = decimal.Zero;
            decimal _totaltrimsamt = decimal.Zero;
            string _currencyname = string.Empty;
            Int32 _sizeqty = 0;
            string _unitinqty = string.Empty;

            if (DialogResult.Yes == MessageBox.Show(" DO YOU WANT TO UPDATE FABRIC STOCK?,?", "STOCK UPDATE", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                foreach (DataGridViewRow dr in dataGridView1.Rows)
                {
                    if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                    {

                        _grvitemid = Convert.ToInt32(dr.Cells["fstockid"].Value.ToString());

                        if (_grvitemid > 0)
                        {
                            _grvitemid = Convert.ToInt32(dr.Cells["fstockid"].Value.ToString());
                            _lpono = Convert.ToInt32(dr.Cells["lpono"].Value.ToString());
                            _receivedqty = Convert.ToDecimal(dr.Cells["qty"].Value.ToString());
                            _invoiceno = (dr.Cells["invoiceno"].Value.ToString());
                            _unitprice = Convert.ToDecimal(dr.Cells["inusedunitprice"].Value.ToString());
                            //_currencyname = (dr.Cells["currencyname"].Value.ToString());
                            _unitinqty = (dr.Cells["unitqty"].Value.ToString());
                            _etfno = (dr.Cells["etfno"].Value.ToString());
                            _color = (dr.Cells["color"].Value.ToString());


                            var getdetailbyid = (from x in context.fabricstoredetails
                                                 where x.fstockid == _grvitemid
                                                 select x).ToList();
                            if (getdetailbyid.Count() > 0)
                            {
                                foreach (fabricstoredetail bitem in getdetailbyid)
                                {
                                    bitem.etfno = _etfno;
                                    bitem.color = _color;
                                    bitem.date = (dr.Cells["date"].Value.ToString());
                                    //bitem.qty = _receivedqty;
                                    bitem.lpono = _lpono;
                                    bitem.invoiceno = _invoiceno.ToUpper();
                                    //bitem.sizeqty = _sizeqty;
                                    //bitem.unitpriceusd = _unitprice;
                                    //bitem.amteffectedinusd = Convert.ToDecimal(_unitprice) * Convert.ToDecimal(_receivedqty);
                                    bitem.unitqty = _unitinqty;
                                    //bitem.unitpriceaed = Convert.ToDecimal(_unitprice) * Convert.ToDecimal(3.675);
                                    //bitem.amteffectedinaed = Convert.ToDecimal(_receivedqty) * (Convert.ToDecimal(_unitprice) * Convert.ToDecimal(3.675));
                                    context.SubmitChanges();

                                }
                                try
                                {
                                    context.SubmitChanges();


                                }
                                catch (Exception e1)
                                {
                                    Clear_Grid_Check();
                                    Console.WriteLine(e1);
                                }
                            }
                        }
                    }
                }
                MessageBox.Show("SELECTED ROW's UPDATED DATA SUCCESSFULY", "update stock", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DataTable dt = new DataTable();
                dt = null;
                BAL_booking bal = new BAL_booking();
                dt = bal.Getpklist("managestock");
                if (dt.Rows.Count > 0)
                {
                    dtmerg = dt;
                    dataGridView1.DataSource = dt;
                }

                Clear_Grid_Check();
            }
            datagridcolor();
        }

        private void Clear_Grid_Check()
        {
            foreach (DataGridViewRow dr in dataGridView1.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    dr.Cells[0].Value = null;
                }
            }
        }
        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj =dataGridView1.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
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

        
        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CopyToClipboard();

            //Clear selected cells
            foreach (DataGridViewCell dgvCell in dataGridView1.SelectedCells)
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

        public void datagridcolor()
        {

            dataGridView1.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;


            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            dataGridView1.RowHeadersDefaultCellStyle.BackColor = Color.Black;



            dataGridView1.RowsDefaultCellStyle.BackColor = Color.LightYellow;
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = Color.SkyBlue;

            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = Color.Black;
            dataGridView1.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            dataGridView1.RowsDefaultCellStyle.SelectionBackColor = Color.Yellow;
            dataGridView1.RowsDefaultCellStyle.SelectionForeColor = Color.Black;

        }
        private void updatestock_Load(object sender, EventArgs e)
        {
            txtlpono.Focus();
            txtlpono.TabIndex = 1; textBox1.TabIndex = 2;   
            BIND_ETF(); BIND_lpono();
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.Getpklist("managestock");
            if (dt.Rows.Count > 0)
            {
                dtmerg = dt;
                dataGridView1.DataSource = dt;
                datagridcolor();
            }
            //managestock
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt = null;
            BAL_booking bal = new BAL_booking();
            dt = bal.Getpklist("managestock");
            if (dt.Rows.Count > 0)
            {
                dtmerg = dt;
                dataGridView1.DataSource = dt;
            }
            datagridcolor();
        }

        private void txtlpono_KeyDown(object sender, KeyEventArgs e)
        {
            this.button1.PerformClick();
            if (e.KeyCode == Keys.Enter)
            {
                if (txtlpono.Text != "")
                {
                    DataView dv111 = new DataView();
                    dv111 = dtmerg.DefaultView;
                    dv111.RowFilter = "lpono= '" + txtlpono.Text.Trim().ToUpper() + "'";
                    dtmerg = dv111.ToTable();
                    dataGridView1.DataSource = dtmerg;
                }
            }
            datagridcolor();
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            this.button1.PerformClick(); 
            
            if (e.KeyCode == Keys.Enter)
            {
                if (textBox1.Text != "")
                {
                    DataView dv111 = new DataView();
                    dv111 = dtmerg.DefaultView;
                    dv111.RowFilter = "etfno= '" + textBox1.Text.Trim().ToUpper() + "'";
                    dtmerg = dv111.ToTable();
                    dataGridView1.DataSource = dtmerg;
                }
            }
            datagridcolor();

        }
        private void BIND_lpono()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            dt = bal.Gettrimsstock1("bindlpono");
            if (dt.Rows.Count > 0)
            {


                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    loc1.Insert(i, dt.Rows[i]["LPONO"].ToString());
                    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                }

                txtlpono.AutoCompleteCustomSource = loc1;
            }
            else { txtlpono.AutoCompleteCustomSource.Clear(); }


        }
        private void BIND_ETF()
        {
            DataTable dt = new DataTable();
            garment_erp2.App_Code.erpdbDataContext context = new App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            dt = bal.Gettrimsstock1("bindetfno");
            if (dt.Rows.Count > 0)
            {


                AutoCompleteStringCollection loc1 = new AutoCompleteStringCollection();
                for (int i = 0; i < dt.Rows.Count; i++)
                {

                    loc1.Insert(i, dt.Rows[i]["etfno"].ToString());
                    //loc1.Insert(i, dt.Rows[i]["otherfirmname"].ToString());
                }

                textBox1.AutoCompleteCustomSource = loc1;
            }
            else { textBox1.AutoCompleteCustomSource.Clear(); }


        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtlpono_TextChanged(object sender, EventArgs e)
        {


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
