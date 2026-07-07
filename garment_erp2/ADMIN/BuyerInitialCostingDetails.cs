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
    public partial class BuyerInitialCostingDetails : Form
    {
        public BuyerInitialCostingDetails()
        {
            InitializeComponent();
        }

        private void btnaddqtycolorwise_Click(object sender, EventArgs e)
        {
            //GENERATING INITIALCOSTING
            gvorderchart.Columns.Clear();

            BAL_booking bal = new BAL_booking();
            try
            {
                bal.Insert_BuyerInitialCst("Insert_BuyerInitialCst",
                    TXTBRANDNAME.Text.Trim(), (TXTSEASON.Text + "/" + txtseasonyear.Text), _TXTPRODUCTNAME.Text.Trim(), txtdescription_merch.Text.Trim().ToUpper(),
                    DateTime.Now, Common.UserID, comboBox1.Text.Trim(), _txtetfno.Text.Trim());
                DataTable dt = new DataTable(); dt = bal.GetBuyerCostingBriefDetails("GetBuyerCostingBriefDetails");
                if (dt.Rows.Count > 0)
                {
                    gvorderchart.DataSource = dt;
                    Common.gridcolor2(gvorderchart);
                    gvorderchart.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

                    DataGridViewButtonColumn btnconvert = new DataGridViewButtonColumn();

                    gvorderchart.Columns.Add(btnconvert);
                    btnconvert.HeaderText = "Click";
                    btnconvert.Text = "Proceed";
                    btnconvert.Name = "btnshowdetails111";
                    btnconvert.UseColumnTextForButtonValue = true;

                }

            }
            catch (Exception exp)
            {
                MessageBox.Show(exp.Message);
            }

        }

        private void gvorderchart_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.ColumnIndex == gvorderchart.Columns["btnshowdetails111"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(gvorderchart["intialcstid", e.RowIndex].Value.ToString());

                string _etfno = string.Empty;
                _etfno = Convert.ToString(gvorderchart["etfno", e.RowIndex].Value.ToString());


                ADMIN.BuyerInitialCsting a = new BuyerInitialCsting();
                a._InitailCSTID = _id;
                a._ETFNO = _etfno;
                a._Productname= Convert.ToString(gvorderchart["productname", e.RowIndex].Value.ToString());
                a._Description = Convert.ToString(gvorderchart["description", e.RowIndex].Value.ToString());
                a.Show();
                this.Close();

            }
        }
        private void bind_merchname()
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.BINDDDL2_username("getmerchlistbyenquiryid");
            if (dt.Rows.Count > 0)
            {

                comboBox1.DataSource = dt;
                comboBox1.DisplayMember = "USERNAME";
                comboBox1.ValueMember = "USERNAME";


            }

        }

        private void BIND_BRANDNAME()
        {
            HR_BAL_ADD_MASTER bal = new HR_BAL_ADD_MASTER();
            DataTable dt = new DataTable();
            dt = bal.GetUserWiseBrandListbyregid("GetUserWiseBrandListbyregid", Common.UserID);
            if (dt.Rows.Count > 0)
            {
                TXTBRANDNAME.DataSource = dt;
                TXTBRANDNAME.DisplayMember = "brandname";
                TXTBRANDNAME.ValueMember = "brandname";

            }

        }
        private void bind_season()
        {
            bal_add_accountinvoice balacc = new bal_add_accountinvoice();

            DataTable dt = new DataTable();
            dt = null;
            dt = balacc.checklist_pomislist1111("getseasonlist");
            if (dt.Rows.Count > 0)
            {
                TXTSEASON.DataSource = dt;
                TXTSEASON.DisplayMember = "season";
                TXTSEASON.ValueMember = "season";

            }
        }


        private void BuyerInitialCostingDetails_Load(object sender, EventArgs e)
        {
            txtseasonyear.Text = DateTime.Now.Year.ToString();
            this.WindowState = FormWindowState.Maximized;
            BIND_BRANDNAME();bind_season(); bind_merchname();
        }
        
        private void gvorderchart_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }
    }
}
