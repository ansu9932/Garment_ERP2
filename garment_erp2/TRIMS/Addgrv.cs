using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;


namespace garment_erp2.Trims
{
    public partial class Addgrv : Form
    {
        public Addgrv()
        {
            InitializeComponent();
        }
        private void txtsearchlpono_TextChanged(object sender, EventArgs e)
        {
            //if (Validation_GRVAPPROVAL().Equals(true))
            //{
            //    if (txtsearchlpono.Text != "")
            //    {
            //        searchtrims(Convert.ToInt32(txtsearchlpono.Text));
            //    }
            //    else
            //    {
            //        MessageBox.Show("Required Purchase No", "PURCHASE NO", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //        txtsearchlpono.Text = ""; txtsearchlpono.Focus();

            //    }
            //}
            //if (txtsearchlpono.Text != "")
            //{


            //    var getlpodetails = (from x in context.trimsorderdetails
            //                         join x3 in context.trimsorderitemdetails
            //                         on x.lpono equals x3.lpono
            //                         join x2 in context.trimssupplierdetails
            //                         on x.supplierid equals x2.supplierid
            //                         join x4 in context.trimssubcategorydetails
            //                         on x3.trimssubcategoryid equals x4.trimssubcategoryid
            //                         where x3.lpono == Convert.ToInt32(txtsearchlpono.Text) && x.isactive == true && (x.status.ToUpper() == "APPROVED" || x.status.ToUpper() == "IN HOUSE")
            //                         select new
            //                         {

            //                             x.lpono,
            //                             x.date,
            //                             x4.subcategoryname,
            //                             x3.moq,
            //                             x2.suppliername,
            //                             x2.type,
            //                             x3.color,
            //                             x3.itemreferenceno,
            //                             x3.shadereferenceno,
            //                             x3.size,
            //                             x3.description,
            //                             x3.dimention,
            //                             x3.eano,
            //                             x3.styleno,
            //                             x3.unitinprice,
            //                             x3.unitinqty,
            //                             x.bookno,
            //                             x3.currencyname,
            //                             x3.totalamt,
            //                             x3.lpoitemid,

            //                         }).ToList();
            //    if (getlpodetails.Count() > 0)
            //    {

            //        gvtrimsorderdetails.DataSource = getlpodetails;

            //    }
            //    else
            //    {

            //        gvtrimsorderdetails.DataSource = null;

            //        var getlpodetails1 = (from x in context.trimsorderdetails
            //                              join x3 in context.createbomdetails
            //                              on x.lpono equals Convert.ToInt32(x3.lpono)
            //                              join x2 in context.trimssupplierdetails
            //                              on x.supplierid equals x2.supplierid
            //                              join x4 in context.trimssubcategorydetails
            //                              on x3.trimssubcategoryid equals x4.trimssubcategoryid
            //                              where x3.lpono == (txtsearchlpono.Text) && x.isactive == true && (x.status.ToUpper() == "APPROVED" || x.status.ToUpper() == "IN HOUSE")

            //                              select new
            //                              {

            //                                  x.lpono,
            //                                  x.date,
            //                                  x4.subcategoryname,
            //                                  moq = x3.totalqty,
            //                                  x.bookno,
            //                                  x2.suppliername,
            //                                  x2.type,
            //                                  itemreferenceno = x3.itemreferencename,
            //                                  shadereferenceno = x3.shadereference,
            //                                  x3.size,
            //                                  x3.color,
            //                                  description = "",//x3.description,
            //                                  dimention = "",//x3.dimention,
            //                                  eano = "",//x3.eano,
            //                                  styleno = "",//x3.styleno,
            //                                  unitinprice = x3.trimsunitprice,
            //                                  x3.unitinqty,
            //                                  currencyname = x3.currencynam,
            //                                  totalamt = x3.totaltrimsamt,
            //                                  lpoitemid = x3.bomitemid,

            //                              }).ToList();

            //        gvtrimsorderdetails.DataSource = getlpodetails1;


            //    }
            //}
        }
        public void searchtrims(Int32 lpono)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            gvtrimsorderdetails.DataSource = null;

