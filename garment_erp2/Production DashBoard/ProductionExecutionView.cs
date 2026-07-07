using garment_erp2.App_Code;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.Production_DashBoard
{
    public partial class ProductionExecutionView : Form
    {
        public Int32 _PlanningID = 0;
        public string _PlanningFromAndTo = string.Empty;
        public string _BookingStatus = string.Empty;

        public ProductionExecutionView()
        {
            InitializeComponent();
            this.CenterToScreen();
        }
        private void bind_Wk_Execution1()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            IGG_Bal_Master baligg = new IGG_Bal_Master();
            gvexe.Columns.Clear();
            DataTable dt = new DataTable();
            dt = baligg.GetCategoryListIGG("GetWeekViewByPlanningID1");
            gvexe.DataSource = dt;
            System.Data.DataTable dtcategory = new System.Data.DataTable();
            dtcategory = null;
            gvexe.DataSource = dt;

            gvexe.Columns.IsReadOnly.Equals(true);
            gvexe.Columns["PONO"].ReadOnly = true;
            gvexe.Columns["PONO"].Width = 50;
            gvexe.Columns["FCY_NAME"].Width = 50;
            gvexe.Columns["BRANDNAME"].Width = 85;
            gvexe.Columns["MERCHNAME"].Width = 85;
            gvexe.Columns["BUYER STYLENO"].Width = 100;
            //gvexe.Columns["BUYER ORDER NO"].Width = 85;
            gvexe.Columns["FABRIC REF"].Width = 50;
            gvexe.Columns["Item Code"].Width = 50;
            gvexe.Columns["POQTY"].Width = 60;
            gvexe.Columns["COLOR"].Width = 50;
            gvexe.Columns["FRONT O/LOCK"].Width = 50;
            gvexe.Columns["FRONT PKT"].Width = 50;
            gvexe.Columns["ZIPPER"].Width = 50;
            gvexe.Columns["BACK O/LOCK"].Width = 50;
            gvexe.Columns["BACK PKT"].Width = 50;
            gvexe.Columns["SIDESEAM"].Width = 50;
            gvexe.Columns["W/BAND ATTACHING"].Width = 50;
            gvexe.Columns["TOPSTITCH"].Width = 50;
            gvexe.Columns["TAGG_PCS"].Width = 50;
            gvexe.Columns["PCKD_QTY"].Width = 50;
            gvexe.Columns["styleorderitemid"].Visible = false;
            gvexe.Columns["hitid"].Visible = false;
            gvexe.Columns["poid"].Visible = false;
            gvexe.Columns["planningid"].Visible = false;
            gvexe.Columns["WID"].Visible = false;
            Common.gridcolor2(gvexe);

            DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
            gvexe.Columns.Add(btn1);
            btn1.HeaderText = "Update Production Dt";
            btn1.Text = "Updateate";
            btn1.Name = "btnClick";
            btn1.UseColumnTextForButtonValue = true;


            DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();
            gvexe.Columns.Add(btn11);
            btn11.HeaderText = "Update Remark";
            btn11.Text = "Remark";
            btn11.Name = "btnRemark";
            btn11.UseColumnTextForButtonValue = true;

        }

        private void bind_Wk_Execution()
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            gvexe.Columns.Clear();
            DataTable dt = new DataTable();
            //dt = bal.GetWeekViewByPlanningID_new("GetWeekViewByPlanningID", Convert.ToInt32(lblselectwk.Text.Trim()));
            dt = bal.GetWeekViewByPlanningID_new1("GetWeekViewByPlanningID", Convert.ToInt32(lblselectwk.Text.Trim()), LBLBOOKINGSTATUS.Text.Trim());
            gvexe.DataSource = dt;
            System.Data.DataTable dtcategory = new System.Data.DataTable();
            dtcategory = null;
            gvexe.DataSource = dt;

            gvexe.Columns.IsReadOnly.Equals(true);
            gvexe.Columns["PONO"].ReadOnly = true;
            gvexe.Columns["PONO"].Width = 50;
            gvexe.Columns["FCY_NAME"].Width = 50;
            gvexe.Columns["BRANDNAME"].Width = 85;
            gvexe.Columns["MERCHNAME"].Width = 85;
            gvexe.Columns["BUYER STYLENO"].Width = 100;
            //gvexe.Columns["BUYER ORDER NO"].Width = 85;
            gvexe.Columns["ETF NO"].Width = 50;
            gvexe.Columns["ET NO"].Width = 50;
            gvexe.Columns["PO QTY"].Width = 60;
            gvexe.Columns["COLOR"].Width = 50;
            gvexe.Columns["FRONT O/LOCK"].Width = 50;
            gvexe.Columns["FRONT PKT"].Width = 50;
            gvexe.Columns["ZIPPER"].Width = 50;
            gvexe.Columns["BACK O/LOCK"].Width = 50;
            gvexe.Columns["BACK PKT"].Width = 50;
            gvexe.Columns["SIDESEAM"].Width = 50;
            gvexe.Columns["W/BAND ATTACHING"].Width = 50;
            gvexe.Columns["TOPSTITCH"].Width = 50;
            gvexe.Columns["TAGG PCS"].Width = 50;
            gvexe.Columns["PCKD QTY"].Width = 50;
            gvexe.Columns["styleorderitemid"].Visible = false;
            gvexe.Columns["hitid"].Visible = false;
            gvexe.Columns["poid"].Visible = false;
            gvexe.Columns["planningid"].Visible = false;
            gvexe.Columns["WID"].Visible = false;
            Common.gridcolor2(gvexe);

            DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
            gvexe.Columns.Add(btn1);
            btn1.HeaderText = "Update Production Dt";
            btn1.Text = "Updateate";
            btn1.Name = "btnClick";
            btn1.UseColumnTextForButtonValue = true;


            DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();
            gvexe.Columns.Add(btn11);
            btn11.HeaderText = "Update Remark";
            btn11.Text = "Remark";
            btn11.Name = "btnRemark";
            btn11.UseColumnTextForButtonValue = true;

        }

        private void ProductionExecutionView_Load(object sender, EventArgs e)
        {
            lblselectwk.Text = _PlanningID.ToString();
            LBLWKNO.Text = _PlanningFromAndTo.ToUpper();
            LBLBOOKINGSTATUS.Text = _BookingStatus.ToUpper();
            if (LBLBOOKINGSTATUS.Text.Trim().ToUpper() == "M2M COSTING")
            {
                bind_Wk_Execution1();
            }
            else
            {
                bind_Wk_Execution();
            }
            this.WindowState = FormWindowState.Maximized;

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (LBLBOOKINGSTATUS.Text.Trim().ToUpper() == "M2M COSTING")
            {
                bind_Wk_Execution1();
            }
            else
            {
                bind_Wk_Execution();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Production_DashBoard.ProductionExecution c = new ProductionExecution();
            this.Close();
            c.Show();
        }
        private void histryofcomments_mystery_execution()
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = string.Empty;

            string _header = "";
            string _placeby = "";
            _header = "DATE TIME :" + DateTime.Now + "\n";
            _placeby = "USERNAME : " + Common.Username1;

            _commentlist = string.Empty;

            _commentlist = _header + "\n" + _placeby + "\n" + txtcomment_execution.Text.Trim().ToUpper() + "\n\n";


            pohistryreport c = new pohistryreport()
            {
                commentlist = _commentlist.ToUpper(),
                datetime = DateTime.Now,
                username = Common.Username1,
                pono = lblpono.Text.Trim(),
                hitid = Convert.ToInt32(lblpoidhistry.Text.Trim()),


            };
            context.pohistryreports.InsertOnSubmit(c);
            context.SubmitChanges();

        }
        private void VIEWCOMMENTLIST_exe(string p)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = "";
            List<string> ls = new List<string>();
            txtcomment_execution.Text = "";
            txtviewcomment_exectution.Text = "";
            var getcomment = (from x in context.pohistryreports
                              where x.pono == p
                              orderby x.id descending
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
                txtviewcomment_exectution.Text += ls[j1].ToString();
            }
        }
        private void gvexe_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);

            DataGridViewRow tblrow = gvexe.Rows[e.RowIndex];

            if (tblrow.Cells["ZIPPER"].Value.ToString().ToUpper() == tblrow.Cells["CUT QTY"].Value.ToString().ToUpper())
            {

                tblrow.Cells["ZIPPER"].Style.BackColor = Color.Green;
                tblrow.Cells["ZIPPER"].ToolTipText = "ZIPPER";

            }
            if (tblrow.Cells["FRONT PKT"].Value.ToString().ToUpper() == tblrow.Cells["CUT QTY"].Value.ToString().ToUpper())
            {

                tblrow.Cells["FRONT PKT"].Style.BackColor = Color.Green;
                tblrow.Cells["FRONT PKT"].ToolTipText = "FRONT PKT";

            }

            if (tblrow.Cells["FRONT O/LOCK"].Value.ToString().ToUpper() == tblrow.Cells["CUT QTY"].Value.ToString().ToUpper())
            {

                tblrow.Cells["FRONT O/LOCK"].Style.BackColor = Color.Green;
                tblrow.Cells["FRONT O/LOCK"].ToolTipText = "FRONT O/LOCK";

            }

            if (tblrow.Cells["BACK O/LOCK"].Value.ToString().ToUpper() == tblrow.Cells["CUT QTY"].Value.ToString().ToUpper())
            {

                tblrow.Cells["BACK O/LOCK"].Style.BackColor = Color.Green;
                tblrow.Cells["BACK O/LOCK"].ToolTipText = "BACK O/LOCK";

            }
            if (tblrow.Cells["BACK PKT"].Value.ToString().ToUpper() == tblrow.Cells["CUT QTY"].Value.ToString().ToUpper())
            {

                tblrow.Cells["BACK PKT"].Style.BackColor = Color.Green;
                tblrow.Cells["BACK PKT"].ToolTipText = "BACK PKT";

            }

            if (tblrow.Cells["SIDESEAM"].Value.ToString().ToUpper() == tblrow.Cells["CUT QTY"].Value.ToString().ToUpper())
            {

                tblrow.Cells["SIDESEAM"].Style.BackColor = Color.Green;
                tblrow.Cells["SIDESEAM"].ToolTipText = "SIDESEAM";

            }
            if (tblrow.Cells["W/BAND ATTACHING"].Value.ToString().ToUpper() == tblrow.Cells["CUT QTY"].Value.ToString().ToUpper())
            {

                tblrow.Cells["W/BAND ATTACHING"].Style.BackColor = Color.Green;
                tblrow.Cells["W/BAND ATTACHING"].ToolTipText = "W/BAND ATTACHING";

            }
            if (tblrow.Cells["TOPSTITCH"].Value.ToString().ToUpper() == tblrow.Cells["CUT QTY"].Value.ToString().ToUpper())
            {

                tblrow.Cells["TOPSTITCH"].Style.BackColor = Color.Green;
                tblrow.Cells["TOPSTITCH"].ToolTipText = "TOPSTITCH";

            }
            if (tblrow.Cells["TAGG PCS"].Value.ToString().ToUpper() == tblrow.Cells["PCKD QTY"].Value.ToString().ToUpper())
            {

                tblrow.Cells["TAGG PCS"].Style.BackColor = Color.Green;
                tblrow.Cells["TAGG PCS"].ToolTipText = "TAGG_PCS";

            }
            if (tblrow.Cells["PCKD QTY"].Value.ToString().ToUpper() == tblrow.Cells["PCKD QTY"].Value.ToString().ToUpper())
            {

                tblrow.Cells["PCKD QTY"].Style.BackColor = Color.Pink;
                tblrow.Cells["PCKD QTY"].ToolTipText = "PCKD_QTY";

            }
        }

        private void btnupdatecomment_execution_Click(object sender, EventArgs e)
        {
            if (txtcomment_execution.Text.Trim() != "")
            {
                histryofcomments_mystery_execution();
                MessageBox.Show("Select PO ROW'S UPDATED SUCCESSFULLY");
                pnlpomystrey_execution.Visible = false;
                txtcomment_execution.Text = "";
                VIEWCOMMENTLIST_exe(lblpono.Text.Trim());

            }
            else
            {
                MessageBox.Show("BLANK COMMENT NOT ALLOWED !", "PO MyStrey", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            if (LBLBOOKINGSTATUS.Text.Trim().ToUpper() == "M2M COSTING")
            {
                bind_Wk_Execution1();
            }
            else
            {
                bind_Wk_Execution();
            }
        }

        private void gvexe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvexe.Columns["btnClick"].Index && e.RowIndex >= 0)
            {
                pnlviewdate.BringToFront();
                pnlpomystrey_execution.Visible = false;
                pnlviewdate.Visible = true;
                lblpoid_updatedate.Text = Convert.ToString(Convert.ToInt32(gvexe["POID", e.RowIndex].Value.ToString()));
                lblplanningidupdatedate.Text = Convert.ToString(Convert.ToInt32(gvexe["PLANNINGID", e.RowIndex].Value.ToString()));

            }

            if (e.ColumnIndex == gvexe.Columns["btnRemark"].Index && e.RowIndex >= 0)
            {
                pnlpomystrey_execution.BringToFront();
                pnlpomystrey_execution.Visible = true;
                pnlviewdate.Visible = false;

                lblpoidhistry.Text = Convert.ToString(Convert.ToInt32(gvexe["POID", e.RowIndex].Value.ToString()));
                lblpono.Text = Convert.ToString(Convert.ToInt32(gvexe["PONO", e.RowIndex].Value.ToString()));
                VIEWCOMMENTLIST_exe(lblpono.Text.Trim());

            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            //update date
            IGG_Bal_Master bal = new IGG_Bal_Master();
            bal.UpdateProductionDt("UpdateProductionDt", Convert.ToDateTime(dtpproductionstartingdate.Text.Trim()), Convert.ToDateTime(dtphandoverdate.Text.Trim()), Convert.ToInt32(lblpoid_updatedate.Text.Trim()), Convert.ToInt32(lblplanningidupdatedate.Text.Trim()));
            pnlviewdate.Visible = false;
            bind_Wk_Execution();

            if (LBLBOOKINGSTATUS.Text.Trim().ToUpper() == "M2M COSTING")
            {
                bind_Wk_Execution1();
            }
            else
            {
                bind_Wk_Execution();
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            pnlpomystrey_execution.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            pnlviewdate.Visible = false;    
        }
    }
}
