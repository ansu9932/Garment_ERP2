using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code.BAL;

namespace garment_erp2.IMPORT_DEPT
{
    public partial class IMPORT_DASHBOARD : Form
    {
        string _Task = string.Empty;
        public IMPORT_DASHBOARD()
        {
            InitializeComponent();
        }

        private void IMPORT_DASHBOARD_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;

            BAL_ADD_IMPORTCLEAR BAL = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt=new DataTable ();
            dt = BAL.GetGoodsImportPlanning("GETCOUNT_TOTALARRIVE");
            DataTable dt1 = new DataTable();
            dt1 = BAL.GetGoodsImportPlanning("GETCOUNT_AWAITINGTOARRIVALGOODS");
            DataTable dt11 = new DataTable();
            dt11 = BAL.GetGoodsImportPlanning("GETCOUNT_CDR");
            DataTable dt111 = new DataTable();
            dt111 = BAL.GetGoodsImportPlanning("GETCOUNT_PENDINGDUBAICUSTOME");
            DataTable dt1111 = new DataTable();
            dt1111 = BAL.GetGoodsImportPlanning("GETCOUNT_REFUNDDUBAICUSTOME");

            LNK_TOBEARRIVE.Text = dt.Rows[0][0].ToString();
            LNK_AWAITINGTOGOODS.Text = dt1.Rows[0][0].ToString();
            LNK_CDRACCOUNT.Text = dt11.Rows[0][0].ToString();
            LNK_ECLEARANCE.Text = dt111.Rows[0][0].ToString();
            LNK_SUBMISSION.Text = dt1111.Rows[0][0].ToString();


        }

        private void LNK_TOBEARRIVE_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            _Task = "TOBEARRIVE";
            LBLMSG.Text = "TO BE ARRIVE GOODS LIST ::";
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable(); GVIMPORTLIST.DataSource = dt;

