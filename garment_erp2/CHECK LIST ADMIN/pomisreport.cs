using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code;
using System.IO;

namespace garment_erp2.CHECK_LIST_ADMIN
{
    public partial class pomisreport : Form
    {
        DataTable dtmain = new DataTable();

        public pomisreport()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void pomisreport_Load(object sender, EventArgs e)
        {
            //bind_pomisreport();
            this.WindowState = FormWindowState.Maximized;

        }
        private void bind_pomisreport()
        {
            gvpomislist.Columns.Clear();

            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            if (rbtpoindex.Checked == true)
            {
                dt = balacc.checklist_pomislist("getallpolist_mis");

                if (dt.Rows.Count > 0)
                {
                    gvpomislist.DataSource = dt;
                    gvpomislist.Columns["styleorderitemid"].Visible = false;
                    gvpomislist.Columns["ischeckmisreport"].Visible = false;
                    Common.gridcolor2(gvpomislist);

                }
            }
            else if (rbtcuttinglist.Checked == true)
            {
                dt = balacc.checklist_pomislist("getpolist_cuttingfinish");
                if (dt.Rows.Count > 0)
                {
                    rbtpoindex.Checked = false;
                    rbtnone.Checked = false;
                    rbtinvoicependinglist.Checked = false;
                    gvpomislist.DataSource = dt;
                    gvpomislist.Columns["styleorderitemid"].Visible = false;
                    Common.gridcolor2(gvpomislist);

                }
            }
            else if (rbtfabricissuedcuttingnotdone.Checked == true)
            {
                dt = balacc.checklist_pomislist("getpolist_fbissuedbutnotcuttingfinish");

                if (dt.Rows.Count > 0)
                {
                    rbtpoindex.Checked = false;
                    rbtnone.Checked = false;
                    rbtinvoicependinglist.Checked = false;

                    gvpomislist.DataSource = dt;
                    gvpomislist.Columns["styleorderitemid"].Visible = false;
                    gvpomislist.Columns["ISSUEDQTY"].Visible = false;
                    Common.gridcolor2(gvpomislist);

                }
            }


            else if (rbtnone.Checked == true)
            {
                dt = balacc.checklist_pomislist("shiftingpolist");

                if (dt.Rows.Count > 0)
                {
                    gvpomislist.DataSource = dt;
                    gvpomislist.Columns["styleorderitemid"].Visible = false;
                    //gvpomislist.Columns["POID"].Visible = false;
                    Common.gridcolor2(gvpomislist);

                }
            }
            else if (rbtinvoicependinglist.Checked == true)
            {
                //dt = balacc.checklist_pomislist("getpendinginvoicechecklist_CK");

                //if (dt.Rows.Count > 0)
                //{
                //    gvpomislist.DataSource = dt;
                //    gvpomislist.Columns["styleorderitemid"].Visible = false;
                //    gvpomislist.Columns["poid"].Visible = false;
                //    Common.gridcolor2(gvpomislist);

                //}
                dt = balacc.getmessagecountbyreceiver("accountinvoice_view", Common.UserID, 0);
                if (dt.Rows.Count > 0)
                {
                    gvpomislist.DataSource = dt;
                    Common.gridcolor2(gvpomislist);
                    gvpomislist.Columns["styleorderitemid"].Visible = false;
                    gvpomislist.Columns["POID"].Visible = false;
                    gvpomislist.Columns["PONO"].Width = 60;
                    gvpomislist.Columns["INVOICENO"].Width = 60;
                    gvpomislist.Columns["SEASON"].Width = 60;
                    gvpomislist.Columns["QTY"].Width = 50;
                    //gvpomislist.Columns["MSG"].Width = 35;

                }
            }

            if (rbtfabricissuedcuttingnotdone.Checked == true && rbtcuttinglist.Checked == true)
            {
                dt = balacc.checklist_pomislist("ALLCHECKBOX");

                if (dt.Rows.Count > 0)
                {
                    rbtpoindex.Checked = false;
                    rbtnone.Checked = false;
                    rbtinvoicependinglist.Checked = false;
                    gvpomislist.DataSource = dt;
                    gvpomislist.Columns["styleorderitemid"].Visible = false;
                    //gvpomislist.Columns["ISSUEDQTY"].Visible = false;
                    Common.gridcolor2(gvpomislist);

                }
            }
            dtmain = dt;
            if (dtmain.Rows.Count > 0)
            {

                if (chkfcyname.Checked == true)
                {
                    DataView dv = new DataView();
                    dv = dtmain.DefaultView;
                    dv.RowFilter = "FACTORYNAME= '" + ddlcmbfcyname.Text.Trim().ToUpper() + "'";
                    dtmain = dv.ToTable();
                }


            }
            gvpomislist.DataSource = dtmain;
            //gvpomislist.Columns["styleorderitemid"].Visible = false;
            Common.gridcolor2(gvpomislist);

            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvpomislist.Columns.Add(btn);
            btn.HeaderText = "View";
            btn.Text = "Click Me";
            btn.Name = "btnview";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;


            DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

            gvpomislist.Columns.Add(btn1);
            btn1.HeaderText = "MIS REPORT";
            btn1.Text = "MIS REPORT";
            btn1.Name = "btnview1";
            btn1.Width = 90;
            btn1.UseColumnTextForButtonValue = true;

            //foreach (DataGridViewRow dr in gvpomislist.Rows)
            //{
            //    balacc = new bal_add_accountinvoice();
            //    DataTable dtmsg = new DataTable();
            //    dtmsg = balacc.getmessagecountbyreceiver("getmessagecountbyreceiver", Common.UserID, Convert.ToInt32(dr.Cells["styleorderitemid"].Value));

            //    DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();

            //    gvpomislist.Columns.Add(btn11);
            //    btn11.HeaderText = "MSGER";
            //    btn11.Text = "[" + dtmsg.Rows[0][0].ToString() + "]";
            //    btn11.DefaultCellStyle.ForeColor = Color.Black;
            //    btn11.DefaultCellStyle.BackColor = Color.Blue;
            //    btn11.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            //    btn11.FlatStyle = FlatStyle.Flat;
            //    btn11.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            //    btn11.Name = "btnview11";
            //    btn11.Width = 90;
            //    btn11.UseColumnTextForButtonValue = true;

            //}
        }

