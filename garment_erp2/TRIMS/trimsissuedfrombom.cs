using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;


namespace garment_erp2.TRIMS
{
    public partial class trimsissuedfrombom : Form
    {
        public trimsissuedfrombom()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void TXTPONO_TextChanged(object sender, EventArgs e)
        {

        }

        private void bind_issuedtrims(string p)
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();

            gvtrimsbom.DataSource = null;
            dt = bal.GetPOSheet("getpodtrimsdetails", Convert.ToInt32(p));
            if (dt.Rows.Count > 0)
            {
                gvtrimsbom.DataSource = dt;

                this.gvtrimsbom.GridColor = Color.Black;
                this.gvtrimsbom.BorderStyle = BorderStyle.FixedSingle;
                this.gvtrimsbom.CellBorderStyle =
                    DataGridViewCellBorderStyle.Single;
                this.gvtrimsbom.RowHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.Single;
                this.gvtrimsbom.ColumnHeadersBorderStyle =
                    DataGridViewHeaderBorderStyle.Single;
            }
        }
        private void cutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Copy to clipboard
            CopyToClipboard();

            //Clear selected cells
            foreach (DataGridViewCell dgvCell in gvtrimsbom.SelectedCells)
                dgvCell.Value = string.Empty;
        }
        private void gvtrimsbom_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case Keys.C:
                            CopyToClipboard();
                            break;

                        case Keys.V:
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

        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = gvtrimsbom.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void PasteClipboardValue()
        {
            //Show Error if no cell is selected
            if (gvtrimsbom.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(gvtrimsbom);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= gvtrimsbom.Columns.Count - 1 && iRowIndex <= gvtrimsbom.Rows.Count - 1)
                    {
                        DataGridViewCell cell = gvtrimsbom[iColIndex, iRowIndex];

                        //Copy to selected cells if 'chkPasteToSelectedCells' is checked
                        //if ((chkPasteToSelectedCells.Checked && cell.Selected) ||
                        //    (!chkPasteToSelectedCells.Checked))
                        //cell.Value = cbValue[rowKey][cellKey];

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
            //Perform paste Operation
            PasteClipboardValue();
        }
        private void trimsissuedfrombom_Load(object sender, EventArgs e)
        {
            TXTPONO.Focus();
        }

        private void gvtrimsbom_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {

            if (gvtrimsbom.SelectedCells.Count > 0)
                gvtrimsbom.ContextMenuStrip = contextMenuStrip1;
        }

        private void gvtrimsbom_KeyDown_1(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case Keys.C:
                            CopyToClipboard();
                            break;

                        case Keys.V:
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

        private void chkpast_Click(object sender, EventArgs e)
        {
            //Perform paste Operation
            PasteClipboardValue();
        }

        private void cUTToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            //Copy to clipboard
            CopyToClipboard();

            //Clear selected cells
            foreach (DataGridViewCell dgvCell in gvtrimsbom.SelectedCells)
                dgvCell.Value = string.Empty;

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            try
            {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dtsum = new DataTable();

            gvtrimsbom.DataSource = null;
            dt = bal.IU_fabricdetails3("powisetrimslist", Convert.ToInt32(TXTPONO.Text));
            if (dt.Rows.Count > 0)
            {
                gvtrimsbom.DataSource = dt;

                dtsum = bal.SUMMARYREPORT_commonstock("sumcutqtypo", Convert.ToInt32(TXTPONO.Text));
                if (dtsum.Rows.Count > 0)
                {
                    lblcutqty.Text = dtsum.Rows[0]["totalcutqty"].ToString();
                    lbltotalorderqty.Text = dtsum.Rows[0]["totalorderqty"].ToString();
                }

                gvtrimsbom.EnableHeadersVisualStyles = false;

                Common.gridcolor1(gvtrimsbom);

                DataTable dtcommon = new DataTable();
                dtcommon = bal.SUMMARYREPORT_commonstock("powisetrimslist1", Convert.ToInt32(TXTPONO.Text));

                GVCOMMONSTOCK.DataSource = dtcommon;

                GVCOMMONSTOCK.EnableHeadersVisualStyles = false;

                Common.gridcolor1(GVCOMMONSTOCK);

                //((DataGridViewComboBoxColumn)DGV.Columns["ddlunitqty"]).DataSource = cb.Items;
            }

            DataTable dt2 = new DataTable();
            dataGridView1.DataSource = null;

            dt2 = bal.IU_cuttingdept_pocontrolchart("GETPOWISETRIMSDETAILS", TXTPONO.Text.Trim());
            if (dt2.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt2;

                dataGridView1.EnableHeadersVisualStyles = false;
                Common.gridcolor1(dataGridView1);
            }
            foreach (DataGridViewRow row in gvtrimsbom.Rows)
            {
                row.Cells["ddlunitqty"].Value = row.Cells["unitinqty"].Value.ToString();
                row.Cells[1].Value = row.Cells["reserveqty"].Value.ToString();
            }
            }
            catch(Exception ae)
            {

            }
        }

        private void gvtrimsbom_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            DataGridViewRow tblrow = gvtrimsbom.Rows[e.RowIndex];
            if (tblrow.Cells["status"].Value.ToString() == "IN HOUSE")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Green;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;


            }
            if (tblrow.Cells["status"].Value.ToString() == "RESERVE")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Aqua;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;

            }
            else if (tblrow.Cells["status"].Value.ToString() == "APPROVED")
            {
                tblrow.DefaultCellStyle.BackColor = Color.Yellow;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;

            }
            else if (tblrow.Cells["status"].Value.ToString() == "UNAPPROVED")
            {

                tblrow.DefaultCellStyle.BackColor = Color.Red;
                tblrow.DefaultCellStyle.ForeColor = Color.Black;

            }


            //gvtrims.RowHeadersDefaultCellStyle.BackColor = Color.Black;
            tblrow.DefaultCellStyle.SelectionBackColor = Color.White;
            tblrow.DefaultCellStyle.SelectionForeColor = Color.Black;
            gvtrimsbom.Rows[e.RowIndex].Cells["STATUS"].Style.ForeColor = Color.Blue;
            gvtrimsbom.Rows[e.RowIndex].Cells["STATUS"].Style.BackColor = Color.BurlyWood;

        }

        private void TXTPONO_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnsearch.PerformClick();
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            TXTPONO.Text = ""; TXTPONO.Focus();
        }
        private bool Validation_TrimsIssued()
        {
            erpdbDataContext context = new erpdbDataContext();
            bool flag = false;

            try
            {
                foreach (DataGridViewRow dr in gvtrimsbom.Rows)
                {
                    if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                    {
                        Int32 _bomitemid = 0;

                        _bomitemid = Convert.ToInt32(dr.Cells["BOMITEMID"].Value);

                        var chkid = (from x in context.trimsissuedfrombomitemlists
                                     join x2 in context.trimsgoodsreceiveditemdetails
                                     on x.grvitemid equals x2.grvitemid
                                     where x.bomitemid == _bomitemid
                                     select new
                                     {
                                         x2.itemname,
                                         x2.itemreferencename,
                                         x2.shadereferencename,
                                         x2.size,
                                         x.pono,
                                         x.username,
                                         x.datetime,

                                     }).ToList();
                        if (chkid.Count() > 0)
                        {
                            MessageBox.Show("SELECTED ITEM ALREADY  ISSUED FROM BOM LIST UNDER PO NO # " + chkid[0].pono + "        Item : " + chkid[0].itemname + " Ref : -> " + chkid[0].itemreferencename + "  ISSUED BY " + chkid[0].username + "   Issued On  :" + chkid[0].datetime);
                            if (DialogResult.Yes == MessageBox.Show("You want to ISSUE QTY ?", "ISSUED STOCK FROM PO WISE?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                            {
                                flag = true;
                            }
                            else
                            {
                                flag = false;
                            }
                        }
                        else
                        {
                            flag = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private bool Validation_donumber()
        {
            bool flag = false;

            try
            {

                if (txtdrivername.Text.ToString().Trim() == "" || txtdrivername.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Drivername!", "information", MessageBoxButtons.OK, MessageBoxIcon.Information); txtdrivername.Focus();
                }
                else if (txtfactoryname.Text.ToString().Trim() == "" || txtfactoryname.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Factoryname!", "information", MessageBoxButtons.OK, MessageBoxIcon.Information); txtfactoryname.Focus();
                }
                else if (txtremark.Text.ToString().Trim() == "" || txtremark.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Blank Remark can not be entered.", "Blank Remark Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtremark.Focus();
                }
                else if (TXTPONO.Text.ToString().Trim() == "" || TXTPONO.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required po number.", "information", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    TXTPONO.Focus();
                }
                else
                {
                    flag = true;
                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        public void GENERATEDONUMBER()
        {
            erpdbDataContext context = new erpdbDataContext();
            //do number generated
            if (Validation_donumber().Equals(true))
            {

                trimsdonumber d = new trimsdonumber()
                {
                    date = DateTime.Now.ToString("dd/MMM/yyyy"),
                    regid = Common.UserID,
                    remark = txtremark.Text.Trim().ToUpper(),
                    senderfactoryname = Common.Factoryname,

                };
                context.trimsdonumbers.InsertOnSubmit(d);
                context.SubmitChanges();
                if (d.trimsdono > 0)
                {
                    var update = (from x in context.trimsdonumberitemdetails
                                  where x.trimsdono == 0 && x.regid == Common.UserID
                                  select x).ToList();
                    if (update.Count() > 0)
                    {
                        foreach (trimsdonumberitemdetail ts in update)
                        {
                            ts.trimsdono = d.trimsdono;
                            context.SubmitChanges();
                        }
                    }
                    MessageBox.Show(d.trimsdono + "  DO NUMBER GENERATED", "DO NUMBER", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
            }
        }
        private void btnbomissued_Click(object sender, EventArgs e)
        {
            //TRIMS ISSUED PO WISE
            App_Code.erpdbDataContext context = new erpdbDataContext();

            if (DialogResult.Yes == MessageBox.Show("You want to ISSUE QTY ?", "ISSUED STOCK FROM PO WISE?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                //if (Validation_PurchaseTrims().Equals(true))
                if (Validation_TrimsIssued().Equals(true))
                {
                    foreach (DataGridViewRow dr in gvtrimsbom.Rows)
                    {
                        if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                        {
                            Int32 _bomitemid = 0;
                            decimal _issuedqty = decimal.Zero;
                            string _unitinqty = string.Empty;
                            string _status = string.Empty;
                            string _itemname = string.Empty;
                            string _ref = string.Empty;
                            string _baseunit = string.Empty;
                            Int32 _value = 0;

                            decimal _reserveqt = decimal.Zero;

                            _bomitemid = Convert.ToInt32(dr.Cells["BOMITEMID"].Value);


                            //_issuedqty = Convert.ToDecimal(dr.Cells[1].Value);
                            _issuedqty = Convert.ToDecimal(dr.Cells[1].Value);

                            _baseunit = dr.Cells["unitinqty"].Value.ToString();

                            //_unitinqty = dr.Cells[2].Value.ToString();
                            _unitinqty = dr.Cells["unitinqty"].Value.ToString();


                            _itemname = dr.Cells["itemname"].Value.ToString();

                            _ref = dr.Cells["ItemRef"].Value.ToString();

                            _status = dr.Cells["STATUS"].Value.ToString();

                            //_value = Convert.ToInt32(dr.Cells[3].Value);

                            if (_status == "RESERVE")
                            {
                                Int32 _ID = Convert.ToInt32(dr.Cells["reserveid"].Value);

                                BAL_booking bal = new BAL_booking();
                                DataTable dt3 = new DataTable();
                                dt3 = bal.GetPOSheet("getreservestockbymerchBYID", Convert.ToInt32(_ID));

                                bool _isreserve = false;

                                if (dt3.Rows.Count > 0)
                                {
                                    _reserveqt = Convert.ToDecimal(dt3.Rows[0]["reserveqty"].ToString());
                                    //90
                                    if (_issuedqty == _reserveqt) { _isreserve = true; }
                                    _issuedqty = _reserveqt - _issuedqty;

                                    trimsreservedissuedfromstock issued = new trimsreservedissuedfromstock()
                                    {
                                        issueddate = DateTime.Now,
                                        issuedqty = Convert.ToInt32(_issuedqty),
                                        regid = Convert.ToInt32(Common.UserID),
                                        remark = textBox1.Text.Trim().ToString(),
                                        reservestockid = _ID,

                                    };
                                    context.trimsreservedissuedfromstocks.InsertOnSubmit(issued);
                                    context.SubmitChanges();
                                    if (issued.trimsissuedreserve > 0)
                                    {
                                        if (_isreserve == true)
                                        {
                                            updatestatus(_ID);
                                        }
                                        else
                                        {

                                            updatestatus_qty(_ID, Convert.ToInt32(_issuedqty));
                                        }

                                        App_Code.trimsissuedfrombomitemlist B = new garment_erp2.App_Code.trimsissuedfrombomitemlist()
                                        {
                                            bomitemid = _bomitemid,
                                            datetime = DateTime.Now,
                                            grvitemid = Convert.ToInt32(dt3.Rows[0]["grvitemid"].ToString()),
                                            issuedqty = Convert.ToInt32(Convert.ToDecimal(dr.Cells["RESQTY"].Value)),
                                            poissuedstatus = "CLOSED",
                                            pono = TXTPONO.Text.Trim(),
                                            unitinqty = _unitinqty,
                                            username = Common.Username1,
                                            remark = textBox1.Text.Trim().ToUpper(),
                                            isjoborder = false,
                                        };
                                        context.trimsissuedfrombomitemlists.InsertOnSubmit(B);
                                        context.SubmitChanges();
                                        if (chkdono.Checked == true)
                                        {
                                            Manage_Trims_FACTORYTOFACTORY(Convert.ToInt32(dt3.Rows[0]["grvitemid"].ToString()), Convert.ToInt32(Convert.ToDecimal(dr.Cells[1].Value)));

                                        }
                                        if (chkdono.Checked == true)
                                        {
                                            ETMHISTRY_ISSUED(Convert.ToDecimal(dr.Cells[1].Value), GetFactoryname(), _bomitemid, Getlpono(_bomitemid));

                                        }
                                        else
                                        {
                                            ETMHISTRY_ISSUED(Convert.ToDecimal(dr.Cells[1].Value), GetFactoryname(), _bomitemid, Getlpono(_bomitemid));
                                        }
                                        //Manage_Trimsstockminus(_bomitemid, _issuedqty, _unitinqty, Convert.ToDecimal(_reserveqt));
                                    }
                                }
                            }

                            if (_status.ToUpper() == "IN HOUSE")
                            {
                                Manage_Trimsstockminus(_bomitemid, Convert.ToDecimal(dr.Cells[1].Value), _unitinqty, Convert.ToDecimal(_reserveqt));
                                ETMHISTRY_ISSUED(Convert.ToDecimal(dr.Cells[1].Value), GetFactoryname(), _bomitemid, Getlpono(_bomitemid));
                            }
                            if (_status.ToUpper() == "STOCK")
                            {
                                // Manage_Trimsstockminus_STOCK(_bomitemid, _issuedqty, _unitinqty, Convert.ToDecimal(_reserveqt), _itemname, _ref);

                            }
                        }
                    }
                    MessageBox.Show("SELECTED ITEM ISSUED UNDER MENTIONED PO");

                }
            }

        }
        public string GetFactoryname()
        {
            string _lpono = string.Empty;
            App_Code.erpdbDataContext context = new erpdbDataContext();
            var getall = (from x in context.generatepos
                          where x.pono == TXTPONO.Text.Trim()
                          select new
                          {
                              x.pono
                          }).ToList();
            if (getall.Count() > 0)
            {
                _lpono = getall[0].pono.Trim();
            }
            return _lpono;
        }
        public string Getlpono(Int32 _bid)
        {
            string _lpono = string.Empty;
            App_Code.erpdbDataContext context = new erpdbDataContext();
            var getall = (from x in context.createbomdetails
                          where x.bomitemid == _bid
                          select new
                          {
                              x.lpono
                          }).ToList();
            if (getall.Count() > 0)
            {
                _lpono = getall[0].lpono.Trim();
            }
            return _lpono;
        }
        private void Manage_Trims_FACTORYTOFACTORY1(Int32 _GRVITEMID, decimal _ISSUEDQTY, decimal _issuedyardpercoil)
        {
            erpdbDataContext context = new erpdbDataContext();

            decimal _receivedqty = decimal.Zero;
            string _type = "";

            if (rbtcontainer.Checked == true)
            {
                _type = rbtcontainer.Text;
            }
            if (rbtroad.Checked == true)
            {
                _type = rbtroad.Text;
            }
            trimsdonumberitemdetail t = new trimsdonumberitemdetail()
            {

                drivername = txtdrivername.Text.Trim().ToUpper(),
                fromfactoryname = Common.Factoryname,
                isactive = true,
                pono = TXTPONO.Text.Trim(),
                qty = Convert.ToDecimal(_ISSUEDQTY),
                regid = Common.UserID,
                waytype = _type,
                tofactoryname = txtfactoryname.Text.Trim().ToUpper(),
                grvitemid = _GRVITEMID,
                trimsdono = 0,
                datetime = DateTime.Now,
            };
            context.trimsdonumberitemdetails.InsertOnSubmit(t);
            context.SubmitChanges();


        }
        private void Manage_Trims_FACTORYTOFACTORY(Int32 _GRVITEMID, decimal _ISSUEDQTY)
        {
            erpdbDataContext context = new erpdbDataContext();

            decimal _receivedqty = decimal.Zero;
            string _type = "";

            if (rbtcontainer.Checked == true)
            {
                _type = rbtcontainer.Text;
            }
            if (rbtroad.Checked == true)
            {
                _type = rbtroad.Text;
            }
            trimsdonumberitemdetail t = new trimsdonumberitemdetail()
            {
                drivername = txtdrivername.Text.Trim().ToUpper(),
                fromfactoryname = Common.Factoryname,
                isactive = true,
                pono = TXTPONO.Text.Trim(),
                qty = Convert.ToDecimal(_ISSUEDQTY),
                regid = Common.UserID,
                waytype = _type,
                tofactoryname = txtfactoryname.Text.Trim().ToUpper(),
                grvitemid = _GRVITEMID,
                trimsdono = 0,
                datetime = DateTime.Now,
                isjoborder = false,
            };
            context.trimsdonumberitemdetails.InsertOnSubmit(t);
            context.SubmitChanges();


        }
        public void updatestatus_qty(Int32 _id, Int32 _reserveqty)
        {
            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = bal.updatepoplandetailscutqty("UPDATERESERVEQTYBYRID", Convert.ToInt32(_reserveqty), _id);
            if (dt.Rows.Count > 0)
            {
                //MessageBox.Show("ISSUED QTY Update Successfully", "UPDATE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //txtsearchlpono.Text = ""; txtsearchlpono.Focus();
            }

        }
        public void updatestatus(Int32 _reserveqty)
        {
            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = bal.GetPOSheet("updatestatusfroreserveqty", Convert.ToInt32(_reserveqty));
            if (dt.Rows.Count > 0)
            {
                //MessageBox.Show("ISSUED QTY Update Successfully", "UPDATE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //txtsearchlpono.Text = ""; txtsearchlpono.Focus();
            }

        }
        private void Manage_Trimsstockminus(int _bomitemid, decimal _issuedqty, string _unitinqty, decimal _RESERVEQTY)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt2 = new DataTable(); dt2 = null;
            dt = null;
            dt = bal.IU_cuttingdept("gettrimsitemstockdetails", _bomitemid);
            if (dt.Rows.Count > 0)
            {
                //for (int j = 0; j < dt.Rows.Count; j++)
                //{
                decimal _balanceqty = decimal.Zero;
                decimal _totalamt = decimal.Zero;
                decimal _totalamt1 = decimal.Zero;
                decimal _totalaedamt = decimal.Zero;
                decimal _totalaedamt1 = decimal.Zero;

                App_Code.trimsissuedfrombomitemlist B = new garment_erp2.App_Code.trimsissuedfrombomitemlist()
                {
                    bomitemid = _bomitemid,
                    datetime = DateTime.Now,
                    grvitemid = Convert.ToInt32(dt.Rows[0]["GRVITEMID"].ToString()),
                    issuedqty = _issuedqty,
                    poissuedstatus = "CLOSED",
                    pono = TXTPONO.Text.Trim(),
                    unitinqty = _unitinqty,
                    username = Common.Username1,
                    remark = textBox1.Text.Trim().ToUpper(),

                };
                context.trimsissuedfrombomitemlists.InsertOnSubmit(B);
                context.SubmitChanges();

                if (B.id > 0)
                {
                    _totalamt = Convert.ToDecimal(dt.Rows[0]["unitinprice"].ToString()) * _issuedqty;
                    _totalamt1 = Convert.ToDecimal(dt.Rows[0]["totalamt"].ToString()) - _totalamt;


                    _totalaedamt = Convert.ToDecimal(dt.Rows[0]["unitinprice"].ToString()) * _issuedqty;
                    _totalaedamt1 = Convert.ToDecimal(dt.Rows[0]["totalaedamt"].ToString()) - _totalaedamt;


                    _balanceqty = Convert.ToDecimal(dt.Rows[0]["receivedqty"].ToString());
                    _balanceqty = _balanceqty - _issuedqty;
                    //_balanceqty = _issuedqty;

                    if (_balanceqty <= 0) { _balanceqty = 0; }


                    dt2 = bal.IU_trimsissuedqty("updategoodtrims", _balanceqty, _totalamt1, _totalaedamt1, Convert.ToInt32(dt.Rows[0]["grvitemid"].ToString()));
                }
                if (chkdono.Checked == true)
                {
                    if (chkdono.Checked == true)
                    {
                        Manage_Trims_FACTORYTOFACTORY(Convert.ToInt32(dt.Rows[0]["GRVITEMID"].ToString()), Convert.ToInt32(_issuedqty));
                    }
                }
            }
        }

        private void ETMHISTRY_ISSUED(decimal _balanceqty, string __FCYNAME, Int32 _bomitemid, string _lpono)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            App_Code.temp_trimshistryreport tm = new temp_trimshistryreport()
            {
                inhouseqty = "-",
                factoryname = GetFactoryname(),
                issuedqty = _balanceqty.ToString(),
                pono = TXTPONO.Text.Trim().ToUpper(),
                lpono = _lpono.Trim(),
                regid = Common.UserID,
                bomitemid = _bomitemid,
                inhousedate = DateTime.Now.ToString("dd/MMM/yyyy"),

            };
            context.temp_trimshistryreports.InsertOnSubmit(tm);
            context.SubmitChanges();
        }

        private void Manage_Trimsstockminus_STOCK_STOCKID(int _bomitemid, int _STOCKID, decimal _issuedqty, string _unitinqty, decimal _RESERVEQTY, string itemname, string refe)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt2 = new DataTable();
            dt2 = null;
            dt = null;

            dt = bal.gettrimsitemstockdetails_STOCKID("gettrimsitemstockdetails_STOCKID", _STOCKID);

            decimal _balanceqty = decimal.Zero;
            decimal _totalamt = decimal.Zero;
            decimal _totalamt1 = decimal.Zero;
            decimal _totalaedamt = decimal.Zero;
            decimal _totalaedamt1 = decimal.Zero;

            App_Code.trimsissuedfrombomitemlist B = new garment_erp2.App_Code.trimsissuedfrombomitemlist()
            {
                bomitemid = _bomitemid,
                datetime = DateTime.Now,
                grvitemid = Convert.ToInt32(_STOCKID),
                issuedqty = _issuedqty,
                poissuedstatus = "closed",
                pono = TXTPONO.Text.Trim(),
                unitinqty = _unitinqty,
                username = Common.Username1,
                remark = textBox1.Text.Trim().ToUpper(),
                isjoborder = false,

            };
            context.trimsissuedfrombomitemlists.InsertOnSubmit(B);
            context.SubmitChanges();



            if (B.id > 0)
            {
                _totalamt = Convert.ToDecimal(dt.Rows[0]["unitinprice"].ToString()) * _issuedqty;
                _totalamt1 = Convert.ToDecimal(dt.Rows[0]["totalamt"].ToString()) - _totalamt;


                _totalaedamt = Convert.ToDecimal(dt.Rows[0]["unitinprice"].ToString()) * _issuedqty;
                _totalaedamt1 = Convert.ToDecimal(dt.Rows[0]["totalaedamt"].ToString()) - _totalaedamt;


                _balanceqty = Convert.ToDecimal(dt.Rows[0]["receivedqty"].ToString());

                _balanceqty = _balanceqty - _issuedqty;

                //_balanceqty = _issuedqty;
                if (_balanceqty <= 0) { _balanceqty = 0; }
                dt2 = bal.IU_trimsissuedqty("updategoodtrims", _balanceqty, _totalamt1, _totalaedamt1, Convert.ToInt32(_STOCKID));

                if (chkdono.Checked == true)
                {
                    if (chkdono.Checked == true)
                    {
                        Manage_Trims_FACTORYTOFACTORY(Convert.ToInt32(_STOCKID), Convert.ToInt32(_issuedqty));
                    }
                }


            }

        }


        private void Manage_Trimsstockminus_STOCK(int _bomitemid, decimal _issuedqty, string _unitinqty, decimal _RESERVEQTY, string itemname, string refe)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt2 = new DataTable();
            dt2 = null;
            dt = null;

            dt = bal.gettrimsitemstockdetails_itemname("gettrimsitemstockdetails_itemname", itemname.Trim(), refe.Trim());

            decimal _balanceqty = decimal.Zero;
            decimal _totalamt = decimal.Zero;
            decimal _totalamt1 = decimal.Zero;
            decimal _totalaedamt = decimal.Zero;
            decimal _totalaedamt1 = decimal.Zero;

            App_Code.trimsissuedfrombomitemlist B = new garment_erp2.App_Code.trimsissuedfrombomitemlist()
            {
                bomitemid = _bomitemid,
                datetime = DateTime.Now,
                grvitemid = Convert.ToInt32(dt.Rows[0]["grvitemid"].ToString()),
                issuedqty = _issuedqty,
                poissuedstatus = "closed",
                pono = TXTPONO.Text.Trim(),
                unitinqty = _unitinqty,
                username = Common.Username1,
                remark = textBox1.Text.Trim().ToUpper(),
                isjoborder = false,

            };
            context.trimsissuedfrombomitemlists.InsertOnSubmit(B);
            context.SubmitChanges();



            if (B.id > 0)
            {
                _totalamt = Convert.ToDecimal(dt.Rows[0]["unitinprice"].ToString()) * _issuedqty;
                _totalamt1 = Convert.ToDecimal(dt.Rows[0]["totalamt"].ToString()) - _totalamt;


                _totalaedamt = Convert.ToDecimal(dt.Rows[0]["unitinprice"].ToString()) * _issuedqty;
                _totalaedamt1 = Convert.ToDecimal(dt.Rows[0]["totalaedamt"].ToString()) - _totalaedamt;


                _balanceqty = Convert.ToDecimal(dt.Rows[0]["receivedqty"].ToString());

                _balanceqty = _balanceqty - _issuedqty;

                //_balanceqty = _issuedqty;
                if (_balanceqty <= 0) { _balanceqty = 0; }
                dt2 = bal.IU_trimsissuedqty("updategoodtrims", _balanceqty, _totalamt1, _totalaedamt1, Convert.ToInt32(dt.Rows[0]["grvitemid"].ToString()));
            }

        }


        private void tabPage1_Click(object sender, EventArgs e)
        {

        }

        private void gvtrimsbom_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        { try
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
            catch (Exception ae)
            {
            }
        }

        private void gvtrimsbom_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvtrimsbom.IsCurrentCellDirty)
            {
                gvtrimsbom.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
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

        private void button1_Click(object sender, EventArgs e)
        {
            //TRIMS ISSUED PO WISE
            App_Code.erpdbDataContext context = new erpdbDataContext();

            if (DialogResult.Yes == MessageBox.Show("You want to ISSUE QTY ?", "ISSUED STOCK FROM PO WISE?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                foreach (DataGridViewRow dr in GVCOMMONSTOCK.Rows)
                {
                    if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                    {
                        Int32 _bomitemid = 0;
                        decimal _issuedqty = decimal.Zero;
                        string _unitinqty = string.Empty;
                        string _status = string.Empty;
                        string _itemname = string.Empty;
                        string _ref = string.Empty;
                        Int32 _stockid = 0;
                        decimal _reserveqt = decimal.Zero;

                        _bomitemid = Convert.ToInt32(dr.Cells["BOMITEMID"].Value);

                        _stockid = Convert.ToInt32(dr.Cells[1].Value);


                        _issuedqty = Convert.ToDecimal(dr.Cells[2].Value);

                        _unitinqty = dr.Cells["unitinqty"].Value.ToString();

                        _itemname = dr.Cells["itemname"].Value.ToString();

                        _ref = dr.Cells["ItemRef"].Value.ToString();

                        _status = dr.Cells["STATUS"].Value.ToString();


                        if (_status.ToUpper() == "STOCK")
                        {
                            Manage_Trimsstockminus_STOCK_STOCKID(_bomitemid, _stockid, _issuedqty, _unitinqty, Convert.ToDecimal(_reserveqt), _itemname, _ref);
                            ETMHISTRY_ISSUED(_issuedqty, GetFactoryname(), _bomitemid, Getlpono(_bomitemid));


                            Int32 _ID = Convert.ToInt32(dr.Cells["reserveid"].Value);

                            BAL_booking bal = new BAL_booking();
                            DataTable dt3 = new DataTable();
                            dt3 = bal.GetPOSheet("getreservestockbymerchBYID", Convert.ToInt32(_ID));

                            bool _isreserve = false;

                            if (dt3.Rows.Count > 0)
                            {
                                _reserveqt = Convert.ToDecimal(dt3.Rows[0]["reserveqty"].ToString());
                                //90
                                if (_issuedqty == _reserveqt) { _isreserve = true; }
                                _issuedqty = _reserveqt - _issuedqty;


                                //if (_status == "RESERVE")
                                {
                                    //Int32 _ID = Convert.ToInt32(dr.Cells["reserveid"].Value);

                                    //BAL_booking bal = new BAL_booking();
                                    //DataTable dt3 = new DataTable();
                                    //dt3 = bal.GetPOSheet("getreservestockbymerchBYID", Convert.ToInt32(_ID));

                                    //bool _isreserve = false;

                                    if (dt3.Rows.Count > 0)
                                    {
                                        _reserveqt = Convert.ToDecimal(dt3.Rows[0]["reserveqty"].ToString());
                                        //90
                                        if (_issuedqty == _reserveqt) { _isreserve = true; }
                                        _issuedqty = _reserveqt - _issuedqty;

                                        trimsreservedissuedfromstock issued = new trimsreservedissuedfromstock()
                                        {
                                            issueddate = DateTime.Now,
                                            issuedqty = Convert.ToInt32(_issuedqty),
                                            regid = Convert.ToInt32(Common.UserID),
                                            remark = textBox1.Text.Trim().ToString(),
                                            reservestockid = _ID,
                                        };
                                        context.trimsreservedissuedfromstocks.InsertOnSubmit(issued);
                                        context.SubmitChanges();
                                        if (issued.trimsissuedreserve > 0)
                                        {
                                            if (_isreserve == true)
                                            {
                                                updatestatus(_ID);
                                            }
                                            else
                                            {

                                                updatestatus_qty(_ID, Convert.ToInt32(_issuedqty));
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                MessageBox.Show("SELECTED ITEM ISSUED UNDER MENTIONED PO");
            }
        }

        private void chkcalculatebom_CheckedChanged(object sender, EventArgs e)
        {
            if (chkcalculatebom.Checked == true)
            {
                foreach (DataGridViewRow dm in gvtrimsbom.Rows)
                {
                    decimal _con = decimal.Zero;
                    _con = Convert.ToDecimal(dm.Cells["consuption"].Value.ToString());
                    if (dm.Cells["ISSIZEWISE"].Value.ToString() == "YES")
                    {
                        decimal _actualqty = Calculate_totalqty1(Convert.ToDecimal(_con.ToString()), Convert.ToDecimal(3.0), Convert.ToInt32(Convert.ToInt32(dm.Cells["SIZEQTY"].Value.ToString())), (dm.Cells["SIZE"].Value.ToString()), (dm.Cells["unitinqty"].Value.ToString()));
                        gvtrimsbom.Rows[dm.Index].Cells[1].Value = _actualqty;
                    }
                    else
                    {
                        decimal _actualqty = Calculate_totalqty1(Convert.ToDecimal(_con.ToString()), Convert.ToDecimal(3.0), Convert.ToInt32(Convert.ToInt32(lblcutqty.Text)), (dm.Cells["SIZE"].Value.ToString()), (dm.Cells["unitinqty"].Value.ToString()));
                        gvtrimsbom.Rows[dm.Index].Cells[1].Value = _actualqty;
                    }

                }

                foreach (DataGridViewRow dm in GVCOMMONSTOCK.Rows)
                {
                    decimal _con = decimal.Zero;
                    _con = Convert.ToDecimal(dm.Cells["consuption"].Value.ToString());

                    decimal _actualqty = Calculate_totalqty1(Convert.ToDecimal(_con.ToString()), Convert.ToDecimal(3.0), Convert.ToInt32(Convert.ToInt32(lblcutqty.Text)), (dm.Cells["SIZE"].Value.ToString()), (dm.Cells["unitinqty"].Value.ToString()));
                    GVCOMMONSTOCK.Rows[dm.Index].Cells[2].Value = _actualqty;
                }
            }
            else if (chkcalculatebom.Checked == false)
            {
                foreach (DataGridViewRow dm in gvtrimsbom.Rows)
                {

                    decimal _actualqty = decimal.Zero;
                    gvtrimsbom.Rows[dm.Index].Cells[1].Value = _actualqty;
                }

                foreach (DataGridViewRow dm in GVCOMMONSTOCK.Rows)
                {
                    decimal _actualqty = decimal.Zero;
                    GVCOMMONSTOCK.Rows[dm.Index].Cells[2].Value = _actualqty;
                }
            }
        }
        public Decimal Calculate_totalqty1(decimal _consuption, decimal _excess, Int32 _ORDERQTY1, string _size, string _unitpcs)
        {
            decimal _ttqty = decimal.Zero;
            decimal totalexces = decimal.Zero;

            totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

            _ttqty = Convert.ToDecimal(_ORDERQTY1) * _consuption;
            _ttqty = _ttqty * totalexces;


            if (_unitpcs.Trim().ToUpper() == "PCS")
            {
                _ttqty = decimal.Round(_ttqty);

            }
            else if (_unitpcs.Trim().ToUpper() == "YARD")
            {
                _ttqty = decimal.Round(_ttqty);

            }
            else if (_unitpcs.Trim().ToUpper() == "GRS")
            {

                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(144.00);
                _ttqty = decimal.Round(_ttqty);
            }
            else if (_unitpcs.Trim().ToUpper() == "CONES")
            {
                if (_size.Trim() == "40/2")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }
                else if (_size.Trim() == "20/2")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }
                else if (_size.Trim() == "20/4")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(2000.00);
                }
                else if (_size.Trim() == "TKT-120")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }
                else if (_size.Trim() == "TEX18")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }

                _ttqty = decimal.Round(_ttqty);

            }
            else if (_unitpcs.ToUpper() == "DOZEN")
            {

                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(12);
                _ttqty = decimal.Round(_ttqty);

            }
            else if (_unitpcs.ToUpper() == "BOX")
            {
                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(6000);
                _ttqty = decimal.Round(_ttqty);


            }
            else if (_unitpcs.ToUpper() == "COIL")
            {
                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(35);
                _ttqty = decimal.Round(_ttqty);


            }
            else if (_unitpcs.ToUpper() == "CRTN")
            {
                decimal _totalqty = decimal.Zero;

                //_totalqty = Convert.ToInt32(txtttqty.Text);

                //totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;
                //ttqty = _totalqty / Convert.ToDecimal(_consuption);
                //_ttqty = Convert.ToDecimal(totalexces) * _totalqty;

                //_ttqty = Convert.ToDecimal(_ORDERQTY1) * _consuption;
                //_ttqty = _ttqty * totalexces;

                _totalqty = Convert.ToDecimal(_ORDERQTY1);
                totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;
                _totalqty = _totalqty / Convert.ToDecimal(_consuption);
                _totalqty = Convert.ToDecimal(totalexces) * _totalqty;
                _ttqty = _totalqty;
                _ttqty = decimal.Round(_ttqty);



            }

            return _ttqty;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewCell dr in GVCOMMONSTOCK.SelectedCells)
            {
                //dr.Cells[0].Value = true;
                dr.Value = true;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewCell dr in gvtrimsbom.SelectedCells)
            {
                dr.Value = true;
            }
        }

        private void GVCOMMONSTOCK_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }



        private void GVCOMMONSTOCK_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void gvtrimsbom_KeyDown_2(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case Keys.C:
                            CopyToClipboard();
                            break;

                        case Keys.V:
                            PasteClipboardValue();
                            break;
                    }
                }
            }
            catch (Exception ex)
            {

            }
        }

        private void btnprintbom_Click(object sender, EventArgs e)
        {
            //trims bom print list

            if (DialogResult.Yes == MessageBox.Show("You want to Print record?", "Print Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                this.Text = this.Text + "     [Searching Please Wait...]    ";
                this.Enabled = false;
                System.Data.DataTable dtreport = new System.Data.DataTable();

                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                bal_add_accountinvoice BALACC = new bal_add_accountinvoice();
                if (checkBox1.Checked == true)
                {
                    dt = BALACC.checklist_pomislist1("getpodetails_bomreport_new", TXTPONO.Text.Trim().ToString());
                    if (dt.Rows.Count > 0)
                    {
                        rptViewer r = new rptViewer();
                        r.View_Report_PONO("TRIMSBOMPRINT", "", dt, "L");
                        r.Show();

                        this.Text = this.Text + "TRIMS ISSUED FROM BOM LIST";
                        this.Enabled = true;

                    }
                }
                else
                {
                    dt = BALACC.checklist_pomislist1("GETPOWISETRIMSDETAILS_trimsbomprint", TXTPONO.Text.Trim().ToString());
                    if (dt.Rows.Count > 0)
                    {
                        rptViewer r = new rptViewer();
                        r.View_Report("TRIMSBOMPRINT", "", dt, "L");
                        r.Show();

                        this.Text = this.Text + "TRIMS ISSUED FROM BOM LIST";
                        this.Enabled = true;

                    }
                }

            }

        }

        private void chkdono_CheckedChanged(object sender, EventArgs e)
        {
            if (chkdono.Checked == true) { pnldono.Visible = true; pnldono.BringToFront(); }
            else if (chkdono.Checked == false) { pnldono.Visible = false; }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            GENERATEDONUMBER();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void txtdrivername_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext CONTEXT = new erpdbDataContext();
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            DataTable dt2 = new DataTable();
            dt2 = null;
            dt = null;

            dt = bal.gettrimsitemstockdetails_STOCKID("gettrimsitemstockdetails_STOCKID", Convert.ToInt32(txtissuedstockid.Text));

            decimal _balanceqty = decimal.Zero;
            decimal _totalamt = decimal.Zero;
            decimal _totalamt1 = decimal.Zero;
            decimal _totalaedamt = decimal.Zero;
            decimal _totalaedamt1 = decimal.Zero;

            App_Code.trimsissuedfrombomitemlist B = new garment_erp2.App_Code.trimsissuedfrombomitemlist()
            {
                bomitemid = Convert.ToInt32(txtbomitemid.Text),
                datetime = DateTime.Now,
                grvitemid = Convert.ToInt32(txtissuedstockid.Text),
                issuedqty = Convert.ToDecimal(Convert.ToDecimal(textBox4.Text)),
                poissuedstatus = "FROM STOCK",
                pono = TXTPONO.Text.Trim(),
                unitinqty = dt.Rows[0]["unitinqty"].ToString(),
                username = Common.Username1,
                remark = textBox3.Text.Trim().ToUpper(),
                isjoborder = false,

            };
            context.trimsissuedfrombomitemlists.InsertOnSubmit(B);
            context.SubmitChanges();



            if (B.id > 0)
            {
                _totalamt = Convert.ToDecimal(dt.Rows[0]["unitinprice"].ToString()) * Convert.ToDecimal(Convert.ToDecimal(textBox4.Text));
                _totalamt1 = Convert.ToDecimal(dt.Rows[0]["totalamt"].ToString()) - _totalamt;


                _totalaedamt = Convert.ToDecimal(dt.Rows[0]["unitinprice"].ToString()) * Convert.ToDecimal(Convert.ToDecimal(textBox4.Text));
                _totalaedamt1 = Convert.ToDecimal(dt.Rows[0]["totalaedamt"].ToString()) - _totalaedamt;


                _balanceqty = Convert.ToDecimal(dt.Rows[0]["receivedqty"].ToString());

                _balanceqty = _balanceqty - Convert.ToDecimal(Convert.ToDecimal(textBox4.Text));

                //_balanceqty = _issuedqty;
                if (_balanceqty <= 0) { _balanceqty = 0; }
                dt2 = bal.IU_trimsissuedqty("updategoodtrims", _balanceqty, _totalamt1, _totalaedamt1, Convert.ToInt32(Convert.ToInt32(txtissuedstockid.Text)));




            }


            //App_Code.trimsissuedfrombomitemlist B = new garment_erp2.App_Code.trimsissuedfrombomitemlist()
            //{
            //    bomitemid = Convert.ToInt32(txtbomitemid.Text),
            //    datetime = DateTime.Now,
            //    grvitemid = Convert.ToInt32(txtissuedstockid.Text.Trim()),
            //    issuedqty = Convert.ToInt32(Convert.ToDecimal(textBox4.Text)),
            //    poissuedstatus = "CLOSED",
            //    pono = TXTPONO.Text.Trim(),
            //    unitinqty = "",
            //    username = Common.Username1,
            //    remark = textBox3.Text.Trim().ToUpper(),
            //};
            //CONTEXT.trimsissuedfrombomitemlists.InsertOnSubmit(B);
            //CONTEXT.SubmitChanges();

            //App_Code.erpdbDataContext CONTEXT = new erpdbDataContext();
            //var all = (from x in CONTEXT.trimsgoodsreceiveditemdetails
            //           where x.grvitemid == Convert.ToInt32(txtissuedstockid.Text.Trim())
            //           select x).ToList();
            //if (all.Count() > 0)
            //{
            //    foreach (App_Code.trimsgoodsreceiveditemdetail tm in all)
            //    {
            //        tm.receivedqty = tm.receivedqty - Convert.ToDecimal(textBox4.Text.Trim());
            //        tm.totalamt = tm.unitinprice * tm.receivedqty;
            //        tm.totalaedamt = (Convert.ToDecimal(tm.unitinprice) * Convert.ToDecimal(3.68)) * tm.receivedqty;
            //        CONTEXT.SubmitChanges();
            //    }
            //    MessageBox.Show("updated stock "); textBox4.Text = ""; txtissuedstockid.Text = "";
            //}

            //MessageBox.Show("issued data successfully");
            //txtbomitemid.Text = ""; txtissuedstockid.Text = "";
        }

        private void button6_Click(object sender, EventArgs e)
        {

            App_Code.erpdbDataContext CONTEXT = new erpdbDataContext();
            var all = (from x in CONTEXT.trimsgoodsreceiveditemdetails
                       where x.grvitemid == Convert.ToInt32(textBox8.Text)
                       select x).ToList();
            if (all.Count() > 0)
            {
                App_Code.trimsrollbackqtyhistry tr = new trimsrollbackqtyhistry()
                {
                    datetime = DateTime.Now,
                    grvitemid = Convert.ToInt32(textBox8.Text),
                    oldqty = Convert.ToDecimal(all[0].receivedqty),
                    regid = Common.UserID,
                    rollbackqty = Convert.ToDecimal(textBox6.Text),

                };
                CONTEXT.trimsrollbackqtyhistries.InsertOnSubmit(tr);
                CONTEXT.SubmitChanges();

                foreach (App_Code.trimsgoodsreceiveditemdetail tm in all)
                {
                    tm.receivedqty = tm.receivedqty + Convert.ToDecimal(textBox6.Text);
                    tm.totalamt = tm.unitinprice * tm.receivedqty;
                    tm.totalaedamt = (Convert.ToDecimal(tm.unitinprice) * Convert.ToDecimal(3.68)) * tm.receivedqty;
                    CONTEXT.SubmitChanges();
                }

                MessageBox.Show("updated stock "); textBox8.Text = ""; textBox6.Text = "";
            }

        }
        public void deleteselectedrow()
        {
            BAL_booking bal = new BAL_booking();

            erpdbDataContext context = new erpdbDataContext();
            if (DialogResult.Yes == MessageBox.Show("Dear  " + Common.Username1 + ", Do you want DELETE SELECTED ROW'S RECORD FROM TRIMS ISSUED VOUCHER. ?", "DELETE RECORDS?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {

                if (dataGridView1.SelectedRows.Count > 0)
                {
                    for (int k = 0; k < dataGridView1.SelectedRows.Count; k++)
                    {
                        int selectedIndex = dataGridView1.SelectedRows[k].Index;

                        //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                        int rowID = int.Parse(dataGridView1.Rows[selectedIndex].Cells["ID"].Value.ToString());
                        //string  sql = "DELETE FROM Table1 WHERE RowID = @RowID";
                        DataTable dt = new DataTable();
                        dt = bal.getbookinglistbyid("deletefrombomlistbyidtms1", rowID);

                    }
                    MessageBox.Show("selected row deleted from TRIMS ISSUED BOM LIST");

                    DataTable dt2 = new DataTable();

                    dataGridView1.DataSource = null;

                    dt2 = bal.IU_cuttingdept_pocontrolchart("GETPOWISETRIMSDETAILS", TXTPONO.Text.Trim());
                    if (dt2.Rows.Count > 0)
                    {
                        dataGridView1.DataSource = dt2;

                        dataGridView1.EnableHeadersVisualStyles = false;
                        Common.gridcolor1(dataGridView1);
                    }

                    //button11.PerformClick();
                }
            }
        }
        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {

            if (e.Modifiers == System.Windows.Forms.Keys.Control)
            {
                switch (e.KeyCode)
                {
                    case System.Windows.Forms.Keys.D:
                        deleteselectedrow();

                        break;

                }
            }
        }

        private void TXTHITID_KeyDown(object sender, KeyEventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            if (TXTHITID.Text != "")
            {
                dt = bal.SUMMARYREPORT_commonstock("getupdatesizesheet", Convert.ToInt32(TXTHITID.Text));
                if (dt.Rows.Count > 0)
                {
                    dataGridView3.DataSource = dt; Common.gridcolor1(dataGridView3);
                }
            }
        }
        private void CopyToClipboard1()
        {
            //Copy to clipboard
            DataObject dataObj = dataGridView3.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void PasteClipboardValue1()
        {
            //Show Error if no cell is selected
            if (dataGridView3.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(dataGridView3);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= dataGridView3.Columns.Count - 1 && iRowIndex <= dataGridView3.Rows.Count - 1)
                    {
                        DataGridViewCell cell = dataGridView3[iColIndex, iRowIndex];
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
        private void dataGridView3_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.Modifiers == System.Windows.Forms.Keys.Control)
                {
                    switch (e.KeyCode)
                    {
                        case System.Windows.Forms.Keys.C:
                            CopyToClipboard1();
                            break;

                        case System.Windows.Forms.Keys.V:
                            PasteClipboardValue1();
                            break;



                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Copy/paste operation failed. " + ex.Message, "Copy/Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void gvtrimsbom_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();

            if (Convert.ToDecimal(txtnoofcoils.Text) > Convert.ToDecimal(lblnoofcoil.Text))
            {
                MessageBox.Show("STOCK MUST BE NON NEGATIVE, NOW ALLWED MORE THEN STOCK QTY,", "CHECK STOCK COILQTY", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtnoofcoils.Focus();
                txtnoofcoils.SelectAll();

            }

            if (Convert.ToInt32(lblbomitemid.Text.Trim()) > 0)
            {
                App_Code.trimsissuedfrombomitemlist B = new garment_erp2.App_Code.trimsissuedfrombomitemlist()
                {
                    bomitemid = Convert.ToInt32(0),
                    datetime = DateTime.Now,
                    grvitemid = Convert.ToInt32(lblbomitemid.Text.Trim()),
                    issuedqty = Convert.ToInt32(0),
                    poissuedstatus = "CLOSED",
                    pono = TXTPONO.Text.Trim(),
                    username = Common.Username1,
                    remark = textBox1.Text.Trim().ToUpper(),
                    isjoborder = true,
                    issuednoofcoil = Convert.ToInt32(txtnoofcoils.Text.Trim()),
                    issuedyardpercoil = Convert.ToDecimal(txtydspercoil.Text.Trim()),
                    status = "JOBWORK",
                    towhome = TXTLINEGIVEN.Text.Trim(),

                };
                context.trimsissuedfrombomitemlists.InsertOnSubmit(B);
                context.SubmitChanges();

                var getupdatestock = (from x in context.jobworkstocklists
                                      where x.jobstockid == Convert.ToInt32(lblbomitemid.Text.Trim())
                                      select x).ToList();
                if (getupdatestock.Count() > 0)
                {
                    foreach (App_Code.jobworkstocklist jw in getupdatestock)
                    {
                        jw.noofcoils = jw.noofcoils - Convert.ToInt32(txtnoofcoils.Text.Trim());
                        //jw.ydspercoils = jw.ydspercoils - Convert.ToInt32(txtydspercoil.Text.Trim());
                        context.SubmitChanges();
                    }

                    if (chkdono.Checked == true)
                    {
                        Manage_Trims_FACTORYTOFACTORY1((Convert.ToInt32(lblbomitemid.Text.Trim())), Convert.ToInt32(txtnoofcoils.Text.Trim()), Convert.ToDecimal(txtydspercoil.Text.Trim()));
                    }
                }

                MessageBox.Show("DATA UPDATE SUCCESSFULLY");
                lblbomitemid.Text = "0";
                lblnoofcoil.Text = "0";
                lblydspercoil.Text = "0";
                txtjobid.Text = "";
                gvjobworkd.DataSource = null;

            }
        }

        private void txtjobid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = null;
                dt = bal.getposummarylist_search("jobworkstocklist");
                if (dt.Rows.Count > 0)
                {

                    DataView dv = new DataView();
                    dv = dt.DefaultView;
                    dv.RowFilter = "jobid= '" + txtjobid.Text.Trim().ToUpper() + "'";
                    dt = dv.ToTable();

                    gvjobworkd.DataSource = dt;
                    Common.gridcolor1(gvjobworkd);
                    gvjobworkd.Columns["grossweightissue"].Visible = false;
                    gvjobworkd.Columns["DONO"].Visible = false;
                    gvjobworkd.Columns["grossweightreceived"].Visible = false;
                    gvjobworkd.Columns["INVOICENO"].Visible = false;
                    gvjobworkd.Columns["GRVNO"].Visible = false;

                    DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                    gvjobworkd.Columns.Add(btn1);
                    btn1.HeaderText = "DETAILS/VIEW";
                    btn1.Text = "VIEW";
                    btn1.Name = "btnsizewiseqty";
                    btn1.Width = 90;
                    btn1.UseColumnTextForButtonValue = true;
                }

            }
        }

        private void gvjobworkd_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvjobworkd.Columns["btnsizewiseqty"].Index && e.RowIndex >= 0)
            {

                Int32 _grvitemid = 0;
                _grvitemid = Convert.ToInt32(gvjobworkd["jobstockid", e.RowIndex].Value.ToString());
                lblbomitemid.Text = (_grvitemid.ToString());
                lblnoofcoil.Text = (gvjobworkd["totalcoils", e.RowIndex].Value.ToString());
                lblydspercoil.Text = (gvjobworkd["INVOICEydspercoils", e.RowIndex].Value.ToString());
                txtydspercoil.Text = lblydspercoil.Text.Trim();
                txtydspercoil.ReadOnly = true;
                txtnoofcoils.Text = "0";
                txtnoofcoils.Focus();
                txtnoofcoils.SelectAll();

            }
        }

        private void txtydspercoil_LostFocus(object sender, EventArgs e)
        {
            //try
            //{
            //    if (Convert.ToDecimal(txtydspercoil.Text) > Convert.ToDecimal(lblydspercoil.Text))
            //    {
            //        MessageBox.Show("STOCK MUST BE NON NEGATIVE, NOW ALLWED MORE THEN STOCK QTY,", "CHECK STOCK COILQTY", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //        txtydspercoil.Focus(); txtydspercoil.SelectAll();

            //    }
            //}
            //catch (Exception EX)
            //{
            //    MessageBox.Show(EX.Message);
            //}
        }
        private void txtnoofcoils_LostFocus(object sender, EventArgs e)
        {
        }

        private void txtnoofcoils_Leave(object sender, EventArgs e)
        {

            try
            {
                if (Convert.ToDecimal(txtnoofcoils.Text) > Convert.ToDecimal(lblnoofcoil.Text))
                {
                    MessageBox.Show("STOCK MUST BE NON NEGATIVE, NOW ALLWED MORE THEN STOCK QTY,", "CHECK STOCK COILQTY", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtnoofcoils.Focus();
                    txtnoofcoils.SelectAll();

                }
            }
            catch (Exception EX)
            {
                MessageBox.Show(EX.Message);
            }
        }

        private void gvtrimsbom_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }
    }
}
