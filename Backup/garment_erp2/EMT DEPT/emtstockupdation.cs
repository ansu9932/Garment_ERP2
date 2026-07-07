using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2.EMT_DEPT
{
    public partial class emtstockupdation : Form
    {
        List<string> ls = new List<string>();
        DataTable dtmerg = new DataTable();

        public string _mode = string.Empty;
        public string _PONO = "";
        public string _color = "";
        public Int32 _layerno = 0;
        public Int32 _markerid = 0;
        public string _stylename = string.Empty;
        public emtstockupdation()
        {
            InitializeComponent();
        }
        private void bind_popackedqty_emt()
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            gvemtstoregeqty.DataSource = dt;
            dt = balmaster.ITEMWISEAVAILABELSTOCKLIST("emtitemliststockdetails");
            if (dt.Rows.Count > 0)
            {
                gvemtstoregeqty.DataSource = dt;
                Common.gridcolor2(gvemtstoregeqty);
            }
        }
        private void bind_popackedqty()
        {
            DataTable dt = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            gvpackedqtylist.DataSource = dt;

            dt = balmaster.packedqtybyponoandmarkerid("packedqtybyponoandmarkerid", TXTPONO.Text.Trim(), Convert.ToInt32(txtmarkerid.Text.Trim()));
            if (dt.Rows.Count > 0)
            {
                gvpackedqtylist.DataSource = dt;
                Common.gridcolor2(gvpackedqtylist);
            }
        }
        private void emtstockupdation_Load(object sender, EventArgs e)
        {
            TXTPONO.Text = _PONO.Trim();
            txtmarkerid.Text = _markerid.ToString();
            TXTBUYERSTYLENAME.Text = _stylename.Trim().ToUpper();

            bind_popackedqty(); bind_popackedqty_emt();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            Int32 _tempshiftqty = 0;



            if (gvpackedqtylist.SelectedRows.Count > 0)
            {
                for (int k = 0; k < gvpackedqtylist.SelectedRows.Count; k++)
                {
                    int selectedIndex = gvpackedqtylist.SelectedRows[k].Index;

                    Int32 _PARTYCUTTINGID = 0;
                    _PARTYCUTTINGID = Convert.ToInt32(gvpackedqtylist["PARTYCUTTINGID", selectedIndex].Value.ToString());
                    Int32 _qty = 0;
                    _qty = Convert.ToInt32(gvpackedqtylist["UPDATEEMTSTOCKQTY", selectedIndex].Value.ToString());
                    string _waist = gvpackedqtylist["waist", selectedIndex].Value.ToString();
                    string _inseam = gvpackedqtylist["inseam", selectedIndex].Value.ToString();


                    context = new garment_erp2.App_Code.erpdbDataContext();
                    App_Code.emtitemliststockdetail ITEM = new garment_erp2.App_Code.emtitemliststockdetail()
                    {
                        datetime = DateTime.Now,
                        emtid = 0,
                        inseam = _inseam.Trim(),
                        isactive = true,
                        partywisecuttingid = _PARTYCUTTINGID,
                        regid = Common.UserID,
                        size = gvpackedqtylist["size", selectedIndex].Value.ToString(),
                        sizeqty = _qty,
                        balsizeqty = _qty,
                        emtindate = Convert.ToDateTime(Convert.ToDateTime(dtpemtintodate.Text.Trim()).ToString("dd/MMM/yyyy")),
                        wid = 0,
                        color = _color.ToUpper(), //gvpackedqtylist["UPDATEEMTSTOCKQTY", selectedIndex].Value.ToString(),
                        pono = TXTPONO.Text.Trim(),
                        waist = _waist.Trim(),
                        noofpackqty = Convert.ToInt32(txttotalpackqty.Text),
                        ratioqty = Convert.ToInt32(txtratioqty.Text),
                        perpackqty = Convert.ToInt32(txtunitpackqty.Text),
                        serviceproviderid = 1,
                        invoiceno = "",
                           
                    };
                    context.emtitemliststockdetails.InsertOnSubmit(ITEM);
                    context.SubmitChanges();

                }
                MessageBox.Show("packed qty MOVE TO EMT STOCK");
                bind_popackedqty(); bind_popackedqty_emt();
            }
            else { MessageBox.Show("Please Select Row List"); gvpackedqtylist.Focus(); }

        }

        private void btnclosedstock_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            DataTable dt1 = new DataTable();
            DataTable dt2 = new DataTable();
            BAL_MASTERCHART balmaster = new BAL_MASTERCHART();
            DataTable dtgmt = new DataTable();
            Int32 _poid = 0;
            decimal _gmtvalue = decimal.Zero;
            dtgmt = balmaster.getgmtvaluebyponoandcolor("packedqtybyponoandmarkerid", TXTPONO.Text.Trim(), _color.Trim());
            if (dtgmt.Rows.Count > 0)
            {
                _poid = Convert.ToInt32(dtgmt.Rows[0]["poid"].ToString());
                _gmtvalue = Convert.ToDecimal(dtgmt.Rows[0]["garmentvalue"].ToString());
            }

            App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
            App_Code.emtstockdetail stock = new garment_erp2.App_Code.emtstockdetail()
            {
                datetime = DateTime.Now,
                emaildetails = txtcomment1.Text.Trim().ToUpper(),
                hitid = Convert.ToInt32(txtmarkerid.Text),
                isactive = true,
                regid = Common.UserID,
                status = "closed",
                totalqty = 0,
                stylename = TXTBUYERSTYLENAME.Text.Trim(),
                markerid = Convert.ToInt32(txtmarkerid.Text),
                issuedqty = 0,
                totalcarton = 0,
                taskid_in = 1,
                taskid_out = 2,
                taskstoregechart = 3,
                ratioqty = Convert.ToInt32(txtratioqty.Text),
                totalpackqty = Convert.ToInt32(txttotalpackqty.Text),
                unitpackqty = Convert.ToInt32(txtunitpackqty.Text),
                emtdate = Convert.ToDateTime(dtpemtintodate.Text).ToString("dd/MMM/yyyy"),
                gmtvalue = _gmtvalue,
                 
            };
            context.emtstockdetails.InsertOnSubmit(stock);
            context.SubmitChanges();
            if (stock.emtid > 0)
            {
                dt = balmaster.updateemtitemlist("updateemtitemlist", stock.emtid, Common.UserID);
                dt1 = balmaster.updateemtitemlist("getemtitemlist", stock.emtid, Common.UserID);

                if (dt1.Rows.Count > 0)
                {
                    //updatetotalqtybyemtid
                    dt2 = balmaster.updatetotalqtybyemtid("updatetotalqtybyemtid", stock.emtid, Common.UserID, Convert.ToInt32(dt1.Rows[0][0].ToString()));

                }
            }
            bind_popackedqty(); bind_popackedqty_emt();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            EMT_DEPT.ADDEMTSTOREGCHART emt = new ADDEMTSTOREGCHART();
            this.Close();
            emt.Show();
        }

        private void gvpackedqtylist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txttotalpackqty_TextChanged(object sender, EventArgs e)
        {
            if (txtratioqty.Text == "") { txtratioqty.Text = "0"; }
            if (txttotalpackqty.Text == "") { txttotalpackqty.Text = "0"; }
            if (txtunitpackqty.Text == "") { txttotalpackqty.Text = "0"; }

            txtratioqty.Text = Convert.ToString(Convert.ToInt32(txtunitpackqty.Text) * Convert.ToInt32(txttotalpackqty.Text));
        }

        private void txtunitpackqty_TextChanged(object sender, EventArgs e)
        {
            if (txtratioqty.Text == "") { txtratioqty.Text = "0"; }
            if (txttotalpackqty.Text == "") { txttotalpackqty.Text = "0"; }
            if (txtunitpackqty.Text == "") { txttotalpackqty.Text = "0"; }

            txtratioqty.Text = Convert.ToString(Convert.ToInt32(txtunitpackqty.Text) * Convert.ToInt32(txttotalpackqty.Text));
        }
    }
}
