using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;


namespace garment_erp2.PRODUCTION
{
    public partial class bomupdate : Form
    {
        public bomupdate()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void btnbooking_Click(object sender, EventArgs e)
        {
            erpdbDataContext context = new erpdbDataContext();
            //gvpoplan.Rows.Clear();
            //gvpoplan.Columns.Clear();
            //AddColumnsProgrammatically(Co nvert.ToInt32(txtnumberofhits.Text));
            //gvpoplan.Rows.Add(Convert.ToInt32(txtnumberofhits.Text));
            if (textBox2.Text != "")
            {
                string _gmtdate = "";
                foreach (DataGridViewRow dr in gvbookingdetails.Rows)
                {

                    string gmtdate = string.Empty;
                    string _type = "";
                    string _intodate = "";
                    string _plandate = "";
                    _type = "MULTIPLE";

                    if (Convert.ToBoolean(dr.Cells[0].Value) == true)
                    {
                        Int32 biteid = Convert.ToInt32(dr.Cells["bookitemid"].Value.ToString()); //Convert.ToInt32(gvpoplandetails.DataKeys[i].Value.ToString());

                        var getpohitqty1 = (from x in context.generatepos
                                            where x.hitid == Convert.ToInt32(dr.Cells["hitid"].Value.ToString())
                                            select x).ToList();
                        if (getpohitqty1.Count() > 0)
                        {
                            foreach (App_Code.generatepo s in getpohitqty1)
                            {
                                s.isactive = false;
                                context.SubmitChanges();
                            }
                        }


                        var getpohitqty11111 = (from x in context.hitwisesizechartdetails
                                                where x.hitid == Convert.ToInt32(dr.Cells["hitid"].Value.ToString())
                                                select x).ToList();
                        if (getpohitqty11111.Count() > 0)
                        {
                            foreach (App_Code.hitwisesizechartdetail s in getpohitqty11111)
                            {
                                s.isactive = false;
                                context.SubmitChanges();
                            }
                        }


                        var getpohitqty11 = (from x in context.poplandetails
                                             where x.hitid == Convert.ToInt32(dr.Cells["hitid"].Value.ToString())
                                             select x).ToList();
                        if (getpohitqty11.Count() > 0)
                        {
                            foreach (App_Code.poplandetail s in getpohitqty11)
                            {
                                s.isactive = false;
                                context.SubmitChanges();
                            }
                        }

                        _gmtdate = Convert.ToString(Convert.ToDateTime(dateTimePicker1.Text).ToString("dd/MMM/yyyy"));
                        _intodate = (Convert.ToDateTime(dateTimePicker1.Text).AddMonths(1)).ToString("dd/MMM/yyyy");
                        _plandate = Convert.ToString(Convert.ToDateTime(dateTimePicker1.Text).AddDays(-18).ToString("dd/MMM/yyyy"));

                        var getbookno = (from x in context.styleorderitemdetails
                                         where x.styleorderitemid == biteid
                                         select x).ToList();
                        if (getbookno.Count() > 0)
                        {

                            //if (Convert.ToInt32(txtqty.Text) <= chksum)
                            //{
                            App_Code.poplandetail p = new garment_erp2.App_Code.poplandetail()
                            {
                                garmentdeliverdate = _gmtdate, //Convert.ToString(Convert.ToDateTime(dateTimePicker1.Text).ToString("dd/MMM/yyyy")),
                                intodate = _intodate,
                                plandate = _plandate,
                                delevertype = _type.ToString().ToUpper(),
                                isactive = true,
                                ispo = false,
                                poplancode = txtpoplancode.Text.ToUpper(),
                                qty = Convert.ToInt32(txtnumberofhits.Text),
                                bookitemid = biteid,
                                issizetable = false,

                            };
                            context.poplandetails.InsertOnSubmit(p);
                            context.SubmitChanges();

                            if (p.hitid > 0)
                            {
                                Int32 hitid1 = p.hitid;
                                generatepo po = new generatepo()
                                {
                                    garmentdeleverdate = _gmtdate,
                                    intodate = _intodate,
                                    plandate = _plandate,
                                    bookno = getbookno[0].styleorderid.ToString(),
                                    isactive = true,
                                    issizechart = false,
                                    hitid = p.hitid,
                                    factoryname = comboBox1.Text, //Session["factoryname"].ToString(),
                                    //factoryid = Common.fcyid,
                                    pono = textBox1.Text.Trim(),
                                    remark = textBox2.Text.Trim().ToUpper(),
                                };
                                context.generatepos.InsertOnSubmit(po);
                                context.SubmitChanges();
                            }

                            var getpolist = (from x in context.poplandetails
                                             where x.bookitemid == biteid && x.ispo == false
                                             select x).ToList();
                            if (getpolist.Count() > 0)
                            {
                                dataGridView2.DataSource = getpolist;
                                Common.gridcolor1(dataGridView2);
                            }
                        }

                    }
                }
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                App_Code.erpdbDataContext context = new erpdbDataContext();
                var gethitwiseqty = (from x in context.generatepos
                                     join x2 in context.poplandetails
                                     on x.hitid equals x2.hitid
                                     where x.pono == textBox1.Text.Trim().ToUpper()
                                     select new
                                     {
                                         PONO = x.pono,
                                         POID = x.poid,
                                         GARMENTDELEVERYDATE = x.garmentdeleverdate,
                                         FACTORYNAME = x.factoryname,
                                         BOOKNO = x.bookno,
                                         QTY = x2.qty,
                                         HITID = x.hitid,
                                         POPLANCODE = x2.poplancode,
                                         BOOKITEMID = x2.bookitemid,
                                         DELEVERTYPE = x2.delevertype,

                                     }).ToList();
                if (gethitwiseqty.Count() > 0)
                {
                    gvbookingdetails.DataSource = gethitwiseqty;
                    gvbookingdetails.Columns["poid"].Visible = false;
                    Common.gridcolor1(gvbookingdetails);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            var getgmtdate = (from x in context.generatepos
                              where x.pono == textBox3.Text.Trim().ToUpper()
                              select x).ToList();
            if (getgmtdate.Count() > 0)
            {

                string _FCYNAME = "";
                if (checkBox1.Checked == true)
                {
                    _FCYNAME = comboBox2.Text.Trim();


                    foreach (App_Code.generatepo gm in getgmtdate)
                    {
                        gm.garmentdeleverdate = Convert.ToString(Convert.ToDateTime(dateTimePicker2.Text).ToString("dd/MMM/yyyy"));
                        gm.intodate = Convert.ToString(Convert.ToDateTime(dateTimePicker3.Text).ToString("dd/MMM/yyyy"));
                        gm.plandate = Convert.ToString(Convert.ToDateTime(dateTimePicker2.Text).AddDays(-18).ToString("dd/MMM/yyyy"));
                        gm.remark = textBox4.Text.Trim().ToUpper();
                        gm.factoryname = _FCYNAME;
                        context.SubmitChanges();
                    }
                }
                else
                {
                    foreach (App_Code.generatepo gm in getgmtdate)
                    {
                        gm.garmentdeleverdate = Convert.ToString(Convert.ToDateTime(dateTimePicker2.Text).ToString("dd/MMM/yyyy"));
                        gm.intodate = Convert.ToString(Convert.ToDateTime(dateTimePicker3.Text).ToString("dd/MMM/yyyy"));
                        gm.plandate = Convert.ToString(Convert.ToDateTime(dateTimePicker2.Text).AddDays(-18).ToString("dd/MMM/yyyy"));
                        gm.remark = textBox4.Text.Trim().ToUpper();
                        context.SubmitChanges();
                    }
                }
            }
            var getgmtdate1 = (from x in context.poplandetails
                               join x2 in context.generatepos
                               on x.hitid equals x2.hitid
                               where x2.pono == textBox3.Text.Trim().ToUpper()
                               select x).ToList();
            if (getgmtdate1.Count() > 0)
            {
                foreach (App_Code.poplandetail gm in getgmtdate1)
                {
                    gm.garmentdeliverdate = Convert.ToString(Convert.ToDateTime(dateTimePicker2.Text).ToString("dd/MMM/yyyy"));
                    gm.intodate = Convert.ToString(Convert.ToDateTime(dateTimePicker3.Text).ToString("dd/MMM/yyyy"));
                    gm.plandate = Convert.ToString(Convert.ToDateTime(dateTimePicker2.Text).AddDays(-18).ToString("dd/MMM/yyyy"));

                    context.SubmitChanges();
                }
            }
            MessageBox.Show("DATE UPDATED SUCCESSFULLY");

        }

        private void textBox5_KeyDown(object sender, KeyEventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            if (e.KeyCode == Keys.Enter)
            {
                var get = (from x in context.generatepos
                           where x.pono == textBox5.Text.Trim() && x.isactive == true
                           select new
                           {
                               POID = x.poid,
                               PONO = x.pono.ToUpper(),
                               EX_FACTORYDATE = x.garmentdeleverdate.ToUpper(),
                               PLANDATE = x.plandate.ToUpper(),
                               INTODATE = x.intodate.ToUpper(),
                               REVISED_DELEVERYDATE = x.reviseddelevery.ToUpper(),
                               BOOKNO = x.bookno.ToUpper(),
                               FCYNAME = x.factoryname.ToUpper(),

                           }).ToList();
                if (get.Count() > 0)
                {

                    dataGridView1.DataSource = get; Common.gridcolor1(dataGridView1);
                }

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            foreach (DataGridViewRow dr in dataGridView1.Rows)
            {

                string gmtdate = string.Empty;
                string _type = "";
                string _intodate = "";
                string _plandate = "";
                Int32 _hitid = 0;

                var getupdatehitid = (from x in context.generatepos
                                      where x.hitid == Convert.ToInt32(dr.Cells["hitid"].Value.ToString())
                                      select x).ToList();
                if (getupdatehitid.Count() > 0)
                {
                    foreach (App_Code.generatepo gm in getupdatehitid)
                    {
                        gm.garmentdeleverdate = dr.Cells["EX_FACTORYDATE"].Value.ToString();
                        gm.intodate = dr.Cells["INTODATE"].Value.ToString();
                        gm.plandate = dr.Cells["PLANDATE"].Value.ToString();
                        gm.factoryname = dr.Cells["factoryFCYNAMEname"].Value.ToString();
                        gm.reviseddelevery = dr.Cells["REVISED_DELEVERYDATE"].Value.ToString();

                        context.SubmitChanges();

                    }
                }

                var getupdatehitid1 = (from x in context.poplandetails
                                       where x.hitid == Convert.ToInt32(dr.Cells["hitid"].Value.ToString())
                                       select x).ToList();
                if (getupdatehitid1.Count() > 0)
                {
                    foreach (App_Code.poplandetail gm in getupdatehitid1)
                    {
                        gm.garmentdeliverdate = dr.Cells["EX_FACTORYDATE"].Value.ToString();
                        gm.intodate = dr.Cells["INTODATE"].Value.ToString();
                        gm.plandate = dr.Cells["PLANDATE"].Value.ToString();

                        context.SubmitChanges();

                    }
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

        private void btnsizeupdate_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new erpdbDataContext();
            if (dataGridView3.Rows.Count > 0)
            {
                if (DialogResult.Yes == MessageBox.Show("DO YOU WANT UPDATE QTY ?,?", "SIZE SHEET", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
                {
                    foreach (DataGridViewRow dr in dataGridView3.Rows)
                    {


                        var getupdatehitid = (from x in context.breakdownsheets
                                              where x.ID == Convert.ToInt32(dr.Cells["id"].Value.ToString())
                                              select x).ToList();

                        if (getupdatehitid.Count() > 0)
                        {
                            foreach (App_Code.breakdownsheet gm in getupdatehitid)
                            {
                                gm.size = dr.Cells["size"].Value.ToString().Trim();
                                gm.totalcutqty = Convert.ToInt32(dr.Cells["totalcutqty"].Value.ToString());
                                gm.totalorderqty = Convert.ToInt32(dr.Cells["totalorderqty"].Value.ToString());
                                gm.skuno = dr.Cells["skuno"].Value.ToString().Trim();
                                gm.EANBARCODE = dr.Cells["EANBARCODE"].Value.ToString().Trim();
                                gm.waist = dr.Cells["waist"].Value.ToString().Trim();
                                gm.inseam = dr.Cells["inseam"].Value.ToString().Trim();
                                gm.upperbarcode = dr.Cells["upperbarcode"].Value.ToString().Trim();
                                gm.balanceqty = Convert.ToInt32(dr.Cells["balanceqty"].Value.ToString().Trim());
                                gm.cartonbarcode = Convert.ToString(dr.Cells["cartonbarcode"].Value.ToString().Trim());
                                gm.BARCODEREADERCODE = Convert.ToString(dr.Cells["barcodereadercode"].Value.ToString().Trim());
                                context.SubmitChanges();

                            }
                        }

                    }
                    MessageBox.Show("UPDATED SIZE BREAK DOWN SHEET");
                }
            }
        }

        private void TXTHITID_TextChanged(object sender, EventArgs e)
        {

            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            if (TXTHITID.Text != "")
            {
                dt = bal.SUMMARYREPORT_commonstock("getupdatesizesheet", Convert.ToInt32(TXTHITID.Text));
                if (dt.Rows.Count > 0)
                {
                    dataGridView3.DataSource = dt;
                    Common.gridcolor1(dataGridView3);
                }
            }
        }
        private void CopyToClipboard()
        {
            //Copy to clipboard
            DataObject dataObj = dataGridView3.GetClipboardContent();
            if (dataObj != null)
                Clipboard.SetDataObject(dataObj);
        }

        private void PasteClipboardValue()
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
        private void dataGridView3_KeyDown(object sender, KeyEventArgs e)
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

        private void bomupdate_Load(object sender, EventArgs e)
        {

        }

        private void txtbookingno_KeyPress(object sender, KeyPressEventArgs e)
        {

        }
        private void getbookingdetails(int booking)
        {

            DataTable dt = new DataTable();
            BAL_booking bal = new BAL_booking();
            dt = bal.getcolorwiseqty1_NEW1("getcolorwiseqty1_NEW", booking);
            if (dt.Rows.Count > 0)
            {

                gvItem.DataSource = dt;
                Common.gridcolor1(gvItem);

            }

        }

        private void txtbookingno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                getbookingdetails(Convert.ToInt32(txtbookingno.Text));
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            //UPDATE 

            this.Text = "PLEASE WAIT... WHILE UPDATING.";
            this.Enabled = false;
            gvItem.Enabled = false;

            foreach (DataGridViewRow rw in gvItem.Rows)
            {


                //UpdateFabricAndColorOnlyFabricStage
                string _fbcolor = string.Empty;
                string _fbetfno = string.Empty;
                Int32 _STYELORDERITEMID = 0;

                _fbetfno = Convert.ToString(rw.Cells["fabricetfno"].Value.ToString().Trim());
                _fbcolor = Convert.ToString(rw.Cells["fabriccolor"].Value.ToString().Trim());
                _STYELORDERITEMID = Convert.ToInt32(rw.Cells["styleorderitemid"].Value.ToString().Trim());

                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                bal.UpdateFabricAndColorOnlyFabricStage("UpdateFabricAndColorOnlyFabricStage", _fbetfno, _fbcolor,_STYELORDERITEMID);

            }
            this.Enabled = true;
            gvItem.Enabled = true;

            this.Text = "FABRIC ETFNO AND COLOR UPDATE FORM";
            MessageBox.Show("DATA UPDATE SUCCESSFULLY");

        }

    }
}
