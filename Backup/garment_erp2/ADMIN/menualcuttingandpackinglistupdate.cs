using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.ADMIN
{
    public partial class menualcuttingandpackinglistupdate : Form
    {
        public menualcuttingandpackinglistupdate()
        {
            InitializeComponent();
            gvratio.ColumnCount = 5;
            gvratio.Columns[0].HeaderText = "SIZE";
            gvratio.Columns[1].HeaderText = "PERPCS";
            gvratio.Columns[2].HeaderText = "UPDATEQTY";
            gvratio.Columns[3].HeaderText = "FROM";
            gvratio.Columns[4].HeaderText = "TO";

        }

        public Int32 getpoid(Int32 _mid, string _pono, string _color)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            Int32 _poid = 0;
            dt = bal.getpoidandhitidbyponoandcolor("getpoidandhitidbyponoandcolor", Convert.ToInt32(_mid), _pono.Trim().ToUpper(), _color.Trim().ToUpper());
            _poid = Convert.ToInt32(dt.Rows[0]["poid"].ToString());
            return _poid;
        }

        private void btncuttingupdate_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            var checkmarkerid = (from x in context.partywisecuttingdetails
                                 where x.markerid == Convert.ToInt32(TXTMARKERID.Text)
                                 select x).ToList();
            if (checkmarkerid.Count() == 0)
            {
                foreach (DataGridViewRow dr in GVCUTTINGREPORT.Rows)
                {


                    App_Code.partywisecuttingdetail p = new garment_erp2.App_Code.partywisecuttingdetail()
                    {
                        color = dr.Cells["color"].Value.ToString(),
                        hitid = Convert.ToInt32(dr.Cells["markerid"].Value.ToString()),
                        pono = dr.Cells["pono"].Value.ToString(),
                        totalbalanceqty = Convert.ToInt32(dr.Cells["totalcutqty"].Value.ToString()),
                        totalcutqty = Convert.ToInt32(dr.Cells["totalcutqty"].Value.ToString()),
                        sizeid = Convert.ToInt32(dr.Cells["markeritemid"].Value.ToString()),
                        size = dr.Cells["size"].Value.ToString().Trim(),
                        waist = dr.Cells["waist"].Value.ToString().Trim(),
                        markerid = Convert.ToInt32(TXTMARKERID.Text),
                        inseam = dr.Cells["inseam"].Value.ToString().Trim(),
                        totalfinalqty = Convert.ToInt32(dr.Cells["updatecutqty"].Value.ToString()),
                        totalbalfinalqty = Convert.ToInt32(dr.Cells["updatecutqty"].Value.ToString()),
                        totalpackqty = 0,
                        totaldeleverqty = 0,
                        totalpressqty = 0,
                        totalstitchqty = 0,
                        poid = Convert.ToInt32(getpoid((Convert.ToInt32(TXTMARKERID.Text)), dr.Cells["pono"].Value.ToString(), dr.Cells["color"].Value.ToString())),
                        ispocontrolchart = "Y",
                        username = Common.Username1,
                        finaltcuttingdate = Convert.ToDateTime(dtpcuttingfinishdate.Text),
                        datetime = DateTime.Now,
                        lastupdatedatefinalqty = DateTime.Now,

                    };
                    context.partywisecuttingdetails.InsertOnSubmit(p);
                    context.SubmitChanges();
                }
                MessageBox.Show("DATA UPDATE SUCCESSFULLY!");
                GVCUTTINGREPORT.DataSource = null;
            }
            else { MessageBox.Show("CUTTING REPORT ALREADY UPLOADED !"); }
        }

        private void TXTMARKERID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_cuttinggrid();
            }
        }

        private void bind_cuttinggrid()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            dt = balacc.insertcuttingreport_menually("insertcuttingreport_menually", Convert.ToInt32(TXTMARKERID.Text));
            GVCUTTINGREPORT.DataSource = dt;
            Common.gridcolor2(GVCUTTINGREPORT);

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void gvratio_KeyDown(object sender, KeyEventArgs e)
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
                            gvratio.Rows.Add();
                            break;

                    }
                    Common.gridcolor1(gvratio);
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
            DataObject dataObj = gvratio.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void PasteClipboardValue()
        {
            //Show Error if no cell is selected
            if (gvratio.SelectedCells.Count == 0)
            {
                MessageBox.Show("Please select a cell", "Paste", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            //Get the satring Cell
            DataGridViewCell startCell = GetStartCell(gvratio);
            //Get the clipboard value in a dictionary
            Dictionary<int, Dictionary<int, string>> cbValue = ClipBoardValues(Clipboard.GetText());

            int iRowIndex = startCell.RowIndex;
            foreach (int rowKey in cbValue.Keys)
            {
                int iColIndex = startCell.ColumnIndex;
                foreach (int cellKey in cbValue[rowKey].Keys)
                {
                    //Check if the index is with in the limit
                    if (iColIndex <= gvratio.Columns.Count - 1 && iRowIndex <= gvratio.Rows.Count - 1)
                    {
                        DataGridViewCell cell = gvratio[iColIndex, iRowIndex];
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
        private void deletedrowsselected()
        {
            if (this.gvratio.SelectedRows.Count > 0)
            {
                gvratio.Rows.RemoveAt(this.gvratio.SelectedRows[0].Index);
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

        private void TXTHITID_KeyDown(object sender, KeyEventArgs e)
        {
            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            if (e.KeyCode == Keys.Enter)
            {
                dt = bal.SUMMARYREPORT_commonstock("getupdatesizesheet", Convert.ToInt32(TXTHITID.Text));
                if (dt.Rows.Count > 0)
                {
                    dataGridView1.DataSource = dt; Common.gridcolor1(dataGridView1);
                }
            }
        }

        private void txtpo_marker_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_gvpowisebrifqty();
            }
        }
        private void bind_gvpowisebrifqty()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            //GETPODETAILSDELEVERWISE
            dt = bal.GETPACKINGLIST("GETPODETAILSDELEVERWISE", txtpo_marker.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                gvpowisebrifqty.DataSource = dt;
                Common.gridcolor1(gvpowisebrifqty);

            }

        }

        private void gvpowisebrifqty_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            foreach (DataGridViewRow dr1 in gvpowisebrifqty.Rows)
            {
                if (Convert.ToBoolean(dr1.Cells[0].Value) == true)
                {
                    LBLMARKERID.Text = dr1.Cells["markerid"].Value.ToString();
                    lblcolorname.Text = dr1.Cells["COLOR"].Value.ToString();
                    LBL_HITID.Text = (dr1.Cells["HITID"].Value).ToString();
                    LBLPOID.Text = (dr1.Cells["POID"].Value).ToString();
                }
            }

        }

        private void btnratio_Click(object sender, EventArgs e)
        {
            //gvratio.Columns[0].HeaderText = "SIZE";
            //gvratio.Columns[1].HeaderText = "PERPCS";
            //gvratio.Columns[2].HeaderText = "UPDATEQTY";
            //gvratio.Columns[3].HeaderText = "FROM";
            //gvratio.Columns[4].HeaderText = "TO";
            if (chklandmark.Checked == false)
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

                App_Code.packingitemlistnumbersummary pkkid = new garment_erp2.App_Code.packingitemlistnumbersummary()
                {
                    datetime = DateTime.Now,
                    regid = Common.UserID,
                    isactive = true,

                };
                context.packingitemlistnumbersummaries.InsertOnSubmit(pkkid);
                context.SubmitChanges();
                if (pkkid.PKKID > 0)
                {
                    foreach (DataGridViewRow dr in gvratio.SelectedRows)
                    {
                        string _size = dr.Cells[0].Value.ToString();

                        Int32 _PERPCS = Convert.ToInt32(dr.Cells[1].Value.ToString());
                        Int32 _UPDATEQTY = Convert.ToInt32(dr.Cells[2].Value.ToString());
                        string _FROM = dr.Cells[3].Value.ToString();
                        string _TO = dr.Cells[4].Value.ToString();


                        string _cartondigit = string.Empty;
                        BAL_booking bal = new BAL_booking();

                        DataTable dtgetid = new DataTable();
                        dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), _size.ToString(), lblcolorname.Text.Trim(), Convert.ToInt32(LBLMARKERID.Text.Trim()));
                        Int32 _partycuttingid = 0;
                        if (dtgetid.Rows.Count > 0)
                        {
                            _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());
                        }
                        else
                        {
                            BAL_MASTERCHART blm = new BAL_MASTERCHART();
                            dtgetid = new DataTable();
                            dtgetid = blm.getpartycuttingidbysize11NEW("getpartycuttingidbysize11NEW", _size.Trim().ToString(), lblcolorname.Text.Trim().ToString(), txtpo_marker.Text.Trim());
                            if (dtgetid.Rows.Count > 0)
                            {
                                _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());
                            }
                        }

                        //_balqty = (Convert.ToInt32(dr.Cells[3].Value.ToString()));
                        App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
                        {
                            //COUNTER = sum.PKKID,
                            cartondimention = TXTDIMENTION.Text.Trim().ToString(),
                            size = _size.Trim(),
                            tempshiftqty = Convert.ToInt32(_UPDATEQTY),
                            unitperbox = Convert.ToInt32(_PERPCS),
                            cartonfrom = Convert.ToInt32(_FROM),
                            cartonto = Convert.ToInt32(_TO),
                            packtype = "CARTON",
                            partycuttingid = _partycuttingid,
                            invoiceno = null,
                            waist = dtgetid.Rows[0]["waist"].ToString(),
                            inseam = dtgetid.Rows[0]["inseam"].ToString(),
                            //balancepackqty = _balqty,
                            hitid = Convert.ToInt32(LBL_HITID.Text),
                            pono = Convert.ToInt32(txtpo_marker.Text),
                            poid = Convert.ToInt32(LBLPOID.Text),
                            markerid = Convert.ToInt32(LBLMARKERID.Text),
                            actualshiftqty = 0,
                            packingwaytype = txtwarehousename.Text.ToUpper(),
                            netweight = Convert.ToDecimal(TXTNETWEIGHT.Text),

                        };

                        context.packingitemlists.InsertOnSubmit(pk);
                        context.SubmitChanges();

                        BAL_Add_Febric balfb = new BAL_Add_Febric();
                        //DataTable dtmergekey = new DataTable();
                        //dtmergekey = balfb.getmergekeynumber("getmergekeynumber", Convert.ToInt32(LBLPOID.Text));
                        //Int32 _mkey = 0;

                        //if (dtmergekey.Rows.Count > 0)
                        //{
                        //    _mkey = Convert.ToInt32(dtmergekey.Rows[0][0].ToString()) + 1;

                        //}
                        //else { _mkey = 1; }

                        DataTable dtmergekey = new DataTable();
                        dtmergekey = balfb.getmergekeynumber("getmergekeynumber", Convert.ToInt32(LBLPOID.Text));
                        Int32 _mkey = 0;

                        if (Convert.ToString(dtmergekey.Rows[0][0]) != "")
                        {
                            _mkey = Convert.ToInt32(dtmergekey.Rows[0][0].ToString()) + 1;
                        }
                        else { _mkey = 1; }


                        for (int x1 = Convert.ToInt32(_FROM); x1 <= Convert.ToInt32(_TO); x1++)
                        {
                            App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                            {
                                isactive = true,
                                number = x1,
                                pkitemid = pk.pkitemid,
                                status = "READY GOODS",
                                qty = Convert.ToInt32(_PERPCS),
                                PACKTYPE = "CARTON",
                                mergekey = _mkey,
                                poid = Convert.ToInt32(LBLPOID.Text),
                                datetime = DateTime.Now,
                                grossweight = Convert.ToDecimal(TXTGROSSWEIGHT.Text),
                                SHADNUMBER = "0",
                                partycuttingid = _partycuttingid,
                                lastupdatedate = DateTime.Now,
                                PKKID = pkkid.PKKID,
                                invoiceno = 0,
                                invoicedonumber = 0,
                            };
                            context.packingitemlistnumbers.InsertOnSubmit(n);
                            context.SubmitChanges();
                        }
                        var update = (from x in context.partywisecuttingdetails
                                      where x.partycuttingid == _partycuttingid
                                      select x).ToList();
                        if (update.Count() > 0)
                        {
                            foreach (App_Code.partywisecuttingdetail pk1 in update)
                            {
                                pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(_PERPCS);
                                context.SubmitChanges();
                            }
                        }
                    }
                    MessageBox.Show("PACK QTY UPDATE SUCCESSFULLY !");
                    gvratio.Rows.Clear();
                }
            }
            else
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();

                App_Code.packingitemlistnumbersummary pkkid = new garment_erp2.App_Code.packingitemlistnumbersummary()
                {
                    datetime = DateTime.Now,
                    regid = Common.UserID,
                    isactive = true,

                };
                context.packingitemlistnumbersummaries.InsertOnSubmit(pkkid);
                context.SubmitChanges();
                if (pkkid.PKKID > 0)
                {
                    //gvratio.Columns[0].HeaderText = "CARTONNO";
                    //gvratio.Columns[1].HeaderText = "LOCATION";
                    //gvratio.Columns[2].HeaderText = "SIZE";
                    //gvratio.Columns[3].HeaderText = "QTY";

                    foreach (DataGridViewRow dr in gvratio.SelectedRows)
                    {

                        Int32 _CARTONNO = Convert.ToInt32(dr.Cells[0].Value.ToString());
                        string _LOCATION = (dr.Cells[1].Value.ToString().Trim());
                        Int32 _locationid = 0;
                        var GETLOCATIONID = (from x in context.landmarklocationlists
                                             where x.locationname == _LOCATION.Trim()
                                             select x).ToList();
                        if (GETLOCATIONID.Count() > 0)
                        {
                            _locationid = GETLOCATIONID[0].locationid;
                        }
                        string _size = dr.Cells[2].Value.ToString();
                        Int32 _qty = Convert.ToInt32(dr.Cells[3].Value.ToString());


                        string _cartondigit = string.Empty;
                        BAL_booking bal = new BAL_booking();

                        DataTable dtgetid = new DataTable();
                        dtgetid = bal.updatestatusfortrims111("getpartycuttingidbysize11", txtpo_marker.Text.Trim(), _size.ToString(), lblcolorname.Text.Trim(), Convert.ToInt32(LBLMARKERID.Text.Trim()));
                        Int32 _partycuttingid = 0;
                        if (dtgetid.Rows.Count > 0)
                        {
                            _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());
                        }
                        else
                        {
                            BAL_MASTERCHART blm = new BAL_MASTERCHART();
                            dtgetid = new DataTable();
                            dtgetid = blm.getpartycuttingidbysize11NEW("getpartycuttingidbysize11NEW", _size.Trim().ToString(), lblcolorname.Text.Trim().ToString(), txtpo_marker.Text.Trim());
                            if (dtgetid.Rows.Count > 0)
                            {
                                _partycuttingid = Convert.ToInt32(dtgetid.Rows[0][0].ToString());
                            }
                        }

                        //_balqty = (Convert.ToInt32(dr.Cells[3].Value.ToString()));
                        App_Code.packingitemlist pk = new garment_erp2.App_Code.packingitemlist()
                        {
                            //COUNTER = sum.PKKID,
                            cartondimention = TXTDIMENTION.Text.Trim().ToString(),
                            size = _size.Trim(),
                            tempshiftqty = Convert.ToInt32(0),
                            unitperbox = Convert.ToInt32(_qty),
                            cartonfrom = Convert.ToInt32(_CARTONNO),
                            cartonto = Convert.ToInt32(_CARTONNO),
                            packtype = "CARTON",
                            partycuttingid = _partycuttingid,
                            invoiceno = null,
                            waist = dtgetid.Rows[0]["waist"].ToString(),
                            inseam = dtgetid.Rows[0]["inseam"].ToString(),
                            //balancepackqty = _balqty,
                            hitid = Convert.ToInt32(LBL_HITID.Text),
                            pono = Convert.ToInt32(txtpo_marker.Text),
                            poid = Convert.ToInt32(LBLPOID.Text),
                            markerid = Convert.ToInt32(LBLMARKERID.Text),
                            actualshiftqty = 0,
                            packingwaytype = txtwarehousename.Text.ToUpper(),
                            netweight = Convert.ToDecimal(TXTNETWEIGHT.Text),

                        };

                        context.packingitemlists.InsertOnSubmit(pk);
                        context.SubmitChanges();

                        BAL_Add_Febric balfb = new BAL_Add_Febric();
                        //DataTable dtmergekey = new DataTable();
                        //dtmergekey = balfb.getmergekeynumber("getmergekeynumber", Convert.ToInt32(LBLPOID.Text));
                        //Int32 _mkey = 0;

                        //if (dtmergekey.Rows.Count > 0)
                        //{
                        //    _mkey = Convert.ToInt32(dtmergekey.Rows[0][0].ToString()) + 1;

                        //}
                        //else { _mkey = 1; }

                        DataTable dtmergekey = new DataTable();
                        dtmergekey = balfb.getmergekeynumber("getmergekeynumber", Convert.ToInt32(LBLPOID.Text));
                        Int32 _mkey = 0;

                        if (Convert.ToString(dtmergekey.Rows[0][0]) != "")
                        {
                            _mkey = Convert.ToInt32(dtmergekey.Rows[0][0].ToString()) + 1;
                        }
                        else { _mkey = 1; }


                        for (int x1 = Convert.ToInt32(_CARTONNO); x1 <= Convert.ToInt32(_CARTONNO); x1++)
                        {
                            App_Code.packingitemlistnumber n = new garment_erp2.App_Code.packingitemlistnumber()
                            {
                                isactive = true,
                                number = x1,
                                pkitemid = pk.pkitemid,
                                status = "READY GOODS",
                                qty = Convert.ToInt32(_qty),
                                PACKTYPE = "CARTON",
                                mergekey = _mkey,
                                poid = Convert.ToInt32(LBLPOID.Text),
                                datetime = DateTime.Now,
                                grossweight = Convert.ToDecimal(TXTGROSSWEIGHT.Text),
                                SHADNUMBER = "0",
                                partycuttingid = _partycuttingid,
                                lastupdatedate = DateTime.Now,
                                PKKID = pkkid.PKKID,
                                invoiceno = 0,
                                invoicedonumber = 0,
                                locationid = _locationid,
                                isinvoicegenerated = false,
                                    
                            };
                            context.packingitemlistnumbers.InsertOnSubmit(n);
                            context.SubmitChanges();
                        }
                        var update = (from x in context.partywisecuttingdetails
                                      where x.partycuttingid == _partycuttingid
                                      select x).ToList();
                        if (update.Count() > 0)
                        {
                            foreach (App_Code.partywisecuttingdetail pk1 in update)
                            {
                                pk1.totalpackqty = pk1.totalpackqty + Convert.ToInt32(_qty);
                                context.SubmitChanges();
                            }
                        }
                    }
                    MessageBox.Show("PACK QTY UPDATE SUCCESSFULLY !");
                    gvratio.Rows.Clear();
                }
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void gvratio_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void dataGridView1_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

        }

        private void GVCUTTINGREPORT_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {

        }

        private void GVCUTTINGREPORT_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);

        }

        private void dataGridView1_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvpowisebrifqty_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (gvpowisebrifqty.IsCurrentCellDirty)
            {
                gvpowisebrifqty.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }

        private void menualcuttingandpackinglistupdate_Load(object sender, EventArgs e)
        {

        }

        private void chklandmark_CheckedChanged(object sender, EventArgs e)
        {
            gvratio.ColumnCount = 4;
            gvratio.Columns[0].HeaderText = "CARTONNO";
            gvratio.Columns[1].HeaderText = "LOCATION";
            gvratio.Columns[2].HeaderText = "SIZE";
            gvratio.Columns[3].HeaderText = "QTY";

        }
    }
}
