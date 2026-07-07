using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace garment_erp2.fabricstore
{
    public partial class uploadingfile : Form
    {

        List<string> ls = new List<string>();
        public static string SelectedTable = string.Empty;
        public uploadingfile()
        {
            InitializeComponent();
            PopulateDataGridView();
            gvstockdetails.DataSourceChanged += new EventHandler(gvstockdetails_DataSourceChanged);
        }

        public void PopulateDataGridView()
        {

            gvstockdetails.ColumnCount = 20;

            //gvstockdetails.Columns[0].HeaderText = "location";
            //gvstockdetails.Columns[1].HeaderText = "etfno";
            //gvstockdetails.Columns[2].HeaderText = "color";
            //gvstockdetails.Columns[3].HeaderText = "factoryname";
            //gvstockdetails.Columns[4].HeaderText = "qty";
            //gvstockdetails.Columns[5].HeaderText = "unit";
            //gvstockdetails.Columns[6].HeaderText = "roll";
            //gvstockdetails.Columns[7].HeaderText = "lpono";
            //gvstockdetails.Columns[8].HeaderText = "unitprice";
            //gvstockdetails.Columns[9].HeaderText = "brandname";
            //gvstockdetails.Columns[10].HeaderText = "grvno";
            //gvstockdetails.Columns[11].HeaderText = "date";
            //gvstockdetails.Columns[12].HeaderText = "composition";
            //gvstockdetails.Columns[13].HeaderText = "weave";
            //gvstockdetails.Columns[14].HeaderText = "netweave";
            //gvstockdetails.Columns[15].HeaderText = "invoiceno";
            //gvstockdetails.Columns[16].HeaderText = "merchname";
            //gvstockdetails.Columns[17].HeaderText = "bookno";
            //gvstockdetails.Columns[18].HeaderText = "articleno";
            //gvstockdetails.Columns[19].HeaderText = "mark";

            gvstockdetails.Columns[0].HeaderText = "SIZE";
            gvstockdetails.Columns[1].HeaderText = "32";
            gvstockdetails.Columns[2].HeaderText = "34";
            gvstockdetails.Columns[3].HeaderText = "36";
            gvstockdetails.Columns[4].HeaderText = "38";


            gvstockdetails.AutoResizeColumns();


        }
        private void uploadingfile_Load(object sender, EventArgs e)
        {

        }
        private void btnbrowser_Click(object sender, EventArgs e)
        {
            OpenFileDialog fdlg = new OpenFileDialog();
            fdlg.Title = "Select file";
            fdlg.InitialDirectory = @"c:\";
            fdlg.FileName = txtpath.Text;
            fdlg.Filter = "Excel Sheet(*.xls)|*.xls|All Files(*.*)|*.*";
            fdlg.FilterIndex = 1;
            fdlg.RestoreDirectory = true;
            if (fdlg.ShowDialog() == DialogResult.OK)
            {
                txtpath.Text = fdlg.FileName;
                //Import();
                //Application.DoEvents();
            }
        }
        public static DataTable GetDataTableExcel(string strFileName, string Table)
        {
            System.Data.OleDb.OleDbConnection conn = new System.Data.OleDb.OleDbConnection("Provider=Microsoft.Jet.OleDb.8.0; Data Source = " + strFileName + "; Extended Properties = \"Excel 8.0;HDR=Yes;IMEX=1\";");
            conn.Open();
            string strQuery = "SELECT * FROM [" + Table + "]";
            System.Data.OleDb.OleDbDataAdapter adapter = new System.Data.OleDb.OleDbDataAdapter(strQuery, conn);
            System.Data.DataSet ds = new System.Data.DataSet();
            adapter.Fill(ds);
            return ds.Tables[0];
        }
        public static string[] GetTableExcel(string strFileName)
        {
            string[] strTables = new string[100];
            //Catalog oCatlog = new Catalog();
            //ADOX.Table oTable = new ADOX.Table();
            //ADODB.Connection oConn = new ADODB.Connection();
            //oConn.Open("Provider=Microsoft.Jet.OleDb.4.0; Data Source = " + strFileName + "; Extended Properties = \"Excel 8.0;HDR=Yes;IMEX=1\";", "", "", 0);
            //oCatlog.ActiveConnection = oConn;
            //if (oCatlog.Tables.Count > 0)
            //{
            //    int item = 0;
            //    foreach (ADOX.Table tab in oCatlog.Tables)
            //    {
            //        if (tab.Type == "TABLE")
            //        {
            //            strTables[item] = tab.Name;
            //            item++;
            //        }
            //    }
            //}
            return strTables;
        }


        private void Import()
        {
            if (txtpath.Text.Trim() != string.Empty)
            {
                try
                {
                    string[] strTables = GetTableExcel(txtpath.Text);

                    Import.frmSelectTables objSelectTable = new Import.frmSelectTables(strTables);
                    objSelectTable.ShowDialog(this);
                    objSelectTable.Dispose();
                    if ((SelectedTable != string.Empty) && (SelectedTable != null))
                    {
                        DataTable dt = GetDataTableExcel(txtpath.Text, SelectedTable);
                        gvstockdetails.DataSource = dt;
                        MessageBox.Show("FILE UPLOAD SUCCESSFULL");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString());
                }
            }
        }

        private void btnupload_Click(object sender, EventArgs e)
        {
            //UploadExcel(txtpath.Text);
            DAL s = new DAL();
            s.UploadExcel(txtpath.Text);
        }


        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CopyToClipboard();

            //Clear selected cells
            foreach (DataGridViewCell dgvCell in gvstockdetails.SelectedCells)
                dgvCell.Value = string.Empty;
        }
        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = gvstockdetails.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void PasteClipboardValue()
        {
            //Show Error if no cell is selected
            if (gvstockdetails.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(gvstockdetails);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= gvstockdetails.Columns.Count - 1 && iRowIndex <= gvstockdetails.Rows.Count - 1)
                    {
                        DataGridViewCell cell = gvstockdetails[iColIndex, iRowIndex];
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
        private void copyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CopyToClipboard();

        }

        private void pasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PasteClipboardValue();
        }

        private void gvstockdetails_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            lbltotalqty.Text = "0";
            if (gvstockdetails.SelectedCells.Count > 0)
            {
                gvstockdetails.ContextMenuStrip = contextMenuStrip1;


            }


        }

        private void gvstockdetails_KeyDown(object sender, KeyEventArgs e)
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

            // Initialize the flag to false.

        }

        private void gvstockdetails_SelectionChanged(object sender, EventArgs e)
        {


        }
        private void gvstockdetails_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            int sum = 0;
            lbltotalqty.Text = "0";
            lbltotalrolls.Text = "0";


            for (int i = 0; i < gvstockdetails.Rows.Count - 1; i++)
            {

                if (gvstockdetails[1, i].Value != DBNull.Value)
                    sum += Convert.ToInt32(gvstockdetails[i, i].Value);
            }
            gvstockdetails[1, gvstockdetails.Rows.Count - 1].Value = sum;

            //fo

            //if (e.RowIndex != -1 && e.RowIndex > 0)
            //{
            //    for (int i = 0; i < gvstockdetails.Rows.Count - 1; i++)
            //    {
            //        //gvstockdetails_EditingControlShowing
            //        if (Common.isDecimal(gvstockdetails[4, i].Value.ToString()).Equals(false))
            //        { MessageBox.Show("INVALID VALUE !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); return; }
            //        else
            //        {
            //            sum += decimal.Parse(gvstockdetails[4, i].Value.ToString());
            //            lbltotalqty.Text = sum.ToString();
            //            lbltotalrolls.Text = Convert.ToString(gvstockdetails.Rows.Count - 1);
            //        }
            //    }
            //}
            //gvstockdetails[0, gvstockdetails.Rows.Count - 1].Value = "Total Sum";
            //gvstockdetails.Rows[gvstockdetails.Rows.Count - 1].Cells[0].Style.BackColor = Color.Yellow;
            //gvstockdetails.Rows[gvstockdetails.Rows.Count - 1].Cells[1].Style.ForeColor = Color.Red;
            ////if (e.RowIndex != -1)
            //{

            //    //lbltotalqty.Text = Convert.ToString(Convert.ToInt32(lbltotalqty.Text) + Convert.ToInt32(gvstockdetails[e.ColumnIndex, e.RowIndex].Value.ToString()));

            //    DataGridViewRow row = gvstockdetails.Rows[e.RowIndex];
            //    string valueA = row.Cells[columnA.Index].Value.ToString();
            //    string valueB = row.Cells[columnB.Index].Value.ToString();
            //    int result;
            //    if (Int32.TryParse(valueA, out result)
            //        && Int32.TryParse(valueB, out result))
            //    {
            //        row.Cells[columnTotal.Index].Value = valueA + valueB;
            //    }
            //}


        }

        private void gvstockdetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            //int sum = 0;

            //foreach (DataGridViewRow row in gvstockdetails.Rows)
            //{
            //    //here 0 is the index of columns you want to get values from 
            //    // you can also use column name instead of index
            //    sum += (int)row.Cells[1].Value;
            //}
            //lbltotalqty.Text = sum.ToString();
            ////for showing the user message box
            //MessageBox.Show("Sum of all the values is {0}", sum.ToString());

            //int sum = 0;

            //for (int i = 0; i < gvstockdetails.Rows.Count - 1; i++)
            //{

            //    if (gvstockdetails[1, i].Value != DBNull.Value)
            //        sum += (int)gvstockdetails[1, i].Value;
            //}
            //gvstockdetails[1, gvstockdetails.Rows.Count - 1].Value = sum;
        }

        private void gvstockdetails_DataSourceChanged(object sender, EventArgs e)
        {
            int sum = 0;

            for (int i = 0; i < gvstockdetails.Rows.Count - 1; i++)
            {

                if (gvstockdetails[1, i].Value != DBNull.Value)
                    sum += (int)gvstockdetails[1, i].Value;
            }
            gvstockdetails[1, gvstockdetails.Rows.Count - 1].Value = sum;
        }

        private void btnexporttostock_Click(object sender, EventArgs e)
        {
            //EXPORT TO STOCK 
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            try
            {
                for (int k = 0; k < gvstockdetails.Rows.Count - 1; k++)
                {


                    App_Code.packinglistuploadeddetail PK = new garment_erp2.App_Code.packinglistuploadeddetail()
                    {

                        location = gvstockdetails[0, k].Value.ToString(),
                        etfno = gvstockdetails[1, k].Value.ToString(),
                        color = gvstockdetails[2, k].Value.ToString(),
                        factoryname = gvstockdetails[3, k].Value.ToString(),
                        receivedqty = Convert.ToDecimal(gvstockdetails[4, k].Value.ToString()),
                        uniteqty = gvstockdetails[5, k].Value.ToString(),
                        rollno = Convert.ToInt32(gvstockdetails[6, k].Value.ToString()),
                        lpono = Convert.ToInt32(gvstockdetails[7, k].Value.ToString()),
                        unitprice = Convert.ToDecimal(gvstockdetails[8, k].Value.ToString()),
                        //composition  = gvstockdetails[9, k].Value.ToString(),
                        //composition = gvstockdetails[10, k].Value.ToString(),
                        datetime = gvstockdetails[11, k].Value.ToString(),
                        composition = gvstockdetails[12, k].Value.ToString(),
                        //weight = gvstockdetails[13, k].Value.ToString(),
                        netweightkgs = gvstockdetails[14, k].Value.ToString(),
                        invoicereferenceno = gvstockdetails[15, k].Value.ToString(),
                        username = gvstockdetails[16, k].Value.ToString(),
                        // = gvstockdetails[17, k].Value.ToString(),
                        articaleno = gvstockdetails[18, k].Value.ToString(),
                        mark = gvstockdetails[19, k].Value.ToString(),
                        regid = Common.UserID,
                        isinspection = false,
                        isdamage = false,
                        ischecked = false,
                        isrollissued = false,
                        isactive = true,
                        codex = "xx",

                    };
                    context.packinglistuploadeddetails.InsertOnSubmit(PK);
                    context.SubmitChanges();
                }
                MessageBox.Show("DATA ENTERED SUCCESSFULLY", "FABRIC", MessageBoxButtons.OK, MessageBoxIcon.Information);

            }
            catch (Exception e1)
            {
                MessageBox.Show(e1.Message);
            }
        }

        private void gvstockdetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is TextBox)
            {
                TextBox tb = e.Control as TextBox;
                //tb.KeyPress -= new KeyPressEventHandler(tb_KeyPress);


                if (this.gvstockdetails.CurrentCell.ColumnIndex == 4 || this.gvstockdetails.CurrentCell.ColumnIndex == 8)
                {
                    if (tb.Text != "")
                    {
                        if (Common.isDecimal(tb.Text.Trim()).Equals(false))
                        { MessageBox.Show("Required QTY!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); tb.Focus(); }
                    }

                    //tb.KeyDown += new KeyEventHandler(tb_KeyDown);
                    //tb.KeyPress += new KeyPressEventHandler(tb_KeyPress);
                }
            }
        }
        private bool nonNumberEntered = false;
        void tb_KeyDown(object sender, KeyEventArgs e)
        {

            nonNumberEntered = false;
            // Determine whether the keystroke is a number from the top of the keyboard.
            if (e.KeyCode < Keys.D0 || e.KeyCode > Keys.D9)
            {

                // Determine whether the keystroke is a number from the keypad.
                if (e.KeyCode < Keys.NumPad0 || e.KeyCode > Keys.NumPad9)
                {
                    // Determine whether the keystroke is a backspace.
                    if (e.KeyCode != Keys.Back)
                    {
                        // A non-numerical keystroke was pressed.
                        // Set the flag to true and evaluate in KeyPress event.
                        nonNumberEntered = true;
                    }
                }
            }
        }


        void tb_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (nonNumberEntered == true)
            {
                MessageBox.Show("Please Enter  Numberic Value Only...", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                e.Handled = true;
                //txtsearchlpono.Focus();
            }
        }


    }


}
