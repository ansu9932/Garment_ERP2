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
    public partial class copybomlistitem : Form
    {
        string _color = string.Empty;
        string _bcr = string.Empty;
        public copybomlistitem()
        {
            InitializeComponent();
        }

        private void txtsearchbooking_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                BIND_BOMLIST_new(Convert.ToInt32(txtsearchbooking.Text));

                //if (chknewcopy.Checked == true)
                //{
                //    BIND_BOMLIST_new(Convert.ToInt32(txtsearchbooking.Text));
                //}
            }
        }

        private void BIND_BOMLIST_new(int _BOOKNO)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;

            dt = bal.getbookinglistbyid("bindbomlist_monitor11", Convert.ToInt32(_BOOKNO));
            gvbomlist.DataSource = dt;

            Common.gridcolor1(gvbomlist);

        }

        private void BIND_BOMLIST_NEW(int _BOOKNO)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;

            dt = bal.IU_bomlist("bindbomlist_monitor11", Convert.ToInt32(_BOOKNO));
            gvbomlist.DataSource = dt;
            gvbomlist.Columns["STATUS"].Visible = false;
            gvbomlist.Columns["trimssubcategoryid"].Visible = false;

            Common.gridcolor1(gvbomlist);

        }
        private void BIND_BOMLIST(int _BOOKNO)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;

            dt = bal.IU_bomlist("bindbomlist_monitor", Convert.ToInt32(_BOOKNO));
            gvbomlist.DataSource = dt;
            gvbomlist.Columns["STATUS"].Visible = false;
            gvbomlist.Columns["trimssubcategoryid"].Visible = false;

            Common.gridcolor1(gvbomlist);

        }

        private void comboBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                DataTable dt1 = new DataTable();
                DataTable dtmerge = new DataTable();
                BAL_booking bal = new BAL_booking();
                gvorderlist.DataSource = null;

                dt1 = bal.Getsubcategorynamebyid1("getorderlistbybookno", Convert.ToInt32(comboBox1.Text.ToString()), Convert.ToInt32(Common.UserID));
                dtmerge.Merge(dt1);
                if (dtmerge != null && dtmerge.Rows.Count > 0)
                {
                    //dtmain = dtmerge;
                    gvorderlist.DataSource = dtmerge;
                    //gvorderlist.Columns["orderqty"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                    //_styleoreritemid = Convert.ToInt32(dtmerge.Rows[0]["styleorderitemid"].ToString());

                    Common.gridcolor1(gvorderlist);



                }
            }
        }

        private void gvorderlist_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvorderlist.IsCurrentCellDirty)
            {
                gvorderlist.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void gvorderlist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //button3.PerformClick();
            Int32 _orderqty = 0;
            foreach (DataGridViewRow rw in gvorderlist.Rows)
            {
                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {
                    // _styleoreritemid = Convert.ToInt32(rw.Cells["styleorderitemid"].Value.ToString());
                }

            }

        }

        private void btnselectall_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow rw in gvbomlist.Rows)
            {
                rw.Cells[0].Value = true;
            }
        }

        decimal _finalqty = decimal.Zero;
        public decimal Calculate_totalqty_copy(Int32 _orderqty, string unit, string size, decimal _consuption, decimal _excess)
        {
            decimal _ttqty = decimal.Zero;
            decimal totalexces = decimal.Zero;

            totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

            _ttqty = Convert.ToDecimal(_orderqty) * _consuption;
            _ttqty = _ttqty * totalexces;

            //txtmoq.Text = _ttqty.ToString();
            //txtpurqty.Text = _ttqty.ToString();

            if (unit.ToUpper() == "PCS")
            {
                _ttqty = decimal.Round(_ttqty);

            }
            else if (unit.ToUpper() == "YARD")
            {
                _ttqty = decimal.Round(_ttqty);

            }
            else if (unit.ToUpper() == "GRS")
            {

                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(144.00);
                _ttqty = decimal.Round(_ttqty);
            }
            else if (unit.ToUpper() == "CONES")
            {
                if (size.Trim() == "40/2")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }
                else if (size.Trim() == "20/2")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }
                else if (size.Trim() == "20/4")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(2000.00);
                }
                else if (size.Trim() == "TKT-120")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }
                else if (size.Trim() == "TEX18")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }

                _ttqty = decimal.Round(_ttqty);

            }
            else if (unit.ToUpper() == "DOZEN")
            {

                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(12);
                _ttqty = decimal.Round(_ttqty);

            }
            else if (unit.ToUpper() == "BOX")
            {
                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(6000);
                _ttqty = decimal.Round(_ttqty);


            }
            else if (unit.ToUpper() == "COIL")
            {
                _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(35);
                _ttqty = decimal.Round(_ttqty);


            }
            else if (unit.ToUpper() == "CRTN")
            {
                decimal _totalqty = decimal.Zero;

                //_totalqty = Convert.ToInt32(txtttqty.Text);

                //totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;
                //ttqty = _totalqty / Convert.ToDecimal(_consuption);
                //_ttqty = Convert.ToDecimal(totalexces) * _totalqty;

                _totalqty = Convert.ToDecimal(_orderqty);
                totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;
                _totalqty = _totalqty / Convert.ToDecimal(_consuption);
                _totalqty = Convert.ToDecimal(totalexces) * _totalqty;
                _ttqty = _totalqty;
                _ttqty = decimal.Round(_ttqty);
            }

            return _ttqty;

        }
        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = gvbomlist.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void PasteClipboardValue()
        {
            //Show Error if no cell is selected
            if (gvbomlist.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(gvbomlist);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= gvbomlist.Columns.Count - 1 && iRowIndex <= gvbomlist.Rows.Count - 1)
                    {
                        DataGridViewCell cell = gvbomlist[iColIndex, iRowIndex];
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

        private DataGridViewCell GetStartCell1(DataGridView dgView)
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
        private void Clear_Grid_Check()
        {
            foreach (DataGridViewRow dr in gvbomlist.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    dr.Cells[0].Value = null;
                }
            }

            foreach (DataGridViewRow dr in gvorderlist.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    dr.Cells[0].Value = null;
                }
            }
        }

        private void btncopy_Click(object sender, EventArgs e)
        {
            if (chknewcopy.Checked == true)
            {
                copybomitemid_NEW();
            }
            else
            {
                copybomitemid();
            }
        }
        public Decimal Calculate_totalqty1(decimal _consuption, decimal _excess, Int32 _ORDERQTY1, string _size, string _unitpcs)
        {
            decimal _ttqty = decimal.Zero;
            decimal totalexces = decimal.Zero;

            totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;

            _ttqty = Convert.ToDecimal(_ORDERQTY1) * _consuption;
            _ttqty = _ttqty * totalexces;

            if (_size == null) { _size = "0"; }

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
                else if (_size.Trim() == "TEX120")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }
                else if (_size.Trim() == "TEX-18")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }
                else if (_size.Trim() == "TEX18")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(5000.00);
                }
                else if (_size.Trim() == "TEX30")
                {
                    _ttqty = Convert.ToDecimal(_ttqty) / Convert.ToDecimal(3000.00);
                }
                else if (_size.Trim() == "TEX-18")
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

                if (_consuption > 0)
                {
                    _totalqty = Convert.ToDecimal(_ORDERQTY1);
                    totalexces = Convert.ToDecimal(Convert.ToDecimal(_excess) + Convert.ToDecimal("100.00")) / 100;
                    _totalqty = _totalqty / Convert.ToDecimal(_consuption);
                    _totalqty = Convert.ToDecimal(totalexces) * _totalqty;
                    _ttqty = _totalqty;
                    _ttqty = decimal.Round(_ttqty);
                }


            }

            if (_unitpcs.ToUpper() == "MTR")
            {


                _ttqty = decimal.Round(_ttqty);
            }
            if (_unitpcs.ToUpper() == "YARD")
            {


                _ttqty = (Convert.ToDecimal(_ttqty)) / Convert.ToDecimal(0.9144); //MTR TO YARD
                _ttqty = decimal.Round(_ttqty, 2);
                _ttqty = decimal.Round(_ttqty);
            }

            return _ttqty;
        }
        private void copybomitemid()
        {
            Int32 _orderqty = 0;
            Int32 _styleorderitemid = 0;
            int i = 0;
            //string _color = "";
            //string _buyercolor = "";
            erpdbDataContext context = new erpdbDataContext();

            foreach (DataGridViewRow rw1 in gvorderlist.Rows)
            {


                if (Convert.ToBoolean(rw1.Cells[0].Value) == true)
                {
                    _orderqty = Convert.ToInt32(rw1.Cells["orderqty"].Value.ToString());
                    _styleorderitemid = Convert.ToInt32(rw1.Cells["styleorderitemid"].Value.ToString());
                    _color = (rw1.Cells["color"].Value.ToString());
                    _bcr = (rw1.Cells["BCR"].Value.ToString());


                    foreach (DataGridViewRow rw in gvbomlist.Rows)
                    {
                        if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                        {
                            string _etfno = string.Empty;
                            string _shade = string.Empty;
                            string _size = string.Empty;
                            //string _color = string.Empty;
                            //string _buyercolor = string.Empty;
                            string _itemref = string.Empty;
                            string _cmp = string.Empty;
                            string _excess = string.Empty;
                            string _count = string.Empty;
                            string _placement = string.Empty;
                            decimal _consuption = decimal.Zero;
                            string _gender = string.Empty;
                            decimal _TOTALREQUIREDQTY = decimal.Zero;
                            string _isallcolor = "NO";

                            _consuption = Convert.ToDecimal(rw.Cells["consuption"].Value);
                            _count = rw.Cells["COUNT"].Value.ToString();


                            Int32 _itemid = 0;
                            _itemid = Convert.ToInt32(rw.Cells["ITEMID"].Value.ToString());

                            _isallcolor = rw.Cells["isallcolor"].Value.ToString();

                            if (_isallcolor == "") { _isallcolor = "NO"; }
                            
                            DataTable getbomitemid = new DataTable();
                            BAL_booking bal = new BAL_booking();

                            getbomitemid = bal.getbomitemlistbyid("getbomitemlistbyid", _itemid, Convert.ToInt32(txtsearchbooking.Text));


                            if (getbomitemid.Rows.Count > 0)
                            {


                                if (getbomitemid.Rows[0]["placement"].ToString() == null) { _placement = ""; }
                                decimal _convervalue = decimal.Zero;



                                if (getbomitemid.Rows[0]["currencynam"].ToString() == "AED")
                                {
                                    _convervalue = Convert.ToDecimal(getbomitemid.Rows[0]["trimsunitprice"].ToString());
                                }
                                else
                                {
                                    _convervalue = Common.Get_currencyconversion(getbomitemid.Rows[0]["currencynam"].ToString());
                                    _convervalue = Convert.ToDecimal(getbomitemid.Rows[0]["trimsunitprice"].ToString()) * _convervalue;
                                }
                                decimal _excess1 = decimal.Zero;
                                if (getbomitemid.Rows[0]["excess"].ToString() != "")
                                {
                                    _excess1 = Convert.ToDecimal(getbomitemid.Rows[0]["excess"].ToString());
                                }
                                decimal _finalpurchqty = new decimal();
                                _finalpurchqty = Calculate_totalqty_copy(Convert.ToInt32(_orderqty), (getbomitemid.Rows[0]["unitinqty"].ToString()), (getbomitemid.Rows[0]["count"].ToString()), Convert.ToDecimal((getbomitemid.Rows[0]["consuption"].ToString())), _excess1);

                                string _STATUS = string.Empty;
                                _STATUS = "PENDING";

                                _TOTALREQUIREDQTY = Calculate_totalqty1(_consuption, _excess1, _orderqty, _size, (getbomitemid.Rows[0]["unitinqty"].ToString()));

                                try
                                {

                                    App_Code.createbomdetail c1 = new createbomdetail()
                                    {
                                        composition = (getbomitemid.Rows[0]["composition"].ToString()),
                                        itemreferencename = (getbomitemid.Rows[0]["REF"].ToString()),
                                        gender = (getbomitemid.Rows[0]["gender"].ToString()),
                                        currencyid = Convert.ToInt32(getbomitemid.Rows[0]["currencyid"].ToString()),
                                        currencynam = getbomitemid.Rows[0]["currencynam"].ToString().Trim().ToUpper(),
                                        styleorderid = Convert.ToInt32(comboBox1.Text.Trim().ToUpper()),
                                        trimssubcategoryid = Convert.ToInt32(getbomitemid.Rows[0]["trimssubcategoryid"].ToString()),
                                        styleorderitemid = Convert.ToInt32(_styleorderitemid),
                                        buyercolorref = _bcr,
                                        color = _color.Trim().ToUpper(),
                                        count = getbomitemid.Rows[0]["count"].ToString(),
                                        consuption = Convert.ToString(getbomitemid.Rows[0]["consuption"].ToString()),
                                        date = DateTime.Now.ToString("dd/MMM/yyyy"),
                                        excess = getbomitemid.Rows[0]["excess"].ToString(),
                                        lpono = null,
                                        grvno = "0",
                                        barcode = null,
                                        username = Common.username1,
                                        vesselselingdate = null,
                                        reserveqty = 0,
                                        reserveid = 0,
                                        orderqty = Convert.ToInt32(_orderqty),
                                        regid = Common.UserID,
                                        remark = "",
                                        shadereference = getbomitemid.Rows[0]["shadereference"].ToString(),
                                        size = getbomitemid.Rows[0]["count"].ToString(),
                                        status = _STATUS,
                                        sizeqty = 0,
                                        totalqty = Convert.ToDecimal(_finalpurchqty),
                                        trimsunitprice = Convert.ToDecimal(getbomitemid.Rows[0]["trimsunitprice"].ToString()),
                                        totaltrimsamt = Convert.ToDecimal(getbomitemid.Rows[0]["trimsunitprice"].ToString()) * Convert.ToDecimal(_finalpurchqty),
                                        unitinqty = (getbomitemid.Rows[0]["unitinqty"].ToString()),
                                        totalaed = Convert.ToDecimal(Convert.ToDecimal(_convervalue) * Convert.ToDecimal(_finalpurchqty)),
                                        placement = (getbomitemid.Rows[0]["placement"].ToString()),
                                        issizewise = "NO",
                                        itemid = _itemid,
                                        totalrequiredqty = _TOTALREQUIREDQTY,
                                        isallcolor = _isallcolor,

                                    };
                                    context.createbomdetails.InsertOnSubmit(c1);
                                    context.SubmitChanges();
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(ex.Message);
                                }

                            }
                        }
                    }
                }
            }
            MessageBox.Show("BOM COPY SUCESSFULLY");
            Clear_Grid_Check();
        }

        private void copybomitemid_NEW()
        {
            Int32 _orderqty = 0;
            Int32 _styleorderitemid = 0;
            int i = 0;
            //string _color = "";
            //string _buyercolor = "";
            erpdbDataContext context = new erpdbDataContext();

            foreach (DataGridViewRow rw1 in gvorderlist.Rows)
            {


                if (Convert.ToBoolean(rw1.Cells[0].Value) == true)
                {
                    _orderqty = Convert.ToInt32(rw1.Cells["orderqty"].Value.ToString());
                    _styleorderitemid = Convert.ToInt32(rw1.Cells["styleorderitemid"].Value.ToString());
                    _color = (rw1.Cells["color"].Value.ToString());
                    _bcr = (rw1.Cells["BCR"].Value.ToString());


                    foreach (DataGridViewRow rw in gvbomlist.Rows)
                    {
                        if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                        {
                            string _etfno = string.Empty;
                            string _shade = string.Empty;
                            string _size = string.Empty;
                            //string _color = string.Empty;
                            //string _buyercolor = string.Empty;
                            string _itemref = string.Empty;
                            string _cmp = string.Empty;
                            string _excess = string.Empty;
                            string _count = string.Empty;
                            string _placement = string.Empty;
                            decimal _consuption = decimal.Zero;
                            string _gender = string.Empty;
                            string _isallcolor = "NO";

                            _consuption = Convert.ToDecimal(rw.Cells["consuption"].Value);
                            _count = rw.Cells["COUNT"].Value.ToString();

                            Int32 _itemid = 0;
                            _itemid = Convert.ToInt32(rw.Cells["BOMITEMID"].Value.ToString());
                            Int32 _itemid1 = 0;
                            if (rw.Cells["ITEMID"].Value.ToString() != "")
                            {
                                _itemid1 = Convert.ToInt32(rw.Cells["ITEMID"].Value.ToString());
                            }
                            if (rw.Cells["isallcolor"].Value.ToString() != "")
                            {

                                _isallcolor = rw.Cells["isallcolor"].Value.ToString();
                            }
                            DataTable getbomitemid = new DataTable();
                            BAL_booking bal = new BAL_booking();

                            getbomitemid = bal.getbomitemlistbyid("getbomitemlistbyid1111", _itemid, Convert.ToInt32(txtsearchbooking.Text));


                            if (getbomitemid.Rows.Count > 0)
                            {
                                decimal _TRIMSUNITPRICE = decimal.Zero;
                                if (getbomitemid.Rows[0]["trimsunitprice"].ToString() != "")
                                {
                                    _TRIMSUNITPRICE = Convert.ToDecimal(getbomitemid.Rows[0]["trimsunitprice"].ToString());
                                }

                                if (getbomitemid.Rows[0]["placement"].ToString() == null) { _placement = ""; }
                                decimal _convervalue = decimal.Zero;



                                if (getbomitemid.Rows[0]["currencynam"].ToString() == "AED")
                                {
                                    _convervalue = Convert.ToDecimal(getbomitemid.Rows[0]["trimsunitprice"].ToString());
                                }
                                else
                                {
                                    _convervalue = Common.Get_currencyconversion(getbomitemid.Rows[0]["currencynam"].ToString());
                                    _convervalue = _TRIMSUNITPRICE * _convervalue;
                                }
                                decimal _excess1 = decimal.Zero;
                                if (getbomitemid.Rows[0]["excess"].ToString() != "")
                                {
                                    _excess1 = Convert.ToDecimal(getbomitemid.Rows[0]["excess"].ToString());
                                }
                                decimal _finalpurchqty = new decimal();
                                _finalpurchqty = Calculate_totalqty_copy(Convert.ToInt32(_orderqty), (getbomitemid.Rows[0]["unitinqty"].ToString()), (getbomitemid.Rows[0]["count"].ToString()), Convert.ToDecimal((getbomitemid.Rows[0]["consuption"].ToString())), _excess1);

                                string _STATUS = string.Empty;
                                _STATUS = "PENDING";

                                try
                                {

                                    App_Code.createbomdetail c1 = new createbomdetail()
                                    {

                                        composition = (getbomitemid.Rows[0]["composition"].ToString()),
                                        itemreferencename = (getbomitemid.Rows[0]["itemreferencename"].ToString()),
                                        gender = (getbomitemid.Rows[0]["gender"].ToString()),
                                        currencynam = getbomitemid.Rows[0]["currencynam"].ToString().Trim().ToUpper(),
                                        styleorderid = Convert.ToInt32(comboBox1.Text.Trim().ToUpper()),
                                        trimssubcategoryid = Convert.ToInt32(getbomitemid.Rows[0]["trimssubcategoryid"].ToString()),
                                        styleorderitemid = Convert.ToInt32(_styleorderitemid),
                                        buyercolorref = _bcr,
                                        color = _color.Trim().ToUpper(),
                                        count = getbomitemid.Rows[0]["count"].ToString(),
                                        consuption = Convert.ToString(getbomitemid.Rows[0]["consuption"].ToString()),
                                        date = DateTime.Now.ToString("dd/MMM/yyyy"),
                                        excess = getbomitemid.Rows[0]["excess"].ToString(),
                                        lpono = null,
                                        grvno = "0",
                                        barcode = null,
                                        username = Common.username1,
                                        vesselselingdate = null,
                                        reserveqty = 0,
                                        reserveid = 0,
                                        orderqty = Convert.ToInt32(_orderqty),
                                        regid = Common.UserID,
                                        remark = "",
                                        shadereference = getbomitemid.Rows[0]["shadereference"].ToString(),
                                        size = getbomitemid.Rows[0]["count"].ToString(),
                                        status = _STATUS,
                                        sizeqty = 0,
                                        totalqty = Convert.ToDecimal(_finalpurchqty),
                                        trimsunitprice = Convert.ToDecimal(_TRIMSUNITPRICE),
                                        totaltrimsamt = Convert.ToDecimal(_TRIMSUNITPRICE) * Convert.ToDecimal(_finalpurchqty),
                                        unitinqty = (getbomitemid.Rows[0]["unitinqty"].ToString()),
                                        totalaed = Convert.ToDecimal(Convert.ToDecimal(_convervalue) * Convert.ToDecimal(_finalpurchqty)),
                                        placement = (getbomitemid.Rows[0]["placement"].ToString()),
                                        issizewise = "NO",
                                        //itemid = Convert.ToInt32(getbomitemid.Rows[0]["ITEMID"].ToString()),
                                        etfno = (getbomitemid.Rows[0]["ETFNO"].ToString()),
                                        itemid = _itemid1,
                                        isallcolor = _isallcolor,
                                    };
                                    context.createbomdetails.InsertOnSubmit(c1);
                                    context.SubmitChanges();
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(ex.Message);
                                }



                            }
                        }
                    }
                }
            }
            MessageBox.Show("BOM COPY SUCESSFULLY");
            Clear_Grid_Check();
        }
        private void gvbomlist_KeyDown(object sender, KeyEventArgs e)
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

        private void copybomlistitem_Load(object sender, EventArgs e)
        {

        }

        private void chknewcopy_CheckedChanged(object sender, EventArgs e)
        {
            if (chknewcopy.Checked == true)
            {
                BIND_BOMLIST_new(Convert.ToInt32(txtsearchbooking.Text));
            }
            else if (chknewcopy.Checked == false)
            {
                BIND_BOMLIST(Convert.ToInt32(txtsearchbooking.Text));

            }
            Clear_Grid_Check();
        }
    }
}

