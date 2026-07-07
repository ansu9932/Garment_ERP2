using garment_erp2.App_Code;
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
    public partial class checklisttrimspurchaseorderlist : Form
    {
        public checklisttrimspurchaseorderlist()
        {
            InitializeComponent();
        }

        private void checklisttrimspurchaseorderlist_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
        }

        private void rbtLpoindex_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtLpoindex.Checked == true)
            {
                cstsheetpurchaseorderlistby();
            }
        }

        public void cstsheetpurchaseorderlistby_checked()
        {
            gvpurchaseorderlist.Columns.Clear();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvpurchaseorderlist.DataSource = dt;
            dt = balacc.cstsheetpurchaseorderlist("cstsheetpurchaseorderlistbychecked");
            if (dt.Rows.Count > 0) { gvpurchaseorderlist.DataSource = dt; Common.gridcolor2(gvpurchaseorderlist); }
            gvpurchaseorderlist.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvpurchaseorderlist.Columns.Add(btn);
            btn.HeaderText = "CST/ITEMWISE";
            btn.Text = "Click Me";
            btn.Name = "btnview";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;


        }
        public void searchcstsheetbydatewise()
        {
            gvpurchaseorderlist.Columns.Clear();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvpurchaseorderlist.DataSource = dt;
            dt = balacc.cstsheetpurchaseorderlistbycheckedbydatewise("cstsheetpurchaseorderlistbycheckedbydatewise", Convert.ToDateTime(dtpfrom.Text.Trim()).ToString("dd/MMM/yyyy"), Convert.ToDateTime(dtpto.Text.Trim()).ToString("dd/MMM/yyyy"));
            if (dt.Rows.Count > 0) { gvpurchaseorderlist.DataSource = dt; Common.gridcolor2(gvpurchaseorderlist); }
            gvpurchaseorderlist.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvpurchaseorderlist.Columns.Add(btn);
            btn.HeaderText = "CST/ITEMWISE";
            btn.Text = "Click Me";
            btn.Name = "btnview";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;


        }
        
        public void searchcstsheetbylpono()
        {
            gvpurchaseorderlist.Columns.Clear();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvpurchaseorderlist.DataSource = dt;
            dt = balacc.cstsheetpurchaseorderlistbycheckedbylpono("cstsheetpurchaseorderlistbycheckedbylpono", Convert.ToInt32(txtLpono.Text.Trim()));
            if (dt.Rows.Count > 0) { gvpurchaseorderlist.DataSource = dt; Common.gridcolor2(gvpurchaseorderlist); }
            gvpurchaseorderlist.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvpurchaseorderlist.Columns.Add(btn);
            btn.HeaderText = "CST/ITEMWISE";
            btn.Text = "Click Me";
            btn.Name = "btnview";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;


        }

        public void cstsheetpurchaseorderlistby_UNAPPROVED()
        {
            gvpurchaseorderlist.Columns.Clear();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvpurchaseorderlist.DataSource = dt;
            dt = balacc.cstsheetpurchaseorderlist("cstsheetpurchaseorderlistBYUNAPPROVED");
            if (dt.Rows.Count > 0) { gvpurchaseorderlist.DataSource = dt; Common.gridcolor2(gvpurchaseorderlist); }
            gvpurchaseorderlist.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvpurchaseorderlist.Columns.Add(btn);
            btn.HeaderText = "CST/ITEMWISE";
            btn.Text = "Click Me";
            btn.Name = "btnview";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;


        }

        public void cstsheetpurchaseorderlistby()
        {
            gvpurchaseorderlist.Columns.Clear();
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();
            DataTable dt = new DataTable();
            gvpurchaseorderlist.DataSource = dt;
            dt = balacc.cstsheetpurchaseorderlist("cstsheetpurchaseorderlist");
            if (dt.Rows.Count > 0) { gvpurchaseorderlist.DataSource = dt; Common.gridcolor2(gvpurchaseorderlist); }
            gvpurchaseorderlist.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

            gvpurchaseorderlist.Columns.Add(btn);
            btn.HeaderText = "CST/ITEMWISE";
            btn.Text = "Click Me";
            btn.Name = "btnview";
            btn.Width = 90;
            btn.UseColumnTextForButtonValue = true;


        }

        private void btnmainmenu_Click(object sender, EventArgs e)
        {
            CHECK_LIST_ADMIN.checklistmenu E = new CHECK_LIST_ADMIN.checklistmenu();
            this.Close(); E.Show();
            this.WindowState = FormWindowState.Maximized;
        }

        private void gvpurchaseorderlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvpurchaseorderlist_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvpurchaseorderlist.Columns["btnview"].Index && e.RowIndex >= 0)
            {
                gvitemlist.Columns.Clear();

                //gvmerchbuyerenquirylist.DataSource = null;
                DataTable dtreport = new DataTable();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                dtreport = bal.cstsheetpurchaseorderlistbylpono("cstsheetpurchaseorderlistbylpono", Convert.ToInt32(gvpurchaseorderlist["Lpono", e.RowIndex].Value.ToString()));
                if (dtreport.Rows.Count > 0)
                {
                    pnlviewitem.Visible = true;
                    gvitemlist.DataSource = dtreport;
                    Common.gridcolor2(gvitemlist);
                    gvitemlist.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

                    BAL_booking bal1 = new BAL_booking();
                    DataTable table = new DataTable();
                    table = bal1.IU_fabricdetails3("purchaseorderbyid", Convert.ToInt32(gvpurchaseorderlist["Lpono", e.RowIndex].Value.ToString()));

                    LBLSUPPLIERNAME.Text = table.Rows[0]["suppliername"].ToString();
                    LBLPRICEOPTION.Text = table.Rows[0]["priceoption"].ToString();
                    LBLPORTOFLOADING.Text = table.Rows[0]["portofdischarge"].ToString();
                    LBLSHIPMODE.Text = table.Rows[0]["shipmode"].ToString();
                    LBLPREPAREBY.Text = table.Rows[0]["username"].ToString();
                    LBLAPPROVALDATE.Text = table.Rows[0]["lpodate"].ToString();
                    LBLGENERATEDDATE.Text = table.Rows[0]["date"].ToString();
                    LBLDISPLAY.Text = gvpurchaseorderlist["Lpono", e.RowIndex].Value.ToString();

                    VIEWCOMMENTLIST(Convert.ToInt32(gvpurchaseorderlist["Lpono", e.RowIndex].Value.ToString()));

                    DataGridViewButtonColumn btn = new DataGridViewButtonColumn();

                    gvitemlist.Columns.Add(btn);
                    btn.HeaderText = "CST/BOOKING";
                    btn.Text = "Click Me";
                    btn.Name = "btnviewBOOKNO";
                    btn.Width = 90;
                    btn.UseColumnTextForButtonValue = true;

                }
            }
        }


        private void VIEWCOMMENTLIST(int p)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = "";
            List<string> ls = new List<string>();
            txtcomment.Text = "";
            var getcomment = (from x in context.trimscommentdetails
                              where x.lpono == p
                              orderby x.trimsid descending
                              select x).ToList();
            if (getcomment.Count() > 0)
            {
                for (int j = 0; j < getcomment.Count(); j++)
                {

                    _commentlist = "**************************************\n";
                    _commentlist += getcomment[j].comment;
                    _commentlist += "\n*************************************";
                    ls.Add(_commentlist);
                }
            }
            for (int j1 = 0; j1 < ls.Count(); j1++)
            {
                txtcomment.Text += ls[j1].ToString();
            }
        }
        private void gvitemlist_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            pnlviewitem.Visible = false;
            gvitemlist.DataSource = null;
            if (rbtLpoindex.Checked == true)
            {
                cstsheetpurchaseorderlistby();
            }
            if (radioButton1.Checked == true)
            {
                cstsheetpurchaseorderlistby_UNAPPROVED();
            }
            if (rbtshiftingcheckedlpono.Checked == true)
            {
                cstsheetpurchaseorderlistby_checked();
            }

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            if (chkfromto.Checked == true) { searchcstsheetbydatewise(); }

        }

        private void txtcomment1_TextChanged(object sender, EventArgs e)
        {

        }
        private void histryofcomments_APPROVED(int _lpono)
        {
            erpdbDataContext context = new erpdbDataContext();
            string _commentlist = txtcomment1.Text.Trim().ToUpper();

            string _header = "";
            string _status = "";
            string _placeby = "";
            _header = "DATE TIME :" + DateTime.Now + "\n";
            _placeby = "USERNAME : " + Common.Username1;

            _commentlist = _header + "\n" + _status + "\n" + _placeby + "\n" + txtcomment1.Text.Trim().ToUpper() + "\n\n";

            trimscommentdetail c = new trimscommentdetail()
            {
                comment = _commentlist.ToUpper(),
                lpono = Convert.ToInt32(LBLDISPLAY.Text.Trim()),
            };
            context.trimscommentdetails.InsertOnSubmit(c);
            context.SubmitChanges();

        }
        private void btnchecked_Click(object sender, EventArgs e)
        {
            histryofcomments_APPROVED(Convert.ToInt32(LBLDISPLAY.Text.Trim()));
            VIEWCOMMENTLIST(Convert.ToInt32(LBLDISPLAY.Text.Trim()));
            if (chkchecking.Checked == true)
            {
                updatestatuschecked();
            }
        }
        public void updatestatuschecked()
        {
            BAL_booking bal = new BAL_booking();
            System.Data.DataTable dt = new System.Data.DataTable();
            dt = bal.UPATEPURCHASEORDERCHECKED("UPATEPURCHASEORDERCHECKED", Convert.ToInt32(LBLDISPLAY.Text.Trim()), Common.Username1);
            if (dt.Rows.Count > 0)
            {
                MessageBox.Show("SELECTED PURCHASE ORDER CHECKED ...! ", "CHECKING PURCHASE ORDER", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //txtsearchlpono.Text = ""; txtsearchlpono.Focus();
            }

        }


        private void pnlviewitem_Paint(object sender, PaintEventArgs e)
        {

        }

        private void rbtshiftingcheckedlpono_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtshiftingcheckedlpono.Checked == true)
            {
                cstsheetpurchaseorderlistby_checked();
            }
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
            {
                cstsheetpurchaseorderlistby_UNAPPROVED();
            }
        }

        private void chkfromto_CheckedChanged(object sender, EventArgs e)
        {
            if (chkfromto.Checked == false)
            {
                dtpto.Enabled = false;
                dtpfrom.Enabled = false;
            }

            else if (chkfromto.Checked == true)
            {
                dtpto.Enabled = true;
                dtpfrom.Enabled = true;
                
            }

        }

        private void txtLpono_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                searchcstsheetbylpono();
            }
        }

        private void gvitemlist_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.ColumnIndex == gvitemlist.Columns["btnviewBOOKNO"].Index && e.RowIndex >= 0)
            {
                
                //gvmerchbuyerenquirylist.DataSource = null;
                DataTable dtreport = new DataTable();
                DataTable dtreport1 = new DataTable();
                DataTable dtsumcst = new DataTable();
                bal_add_accountinvoice bal = new bal_add_accountinvoice();
                dtreport = bal.cstsheetpurchaseorderlistbylpono("cstsheetpurchaseorderlistbybookno", Convert.ToInt32(gvitemlist["BOOKNO", e.RowIndex].Value.ToString()));
                dtsumcst = bal.cstsheetpurchaseorderlistbylpono("cstsheetpurchaseorderlistbybooknottl", Convert.ToInt32(gvitemlist["BOOKNO", e.RowIndex].Value.ToString()));
                dtreport1 = bal.cstsheetpurchaseorderlistbylpono("gettrimscostvalue", Convert.ToInt32(gvitemlist["BOOKNO", e.RowIndex].Value.ToString()));
                
                if (dtreport.Rows.Count > 0)
                {
                    pnlviewitem.Visible = false;
                    PNLBOOKNO.Visible = true;
                    PNLBOOKNO.BringToFront();

                    GVBOOKINGCST.DataSource = dtreport;
                    Common.gridcolor2(GVBOOKINGCST);
                    GVBOOKINGCST.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                    LBLBOOKNO.Text = Convert.ToString(gvitemlist["BOOKNO", e.RowIndex].Value.ToString());
                    lbltrmcost.Text = dtsumcst.Rows[0][0].ToString();
                    if (dtreport1.Rows.Count > 0)
                    {
                        lblenquirytrimsvalue.Text = dtreport1.Rows[0][0].ToString();
                        txtcondition.Text = dtreport1.Rows[0][1].ToString();
                    }
                    LBLPRODUCTNAME.Text = dtreport.Rows[0]["PRODUCTNAME"].ToString();
                    LBLSTYLENAME.Text = dtreport.Rows[0]["buyerstyleno"].ToString();
                    GVBOOKINGCST.Columns["BOOKNO"].Visible = false;
                    GVBOOKINGCST.Columns["buyerstyleno"].Visible = false;
                    GVBOOKINGCST.Columns["PRODUCTNAME"].Visible = false;
                    GVBOOKINGCST.Columns["CONSUPTION"].Width = 50;
                    GVBOOKINGCST.Columns["EXCESS"].Width = 50;
                    
                }
            }

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void btnbookingexit_Click(object sender, EventArgs e)
        {
            PNLBOOKNO.Visible = false;
        }

        private void GVBOOKINGCST_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void GVBOOKINGCST_SelectionChanged(object sender, EventArgs e)
        {
            decimal nextNumber = 0;
            decimal sumNumbers = 0;

            for (int i = 0; i < GVBOOKINGCST.SelectedCells.Count; i++)
            {
                try
                {
                    nextNumber = Convert.ToDecimal(GVBOOKINGCST.SelectedCells[i].Value.ToString());
                    sumNumbers += nextNumber;
                }
                catch (Exception)
                {
                    //throw;
                }
            }
            //lbltotalaed.Text = "Total Selected: " + gvfabricprint.SelectedCells.Count.ToString();
            lbltrmcost.Text = "Sum: " + sumNumbers.ToString();
        }

        private void GVBOOKINGCST_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