        private void okButton_Click(object sender, EventArgs e)
        {
            CHECK_LIST_ADMIN.checklistmenu E = new checklistmenu();
            this.Close(); E.Show();

            this.WindowState = FormWindowState.Maximized;
        }

        private void gvpomislist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("You want to Print PO CONTROL CHART?", "PO CONTROL CHART?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                if (gvpomislist.SelectedRows.Count > 0)
                {
                    for (int k = 0; k < gvpomislist.SelectedRows.Count; k++)
                    {
                        int selectedIndex = gvpomislist.SelectedRows[k].Index;

                        //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                        string _PONO = (gvpomislist.Rows[selectedIndex].Cells["PONO"].Value.ToString());
                        string _COLOR = (gvpomislist.Rows[selectedIndex].Cells["COLOR"].Value.ToString());
                        string _fcyname = (gvpomislist.Rows[selectedIndex].Cells["FACTORYNAME"].Value.ToString());
                        Int32 _poid = Convert.ToInt32(gvpomislist.Rows[selectedIndex].Cells["poid"].Value.ToString());

                        this.Text = "     [Searching Please Wait...]    ";
                        this.Enabled = false;
                        System.Data.DataTable dtreport = new System.Data.DataTable();

                        bal_add_accountinvoice bal = new bal_add_accountinvoice();
                        bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                        DataTable dt = new DataTable();
                        DataTable dtPOCONTROL = new DataTable();
                        DataTable dtGRADE = new DataTable();
                        Int32 i = 0;
                        //dtreport = dtmain;

                        Int32 _lpoitemid = 0;

                        //dtPOCONTROL = bal.INVOICEDETAILSBYPONO("getpocontrolchartprintoption1", _PONO, _COLOR);
                        if (chkdropbase.Checked == true)
                        {
                            dtPOCONTROL = bal.getFactorywisemisreport("getFactorywisemisreport", _PONO, _COLOR, _fcyname);
                        }
                        else
                        {
                            if (checkBox1.Checked == true)
                            {
                                dtPOCONTROL = bal.getFactorywisemisreport1_AlterNativeFb("getFactorywisemisreport1_AlterNativeFb", _PONO, _COLOR, _fcyname, _poid,_txtalternativefb.Text.Trim());
                            }
                            else
                            {
                                //dtPOCONTROL = bal.getFactorywisemisreport1("getFactorywisemisreport1", _PONO, _COLOR, _fcyname, _poid);
                                dtPOCONTROL = bal.getFactorywisemisreport1new("getFactorywisemisreport1", _PONO, _COLOR, _fcyname, _poid);
                            }
                        }
                        if (dtPOCONTROL.Rows.Count > 0)
                        {

                            dtGRADE = balacc.GetfactorywisePocontrolchart("GetfactorywisePocontrolchart", _PONO, _COLOR, _fcyname);

                            DataTable INVOICEQTY = bal.GetFactorywiseSizeSheet("GetInvoiceBaseShipQtyList", _PONO, _COLOR, _fcyname);

                            DataTable SZQTY = bal.GetFactorywiseSizeSheet("GETSIZEBREAKUPLISTBYPONO", _PONO, _COLOR, _fcyname);

                            DataTable powisereserveqty = bal.GetFactorywiseSizeSheet("GetFactorywiseReserveList", _PONO, _COLOR, _fcyname);
                            if (dtPOCONTROL.Rows.Count > 0)
                            {
                                this.Enabled = true;
                                rptViewer r = new rptViewer();
                                //r.View_Report_PONO11_POREPORT1("POCONTROLCHARTLIST", "", dtPOCONTROL, "L", INVOICEQTY, SZQTY, dtGRADE, powisereserveqty);
                                //r.View_Report_PONO11_POREPORT1("Copy (2) of POCONTROLCHARTLIST", "", dtPOCONTROL, "L", INVOICEQTY, SZQTY, dtGRADE, powisereserveqty);
                                r.View_Report_PONO11_POREPORT1("POCONTROLCHARTLIST1 - Copy - Copy", "", dtPOCONTROL, "L", INVOICEQTY, SZQTY, dtGRADE, powisereserveqty);
                                r.Show();

                            }
                        }
                    }
                }
            }
        }
        private void VIEWCOMMENTLIST(int p)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = "";
            List<string> ls = new List<string>();
            txtfinalcomment.Text = "";
            var getcomment = (from x in context.pomisreportapprovallists
                              where x.styleorderitemid == p
                              orderby x.pomisid descending
                              select x).ToList();
            if (getcomment.Count() > 0)
            {
                for (int j = 0; j < getcomment.Count(); j++)
                {

                    _commentlist = "**************************************\n";
                    _commentlist += getcomment[j].commentlist;
                    _commentlist += "\n*************************************";
                    ls.Add(_commentlist);
                }
            }
            for (int j1 = 0; j1 < ls.Count(); j1++)
            {
                txtfinalcomment.Text += ls[j1].ToString();
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            if (gvpomislist.SelectedRows.Count > 0)
            {
                for (int k = 0; k < gvpomislist.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvpomislist.SelectedRows[k].Index;

                    //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                    string _PONO = (gvpomislist.Rows[selectedIndex].Cells["PONO"].Value.ToString());
                    string _COLOR = (gvpomislist.Rows[selectedIndex].Cells["COLOR"].Value.ToString());
                    Int32 _styleorderitemid = Convert.ToInt32(gvpomislist.Rows[selectedIndex].Cells["styleorderitemid"].Value.ToString());

                    string _commentlist = txtfinalcomment.Text.Trim().ToUpper();

                    string _header = "";
                    string _status = "";
                    string _placeby = "";
                    _header = "DATE TIME :" + DateTime.Now + "\n";
                    _placeby = "USERNAME : " + Common.Username1;

                    _commentlist = _header + "\n" + _placeby + "\n" + txtfinalcomment.Text.Trim().ToUpper() + "\n\n";


                    App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                    App_Code.pomisreportapprovallist a = new garment_erp2.App_Code.pomisreportapprovallist()
                    {
                        commentlist = _commentlist.ToUpper(),
                        datetime = DateTime.Now,
                        poid = 0,
                        pono = _PONO,
                        styleorderitemid = _styleorderitemid,
                        regid = Common.UserID,
                    };
                    context.pomisreportapprovallists.InsertOnSubmit(a);
                    context.SubmitChanges();

                    var GETDETAILS = (from x in context.poplandetails
                                      where x.bookitemid == _styleorderitemid
                                      select x).ToList();
                    if (GETDETAILS.Count() > 0)
                    {
                        foreach (App_Code.poplandetail gpo in GETDETAILS)
                        {
                            gpo.ischeckmisreport = "YES";
                            context.SubmitChanges();
                        }
                    }
                    var getmessage = (from x in context.pomessangerlists
                                      where x.styleorderitemid == _styleorderitemid
                                      select x).ToList();
                    if (getmessage.Count() > 0)
                    {
                        foreach (App_Code.pomessangerlist pm in getmessage)
                        {
                            pm.messageopen = "CLOSED";
                            context.SubmitChanges();
                        }
                    }
                }
                bind_pomisreport(); MessageBox.Show("DATA UPDATE SUCCESSFULLY...");

            }
            else
            {
                MessageBox.Show("PLEASE SELECT ROW'S");
            }
        }