            dt = bal.GetPOSheet("gettrimsorderdetailsbynew", Convert.ToInt32(txtsearchlpono.Text));
            if (dt.Rows.Count == 0)
            {
                dt = bal.GetPOSheet("gettrimsorderdetailsbyold", Convert.ToInt32(txtsearchlpono.Text));

            }
            if (dt.Rows.Count > 0)
            {
                gvtrimsorderdetails.DataSource = dt;

                Common.gridcolor1(gvtrimsorderdetails);


            }

        }
        public string GETMERCHANTNAMEBYLPONO()
        {
            string _username = string.Empty;
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.getmerchantnamebylpono("getmerchantnamebylpono", Convert.ToInt32(txtsearchlpono.Text));
            _username = dt.Rows[0][0].ToString();
            return _username;

        }
        private bool Validation_GRVAPPROVAL()
        {
            bool flag = false;

            try
            {

                if (txtsearchlpono.Text.ToString().Trim() == "" || txtsearchlpono.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Purchase No", "PURCHASE NO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtsearchlpono.Text = ""; txtsearchlpono.Focus();

                }
                else
                {
                    BAL_booking BAL = new BAL_booking();
                    DataTable DT = new DataTable();
                    DT = BAL.gettrimsorderdetailsbynew("gettrimsorderdetailsbynew", Convert.ToInt32(txtsearchlpono.Text));
                    if (DT.Rows.Count > 0)
                    {
                        flag = true;
                    }
                    else
                    {
                        string _uname = string.Empty;
                        _uname = GETMERCHANTNAMEBYLPONO();

                        MessageBox.Show("NOT ALLOWED TO GENERATE GRV VOUCHER WITHOUT APPROVAL !, KINDLY CHECK WITH CONCERN  MERCHANDISER " + _uname.ToUpper() + " ", "GRV PURCHASE NO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        flag = false;
                    }

                }
            }
            catch (Exception ex)
            { MessageBox.Show(ex.Message, "Error"); }

            return flag;
        }
        private void btncompany_Click(object sender, EventArgs e)
        {
            //if (Validation_GRVAPPROVAL().Equals(true))
            //{
            if (txtsearchlpono.Text != "")
            {
                searchtrims(Convert.ToInt32(txtsearchlpono.Text));
            }
            else
            {
                MessageBox.Show("Required Purchase No", "PURCHASE NO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtsearchlpono.Text = ""; txtsearchlpono.Focus();

            }
            //}
        }

        private void Addgrv_Load(object sender, EventArgs e)
        {
            Control_tabindex();
            btngrvadd.Enabled = false;
            button1.Enabled = true; button2.Enabled = false;
            txtsearchlpono.TabIndex = 0;
            txtsearchlpono.Focus();
            Bind_Grid();
        }

        private void Control_tabindex()
        {
            txtsearchlpono.TabIndex = 0;
            gvtrimsorderdetails.TabIndex = 1;
            button1.TabIndex = 2;
            button2.TabIndex = 3;
            button3.TabIndex = 4;
            gvgrvdetails.TabIndex = 5;
            btngrvadd.TabIndex = 6;

        }
        private bool nonNumberEntered = false;
        private void txtsearchlpono_KeyDown(object sender, KeyEventArgs e)
        {
            // Initialize the flag to false.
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
            if (e.KeyCode == Keys.Enter)
            {
                // if (Validation_GRVAPPROVAL().Equals(true))
                //{
                if (txtsearchlpono.Text != "")
                {
                    searchtrims(Convert.ToInt32(txtsearchlpono.Text));
                }
                else
                {
                    MessageBox.Show("Required Purchase No", "PURCHASE NO", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtsearchlpono.Text = ""; txtsearchlpono.Focus();

                }
                //}
            }
        }

        private void txtsearchlpono_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (nonNumberEntered == true)
            {
                MessageBox.Show("Please Enter  Numberic Value Only...", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                e.Handled = true;
                txtsearchlpono.Focus();
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //select all gvtrimsorderdetails 

            foreach (DataGridViewRow dr in gvtrimsorderdetails.Rows)
            {

                dr.Cells[0].Value = true;
                button2.Enabled = true;

            }


        }
        private void Clear_Grid_Check()
        {
            foreach (DataGridViewRow dr in gvtrimsorderdetails.Rows)
            {
                if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                {
                    dr.Cells[0].Value = null;
                }
            }
        }
        public Int32 Getbookno(Int32 _bookitemid)
        {
            garment_erp2.App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            Int32 _bookno = 0;
            var getgrvdetails = (from x in context.fabricpurchaseitemorders
                                 where x.bookitemid == _bookitemid
                                 select new
                                 {
                                     x.bookno
                                 }).ToList();
            _bookno = Convert.ToInt32(getgrvdetails[0].bookno);
            return _bookno;
        }
        private void Bind_Grid()
        {
            garment_erp2.App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

            var getgrvdetails = (from x in context.trimsgoodsreceiveditemdetails
                                 where x.grvno == 0 && x.regid == Common.UserID && x.physicalstock == "NO"
                                 select x).ToList();
            gvgrvdetails.DataSource = getgrvdetails;
            Common.gridcolor1(gvgrvdetails);

        }
        private void button2_Click(object sender, EventArgs e)
        {
            Common c = new Common();
            BAL_booking bal = new BAL_booking();
            DataTable grvdt = new DataTable();

            decimal _receivedqty = decimal.Zero;
            decimal _balanceqty = decimal.Zero;
            decimal _shortageqty = decimal.Zero;
            decimal _excessqty = decimal.Zero;

            DataTable dt1 = new DataTable();
            Int32 _lpoitemid = 0;
            string _sizeqty = "0";
            string _stylename = string.Empty;

            garment_erp2.App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            if (txtsearchlpono.Text != "")
            {

                grvdt = new DataTable();
                grvdt = bal.IU_fabricdetails3("getgrvdetailsbypurchaseno1", Convert.ToInt32(txtsearchlpono.Text));
                if (grvdt.Rows.Count > 0)
                {

                    if (DialogResult.Yes == MessageBox.Show("Already generated grv no ( " + grvdt.Rows[0]["grvno"].ToString() + " ) under this lpono, please check trims stock details ?,do you want to generate new grv no same lpo no ?", "Alert?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                    {

                        foreach (DataGridViewRow dr in gvtrimsorderdetails.Rows)
                        {
                            if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                            {
                                if (Convert.ToString(dr.Cells[1].Value).ToString() != "")
                                {
                                    _lpoitemid = Convert.ToInt32(dr.Cells["lpoitemid"].Value.ToString().Trim());
                                    _receivedqty = Convert.ToDecimal(dr.Cells[1].Value.ToString().Trim()); //receivedqty
                                    _balanceqty = Convert.ToDecimal(dr.Cells["BALQTY"].Value.ToString().Trim());

                                    dt1 = bal.GetPOSheet("gettrimsorderdetailsbyoldlpoitemid", Convert.ToInt32(_lpoitemid));
                                    _sizeqty = "0";
                                    if (dt1.Rows.Count == 0)
                                    {
                                        dt1 = null;
                                        dt1 = bal.GetPOSheet("gettrimsorderdetailsbynewlpoitemid", Convert.ToInt32(_lpoitemid));
                                    }

                                    for (int j = 0; j < dt1.Rows.Count; j++)
                                    {
                                        //receivedqty = _receivedqty + Convert.ToDecimal(dt1.Rows[j][1].ToString());

                                        //_shortageqty = Convert.ToDecimal(dr.Cells["moq"].Value.ToString()) - _receivedqty;

                                        if (_sizeqty == "A")
                                        {
                                            _sizeqty = "0";
                                        }
                                        decimal _conversionvalue = decimal.Zero;
                                        if (dt1.Rows[0]["currencyname"].ToString().Trim() == "AED")
                                        {
                                            _conversionvalue = Convert.ToDecimal(3.675);
                                        }
                                        else
                                        {
                                            _conversionvalue = Common.Get_currencyconversion(dt1.Rows[0]["currencyname"].ToString().Trim());
                                            _conversionvalue = _conversionvalue * Convert.ToDecimal(dt1.Rows[0]["unitinprice"].ToString().Trim());
                                        }
                                        trimsgoodsreceiveditemdetail g = new trimsgoodsreceiveditemdetail()
                                        {

                                            date = DateTime.Now.ToString("dd/MM/yyyy"),
                                            unitinprice = Convert.ToDecimal(dt1.Rows[j]["unitinprice"].ToString()),
                                            totalamt = _balanceqty * Convert.ToDecimal(dt1.Rows[j]["unitinprice"].ToString()),   //Convert.ToDecimal(dt1.Rows[j]["totalamt"].ToString()),
                                            totalaedamt = decimal.Round((_balanceqty * Convert.ToDecimal(_conversionvalue)), 2),
                                            color = dt1.Rows[j]["color"].ToString().Trim(),
                                            composition = dt1.Rows[j]["composition"].ToString().Trim(),
                                            currencyname = dt1.Rows[j]["currencyname"].ToString().Trim(),
                                            gender = dt1.Rows[j]["gender"].ToString().Trim(),
                                            grvno = 0,
                                            itemname = dt1.Rows[j]["subcategoryname"].ToString().Trim(),
                                            itemreferencename = dt1.Rows[j]["itemreferencename"].ToString().Trim(),
                                            lpoitemid = _lpoitemid,
                                            lpono = Convert.ToInt32(dt1.Rows[j]["lpono"].ToString().Trim()),
                                            orderqty = Convert.ToDecimal(dt1.Rows[j]["moq"].ToString().Trim()),
                                            purchasename = dt1.Rows[j]["purchasename"].ToString().Trim(),
                                            receivedqty = _receivedqty,
                                            shadereferencename = dt1.Rows[j]["shadereferencename"].ToString().Trim(),
                                            shorageqty = Convert.ToInt32(_shortageqty),
                                            size = dt1.Rows[j]["size"].ToString().Trim(),
                                            stockstatus = dt1.Rows[j]["stockstatus"].ToString().Trim(),
                                            sizeqty = Convert.ToInt32(_sizeqty),
                                            supliername = dt1.Rows[j]["suppliername"].ToString().Trim(),
                                            suppliername = dt1.Rows[j]["suppliername"].ToString().Trim(),
                                            unitinqty = dt1.Rows[j]["unitinqty"].ToString().Trim(),
                                            regid = Common.UserID,
                                            physicalstock = "NO",
                                            acutalreceivedqty = _receivedqty,
                                            itemid = Convert.ToInt32(dt1.Rows[j]["itemid"].ToString().Trim()),
                                        };
                                        context.trimsgoodsreceiveditemdetails.InsertOnSubmit(g);
                                        context.SubmitChanges();
                                        Bind_Grid();

                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    dt1 = new DataTable();
                    grvdt = new DataTable();
                    foreach (DataGridViewRow dr in gvtrimsorderdetails.Rows)
                    {

                        if (Convert.ToBoolean(dr.Cells[0].Value) == true) //Cells[0] Because in cell 0th cell we have added checkbox
                        {
                            if (Convert.ToString(dr.Cells[1].Value).ToString() != "")
                            {
                                _lpoitemid = Convert.ToInt32(dr.Cells["lpoitemid"].Value.ToString().Trim());
                                _receivedqty = Convert.ToDecimal(dr.Cells[1].Value.ToString().Trim()); //receivedqty
                                _balanceqty = Convert.ToDecimal(dr.Cells["BALQTY"].Value.ToString().Trim());

                                if (Convert.ToInt32(dr.Cells["RESERVEQTY"].Value.ToString()) == 0)
                                {
                                    _balanceqty = _receivedqty;
                                }
                                else
                                {
                                    _balanceqty = Convert.ToDecimal(dr.Cells["BALQTY"].Value.ToString().Trim());
                                    if (_receivedqty < _balanceqty) { _balanceqty = _receivedqty; }
                                    if (_balanceqty <= 0) { _balanceqty = 0; }
                                }
                                dt1 = bal.GetPOSheet("gettrimsorderdetailsbyoldlpoitemid", Convert.ToInt32(_lpoitemid));
                                if (dt1.Rows.Count == 0)
                                {
                                    dt1 = null;
                                    dt1 = bal.GetPOSheet("gettrimsorderdetailsbynewlpoitemid", Convert.ToInt32(_lpoitemid));
                                    _sizeqty = Convert.ToString(dt1.Rows[0]["sizeqty"].ToString());
                                }
                                for (int j = 0; j < dt1.Rows.Count; j++)
                                {
                                    //_receivedqty = Convert.ToDecimal(dt1.Rows[j][1].ToString());
                                    if (Convert.ToDecimal(dr.Cells["moq"].Value.ToString()) < _receivedqty) //1000  500
                                    {
                                        _excessqty = _receivedqty - Convert.ToDecimal(dr.Cells["moq"].Value.ToString());
                                    }
                                    else
                                    {
                                        _shortageqty = Convert.ToDecimal(dr.Cells["moq"].Value.ToString().Trim()) - _receivedqty;
                                    }

                                    trimsgoodsreceiveditemdetail g = new trimsgoodsreceiveditemdetail()
                                    {

                                        date = DateTime.Now.ToString("dd/MM/yyyy"),
                                        unitinprice = Convert.ToDecimal(dt1.Rows[j]["unitinprice"].ToString().Trim()),
                                        totalamt = _balanceqty * Convert.ToDecimal(dt1.Rows[j]["unitinprice"].ToString().Trim()),   //Convert.ToDecimal(dt1.Rows[j]["totalamt"].ToString()),
                                        totalaedamt = Convert.ToDecimal(3.675) * (_balanceqty * Convert.ToDecimal(dt1.Rows[j]["unitinprice"].ToString())),
                                        //(Convert.ToDecimal(3.675) * Convert.ToDecimal(dt1.Rows[j]["totalamt"].ToString())),
                                        //bookno = Convert.ToInt32(dt1.Rows[j]["bookno"].ToString()),
                                        color = dt1.Rows[j]["color"].ToString().Trim(),
                                        composition = dt1.Rows[j]["composition"].ToString().Trim(),
                                        currencyname = dt1.Rows[j]["currencyname"].ToString().Trim(),
                                        gender = dt1.Rows[j]["gender"].ToString(),
                                        grvno = 0,
                                        //grvstatus = dt1.Rows[j]["grvstatus"].ToString(),
                                        //invoiceno = dt1.Rows[j]["invoiceno"].ToString(),
                                        itemname = dt1.Rows[j]["subcategoryname"].ToString().Trim(),
                                        itemreferencename = dt1.Rows[j]["itemreferencename"].ToString().Trim(),
                                        lpoitemid = _lpoitemid,
                                        lpono = Convert.ToInt32(dt1.Rows[j]["lpono"].ToString().Trim()),
                                        orderqty = Convert.ToDecimal(dt1.Rows[j]["moq"].ToString().Trim()),
                                        //pono = dt1.Rows[j]["pono"].ToString(),
                                        purchasename = dt1.Rows[j]["purchasename"].ToString().Trim(),
                                        receivedqty = _balanceqty,
                                        shadereferencename = dt1.Rows[j]["shadereferencename"].ToString().Trim(),
                                        shorageqty = Convert.ToInt32(_shortageqty),
                                        size = dt1.Rows[j]["size"].ToString().Trim(),
                                        stockstatus = dt1.Rows[j]["stockstatus"].ToString().Trim(),
                                        sizeqty = Convert.ToInt32(_sizeqty),
                                        //stylename = dt1.Rows[j]["stylename"].ToString(),
                                        supliername = dt1.Rows[j]["suppliername"].ToString().Trim(),
                                        suppliername = dt1.Rows[j]["suppliername"].ToString().Trim(),
                                        unitinqty = dt1.Rows[j]["unitinqty"].ToString().Trim(),
                                        regid = Common.UserID,
                                        physicalstock = "NO",
                                        acutalreceivedqty = _receivedqty,
                                        itemid = Convert.ToInt32(dt1.Rows[j]["itemid"].ToString().Trim()),
                                    };
                                    context.trimsgoodsreceiveditemdetails.InsertOnSubmit(g);
                                    context.SubmitChanges();
                                    Bind_Grid();
                                }

                            }
                        }

                    }
                }
                Clear_Grid_Check();
            }
        }

        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = gvtrimsorderdetails.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void PasteClipboardValue()
        {
            //Show Error if no cell is selected
            if (gvtrimsorderdetails.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(gvtrimsorderdetails);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= gvtrimsorderdetails.Columns.Count - 1 && iRowIndex <= gvtrimsorderdetails.Rows.Count - 1)
                    {
                        DataGridViewCell cell = gvtrimsorderdetails[iColIndex, iRowIndex];
                        //Copy to selected cells if 'chkPasteToSelectedCells' is checked
                        //if ((chkPasteToSelectedCells.Checked && cell.Selected) ||
                        //    (!chkPasteToSelectedCells.Checked))
                        //    cell.Value = cbValue[rowKey][cellKey];


                        if ((cell.Selected))
                            cell.Value = cbValue[rowKey][cellKey].Trim().ToString();
                    }
                    iColIndex++;
                }
                iRowIndex++;
            }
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
        private void INSER_ETMHISTRY(int _lpoitemid)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            var getgrvdetails = (from x in context.trimsgoodsreceiveditemdetails
                                 where x.grvno == 0 && x.lpoitemid == _lpoitemid && x.regid == Common.UserID
                                 select x).ToList();
            if (getgrvdetails.Count() > 0)
            {
                for (int j = 0; j < getgrvdetails.Count(); j++)
                {
                    App_Code.temp_trimshistryreport tm = new temp_trimshistryreport()
                    {

                        inhousedate = DateTime.Now.ToString("dd/MMM/yyyy"),
                        bomitemid = Convert.ToInt32(getgrvdetails[j].lpoitemid),
                        factoryname = Common.Factoryname,
                        inhouseqty = getgrvdetails[j].acutalreceivedqty.ToString(),
                        pono = "-",
                        issuedqty = "0",
                        lpono = getgrvdetails[j].lpono.ToString(),
                        regid = Common.UserID,


                    };
                    context.temp_trimshistryreports.InsertOnSubmit(tm);
                    context.SubmitChanges();
                }
            }
        }

        private bool Validation_grv()
        {
            bool flag = false;

            try
            {

                if (txtinvoiceno.Text.ToString().Trim() == "" || txtinvoiceno.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Invoice Number!"); txtinvoiceno.Focus();
                }
                else if (txtlocation.Text.ToString().Trim() == "" || txtlocation.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Location!"); txtlocation.Focus();
                }
                else if (textBox1.Text.ToString().Trim() == "" || textBox1.Text.ToString().Trim() == null)
                {
                    MessageBox.Show("Required Deleverynote !"); textBox1.Focus();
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

        private void btngrvadd_Click(object sender, EventArgs e)
        {
            //grv number generated...

            erpdbDataContext context = new erpdbDataContext();

            if (chkupdate.Checked == true)
            {
                Int32 _lpoitemid = 0;
                foreach (DataGridViewRow dr in gvgrvdetails.Rows)
                {
                    if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                    {
                        _lpoitemid = Convert.ToInt32(dr.Cells["lpoitemid"].Value.ToString());

                        INSER_ETMHISTRY(_lpoitemid);

                        var getgrvdetails = (from x in context.trimsgoodsreceiveditemdetails
                                             where x.grvno == 0 && x.lpoitemid == _lpoitemid && x.regid == Common.UserID
                                             select x).ToList();
                        if (getgrvdetails.Count() > 0)
                        {
                            foreach (trimsgoodsreceiveditemdetail g1 in getgrvdetails)
                            {
                                g1.invoiceno = txtinvoiceno.Text.Trim().ToUpper();
                                g1.grvno = Convert.ToInt32(TXTUPDATEGRVNO.Text);
                                context.SubmitChanges();
                            }

                            var getupdatestatus = (from x in context.trimsorderitemdetails
                                                   where x.lpoitemid == _lpoitemid
                                                   select x).ToList();
                            if (getupdatestatus.Count() > 0)
                            {
                                foreach (trimsorderitemdetail g11 in getupdatestatus)
                                {

                                    g11.status = "IN HOUSE";
                                    context.SubmitChanges();
                                }
                            }

                            var getupdatestatus1 = (from x in context.createbomdetails
                                                    where x.bomitemid == _lpoitemid
                                                    select x).ToList();
                            if (getupdatestatus1.Count() > 0)
                            {
                                foreach (createbomdetail g11 in getupdatestatus1)
                                {

                                    g11.status = "IN HOUSE";
                                    g11.grvno = TXTUPDATEGRVNO.Text.ToString();
                                    g11.invoiceno = txtinvoiceno.Text.Trim().ToUpper();

                                    context.SubmitChanges();
                                }
                            }

                            var update = (from x in context.trimsorderdetails
                                          where x.lpono == Convert.ToInt32(dr.Cells["lpono"].Value.ToString())
                                          select x).ToList();
                            if (update.Count() > 0)
                            {
                                foreach (trimsorderdetail g111 in update)
                                {
                                    g111.status = "IN HOUSE";
                                    context.SubmitChanges();
                                }
                            }


                            BAL_booking bal = new BAL_booking();
                            DataTable dtupdate = new DataTable();
                            dtupdate = null;
                            dtupdate = bal.GETPACKINGLISTbyhitid("getgrvqtydetails1", _lpoitemid);
                            if (dtupdate.Rows.Count > 0)
                            {
                                decimal _grvqty = decimal.Zero;
                                _grvqty = Convert.ToDecimal(dtupdate.Rows[0]["acutalreceivedqty"].ToString());
                                bal = new BAL_booking();
                                DataTable dt1 = new DataTable();
                                dt1 = bal.updatervqtyupdate1("updatervqtyupdate11", Convert.ToInt32(dtupdate.Rows[0]["lpoitemid"].ToString()), _grvqty);


                            }

                        }

                    }
                }
                //jsCall(g.grvno + " NUMBER GENERATED");
                MessageBox.Show(TXTUPDATEGRVNO.Text + " UPDATE SUCCESSFULLY", "UPDATE GRV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                gvgrvdetails.DataSource = null;
                gvtrimsorderdetails.DataSource = null;
                txtsearchlpono.Text = "";
                txtsearchlpono.Focus();
                txtinvoiceno.Text = "";
                txtlocation.Text = "";
                textBox1.Text = "";
            }
            if (Validation_grv().Equals(true))
            {
                trimsgoodreceiveddetail g = new trimsgoodreceiveddetail()
                {
                    invoiceno = txtinvoiceno.Text.Trim().ToUpper(),
                    date = DateTime.Now.ToString("dd/MM/yyyy"),
                    location = txtlocation.Text.Trim().ToUpper(),
                    regid = Common.UserID,
                    deleverynotedate = textBox1.Text.Trim().ToUpper(),
                    username = Common.username,


                };
                context.trimsgoodreceiveddetails.InsertOnSubmit(g);
                context.SubmitChanges();

                if (g.grvno > 0)
                {
                    Int32 _lpoitemid = 0;
                    foreach (DataGridViewRow dr in gvgrvdetails.Rows)
                    {

                        if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                        {
                            _lpoitemid = Convert.ToInt32(dr.Cells["lpoitemid"].Value.ToString());

                            INSER_ETMHISTRY(_lpoitemid);
                            var getgrvdetails = (from x in context.trimsgoodsreceiveditemdetails
                                                 where x.grvno == 0 && x.lpoitemid == _lpoitemid && x.regid == Common.UserID
                                                 select x).ToList();
                            if (getgrvdetails.Count() > 0)
                            {
                                foreach (trimsgoodsreceiveditemdetail g1 in getgrvdetails)
                                {
                                    g1.invoiceno = txtinvoiceno.Text.Trim().ToUpper();
                                    g1.grvno = g.grvno;
                                    context.SubmitChanges();
                                }

                                var update = (from x in context.trimsorderdetails
                                              where x.lpono == Convert.ToInt32(txtsearchlpono.Text)
                                              select x).ToList();
                                if (update.Count() > 0)
                                {
                                    foreach (trimsorderdetail g111 in update)
                                    {

                                        g111.status = "IN HOUSE";
                                        context.SubmitChanges();
                                    }
                                }
                                var getupdatestatus = (from x in context.trimsorderitemdetails
                                                       where x.lpoitemid == _lpoitemid
                                                       select x).ToList();
                                if (getupdatestatus.Count() > 0)
                                {
                                    foreach (trimsorderitemdetail g11 in getupdatestatus)
                                    {

                                        g11.status = "IN HOUSE";
                                        context.SubmitChanges();
                                    }
                                }
                                var getupdatestatus1 = (from x in context.createbomdetails
                                                        where x.bomitemid == _lpoitemid
                                                        select x).ToList();
                                if (getupdatestatus1.Count() > 0)
                                {
                                    foreach (createbomdetail g11 in getupdatestatus1)
                                    {

                                        g11.status = "IN HOUSE";
                                        g11.grvno = g.grvno.ToString();
                                        context.SubmitChanges();
                                    }
                                }
                                BAL_booking bal = new BAL_booking();
                                DataTable dt = new DataTable();
                                dt = null;
                                decimal _grvqty = decimal.Zero;
                                dt = bal.GETPACKINGLISTbyhitid("getgrvqtydetails1", _lpoitemid);
                                if (dt.Rows.Count > 0)
                                {
                                    if (dt.Rows[0]["acutalreceivedqty"].ToString() != "")
                                    {
                                        _grvqty = Convert.ToDecimal(dt.Rows[0]["acutalreceivedqty"].ToString());
                                        bal = new BAL_booking();
                                        DataTable dt1 = new DataTable();
                                        dt1 = bal.updatervqtyupdate1("updatervqtyupdate11", Convert.ToInt32(dt.Rows[0]["lpoitemid"].ToString()), _grvqty);
                                    }

                                }
                            }

                        }



                    }
                    //jsCall(g.grvno + " NUMBER GENERATED");
                    MessageBox.Show(g.grvno + " NUMBER GENERATED", "GRV", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    gvgrvdetails.DataSource = null;
                    gvtrimsorderdetails.DataSource = null;
                    txtsearchlpono.Text = "";
                    txtsearchlpono.Focus();
                    txtinvoiceno.Text = "";
                    txtlocation.Text = "";
                    textBox1.Text = "";
                }

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvgrvdetails.Rows)
            {

                dr.Cells[0].Value = true;
                btngrvadd.Enabled = true;

            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();

            try
            {
                if (DialogResult.Yes == MessageBox.Show("You want to delete this record?", "Delete Record?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    int i = 0;
                    foreach (DataGridViewRow dr in gvgrvdetails.Rows)
                    {
                        if (dr.Cells[0].Value != null)
                        {
                            i = i + 1;
                        }
                    }

                    Int32 _lpoitemid = 0;
                    foreach (DataGridViewRow dr in gvgrvdetails.Rows)
                    {
                        if (dr.Cells[0].Value != null) //Cells[0] Because in cell 0th cell we have added checkbox
                        {
                            if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                            {
                                _lpoitemid = Convert.ToInt32(dr.Cells["grvitemid"].Value.ToString());


                                var getitembookeddetails = (from x in context.trimsgoodsreceiveditemdetails
                                                            where x.grvitemid == _lpoitemid
                                                            select x).ToList();
                                if (getitembookeddetails.Count() > 0)
                                {
                                    foreach (trimsgoodsreceiveditemdetail bitem in getitembookeddetails)
                                    {
                                        context.trimsgoodsreceiveditemdetails.DeleteOnSubmit(bitem);
                                    }
                                    try
                                    {
                                        context.SubmitChanges();


                                    }
                                    catch (Exception e1)
                                    {
                                        Console.WriteLine(e1);
                                    }

                                }


                            }
                        }
                    }

                }
                MessageBox.Show("DELETE DATA SUCCESSFULLY", "DELETE RECORD", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Bind_Grid();
                Clear_Grid_Check();
            }


            catch (Exception ex)
            {
                Clear_Grid_Check();
                MessageBox.Show(ex.Message, "Error");
            }

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvgrvdetails.Rows)
            {

                dr.Cells[0].Value = false;
                btngrvadd.Enabled = false;

            }
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvgrvdetails.Rows)
            {

                dr.Cells[0].Value = false;
                btngrvadd.Enabled = false;

            }

        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in gvtrimsorderdetails.Rows)
            {

                dr.Cells[0].Value = false;
                button2.Enabled = false;

            }
        }

        private void Addgrv_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode == Keys.Escape)
            { this.Close(); }
        }

        private void gvtrimsorderdetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void TXTUPDATEGRVNO_TextChanged(object sender, EventArgs e)
        {

        }

        private void chkupdate_CheckedChanged(object sender, EventArgs e)
        {
            if (chkupdate.Checked == true)
            {
                TXTUPDATEGRVNO.Visible = true;
            }
            else
            {
                TXTUPDATEGRVNO.Visible = false;
            }
        }

        private void gvtrimsorderdetails_KeyDown(object sender, KeyEventArgs e)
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

        private void gvtrimsorderdetails_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvgrvdetails_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
