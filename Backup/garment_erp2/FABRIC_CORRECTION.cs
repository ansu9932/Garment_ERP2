using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace garment_erp2
{
    public partial class FABRIC_CORRECTION : Form
    {
        public FABRIC_CORRECTION()
        {
            InitializeComponent();
        }

        private void FABRIC_CORRECTION_Load(object sender, EventArgs e)
        {
            BAL_booking bal = new BAL_booking();
            DataTable dt = new DataTable();
            dt = bal.BINDDDL2_username("getonthewayfabriclist");
            if (dt.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt;
            }
        }

        private void BTNUPDATELPOITEMID_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow dr in dataGridView1.SelectedRows)
            {
                Int32 _rid = Convert.ToInt32(dr.Cells["reservestockid"].Value.ToString());
                Int32 _bomitemid = Convert.ToInt32(dr.Cells[0].Value.ToString());
                BAL_booking bal = new BAL_booking();
                DataTable dt = new DataTable();
                dt = bal.sizewiseupdatesizenewqty("UPDATELPOITEMIDBYRESERVEID", _bomitemid, _rid);

            }
            BAL_booking bal1 = new BAL_booking();
            DataTable dt1 = new DataTable();
            dt1 = bal1.BINDDDL2_username("getonthewayfabriclist");
            if (dt1.Rows.Count > 0)
            {
                dataGridView1.DataSource = dt1;
            }
        }

        private void txtfstockid_KeyDown(object sender, KeyEventArgs e)
        {
            dataGridView2.DataSource = null;
            if (e.KeyCode == Keys.Enter)
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                var getall = (from x in context.fabricstoredetails
                              where x.fstockid == Convert.ToInt32(txtfstockid.Text)
                              select new
                              {
                                  x.fstockid,
                                  x.etfno,
                                  x.color,
                                  x.lpono,
                                  x.lpoitemid
                              }).ToList();
                if (getall.Count() > 0) { dataGridView2.DataSource = getall; }
            }

        }

        private void TXTLPONO_KeyDown(object sender, KeyEventArgs e)
        {
            dataGridView2.DataSource = null;
            dataGridView4.DataSource = null;

            if (e.KeyCode == Keys.Enter)
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                var getall = (from x in context.fabricstoredetails
                              where x.lpono == Convert.ToInt32(TXTLPONO.Text)
                              select new
                              {
                                  x.fstockid,
                                  x.etfno,
                                  x.color,
                                  x.lpono,
                                  x.lpoitemid
                              }).ToList();
                if (getall.Count() > 0) { dataGridView2.DataSource = getall; }

                var getall1 = (from x in context.fabricpurchaseitemorderlists
                              where x.lpono == Convert.ToInt32(TXTLPONO.Text)
                              select new
                              {
                                  x.lpoitemid,
                                  x.etfno,
                                  x.color,
                                  x.lpono,
                              }).ToList();
                if (getall1.Count() > 0) { dataGridView4.DataSource = getall1; }

            }
        }

        private void TXTBOMITEMID_KeyDown(object sender, KeyEventArgs e)
        {
            dataGridView3.DataSource = null;
            if (e.KeyCode == Keys.Enter)
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                var getall = (from x in context.createbomdetails
                              where x.bomitemid == Convert.ToInt32(TXTBOMITEMID.Text)
                              select new
                              {
                                  x.bomitemid,x.date,
                                  x.itemreferencename,
                                  x.etfno,
                                  x.color,
                                  x.reserveid,
                                  x.reserveqty,
                                  x.lpoitemid
                              }).ToList();
                if (getall.Count() > 0) { dataGridView3.DataSource = getall; }
            }
        }

        private void dataGridView4_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtetfno_KeyDown(object sender, KeyEventArgs e)
        {
            dataGridView2.DataSource = null;
            dataGridView4.DataSource = null;

            if (e.KeyCode == Keys.Enter)
            {
                App_Code.erpdbDataContext context = new garment_erp2.App_Code.erpdbDataContext();
                var getall = (from x in context.fabricstoredetails
                              where x.etfno == (txtetfno.Text)
                              select new
                              {
                                  x.fstockid,x.date,
                                  x.etfno,
                                  x.color,
                                  x.lpono,
                                  x.lpoitemid
                              }).ToList();
                if (getall.Count() > 0) { dataGridView2.DataSource = getall; }

                var getall1 = (from x in context.fabricpurchaseitemorderlists
                               where x.etfno == (txtetfno.Text)
                               select new
                               {
                                   x.lpoitemid,x.datetime,
                                   x.etfno,
                                   x.color,
                                   x.lpono,
                               }).ToList();
                if (getall1.Count() > 0) { dataGridView4.DataSource = getall1; }

            }
        }
    }
}
