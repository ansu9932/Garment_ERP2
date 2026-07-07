using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PACKING_DEPT
{
    public partial class UPDATEPACKINGLIST : Form
    {
        public UPDATEPACKINGLIST()
        {
            InitializeComponent();
            BAL_booking bal = new BAL_booking();
            DataTable dtmain = new DataTable();
            dtmain = null;

            DataTable dt = new DataTable();

            DataTable dt_waist = new DataTable();
            dt_waist = null;

            dt_waist = bal.SUMMARYREPORT_getcutpcslayorder("GETCUTTPCSPO_WAIST", txtpo_marker1.Text.Trim().ToUpper(), Convert.ToInt32(lblasoshitid.Text),"");

            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();

            dt.Columns.Add("FROM");
            dt.Columns.Add("TO");
            dt.Columns.Add("INSEAM");

            List<string> ls = new List<string>();
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            if (dt_waist.Rows.Count > 0)
            {
                for (int m = 0; m < dt_waist.Rows.Count; m++)
                {
                    dc2 = new DataColumn(dt_waist.Rows[m][0].ToString().Trim(), typeof(string));

                    dt.Columns.Add(dc2);
                    ls.Add(dt_waist.Rows[m][0].ToString().Trim());
                    //ls.Add(dc2);
                }
            }
            gvpackqty.DataSource = dt;
            Common.gridcolor1(gvpackqty);
        }

        private void gvhitwisepolist_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvhitwisepolist.IsCurrentCellDirty)
            {
                gvhitwisepolist.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gvhitwisepolist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            gettableformatesize_SENDINGMAIL();

        }
        public void gettableformatesize_SENDINGMAIL()
        {
            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();

            DataTable dt = new DataTable();
            dt = new DataTable();


            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            DataTable dtwaist = new DataTable();
            Int32 _hid = 0;
            dtwaist = null;
            //GETPODETAILSDELEVERWISE
            int i = 0;

            foreach (DataGridViewRow dr in gvhitwisepolist.Rows)
            {
                if (dr.Cells[0].Value != null)
                {
                    i = i + 1;
                }
            }
            if (i > 1)
            {

                if (DialogResult.OK == MessageBox.Show("Select only one record to edit", "Error", MessageBoxButtons.OK, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1))

                    foreach (DataGridViewRow dr in gvhitwisepolist.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            dr.Cells[0].Value = null;
                        }
                    }

            }
            else
            {
                foreach (DataGridViewRow dr1 in gvhitwisepolist.Rows)
                {
                    if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                    {
                        lblasoshitid.Text = "0";
                        _hid = Convert.ToInt32(dr1.Cells["hitid"].Value);
                        lblasoshitid.Text = _hid.ToString();
                        lblcolname.Text = dr1.Cells["COLOR"].Value.ToString();
                        LBLHITID.Text = _hid.ToString();

                        var getmarkerid = (from x in context.poplandetails
                                           where x.hitid == _hid
                                           select x).ToList();
                        if (getmarkerid.Count() > 0)
                        {
                            lblmarkerid.Text = getmarkerid[0].markerid.ToString();
                        }

                        dtwaist = bal.GETPACKINGLISTbyhitid("getwaisthitwiseanddeleverywise", _hid);
                        if (dtwaist.Rows.Count > 0)
                        {

                            dc1 = new DataColumn("SIZE", typeof(string));

                            dt.Columns.Add(dc1);

                            for (int m = 0; m < dtwaist.Rows.Count; m++)
                            {
                                dc2 = new DataColumn(dtwaist.Rows[m]["waist"].ToString(), typeof(string));

                                dt.Columns.Add(dc2);
                            }
                            dc31 = new DataColumn("TOTAL", typeof(string));

                            dt.Columns.Add(dc31);

                            gvhitwisesizechartlist.DataSource = dt;


                            //END OF WAIST DISPLAYED

                        }
                    }
                }

                DataTable inseamwise = new DataTable();
                inseamwise = bal.GETPACKINGLISTbyhitid("getinseamhitwiseanddeleverywise", _hid);

                if (inseamwise.Rows.Count > 0)
                {

                    for (int k = 0; k < inseamwise.Rows.Count; k++)
                    {

                        DataTable inseamwiseqty1 = new DataTable();
                        inseamwiseqty1 = bal.GETPACKINGLISTbyhitidandinseam("getinseamwisetotalqty", _hid, inseamwise.Rows[k]["inseam"].ToString());
                        Int32 _sum = 0;

                        if (inseamwiseqty1.Rows.Count > 0)
                        {
                            DataRow dr = dt.NewRow();
                            dr[0] = inseamwise.Rows[k]["inseam"].ToString();

                            int m1 = 1;
                            for (m1 = 1; m1 <= inseamwiseqty1.Rows.Count; m1++)
                            {
                                int mx = 0;
                                mx = gvhitwisesizechartlist.Columns[inseamwiseqty1.Rows[m1 - 1]["waist"].ToString().Trim()].Index;
                                //dr[m1 + mx] = inseamwiseqty1[m1 - 1].totalcutqty;
                                dr[mx] = inseamwiseqty1.Rows[m1 - 1]["totalcutqty"].ToString();
                                //dr[mx] = inseamwiseqty1[m1 - 1].totalbalanceqty;
                                //dr[mx + 1] = _totalinseamwiseqty;
                                _sum = _sum + Convert.ToInt32(inseamwiseqty1.Rows[m1 - 1]["totalcutqty"].ToString());
                            }
                            dr["TOTAL"] = _sum;
                            dt.Rows.Add(dr);


                        }

                    }
                }
            }
            gvhitwisesizechartlist.DataSource = dt;
            for (int ks = 0; ks < gvhitwisesizechartlist.Columns.Count - 1; ks++)
            {
                gvhitwisesizechartlist.Columns[ks].Width = 50;
            }

            Common.gridcolor1(gvhitwisesizechartlist);

        }

        private void button2_Click(object sender, EventArgs e)
        {
            bind_gvpowisebrifqty();
        }
        private void bind_gvpowisebrifqty()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            //GETPODETAILSDELEVERWISE
            dt = bal.GETPACKINGLIST("GETPODETAILSDELEVERWISE", txtpo_marker1.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                gvhitwisepolist.DataSource = dt;
                Common.gridcolor1(gvhitwisepolist);
            }

        }

        private void txtpo_marker1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_gvpowisebrifqty();
            }
        }

        private void UPDATEPACKINGLIST_Load(object sender, EventArgs e)
        {

        }
        private void button4_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            string _packtype = string.Empty;
            if (rbtcarton11.Checked == true) { _packtype = rbtcarton11.Text.ToUpper(); }
            else if (rbthanging11.Checked == true) { _packtype = rbthanging11.Text.ToUpper(); }

            Int32 _markerid = 0;


            foreach (DataGridViewCell cell in gvpackqty.SelectedCells)
            {
                DataTable dtwaist = new DataTable();
                BAL_booking bal = new BAL_booking();
                string _QTY = string.Empty;

                Int32 _partycuttid = 0;

                //string _SIZE = gvpackqty.Columns[dtwaist.Rows[j]["WAIST"].ToString().Trim()].Index; 
                // string _SIZE = dtwaist.Rows[j]["WAIST"].ToString().Trim();
                int _COLUMNSINDEX = 0;
                string _SIZE = (gvpackqty.Columns[cell.ColumnIndex].HeaderText.Trim());

                //string size = gvpackqty[_SIZE, cell.RowIndex].Value.ToString();
                string _cartfrom = gvpackqty[0, cell.RowIndex].Value.ToString();
                string _cartto = gvpackqty[1, cell.RowIndex].Value.ToString();
                string _inseam = gvpackqty[2, cell.RowIndex].Value.ToString();

                var pkid = (from x in context.partywisecuttingdetails
                            where x.waist == _SIZE && x.inseam == _inseam.Trim() && x.pono == txtpo_marker1.Text.Trim() && x.color == lblcolname.Text.Trim() && x.markerid == Convert.ToInt32(lblmarkerid.Text)
                            select x).ToList();
                if (pkid.Count() > 0)
                {
                    _partycuttid = pkid[0].partycuttingid;

                }

                _QTY = gvpackqty.Rows[cell.RowIndex].Cells[cell.ColumnIndex].Value.ToString().Trim();
                if (_QTY == "") { _QTY = "0"; }
                if (_QTY != "0")
                {
                    App_Code.packingitemlist pkitem = new garment_erp2.App_Code.packingitemlist()
                   {
                       cartonfrom = Convert.ToInt32(_cartfrom),
                       cartonto = Convert.ToInt32(_cartto),
                       tempshiftqty = Convert.ToInt32(_QTY),
                       size = _SIZE + "/" + _inseam,
                       waist = _SIZE,
                       inseam = _inseam,
                       invoiceno = "0",
                       packtype = _packtype.Trim(),
                       hitid = Convert.ToInt32(lblasoshitid.Text),
                       partycuttingid = _partycuttid,
                       updatebywhomdate = DateTime.Now.ToString("dd/MMM/yyyy"),
                       cartondimention = txtcartondimention.Text.Trim(),

                   };
                    context.packingitemlists.InsertOnSubmit(pkitem);
                    context.SubmitChanges();
                    if (pkitem.pkitemid > 0)
                    {
                        var update = (from x in context.partywisecuttingdetails
                                      where x.partycuttingid == _partycuttid 
                                      select x).ToList();
                        if (update.Count() > 0)
                        {
                            foreach (App_Code.partywisecuttingdetail pk in update)
                            {
                                pk.totalpackqty = pk.totalpackqty + Convert.ToInt32(_QTY);
                                context.SubmitChanges();
                            }
                        }
                    }
                }
            }
            MessageBox.Show("DATA UPDATED SUCCESSFULLY");
            //}
        }

        private void button5_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dtmain = new DataTable();
            dtmain = null;

            DataTable dt = new DataTable();

            DataTable dt_waist = new DataTable();
            dt_waist = null;

            dt_waist = bal.SUMMARYREPORT_getcutpcslayorder("GETCUTTPCSPO_WAIST", txtpo_marker1.Text.Trim().ToUpper(), Convert.ToInt32(lblasoshitid.Text),"");

            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();

            dt.Columns.Add("FROM");
            dt.Columns.Add("TO");
            dt.Columns.Add("INSEAM");

            List<string> ls = new List<string>();
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            if (dt_waist.Rows.Count > 0)
            {
                for (int m = 0; m < dt_waist.Rows.Count; m++)
                {
                    dc2 = new DataColumn(dt_waist.Rows[m][0].ToString().Trim(), typeof(string));

                    dt.Columns.Add(dc2);
                    ls.Add(dt_waist.Rows[m][0].ToString().Trim());
                    //ls.Add(dc2);
                }
            }
            gvpackqty.DataSource = dt;
            Common.gridcolor1(gvpackqty);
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
            DataObject dataObj = gvpackqty.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void PasteClipboardValue()
        {
            //Show Error if no cell is selected
            if (gvpackqty.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(gvpackqty);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= gvpackqty.Columns.Count - 1 && iRowIndex <= gvpackqty.Rows.Count - 1)
                    {
                        DataGridViewCell cell = gvpackqty[iColIndex, iRowIndex];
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
        private void deletedrowsselected()
        {
            if (this.gvpackqty.SelectedRows.Count > 0)
            {
                gvpackqty.Rows.RemoveAt(this.gvpackqty.SelectedRows[0].Index);
            }
        }

        public DataTable gettable()
        {
            var dataTable = new DataTable();

            Array.ForEach(
                gvpackqty.Columns.Cast<DataGridViewColumn>().ToArray(),
                arg => dataTable.Columns.Add(arg.HeaderText, arg.ValueType));
            Array.ForEach(
                gvpackqty.Rows.Cast<DataGridViewRow>().ToArray(),
                arg => dataTable.Rows.Add(arg.Cells.Cast<DataGridViewCell>().Select(cell => cell.Value)));

            return dataTable;

        }
        private void gvpackqty_KeyDown(object sender, KeyEventArgs e)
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
                            gvpackqty.Rows.Add();
                            break;

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void gvpackqty_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
