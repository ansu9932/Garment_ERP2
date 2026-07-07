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
    public partial class ImportDepositRefund : Form
    {
        public string _task = string.Empty;
        public Int32 _jobid = 0;
        public decimal _depositeAmt = decimal.Zero;
        public ImportDepositRefund()
        {
            InitializeComponent();
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            garment_erp2.IMPORT_DEPT.IMPORT_DASHBOARD a = new IMPORT_DEPT.IMPORT_DASHBOARD();
            a.WindowState = FormWindowState.Maximized;
            a.Show();this.Close();
        }

        private void ImportDepositRefund_Load(object sender, EventArgs e)
        {
            GetDetails_IsDubaiCustomeFalse();
            this.WindowState = FormWindowState.Maximized;
            if(_task== "SearchJobID")
            {
                BAL_ADD_IMPORTCLEAR bal = new BAL_ADD_IMPORTCLEAR();
                //GetAccountBalancebyDubaiCustome
                DataTable GetCreaditAmt1 = new DataTable();
                GetCreaditAmt1 = bal.GetGoodsImportPlanning("GetAccountBalancebyDubaiCustome");
                if (_jobid > 0)
                {
                    TXTJOBID.Text = _jobid.ToString();

                    TXTDEPOSITEAMT.Text = Convert.ToString(_depositeAmt);
                    TXTDEPOSITEAMT.ReadOnly = true;
                    TXTREFUNDAMT.Text = Convert.ToString(_depositeAmt);

                    TXTREFUNDAMT.ReadOnly = true;
                    txtcurrentbal.Text = GetCreaditAmt1.Rows[0]["BalanceAmt"].ToString();
                    TXTBALANCEAMT.Text = Convert.ToString(Convert.ToDecimal(txtcurrentbal.Text.Trim()) + Convert.ToDecimal(TXTREFUNDAMT.Text.Trim()));
                    PNLVIEW.Visible = true;
                    TXTCLAIMNO.Focus();
                }
            }

        }
        private void GetDetails_IsDubaiCustomeFalse()
        {
            GVLIST.Columns.Clear();
            BAL_ADD_IMPORTCLEAR bal = new App_Code.BAL.BAL_ADD_IMPORTCLEAR();
            DataTable dt = new DataTable();
            dt = bal.GetGoodsImportPlanning("ListRecordDubaiCustomebyJobID");
            if (dt.Rows.Count > 0)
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

        private void txtCreaditAmt_TextChanged(object sender, EventArgs e)
        {

        }

        private void GVLIST_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == GVLIST.Columns["BTNVIEW"].Index && e.RowIndex >= 0)
            {
                Int32 _JOBID = 0;
                _JOBID = Convert.ToInt32(GVLIST["JOBID", e.RowIndex].Value.ToString());

                BAL_ADD_IMPORTCLEAR bal = new BAL_ADD_IMPORTCLEAR();
                //GetAccountBalancebyDubaiCustome
                DataTable GetCreaditAmt1 = new DataTable();
                GetCreaditAmt1 = bal.GetGoodsImportPlanning("GetAccountBalancebyDubaiCustome");
                if (_JOBID > 0)
                {
                    TXTJOBID.Text = _JOBID.ToString();

                    TXTDEPOSITEAMT.Text = Convert.ToString(GVLIST["depositeAmt", e.RowIndex].Value.ToString());
                    TXTDEPOSITEAMT.ReadOnly = true;
                    TXTREFUNDAMT.Text = Convert.ToString(GVLIST["depositeAmt", e.RowIndex].Value.ToString());

                    TXTREFUNDAMT.ReadOnly = true;
                    txtcurrentbal.Text = GetCreaditAmt1.Rows[0]["BalanceAmt"].ToString();
                    TXTBALANCEAMT.Text = Convert.ToString(Convert.ToDecimal(txtcurrentbal.Text.Trim()) +Convert.ToDecimal(TXTREFUNDAMT.Text.Trim()));
                    PNLVIEW.Visible = true;
                    TXTCLAIMNO.Focus();
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //InsertDubaiCustomeProcess_REFUND
            BO_ADD_IMPORTCLEAR obj = new BO_ADD_IMPORTCLEAR();
            BAL_ADD_IMPORTCLEAR bal = new BAL_ADD_IMPORTCLEAR();

            if (TXTCLAIMNO.Text != "")
            {
                obj.Jobid = Convert.ToInt32(TXTJOBID.Text.Trim());
                obj.Submissiondate = Convert.ToDateTime(dtprefundsubmissiondate.Text.Trim());
                obj.Entrydatetime = DateTime.Now;
                obj.CreaditAmt = decimal.Zero;
                obj.DepositeAmt = decimal.Zero;
                obj.BalanceAmt = Convert.ToDecimal(TXTBALANCEAMT.Text.Trim());
                obj.RefundAmt = Convert.ToDecimal(TXTREFUNDAMT.Text.Trim());
                obj.Regid = Common.UserID;
                obj.IssubmissionRefund = true;
                obj.ClaimNumber = TXTCLAIMNO.Text.Trim().ToUpper();

                try
                {
                    bal.InsertDubaiCustomeProcess_REFUND("InsertDubaiCustomeProcess_REFUND", obj);
                    PNLVIEW.Visible = false;
                    GetDetails_IsDubaiCustomeFalse();
                    this.Close();

                }
                catch (Exception exp)
                {
                    MessageBox.Show(exp.Message);
                }
            }
            else
            {
                MessageBox.Show("PLEASE MENTION CLAIM NUMBER");
                TXTCLAIMNO.Focus();
            }
        }


    }
}
