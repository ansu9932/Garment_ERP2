using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using garment_erp2.App_Code.BAL;
using garment_erp2.App_Code.BO;


namespace garment_erp2.IMPORT_DEPT
{
    public partial class ImportEClearanceBillDeposit : Form
    {
        public ImportEClearanceBillDeposit()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            garment_erp2.IMPORT_DEPT.IMPORT_DASHBOARD G = new IMPORT_DASHBOARD(); G.MdiParent = this;

            G.MdiParent = this;
            G.Show(); this.Close();
        }

        private void ImportEClearanceBillDeposit_Load(object sender, EventArgs e)
        {
            GetDetails_IsDubaiCustomeFalse();
            this.WindowState = FormWindowState.Maximized;
        }

        private void GetDetails_IsDubaiCustomeFalse()
        {
            GVLIST.Columns.Clear();
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            dt = bal.GetGoodsImportPlanning("GetDetails_IsDubaiCustomeFalse");
            if(dt.Rows.Count > 0)
            {
                GVLIST.DataSource = dt;
                Common.gridcolor2(GVLIST);
                GVLIST.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                GVLIST.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;


                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();


                GVLIST.Columns.Add(btn1);
                btn1.HeaderText = "VIEW";
                btn1.Text = "Click Me";
                btn1.Name = "BTNVIEW";
                btn1.UseColumnTextForButtonValue = true;
            }
        }

        private void GVLIST_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == GVLIST.Columns["BTNVIEW"].Index && e.RowIndex >= 0)
            {
                Int32 _JOBID = 0;
                _JOBID = Convert.ToInt32(GVLIST["JOBID", e.RowIndex].Value.ToString());
                if (_JOBID > 0)
                {
                    BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();

                    ImportDepositEntryForm G = new ImportDepositEntryForm();
                    G._JobID = _JOBID;
                    G.Show(); this.Close();
                }
            }
        }
    }
}
