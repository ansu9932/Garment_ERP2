using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.sample
{
    public partial class ProductionSampleRequestCreate : Form
    {
        public ProductionSampleRequestCreate()
        {
            InitializeComponent();
        }

        private void txtpono_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {


                BAL_Add_Febric BALFAB = new BAL_Add_Febric();
                GVPRODUCTIONSMPLE.Columns.Clear();

                DataTable dt = new DataTable(); GVPRODUCTIONSMPLE.DataSource = dt;
                dt = BALFAB.GETSAMPLELISTBYPONO("GETSAMPLELISTBYPONO", txtpono.Text.Trim());
                GVPRODUCTIONSMPLE.DataSource = dt;
                Common.gridcolor2(GVPRODUCTIONSMPLE);

                GVPRODUCTIONSMPLE.Columns["poid"].Visible = false;
                GVPRODUCTIONSMPLE.Columns["hitid"].Visible = false;
                GVPRODUCTIONSMPLE.Columns["styleorderitemid"].Visible = false;


                DataGridViewButtonColumn btn = new DataGridViewButtonColumn();
                GVPRODUCTIONSMPLE.Columns.Add(btn);
                btn.HeaderText = "ADD SIZE";
                btn.Text = "Click Me";
                btn.Name = "BTNADDSIZE";
                btn.UseColumnTextForButtonValue = true;
                


                 BALFAB = new BAL_Add_Febric();
                 GVSAMPLECREATE.Columns.Clear();

                 dt = new DataTable(); GVSAMPLECREATE.DataSource = dt;
                 dt = BALFAB.GETSAMPLELISTBYPONO("GetUnApprovedSampleProductionList", txtpono.Text.Trim());
                 GVSAMPLECREATE.DataSource = dt;
                 Common.gridcolor2(GVSAMPLECREATE);

                 GVSAMPLECREATE.Columns["poid"].Visible = false;
                 GVSAMPLECREATE.Columns["hitid"].Visible = false;
                 GVSAMPLECREATE.Columns["styleorderitemid"].Visible = false;

            }
        }

        private void GVSZ_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            LBLSIZEID.Text = Convert.ToString(GVSZ["SIZEID", e.RowIndex].Value.ToString());
            TXTSIZE.Text = Convert.ToString(GVSZ["SIZE", e.RowIndex].Value.ToString());

        }

        private void btnGenerateSmple_Click(object sender, EventArgs e)
        {
            BAL_Add_Febric BALFAB = new BAL_Add_Febric();
            try
            {

                BALFAB.InsertSampleProductionApproval("InsertSampleProductionApproval", Convert.ToInt32(lblstyleorderid.Text.Trim()), Common.Username1, TXTSIZE.Text.Trim(), Convert.ToInt32(numericUpDown1.Value.ToString()), Convert.ToInt32(lblpoid.Text.Trim()), Convert.ToInt32(LBLSIZEID.Text.Trim()));
                pnldisplay.Visible = false;

                GVSAMPLECREATE.Columns.Clear();

                DataTable dt = new DataTable(); GVSAMPLECREATE.DataSource = dt;
                dt = BALFAB.GETSAMPLELISTBYPONO("GetUnApprovedSampleProductionList", txtpono.Text.Trim());
                GVSAMPLECREATE.DataSource = dt;
                Common.gridcolor2(GVSAMPLECREATE);

                GVSAMPLECREATE.Columns["poid"].Visible = false;
                GVSAMPLECREATE.Columns["hitid"].Visible = false;
                GVSAMPLECREATE.Columns["styleorderitemid"].Visible = false;

            }
            catch (Exception exp)
            {
                throw exp;
            }
        }

        private void pnldisplay_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnexitmain_Click(object sender, EventArgs e)
        {
            pnldisplay.Visible = false;
        }

        private void GVPRODUCTIONSMPLE_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void GVPRODUCTIONSMPLE_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
            if (e.ColumnIndex == GVPRODUCTIONSMPLE.Columns["BTNADDSIZE"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;

                lblstyleorderid.Text = Convert.ToString(GVPRODUCTIONSMPLE["styleorderitemid", e.RowIndex].Value.ToString());
                lbletfno.Text = GVPRODUCTIONSMPLE["ETFNO", e.RowIndex].Value.ToString();
                lblcolor.Text = GVPRODUCTIONSMPLE["COLOR", e.RowIndex].Value.ToString();
                lblbrandnamemain.Text = GVPRODUCTIONSMPLE["brandname", e.RowIndex].Value.ToString();
                lblseasonmain.Text = GVPRODUCTIONSMPLE["season", e.RowIndex].Value.ToString();
                lblcreatebymain.Text = GVPRODUCTIONSMPLE["username", e.RowIndex].Value.ToString();
                lblpoid.Text = GVPRODUCTIONSMPLE["poid", e.RowIndex].Value.ToString();
                lblhitid.Text = GVPRODUCTIONSMPLE["hitid", e.RowIndex].Value.ToString();

                BAL_Add_Febric BALFAB = new BAL_Add_Febric();
                DataTable dt = new DataTable();
                dt = BALFAB.Getsizebreadownbypoid("Getsizebreadownbypoid", Convert.ToInt32(lblhitid.Text.Trim()));
                pnldisplay.Visible = true;
                GVSZ.DataSource = dt;
                Common.gridcolor2(GVSZ);

            }
        }

        private void GVSZ_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            LBLSIZEID.Text = Convert.ToString(GVSZ["SIZEID", e.RowIndex].Value.ToString());
            TXTSIZE.Text = Convert.ToString(GVSZ["SIZE", e.RowIndex].Value.ToString());

        }
    }
}
