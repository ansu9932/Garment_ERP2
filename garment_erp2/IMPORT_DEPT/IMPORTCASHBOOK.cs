using garment_erp2.App_Code.BAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.IMPORT_DEPT
{
    public partial class IMPORTCASHBOOK : Form
    {
        public IMPORTCASHBOOK()
        {
            InitializeComponent();
        }

        private void IMPORTCASHBOOK_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            LISTGVCASHBOOK();
        }

        private void LISTGVCASHBOOK()
        {
            GVCASHBOOK.Columns.Clear();
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            dt = bal.GetGoodsImportPlanning("CASH_BooKDUBAICUSTOME");
            if (dt.Rows.Count > 0)
            {
                GVCASHBOOK.BringToFront();
                pnlview.Visible = true;
                GVCASHBOOK.DataSource = dt;
                Common.gridcolor2(GVCASHBOOK);
                GVCASHBOOK.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                GVCASHBOOK.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();


                GVCASHBOOK.Columns.Add(btn1);
                btn1.HeaderText = "VIEW";
                btn1.Text = "Click Me";
                btn1.Name = "BTNVIEW";
                btn1.UseColumnTextForButtonValue = true;
            }
        }
        private void GetAllDetailsCDRByJID()
        {
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt111 = new DataTable();
            dt111 = bal.GetImportCleardetailsbyJobID("GetAllDetailsCDRByJID", Convert.ToInt32(LBLJOBID1.Text.Trim()));
            if (dt111.Rows.Count > 0)
            {
                gvCDRAccountDetails.DataSource = dt111;
                Common.gridcolor2(gvCDRAccountDetails);
                gvCDRAccountDetails.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                gvCDRAccountDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            }
        }
        private void GVCASHBOOK_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == GVCASHBOOK.Columns["BTNVIEW"].Index && e.RowIndex >= 0)
            {
                Int32 _JOBID = 0;
                _JOBID = Convert.ToInt32(GVCASHBOOK["JOBID", e.RowIndex].Value.ToString());
                if (_JOBID > 0)
                {
                    pnlview.Visible = true;
                    pnlview.BringToFront();
                    GVCASHBOOK.SendToBack();
                    GVCASHBOOK.Visible = false;


                    LBLJOBID1.Text = _JOBID.ToString();
                    BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
                    DataTable dt = new DataTable();
                    dt = bal.GetImportCleardetailsbyJobID("CheckGoodsCDRUPdateORnotbyJOBID", Convert.ToInt32(LBLJOBID1.Text.Trim()));
                    LBLJOBID.Text = "";
                    LBLJOBID.Text = "JOB ID # " + _JOBID + "Row Material Details...";
                    if (dt.Rows.Count > 0)
                    {
                        lblcontainerno.Text = dt.Rows[0]["containerno"].ToString().ToUpper();
                        lblcontainertype.Text = dt.Rows[0]["containertype"].ToString().ToUpper();
                        lbletadate.Text = dt.Rows[0]["GoodsClearDate"].ToString().ToUpper();
                        lbljobdate.Text = dt.Rows[0]["Entry Datetime"].ToString().ToUpper();
                        lblpickdt.Text = dt.Rows[0]["Pick by WhomeLocation"].ToString().ToUpper();

                        DataTable dt1 = new DataTable();
                        dt1 = bal.GetImportCleardetailsbyJobID("GetCDRDetailsbyJOBID", Convert.ToInt32(LBLJOBID1.Text.Trim()));
                        gvjobdetails.DataSource = dt1;
                        Common.gridcolor2(gvjobdetails);

                        DataTable dt11 = new DataTable();
                        dt11 = bal.GetImportCleardetailsbyJobID("CASH_BooKDUBAICUSTOMEbyJID", Convert.ToInt32(LBLJOBID1.Text.Trim()));
                        GVIMPORTCLEARANCELIST.DataSource = dt11;
                        Common.gridcolor2(GVIMPORTCLEARANCELIST);

                        GetAllDetailsCDRByJID();

                    }
                }
            }
        }

        private void btnbackjoblist_Click(object sender, EventArgs e)
        {
            pnlview.Visible = false;
            pnlview.SendToBack();
            GVCASHBOOK.BringToFront();
            GVCASHBOOK.Visible = true;

        }
    }
}