        private void txtinvoiceno_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                gvpomislist.DataSource = dt;
                dt = balacc.checklist_pomislist("getallpolist_mis_invoicewise", txtinvoiceno.Text.Trim());

                if (dt.Rows.Count > 0)
                {
                    gvpomislist.DataSource = dt;
                    //gvpomislist.Columns["styleorderitemid"].Visible = false;
                    Common.gridcolor2(gvpomislist);
                }
                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                gvpomislist.Columns.Add(btn);
                btn.HeaderText = "View";
                btn.Text = "Click Me";
                btn.Name = "btnview";
                btn.Width = 90;
                btn.UseColumnTextForButtonValue = true;
                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                gvpomislist.Columns.Add(btn1);
                btn1.HeaderText = "MIS REPORT";
                btn1.Text = "MIS REPORT";
                btn1.Name = "btnview1";
                btn1.Width = 90;
                btn1.UseColumnTextForButtonValue = true;

                balacc = new bal_add_accountinvoice();
                DataTable dtmsg = new DataTable();
                dtmsg = balacc.checkinvoiceexistorno("getmessagecountbyreceiver", Common.UserID,"");

                DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();

                gvpomislist.Columns.Add(btn11);
                btn11.HeaderText = "MESSANGER";
                btn11.Text = "MSG" + dtmsg.Rows[0][0].ToString();
                btn11.DefaultCellStyle.ForeColor = Color.Black;
                btn11.DefaultCellStyle.BackColor = Color.Blue;
                btn11.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                btn11.FlatStyle = FlatStyle.Flat;
                btn11.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                btn11.Name = "btnview11";
                btn11.Width = 90;
                btn11.UseColumnTextForButtonValue = true;


            }
        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            gvpomislist.Columns.Clear();
            if (chkfromto.Checked == false)
            {
                bind_pomisreport();
            }
            else
            {
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                DataTable dt = new DataTable();
                gvpomislist.DataSource = dt;
                string _FROM = Convert.ToDateTime(dtpfrom.Text.Trim()).ToString("dd/MMM/yyyy");
                string _To = Convert.ToDateTime(dtpto.Text.Trim()).ToString("dd/MMM/yyyy");
                dt = balacc.checkpomisreportdatewise("getallpolist_mis_datewise", _FROM, _To);

                if (dt.Rows.Count > 0)
                {
                    gvpomislist.DataSource = dt;
                    gvpomislist.Columns["styleorderitemid"].Visible = false;
                    Common.gridcolor2(gvpomislist);
                    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                    gvpomislist.Columns.Add(btn);
                    btn.HeaderText = "View";
                    btn.Text = "Click Me";
                    btn.Name = "btnview";
                    btn.Width = 90;
                    btn.UseColumnTextForButtonValue = true;


                    balacc = new bal_add_accountinvoice();
                    DataTable dtmsg = new DataTable();
                    dtmsg = balacc.checkinvoiceexistorno("getmessagecountbyreceiver", Common.UserID,"");

                    DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();

                    gvpomislist.Columns.Add(btn11);
                    btn11.HeaderText = "MESSANGER";
                    btn11.Text = "MSG" + dtmsg.Rows[0][0].ToString();
                    btn11.DefaultCellStyle.ForeColor = Color.Black;
                    btn11.DefaultCellStyle.BackColor = Color.Blue;
                    btn11.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    btn11.FlatStyle = FlatStyle.Flat;
                    btn11.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                    btn11.Name = "btnview11";
                    btn11.Width = 90;
                    btn11.UseColumnTextForButtonValue = true;

                }
            }
        }

        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                chkfcyname.Checked = false;
                // bind_pomisreport();
                gvpomislist.Columns.Clear();
                //if (dtmain.Rows.Count > 0)
                {
                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    DataTable dt = new DataTable();

                    dt = balacc.checklist_pomislistbypono("getpomisreportbypono", txtpono.Text.Trim());

                    if (dt.Rows.Count > 0)
                    {
                        dtmain = dt;
                        gvpomislist.DataSource = dt;
                        gvpomislist.Columns["styleorderitemid"].Visible = false;
                        gvpomislist.Columns["ischeckmisreport"].Visible = false;
                        Common.gridcolor2(gvpomislist);

                    }

                    //DataView dv = new DataView();
                    //dv = dtmain.DefaultView;
                    //dv.RowFilter = "PONO= '" + txtpono.Text.Trim().ToUpper() + "'";
                    //dtmain = dv.ToTable();

                    gvpomislist.DataSource = dtmain;
                    gvpomislist.Columns["styleorderitemid"].Visible = false;
                    Common.gridcolor2(gvpomislist);

                    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                    gvpomislist.Columns.Add(btn);
                    btn.HeaderText = "View";
                    btn.Text = "Click Me";
                    btn.Name = "btnview";
                    btn.Width = 90;
                    btn.UseColumnTextForButtonValue = true;
                    DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();

                    gvpomislist.Columns.Add(btn1);
                    btn1.HeaderText = "MIS REPORT";
                    btn1.Text = "MIS REPORT";
                    btn1.Name = "btnview1";
                    btn1.Width = 90;
                    btn1.UseColumnTextForButtonValue = true;


                    DataGridViewButtonColumn btn111 = new DataGridViewButtonColumn();

                    gvpomislist.Columns.Add(btn111);
                    btn111.HeaderText = "ChangeFcy";
                    btn111.Text = "ChangeFcy";
                    btn111.Name = "btnFcy";
                    btn111.Width = 90;
                    btn111.UseColumnTextForButtonValue = true;



                    DataTable dtmsg = new DataTable();
                    dtmsg = balacc.checkinvoiceexistorno("getmessagecountbyreceiver", Common.UserID,"");

                    DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();

                    gvpomislist.Columns.Add(btn11);
                    btn11.HeaderText = "MESSANGER";
                    btn11.Text = "MSG" + dtmsg.Rows[0][0].ToString();
                    btn11.DefaultCellStyle.ForeColor = Color.Black;
                    btn11.DefaultCellStyle.BackColor = Color.Blue;
                    btn11.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    btn11.FlatStyle = FlatStyle.Flat;
                    btn11.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                    btn11.Name = "btnview11";
                    btn11.Width = 90;
                    btn11.UseColumnTextForButtonValue = true;


                }
            }
        }

        private void rbtpoindex_CheckedChanged(object sender, EventArgs e)
        {
            gvpomislist.Columns.Clear();
            bind_pomisreport();
        }

        private void rbtcuttinglist_CheckedChanged(object sender, EventArgs e)
        {
            bind_pomisreport();
        }

        private void rbtfabricissuedcuttingnotdone_CheckedChanged(object sender, EventArgs e)
        {
            bind_pomisreport();
        }

        private void rbtnone_CheckedChanged(object sender, EventArgs e)
        {
            bind_pomisreport();
        }

        private void chkfcyname_CheckedChanged(object sender, EventArgs e)
        {
            if (chkfcyname.Checked == true)
            {
                ddlcmbfcyname.Enabled = true;
                ddlcmbfcyname.Focus();
            }
            else if (chkfcyname.Checked == false)
            {
                ddlcmbfcyname.Enabled = false;
            }
        }

        private void chkfromto_CheckedChanged(object sender, EventArgs e)
        {
            if (chkfromto.Checked == true)
            {
                dtpfrom.Enabled = true; dtpto.Enabled = true;
                dtpfrom.Focus(); txtpono.Text = "";
            }
            else if (chkfromto.Checked == false)
            {
                dtpto.Enabled = false; dtpfrom.Enabled = false;
            }
        }
        private void ToCsV(DataGridView data, string file)
        {
            string stOutput = "";
            string sHeaders = "";

            for (int j = 0; j < data.Columns.Count; j++)
                sHeaders = sHeaders.ToString() + Convert.ToString(gvpomislist.Columns[j].HeaderText) + "\t";
            stOutput += sHeaders + "\r\n";

            for (int i = 0; i < gvpomislist.Rows.Count - 1; i++)
            {
                string stLine = "";
                for (int j = 0; j < data.Rows[i].Cells.Count; j++)
                    stLine = stLine.ToString() + Convert.ToString(data.Rows[i].Cells[j].Value) + "\t";
                stOutput += stLine + "\r\n";
            }
            Encoding utf16 = Encoding.GetEncoding(1254);
            byte[] output = utf16.GetBytes(stOutput);
            FileStream fs = new FileStream(file, FileMode.Create);
            BinaryWriter bw = new BinaryWriter(fs);
            bw.Write(output, 0, output.Length);
            bw.Flush();
            bw.Close();
            fs.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //EXPORT TO EXCEL....

            SaveFileDialog sfd = new SaveFileDialog();

            sfd.Filter = "Excel Documents (*.xls)|*.xls";

            sfd.FileName = "export.xls"; // Default File Name

            if (sfd.ShowDialog() == DialogResult.OK)
            {

                ToCsV(gvpomislist, sfd.FileName);
                MessageBox.Show("Data Exported");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ADMIN.sendingmessage send = new garment_erp2.ADMIN.sendingmessage();
            if (gvpomislist.SelectedRows.Count > 0)
            {
                for (int k = 0; k < gvpomislist.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvpomislist.SelectedRows[k].Index;

                    //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToString()
                    string _PONO = (gvpomislist.Rows[selectedIndex].Cells["PONO"].Value.ToString());
                    string _COLOR = (gvpomislist.Rows[selectedIndex].Cells["COLOR"].Value.ToString());
                    Int32 _styleorderitemid = Convert.ToInt32(gvpomislist.Rows[selectedIndex].Cells["styleorderitemid"].Value.ToString());
                    send._pono = _PONO.ToUpper();
                    send._color = _COLOR.ToUpper();
                    send._styleorderitemid = _styleorderitemid;
                }
                send.Show();
            }
            else
            {
                MessageBox.Show("PLEASE SELECT PO NO ");
            }

        }
        public void getbasicdetailsbyids(Int32 _pono)
        {

            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = null;

            //dt = bal.getbomitemlistbyid("getbasicdetailsbyids", Convert.ToInt32(txtsearchbooking.Text), Common.UserID);
            dt = bal.getbomitemlistbyid_powise("getbasicdetailsbyids", Convert.ToInt32(_pono), Common.UserID);

            if (dt.Rows.Count > 0)
            {
                lblbrandname.Text = dt.Rows[0]["brandname"].ToString();
                lbletno.Text = dt.Rows[0]["etno"].ToString();
                lblproductname.Text = dt.Rows[0]["productname"].ToString();
                lblregisterdate.Text = dt.Rows[0]["date"].ToString();
                lblseason.Text = dt.Rows[0]["season"].ToString();
                lblusername.Text = dt.Rows[0]["username"].ToString();
            }
        }
        private void gvpomislist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvpomislist.Columns["btnview"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                DataTable dtreport = new DataTable();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                dtreport = bal.viewlistbyponoandcolor("viewlistbyponoandcolor", (gvpomislist["pono", e.RowIndex].Value.ToString()), (gvpomislist["color", e.RowIndex].Value.ToString()));
                if (dtreport.Rows.Count > 0)
                {
                    PNLVIEW.Visible = true;
                    gvview.DataSource = dtreport;
                    Common.gridcolor2(gvview);
                }
            }
            else if (e.ColumnIndex == gvpomislist.Columns["btnFcy"].Index && e.RowIndex >= 0)
            {
                Int32 _Poid = 0;
                _Poid = Convert.ToInt32(gvpomislist["POID", e.RowIndex].Value.ToString());

                string _FACTORYNAME = string.Empty;
                _FACTORYNAME = Convert.ToString(gvpomislist["FACTORYNAME", e.RowIndex].Value.ToString());
                lblpoid_fcy.Text = _Poid.ToString();
                _txtoldfcy.Text = _FACTORYNAME.ToString();

                PNLVIEW.Visible = true;
            }

            else if (e.ColumnIndex == gvpomislist.Columns["btnview1"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                DataTable dtreport = new DataTable();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();


                dtreport = bal.viewlistbyponoandcolor("viewlistbyponoandcolor", (gvpomislist["pono", e.RowIndex].Value.ToString()), (gvpomislist["color", e.RowIndex].Value.ToString()));
                if (dtreport.Rows.Count > 0)
                {
                    pnlviewmisreport.Visible = true;

                    bal = new bal_add_accountinvoice();
                    bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                    DataTable dt = new DataTable();
                    DataTable dtPOCONTROL = new DataTable();
                    DataTable dtGRADE = new DataTable();

                    dtPOCONTROL = bal.INVOICEDETAILSBYPONO_checklist("checklist_podetails", (gvpomislist["pono", e.RowIndex].Value.ToString()), (gvpomislist["color", e.RowIndex].Value.ToString()));

                    dtGRADE = bal.INVOICEDETAILSBYPONO("getpocontrolgradeprint", (gvpomislist["pono", e.RowIndex].Value.ToString()), (gvpomislist["color", e.RowIndex].Value.ToString()));

                    DataTable INVOICEQTY = bal.INVOICEDETAILSBYPONO("INVOICEDETAILSBYPONO", (gvpomislist["pono", e.RowIndex].Value.ToString()), (gvpomislist["color", e.RowIndex].Value.ToString()));
                    DataTable SZQTY = bal.INVOICEDETAILSBYPONO("GETSIZEBREAKUPLISTBYPONO", (gvpomislist["pono", e.RowIndex].Value.ToString()), (gvpomislist["color", e.RowIndex].Value.ToString()));

                    GVDELEVERIES.DataSource = INVOICEQTY;
                    GVFBSTOCKLIST.DataSource = null;


                    gvpartyorderdetails.DataSource = dtPOCONTROL;


                    decimal _ttlinvoiceqty = decimal.Zero;
                    for (int k = 0; k < INVOICEQTY.Rows.Count; k++)
                    {
                        _ttlinvoiceqty = _ttlinvoiceqty + Convert.ToDecimal(INVOICEQTY.Rows[k]["shipqty"].ToString());
                    }

                    DataRow dr1 = INVOICEQTY.NewRow();
                    dr1[3] = _ttlinvoiceqty.ToString();
                    INVOICEQTY.Rows.Add(dr1);
                    GVDELEVERIES.DataSource = INVOICEQTY;

                    GVDELEVERIES.Columns[0].Visible = false;
                    GVDELEVERIES.Columns[1].Visible = false;

                    Common.gridcolor2(GVDELEVERIES);
                    Common.gridcolor2(GVFBSTOCKLIST);
                    Common.gridcolor2(GVSIZECHARTLIST);
                    Common.gridcolor2(gvpartyorderdetails);
                    Common.gridcolor2(GVSIZECHARTLIST);

                    getbasicdetailsbyids(Convert.ToInt32(gvpomislist["pono", e.RowIndex].Value.ToString()));
                    lblpono.Text = gvpomislist["pono", e.RowIndex].Value.ToString();
                    lbletfno.Text = dtPOCONTROL.Rows[0]["ETFNO"].ToString();

                    lblcolor.Text = gvpomislist["COLOR", e.RowIndex].Value.ToString();

                    gvpartyorderdetails.Columns["ETFNO"].Visible = false;

                    GETFABRICSTOCKLIST();
                    GETSIZEBREAKUPLISTBYPONO((gvpomislist["pono", e.RowIndex].Value.ToString()), (gvpomislist["color", e.RowIndex].Value.ToString()));
                    if (dtGRADE.Rows.Count > 0)
                    {
                        GVGRDLIST.DataSource = dtGRADE;

                        DataRow dr = dtGRADE.NewRow();
                        decimal _ttlqty = decimal.Zero;
                        foreach (DataGridViewRow drs in GVGRDLIST.Rows)
                        {
                            _ttlqty = _ttlqty + Convert.ToInt32(drs.Cells["balqty"].Value.ToString());
                        }

                        //GVGRDLIST.Columns["MARKERID"].Visible = false;
                        GVGRDLIST.Columns["PARTYCUTTINGID"].Visible = false;
                        GVGRDLIST.Columns["PONO"].Visible = false;
                        GVGRDLIST.Columns["COLOR"].Visible = false;

                        dr[6] = "TOTAL";
                        dr[7] = _ttlqty.ToString();
                        dtGRADE.Rows.Add(dr);
                        GVGRDLIST.DataSource = dtGRADE;
                        Common.gridcolor2(GVGRDLIST);
                        pnlviewmisreport.BringToFront();
                    }
                }
            }
        }

        private void GETFABRICSTOCKLIST()
        {
            DataTable dtmerg1 = new DataTable();
            //if (Validation_ETFANDCOLOR().Equals(true))
            {
                GVFBSTOCKLIST.DataSource = null;
                DataTable dtfc = new DataTable();
                DataTable AV = new DataTable();
                DataTable dtcolr = new DataTable();
                BAL_booking bal = new BAL_booking();
                BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
                DataTable dt = new DataTable();
                //dt = bal.SUMMARYREPORT("availabelqty11111", txtetfno.Text.Trim(), txtcolor.Text.Trim());

                dtfc = balmaster.GETPRODUCTNAMENAMELIST("getfactorline");
                for (int j1 = 0; j1 < dtfc.Rows.Count; j1++)
                {

                    AV = bal.availabelqty11111_new("availabelqty11111", lbletfno.Text.Trim(), lblcolor.Text.Trim(), dtfc.Rows[j1][0].ToString());
                    if (AV.Rows.Count > 0)
                    {
                        dtmerg1.Merge(AV);

                    }

                }

                GVFBSTOCKLIST.DataSource = dtmerg1;

                decimal _totalphyqty = decimal.Zero;
                decimal _totalontheway = decimal.Zero;
                decimal _totalreserveqty = decimal.Zero;
                decimal _totalavailableqty = decimal.Zero;
                dt = dtmerg1;
                foreach (DataGridViewRow dr in GVFBSTOCKLIST.Rows)
                {
                    _totalphyqty = _totalphyqty + Convert.ToDecimal(dr.Cells[3].Value.ToString());
                    _totalontheway = _totalontheway + Convert.ToDecimal(dr.Cells[4].Value.ToString());
                    _totalreserveqty = _totalreserveqty + Convert.ToDecimal(dr.Cells[5].Value.ToString());
                    _totalavailableqty = _totalavailableqty + Convert.ToDecimal(dr.Cells[6].Value.ToString());
                }
                DataRow dr1 = dt.NewRow();
                dr1[0] = "TOTAL";
                dr1[4] = _totalphyqty.ToString();
                dr1[4] = _totalontheway.ToString();
                dr1[5] = _totalreserveqty.ToString();
                dr1[6] = _totalavailableqty.ToString();

                dt.Rows.Add(dr1);
                GVFBSTOCKLIST.DataSource = dt;
                GVFBSTOCKLIST.Columns["ETFNO"].Visible = false;
                GVFBSTOCKLIST.Columns["COLOR"].Visible = false;
            }

        }

        private void button5_Click(object sender, EventArgs e)
        {
            PNLVIEW.Visible = false;
        }

        private void gvview_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            pnlviewmisreport.Visible = false;
        }

        private void GVGRADLIST_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);

        }

        private void GVDELEVERIES_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVFBSTOCKLIST_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);

        }

        private void GVPARTYORDERDETAILS_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVSIZECHARTLIST_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            App_Code.erpdbDataContext CONTEXT = new erpdbDataContext();
            var GETBOOKNO = (from x in CONTEXT.generatepos
                             join x2 in CONTEXT.poplandetails
                             on x.hitid equals x2.hitid
                             join x3 in CONTEXT.styleorderitemdetails
                             on x2.bookitemid equals x3.styleorderitemid

                             where x.pono == lblpono.Text.Trim()
                             select new
                             {
                                 x2.bookitemid,
                                 x3.buyerenquiryid
                             }).ToList();
            DataTable dt = new DataTable();
            dt = null;
            dt = bal.getgmtcostbyid("getgmtcostbyid1", Convert.ToInt32(GETBOOKNO[0].buyerenquiryid.Value.ToString()));
            if (dt.Rows.Count > 0)
            {
                lbladminid.Text = Convert.ToString(GETBOOKNO[0].buyerenquiryid.Value.ToString());
                pnlgmtcst.Visible = true;
                pnlgmtcst.BringToFront();

                txtbuyusage_admin.Text = dt.Rows[0]["buyusage"].ToString();
                txtcostusage_admin.Text = dt.Rows[0]["cstusage"].ToString();
                txtcmvalue_admin.Text = dt.Rows[0]["cmvale"].ToString();
                txtgmtval_admin.Text = dt.Rows[0]["ttlgmcost"].ToString();
                textBox1.Text = dt.Rows[0]["convertcurrencyname"].ToString();
                txtadminfbprice.Text = dt.Rows[0]["fbprice"].ToString();
                txtadminfbpriceuom.Text = dt.Rows[0]["fbunit"].ToString();
                txttmval.Text = dt.Rows[0]["trimsvalue"].ToString();
                txtshippingval.Text = dt.Rows[0]["shipping"].ToString();
                txtoverheadval.Text = dt.Rows[0]["overhead"].ToString();
                txtfinanceval.Text = dt.Rows[0]["finance"].ToString();
                txtfrieghtval.Text = dt.Rows[0]["frieghtval"].ToString();
                txtwstageval.Text = dt.Rows[0]["wastage"].ToString();
                txttestingval.Text = dt.Rows[0]["testing"].ToString();
                txtduty.Text = dt.Rows[0]["dutypercentage"].ToString();
                txtemtval.Text = dt.Rows[0]["emtvalue"].ToString();
                txtncr.Text = dt.Rows[0]["ncrvalue"].ToString();
                txtdiscount.Text = dt.Rows[0]["discountpercentage"].ToString();
                if (dt.Rows[0]["oprand"].ToString().ToUpper() == "DIVISION") { rbtdivid.Checked = true; rbtmultiply.Checked = false; }
                if (dt.Rows[0]["oprand"].ToString().ToUpper() == "") { rbtdivid.Checked = false; rbtmultiply.Checked = false; }
                if (dt.Rows[0]["oprand"].ToString().ToUpper() == "MULTIPLICATION") { rbtdivid.Checked = false; rbtmultiply.Checked = true; }

                txtconvertvalue.Text = dt.Rows[0]["convertvalue"].ToString();
                txtmargine.Text = dt.Rows[0]["margine"].ToString();
                txtgmtcstval.Text = dt.Rows[0]["finalgmtcost"].ToString();
                lblgmtdtp.Text = dt.Rows[0]["fbsellingdt"].ToString();
                txtconditin_admin.Text = dt.Rows[0]["condition"].ToString();
                lblgmtcstusername.Text = "CREATE BY :- " + dt.Rows[0]["username"].ToString().ToUpper();
                lblgmtcstusername.ForeColor = Color.Blue;
                pnlgmtcst.BringToFront();

            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            pnlgmtcst.Visible = false;
        }

        private void rbtfabricissuedcuttingnotdone_CheckedChanged_1(object sender, EventArgs e)
        {
            gvpomislist.Columns.Clear();
            bind_pomisreport();
        }

        private void rbtcuttinglist_CheckedChanged_1(object sender, EventArgs e)
        {
            gvpomislist.Columns.Clear();
            bind_pomisreport();
        }

        private void rbtinvoicependinglist_CheckedChanged(object sender, EventArgs e)
        {
            gvpomislist.Columns.Clear();
            bind_pomisreport();

        }
        private void GETSIZEBREAKUPLISTBYPONO(string _pono, string _color)
        {

            GVSIZECHARTLIST.Columns.Clear();
            DataColumn dc1 = new DataColumn();
            DataColumn dc2 = new DataColumn();
            DataColumn dc3 = new DataColumn();
            DataColumn dc31 = new DataColumn();
            DataColumn dc32 = new DataColumn();
            DataColumn dc321 = new DataColumn();

            DataTable dt = new DataTable();
            dt = new DataTable();
            bal_add_accountinvoice balm = new bal_add_accountinvoice();
            DataTable dtwaist = new DataTable();
            DataTable dtinseam = new DataTable();
            DataTable dtinseamwiseqty = new DataTable();

            dtwaist = balm.INVOICEDETAILSBYPONO("onlysizeGETSIZEBREAKUPLISTBYPONO", _pono, _color);

            if (dtwaist.Rows.Count > 0)
            {

                dc1 = new DataColumn("SIZE", typeof(string));
                dc32 = new DataColumn("TYPE", typeof(string));

                dt.Columns.Add(dc1);
                dt.Columns.Add(dc32);

                for (int m = 0; m < dtwaist.Rows.Count; m++)
                {
                    dc2 = new DataColumn(dtwaist.Rows[m]["size"].ToString().ToUpper(), typeof(string));

                    dt.Columns.Add(dc2);
                }
                Int32 ttlsizeqty = 0;
                DataRow dr_POQTY = dt.NewRow();

                dc31 = new DataColumn("TOTAL", typeof(string));
                dt.Columns.Add(dc31);
                GVSIZECHARTLIST.DataSource = dt;

                DataTable newdt11 = new DataTable();
                bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                newdt11 = balacc.INVOICEDETAILSBYPONO("GETSIZEBREAKUPLISTBYPONO", _pono, _color);

                Int32 _sum = 0;
                dr_POQTY["TYPE"] = "ORDQTY";
                for (int m11 = 0; m11 < (newdt11.Rows.Count); m11++)
                {
                    int mx = 0;

                    mx = GVSIZECHARTLIST.Columns[newdt11.Rows[m11]["size"].ToString().Trim()].Index;

                    ttlsizeqty = Convert.ToInt32(newdt11.Rows[m11]["ORDQTY"].ToString());
                    dr_POQTY[mx] = ttlsizeqty.ToString();

                    _sum = _sum + Convert.ToInt32(newdt11.Rows[m11]["ORDQTY"].ToString());

                }
                dr_POQTY["TOTAL"] = _sum;
                dt.Rows.Add(dr_POQTY);
                GVSIZECHARTLIST.DataSource = dt;
                Common.gridcolor2(GVSIZECHARTLIST);


                _sum = 0;
                DataRow dr_POQTY1 = dt.NewRow();
                dr_POQTY1["TYPE"] = "PO_QTY";

                for (int m11 = 0; m11 < (newdt11.Rows.Count); m11++)
                {
                    int mx = 0;

                    mx = GVSIZECHARTLIST.Columns[newdt11.Rows[m11]["size"].ToString().Trim()].Index;

                    ttlsizeqty = Convert.ToInt32(newdt11.Rows[m11]["PO_QTY"].ToString());
                    dr_POQTY1[mx] = ttlsizeqty.ToString();

                    _sum = _sum + Convert.ToInt32(newdt11.Rows[m11]["PO_QTY"].ToString());

                }
                dr_POQTY1["TOTAL"] = _sum;
                dt.Rows.Add(dr_POQTY1);
                GVSIZECHARTLIST.DataSource = dt;
                Common.gridcolor2(GVSIZECHARTLIST);



                _sum = 0;
                DataRow dr_POQTY11 = dt.NewRow();
                dr_POQTY11["TYPE"] = "CUT_Qty";

                for (int m11 = 0; m11 < (newdt11.Rows.Count); m11++)
                {
                    int mx = 0;

                    mx = GVSIZECHARTLIST.Columns[newdt11.Rows[m11]["size"].ToString().Trim()].Index;

                    ttlsizeqty = Convert.ToInt32(newdt11.Rows[m11]["CUT_Qty"].ToString());
                    dr_POQTY11[mx] = ttlsizeqty.ToString();

                    _sum = _sum + Convert.ToInt32(newdt11.Rows[m11]["CUT_Qty"].ToString());

                }
                dr_POQTY11["TOTAL"] = _sum;
                dt.Rows.Add(dr_POQTY11);
                GVSIZECHARTLIST.DataSource = dt;
                Common.gridcolor2(GVSIZECHARTLIST);



                _sum = 0;
                DataRow dr_POQTY111 = dt.NewRow();
                dr_POQTY111["TYPE"] = "SHIPQTY";

                for (int m11 = 0; m11 < (newdt11.Rows.Count); m11++)
                {
                    int mx = 0;

                    mx = GVSIZECHARTLIST.Columns[newdt11.Rows[m11]["size"].ToString().Trim()].Index;
                    if (newdt11.Rows[m11]["Packed_Qty"].ToString() != "")
                    {
                        ttlsizeqty = Convert.ToInt32(newdt11.Rows[m11]["Packed_Qty"].ToString());

                        dr_POQTY111[mx] = ttlsizeqty.ToString();

                        _sum = _sum + Convert.ToInt32(newdt11.Rows[m11]["Packed_Qty"].ToString());
                    }
                }
                dr_POQTY111["TOTAL"] = _sum;
                dt.Rows.Add(dr_POQTY111);
                GVSIZECHARTLIST.DataSource = dt;
                Common.gridcolor2(GVSIZECHARTLIST);

                _sum = 0;
                DataRow dr_POQTY1111 = dt.NewRow();
                dr_POQTY1111["TYPE"] = "BALQTY";

                for (int m11 = 0; m11 < (newdt11.Rows.Count); m11++)
                {
                    int mx = 0;

                    mx = GVSIZECHARTLIST.Columns[newdt11.Rows[m11]["size"].ToString().Trim()].Index;
                    if (newdt11.Rows[m11]["BAL"].ToString() != "")
                    {
                        ttlsizeqty = Convert.ToInt32(newdt11.Rows[m11]["BAL"].ToString());
                        dr_POQTY1111[mx] = ttlsizeqty.ToString();

                        _sum = _sum + Convert.ToInt32(newdt11.Rows[m11]["BAL"].ToString());
                    }
                }
                dr_POQTY1111["TOTAL"] = _sum;
                dt.Rows.Add(dr_POQTY1111);
                GVSIZECHARTLIST.DataSource = dt;
                Common.gridcolor2(GVSIZECHARTLIST);
                //pnlcuttingreport.Visible = true;

            }
            for (int ks = 0; ks < GVSIZECHARTLIST.Columns.Count - 1; ks++)
            {
                GVSIZECHARTLIST.Columns[ks].Width = 50;
            }
            //gvgrade.Columns["TYPE"].Width = 90;
            foreach (DataGridViewRow dr1111111 in GVSIZECHARTLIST.Rows)
            {
                dr1111111.Height = 40;
            }
            Common.gridcolor2(GVSIZECHARTLIST);
        }

        private void gvpomislist_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (rbtpoindex.Checked == true)
            {
                DataGridViewRow tblrow = gvpomislist.Rows[e.RowIndex];


                if (tblrow.Cells["ischeckmisreport"].Value.ToString().ToUpper() == "YES")
                {
                    //tblrow.DefaultCellStyle.BackColor = Color.Green;
                    //tblrow.DefaultCellStyle.ForeColor = Color.Black;
                    gvpomislist.Rows[e.RowIndex].Cells[0].Style.BackColor = Color.Green;


                }
            }
        }

        private void btnclosedreserve_Click(object sender, EventArgs e)
        {
            PNLRESERVEVIEW.Visible = false;
            gvreserveview.DataSource = null;
        }

        private void btnreserve_view_Click(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();

            PNLRESERVEVIEW.Visible = true;
            DataTable dtreserve = new DataTable();
            dtreserve = null;
            //updatestatusfroreserveqty_fabric
            dtreserve = bal.Getpklist("fabricreservedfromstockbymerch");

            //DataView dv11 = new DataView();
            //dv11 = dtmain.DefaultView;
            //dv11.RowFilter = "etfno='" + txtetfno.Text.Trim().ToUpper() + "'";
            //dtmain = dv11.ToTable();

            DataView dv11_1 = new DataView();
            dv11_1 = dtreserve.DefaultView;
            dv11_1.RowFilter = "etfno='" + lbletfno.Text.Trim().ToUpper() + "'";
            dtreserve = dv11_1.ToTable();

            DataView dv11_11 = new DataView();
            dv11_11 = dtreserve.DefaultView;
            dv11_11.RowFilter = "color='" + lblcolor.Text.Trim().ToUpper() + "'";
            dtreserve = dv11_11.ToTable();



            gvreserveview.DataSource = dtreserve;
            Common.gridcolor(gvreserveview);
            gvreserveview.Columns["totalqty"].Visible = false;
            PNLRESERVEVIEW.BringToFront();
        }

        private void gvreserveview_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvreserveview_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < gvreserveview.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(gvreserveview.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            lblttlsum.Text = "Sum: " + sumNumbers.ToString();

        }

        private void GVGRDLIST_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void pnlviewmisreport_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("You want to Print PO CONTROL CHART?", "PO CONTROL CHART?", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2))
            {
                if (gvpomislist.SelectedRows.Count > 0)
                {
                    for (int k = 0; k < gvpomislist.SelectedRows.Count; k++)
                    {
                        int selectedIndex = gvpomislist.SelectedRows[k].Index;

                        //orderDataGridView.Rows[selectedIndex].Cells["OrderID"].Value.ToSt
                        string _PONO = (gvpomislist.Rows[selectedIndex].Cells["PONO"].Value.ToString());
                        string _COLOR = (gvpomislist.Rows[selectedIndex].Cells["COLOR"].Value.ToString());
                        string _fcyname = (gvpomislist.Rows[selectedIndex].Cells["FACTORYNAME"].Value.ToString());


                        this.Text = "     [Searching Please Wait...]    ";
                        this.Enabled = false;
                        System.Data.DataTable dtreport = new System.Data.DataTable();

                        bal_add_accountinvoice bal = new bal_add_accountinvoice();
                        bal_add_accountinvoice balacc = new bal_add_accountinvoice();
                        DataTable dt = new DataTable();
                        DataTable dtPOCONTROL = new DataTable();
                        DataTable dtGRADE = new DataTable();
                        Int32 i = 0;
                        //dtreport = dtmain;

                        Int32 _lpoitemid = 0;

                        //dtPOCONTROL = bal.INVOICEDETAILSBYPONO("getpocontrolchartprintoption1", _PONO, _COLOR);
                        dtPOCONTROL = bal.getFactorywisemisreport("getFactorywisemisreport", _PONO, _COLOR, _fcyname);
                        if (dtPOCONTROL.Rows.Count > 0)
                        {

                            dtGRADE = balacc.GetfactorywisePocontrolchart("GetfactorywisePocontrolchart", _PONO, _COLOR, _fcyname);

                            DataTable INVOICEQTY = bal.GetFactorywiseSizeSheet("GetInvoiceBaseShipQtyList", _PONO, _COLOR, _fcyname);

                            //DataTable SZQTY = bal.INVOICEDETAILSBYPONO("GETSIZEBREAKUPLISTBYPONO", _PONO, _COLOR);
                            DataTable SZQTY = bal.GetFactorywiseSizeSheet("GETSIZEBREAKUPLISTBYPONO", _PONO, _COLOR, _fcyname);

                            DataTable powisereserveqty = bal.GetFactorywiseSizeSheet("GetFactorywiseReserveList", _PONO, _COLOR, _fcyname);
                            if (dtPOCONTROL.Rows.Count > 0)
                            {
                                this.Enabled = true;
                                rptViewer r = new rptViewer();
                                //r.View_Report_PONO11_POREPORT1("POCONTROLCHARTLIST", "", dtPOCONTROL, "L", INVOICEQTY, SZQTY, dtGRADE, powisereserveqty);
                                //r.View_Report_PONO11_POREPORT1("Copy (2) of POCONTROLCHARTLIST", "", dtPOCONTROL, "L", INVOICEQTY, SZQTY, dtGRADE, powisereserveqty);
                                r.View_Report_PONO11_POREPORT1("POCONTROLCHARTLIST1 - Copy - Copy", "", dtPOCONTROL, "L", INVOICEQTY, SZQTY, dtGRADE, powisereserveqty);
                                r.Show();

                            }
                        }
                    }
                }
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnChangeFcy_Click(object sender, EventArgs e)
        {
            //sp;IU_CHECKLIST  mode: UpdateChangeFcybypoid

            bal_add_accountinvoice bal = new bal_add_accountinvoice();
            bal.UpdateChangeFcybypoid("UpdateChangeFcybypoid", Convert.ToInt32(lblpoid_fcy.Text.Trim()), ddlchangefcy.Text.Trim());
            MessageBox.Show("UPDATED FACTORY");

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                _txtalternativefb.Visible = true; _txtalternativefb.Focus();
            }
            else if (checkBox1.Checked == false)
            {
                _txtalternativefb.Visible = false;
            }

        }
    }



}
