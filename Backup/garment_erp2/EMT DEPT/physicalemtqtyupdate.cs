using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.EMT_DEPT
{
    public partial class physicalemtqtyupdate : Form
    {
        string _lineno1 = string.Empty;
        public physicalemtqtyupdate()
        {

            InitializeComponent();
            dataGridView1.ColumnCount = 33;
            dataGridView1.Columns[0].HeaderText = "lineno";
            dataGridView1.Columns[1].HeaderText = "invoiceno";
            dataGridView1.Columns[2].HeaderText = "pono";
            dataGridView1.Columns[3].HeaderText = "perpackqty";
            dataGridView1.Columns[4].HeaderText = "totalpack";
            dataGridView1.Columns[5].HeaderText = "rationqty";
            dataGridView1.Columns[6].HeaderText = "emtdate";
            dataGridView1.Columns[7].HeaderText = "GMTVALUE";
            dataGridView1.Columns[8].HeaderText = "26S";
            dataGridView1.Columns[9].HeaderText = "28S";
            dataGridView1.Columns[10].HeaderText = "30S";
            dataGridView1.Columns[11].HeaderText = "32S";
            dataGridView1.Columns[12].HeaderText = "34S";
            dataGridView1.Columns[13].HeaderText = "28R";
            dataGridView1.Columns[14].HeaderText = "30R";
            dataGridView1.Columns[15].HeaderText = "32R";
            dataGridView1.Columns[16].HeaderText = "34R";
            dataGridView1.Columns[17].HeaderText = "36R";
            dataGridView1.Columns[18].HeaderText = "38R";

            dataGridView1.Columns[19].HeaderText = "40R";
            dataGridView1.Columns[20].HeaderText = "42R";
            dataGridView1.Columns[21].HeaderText = "44R";

            dataGridView1.Columns[22].HeaderText = "30L";
            dataGridView1.Columns[23].HeaderText = "32L";
            dataGridView1.Columns[24].HeaderText = "34L";
            dataGridView1.Columns[25].HeaderText = "36L";

            dataGridView1.Columns[26].HeaderText = "46L";
            dataGridView1.Columns[27].HeaderText = "48L";

            dataGridView1.Columns[28].HeaderText = "30XL";
            dataGridView1.Columns[29].HeaderText = "32XL";
            dataGridView1.Columns[30].HeaderText = "34XL";
            dataGridView1.Columns[31].HeaderText = "36XL";
            dataGridView1.Columns[32].HeaderText = "26XL";

        }

        private void physicalemtqtyupdate_Load(object sender, EventArgs e)
        {
            dataGridView1.Rows.Add(1);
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
        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = dataGridView1.GetClipboardContent();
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

        private void button1_Click(object sender, EventArgs e)
        {

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            string _EMTDATE1 = string.Empty;
            string _INVOICENO1 = string.Empty;
            decimal _gmtvalue = decimal.Zero;
            Int32 _totalpackqty1 = 0;

            foreach (DataGridViewRow dr in dataGridView1.Rows)
            {
                string lineno = dr.Cells[0].Value.ToString();
                _lineno1 = dr.Cells[0].Value.ToString();
                string invoiceno = dr.Cells[1].Value.ToString();
                string pono = dr.Cells[2].Value.ToString();
                string emtdate = ((dr.Cells[6].Value.ToString()));
                _EMTDATE1 = ((dr.Cells[6].Value.ToString()));
                _gmtvalue = Convert.ToDecimal(((dr.Cells[7].Value.ToString())));
                Int32 _totalpackqty = 0;
                Int32 _perpackqty = 0;
                Int32 _ratioqty = 0;

                //dataGridView1.Columns[3].HeaderText = "perpackqty";
                //dataGridView1.Columns[4].HeaderText = "totalpack";
                //dataGridView1.Columns[5].HeaderText = "rationqty";

                _perpackqty = Convert.ToInt32(dr.Cells[3].Value.ToString());
                _totalpackqty = Convert.ToInt32(dr.Cells[4].Value.ToString());
                _totalpackqty1 = Convert.ToInt32(dr.Cells[4].Value.ToString());
                _ratioqty = Convert.ToInt32(dr.Cells[5].Value.ToString());

                for (int i = 8; i < (dataGridView1.Columns.Count); i++)
                {
                    string _size1 = dataGridView1.Columns[i].HeaderText.Trim();

                    string sizevalue1 = dr.Cells[i].Value.ToString();

                    App_Code.emtitemliststockdetail ITEM = new garment_erp2.App_Code.emtitemliststockdetail()
                    {
                        datetime = DateTime.Now,
                        emtid = 0,
                        inseam = "0",
                        isactive = true,
                        invoiceno = invoiceno.ToUpper(),

                        balsizeqty = Convert.ToInt32(sizevalue1),
                        partywisecuttingid = 0,
                        regid = Common.UserID,
                        size = _size1.Trim(),
                        sizeqty = Convert.ToInt32(sizevalue1),
                        wid = 0,
                        pono = pono,
                        noofpackqty = _totalpackqty,
                        perpackqty = _perpackqty,
                        ratioqty = _ratioqty,
                        emtindate = Convert.ToDateTime(emtdate),
                        invoiceqty = Convert.ToInt32(sizevalue1),
                        invoicepackqty = _totalpackqty,
                        invoicedifferentvalue = 0,
                        accountverification = "",

                    };
                    context.emtitemliststockdetails.InsertOnSubmit(ITEM);
                    context.SubmitChanges();

                }
            }

            ////
            dt = new DataTable();
            dt1 = new DataTable();
            dt2 = new DataTable();
            balmaster = new BAL_MASTERCHART();

            context = new garment_erp2.App_Code.erpdbDataContext();
            App_Code.emtstockdetail stock = new garment_erp2.App_Code.emtstockdetail()
            {
                datetime = DateTime.Now,
                emaildetails = "PHYSICAL STOCK UPDATED",
                hitid = Convert.ToInt32(0),
                isactive = true,
                regid = Common.UserID,
                status = "CLOSED",

                totalqty = 0,
                stylename = _lineno1.Trim().ToUpper(),
                markerid = Convert.ToInt32(0),
                issuedqty = 0,
                totalcarton = 0,
                taskid_in = 1,
                taskid_out = 2,
                taskstoregechart = 3,
                emtdate = _EMTDATE1,
                invoicenumber = _INVOICENO1,
                gmtvalue = Convert.ToDecimal(_gmtvalue),
                totalpackqty = _totalpackqty1,

            };
            context.emtstockdetails.InsertOnSubmit(stock);
            context.SubmitChanges();
            if (stock.emtid > 0)
            {
                dt = balmaster.updateemtitemlist("updateemtitemlist", stock.emtid, Common.UserID);
                dt1 = balmaster.updateemtitemlist("getemtitemlist", stock.emtid, Common.UserID);

                if (dt1.Rows.Count > 0)
                {
                    //updatetotalqtybyemtid
                    dt2 = balmaster.updatetotalqtybyemtid("updatetotalqtybyemtid", stock.emtid, Common.UserID, Convert.ToInt32(dt1.Rows[0][0].ToString()));
                }
            }
            MessageBox.Show("DATA ENTERED SUCCESSFULLY..!");
            dataGridView1.DataSource = null;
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
                        case System.Windows.Forms.Keys.D:
                            dataGridView1.Rows.RemoveAt(0);
                            break;



                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
