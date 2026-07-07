using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.PackingDept
{
    public partial class CreatePackingListPlanning : Form
    {
        public CreatePackingListPlanning()
        {
            InitializeComponent();
        }

        private void txtpo_marker_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                bind_gvpowisebrifqty();
            }
        }
        private void bind_gvpowisebrifqty()
        {
            gvpowisebrifqty.Columns.Clear();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = null;
            //GETPODETAILSDELEVERWISE

            dt = bal.GetPowiseAllColorDetailsDropWiseByPono("GetPowiseAllColorDetailsDropWiseByPono", txtpo_marker.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                gvpowisebrifqty.DataSource = dt;
                Common.gridcolor2(gvpowisebrifqty);

                DataGridViewButtonColumn btn1 = new DataGridViewButtonColumn();
                gvpowisebrifqty.Columns.Add(btn1);
                btn1.HeaderText = "Create PL Planning";
                btn1.Text = "Click Me..";
                btn1.Name = "btnPlanning";
                btn1.UseColumnTextForButtonValue = true;

                DataGridViewButtonColumn btn11 = new DataGridViewButtonColumn();
                gvpowisebrifqty.Columns.Add(btn11);
                btn11.HeaderText = "Ready To Goods Packed";
                btn11.Text = "Click Me..";
                btn11.Name = "btnReadyToPked";
                btn11.UseColumnTextForButtonValue = true;

                DataGridViewButtonColumn btn111 = new DataGridViewButtonColumn();
                gvpowisebrifqty.Columns.Add(btn111);
                btn111.HeaderText = "Ready To PoControlChart";
                btn111.Text = "Click Me..";
                btn111.Name = "btnReadyTopocontrolchart";
                btn111.UseColumnTextForButtonValue = true;

            }

        }

        private void okButton_Click(object sender, EventArgs e)
        {
            bind_gvpowisebrifqty();
        }

        private void gvpowisebrifqty_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == gvpowisebrifqty.Columns["btnPlanning"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(gvpowisebrifqty["markerid", e.RowIndex].Value.ToString());

                string _pono = string.Empty;
                _pono = (gvpowisebrifqty["pono", e.RowIndex].Value.ToString());

                //CUTTING_SECTION.GENERATE_BARCODE_OPERATIONWISE f = new garment_erp2.CUTTING_SECTION.GENERATE_BARCODE_OPERATIONWISE();
                PackingDept.SELECTEDPOPACKINGPLANNING f = new SELECTEDPOPACKINGPLANNING();
                f._PONO = (gvpowisebrifqty["pono", e.RowIndex].Value.ToString());
                f._POID = Convert.ToInt32(gvpowisebrifqty["poid", e.RowIndex].Value.ToString());
                f._Mid = Convert.ToInt32(gvpowisebrifqty["markerid", e.RowIndex].Value.ToString());
                f._Color = (gvpowisebrifqty["color", e.RowIndex].Value.ToString());
                f._BuyerStyelno = (gvpowisebrifqty["buyerstyleno", e.RowIndex].Value.ToString());
                f._BuyerOrdno = (gvpowisebrifqty["buyerorderno", e.RowIndex].Value.ToString());
                this.Close();
                f.Show();
            }
            else if (e.ColumnIndex == gvpowisebrifqty.Columns["btnReadyToPked"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(gvpowisebrifqty["markerid", e.RowIndex].Value.ToString());

                string _pono = string.Empty;
                _pono = (gvpowisebrifqty["pono", e.RowIndex].Value.ToString());

                //CUTTING_SECTION.GENERATE_BARCODE_OPERATIONWISE f = new garment_erp2.CUTTING_SECTION.GENERATE_BARCODE_OPERATIONWISE();
                PackingDept.SelectedPackingListPackingProcess f = new SelectedPackingListPackingProcess();
                f._PONO = (gvpowisebrifqty["pono", e.RowIndex].Value.ToString());
                f._POID = Convert.ToInt32(gvpowisebrifqty["poid", e.RowIndex].Value.ToString());
                f._Mid = Convert.ToInt32(gvpowisebrifqty["markerid", e.RowIndex].Value.ToString());
                f._Color = (gvpowisebrifqty["color", e.RowIndex].Value.ToString());
                f._BuyerStyelno = (gvpowisebrifqty["buyerstyleno", e.RowIndex].Value.ToString());
                f._BuyerOrdno = (gvpowisebrifqty["buyerorderno", e.RowIndex].Value.ToString());
                this.Close();
                f.Show();
            }

            else if (e.ColumnIndex == gvpowisebrifqty.Columns["btnReadyTopocontrolchart"].Index && e.RowIndex >= 0)
            {
                //gvmerchbuyerenquirylist.DataSource = null;
                Int32 _id = 0;
                _id = Convert.ToInt32(gvpowisebrifqty["markerid", e.RowIndex].Value.ToString());

                string _pono = string.Empty;
                _pono = (gvpowisebrifqty["pono", e.RowIndex].Value.ToString());

                //CUTTING_SECTION.GENERATE_BARCODE_OPERATIONWISE f = new garment_erp2.CUTTING_SECTION.GENERATE_BARCODE_OPERATIONWISE();
                PackingDept.READYTODOPOCONTROLCHART f = new READYTODOPOCONTROLCHART();
                f._PONO = (gvpowisebrifqty["pono", e.RowIndex].Value.ToString());
                f._POID = Convert.ToInt32(gvpowisebrifqty["poid", e.RowIndex].Value.ToString());
                f._Mid = Convert.ToInt32(gvpowisebrifqty["markerid", e.RowIndex].Value.ToString());
                f._Color = (gvpowisebrifqty["color", e.RowIndex].Value.ToString());
                f._BuyerStyelno = (gvpowisebrifqty["buyerstyleno", e.RowIndex].Value.ToString());
                f._BuyerOrdno = (gvpowisebrifqty["buyerorderno", e.RowIndex].Value.ToString());
                this.Close();
                f.Show();
            }
        }

        private void CreatePackingListPlanning_Load(object sender, EventArgs e)
        {

        }

        private void gvpowisebrifqty_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            Common.RowPostPaint(sender, e);
        }

        private void gvpowisebrifqty_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