            dt = bal.GetGoodsImportPlanning("GetGoodsImportPlanning");
            if (dt.Rows.Count > 0)
            {
                GVIMPORTLIST.DataSource = dt;
                Common.gridcolor2(GVIMPORTLIST);
                GVIMPORTLIST.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                GVIMPORTLIST.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            }
        }


        private void LNK_AWAITINGTOGOODS_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            _Task = "AWAITINGTOGOODSLANDED";
            LBLMSG.Text = "AWAITING TO GOODS LANDED ::";
            ListOfAwaitingToGoodsRxd();

        }
        private void ListOfAwaitingToGoodsRxd()
        {
            GVIMPORTLIST.Columns.Clear();
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            dt = bal.GetGoodsImportPlanning("ListOfAwaitingToGoodsRxd");
            if (dt.Rows.Count > 0)
            {
                GVIMPORTLIST.DataSource = dt;
                Common.gridcolor2(GVIMPORTLIST);
                GVIMPORTLIST.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                GVIMPORTLIST.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();


                GVIMPORTLIST.Columns.Add(btn1);
                btn1.HeaderText = "VIEW";
                btn1.Text = "Click Me";
                btn1.Name = "BTNVIEW";
                btn1.UseColumnTextForButtonValue = true;
            }
        }
        private void LNK_CDRACCOUNT_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            _Task = "CDRPROCESS";
            LBLMSG.Text = "ACCOUNT CDR PROCESS ::"; ListOfCDR();
        }
        private void ListOfCDR()
        {
            GVIMPORTLIST.Columns.Clear();
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            dt = bal.GetGoodsImportPlanning("GetCDRAccountbyJOBID");
            if (dt.Rows.Count > 0)
            {
                GVIMPORTLIST.DataSource = dt;
                Common.gridcolor2(GVIMPORTLIST);
                GVIMPORTLIST.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                GVIMPORTLIST.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();


                GVIMPORTLIST.Columns.Add(btn1);
                btn1.HeaderText = "VIEW";
                btn1.Text = "Click Me";
                btn1.Name = "BTNVIEW";
                btn1.UseColumnTextForButtonValue = true;
            }
        }
        private void LNK_ECLEARANCE_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            _Task = "IMPORT-ECLEARANCEBILL";
            LBLMSG.Text = "IMPORT ECLEARNACE BILL ::"; GetDetails_IsDubaiCustomeFalse();
        }
        private void ListRecordDubaiCustomebyJobID()
        {
            GVIMPORTLIST.Columns.Clear();
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            dt = bal.GetGoodsImportPlanning("ListRecordDubaiCustomebyJobID");
            if (dt.Rows.Count > 0)
            {
                GVIMPORTLIST.DataSource = dt;
                Common.gridcolor2(GVIMPORTLIST);
                GVIMPORTLIST.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                GVIMPORTLIST.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();


                GVIMPORTLIST.Columns.Add(btn1);
                btn1.HeaderText = "VIEW";
                btn1.Text = "Click Me";
                btn1.Name = "BTNVIEW";
                btn1.UseColumnTextForButtonValue = true;
            }
        }
        private void GetDetails_IsDubaiCustomeFalse()
        {
            GVIMPORTLIST.Columns.Clear();
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            dt = bal.GetGoodsImportPlanning("GetDetails_IsDubaiCustomeFalse");
            if (dt.Rows.Count > 0)
            {
                GVIMPORTLIST.DataSource = dt;
                Common.gridcolor2(GVIMPORTLIST);
                GVIMPORTLIST.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                GVIMPORTLIST.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();


                GVIMPORTLIST.Columns.Add(btn1);
                btn1.HeaderText = "VIEW";
                btn1.Text = "Click Me";
                btn1.Name = "BTNVIEW";
                btn1.UseColumnTextForButtonValue = true;
            }
        }
        private void LNK_SUBMISSION_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            _Task = "REFUND";
            LBLMSG.Text = "CUSTOME DEPOSIT NEED TO COLLECT REFUND..::"; ListRecordDubaiCustomebyJobID();
        }

        private void GVIMPORTLIST_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (_Task == "AWAITINGTOGOODSLANDED")
            {
                if (e.ColumnIndex == GVIMPORTLIST.Columns["BTNVIEW"].Index && e.RowIndex >= 0)
                {
                    Int32 _JOBID = 0;
                    _JOBID = Convert.ToInt32(GVIMPORTLIST["JOBID", e.RowIndex].Value.ToString());
                    if (_JOBID > 0)
                    {
                        BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
                        DataTable dt = new DataTable();
                        dt = bal.GetImportCleardetailsbyJobID("CheckGoodsClearORnotbyJOBID", Convert.ToInt32(_JOBID));
                        if (dt.Rows.Count > 0)
                        {
                            string _Msg = string.Empty;
                            _Msg = "Job ID # " + _JOBID + " Goods Already  Clear From PORT BY " + dt.Rows[0]["TransportReceivedbywhome"].ToString() + " ON " + dt.Rows[0]["GoodsClearDate"].ToString() + "DATE...";
                            MessageBox.Show(_Msg);
                        }
                        else
                        {

                            garment_erp2.IMPORT_DEPT.GOODSLANDED a = new IMPORT_DEPT.GOODSLANDED();
                            a.MdiParent = this;
                            a.WindowState = FormWindowState.Maximized;
                            a.Show();
                            a._JobID = _JOBID;
                        }
                    }
                }
            }

            if (_Task == "CDRPROCESS")
            {
                if (e.ColumnIndex == GVIMPORTLIST.Columns["BTNVIEW"].Index && e.RowIndex >= 0)
                {
                    Int32 _JOBID = 0;
                    _JOBID = Convert.ToInt32(GVIMPORTLIST["JOBID", e.RowIndex].Value.ToString());
                    if (_JOBID > 0)
                    {
                        BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
                        garment_erp2.IMPORT_DEPT.CDRAccount G = new IMPORT_DEPT.CDRAccount();
                        G._JobID = _JOBID;
                        G.Show(); 
                    }
                }
            }
            if (_Task == "IMPORT-ECLEARANCEBILL")
            {
                if (e.ColumnIndex == GVIMPORTLIST.Columns["BTNVIEW"].Index && e.RowIndex >= 0)
                {
                    Int32 _JOBID = 0;
                    _JOBID = Convert.ToInt32(GVIMPORTLIST["JOBID", e.RowIndex].Value.ToString());
                    if (_JOBID > 0)
                    {
                        BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();

                        garment_erp2.IMPORT_DEPT.ImportDepositEntryForm G = new IMPORT_DEPT.ImportDepositEntryForm();
                        G._JobID = _JOBID;
                        G.Show(); 
                    }
                }
            }
            if (_Task == "REFUND")
            {
                if (e.ColumnIndex == GVIMPORTLIST.Columns["BTNVIEW"].Index && e.RowIndex >= 0)
                {
                    Int32 _JOBID = 0;
                    _JOBID = Convert.ToInt32(GVIMPORTLIST["JOBID", e.RowIndex].Value.ToString());
                    
                    if (_JOBID > 0)
                    {
                        BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();

                        garment_erp2.IMPORT_DEPT.ImportDepositRefund G = new ImportDepositRefund();
                        G._jobid = _JOBID;
                        G._task = "SearchJobID";
                        G._depositeAmt= Convert.ToDecimal(GVIMPORTLIST["depositeAmt", e.RowIndex].Value.ToString());
                        G.Show();
                    }
                }
            }



        }

        private void GVIMPORTLIST_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;

            BAL_ADD_IMPORTCLEAR BAL = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            dt = BAL.GetGoodsImportPlanning("GETCOUNT_TOTALARRIVE");
            DataTable dt1 = new DataTable();
            dt1 = BAL.GetGoodsImportPlanning("GETCOUNT_AWAITINGTOARRIVALGOODS");
            DataTable dt11 = new DataTable();
            dt11 = BAL.GetGoodsImportPlanning("GETCOUNT_CDR");
            DataTable dt111 = new DataTable();
            dt111 = BAL.GetGoodsImportPlanning("GETCOUNT_PENDINGDUBAICUSTOME");
            DataTable dt1111 = new DataTable();
            dt1111 = BAL.GetGoodsImportPlanning("GETCOUNT_REFUNDDUBAICUSTOME");

            LNK_TOBEARRIVE.Text = dt.Rows[0][0].ToString();
            LNK_AWAITINGTOGOODS.Text = dt1.Rows[0][0].ToString();
            LNK_CDRACCOUNT.Text = dt11.Rows[0][0].ToString();
            LNK_ECLEARANCE.Text = dt111.Rows[0][0].ToString();
            LNK_SUBMISSION.Text = dt1111.Rows[0][0].ToString();

        }
    }
}
